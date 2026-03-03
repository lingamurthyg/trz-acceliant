/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Reports
File Name : Report.cs
Type : Middle Layer Object Common methods
Description : 
Author : Trianz
Copyright : Trianz
Current Version : 1.0
Created on : 15-Nov-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         15-Nov-2012     Trianz          Initial version     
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
using System.Text;
using Acceliant.GlobalizationHandler;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Reporting;
using CrystalDecisions.CrystalReports.Engine;
using System.Configuration;
using System.Xml.Linq;
using System.Collections;
using System.Web.UI.WebControls;

namespace Acceliant.CoreLibrary
{
    public class Report
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        #region GetReportScheduleParamVals
        /*
         -----------------------------------------------------------------------------
         Function Name : GetReportScheduleParamVals 
         Description   : Gets the Report Filter values
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,pstrReportId
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */
        public DataTable GetReportScheduleParamVals(string pstrTrialName, string pstrReportId)
        {
            string strReportQuery = string.Empty;
            DataTable dtblReportParams = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblReportParams = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                strReportQuery = "SELECT A.REPORTPARAMETERID,A.FIELDVALUE,B.FIELDNAME,B.FIELDTYPE,A.OPERATORVALUE,A.FIELDTYPE AS FIELDTYPEVAL FROM REPORTDEFINITIONSDTLS B,REPORTSCHEDULEINFODTLS A,";
                strReportQuery += " REPORTSCHEDULESINFO C WHERE A.REPORTPARAMETERID = B.REPORTPARAMETERID  AND A.REPORTID = C.REPORTID AND C.REPORTDEFNID = B.REPORTDEFNID AND A.REPORTID =" + pstrReportId;

                dtblReportParams = objDBHelper.FillDataTable(strReportQuery);
                return dtblReportParams;

            }
            catch (Exception exReporList)
            {
                AccLogHandler.LogException(pstrTrialName, exReporList);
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

        #endregion

        #region GetTimeForReportGeneration
        /*
         -----------------------------------------------------------------------------
         Function Name : GetTimeForReportGeneration() 
         Description   : Checks the time for report generation
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,pstrRuntime
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */

        private bool GetTimeForReportGeneration(string pstrTrialName, string pstrRuntime)
        {
            string[] strSplitReportTime = null;
            string[] strSplitCurrentTime = null;
            string strCurrentTime = string.Empty;
            int intHour = 0;
            int intMin = 0;
            int intActualHour = 0;
            int intActualMin = 0;
            double dblDifftime = 0.0;
            DateTime dteGetTodayDate;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                dteGetTodayDate = Convert.ToDateTime(strUTCDateTime); 

                strCurrentTime = dteGetTodayDate.ToString("HH:mm");
                strSplitCurrentTime = strCurrentTime.Split(':');
                intActualHour = Convert.ToInt32(strSplitCurrentTime[0]);
                intActualMin = Convert.ToInt32(strSplitCurrentTime[1]);

                strSplitReportTime = pstrRuntime.Split(':');
                intHour = Convert.ToInt32(strSplitReportTime[0]);
                intMin = Convert.ToInt32(strSplitReportTime[1]);

                dblDifftime = ((intActualHour * 60) + intActualMin) - ((intHour * 60) + intMin);
                if (Math.Abs(dblDifftime) <= 5)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
                throw ex;
            }
        }

        #endregion

        #region GenerateRecReports
        /*
         -----------------------------------------------------------------------------
         Function Name : GenerateRecReports() 
         Description   : Gets the list of reports to be generated
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName
         Returns       : DataTable
         -----------------------------------------------------------------------------
         */

