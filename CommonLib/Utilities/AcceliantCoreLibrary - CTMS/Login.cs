/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Portal
File Name : Login.cs
Type : Middle Layer Object Common methods
Description : 
Author : Trianz
Copyright : Trianz
Current Version : 1.0
Created on : 27-Aug-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         11-Jul-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.IO;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System.Security.Cryptography;
using System.Text;
using System.DirectoryServices;
using System.Configuration;
using Acceliant.EventHandler;

namespace Acceliant.CoreLibrary
{
    public class Login
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        bool blnInvalidADServer = false;
        /*
        -----------------------------------------------------------------------------
        Function Name : GetRBAC Details
        Description   : Gets the detials from RBAC - Password Expiry days, warning days and login attempts
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name
        Returns       : Data Table
        -----------------------------------------------------------------------------
        */

        public DataTable GetRBACDetails(string pstrClientID)
        {           
            string strQuery = string.Empty;
            DataTable dtblRBAC = null;
            DBHelper objDBHelper = null;
            
            try
            {
                dtblRBAC = new DataTable();
                objDBHelper = new DBHelper();
                strQuery = "SELECT * FROM CTRBAC WHERE CLIENTID =" + pstrClientID;
                dtblRBAC = objDBHelper.FillDataTable(strQuery);
                return dtblRBAC;

            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException("CTMSADMIN", exTrialID);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
        -----------------------------------------------------------------------------
        Function Name : VerifyTrialName
        Description   : Method to Verify the Trial in ctadmin.
        Author        : Gowrishankar S
        Arguments     : Trial Name
        Returns       : Boolean
        -----------------------------------------------------------------------------
        */
        public bool VerifyTrialName(string pstrTrialName)
        {
            string lstrQuery = string.Empty;
            bool lblnReturn = true;
            int lintTrialCount = 0;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                lstrQuery = "SELECT COUNT(TRIALID) FROM CTTRIALS WHERE TRIALNAME = '" + pstrTrialName + "'";
                lintTrialCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                if (lintTrialCount > 0)
                    lblnReturn = true;
                else
                    lblnReturn = false;
            }
            catch (Exception ExVerifyTrialName)
            {
                AccLogHandler.LogException(pstrTrialName, ExVerifyTrialName);
                lblnReturn = false;
            }
            return lblnReturn;

        }
        /*
        -----------------------------------------------------------------------------
        Function Name : SessionExpiryTime
        Description   : Gets the configured Session Expiry Time
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name
        Returns       : Session Expiry time
        -----------------------------------------------------------------------------
        */
        public string SessionExpiryTime(string pstrClientID)
        {         
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                //strQuery = "SELECT TRIALID FROM CTTRIALS WHERE UPPER(TRIALNAME) = UPPER('" + pstrClientID + "')";
                //intTrialID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                strQuery = "SELECT KEYVALUE FROM CTSESSIONMANAGER WHERE UPPER(KEYNAME) = 'INACTIVELOGOUTTIMEINMIN' AND CLIENTID =" + pstrClientID;
                return Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException("CTMSADMIN", exTrialID);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }

        }

