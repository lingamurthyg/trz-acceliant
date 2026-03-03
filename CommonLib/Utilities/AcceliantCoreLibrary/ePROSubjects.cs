/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : ePROSubjects.cs
Type : Business Object 
Description : This class is used to Create ePRO subjects
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 25-Feb-2012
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
    public class ePROSubjects
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsUserExists
        Description : This method used to Retrieve a selected user Site Access Info
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrUserId
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public bool IsUserExists(string pstrTrialName, string pstrUserId)
        {
            bool blnUserExists = false;
            string strSelectQuery = string.Empty;
            int lintCount = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSelectQuery = "SELECT SUM(USERCOUNT) FROM (SELECT COUNT(*) USERCOUNT FROM EPRO_CTUSER WHERE UPPER(LOGINID) = UPPER('" + pstrUserId.Trim() + "')";
                strSelectQuery += " UNION SELECT COUNT(*) USERCOUNT FROM CTUSER WHERE UPPER(LOGINID) = UPPER('" + pstrUserId.Trim() + "')) A ";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                if (lintCount > 0)
                    blnUserExists = true;
                else
                    blnUserExists = false;
            }
            catch(Exception ExIsUserExists)
            {
                blnUserExists = false;
                AccLogHandler.LogException(pstrTrialName, ExIsUserExists);
            }
            return blnUserExists;
        }
        public bool IsUserExists(string pstrTrialName, string pstrUserId, DBHelper pobjDBHelper)
        {
            bool blnUserExists = false;
            string strSelectQuery = string.Empty;
            int lintCount = 0;
            try
            {
                strSelectQuery = "SELECT SUM(USERCOUNT) FROM (SELECT COUNT(*) USERCOUNT FROM EPRO_CTUSER WHERE UPPER(LOGINID) = UPPER('" + pstrUserId.Trim() + "')";
                strSelectQuery += " UNION SELECT COUNT(*) USERCOUNT FROM CTUSER WHERE UPPER(LOGINID) = UPPER('" + pstrUserId.Trim() + "')) A ";
                lintCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSelectQuery));
                if (lintCount > 0)
                    blnUserExists = true;
                else
                    blnUserExists = false;
            }
            catch (Exception ExIsUserExists)
            {
                blnUserExists = false;
                AccLogHandler.LogException(pstrTrialName, ExIsUserExists);
            }
            return blnUserExists;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateEproUser
        Description : This method used to create epro user
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginUserid, pstrNewLoginID, pstrPassword, pstrPatientID, pstrCRFObjectID, pstrEMailID, pstrFirstName, pstrLastName
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool CreateEproUser(string pstrTrialName, string pstrLoginUserid, string pstrNewLoginID, string pstrPassword, string pstrPatientID, string pstrCRFObjectID, ref string pstrEMailID, ref string pstrFirstName, ref string pstrLastName)
        {
            string strSQL = string.Empty;
            int lintExecuteResult = 0;
            Login objLogin = new Login();
            string strEncryptPassword = objLogin.GetEncryptedPassword(pstrTrialName, pstrPassword);
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                DBHelper objDBHelperEPRO = new DBHelper(pstrTrialName, SchemaName.EPRO);

                string strResult = string.Empty;

                strSQL = "SELECT FIRSTNAME,LASTNAME,EMAILID,SITEID,HOMEPHONE,WORKPHONE FROM EPRO_PATIENT WHERE PATIENTID = " + pstrPatientID;
                DataTable dt = objDBHelperEPRO.FillDataTable(strSQL);
                if (dt.Rows.Count == 1)
                {
                    pstrEMailID = dt.Rows[0]["EMAILID"].ToString();
                    pstrFirstName = dt.Rows[0]["FIRSTNAME"].ToString();
                    pstrLastName = dt.Rows[0]["LASTNAME"].ToString();
                    strSQL = "INSERT INTO EPRO_CTUSER (LOGINID,USERTIMESTAMP,ISACTIVE,ISDELETED,ISFIRSTLOGIN,LASTUPDATEDLOGINID,PASSWORD,PASSWORDCHANGEDATE," +
                            "FIRSTNAME,LASTNAME,EMAILID,WORKPHONENO,HOMEPHONENO,CRFOBJECTID,PATIENTID) VALUES (" +
                            " '" + pstrNewLoginID + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = strSQL + " to_date('" + System.DateTime.Now.ToShortDateString() + "','mm-dd-yyyy HH24:MI:SS'),";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = strSQL + "CONVERT(DATETIME, '" + System.DateTime.Now.ToShortDateString() + "', 110), ";
                    strSQL = strSQL + " '1'," +
                        " '0'," +
                        " '1'," +
                        " '" + pstrLoginUserid + "'," +
                        " '" + strEncryptPassword + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = strSQL + " to_date('" + System.DateTime.Now.ToShortDateString() + "','mm-dd-yyyy HH24:MI:SS'),";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = strSQL + "CONVERT(DATETIME, '" + System.DateTime.Now.ToShortDateString() + "', 110), ";
                    strSQL = strSQL + " '" + pstrFirstName + "'," +
                        " '" + pstrLastName + "'," +
                        " '" + pstrEMailID + "'," +
                        " '" + dt.Rows[0]["WORKPHONE"].ToString() + "'," +
                        " '" + dt.Rows[0]["HOMEPHONE"].ToString() + "'," +
                        " '" + pstrCRFObjectID + "'," +
                        " '" + pstrPatientID + "')";
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);
                    if (lintExecuteResult > 0)
                    {
                        strSQL = "UPDATE EPRO_PATIENT SET STATUS = '1' WHERE PATIENTID = " + pstrPatientID;
                        lintExecuteResult = objDBHelperEPRO.ExecuteNonQuery(strSQL);
                    }
                }
                objDBHelper = null;
                return true;
            }
            catch (Exception ExCreateEproUser)
            {
                AccLogHandler.LogException(pstrTrialName, ExCreateEproUser);
                return false;
            }
        }

        public bool CreateEproUser(string pstrTrialName, string pstrLoginUserid, string pstrNewLoginID, string pstrPassword, string pstrPatientID, string pstrCRFObjectID, ref string pstrEMailID, ref string pstrFirstName, ref string pstrLastName, DBHelper pobjDBHelper)
        {
            string strSQL = string.Empty;
            int lintExecuteResult = 0;
            Login objLogin = new Login();
            string strEncryptPassword = objLogin.GetEncryptedPassword(pstrTrialName, pstrPassword);
            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName);
                DBHelper objDBHelperEPRO = new DBHelper(pstrTrialName, SchemaName.EPRO);

                string strResult = string.Empty;

                strSQL = "SELECT FIRSTNAME,LASTNAME,EMAILID,SITEID,HOMEPHONE,WORKPHONE FROM EPRO_PATIENT WHERE PATIENTID = " + pstrPatientID;
                DataTable dt = objDBHelperEPRO.FillDataTable(strSQL);
                if (dt.Rows.Count == 1)
                {
                    pstrEMailID = dt.Rows[0]["EMAILID"].ToString();
                    pstrFirstName = dt.Rows[0]["FIRSTNAME"].ToString();
                    pstrLastName = dt.Rows[0]["LASTNAME"].ToString();
                    strSQL = "INSERT INTO EPRO_CTUSER (LOGINID,USERTIMESTAMP,ISACTIVE,ISDELETED,ISFIRSTLOGIN,LASTUPDATEDLOGINID,PASSWORD,PASSWORDCHANGEDATE," +
                            "FIRSTNAME,LASTNAME,EMAILID,WORKPHONENO,HOMEPHONENO,CRFOBJECTID,PATIENTID) VALUES (" +
                            " '" + pstrNewLoginID + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = strSQL + " to_date('" + System.DateTime.Now.ToShortDateString() + "','mm-dd-yyyy HH24:MI:SS'),";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = strSQL + "CONVERT(DATETIME, '" + System.DateTime.Now.ToShortDateString() + "', 110), ";
                    strSQL = strSQL + " '1'," +
                        " '0'," +
                        " '1'," +
                        " '" + pstrLoginUserid + "'," +
                        " '" + strEncryptPassword + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = strSQL + " to_date('" + System.DateTime.Now.ToShortDateString() + "','mm-dd-yyyy HH24:MI:SS'),";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = strSQL + "CONVERT(DATETIME, '" + System.DateTime.Now.ToShortDateString() + "', 110), ";
                    strSQL = strSQL + " '" + pstrFirstName + "'," +
                        " '" + pstrLastName + "'," +
                        " '" + pstrEMailID + "'," +
                        " '" + dt.Rows[0]["WORKPHONE"].ToString() + "'," +
                        " '" + dt.Rows[0]["HOMEPHONE"].ToString() + "'," +
                        " '" + pstrCRFObjectID + "'," +
                        " '" + pstrPatientID + "')";
                    lintExecuteResult = pobjDBHelper.ExecuteNonQuery(strSQL);
                    if (lintExecuteResult > 0)
                    {
                        strSQL = "UPDATE EPRO_PATIENT SET STATUS = '1' WHERE PATIENTID = " + pstrPatientID;
                        lintExecuteResult = objDBHelperEPRO.ExecuteNonQuery(strSQL);
                    }
                }
                return true;
            }
            catch (Exception ExCreateEproUser)
            {
                AccLogHandler.LogException(pstrTrialName, ExCreateEproUser);
                return false;
            }
        }
    }
}
