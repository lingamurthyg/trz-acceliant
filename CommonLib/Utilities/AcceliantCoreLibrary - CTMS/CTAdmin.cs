/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Usercs
Type : User Interface 
Description : This class is used to get and set User related activities
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
0.01        27-Sep-2012     GOWRISHANKAR S      ReplaceLocalizedText method added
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
    public class CTAdmin
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAttribDetails
        Description : To Get Attribute details
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrTableName, pstrKeyName
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetAttribDetails(string pstrTrialName, string pstrTableName, string pstrKeyName)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            string strSQL = string.Empty;
            try
            {

                if (Configuration.DefaultConnection.ToUpper() == "ORACLE")
                {
                    strSQL = "SELECT CASE B.KEYNAME WHEN 'DBPwd' THEN TRIM(RETPWD(B.KEYVALUE,'56Bitkey')) ELSE B.KEYVALUE END as KEYVALUE FROM CTTRIALS A, " + pstrTableName + " B " +
                                " WHERE B.KEYNAME = '" + pstrKeyName + "' AND A.TRIALNAME = '" + pstrTrialName + "' " +
                                " AND A.TRIALID = B.TRIALID ";
                }
                else
                {
                    strSQL = "SELECT CASE B.KEYNAME WHEN 'DBPwd' THEN RTRIM(dbo.RETPWD(B.KEYVALUE,'56Bitkey')) ELSE B.KEYVALUE END as KEYVALUE FROM CTTRIALS A,  " + pstrTableName + "  B " +
                                " WHERE B.KEYNAME = '" + pstrKeyName + "' AND A.TRIALNAME = '" + pstrTrialName + "' " +
                                " AND A.TRIALID = B.TRIALID ";
                }
                return Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception exGetAttribDetails)
            {
                AccLogHandler.LogException(pstrTrialName, exGetAttribDetails);
                return null;
            }
            finally
            {
                objDBHelper = null;
            }
        }

        /*
        -----------------------------------------------------------------------------
        Function Name : GetAllTrialNames() 
        Description   : Gets the list of All Trial Names
        Author        : Gowrishankar S
        Arguments     : N/A
        Returns       : string
        -----------------------------------------------------------------------------
        */
        public string GetAllTrialNames()
        {
            string lstrSelectQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            string lstrTrials = string.Empty;
            try
            {
                //Added Where Condition for selecting only the Active Trials,bvelu, June 16,2014.
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,A.TRIALNAME || ',')).EXTRACT('//text()').GetClobVal() TRIALNAME FROM CTTRIALS A WHERE STATUS = 'P'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(A.[TRIALNAME] AS nvarchar) FROM CTTRIALS A  WHERE STATUS = 'P' FOR XML PATH('')),2,200000) AS SingleCol";
                lstrTrials = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrTrials = lstrTrials.Trim().TrimEnd(',');
                return lstrTrials; 
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage("", ex.Message.ToString());
                return lstrTrials;
            }
        }

        /*
      -----------------------------------------------------------------------------
      Function Name : GetTrialID
      Description   : Gets the Trial id for a trial by passing the trial name
      Author        : R.SaravanaPerumal
      Arguments     : Trial Name
      Returns       : Trial ID
      -----------------------------------------------------------------------------
      */
        public int GetTrialID(string pstrTrialName)
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                strQuery = "SELECT TRIALID FROM CTTRIALS WHERE UPPER(TRIALNAME) = UPPER('" + pstrTrialName + "')";
                return Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(pstrTrialName, exTrialID);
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

        #region Get the Trial Type
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialType
        Description   : Method is used to get the trial type
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public string GetTrialType(string pstrTrialName)
        {
            int intTrialID = -1;
            DBHelper objDBHelper = null;
            CTAdmin objCTAdmin = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                objCTAdmin = new CTAdmin();
                intTrialID = objCTAdmin.GetTrialID(pstrTrialName);
                string strQuery = "SELECT KEYVALUE FROM CTTRIALTERMS WHERE UPPER(KEYNAME) = 'TRIALPAPER' AND TRIALID =" + intTrialID;
                return Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(pstrTrialName, exTrialID);
                return null;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }
        }
        #endregion

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSponsorandProtocol
        Description   : Method is used to get the trial type
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetSponsorandProtocol(string pstrTrialName, ref string pstrSonsor, ref string pstrProtocol)
        {
            DBHelper objDBHelper = null;
            string lstrQuery = string.Empty;
            DataTable ldtblSponsor = new DataTable();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery = "SELECT SPONSORNAME, PROTOCOLNO FROM TRIALS WHERE TRIALNAME = '"+pstrTrialName.Trim()+"'";
                ldtblSponsor = objDBHelper.FillDataTable(lstrQuery);
                if (ldtblSponsor.Rows.Count > 0)
                {
                    pstrSonsor = Convert.ToString(ldtblSponsor.Rows[0]["SPONSORNAME"]);
                    pstrProtocol = Convert.ToString(ldtblSponsor.Rows[0]["PROTOCOLNO"]);
                }
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(pstrTrialName, exTrialID);
            }
        }

    }
}
