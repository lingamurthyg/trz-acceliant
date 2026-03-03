using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.ServiceProcess;
using System.Data.OleDb;
using System.Timers;
using System.IO;
using System.Web;
using System.Net;
using System.Net.Sockets;
using System.Configuration;
using System.Text;
using RFCOMAPIRCW;
using System.Xml;

namespace Acceliant.AcceliantFaxService
{
    public partial class FaxService : ServiceBase
    {
        const int NO_OF_MINUTES_TO_WAKE = 5;
        const int NO_OF_MINUTES_TO_WAKE_PORTAL = 5;
        const int NO_OF_MINUTES_TO_ADD_PORTAL = 4;
        System.Timers.Timer tm;
        string strFullPath = string.Empty;
        string trialNames = "";
        string trialName = "";
        string[] trials;
        int i = 0;
        int j = 0;
        int resendAttempts = 0;
        string strDBType = string.Empty;
        string strDSNName = string.Empty;
        string strDBLoginName = string.Empty;
        string strDBPassword = string.Empty;
        string strBaseConnectionString = string.Empty;
        string strTrialConnectionString = string.Empty;
        StringBuilder query = new StringBuilder();
        int notifyErrorID = 0;
        string sentDate = string.Empty;
        string returnmsg = string.Empty;
        DataSet dsTrials;
        DataSet dsFaxTrials;
        string strTrialDSNName = string.Empty;
        string strTrialDBLoginName = string.Empty;
        string strTrialDBPassword = string.Empty;
        string strTrialConnection = string.Empty;
        string strCurrentTrialName = string.Empty;
        string strFaxServer = "";
        string strAuthorizationUserId = "";
        string strAuthorizationPassword = "";
        string strFromName = "";
        string strFromNumber = "";
        bool blnCoverSheet = false;
        string strProviderName = string.Empty;
        public FaxService()
        {
            InitializeComponent();
        }

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>

        protected override void OnStart(string[] args)
        {
            try
            {
                GetTrialInfo();
                tm = new System.Timers.Timer();
                tm.Elapsed += new System.Timers.ElapsedEventHandler(Timer);
                tm.Interval = NO_OF_MINUTES_TO_WAKE * 1000;
                tm.Enabled = true;
            }
            catch (Exception exp)
            {
                fn_WriteErrorLog(exp);
            }
        }

        protected override void OnStop()
        {
        }

        private void GetTrialInfo()
        {
            try
            {
                string DEFAULTobjConnection_KEY = "defaultConnection";
                //string strDataFileName = (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location)) + "\\FaxConfig.xml";
                string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                string strWebFileName = strBasePath + "\\Web.Config";
                string strDataFileName = strBasePath + "\\Acceliant.Config";
                ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                configFileMap.ExeConfigFilename = strWebFileName;
                System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                strDBType = config.AppSettings.Settings[DEFAULTobjConnection_KEY].Value.ToString().ToUpper();
                strBaseConnectionString = config.ConnectionStrings.ConnectionStrings[strDBType].ConnectionString;
                //string strDataFileName = Server.MapPath("FaxConfig.xml");
                XmlDocument xmlConfigFile = new XmlDocument();
                xmlConfigFile.Load(strDataFileName);
                trialNames = xmlConfigFile.SelectSingleNode("configuration/notifysettings/trialnames").InnerText;
                resendAttempts = Convert.ToInt32(xmlConfigFile.SelectSingleNode("configuration/notifysettings/attempts").InnerText);
                strFaxServer = xmlConfigFile.SelectSingleNode("configuration/rightfaxserversettings/faxserver").InnerText;
                strAuthorizationUserId = xmlConfigFile.SelectSingleNode("configuration/rightfaxserversettings/authorizationuserid").InnerText;
                strAuthorizationPassword = xmlConfigFile.SelectSingleNode("configuration/rightfaxserversettings/authorizationpassword").InnerText;
                strFromName = xmlConfigFile.SelectSingleNode("configuration/rightfaxserversettings/fromname").InnerText;
                strFromNumber = xmlConfigFile.SelectSingleNode("configuration/rightfaxserversettings/fromfaxnumber").InnerText;
                blnCoverSheet = Convert.ToBoolean(xmlConfigFile.SelectSingleNode("configuration/rightfaxserversettings/hascoversheet").InnerText);
                strDataFileName = null;
                switch (strDBType)
                {
                    case "ORACLE":
                        strProviderName = "Provider=OraOLEDB.Oracle;";
                        break;
                    case "SQLSERVER":
                        strProviderName = "Provider=SQLOLEDB;";
                        break;
                }
                GetTrialAccessInfo();
            }
            catch (System.Exception e)
            {
                fn_WriteErrorLog(e);
            }
        }


