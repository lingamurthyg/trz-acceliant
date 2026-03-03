/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTB
File Name : UTB.aspx.cs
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
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.UTB
{
    public partial class UTBDeploy : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strClientCode = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strFormType = string.Empty;
        string strPassword = string.Empty;        
        string strFunctionName = string.Empty;
        string strFromPage = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            
            //strTrialName = "UTB4";
            //strLoginID = "suresh";
            //strPassword = "suresh1";
            //strClientCode = "CLL11";

            if (Request.QueryString["FUNCTIONNAME"] != null)
                strFunctionName = Request.QueryString["FUNCTIONNAME"].ToString();
            if (Request.QueryString["LOGINID"] != null)
                strLoginID = Request.QueryString["LOGINID"].ToString();
            if (Request.QueryString["CLIENTID"] != null)
                strClientCode = Request.QueryString["CLIENTID"].ToString();
            if (Request.QueryString["SESSIONID"] != null)
                strSessionID = Request.QueryString["SESSIONID"].ToString();
            if (Request.QueryString["TRIALNAME"] != null)
                strTrialName = Request.QueryString["TRIALNAME"].ToString();
            if (Request.QueryString["PASSWORD"] != null)
                strPassword = Request.QueryString["PASSWORD"].ToString();
            if (Request.QueryString["FROMPAGE"] != null)
                strFromPage = Request.QueryString["FROMPAGE"].ToString();

            //strFunctionName = "EXECUTESCHEMA";

          //  strFunctionName = "GETCRFOBJECTIDS";
          //  strTrialName = "UTB23";

            // UTBDeployData objUTB1 = new UTBDeployData();
            //objUTB1.GenerateMRXMLFileNames(strTrialName, @"C:\Files\Testsql21\");
            //DBHelper dbh = new DBHelper(strTrialName);
            //IDbTransaction dtrUpdate = dbh.BeginTransaction();
            // objUTB1.PopulateConditionalFlowDetails(strTrialName, 1, @"C:\Files\Testsql31\CRF1.xml");
            //return;

            //strFunctionName = "TRANSFERXMLTODB";

            if (strFunctionName == "GETALLTRIALNAMES" || strFunctionName == "GETTRIALTERMS" || strFunctionName == "GETTRIALTOOLS" || strFunctionName == "UPDATETRIALTERMS"
                || strFunctionName == "UPDATETRIALTOOLS" || strFunctionName == "GETDEFAULTCONNECTION")
            {                                
                GetADMINDeploymentDetails();
            }
            else
            {               
                GetTrialDeploymentDetails();
            }
            //objUTB.WriteToFile("Page Load End");
            //objUTB.WriteToLog("Page Load End");
        }
        private void GetADMINDeploymentDetails()
        {             
            string strTrialNames = string.Empty;
            string strTrialStatus = string.Empty;
            string strTrialID = string.Empty;
            string strOutput = string.Empty;
            string strTermName = string.Empty;
            string strTrialTerms = string.Empty;
            string strTrialTools = string.Empty;            
            try
            {
                string strCliID = string.Empty;
                DBHelper objDBHelper = new DBHelper();
                object objCliCode = objDBHelper.ExecuteScalar(string.Format("SELECT ClientID  FROM CLIENTMASTER where ClientCode = '{0}'", strClientCode));
                if (objCliCode != null && objCliCode != DBNull.Value)
                    strCliID = objCliCode.ToString();
                else
                    strCliID = "-1";

                UTBDeployData objUTB = new UTBDeployData(strCliID);
                switch (strFunctionName)
                {
                    case "GETALLTRIALNAMES":
                        objUTB.GetAllTrials(Request.QueryString["ACCESSCODE"].ToString(),ref strOutput);
                        Response.Write(strOutput);                        
                        break;
                    case "GETTRIALTERMS":
                        objUTB.GetTrialID(strTrialName, ref strTrialID);
                        if (strTrialID == ",|$~$|")
                        {
                            Response.Write("Invalid Trial Name.,|$~$|");
                        }
                        else
                        {
                            objUTB.GetTrialTerms(strTrialName, strTrialID, ref strOutput);
                            Response.Write(strOutput);
                        }
                        break;
                    case "GETTRIALTOOLS":
                        objUTB.GetTrialID(strTrialName, ref strTrialID);
                        if (strTrialID == ",|$~$|")
                        {
                            Response.Write("Invalid Trial Name.,|$~$|");
                        }
                        else
                        {
                            objUTB.GetTrialTools(strTrialName, strTrialID, ref strOutput);
                            Response.Write(strOutput);                            
                        }
                        break;
                    case "UPDATETRIALTERMS":
                        objUTB.GetTrialID(strTrialName, ref strTrialID);
                        if (strTrialID == ",|$~$|")
                        {
                            Response.Write("Invalid Trial Name.,|$~$|");
                        }
                        else
                        {
                            strTrialTerms = Convert.ToString(Request.QueryString["TRIAL"]) + "," + Convert.ToString(Request.QueryString["SUBJECT"]) + "," + Convert.ToString(Request.QueryString["INVESTIGATOR"]) + "," + Convert.ToString(Request.QueryString["PROTOCOL"]) + "," + Convert.ToString(Request.QueryString["CLINICAL"]) + "," + Convert.ToString(Request.QueryString["TRIALEDC"]) + "," + Convert.ToString(Request.QueryString["TRIALPAPER"]);
                            strTermName = "Trial,Subject,Investigator,Protocol,Clinical,TRIALEDC,TRIALPAPER";
                            bool blnUpdate = false;
                            blnUpdate = objUTB.UpdateTrialTerms(strTrialName, strTrialID, strTrialTerms, strTermName, ref strOutput);
                            Response.Write(strOutput);                            
                        }
                        break;
                    case "UPDATETRIALTOOLS":
                        objUTB.GetTrialID(strTrialName, ref strTrialID);
                        if (strTrialID == ",|$~$|")
                        {
                            Response.Write("Invalid Trial Name.,|$~$|");
                        }
                        else
                        {
                            bool blnUpdate = false;
                            strTrialTools = Convert.ToString(Request.QueryString["PROTOCOL"]) + "," + Convert.ToString(Request.QueryString["MESSAGES"]) + "," + Convert.ToString(Request.QueryString["NEWS"]) + "," + Convert.ToString(Request.QueryString["CALENDER"]) + "," + Convert.ToString(Request.QueryString["FORUM"]) + "," + Convert.ToString(Request.QueryString["TASKS"]);
                            strTermName = "Protocol,Messages,News,Calender,Forum,Tasks";
                            blnUpdate = objUTB.UpdateTrialTools(strTrialName, strTrialID, strTrialTools, strTermName, ref strOutput);
                            Response.Write(strOutput);                            
                        }
                        break;
                    case "GETDEFAULTCONNECTION":
                        Response.Write("\""+Configuration.DefaultConnection.ToUpper()+"\"");
                        break;                   
                }                
            }
            catch (Exception ExGetADMINDeploymentDetails)
            {
                AccLogHandler.LogException(strTrialName, ExGetADMINDeploymentDetails);
            }
            finally
            {                
            }
        }

        private static void WriteToFile(string pstrTrialNm, string pstrMsg)
        {
            try
            {
                LogHandler.AccLogHandler.LogMessage(pstrTrialNm, pstrMsg);
            }
            catch { }

            //try
            //{
            //    StreamWriter strmWriter = new StreamWriter("c:\\_UTBDeploy.txt", true);
            //    strmWriter.WriteLine(DateTime.Now.ToString() + " TrialName : " + pstrTrialNm + " Msg : " + pstrMsg);
            //    strmWriter.Flush();
            //    strmWriter.Close();
            //}
            //catch { }
        }

        protected static int? Convert2Int(object oVal)
        {
            try
            {
                if (oVal == DBNull.Value)
                    return null;

                string strVal = oVal.ToString();
                if (strVal.Length < 1)
                    return null;

                return Convert.ToInt32(oVal);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void GetTrialDeploymentDetails()
        {
            string strOutput = string.Empty;            
            string[] strarrTrialTerms = new string[5];
            string[] strarrTrialTools =  new string[6];
            //string[] strarrCodeList;
            string pstrSessionID = string.Empty;
            try
            {
                string strCliID = string.Empty;
                DBHelper objDBHelper = new DBHelper();
                object objCliCode = objDBHelper.ExecuteScalar(string.Format("SELECT ClientID  FROM CLIENTMASTER where ClientCode = '{0}'", strClientCode));
                if (objCliCode != null && objCliCode != DBNull.Value)
                    strCliID = objCliCode.ToString();
                else
                    strCliID = "-1";

                UTBDeployData objUTB = new UTBDeployData(strCliID);
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                //objUTB.WriteToLog("strFunctionName = " + strFunctionName);
                switch (strFunctionName)
                {
                    case "CREATESESSION":
                        int intValue = objUTB.ValidateLoginIDAndPWD(strTrialName, strLoginID, strPassword, ref strOutput);
                        if (intValue != 0)
                        {
                            bool blnSessionId = objUTB.CreateSession(strTrialName, strLoginID, "I", ref pstrSessionID);
                            if (blnSessionId == true)
                            {
                                Response.Write("SUCCESS," + pstrSessionID);
                            }
                        }
                        else
                        {
                            Response.Write(strOutput);
                        }
                        break;
                    case "VALIDATESESSION":
                        bool blnValidSession = objLogin.ValidateSession(strTrialName, strLoginID, strSessionID);
                        if (blnValidSession == true)
                        {
                            Response.Write("SUCCESS,");
                        }
                        else
                        {
                            Response.Write("Failed while validating session.");
                        }
                        break;
                    case "LOGOUT":
                        bool blnLogOut = objUTB.LogOutSession(strLoginID, strSessionID, strTrialName, ref strOutput);
                        Response.Write(strOutput);                       
                        break;
                    case "ISTRIALACTIVE":
                        objUTB.IsTrialActive(strTrialName, strLoginID, ref strOutput);
                        Response.Write(strOutput);                                     
                        break;
                    case "GETQUERYWORKFLOW":
                        objUTB.GetQueryWorkFlow(strTrialName, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "SETQUERYWORKFLOW":
                        bool blnUpdate = objUTB.UpdateQueryWorkFlow(strTrialName, Convert.ToString(Request.QueryString["QUERYSTATUS"]),ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "GETLOGGEDINSTATUS":
                        objUTB.GetLoggedInStatus(strTrialName, strLoginID, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DELDATADICTINSERT":
                        bool blnDelete =  objUTB.DeleteDictionaryData(strTrialName,ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DELCODINGJOBS":
                        bool blnDeleteJobs = objUTB.DeleteCodingJobs(strTrialName, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "GETDEPLOYEDFORMDTLS":
                        strFormType = "CRF";
                        string strStatus= string.Empty;
                        objUTB.GetDeployedFormDetails(strTrialName, strFormType, ref strStatus,ref strOutput);
                        if (strStatus == "")
                        {
                            Response.Write(strOutput);
                        }
                        else
                        {
                            Response.Write("SUCCESS," + strStatus);
                        }
                        break;
                    case "GETALLTABLENAMES":
                        objUTB.GetAllTableNames(strTrialName, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "GETTRIALINFO":
                        objUTB.GetTrialInfo(strTrialName, strLoginID, ref strOutput);
                        Response.Write(strOutput);
                        break; 
                    case "UPDATEHIDDENSECTION":
                        bool blnUpdateHiddenSection = objUTB.UpdateHiddenSection(strTrialName, Convert.ToInt32(Request.QueryString["RULEID"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["VISITID"]), Convert.ToInt32(Request.QueryString["VERSIONID"]),ref strOutput);
                        Response.Write(strOutput);   
                        break;
                    case "UPDATESOURCEFILE":
                        bool blnUpdateSourceFile = objUTB.UpdateSourceFields(strTrialName, Convert.ToInt32(Request.QueryString["RULEID"]), Convert.ToInt32(Request.QueryString["FIELDID"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["VISITID"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "ACTIVATERULES":
                        bool blnActivateRules = objUTB.ActivateRetireRules(strTrialName, Convert.ToString(Request.QueryString["RULENAME"]), "N",Convert.ToInt32(Request.QueryString["VERSIONID"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "RETIRERULES":
                        bool blnRetireRules = objUTB.ActivateRetireRules(strTrialName, Convert.ToString(Request.QueryString["RULENAME"]), "Y",Convert.ToInt32(Request.QueryString["VERSIONID"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "UPDATECSRULE":
                        bool blnUpdateCSRules = objUTB.UpdateCSRules(strTrialName, Convert.ToInt32(Request.QueryString["RULEID"]), Convert.ToString(Request.QueryString["RULENAME"]), Convert.ToString(Request.QueryString["RULETEXT"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["VISITID"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DELETECSRULE":
                        bool blnDeleteCSRules = objUTB.DeleteCSRules(strTrialName, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "UPDATEDISABLEFLDS":
                        bool blnUpdateCFRulesDiableFields = objUTB.UpdateCFRulesDisableFields(strTrialName, Convert.ToInt32(Request.QueryString["RULEID"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["FIELDID"]), Convert.ToString(Request.QueryString["ENTIREROW"]), Convert.ToString(Request.QueryString["ENTIRECOLUMN"]), Convert.ToString(Request.QueryString["ENTIRETABLE"]), Convert.ToString(Request.QueryString["ROWNAME"]), Convert.ToString(Request.QueryString["COLUMNNAME"]), Convert.ToInt32(Request.QueryString["ROWID"]), Convert.ToInt32(Request.QueryString["COLUMNID"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "UPDATECFRULESDTLS":
                        //bool blnUpdateCFRules = objUTB.UpdateCFRules(strTrialName, 0, "", "", 0, 0, 0, "", "", "", 1);
                        bool blnUpdateCFRules = objUTB.UpdateCFRules(strTrialName, Convert.ToInt32(Request.QueryString["RULEID"]), Convert.ToString(Request.QueryString["RULENAME"]), Convert.ToString(Request.QueryString["RULETEXT"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["VISITID"]), Convert.ToInt32(Request.QueryString["CONDITIONALFIELDID"]), Convert.ToString(Request.QueryString["RULETYPE"]), Convert.ToString(Request.QueryString["RULEDESC"]), Convert.ToString(Request.QueryString["INTEGRITYCHECK"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DELETEDERVIEDREC":
                        bool blnDeleteDervied = objUTB.DeleteDerivedDetails(strTrialName, Convert.ToInt32(Request.QueryString["VERSIONID"]), Convert.ToString(Request.QueryString["TABLENAME"]), ref strOutput);
                        if (blnDeleteDervied == true)
                        {
                            if (Convert.ToString(Request.QueryString["TABLENAME"]) == "GETCLIENTTRIALNAME")
                            {
                                if (strOutput == "")
                                {
                                    Response.Write("FAILED, ClientName Not Exist.");
                                }
                                else
                                {
                                    Response.Write("SUCCESS," + strOutput);
                                }
                            }
                            else
                            {
                                Response.Write("SUCCESS,");
                            }
                        }
                        else
                        {
                            Response.Write("FAILURE,Failed while Deleting Derived Details.");
                        }
                        break;
                    case "UPDATEDERFORMULA":
                        bool blnUpdateDerivedFormula = objUTB.UpdateDerivedFormula(strTrialName, Convert.ToInt32(Request.QueryString["FORMULAID"]), Convert.ToString(Request.QueryString["DERIVEDFIELD"]), Convert.ToString(Request.QueryString["FORMULANAME"]), Convert.ToString(Request.QueryString["FORMULA"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["FIELDID"]), Convert.ToInt32(Request.QueryString["CLIENTSIDE"]), Convert.ToInt32(Request.QueryString["SERVERSIDE"]), Convert.ToInt32(Request.QueryString["VISITID"]), Convert.ToString(Request.QueryString["FLDDATATYPE"]), Convert.ToInt32(Request.QueryString["ALLROWS"]), Convert.ToInt32(Request.QueryString["EACHROWS"]), Convert.ToString(Request.QueryString["LABEL"]), Convert.ToInt32(Request.QueryString["ISMR"]), Convert.ToString(Request.QueryString["FIELDNAME"]), ref strOutput);
                        Response.Write(strOutput);  
                        break;
                    case "UPDATEDERVIDTLS":
                        bool blnUpdateDerivedFieldDetails = objUTB.UpdateDerivedFieldDetails(strTrialName, Convert.ToInt32(Request.QueryString["FORMULAID"]), Convert.ToInt32(Request.QueryString["DFSOURCEFIELDID"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["VISITID"]), Convert.ToString(Request.QueryString["FLDDATATYPE"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DELETEGROUPSLIDER":
                        bool bInDeleteGroupSliderDetails = objUTB.DeleteGroupSliderDetails(strTrialName, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "UPDATEGROUPSLIDER":
                        //bool bInUpdateGroupSliderDetails = objUTB.UpdateGroupSliderDetails(strTrialName, 201, 1, 1, "C_COPING", 0, 0, 10, ref strOutput);
                        bool bInUpdateGroupSliderDetails = objUTB.UpdateGroupSliderDetails(strTrialName, Convert.ToInt32(Request.QueryString["FIELDID"]), Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), Request.QueryString["CODELISTNAME"], Convert.ToInt32(Request.QueryString["CODEVALUE"]), Convert.ToInt32(Request.QueryString["StartRange"]), Convert.ToInt32(Request.QueryString["EndRange"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "GETXMLDEPLOYMENTPATHNAME":
                        objUTB.GetXMLDeploymentPath(strTrialName, ref strOutput);
                        if (strOutput != "")
                        {
                            Response.Write("SUCCESS," + strOutput);
                        }
                        else
                        {
                            Response.Write("FAILED,Failed to get XML Deployement Path.");
                        }
                        break;
                    case "DELETEXMLFILES":
                        bool blnDeleteAllXML = objUTB.DeleteFilesFromServer(strTrialName, Convert.ToString(Request.QueryString["FILENAME"]), "ALL", ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DELETEFILE":
                        bool blnDeleteAll = objUTB.DeleteFilesFromServer(strTrialName, Convert.ToString(Request.QueryString["FILENAME"]), "ALL", ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "ADDDEPLOYMENTDETAILS":
                        bool blnAddDeploymentDetails = objUTB.DeploymentDetails(strTrialName, strLoginID, Convert.ToString(Request.QueryString["DEPLOYMENTDETAILS"]), "INSERT", ref strOutput);
                        Response.Write(strOutput);                        
                        break;
                    case "UPDATEDEPLOYMENTDETAILS":
                        bool blnUpdateDeploymentDetails = objUTB.DeploymentDetails(strTrialName, strLoginID, Convert.ToString(Request.QueryString["DEPLOYMENTDETAILS"]), "UPDATE", ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "GETPASSSTATUS":
                        objUTB.GetPassStatus(strTrialName, ref strOutput);
                        if (strOutput == "")
                        {
                            Response.Write("Failed while getting pass status.");
                        }
                        else
                        {
                            Response.Write(strOutput);
                        }
                        break;
                    case "DATADICTINSERT":
                        {
                           
                            int? iProtocol = null;
                            int? iMaxLen = null;
                            if (Request.QueryString["PROTOCAL"] != null)
                                iProtocol = Convert2Int(Request.QueryString["PROTOCAL"]);

                            if (Request.QueryString["FLDMAXLEN"] != null)
                                iMaxLen = Convert2Int(Request.QueryString["FLDMAXLEN"]);

                            bool blnInsertDictionaryData = objUTB.InsertDictionaryData(strTrialName,
                                iProtocol,
                                Request.QueryString["SPONSOR"] != null ? Convert.ToString(Request.QueryString["SPONSOR"]) : "",
                                Request.QueryString["SECTIONNAME"] != null ? Convert.ToString(Request.QueryString["SECTIONNAME"]) : "",
                                Request.QueryString["FLDNAME"] != null ? Convert.ToString(Request.QueryString["FLDNAME"]) : "",
                                Request.QueryString["FLDLABEL"] != null ? Convert.ToString(Request.QueryString["FLDLABEL"]) : "",
                                Request.QueryString["FLDDATATYPE"] != null ? Convert.ToString(Request.QueryString["FLDDATATYPE"]) : "",
                                Request.QueryString["FLDFORMAT"] != null ? Convert.ToString(Request.QueryString["FLDFORMAT"]) : "",
                                iMaxLen,
                                Request.QueryString["CODELISTNAME"] != null ? Convert.ToString(Request.QueryString["CODELISTNAME"]) : "",
                                Request.QueryString["INITIALVAL"] != null ? Convert.ToString(Request.QueryString["INITIALVAL"]) : "",
                                Request.QueryString["CTLENABLED"] != null ? Convert.ToString(Request.QueryString["CTLENABLED"]) : "",
                                Request.QueryString["CTLEDITABLE"] != null ? Convert.ToString(Request.QueryString["CTLEDITABLE"]) : "",
                                Request.QueryString["CTLEDITABLE"] != null ? Convert.ToString(Request.QueryString["CTLEDITABLE"]) : "",
                                ref strOutput);
                            Response.Write(strOutput);
                        }
                        break;
                    case "UPDATETERMS":
                        bool blnInsertCodedTerms = objUTB.InsertCodedTerms(strTrialName, Convert.ToInt32(Request.QueryString["SECTIONID"]), Convert.ToString(Request.QueryString["SECTIONNAME"]), Convert.ToInt32(Request.QueryString["FIELDID"]), Convert.ToString(Request.QueryString["FLDNAME"]), Convert.ToInt32(Request.QueryString["DICTIONARYID"]), Convert.ToString(Request.QueryString["DICTIONARYNAME"]), Convert.ToInt32(Request.QueryString["THESSARUSID"]), Convert.ToString(Request.QueryString["MRETABLENAME"]), Convert.ToString(Request.QueryString["DICTCODE"]), Convert.ToString(Request.QueryString["DICTCLASS"]), ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DROPTABLESTATEMENTS":
                        strFormType = "CRF";
                        objUTB.DropTableStatements(strTrialName, strLoginID, strFormType, ref strOutput);
                        if (strOutput != "")
                        {
                            Response.Write("SUCCESS," + strOutput);
                        }
                        else
                        {
                            Response.Write("FAILED");
                        }
                        break;
                    case "UPDATETRIALSTATUS":
                        bool blnUpdateTrialStatus = objUTB.UpdateTrialStatus(strTrialName, Convert.ToString(Request.QueryString["TRIALINFO"]), strLoginID, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "ADDNEWTRIAL":
                        bool blnAddNewTrial = objUTB.TrialInfoDetails(strTrialName, strLoginID, Convert.ToString(Request.QueryString["DRUGNAME"]), Convert.ToString(Request.QueryString["STARTDATE"]), Convert.ToString(Request.QueryString["PLANNEDCOMPLETIONDATE"]), Convert.ToString(Request.QueryString["PLANNEDNOPATIENTS"]), Convert.ToString(Request.QueryString["PLANNEDNOSITES"]), Convert.ToString(Request.QueryString["SPONSORNAME"]), Convert.ToString(Request.QueryString["PHASENO"]), Convert.ToString(Request.QueryString["PROTOCOLNO"]), Convert.ToString(Request.QueryString["PROTOCOLVERNO"]), Convert.ToString(Request.QueryString["PROTOCOLDATE"]), Convert.ToString(Request.QueryString["STATUS"]), "INSERT", ref strOutput);
                        Response.Write(strOutput);                        
                        break;
                    case "UPDATETRIALINFO":
                        bool blnUpdateTrialInfo = objUTB.TrialInfoDetails(strTrialName, strLoginID, Convert.ToString(Request.QueryString["DRUGNAME"]), Convert.ToString(Request.QueryString["STARTDATE"]), Convert.ToString(Request.QueryString["PLANNEDCOMPLETIONDATE"]), Convert.ToString(Request.QueryString["PLANNEDNOPATIENTS"]), Convert.ToString(Request.QueryString["PLANNEDNOSITES"]), Convert.ToString(Request.QueryString["SPONSORNAME"]), Convert.ToString(Request.QueryString["PHASENO"]), Convert.ToString(Request.QueryString["PROTOCOLNO"]), Convert.ToString(Request.QueryString["PROTOCOLVERNO"]), Convert.ToString(Request.QueryString["PROTOCOLDATE"]), Convert.ToString(Request.QueryString["STATUS"]), "UPDATE", ref strOutput);
                        Response.Write(strOutput);                        
                        break;
                    case "GetHelpFilePath":
                        objUTB.GetHelpFilePath(strTrialName, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "SaveCodeListData":
                        bool blnSaveCodeList = true;
                        blnSaveCodeList = objUTB.SaveCodeList(strTrialName, strLoginID,strFromPage, ref strOutput);
                        Response.Write(strOutput);                        
                        break;
                    case "VersionCodeListData":
                        blnSaveCodeList = objUTB.VersionCodeList(strTrialName, strLoginID, strFromPage, ref strOutput);
                        Response.Write(strOutput);

                        //bool blnVersionCodeList = true;
                        //string[] strarrCodeListData = null;
                        //strarrCodeList = Convert.ToString(Request.QueryString["CODELISTDATE"]).Split('~');
                        //for (int iCodeListData = 0; iCodeListData < strarrCodeList.Length; iCodeListData++)
                        //{
                        //    strarrCodeListData = strarrCodeList[iCodeListData].Split(',');
                        //    strarrCodeListData[2] = strarrCodeListData[2].Replace('"', ' ');
                        //    blnVersionCodeList = objUTB.VersionCodeList(strTrialName, strLoginID,strFromPage, strarrCodeList[0], strarrCodeList[1], strarrCodeList[2], Convert.ToInt32(strarrCodeList[3]), Convert.ToInt32(strarrCodeList[4]), strarrCodeList[5], Convert.ToInt32(Request.QueryString["GLOBALFLAG"]), Convert.ToInt32(Request.QueryString["VERSIONID"]), Convert.ToInt32(Request.QueryString["PARENTFOLDERID"]),ref strOutput);
                        //}
                        //if (blnVersionCodeList == true)
                        //{
                        //    Response.Write("SUCCESS,");
                        //}
                        //else
                        //{
                        //    Response.Write("Failed while saving codelist data.");
                        //}
                        break;
                    case "TRANSFERXMLTODB":
						//int intError = objUTB.TransferXMLtoDB("CRF", strTrialName, "0", ref strOutput);
                        int intError = objUTB.TransferXMLtoDB("CRF", strTrialName, Convert.ToString(Request.QueryString["DeploymentType"]), ref strOutput);
                        if (intError == 1)
                        {
                            Response.Write("|~|" + strOutput.Replace("\"", "'") + "|~|"); 
                        }
                        else
                        {
                            Response.Write("SUCCESS,");
                        }
                        break;
                    case "EXECUTESCHEMA":
                        bool blnExecuteSchema = objUTB.ExecuteSchema(strTrialName, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DECOMPRESS":
                        bool blnDecompress = objUTB.DecompressFiles(strTrialName, Convert.ToString(Request.QueryString["SERVERPATH"]), "", ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "GETUSERROLE":
                        objUTB.GetPermission(strTrialName, strLoginID, ref strOutput);
                        Response.Write(strOutput);
                        break;

                    case "GETCRFOBJECTIDS":
                        objUTB.GetCrfObjectIds(strTrialName, strLoginID, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "VERIFYRULES":
                        objUTB.VerifyRules(strTrialName, strLoginID, ref strOutput);
                        Response.Write(strOutput);
                        break;
                    case "DEPLOYRULES":
                        objUTB.DeployRules(strTrialName, strLoginID, ref strOutput);
                        Response.Write(strOutput);
                        break;

                    default:
                        Response.Write(string.Format("Method - {0} needs to be implemented...", strFunctionName));
                        break;
                }
            }
            catch (Exception ExGetTrialDeploymentDetails)
            {
                AccLogHandler.LogException(strTrialName, ExGetTrialDeploymentDetails);
            }
            finally
            {               
            }
        }
    }
}