        public bool ValidateUserNameAndPassword(string pstrTrialName, string pstrUserName, string pstrClientID, string pstrPassword, string strExist, ref string pstrFlag, ref int pintLoginAttempts, ref int pintPwdWarningDays, ref int pintSession, ref string pstrRedirectUrl)
        {
            string strQuery = string.Empty;
            string strEncrPwd = string.Empty;
            string strCheckPwd = string.Empty;
            string strTableName = string.Empty;
            int intPasswordExpiryDays = 0;
            int intPasswordExpiryWarningDays = 0;
            string strSQL = string.Empty;
            DateTime dteUserTimeStamp;
            int intAcceliant = 0;
            int intEpro = 0;
            int intAttemptCount = 0;
            bool blFlag = true;
            bool lblADUser = true;
            string strUserTableName = "CTUSER";
            string lstrErrorMsg = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblUserStatus = null;
            DataTable dtblRBACDetails = null;
            pstrFlag = "0";
            try
            {
                objDBHelper = new DBHelper();
                dtblUserStatus = new DataTable();
                dtblRBACDetails = new DataTable();
                dtblRBACDetails = GetRBACDetails(pstrClientID);
                pstrUserName = pstrUserName.Trim();
                foreach (DataRow drowKeyName in dtblRBACDetails.Rows)
                {
                    if (drowKeyName["KEYNAME"].ToString() == "NoOfFailedLoginAttempts")
                    {
                        pintLoginAttempts = Convert.ToInt32(drowKeyName["KEYVALUE"].ToString());
                    }
                    if (drowKeyName["KEYNAME"].ToString() == "PwdExpiryDays")
                    {
                        intPasswordExpiryDays = Convert.ToInt32(drowKeyName["KEYVALUE"].ToString());
                    }
                    if (drowKeyName["KEYNAME"].ToString() == "PwdExpiryWarningDays")
                    {
                        intPasswordExpiryWarningDays = Convert.ToInt32(drowKeyName["KEYVALUE"].ToString());
                    }
                }
                // Start - First Check is User Name valid 
                strQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + pstrUserName + "'  AND CLIENTID='" + pstrClientID + "' AND USERTYPE = 'A'";
                intAcceliant = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                if (intAcceliant == 0)
                {
                    strQuery = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "' AND USERTYPE = 'A'";
                    intEpro = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                    strUserTableName = "EPRO_CTUSER";
                }
                if (intAcceliant == 0 && intEpro == 0)
                {
                    // Checking for domain user name and pasword
                    lblADUser = CheckActiveDirectoryForAUser(pstrTrialName, pstrUserName, pstrPassword);
                    if (blnInvalidADServer)
                    {
                        pstrFlag = "1";
                        return false;
                    }
                    if (!lblADUser)
                    {
                        strQuery = "SELECT ATTEMPTS FROM USERLOGINATTEMPTS WHERE LOGINID = '" + pstrUserName + "'";
                        intAttemptCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                        if (intAttemptCount <= 0)
                            strQuery = "INSERT INTO USERLOGINATTEMPTS VALUES (1,'" + pstrUserName + "','" + pstrClientID + "')";
                        else
                            strQuery = "UPDATE USERLOGINATTEMPTS SET ATTEMPTS = ATTEMPTS+1 WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                        objDBHelper.ExecuteNonQuery(strQuery);

                        pstrFlag = "1";
                        blFlag = false;
                        return blFlag;
                    }
                    else
                    {
                        strQuery = "SELECT ISACTIVE,LOCKED,ISFIRSTLOGIN,PASSWORDCHANGEDATE,LMSPASSSTATUS FROM CTUSER WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                        dtblUserStatus = objDBHelper.FillDataTable(strQuery);
                        if (dtblUserStatus.Rows[0]["ISACTIVE"].ToString() == "0")
                        {
                            pstrFlag = "3"; // User InActive
                            blFlag = false;
                            return blFlag;
                        }
                        if (dtblUserStatus.Rows[0]["ISACTIVE"].ToString() == "2")
                        {
                            pstrFlag = "4"; // User Deleted
                            blFlag = false;
                            return blFlag;
                        }
                        if (dtblUserStatus.Rows[0]["LOCKED"].ToString() == "1")
                        {
                            pstrFlag = "5"; // User Locked
                            blFlag = false;
                            return blFlag;
                        }

                        if (blFlag == true && pstrRedirectUrl == "Acceliant")
                        {
                            if (dtblUserStatus.Rows[0]["LMSPASSSTATUS"].ToString() == "0")
                                pstrRedirectUrl = "LMS";
                        }

                        if (strExist != "ESIG")
                        {
                            pstrFlag = "0";
                            pstrRedirectUrl = "Acceliant";
                            blFlag = true;
                            // Start - Check if session already exist
                            strQuery = "SELECT COUNT(*) FROM SESSIONINFO WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                            pintSession = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                            if (pintSession > 0 && strExist != "1")
                            {
                                pstrFlag = "6";
                                blFlag = false;
                                return blFlag;
                            }
                            else
                            {
                                strQuery = "DELETE FROM SESSIONINFO WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                                objDBHelper.ExecuteNonQuery(strQuery);
                            }
                        }
                        // End - Check if session already exist
                        return blFlag;
                    }
                }
                // End - First Check is User Name valid 

                // Start - Second Check for valid password
                if (strUserTableName == "EPRO_CTUSER")
                    pstrRedirectUrl = "ePRO";
                else
                    pstrRedirectUrl = "Acceliant";

                strQuery = "SELECT PASSWORD FROM " + strUserTableName + " WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";


                strEncrPwd = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                strCheckPwd = GetEncryptedPassword(pstrTrialName, pstrPassword);

                if (strCheckPwd.ToString().Trim() == strEncrPwd.ToString().Trim())
                    pstrFlag = "0";
                else
                {
                    strQuery = "SELECT ATTEMPTS FROM USERLOGINATTEMPTS WHERE LOGINID = '" + pstrUserName + "'  AND CLIENTID='" + pstrClientID + "'";
                    intAttemptCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                    if (intAttemptCount <= 0)
                        strQuery = "INSERT INTO USERLOGINATTEMPTS VALUES (1,'" + pstrUserName + "','" + pstrClientID + "')";
                    else
                        strQuery = "UPDATE USERLOGINATTEMPTS SET ATTEMPTS = ATTEMPTS+1 WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                    objDBHelper.ExecuteNonQuery(strQuery);
                    #region "Check LoginAttempts"

                    if ((intAttemptCount + 1) >= pintLoginAttempts)
                    {
                        strSQL = "UPDATE CTUSER SET ISACTIVE = 0, LOCKED = 1 WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                        objDBHelper.ExecuteNonQuery(strSQL);
                        strSQL = "DELETE FROM USERLOGINATTEMPTS WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                        objDBHelper.ExecuteNonQuery(strSQL);
                        string strResourceDesc = string.Empty;
                        Acceliant.GlobalizationHandler.GlobalizationManager objGlobal = new Acceliant.GlobalizationHandler.GlobalizationManager();
                        Common objCommon = objCommon = new Common();
                        XmlDocument xmlConfigFile = new XmlDocument();
                        string strLanguage = string.Empty;
                        objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                        if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                        {
                            strLanguage = xmlConfigFile.SelectSingleNode("configuration/globalization/Language").InnerText;
                        }
                        string strMsgSubject = objGlobal.GetResourceLabel(strLanguage, "RES_MSG_LOGINISSUSPENDED", ref strResourceDesc);
                        strMsgSubject = strMsgSubject.Replace("%%1%%", pstrUserName);
                        string strMessageBody = objGlobal.GetResourceLabel(strLanguage, "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS", ref strResourceDesc);
                        strMessageBody = strMessageBody.Replace("%%1%%", pstrUserName);
                        Mail objMail = new Mail();
                        objMail.SendMailFromCTForms("", pstrTrialName, pstrUserName, "Admin", strMsgSubject, strMessageBody, TimeZoneUtility.GetUTC());
                        pstrFlag = "10";
                        blFlag = false;
                        return blFlag;
                    }
                    #endregion "Check LoginAttempts"
                    pstrFlag = "2";
                    blFlag = false;
                    return blFlag;
                }
                // End - Second Check for valid password

                // Start - Check User Status 
                if (pstrRedirectUrl == "Acceliant")
                    strTableName = "CTUSER";
                else
                    strTableName = "EPRO_CTUSER";

                strQuery = "SELECT ISACTIVE,LOCKED,ISFIRSTLOGIN,PASSWORDCHANGEDATE,LMSPASSSTATUS FROM " + strTableName + " WHERE LOGINID = '" + pstrUserName.ToString().Trim() + "' AND CLIENTID='" + pstrClientID + "'";
                dtblUserStatus = objDBHelper.FillDataTable(strQuery);
                if (dtblUserStatus.Rows[0]["ISACTIVE"].ToString() == "0")
                {
                    pstrFlag = "3"; // User InActive
                    blFlag = false;
                    return blFlag;
                }
                if (dtblUserStatus.Rows[0]["ISACTIVE"].ToString() == "2")
                {
                    pstrFlag = "4"; // User Deleted
                    blFlag = false;
                    return blFlag;
                }
                if (dtblUserStatus.Rows[0]["LOCKED"].ToString() == "1")
                {
                    pstrFlag = "5"; // User Locked
                    blFlag = false;
                    return blFlag;
                }

                if (strExist != "ESIG")
                {
                    // Start - Check if session already exist
                    strQuery = "SELECT COUNT(*) FROM SESSIONINFO WHERE LOGINID = '" + pstrUserName.ToString().Trim() + "' AND CLIENTID='" + pstrClientID + "'";
                    pintSession = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                    if (pintSession > 0 && strExist != "1")
                    {
                        pstrFlag = "6";
                        blFlag = false;
                        return blFlag;
                    }
                    else
                    {
                        strQuery = "DELETE FROM SESSIONINFO WHERE LOGINID = '" + pstrUserName + "' AND CLIENTID='" + pstrClientID + "'";
                        objDBHelper.ExecuteNonQuery(strQuery);
                    }
                    // End - Check if session already exist
                    if (dtblUserStatus.Rows[0]["ISFIRSTLOGIN"].ToString() == "1")
                    {
                        pstrFlag = "7"; // First Login for the user
                        blFlag = false;
                        return blFlag;
                    }

                    // End - Check User status

                    // Start - Check for Password Expiry / Warning Days
                    dteUserTimeStamp = Convert.ToDateTime(dtblUserStatus.Rows[0]["PASSWORDCHANGEDATE"].ToString());
                    TimeSpan diffDate = DateTime.Now.Subtract(dteUserTimeStamp);
                    int intDays = diffDate.Days;

                    if (intDays >= Convert.ToInt32(intPasswordExpiryDays))
                    {
                        pstrFlag = "8"; // Password Expired
                        blFlag = false;
                        return blFlag;
                    }
                    if (intDays > Convert.ToInt32(intPasswordExpiryDays - intPasswordExpiryWarningDays))
                    {
                        pintPwdWarningDays = Convert.ToInt32(intPasswordExpiryDays) - intDays;
                        pstrFlag = "9"; // Password Warning Days
                        return false;
                    }
                     //End - Check for Password Expiry / Warning Days

                    if (blFlag == true && pstrRedirectUrl == "Acceliant")
                    {
                        if (dtblUserStatus.Rows[0]["LMSPASSSTATUS"].ToString() == "0")
                            pstrRedirectUrl = "LMS";
                    }
                }
                return blFlag;
            }
            catch (Exception exValidateLogin)
            {
                AccLogHandler.LogException(pstrTrialName, exValidateLogin);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblRBACDetails != null)
                {
                    dtblRBACDetails.Dispose();
                }
                if (dtblUserStatus != null)
                {
                    dtblUserStatus.Dispose();
                }
            }

        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CheckActiveDirectoryForAUser
        Description   : Method validates a domain username and password
        Author        : R.SaravanaPerumal
        Arguments     : TrialName,UserName,Password
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool CheckActiveDirectoryForAUser(string pstrTrialName, string pstrUserName, string pstrPassword)
        {
            bool authenticated = false;
            using (DirectoryEntry entry = new DirectoryEntry(Configuration.GetConnectionString("ADConnection"), pstrUserName, pstrPassword))
            {
                try
                {
                    object nativeObject = entry.NativeObject;
                    authenticated = true;
                    blnInvalidADServer = false;
                }
                catch (Exception ex)
                {
                    blnInvalidADServer = true;
                }
            }
            return authenticated;
        }


        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetEncryptedPassword
        Description   : Method returns the encrypted password
        Author        : R.SaravanaPerumal
        Arguments     : Password
        Returns       : string - Encrypted password
        ----------------------------------------------------------------------------------------------
        */
        public string GetEncryptedPassword(string pstrTrialName, string pstrPassword)
        {
            try
            {
                Byte[] bytOrgBytes;
                Byte[] bytEncBytes;
                MD5 md5 = new MD5CryptoServiceProvider();
                bytOrgBytes = ASCIIEncoding.Default.GetBytes(pstrPassword);
                bytEncBytes = md5.ComputeHash(bytOrgBytes);
                return BitConverter.ToString(bytEncBytes).Replace("-", "");
            }
            catch (Exception exPassword)
            {
                AccLogHandler.LogException(pstrTrialName, exPassword);
                return null;
            }
        }


        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateSession
        Description   : Method creates a session for the user
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name and Login ID
        Returns       : Boolean - True or False
        ----------------------------------------------------------------------------------------------
        */
        public bool CreateSession(string pstrLoginID, string strType,string pstrClientID, ref string strSessionID)
        {
            string strGUID = string.Empty;
            string strQuery = string.Empty;
            int intQueryStatus = 0;
            int intQuery = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconLogin = null;
            IDbTransaction dtrLogin = null;
            string strSQL = string.Empty;
            try
            {
                objDBHelper = new DBHelper();
                dconLogin = objDBHelper.GetConnObject();
                dtrLogin = dconLogin.BeginTransaction();
                strGUID = Convert.ToString(Guid.NewGuid());
                strSessionID = strGUID;
                string strSCDateTime = TimeZoneUtility.GetUTC();

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    if (strType == "I")
                    {
                        strQuery = "INSERT INTO SESSIONINFO (LOGINID,SESSIONID,LASTINTERACTIONTIME,CLIENTID) VALUES('" + pstrLoginID + "','" + strGUID + "',to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),'" + pstrClientID + "')";
                        strSQL = "DELETE FROM USERLOGINATTEMPTS WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID='" + pstrClientID + "'";
                    }
                    else if (strType == "U")
                    {
                        strQuery = "UPDATE SESSIONINFO SET LASTINTERACTIONTIME = to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS') WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID='" + pstrClientID + "'";
                    }
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (strType == "I")
                    {
                        strQuery = "INSERT INTO SESSIONINFO (LOGINID,SESSIONID,LASTINTERACTIONTIME,CLIENTID) VALUES('" + pstrLoginID + "','" + strGUID + "',convert(datetime,'" + strSCDateTime + "'),'" + pstrClientID + "')";
                        strSQL = "DELETE FROM USERLOGINATTEMPTS WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID='" + pstrClientID + "' ";
                    }
                    else if (strType == "U")
                    {
                        strQuery = "UPDATE SESSIONINFO SET LASTINTERACTIONTIME = convert(datetime,'" + strSCDateTime + "') WHERE LOGINID = '" + pstrLoginID + "' AND CLIENTID='" + pstrClientID + "' ";
                    }
                }
                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrLogin);
                if (strType == "I")
                {
                    intQuery = objDBHelper.ExecuteNonQuery(strSQL, dtrLogin);
                }