        private void GetTrialAccessInfo()
        {
            StringBuilder trialList = new StringBuilder();
            try
            {
                query.Length = 0;
                query.Append("SELECT CTDBDETAILS.TRIALID, CTTRIALS.TRIALNAME, CTDBDETAILS.KEYNAME, ");
                query.Append("CASE WHEN UPPER(CTDBDETAILS.KEYNAME)='DBPWD' THEN  ");
                if (strDBType == "ORACLE")
                {
                    query.Append("retpwd");
                }
                else if (strDBType == "SQLSERVER")
                {
                    query.Append("dbo.retpwd");
                }
                query.Append("(CTDBDETAILS.KEYVALUE,'56Bitkey') ");
                query.Append("ELSE CTDBDETAILS.KEYVALUE END AS KEYVALUE, CTDOCMGMTSYSTEM.KEYVALUE AS DOCUMENTBASEPATH FROM CTDBDETAILS ");
                query.Append("INNER JOIN CTTRIALS ON CTDBDETAILS.TRIALID=CTTRIALS.TRIALID ");
                query.Append("INNER JOIN CTDOCMGMTSYSTEM ON CTDOCMGMTSYSTEM.TRIALID=CTTRIALS.TRIALID ");
                if (trialNames.ToUpper() != "ALL")
                {
                    trials = trialNames.Split(';');
                    for (i = 0; i < trials.Length; i++)
                    {
                        trialName = trials[i].ToString().ToUpper().Trim();
                        trialList.Append("'" + trialName + "',");
                    }
                    trialNames = trialList.ToString();
                    trialNames = trialNames.Substring(0, trialNames.Length - 1);
                    query.Append("AND UPPER(CTTRIALS.TRIALNAME) IN(" + trialNames + ")");
                }
                OleDbConnection dconMaster = new OleDbConnection();
                OleDbCommand dcmdMaster = new OleDbCommand();
                OleDbDataAdapter dadpMaster = new OleDbDataAdapter();
                dsTrials = new DataSet();
                dsFaxTrials = new DataSet();

                dconMaster.ConnectionString = strProviderName + strBaseConnectionString;
                dcmdMaster.Connection = dconMaster;
                dcmdMaster.CommandText = query.ToString();
                dadpMaster.SelectCommand = dcmdMaster;
                dadpMaster.Fill(dsTrials);
                dsFaxTrials = dsTrials;

                dcmdMaster.Dispose();
                dconMaster.Close();
                dconMaster.Dispose();
            }
            catch (System.Runtime.InteropServices.COMException expCom)
            {
                fn_WriteErrorLog(expCom);
            }
            catch (System.Exception e)
            {
                fn_WriteErrorLog(e);
            }
        }


        private void Timer(object source, System.Timers.ElapsedEventArgs e)
        {
            tm.Enabled = false;
            try
            {
                if (dsTrials.Tables.Count > 0)
                {
                    GetBulkFaxDetailFromDataBase();
                }
            }
            catch (Exception exp)
            {
                fn_WriteErrorLog(exp);
            }
            tm.Interval = NO_OF_MINUTES_TO_WAKE * 60000;
            tm.Enabled = true;
        }