        private DataTable GenerateRecReports(string pstrTrialName)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblTrialNames = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = " SELECT A.REPORTID,TO_CHAR(A.REPORTRUNTIME,'HH24:MI') AS REPORTRUNTIME,A.REPORTFREQ,A.REPORTDEFNID,B.RPTFILENAME,A.REPORTDAYS,A.REPORTDATECOUNT, ";
                    strSQL += " A.REPORTNAME,A.LANGUAGE FROM REPORTSCHEDULESINFO A,REPORTDEFINITIONS B WHERE A.STARTDATE <= TO_DATE('" + DateTime.UtcNow.ToShortDateString() + "','mm/dd/yyyy') AND A.REPORTMODE = 1 ";
                    strSQL += " AND A.ISDELETED = 0 AND A.REPORTDEFNID = B.REPORTDEFNID	";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "SELECT A.REPORTID,SUBSTRING(CONVERT(VARCHAR,A.REPORTRUNTIME,108),1,5) REPORTRUNTIME,A.REPORTFREQ,A.REPORTDEFNID,";
                    strSQL += " B.RPTFILENAME,A.REPORTDAYS,A.REPORTDATECOUNT,A.REPORTNAME,A.LANGUAGE FROM REPORTSCHEDULESINFO A,REPORTDEFINITIONS B WHERE ";
                    strSQL += " A.STARTDATE <= CONVERT(DATETIME,'" + DateTime.UtcNow.ToShortDateString() + "') AND A.REPORTMODE = 1 AND A.ISDELETED = 0 AND A.REPORTDEFNID = B.REPORTDEFNID ";
                }
                return objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ex)
            {
               return dtblTrialNames;
               throw ex;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }

            }
        }

        #endregion

        #region GenerateRecReportForAReportID
        /*
         -----------------------------------------------------------------------------
         Function Name : GenerateRecReportForAReportID() 
         Description   : Gets the list of reports to be generated
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName
         Returns       : void
         -----------------------------------------------------------------------------
         */

        public void GenerateRecReportForAReportID(string pstrTrialName)
        {
            DataTable dtblReportList = null;
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            int intCount = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblReportList = GenerateRecReports(pstrTrialName);

                if (dtblReportList.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtblReportList.Rows)   
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSQL = "SELECT COUNT(*) FROM REPORTVIEWS WHERE TO_CHAR(CURRENT_DATE, 'DD-MON-YYYY') = TO_CHAR(TIMESTAMP, 'DD-MON-YYYY') AND REPORTID = " + drow["REPORTID"].ToString();
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSQL = "SELECT COUNT(*) FROM REPORTVIEWS WHERE CONVERT(varchar(100), GETDATE(), 112) = CONVERT(varchar(100), TIMESTAMP, 112) AND REPORTID = " + drow["REPORTID"].ToString();
                        
                        intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                        if (intCount == 0)
                        {
                            if (GetTimeForReportGeneration(pstrTrialName, drow["REPORTRUNTIME"].ToString()))
                            {
                                GenerateReport(pstrTrialName, drow["REPORTID"].ToString(), drow["REPORTRUNTIME"].ToString(), drow["REPORTFREQ"].ToString(), drow["REPORTDEFNID"].ToString(), drow["RPTFILENAME"].ToString(), drow["REPORTDAYS"].ToString(), drow["REPORTDATECOUNT"].ToString(), drow["REPORTNAME"].ToString(), drow["LANGUAGE"].ToString());
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message.ToString());
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblReportList != null)
                {
                    dtblReportList.Dispose();
                }
            }
        }

        #endregion

        #region GetFilterValues
        /*
         -----------------------------------------------------------------------------
         Function Name : GetFilterValues 
         Description   : Gets the filter values
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,dtblReportParamVals,pstrReportID,pstrReportDefId
         Returns       : string
         -----------------------------------------------------------------------------
        */

        public string GetFilterValues(string pstrTrialName, DataTable dtblReportParamVals,string pstrReportID, string pstrReportDefId)
        {
            StringBuilder strAppendFilterValue = new StringBuilder();
            string strValue = string.Empty;
            try
            {
                foreach (DataRow drow in dtblReportParamVals.Rows)
                {
                    string[] strarrSites;
                    if (drow["FIELDVALUE"].ToString() != string.Empty)
                    {

                        if (drow["FIELDVALUE"].ToString().IndexOf(',') > 0)
                        {
                            strarrSites = drow["FIELDVALUE"].ToString().Split(',');
                            strAppendFilterValue.Append("(");
                            for (int i = 0; i < strarrSites.Length; i++)
                            {
                                strAppendFilterValue.Append("{" + drow["FIELDNAME"].ToString() + "} = '" + strarrSites[i].ToString() + "'");
                                if (i + 1 != strarrSites.Length)
                                    strAppendFilterValue.Append(" OR ");
                            }
                            strAppendFilterValue.Append(")");
                            strAppendFilterValue.Append(" and ");
                        }
                        else
                        {
                            
                            strAppendFilterValue.Append("{" + drow["FIELDNAME"].ToString() + "}");
                            if (drow["FIELDTYPEVAL"].ToString() == "3")
                            {
                                string[] strarrDate = null;
                                strarrDate = drow["FIELDVALUE"].ToString().Split('/');
                                strAppendFilterValue.Append("=Date(" + strarrDate[2].ToString() + "," + strarrDate[0].ToString() + "," + strarrDate[1].ToString() + ") ");
                            }
                            else
                            {
                                strValue = drow["OPERATORVALUE"].ToString();
                                strAppendFilterValue.Append(strValue.ToString());
                                strAppendFilterValue.Append("'" + drow["FIELDVALUE"].ToString() + "'");
                                strAppendFilterValue.Append(" and ");
                            }
                        }
                    }
                }
                strAppendFilterValue.Append("{REPORTSCHEDULEVIEW.REPORTID}=" + Convert.ToInt32(pstrReportID));
                
                return strAppendFilterValue.ToString();
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(pstrTrialName, exTrialID);
                return "";
            }
        }

        #endregion

        #region GenerateReport
        /*
        -----------------------------------------------------------------------------
        Function Name : GenerateReport() 
        Description   : Gets the list of reports to be generated
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrReportID,pstrReportRunTime,pstrReportFreq,pstrReportDefId,pstrReportFileName,pstrReportDays,pstrDataCount,pstrReportName,pstrLanguage
        Returns       : void
        -----------------------------------------------------------------------------
        */

        public void GenerateReport(string pstrTrialName, string pstrReportID, string pstrReportRunTime, string pstrReportFreq, string pstrReportDefId, string pstrReportFileName, string pstrReportDays, string pstrDataCount, string pstrReportName, string pstrLanguage)
        {
            DataTable dtblReportParamVals = null;
            string strFilter = string.Empty;
            string strReportWeekDay = string.Empty;
            string strFileLoadPath = string.Empty;
            string strGenFileName = string.Empty;
            string strCurrentDay = string.Empty;
            string strcurrentDate = string.Empty;
            bool blnDayMatch = false;
            string sDate = DateTime.Now.ToString();
            DateTime dteValue = (Convert.ToDateTime(sDate.ToString()));
            strCurrentDay = dteValue.DayOfWeek.ToString();
            strcurrentDate = dteValue.Day.ToString();
            try
            {
                dtblReportParamVals = GetReportScheduleParamVals(pstrTrialName, pstrReportID);
                strFilter = GetFilterValues(pstrTrialName,dtblReportParamVals, pstrReportID, pstrReportDefId);


                if (pstrReportFreq == "0")
                {
                    GenerateReportFile(pstrTrialName,"", "3", "All", strFilter, pstrReportDefId, pstrReportName, pstrReportFileName, pstrLanguage, pstrReportID, "SVC", ref strFileLoadPath, ref strGenFileName);
                }
                else if (pstrReportFreq == "1")
                {
                    string[] strWeekDays = pstrReportDays.Split(',');
                    string[] strarrWeekDay = { "Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday" };
                    
                    for (int i = 0; i < strWeekDays.Length; i++)
                    {
                        if (strarrWeekDay[Convert.ToInt32(strWeekDays[i])] == strCurrentDay)
                        {
                            blnDayMatch = true;
                            break;
                        }
                    }
                
                    if (blnDayMatch == true)
                        GenerateReportFile(pstrTrialName,"", "3", "All", strFilter, pstrReportDefId, pstrReportName, pstrReportFileName, pstrLanguage, pstrReportID, "SVC", ref strFileLoadPath, ref strGenFileName);
                    else
                        return;
                }
                else if (pstrReportFreq == "2")
                {
                    if (pstrDataCount == strcurrentDate)
                        GenerateReportFile(pstrTrialName,"", "3", "All", strFilter, pstrReportDefId, pstrReportName, pstrReportFileName, pstrLanguage, pstrReportID, "SVC", ref strFileLoadPath, ref strGenFileName);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message.ToString());
            }
            finally
            {
                dtblReportParamVals.Dispose();
            }
        }

        #endregion

        #region Get parameter information from ReportParameter.xml
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetReportParameters
        Description   : Method is used to get the report parameters
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetReportParameters(string pstrReportName,string pstrFrom, string pstrLanguage, string pstrLoginID, ref Dictionary<string, string> dicResouceValue)
        {
            string strXMLFilePath = string.Empty;
            DataTable dtblResource = null;
            GlobalizationManager objGlobalization = null;
            try
            {
                dtblResource = new DataTable();
                objGlobalization = new GlobalizationManager();

                if (pstrFrom == "APP")
                    strXMLFilePath = HttpContext.Current.Server.MapPath("~\\Reports\\ReportParameter.xml");
                else
                {
                    string strAssemblyName = System.Reflection.Assembly.GetExecutingAssembly().Location;
                    strAssemblyName = Path.GetDirectoryName(strAssemblyName);
                    strAssemblyName = strAssemblyName.Replace("bin\\Debug", "");
                    strAssemblyName = strAssemblyName.Replace("bin\\Release", "");
                    strAssemblyName = strAssemblyName.Replace("\\bin", "\\");
                    strXMLFilePath = strAssemblyName + "Reports\\ReportParameter.xml";
                }

                XElement xelement = XElement.Load(strXMLFilePath);
                IEnumerable<XElement> xEleReportParam = xelement.Elements();
                string strParam = string.Empty;
                foreach (var xEleReport in xEleReportParam)
                {
                    if (xEleReport.Attribute("Name").Value == pstrReportName)
                    {
                        IEnumerable<XNode> xe1 = xEleReport.Nodes();
                        foreach (XElement xn in xe1)
                        {
                           dicResouceValue.Add(xn.Attribute("Key").Value, xn.Attribute("Value").Value);
                        }
                        string[] strarrResource = dicResouceValue.Select(kvp => kvp.Value.ToString()).ToArray();
                        string[] strarrParam = dicResouceValue.Select(kvp => kvp.Key.ToString()).ToArray();

                        if (pstrFrom == "APP")
                            dtblResource = objGlobalization.GetMultipleResourceLabels(pstrLanguage, strarrResource);
                        else
                            dtblResource = objGlobalization.GetResourceLabelsForOthers(pstrLanguage, strarrResource);

                        for (int intCount = 0; intCount < dtblResource.Rows.Count; intCount++)
                            dicResouceValue[strarrParam[intCount]] = dtblResource.Rows[intCount][1].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
               throw ex;
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResource != null)
                {
                    dtblResource.Dispose();
                }
            }
        }
        #endregion

        #region GenerateReportFile
        /*
         -----------------------------------------------------------------------------
         Function Name : GenerateReportFile
         Description   : Gets the filter values
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,strMode,strFileFormat,strFilters,pstrReportDefId,pstrReportDefName,pstrReportFileName,strLanguage,pstrReportID, ref strFileLoadPath, ref strGenFileName
         Returns       : void
         -----------------------------------------------------------------------------
         strMode = 0 - OnDemand - Genearte only pdf format
         strMode = 1 - Export to any one format pdf,xls,doc,csv
         strMode = 3 - Scheduler Service - all formats pdf,xls,doc and csv
         
         */

        public void GenerateReportFile(string pstrTrialName,string pstrLoginID, string strMode, string strFileFormat, string strFilters, string pstrReportDefId, string pstrReportDefName, string pstrReportFileName, string strLanguage, string pstrReportID, string strFrom, ref string strFileLoadPath, ref string strGenFileName)
        {
            DBHelper objDBHelper = null;
            DataTable dtblReportParamVals = null;
            DataTable dtblResource = null;
            CTAdmin objCTAdmin = null;
            string strSQL = string.Empty;
            string strFullPath = string.Empty;
            string strFilePath = string.Empty;
            string strReportFormat = string.Empty;
            string strFinal = string.Empty;
            string strFileName = string.Empty;
            string strReportPath = string.Empty;
            string strResourceDesc = string.Empty;
            string strFileID = string.Empty;
            ReportDocument document = new ReportDocument();
              
            try
            {                
                objDBHelper = new DBHelper(pstrTrialName);
                dtblReportParamVals = new DataTable();
                dtblResource = new DataTable();
                objCTAdmin = new CTAdmin();
                if (strMode == "3")
                {
                    dtblReportParamVals = GetReportScheduleParamVals(pstrTrialName, pstrReportID);
                    strFilters = GetFilterValues(pstrTrialName,dtblReportParamVals, pstrReportID, pstrReportDefId);
                }

                if (strMode == "0")
                    strReportFormat = "pdf";
                else
                {
                    switch (strFileFormat)
                    {
                        case "pdf":
                            strReportFormat = "pdf";
                            break;
                        case "excel":
                            strReportFormat = "xls";
                            break;
                        case "word":
                            strReportFormat = "doc";
                            break;
                        case "csv":
                            strReportFormat = "csv";
                            break;
                        case "All":
                            strReportFormat = "All";
                            break;
                    }
                }
              
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT GENFILE_SEQ.NEXTVAL FILEID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT NEXT VALUE FOR GENFILE_SEQ";

                strFileID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strFilePath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strFullPath = strFilePath + pstrTrialName;
                if(pstrReportDefName=="PrintQueue")
                    strFinal = strFullPath + "\\PrintQueue\\";
                else
                    strFinal = strFullPath + "\\Repviews\\";

                if (strFileFormat == "CRFSpecific")
                {
                    string[] strarrFile = pstrReportFileName.Split('.');
                    strFileName = strarrFile[0].ToString() + "_" + strFileID + "." + strReportFormat;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strReportPath = strFullPath + "\\DeployedRepDefns\\Oracle\\CRFRpts\\" + pstrReportFileName;
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strReportPath = strFullPath + "\\DeployedRepDefns\\SqlServer\\CRFRpts\\" + pstrReportFileName;
                }
                else
                {
                    strFileName = pstrReportDefName + "_" + strFileID + "." + strReportFormat;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strReportPath = strFullPath + "\\DeployedRepDefns\\Oracle\\" + pstrReportFileName;
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strReportPath = strFullPath + "\\DeployedRepDefns\\SqlServer\\" + pstrReportFileName;
                }
                document.Load(strReportPath);

                Dictionary<string, string> dict = new Dictionary<string, string>();
                GetReportParameters(pstrReportFileName, strFrom, strLanguage, pstrLoginID, ref dict);
                if (dict.Count > 0)
                {
                    if (pstrReportFileName == "DataQuery.rpt")
                    {
                        document.SetParameterValue("PreparedBy", pstrLoginID);
                    }
                    foreach (KeyValuePair<string, string> entry in dict)
                    {
                        document.SetParameterValue(entry.Key, entry.Value);
                    }
                }
                                              
                CrystalDecisions.Web.CrystalReportViewer crystalReportView = new CrystalDecisions.Web.CrystalReportViewer();
                ConnectionInfo objConnection = new ConnectionInfo();
                objConnection.AllowCustomConnection = true;
                string strAppSettings = string.Empty;
                string[] arrConnectionString = null;
                string[] arrDataSourceString = null;
                string strDataSource = string.Empty;
                string strUSerName = string.Empty;
                string strPassword = string.Empty;
                string lstrDatabaseName = string.Empty;
                strUSerName = objCTAdmin.GetAttribDetails(pstrTrialName,"CTDBDETAILS","DBLoginID");
                strPassword = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDBDETAILS", "DBPwd");
                lstrDatabaseName = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDBDETAILS", "DBName");

                strAppSettings = Configuration.ConnectionString;

                if (strAppSettings.ToUpper().IndexOf("DATA SOURCE") > -1)
                {
                    arrConnectionString = strAppSettings.Split(';');
                    foreach (string strTemp in arrConnectionString)
                    {
                        if (strTemp.ToUpper().IndexOf("DATA SOURCE") > -1)
                        {
                            arrDataSourceString = strTemp.Split('=');
                            strDataSource = arrDataSourceString[1].ToString();
                        }
                    }
                }

                objConnection.ServerName = strDataSource.ToString().Trim();
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    objConnection.DatabaseName = lstrDatabaseName;
                objConnection.UserID = strUSerName;
                objConnection.Password = strPassword;

                TableLogOnInfos crTableLogonInfos = new TableLogOnInfos();
               
                foreach (CrystalDecisions.CrystalReports.Engine.Table table1 in document.Database.Tables)
                {
                    TableLogOnInfo crTableLogonInfo = table1.LogOnInfo;
                    crTableLogonInfo.ConnectionInfo = objConnection;
                    table1.ApplyLogOnInfo(crTableLogonInfo);
                    crTableLogonInfos.Add(crTableLogonInfo);
                }
                crystalReportView.LogOnInfo = crTableLogonInfos;
                crystalReportView.RefreshReport();
                crystalReportView.SelectionFormula = strFilters;              
                crystalReportView.ReportSource = document;
                document.RecordSelectionFormula = strFilters;
                string[] arrstrFileType = strFileName.Split('.');          

                if (strMode != "3")
                {
                    if (arrstrFileType[1].ToString() == "pdf")
                        document.ExportToDisk(ExportFormatType.PortableDocFormat, strFinal + strFileName);
                    else if (arrstrFileType[1].ToString() == "xls")
                        document.ExportToDisk(ExportFormatType.Excel, strFinal + strFileName);
                    else if (arrstrFileType[1].ToString() == "doc")
                        document.ExportToDisk(ExportFormatType.WordForWindows, strFinal + strFileName);
                    else if (arrstrFileType[1].ToString() == "csv")
                        document.ExportToDisk(ExportFormatType.CharacterSeparatedValues, strFinal + strFileName);
               
                }
                else
                {
                   
                    document.ExportToDisk(ExportFormatType.PortableDocFormat, strFinal + arrstrFileType[0].ToString()+".pdf");
                    document.ExportToDisk(ExportFormatType.Excel, strFinal + arrstrFileType[0].ToString() + ".xls");
                    document.ExportToDisk(ExportFormatType.WordForWindows, strFinal + arrstrFileType[0].ToString() + ".doc");
                    document.ExportToDisk(ExportFormatType.CharacterSeparatedValues, strFinal + arrstrFileType[0].ToString() + ".csv");
                    strFileName = arrstrFileType[0].ToString();
                   

                }

                if (strMode == "0" || strMode == "1")
                {
                    strFileLoadPath = strFinal + arrstrFileType[0].ToString() + "." + strReportFormat;
                    strGenFileName = arrstrFileType[0].ToString() + "." + strReportFormat;
                }
                else
                {
                    strFileLoadPath = "";
                    strGenFileName = "";
                }
                if (strMode == "3")
                    UpdateReportGenInfo(pstrTrialName, pstrReportDefName, arrstrFileType[0].ToString(), pstrReportID);
               
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                finally
                {
                    if (objDBHelper != null)
                    {
                        objDBHelper = null;
                    }
                    if (dtblReportParamVals != null)
                    {
                        dtblReportParamVals.Dispose();
                    }
                    if (dtblResource != null)
                    {
                        dtblResource.Dispose();
                    }
                    if (document != null)
                    {
                        document.Close();
                        document.Dispose();
                    }
                }
            }

        #endregion

        #region UpdateReportGenInfo
        /*
         -----------------------------------------------------------------------------
         Function Name : UpdateReportGenInfo 
         Description   : Gets the filter values
         Author        : R.SaravanaPerumal
         Arguments     : pstrTrialName,pstrReportDefName,pstrFileName,pstrReportID
         Returns       : string
         -----------------------------------------------------------------------------
         */

        public void UpdateReportGenInfo(string pstrTrialName, string pstrReportDefName, string pstrFileName, string pstrReportID)
        {
            StringBuilder strReportQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconReport = null;
            IDbTransaction dtrReport = null;
            int intQueryStatus = 0;
            string[] strFormat = new string[4];
            strFormat[0] = "pdf";
            strFormat[1] = "xls";
            strFormat[2] = "doc";
            strFormat[3] = "csv";
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                dconReport = objDBHelper.GetConnObject();
                dtrReport = dconReport.BeginTransaction();
                for (int i = 0; i < 4; i++)
                {
                    strReportQuery.Length = 0;
                    strReportQuery.Append("INSERT INTO REPORTVIEWS(GENREPORTID,REPORTID,REPORTNAME,FILENAME,TIMESTAMP,ISDELETED) VALUES ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strReportQuery.Append("(GENREPORTID_SEQ.NEXTVAL,");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        string strSQLNextVal = "SELECT NEXT VALUE FOR GENREPORTID_SEQ";
                        int intNextVal = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQLNextVal));
                        strReportQuery.Append("(" + intNextVal + ",");
                    }
                    strReportQuery.Append(pstrReportID + ",");
                    strReportQuery.Append("'" + pstrReportDefName + "',");
                    strReportQuery.Append("'" + pstrFileName+"."+strFormat[i].ToString() + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strReportQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),0)");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strReportQuery.Append("convert(datetime,'" + strUTCDateTime + "'),0)");
                    }
                   
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strReportQuery.ToString(), dtrReport);
                }
                dtrReport.Commit();
            }
            catch (Exception ex)
            {
                dtrReport.Rollback();
                AccLogHandler.LogMessage(pstrTrialName, ex.Message.ToString());
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconReport != null)
                {
                    dconReport = null;
                }
                if (dtrReport != null)
                {
                    dtrReport = null;
                }
            }
        }
        #endregion

        #region FillDataType
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : FillDataType
       Description   : This Method is used to dynamically fill DataType
       Author        : R.SaravanaPerumal
       Arguments     : cboObject
       Returns       : DropDownList
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public void FillOperatorAndDataType(DropDownList cboOprObject, DropDownList cboDataTypeObject, string pstrNumeric, string pstrText, string pstrDate)
        {
            string[] strarrDataType = new string[] { "", pstrNumeric, pstrText, pstrDate };
            for (int intCount = 0; intCount < strarrDataType.Length; intCount++)
            {
                ListItem liFileType = new ListItem(strarrDataType[intCount].ToString(), Convert.ToString(intCount));
                cboOprObject.Items.Add(liFileType);
            }

            string[] strarrOperator = new string[] { "=", "<", "<=", "<>", ">=", ">" };
            for (int intLoop = 0; intLoop < strarrOperator.Length; intLoop++)
            {
                ListItem liFileType = new ListItem(strarrOperator[intLoop].ToString(), strarrOperator[intLoop].ToString());
                cboDataTypeObject.Items.Add(liFileType);
            }
        }
        #endregion

        #region FindNextDateTime
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : FindNextDateTime
       Description   : This Method is used to get the next renewal frequency
       Author        : R.SaravanaPerumal
       Arguments     : strFreqType,strReportDate,strReportTime,strDay,strWeekDays
       Returns       : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public string FindNextDateTime(string strFreqType, string strReportDate, string strReportTime, string strDay, string strWeekDays, string strTimeDiff)
        {
            string strNextDateTime = string.Empty;
            try
            {
                string strActualDate = string.Empty;
               
                string strToday = string.Empty;
                string[] strarrTime;
                int intAddHour = 0;
                int intAddMin = 0;
                int intDate = 0;
                DateTime dteCurrentTimeStamp = Convert.ToDateTime(DateTime.UtcNow.ToString("dd-MMM-yyyy HH:mm:ss"));

                DateTime dteStartDate = Convert.ToDateTime(strReportDate + " " + strReportTime);
                strActualDate = dteStartDate.ToString("dd-MMM-yyyy HH:mm:ss");
                strToday = Convert.ToDateTime(dteCurrentTimeStamp).DayOfWeek.ToString();
                intDate = Convert.ToInt32(Convert.ToDateTime(dteCurrentTimeStamp).Day);
                if (strTimeDiff.IndexOf('.') > 0)
                {
                    strarrTime = strTimeDiff.Split('.');
                    intAddHour = Convert.ToInt32(strarrTime[0]);
                    intAddMin = Convert.ToInt32(strarrTime[1]);
                    if (intAddMin == 5)
                        intAddMin = 30;
                    else
                        intAddMin = 0;
                }
                else
                {
                    intAddHour = Convert.ToInt32(strTimeDiff);
                    intAddMin = 0;
                }
                DateTime dteUserTime;
                if (strFreqType == "1")
                {
                    DateTime dteActualDate = Convert.ToDateTime(strActualDate);
                    strActualDate = Convert.ToString(dteCurrentTimeStamp.ToString("dd-MMM-yyyy"));
                    dteUserTime = Convert.ToDateTime(strActualDate + " " + strReportTime);
                    dteUserTime = Convert.ToDateTime(dteUserTime).Add(new TimeSpan(intAddHour, intAddMin, 0));
                }
                else
                    dteUserTime = Convert.ToDateTime(strActualDate).Add(new TimeSpan(intAddHour, intAddMin, 0));

                dteCurrentTimeStamp = Convert.ToDateTime(dteCurrentTimeStamp).Add(new TimeSpan(intAddHour, intAddMin, 0));
                dteUserTime = Convert.ToDateTime(dteUserTime.ToString("dd-MMM-yyyy HH:mm:ss"));

                switch (strFreqType)
                {
                    case "0":
                        if (Convert.ToDateTime(dteCurrentTimeStamp) > Convert.ToDateTime(dteUserTime))
                        {
                            TimeSpan diffDate1 = Convert.ToDateTime(dteCurrentTimeStamp).Subtract(Convert.ToDateTime(dteUserTime.ToString("dd-MMM-yyyy HH:mm:ss")));
                            int intDays = diffDate1.Days;
                            int intHours = diffDate1.Hours;
                            int intMin = diffDate1.Minutes;
                            if (intDays > 0 || intHours > 0 || intMin > 0)
                                return dteUserTime.AddDays(intDays + 1).ToString("dd-MMM-yyyy HH:mm");
                        }
                        else
                            return dteUserTime.ToString("dd-MMM-yyyy HH:mm");
                        break;

                    case "1":
                        string strWeekDay = string.Empty;
                        DateTime dteCurrentDay = DateTime.UtcNow;
                        Hashtable htblWeekDays = new Hashtable();
                        int intDayCount = 0;
                        string strActUserDateDiff = "";
                        string strUserDate = "";
                        string strFlag = "0";

                        strToday = dteCurrentDay.DayOfWeek.ToString();
                        htblWeekDays.Add("Sunday", 0);
                        htblWeekDays.Add("Monday", 1);
                        htblWeekDays.Add("Tuesday", 2);
                        htblWeekDays.Add("Wednesday", 3);
                        htblWeekDays.Add("Thursday", 4);
                        htblWeekDays.Add("Friday", 5);
                        htblWeekDays.Add("Saturday", 6);

                        int intEndDate = Convert.ToInt32(htblWeekDays[strToday]);
                        foreach (string strDays in strWeekDays.Split(','))
                        {
                            if (Convert.ToInt32(strDays) == intEndDate)
                            {
                                TimeSpan diffDate1 = Convert.ToDateTime(dteCurrentTimeStamp).Subtract(Convert.ToDateTime(dteUserTime.ToString("dd-MMM-yyyy HH:mm:ss")));
                                int intDays = diffDate1.Days;
                                int intHours = diffDate1.Hours;
                                int intMin = diffDate1.Minutes;
                                if (intDays < 0 || intHours < 0 || intMin < 0)
                                {
                                    strFlag = "1";
                                    break;
                                }
                            }
                            if (strActUserDateDiff == "")
                                strActUserDateDiff = strDays;

                            if (Convert.ToInt16(strDays) > intEndDate)
                            {
                                strUserDate = (Convert.ToInt16(strDays) - intEndDate).ToString();
                                break;
                            }
                        }
                        if (strFlag == "0")
                        {
                            if (strUserDate == "")
                            {
                                intDayCount = Convert.ToInt16(7 - intEndDate + Convert.ToInt16(strActUserDateDiff));
                            }
                            else
                            {
                                intDayCount = Convert.ToInt16(strUserDate);
                            }
                        }

                        dteCurrentTimeStamp = Convert.ToDateTime(dteCurrentTimeStamp.ToString("dd-MMM-yyyy") + " " + dteUserTime.ToString("HH:mm"));
                        return dteCurrentTimeStamp.AddDays(intDayCount).ToString("dd-MMM-yyyy HH:mm");

                    case "2":
                        if (intDate == Convert.ToInt32(strDay))
                        {
                            if (Convert.ToDateTime(dteCurrentTimeStamp) > Convert.ToDateTime(dteUserTime))
                            {
                                TimeSpan diffDate1 = Convert.ToDateTime(dteCurrentTimeStamp).Subtract(Convert.ToDateTime(dteUserTime.ToString("dd-MMM-yyyy HH:mm:ss")));
                                int intDays = diffDate1.Days;
                                int intHours = diffDate1.Hours;
                                int intMin = diffDate1.Minutes;
                                if (intDays > 0 || intHours > 0 || intMin > 0)
                                    return dteUserTime.AddMonths(1).ToString("dd-MMM-yyyy HH:mm");
                            }
                            else
                                return dteUserTime.ToString("dd-MMM-yyyy HH:mm");
                        }
                        else
                        {
                            return dteUserTime.AddMonths(1).ToString("dd-MMM-yyyy HH:mm");
                        }
                        break;
                }
                return strNextDateTime;
            }
            catch
            {
                return "";
            }
        }
        #endregion

     }
 }