                if (intQueryStatus != -1)
                {
                    dtrLogin.Commit();
                    return true;
                }
                else
                {
                    dtrLogin.Rollback();
                    return false;
                }
            }
            catch (Exception exCreateSession)
            {
                dtrLogin.Rollback();
                AccLogHandler.LogException("CTMSADMIN", exCreateSession);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconLogin != null)
                {
                    dconLogin = null;
                }
                if (dtrLogin != null)
                {
                    dtrLogin = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : DeleteSession
        Description   : Method Deletes a user session
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name and Login ID
        Returns       : Boolean - True or False
        ----------------------------------------------------------------------------------------------
        */
        public bool DeleteSession(string pstrLoginID, string pstrSessionId, string pstrClientID)
        {
            string strGUID = string.Empty;
            string strQuery = string.Empty;
            int intQueryStatus = 0;
            int intQueryStatus1 = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconLogin = null;
            IDbTransaction dtrLogin = null;
            try
            {
                objDBHelper = new DBHelper();
                dconLogin = objDBHelper.GetConnObject();
                dtrLogin = dconLogin.BeginTransaction();
                strQuery = "DELETE FROM SESSIONINFO  WHERE SESSIONID = '" + pstrSessionId.ToString() + "' AND LOGINID = '" + pstrLoginID + "' AND CLIENTID='" + pstrClientID + "'";
                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrLogin);
                strQuery = "DELETE FROM USERLOGINATTEMPTS WHERE LOGINID = '" + pstrLoginID.ToString() + "'  AND CLIENTID='" + pstrClientID + "'";
                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrLogin);
                if (intQueryStatus != -1 && intQueryStatus1 != -1)
                {
                    dtrLogin.Commit();
                    return true;
                }
                else
                    return false;
            }
            catch (Exception exCreateSession)
            {
                dtrLogin.Rollback();
                AccLogHandler.LogException("CTMSADMIN", exCreateSession);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconLogin != null)
                {
                    dconLogin = null;
                }
                if (dtrLogin != null)
                {
                    dtrLogin = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CleanUpSessions
        Description   : Method to Clean up all sessions unwanted
        Author        : V.Balamurugan
        Arguments     : None
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void CleanUpSessions(string pstrtrialName)
        {
            string strQuery = string.Empty;
            string strSession = string.Empty;
            DateTime dteUserTimeStamp = DateTime.Now;
            int intGetExpiryTime = 0;
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection connection = null;
            IDbTransaction dtrLogin = null;
            DataTable dtblSessionInfo = null;
            try
            {
                objDBHelper = new DBHelper(pstrtrialName);
                connection = objDBHelper.GetConnObject();

                intGetExpiryTime = Convert.ToInt32(SessionExpiryTime(pstrtrialName));

                strQuery = "SELECT LASTINTERACTIONTIME,SESSIONID FROM SESSIONINFO ";

                dtblSessionInfo = new DataTable();
                dtblSessionInfo = objDBHelper.FillDataTable(strQuery);

                dtrLogin = connection.BeginTransaction();
                foreach (DataRow drowSession in dtblSessionInfo.Rows)
                {
                    dteUserTimeStamp = Convert.ToDateTime(drowSession["LASTINTERACTIONTIME"].ToString());
                    strSession = drowSession["SESSIONID"].ToString();

                    string strSCDateTime = TimeZoneUtility.GetUTC();
                    TimeSpan diffDate = Convert.ToDateTime(strSCDateTime).Subtract(dteUserTimeStamp);
                    int intDays = diffDate.Days;
                    int intHours = diffDate.Hours;
                    int intMin = diffDate.Minutes;
                    if (intMin > intGetExpiryTime || intDays > 0 || intHours > 0)
                    {
                        //Deleting the Session for the given Trial, bvelu, 06-06-2013.
                        int intQueryStatus1 = 0;
                        int intQueryStatus2 = 0;

                        try
                        {
                            strQuery = "DELETE FROM SESSIONINFO  WHERE SESSIONID = '" + strSession.ToString() + "'";
                            intQueryStatus1 = objDBHelper.ExecuteNonQuery(strQuery, dtrLogin);
                            strQuery = "DELETE FROM USERLOGINATTEMPTS ";
                            intQueryStatus2 = objDBHelper.ExecuteNonQuery(strQuery, dtrLogin);
                            //if (intQueryStatus1 != -1 && intQueryStatus2 != -1)
                            //{
                            //    dtrLogin.Commit();
                            //    AccLogHandler.LogMessage(pstrtrialName, "Committing Delete Operation");
                            //}
                        }
                        catch (Exception deletesessionException)
                        {
                            //dtrLogin.Rollback();
                            AccLogHandler.LogException(pstrtrialName, deletesessionException);
                        }

                    }
                }
                dtrLogin.Commit();
            }
            catch (Exception cleanupException)
            {
                dtrLogin.Rollback();
                AccLogHandler.LogException(pstrtrialName, cleanupException);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                connection.Close();
            }
        }

        /*
       ----------------------------------------------------------------------------------------------
       Function Name : DeleteSessionForTrial
       Description   : Method Deletes Trial Session
       Author        : V.Balamurugan 
       Arguments     : Trial Name and Login ID
       Returns       : Boolean - True or False
       ----------------------------------------------------------------------------------------------
       */
        public bool DeleteSessionForTrial(string pstrTrialName, string pstrSessionId)
        {
            string strGUID = string.Empty;
            string strQuery = string.Empty;
            int intQueryStatus = 0;
            int intQueryStatus1 = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconLogin = null;
            IDbTransaction dtrLogin = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconLogin = objDBHelper.GetConnObject();
                dtrLogin = dconLogin.BeginTransaction();
                strQuery = "DELETE FROM SESSIONINFO  WHERE SESSIONID = '" + pstrSessionId.ToString() + "'";
                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrLogin);
                strQuery = "DELETE FROM USERLOGINATTEMPTS ";
                intQueryStatus1 = objDBHelper.ExecuteNonQuery(strQuery, dtrLogin);
                if (intQueryStatus != -1 && intQueryStatus1 != -1)
                {
                    dtrLogin.Commit();
                    return true;
                }
                else
                {
                    dtrLogin.Rollback();
                    return false;
                }
            }
            catch (Exception exCreateSession)
            {
                dtrLogin.Rollback();
                AccLogHandler.LogException(pstrTrialName, exCreateSession);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconLogin != null)
                {
                    dconLogin = null;
                }
                if (dtrLogin != null)
                {
                    dtrLogin = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateSession
        Description   : Method to Validate user Session
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name and Login ID
        Returns       : Boolean - True or False
        ----------------------------------------------------------------------------------------------
        */
        public bool ValidateSession(string pstrTrialName, string pstrLoginID, string pstrSessionID)
        {
            string strQuery = string.Empty;
            string strResult = string.Empty;
            string strSession = string.Empty;
            string strSessionVal = string.Empty;
            string strClientID = string.Empty;
            DateTime dteUserTimeStamp = DateTime.Now;
            int intGetExpiryTime = 20;
            string[] strValue = new string[2];
            DBHelper objDBHelper = null;
            IDbConnection connection = null;
            IDataReader reader = null;

            try
            {
                objDBHelper = new DBHelper();
                connection = objDBHelper.GetConnObject();
                strClientID=GetClientID(pstrTrialName);
                if (strClientID == string.Empty)
                {
                    strClientID = GetClientIDByTrialName(pstrTrialName);
                }
                if (strClientID != null && strClientID != string.Empty)
                {
                    intGetExpiryTime = Convert.ToInt32(SessionExpiryTime(strClientID));
                }
                strQuery = "SELECT LASTINTERACTIONTIME,SESSIONID FROM SESSIONINFO WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND CLIENTID='" + strClientID + "'";
                reader = objDBHelper.ExecuteDataReader(strQuery, connection);
                while (reader.Read())
                {
                    dteUserTimeStamp = Convert.ToDateTime(reader["LASTINTERACTIONTIME"].ToString());
                    strSession = reader["SESSIONID"].ToString();
                }

                if (strSession != pstrSessionID)
                {
                    return false;
                }
                string strSCDateTime = TimeZoneUtility.GetUTC();
                TimeSpan diffDate = Convert.ToDateTime(strSCDateTime).Subtract(dteUserTimeStamp);
                int intDays = diffDate.Days;
                int intHours = diffDate.Hours;
                int intMin = diffDate.Minutes;

                if (intMin > intGetExpiryTime || intDays > 0 || intHours > 0)
                {
                    DeleteSession(pstrLoginID, pstrSessionID,strClientID);
                    return false;
                }
                else
                {
                    CreateSession(pstrLoginID, "U", strClientID, ref strSessionVal);
                    return true;
                }


            }
            catch (Exception exCreateSession)
            {
                AccLogHandler.LogException(pstrTrialName, exCreateSession);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (reader != null)
                {
                    reader.Close();
                }
                if (connection != null)
                {
                    connection = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateUserName
        Description   : Method to Validate user name
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name and Login ID
        Returns       : Boolean - True or False
        ----------------------------------------------------------------------------------------------
        */
        public bool ValidateUserName(string pstrLoginID, string pstrClientID, ref string strModule, ref string pstrUserType, ref string strUserStatus)
        {
            string strQuery = string.Empty;
            int intCount = 0;
            int intEpro = 0;
            int intLMS = -1;
            string strUserType = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblUser = null;
            try
            {
                // Check for valid login id and which login id Acceliant or ePRO or LMS
                dtblUser = new DataTable();
                objDBHelper = new DBHelper();
                strQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND CLIENTID='" + pstrClientID + "'";
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));

                if (intCount > 0)
                {

                    strQuery = "SELECT USERTYPE,ISACTIVE FROM CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND CLIENTID='" + pstrClientID + "'";
                    dtblUser = objDBHelper.FillDataTable(strQuery);
                    strUserType = dtblUser.Rows[0]["USERTYPE"].ToString();
                    strUserStatus = dtblUser.Rows[0]["ISACTIVE"].ToString();
                    if (strUserType == "D")
                    {
                        pstrUserType = "Domain";
                        return false;
                    }
                }
                if (intCount <= 0)
                {
                    strQuery = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND CLIENTID='" + pstrClientID + "'";
                    intEpro = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                }

                if (intCount > 0)
                    strModule = "Acceliant";
                else if (intEpro > 0)
                {
                    strModule = "ePRO";
                    strQuery = "";
                    strQuery = "SELECT ISACTIVE,ISDELETED FROM EPRO_CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND CLIENTID='" + pstrClientID + "'";
                    dtblUser = objDBHelper.FillDataTable(strQuery);
                    if (dtblUser.Rows[0]["ISDELETED"].ToString() != "0" && dtblUser.Rows[0]["ISACTIVE"].ToString() != "1")
                        strUserStatus = "2";
                }

                if (strModule == "Acceliant")
                {
                    strQuery = "SELECT LMSPASSSTATUS FROM CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND CLIENTID='" + pstrClientID + "'";
                    intLMS = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                }

                if (intLMS == 0)
                    strModule = "LMS";

                if (intCount > 0 || intEpro > 0)
                    return true;
                else
                    return false;
            }
            catch (Exception exUserName)
            {
                AccLogHandler.LogException("CTMSADMIN", exUserName);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblUser != null)
                {
                    dtblUser = null;
                }
            }

        }


        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserSeqQtns
        Description   : Method to Get Secret Question and Answer
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name and Login ID
        Returns       : string - Secret Question and Answer
        ----------------------------------------------------------------------------------------------
        */
        public string GetUserSeqQtns(string pstrLoginID, string pstrClientID)
        {
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                string strSeqQtnId = string.Empty;
                if (pstrLoginID != string.Empty)
                {

                    string strSQL = string.Empty;

                    strSQL = "SELECT COUNT(*) CNT FROM CTUSER WHERE LOGINID ='" + pstrLoginID + "' AND CLIENTID ='" + pstrClientID + "'";
                    string strCount = objDBHelper.ExecuteScalar(strSQL).ToString();

                    string strTableName = "";
                    if (strCount == "0")
                    {
                        strTableName = "EPRO_CTUSER";
                    }
                    else
                    {
                        strTableName = "CTUSER";
                    }
                    string strConfiguration = Configuration.DefaultConnection;

                    if (Configuration.DefaultConnection == strOracle)
                        strSQL = "SELECT SEQQTNID || '~' || SEQQTNID2 ";
                    else if (Configuration.DefaultConnection == strSqlServer)
                        strSQL = "SELECT CAST(SEQQTNID AS NVARCHAR) + '~' + CAST(SEQQTNID2 AS NVARCHAR) ";
                    strSQL = strSQL + " FROM " + strTableName + " WHERE LOGINID ='" + pstrLoginID + "' AND CLIENTID ='" + pstrClientID + "'";
                    strSeqQtnId = objDBHelper.ExecuteScalar(strSQL).ToString();
                }
                return strSeqQtnId;
            }
            catch (Exception exSecQtn)
            {
                AccLogHandler.LogException("CTMSADMIN", exSecQtn);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : EproResetPassword
        Description   : Method to reset epro user password
        Author        : GOWRISHANKAR S
        Arguments     : pstrTrialName, pstrLoginId, pstrBuilder
        Returns       : bool - password reset status
        ----------------------------------------------------------------------------------------------
        */

        public bool EproResetPassword(string pstrTrialName, string pstrLoginId, string pstrBuilder)
        {
            string lstrQuery = string.Empty;
            int lintExecuteResult = 0;
            DBHelper objDBHelper = null;
            try
            {
                string lstrEncryptyedPassword = GetEncryptedPassword(pstrTrialName, pstrBuilder);
                objDBHelper = new DBHelper(pstrTrialName);
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                lstrQuery = "UPDATE EPRO_CTUSER SET Password = '" + lstrEncryptyedPassword + "', ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "PasswordChangeDate = to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "PasswordChangeDate = convert(datetime,'" + strUTCDateTime + "') ";
                lstrQuery = lstrQuery + ", IsFirstLogin = 1, isActive = 1, Locked = 0, LastUpdatedLoginID = '" + pstrLoginId + "' where LoginID = '" + pstrLoginId + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : validateLoginIDForEPRO
        Description   : Method to reset epro user password
        Author        : GOWRISHANKAR S
        Arguments     : pstrTrialName, pstrLoginId, pstrBuilder, ref pintNumberDays
        Returns       : string - Validate status 
        ----------------------------------------------------------------------------------------------
        */

        public string validateLoginIDForEPRO(string pstrTrialName, string pstrLoginId, string pstrBuilder, string pstrLanguage, ref int pintNumberDays, ref string lstrErrValue)
        {
            string lstrQuery = string.Empty;
            string lstrEncryptyedPassword = GetEncryptedPassword(pstrTrialName, pstrBuilder);
            int lintExecuteResult = 0;
            string strUTCDate = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy");
            DBHelper objDBHelper = null;
            DBHelper objDBHelperAdmin = null;
            string lstrReturnValue = string.Empty;
            int lintNoOfFailedLoginAttempts = 0;
            DataTable dtblLogin = null;
            DataTable dtblUser = null;
            int lintFirstLogin = 0;
            int lintIsActive = 0;
            int lintAttempts = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                objDBHelperAdmin = new DBHelper();
                dtblLogin = new DataTable();
                dtblUser = new DataTable();
                lstrQuery = "SELECT KEYVALUE FROM CTRBAC INNER JOIN CTTRIALS ON CTRBAC.TRIALID = CTTRIALS.TRIALID WHERE KEYNAME = 'NoOfFailedLoginAttempts' AND CTTRIALS.TRIALNAME = '" + pstrTrialName + "'";
                lintNoOfFailedLoginAttempts = Convert.ToInt32(objDBHelperAdmin.ExecuteScalar(lstrQuery));
                lstrQuery = "SELECT ISFIRSTLOGIN, ISACTIVE, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + " to_date('" + strUTCDate + "','mm/dd/yyyy') -  to_date(to_char(passwordchangedate,'mm/dd/yyyy'),'mm/dd/yyyy') as NumberOfDays ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + " DATEDIFF(dd,PASSWORDCHANGEDATE,GETDATE()) as NumberOfDays ";
                lstrQuery = lstrQuery + " FROM EPRO_CTUSER WHERE PASSWORD = '" + lstrEncryptyedPassword + "' AND LOGINID = '" + pstrLoginId + "' AND ISDELETED = 0 AND ISACTIVE =1";
                dtblLogin = objDBHelper.FillDataTable(lstrQuery);
                if (dtblLogin.Rows.Count > 0)
                {
                    lstrQuery = "DELETE USERLOGINATTEMPTS WHERE LOGINID = '" + pstrLoginId + "'";
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                    lintFirstLogin = Convert.ToInt32(dtblLogin.Rows[0]["isfirstlogin"]);
                    pintNumberDays = Convert.ToInt32(dtblLogin.Rows[0]["NumberOfDays"]);
                    if (lintFirstLogin == 1)
                        lstrReturnValue = "200";
                    else
                        lstrReturnValue = "100";
                }
                else
                {
                    lstrQuery = "SELECT LOGINID ,ISACTIVE FROM EPRO_CTUSER WHERE LOGINID='" + pstrLoginId + "'";
                    dtblUser = objDBHelper.FillDataTable(lstrQuery);
                    if (dtblUser.Rows.Count > 0)
                    {
                        lintIsActive = Convert.ToInt32(dtblUser.Rows[0]["isactive"]);
                        if (lintIsActive == 1)
                        {
                            lstrQuery = "Select Count(attempts) FROM USERLOGINATTEMPTS Where loginid = '" + pstrLoginId + "'";
                            lintAttempts = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                            if (lintAttempts == 0)
                            {
                                lstrReturnValue = "1";
                                lstrQuery = "insert into userloginattempts(loginid,attempts) values('" + pstrLoginId + "',1)";
                                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                            }
                            else
                            {
                                lstrQuery = "SELECT ATTEMPTS FROM USERLOGINATTEMPTS WHERE LOGINID = '" + pstrLoginId + "'";
                                lintAttempts = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                                if (lintAttempts + 1 == lintNoOfFailedLoginAttempts)
                                {
                                    lstrQuery = "UPDATE EPRO_CTUSER SET ISACTIVE = 0 WHERE LOGINID = '" + pstrLoginId + "'";
                                    lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                                    lstrReturnValue = "4";
                                    #region "Send Mail to Admin"
                                    string lstrResourceDesc = string.Empty;
                                    string strUTCDateTime = TimeZoneUtility.GetUTC();
                                    Acceliant.GlobalizationHandler.GlobalizationManager objGlobalization = new Acceliant.GlobalizationHandler.GlobalizationManager();
                                    string strMsgSubject = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_LOGINISSUSPENDED", ref lstrResourceDesc);
                                    strMsgSubject = strMsgSubject.Replace("%%1%%", pstrLoginId);
                                    string strMessageBody = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS", ref lstrResourceDesc);
                                    strMessageBody = strMessageBody.Replace("%%1%%", pstrLoginId);
                                    CoreLibrary.Mail objMail = new CoreLibrary.Mail();
                                    objMail.SendMailFromCTForms("", pstrTrialName, "", "Admin", strMsgSubject, strMessageBody, strUTCDateTime);
                                    #endregion "Send Mail to Admin"

                                }
                                else
                                {
                                    lstrQuery = "UPDATE USERLOGINATTEMPTS SET ATTEMPTS = ATTEMPTS + 1 WHERE LOGINID = '" + pstrLoginId + "'";
                                    lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                                    lstrReturnValue = "1";
                                }
                                pintNumberDays = -1;
                            }
                        }
                        else if (lintIsActive == 0)
                        {
                            lstrReturnValue = "3";
                            pintNumberDays = -1;
                        }
                        else
                        {
                            lstrReturnValue = "6";
                            pintNumberDays = -1;
                        }
                    }
                    else
                    {
                        lstrReturnValue = "5";
                        pintNumberDays = -1;
                    }
                }
            }
            catch (Exception ExvalidateLoginIDForEPRO)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExvalidateLoginIDForEPRO.ToString());
                lstrErrValue = ExvalidateLoginIDForEPRO.Message;
                lstrReturnValue = "-1";
                pintNumberDays = -1;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objDBHelperAdmin != null)
                {
                    objDBHelperAdmin = null;
                }
                if (dtblLogin != null)
                {
                    dtblLogin.Dispose();
                }
                if (dtblUser != null)
                {
                    dtblUser.Dispose();
                }
            }
            return lstrReturnValue;
        }



        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ChangeEproPassword
        Description   : Method to reset epro user password
        Author        : GOWRISHANKAR S
        Arguments     : pstrTrialName, pstrLoginId, pstrBuilder
        Returns       : bool - password reset status
        ----------------------------------------------------------------------------------------------
        */

        public bool ChangeEproPassword(string pstrTrialName, string pstrLoginId, string pstrOldPassword, string pstrNewPassword, string pstrSecretQuestions, string pstrSecretAnswers, string pstrSecretQuestions2, string pstrSecretAnswers2)
        {
            string lstrQuery = string.Empty;
            int lintExecuteResult = 0;
            DBHelper objDBHelper = null;
            string lstrDBPassword = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                string lstrEncryptyedOldPassword = GetEncryptedPassword(pstrTrialName, pstrOldPassword);
                string lstrEncryptyedNewPassword = GetEncryptedPassword(pstrTrialName, pstrNewPassword);
                lstrQuery = "SELECT  Password  FROM epro_Ctuser WHERE LoginID = '" + pstrLoginId + "'";
                lstrDBPassword = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                if (lstrEncryptyedOldPassword != lstrDBPassword)
                {
                    return false;
                }
                lstrQuery = "UPDATE EPRO_CTUSER SET Password = '" + lstrEncryptyedNewPassword + "', ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "PasswordChangeDate = to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "PasswordChangeDate = convert(datetime,'" + strUTCDateTime + "') ";
                lstrQuery = lstrQuery + ", IsFirstLogin = 0, LastUpdatedLoginID = '" + pstrLoginId + "', ";
                lstrQuery = lstrQuery + " SeqQtnID =  '" + pstrSecretQuestions + "', SeqQtnID2 =  '" + pstrSecretQuestions2 + "', SeqAns =  '" + pstrSecretAnswers + "', SeqAns2 =  '" + pstrSecretAnswers2 + "' where LoginID = '" + pstrLoginId + "' and isactive = 1 and Password = '" + lstrEncryptyedOldPassword + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                return true;
            }
            catch
            {
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : getCalendarPersonalizedSummary
        Description   : Method to get Calendar Personalized Summary
        Author        : GOWRISHANKAR S
        Arguments     : pstrLoginID,pstrTrialName, pstrTzdiff, ref pintAppointments, ref pintInvitations
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void getCalendarPersonalizedSummary(string pstrLoginID, string pstrTrialName, string pstrTzdiff, ref int pintAppointments, ref int pintInvitations)
        {
            string sqlQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                Double l_TimeDiff;
                l_TimeDiff = Convert.ToDouble(pstrTzdiff);
                pintAppointments = GetMeetingInvitations(pstrLoginID, pstrTrialName, pstrTzdiff);
                sqlQuery = "SELECT COUNT(MEETINGID) AS MEETINGCOUNT FROM MEETINGDETAILS WHERE INVITEELOGINID = '" + pstrLoginID + "' AND ACCEPTANCESTATUS =1"; ;
                pintInvitations = Convert.ToInt32(objDBHelper.ExecuteScalar(sqlQuery));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.ToString());
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetMeetingInvitations()
        Description   : Method is used to Get the Meeting Invitation for a user
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private int GetMeetingInvitations(string pstrLoginID, string pstrTrialName, string pstrtzdiff)
        {
            string strTime = string.Empty;
            string strEvent = string.Empty;
            string strEventId = string.Empty;
            int intDuration = 0;
            float fltDuration = 0;
            string strMeetPrivacyType = string.Empty;
            string strRepeatFrequency = string.Empty;
            string strRepeatFrequencyTimeUnits = string.Empty;
            int intStatusRepeat = 1;
            int intMeetingCount = 0;
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                IDbConnection connection = objDBHelper.GetConnObject();
                IDataReader reader = null;
                string strDate = System.DateTime.UtcNow.ToShortDateString();
                DateTime StartEventDate;

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = " SELECT to_char(STARTEVENTDATE+(" + pstrtzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'hh:mm'),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + pstrtzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                    strQuery += " WHERE ISDELETED = 0 AND LOGINID='" + pstrLoginID + "' AND ";
                    strQuery += " (((((REPEATUNTILDATE+" + pstrtzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0 OR ";
                    strQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+" + pstrtzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0) AND ";
                    strQuery += " (TO_DATE('" + strDate + "','MM/DD/YYYY')-(STARTEVENTDATE+" + pstrtzdiff + "/24))>=0 ) OR ";
                    strQuery += " (TO_CHAR((STARTEVENTDATE+" + pstrtzdiff + "/24),'MM/DD/YYYY')='" + strDate + "'  OR ";
                    strQuery += " TO_CHAR((STARTEVENTDATE+((DURATION-30)/1440)+" + pstrtzdiff + "/24),'MM/DD/YYYY')='" + strDate + "')) ";
                    strQuery += " ORDER BY (STARTEVENTDATE+" + pstrtzdiff + "/24)";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,LEFT(right(CONVERT(datetime,STARTEVENTDATE, 109),8),6),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                    strQuery += "WHERE ISDELETED = 0 AND LOGINID='" + pstrLoginID + "' ";
                    strQuery += "AND ";
                    strQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(" + pstrtzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                    strQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(DURATION-30)+(" + pstrtzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                    strQuery += "DATEDIFF(dd,DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + strDate + "',110))>=0) OR ";
                    strQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                    strQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + pstrtzdiff + "*60),REPEATUNTILDATE),101)='" + strDate + "')) ";
                    strQuery += "ORDER BY (DATEADD(mi,(" + pstrtzdiff + "*60),STARTEVENTDATE))";
                }

                reader = objDBHelper.ExecuteDataReader(strQuery, connection);
                RepeatFrequency RepeatFreq = new RepeatFrequency();
                while (reader.Read())
                {
                    strTime = reader.GetString(0);
                    intDuration = reader.GetInt32(1);
                    strEvent = reader.GetString(2);
                    strEventId = reader.GetInt64(4).ToString();
                    fltDuration = intDuration;
                    strMeetPrivacyType = reader["TYPE"].ToString();
                    strRepeatFrequency = Convert.ToString(reader["REPEATFREQUENCY"]);
                    strRepeatFrequencyTimeUnits = Convert.ToString(reader["REPEATFREQUENCYTIMEUNITS"]);
                    StartEventDate = Convert.ToDateTime(reader["STARTEVENTDATE"]);
                    intStatusRepeat = RepeatFreq.getRepeatFrequencyTimeUnitsBP(strRepeatFrequency, strRepeatFrequencyTimeUnits, Convert.ToDateTime(strDate), StartEventDate);
                    if (strRepeatFrequency == "" || intStatusRepeat == 0)
                    {
                        intMeetingCount++;
                    }
                }
                reader.Close();
                connection.Close();
                return intMeetingCount;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.ToString());
                return 0;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }

        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : getTasksPersonalizedSummary
        Description   : Method to get Task Personalized Summary
        Author        : GOWRISHANKAR S
        Arguments     : pstrLoginID,pstrTrialName, pstrTzdiff
        Returns       : object Array
        ----------------------------------------------------------------------------------------------
        */

        public object[] getTasksPersonalizedSummary(string pstrLoginID, string pstrTrialName, string pstrTzdiff)
        {
            DataTable dtTasks = null;
            object[] strArray = new object[3];
            int checklistid = 1;
            DBHelper objDBHelper = null;
            string query = string.Empty;
            string unionQuery = string.Empty;
            try
            {
                dtTasks = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                DateTime currentDate = DateTime.UtcNow;
                DateTime utilUserDateTime = currentDate;
                Double l_TimeDiff;
                l_TimeDiff = Convert.ToDouble(pstrTzdiff);

                utilUserDateTime.AddMinutes((int)l_TimeDiff * 60);
                string userDate = utilUserDateTime.ToShortDateString();
                string utiluserDateLowerBound = userDate + " 00:00:01";
                string utiluserDateUpperBound = userDate + " 23:59:59";
                string userDateLowerBound = String.Format("{0:MM/dd/yyyy HH:mm:ss}", utiluserDateLowerBound);
                string userDateUpperBound = String.Format("{0:MM/dd/yyyy HH:mm:ss}", utiluserDateUpperBound);
                string strCurrentDate = String.Format("{0:MM/dd/yyyy HH:mm:ss}", currentDate);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    query = "select 1 TOORDER ,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + pstrLoginID + "' and status = 'n' and checklistid=" + checklistid;
                    query += " UNION select 2 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + pstrLoginID + "' AND TO_CHAR(duedate,'mm/dd/yyyy') = TO_CHAR(SYSDATE,'mm/dd/yyyy') and originalchecklistid=1 and status = 'n' ";
                    query += " UNION select 3 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + pstrLoginID + "' and duedate < SYSDATE and originalchecklistid=1 and status = 'd' ";
                    unionQuery = "SELECT COUNT FROM (" + query + ") TEMPTABLE ORDER BY TOORDER";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    query = "select 1 TOORDER ,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + pstrLoginID + "' and status = 'n' and checklistid=" + checklistid;
                    query += " UNION select 2 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + pstrLoginID + "' AND CONVERT(DATE,duedate) = CONVERT(DATE,GETDATE()) and originalchecklistid=1 and status = 'n' ";
                    query += " UNION select 3 TOORDER,count(*) COUNT from checklistdetails where IsDeleted = 0 AND loginid='" + pstrLoginID + "' and duedate < GETDATE() and originalchecklistid=1 and status = 'd' ";
                    unionQuery = "SELECT COUNT FROM (" + query + ") TEMPTABLE ORDER BY TOORDER";
                }
                dtTasks = objDBHelper.FillDataTable(unionQuery);
                if (dtTasks.Rows.Count > 0)
                {
                    for (int i = 0; i < dtTasks.Rows.Count; i++)
                    {
                        strArray[i] = Convert.ToString(dtTasks.Rows[i][0]);
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.ToString());
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtTasks != null)
                {
                    dtTasks.Dispose();
                }
            }
            return strArray;
        }

        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetUserPrefSeqQtns
      Description   : Method to Get Secret Question and Answer
      Author        : Mohammed Kabir Rebai
      Arguments     : Trial Name and Login ID
      Returns       : string - Secret Question and Answer
      ----------------------------------------------------------------------------------------------
      */
        public string GetUserPrefSeqQtns(string pstrLoginID)
        {
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                string strSeqQtnId = string.Empty;
                if (pstrLoginID != string.Empty)
                {

                    string strSQL = string.Empty;

                    strSQL = "SELECT COUNT(*) CNT FROM CTUSER WHERE LOGINID ='" + pstrLoginID + "'";
                    string strCount = objDBHelper.ExecuteScalar(strSQL).ToString();

                    string strTableName = "";
                    if (strCount == "0")
                    {
                        strTableName = "EPRO_CTUSER";
                    }
                    else
                    {
                        strTableName = "CTUSER";
                    }
                    string strConfiguration = Configuration.DefaultConnection;

                    if (Configuration.DefaultConnection == strOracle)
                        strSQL = "SELECT SEQQTNID ||'|' || SEQQTNID2 ||'~' || SEQANS ||'|' || SEQANS2 ";
                    else if (Configuration.DefaultConnection == strSqlServer)
                        strSQL = "SELECT CAST(SEQQTNID AS NVARCHAR) + '|' + CAST(SEQQTNID2 AS NVARCHAR) + '~' + CAST(SEQANS AS NVARCHAR) + '|' + CAST(SEQANS2 AS NVARCHAR) ";
                    strSQL = strSQL + " FROM " + strTableName + " WHERE LOGINID ='" + pstrLoginID + "'";
                    strSeqQtnId = objDBHelper.ExecuteScalar(strSQL).ToString();
                }
                return strSeqQtnId;
            }
            catch (Exception exSecQtn)
            {
                AccLogHandler.LogException("CTMSADMIN", exSecQtn);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        /*
    ----------------------------------------------------------------------------------------------
    Function Name : GetClientID
    Description   : Method to Get Client ID
    Author        : Prakash Natarajan   
    Arguments     : Client Code
    Returns       : string - Client ID
    ----------------------------------------------------------------------------------------------
    */
        public string GetClientID(string pstrClientCode)
        {
            string strClientID = string.Empty;
            string strquery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strquery = "SELECT CLIENTID FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + pstrClientCode + "')";
                strClientID = Convert.ToString(objDBHelper.ExecuteScalar(strquery.ToString()));
            }
            catch (Exception ExGetClientID)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetClientID);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return strClientID;
        }

        /*
    ----------------------------------------------------------------------------------------------
    Function Name : GetClientID
    Description   : Method to Get Client ID
    Author        : Prakash Natarajan   
    Arguments     : Client Code
    Returns       : string - Client ID
    ----------------------------------------------------------------------------------------------
    */
        public string GetClientIDByTrialName(string pstrTrialName)
        {
            string strClientID = string.Empty;
            string strquery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strquery = "SELECT CLIENTID FROM CTTRIALS WHERE UPPER(TRIALNAME)=UPPER('" + pstrTrialName + "')";
                strClientID = Convert.ToString(objDBHelper.ExecuteScalar(strquery.ToString()));
            }
            catch (Exception ExGetClientID)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetClientID);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return strClientID;
        }

    }
}
