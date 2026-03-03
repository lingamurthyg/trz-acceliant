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
using Acceliant.GlobalizationHandler;
using System.Xml;
using System.IO;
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
            StringBuilder lstrSQLQuery = new StringBuilder();           
            try
            {               
                    Login objLogin = new Login();
                    bool lblnChkTrialName = objLogin.VerifyTrialName(pstrTrialName);
                    if (Configuration.DefaultConnection.ToUpper() == "ORACLE")
                    {
                        lstrSQLQuery.Append("SELECT CASE B.KEYNAME WHEN 'DBPwd' THEN TRIM(RETPWD(B.KEYVALUE,'56Bitkey')) ELSE B.KEYVALUE END as KEYVALUE FROM CTTRIALS A, " + pstrTableName + " B ");
                        lstrSQLQuery.Append(" WHERE B.KEYNAME = '" + pstrKeyName + "'");
                        if (lblnChkTrialName)
                            lstrSQLQuery.Append(" AND A.TRIALNAME = '" + pstrTrialName + "' ");
                        else
                            lstrSQLQuery.Append(" AND A.CLIENTID = '" + pstrTrialName + "' ");
                        lstrSQLQuery.Append(" AND A.TRIALID = B.TRIALID ");
                    }
                    else
                    {
                        lstrSQLQuery.Append("SELECT CASE B.KEYNAME WHEN 'DBPwd' THEN RTRIM(dbo.RETPWD(B.KEYVALUE,'56Bitkey')) ELSE B.KEYVALUE END as KEYVALUE FROM CTTRIALS A,  " + pstrTableName + "  B ");
                        lstrSQLQuery.Append(" WHERE B.KEYNAME = '" + pstrKeyName + "'");
                        if (lblnChkTrialName)
                            lstrSQLQuery.Append(" AND A.TRIALNAME = '" + pstrTrialName + "' ");
                        else
                            lstrSQLQuery.Append(" AND A.CLIENTID = '" + pstrTrialName + "' ");
                        lstrSQLQuery.Append(" AND A.TRIALID = B.TRIALID ");
                    }               
                return Convert.ToString(objDBHelper.ExecuteScalar(Convert.ToString(lstrSQLQuery)));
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
                objDBHelper = new DBHelper();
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

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialType
        Description   : Method is used to get the trial type
        Author        : Saravana Perumal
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

        #region Get the Trial Type
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialType
        Description   : Method is used to get the trial type
        Author        : BHavya
        Arguments     : pstrTrialName
        Returns       : string
        ----------------------------------------------------------------------------------------------
        */
        public string GetTrialTypeForMobile(string pstrTrialName)
        {
            int intTrialID = -1;
            DBHelper objDBHelper = null;
            CTAdmin objCTAdmin = null;
            DataTable ldtblTrialType = new DataTable();
            string lstrSiteType = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                objCTAdmin = new CTAdmin();
                intTrialID = objCTAdmin.GetTrialID(pstrTrialName);
                string strQuery = "SELECT KEYNAME,KEYVALUE FROM CTTRIALTERMS WHERE KEYNAME IN('TRIALEDC','TRIALPAPER') AND TRIALID=" + intTrialID + "";
                ldtblTrialType = objDBHelper.FillDataTable(strQuery.ToString());
                if (Convert.ToString(ldtblTrialType.Rows[0]["KEYVALUE"]) == "Yes")
                    lstrSiteType = "EDC";
                else if (Convert.ToString(ldtblTrialType.Rows[1]["KEYVALUE"]) == "Single")
                    lstrSiteType = "PAPER";
                return lstrSiteType;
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
                objDBHelper = new DBHelper();
                lstrQuery = "SELECT SPONSORNAME, PROTOCOLNO FROM CTTRIALS WHERE TRIALNAME = '"+pstrTrialName.Trim()+"'";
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
        #region Get the Trial Details
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialDetails
        Description   : Method is used to get the trial details
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public DataTable GetTrialDetails(string pstrTrialName)
        {         
            DBHelper objDBHelper = null;
            DataTable dtblTrialDetails = new DataTable();
            try
            {
                objDBHelper = new DBHelper();
                string strQuery = "SELECT * FROM CTTRIALS WHERE TRIALNAME ='"+ pstrTrialName+"'";
                dtblTrialDetails = objDBHelper.FillDataTable(strQuery);
                return dtblTrialDetails;
            }
            catch (Exception exGetTrialDetails)
            {
                AccLogHandler.LogException(pstrTrialName, exGetTrialDetails);
                return dtblTrialDetails;
            }           
        }
        #endregion

        #region GetTrialForClient
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSponsorandProtocol
        Description   : Method is used to Get Trial and User Credentials for a cleint
        Author        : Prakash Natarajan
        Arguments     : pstrName, pstrEmailID, pstrPhoneNo,ref Status
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetTrialForClient(string pstrFirstName, string pstrLastName,string pstrJobTitle, string pstrEmailID, string pstrPhoneNo, 
                                      string pstrCountry,string pstrCompanyName, string pstrCompanySize, ref string Status)
        {
            DBHelper objDBHelper = null;
            string lstrQuery = string.Empty;
            DataTable ldtblDetails = new DataTable();
            string lstrUserID = string.Empty;
            string lstrPassword = string.Empty;
            string lstrClientCode = string.Empty;
            string lstrTrialName = string.Empty;
            string lstrID = string.Empty;
            string lstrMesssage = string.Empty;
            string lstrSubject = string.Empty;
            int lintResult = 0;
            try
            {
                if (pstrEmailID != string.Empty)
                {                   
                    objDBHelper = new DBHelper();
                    lstrQuery = "SELECT TOP 1 * FROM TRIALFORCLIENT WHERE GIVENSTATUS IS NULL";                   
                    ldtblDetails = objDBHelper.FillDataTable(lstrQuery);                  
                    if (ldtblDetails.Rows.Count > 0)
                    {
                        lstrID = Convert.ToString(ldtblDetails.Rows[0]["ID"]);
                        lstrUserID = Convert.ToString(ldtblDetails.Rows[0]["USERID"]);
                        lstrPassword = Convert.ToString(ldtblDetails.Rows[0]["PASSWORD"]);
                        lstrClientCode = Convert.ToString(ldtblDetails.Rows[0]["CLIENTCODE"]);
                        lstrTrialName = Convert.ToString(ldtblDetails.Rows[0]["TRIALNAME"]);

                        //Get Resource File Values
                        GlobalizationManager objGlobal = new GlobalizationManager();
                        XmlDocument xmlResourceConfigFile = new XmlDocument();
                        string strLanguage = string.Empty;
                        Common objCommon = new Common();
                        objCommon.GetDataFromConfig(lstrTrialName, ref xmlResourceConfigFile);
                        if (xmlResourceConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                            strLanguage = xmlResourceConfigFile.SelectSingleNode("configuration/globalization/Language").InnerText;
                        //Get Resource File Values

                        objGlobal.GetResourceLabel(strLanguage, "RES_MSG_ACCURL", ref lstrMesssage);
                        objGlobal.GetResourceLabel(strLanguage, "RES_MSG_ACCSUBJECT", ref lstrSubject);

                        //For Sending the credentials details to the client mail ID
                        SMTPNotify objSMTPNotify = new SMTPNotify();
                        string lstrSendEmailStatus = objSMTPNotify.SendSMTPNotify(pstrEmailID.Trim(), lstrMesssage.Replace("#$@", lstrUserID).Replace("$@#", lstrPassword).Replace("$#@", lstrClientCode).Replace("@$#",lstrTrialName), lstrSubject+"||");
                       // lstrSendEmailStatus = objSMTPNotify.SendSMTPNotify("Puvaneswaran.A@acceliant.com", lstrMesssage.Replace("#$@", lstrUserID).Replace("$@#", lstrPassword).Replace("$#@", lstrClientCode).Replace("@$#", lstrTrialName), lstrSubject + "||");
                        Status = lstrSendEmailStatus;
                        if (Status == "SUCCESS")
                        {
                            lstrQuery = "UPDATE TRIALFORCLIENT SET GIVENSTATUS='Y',FIRSTNAME='" + pstrFirstName + "', LASTNAME='" + pstrLastName + "',JOBTITLE='" + pstrJobTitle + "',";
                            lstrQuery = lstrQuery + "EMAILID='" + pstrEmailID + "', PHONENUMBER='" + pstrPhoneNo + "', COUNTRY='" + pstrCountry + "', COMPANYNAME='" + pstrCompanyName + "',";
                            lstrQuery = lstrQuery + "COMPANYSIZE='" + pstrCompanySize + "' WHERE ID =" + lstrID + "";
                            lintResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                        }

                    }
                }
                else
                    Status = "Email ID Should not be Empty";
            }
            catch (Exception exTrialID)
            {
               // WriteToLog(exTrialID.Message);
                AccLogHandler.LogException(string.Empty, exTrialID);
            }
        }
        #endregion GetTrialForClient
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialType
        Description   : Method is used to get the trial type
        Author        : Vasanth Manoharan
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */

        public bool GetTrialType(string pstrTrialName, ref string pstrTrialEDCStatus, ref string pstrTrialPaperStatus)
        {
            int intTrialID = -1;
            DBHelper objDBHelper = null;
            CTAdmin objCTAdmin = null;
            DataTable ldtblTrialType = new DataTable();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                objCTAdmin = new CTAdmin();
                intTrialID = objCTAdmin.GetTrialID(pstrTrialName);
                string strQuery = "SELECT KEYNAME,KEYVALUE FROM CTTRIALTERMS WHERE KEYNAME IN('TRIALEDC','TRIALPAPER') AND TRIALID=" + intTrialID + "";
                ldtblTrialType = objDBHelper.FillDataTable(strQuery.ToString());
                if (Convert.ToString(ldtblTrialType.Rows[0]["KEYVALUE"]).ToUpper() == "YES")
                    pstrTrialEDCStatus = "EDC";
                if (Convert.ToString(ldtblTrialType.Rows[1]["KEYVALUE"]).ToUpper() != "NO")
                    pstrTrialPaperStatus = "PAPER";
                return true;
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(pstrTrialName, exTrialID);
                return false;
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

        public void WriteToLog(string p_logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText(@"C:\\Service.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), p_logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
    }
}