        #region "User Defined Functions"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetBulkFaxDetailFromDataBase
        Description : This method is used to get bulk fax information which is created through fax service 
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private string GetDBConnectionString(string strUserID, string strPWD)
        {
            try
            {
                string strTempConnectionString = string.Empty;
                string[] arrConnectionString = strBaseConnectionString.Split(';');
                foreach (string strTemp in arrConnectionString)
                {
                    if (strTemp.ToUpper().IndexOf("DATA SOURCE") > -1)
                        strTempConnectionString += strTemp + ";";

                    switch (strDBType)
                    {
                        case "ORACLE":
                            if (strTemp.ToUpper().IndexOf("PASSWORD") > -1)
                                strTempConnectionString += "Password=" + strPWD + ";";

                            if (strTemp.ToUpper().IndexOf("USER ID") > -1)
                                strTempConnectionString += "User ID=" + strUserID + ";";

                            break;

                        case "SQLSERVER":
                            if (strTemp.ToUpper().IndexOf("PASSWORD") > -1)
                                strTempConnectionString += "Password=" + strPWD + ";";

                            if (strTemp.ToUpper().IndexOf("USER ID") > -1)
                                strTempConnectionString += "User ID=" + strUserID + ";";

                            if (strTemp.ToUpper().IndexOf("INITIAL CATALOG") > -1)
                                strTempConnectionString += "Initial Catalog=" + strUserID + ";";
                            break;

                        default:
                            break;
                    }
                }
                strTempConnectionString = strProviderName + strTempConnectionString;
                return strTempConnectionString;
            }
            catch (Exception objEx) { throw objEx; }
        }
        private void GetBulkFaxDetailFromDataBase()
        {
            try
            {
                //Get Database connection details
                string StartDate = System.DateTime.Now.ToUniversalTime().ToString("MM'/'dd'/'yyyy' 'HH':'mm':'ss");
                //string strConnection = string.Empty;
                string strSQL = string.Empty;
                string lstrBasePath = string.Empty;

                strFullPath = "";
                for (i = 0; i < dsFaxTrials.Tables[0].Rows.Count; i += 3)
                {
                    #region "Trial Access Info"
                    if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["KEYNAME"]).ToUpper() == "DBNAME")
                        strTrialDSNName = Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["KEYVALUE"]);
                    else if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 1]["KEYNAME"]).ToUpper() == "DBNAME")
                        strTrialDSNName = Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 1]["KEYVALUE"]);
                    else if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 2]["KEYNAME"]).ToUpper() == "DBNAME")
                        strTrialDSNName = Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 2]["KEYVALUE"]);
                    if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["KEYNAME"]).ToUpper() == "DBLOGINID")
                        strTrialDBLoginName = Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["KEYVALUE"]);
                    else if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 1]["KEYNAME"]).ToUpper() == "DBLOGINID")
                        strTrialDBLoginName = Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 1]["KEYVALUE"]);
                    else if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 2]["KEYNAME"]).ToUpper() == "DBLOGINID")
                        strTrialDBLoginName = Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 2]["KEYVALUE"]);
                    if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["KEYNAME"]).ToUpper() == "DBPWD")
                        strTrialDBPassword = Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["KEYVALUE"]);
                    else if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 1]["KEYNAME"]).ToUpper() == "DBPWD")
                        strTrialDBPassword = Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 1]["KEYVALUE"]);
                    else if (Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 2]["KEYNAME"]).ToUpper() == "DBPWD")
                        strTrialDBPassword = Convert.ToString(dsFaxTrials.Tables[0].Rows[i + 2]["KEYVALUE"]);
                    strCurrentTrialName = Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["TRIALNAME"]);
                    lstrBasePath = Convert.ToString(dsFaxTrials.Tables[0].Rows[i]["DOCUMENTBASEPATH"]);
                    strTrialDSNName = strTrialDSNName.Trim();
                    strTrialDBLoginName = strTrialDBLoginName.Trim();
                    strTrialDBPassword = strTrialDBPassword.Trim();
                    #endregion "Trial Access Info"
                    strTrialConnectionString = GetDBConnectionString(strTrialDBLoginName, strTrialDBPassword);

                    strFullPath = lstrBasePath + strCurrentTrialName + @"\Repviews\";
                    OleDbConnection dconFax = new OleDbConnection();
                    OleDbCommand dcmdFax = new OleDbCommand();
                    OleDbDataAdapter dadpFaxDetails = new OleDbDataAdapter();
                    dconFax.ConnectionString = strTrialConnectionString;
                    dconFax.Open();
                    dcmdFax.Connection = dconFax;
                    dcmdFax.CommandType = CommandType.Text;

                    strSQL = "SELECT FAXEVENTID, FAXID, FAXSTATUS.SITEID, SITE.SITEIDENTIFIER, DOCUMENT, NOOFATTEMPTS, SENTSTATUS, ERRORMESSAGE, SENTDATE FROM FAXSTATUS ";
                    strSQL = strSQL + "INNER JOIN SITE ON FAXSTATUS.SITEID = SITE.SITEID ";
                    strSQL = strSQL + "WHERE FAXSTATUS.SENTSTATUS = 'N' AND FAXSTATUS.NOOFATTEMPTS < " + resendAttempts.ToString();
                    dcmdFax.CommandText = strSQL;

                    DataSet dsFax = new DataSet();
                    dadpFaxDetails.SelectCommand = dcmdFax;
                    dadpFaxDetails.Fill(dsFax);
                    dcmdFax.Dispose();
                    dconFax.Close();
                    dconFax.Dispose();
                    if (dsFax != null && dsFax.Tables.Count > 0)
                        SendBulkFax(dsFax.Tables[0]);
                }
            }
            catch (Exception e)
            {
                fn_WriteErrorLog(e);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SendBulkFax
        Description : This method is used to send document to fax server and to update the status and no.of attempts in to data base 
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void SendBulkFax(DataTable dtFax)
        {
            bool blnSend = false;
            string SentDate = string.Empty;
            foreach (DataRow drFax in dtFax.Rows)
            {
                if (Convert.ToString(drFax["SENTSTATUS"]) == "N" && Convert.ToString(drFax["DOCUMENT"]) != string.Empty)
                {
                    drFax["NOOFATTEMPTS"] = Convert.ToInt32(drFax["NOOFATTEMPTS"]) + 1;
                    try
                    {

                        blnSend = FaxBulkQueries(strFullPath + Convert.ToString(drFax["DOCUMENT"]), drFax["SITEIDENTIFIER"].ToString());

                        if (blnSend)
                        {
                            drFax["SENTSTATUS"] = "Y";
                        }
                        else
                        {
                            drFax["SENTSTATUS"] = "N";
                        }
                        drFax["ERRORMESSAGE"] = string.Empty;
                    }
                    catch (Exception ex)
                    {
                        drFax["ERRORMESSAGE"] = ex.Message;
                    }
                    SentDate = System.DateTime.Now.ToUniversalTime().ToString();
                    drFax["SENTDATE"] = SentDate;
                    dtFax.AcceptChanges();
                } // End of checking Fax sent status
            }
            string strUpdateSQL = string.Empty;
            string strConnection = string.Empty;

            OleDbConnection dconUpdateFax = new OleDbConnection();
            OleDbCommand dcmdUpdateFax = new OleDbCommand();
            //OleDbDataAdapter dadpFaxDetails = new OleDbDataAdapter();

            dconUpdateFax.ConnectionString = strTrialConnectionString;
            dconUpdateFax.Open();
            dcmdUpdateFax.Connection = dconUpdateFax;
            dcmdUpdateFax.CommandType = CommandType.Text;
            StringBuilder query = new StringBuilder();
            foreach (DataRow drFax in dtFax.Rows)
            {
                query.Remove(0, query.Length);
                SentDate = System.DateTime.Now.ToUniversalTime().ToString("mm'/'dd'/'yyyy' 'HH':'mm':'ss");
                query.Append("Update FAXSTATUS Set NOOFATTEMPTS = " + drFax["NOOFATTEMPTS"].ToString() + ", ");
                query.Append("SENTSTATUS = '" + drFax["SENTSTATUS"].ToString() + "', ");
                query.Append("ERRORMESSAGE = '" + drFax["ERRORMESSAGE"].ToString() + "', ");
                if (strDBType == "ORACLE")
                {
                    query.Append("SENTDATE = (SELECT SYSDATE FROM dual) ");
                }
                else if (strDBType == "SQLSERVER")
                {
                    query.Append("SENTDATE = (SELECT GETDATE()) ");
                }
                query.Append("WHERE FAXEVENTID = '" + drFax["FAXEVENTID"].ToString() + "' AND FAXID = '" + drFax["FAXID"].ToString() + "'");
                dcmdUpdateFax.CommandText = query.ToString();
                dcmdUpdateFax.ExecuteNonQuery();
            }
            dcmdUpdateFax.Dispose();
            dconUpdateFax.Close();
            dconUpdateFax.Dispose();
        }


        public bool FaxBulkQueries(string strFileName, string strSiteId)
        {
            try
            {
                //strFaxDetails = FaxNumber~SiteName~SiteCity
                bool blnSendFax = false;
                string strFaxDetails = fn_GetFaxDetails(strSiteId);

                //fn_WriteLog("After getting Fax Details " + strFaxDetails);

                if (strFaxDetails != "")
                {
                    blnSendFax = fn_SendFax(strFileName, strFaxDetails);
                }
                return blnSendFax;
            }
            catch (Exception e)
            {
                fn_WriteErrorLog(e);
                return false;

            }
        }

        private string fn_GetFaxDetails(string strSiteId)
        {
            try
            {


                string strConnection;
                string strFaxDetails = "";
                //strFaxDetails = "111111111~Test~Chennai~TN~India";
                //return strFaxDetails;

                //If DB Connection is Success
                string strSQL = "SELECT SITEFAXNO, SITENAME, SITECITY, SITESTATE, SITECOUNTRY FROM SITE WHERE SITEIDENTIFIER = '" + strSiteId + "'";

                OleDbConnection dconSiteFax = new OleDbConnection();
                OleDbCommand dcmdSiteFax = new OleDbCommand();
                OleDbDataAdapter dadpSiteFax = new OleDbDataAdapter();
                dconSiteFax.ConnectionString = strTrialConnectionString;
                dconSiteFax.Open();
                dcmdSiteFax.Connection = dconSiteFax;
                dcmdSiteFax.CommandType = CommandType.Text;

                dcmdSiteFax.CommandText = strSQL;
                DataTable ldtblSiteFax = new DataTable();
                dadpSiteFax.SelectCommand = dcmdSiteFax;
                dadpSiteFax.Fill(ldtblSiteFax);
                dcmdSiteFax.Dispose();
                dconSiteFax.Close();
                dconSiteFax.Dispose();
                if(ldtblSiteFax.Rows.Count>0)
                {
                    strFaxDetails = ldtblSiteFax.Rows[0]["SITEFAXNO"].ToString() + "~" + ldtblSiteFax.Rows[0]["SITENAME"].ToString() + "~" + ldtblSiteFax.Rows[0]["SITECITY"].ToString() + "~" + ldtblSiteFax.Rows[0]["SITESTATE"].ToString() + "~" + ldtblSiteFax.Rows[0]["SITECOUNTRY"].ToString();
                }
                return strFaxDetails;
            }
            catch (Exception e)
            {
                fn_WriteErrorLog(e);
                return "";
            }
        }

        private bool fn_SendFax(string strFileName, string strFaxDetails)
        {
            try
            {
                string[] arrFaxDetails = strFaxDetails.Split('~');
                FaxServerClass objFaxServer = new FaxServerClass();
                objFaxServer.ServerName = strFaxServer;
                objFaxServer.UseNTAuthentication = RFCOMAPIRCW.BoolType.False;
                objFaxServer.AuthorizationUserID = strAuthorizationUserId;
                objFaxServer.AuthorizationUserPassword = strAuthorizationPassword;
                objFaxServer.Protocol = RFCOMAPIRCW.CommunicationProtocolType.cpTCPIP;
                objFaxServer.OpenServer();

                RFCOMAPIRCW.Fax objFax = (RFCOMAPIRCW.Fax)objFaxServer.get_CreateObject(RFCOMAPIRCW.CreateObjectType.coFax);

                if (blnCoverSheet)
                {
                    objFax.HasCoversheet = RFCOMAPIRCW.BoolType.True;
                }
                else
                {
                    objFax.HasCoversheet = RFCOMAPIRCW.BoolType.False;
                }
                objFax.ToName = arrFaxDetails[1].ToString();
                objFax.ToFaxNumber = arrFaxDetails[0].ToString();
                objFax.ToVoiceNumber = "";
                objFax.ToCompany = arrFaxDetails[1].ToString();
                objFax.ToCityState = arrFaxDetails[2].ToString() + ", " + arrFaxDetails[2].ToString();
                objFax.FromFaxNumber = strFromNumber;
                objFax.FromName = strFromName;
                objFax.Attachments.Add(strFileName, RFCOMAPIRCW.BoolType.False);
                objFax.Send();

                objFaxServer.CloseServer();
                return true;
            }
            catch (Exception e)
            {
                fn_WriteErrorLog(e);
                return false;
            }
        }
        private void fn_WriteErrorLog(Exception objException)
        {
            string strFileName = @"C:\AcceliantFaxErrorLog.txt";

            if (!File.Exists(strFileName))
            {
                FileStream objFS = new FileStream(strFileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                objFS.Close();
            }
            StreamWriter objStrmWriter = new StreamWriter(strFileName, true);
            objStrmWriter.WriteLine("Source		: " + objException.Source.ToString().Trim());
            objStrmWriter.WriteLine("Method		: " + objException.TargetSite.Name.ToString());
            objStrmWriter.WriteLine("Date		: " + DateTime.Now.ToLongTimeString());
            objStrmWriter.WriteLine("Time		: " + DateTime.Now.ToShortDateString());
            objStrmWriter.WriteLine("Error		: " + objException.Message.ToString().Trim());
            objStrmWriter.WriteLine("Stack Trace	: " + objException.StackTrace.ToString().Trim());
            objStrmWriter.WriteLine("^^-------------------------------------------------------------------^^");
            objStrmWriter.Flush();
            objStrmWriter.Close();
        }

        private void fn_WriteLog(string strMessage)
        {
            string strPath = System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Remove(System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - (System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().LastIndexOf("/")), System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().Length - System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString().LastIndexOf("/"));
            strPath = strPath.Remove(0, 8).ToString(); ;
            string strFileName = @"C:\AcceliantFaxLog.txt";
            if (!File.Exists(strFileName))
            {
                FileStream objFS = new FileStream(strFileName, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                objFS.Close();
            }
            StreamWriter objStrmWriter = new StreamWriter(strFileName, true);
            objStrmWriter.WriteLine("Log		: " + strMessage);
            objStrmWriter.WriteLine("^^-------------------------------------------------------------------^^");
            objStrmWriter.Flush();
            objStrmWriter.Close();
        }
        #endregion "User Defined Functions"
    }
}
