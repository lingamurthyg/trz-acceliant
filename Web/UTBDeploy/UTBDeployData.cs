/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTB
File Name : UTB.cs
Type : UTB Interface 
Description : 
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jun-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO;
using System.Xml;
using ICSharpCode.SharpZipLib.Zip;
using System.Text.RegularExpressions;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using Acceliant.ExpressionEvalutor;

namespace Acceliant.UTB
{
    public class UTBDeployData
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strSQL = string.Empty;
        string strClientID = string.Empty;

        string query = "";
        ArrayList m_arrLstMRXMLFileName = null;
        ArrayList m_arrLstGeneratedQueries = null;
        Dictionary<int, RuleDetails> dicRuleDetAdded = null;
        string strChangedRuleIDs = string.Empty;
        string strRuleList = string.Empty;
        //string strlogFileName = "";
        //string strVersion = "";  // Added for FLRULES1
        string strTempError = "";
        string strDeploymentType = "";

        public UTBDeployData(string pstrClientID)
        {
            strClientID = pstrClientID;
        }

        public void GetAllTrials(string pstrAccessCode,ref string pstrTrialNames)
        {
            if(pstrAccessCode==null || pstrAccessCode.Length<1)
                pstrAccessCode = "1111";

            string strCurrentStatus = string.Empty;
            DataTable dtblTrialNames = null;
            int lintTrialCount = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strSQL = "";
                strSQL = "SELECT TRIALNAME FROM CTTRIALS WHERE TRIALID IN (SELECT TRIALID FROM CTTRIALTERMS WHERE KEYNAME='ACCESSCODE' AND KEYVALUE='" + pstrAccessCode + "') and ClientID=" + strClientID;                                
                dtblTrialNames = new DataTable();
                dtblTrialNames = objDBHelper.FillDataTable(strSQL.ToString());

                for (int i = 0; i < dtblTrialNames.Rows.Count; i++)
                {
                    string strTrialName = dtblTrialNames.Rows[i]["TRIALNAME"].ToString();
                    
                    pstrTrialNames = pstrTrialNames + strTrialName + ",";
                    strSQL = "";
                    strSQL = "SELECT count(*) FROM TRIALS WHERE TRIALNAME = '" + strTrialName + "'";
                    try
                    {
                        objDBHelper = new DBHelper(strTrialName);
                        lintTrialCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));
                        if (lintTrialCount > 0)
                        {
                            strCurrentStatus = strCurrentStatus + "PRES" + ",";
                        }
                        else
                        {
                            strCurrentStatus = strCurrentStatus + "ABS" + ",";
                        }
                    }
                    catch
                    {
                        strCurrentStatus = strCurrentStatus + "ABS" + ",";
                    }
                }
                pstrTrialNames = "SUCCESS," + pstrTrialNames + "<**>," + strCurrentStatus + "|$~$|";
            }
            catch (Exception ExGetAllTrials)
            {
                pstrTrialNames = "Trial Names retrieval error,|$~$|";
                AccLogHandler.LogException("", ExGetAllTrials);                
            }
            finally
            {
                if (dtblTrialNames != null)
                    dtblTrialNames.Dispose();
            }
        }
        public bool LogOutSession(string pstrLoginID, string pstrSessionID, string pstrTrialName,ref string strOutput)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            bool blnreturn = false;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                strSQL = "";
                strSQL = "DELETE FROM SESSIONINFO WHERE LOGINID = '" + pstrLoginID + "' AND SESSIONID='" + pstrSessionID + "' AND CLIENTID=" + strClientID;
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, "Session", "N/A", "User Logged Out", QueueName.LogQueue);
                blnreturn = true;
                strOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExLogOutSession)
            {
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Session", "N/A", "Failed while logging out", QueueName.LogQueue);
                blnreturn = false;
                strOutput = "Loggin out of the current session was not successfull.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExLogOutSession);
            }
            finally
            {
            }
            return blnreturn;
        }
        public void IsTrialActive(string pstrTrialName, string pstrLoginID, ref string pstrTrialStatus)
        {
            bool blnSiteActive = false;
            DataTable dtblSites = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                Site objSite = new Site();
                dtblSites = new DataTable();
                dtblSites = objSite.GetAllSites(pstrTrialName);
                for (int isites = 0; isites < dtblSites.Rows.Count; isites++)
                {
                    if (dtblSites.Rows[isites]["STATUS"].ToString() != "OPEN")
                    {
                        blnSiteActive = true;
                    }
                }
                if (blnSiteActive == true)
                {
                    pstrTrialStatus = "SUCCESS,ACTIVE,|$~$|";
                }
                else
                {
                    pstrTrialStatus = "SUCCESS,OPEN,|$~$|";
                }
            }
            catch (Exception ExIsTrialActive)
            {
                pstrTrialStatus = "FAILURE,TrialName is Missing,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExIsTrialActive);
            }
            finally
            {
                if (dtblSites != null)
                    dtblSites.Dispose();
            }
        }
        public void GetTrialID(string pstrTrialName, ref string pTrialID)
        {
            try
            {
                strSQL = "";
                strSQL = "SELECT TRIALID FROM CTTRIALS WHERE TRIALNAME='" + pstrTrialName + "'";
                DBHelper objDBHelper = new DBHelper();
                pTrialID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetTrialID)
            {
                pTrialID = ",|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetTrialID);
            }
            finally
            {
            }
        }
        public void GetTrialTerms(string pstrTrialName, string pstrTrialID, ref string pstrTrialTerms)
        {
            string[] strTermListName = new string[7];
            DataTable dtblTermsName = null;
            try
            {
                strTermListName[0] = "Trial";
                strTermListName[1] = "Subject";
                strTermListName[2] = "Investigator";
                strTermListName[3] = "Protocol";
                strTermListName[4] = "Clinical";
                strTermListName[5] = "TRIALEDC";
                strTermListName[6] = "TRIALPAPER";
                DBHelper objDBHelper = new DBHelper();
                dtblTermsName = new DataTable();
                foreach (string strTermListNames in strTermListName)
                {
                    strSQL = "";
                    strSQL = "SELECT KEYVALUE FROM CTTRIALTERMS WHERE KEYNAME='" + strTermListNames + "' AND TRIALID='" + pstrTrialID + "'";
                    dtblTermsName = objDBHelper.FillDataTable(strSQL.ToString());
                    pstrTrialTerms = pstrTrialTerms + dtblTermsName.Rows[0]["KEYVALUE"].ToString() + ",";
                }
                pstrTrialTerms = "SUCCESS," + pstrTrialTerms + "|$~$|";
            }
            catch (Exception ExGetTrialTerms)
            {
                pstrTrialTerms = "TrialTerms retrieval not successfull,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetTrialTerms);
            }
            finally
            {
                if (dtblTermsName != null)
                    dtblTermsName.Dispose();
            }
        }
        public void GetTrialTools(string pstrTrialName, string pstrTrialID, ref string pstrTrialTerms)
        {
            string[] strTermListName = new string[6];
            DataTable dtblTermsName = null;
            try
            {
                strTermListName[0] = "Protocol";
                strTermListName[1] = "Messages";
                strTermListName[2] = "News";
                strTermListName[3] = "Calender";
                strTermListName[4] = "Forum";
                strTermListName[5] = "Tasks";
                DBHelper objDBHelper = new DBHelper();
                dtblTermsName = new DataTable();
                foreach (string strTermListNames in strTermListName)
                {
                    strSQL = "";
                    strSQL = "SELECT KEYVALUE FROM CTTRIALTOOLS WHERE KEYNAME='" + strTermListNames + "' AND TRIALID='" + pstrTrialID + "'";
                    dtblTermsName = objDBHelper.FillDataTable(strSQL.ToString());
                    pstrTrialTerms = pstrTrialTerms + dtblTermsName.Rows[0]["KEYVALUE"].ToString() + ",";
                }
                pstrTrialTerms = "SUCCESS," + pstrTrialTerms + "|$~$|";
            }
            catch (Exception ExGetTrialTools)
            {
                pstrTrialTerms = "TrialTools retrieval not successfull,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetTrialTools);
            }
            finally
            {
                if (dtblTermsName != null)
                    dtblTermsName.Dispose();
            }
        }
        public bool UpdateTrialTerms(string pstrTrialName, string pstrTrialID, string pstrTrialTerms, string pstrTrialTermsNames, ref string pstrOutput)
        {
            string[] strarrTerms = null;
            string[] strarrTermNames = null;
            DBHelper objDBHelperAdmin = null;
            IDbConnection dconUpdateAdmin = null;
            IDbTransaction dtrUpdateAdmin = null;
            bool blnresult = false;
            try
            {
                strarrTerms = pstrTrialTerms.Split(',');
                strarrTermNames = pstrTrialTermsNames.Split(',');
                objDBHelperAdmin = new DBHelper();
                dconUpdateAdmin = objDBHelperAdmin.GetConnObject();
                dtrUpdateAdmin = dconUpdateAdmin.BeginTransaction();

                for (int iTerms = 0; iTerms <= 6; iTerms++)
                {
                    strSQL = "";
                    strSQL = "UPDATE CTTRIALTERMS SET KEYVALUE='" + strarrTerms[iTerms] + "' WHERE KEYNAME='" + strarrTermNames[iTerms] + "' AND TRIALID='" + pstrTrialID + "'";
                    int intResult = objDBHelperAdmin.ExecuteNonQuery(strSQL.ToString(), dtrUpdateAdmin);
                }
                blnresult = true;
                dtrUpdateAdmin.Commit();
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateTrialTerms)
            {
                blnresult = false;
                pstrOutput = "Trial Terms Updation Error,|$~$|";
                if (dtrUpdateAdmin != null)
                    dtrUpdateAdmin.Dispose();
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialTerms);
            }
            finally
            {
                if (objDBHelperAdmin != null)
                    objDBHelperAdmin.GetConnObject().Close();
                objDBHelperAdmin = null;
            }
            return blnresult;
        }
        public bool UpdateTrialTools(string pstrTrialName, string pstrTrialID, string pstrrTrialTools, string pstrTrialTermsNames, ref string pstrOutput)
        {
            string[] strarrTools = null;
            string[] strarrTermNames = null;
            DBHelper objDBHelperAdmin = null;
            IDbConnection dconUpdateAdmin = null;
            IDbTransaction dtrUpdateAdmin = null;
            bool blnresult = false;
            try
            {
                strarrTools = pstrrTrialTools.Split(',');
                strarrTermNames = pstrTrialTermsNames.Split(',');
                objDBHelperAdmin = new DBHelper();
                dconUpdateAdmin = objDBHelperAdmin.GetConnObject();
                dtrUpdateAdmin = dconUpdateAdmin.BeginTransaction();

                for (int iTerms = 0; iTerms <= 5; iTerms++)
                {
                    strSQL = "";
                    strSQL = "UPDATE CTTRIALTOOLS SET KEYVALUE='" + strarrTools[iTerms] + "' WHERE KEYNAME='" + strarrTermNames[iTerms] + "' AND TRIALID='" + pstrTrialID + "'";
                    int intResult = objDBHelperAdmin.ExecuteNonQuery(strSQL.ToString(), dtrUpdateAdmin);
                }
                blnresult = true;
                dtrUpdateAdmin.Commit();
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateTrialTools)
            {
                blnresult = false;
                pstrOutput = "Trial Tools Updation error,|$~$|";
                if (dtrUpdateAdmin != null)
                    dtrUpdateAdmin.Dispose();
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialTools);
            }
            finally
            {
                if (objDBHelperAdmin != null)
                    objDBHelperAdmin.GetConnObject().Close();
                objDBHelperAdmin = null;
            }
            return blnresult;
        }
        public void GetQueryWorkFlow(string pstrTrialName, ref string pstrStatus)
        {
            DataTable dtblQueryList = null;
            try
            {
                strSQL = "";
                strSQL = "SELECT DISTINCT STATUSID, TRIALTYPE, STATUSNAME, ISCHECKED FROM QUERYWORKFLOW ORDER BY STATUSID ASC";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblQueryList = new DataTable();
                dtblQueryList = objDBHelper.FillDataTable(strSQL.ToString());

                for (int i = 0; i < dtblQueryList.Rows.Count; i++)
                {
                    pstrStatus = pstrStatus + dtblQueryList.Rows[i]["ISCHECKED"].ToString() + ",";
                }
                pstrStatus = "SUCCESS," + pstrStatus.TrimEnd(',') + "|$~$|";
            }
            catch (Exception ExGetQueryWorkFlow)
            {
                pstrStatus = "This is a new trial. Don't forget to update your trial database by \n\r selecting Register New Trial next time,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetQueryWorkFlow);
            }
            finally
            {
                if (dtblQueryList != null)
                    dtblQueryList.Dispose();
            }
        }
        public bool UpdateQueryWorkFlow(string pstrTrialName, string pstrStaus,ref string pstrOutput)
        {
            string[] strarrStatus = null;
            string[] strarrQryStatus = null;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = false;
            try
            {
                strarrStatus = pstrStaus.Split('^');
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                for (int i = 0; i < strarrStatus.Length; i++)
                {
                    strarrQryStatus = strarrStatus[i].Split('~');
                    strSQL = "";
                    strSQL = "UPDATE QUERYWORKFLOW SET ISCHECKED='" + strarrQryStatus[2] + "' WHERE STATUSNAME ='" + strarrQryStatus[1] + "' AND TRIALTYPE='" + strarrQryStatus[0] + "'";
                    int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                }
                blnResult = true;
                dtrUpdate.Commit();
                pstrOutput = "SUCCESS,|$~$|";

            }
            catch (Exception ExUpdateQueryWorkFlow)
            {
                dtrUpdate.Rollback();
                blnResult = false;
                pstrOutput = "QueryWorkFlow Error.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateQueryWorkFlow);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public void GetLoggedInStatus(string pstrTrialName, string pstrLoginID, ref string pstrStatus)
        {
            DataTable dtblStatus = null;
            try
            {
                strSQL = string.Format("SELECT LOGINID FROM SESSIONINFO WHERE CLIENTID={2} and LOGINID in (SELECT LoginID FROM CTTRIALUSERS where trialid in (select trialid from CTTRIALS where trialname='{0}' and LoginID!='{1}'))", pstrTrialName, pstrLoginID, strClientID);

                DBHelper objDBHelper = new DBHelper();
                dtblStatus = new DataTable();
                dtblStatus = objDBHelper.FillDataTable(strSQL.ToString());
                if (dtblStatus.Rows.Count > 0)
                {
                    pstrStatus = "Yes|$~$|";
                }
                else
                {
                    pstrStatus = "No|$~$|";
                }
            }
            catch (Exception ExGetQueryWorkFlow)
            {
                pstrStatus = "FAILED,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetQueryWorkFlow);
            }
            finally
            {
                if (dtblStatus != null)
                    dtblStatus.Dispose();
            }
        }
        public bool DeleteDictionaryData(string pstrTrialName,ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "DELETE FROM DATADICTIONARY";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExDeleteDictionaryData)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Data Dictionary deletion.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExDeleteDictionaryData);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool DeleteCodingJobs(string pstrTrialName, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "DELETE FROM CODEDTERMS";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExDeleteCodingJobs)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Coding Jobs deletion.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExDeleteCodingJobs);
            }
            finally
            {
            }
            return blnResult;
        }
        public void GetDeployedFormDetails(string pstrTrialName, string pstrFormType, ref string pstrStatus, ref string strOutput)
        {
            DataTable dtblForm = null;
            try
            {
                strSQL = "";
                strSQL = "SELECT FORMTYPE,VERSIONID,DEPLOYMENTDATE,LOGINID,PROTOCOLNO,PROTOCOLVERSIONNO,PROTOCOLDATE FROM DEPLOYEDFORMDTLS WHERE FORMTYPE ='" + pstrFormType + "'";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblForm = new DataTable();
                dtblForm = objDBHelper.FillDataTable(strSQL.ToString());

                for (int i = 0; i < dtblForm.Rows.Count; i++)
                {
                    pstrStatus = dtblForm.Rows[i]["FORMTYPE"].ToString() + "," + dtblForm.Rows[i]["VERSIONID"].ToString() + "," + dtblForm.Rows[i]["DEPLOYMENTDATE"].ToString() + "," + dtblForm.Rows[i]["LOGINID"].ToString() + "," + dtblForm.Rows[i]["PROTOCOLNO"].ToString() + "," + dtblForm.Rows[i]["PROTOCOLVERSIONNO"].ToString() + "," + dtblForm.Rows[i]["PROTOCOLDATE"].ToString() + ",|$~$|";
                }
                if (pstrStatus == "")
                {
                    strOutput = "FAILURE,RECORD DOES NOT EXISTS,|$~$|";
                }
            }
            catch (Exception ExGetDeployedFormDetails)
            {
                strOutput = "Invalid SessionID. Re Login.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetDeployedFormDetails);
            }
            finally
            {
                if (dtblForm != null)
                    dtblForm.Dispose();
            }
        }
        public void GetAllTableNames(string pstrTrialName, ref string pstrStatus)
        {
            DataTable dtblTableNames = null;
            try
            {
                strSQL = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT TABLE_NAME FROM USER_TABLES WHERE TABLE_NAME LIKE 'CRF\\_%' escape '\\'";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "SELECT NAME AS TABLE_NAME FROM SYSOBJECTS WHERE NAME LIKE 'CRF[_]%'";
                }
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblTableNames = new DataTable();
                dtblTableNames = objDBHelper.FillDataTable(strSQL.ToString());

                for (int i = 0; i < dtblTableNames.Rows.Count; i++)
                {
                    pstrStatus = pstrStatus + dtblTableNames.Rows[i]["TABLE_NAME"].ToString() + ",";
                }
                pstrStatus = pstrStatus + "|$~$|";
            }
            catch (Exception ExGetAllTableNames)
            {
                pstrStatus = "Table Names retrieval not successfull,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetAllTableNames);
            }
            finally
            {
                if (dtblTableNames != null)
                    dtblTableNames.Dispose();
            }
        }
        public void GetTrialInfo(string pstrTrialName, string pstrLoginID, ref string pstrTrialInfo)
        {
            string strTrialInfo = string.Empty;
            DataTable dtblTrialInfo = null;
            try
            {
                strSQL = "";
                strSQL = "SELECT TRIALNAME, DRUGNAME,STARTDATE,PLANNEDCOMPLETIONDATE,PLANNEDNOPATIENTS,PLANNEDNOSITES, SPONSORNAME, ";
                strSQL += " PHASENO, PROTOCOLNO,PROTOCOLDATE,STATUS,PROTOCOLVERNO FROM CTTRIALS WHERE TRIALNAME='" + pstrTrialName + "'";
                DBHelper objDBHelper = new DBHelper();
                dtblTrialInfo = new DataTable();
                dtblTrialInfo = objDBHelper.FillDataTable(strSQL.ToString());
                for (int itrialinfo = 0; itrialinfo < dtblTrialInfo.Rows.Count; itrialinfo++)
                {
                    strTrialInfo = dtblTrialInfo.Rows[itrialinfo]["TRIALNAME"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["DRUGNAME"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["STARTDATE"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["PLANNEDCOMPLETIONDATE"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["PLANNEDNOPATIENTS"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["PLANNEDNOSITES"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["SPONSORNAME"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["PHASENO"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["PROTOCOLNO"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["PROTOCOLDATE"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["STATUS"].ToString() + "," + dtblTrialInfo.Rows[itrialinfo]["PROTOCOLVERNO"].ToString();
                }

                strSQL = "";
                strSQL = "SELECT COUNT(LOGINID) FROM CTUSER WHERE ROLEID IN (SELECT ROLEID FROM CTROLE WHERE ROLENAME='Super User') AND LOGINID='" + pstrLoginID + "' and ClientID=" + strClientID;
                int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));
                pstrTrialInfo = "SUCCESS,"+strTrialInfo + "," + intCount + "|$~$|";
            }
            catch (Exception ExGetTrialInfo)
            {
                pstrTrialInfo = "FAILED, This is a new trial. Don't forget to update your trial database by \n\r selecting Register New Trial next time,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetTrialInfo);
            }
            finally
            {
                if (dtblTrialInfo != null)
                    dtblTrialInfo.Dispose();
            }
        }
        public bool UpdateHiddenSection(string pstrTrialName, int pintRuleID, int pintSectionID, int pintVisitID, int pintVersionID,ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO CSHIDDENSECTIONS(RULEID,SECTIONID,VISITID,VERSIONID) VALUES (";
                strSQL += "'" + pintRuleID + "',";
                strSQL += "'" + pintSectionID + "',";
                strSQL += "'" + pintVisitID + "',";
                strSQL += "'" + pintVersionID + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateHiddenSection)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Hidden Section updation failed.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateHiddenSection);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool UpdateSourceFields(string pstrTrialName, int pintRuleID, int pintFieldID, int pintSectionID, int pintVisitID, int pintVersionID, ref string pstrOutput)
        {
            bool blnResult = false;
            int intReturnValue = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;            
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);                
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                intReturnValue = PopulateCSSourceFieldsDetails(pstrTrialName, pintVersionID, objDBHelper, dtrUpdate);
                if (intReturnValue > 0)
                {
                    pstrOutput = "Deployment Error - Source Field failed.,|$~$|";
                    blnResult = false;
                }
                intReturnValue = ExecuteQueriesFromList(pstrTrialName, objDBHelper, dtrUpdate);
                if (intReturnValue > 0)
                {
                    pstrOutput = strTempError + "\n\nDeployment Error - Source Field failed.,|$~$|";
                    blnResult = false;
                }
                m_arrLstGeneratedQueries.Clear();
                intReturnValue = 0;
                dtrUpdate.Commit();
                if (intReturnValue == 0)
                {
                    blnResult = true;
                    pstrOutput = "SUCCESS,|$~$|";
                }
            }
            catch (Exception ExUpdateSourceFields)
            {
                blnResult = false;
                intReturnValue = 1;
                dtrUpdate.Rollback();
                pstrOutput = "Deployment Error - Source Field failed.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateSourceFields);
            }
            finally
            {
                if (intReturnValue == 1)
                    dtrUpdate.Rollback();
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public bool ActivateRetireRules(string pstrTrialName, string pstrRuleName, string pstrFlag, int pintVersionID, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "UPDATE RULEDETAILS SET ISRULERETIRED = '" + pstrFlag + "' WHERE RULENAME='" + pstrRuleName + "' AND VERSIONID='"+pintVersionID+"'";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExActivateRetireRules)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Rules failed.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExActivateRetireRules);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool UpdateCSRules(string pstrTrialName, int pintRuleID, string pstrRuleName, string pstrRuleText, int pintSectionID, int pintVisitID, int pintVersionID, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO CSRULES(RULEID,RULENAME,RULETEXT,SECTIONID,VISITID,VERSIONID) VALUES (";
                strSQL += "'" + pintRuleID + "',";
                strSQL += "'" + pstrRuleName + "',";
                strSQL += "'" + pstrRuleText + "',";
                strSQL += "'" + pintSectionID + "',";
                strSQL += "'" + pintVisitID + "',";
                strSQL += "'" + pintVersionID + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateCSRules)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - CSRules failed.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateCSRules);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool DeleteGroupSliderDetails(string pstrTrialName, ref string pstrOutput)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconDelete = null;
            IDbTransaction dtrDelete = null;
            bool blnResult = false;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconDelete = objDBHelper.GetConnObject();
                dtrDelete = dconDelete.BeginTransaction();

                strSQL = "";
                strSQL = "DELETE FROM GROUPSLIDERDETAILS";
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);
                blnResult = true;
                dtrDelete.Commit();
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExDeleteCSRules)
            {
                dtrDelete.Rollback();
                blnResult = false;
                pstrOutput = "Deployment Error - GroupSliderDetails deletion failed.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExDeleteCSRules);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrDelete = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public bool DeleteCSRules(string pstrTrialName, ref string pstrOutput)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconDelete = null;
            IDbTransaction dtrDelete = null;
            bool blnResult = false;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconDelete = objDBHelper.GetConnObject();
                dtrDelete = dconDelete.BeginTransaction();

                strSQL = "";
                strSQL = "DELETE FROM CSSOURCEFIELDS";
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);

                strSQL = "";
                strSQL = "DELETE FROM CSHIDDENSECTIONS";
                int intResult1 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);

                strSQL = "";
                strSQL = "DELETE FROM CSRULES";
                int intResult2 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);
                blnResult = true;
                dtrDelete.Commit();
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExDeleteCSRules)
            {
                dtrDelete.Rollback();
                blnResult = false;
                pstrOutput = "Deployment Error - CSRules deletion failed.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExDeleteCSRules);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrDelete = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public bool UpdateCFRulesDisableFields(string pstrTrialName, int pintRuleID, int pintSectionID, int pintFieldID, string pstrEntireRow, string pstrEntireColumn, string pstrEntireTable, string pstrRowName, string pstrColumnName, int pintRowID, int pintColumnID, int pintVersionID,ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO CFRULEDISABLEDFIELDS(RULEID,SECTIONID,FIELDID,ENTIREROW,ENTIRECOLUMN,ENTIRETABLE,ROWNAME,COLUMNNAME,ROWIDCF,COLUMNID,VERSIONID) VALUES (";
                strSQL += "'" + pintRuleID + "',";
                strSQL += "'" + pintSectionID + "',";
                strSQL += "'" + pintFieldID + "',";
                strSQL += "'" + pstrEntireRow + "',";
                strSQL += "'" + pstrEntireColumn + "',";
                strSQL += "'" + pstrEntireTable + "',";
                strSQL += "'" + pstrRowName + "',";
                strSQL += "'" + pstrColumnName + "',";
                strSQL += "'" + pintRowID + "',";
                strSQL += "'" + pintColumnID + "',";
                strSQL += "'" + pintVersionID + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateCFRulesDisableFields)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - CFRules failed.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateCFRulesDisableFields);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool UpdateCFRules(string pstrTrialName, int pintRuleID, string pstrRuleName, string pstrRuleText, int pintSectionID, int pintVisitID, int pintConditionalFieldID, string pstrRuleType, string pstrRuleDescription, string pstrIntergityChk, int pintVesrionID, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO CFRULES(RULEID,RULENAME,RULETEXT,RULEDESC,INTEGRITYCHECK,SECTIONID,VISITID,CONDITIONALFIELDID,RULETYPE,VERSIONID) VALUES (";
                strSQL += "'" + pintRuleID + "',";
                strSQL += "'" + pstrRuleName + "',";
                strSQL += "'" + pstrRuleText + "',";
                strSQL += "'" + pstrRuleDescription + "',";
                strSQL += "'" + pstrIntergityChk + "',";
                strSQL += "'" + pintSectionID + "',";
                strSQL += "'" + pintVisitID + "',";
                strSQL += "'" + pintConditionalFieldID + "',";
                strSQL += "'" + pstrRuleType + "',";
                strSQL += "'" + pintVesrionID + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                
                IDbConnection dconUpdate = objDBHelper.GetConnObject();
                IDbTransaction dtrUpdate = dconUpdate.BeginTransaction();

                int intReturnValue = 0;
                intReturnValue = UpdateCFRuleSectionFieldsList(pstrTrialName, pintVesrionID, objDBHelper, dtrUpdate);
                if (intReturnValue == 0)
                {
                    dtrUpdate.Commit();
                }                
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateCFRulesDisableFields)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Failed while updating CFRules.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateCFRulesDisableFields);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool DeleteDerivedDetails(string pstrTrialName, int pintVersionID, string pstrTableName, ref string strClientTrialName)
        {
            DBHelper objDBHelper = null;
            IDbConnection dconDelete = null;
            IDbTransaction dtrDelete = null;
            bool blnResult = false;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconDelete = objDBHelper.GetConnObject();
                dtrDelete = dconDelete.BeginTransaction();

                if (pstrTableName.ToUpper() == "DERIVED")
                {
                    strSQL = "";
                    strSQL = "DELETE FROM DERIVEDFLDDETAILS";
                    int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);

                    strSQL = "";
                    strSQL = "DELETE FROM DERIVEDFORMULA";
                    int intResult1 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);

                    strSQL = "";
                    strSQL = "DELETE FROM CFRULEDISABLEDFIELDS";
                    int intResult2 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);

                    strSQL = "";
                    strSQL = "DELETE FROM CFRULES";
                    int intResult3 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);

                    strSQL = "";
                    strSQL = "DELETE FROM FOLLOWUPVISITDTLS";
                    int intResult4 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);
                }
                else if (pstrTableName.ToUpper() == "DELETEDEPLOYEDSEL")
                {
                    strSQL = "";
                    strSQL = "DELETE FROM DEPLOYEDFORMSECDTLS WHERE VERSIONID ='" + pintVersionID + "'";
                    int intResult4 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);
                }
                else if (pstrTableName.ToUpper() == "DELETEDEPLOYEDALL")
                {
                    strSQL = "";
                    strSQL = "DELETE FROM DEPLOYEDFORMSECDTLS";
                    int intResult4 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrDelete);
                }
                else if (pstrTableName.ToUpper() == "GETCLIENTTRIALNAME")
                {
                    strSQL = "";
                    strSQL = "SELECT CLIENTTRIALNAME FROM DEPLOYEDFORMSECDTLS";
                    DataTable dtblClientTrialName = objDBHelper.FillDataTable(strSQL.ToString());
                    if (dtblClientTrialName.Rows.Count > 0)
                    {
                        strClientTrialName = dtblClientTrialName.Rows[0]["CLIENTTRIALNAME"].ToString();
                    }
                }
                blnResult = true;
                dtrDelete.Commit();
            }
            catch (Exception ExDeleteDerivedDetails)
            {
                dtrDelete.Rollback();
                blnResult = false;
                AccLogHandler.LogException(pstrTrialName, ExDeleteDerivedDetails);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrDelete = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public bool UpdateDerivedFormula(string pstrTrialName, int pintFormulaID, string pstrDerivedField, string pstrFormulaName, string pstrFormula, int pintVersionID, int pintSectionID, int pintFieldID, int pintClientSide, int pintServerSide, int pintVisitID, string pstrFieldDataType, int pintAllRows, int pintEachRows, string pstrLabel, int pintIsMR, string pstrFieldName, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO DERIVEDFORMULA(FORMULAID,DERIVEDFIELD,FORMULANAME,FORMULA,VERSIONID,SECTIONID,FIELDID,CLIENTSIDE,SERVERSIDE,VISITID,FLDDATATYPE, ALLROWS, EACHROWS, LABEL, FIELDNAME, ISMR) VALUES (";
                strSQL += "'" + pintFormulaID + "',";
                strSQL += "'" + pstrDerivedField + "',";
                strSQL += "'" + pstrFormulaName + "',";
                strSQL += "'" + pstrFormula + "',";
                strSQL += "'" + pintVersionID + "',";
                strSQL += "'" + pintSectionID + "',";
                strSQL += "'" + pintFieldID + "',";
                strSQL += "'" + pintClientSide + "',";
                strSQL += "'" + pintServerSide + "',";
                strSQL += "'" + pintVisitID + "',";
                strSQL += "'" + pstrFieldDataType + "',";
                strSQL += "'" + pintAllRows + "',";
                strSQL += "'" + pintEachRows + "',";
                strSQL += "'" + pstrLabel + "',";
                strSQL += "'" + pstrFieldName + "',";
                strSQL += "'" + pintIsMR + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateDerivedFormula)
            {
                blnResult = false;
                pstrOutput = "Deployment Error in Derived Formula.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateDerivedFormula);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool UpdateDerivedFieldDetails(string pstrTrialName, int pintFormulaID, int pintDFSourceFieldID, int pintVersionID, int pintSectionID, int pintVisitID, string pstrFieldDataType, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO DERIVEDFLDDETAILS(FORMULAID,DFSOURCEFIELDID,VISITID,SECTIONID,VERSIONID,FLDDATATYPE) VALUES (";
                strSQL += "'" + pintFormulaID + "',";
                strSQL += "'" + pintDFSourceFieldID + "',";
                strSQL += "'" + pintVisitID + "',";
                strSQL += "'" + pintSectionID + "',";
                strSQL += "'" + pintVersionID + "',";
                strSQL += "'" + pstrFieldDataType + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateDerivedFieldDetails)
            {
                blnResult = false;
                pstrOutput = "Deployment Error in Derived Field Update.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateDerivedFieldDetails);
            }
            finally
            {
            }
            return blnResult;
        }

        public bool UpdateGroupSliderDetails(string pstrTrialName, int pintFieldID, int pintSectionID, int pintVersionID, string pstrCodelistName,int pintCodeValue,int pintStartRange,int pintEndRange, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO GROUPSLIDERDETAILS(FIELDID,SECTIONID,VERSIONID,CODELISTNAME,CODEVALUE,StartRange,EndRange) VALUES (";
                strSQL += "" + pintFieldID + ",";
                strSQL += "" + pintSectionID + ",";
                strSQL += "" + pintVersionID + ",";
                strSQL += "'" + pstrCodelistName + "',";
                strSQL += "" + pintCodeValue + ",";
                strSQL += "" + pintStartRange + ",";
                strSQL += "" + pintEndRange + "";
                strSQL += ")";
                //WriteToLog("Query - " + strSQL.ToString());
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateDerivedFieldDetails)
            {
                blnResult = false;
                pstrOutput = "Deployment Error in GroupSliderDetails Update.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateDerivedFieldDetails);
            }
            finally
            {
            }
            return blnResult;
        }

        public void GetXMLDeploymentPath(string pstrTrialName, ref string pstrXMLDeployedPath)
        {
            string strBasePath = string.Empty;
            string strXMLPath = string.Empty;
            string strXSLPath = string.Empty;
            string strCSSPath = string.Empty;
            string strScriptPath = string.Empty;
            string strImagePath = string.Empty;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                strBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + pstrTrialName + "\\DeployedForms";
                strXMLPath = strBasePath;
                strXSLPath = strBasePath;
                strCSSPath = strBasePath;
                strScriptPath = strBasePath + "\\ScriptFiles";
                strImagePath = strBasePath + "\\Images";

                pstrXMLDeployedPath = strXMLPath + "," + strXSLPath + "," + strCSSPath + "," + strScriptPath + "," + strImagePath + "|$~$|";
            }
            catch (Exception ExGetXMLDeploymentPath)
            {
                pstrXMLDeployedPath = "";
                AccLogHandler.LogException(pstrTrialName, ExGetXMLDeploymentPath);
            }
            finally
            {
            }
        }

        void DeleteAllFiles(string pstrFileName, string pstrFileExtention = "", List<string> plstExclueFiles = null)
        {
            bool lblnDeleteFile = false;
            string lstrFileToDelete = string.Empty;
            string[] strarrFiles = null;
            if (pstrFileExtention.Length < 1)
                strarrFiles = Directory.GetFiles(pstrFileName);
            else
                strarrFiles = Directory.GetFiles(pstrFileName, pstrFileExtention);

            foreach (string strfileinfo in strarrFiles)
            {
                lstrFileToDelete = strfileinfo;

                lblnDeleteFile = true;
                if (plstExclueFiles != null)
                {
                    string strTmp = System.IO.Path.GetFileNameWithoutExtension(strfileinfo).ToLower();
                    foreach (string f in plstExclueFiles)
                    {
                        if (strTmp == f.ToLower())
                            lblnDeleteFile = false;
                    }
                }

                if (lblnDeleteFile)
                {
                    File.Delete(strfileinfo);
                    if (File.Exists(strfileinfo)) // if not able to delete the file return error
                        throw new Exception(string.Format("No able to delete the file at server - {0}", lstrFileToDelete));
                }
            }
        }

        public bool DeleteFilesFromServer(string pstrTrialName, string pstrFileName, string strFlag, ref string pstrOutput)
        {
            string strFileToDelete = string.Empty;
            try
            {
                if (strFlag == "XML")
                    DeleteAllFiles(pstrFileName, "*.xml");
                else if (strFlag == "ALL")
                {
                    DeleteAllFiles(pstrFileName, "*.xml");

                    // List of files that should not be deleted.
                    List<string> llstTemplateFileToExclue = new List<string>();
                    llstTemplateFileToExclue.Add("MRETemplates");
                    llstTemplateFileToExclue.Add("SRETemplates");
                    llstTemplateFileToExclue.Add("MREasSRETemplates");

                    DeleteAllFiles(pstrFileName, "*.xsl", llstTemplateFileToExclue);
                    DeleteAllFiles(pstrFileName + "\\ScriptFiles");
                    DeleteAllFiles(pstrFileName + "\\Images");
                    DeleteAllFiles(pstrFileName + "\\DictionaryXMLs");
                    DeleteAllFiles(pstrFileName + "\\HelpFiles");
                }
                pstrOutput = "SUCCESS,|$~$|";
                return true;
            }
            catch (Exception ExDeleteFilesFromServer)
            {
                //pstrOutput = "Deployment Error - Unable to delete files at server,|$~$|";
                pstrOutput = string.Format("Deployment Error - Unable to delete files at server \nAddition info \n\n {0},|$~$|", ExDeleteFilesFromServer.Message);
                AccLogHandler.LogException(pstrTrialName, ExDeleteFilesFromServer);
            }

            return false;
        }

        public bool DeploymentDetails(string pstrTrialName, string pstrLoginID, string pstrDeploymentDetails, string strFlag, ref string pstrOutput)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            string[] strarrDeploymentDetails = null;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = false;
            try
            {
                strarrDeploymentDetails = pstrDeploymentDetails.Split(',');
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();

                if (strFlag == "INSERT")
                {
                    strSQL = "";
                    strSQL = "INSERT INTO DEPLOYEDFORMDTLS (FORMTYPE,VERSIONID,DEPLOYMENTDATE,LOGINID,PROTOCOLNO,PROTOCOLVERSIONNO,PROTOCOLDATE,FORMFLOWAPPLICABLE) VALUES (";
                    strSQL += "'" + strarrDeploymentDetails[0] + "',";
                    strSQL += "'" + strarrDeploymentDetails[1] + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + strarrDeploymentDetails[2] + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "CONVERT(DATETIME,'" + strarrDeploymentDetails[2] + "',103),";
                    }
                    strSQL += "'" + strarrDeploymentDetails[3] + "',";
                    strSQL += "'" + strarrDeploymentDetails[4] + "',";
                    strSQL += "'" + strarrDeploymentDetails[5] + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + strarrDeploymentDetails[6] + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "CONVERT(DATETIME,'" + strarrDeploymentDetails[6] + "',103),";
                    }
                    strSQL += "'" + strarrDeploymentDetails[9] + "'";
                    strSQL += ")";
                    int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                    strLogMsg = "CRF Form FormName='" + strarrDeploymentDetails[0] + "', Version='" + strarrDeploymentDetails[1] + "', ProtocolNumber='" + strarrDeploymentDetails[4] + "', ProtocolVersionID='" + strarrDeploymentDetails[5] + "' by User='" + pstrLoginID + "'";                    

                }
                else if (strFlag == "UPDATE")
                {
                    strSQL = "";
                    strSQL = "UPDATE DEPLOYEDFORMDTLS SET VERSIONID ='" + strarrDeploymentDetails[1] + "', ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "DEPLOYMENTDATE = to_date('" + strarrDeploymentDetails[2] + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "DEPLOYMENTDATE = CONVERT(DATETIME,'" + strarrDeploymentDetails[2] + "',103),";
                    }
                    strSQL += "LOGINID='" + strarrDeploymentDetails[3] + "',";
                    strSQL += "PROTOCOLNO='" + strarrDeploymentDetails[4] + "',";
                    strSQL += "PROTOCOLVERSIONNO='" + strarrDeploymentDetails[5] + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "PROTOCOLDATE = to_date('" + strarrDeploymentDetails[6] + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "PROTOCOLDATE = CONVERT(DATETIME,'" + strarrDeploymentDetails[6] + "',103),";
                    }
                    strSQL += "FORMFLOWAPPLICABLE='" + strarrDeploymentDetails[9] + "'";
                    strSQL += "WHERE FORMTYPE='" + strarrDeploymentDetails[0] + "'";
                    int intResult1 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);

                    strLogMsg = "Data Migration for CRF Form ='" + strarrDeploymentDetails[0] + "' from old Version to new version='" + strarrDeploymentDetails[1] + "' by User='" + pstrLoginID + "'";                    
                }

                strSQL = "";
                strSQL = "INSERT INTO DEPLOYEDFORMSECDTLS (FORMTYPE,VERSIONID,DEPLOYMENTDATE, LOGINID,PROTOCOLNO,PROTOCOLVERSIONNO,PROTOCOLDATE,SECTIONCOUNT,CLIENTTRIALNAME) VALUES (";
                strSQL += "'" + strarrDeploymentDetails[0] + "',";
                strSQL += "'" + strarrDeploymentDetails[1] + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL += "to_date('" + strarrDeploymentDetails[2] + "','DD/MM/YYYY HH24:MI'),";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL += "CONVERT(DATETIME,'" + strarrDeploymentDetails[2] + "',103),";
                }
                strSQL += "'" + strarrDeploymentDetails[3] + "',";
                strSQL += "'" + strarrDeploymentDetails[4] + "',";
                strSQL += "'" + strarrDeploymentDetails[5] + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL += "to_date('" + strarrDeploymentDetails[6] + "','DD/MM/YYYY HH24:MI'),";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL += "CONVERT(DATETIME,'" + strarrDeploymentDetails[6] + "',103),";
                }
                strSQL += "'" + strarrDeploymentDetails[7] + "',";
                strSQL += "'" + strarrDeploymentDetails[8] + "'";
                strSQL += ")";
                int intResult2 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                blnResult = true;
                dtrUpdate.Commit();
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExDeploymentDetails)
            {
                blnResult = false;
                dtrUpdate.Rollback();
                pstrOutput = "Deployment Error - Adding Deployment details failed,|$~$|";
                strLogMsg = "Failed to Deploy CRF Form='" + strarrDeploymentDetails[0] + "' with Version='" + strarrDeploymentDetails[0] + "', ProtocolNumber='" + strarrDeploymentDetails[4] + "', ProtocolVersionID='" + strarrDeploymentDetails[5] + "' by User='" + pstrLoginID + "' and the error message is '" + ExDeploymentDetails.ToString() + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExDeploymentDetails);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public void GetPassStatus(string pstrTrialName, ref string pstrStatus)
        {
            try
            {
                strSQL = "";
                strSQL = "SELECT COUNT(CRFOBJECTID) FROM CRFVISITSECTIONS WHERE (PASSSTATUS ='O' or PASSSTATUS = 'T') AND VISITID <> 99";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));
                if (intCount == 0)
                {
                    pstrStatus = "UNLOCKED";
                }
                else
                {
                    pstrStatus = "LOCKED";
                }
            }
            catch (Exception ExGetPassStatus)
            {
                pstrStatus = "";
                AccLogHandler.LogException(pstrTrialName, ExGetPassStatus);
            }
            finally
            {
            }
        }
        public bool InsertDictionaryData(string pstrTrialName, int? pintProtocol, string pstrSponsorName, string pstrSectionName, string pstrFieldName, string pstrFieldLabel, string pstrFieldDataType, string pstrFieldFormat, int? pintFieldMaxLength, string pstrCodeListName, string pstrInitVal, string pstrCTLEnable, string pstrCTLEditable, string pstrCTLMandatory, ref string pstrOutput)
        {
            WriteToFile("sd", "2");
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO DATADICTIONARY(PROTOCOL,SPONSOR,SECTIONNAME,FLDNAME,FLDLABEL,FLDDATATYPE,FLDFORMAT,FLDMAXLEN,CODELISTNAME,INITVAL,CTLENABLE,CTLEDITABLE,CTLMANDATORY) VALUES (";
                if (pintProtocol != null)
                    strSQL += "'" + pintProtocol + "',";
                else
                    strSQL += "null,";
                strSQL += "'" + pstrSponsorName + "',";
                strSQL += "'" + pstrSectionName + "',";
                strSQL += "'" + pstrFieldName + "',";
                strSQL += "'" + pstrFieldLabel + "',";
                strSQL += "'" + pstrFieldDataType + "',";
                strSQL += "'" + pstrFieldFormat + "',";
                if (pintFieldMaxLength != null)
                    strSQL += "'" + pintFieldMaxLength + "',";
                else
                    strSQL += "null,";
                strSQL += "'" + pstrCodeListName + "',";
                strSQL += "'" + pstrInitVal + "',";
                strSQL += "'" + pstrCTLEnable + "',";
                strSQL += "'" + pstrCTLEditable + "',";
                strSQL += "'" + pstrCTLMandatory + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception Ex)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Failed in Data Dictionary,|$~$|";
                AccLogHandler.LogException(pstrTrialName, Ex);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool InsertCodedTerms(string pstrTrialName, int pintSectionID, string pstrSectionName, int pintFieldID, string pstrFieldName, int pintDictID, string pstrDictName, int pintThessID, string pstrMRETableName, string pstrDictCode, string pstrDictClass, ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                strSQL = "";
                strSQL = "INSERT INTO CODEDTERMS(SECTIONID,SECTIONNAME,FLDID,FLDNAME,DICTID,DICTNAME,THESSID,MRETABLENAME, DICT_CODE, DICT_CLASS) VALUES (";
                strSQL += "'" + pintSectionID + "',";
                strSQL += "'" + pstrSectionName + "',";
                strSQL += "'" + pintFieldID + "',";
                strSQL += "'" + pstrFieldName + "',";
                strSQL += "'" + pintDictID + "',";
                strSQL += "'" + pstrDictName + "',";
                strSQL += "'" + pintThessID + "',";
                strSQL += "'" + pstrMRETableName + "',";
                strSQL += "'" + pstrDictCode + "',";
                strSQL += "'" + pstrDictClass + "'";
                strSQL += ")";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExInsertCodedTerms)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Failed in CodedTerms,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExInsertCodedTerms);
            }
            finally
            {
            }
            return blnResult;
        }
        public void DropTableStatements(string pstrTrialName, string pstrLoginID, string pstrFormType, ref string pstrTableStatements)
        {

            DataTable dtblTableStatements = null;
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "";
                    strSQL = "SELECT 'DROP TABLE ' || TNAME  MYCOL FROM TAB WHERE UPPER(TNAME) LIKE ";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "";
                    strSQL = "SELECT 'DROP TABLE ' + NAME  MYCOL FROM SYSOBJECTS WHERE UPPER(NAME) LIKE ";
                }

                if (pstrFormType.ToUpper() == "CRF")
                {
                    strSQL += "'CRF\\_%' ESCAPE '\\'";
                }
                else if (pstrFormType.ToUpper() == "1572")
                {
                    strSQL += "'1572\\_%' ESCAPE '\\'";
                }
                else if (pstrFormType.ToUpper() == "OTHERS")
                {
                    strSQL += "'OTHERS\\_%' ESCAPE '\\'";
                }
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblTableStatements = new DataTable();
                dtblTableStatements = objDBHelper.FillDataTable(strSQL.ToString());
                for (int itblStms = 0; itblStms < dtblTableStatements.Rows.Count; itblStms++)
                {
                    pstrTableStatements = pstrTableStatements + dtblTableStatements.Rows[itblStms]["MYCOL"].ToString() + "<**>";
                }
                pstrTableStatements = pstrTableStatements + ",|$~$|";
            }
            catch (Exception ExDropTableStatements)
            {
                pstrTableStatements = "Error";
                strLogMsg = "Failed to Deploy CRF Form FormName='" + pstrFormType + "' by User='" + pstrLoginID + "' and the error message is '" + ExDropTableStatements.ToString() + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExDropTableStatements);
            }
            finally
            {
                objEventNotifier = null;
                if (dtblTableStatements != null)
                    dtblTableStatements.Dispose();
            }
        }
        public bool UpdateTrialStatus(string pstrTrialName, string pstrTrialStatus, string pstrLoginID,ref string pstrOutput)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            string pstrStatus = string.Empty;
            string[] strarrTrialStatus = null;
            bool blnResult = false;
            string lstrSql = string.Empty;
            int lintResult = 0;
            try
            {
                strarrTrialStatus = pstrTrialStatus.Split(',');

                strSQL = "";
                strSQL = "UPDATE TRIALS SET  STATUS = ";
                lstrSql = "UPDATE CTTRIALS SET  STATUS = ";
                if (strarrTrialStatus[1].ToUpper() == "S")
                {
                    strSQL += "'S'";
                    lstrSql += "'S'";
                    pstrStatus = "stopped";
                }
                else if (strarrTrialStatus[1].ToUpper() == "P")
                {
                    strSQL += "'P'";
                    lstrSql += "'P'";
                    pstrStatus = "Resumed";
                }
                else if (strarrTrialStatus[1].ToUpper() == "R")
                {
                    strSQL += "'R'";
                    lstrSql += "'R'";
                    pstrStatus = "Suspended";
                }
                else if (strarrTrialStatus[1].ToUpper() == "T")
                {
                    strSQL += "'T'";
                    lstrSql += "'T'";
                    pstrStatus = "Terminated";
                }
                strSQL += " WHERE TRIALNAME = '" + strarrTrialStatus[0] + "'";
                lstrSql += " WHERE TRIALNAME = '" + strarrTrialStatus[0] + "'";
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lintResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                objDBHelper = null;
                DBHelper pobjDBHelper = new DBHelper();
                lintResult = pobjDBHelper.ExecuteNonQuery(lstrSql.ToString());
                strLogMsg = "Trial has been " + pstrStatus + " by User='" + pstrLoginID + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, "Trial", "N/A", strLogMsg, QueueName.LogQueue);
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExUpdateTrialStatus)
            {
                blnResult = false;
                strLogMsg = "Trial has been " + pstrStatus + " by User='" + pstrLoginID + "' and the error message is '" + ExUpdateTrialStatus.ToString() + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Trial", "N/A", strLogMsg, QueueName.LogQueue);
                pstrOutput = "Deployment Error - Failed in TrialStatus updation ,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExUpdateTrialStatus);
            }
            finally
            {
                objEventNotifier = null;
            }
            return blnResult;
        }
        public bool TrialInfoDetails(string pstrTrialName, string pstrLoginID, string pstrDrugName, string pstrStartDate, string pstrCompletionDate, string pstrNoOfPatients, string pstrNoofSites, string pstrSponsorName, string pstrPhaseNo, string pstrProtocolNo, string pstrProtocolVersionID, string pstrProtocolDate, string pstrStatus, string strFlag,ref string pstrOutput)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            string strEventType = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = false;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
               
                if (strFlag == "INSERT")
                {
                    strEventType = "Add";
                    strSQL = "";
                    strSQL = "INSERT INTO TRIALS(TRIALNAME, DRUGNAME,STARTDATE,PLANNEDCOMPLETIONDATE,PLANNEDNOPATIENTS,PLANNEDNOSITES,SPONSORNAME,PHASENO,PROTOCOLNO,PROTOCOLDATE,STATUS,PROTOCOLVERNO) VALUES(";
                    strSQL += "'" + pstrTrialName + "',";
                    strSQL += "'" + pstrDrugName + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + pstrStartDate + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "CONVERT(DATETIME,'" + pstrStartDate + "',103),";
                    }
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + pstrCompletionDate + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "CONVERT(DATETIME,'" + pstrCompletionDate + "',103),";
                    }
                    strSQL += "'" + pstrNoOfPatients + "',";
                    strSQL += "'" + pstrNoofSites + "',";
                    strSQL += "'" + pstrSponsorName + "',";
                    strSQL += "'" + pstrPhaseNo + "',";
                    strSQL += "'" + pstrProtocolNo + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + pstrProtocolDate + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "CONVERT(DATETIME,'" + pstrProtocolDate + "',103),";
                    }
                    strSQL += "'" + pstrStatus + "',";
                    strSQL += "'" + pstrProtocolVersionID + "'";
                    strSQL += ")";                    
                    int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);                    
                }
                else if (strFlag == "UPDATE")
                {
                    strEventType = "Modify";
                    strSQL = "";
                    strSQL = "UPDATE TRIALS SET DRUGNAME ='" + pstrDrugName + "', ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "STARTDATE = to_date('" + pstrStartDate + "','DD/MM/YYYY HH24:MI'), PLANNEDCOMPLETIONDATE = to_date('" + pstrStartDate + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "STARTDATE = CONVERT(DATETIME,'" + pstrStartDate + "',103),PLANNEDCOMPLETIONDATE = CONVERT(DATETIME,'" + pstrStartDate + "',103),";
                    }
                    strSQL += "PLANNEDNOPATIENTS='" + pstrNoOfPatients + "',";
                    strSQL += "PLANNEDNOSITES='" + pstrNoofSites + "',";
                    strSQL += "SPONSORNAME='" + pstrSponsorName + "',";
                    strSQL += "PHASENO='" + pstrPhaseNo + "',";
                    strSQL += "PROTOCOLNO='" + pstrProtocolNo + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "PROTOCOLDATE = to_date('" + pstrProtocolDate + "','DD/MM/YYYY HH24:MI'),";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "PROTOCOLDATE = CONVERT(DATETIME,'" + pstrProtocolDate + "',103),";
                    }
                    strSQL += "STATUS='" + pstrStatus + "'";
                    strSQL += "WHERE TRIALNAME='" + pstrTrialName + "'";
                    int intResult1 = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                }
                dtrUpdate.Commit();
                strLogMsg = "Trial Details for Drug =" + pstrDrugName + ", with values start date=" + pstrStartDate + ", Planned Completion date=" + pstrCompletionDate + ", NumOfPatients=" + pstrNoOfPatients + ",NumOfSites=" + pstrNoofSites + ",SponserName=" + pstrSponsorName + "Phase=" + pstrStatus + ",ProtocolNumber=" + pstrProtocolNo + ",ProtocolDate=" + pstrProtocolDate + " by User='" + pstrLoginID + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, strEventType, "N/A", strLogMsg, QueueName.LogQueue);
                blnResult = true;
                
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExDeploymentDetails)
            {                
                blnResult = false;
                dtrUpdate.Rollback();
                pstrOutput = "Deployment Error in Trial details.,|$~$|";
                strLogMsg = "Failed to Add Trial details for drug=" + pstrDrugName + " by User=" + pstrLoginID + " and the error message is " + ExDeploymentDetails.ToString();
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, strEventType, "N/A", strLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExDeploymentDetails);
            }
            finally
            {
                objEventNotifier = null;
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public void GetHelpFilePath(string pstrTrialName, ref string pstrHelpFilesPath)
        {
            string strBasePath = string.Empty;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                strBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + pstrTrialName + "\\DeployedForms\\HelpFiles";
                pstrHelpFilesPath = "SUCCESS," + strBasePath + ",|$~$|";
            }
            catch (Exception ExGetHelpFilePath)
            {
                pstrHelpFilesPath = "Deployement Error -Unable to get Help file path.,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetHelpFilePath);
            }
            finally
            {
            }
        }
        public bool SaveCodeList(string pstrTrialName, string pstrLoginID,string pstrFromPage,ref string pstrOutput)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = false;
            string[] strarrSchema = null;
            string strDirBasePath = string.Empty;
            string strReadLines = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                CTAdmin objAdmin = new CTAdmin();
                strDirBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                if (pstrFromPage == "DEPLOYCODELIST")
                {
                    strDirBasePath = strDirBasePath + pstrTrialName + "\\ImportData\\IndividualCodeList.txt";
                }
                else
                {
                    strDirBasePath = strDirBasePath + pstrTrialName + "\\DeployedForms\\CodeList.txt";
                }                
                strReadLines = File.ReadAllText(strDirBasePath);
                //strReadLines = strReadLines.Replace("<**>", "$");
                strarrSchema = strReadLines.Split('~');
                for (int iSchema = 0; iSchema < strarrSchema.Length - 1; iSchema++)
                {
                    string[] strarrCodeListData = null;
                    strarrSchema[iSchema] = strarrSchema[iSchema].Replace("#@#","!");
                    strarrCodeListData = strarrSchema[iSchema].Split('!');
                    strarrCodeListData[2] = strarrCodeListData[2].Replace('"', ' ').Trim();
                    strSQL = "";
                    strSQL = "INSERT INTO CODELISTS (CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,LIBRARYID,DEPLOYMENTDATE) VALUES (";
                    strSQL += "'" + strarrCodeListData[0] + "',";
                    strSQL += "'" + strarrCodeListData[1] + "',";
                    strSQL += "'" + strarrCodeListData[2] + "',";
                    strSQL += "'" + strarrCodeListData[3] + "',";
                    strSQL += "'" + strarrCodeListData[4] + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + strarrCodeListData[5] + "','DD/MM/YYYY HH24:MI')";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "CONVERT(DATETIME,'" + strarrCodeListData[5] + "',103)";
                    }
                    strSQL += ")";
                    int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                    //strLogMsg = "Deployed Codelists =" + strarrCodeListData[2] + " by User='" + pstrLoginID + "'";
                    //objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);                

                }
                blnResult = true;
                dtrUpdate.Commit();
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExSaveCodeList)
            {
                blnResult = false;
                dtrUpdate.Rollback();
                pstrOutput = "Deployment Error - Saving codelist data.,|$~$|";
                strLogMsg = "Failed to deploy codelist by User=" + pstrLoginID + " and the error message is " + ExSaveCodeList.ToString();
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExSaveCodeList);
            }
            finally
            {
                objEventNotifier = null;
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public bool VersionCodeList(string pstrTrialName, string pstrLoginID, string pstrFromPage, ref string pstrOutput)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = false;
            string[] strarrSchema = null;
            string strDirBasePath = string.Empty;
            string strReadLines = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                CTAdmin objAdmin = new CTAdmin();
                strDirBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                if (pstrFromPage == "DEPLOYCODELIST")
                {
                    strDirBasePath = strDirBasePath + pstrTrialName + "\\ImportData\\IndividualCodeList.txt";
                }
                else
                {
                    strDirBasePath = strDirBasePath + pstrTrialName + "\\DeployedForms\\CodeList.txt";
                }
                strReadLines = File.ReadAllText(strDirBasePath);
                //strReadLines = strReadLines.Replace("<**>", "$");
                strarrSchema = strReadLines.Split('~');
                for (int iSchema = 0; iSchema < strarrSchema.Length - 1; iSchema++)
                {
                    string[] strarrCodeListData = null;
                    strarrCodeListData = strarrSchema[iSchema].Split(',');
                    strarrCodeListData[2] = strarrCodeListData[2].Replace('"', ' ').Trim();
                    strSQL = "";
                    strSQL = "INSERT INTO CODELISTS (CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,LIBRARYID,DEPLOYMENTDATE) VALUES (";
                    strSQL += "'" + strarrCodeListData[0] + "',";
                    strSQL += "'" + strarrCodeListData[1] + "',";
                    strSQL += "'" + strarrCodeListData[2] + "',";
                    strSQL += "'" + strarrCodeListData[3] + "',";
                    strSQL += "'" + strarrCodeListData[4] + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL += "to_date('" + strarrCodeListData[5] + "','DD/MM/YYYY HH24:MI')";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL += "CONVERT(DATETIME,'" + strarrCodeListData[5] + "',103)";
                    }
                    strSQL += ")";
                    int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                    //strLogMsg = "Deployed Codelists =" + strarrCodeListData[2] + " by User='" + pstrLoginID + "'";
                    //objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);                

                }
                blnResult = true;
                dtrUpdate.Commit();
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExSaveCodeList)
            {
                blnResult = false;
                dtrUpdate.Rollback();
                pstrOutput = "Deployment Error - Saving codelist data.,|$~$|";
                strLogMsg = "Failed to deploy codelist by User=" + pstrLoginID + " and the error message is " + ExSaveCodeList.ToString();
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExSaveCodeList);
            }
            finally
            {
                objEventNotifier = null;
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public bool VersionCodeList1(string pstrTrialName, string pstrLoginID, string pstrFromPage,string pstrCodeListName, string pstrCodeListValue, string pstrCodeName, int pintDisplayOrder, int pintLibraryID, string pstrDeploymentDate, int pintGlobalFlag, int pintVersionID, int pintParentFolderID, ref string pstrOutput)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strLogMsg = string.Empty;
            bool blnFlag = true;
            DataTable dtblCodeValues = null;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = false;
            try
            {
                strSQL = "";
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                if (pintGlobalFlag == 5 || pintVersionID == -1)
                {
                    if (Convert.ToString(pintParentFolderID) == "")
                    {
                        strSQL = "";
                        strSQL = "SELECT CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,DEPLOYMENTDATE FROM GLCODELISTS WHERE CODELISTNAME ='" + pstrCodeListName + "' ORDER BY DISPLAYORDER";
                    }
                    else
                    {
                        strSQL = "";
                        strSQL = "SELECT CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,DEPLOYMENTDATE FROM GLCODELISTS WHERE CODELISTNAME = '" + pstrCodeListName + "' AND VERSIONID IN (SELECT OBJECTID FROM GLOBJECTS WHERE FOLDERID = '" + pintParentFolderID + "' AND OBJECTNAME = '" + pstrCodeListName + "' AND OBJECTPREFIX = 'CL') ORDER BY DISPLAYORDER";
                    }
                }
                else
                {
                    strSQL = "";
                    strSQL = "SELECT CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,DEPLOYMENTDATE FROM CODELISTS WHERE CODELISTNAME = '" + pstrCodeListName + "' AND VERSIONID = '" + pintVersionID + "' ORDER BY DISPLAYORDER";
                }
                dtblCodeValues = new DataTable();
                dtblCodeValues = objDBHelper.FillDataTable(strSQL.ToString());

                for (int iCodeValue = 0; iCodeValue < dtblCodeValues.Rows.Count; iCodeValue++)
                {
                    if (pstrCodeListName == dtblCodeValues.Rows[iCodeValue]["CODELISTNAME"].ToString())
                    {
                        if (pstrCodeListValue == dtblCodeValues.Rows[iCodeValue]["CODEVALUE"].ToString())
                        {
                            strSQL = "";
                            strSQL = "UPDATE CODELISTS SET CODENAME='" + pstrCodeName + "',DISPLAYORDER='" + pintDisplayOrder + "',";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                strSQL += "to_date('" + pstrDeploymentDate + "','DD/MM/YYYY HH24:MI')";
                            }
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            {
                                strSQL += "CONVERT(DATETIME,'" + pstrDeploymentDate + "',110)";
                            }
                            strSQL += " WHERE CODELISTNAME='" + pstrCodeListName + "' AND CODEVALUE='" + pstrCodeListValue + "'";
                            int intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                            blnFlag = false;
                        }
                    }
                }
                if (blnFlag == true)
                {
                    SaveCodeList(pstrTrialName, pstrLoginID, pstrFromPage, ref pstrOutput);
                }
                dtrUpdate.Commit();
                strLogMsg = "Deployed Codelists =" + pstrCodeName + " by User='" + pstrLoginID + "'";
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "S", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);

                blnResult = true;
                
            }
            catch (Exception ExSaveCodeList)
            {
                blnResult = false;
                dtrUpdate.Rollback();
                strLogMsg = "Failed to deploy codelist =" + pstrCodeName + " by User=" + pstrLoginID + " and the error message is " + ExSaveCodeList.ToString();
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "UTB Deployment", "F", pstrLoginID, strUTCDateTime, "Deploy", "N/A", strLogMsg, QueueName.LogQueue);
                AccLogHandler.LogException(pstrTrialName, ExSaveCodeList);
            }
            finally
            {
                objEventNotifier = null;
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                if (dtblCodeValues != null)
                    dtblCodeValues.Dispose();
            }
            return blnResult;
        }
        public bool DecompressFiles(string pstrTrialName, string pstrServerPath, string pstrFileName,ref string pstrOutput)
        {
            bool blnResult = false;
            try
            {
                string strPath = pstrServerPath + pstrTrialName + ".zip";
                string StrScriptFiles = "ScriptFiles";
                string StrImages = "Images";
                string StrDictionaries = "DictionaryXMLs";
                string StrHelpFiles = "HelpFiles";
                string strMobileApp = "MobileApp";
                ZipInputStream s = new ZipInputStream(File.OpenRead(strPath));
                ZipEntry theEntry;

                string strScriptDirectory = pstrServerPath + StrScriptFiles;
                string strImageDirectory = pstrServerPath + StrImages;
                string strDictionaryDirectory = pstrServerPath + StrDictionaries;
                string strHelpFileDirectory = pstrServerPath + StrHelpFiles;
                string strMobileappDirectory = pstrServerPath + strMobileApp;

                Directory.CreateDirectory(strScriptDirectory);
                Directory.CreateDirectory(strImageDirectory);
                Directory.CreateDirectory(strDictionaryDirectory);
                Directory.CreateDirectory(strHelpFileDirectory);
                Directory.CreateDirectory(strMobileappDirectory);

                while ((theEntry = s.GetNextEntry()) != null)
                {
                    long size = theEntry.Size;
                    long sizeMobileApp = theEntry.Size;
                    bool strName = theEntry.Name.EndsWith(".js", StringComparison.OrdinalIgnoreCase);
                    bool strImagespng = theEntry.Name.EndsWith(".png", StringComparison.OrdinalIgnoreCase);
                    bool strImagesgif = theEntry.Name.EndsWith(".gif", StringComparison.OrdinalIgnoreCase);
                    bool strImagesjpeg = theEntry.Name.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase);
                    bool strImagesjpg = theEntry.Name.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase);
                    bool strDict = theEntry.Name.Contains("~");
                    bool strHelpHTMLFiles = theEntry.Name.EndsWith(".html", StringComparison.OrdinalIgnoreCase);
                    bool strHelpHTMFiles = theEntry.Name.EndsWith(".htm", StringComparison.OrdinalIgnoreCase);
                    bool bMobileFiles = theEntry.Name.EndsWith(".XML", StringComparison.OrdinalIgnoreCase);

                    string fullPath = string.Empty;
                    if (strName == true)
                    {
                        fullPath = pstrServerPath + StrScriptFiles + "\\" + theEntry.Name;
                    }
                    else if (strImagespng == true || strImagesgif == true || strImagesjpeg == true || strImagesjpg == true)
                    {
                        fullPath = pstrServerPath + StrImages + "\\" + theEntry.Name;
                    }
                    else if (strDict == true)
                    {
                        string NewFileName = theEntry.Name.Substring(2,theEntry.Name.Length-2);                        
                        fullPath = pstrServerPath + StrDictionaries + "\\" + NewFileName;
                    }
                    else if (strHelpHTMLFiles == true || strHelpHTMFiles == true)
                    {
                        string NewFileName = theEntry.Name.Substring(2, theEntry.Name.Length - 2);
                        fullPath = pstrServerPath + StrHelpFiles + "\\" + theEntry.Name;
                    }
                    else
                    {
                        fullPath = pstrServerPath + theEntry.Name;
                    }
                    FileStream streamWriter = File.Create(fullPath);
                    byte[] data = new byte[size];
                    size = s.Read(data, 0, data.Length);
                    if (size > 0)
                    {
                        streamWriter.Write(data, 0, data.Length);
                    }
                    //else
                    //{
                    //    break;
                    //}
                    streamWriter.Close();
                    if (fullPath.Contains(".xml"))
                    {
                        string strMobilePath = pstrServerPath + strMobileApp + "\\" + theEntry.Name;
                        System.IO.File.Copy(fullPath, strMobilePath, true);
                    }
                }
                s.Close();
                blnResult = true;
                pstrOutput = "SUCCESS,|$~$|";
            }
            catch (Exception ExDecompressFiles)
            {
                blnResult = false;
                pstrOutput = "Deployment Error - Decompressig files failed,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExDecompressFiles);
            }
            finally
            {
            }
            return blnResult;
        }
        public bool ExecuteSchema(string pstrTrialName, ref string pstrOutPut)
        {
            string[] strarrSchema = null;
            string strQueryStatement = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = false;
            string strDirBasePath = string.Empty;
            string strReadLines = string.Empty;
            string lstrQuery = string.Empty;
            int lintResult = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                CTAdmin objAdmin = new CTAdmin();
                strDirBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDirBasePath = strDirBasePath + pstrTrialName + "\\DeployedForms\\ExecuteSchema.txt";

                strReadLines = File.ReadAllText(strDirBasePath);
                strReadLines = strReadLines.Replace("<**>", "$");
                strarrSchema = strReadLines.Split('$');

                lstrQuery = "DELETE FROM FORMACCESS";
                lintResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrUpdate);

                for (int iSchema = 0; iSchema < strarrSchema.Length - 1; iSchema++)
                {
                    if (strarrSchema[iSchema] == "Migration")
                    {
                        iSchema++;
                    }
                    strQueryStatement = "";
                    strQueryStatement = strarrSchema[iSchema].ToString();
                    int intResult = objDBHelper.ExecuteNonQuery(strQueryStatement.ToString(), dtrUpdate);
                }
                pstrOutPut = "SUCCESS,|$~$|";
                blnResult = true;
                dtrUpdate.Commit();
            }
            catch (Exception ExExecuteSchema)
            {
                blnResult = false;
                pstrOutPut = "Deployment Error - Execute Schema failed. Err = " + strQueryStatement + ",|$~$|";
                dtrUpdate.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExExecuteSchema);
            }
            finally
            {
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        public int TransferXMLtoDB(string pstrFormType, string pstrTrialName, string pstrDeploymentType, ref string strError)
        {
            string strBasePath = string.Empty;
            int intReturnValue = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;

            try
            {
                CTAdmin objAdmin = new CTAdmin();
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();

                strBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + pstrTrialName + "\\DeployedForms";

                //Get Dictionary XML Files.
                intReturnValue = GetDictXMLFiles(pstrTrialName, strBasePath + "\\DictionaryXMLs", objDBHelper, dtrUpdate);
                if (intReturnValue > 0)
                {
                    strError = "CreateDictTableFromXML method failed, when CreateDictTableFromXML called";
                    return 1;
                }

                //Inserting into DictStatus
                intReturnValue = InsertDictStatus(pstrTrialName, objDBHelper, dtrUpdate);
                if (intReturnValue > 0)
                {
                    strError = "InsertDictStatus method failed, when InsertDictStatus called";
                    return 1;
                }

                //GenerateMRXMLFileNames
                intReturnValue = GenerateMRXMLFileNames(pstrTrialName, strBasePath);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when GenerateMRXMLFileNames() called";
                    return 1;
                }

                //Getting CRF Version
                strSQL = "";
                int intVersionID = 0;
                strSQL = "SELECT VERSIONID FROM DEPLOYEDFORMDTLS WHERE FORMTYPE = '" + pstrFormType + "'";
                DataTable dtblVersionID = objDBHelper.FillDataTable(strSQL.ToString());
                for (int iversionid = 0; iversionid < dtblVersionID.Rows.Count; iversionid++)
                {
                    intVersionID = Convert.ToInt32(dtblVersionID.Rows[iversionid]["VERSIONID"].ToString());
                }
                string strFormFileName = strBasePath + "\\CRF" + intVersionID + ".xml";

                //Clear Tables
                intReturnValue = ClearAllTables(pstrTrialName, intVersionID, pstrDeploymentType);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when ClearAllTables() called";
                    return 1;
                }

                //PopulateMRTableDetails
                intReturnValue = PopulateMRTableDetails(pstrTrialName, intVersionID, ref dtrUpdate, ref objDBHelper, pstrDeploymentType);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when PopulateMRTableDetails() called";
                    return 1;
                }

                //PopulateVisitDetails
                intReturnValue = PopulateVisitDetails(pstrTrialName, intVersionID, strFormFileName);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when PopulateVisitDetails() called";
                    return 1;
                }

                //PopulateFollowupVisitDetails
                intReturnValue = PopulateFollowupVisitDetails(pstrTrialName, intVersionID, strFormFileName);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when PopulateFollowupVisitDetails() called";
                    return 1;
                }

                //PopulateConditionalFlowDetails
                intReturnValue = PopulateConditionalFlowDetails(pstrTrialName, intVersionID, strFormFileName);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when PopulateConditionalFlowDetails() called";
                    return 1;
                }

                //PopulateSectionDetails
                intReturnValue = PopulateSectionDetails(pstrTrialName, intVersionID, strFormFileName);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when PopulateSectionDetails() called";
                    return 1;
                }

                //PopulateRuleDetails
                intReturnValue = PopulateRuleDetails(pstrTrialName, intVersionID, strFormFileName);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when PopulateRuleDetails() called";
                    return 1;
                }

                //Execute Queries From List
                intReturnValue = ExecuteQueriesFromList(pstrTrialName, objDBHelper, dtrUpdate);
                m_arrLstGeneratedQueries.Clear();
                if (intReturnValue > 0)
                {
                    strError = strTempError + "\n\nStartInfoTransferFromXMLToDB() method failed, when Execute Queries() called";
                    return 1;
                }

                //PopulateRuleVisitSectionDetails
                intReturnValue = PopulateRuleVisitSectionDetails(pstrTrialName, intVersionID, objDBHelper, dtrUpdate);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when PopulateRuleVisitSectionDetails() called";
                    return 1;
                }

                //updateMRRuleField
                intReturnValue = UpdateMRRuleField(pstrTrialName, intVersionID, objDBHelper, dtrUpdate);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when updateMRRuleField() called";
                    return 1;
                }

                intReturnValue = UpdateCFFlowRuleFields(pstrTrialName, objDBHelper, dtrUpdate, intVersionID);
                if (intReturnValue > 0)
                {
                    strError = "StartInfoTransferFromXMLToDB() method failed, when UpdateCFFlowRuleFields() called";
                    return 1;
                }

                //UpdateCFRuleSectionFieldsList
                //intReturnValue = UpdateCFRuleSectionFieldsList(pstrTrialName, intVersionID, objDBHelper, dtrUpdate);
                //if (intReturnValue > 0)
                //{
                //    strError = "StartInfoTransferFromXMLToDB() method failed, when UpdateCFRuleSectionFieldsList() called";
                //    return 1;
                //}

                //Execute Queries From List
                intReturnValue = ExecuteQueriesFromList(pstrTrialName, objDBHelper, dtrUpdate);
                m_arrLstGeneratedQueries.Clear();
                if (intReturnValue > 0)
                {
                    strError = strTempError + "\n\nStartInfoTransferFromXMLToDB() method failed, when Execute Queries() called";
                    return 1;
                }

           

                //Creating trigger and calculate visit reminder based on the new selection while deploying form version.
                if (strDeploymentType == "1")
                {
                    bool blnSuccess = CreateTriggerForVisitReminder(pstrTrialName, intVersionID, objDBHelper, dtrUpdate);
                    if (!blnSuccess)
                    {
                        strError = strTempError;
                        return 1;
                    }
                    blnSuccess = AddVisitReminderInfo(pstrTrialName, intVersionID, objDBHelper, dtrUpdate);
                    if (!blnSuccess)
                    {
                        strError = strTempError;
                        return 1;
                    }
                }
                m_arrLstGeneratedQueries.Clear();
                m_arrLstGeneratedQueries = null;
                m_arrLstMRXMLFileName.Clear();
                m_arrLstMRXMLFileName = null;
                intReturnValue = 0;
                dtrUpdate.Commit();
            }
            catch (Exception ExTransferXMLtoDB)
            {
                intReturnValue = 1;
                dtrUpdate.Rollback();
                strError = ExTransferXMLtoDB.Message;
                AccLogHandler.LogException(pstrTrialName, ExTransferXMLtoDB);
            }
            finally
            {
                if (intReturnValue == 1)
                    dtrUpdate.Rollback();
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return intReturnValue;
        }
        private int GetDictXMLFiles(string pstrTrialName, string strPath, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string[] fileList = Directory.GetFiles(strPath);
            string strTempFileName = string.Empty;
            DataTable dtblDictionary = null;
            int intReturn = 0;
            try
            {
                strSQL = "";
                strSQL = "SELECT DISTINCT DICTNAME, DICT_CODE FROM CODEDTERMS";
                dtblDictionary = new DataTable();
                dtblDictionary = pobjDBHelper.FillDataTable(strSQL.ToString());
                foreach (DataRow drow in dtblDictionary.Rows)
                {
                    foreach (string strFileName in fileList)
                    {
                        strTempFileName = Path.GetFileNameWithoutExtension(strFileName);
                        if (drow["DICT_CODE"].ToString().Replace(" ", "").ToUpper() == strTempFileName.ToUpper())
                        {
                            int intValue = ParseDictXMLFile(pstrTrialName, strFileName, pobjDBHelper, dtrUpdate);
                            if (intValue == 1)
                            {
                                intReturn = 1;
                            }
                        }
                    }
                }
                intReturn = 0;
            }
            catch (Exception ExGetDictXMLFiles)
            {
                intReturn = 1;
                AccLogHandler.LogException(pstrTrialName, ExGetDictXMLFiles);
            }
            finally
            {
                if (dtblDictionary != null)
                    dtblDictionary.Dispose();
            }
            return intReturn;
        }
        private int ParseDictXMLFile(string pstrTrialName, string strFileName, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            int intReturn = 0;
            try
            {
                // Load xml document
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(strFileName);
                XmlNodeList xNodeLst = xmlDoc.GetElementsByTagName("table");

                // Forming table name
                strFileName = Path.GetFileNameWithoutExtension(strFileName);

                // Parse xml nodes
                foreach (XmlNode xNode in xNodeLst)
                {
                    XmlNodeList xNodeChildLst = xNode.ChildNodes;

                    // Get table name
                    string strTableName = xNode.Attributes[0].Value;
                    strTableName = strTableName.Substring(0, strTableName.IndexOf("_"));
                    if (strTableName.ToUpper().Equals("ALT") == true)
                    {
                        strSQL = "";
                        strSQL = "UPDATE CODEDTERMS SET DICT_JOINCODE = '" + xNode.Attributes[1].Value.ToUpper() + "' WHERE DICT_CODE='" + strFileName + "'";
                        int intResult = pobjDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                    }
                    strTableName = strFileName + "_" + strTableName;
                    strTableName = strTableName.Replace(".", "");
                    strTableName = strTableName.Replace(" ", "");
                    // Form a create query

                    string strCreateQuery = "CREATE TABLE " + strTableName;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strCreateQuery +=" (JOIN_CODE VARCHAR2(20) NOT NULL,";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strCreateQuery += " (JOIN_CODE [VARCHAR](20) NOT NULL,";
                    }
                    
                    foreach (XmlNode xChildNode in xNodeChildLst)
                    {
                        string strVal = xChildNode.Attributes[1].Value;
                        if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {                            
                            strVal = strVal.Replace("varchar2", "[varchar]");
                        }
                        strCreateQuery += xChildNode.Attributes[0].Value + " " + strVal + ",";
                    }
                    strCreateQuery = strCreateQuery.TrimEnd(',');
                    strCreateQuery += ")";

                    // call creatDictTableOrIndex method to create table
                    strSQL = "";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL = "SELECT COUNT(*) FROM USER_TABLES WHERE TABLE_NAME = '"+strTableName.ToUpper()+"'";
                    }
                    else
                    {
                        strSQL = "SELECT COUNT(*) FROM [SYS].[SYSOBJECTS] WHERE [NAME]='" + strTableName.ToUpper() + "'";
                    }
                    int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL));

                    if (intCount > 0)
                    {
                        strSQL = "";
                        strSQL = "DROP TABLE " + strTableName;
                        int intVal = pobjDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                    }
                    int intValCreate = pobjDBHelper.ExecuteNonQuery(strCreateQuery.ToString(), dtrUpdate);

                    // call creatDictTableOrIndex method to create Index
                    string strIndexQuery = "CREATE INDEX " + strTableName + "INDEX ON " + strTableName + "(JOIN_CODE)";
                    int intValIndex = pobjDBHelper.ExecuteNonQuery(strIndexQuery.ToString(), dtrUpdate);
                }
                intReturn = 0;
            }
            catch (Exception ExParseDictXMLFile)
            {
                intReturn = 1;
                AccLogHandler.LogException(pstrTrialName, ExParseDictXMLFile);
            }
            finally
            {
            }
            return intReturn;
        }
        private int InsertDictStatus(string pstrTrialName, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            int intReturn = 0;
            strSQL = "";
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "DECLARE " +
                                    "counter BINARY_INTEGER := 0; " +
                                    "BEGIN " +
                                    "DELETE FROM DICT_STATUS; " +
                                    "FOR DICTID_MY IN (SELECT DISTINCT DICTID FROM CODEDTERMS) " +
                                    "LOOP " +
                                    "counter := counter + 1; " +
                                    "INSERT INTO DICT_STATUS ( DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS ) VALUES (counter, DICTID_MY.DICTID, 'TOP', '1'); " +
                                    "counter := counter + 1; " +
                                    "INSERT INTO DICT_STATUS ( DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS ) VALUES (counter, DICTID_MY.DICTID, 'STRONG', '1'); " +
                                    "counter := counter + 1; " +
                                    "INSERT INTO DICT_STATUS ( DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS ) VALUES (counter, DICTID_MY.DICTID, 'ALL', '1'); " +
                                    "counter := counter + 1; " +
                                    "INSERT INTO DICT_STATUS ( DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS ) VALUES (counter, DICTID_MY.DICTID, 'FOR REVIEW', '2'); " +
                                    "counter := counter + 1; " +
                                    "INSERT INTO DICT_STATUS ( DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS ) VALUES (counter, DICTID_MY.DICTID, 'PROVISIONAL', '2'); " +
                                    "counter := counter + 1; " +
                                    "INSERT INTO DICT_STATUS ( DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS ) VALUES (counter, DICTID_MY.DICTID, 'COMPLETED', '2'); " +
                                    "END LOOP; " +
                                    "END;";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "DECLARE @counter INT; " +
                            "DECLARE @DICTID INT; " +
                            "   SET @counter = 0; " +
                            "   DELETE FROM DICT_STATUS; " +
                            "   DECLARE @cursor_for_inline_select CURSOR; " +
                            "   SET @cursor_for_inline_select = CURSOR FOR SELECT DISTINCT DICTID FROM CODEDTERMS; " +
                            "   OPEN @cursor_for_inline_select; " +
                            "   FETCH NEXT FROM  @cursor_for_inline_select INTO @DICTID; " +
                            "   WHILE @@FETCH_STATUS = 0 " +
                            "   BEGIN " +
                            "       SELECT @counter  = @counter + 1 ; " +
                            "       INSERT INTO  DICT_STATUS (DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS) VALUES(@counter, @DICTID, 'TOP', '1');  " +
                            "       SELECT @counter  = @counter + 1; " +
                            "       INSERT INTO  DICT_STATUS (DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS) VALUES(@counter, @DICTID, 'STRONG', '1');  " +
                            "       SELECT @counter  = @counter + 1; " +
                            "       INSERT INTO  DICT_STATUS (DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS) VALUES(@counter, @DICTID, 'ALL', '1'); " +
                            "       SELECT @counter  = @counter + 1; " +
                            "       INSERT INTO  DICT_STATUS (DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS) VALUES(@counter, @DICTID, 'FOR REVIEW', '2'); " +
                            "       SELECT @counter  = @counter + 1; " +
                            "       INSERT INTO  DICT_STATUS (DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS) VALUES(@counter, @DICTID, 'PROVISIONAL', '2'); " +
                            "       SELECT @counter  = @counter + 1; " +
                            "       INSERT INTO  DICT_STATUS (DICTSTSSEQ, DICTID, DICT_STATUS, SUGG_CODING_STATUS) VALUES(@counter, @DICTID, 'COMPLETED', '2'); " +
                            "   FETCH NEXT FROM  @cursor_for_inline_select INTO @DICTID; " +
                            "   END; " +
                            "   CLOSE @cursor_for_inline_select; " +
                            "   DEALLOCATE @cursor_for_inline_select;";
                }
                int intResult = pobjDBHelper.ExecuteNonQuery(strSQL.ToString(), dtrUpdate);
                intReturn = 0;
            }
            catch (Exception ExInsertDictStatus)
            {
                intReturn = 1;
                AccLogHandler.LogException(pstrTrialName, ExInsertDictStatus);
            }
            finally
            {
            }
            return intReturn;
        }

        private int GenerateMRXMLFileNames(string pstrTrialName, string strXMLFileDirectory)
        {
            m_arrLstMRXMLFileName = new ArrayList();
            string strExt = string.Empty;
            int intReturn = 0;
            try
            {
                string[] fileList = Directory.GetFiles(strXMLFileDirectory);
                foreach (string fileName in fileList)
                {
                    strExt = Path.GetExtension(fileName);
                    if (strExt == ".xml")
                    {
                        int intFileNameStartIndex = fileName.LastIndexOf("\\");
                        string ActualfileName = fileName.Substring(intFileNameStartIndex + 1);
                        if (ActualfileName.StartsWith("MR-"))
                            m_arrLstMRXMLFileName.Add(fileName);
                    }
                }
                intReturn = 0;
            }
            catch (Exception ExGenerateMRXMLFileNames)
            {
                AccLogHandler.LogException(pstrTrialName, ExGenerateMRXMLFileNames);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

        private int ClearAllTables(string pstrTrialName, int pintVersionID, string pstrDeploymentType)
        {
            m_arrLstGeneratedQueries = new ArrayList();
            int intReturn = 0;
            string strAppendVersionID = " WHERE VERSIONID= " + pintVersionID;
            try
            {
                if (pstrDeploymentType == "0")
                {
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLMRTABLEDETAILS");
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLMRTABLECOLUMNDETAILS");
                    m_arrLstGeneratedQueries.Add("DELETE FROM RULEDETAILS");
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLVISITLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLSECTIONLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLVISITSECTIONSLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM RULEVISITSECTIONFILEDLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLFIELDLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM FIELDIMAGECOORDINATES");
                    m_arrLstGeneratedQueries.Add("DELETE FROM EPRO_SECTION");
                    m_arrLstGeneratedQueries.Add("DELETE FROM EPRO_CTUSER WHERE UPPER(LOGINID) <> UPPER('EproAdmin')");
                    m_arrLstGeneratedQueries.Add("DELETE FROM VISITREMINDERLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLFOLLOWUPVISITDETAILS");
                    m_arrLstGeneratedQueries.Add("DELETE FROM CFFLOWRULESECTIONFIELDLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM CFORMFLOW");
                    m_arrLstGeneratedQueries.Add("DELETE FROM CFRULESECTIONFILEDLIST");

                }
                else if (pstrDeploymentType == "1")
                {
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLMRTABLEDETAILS" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLMRTABLECOLUMNDETAILS" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM RULEDETAILS" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLVISITLIST" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLSECTIONLIST" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLVISITSECTIONSLIST" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM RULEVISITSECTIONFILEDLIST" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLFIELDLIST" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM FIELDIMAGECOORDINATES" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM VISITREMINDERLIST");
                    m_arrLstGeneratedQueries.Add("DELETE FROM ALLFOLLOWUPVISITDETAILS" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM CFFLOWRULESECTIONFIELDLIST" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM CFORMFLOW" + strAppendVersionID);
                    m_arrLstGeneratedQueries.Add("DELETE FROM CFRULESECTIONFILEDLIST" + strAppendVersionID);
                }
                intReturn = 0;
            }
            catch (Exception ExClearAllTables)
            {
                AccLogHandler.LogException(pstrTrialName, ExClearAllTables);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

        private int PopulateMRTableDetails(string pstrTrialName, int intVersionID, ref IDbTransaction dtrUpdate, ref DBHelper lobjDBHelper, string pstrDeploymentType)
        {
            int m_TableId;
            string m_TableName;
            int m_NoOfRows;
            string m_RowLabelText;
            string m_RowLabelVal;
            int m_NoOfColumns;
            int m_IsRowPropagation;
            int m_IsGrowTable;
            int m_MaxRows;
            int m_RowsPerAction;
            int m_Attachments;
            int m_FldStatus;
            int m_QueryStatus;
            int m_Notes;
            int m_FldTabOrder;
            int m_sectionid;
            int m_MREType;

            int m_ColumnId;
            string m_MR_Col_Label;
            string m_Column_Name;
            string m_Col_Datatype;
            int m_Col_Max_Length;
            string m_Col_Help_String;
            string m_Col_Code_List;
            int m_Col_Sequence;
            string m_Col_Field_Datatype;
            string m_Column_Label;
            string m_Column_Codelistname;
            int m_Column_Disabled;
            int m_futureDate;
            string m_chkcolumnlabel;
            string m_displaytype;
            string lstrPartialDate;
            int intReturn = 0;
            try
            {
                XmlDocument xmlMRTableDoc;
                XmlDocument xmlColumnDetDoc;
                XmlNode MRTableNode;
                XmlNode MRTableColumnNode;

                string strdocPath = "";
                int intMR_ID = 0;

                // Code changes for tableid and use the same table ids for form versioning tables.
                int lintNewMRID = 0;
                Dictionary<string, int> ldicTableIDs = new Dictionary<string, int>();
                if (pstrDeploymentType == "1")
                {
                    // Get the tableid and use the same table ids for form versioning tables.
                    using (IDataReader dr = lobjDBHelper.ExecuteDataReader("select distinct TABLEID, TABLENAME from ALLMRTABLEDETAILS order by TABLEID", new DBParameterCollection(), dtrUpdate))
                    {
                        using (DataTable dt2 = new DataTable())
                        {
                            dt2.Load(dr);
                            foreach (DataRow r in dt2.Rows)
                            {
                                int lintTblID = Convert.ToInt32(r["TABLEID"]);
                                string lstrTblNm = Convert.ToString(r["TABLENAME"]).ToLower();
                                if (ldicTableIDs.ContainsKey(lstrTblNm) == false)
                                    ldicTableIDs.Add(lstrTblNm, lintTblID);
                                lintNewMRID = Math.Max(lintNewMRID, lintTblID); // get the max table id to genernate new table ids
                            }
                        }
                    }

                    // code to remove remove deployed table entries from m_arrLstMRXMLFileName array becuase this list contains all the files in the "deployed forms" folder.
                    using (IDataReader drMR = lobjDBHelper.ExecuteDataReader("select distinct XMLFILENAME from ALLMRTABLEDETAILS", new DBParameterCollection(), dtrUpdate))
                    {
                        using (DataTable dt = new DataTable())
                        {
                            dt.Load(drMR);
                            foreach (DataRow r2 in dt.Rows)
                            {
                                string lstrXmlFileName = @"\" + Convert.ToString(r2["XMLFILENAME"]);
                                string lstrRmoveFileNm = string.Empty;
                                foreach (string strFileName in m_arrLstMRXMLFileName)
                                {
                                    if (strFileName.EndsWith(lstrXmlFileName) == true)
                                    {
                                        lstrRmoveFileNm = strFileName;
                                        break;
                                    }
                                }

                                if (lstrRmoveFileNm.Length > 0)
                                {
                                    m_arrLstMRXMLFileName.Remove(lstrRmoveFileNm);  // remove deployed table entries becuase this list contains all the files in the folder
                                }
                            }
                        }
                    }
                }

                for (int i = 0; i < m_arrLstMRXMLFileName.Count; i++)
                {
                    strdocPath = m_arrLstMRXMLFileName[i].ToString();
                    FileStream docIn = new FileStream(strdocPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                    xmlMRTableDoc = new XmlDocument();
                    xmlMRTableDoc.XmlResolver = null;
                    xmlMRTableDoc.Load(docIn);

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_id");
                    m_TableId = System.Convert.ToInt32(MRTableNode.InnerText.Trim());

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_Table_name");
                    m_TableName = MRTableNode.InnerText.Trim();

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_rows");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_NoOfRows = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_NoOfRows = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_row_label");
                    m_RowLabelText = MRTableNode.InnerText.Trim();

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_row_label_value ");
                    m_RowLabelVal = MRTableNode.InnerText.Trim();

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_columns");

                    if (MRTableNode.InnerText.Trim() != "")
                        m_NoOfColumns = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_NoOfColumns = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_row_propagation");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_IsRowPropagation = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_IsRowPropagation = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_grow_table");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_IsGrowTable = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_IsGrowTable = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_max_rows");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_MaxRows = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_MaxRows = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/mr_rowsper_action");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_RowsPerAction = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_RowsPerAction = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/row/mr_attachments");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_Attachments = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_Attachments = -1;


                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/row/mr_FldStatus");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_FldStatus = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_FldStatus = -1;


                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/row/mr_QueryStatus");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_QueryStatus = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_QueryStatus = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/row/mr_Notes");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_Notes = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_Notes = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/tab_order");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_FldTabOrder = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_FldTabOrder = -1;

                    MRTableNode = xmlMRTableDoc.SelectSingleNode("/mr/sectionid");
                    if (MRTableNode.InnerText.Trim() != "")
                        m_sectionid = System.Convert.ToInt32(MRTableNode.InnerText.Trim());
                    else
                        m_sectionid = -1;

                    query = "INSERT INTO ALLMRTABLEDETAILS (TABLEID, TABLENAME, NOOFROWS, ROWLABELTEXT, ROWLABELVALUE, " +
                            "NOOFCOLUMNS, ROWPROPAGATION, GROWTABLE, MAXROWS, ROWSPERACTION, ATTACHMENTS, FLDSTATUS, " +
                            "QUERYSTATUS, NOTES, FLDTABORDER, XMLFILENAME,SECTIONID,VERSIONID,MRETYPE) VALUES (";

                    string lstrTblNmTmp = m_TableName.ToLower();
                    if (ldicTableIDs.ContainsKey(lstrTblNmTmp))
                        intMR_ID = ldicTableIDs[lstrTblNmTmp];
                    else
                    {
                        lintNewMRID++;
                        intMR_ID = lintNewMRID;
                        ldicTableIDs.Add(lstrTblNmTmp, intMR_ID);
                    }

                    query += intMR_ID + ",";

                    if (m_TableName != "")
                        query += "'" + m_TableName + "',";
                    else
                        query += "NULL,";

                    if (m_NoOfRows > -1)
                        query += m_NoOfRows + ",";
                    else
                        query += "NULL,";


                    if (m_RowLabelText != "")
                        query += "'" + m_RowLabelText + "',";
                    else
                        query += "NULL,";


                    if (m_RowLabelVal != "")
                        query += "'" + m_RowLabelVal + "',";
                    else
                        query += "NULL,";


                    if (m_NoOfColumns > -1)
                        query += m_NoOfColumns + ",";
                    else
                        query += "NULL,";


                    query += "NULL,";


                    if (m_IsGrowTable > -1)
                        query += m_IsGrowTable + ",";
                    else
                        query += "NULL,";


                    if (m_MaxRows > -1)
                        query += m_MaxRows + ",";
                    else
                        query += "NULL,";


                    if (m_RowsPerAction > -1)
                        query += m_RowsPerAction + ",";
                    else
                        query += "NULL,";


                    if (m_Attachments > -1)
                        query += m_Attachments + ",";
                    else
                        query += "NULL,";

                    if (m_FldStatus > -1)
                        query += m_FldStatus + ",";
                    else
                        query += "NULL,";

                    if (m_QueryStatus > -1)
                        query += m_QueryStatus + ",";
                    else
                        query += "NULL,";

                    if (m_Notes > -1)
                        query += m_Notes + ",";
                    else
                        query += "NULL,";

                    if (m_FldTabOrder > -1)
                        query += m_FldTabOrder + ",";
                    else
                        query += "NULL,";

                    query += "'" + strdocPath.Substring(strdocPath.LastIndexOf("\\") + 1) + "',";

                    if (m_sectionid > -1)
                        query += m_sectionid + ",";
                    else
                        query += "NULL,";

                    query += intVersionID + ",";

                    if (m_IsRowPropagation > 0)
                        m_MREType = 1;
                    else
                        m_MREType = 2;

                    query += m_MREType + ")";
                    m_arrLstGeneratedQueries.Add(query);
                    //Get a list of all XmlNodes with the TAG Column
                    XmlNodeList ColumnList = xmlMRTableDoc.GetElementsByTagName("column");
                    //Iterate through the Nodes for MR table column details
                    if (ColumnList.Count > 0)
                    {
                        for (int j = 0; j < ColumnList.Count; j++)
                        {
                            xmlColumnDetDoc = new XmlDocument();
                            xmlColumnDetDoc.XmlResolver = null;
                            xmlColumnDetDoc.LoadXml(ColumnList.Item(j).OuterXml.ToString());

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/column_id");
                            m_ColumnId = System.Convert.ToInt32(MRTableColumnNode.InnerText.Trim());

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/mr_col_label");
                            m_MR_Col_Label = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/column_name");
                            m_Column_Name = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/data_type");
                            m_Col_Datatype = MRTableColumnNode.InnerText.Trim();


                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/max_length");
                            if (MRTableNode.InnerText.Trim() != "")
                                m_Col_Max_Length = System.Convert.ToInt32(MRTableColumnNode.InnerText.Trim());
                            else
                                m_Col_Max_Length = -1;

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/help_string");
                            m_Col_Help_String = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/code_list");
                            m_Col_Code_List = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/column_sequence");
                            if (MRTableNode.InnerText.Trim() != "")
                                m_Col_Sequence = System.Convert.ToInt32(MRTableColumnNode.InnerText.Trim());
                            else
                                m_Col_Sequence = -1;

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/field_datatype");
                            m_Col_Field_Datatype = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/column_label");
                            m_Column_Label = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/column_codelistname");
                            m_Column_Codelistname = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/column_disabled");
                            if (MRTableNode.InnerText.Trim() != "")
                                m_Column_Disabled = System.Convert.ToInt32(MRTableColumnNode.InnerText.Trim());
                            else
                                m_Column_Disabled = -1;

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/future_date");
                            if (MRTableNode.InnerText.Trim() != "")
                                m_futureDate = System.Convert.ToInt32(MRTableColumnNode.InnerText.Trim());
                            else
                                m_futureDate = -1;

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/chkColumn_label");
                            m_chkcolumnlabel = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/display_type");
                            m_displaytype = MRTableColumnNode.InnerText.Trim();

                            MRTableColumnNode = xmlColumnDetDoc.SelectSingleNode("/column/partialdate");
                            lstrPartialDate = MRTableColumnNode.InnerText.Trim();

                            query = "INSERT INTO ALLMRTABLECOLUMNDETAILS (TABLEID, COLUMNID, COLUMNNAME, COLUMNDATATYPE, COLUMNMAXLENGTH, COLUMNHELPSTRING, COLUMNCODELISTNAME, COLUMNSEQUENCE, COLUMNFIELDDATATYPE, COLUMNLABEL, COLUMNDISABLED, FUTUREDATE,CHKBOXCOLUMNLABEL, DISPLAYTYPE,PARTIALDATE,VERSIONID) VALUES (";

                            query += intMR_ID + ",";
                            query += m_ColumnId + ",";


                            if (m_Column_Name != "")
                                query += "'" + m_Column_Name + "',";
                            else
                                query += "NULL,";

                            if (m_Col_Datatype != "")
                                query += "'" + m_Col_Datatype + "',";
                            else
                                query += "NULL,";

                            if (m_Col_Max_Length > -1)
                                query += m_Col_Max_Length + ",";
                            else
                                query += "NULL,";

                            if (m_Col_Help_String != "")
                                query += "'" + m_Col_Help_String + "',";
                            else
                                query += "NULL,";

                            if (m_Column_Codelistname != "")
                                query += "'" + m_Column_Codelistname + "',";
                            else
                                query += "NULL,";

                            if (m_Col_Sequence > -1)
                                query += m_Col_Sequence + ",";
                            else
                                query += "NULL,";

                            if (m_Col_Field_Datatype != "")
                                query += "'" + m_Col_Field_Datatype + "',";
                            else
                                query += "NULL,";

                            if (m_Column_Label != "")
                                query += "'" + m_Column_Label + "',";
                            else
                                query += "NULL,";

                            if (m_Column_Disabled > -1)
                                query += m_Column_Disabled + ",";
                            else
                                query += "NULL,";

                            if (m_futureDate > -1)
                                query += m_futureDate + ",";
                            else
                                query += "0,";

                            if (m_chkcolumnlabel != "")
                                query += "'" + m_chkcolumnlabel + "',";
                            else
                                query += "NULL,";

                            if (m_displaytype != "")
                                query += "'" + m_displaytype + "',";
                            else
                                query += "0,";

                            if (lstrPartialDate != "")
                                query += "'" + lstrPartialDate + "',";
                            else
                                query += "0,";

                            query += intVersionID;
                            query += ")";

                            m_arrLstGeneratedQueries.Add(query);
                            MRTableColumnNode = null;
                            xmlColumnDetDoc = null;
                        }
                    }
                    ColumnList = null;
                    MRTableNode = null;
                    xmlMRTableDoc = null;
                    docIn.Close();
                }
                intReturn = 0;
            }
            catch (Exception ExPopulateMRTableDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateMRTableDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

        private int PopulateVisitDetails(string pstrTrialName, int pintVersionID, string strFormFileName)
        {
            int m_Visit_Id;
            string m_Visit_Name;
            string m_Visit_Label;
            int m_Visit_Type;
            int m_Is_Reminder_Required;
            int m_Days_From_Enrollment;
            int m_Visit_Window;
            int m_Visit_Order;
            int m_IsNotify;
            int m_FieldId;
            int m_ReminderId;
            int intReturn = 0;
            try
            {
                XmlDocument xmlFFDoc;
                XmlDocument xmlVisitDoc;
                XmlDocument xmlVisitDetDoc;
                XmlNode FormFlowNode;
                XmlNode VisitNode;

                FileStream docIn = new FileStream(strFormFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlFFDoc = new XmlDocument();
                xmlFFDoc.XmlResolver = null;
                xmlFFDoc.Load(docIn);
                FormFlowNode = xmlFFDoc.SelectSingleNode("form/formflow");
                xmlVisitDoc = new XmlDocument();
                xmlVisitDoc.XmlResolver = null;
                xmlVisitDoc.LoadXml(FormFlowNode.OuterXml.ToString());
                XmlNodeList VisitList = xmlVisitDoc.GetElementsByTagName("visit");
                //Iterate through the Nodes for Visit info
                if (VisitList.Count > 0)
                {
                    for (int i = 0; i < VisitList.Count; i++)
                    {
                        xmlVisitDetDoc = new XmlDocument();
                        xmlVisitDetDoc.XmlResolver = null;
                        xmlVisitDetDoc.LoadXml(VisitList.Item(i).OuterXml.ToString());

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_sequence");
                        if (VisitNode.InnerText.Trim() != "")
                            m_Visit_Id = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_Visit_Id = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_name");
                        m_Visit_Name = VisitNode.InnerText.Trim();

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_label");
                        m_Visit_Label = VisitNode.InnerText.Trim();

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_type");
                        if (VisitNode.InnerText.Trim() != "")
                            m_Visit_Type = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_Visit_Type = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/reminder_required");
                        if (VisitNode.InnerText.Trim() != "")
                            m_Is_Reminder_Required = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_Is_Reminder_Required = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/days_from_enrollment");
                        if (VisitNode.InnerText.Trim() != "")
                            m_Days_From_Enrollment = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_Days_From_Enrollment = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_window");
                        if (VisitNode.InnerText.Trim() != "")
                            m_Visit_Window = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_Visit_Window = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_order");
                        if (VisitNode.InnerText.Trim() != "")
                            m_Visit_Order = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_Visit_Order = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_notification");
                        if (VisitNode.InnerText.Trim() != "")
                            m_IsNotify = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_IsNotify = 1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_fieldid");
                        if (VisitNode.InnerText.Trim() != "")
                            m_FieldId = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_FieldId = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/reminder_visitid");
                        if (VisitNode.InnerText.Trim() != "")
                            m_ReminderId = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_ReminderId = -1;


                        query = "INSERT INTO ALLVISITLIST (VISITID, VISITNAME, VISITLABEL, VISITTYPE, REMINDERREQUIRED, DAYSFROMENROLLMENT, VISITWINDOW, VISITORDER, NOTIFY, FIELDID, REMINDERVISITID,VERSIONID) VALUES (";

                        if (m_Visit_Id > -1)
                            query += m_Visit_Id + ",";
                        else
                            query += "NULL,";

                        if (m_Visit_Name != "")
                            query += "'" + m_Visit_Name + "',";
                        else
                            query += "NULL,";

                        if (m_Visit_Label != "")
                            query += "'" + m_Visit_Label + "',";
                        else
                        {
                            if (m_Visit_Name != "")
                                query += "'" + m_Visit_Name + "',";
                            else
                                query += "NULL,";
                        }

                        if (m_Visit_Type > -1)
                            query += m_Visit_Type + ",";
                        else
                            query += "NULL,";

                        if (m_Is_Reminder_Required > -1)
                            query += m_Is_Reminder_Required + ",";
                        else
                            query += "NULL,";

                        if (m_Days_From_Enrollment > -1)
                            query += m_Days_From_Enrollment + ",";
                        else
                            query += "NULL,";

                        if (m_Visit_Window > -1)
                            query += m_Visit_Window + ",";
                        else
                            query += "NULL,";

                        if (m_Visit_Order > -1)
                            query += m_Visit_Order + ",";
                        else
                            query += "NULL,";

                        //Added by Satya for Notifications
                        if (m_IsNotify > -1)
                            query += m_IsNotify + ",";
                        else
                            query += "NULL,";

                        //Added by SPerumal for Visit Reminder 13-02-2009
                        if (m_FieldId > -1)
                            query += m_FieldId + ",";
                        else
                            query += "NULL,";

                        //Added by SPerumal for Visit Reminder Id on 16-02-2009
                        if (m_ReminderId > -1)
                            query += m_ReminderId + ",";
                        else
                            query += "NULL" + ",";

                        query += pintVersionID;
                        query += ")";

                        m_arrLstGeneratedQueries.Add(query);

                        //To extract form flow section data present under the visit node
                        XmlNodeList ffList = xmlVisitDetDoc.GetElementsByTagName("ff_section");
                        int retVal = PopulateVisitSectionDetails(pstrTrialName, pintVersionID, ffList, m_Visit_Id);
                        if (retVal > 0)
                        {
                            ffList = null;
                            docIn.Close();
                            docIn = null;
                            xmlFFDoc = null;
                            xmlVisitDoc = null;
                            xmlVisitDetDoc = null;
                            FormFlowNode = null;
                            VisitNode = null;
                            return 1;
                        }
                        ffList = null;
                    }
                }
                docIn.Close();
                docIn = null;
                xmlFFDoc = null;
                xmlVisitDoc = null;
                xmlVisitDetDoc = null;
                FormFlowNode = null;
                VisitNode = null;
                intReturn = 0;
            }
            catch (Exception ExPopulateVisitDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateVisitDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        private int PopulateFollowupVisitDetails(string pstrTrialName, int pintVersionID, string strFormFileName)
        {
            int m_Visit_Id;
            int m_Visit_Series_Type;
            int intReturn = 0;
            try
            {
                XmlDocument xmlFFDoc;
                //XmlDocument xmlVisitDoc;
                XmlDocument xmlVisitDetDoc;
                //XmlNode FormFlowNode;
                XmlNode VisitNode;

                FileStream docIn = new FileStream(strFormFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlFFDoc = new XmlDocument();
                xmlFFDoc.XmlResolver = null;
                xmlFFDoc.Load(docIn);
                XmlNodeList VisitList = xmlFFDoc.SelectNodes("form/formflow/visit[visit_type='4']");
                //Iterate through the Nodes for Visit info
                if (VisitList.Count > 0)
                {
                    for (int i = 0; i < VisitList.Count; i++)
                    {
                        xmlVisitDetDoc = new XmlDocument();
                        xmlVisitDetDoc.XmlResolver = null;
                        xmlVisitDetDoc.LoadXml(VisitList.Item(i).OuterXml.ToString());

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_sequence");
                        if (VisitNode.InnerText.Trim() != "")
                            m_Visit_Id = System.Convert.ToInt32(VisitNode.InnerText.Trim());
                        else
                            m_Visit_Id = -1;

                        VisitNode = xmlVisitDetDoc.SelectSingleNode("/visit/visit_series_type");

                        m_Visit_Series_Type = Convert.ToInt32(VisitNode.InnerText.Trim());


                        query = "INSERT INTO ALLFOLLOWUPVISITDETAILS (VISITID, SERIESTYPE ,VERSIONID) VALUES (";

                        if (m_Visit_Id > -1)
                            query += m_Visit_Id + ",";
                        else
                            query += "NULL,";

                        query += "'" + m_Visit_Series_Type + "',";
                        query += pintVersionID;
                        query += ")";

                        m_arrLstGeneratedQueries.Add(query);
                    }
                }
                docIn.Close();
                docIn = null;
                xmlFFDoc = null;
                //xmlVisitDoc = null;
                xmlVisitDetDoc = null;
                //FormFlowNode = null;
                VisitNode = null;
                intReturn = 0;
            }
            catch (Exception ExPopulateVisitDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateVisitDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        private int PopulateConditionalFlowDetails(string pstrTrialName, int pintVersionID, string strFormFileName)
        {
            string strConditionID = string.Empty;
            string strConditionName = string.Empty;
            string strConditionText = string.Empty;
            string strVisitID = string.Empty;
            string strCurrSectionID = string.Empty;
            string strYesPathID = string.Empty;
            string strNoPathID = string.Empty;
            string strFlowObjectID = string.Empty;
            string strFromObjectID = string.Empty;
            string strDestObjectID = string.Empty;
            string strYesPathFlow = string.Empty;
            string strNoPathFlow = string.Empty;

            string strYesDestID = string.Empty;
            string strNoDestID = string.Empty;
            string strYesSectionID = string.Empty;
            string strNoSectionID = string.Empty;
            string query = string.Empty;
            int intReturn = 0;
            try
            {
                XmlDocument xmlFFDoc;

                FileStream docIn = new FileStream(strFormFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlFFDoc = new XmlDocument();
                xmlFFDoc.XmlResolver = null;
                xmlFFDoc.Load(docIn);

                //Fixed the Issue in Conditional Form Flow Details,
                XmlNodeList VisitList = xmlFFDoc.SelectNodes("form/formflow/visit");
                if (VisitList != null && VisitList.Count > 0)
                {
                    for (int iVisitIndex = 0; iVisitIndex < VisitList.Count; iVisitIndex++)
                    {
                        strVisitID = VisitList[iVisitIndex].SelectSingleNode("visit_sequence").InnerText.Trim();
                        XmlNodeList objCondList = VisitList[iVisitIndex].SelectNodes("condition");
                        if (objCondList != null && objCondList.Count > 0)
                        {
                            for (int i = 0; i < objCondList.Count; i++)
                            {
                                strConditionID = objCondList[i].SelectSingleNode("condition_id").InnerText.Trim();
                                strConditionName = objCondList[i].SelectSingleNode("condition_name").InnerText.Trim();
                                strConditionText = objCondList[i].SelectSingleNode("condition_text").InnerText.Trim();
                                strFlowObjectID = objCondList[i].SelectSingleNode("flowobject_id").InnerText.Trim();
                                strYesPathFlow = objCondList[i].SelectSingleNode("yes_path_id").InnerText.Trim();
                                strNoPathFlow = objCondList[i].SelectSingleNode("no_path_id").InnerText.Trim();

                                //Getting the Current SectionID
                                XmlNode objFlowCurrentPath = VisitList[iVisitIndex].SelectSingleNode("flowpath[destobject_id ='" + strFlowObjectID + "']");
                                if (objFlowCurrentPath != null)
                                {
                                    strFromObjectID = objFlowCurrentPath.SelectSingleNode("fromobject_id").InnerText.Trim();
                                    XmlNode objFlowCurrSection = VisitList[iVisitIndex].SelectSingleNode("ff_section[object_id='" + strFromObjectID + "']");
                                    if (objFlowCurrSection != null)
                                    {
                                        strCurrSectionID = objFlowCurrSection.SelectSingleNode("ff_section_id").InnerText.Trim();
                                    }
                                }

                                //Getting the Yes SectionID
                                XmlNode objFlowYesPath = VisitList[iVisitIndex].SelectSingleNode("flowpath[path_id='" + strYesPathFlow + "']");
                                if (objFlowYesPath != null)
                                {

                                    strYesDestID = objFlowYesPath.SelectSingleNode("destobject_id").InnerText.Trim();
                                    XmlNode objFlowSection = VisitList[iVisitIndex].SelectSingleNode("ff_section[object_id='" + strYesDestID + "']");
                                    if (objFlowSection != null)
                                    {
                                        strYesSectionID = objFlowSection.SelectSingleNode("ff_section_id").InnerText.Trim();
                                    }

                                }

                                //Getting the NO SectionID
                                XmlNode objFlowNoPath = VisitList[iVisitIndex].SelectSingleNode("flowpath[path_id='" + strNoPathFlow + "']");
                                if (objFlowNoPath != null)
                                {
                                    strNoDestID = objFlowNoPath.SelectSingleNode("destobject_id").InnerText.Trim();
                                    XmlNode objFlowSection = VisitList[iVisitIndex].SelectSingleNode("ff_section[object_id='" + strNoDestID + "']");
                                    if (objFlowSection != null)
                                    {
                                        strNoSectionID = objFlowSection.SelectSingleNode("ff_section_id").InnerText.Trim();
                                    }
                                }

                                query = "INSERT INTO CFORMFLOW (CONDITIONID,CONDITIONNAME,CONDITIONTEXT, VISITID, SECTIONID ,VERSIONID,YESSECTIONID,NOSECTIONID) VALUES (";
                                query += "'" + strConditionID + "',";
                                query += "'" + strConditionName + "',";
                                query += "'" + strConditionText + "',";
                                query += "'" + strVisitID + "',";
                                query += "'" + strCurrSectionID + "',";
                                query += "'" + pintVersionID + "',";
                                
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    if(strYesSectionID.Length>0)
                                        query += "'" + strYesSectionID + "',";
                                    else
                                        query += "null,";

                                    if (strNoSectionID.Length > 0)
                                        query += "'" + strNoSectionID + "'";
                                    else
                                        query += "null";
                                }
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    if (strYesSectionID.Length < 1)
                                        strYesSectionID = "null";
                                    query = query + strYesSectionID;

                                    if (strNoSectionID.Length < 1)
                                        strNoSectionID = "null";
                                    query = query + "," + strNoSectionID;
                                }
                                query += ")";

                                m_arrLstGeneratedQueries.Add(query);
                            }
                        }

                    }
                }

                docIn.Close();
                docIn = null;
                xmlFFDoc = null;
                intReturn = 0;
            }
            catch (Exception ExPopulateVisitDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateVisitDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        private int PopulateVisitSectionDetails(string pstrTrialName, int pintVersionID, XmlNodeList ffList, int visitid)
        {
            int m_Section_Id;
            int m_Object_Id;
            int m_Is_Section_Completion_Required;
            int m_Is_Sec_Reminder_Required;
            int intReturn = 0;
            try
            {
                if (ffList.Count > 0)
                {
                    XmlNode ffNode;
                    XmlDocument xmlffDetDoc;
                    int count = 0;
                    for (int i = 0; i < ffList.Count; i++)
                    {
                        xmlffDetDoc = new XmlDocument();
                        xmlffDetDoc.XmlResolver = null;
                        xmlffDetDoc.LoadXml(ffList.Item(i).OuterXml.ToString());

                        ffNode = xmlffDetDoc.SelectSingleNode("/ff_section/ff_section_id");
                        if (ffNode.InnerText.Trim() != "")
                            m_Section_Id = System.Convert.ToInt32(ffNode.InnerText.Trim());
                        else
                            m_Section_Id = -1;

                        ffNode = xmlffDetDoc.SelectSingleNode("/ff_section/object_id");
                        if (ffNode.InnerText.Trim() != "")
                            m_Object_Id = System.Convert.ToInt32(ffNode.InnerText.Trim());
                        else
                            m_Object_Id = -1;

                        ffNode = xmlffDetDoc.SelectSingleNode("/ff_section/section_completion_required");
                        if (ffNode.InnerText.Trim() != "")
                            m_Is_Section_Completion_Required = System.Convert.ToInt32(ffNode.InnerText.Trim());
                        else
                            m_Is_Section_Completion_Required = -1;

                        ffNode = xmlffDetDoc.SelectSingleNode("/ff_section/sec_reminder_required");
                        if (ffNode.InnerText.Trim() != "")
                            m_Is_Sec_Reminder_Required = System.Convert.ToInt32(ffNode.InnerText.Trim());
                        else
                            m_Is_Sec_Reminder_Required = -1;

                        query = "INSERT INTO ALLVISITSECTIONSLIST (VISITID, TABORDER, SECTIONID, OBJECT_ID, SECTIONCOMPLETIONREQUIRED, SECREMINDERREQUIRED,VERSIONID) VALUES (";
                        query += visitid + "," + ++count + ",";

                        if (m_Section_Id > -1)
                            query += m_Section_Id + ",";
                        else
                            query += "NULL,";

                        if (m_Object_Id > -1)
                            query += m_Object_Id + ",";
                        else
                            query += "NULL,";

                        if (m_Is_Section_Completion_Required > -1)
                            query += m_Is_Section_Completion_Required + ",";
                        else
                            query += "NULL,";

                        if (m_Is_Sec_Reminder_Required > -1)
                            query += m_Is_Sec_Reminder_Required + "";
                        else
                            query += "NULL";

                        query += "," + pintVersionID + ")";

                        m_arrLstGeneratedQueries.Add(query);
                    }
                    ffNode = null;
                    xmlffDetDoc = null;
                }
                intReturn = 0;
            }
            catch (Exception ExPopulateVisitSectionDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateVisitSectionDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        private int PopulateSectionDetails(string pstrTrialName, int pintVersionID, string strFormFileName)
        {
            int m_Section_Id;
            string m_Section_Name;
            string m_Section_Label;
            //int m_Is_Ivr_Enabled;
            int m_PageNo;
            int m_IsNotify;
            int m_IsOptional;
            int m_IsHidden;
            string m_EsigReq;
            string m_EsigText;
            int intReturn = 0;
            try
            {

                XmlDocument xmlSecDoc;
                XmlDocument xmlSecDetDoc;
                XmlNode SectionNode;

                FileStream docIn = new FileStream(strFormFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlSecDoc = new XmlDocument();
                xmlSecDoc.XmlResolver = null;
                xmlSecDoc.Load(docIn);

                //reading form level esign tag from CRF xml
                XmlNode esigNode = xmlSecDoc.SelectSingleNode("form/esign");
                if (esigNode != null)
                    m_arrLstGeneratedQueries.Add("UPDATE DEPLOYEDFORMSECDTLS SET ESIGREQ = 'RQ', ESIGTEXT = '" + esigNode.InnerText + "' WHERE VERSIONID = " + pintVersionID);
                else
                    m_arrLstGeneratedQueries.Add("UPDATE DEPLOYEDFORMSECDTLS SET ESIGREQ = 'NA', ESIGTEXT = NULL WHERE VERSIONID = " + pintVersionID);

                esigNode = null;

                XmlNodeList SecList = xmlSecDoc.GetElementsByTagName("section");
                //Iterate through the Nodes for section info
                if (SecList.Count > 0)
                {
                    for (int i = 0; i < SecList.Count; i++)
                    {
                        xmlSecDetDoc = new XmlDocument();
                        xmlSecDetDoc.XmlResolver = null;
                        xmlSecDetDoc.LoadXml(SecList.Item(i).OuterXml.ToString());
                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/section_id");
                        m_Section_Id = System.Convert.ToInt32(SectionNode.InnerText.Trim());

                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/section_name");
                        m_Section_Name = SectionNode.InnerText.Trim();

                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/sec_form/sec_form_optional");
                        m_IsOptional = Convert.ToInt32(SectionNode.InnerText.Trim());

                        // Added for new column Hidden by SPerumal
                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/sec_form/sec_form_hidden");
                        m_IsHidden = Convert.ToInt32(SectionNode.InnerText.Trim());
                        // Added for new column Hidden by SPerumal

                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/section_label");
                        m_Section_Label = SectionNode.InnerText.Trim();

                        //Added by Saranya for CR#791(CRF page number from DWB)
                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/sec_form/pageno");
                        m_PageNo = Convert.ToInt32(SectionNode.InnerText.Trim());
                        //Ends here - Saranya

                        //Added by Satya for Section Notifications
                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/sec_form/sec_form_notification");
                        if (SectionNode.InnerText.Trim() != "")
                            m_IsNotify = System.Convert.ToInt32(SectionNode.InnerText.Trim());
                        else
                            m_IsNotify = 1;
                        //End - Satya

                        SectionNode = xmlSecDetDoc.SelectSingleNode("/section/esign");
                        if (SectionNode == null)
                        {
                            m_EsigReq = "NA";
                            m_EsigText = "";
                        }
                        else
                        {
                            m_EsigReq = "RQ";
                            m_EsigText = SectionNode.InnerText.Trim();
                        }

                        int m_sectionType = 0;
                        XmlNodeList fieldMRNodes = xmlSecDetDoc.SelectNodes("/section/field[data_type='M']");
                        XmlNodeList fieldNodes = xmlSecDetDoc.SelectNodes("/section/field[data_type!='M']");
                        if (fieldMRNodes.Count > 0 && fieldNodes.Count > 0)
                            m_sectionType = 1;
                        if (fieldMRNodes.Count > 0 && fieldNodes.Count == 0)
                            m_sectionType = 2;


                        // TO ADD RECORDS TO ALLSECTIONLIST TABLE
                        query = "INSERT INTO ALLSECTIONLIST (SECTIONID, SECTIONNAME, SECTIONLABEL, NOTIFY, OPTIONAL, HIDDEN, PAGENO, ESIGREQ, ESIGTEXT, VERSIONID,SECTIONTYPE ) VALUES (";
                        query += m_Section_Id + ",";

                        if (m_Section_Name != "")
                            query += "'" + m_Section_Name + "',";
                        else
                            query += "NULL,";

                        if (m_Section_Label != "")
                            query += "'" + m_Section_Label + "',";
                        else
                            query += "NULL,";

                        //Added by Satya for Notifications
                        if (m_IsNotify > -1)
                            query += "'" + m_IsNotify + "',";
                        else
                            query += "NULL,";

                        query += m_IsOptional + ",";

                        query += m_IsHidden + ",";

                        query += m_PageNo + ",";

                        query += "'" + m_EsigReq + "',";

                        query += "'" + m_EsigText + "'";


                        query += "," + pintVersionID + ",";
                        query += m_sectionType + ")";

                        m_arrLstGeneratedQueries.Add(query);

                        //To extract field data present under the section node
                        XmlNodeList FieldList = xmlSecDetDoc.GetElementsByTagName("field");
                        int retVal = PopulateFieldDetails(pstrTrialName, pintVersionID, FieldList, m_Section_Id);
                        if (retVal > 0)
                        {
                            FieldList = null;
                            docIn.Close();
                            intReturn = 1;
                        }
                        FieldList = null;
                    }
                }
                docIn.Close();
                docIn = null;
                SecList = null;
                SectionNode = null;
                xmlSecDoc = null;
                intReturn = 0;
            }
            catch (Exception ExPopulateSectionDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateSectionDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        
        private int PopulateFieldDetails(string pstrTrialName, int pintVersionID, XmlNodeList FieldList, int SectionId)
        {
            int m_Field_Id;
            string m_Field_Label;
            string m_Field_Name;
            string m_Field_Value;
            string m_ColumnName;
            string m_CodeList = string.Empty;
            string m_Data_Type;
            int m_Max_Len;
            string m_Table_Type;
            string m_Help_String;
            string m_Error_String;
            string m_Is_Disable_Field;
            string lstrPartialDate;
            int intReturn = 0;
            string lstrControlType;
            try
            {
                if (FieldList.Count > 0)
                {
                    XmlNode FieldNode;
                    XmlDocument xmlFieldDetDoc;

                    for (int i = 0; i < FieldList.Count; i++)
                    {
                        m_CodeList = string.Empty;
                        m_Help_String = string.Empty;
                        m_Error_String = string.Empty;

                        xmlFieldDetDoc = new XmlDocument();
                        xmlFieldDetDoc.XmlResolver = null;
                        xmlFieldDetDoc.LoadXml(FieldList.Item(i).OuterXml.ToString());

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/field_id");
                        m_Field_Id = System.Convert.ToInt32(FieldNode.InnerText.Trim());

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/field_label");
                        if (FieldNode.InnerText.Trim() == null)
                        {
                            m_Field_Label = FieldNode.InnerText.Trim();
                        }
                        else
                        {
                            m_Field_Label = FieldNode.InnerText.Trim().Replace("'", "''");
                        }


                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/field_name");
                        m_Field_Name = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/ControlType");
                        lstrControlType = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/field_value");
                        if (FieldNode.InnerText.Trim() == null)
                        {
                            m_Field_Value = FieldNode.InnerText.Trim();
                        }
                        else
                        {
                            m_Field_Value = FieldNode.InnerText.Trim().Replace("'", "''");
                        }

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/columnname");
                        m_ColumnName = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/codelist");
                        if (FieldNode != null)
                        {
                            if (FieldNode.InnerText.Trim() == null)
                            {
                                m_CodeList = FieldNode.InnerText.Trim();
                            }
                            else
                            {
                                m_CodeList = FieldNode.InnerText.Trim().Replace("'", "''");
                            }
                        }

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/data_type");
                        m_Data_Type = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/max_len");
                        if (FieldNode.InnerText.Trim() != "")
                            m_Max_Len = System.Convert.ToInt32(FieldNode.InnerText.Trim());
                        else
                            m_Max_Len = -1;

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/table_type");
                        m_Table_Type = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/help_string");
                        m_Help_String = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/error_string");
                        m_Error_String = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/disable_field");
                        m_Is_Disable_Field = FieldNode.InnerText.Trim();

                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/partialdate/value");
                        lstrPartialDate = FieldNode.InnerText.Trim();

                        //query = "INSERT INTO ALLFIELDLIST (FIELDID, SECTIONID, FIELDLABEL, FIELDNAME, COLUMNNAME, CODELIST, DATATYPE, MAXLEN, TABLETYPE, HELPSTRING,ERRORSTRING,ISDISABLEFIELD,CONTROLTYPE,PARTIALDATE,VERSIONID) VALUES (";
                        query = "INSERT INTO ALLFIELDLIST (FIELDID, SECTIONID, FIELDLABEL, FIELDNAME, COLUMNNAME, CODELIST, DATATYPE, MAXLEN, TABLETYPE, HELPSTRING,ERRORSTRING,ISDISABLEFIELD,CONTROLTYPE,PARTIALDATE,VERSIONID,TABORDER) VALUES (";
                        //query = "INSERT INTO ALLFIELDLIST (FIELDID, SECTIONID, FIELDLABEL, FIELDNAME, COLUMNNAME, CODELIST, DATATYPE, MAXLEN, TABLETYPE, HELPSTRING,ERRORSTRING,ISDISABLEFIELD,VERSIONID) VALUES (";
                        //query += m_Field_Id.ToString().Remove(0, SectionId.ToString().Length - 1) + ",";
                        query += m_Field_Id.ToString() + ",";
                        query += SectionId + ",";

                        if (m_Field_Label != "")
                            query += "'" + m_Field_Label + "',";
                        else
                            query += "NULL,";

                        if (m_Field_Name != "")
                            query += "'" + m_Field_Name + "',";
                        else
                            query += "NULL,";

                        if (m_ColumnName != "")
                            query += "'" + m_ColumnName + "',";
                        else
                            query += "NULL,";

                        if (m_CodeList != "")
                            query += "'" + m_CodeList + "',";
                        else
                            query += "NULL,";

                        if (m_Data_Type != "")
                            query += "'" + m_Data_Type + "',";
                        else
                            query += "NULL,";

                        if (m_Max_Len > -1)
                            query += m_Max_Len + ",";
                        else
                            query += "NULL,";

                        if (m_Table_Type != "")
                            query += "'" + m_Table_Type + "',";
                        else
                            query += "NULL,";

                        if (m_Help_String != "")
                            query += "'" + m_Help_String + "',";
                        else
                            query += "NULL,";

                        if (m_Error_String != "")
                            query += "'" + m_Error_String + "',";
                        else
                            query += "NULL,";

                        if (m_Is_Disable_Field != "")
                            if (m_Is_Disable_Field == "Y")
                                query += "1,";
                            else
                                query += "0,";
                        else
                            query += "NULL,";

                        query += "'" + lstrControlType + "',";
                        query += "'" + lstrPartialDate + "',";
                        query += "'" + pintVersionID + "',";
                        query += i + 1 + ")";
                        m_arrLstGeneratedQueries.Add(query);

                        //To insert image coordinates - start
                        FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/imgfilename");
                        if (FieldNode != null)
                        {
                            string strImageFileName = FieldNode.InnerText.Trim();
                            if (strImageFileName != string.Empty)
                            {
                                FieldNode = xmlFieldDetDoc.SelectSingleNode("/field/imgcoordinates");
                                XmlNodeList objNodeList = FieldNode.ChildNodes;
                                foreach (XmlNode objNode in objNodeList)
                                {
                                    query = "INSERT INTO FIELDIMAGECOORDINATES (FIELDID, SECTIONID, VERSIONID, IMGFILENAME, CODENAME , CODELISTNAME, IMGCOORDINATES) VALUES (";
                                    query += m_Field_Id.ToString().Remove(0, SectionId.ToString().Length) + ",";
                                    query += SectionId + ",";
                                    query += pintVersionID + ",";
                                    query += "'" + strImageFileName + "',";
                                    query += "'" + objNode.SelectSingleNode("ctlname").InnerText.Trim() + "',";
                                    query += "'" + m_CodeList + "',";
                                    query += "'" + objNode.SelectSingleNode("coordinates").InnerText.Trim() + "'";
                                    query += ")";
                                    m_arrLstGeneratedQueries.Add(query);
                                }
                                objNodeList = null;
                            }
                        }
                        //To insert image coordinates - End
                    }
                    FieldNode = null;
                    xmlFieldDetDoc = null;
                }
                intReturn = 0;
            }
            catch (Exception ExPopulateFieldDetails)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateFieldDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

        private int PopulateRuleDetails(string pstrTrialName, int pintVersionID, string strFormFileName)
        {
            XmlDocument xmlRuleDoc;
            XmlDocument xmlRuleDetDoc;
            XmlNode RuleNode;
            int m_RuleId;
            string m_RuleName;
            string m_RuleText;
            string m_RuleDesc;
            int m_ExecOrder;
            int m_Override;
            int m_IsApprovalReq = 0;
            string m_RetiringRule = string.Empty;
            int m_IsRuleNotify;
            string m_RuleNotifyMsg;
            int m_IsQueryReqForRule;
            int intReturn = 0;
            try
            {
                FileStream docIn = new FileStream(strFormFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlRuleDoc = new XmlDocument();
                xmlRuleDoc.XmlResolver = null;
                xmlRuleDoc.Load(docIn);

                XmlNodeList RuleList = xmlRuleDoc.GetElementsByTagName("rule");
                //Iterate through the Nodes for rule info
                if (RuleList.Count > 0)
                {
                    for (int i = 0; i < RuleList.Count; i++)
                    {
                        xmlRuleDetDoc = new XmlDocument();
                        xmlRuleDetDoc.XmlResolver = null;
                        xmlRuleDetDoc.LoadXml(RuleList.Item(i).OuterXml.ToString());

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_id");
                        m_RuleId = System.Convert.ToInt32(RuleNode.InnerText.Trim());

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_name");
                        m_RuleName = RuleNode.InnerText.Trim();

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_text");
                        if (RuleNode.InnerText.Trim() == null)
                        {
                            m_RuleText = RuleNode.InnerText.Trim();
                        }
                        else
                        {
                            m_RuleText = RuleNode.InnerText.Trim().Replace("'", "''");
                        }

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_desc");
                        if (RuleNode.InnerText.Trim() == null)
                        {
                            m_RuleDesc = RuleNode.InnerText.Trim();
                        }
                        else
                        {
                            m_RuleDesc = RuleNode.InnerText.Trim().Replace("'", "''");
                        }

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_execorder");
                        if (RuleNode.InnerText.Trim() != "")
                            m_ExecOrder = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            m_ExecOrder = -1;

                        //RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_isattachment");
                        //if (RuleNode.InnerText.Trim() != "")
                        //    m_IsAttachment = System.Convert.ToInt32(RuleNode.InnerText.Trim()); 
                        //else 
                        //    m_IsAttachment = -1;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_override");
                        if (RuleNode.InnerText.Trim() != "")
                            m_Override = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            m_Override = -1;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_notification");
                        if (RuleNode.InnerText.Trim() != "")
                            m_IsRuleNotify = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            m_IsRuleNotify = 1;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_notification_msg");
                        if (RuleNode.InnerText.Trim() != "")
                            m_RuleNotifyMsg = RuleNode.InnerText.Trim();
                        else
                            m_RuleNotifyMsg = "";

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_noquery");
                        if (RuleNode.InnerText.Trim() != "")
                            m_IsQueryReqForRule = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            m_IsQueryReqForRule = 1;

                        //End - Satya

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_apprequired");
                        if (RuleNode != null)
                            if (RuleNode.InnerText.Trim() != "")
                                m_IsApprovalReq = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                            else
                                m_IsApprovalReq = 0;


                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_isruleretired");
                        if (RuleNode != null)
                            if (System.Convert.ToString(RuleNode.InnerText.Trim()) == "1")
                                m_RetiringRule = "Y";
                            else
                                m_RetiringRule = "N";


                        query = "INSERT INTO RULEDETAILS (RULEID, RULENAME, RULETEXT, RULEDESC, EXECORDER, OVERRIDE, ISNOTIFY, NOTIFYMSG, NOQUERY, APPROVALREQ, ISRULERETIRED,VERSIONID) VALUES (";
                        query += m_RuleId + ",";

                        if (m_RuleName != "")
                            query += "'" + m_RuleName + "',";
                        else
                            query += "NULL,";

                        if (m_RuleText != "")
                            query += "'" + m_RuleText + "',";
                        else
                            query += "NULL,";

                        if (m_RuleDesc != "")
                            query += "'" + m_RuleDesc + "',";
                        else
                            query += "NULL,";

                        if (m_ExecOrder > -1)
                            query += m_ExecOrder + ",";
                        else
                            query += "NULL,";

                        //if (m_IsAttachment > -1)
                        //    query +=  m_IsAttachment + ",";
                        //else
                        //    query += "NULL,";

                        if (m_Override > -1)
                            query += m_Override + ",";
                        else
                            query += "NULL,";

                        if (m_IsRuleNotify > -1)
                            query += m_IsRuleNotify + ",";
                        else
                            query += "NULL,";

                        if (m_RuleNotifyMsg != "")
                            query += "'" + m_RuleNotifyMsg + "',";
                        else
                            query += "NULL,";

                        if (m_IsQueryReqForRule > -1)
                            query += m_IsQueryReqForRule + ",";
                        else
                            query += "NULL";

                        if (m_IsApprovalReq > -1)
                            query += m_IsApprovalReq + ",";
                        else
                            query += "NULL";

                        if (m_RetiringRule != "")
                            query += "'" + m_RetiringRule + "'";
                        else
                            query += "NULL";

                        query += "," + pintVersionID + ")";


                        m_arrLstGeneratedQueries.Add(query);
                        query = "";
                    }
                }

                docIn.Close();
                docIn = null;
                RuleList = null;
                RuleNode = null;
                xmlRuleDoc = null;

                intReturn = 0;
            }
            catch (Exception ExPopulateRules)
            {
                AccLogHandler.LogException(pstrTrialName, ExPopulateRules);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        private int ExecuteQueriesFromList(string pstrTrialName, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            string lstrSQLTxt = string.Empty;
            int intReturn = 0;
            try
            {
                for (int i = 0; i < m_arrLstGeneratedQueries.Count; i++)
                {
                    lstrSQLTxt = m_arrLstGeneratedQueries[i].ToString();
                    pobjDBHelper.ExecuteNonQuery(lstrSQLTxt);
                }
                intReturn = 0;
            }
            catch (Exception ex)
            {
                strTempError = string.Format("Exception while Execueting Queries From the List \n SQL Text - {0}\n\n ExMsg:{1}", lstrSQLTxt, ex.Message);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : WriteToFile
        Description : Function to Write to log file.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pstrTrialNm[in] - Trial Name.
         * pstrMsg[in] - Message to be writted to log file.
        Returns : none
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private static void WriteToFile(string pstrTrialNm, string pstrMsg)
        {
            try
            {
                LogHandler.AccLogHandler.LogMessage(pstrTrialNm, pstrMsg);
            }
            catch{ }

            //try
            //{
            //    //StreamWriter strmWriter = new StreamWriter("c:\\_UTBDeploy.txt", true);
            //    //strmWriter.WriteLine(DateTime.Now.ToString() + " TrialName : " + pstrTrialNm + " Msg : " + pstrMsg);
            //    //strmWriter.Flush();
            //    //strmWriter.Close();
            //}
            //catch { }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitSectionFieldNames
        Description : Function to parse rule operand.
        Author : Tarlana Suresh Kumar
        Arguments :         
        strRuleOperand[in] - Rule Operand Text.
         * pstrVisitName[out] - Visit Name.
         * pstrSectionName[out] - Section Name.
         * pstrFieldName[out] - Field Name.
         * pstrColLabel[out] - column Name.
         * pstrRowLabel[out] - Row Name.
        Returns : returns true on  success otherwise false
        --------------------------------------------------------------------------------------------------------------------------------
        */
        static protected bool GetVisitSectionFieldNames(string pstrTrialName, string strRuleOperand, out string pstrVisitName, out string pstrSectionName, out string pstrFieldName, out string pstrColLabel, out string pstrRowLabel, bool bUpper = true)
        {
            int nDotCnt = 0;// strRuleOperand.Count(f => f == '.');
            int idx = 0;
            int[] dotIdx = new int[6];
            pstrVisitName = "";
            pstrSectionName = "";
            pstrFieldName = "";
            pstrRowLabel = "";
            pstrColLabel = "";
            try
            {
                // Count the dots in rule operand
                foreach (char c in strRuleOperand)
                {
                    if (c == '.')
                    {
                        dotIdx[nDotCnt] = idx;
                        nDotCnt = Math.Min(nDotCnt + 1, 5);
                    }
                    idx++;
                }

                if (nDotCnt == 1) // Section level SRE i.e. Sec1.Fld1
                {
                    pstrSectionName = strRuleOperand.Substring(0, dotIdx[0]).Trim();
                    pstrFieldName = strRuleOperand.Substring(dotIdx[0] + 1).Trim();
                }
                else if (nDotCnt == 2) // Visit level SRE i.e. V1.Sec1.Fld1
                {
                    pstrVisitName = strRuleOperand.Substring(0, dotIdx[0]).Trim();
                    pstrSectionName = strRuleOperand.Substring(dotIdx[0] + 1, (dotIdx[1] - dotIdx[0] - 1)).Trim();
                    pstrFieldName = strRuleOperand.Substring(dotIdx[1] + 1).Trim();
                }
                else if (nDotCnt == 3) // Section level MRE i.e. Sec1.MRE1.Col1.AllRows or Sec1.MRE1.Col1.Row1
                {
                    pstrSectionName = strRuleOperand.Substring(0, dotIdx[0]).Trim();
                    pstrFieldName = strRuleOperand.Substring(dotIdx[0] + 1, (dotIdx[1] - dotIdx[0] - 1)).Trim();
                    pstrColLabel = strRuleOperand.Substring(dotIdx[1] + 1, (dotIdx[2] - dotIdx[1] - 1)).Trim();
                    pstrRowLabel = strRuleOperand.Substring(dotIdx[2] + 1, (strRuleOperand.Length - dotIdx[2] - 1)).Trim();
                }
                else if (nDotCnt == 4) // Visit level MR i.e. V1.Sec1.MRE1.Col1.AllRows or V1.Sec1.MRE1.Col1.Row1
                {
                    pstrVisitName = strRuleOperand.Substring(0, dotIdx[0]).Trim();
                    pstrSectionName = strRuleOperand.Substring(dotIdx[0] + 1, (dotIdx[1] - dotIdx[0] - 1)).Trim();
                    pstrFieldName = strRuleOperand.Substring(dotIdx[1] + 1, (dotIdx[2] - dotIdx[1] - 1)).Trim();
                    pstrColLabel = strRuleOperand.Substring(dotIdx[2] + 1, (dotIdx[3] - dotIdx[2] - 1)).Trim();
                    pstrRowLabel = strRuleOperand.Substring(dotIdx[3] + 1, (strRuleOperand.Length - dotIdx[3] - 1)).Trim();
                }
                else
                {
                    WriteToFile(pstrTrialName, "GetVisitSectionFieldNames : " + strRuleOperand);
                    return false;
                }

                if (pstrSectionName.Length < 1 || pstrFieldName.Length < 0)
                {
                    WriteToFile(pstrTrialName, "GetVisitSectionFieldNames : " + "SectionName or FieldName can't be blank for rule operand => " + strRuleOperand);
                    return false;
                }

                if (bUpper)
                {
                    pstrVisitName = pstrVisitName.ToUpper();
                    pstrSectionName = pstrSectionName.ToUpper();
                    pstrFieldName = pstrFieldName.ToUpper();
                    pstrRowLabel = pstrRowLabel.ToUpper();
                    pstrColLabel = pstrColLabel.ToUpper();
                }

                return true;
            }
            catch (Exception e)
            {
                LogHandler.AccLogHandler.LogException(pstrTrialName, e);
                throw;
            }
        }

        /* 
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FillDictionary
        Description : Function to create dictionary from SQL Query.
        Author : Tarlana Suresh Kumar
        Arguments :         
        pstrTrialName[in] - Trial Name.
         * strSQL[in] - SQL query to be executed.
         * pDicDtls[out] - Filled dictionary.
         * pobjDBHelper[in] - DB Helper class object.
         * dtrUpdate[in] - Active Transaction.
        Returns : returns true on success otherwise false
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool FillDictionary(string pstrTrialName, string strSQL, ref Dictionary<string, int> pDicDtls, ref DBHelper pobjDBHelper, ref IDbTransaction dtrUpdate)
        {
            try
            {
                using (IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate))
                {
                    if (objIDReader1 != null)
                    {
                        string lstrKeyNm = string.Empty;
                        int lintKeyVal = -1;
                        while (objIDReader1.Read())
                        {
                            lstrKeyNm = objIDReader1.GetString(0).Trim().ToUpper();
                            if (pDicDtls.TryGetValue(lstrKeyNm, out lintKeyVal) == false)
                                pDicDtls.Add(lstrKeyNm, System.Convert.ToInt32(objIDReader1.GetValue(1)));
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                WriteToFile(pstrTrialName, string.Format("Exception.  Query =>{0} \n\n {1}", strSQL, ex.Message));
            }
            return false;
        }

        /* 
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : FillDictionary_MultiKeyVal
       Description : Function to create dictionary from SQL Query.
       Author : Tarlana Suresh Kumar
       Arguments :         
       pstrTrialName[in] - Trial Name.
        * strSQL[in] - SQL query to be executed.
        * pDicDtls[out] - Filled dictionary.
        * pobjDBHelper[in] - DB Helper class object.
        * dtrUpdate[in] - Active Transaction.
       Returns : returns true on success otherwise false
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool FillDictionary_MultiKeyVal(string pstrTrialName, string strSQL, ref Dictionary<string, int> pDicDtls, ref DBHelper pobjDBHelper, ref IDbTransaction dtrUpdate)
        {
            try
            {
                using (IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate))
                {
                    if (objIDReader1 != null)
                    {
                        string lstrKeyNm = string.Empty;
                        int lintKeyVal = -1;
                        while (objIDReader1.Read())
                        {
                            lstrKeyNm = string.Format("{0}.{1}", System.Convert.ToInt32(objIDReader1.GetValue(0)), objIDReader1.GetString(1).Trim().ToUpper());
                            if (pDicDtls.TryGetValue(lstrKeyNm, out lintKeyVal) == false)
                            {
                                lintKeyVal = System.Convert.ToInt32(objIDReader1.GetValue(2));
                                pDicDtls.Add(lstrKeyNm, lintKeyVal);
                            }
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                WriteToFile(pstrTrialName, string.Format("Exception.  Query =>{0} \n\n {1}", strSQL, ex.Message));
            }
            return false;
        }

        /* 
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : PopulateRuleVisitSectionDetails
       Description : Function to Parse all rules and rule operands. Stores the rule operand details to table.
       Author : Tarlana Suresh Kumar
       Arguments :         
       pstrTrialName[in] - Trial Name.
        * pintVersionID[in] - CRF Version ID.
        * pobjDBHelper[in] - DB Helper class object.
        * dtrUpdate[in] - Active Transaction.
       Returns : returns 0 if no errors otherwise none zero value.
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private int PopulateRuleVisitSectionDetails(string pstrTrialName, int pintVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, bool bFlagDeployRules = false, Dictionary<int, RuleDetails> dicRuleDet = null)
        {
            int intReturn = 0; // zero errors
            try
            {
                string lstrKeyNm = string.Empty;
                string lstrKeyVal = string.Empty;
                int lintKeyVal = -1;
                DataTable dtblSetRule = new DataTable();

                if (!bFlagDeployRules)
                {
                query = "SELECT RULEID, RULETEXT FROM RULEDETAILS WHERE VERSIONID=" + pintVersionID;
               // DataTable dtblSetRule = new DataTable();
                using (IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate))
                {
                    dtblSetRule.Load(objIDReader);
                }

                if (m_arrLstGeneratedQueries == null)
                    m_arrLstGeneratedQueries = new ArrayList();
                query = "delete from RULEVISITSECTIONFILEDLIST where versionid=" + pintVersionID;
                m_arrLstGeneratedQueries.Add(query);

                if (dtblSetRule.Rows.Count < 1) // No rules present.
                    return 0;
                }
                //Get the Visit details
                Dictionary<string, int> ldicVisit = new Dictionary<string, int>(); //KeyName:VisitName, Value:VisitID
                query = "SELECT VISITNAME,VISITID FROM ALLVISITLIST WHERE  VERSIONID=" + pintVersionID;
                FillDictionary(pstrTrialName, query, ref ldicVisit, ref pobjDBHelper, ref dtrUpdate);
                if (ldicVisit.Count < 1) // Some error retun.
                {
                    WriteToFile(pstrTrialName, "No visits present in the trial.");
                    return 1;
                }
               
                //Get the Section details
                Dictionary<string, int> ldicSecs = new Dictionary<string, int>();  //KeyName:SECTIONNAME, Value:SECTIONID
                query = "SELECT SECTIONNAME,SECTIONID FROM ALLSECTIONLIST WHERE VERSIONID=" + pintVersionID;
                FillDictionary(pstrTrialName, query, ref ldicSecs, ref pobjDBHelper, ref dtrUpdate);
                if (ldicSecs.Count < 1) // Some error retun.
                {
                    WriteToFile(pstrTrialName, "No Sections present in the trial.");
                    return 1;
                }

                // Get the VisitSection details
                List<string> llstVisSecs = new List<string>();
                query = string.Format("SELECT VISITID,SECTIONID FROM ALLVISITSECTIONSLIST WHERE VERSIONID={0} ORDER BY VISITID,TABORDER", pintVersionID);
                using (IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate))
                {
                    if (objIDReader1 != null)
                    {
                        while (objIDReader1.Read())
                        {
                            lstrKeyNm = string.Format("{0}.{1}", System.Convert.ToInt32(objIDReader1.GetValue(0)), System.Convert.ToInt32(objIDReader1.GetValue(1)));
                            if (llstVisSecs.Contains(lstrKeyNm) == false)
                                llstVisSecs.Add(lstrKeyNm);
                        }
                    }
                }
                if (llstVisSecs.Count < 1) // Some error retun.
                {
                    WriteToFile(pstrTrialName, "No Visit Sections present in the trial.");
                    return 1;
                }

                // Get the VisitSection details
                Dictionary<string, int> ldicSecFlds = new Dictionary<string, int>(); // Key: SecID.FieldName, Value: FldID
                query = "select SECTIONID, FIELDNAME, FIELDID  from ALLFIELDLIST where VERSIONID=" + pintVersionID;
                FillDictionary_MultiKeyVal(pstrTrialName, query, ref ldicSecFlds, ref pobjDBHelper, ref dtrUpdate);
                if (ldicSecFlds.Count < 1) // Some error retun.
                {
                    WriteToFile(pstrTrialName, "No Section Fields present in the trial.");
                    return 1;
                }

                // Get the MRE TableID and RowLabels details
                Dictionary<string, int> ldicMreTblIDs = new Dictionary<string, int>(); // Key: MREFieldName, Value: TableID
                Dictionary<string, string> ldicMreRowLbls = new Dictionary<string, string>(); // Key: MREFieldName, Value: RowLables
                query = "SELECT TABLENAME,TABLEID,ROWLABELVALUE FROM ALLMRTABLEDETAILS where VERSIONID=" + pintVersionID;
                using (IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate))
                {
                    if (objIDReader1 != null)
                    {
                        while (objIDReader1.Read())
                        {
                            // Save Table/MRe ID's
                            lstrKeyNm = objIDReader1.GetString(0).Trim().ToUpper();
                            if (ldicMreTblIDs.TryGetValue(lstrKeyNm, out lintKeyVal) == false)
                            {
                                lintKeyVal = System.Convert.ToInt32(objIDReader1.GetValue(1));
                                ldicMreTblIDs.Add(lstrKeyNm, lintKeyVal);
                            }

                            //Save MRE Row Labels
                            if (ldicMreRowLbls.TryGetValue(lstrKeyNm, out lstrKeyVal) == false)
                            {
                                object objTmp = objIDReader1.GetValue(2);
                                if (objTmp != DBNull.Value)
                                {
                                    lstrKeyVal = objIDReader1.GetString(2).Trim().ToUpper();
                                    ldicMreRowLbls.Add(lstrKeyNm, lstrKeyVal);
                                }
                            }
                        }
                    }
                }

                //  Get MRE Column IDS
                Dictionary<string, int> ldicMREColIDs = new Dictionary<string, int>(); // Key:TABLEID.ColumnName, Value:ColumID
                query = "SELECT TABLEID, COLUMNNAME, COLUMNID FROM ALLMRTABLECOLUMNDETAILS where VERSIONID=" + pintVersionID;
                FillDictionary_MultiKeyVal(pstrTrialName, query, ref ldicMREColIDs, ref pobjDBHelper, ref dtrUpdate);
                //if (ldicMREColIDs.Count < 1) // Some error retun.
                //    return 0; // Don;t return here because only SRE CRF with SRE section doesn't have this data.

                string strRuleText = "";
                int intRuleId = 0;

                string strROVisitNm = "";
                string strROSectionNm = "";
                string strROFieldNm = "";
                string strROColNm = "";
                string strRORowNm = "";

                int intVisitId = 0;
                int intSectionId = 0;
                int intFieldId = 0;

                CRuleInterpreter objExe = new CRuleInterpreter();
                object lobjVarInfo = null;
                int lintValideSyntax = -1;
                string lstrRuleResult = string.Empty;

                //Loop thr all Rules
                bool lblnValidOperad = false;
                int intRuleCount = -1;
                if (bFlagDeployRules)
                    intRuleCount = dicRuleDet.Count;
                else
                    intRuleCount = dtblSetRule.Rows.Count;
                for (int i = 0; i < intRuleCount; i++)
                {
                    try
                    {
                        lblnValidOperad = false;
                        RuleDetails rdLocal = null;
                        if (bFlagDeployRules)
                            rdLocal = dicRuleDet.ElementAt(i).Value;
                        lblnValidOperad = false;

                        if (bFlagDeployRules)
                            strRuleText = rdLocal.m_RuleText;
                        else
                            strRuleText = dtblSetRule.Rows[i]["RULETEXT"].ToString().Trim();

                        ////Debug Code - delete it after testing
                        //intRuleId = System.Convert.ToInt32(dtblSetRule.Rows[i]["RULEID"].ToString());
                        //if (intRuleId == 285 || intRuleId == 262)
                        //    intRuleId = 1;

                        // Step 1 - Get All Rule Operands.
                        objExe.CheckSyntax(strRuleText, out lobjVarInfo, out lintValideSyntax, out lstrRuleResult);
                        if (lintValideSyntax != 0)
                        {
                            intReturn = 1; //One of the rule is having error
                            WriteToFile(pstrTrialName, "CheckSyntax Error: RuleText =>" + strRuleText);
                            continue;
                        }

                        object[,] lstrArrVariablesAndFunctions = (object[,])lobjVarInfo;
                        string strRuleOperand = string.Empty;
                        int iOperandCnt = lstrArrVariablesAndFunctions.Length;
                        for (int iCnt = 0; iCnt < iOperandCnt; iCnt++) //Operand Count
                        {
                            strRuleOperand = (string)lstrArrVariablesAndFunctions[0, iCnt];
                            if (strRuleOperand == null || strRuleOperand.ToLower() == "null")
                                continue;

                            //Invalid Operand code.

                            //Initialize the rule operand variables to default values
                            intVisitId = -1;
                            intSectionId = -1; // value should be >=0
                            intFieldId = -1; // value should be >=0

                            // Parse and Get each part of the rule operand
                            if (GetVisitSectionFieldNames(pstrTrialName, strRuleOperand, out strROVisitNm, out strROSectionNm, out strROFieldNm, out strROColNm, out strRORowNm) == false)
                            {
                                WriteToFile(pstrTrialName, strRuleOperand);
                                break;
                            }

                            // Verify Rule SectionName and Get SectionID
                            if (ldicSecs.TryGetValue(strROSectionNm, out intSectionId) == false)
                            {
                                WriteToFile(pstrTrialName, "Rule Operand Section Does't exit in the trial. RuleOperand =>" + strRuleOperand);
                                continue; //this rule never gets fired as section never gets submitted.
                                //break; //Skip this rule
                            }

                            // Verify Rule VisitName, Get VisitID and  check section name in visit flow
                            if (strROVisitNm.Length > 0)
                            {
                                if (ldicVisit.TryGetValue(strROVisitNm, out intVisitId))
                                {
                                    //Check whether the section exists in visit flow.
                                    lstrKeyNm = string.Format("{0}.{1}", intVisitId, intSectionId);
                                    if (llstVisSecs.Contains(lstrKeyNm) == false)
                                    {
                                        WriteToFile(pstrTrialName, "Rule Operand Section Does't exit in Visit Flow. RuleOperand =>" + strRuleOperand);
                                        break; //Skip this rule
                                    }
                                }
                                else
                                {
                                    WriteToFile(pstrTrialName, "Rule Operand Visit Does't exit in the trial. RuleOperand =>" + strRuleOperand);
                                    break;
                                }
                            }

                            //SectionFields - Check Field Names in section
                            lstrKeyNm = string.Format("{0}.{1}", intSectionId, strROFieldNm); // Debug statement
                            if (ldicSecFlds.TryGetValue(lstrKeyNm, out intFieldId) == false)
                            {
                                //    continue; //Only Debug statement.
                                WriteToFile(pstrTrialName, "Rule Operand Field Does't exit in Section. RuleOperand =>" + strRuleOperand);
                                break; //Skip this rule
                            }

                            int lintTableID = -1; // - NULL
                            string lstrTblNm = string.Empty; // NULL
                            int intColumnId = -1; // NULL
                            if (strROColNm.Length > 0) // MRE operand
                            {
                                if (strRORowNm.Length < 1)
                                {
                                    WriteToFile(pstrTrialName, "Invalid Rule Operand. Row Label Can't be Blank. RuleOperand =>" + strRuleOperand);
                                    break; //Skip this rule
                                }

                                lstrTblNm = string.Format("CRF_{0}", strROFieldNm); // NULL

                                //Get Table ID
                                if (ldicMreTblIDs.TryGetValue(lstrTblNm, out lintTableID) == false)
                                {
                                    WriteToFile(pstrTrialName, "Rule Operand MRE Table Name Does't exit in Trail. RuleOperand =>" + strRuleOperand);
                                    break;
                                }

                                //Get ColumnID
                                lstrKeyNm = string.Format("{0}.{1}", lintTableID, strROColNm);
                                if (ldicMREColIDs.TryGetValue(lstrKeyNm, out intColumnId) == false)
                                {
                                    WriteToFile(pstrTrialName, "Rule Operand Column Does't exit in Trail. RuleOperand =>" + strRuleOperand);
                                    break;
                                }

                                //Get Row Labels
                                if (strRORowNm != "ALLROWS") //Col1.Row1 //Col1.AllRows
                                {
                                    string strRowLbls = string.Empty;
                                    if (ldicMreRowLbls.TryGetValue(lstrTblNm, out strRowLbls) == false)
                                    {
                                        WriteToFile(pstrTrialName, "Row Lables Does't exit for table. TableName =>" + lstrTblNm);
                                        break;
                                    }

                                    // Check for valid Rowbel.
                                    bool blnValidRowLbl = false;
                                    if (strRowLbls.Length > 0)
                                    {
                                        string[] RowLabelArray = strRowLbls.Split(';');
                                        int intRowLabelCount = RowLabelArray.Length;
                                        for (int r = 0; r < intRowLabelCount; r++)
                                        {
                                            if (RowLabelArray[r].ToString().Trim() == strRORowNm)
                                            {
                                                blnValidRowLbl = true;
                                                break;
                                            }
                                        }
                                    }

                                    if (blnValidRowLbl == false)
                                    {
                                        WriteToFile(pstrTrialName, string.Format("Row Lables Does't exit or Invalid for table.  TableName =>{0}, Row Lable=>{1}, RuleOperand=>{2}", lstrTblNm, strRORowNm, strRuleOperand));
                                        break;
                                    }
                                }
                            } // end of if condition strROColNm.Len<1

                            if (bFlagDeployRules)
                                intRuleId = rdLocal.m_RuleId;
                            else
                                intRuleId = System.Convert.ToInt32(dtblSetRule.Rows[i]["RULEID"].ToString());

                            GetVisitSectionFieldNames(pstrTrialName, strRuleOperand, out strROVisitNm, out strROSectionNm, out strROFieldNm, out strROColNm, out strRORowNm, false);
                            if (strROColNm.Length < 1)
                                query = string.Format("INSERT INTO RULEVISITSECTIONFILEDLIST (VERSIONID, VISIT_ID, SECTION_ID, FIELD_ID, RULE_ID, RULEOPERAND) VALUES ({0},{1},{2},{3},{4},'{5}')",
                                                            pintVersionID, intVisitId, intSectionId, intFieldId, intRuleId, strRuleOperand);
                            else
                            {
                                if (lintTableID == -1 || intColumnId == -1 || lstrTblNm.Length < 1)
                                {
                                    WriteToFile(pstrTrialName, string.Format("Invalid TableID:{0} or ColumnID:{1} or Tablename:{2}. For RuleOperand =>", lintTableID, intColumnId, lstrTblNm, strRuleOperand));
                                    break;
                                }

                                query = string.Format("INSERT INTO RULEVISITSECTIONFILEDLIST (VERSIONID, VISIT_ID, SECTION_ID, FIELD_ID, RULE_ID, RULEOPERAND, TABLEID, TABLENAME, COLUMNID, ROWLABEL) VALUES ({0},{1},{2},{3},{4},'{5}', {6},'{7}',{8},'{9}')",
                                            pintVersionID, intVisitId, intSectionId, intFieldId, intRuleId, strRuleOperand, lintTableID, lstrTblNm, intColumnId, strRORowNm);
                            }

                            if(m_arrLstGeneratedQueries==null)
                                m_arrLstGeneratedQueries = new ArrayList();

                            m_arrLstGeneratedQueries.Add(query);
                            lblnValidOperad = true;
                        } // end of for loop iOperandCnt

                        if (lblnValidOperad == false)
                        {
                            WriteToFile(pstrTrialName, "Invalid Rule. RuleText =>" + strRuleText);
                            intReturn = 1; // Error in one of the rule so cancel all the operation.
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteToFile(pstrTrialName, string.Format("Exception in PopulateRuleVisitSectionDetails2.  RowID:{0}\n\n{1}", i, ex.Message));
                        intReturn = 1; // Error in one of the rule so cancel all the operation.
                    }
                }// End of for loop - Rules
            } // end of try block
            catch (Exception ex)
            {
                strTempError = ex.Message;
                WriteToFile(pstrTrialName, string.Format("Exception in PopulateRuleVisitSectionDetails2.  \n\n{0}", ex.Message));
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

        private int PopulateCSSourceFieldsDetails(string pstrTrialName, int pintVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            int intReturn = 0;
            m_arrLstGeneratedQueries = new ArrayList();
            try
            {


                query = "SELECT RULEID, RULETEXT FROM CSRULES WHERE VERSIONID=" + pintVersionID;
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                DataTable dtblSetRule = new DataTable();
                dtblSetRule.Load(objIDReader);
                objIDReader.Close();
                query = "SELECT VISITID, VISITNAME FROM ALLVISITLIST WHERE  VERSIONID=" + pintVersionID;
                IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                DataTable dtblSetVisit = new DataTable();
                dtblSetVisit.Load(objIDReader1);
                objIDReader1.Close();

                int intRuleId = 0;
                int intVisitId = 0;
                int intSectionId = 0;
                int intFieldId = 0;

                string strRuleText = "";
                string strVisitName = "";
                string strSectionName = "";
                string strFieldName = "";

                int intRuleCount = dtblSetRule.Rows.Count;
                int intVisitCount = dtblSetVisit.Rows.Count;
                int intSectionCount = 0;

                bool blnVisitRule;
                //bool blnSectionRule;

                //Rule for loop
                for (int i = 0; i < intRuleCount; i++)
                {

                    //blnSectionRule = false;
                    blnVisitRule = false;

                    intRuleId = System.Convert.ToInt32(dtblSetRule.Rows[i]["RULEID"].ToString());
                    strRuleText = dtblSetRule.Rows[i]["RULETEXT"].ToString().Trim();

                    //Visit for loop
                    for (int jVisit = 0; jVisit < intVisitCount; jVisit++)
                    {
                        intVisitId = System.Convert.ToInt32(dtblSetVisit.Rows[jVisit]["VISITID"].ToString());
                        strVisitName = dtblSetVisit.Rows[jVisit]["VISITNAME"].ToString().Trim();

                        Regex VisitReg = new Regex(@"\s" + strVisitName + @"\.[a-zA-Z0-9_]*");
                        Regex VisitReg2 = new Regex(strVisitName + @"\.[a-zA-Z0-9_]*");
                        //Check "visit_name" present in the very begining or begining of any rule operand of the rule text
                        if (strRuleText.IndexOf(strVisitName + ".") == 0 || VisitReg.IsMatch(strRuleText) == true || VisitReg2.IsMatch(strRuleText) == true) // Added one more condition for the VisitReg2 Match -- 04-Oct-2007
                        {
                            query = "SELECT a.SECTIONID, a.SECTIONNAME FROM ALLSECTIONLIST a, ALLVISITSECTIONSLIST b where b.VISITID = " + intVisitId + " and a.SECTIONID = b.SECTIONID AND a.VERSIONID=" + pintVersionID;
                            IDataReader objIDReader2 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                            DataTable dtblSetVisitSection = new DataTable();
                            dtblSetVisitSection.Load(objIDReader2);
                            objIDReader2.Close();

                            //DataSet dtSetVisitSection = pobjDBHelper.FillDataSet(query);
                            intSectionCount = dtblSetVisitSection.Rows.Count;
                            //Section for loop
                            for (int ksection = 0; ksection < intSectionCount; ksection++)
                            {
                                intSectionId = System.Convert.ToInt32(dtblSetVisitSection.Rows[ksection]["SECTIONID"].ToString());
                                strSectionName = dtblSetVisitSection.Rows[ksection]["SECTIONNAME"].ToString().Trim();
                                Regex VisitSecReg = new Regex(@"\s" + strVisitName + "." + strSectionName + @"\.[a-zA-Z0-9_]*");
                                Regex VisitSecReg2 = new Regex(strVisitName + "." + strSectionName + @"\.[a-zA-Z0-9_]*"); //Added by Saravana Perumal to match the expression without brackets -- 04-Oct-2007
                                //Check "visit_name.Section_name" present in the very begining or 
                                //begining of any rule operand of the rule text
                                if (strRuleText.IndexOf(strVisitName + "." + strSectionName + ".") == 0 || VisitSecReg.IsMatch(strRuleText) == true || VisitSecReg2.IsMatch(strRuleText) == true) // Added one more condition for the VisitSecReg2 Match -- 04-Oct-2007
                                {

                                    query = "SELECT FIELDID, FIELDNAME FROM ALLFIELDLIST WHERE SECTIONID = " + intSectionId + " AND VERSIONID=" + pintVersionID;
                                    IDataReader objIDReader3 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                    DataTable dtblSetVisitSectionField = new DataTable();
                                    dtblSetVisitSectionField.Load(objIDReader3);
                                    objIDReader3.Close();

                                    //DataSet dtSetVisitSectionField = pobjDBHelper.FillDataSet(query);

                                    int intFieldCount = dtblSetVisitSectionField.Rows.Count;
                                    //Field for loop
                                    for (int lField = 0; lField < intFieldCount; lField++)
                                    {
                                        intFieldId = System.Convert.ToInt32(dtblSetVisitSectionField.Rows[lField]["FIELDID"].ToString());
                                        strFieldName = dtblSetVisitSectionField.Rows[lField]["FIELDNAME"].ToString().Trim();

                                        Regex FieldReg = new Regex(@"\s" + strVisitName + "." + strSectionName + "." + strFieldName);
                                        Regex FieldReg2 = new Regex(strVisitName + "." + strSectionName + "." + strFieldName); //Added by Saravana Perumal to match the expression without brackets -- 04-Oct-2007
                                        //Check "visit_name.Section_name.Field_name" present in the very begining or 
                                        //begining of any rule operand of the rule text
                                        if (strRuleText.IndexOf(strVisitName + "." + strSectionName + "." + strFieldName) == 0 || FieldReg.IsMatch(strRuleText) == true || FieldReg2.IsMatch(strRuleText) == true) // Added one more condition for the FieldReg2 Match -- 04-Oct-2007
                                        {
                                            Regex MRTableReg1 = new Regex(strVisitName + "." + strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                            Regex MRTableReg2 = new Regex(@"\s" + strVisitName + "." + strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                            //Check, whether rule is for MRE
                                            if (MRTableReg1.IsMatch(strRuleText) == true || MRTableReg2.IsMatch(strRuleText) == true)
                                            {
                                                query = "SELECT TABLEID,TABLENAME,ROWLABELVALUE FROM ALLMRTABLEDETAILS WHERE TABLENAME = 'CRF_" + strFieldName + "'  AND VERSIONID=" + pintVersionID;
                                                //DataSet dtSetMRTable = pobjDBHelper.FillDataSet(query);
                                                IDataReader objIDReader4 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                                DataTable dtblSetMRTable = new DataTable();
                                                dtblSetMRTable.Load(objIDReader4);
                                                objIDReader4.Close();

                                                int intMRTableId = System.Convert.ToInt32(dtblSetMRTable.Rows[0]["TABLEID"].ToString());
                                                string strTableName = dtblSetMRTable.Rows[0]["TABLENAME"].ToString().Trim();
                                                string strRowLabelVal = dtblSetMRTable.Rows[0]["ROWLABELVALUE"].ToString().Trim();
                                                dtblSetMRTable = null;

                                                query = "SELECT COLUMNID, COLUMNNAME FROM ALLMRTABLECOLUMNDETAILS WHERE TABLEID = " + intMRTableId + " AND VERSIONID=" + pintVersionID;
                                                //DataSet dtSetColumnName = pobjDBHelper.FillDataSet(query);
                                                IDataReader objIDReader5 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                                DataTable dtblSetColumnName = new DataTable();
                                                dtblSetColumnName.Load(objIDReader5);
                                                objIDReader5.Close();

                                                int intColumnCount = dtblSetColumnName.Rows.Count;
                                                //Check Row label
                                                if (strRowLabelVal != "" || strRowLabelVal != null)
                                                {
                                                    string[] RowLabelArray = strRowLabelVal.Split(';');
                                                    int intRowLabelCount = RowLabelArray.Length;
                                                    for (int m = 0; m < intRowLabelCount; m++)
                                                    {
                                                        string strRowName = RowLabelArray[m].ToString().Trim();
                                                        Regex MRRowReg1 = new Regex(strVisitName + "." + strSectionName + "." + strFieldName + "." + strRowName + @"\.[a-zA-Z0-9_]*");
                                                        Regex MRRowReg2 = new Regex(@"\s" + strVisitName + "." + strSectionName + "." + strFieldName + "." + strRowName + @"\.[a-zA-Z0-9_]*");
                                                        if (MRRowReg1.IsMatch(strRuleText) == true || MRRowReg2.IsMatch(strRuleText) == true)
                                                        {
                                                            for (int n = 0; n < intColumnCount; n++)
                                                            {
                                                                int intColumnId = System.Convert.ToInt32(dtblSetColumnName.Rows[n]["COLUMNID"].ToString());
                                                                string strColumnName = dtblSetColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                                Regex ColumReg1 = new Regex(strVisitName + "." + strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName);
                                                                Regex ColumReg2 = new Regex(@"\s" + strVisitName + "." + strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName);
                                                                if (ColumReg1.IsMatch(strRuleText) == true || ColumReg2.IsMatch(strRuleText) == true)
                                                                {
                                                                    string strRuleOp = strVisitName + "." + strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName;
                                                                    query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                                    query += "'" + intRuleId + "',";
                                                                    query += "'" + intFieldId + "',";
                                                                    query += "'" + intSectionId + "',";
                                                                    query += "'" + intVisitId + "',";
                                                                    query += "'" + pintVersionID + "',";
                                                                    query += "'" + strRuleOp + "'";
                                                                    query += ")";

                                                                    //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                                    //query += " RULEOPERAND,VERSIONID) VALUES (" + intVisitId + "," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                                    //query += intColumnId + ",'" + strRowName + "'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                                    m_arrLstGeneratedQueries.Add(query);
                                                                    blnVisitRule = true;
                                                                }
                                                            }
                                                        }
                                                    }
                                                    RowLabelArray = null;
                                                    //To handle blank as well as defined MRE - hybrid MRE
                                                    for (int n = 0; n < intColumnCount; n++)
                                                    {
                                                        int intColumnId = System.Convert.ToInt32(dtblSetColumnName.Rows[n]["COLUMNID"].ToString());
                                                        string strColumnName = dtblSetColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                        Regex ColumReg1 = new Regex(strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows");
                                                        Regex ColumReg2 = new Regex(@"\s" + strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows");
                                                        if (ColumReg1.IsMatch(strRuleText) == true || ColumReg2.IsMatch(strRuleText) == true)
                                                        {
                                                            string strRuleOp = strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows";
                                                            query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                            query += "'" + intRuleId + "',";
                                                            query += "'" + intFieldId + "',";
                                                            query += "'" + intSectionId + "',";
                                                            query += "'" + intVisitId + "',";
                                                            query += "'" + pintVersionID + "',";
                                                            query += "'" + strRuleOp + "'";
                                                            query += ")";
                                                            //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                            //query += " RULEOPERAND,VERSIONID) VALUES (" + intVisitId + "," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                            //query += intColumnId + ",'AllRows'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                            m_arrLstGeneratedQueries.Add(query);
                                                            blnVisitRule = true;
                                                        }

                                                        Regex AllRowsRowLabel = new Regex(strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + @"\.[a-zA-Z0-9_]*");
                                                        MatchCollection objDefined = AllRowsRowLabel.Matches(strRuleText);
                                                        string strRuleOpVal = "";
                                                        string[] RowLabelDefined = null;
                                                        for (int r = 0; r < objDefined.Count; r++)
                                                        {
                                                            strRuleOpVal = objDefined[r].ToString().Trim();
                                                            RowLabelDefined = strRuleOpVal.Split('.');
                                                        }
                                                        if (AllRowsRowLabel.IsMatch(strRuleText) == true && ColumReg1.IsMatch(strRuleText) != true && ColumReg2.IsMatch(strRuleText) != true)
                                                        {

                                                            string strDBRowLabel = RowLabelDefined[4].ToString();
                                                            string strRuleOp = strRuleOpVal;
                                                            query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                            query += "'" + intRuleId + "',";
                                                            query += "'" + intFieldId + "',";
                                                            query += "'" + intSectionId + "',";
                                                            query += "'" + intVisitId + "',";
                                                            query += "'" + pintVersionID + "',";
                                                            query += "'" + strRuleOp + "'";
                                                            query += ")";
                                                            //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                            //query += " RULEOPERAND,VERSIONID) VALUES (" + intVisitId + "," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                            //query += intColumnId + ",'" + strDBRowLabel + "'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                            m_arrLstGeneratedQueries.Add(query);
                                                            blnVisitRule = true;
                                                        }

                                                    }
                                                    dtblSetColumnName = null;
                                                }
                                                else  // Else part of MR row label condtion
                                                {
                                                    for (int n = 0; n < intColumnCount; n++)
                                                    {
                                                        int intColumnId = System.Convert.ToInt32(dtblSetColumnName.Rows[n]["COLUMNID"].ToString());
                                                        string strColumnName = dtblSetColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                        Regex AllRowsReg1 = new Regex(strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + ".AllRows");
                                                        Regex AllRowsReg2 = new Regex(@"\s" + strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + ".AllRows");
                                                        if (AllRowsReg1.IsMatch(strRuleText) == true || AllRowsReg2.IsMatch(strRuleText) == true)
                                                        {
                                                            string strRuleOp = strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows";
                                                            query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                            query += "'" + intRuleId + "',";
                                                            query += "'" + intFieldId + "',";
                                                            query += "'" + intSectionId + "',";
                                                            query += "'" + intVisitId + "',";
                                                            query += "'" + pintVersionID + "',";
                                                            query += "'" + strRuleOp + "'";
                                                            query += ")";
                                                            //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                            //query += " RULEOPERAND,VERSIONID) VALUES (" + intVisitId + "," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                            //query += intColumnId + ",'AllRows'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                            m_arrLstGeneratedQueries.Add(query);
                                                            blnVisitRule = true;
                                                        }


                                                        Regex AllRowsRowLabel2 = new Regex(strVisitName + "." + strSectionName + "." + strFieldName + "." + strColumnName + @"\.[a-zA-Z0-9_]*");
                                                        MatchCollection objDefined = AllRowsRowLabel2.Matches(strRuleText);
                                                        string strRuleOpVal = "";
                                                        string[] RowLabelDefined = null;
                                                        for (int s = 0; s < objDefined.Count; s++)
                                                        {
                                                            strRuleOpVal = objDefined[s].ToString().Trim();
                                                            RowLabelDefined = strRuleOpVal.Split('.');
                                                        }
                                                        if (AllRowsRowLabel2.IsMatch(strRuleText) == true && AllRowsReg1.IsMatch(strRuleText) != true && AllRowsReg2.IsMatch(strRuleText) != true)
                                                        {
                                                            string strDBRowLabel = RowLabelDefined[4].ToString();
                                                            string strRuleOp = strRuleOpVal;
                                                            query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                            query += "'" + intRuleId + "',";
                                                            query += "'" + intFieldId + "',";
                                                            query += "'" + intSectionId + "',";
                                                            query += "'" + intVisitId + "',";
                                                            query += "'" + pintVersionID + "',";
                                                            query += "'" + strRuleOp + "'";
                                                            query += ")";
                                                            //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                            //query += " RULEOPERAND,VERSIONID) VALUES (" + intVisitId + "," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                            //query += intColumnId + ",'" + strDBRowLabel + "'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                            m_arrLstGeneratedQueries.Add(query);
                                                            blnVisitRule = true;
                                                        }

                                                    }
                                                    dtblSetColumnName = null;
                                                } // End of MR row label condtion 
                                            }
                                            else
                                            {
                                                string strRuleOp = strVisitName + "." + strSectionName + "." + strFieldName;
                                                query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                query += "'" + intRuleId + "',";
                                                query += "'" + intFieldId + "',";
                                                query += "'" + intSectionId + "',";
                                                query += "'" + intVisitId + "',";
                                                query += "'" + pintVersionID + "',";
                                                query += "'" + strRuleOp + "'";
                                                query += ")";
                                                //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, RULE_ID, RULEOPERAND,VERSIONID) VALUES (";
                                                //query += intVisitId + "," + intSectionId + "," + intFieldId + "," + intRuleId + ",'" + strSRERuleOp + "'," + pintVersionID + ")";
                                                m_arrLstGeneratedQueries.Add(query);
                                                blnVisitRule = true;

                                            } // End of MR table condition
                                        } // End of Field condition
                                    } // End of Field For loop
                                    dtblSetVisitSectionField = null;
                                } // End of Section Condition
                            } // End of Section for loop
                            dtblSetVisitSection = null;
                        } // End of Visit Condition
                    } // End of Visit for loop

                    //Now identifying rules for across the visits, i.e., rule operand starting  
                    //with section name instead of visit name
                    query = "SELECT SECTIONID, SECTIONNAME FROM ALLSECTIONLIST WHERE VERSIONID=" + pintVersionID;
                    //DataSet dtSetSection = pobjDBHelper.FillDataSet(query);
                    IDataReader objIDReader6 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                    DataTable dtblSetSection = new DataTable();
                    dtblSetSection.Load(objIDReader6);
                    objIDReader6.Close();
                    intSectionCount = dtblSetSection.Rows.Count;
                    //section for loop
                    if (blnVisitRule == false)
                    {
                        for (int k = 0; k < intSectionCount; k++)
                        {
                            intSectionId = System.Convert.ToInt32(dtblSetSection.Rows[k]["SECTIONID"].ToString());
                            strSectionName = dtblSetSection.Rows[k]["SECTIONNAME"].ToString().Trim();
                            Regex reg = new Regex(@"\s" + strSectionName + @"\.[a-zA-Z0-9_]*");
                            Regex reg2 = new Regex(strSectionName + @"\.[a-zA-Z0-9_]*"); //Added by Saravana Perumal to match the expression without brackets -- 04-Oct-2007
                            //Check "section_name" present in the very begining or begining of any rule operand of the rule text
                            if (strRuleText.IndexOf(strSectionName + ".") == 0 || reg.IsMatch(strRuleText) == true || reg2.IsMatch(strRuleText) == true) // Added one more condition for the reg2 Match -- 04-Oct-2007
                            {
                                query = "SELECT FIELDID, FIELDNAME FROM ALLFIELDLIST WHERE SECTIONID = " + intSectionId + " AND VERSIONID=" + pintVersionID;
                                IDataReader objIDReader7 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                DataTable dtblVisitSectionField = new DataTable();
                                dtblVisitSectionField.Load(objIDReader7);
                                objIDReader7.Close();

                                //DataSet dtSetVisitSectionField = pobjDBHelper.FillDataSet(query);

                                int intFieldCount = dtblVisitSectionField.Rows.Count;
                                //field for loop
                                for (int l = 0; l < intFieldCount; l++)
                                {
                                    intFieldId = System.Convert.ToInt32(dtblVisitSectionField.Rows[l]["FIELDID"].ToString());
                                    strFieldName = dtblVisitSectionField.Rows[l]["FIELDNAME"].ToString().Trim();

                                    //Regex FieldReg = new Regex( @"\s" + "." + strSectionName +  "." + strFieldName);
                                    Regex FieldReg = new Regex(@"\s" + strSectionName + "." + strFieldName);
                                    Regex FieldReg2 = new Regex(strSectionName + "." + strFieldName); //Added by Saravana Perumal to match the expression without brackets -- 04-Oct-2007
                                    //Check "Section_name.Field_name" present in the very begining or 
                                    //begining of any rule operand of the rule text
                                    if (strRuleText.IndexOf(strSectionName + "." + strFieldName) == 0 || FieldReg.IsMatch(strRuleText) == true || FieldReg2.IsMatch(strRuleText) == true) // Added one more condition for the FieldReg2 Match -- 04-Oct-2007
                                    {
                                        Regex MRTableReg1 = new Regex(strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                        Regex MRTableReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                        //Check, whether rule is for MRE
                                        if (MRTableReg1.IsMatch(strRuleText) == true || MRTableReg2.IsMatch(strRuleText) == true)
                                        {
                                            query = "SELECT TABLEID,TABLENAME,ROWLABELVALUE FROM ALLMRTABLEDETAILS WHERE TABLENAME = 'CRF_" + strFieldName + "' AND VERSIONID=" + pintVersionID;
                                            //DataSet dtSetMRTable = pobjDBHelper.FillDataSet(query);
                                            IDataReader objIDReader8 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                            DataTable dtblMRTable = new DataTable();
                                            dtblMRTable.Load(objIDReader8);
                                            objIDReader8.Close();

                                            int intMRTableId = System.Convert.ToInt32(dtblMRTable.Rows[0]["TABLEID"].ToString());
                                            string strTableName = dtblMRTable.Rows[0]["TABLENAME"].ToString().Trim();
                                            string strRowLabelVal = dtblMRTable.Rows[0]["ROWLABELVALUE"].ToString().Trim();
                                            dtblMRTable = null;

                                            query = "SELECT COLUMNID, COLUMNNAME FROM ALLMRTABLECOLUMNDETAILS WHERE TABLEID = " + intMRTableId + " AND VERSIONID=" + pintVersionID;
                                            //DataSet dtSetColumnName = pobjDBHelper.FillDataSet(query);
                                            IDataReader objIDReader9 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                            DataTable dtblColumnName = new DataTable();
                                            dtblColumnName.Load(objIDReader9);
                                            objIDReader9.Close();

                                            int intColumnCount = dtblColumnName.Rows.Count;
                                            //Check Row label
                                            if (strRowLabelVal != "" || strRowLabelVal != null)
                                            {
                                                string[] RowLabelArray = strRowLabelVal.Split(';');
                                                int intRowLabelCount = RowLabelArray.Length;
                                                for (int m = 0; m < intRowLabelCount; m++)
                                                {
                                                    string strRowName = RowLabelArray[m].ToString().Trim();

                                                    Regex MRRowReg1 = new Regex(strSectionName + "." + strFieldName + "." + strRowName + @"\.[a-zA-Z0-9_]*");
                                                    Regex MRRowReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strRowName + @"\.[a-zA-Z0-9_]*");
                                                    if (MRRowReg1.IsMatch(strRuleText) == true || MRRowReg2.IsMatch(strRuleText) == true)
                                                    {
                                                        for (int n = 0; n < intColumnCount; n++)
                                                        {
                                                            int intColumnId = System.Convert.ToInt32(dtblColumnName.Rows[n]["COLUMNID"].ToString());
                                                            string strColumnName = dtblColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                            Regex ColumReg1 = new Regex(strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName);
                                                            Regex ColumReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName);
                                                            if (ColumReg1.IsMatch(strRuleText) == true || ColumReg2.IsMatch(strRuleText) == true)
                                                            {
                                                                intVisitId = -1;
                                                                string strRuleOp = strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName;
                                                                query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                                query += "'" + intRuleId + "',";
                                                                query += "'" + intFieldId + "',";
                                                                query += "'" + intSectionId + "',";
                                                                query += "'" + intVisitId + "',";
                                                                query += "'" + pintVersionID + "',";
                                                                query += "'" + strRuleOp + "'";
                                                                query += ")";
                                                                //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                                //query += " RULEOPERAND,VERSIONID) VALUES (-1," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                                //query += intColumnId + ",'" + strRowName + "'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                                m_arrLstGeneratedQueries.Add(query);
                                                                //blnSectionRule = true;
                                                            }
                                                        }
                                                    }
                                                }
                                                RowLabelArray = null;
                                                //To handle blank as well as defined MRE - hybrid MRE
                                                for (int n = 0; n < intColumnCount; n++)
                                                {
                                                    int intColumnId = System.Convert.ToInt32(dtblColumnName.Rows[n]["COLUMNID"].ToString());
                                                    string strColumnName = dtblColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                    Regex ColumReg1 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows");
                                                    Regex ColumReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows");
                                                    if (ColumReg1.IsMatch(strRuleText) == true || ColumReg2.IsMatch(strRuleText) == true)
                                                    {
                                                        string strRuleOp = strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows";
                                                        intVisitId = -1;
                                                        query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                        query += "'" + intRuleId + "',";
                                                        query += "'" + intFieldId + "',";
                                                        query += "'" + intSectionId + "',";
                                                        query += "'" + intVisitId + "',";
                                                        query += "'" + pintVersionID + "',";
                                                        query += "'" + strRuleOp + "'";
                                                        query += ")";

                                                        //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                        //query += " RULEOPERAND,VERSIONID) VALUES (-1," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        //query += intColumnId + ",'AllRows'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                        m_arrLstGeneratedQueries.Add(query);
                                                        //blnSectionRule = true;
                                                    }

                                                    Regex AllRowsRowLabel3 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + @"\.[a-zA-Z0-9_]*");
                                                    MatchCollection objDefined = AllRowsRowLabel3.Matches(strRuleText);
                                                    string strRuleOpVal = "";
                                                    string[] RowLabelDefined = null;
                                                    for (int t = 0; t < objDefined.Count; t++)
                                                    {
                                                        strRuleOpVal = objDefined[t].ToString().Trim();
                                                        RowLabelDefined = strRuleOpVal.Split('.');
                                                    }
                                                    if (AllRowsRowLabel3.IsMatch(strRuleText) == true && ColumReg1.IsMatch(strRuleText) != true && ColumReg2.IsMatch(strRuleText) != true)
                                                    {
                                                        string strDBRowLabel = RowLabelDefined[3].ToString();
                                                        string strRuleOp = strRuleOpVal;
                                                        intVisitId = -1;
                                                        query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                        query += "'" + intRuleId + "',";
                                                        query += "'" + intFieldId + "',";
                                                        query += "'" + intSectionId + "',";
                                                        query += "'" + intVisitId + "',";
                                                        query += "'" + pintVersionID + "',";
                                                        query += "'" + strRuleOp + "'";
                                                        query += ")";
                                                        //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                        //query += " RULEOPERAND,VERSIONID) VALUES (-1," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        //query += intColumnId + ",'" + strDBRowLabel + "'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                        m_arrLstGeneratedQueries.Add(query);
                                                        blnVisitRule = true;
                                                    }

                                                }
                                                dtblColumnName = null;
                                            }
                                            else  // Else part of MR row label condtion
                                            {
                                                for (int n = 0; n < intColumnCount; n++)
                                                {
                                                    int intColumnId = System.Convert.ToInt32(dtblColumnName.Rows[n]["COLUMNID"].ToString());
                                                    string strColumnName = dtblColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                    Regex AllRowsReg1 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + ".AllRows");
                                                    Regex AllRowsReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strColumnName + ".AllRows");
                                                    if (AllRowsReg1.IsMatch(strRuleText) == true || AllRowsReg2.IsMatch(strRuleText) == true)
                                                    {
                                                        string strRuleOp = strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows";
                                                        intVisitId = -1;
                                                        query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                        query += "'" + intRuleId + "',";
                                                        query += "'" + intFieldId + "',";
                                                        query += "'" + intSectionId + "',";
                                                        query += "'" + intVisitId + "',";
                                                        query += "'" + pintVersionID + "',";
                                                        query += "'" + strRuleOp + "'";
                                                        query += ")";

                                                        //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                        //query += " RULEOPERAND,VERSIONID) VALUES (-1," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        //query += intColumnId + ",'AllRows'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                        m_arrLstGeneratedQueries.Add(query);
                                                        //blnSectionRule = true;
                                                    }

                                                    // Added by R.SaravanaPerumal for Defined Series on 23-01-2008
                                                    Regex AllRowsRowLabel4 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + @"\.[a-zA-Z0-9_]*");
                                                    MatchCollection objDefined = AllRowsRowLabel4.Matches(strRuleText);
                                                    string strRuleOpVal = "";
                                                    string[] RowLabelDefined = null;
                                                    for (int v = 0; v < objDefined.Count; v++)
                                                    {
                                                        strRuleOpVal = objDefined[v].ToString().Trim();
                                                        RowLabelDefined = strRuleOpVal.Split('.');
                                                    }
                                                    if (AllRowsRowLabel4.IsMatch(strRuleText) == true && AllRowsReg1.IsMatch(strRuleText) != true && AllRowsReg2.IsMatch(strRuleText) != true)
                                                    {
                                                        string strDBRowLabel = RowLabelDefined[3].ToString();
                                                        string strRuleOp = strRuleOpVal;
                                                        intVisitId = -1;
                                                        query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                                        query += "'" + intRuleId + "',";
                                                        query += "'" + intFieldId + "',";
                                                        query += "'" + intSectionId + "',";
                                                        query += "'" + intVisitId + "',";
                                                        query += "'" + pintVersionID + "',";
                                                        query += "'" + strRuleOp + "'";
                                                        query += ")";
                                                        //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, TABLEID, TABLENAME, COLUMNID, ROWLABEL, RULE_ID, ";
                                                        //query += " RULEOPERAND,VERSIONID) VALUES (-1," + intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        //query += intColumnId + ",'" + strDBRowLabel + "'," + intRuleId + ",'" + strRuleOp + "'," + pintVersionID + ")";
                                                        m_arrLstGeneratedQueries.Add(query);
                                                        blnVisitRule = true;
                                                    }

                                                }
                                                dtblColumnName = null;
                                            } // End of MR row label condtion 
                                        }
                                        else
                                        {
                                            string strRuleOp = strSectionName + "." + strFieldName;
                                            intVisitId = -1;
                                            query = "INSERT INTO CSSOURCEFIELDS(RULEID,FIELDID,SECTIONID,VISITID,VERSIONID,RULEOPERAND) VALUES (";
                                            query += "'" + intRuleId + "',";
                                            query += "'" + intFieldId + "',";
                                            query += "'" + intSectionId + "',";
                                            query += "'" + intVisitId + "',";
                                            query += "'" + pintVersionID + "',";
                                            query += "'" + strRuleOp + "'";
                                            query += ")";
                                            //query = "INSERT INTO RULEVISITSECTIONFILEDLIST (VISIT_ID, SECTION_ID, FIELD_ID, RULE_ID, RULEOPERAND,VERSIONID) VALUES (-1,";
                                            //query += intSectionId + "," + intFieldId + "," + intRuleId + ",'" + strSRERuleOp + "'," + pintVersionID + ")";
                                            m_arrLstGeneratedQueries.Add(query);
                                            //blnSectionRule = true;
                                            //}
                                        } // End of MR table condition
                                    } // End of Field condition
                                } // End of Field For loop
                                dtblVisitSectionField = null;
                            }// End of Section Condition
                        }// End of Section For loop
                    }//End of if loop 

                    dtblSetSection = null;

                }// End of Rule for Loop
                dtblSetVisit = null;
                dtblSetRule = null;
                intReturn = 0;
            }
            catch (Exception ex)
            {
                strTempError = ex.Message;
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        private int UpdateMRRuleField(string pstrTrialName, int pintVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            int intReturn = 0;
            try
            {
                query = "SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE VERSIONID=" + pintVersionID;
                //DataSet dtSetSection = pobjDBHelper.FillDataSet(query);
                IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                DataTable dtblSetSection = new DataTable();
                dtblSetSection.Load(objIDReader1);
                objIDReader1.Close();

                //DataSet dtSetRule = null;
                int intIsMRRuleFlag = 0;
                string strSectionName = "";
                string strRuleText = "";
                int intRuleId = 0;
                int intSectionCount = dtblSetSection.Rows.Count;
                DataTable dtblSetRule = null;
                for (int i = 0; i < intSectionCount; i++)
                {
                    strSectionName = dtblSetSection.Rows[i]["SECTIONNAME"].ToString();
                    query = "SELECT RULEID, RULETEXT FROM RULEDETAILS WHERE RULETEXT LIKE '%" + strSectionName + "%' AND VERSIONID=" + pintVersionID;
                    //dtSetRule = pobjDBHelper.FillDataSet(query);
                    IDataReader objIDReader2 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                    dtblSetRule = new DataTable();
                    dtblSetRule.Load(objIDReader2);
                    objIDReader2.Close();

                    int intRuleCount = dtblSetRule.Rows.Count;
                    for (int j = 0; j < intRuleCount; j++)
                    {
                        intRuleId = System.Convert.ToInt32(dtblSetRule.Rows[j]["RULEID"].ToString());
                        strRuleText = dtblSetRule.Rows[j]["RULETEXT"].ToString();
                        Regex reg = new Regex(strSectionName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*"); // Added underscore 
                        if (reg.IsMatch(strRuleText) == true)
                            intIsMRRuleFlag = 0;
                        else
                            intIsMRRuleFlag = 1;
                        query = "UPDATE RULEDETAILS SET ISMRRULE = " + intIsMRRuleFlag + " WHERE RULEID = " + intRuleId + " AND (ISMRRULE = 1 OR ISMRRULE IS NULL)  AND VERSIONID=" + pintVersionID;
                        m_arrLstGeneratedQueries.Add(query);
                    }
                }
                dtblSetSection = null;
                dtblSetRule = null;
                intReturn = 0;
            }
            catch (Exception ex)
            {
                strTempError = ex.Message;
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
        private int UpdateCFFlowRuleFields(string pstrTrialName, DBHelper pobjDBHelper, IDbTransaction dtrUpdate, int pintVersionID)
        {
            int intReturn = 0;
            try
            {
                string query = "SELECT SECTIONID, SECTIONNAME FROM ALLSECTIONLIST WHERE VERSIONID=" + pintVersionID;
                //DataSet dtSetSection = pobjDBHelper.FillDataSet(query);
                IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                DataTable dtblSetSection = new DataTable();
                dtblSetSection.Load(objIDReader1);
                objIDReader1.Close();
                query = "SELECT CONDITIONID, CONDITIONTEXT FROM CFORMFLOW WHERE VERSIONID=" + pintVersionID;
                //DataSet dtSetRule = pobjDBHelper.FillDataSet(query);
                IDataReader objIDReader2 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                DataTable dtblSetRule = new DataTable();
                dtblSetRule.Load(objIDReader2);
                objIDReader2.Close();

                string strRuleText = string.Empty;
                int intSectionCount = dtblSetSection.Rows.Count;
                int intSectionId = 0;
                string strSectionName = string.Empty;
                int intFieldId = 0;
                string strFieldName = string.Empty;
                int intRuleID = 0;
                for (int iterRule = 0; iterRule < dtblSetRule.Rows.Count; iterRule++)
                {
                    intRuleID = Convert.ToInt32(dtblSetRule.Rows[iterRule][0]);
                    strRuleText = dtblSetRule.Rows[iterRule][1].ToString();
                    for (int k = 0; k < intSectionCount; k++)
                    {
                        intSectionId = System.Convert.ToInt32(dtblSetSection.Rows[k]["SECTIONID"].ToString());
                        strSectionName = dtblSetSection.Rows[k]["SECTIONNAME"].ToString().Trim();
                        Regex reg = new Regex(@"\s" + strSectionName + @"\.[a-zA-Z0-9_]*");
                        Regex reg2 = new Regex(strSectionName + @"\.[a-zA-Z0-9_]*");
                        if (strRuleText.IndexOf(strSectionName + ".") == 0 || reg.IsMatch(strRuleText) == true || reg2.IsMatch(strRuleText) == true)
                        {
                            query = "SELECT FIELDID, FIELDNAME FROM ALLFIELDLIST WHERE SECTIONID = " + intSectionId + " AND VERSIONID=" + pintVersionID;

                            IDataReader objIDReader3 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                            DataTable dtblSetVisitSectionField = new DataTable();
                            dtblSetVisitSectionField.Load(objIDReader3);
                            objIDReader3.Close();

                            //DataSet dtSetVisitSectionField = pobjDBHelper.FillDataSet(query);

                            int intFieldCount = dtblSetVisitSectionField.Rows.Count;
                            //field for loop
                            for (int l = 0; l < intFieldCount; l++)
                            {
                                intFieldId = System.Convert.ToInt32(dtblSetVisitSectionField.Rows[l]["FIELDID"].ToString());
                                strFieldName = dtblSetVisitSectionField.Rows[l]["FIELDNAME"].ToString().Trim();

                                Regex FieldReg = new Regex(@"\s" + strSectionName + "." + strFieldName);
                                Regex FieldReg2 = new Regex(strSectionName + "." + strFieldName);
                                if (strRuleText.IndexOf(strSectionName + "." + strFieldName) == 0 || FieldReg.IsMatch(strRuleText) == true || FieldReg2.IsMatch(strRuleText) == true)
                                {
                                    Regex MRTableReg1 = new Regex(strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                    Regex MRTableReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                    string strSRERuleOp = strSectionName + "." + strFieldName;
                                    query = "INSERT INTO CFFLOWRULESECTIONFIELDLIST (CONDITIONID, FIELDID, RULEOPERAND,VERSIONID) VALUES (";
                                    query += intRuleID + "," + intFieldId + ",'" + strSRERuleOp + "'," + pintVersionID + ")";
                                    m_arrLstGeneratedQueries.Add(query);
                                }
                            }
                            dtblSetVisitSectionField = null;
                        }
                    }
                }
                intReturn = 0;
            }
            catch (Exception exUpdateCFFlowRuleFields)
            {
                AccLogHandler.LogException(pstrTrialName, exUpdateCFFlowRuleFields);
                intReturn = 1;
            }
            return intReturn;
        }
        private bool CreateTriggerForVisitReminder(string pstrTrialName, int pintVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strVRSQL = new StringBuilder();
            bool blnResult = false;
            try
            {
                strVRSQL.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strVRSQL.Append("SELECT COUNT(*) FROM USER_TRIGGERS WHERE TRIGGER_NAME LIKE 'TRIGGER_VISITREMINDER'");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strVRSQL.Append("SELECT COUNT(*) FROM sysobjects WHERE name = 'TRIGGER_VISITREMINDER' AND type = 'TR'");
                }

                int recAffected = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strVRSQL.ToString()));
                strVRSQL.Length = 0;
                if (recAffected > 0)
                {
                    pobjDBHelper.ExecuteNonQuery("DROP TRIGGER TRIGGER_VISITREMINDER");
                }

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strVRSQL.Append("SELECT s.SECTIONNAME, f.FIELDNAME, DECODE(f.datatype,'D','mm/dd/yyyy','C','dd/mm/yyyy','Y','yyyy/mm/dd','E','dd-mon-yyyy') AS DTYPE,");
                    strVRSQL.Append("(SELECT visitid FROM allVISITLIST WHERE visitid=(SELECT DISTINCT remindervisitid FROM allVISITLIST WHERE remindervisitid IS NOT NULL)) AS ACCVISITID ");
                    strVRSQL.Append("FROM allSECTIONLIST s, allVISITLIST v, allFIELDLIST f WHERE s.sectionid = f.sectionID AND TO_NUMBER(TO_CHAR(f.SECTIONID)||TO_CHAR(f.FIELDID)) = v.fieldid AND v.fieldid IS NOT NULL AND s.versionid=" + pintVersionID);
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strVRSQL.Append("SELECT s.SECTIONNAME, f.FIELDNAME, CASE f.datatype WHEN 'D' THEN 'mm/dd/yyyy' WHEN 'C' THEN 'dd/mm/yyyy' WHEN 'Y' THEN 'yyyy/mm/dd' WHEN 'E' THEN 'dd-mon-yyyy' END AS DTYPE, ");
                    strVRSQL.Append("(SELECT visitid FROM allVISITLIST WHERE visitid=(SELECT DISTINCT remindervisitid FROM allVISITLIST WHERE remindervisitid IS NOT NULL)) AS ACCVISITID ");
                    strVRSQL.Append("FROM allSECTIONLIST s, allVISITLIST v, allFIELDLIST f WHERE s.sectionid = f.sectionID AND CAST(CAST(f.SECTIONID AS VARCHAR)+CAST(f.FIELDID AS VARCHAR) AS INT) = v.fieldid AND v.fieldid IS NOT NULL AND s.versionid=" + pintVersionID);
                }

                DataTable objDT = pobjDBHelper.FillDataTable(strVRSQL.ToString());
                strVRSQL.Length = 0;

                if (objDT == null)
                    blnResult = false;
                if (objDT.Rows.Count > 1)
                    blnResult = false;
                if (objDT.Rows.Count == 0)
                    blnResult = true;

                string strVRSectionName = objDT.Rows[0]["SECTIONNAME"].ToString();
                string strVRFieldName = objDT.Rows[0]["FIELDNAME"].ToString();

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strVRSQL.Append(" CREATE OR REPLACE TRIGGER TRIGGER_VISITREMINDER AFTER INSERT OR UPDATE ON ");
                    strVRSQL.Append("CRF_");
                    strVRSQL.Append(strVRSectionName);
                    strVRSQL.Append(" FOR EACH ROW");
                    strVRSQL.Append(" DECLARE p_CRFObjectID NUMBER; p_VisitID NUMBER;");
                    strVRSQL.Append(" p_RemDate DATE; p_vRemDate DATE; p_TempRemDate VARCHAR2(20);");
                    strVRSQL.Append(" p_NoOfDays NUMBER; p_dataType CHAR(1); p_dateFormat VARCHAR(15); p_RemVisitID NUMBER; p_RecCount NUMBER; BEGIN");
                    strVRSQL.Append(" p_CRFObjectID := :NEW.CRFOBJECTID;");
                    strVRSQL.Append(" p_VisitID := :NEW.VISITID; p_TempRemDate := :NEW.");
                    strVRSQL.Append(strVRFieldName);
                    strVRSQL.Append("; SELECT datatype INTO p_dataType FROM allFIELDLIST a,allSECTIONLIST b WHERE a.VERSIONID=" + pintVersionID + " AND Upper(sectionname) = Upper('");
                    strVRSQL.Append(strVRSectionName);
                    strVRSQL.Append("') AND Upper(fieldname) = Upper('");
                    strVRSQL.Append(strVRFieldName);
                    strVRSQL.Append("') AND allFIELDLIST.sectionid=allSECTIONLIST.sectionid;");
                    strVRSQL.Append("IF  p_dataType = 'D' THEN p_dateFormat  := 'mm/dd/yyyy';");
                    strVRSQL.Append("ELSIF p_dataType = 'C' THEN p_dateFormat  := 'dd/mm/yyyy';");
                    strVRSQL.Append("ELSIF p_dataType = 'Y' THEN p_dateFormat  := 'yyyy/mm/dd';");
                    strVRSQL.Append("ELSIF p_dataType = 'E' THEN p_dateFormat  := 'dd-mon-yyyy';");
                    strVRSQL.Append("ELSE p_dateFormat  := 'mm/dd/yyyy'; END IF;");
                    strVRSQL.Append(" p_RemDate := TO_DATE(  p_TempRemDate,p_dateFormat);");
                    strVRSQL.Append(" SELECT visitid INTO p_RemVisitID FROM allVISITLIST WHERE  VERSIONID=" + pintVersionID + " AND visitid = ");
                    strVRSQL.Append(" ( SELECT DISTINCT remindervisitid FROM allVISITLIST WHERE   VERSIONID=" + pintVersionID + " AND remindervisitid IS NOT NULL);");
                    strVRSQL.Append(" IF p_RemVisitID =  p_VisitID THEN");
                    strVRSQL.Append(" DECLARE CURSOR remCurr IS SELECT visitid, DAYSFROMENROLLMENT  FROM allVISITLIST WHERE   VERSIONID=" + pintVersionID + " AND NVL(DAYSFROMENROLLMENT,0) <> 0 AND VISITID <> 99 AND allVISITLIST.VISITTYPE IN(0,1);");
                    strVRSQL.Append(" BEGIN FOR curr IN remCurr LOOP");
                    strVRSQL.Append(" p_vRemDate := p_RemDate + curr.DAYSFROMENROLLMENT;");
                    strVRSQL.Append(" IF INSERTING THEN        ");
                    strVRSQL.Append(" INSERT INTO VISITREMINDERLIST (CRFOBJECTID,VISITID,REMINDERDATE)VALUES (p_CRFObjectID,curr.visitid,p_vRemDate ) ;");
                    strVRSQL.Append(" ELSIF UPDATING THEN");
                    strVRSQL.Append(" BEGIN SELECT   COUNT(CRFOBJECTID)  INTO p_RecCount FROM VISITREMINDERLIST WHERE CRFOBJECTID = p_CRFObjectID AND VISITID = curr.visitid;");
                    strVRSQL.Append(" IF p_RecCount = 0 THEN ");
                    strVRSQL.Append(" INSERT INTO VISITREMINDERLIST (CRFOBJECTID,VISITID,REMINDERDATE)VALUES (p_CRFObjectID,curr.VISITID,p_vRemDate ) ;");
                    strVRSQL.Append(" ELSE ");
                    strVRSQL.Append(" UPDATE VISITREMINDERLIST SET REMINDERDATE = p_vRemDate WHERE CRFOBJECTID = p_CRFObjectID AND VISITID = curr.visitid;");
                    strVRSQL.Append(" END IF; p_RecCount :=0;END;END IF; END LOOP; END; END IF;  EXCEPTION WHEN OTHERS THEN p_RemVisitID := NULL; END;");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strVRSQL.Append("CREATE TRIGGER TRIGGER_VISITREMINDER ON CRF_");
                    strVRSQL.Append(strVRSectionName);
                    strVRSQL.Append("AFTER INSERT, UPDATE ");
                    strVRSQL.Append("AS ");
                    strVRSQL.Append("DECLARE @LoopProcessingFlag BIT ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("DECLARE @null_rowid_var INT ");
                    strVRSQL.Append("DECLARE FOR_EACH_ROW_CURSOR CURSOR LOCAL FOR ");
                    strVRSQL.Append("SELECT * FROM  inserted; ");
                    strVRSQL.Append("OPEN FOR_EACH_ROW_CURSOR ");
                    strVRSQL.Append("WHILE (@@FETCH_STATUS <> -1) ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("DECLARE @p_CRFObjectID     FLOAT; ");
                    strVRSQL.Append("DECLARE @p_VisitID         FLOAT; ");
                    strVRSQL.Append("DECLARE @p_RemDate         DATETIME; ");
                    strVRSQL.Append("DECLARE @p_vRemDate        DATETIME; ");
                    strVRSQL.Append("DECLARE @p_TempRemDate     VARCHAR(20); ");
                    strVRSQL.Append("DECLARE @p_NoOfDays        FLOAT; ");
                    strVRSQL.Append("DECLARE @p_dataType        CHAR(1); ");
                    strVRSQL.Append("DECLARE @p_dateFormat      VARCHAR(15); ");
                    strVRSQL.Append("DECLARE @p_RemVisitID      FLOAT; ");
                    strVRSQL.Append("DECLARE @p_RecCount        FLOAT; ");
                    strVRSQL.Append("DECLARE @VISIT_SEQUENCE    INT; ");
                    strVRSQL.Append("DECLARE @DAYS_FROM_ENROLLMENT INT; ");
                    strVRSQL.Append("DECLARE @adv_rowcount INT ");
                    strVRSQL.Append("DECLARE @adv_error INT ");
                    strVRSQL.Append("SELECT @p_CRFObjectID  = CRFOBJECTID FROM inserted ");
                    strVRSQL.Append("SELECT @p_VisitID  = VISITID FROM inserted ");
                    strVRSQL.Append("SELECT @p_TempRemDate  = ");
                    strVRSQL.Append(strVRFieldName);
                    strVRSQL.Append(" FROM inserted; ");
                    strVRSQL.Append("SELECT @p_dataType  =  datatype FROM  allFIELDLIST a, allSECTIONLIST b WHERE  a.VERSIONID=" + pintVersionID + " AND UPPER(sectionname)  = UPPER('");
                    strVRSQL.Append(strVRSectionName);
                    strVRSQL.Append("') AND UPPER(field_name) = UPPER('");
                    strVRSQL.Append(strVRFieldName);
                    strVRSQL.Append("') ");
                    strVRSQL.Append("AND allFIELDLIST.sectionid = allSECTIONLIST.sectionid; ");
                    strVRSQL.Append("SELECT @adv_error = @@ERROR, @adv_rowcount=@@ROWCOUNT; ");
                    strVRSQL.Append("IF @adv_error != 0 OR @adv_rowcount = 0 OR @adv_rowcount > 1 ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("GOTO Exception1 ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("SET @LoopProcessingFlag = 0; ");
                    strVRSQL.Append("IF @p_dataType = 'D' ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_dateFormat  = 'mm/dd/yyyy'; ");
                    strVRSQL.Append("SET @LoopProcessingFlag = 1; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("IF @p_dataType = 'C'  AND (@LoopProcessingFlag = 0) ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_dateFormat  = 'dd/mm/yyyy'; ");
                    strVRSQL.Append("SET @LoopProcessingFlag = 1; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("IF @p_dataType = 'Y'  AND (@LoopProcessingFlag = 0) ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_dateFormat  = 'yyyy/mm/dd'; ");
                    strVRSQL.Append("SET @LoopProcessingFlag = 1; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("IF @p_dataType = 'E'  AND (@LoopProcessingFlag = 0) ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_dateFormat  = 'dd-mon-yyyy'; ");
                    strVRSQL.Append("SET @LoopProcessingFlag = 1; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("IF (@LoopProcessingFlag = 0) ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_dateFormat  = 'mm/dd/yyyy'; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("SELECT @p_RemDate = dbo.fnFormatDate(@p_TempRemDate, @p_dateFormat); ");
                    strVRSQL.Append("SELECT @p_RemVisitID = visitid FROM allVISITLIST WHERE  VERSIONID=" + pintVersionID + " AND visitid = (SELECT DISTINCT remindervisitid FROM VISITLIST WHERE remindervisitid IS NOT NULL); ");
                    strVRSQL.Append("SELECT @adv_error = @@ERROR, @adv_rowcount=@@ROWCOUNT; ");
                    strVRSQL.Append("IF @adv_error != 0 OR @adv_rowcount = 0 OR @adv_rowcount > 1 ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("GOTO Exception1 ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("IF @p_RemVisitID = @p_VisitID ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("DECLARE remCurr CURSOR LOCAL FOR ");
                    strVRSQL.Append("SELECT visitid, DAYSFROMENROLLMENT FROM allVISITLIST WHERE  VERSIONID=" + pintVersionID + " AND ISNULL(DAYSFROMENROLLMENT, 0)  <> 0 AND VISITID <> 99 AND allVISITLIST.VISITTYPE IN (0,1); ");
                    strVRSQL.Append("OPEN remCurr; ");
                    strVRSQL.Append("FETCH NEXT FROM remCurr INTO @VISIT_SEQUENCE, @DAYS_FROM_ENROLLMENT; ");
                    strVRSQL.Append("WHILE (@@FETCH_STATUS = 0) ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_vRemDate = DATEADD(d,@DAYS_FROM_ENROLLMENT,@p_RemDate); ");
                    strVRSQL.Append("SET @LoopProcessingFlag = 0; ");
                    strVRSQL.Append("IF (SELECT COUNT(*) FROM inserted) > 0 AND (SELECT COUNT(*) FROM deleted) = 0 ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("INSERT INTO VISITREMINDERLIST (CRFOBJECTID, VISITID, REMINDERDATE) VALUES (@p_CRFObjectID, @VISIT_SEQUENCE, @p_vRemDate); ");
                    strVRSQL.Append("SET @LoopProcessingFlag = 1; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("IF (SELECT COUNT(*) FROM inserted) > 0 AND (SELECT COUNT(*) FROM deleted) > 0  AND (@LoopProcessingFlag = 0) ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_RecCount  =  COUNT(CRFOBJECTID) FROM VISITREMINDERLIST WHERE CRFOBJECTID = @p_CRFObjectID AND VISITID = @VISIT_SEQUENCE; ");
                    strVRSQL.Append("IF @p_RecCount = 0 ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("INSERT INTO VISITREMINDERLIST (CRFOBJECTID, VISITID, REMINDERDATE) VALUES (@p_CRFObjectID, @VISIT_SEQUENCE, @p_vRemDate); ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("ELSE ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("UPDATE VISITREMINDERLIST SET REMINDERDATE = @p_vRemDate WHERE CRFOBJECTID = @p_CRFObjectID AND	VISITID = @VISIT_SEQUENCE; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("SELECT @p_RecCount = 0; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("FETCH NEXT FROM  remCurr INTO @VISIT_SEQUENCE, @DAYS_FROM_ENROLLMENT; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("CLOSE remCurr; ");
                    strVRSQL.Append("DEALLOCATE remCurr; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("GOTO ExitLabel1 ");
                    strVRSQL.Append("Exception1: ");
                    strVRSQL.Append("BEGIN ");
                    strVRSQL.Append("SELECT @p_RemVisitID  = null; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("ExitLabel1: ");
                    strVRSQL.Append("FETCH FOR_EACH_ROW_CURSOR INTO @null_rowid_var; ");
                    strVRSQL.Append("END ");
                    strVRSQL.Append("CLOSE FOR_EACH_ROW_CURSOR; ");
                    strVRSQL.Append("DEALLOCATE FOR_EACH_ROW_CURSOR; ");
                    strVRSQL.Append("END; ");
                }
                recAffected = 0;
                recAffected = pobjDBHelper.ExecuteNonQuery(strVRSQL.ToString(), dtrUpdate);
                strVRSQL = null;
                strVRSectionName = strVRFieldName = null;
                blnResult = true;
            }
            catch (Exception exVisitReminder)
            {
                AccLogHandler.LogException(pstrTrialName, exVisitReminder);
                blnResult = false;
            }
            finally
            {
                strVRSQL = null;
            }
            return blnResult;
        }
        private bool AddVisitReminderInfo(string pstrTrialName, int pintVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            StringBuilder strVRSQL = new StringBuilder();
            bool blnResult = false;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strVRSQL.Append("SELECT s.SECTIONNAME, f.FIELDNAME, DECODE(f.datatype,'D','mm/dd/yyyy','C','dd/mm/yyyy','Y','yyyy/mm/dd','E','dd-mon-yyyy') AS DTYPE,");
                    strVRSQL.Append("(SELECT visitid FROM allVISITLIST WHERE visitid=(SELECT DISTINCT remindervisitid FROM allVISITLIST WHERE remindervisitid IS NOT NULL and versionid=" + pintVersionID + ")) AS ACCVISITID ");
                    strVRSQL.Append("FROM allSECTIONLIST s, allVISITLIST v, allFIELDLIST f WHERE  s.versionid=" + pintVersionID + " and s.sectionid = f.sectionID AND f.fieldID = v.fieldid AND v.fieldid IS NOT NULL ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strVRSQL.Append("SELECT s.SECTIONNAME, f.FIELDNAME, CASE f.datatype WHEN 'D' THEN 'mm/dd/yyyy' WHEN 'C' THEN 'dd/mm/yyyy' WHEN 'Y' THEN 'yyyy/mm/dd' WHEN 'E' THEN 'dd-mon-yyyy' END AS DTYPE, ");
                    strVRSQL.Append("(SELECT visitid FROM allVISITLIST WHERE visitid=(SELECT DISTINCT remindervisitid FROM allVISITLIST WHERE versionid=" + pintVersionID + " and remindervisitid IS NOT NULL)) AS ACCVISITID ");
                    strVRSQL.Append("FROM allSECTIONLIST s, allVISITLIST v, allFIELDLIST f WHERE  s.versionid=" + pintVersionID + " and s.sectionid = f.sectionID AND f.fieldID = v.fieldid AND v.fieldid IS NOT NULL ");
                }
                DataTable objDT = pobjDBHelper.FillDataTable(strVRSQL.ToString());
                strVRSQL.Length = 0;
                if (objDT == null)
                    blnResult = false;
                if (objDT.Rows.Count > 1)
                    blnResult = false;
                if (objDT.Rows.Count == 0)
                    blnResult = true;

                string strVRSectionName = objDT.Rows[0]["SECTIONNAME"].ToString();
                string strVRFieldName = objDT.Rows[0]["FIELDNAME"].ToString();
                string strVRDateType = objDT.Rows[0]["DTYPE"].ToString();
                string strAccVisitID = objDT.Rows[0]["ACCVISITID"].ToString();

                if (strAccVisitID.Equals(string.Empty))
                    blnResult = true;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strVRSQL.Append(" INSERT INTO VISITREMINDERLIST  ");
                    strVRSQL.Append(" SELECT crfobjectid,visitid,subqyr1.ReminderDate+daysfromenrollment FROM allVISITLIST vl,");
                    strVRSQL.Append(" (SELECT  crfobjectid,visitid,TO_DATE(c." + strVRFieldName + ",'" + strVRDateType + "') AS REMINDERDATE ");
                    strVRSQL.Append(" FROM CRF_" + strVRSectionName + " c ");
                    strVRSQL.Append(" WHERE c." + strVRFieldName + " IS NOT NULL AND c.VISITID = " + strAccVisitID + " ) subqyr1  WHERE vl.visitID<> 99 ");
                    strVRSQL.Append(" AND REMINDERREQUIRED = 1  AND visittype IN(0,1) AND daysfromenrollment <> 0 AND v1.VERSIONID=" + pintVersionID);
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strVRSQL.Append(" INSERT INTO VISITREMINDERLIST  ");
                    strVRSQL.Append(" SELECT crfobjectid,visitid,dbo.fnFormatDate(DATEADD(d,daysfromenrollment,subqyr1.ReminderDate),'" + strVRDateType + "') FROM allVISITLIST vl, ");
                    strVRSQL.Append(" (SELECT  crfobjectid,visitid,CONVERT(DATETIME,c." + strVRFieldName + ") AS REMINDERDATE ");
                    strVRSQL.Append(" FROM CRF_" + strVRSectionName + " c ");
                    strVRSQL.Append(" WHERE c." + strVRFieldName + " IS NOT NULL AND c.VISITID = " + strAccVisitID + " ) subqyr1  WHERE vl.visitID<> 99 ");
                    strVRSQL.Append(" AND REMINDERREQUIRED = 1  AND visittype IN(0,1) AND daysfromenrollment <> 0  AND v1.VERSIONID=" + pintVersionID);
                }
                int recAffected = pobjDBHelper.ExecuteNonQuery(strVRSQL.ToString(), dtrUpdate);
                strVRSQL = null;
                strVRSectionName = strVRFieldName = strVRDateType = strAccVisitID = null;
                blnResult = true;
            }
            catch (Exception exVisitReminder)
            {
                AccLogHandler.LogException(pstrTrialName, exVisitReminder);
                blnResult = false;
            }
            finally
            {
                strVRSQL = null;
            }
            return blnResult;
        }
        public int ValidateLoginIDAndPWD(string pstrTrialName, string pstrLoginID, string pstrPassword, ref string pstrOutput)
        {
            int intEpro = 0;
            int flag = 1;
            try
            {
                // Start - First Check is User Name valid 
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND USERTYPE = 'A'";
                int intAcceliant = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intAcceliant == 0)
                {
                    strSQL = "";
                    strSQL = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' AND USERTYPE = 'A'";
                    intEpro = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                }
                if (intAcceliant == 0 && intEpro == 0)
                {
                    flag = 0;
                    pstrOutput = "INVALID USERNAME,|$~$|";
                    return flag;
                }


                //Password Check
                objDBHelper = new DBHelper();
                strSQL = "";
                strSQL = "SELECT PASSWORD FROM CTUSER WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' and ClientID=" + strClientID;
                string strEncrPwd = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));

                string strPWD = objLogin.GetEncryptedPassword(pstrTrialName, pstrPassword);
                if (strEncrPwd != strPWD)
                {
                    flag = 0;
                    pstrOutput = "INVALID PASSWORD,|$~$|";
                    return flag;
                }

                //Session Exist
                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM SESSIONINFO WHERE LOGINID = '" + pstrLoginID.ToString().Trim() + "' and CLIENTID = " + strClientID;
                int pintSession = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (pintSession > 0)
                {
                    flag = 0;
                    pstrOutput = "USER already logged in,|$~$|";
                    return flag;
                }
            }
            catch (Exception ExValidSession)
            {
                pstrOutput = ExValidSession.ToString();
                AccLogHandler.LogException(pstrTrialName, ExValidSession);
            }
            finally
            {
            }
            return flag;
        }
        
        private int UpdateCFRuleSectionFieldsList(string pstrTrialName, int pintVersionID, DBHelper pobjDBHelper, IDbTransaction dtrUpdate)
        {
            int intReturn = 0;
            try
            {
                query = "SELECT RULEID, RULENAME, RULETEXT, RULEDESC, INTEGRITYCHECK, SECTIONID, VISITID, CONDITIONALFIELDID, RULETYPE, VERSIONID FROM CFRULES WHERE VERSIONID=" + pintVersionID;

                //IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                //DataTable dtblSetRule = new DataTable();
                //dtblSetRule.Load(objIDReader1);
                //objIDReader1.Close();
                //DataTable dtblSetRule = pobjDBHelper.FillDataTable(query);
                DataTable dtblSetRule = new DataTable();
                dtblSetRule = pobjDBHelper.FillDataTable(query.ToString());
                int intRuleId = 0;
                //int intVisitId = 0;
                int intSectionId = 0;
                int intFieldId = 0;

                string strRuleText = "";
                //string strVisitName = "";
                string strSectionName = "";
                string strFieldName = "";

                int intRuleCount = dtblSetRule.Rows.Count;
                int intSectionCount = 0;

                bool blnVisitRule;
                //bool blnSectionRule;
                List<string> lstSQLs = new List<string>();
                string strDFSQL = string.Empty;
                //Rule for loop
                for (int i = 0; i < intRuleCount; i++)
                {
                    //blnSectionRule = false;
                    blnVisitRule = false;

                    intRuleId = System.Convert.ToInt32(dtblSetRule.Rows[i]["RULEID"].ToString());
                    strRuleText = dtblSetRule.Rows[i]["RULETEXT"].ToString().Trim();

                    //Now identifying rules for across the visits, i.e., rule operand starting  
                    //with section name instead of visit name
                    query = "";
                    query = "SELECT SECTIONID, SECTIONNAME FROM ALLSECTIONLIST WHERE VERSIONID=" + pintVersionID;
                    //DataSet dtSetSection = pobjDBHelper.FillDataSet(query);
                    //IDataReader objIDReader2 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                    DataTable dtblSetSection = new DataTable();
                    dtblSetSection = pobjDBHelper.FillDataTable(query.ToString());
                    //dtblSetSection.Load(objIDReader2);
                    //objIDReader2.Close();

                    intSectionCount = dtblSetSection.Rows.Count;
                    //section for loop

                    if (blnVisitRule == false)
                    {
                        for (int k = 0; k < intSectionCount; k++)
                        {
                            intSectionId = System.Convert.ToInt32(dtblSetSection.Rows[k]["SECTIONID"].ToString());
                            strSectionName = dtblSetSection.Rows[k]["SECTIONNAME"].ToString().Trim();
                            Regex reg = new Regex(@"\s" + strSectionName + @"\.[a-zA-Z0-9_]*");
                            Regex reg2 = new Regex(strSectionName + @"\.[a-zA-Z0-9_]*"); //Added by Saravana Perumal to match the expression without brackets -- 04-Oct-2007
                            //Check "section_name" present in the very begining or begining of any rule operand of the rule text
                            if (strRuleText.IndexOf(strSectionName + ".") == 0 || reg.IsMatch(strRuleText) == true || reg2.IsMatch(strRuleText) == true) // Added one more condition for the reg2 Match -- 04-Oct-2007
                            {
                                query = "";
                                query = "SELECT FIELDID, FIELDNAME FROM ALLFIELDLIST WHERE SECTIONID = " + intSectionId + " AND VERSIONID=" + pintVersionID;
                                //IDataReader objIDReader3 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                DataTable dtblSetVisitSectionField = new DataTable();
                                dtblSetVisitSectionField = pobjDBHelper.FillDataTable(query.ToString());
                                //dtblSetVisitSectionField.Load(objIDReader3);
                                //objIDReader3.Close();

                                //DataSet dtSetVisitSectionField = pobjDBHelper.FillDataSet(query);

                                int intFieldCount = dtblSetVisitSectionField.Rows.Count;

                                //field for loop
                                for (int l = 0; l < intFieldCount; l++)
                                {
                                    intFieldId = System.Convert.ToInt32(dtblSetVisitSectionField.Rows[l]["FIELDID"].ToString());
                                    strFieldName = dtblSetVisitSectionField.Rows[l]["FIELDNAME"].ToString().Trim();

                                    //Regex FieldReg = new Regex( @"\s" + "." + strSectionName +  "." + strFieldName);
                                    Regex FieldReg = new Regex(@"\s" + strSectionName + "." + strFieldName);
                                    Regex FieldReg2 = new Regex(strSectionName + "." + strFieldName); //Added by Saravana Perumal to match the expression without brackets -- 04-Oct-2007
                                    //Check "Section_name.Field_name" present in the very begining or 
                                    //begining of any rule operand of the rule text
                                    if (strRuleText.IndexOf(strSectionName + "." + strFieldName) == 0 || FieldReg.IsMatch(strRuleText) == true || FieldReg2.IsMatch(strRuleText) == true) // Added one more condition for the FieldReg2 Match -- 04-Oct-2007
                                    {
                                        Regex MRTableReg1 = new Regex(strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                        Regex MRTableReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + @"\.[a-zA-Z0-9_]*\.[a-zA-Z0-9_]*");
                                        //Check, whether rule is for MRE
                                        if (MRTableReg1.IsMatch(strRuleText) == true || MRTableReg2.IsMatch(strRuleText) == true)
                                        {
                                            query = "";
                                            query = "SELECT TABLEID,TABLENAME,ROWLABELVALUE FROM ALLMRTABLEDETAILS WHERE TABLENAME = 'CRF_" + strFieldName + "' AND VERSIONID=" + pintVersionID;
                                            //DataSet dtSetMRTable = pobjDBHelper.FillDataSet(query);
                                            //IDataReader objIDReader4 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                            DataTable dtblSetMRTable = new DataTable();
                                            dtblSetMRTable = pobjDBHelper.FillDataTable(query.ToString());
                                            //dtblSetMRTable.Load(objIDReader4);
                                            //objIDReader4.Close();

                                            int intMRTableId = System.Convert.ToInt32(dtblSetMRTable.Rows[0]["TABLEID"].ToString());
                                            string strTableName = dtblSetMRTable.Rows[0]["TABLENAME"].ToString().Trim();
                                            string strRowLabelVal = dtblSetMRTable.Rows[0]["ROWLABELVALUE"].ToString().Trim();
                                            dtblSetMRTable = null;

                                            query = "";
                                            query = "SELECT COLUMNID, COLUMNNAME FROM ALLMRTABLECOLUMNDETAILS WHERE TABLEID = " + intMRTableId + " AND VERSIONID=" + pintVersionID;
                                            //DataSet dtSetColumnName = pobjDBHelper.FillDataSet(query);
                                            //IDataReader objIDReader5 = pobjDBHelper.ExecuteDataReader(query, new DBParameterCollection(), dtrUpdate);
                                            DataTable dtblSetColumnName = new DataTable();
                                            dtblSetColumnName = pobjDBHelper.FillDataTable(query.ToString());
                                            //dtblSetColumnName.Load(objIDReader5);
                                            //objIDReader5.Close();

                                            int intColumnCount = dtblSetColumnName.Rows.Count;
                                            //Check Row label
                                            if (strRowLabelVal != "" || strRowLabelVal != null)
                                            {
                                                string[] RowLabelArray = strRowLabelVal.Split(';');
                                                int intRowLabelCount = RowLabelArray.Length;
                                                for (int m = 0; m < intRowLabelCount; m++)
                                                {
                                                    string strRowName = RowLabelArray[m].ToString().Trim();

                                                    Regex MRRowReg1 = new Regex(strSectionName + "." + strFieldName + "." + strRowName + @"\.[a-zA-Z0-9_]*");
                                                    Regex MRRowReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strRowName + @"\.[a-zA-Z0-9_]*");
                                                    if (MRRowReg1.IsMatch(strRuleText) == true || MRRowReg2.IsMatch(strRuleText) == true)
                                                    {
                                                        for (int n = 0; n < intColumnCount; n++)
                                                        {
                                                            int intColumnId = System.Convert.ToInt32(dtblSetColumnName.Rows[n]["COLUMNID"].ToString());
                                                            string strColumnName = dtblSetColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                            Regex ColumReg1 = new Regex(strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName);
                                                            Regex ColumReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName);
                                                            if (ColumReg1.IsMatch(strRuleText) == true || ColumReg2.IsMatch(strRuleText) == true)
                                                            {
                                                                string strRuleOp = strSectionName + "." + strFieldName + "." + strRowName + "." + strColumnName;
                                                                query = "INSERT INTO CFRULESECTIONFILEDLIST (SECTIONID, FIELDID, TABLEID,TABLENAME,COLUMNID,ROWLABEL,RULEID,RULEOPERAND,VERSIONID) VALUES (";
                                                                query += intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                                query += intColumnId + ",'" + strRowName + "'," + intRuleId + ",";
                                                                query += "'" + strRuleOp + "'," + pintVersionID + ")";
                                                                strDFSQL = query.ToString().Trim().ToUpper();
                                                                if (lstSQLs.Contains(strDFSQL) == false)
                                                                {
                                                                    lstSQLs.Add(strDFSQL);
                                                                    int intResult = pobjDBHelper.ExecuteNonQuery(query.ToString(), dtrUpdate);
                                                                }
                                                                //blnSectionRule = true;
                                                            }
                                                        }
                                                    }
                                                }
                                                RowLabelArray = null;
                                                //To handle blank as well as defined MRE - hybrid MRE
                                                for (int n = 0; n < intColumnCount; n++)
                                                {
                                                    int intColumnId = System.Convert.ToInt32(dtblSetColumnName.Rows[n]["COLUMNID"].ToString());
                                                    string strColumnName = dtblSetColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                    Regex ColumReg1 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows");
                                                    Regex ColumReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows");
                                                    if (ColumReg1.IsMatch(strRuleText) == true || ColumReg2.IsMatch(strRuleText) == true)
                                                    {
                                                        string strRuleOp = strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows";

                                                        query = "INSERT INTO CFRULESECTIONFILEDLIST (SECTIONID, FIELDID, TABLEID,TABLENAME,COLUMNID,ROWLABEL,RULEID,RULEOPERAND,VERSIONID) VALUES (";
                                                        query += intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        query += intColumnId + ",'AllRows'," + intRuleId + ",";
                                                        query += "'" + strRuleOp + "'," + pintVersionID + ")";

                                                        strDFSQL = query.ToString().Trim().ToUpper();
                                                        if (lstSQLs.Contains(strDFSQL) == false)
                                                        {
                                                            lstSQLs.Add(strDFSQL);
                                                            int intResult = pobjDBHelper.ExecuteNonQuery(query.ToString(), dtrUpdate);
                                                        }
                                                        //blnSectionRule = true;
                                                    }

                                                    Regex AllRowsRowLabel3 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + @"\.[a-zA-Z0-9_]*");
                                                    MatchCollection objDefined = AllRowsRowLabel3.Matches(strRuleText);
                                                    string strRuleOpVal = "";
                                                    string[] RowLabelDefined = null;
                                                    for (int t = 0; t < objDefined.Count; t++)
                                                    {
                                                        strRuleOpVal = objDefined[t].ToString().Trim();
                                                        RowLabelDefined = strRuleOpVal.Split('.');
                                                    }
                                                    if (AllRowsRowLabel3.IsMatch(strRuleText) == true && ColumReg1.IsMatch(strRuleText) != true && ColumReg2.IsMatch(strRuleText) != true)
                                                    {
                                                        string strDBRowLabel = RowLabelDefined[3].ToString();
                                                        string strRuleOp = strRuleOpVal;
                                                        query = "INSERT INTO CFRULESECTIONFILEDLIST (SECTIONID, FIELDID, TABLEID,TABLENAME,COLUMNID,ROWLABEL,RULEID,RULEOPERAND,VERSIONID) VALUES (";
                                                        query += intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        query += intColumnId + ",'" + strDBRowLabel + "'," + intRuleId + ",";
                                                        query += "'" + strRuleOp + "'," + pintVersionID + ")";
                                                        strDFSQL = query.ToString().Trim().ToUpper();
                                                        if (lstSQLs.Contains(strDFSQL) == false)
                                                        {
                                                            lstSQLs.Add(strDFSQL);
                                                            int intResult = pobjDBHelper.ExecuteNonQuery(query.ToString(), dtrUpdate);
                                                            blnVisitRule = true;
                                                        }
                                                    }
                                                }
                                                dtblSetColumnName = null;
                                            }
                                            else  // Else part of MR row label condtion
                                            {
                                                for (int n = 0; n < intColumnCount; n++)
                                                {
                                                    int intColumnId = System.Convert.ToInt32(dtblSetColumnName.Rows[n]["COLUMNID"].ToString());
                                                    string strColumnName = dtblSetColumnName.Rows[n]["COLUMNNAME"].ToString().Trim();
                                                    Regex AllRowsReg1 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + ".AllRows");
                                                    Regex AllRowsReg2 = new Regex(@"\s" + strSectionName + "." + strFieldName + "." + strColumnName + ".AllRows");
                                                    if (AllRowsReg1.IsMatch(strRuleText) == true || AllRowsReg2.IsMatch(strRuleText) == true)
                                                    {
                                                        string strRuleOp = strSectionName + "." + strFieldName + "." + strColumnName + "." + "AllRows";
                                                        query = "INSERT INTO CFRULESECTIONFILEDLIST (SECTIONID, FIELDID, TABLEID,TABLENAME,COLUMNID,ROWLABEL,RULEID,RULEOPERAND,VERSIONID) VALUES (";
                                                        query += intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        query += intColumnId + ",'AllRows'," + intRuleId + ",";
                                                        query += "'" + strRuleOp + "'," + pintVersionID + ")";
                                                        strDFSQL = query.ToString().Trim().ToUpper();
                                                        if (lstSQLs.Contains(strDFSQL) == false)
                                                        {
                                                            lstSQLs.Add(strDFSQL);
                                                            int intResult = pobjDBHelper.ExecuteNonQuery(query.ToString(), dtrUpdate);
                                                        }
                                                        //blnSectionRule = true;
                                                    }

                                                    // Added by R.SaravanaPerumal for Defined Series on 23-01-2008
                                                    Regex AllRowsRowLabel4 = new Regex(strSectionName + "." + strFieldName + "." + strColumnName + @"\.[a-zA-Z0-9_]*");
                                                    MatchCollection objDefined = AllRowsRowLabel4.Matches(strRuleText);
                                                    string strRuleOpVal = "";
                                                    string[] RowLabelDefined = null;
                                                    for (int v = 0; v < objDefined.Count; v++)
                                                    {
                                                        strRuleOpVal = objDefined[v].ToString().Trim();
                                                        RowLabelDefined = strRuleOpVal.Split('.');
                                                    }
                                                    if (AllRowsRowLabel4.IsMatch(strRuleText) == true && AllRowsReg1.IsMatch(strRuleText) != true && AllRowsReg2.IsMatch(strRuleText) != true)
                                                    {
                                                        string strDBRowLabel = RowLabelDefined[3].ToString();
                                                        string strRuleOp = strRuleOpVal;
                                                        query = "INSERT INTO CFRULESECTIONFILEDLIST (SECTIONID, FIELDID, TABLEID,TABLENAME,COLUMNID,ROWLABEL,RULEID,RULEOPERAND,VERSIONID) VALUES (";
                                                        query += intSectionId + "," + intFieldId + "," + intMRTableId + ",'" + strTableName + "',";
                                                        query += intColumnId + ",'" + strDBRowLabel + "'," + intRuleId + ",";
                                                        query += "'" + strRuleOp + "'," + pintVersionID + ")";
                                                        strDFSQL = query.ToString().Trim().ToUpper();
                                                        if (lstSQLs.Contains(strDFSQL) == false)
                                                        {
                                                            lstSQLs.Add(strDFSQL);
                                                            int intResult = pobjDBHelper.ExecuteNonQuery(query.ToString(), dtrUpdate);
                                                        }
                                                        blnVisitRule = true;
                                                    }
                                                }
                                                dtblSetColumnName = null;
                                            } // End of MR row label condtion 
                                        }
                                        else
                                        {
                                            string strSRERuleOp = strSectionName + "." + strFieldName;
                                            query = "INSERT INTO CFRULESECTIONFILEDLIST (SECTIONID, FIELDID, RULEID,RULEOPERAND,VERSIONID) VALUES (";
                                            query += intSectionId + "," + intFieldId + "," + intRuleId + ",'" + strSRERuleOp + "'," + pintVersionID + ")";
                                            strDFSQL = query.ToString().Trim().ToUpper();
                                            if (lstSQLs.Contains(strDFSQL) == false)
                                            {
                                                lstSQLs.Add(strDFSQL);
                                                int intResult = pobjDBHelper.ExecuteNonQuery(query.ToString(), dtrUpdate);
                                            }
                                            //blnSectionRule = true;
                                            //}
                                        } // End of MR table condition
                                    } // End of Field condition
                                } // End of Field For loop
                                dtblSetVisitSectionField = null;
                            }// End of Section Condition
                        }// End of Section For loop
                    }//End of if loop 

                    dtblSetSection = null;

                }// End of Rule for Loop
                dtblSetRule = null;
                intReturn = 0;
            }
            catch (Exception ex)
            {
                strTempError = ex.Message;
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }
       
        public bool CreateSession(string pstrTrialName, string pstrLoginID, string strType, ref string strSessionID)
        {
            string strGUID = string.Empty;
            string strQuery = string.Empty;
            int intQueryStatus = 0;
            bool blnResult = false;
            try
            {
                strGUID = Convert.ToString(Guid.NewGuid());
                strSessionID = strGUID + "|$~$|";
                string strSCDateTime = TimeZoneUtility.GetUTC();

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    if (strType == "I")
                        strQuery = "INSERT INTO SESSIONINFO (CLIENTID,LOGINID,SESSIONID,LASTINTERACTIONTIME) VALUES(" + strClientID + ",'" + pstrLoginID.ToString() + "','" + strGUID.ToString() + "',to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'))";
                    else if (strType == "U")
                        strQuery = "UPDATE SESSIONINFO SET LASTINTERACTIONTIME = to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS') WHERE LOGINID = '" + pstrLoginID.ToString() + "' and CLIENTID = " + strClientID;
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (strType == "I")
                        strQuery = "INSERT INTO SESSIONINFO (CLIENTID,LOGINID,SESSIONID,LASTINTERACTIONTIME) VALUES(" + strClientID + ",'" + pstrLoginID.ToString() + "','" + strGUID.ToString() + "',convert(datetime,'" + strSCDateTime + "'))";
                    else if (strType == "U")
                        strQuery = "UPDATE SESSIONINFO SET LASTINTERACTIONTIME = convert(datetime,'" + strSCDateTime + "') WHERE LOGINID = '" + pstrLoginID.ToString() + "' and CLIENTID = " + strClientID;
                }
                DBHelper objDBHelper = new DBHelper();
                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery);
                if (intQueryStatus != -1)
                    blnResult = true;
                else
                    blnResult = false;
            }
            catch (Exception exCreateSession)
            {
                AccLogHandler.LogException(pstrTrialName, exCreateSession);
                blnResult = false;
            }
            finally
            {
            }
            return blnResult;
        }
        public void GetPermission(string pstrTrialName, string pstrLoginID, ref string strPermission)
        {
            int intRoleID = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DataTable dtblRole = null;
            string strVal = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT ROLEID FROM CTUSER WHERE LOGINID='"+pstrLoginID+"'");
                intRoleID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));

                Role objRole = new Role();
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(pstrTrialName, intRoleID, "3600,3601");
                if (dtblRole.Rows.Count > 0)
                {
                    if (dtblRole.Rows[0]["PERMISSION"].ToString() == "1")
                    {
                        strVal = "1";
                    }
                    if (dtblRole.Rows[1]["PERMISSION"].ToString() == "1")
                    {
                        strVal = "2";
                    }
                    if (dtblRole.Rows[0]["PERMISSION"].ToString() == "1" && dtblRole.Rows[1]["PERMISSION"].ToString() == "1")
                    {
                        strVal = "3";
                    }
                }
                strPermission = "UserRolePermissions:" + strVal + "\" ,|$~$|";
            }
            catch (Exception ExGetPermission)
            {
                strPermission = "";
                AccLogHandler.LogException(pstrTrialName, ExGetPermission);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
            }
        }

        public void GetCrfObjectIds(string pstrTrialName, string pstrLoginID, ref string pstrCRFObjIds)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                using (IDataReader dtblCRFObjIds = objDBHelper.ExecuteDataReader("select CRFOBJECTID,STATUS from crfdata", objDBHelper.GetConnObject()))
                {
                    if (dtblCRFObjIds != null)//&& dtblCRFObjIds.h
                    {
                        if (dtblCRFObjIds.Read())
                        {
                            strQuery.Append(dtblCRFObjIds["CRFOBJECTID"].ToString());
                            strQuery.Append(",");
                            strQuery.Append(dtblCRFObjIds["STATUS"].ToString());
                            strQuery.Append(",");
                        }
                    }
                }

                if(strQuery.Length>0)
                    pstrCRFObjIds = strQuery.ToString() +  "|$~$|";
                else
                    pstrCRFObjIds = "";
            }
            catch (Exception ExGetPermission)
            {
                pstrCRFObjIds = "Exception,|$~$|";
                AccLogHandler.LogException(pstrTrialName, ExGetPermission);
            }
        }

        //private void WriteToLog(string p_logMessage)
        //{
        //    StreamWriter logStreamWriter = null;
        //    try
        //    {
        //        logStreamWriter = File.AppendText(@"C:\\DeployData.txt");
        //        logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), p_logMessage);
        //        logStreamWriter.Close();
        //    }
        //    catch (Exception)
        //    {
        //        if (logStreamWriter != null)
        //            logStreamWriter.Close();
        //    }

        //}
                //Verifying the Rules between NewRule List and Old Deployed List.
        //Close all the queries for the modified rules before applying the changes.
        //bvelu Aug 11,2017.
        public bool VerifyRules(string pstrTrialName, string pstrLoginID,ref string pstrOutput)
        {
            //1)  Loading the NEWRULE.XML file
            //2)  Extracting the Old RULES from the DB
            //3)  Compare them both and create ChangedRuleList and deploy them if required. otherwise return set of open queries.

            string strBasePath = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;

            Dictionary<int, RuleDetails> dicRuleDetSrc = null;
            Dictionary<int, RuleDetails> dicRuleDetDest = null;

            //Fetch Data from RULEDETAILS
            StringBuilder strQuery = new StringBuilder();
            IDataReader objIDReader = null;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();

                strBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + pstrTrialName + "\\DeployedForms";

                string strFileName = strBasePath + "\\NEWRULE.XML";
                //string strFileName = "C:\\Files\\Trial70192\\NewRule.xml";
                int intReturnValue = PopulateRulesInDict(pstrTrialName,strFileName, ref dicRuleDetSrc);

                objDBHelper = new DBHelper(pstrTrialName);
                dicRuleDetDest = new Dictionary<int, RuleDetails>();
                
                strQuery.Append("SELECT RULEID,RULETEXT,RULEDESC FROM RULEDETAILS");
                objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBHelper.GetConnObject());
                while (objIDReader.Read())
                {
                    RuleDetails objRuleDetails = new RuleDetails();
                    objRuleDetails.m_RuleId = Convert.ToInt32(objIDReader["RULEID"]);
                    objRuleDetails.m_RuleText = Convert.ToString(objIDReader["RULETEXT"]);
                    objRuleDetails.m_RuleDesc = Convert.ToString(objIDReader["RULEDESC"]);
                    dicRuleDetDest.Add(objRuleDetails.m_RuleId, objRuleDetails);
                }
                objIDReader.Dispose();
                
                //Comparing the RuleDetails
                int iDeploy = CompareRules(dicRuleDetSrc, dicRuleDetDest, ref dicRuleDetAdded);

                //After getting list of new rules and modified rules, verify whether any open queries existing for Modified Rules.
                //List of Query IDs.
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery.Clear();
                if (strRuleList == "")
                {
                    pstrOutput = "FAILURE: No Rule is there to get Deployed,$$";
                    return true;
                }
                strQuery.Append("SELECT QUERYID FROM QUERYMASTER WHERE STATUS NOT IN ('F','S') AND RULEID in (");
                strQuery.Append(strChangedRuleIDs);
                strQuery.Append(")");

                string strQueryList = string.Empty;
                objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBHelper.GetConnObject());
                while (objIDReader.Read())
                {
                    strQueryList = strQueryList + Convert.ToString(objIDReader["QUERYID"]) + ",";
                }
                objIDReader.Dispose();

                strQueryList = strQueryList.TrimEnd(',');
                if (strQueryList != "")
                    pstrOutput = "FAILURE#" + strQueryList + "$$" + strRuleList + "|$~$|";
                else
                    pstrOutput = "SUCCESS#$$" + strRuleList + "|$~$|";
                return true;
            }
            catch (Exception ExVerifyRules)
            {
                pstrOutput = string.Format("Deployment Error - Unable to Verify the Rule already Present \n\n {0},|$~$|", ExVerifyRules.Message);
                AccLogHandler.LogException(pstrTrialName, ExVerifyRules);
            }
            return false;
        }

        //Deploy the Available Rules (Modified + Newly Added into the Server after Production time)
        public bool DeployRules(string pstrTrialName, string pstrLoginID, ref string pstrOutput)
        {
            string strBasePath = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;

            Dictionary<int, RuleDetails> dicRuleDetSrc = null;
            Dictionary<int, RuleDetails> dicRuleDetDest = null;

            //Fetch Data from RULEDETAILS
            StringBuilder strQuery = new StringBuilder();
            IDataReader objIDReader = null;
            try
            {
                if (m_arrLstGeneratedQueries == null)
                    m_arrLstGeneratedQueries = new ArrayList();
                CTAdmin objAdmin = new CTAdmin();
                objDBHelper = new DBHelper(pstrTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();

                strBasePath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + pstrTrialName + "\\DeployedForms";
                m_arrLstGeneratedQueries.Clear();
            
                //1)    Identifying the ChangedRuleList
                string strFileName = strBasePath + "\\NEWRULE.XML";
                //string strFileName = "C:\\Files\\Trial70192\\NewRule.xml";
                int intReturnValue = PopulateRulesInDict(pstrTrialName, strFileName, ref dicRuleDetSrc);

                //Fetching the Deployed Rule Details from Acceliant
                objDBHelper = new DBHelper(pstrTrialName);
                dicRuleDetDest = new Dictionary<int, RuleDetails>();

                strQuery.Append("SELECT RULEID,RULETEXT,RULEDESC FROM RULEDETAILS");
                objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBHelper.GetConnObject());
                while (objIDReader.Read())
                {
                    RuleDetails objRuleDetails = new RuleDetails();
                    objRuleDetails.m_RuleId = Convert.ToInt32(objIDReader["RULEID"]);
                    objRuleDetails.m_RuleText = Convert.ToString(objIDReader["RULETEXT"]);
                    objRuleDetails.m_RuleDesc = Convert.ToString(objIDReader["RULEDESC"]);
                    dicRuleDetDest.Add(objRuleDetails.m_RuleId, objRuleDetails);
                }
                objIDReader.Dispose();

                //Comparing the RuleDetails
                int iCompare = CompareRules(dicRuleDetSrc, dicRuleDetDest, ref dicRuleDetAdded);

                if (strChangedRuleIDs != "")
                {
                    //2)    Delete the Old Rules ( since they got modified)
                    m_arrLstGeneratedQueries.Add("DELETE FROM RULEVISITSECTIONFILEDLIST WHERE RULE_ID in (" + strChangedRuleIDs + ")");
                    m_arrLstGeneratedQueries.Add("DELETE FROM RULEDETAILS WHERE RULEID in (" + strChangedRuleIDs + ")");
                }

                //3)    Deploy the Newly Added Rules
                int iDeploy = InsertRuleDetails(pstrTrialName, 1, dicRuleDetAdded);
            
                //4)    Deploy the RuleVisitSectionDetails for the same.
                intReturnValue = PopulateRuleVisitSectionDetails(pstrTrialName, 1, objDBHelper, dtrUpdate,true,dicRuleDetAdded);
                if (intReturnValue > 0)
                {
                    pstrOutput = "FAILURE#$$" + strRuleList + "|$~$|";
                    return false;
                }

                //5)    Finally Execute All Framed queriesExecuteQueriesFromList
                intReturnValue = ExecuteQueriesFromList(pstrTrialName, objDBHelper, dtrUpdate);
                m_arrLstGeneratedQueries.Clear();

                pstrOutput = "SUCCESS#$$" + strRuleList + "|$~$|";
                return true;
            }
            catch (Exception ExDeployRules)
            {
                pstrOutput = string.Format("Deployment Error - Unable to Deployed the New Rules \n\n {0},|$~$|", ExDeployRules.Message);
                AccLogHandler.LogException(pstrTrialName, ExDeployRules);
            }
            return false;
        }

        //Inserting the avialble rules from Dictionary into RULEDETAILS Table
        private int InsertRuleDetails(string pstrTrialName, int pintVersionID, Dictionary<int, RuleDetails> dicRuleToDeploy)
        {
            int intReturn = 0;
            RuleDetails rDtlsToDeploy;
            string strQuery = string.Empty;
            try
            {
                foreach (var newRule in dicRuleToDeploy)
                {
                    if (dicRuleToDeploy.TryGetValue(newRule.Key, out rDtlsToDeploy))
                    {
                        strQuery = "INSERT INTO RULEDETAILS (RULEID, RULENAME, RULETEXT, RULEDESC, EXECORDER, OVERRIDE, ISNOTIFY, NOTIFYMSG, NOQUERY, APPROVALREQ, ISRULERETIRED,VERSIONID) VALUES (";
                        strQuery += rDtlsToDeploy.m_RuleId + ",";

                        if (rDtlsToDeploy.m_RuleName != "")
                            strQuery += "'" + rDtlsToDeploy.m_RuleName + "',";
                        else
                            strQuery += "NULL,";

                        if (rDtlsToDeploy.m_RuleText != "")
                            strQuery += "'" + rDtlsToDeploy.m_RuleText + "',";
                        else
                            strQuery += "NULL,";

                        if (rDtlsToDeploy.m_RuleDesc != "")
                            strQuery += "'" + rDtlsToDeploy.m_RuleDesc + "',";
                        else
                            strQuery += "NULL,";

                        if (rDtlsToDeploy.m_ExecOrder > -1)
                            strQuery += rDtlsToDeploy.m_ExecOrder + ",";
                        else
                            strQuery += "NULL,";

                        if (rDtlsToDeploy.m_Override > -1)
                            strQuery += rDtlsToDeploy.m_Override + ",";
                        else
                            strQuery += "NULL,";

                        if (rDtlsToDeploy.m_IsRuleNotify > -1)
                            strQuery += rDtlsToDeploy.m_IsRuleNotify + ",";
                        else
                            strQuery += "NULL,";

                        if (rDtlsToDeploy.m_RuleNotifyMsg != "")
                            strQuery += "'" + rDtlsToDeploy.m_RuleNotifyMsg + "',";
                        else
                            strQuery += "NULL,";

                        if (rDtlsToDeploy.m_IsQueryReqForRule > -1)
                            strQuery += rDtlsToDeploy.m_IsQueryReqForRule + ",";
                        else
                            strQuery += "NULL";

                        if (rDtlsToDeploy.m_IsApprovalReq > -1)
                            strQuery += rDtlsToDeploy.m_IsApprovalReq + ",";
                        else
                            strQuery += "NULL";

                        if (rDtlsToDeploy.m_RetiringRule != "")
                            strQuery += "'" + rDtlsToDeploy.m_RetiringRule + "'";
                        else
                            strQuery += "NULL";

                        strQuery += "," + pintVersionID + ")";
                        m_arrLstGeneratedQueries.Add(strQuery);
                        strQuery = "";
                    }
                }
                intReturn = 0;
            }
            catch (Exception InsertRuleDetails)
            {
                AccLogHandler.LogException(pstrTrialName, InsertRuleDetails);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

        //Generating the Different Set of Rules (Rules from Newly ADDED (MDB) Versus Rules from already deployed into Production)
        private int CompareRules(Dictionary<int, RuleDetails> dicNewRules, Dictionary<int, RuleDetails> dicRuleDest,ref Dictionary<int, RuleDetails> dicRuleAdded)
        {
            //strChangedRuleIDs - Generating the Modified Rule List for insisting the user to close the queries.
            dicRuleAdded = new Dictionary<int, RuleDetails>();
            RuleDetails rDtlsNew;
            foreach (var newRule in dicNewRules)
            {
                if (dicRuleDest.TryGetValue(newRule.Key, out rDtlsNew))
                {
                    if (newRule.Value.m_RuleText != rDtlsNew.m_RuleText)
                    {
                        dicRuleAdded.Add(newRule.Key, newRule.Value);
                        strChangedRuleIDs += newRule.Key.ToString() + ",";
                        strRuleList += newRule.Key.ToString() + ",";
                    }
                    else if (newRule.Value.m_RuleDesc != rDtlsNew.m_RuleDesc)
                    {
                        dicRuleAdded.Add(newRule.Key, newRule.Value);
                        strChangedRuleIDs += newRule.Key.ToString() + ",";
                        strRuleList += newRule.Key.ToString() + ",";
                    }
                }
                else
                {
                    dicRuleAdded.Add(newRule.Key, newRule.Value);
                    strRuleList += newRule.Key.ToString() + ",";
                }
            }
            strChangedRuleIDs = strChangedRuleIDs.TrimEnd(',');
            strRuleList = strRuleList.TrimEnd(',');
            return 0;
        }

        //Populating the Rules into Dictionary container from the Source XML (generated in the MDB)
        private int PopulateRulesInDict(string pstrTrialName, string strFormFileName, ref Dictionary<int, RuleDetails> dicRuleDet)
        {
            dicRuleDet = new Dictionary<int, RuleDetails>();
            XmlDocument xmlRuleDoc;
            XmlDocument xmlRuleDetDoc;
            XmlNode RuleNode;
            int intReturn = 0;
            ArrayList m_arrLstGeneratedQueries = new ArrayList();
            try
            {
                FileStream docIn = new FileStream(strFormFileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                xmlRuleDoc = new XmlDocument();
                xmlRuleDoc.XmlResolver = null;
                xmlRuleDoc.Load(docIn);

                XmlNodeList RuleList = xmlRuleDoc.GetElementsByTagName("rule");
                if (RuleList.Count > 0)
                {
                    for (int i = 0; i < RuleList.Count; i++)
                    {
                        RuleDetails tmpRD = new RuleDetails();
                        xmlRuleDetDoc = new XmlDocument();
                        xmlRuleDetDoc.XmlResolver = null;
                        xmlRuleDetDoc.LoadXml(RuleList.Item(i).OuterXml.ToString());

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_id");
                        tmpRD.m_RuleId = System.Convert.ToInt32(RuleNode.InnerText.Trim());

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_name");
                        tmpRD.m_RuleName = RuleNode.InnerText.Trim();

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_text");
                        if (RuleNode.InnerText.Trim() == null)
                        {
                            tmpRD.m_RuleText = RuleNode.InnerText.Trim();
                        }
                        else
                        {
                            tmpRD.m_RuleText = RuleNode.InnerText.Trim().Replace("'", "''");
                        }

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_desc");
                        if (RuleNode.InnerText.Trim() == null)
                        {
                            tmpRD.m_RuleDesc = RuleNode.InnerText.Trim();
                        }
                        else
                        {
                            tmpRD.m_RuleDesc = RuleNode.InnerText.Trim().Replace("'", "''");
                        }

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_execorder");
                        if (RuleNode.InnerText.Trim() != "")
                            tmpRD.m_ExecOrder = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            tmpRD.m_ExecOrder = -1;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_override");
                        if (RuleNode.InnerText.Trim() != "")
                            tmpRD.m_Override = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            tmpRD.m_Override = -1;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_notification");
                        if (RuleNode.InnerText.Trim() != "")
                            tmpRD.m_IsRuleNotify = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            tmpRD.m_IsRuleNotify = 1;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_notification_msg");
                        if (RuleNode.InnerText.Trim() != "")
                            tmpRD.m_RuleNotifyMsg = RuleNode.InnerText.Trim();
                        else
                            tmpRD.m_RuleNotifyMsg = "";

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_noquery");
                        if (RuleNode.InnerText.Trim() != "")
                            tmpRD.m_IsQueryReqForRule = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                        else
                            tmpRD.m_IsQueryReqForRule = 1;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_apprequired");
                        if (RuleNode != null)
                            if (RuleNode.InnerText.Trim() != "")
                                tmpRD.m_IsApprovalReq = System.Convert.ToInt32(RuleNode.InnerText.Trim());
                            else
                                tmpRD.m_IsApprovalReq = 0;

                        RuleNode = xmlRuleDetDoc.SelectSingleNode("/rule/rule_isruleretired");
                        if (RuleNode != null)
                            if (System.Convert.ToString(RuleNode.InnerText.Trim()) == "1")
                                tmpRD.m_RetiringRule = "Y";
                            else
                                tmpRD.m_RetiringRule = "N";

                        //Assign all values to RuleDetails structure.
                        dicRuleDet.Add(tmpRD.m_RuleId, tmpRD);

                    }
                }

                docIn.Close();
                docIn = null;
                RuleList = null;
                RuleNode = null;
                xmlRuleDoc = null;
            }
            catch (Exception PopulateRulesInDict)
            {
                AccLogHandler.LogException(pstrTrialName, PopulateRulesInDict);
                intReturn = 1;
            }
            finally
            {
            }
            return intReturn;
        }

    public class RuleDetails
    {
        public int m_RuleId;
        public string m_RuleName;
        public string m_RuleText;
        public string m_RuleDesc;
        public int m_ExecOrder;
        public int m_Override;
        public int m_IsApprovalReq = 0;
        public string m_RetiringRule = string.Empty;
        public int m_IsRuleNotify;
        public string m_RuleNotifyMsg;
        public int m_IsQueryReqForRule;
        public int intReturn = 0;
    }
    }
}
