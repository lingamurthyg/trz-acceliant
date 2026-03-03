/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Database Export
File Name : DatabaseExportCommon.cs
Type : Business Object
Description : Common methods.
Author : Prabhakaran
Copyright : Trianz
Current Version : 1.0
Created on : 09-Feb-2011
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         09-Feb-2011     Prabhakaran     Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Data;
using System.Data.Odbc;
using System.IO;
using ICSharpCode.SharpZipLib.Zip;
using ICSharpCode.SharpZipLib.Core;
using System.Collections;
using System.Text;
using System.Xml;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Collections.Generic;
using System.Linq;

namespace Acceliant.DatabaseExport
{
	/// <summary>
	/// Summary description for DBManager.
	/// </summary>
    public class DatabaseExportCommon
    {

        /// <summary>
        /// Main method - will be called from the AcceliantExportMSgs service
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strLoginID"></param>
        /// <param name="strSiteIDs"></param>
        /// <param name="strSubjectIDs"></param>
        /// <param name="strFormatType"></param>
        /// <param name="strSectionIDs"></param>
        /// <param name="strSectionNames"></param>
        /// <param name="blnSplitSreMre"></param>
        /// <param name="blnCompressFlag"></param>
        /// <param name="strFileType"></param>
        /// <returns></returns>
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strVersionID = string.Empty;
        string strGlobalFileType = string.Empty;
        string strGlobalFormatType = string.Empty;
        bool mblnVisit = false;
		string strXMLReadOnly = string.Empty;
        public bool ExportDataToFile(string strTrialName, string strLoginID, string strSiteIDs, string strSubjectIDs,
                                    string strFormatType, string strSectionIDs, string strSectionNames,
                                    bool blnSplitSreMre, bool blnCompressFlag, string strFileType, string strCodelistType, string strVisitIDs, string strVisitNames)
        {
            DBHelper objDBHelper = null;
            DatabaseExportCommon objDBExpCommon = null;
            string strConnectionString = string.Empty;
            string strResult = string.Empty;

            string strFileID = string.Empty;
            string strSQL = string.Empty;
            string strSQL1 = string.Empty;
            string strSQL2 = string.Empty;
            string strDataFilePath = string.Empty;
            string strTempSiteIDs = string.Empty;
            string strTempSubjectIDs = string.Empty;
            string strHeaderColumns = string.Empty;
            string strHeaderColumnsAlias = string.Empty;
            string strFileName = string.Empty;
            string strColNames = string.Empty;
            string strColNames1 = string.Empty;
            string strColNames2 = string.Empty;
            string strDataFileNetworkPath = string.Empty;
            string strFileNamesToZip = string.Empty;
            Hashtable htFldDetails = new Hashtable();
            Hashtable htSecDetails;
            Hashtable htPureMREDetails;
            Hashtable htMREDetails;
            Hashtable htSectionLabels = new Hashtable();
            string strPosition = string.Empty;
            string strSectionLabels = string.Empty;
            bool blnSiteIDsPresent = true;
            bool blnSubjectIDsPresent = true;
            string strHeader = string.Empty;
            string strSplitName = string.Empty;
            string strCreatedFileNames = string.Empty;
            bool blnCodelistSelected = false;
            string strWriteFlag = string.Empty;
            string strEDCSiteIDs = string.Empty;
            string strPAPAERSiteIDs = string.Empty;
            string strTempFormatType = string.Empty;

            bool blnSubjectlistSelected = false;
            string strReceivedSitesIDs = string.Empty;
            string strReceivedSubjectIDs = string.Empty;
            string strSelectedSectionIDs = string.Empty;
            bool bSdtmExport = false;
            string strFolder = string.Empty;
            string lstrSdtmFileType = string.Empty;
            string strProcessingSec = string.Empty;
           // strFileType = strFileType.Replace("SDTM.", "");
            if (strFileType.IndexOf("SDTM.") >= 0)
            {
                strFileType = strFileType.Replace("SDTM.", "");
                bSdtmExport = true;
                blnSplitSreMre = false;
                blnCompressFlag = true;
                strVisitIDs = "";
                //strFormatType
                //string strSectionIDs, 
                //string strSectionNames,
                //string strCodelistType
                lstrSdtmFileType = strFileType;
                strFileType = "XPT";
            }
            else
                lstrSdtmFileType = strFileType;

            try
            {
                #region Export As Protected Moded
                Common objCommon = new Common();
                XmlDocument objXMLDoc = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref objXMLDoc);
                XmlNode objXmlNode = objXMLDoc.SelectSingleNode("configuration/crf/ExcelProtected");
                if (objXmlNode != null)
                {
                    if (objXmlNode.InnerText.Trim().ToUpper() == "YES")
                    {
                        strXMLReadOnly = "YES";
                    }
                }
                #endregion
                objDBHelper = new DBHelper(strTrialName);

                strVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS")); 
                objDBExpCommon = new DatabaseExportCommon();
                //Getting export file id from sequence
                //strFileID = GetExportFileID(objDBHelper);

                //Getting datafiles path to store the excel
                strDataFileNetworkPath = GetDataFilesPath(strTrialName);
                //strDataFilePath = strDataFileNetworkPath + strTrialName + "\\DataManager\\Export" + strFileID;
                strGlobalFileType = strFileType;
                strGlobalFormatType = strFormatType;
                strTempFormatType = strFormatType;
                if (strFileType == "XML") // CDISC export should have the fieldnames and data should be copied into one xml file. 
                {
                    strFormatType = "1";
                    blnSplitSreMre = false;
                    blnCompressFlag = true;
                }

                if (strFileType == "XPT")
                    strFormatType = "1";
                
                //Append SRE~MRE into filename if split SRE and MRE option selected
                if (blnSplitSreMre && (strFileType == "XLS" || strFileType == "XML"))
                {
                    strHeader = "SRE~MRE";
                    strDataFilePath += "SRE~MRE";
                }

                //strDataFilePath += "." + strFileType;
                //strFileName = Path.GetFileName(strDataFilePath);

                //Getting siteids for the user
                if (strSiteIDs == "N/A")
                {
                    blnSiteIDsPresent = false;
                    strTempSiteIDs = GetAccessibleSiteIDs(strTrialName, strLoginID);
                }
                else
                {
                    strSiteIDs = "'" + strSiteIDs + "'";
                    strSiteIDs = strSiteIDs.Replace(",", "','");
                    strTempSiteIDs = strSiteIDs;
                }
                //Getting subjectids for the sites
                if (strSubjectIDs == "N/A")
                {
                    blnSubjectIDsPresent = false;
                    strTempSubjectIDs = GetAccessibleSubjectIDs(objDBHelper, strTempSiteIDs);
                }
                else
                    strTempSubjectIDs = strSubjectIDs;

                strTempSubjectIDs = "'" + strTempSubjectIDs + "'";
                strTempSubjectIDs = strTempSubjectIDs.Replace(",", "','");

                //Removing codelists and subjectlists from the sectionlist
                if (strSectionIDs.IndexOf("-100,-200") > -1)
                {
                    strSectionIDs = strSectionIDs.Remove(strSectionIDs.IndexOf("-100,-200"), 9); // Removing -100,-200 string from the sectionid list
                    strSectionNames = strSectionNames.Remove(strSectionNames.IndexOf("Codelists,Subjectlists"), 22);  // Removing Codelists,Subjectlists string from the sectionname list
                    strSectionIDs = strSectionIDs.Trim().TrimStart(',');
                    strSectionNames = strSectionNames.Trim().TrimStart(',');
                    strSectionIDs = strSectionIDs.Trim().TrimEnd(',');
                    strSectionNames = strSectionNames.Trim().TrimEnd(',');
                    blnCodelistSelected = true;
                    blnSubjectlistSelected = true;
                }

                if (strSectionIDs.IndexOf("-200,-100") > -1)
                {
                    strSectionIDs = strSectionIDs.Remove(strSectionIDs.IndexOf("-200,-100"), 9); // Removing -100,-200 string from the sectionid list
                    strSectionNames = strSectionNames.Remove(strSectionNames.IndexOf("Subjectlists,Codelists"), 22);  // Removing Codelists,Subjectlists string from the sectionname list
                    strSectionIDs = strSectionIDs.Trim().TrimStart(',');
                    strSectionNames = strSectionNames.Trim().TrimStart(',');
                    strSectionIDs = strSectionIDs.Trim().TrimEnd(',');
                    strSectionNames = strSectionNames.Trim().TrimEnd(',');
                    blnCodelistSelected = true;
                    blnSubjectlistSelected = true;
                }

                //Removing codelists from the sectionlist
                if (strSectionIDs.IndexOf("-100") > -1)
                {
                    strSectionIDs = strSectionIDs.Remove(strSectionIDs.IndexOf("-100"), 4); // Removing -100 string from the sectionid list
                    strSectionNames = strSectionNames.Remove(strSectionNames.IndexOf("Codelists"), 9);  // Removing Codelists string from the sectionname list
                    strSectionIDs = strSectionIDs.Trim().TrimStart(',');
                    strSectionNames = strSectionNames.Trim().TrimStart(',');
                    strSectionIDs = strSectionIDs.Trim().TrimEnd(',');
                    strSectionNames = strSectionNames.Trim().TrimEnd(',');
                    blnCodelistSelected = true;
                }
                if (strSectionIDs.IndexOf("-200") > -1)
                {
                    strSectionIDs = strSectionIDs.Remove(strSectionIDs.IndexOf("-200"), 4); // Removing -100 string from the sectionid list
                    strSectionNames = strSectionNames.Remove(strSectionNames.IndexOf("Subjectlists"), 12);  // Removing Codelists string from the sectionname list
                    strSectionIDs = strSectionIDs.Trim().TrimStart(',');
                    strSectionNames = strSectionNames.Trim().TrimStart(',');
                    strSectionIDs = strSectionIDs.Trim().TrimEnd(',');
                    strSectionNames = strSectionNames.Trim().TrimEnd(',');
                    blnSubjectlistSelected = true;
                }
                if (strVisitIDs.Length > 0)
                {
                    mblnVisit = true;
                }

                SdtmExport objSdtmSAS = null;  // 943
                string lstrDirPath = string.Empty;
                string lstrFileSeqID = string.Empty;
                string lstrSdtmFileNm = string.Empty;
                string lstrSdtmZipFldrPath = string.Empty;
                if (bSdtmExport)
                {
                    blnCodelistSelected = false;
                    blnSubjectlistSelected = false;
                    lstrFileSeqID = GetExportFileID(objDBHelper);
                    lstrSdtmFileNm = strDataFileNetworkPath + strTrialName + "\\DataManager\\SdtmExport_{0}_" + lstrFileSeqID + "." + lstrSdtmFileType;
                    strFolder = strDataFileNetworkPath + strTrialName + "\\DataManager\\SdtmExport_" + lstrFileSeqID;
                    lstrSdtmZipFldrPath = strDataFileNetworkPath + strTrialName + "\\DataManager";
                    Directory.CreateDirectory(strFolder);
                    lstrSdtmFileNm =strFolder +  @"\{0}." + lstrSdtmFileType;

                    string lstrFileType = lstrSdtmFileType.Trim().ToUpper();
                    if (lstrFileType == "XPT")
                        objSdtmSAS = new SdtmSASExport();
                    else if (lstrFileType == "XLS")
                    {
                        lstrSdtmFileNm = string.Format(lstrSdtmFileNm, "SDTMExport");
                        objSdtmSAS = new SdtmXlsExport();
                    }

                    
                    objSdtmSAS.OpenBook(lstrSdtmFileNm, strTrialName);

                    
                    //Define.xml code 
                    SDTMDefine.WriteToXML(string.Format(@"{0}\Define.xml", strFolder), strTrialName);
                    File.Copy(string.Format(@"{0}\define2-0-0.xsl", strDataFileNetworkPath), string.Format(@"{0}\define2-0-0.xsl", strFolder));
                    File.Copy(string.Format(@"{0}\define_extension.xsd", strDataFileNetworkPath), string.Format(@"{0}\define_extension.xsd", strFolder));
                    strFileNamesToZip = "Define.xml,";
                    strFileNamesToZip += "define2-0-0.xsl,";
                    strFileNamesToZip += "define_extension.xsd,";
                    if (lstrSdtmFileType == "XLS")
                        strFileNamesToZip += Path.GetFileName(lstrSdtmFileNm);
                }

                if (strSectionIDs.Length > 0)
                {
                    string[] arrSectionIDs = strSectionIDs.Split(',');


                    htSecDetails = GetSectionNamesForSectionIDs(strTrialName, strSectionIDs, ref htSectionLabels);

                    htMREDetails = GetMRESectionIDs(objDBHelper, ref strSectionIDs, ref htFldDetails);

                    htPureMREDetails = GetPureMRESectionIDs(objDBHelper, strSectionIDs);

                    Hashtable htVisitDetails = GetVisitInfo(objDBHelper);

                    string strSubjectIDsToCheck = string.Empty;
                    if(blnSubjectIDsPresent)
                        strSubjectIDsToCheck = strTempSubjectIDs;
                    bool blnPaperSitePresent = IsPaperSitePresent(objDBHelper, strTempSiteIDs, strSubjectIDsToCheck, ref strEDCSiteIDs, ref strPAPAERSiteIDs);
                    string strHeaderTableName = string.Empty;
                    if (blnPaperSitePresent)
                    {
                        //For header section name, section id is 0. Getting the section name of sectionID-0 from hash table.
                        strHeaderColumns = GetHeaderColumnNames(objDBHelper, strCodelistType, ref strHeaderColumnsAlias);
                        strHeaderTableName = "CRF_" + htSecDetails["0"].ToString();
                    }

                    //Send mail
                    if (strSiteIDs == "N/A")
                        strSiteIDs = "ALL";
                    if (strSubjectIDs == "N/A")
                        strSubjectIDs = "ALL";

                    for (int secIter = 0; secIter < arrSectionIDs.Length; secIter++)
                    {
                        //// Generating fileID for each export file. Excluding XLS and XML files, because it should be in one file.
                        //if (secIter > 0 && strFileType != "XLS" && strFileType != "XML")
                        //{
                        //    strFileID = GetExportFileID(objDBHelper);
                        //    strDataFilePath = strDataFileNetworkPath + strTrialName + "\\DataManager\\Export" + strFileID;

                        //    strDataFilePath += "." + strFileType;
                        //    strFileName = Path.GetFileName(strDataFilePath);
                        //}

                        if (arrSectionIDs.Length == 1)
                            strPosition = "O"; // Only one section to be exported
                        else if (secIter == 0)
                            strPosition = "F"; // First section if more than one section to be exported
                        else if (secIter == arrSectionIDs.Length - 1)
                            strPosition = "L"; // Last section if more than one section to be exported
                        else
                            strPosition = "M";

                        string strTempSectionID = arrSectionIDs[secIter];

                        string strTempSectionName = htSecDetails[strTempSectionID].ToString();
                        string strTempSectionLabel = htSectionLabels[strTempSectionID].ToString();
                        strSectionLabels += strTempSectionLabel + ",";

                        //Adding Section Name as Part of Files in XPT,CSV and TXT
                        //bvelu, July 06th,2017.
                        if (secIter == 0)
                        {
                            if (strFileType == "XLS" || strFileType == "XML")
                            {
                                strFileID = GetExportFileID(objDBHelper);
                                strDataFilePath = strDataFileNetworkPath + strTrialName + "\\DataManager\\Export" + strFileID;
                                strDataFilePath += "." + strFileType;
                                strFileName = Path.GetFileName(strDataFilePath);
                            }
                            else   //For File types, CSV, TXT and SAS Formats.
                            {
                                strFileID = GetExportFileID(objDBHelper);
                                strDataFilePath = strDataFileNetworkPath + strTrialName + "\\DataManager\\Export" + strFileID + "_" + strTempSectionName;
                                strDataFilePath += "." + strFileType;
                                strFileName = Path.GetFileName(strDataFilePath);
                            }
                        }
                        if (secIter > 0 && strFileType != "XLS" && strFileType != "XML")
                        {
                            strFileID = GetExportFileID(objDBHelper);
                            strDataFilePath = strDataFileNetworkPath + strTrialName + "\\DataManager\\Export" + strFileID + "_" + strTempSectionName;
                            strDataFilePath += "." + strFileType;
                            strFileName = Path.GetFileName(strDataFilePath);
                        }

                        string strPrefferedTermAlias = string.Empty;
                        string strPrefferedTermString = GetExportPreferredTerms(objDBHelper, strTempSectionID, strTempSectionName, ref strPrefferedTermAlias);

                        //Extract puremre detail for given sectionID
                        object objPureMRE = htPureMREDetails[strTempSectionID];
                        string strPureMRE = string.Empty;
                        if (objPureMRE != null)
                            strPureMRE = objPureMRE.ToString();

                        //Extract MRE detail for given sectionID
                        object objMREPresent = htMREDetails[strTempSectionID];
                        string strMREPresent = string.Empty;
                        if (objMREPresent != null)
                            strMREPresent = objMREPresent.ToString();

                        //Extract MR fieldname detail for given sectionID
                        object objMRFieldName = htFldDetails[strTempSectionID];
                        string strMRFieldName = string.Empty;
                        if (objMRFieldName != null)
                            strMRFieldName = objMRFieldName.ToString();


                        strSQL = string.Empty;
                        strColNames = string.Empty;
                        if (!blnSplitSreMre) // MRE and SRE in same file
                        {
                            if (blnPaperSitePresent)
                            {
                                string strTempSQL = string.Empty;
                                FormExportQuery(objDBHelper, strLoginID, strTempSectionID, strTempSectionName,
                                                    blnSiteIDsPresent, blnSubjectIDsPresent, strTempSubjectIDs, strPAPAERSiteIDs, blnSplitSreMre, strMRFieldName,
                                                    true, strFormatType, strHeaderColumnsAlias, strPrefferedTermAlias,
                                                    strHeaderTableName, strHeaderColumns, strMREPresent, strCodelistType, ref strSQL, strVisitIDs, strVisitNames);

                                if (strEDCSiteIDs != "" || !blnSubjectIDsPresent)
                                {
                                    if (strEDCSiteIDs != "" && strTempSubjectIDs.Trim('\'') != "")
                                    {
                                        strTempSQL = strSQL + " UNION ";

                                        FormExportQuery(objDBHelper, strLoginID, strTempSectionID, strTempSectionName,
                                            blnSiteIDsPresent, blnSubjectIDsPresent, strTempSubjectIDs, strEDCSiteIDs, blnSplitSreMre, strMRFieldName,
                                            true, strFormatType, "", strPrefferedTermAlias,
                                            "", strHeaderColumns, strMREPresent, strCodelistType, ref strSQL, strVisitIDs, strVisitNames);
                                    }  
                                }
                                strSQL = strTempSQL + strSQL;

                            }
                            else
                            {
                                FormExportQuery(objDBHelper, strLoginID, strTempSectionID, strTempSectionName,
                                    blnSiteIDsPresent, blnSubjectIDsPresent, strTempSubjectIDs, strTempSiteIDs, blnSplitSreMre, strMRFieldName,
                                    true, strFormatType, strHeaderColumnsAlias, strPrefferedTermAlias,
                                    strHeaderTableName, strHeaderColumns, strMREPresent, strCodelistType, ref strSQL, strVisitIDs, strVisitNames);
                            }

                        }
                        else // MRE and SRE in different file
                        {
                            strSQL1 = string.Empty;
                            strSQL2 = string.Empty;
                            strColNames1 = string.Empty;
                            strColNames2 = string.Empty;

                            if (blnPaperSitePresent)
                            {
                                string strTempSQL1 = string.Empty;
                                string strTempSQL2 = string.Empty;
                                FormSplitedExportQuery(objDBHelper, strLoginID, strTempSectionID, strTempSectionName,
                                                        blnSiteIDsPresent, blnSubjectIDsPresent, strTempSubjectIDs, strPAPAERSiteIDs, blnSplitSreMre, strMRFieldName,
                                                        true, strFormatType, strHeaderColumnsAlias, strPrefferedTermAlias,
                                                        strHeaderTableName, strHeaderColumns, strMREPresent, strPureMRE, strCodelistType, ref strSQL1, ref strSQL2, strVisitIDs, strVisitNames);

                                if (strEDCSiteIDs != "" || !blnSubjectIDsPresent)
                                {

                                    if (strEDCSiteIDs != "" && strTempSubjectIDs.Trim('\'') != "")
                                    {
                                        if (strSQL1.Length > 0)
                                            strTempSQL1 = strSQL1 + " UNION ";
                                        if (strSQL2.Length > 0)
                                            strTempSQL2 = strSQL2 + " UNION ";

                                        FormSplitedExportQuery(objDBHelper, strLoginID, strTempSectionID, strTempSectionName,
                                                                blnSiteIDsPresent, blnSubjectIDsPresent, strTempSubjectIDs, strEDCSiteIDs, blnSplitSreMre, strMRFieldName,
                                                                true, strFormatType, "", strPrefferedTermAlias,
                                                                "", strHeaderColumns, strMREPresent, strPureMRE, strCodelistType, ref strSQL1, ref strSQL2, strVisitIDs, strVisitNames);
                                    }
                                }
                                strSQL1 = strTempSQL1 + strSQL1;
                                strSQL2 = strTempSQL2 + strSQL2;
                            }
                            else
                                FormSplitedExportQuery(objDBHelper, strLoginID, strTempSectionID, strTempSectionName,
                                                        blnSiteIDsPresent, blnSubjectIDsPresent, strTempSubjectIDs, strTempSiteIDs, blnSplitSreMre, strMRFieldName,
                                                        true, strFormatType, strHeaderColumnsAlias, strPrefferedTermAlias,
                                                        strHeaderTableName, strHeaderColumns, strMREPresent, strPureMRE, strCodelistType,ref strSQL1, ref strSQL2,strVisitIDs ,strVisitNames);

                        }

                        strCreatedFileNames = string.Empty;
                        //Write Content to File
                        if (secIter == 0)
                            strWriteFlag = "START";
                        else if (secIter == arrSectionIDs.Length - 1)
                            strWriteFlag = "END";
                        else
                            strWriteFlag = "";
                       
                        if(arrSectionIDs.Length == 1)
                            strWriteFlag = "SINGLE";
                        if (bSdtmExport)
                        {
                            
                            strProcessingSec = strTempSectionName;
                            if("DSRA"==strProcessingSec)
                                strProcessingSec = strProcessingSec;
                            objSdtmSAS.ExportData(strTrialName, objDBHelper, strSQL, lstrSdtmFileNm, strTempSectionName, ref strCreatedFileNames);
                            
                            //if (!blnCompressFlag)
                            //    SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName,
                            //        Path.GetFileName(strDataFilePath), "SAS", strTempSectionName, strCodelistType);

                            //if (strCreatedFileNames.Equals(""))
                            //{
                            //    string strTmp = strFileName + ",";
                            //    if (strFileNamesToZip.IndexOf(strTmp) < 0)
                            //        strFileNamesToZip += strFileName + ",";
                            //}
                            //else

                            if (lstrSdtmFileType != "XLS")
                            {
                                strDataFilePath = lstrSdtmFileNm;
                                strFileNamesToZip += strCreatedFileNames;
                            }
                        }
                        else
                        {
                            WriteToFile(strTrialName, strLoginID, objDBHelper, strSiteIDs, strSubjectIDs, strTempFormatType, strFileType,
                                    blnSplitSreMre, strSQL, strSQL1, strSQL2, strPosition, strTempSectionName, strPureMRE, strDataFilePath,
                                    blnCodelistSelected, blnCompressFlag, strTempSectionID, ref strCreatedFileNames, strWriteFlag, htVisitDetails, strCodelistType);

                            if (strCreatedFileNames.Equals(""))
                                strFileNamesToZip += strFileName + ",";
                            else
                                strFileNamesToZip += strCreatedFileNames;
                        }
                    }
                } // end of if condition - strSectionIDs

                if (bSdtmExport)
                    objSdtmSAS.CloseBook();

                //Subjectlist selected - then generate Subjectlist
                if (blnSubjectlistSelected && strFileType != "XML")
                {
                    string strSubjectListFileID = string.Empty;
                    string strSubjectDataFilePath = string.Empty;
                    strSubjectListFileID = GetExportFileID(objDBHelper);
                    strSubjectDataFilePath = strDataFileNetworkPath + strTrialName + "\\DataManager\\Export" + strSubjectListFileID;
                    strSubjectDataFilePath += "." + strFileType;
                    string strSubjectFileName = Path.GetFileName(strSubjectDataFilePath);
                    string lstrSqlQuery = string.Empty;
                    string lstrSubjectList = "Subjectlists";
                    string strTempReceivedSitesIDs = string.Empty;
                    string strTempReceivedSubjectIDs = string.Empty;
                    int lintLoop = 0;
                    lstrSqlQuery = "SELECT SITEIDENTIFIER, SUBJINIT, SUBJECTID, ENROLLMENTDATE FROM (";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrSqlQuery = lstrSqlQuery + "SELECT SITE.SITEIDENTIFIER, SUBJECTINITIALS AS SUBJINIT, CASE NVL(SUBJECTID,' ') WHEN ' ' THEN SCREENINGID||'(s)' ELSE SUBJECTID END AS SUBJECTID, "; 
                        lstrSqlQuery = lstrSqlQuery + "TO_CHAR(ENROLLMENTDATE, 'dd-MON-yyyy') ENROLLMENTDATE FROM CRFDATA ";
                        lstrSqlQuery = lstrSqlQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrSqlQuery = lstrSqlQuery + "SELECT SITE.SITEIDENTIFIER, SUBJECTINITIALS AS SUBJINIT, CASE ISNULL(SUBJECTID,' ') WHEN ' ' THEN SCREENINGID+'(s)' ELSE SUBJECTID END AS SUBJECTID, ";
                        lstrSqlQuery = lstrSqlQuery + "dbo.[fnFormatDate](enrollmentdate,'dd-MON-yyyy') ENROLLMENTDATE FROM CRFDATA ";
                        lstrSqlQuery = lstrSqlQuery + "INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID ";
                    }
                    lstrSqlQuery = lstrSqlQuery + ") A ";

                    if (strSiteIDs != "ALL" && strSiteIDs != "N/A")
                    {
                        lstrSqlQuery = lstrSqlQuery + "WHERE SITEIDENTIFIER IN (" + strSiteIDs + ")";
                    }
                    if (strSubjectIDs != "ALL" && strSubjectIDs != "N/A")
                    {
                        string[] strTempSubjects = strSubjectIDs.Split(',');
                        if (strTempSubjects.Length > 0)
                        {
                            for (lintLoop = 0; lintLoop < strTempSubjects.Length; lintLoop++)
                            {
                                strTempReceivedSubjectIDs = strTempReceivedSubjectIDs + "'" + strTempSubjects[lintLoop].ToString().Trim() + "'" + ",";
                            }
                        }
                        strTempReceivedSubjectIDs = strTempReceivedSubjectIDs.TrimEnd(',');
                        lstrSqlQuery = lstrSqlQuery + "WHERE SUBJECTID IN (" + strTempReceivedSubjectIDs + ")";
                    }

                    if (strSelectedSectionIDs == string.Empty)
                        strPosition = "O";
                    switch (strFileType.ToUpper())
                    {
                        case "XLS":
                            {
                                DatabaseExportXLS objXLS = new DatabaseExportXLS();
                                objXLS.ExportDataToXLS(objDBHelper, strPosition, lstrSqlQuery, lstrSubjectList, "", strSubjectDataFilePath, "", strXMLReadOnly);
                                break;
                            }
                        case "CSV":
                            {
                                DatabaseExportCSV objCSV = new DatabaseExportCSV();
                                objCSV.ExportDataToCSV(objDBHelper, lstrSqlQuery, strSubjectDataFilePath, lstrSubjectList);
                                break;
                            }

                        case "TXT":
                            {
                                DatabaseExportTXT objTXT = new DatabaseExportTXT();
                                objTXT.ExportDataToTXT(objDBHelper, lstrSqlQuery, strSubjectDataFilePath, lstrSubjectList);
                                break;
                            }

                        case "XPT":
                            {
                                DatabaseExportSAS objSAS = new DatabaseExportSAS();
                                objSAS.ExportDataToSAS(strTrialName, objDBHelper, lstrSqlQuery, strSubjectDataFilePath, lstrSubjectList);
                                break;
                            }
                        case "XML":
                            {
                                DatabaseExportCDISC objCDisc = new DatabaseExportCDISC();
                                objCDisc.ExportDataToCDISC(objDBHelper, strTrialName, strSubjectDataFilePath, lstrSubjectList, strSQL, "", strWriteFlag, null, strCodelistType);
                                break;
                            }
                    }
                    strFileNamesToZip += strSubjectFileName;
                    if (!blnCompressFlag)
                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strTempFormatType, lstrSubjectList, strSubjectFileName, strFileType.ToUpper(), lstrSubjectList, strCodelistType);
                }

                //Codelist selected - then generate codelist
                if (strFileType == "XPT" && blnCodelistSelected)
                {
                    strFileID = GetExportFileID(objDBHelper);
                    strDataFilePath = strDataFileNetworkPath + strTrialName + "\\DataManager\\Export" + strFileID;

                    strDataFilePath += "." + strFileType;
                    strFileName = Path.GetFileName(strDataFilePath);

                    DatabaseExportSAS objSAS = new DatabaseExportSAS();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        objSAS.ExportDataToSAS(strTrialName, objDBHelper, "SELECT CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,LIBRARYID,TO_CHAR(DEPLOYMENTDATE, 'mm/dd/yyyy') DEPLOYMENTDATE,TIMESTAMP FROM CODELISTS", strDataFilePath, "Codelists");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        objSAS.ExportDataToSAS(strTrialName, objDBHelper, "SELECT CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,LIBRARYID,Convert(Varchar,DEPLOYMENTDATE, 101) DEPLOYMENTDATE,TIMESTAMP FROM CODELISTS", strDataFilePath, "Codelists");

                    if (blnSubjectlistSelected)
                        strFileNamesToZip += "," + strFileName;
                    else
                    strFileNamesToZip += strFileName;
                    if (!blnCompressFlag)
                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strTempFormatType, "Codelists", strFileName, "SAS", "Codelists",strCodelistType);
                }

                strFileNamesToZip = strFileNamesToZip.TrimEnd(',');
                strSectionLabels = strSectionLabels.TrimEnd(',');
                if (bSdtmExport)
                {
                    string strZipFileName = CompressFilesForSdtm(lstrSdtmZipFldrPath, strFolder, strFileNamesToZip, true);
                    SendSdtmMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, lstrSdtmFileType.Trim().ToUpper(), strZipFileName);
                }
                else
                {
                    if (!blnCompressFlag)
                    {
                        if (strFileType == "XLS" || strFileType == "XML")
                        {
                            if (strFileType == "XML")
                                strFileType = "CDISC";
                            if (strSectionLabels.Length > 0)
                                SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strSectionLabels, strFileName, strFileType, strHeader, strCodelistType);
                        }
                    }
                    else
                    {
                        if (strFileType == "XLS" || strFileType == "XML")
                            strFileNamesToZip = strFileName;
                        if (strFileType == "XML")
                            strFileType = "CDISC";
                        if (strFileNamesToZip.Length > 0)
                        {
                            string strDirNm = Path.GetDirectoryName(strDataFilePath);
                            string strZipFileName = CompressFiles(strDirNm, strFileNamesToZip);
                            SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strTempFormatType, strSectionLabels, strZipFileName, strFileType, "ZIP", strCodelistType);
                        }
                    }
                }
                return true;
            }
            catch (Exception objEx)
            {
                //File.Delete(
                Directory.Delete(strFolder,true);
                DatabaseExportCommon.WriteExportLog(objEx.ToString());
                return false;
            }
        }


        /// <summary>
        /// Write content to appropriate file format
        /// </summary>
        /// <param name="strConnectionString"></param>
        /// <param name="strFileType"></param>
        /// <param name="blnSplitSreMre"></param>
        /// <param name="strSQL"></param>
        /// <param name="strSQL1"></param>
        /// <param name="strSQL2"></param>
        /// <param name="strPosition"></param>
        /// <param name="strTempSectionName"></param>
        /// <param name="strPureMRE"></param>
        /// <param name="strDataFilePath"></param>
        /// <param name="strCreatedFileNames"></param>
        private void WriteToFile(string strTrialName, string strLoginID, DBHelper pobjDBHelper, string strSiteIDs, string strSubjectIDs, string strFormatType, string strFileType, bool blnSplitSreMre, string strSQL, string strSQL1, string strSQL2, 
                                string strPosition, string strTempSectionName, string strPureMRE, string strDataFilePath, bool blnCodelistSelected, bool blnCompressFlag,
                                string strSectionID, ref string strCreatedFileNames, string strWriteFlag, Hashtable htVisitDetails, string strCodelistType)
        {
            try
            {
                bool blnQueryChk = false;
                if (blnSplitSreMre && (strSQL1.Equals("") || strSQL2.Equals("")))
                {
                    if (strSQL1 != "")
                        strSQL = strSQL1;

                    if (strSQL2 != "")
                        strSQL = strSQL2;
                    blnQueryChk = true;
                }

                switch (strFileType)
                {
                    case "XLS":
                        {
                            DatabaseExportXLS objXLS = new DatabaseExportXLS();
                            if (blnSplitSreMre)
                            {
                                if (blnQueryChk)
                                {
                                    objXLS.ExportDataToXLS(pobjDBHelper, strPosition, strSQL, strTempSectionName, strPureMRE, strDataFilePath, "", strXMLReadOnly);
                                }
                                else
                                {
                                    string strTempPosition = string.Empty;
                                    if (strPosition == "L")
                                        strTempPosition = "M";
                                    else if (strPosition == "O")
                                        strTempPosition = "F";
                                    else
                                        strTempPosition = strPosition;

                                    objXLS.ExportDataToXLS(pobjDBHelper, strTempPosition, strSQL1, strTempSectionName, strPureMRE, strDataFilePath, "~SRE", strXMLReadOnly);

                                    if (strPosition == "F")
                                        strPosition = "M";
                                    else if (strPosition == "O")
                                        strPosition = "L";
                                    objXLS.ExportDataToXLS(pobjDBHelper, strPosition, strSQL2, strTempSectionName, strPureMRE, strDataFilePath, "~MRE", strXMLReadOnly);
                                }
                            }
                            else
                                objXLS.ExportDataToXLS(pobjDBHelper, strPosition, strSQL, strTempSectionName, strPureMRE, strDataFilePath, "", strXMLReadOnly);

                            break;
                        }
                    case "CSV":
                        {
                            DatabaseExportCSV objCSV = new DatabaseExportCSV();
                            if (blnSplitSreMre)
                            {
                                if (blnQueryChk)
                                {
                                    objCSV.ExportDataToCSV(pobjDBHelper, strSQL, strDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "CSV", strTempSectionName,strCodelistType);
                                }
                                else
                                {
                                    string strTempFileName = Path.GetFileNameWithoutExtension(strDataFilePath);
                                    string strTempDataFilePath = Path.GetDirectoryName(strDataFilePath) + "\\" + strTempFileName + "~SRE" + ".csv";
                                    objCSV.ExportDataToCSV(pobjDBHelper, strSQL1, strTempDataFilePath, strTempSectionName);
                                    //Send mail
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strTempDataFilePath), "CSV", strTempSectionName + "~SRE",strCodelistType);

                                    strCreatedFileNames += Path.GetFileName(strTempDataFilePath) + ",";

                                    strDataFilePath = Path.GetDirectoryName(strDataFilePath) + "\\" + strTempFileName + "~MRE" + ".csv";
                                    objCSV.ExportDataToCSV(pobjDBHelper, strSQL2, strDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "CSV", strTempSectionName + "~MRE",strCodelistType);

                                    strCreatedFileNames += Path.GetFileName(strDataFilePath) + ",";
                                }
                            }
                            else
                            {
                                objCSV.ExportDataToCSV(pobjDBHelper, strSQL, strDataFilePath, strTempSectionName);
                                if (!blnCompressFlag)
                                    SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "CSV", strTempSectionName, strCodelistType);
                            }
                            break;
                        }
                    case "TXT":
                        {
                            DatabaseExportTXT objTXT = new DatabaseExportTXT();
                            if (blnSplitSreMre)
                            {
                                if (blnQueryChk)
                                {
                                    objTXT.ExportDataToTXT(pobjDBHelper, strSQL, strDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "TXT", strTempSectionName,strCodelistType);
                                }
                                else
                                {
                                    string strTempFileName = Path.GetFileNameWithoutExtension(strDataFilePath);
                                    string strTempDataFilePath = Path.GetDirectoryName(strDataFilePath) + "\\" + strTempFileName + "~SRE" + ".txt";
                                    objTXT.ExportDataToTXT(pobjDBHelper, strSQL1, strTempDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strTempDataFilePath), "TXT", strTempSectionName + "~SRE", strCodelistType);

                                    strCreatedFileNames += Path.GetFileName(strTempDataFilePath) + ",";

                                    strDataFilePath = Path.GetDirectoryName(strDataFilePath) + "\\" + strTempFileName + "~MRE" + ".txt";
                                    objTXT.ExportDataToTXT(pobjDBHelper, strSQL2, strDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "TXT", strTempSectionName + "~MRE", strCodelistType);

                                    strCreatedFileNames += Path.GetFileName(strDataFilePath) + ",";
                                }
                            }
                            else
                            {
                                objTXT.ExportDataToTXT(pobjDBHelper, strSQL, strDataFilePath, strTempSectionName);
                                if (!blnCompressFlag)
                                    SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "TXT", strTempSectionName, strCodelistType);
                            }
                            break;
                        }
                    case "XPT":    // Section field Data Export to file
                        {
                            DatabaseExportSAS objSAS = new DatabaseExportSAS();
                            if (blnSplitSreMre)
                            {
                                if (blnQueryChk)
                                {
                                    objSAS.ExportDataToSAS(strTrialName, pobjDBHelper, strSQL, strDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "SAS", strTempSectionName, strCodelistType);
                                }
                                else
                                {
                                    string strTempFileName = Path.GetFileNameWithoutExtension(strDataFilePath);
                                    string strTempDataFilePath = Path.GetDirectoryName(strDataFilePath) + "\\" + strTempFileName + "~SRE" + ".xpt";
                                    objSAS.ExportDataToSAS(strTrialName, pobjDBHelper, strSQL1, strTempDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strTempDataFilePath), "SAS", strTempSectionName + "~SRE", strCodelistType);

                                    strCreatedFileNames += Path.GetFileName(strTempDataFilePath) + ",";

                                    strDataFilePath = Path.GetDirectoryName(strDataFilePath) + "\\" + strTempFileName + "~MRE" + ".xpt";
                                    objSAS.ExportDataToSAS(strTrialName, pobjDBHelper, strSQL2, strDataFilePath, strTempSectionName);
                                    if (!blnCompressFlag)
                                        SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "SAS", strTempSectionName + "~MRE", strCodelistType);

                                    strCreatedFileNames += Path.GetFileName(strDataFilePath) + ",";
                                }
                            }
                            else
                            {
                                objSAS.ExportDataToSAS(strTrialName, pobjDBHelper, strSQL, strDataFilePath, strTempSectionName);
                                if (!blnCompressFlag)
                                    SendMail(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strTempSectionName, Path.GetFileName(strDataFilePath), "SAS", strTempSectionName, strCodelistType);
                            }
                            break;
                        }
                    case "XML":
                        {
                            DatabaseExportCDISC objCDisc = new DatabaseExportCDISC();
                            objCDisc.ExportDataToCDISC(pobjDBHelper, strTrialName, strDataFilePath, strTempSectionName, strSQL, strSectionID, strWriteFlag, htVisitDetails, strCodelistType);
                            break;
                        }
                    default: return;
                }
            }
            catch (Exception objEx)
            {
                WriteExportLog("Query : " + strSQL);
                WriteExportLog("Query1 : " + strSQL1);
                WriteExportLog("Query2 : " + strSQL2);
                throw objEx;
            }
        }

        /// <summary>
        /// Get visit information
        /// </summary>
        /// <param name="strConnection"></param>
        /// <returns></returns>
        public Hashtable GetVisitInfo(DBHelper pobjDBHelper)
        {
            DataTable dtVisitDet = null;
            try
            {
                dtVisitDet = new DataTable();
                dtVisitDet = pobjDBHelper.FillDataTable("SELECT DISTINCT UPPER(VISITNAME),VISITID FROM ALLVISITLIST WHERE VERSIONID = " + strVersionID);
                return FormHashTable(dtVisitDet, 0);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private string GetDataFilesPath(string strTrialName)
        {
            string strCTAdminDSNName = string.Empty;
            string strCTAdminUID = string.Empty;
            string strCTAdminPWD = string.Empty;
            string strDataFilePath = string.Empty;
            string strCTAdminConnectionString = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper();
                string strSQL = "SELECT KEYVALUE FROM CTDOCMGMTSYSTEM WHERE TRIALID IN (SELECT TRIALID FROM CTTRIALS WHERE TRIALNAME ='" + strTrialName + "')";
                strDataFilePath = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                return strDataFilePath;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        private Hashtable GetSectionNamesForSectionIDs(string pstrTrialName, string strSectionIDs, ref Hashtable htSectionLables)
        {
            DataTable dtSecDet = new DataTable();
            CoreLibrary.Export objExport = null;
            try
            {
                objExport = new CoreLibrary.Export();
                dtSecDet = objExport.GetAllSections(pstrTrialName, true);
                htSectionLables = FormHashTable(dtSecDet, 1);
                return FormHashTable(dtSecDet, 0);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        private Hashtable GetPureMRESectionIDs(DBHelper pobjDBHelper, string strSectionIDs)
        {
            DataTable dtMREDet = null;

            try
            {
                dtMREDet = new DataTable();
                dtMREDet = pobjDBHelper.FillDataTable("SELECT SECTIONID, COUNT(FIELDNAME) FROM ALLFIELDLIST WHERE SECTIONID IN (" + strSectionIDs + ") AND VERSIONID = "+ strVersionID +" GROUP BY SECTIONID");
                return FormHashTable(dtMREDet, 0);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        private Hashtable GetMRESectionIDs(DBHelper pobjDBHelper, ref string strSectionIDs, ref Hashtable htFldDetails)
        {
            DataTable dtMREDet = null;

            try
            {
                dtMREDet = new DataTable();
                dtMREDet = pobjDBHelper.FillDataTable(" SELECT S.SECTIONID,S.SECTIONNAME, F.FIELDNAME FROM ALLFIELDLIST F, ALLSECTIONLIST S WHERE S.SECTIONID = F.SECTIONID AND F.DATATYPE = 'M' AND S.VERSIONID = " + strVersionID);
                htFldDetails = FormHashTable(dtMREDet, 1);
                foreach (DataRow drow in dtMREDet.Rows)
                {
                    strSectionIDs += drow["SECTIONID"].ToString() + ",";
                }
                strSectionIDs = strSectionIDs.TrimEnd(',');
                return FormHashTable(dtMREDet, 0);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        private bool IsPaperSitePresent(DBHelper pobjDBHelper, string strSiteIDs, string strSubjectIDs, ref string strEDCSiteIDs, ref string strPAPERSiteIDs)
        {
            DataTable dtSites = new DataTable();
            string strSQL = string.Empty;
            try
            {
            
                if (strSubjectIDs != "")
                    strSQL = "SELECT S.SITEIDENTIFIER, S.SITETYPE FROM SITE S, CRFDATA C WHERE SITEIDENTIFIER IN (" + strSiteIDs + ")  AND C.siteid = s.siteid and c.subjectid in (" + strSubjectIDs + ") ";
                else
                    strSQL = "SELECT SITEIDENTIFIER, SITETYPE FROM SITE WHERE SITEIDENTIFIER IN (" + strSiteIDs + ") ";
                dtSites = pobjDBHelper.FillDataTable(strSQL);
                foreach (DataRow drow in dtSites.Rows)
                {
                    if (drow["SITETYPE"].ToString().Equals("E"))
                        strEDCSiteIDs += "'" + drow["SITEIDENTIFIER"].ToString() + "',";
                    else
                        strPAPERSiteIDs += "'" + drow["SITEIDENTIFIER"].ToString() + "',";
                }
                strEDCSiteIDs = strEDCSiteIDs.TrimEnd(',');
                strPAPERSiteIDs = strPAPERSiteIDs.TrimEnd(',');
                return strPAPERSiteIDs.Length > 0 ? true : false;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private string GetExportFileID(DBHelper pobjDBHelper)
        {
            string strFileID = string.Empty;
            string lstrSelectQuery = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT EXPORTFILEID_SEQ.NEXTVAL FILEID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT NEXT VALUE FOR EXPORTFILEID_SEQ";
                strFileID = Convert.ToString(pobjDBHelper.ExecuteScalar(lstrSelectQuery));
                return strFileID;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private string GetAccessibleSiteIDs(string pstrTrialName, string pstrLoginID)
        {
            string strSiteIdentifiers = string.Empty;
            DataTable dtSites = null;
            string lstrSelectQuery = string.Empty;
            CoreLibrary.User objUser = null;
            CoreLibrary.Site objSite = null;
            string lstrSiteIds = string.Empty;
            try
            {
                objUser = new CoreLibrary.User();
                lstrSiteIds = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                objSite = new CoreLibrary.Site();
                dtSites = objSite.GetAllSites(pstrTrialName, pstrLoginID);
                               
                    foreach (DataRow drow in dtSites.Rows)
                    {
                        strSiteIdentifiers += "'" + drow["SITEIDENTIFIER"].ToString() + "',";
                    }
                    strSiteIdentifiers = strSiteIdentifiers.TrimEnd(',');               
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
            return strSiteIdentifiers;
        }

        private string GetAccessibleSubjectIDs(DBHelper pobjDBHelper, string strSiteIDs)
        {
            string strSubjectIDs = string.Empty;
            try
            {
                strSubjectIDs = Convert.ToString(pobjDBHelper.ExecuteScalar("SELECT DISTINCT CRFOBJECTID FROM CRFDATA WHERE  SITEID IN (SELECT SITEID FROM SITE WHERE SITEIDENTIFIER IN (" + strSiteIDs + "))"));
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
            return strSubjectIDs;
        }

        private string GetHeaderColumnNames(DBHelper pobjDBHelper, string strCodelistType, ref string strFieldNamesAlias)
        {
            try
            {
                DataTable dt = new DataTable();
                return GetSectionFieldInfo(pobjDBHelper, "0", strCodelistType, ref strFieldNamesAlias, ref dt);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        public string GetSectionFieldInfo(DBHelper pobjDBHelper, string strSectionID, string strCodelistType, ref string strFieldNamesAlias, ref DataTable dtSecInfo)
        {
            string strSQL = string.Empty;
            string strFieldNamesString = string.Empty;
            try
            {
                if (strVersionID.Trim() ==string.Empty)
                    strVersionID = Convert.ToString(pobjDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                //strSQL = "SELECT FIELDID, FIELDNAME , DATATYPE, CODELIST, FIELDLABEL FROM ALLFIELDLIST WHERE SECTIONID = " + strSectionID + " AND VERSIONID = " + strVersionID;
                //Including TAB ORDER AS PART OF Export to keep up the CRF Fields Order
                strSQL = "SELECT FIELDID, FIELDNAME , DATATYPE, CODELIST, FIELDLABEL FROM ALLFIELDLIST WHERE SECTIONID = " + strSectionID + " AND VERSIONID = " + strVersionID + " ORDER BY TABORDER ASC";
                dtSecInfo = pobjDBHelper.FillDataTable(strSQL);
                foreach (DataRow drow in dtSecInfo.Rows)
                {
                    string strFieldID = drow["FIELDID"].ToString();
                    string strFieldName = drow["FIELDNAME"].ToString();
                    string strFieldLabel = drow["FIELDLABEL"].ToString();
                    if (strFieldLabel.Length > 30)
                    {
                        if (strGlobalFileType == "XPT" || strGlobalFileType == "TXT" || strGlobalFileType == "XML")
                            strFieldLabel = strFieldLabel.Substring(0, 30);
                        else if (strFieldLabel.Length > 125)
                            strFieldLabel = strFieldLabel.Substring(0, 125);
                    }
                    string strDataType = drow["DATATYPE"].ToString();
                    string strCodelistName = drow["CODELIST"].ToString();

                    //if(strSectionID != "0")
                    //{
                    //    strFieldID = strFieldID.Remove(0, strSectionID.Length);
                    //}
                    strFieldNamesString += strFieldName + ",";
                    if ((strDataType == "K" || strDataType == "R" || strDataType == "L" || strDataType == "I") && (strCodelistName != string.Empty && strCodelistName.ToUpper() != "NONE"))
                    {
                        if(strCodelistType == "0")
                            strFieldNamesAlias += "(select codename from CODELISTS a, allfieldlist b where codevalue = CRFH." + strFieldName + " and fieldid = " + strFieldID + " and A.CODELISTNAME = b.codelist and b.versionid = " + strVersionID + ")" + " AS \"" + strFieldLabel + "\",";
                        else
                            strFieldNamesAlias += "(select codevalue from CODELISTS a, allfieldlist b where codevalue = CRFH." + strFieldName + " and fieldid = " + strFieldID + " and A.CODELISTNAME = b.codelist and b.versionid = "+ strVersionID +")" + " AS \"" + strFieldLabel + "\",";
                    }
                    else
                    {
                        strFieldNamesAlias += " CRFH." + strFieldName + " AS \"" + strFieldLabel + "\",";                        
                    }
                }

                return strFieldNamesString;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private string GetExportPreferredTerms(DBHelper pobjDBHelper, string strSectionID, string strSectionName, ref string strPrefferedTermAlias)
        {
            string strSQL = string.Empty;
            string strPrefferedTermString = string.Empty;
            string strCount = string.Empty;
            string strValue = string.Empty;
            string strCreateTableScript = string.Empty;
            DataTable dtCodedTerms = new DataTable();
            DataTable dtTermText = new DataTable();
            string strInsertQry = string.Empty;
            string[] strSpltOpr = { "||" }; 

            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT COUNT(*) VALUE FROM USER_TABLES WHERE TABLE_NAME = 'EXPORT_PREFERREDTERM_TEMP'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT COUNT(*) VALUE FROM sysobjects WHERE name = 'EXPORT_PREFERREDTERM_TEMP' AND type = 'U'";
                strCount = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));
                if (Convert.ToInt32(strCount) > 0)
                {
                    strSQL = "DROP TABLE EXPORT_PREFERREDTERM_TEMP";
                    pobjDBHelper.ExecuteNonQuery(strSQL);
                }

                strCount = string.Empty;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strCreateTableScript = "CREATE TABLE EXPORT_PREFERREDTERM_TEMP " +
                                   "(CRFOBJECTID NUMBER, VISITID VARCHAR2(10), SECTIONNAME VARCHAR2(25), MRROWID NUMBER(3),";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strCreateTableScript = "CREATE TABLE EXPORT_PREFERREDTERM_TEMP (CRFOBJECTID NUMERIC, VISITID VARCHAR(10), SECTIONNAME VARCHAR(25), MRROWID NUMERIC(3),";
                
                strSQL = "SELECT DISTINCT FLDID, FLDNAME FROM CODEDTERMS WHERE SECTIONNAME = '" + strSectionName + "'";

                dtCodedTerms = pobjDBHelper.FillDataTable(strSQL); 
                if (dtCodedTerms.Rows.Count == 0)
                {
                    strPrefferedTermAlias = "";
                    return "";
                }

                for (int fldCnt = 0; fldCnt < dtCodedTerms.Rows.Count; fldCnt++)
                {
                    string strTempFieldName = dtCodedTerms.Rows[fldCnt]["FLDNAME"].ToString();
                    string strTempFieldID = dtCodedTerms.Rows[fldCnt]["FLDID"].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL = "SELECT DISTINCT AUTOTERMTEXT FROM TERMVALUE WHERE SECTIONNAME = '" + strSectionName + "' AND FIELDID = '" + strTempFieldID + "'" +
                              " AND TERMSTATUS IS NULL " +
                              " AND UPPER(NVL(AUTOTERMTEXT,' ')) <> ' ' AND UPPER(NVL(AUTOTERMTEXT,' ')) != 'QUERY' AND UPPER(NVL(AUTOTERMTEXT,' ')) != 'DO NOT CODE' AND RTRIM(LTRIM(AUTOTERMTEXT)) <> ' ' AND CHANGESTATUS IS NULL";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL = "SELECT DISTINCT AUTOTERMTEXT FROM TERMVALUE WHERE SECTIONNAME = '" + strSectionName + "' AND FIELDID = '" + strTempFieldID + "'" +
                              " AND TERMSTATUS IS NULL " +
                              " AND UPPER(ISNULL(AUTOTERMTEXT,' ')) <> ' ' AND UPPER(ISNULL(AUTOTERMTEXT,' ')) != 'QUERY' AND UPPER(ISNULL(AUTOTERMTEXT,' ')) != 'DO NOT CODE' AND RTRIM(LTRIM(AUTOTERMTEXT)) <> ' ' AND CHANGESTATUS IS NULL";
                    dtTermText.Rows.Clear();
                    dtTermText = pobjDBHelper.FillDataTable(strSQL);

                    if (dtTermText.Rows.Count == 0)
                    {
                        strPrefferedTermAlias = "";
                        return "";
                    }

                    //for (int termCnt = 0; termCnt < dtTermText.Rows.Count; termCnt++)
                    for (int termCnt = 0; termCnt < 1; termCnt++)
                    {
                        string strTempAutoTermText = dtTermText.Rows[termCnt]["AUTOTERMTEXT"].ToString();
                        if (strTempAutoTermText.Length == 0)
                            continue;

                        string[] arrTempAutoTermText = strTempAutoTermText.Split(strSpltOpr, StringSplitOptions.None);

                        int count = 0;
                        for (int tempTermCnt = 0; tempTermCnt < arrTempAutoTermText.Length; tempTermCnt++)
                        {
                            strTempAutoTermText = arrTempAutoTermText[tempTermCnt].TrimEnd(')');
                            strTempAutoTermText = strTempAutoTermText.Remove(0, strTempAutoTermText.LastIndexOf('(') + 1);
                            strTempAutoTermText = strTempAutoTermText.Replace(" ","");
                            string lstrDBColumnName = strTempFieldName + "_" + strTempAutoTermText;
                            if (!strCreateTableScript.Contains(lstrDBColumnName))
                            {
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strCreateTableScript += strTempFieldName + "_" + strTempAutoTermText + " VARCHAR2(1500),";
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strCreateTableScript += strTempFieldName + "_" + strTempAutoTermText + " VARCHAR(1500),";

                                strPrefferedTermString += " CRFPTEXP." + strTempFieldName + "_" + strTempAutoTermText + ",";
                                strPrefferedTermAlias += " CRFPTEXP." + strTempFieldName + "_" + strTempAutoTermText + " F" + count++ + "_" + strTempAutoTermText + ",";
                            }
                        }
                    }
                }

                strCreateTableScript = strCreateTableScript.TrimEnd(',') + ")";
                pobjDBHelper.ExecuteNonQuery(strCreateTableScript);

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strInsertQry = " INSERT INTO EXPORT_PREFERREDTERM_TEMP (CRFOBJECTID, VISITID, SECTIONNAME, MRROWID) " +
                               " SELECT DISTINCT CRFOBJECTID, VISITID, SECTIONNAME, MRROWID  FROM " +
                               " TERMVALUE WHERE SECTIONNAME = '" + strSectionName + "' AND" +
                               " UPPER(NVL(AUTOTERMTEXT,' ')) <> ' ' AND " +
                               " UPPER(NVL(AUTOTERMTEXT,' ')) != 'QUERY'" +
                               " AND UPPER(NVL(AUTOTERMTEXT,' ')) != 'DO NOT CODE'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                     strInsertQry = " INSERT INTO EXPORT_PREFERREDTERM_TEMP (CRFOBJECTID, VISITID, SECTIONNAME, MRROWID) " +
                                    " SELECT DISTINCT CRFOBJECTID, VISITID, SECTIONNAME, MRROWID  FROM " +
                                    " TERMVALUE WHERE SECTIONNAME = '" + strSectionName + "' AND" +
                                    " UPPER(ISNULL(AUTOTERMTEXT,' ')) <> ' ' AND " +
                                    " UPPER(ISNULL(AUTOTERMTEXT,' ')) != 'QUERY'" +
                                    " AND UPPER(ISNULL(AUTOTERMTEXT,' ')) != 'DO NOT CODE'";
                int rowsAffected = Convert.ToInt32(pobjDBHelper.ExecuteNonQuery(strInsertQry));
                 for (int fldCnt = 0; fldCnt < dtCodedTerms.Rows.Count; fldCnt++)
                 {
                     string strTempFieldName = dtCodedTerms.Rows[fldCnt]["FLDNAME"].ToString();
                
                     dtTermText.Rows.Clear();
                     string strTempSQL = string.Empty;
                     if (Configuration.DefaultConnection.ToUpper() == strOracle)
                         strTempSQL = "SELECT DISTINCT CRFOBJECTID, VISITID, AUTOTERMTEXT, AUTOTERMCODE, MRROWID  FROM TERMVALUE WHERE SECTIONNAME = '" + strSectionName + "' AND FIELDID = '" + dtCodedTerms.Rows[fldCnt]["FLDID"].ToString() + "'" +
                         " AND TERMSTATUS IS NULL " +
                         " AND UPPER(NVL(AUTOTERMTEXT,' ')) <> ' ' AND UPPER(NVL(AUTOTERMTEXT,' ')) != 'QUERY' AND UPPER(NVL(AUTOTERMTEXT,' ')) != 'DO NOT CODE' AND RTRIM(LTRIM(AUTOTERMTEXT)) <> ' ' AND CHANGESTATUS IS NULL";
                     else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                         strTempSQL = "SELECT DISTINCT CRFOBJECTID, VISITID, AUTOTERMTEXT, AUTOTERMCODE, MRROWID  FROM TERMVALUE WHERE SECTIONNAME = '" + strSectionName + "' AND FIELDID = '" + dtCodedTerms.Rows[fldCnt]["FLDID"].ToString() + "'" +
                         " AND TERMSTATUS IS NULL " +
                         " AND UPPER(ISNULL(AUTOTERMTEXT,' ')) <> ' ' AND UPPER(ISNULL(AUTOTERMTEXT,' ')) != 'QUERY' AND UPPER(ISNULL(AUTOTERMTEXT,' ')) != 'DO NOT CODE' AND RTRIM(LTRIM(AUTOTERMTEXT)) <> ' ' AND CHANGESTATUS IS NULL";
                     dtTermText = pobjDBHelper.FillDataTable(strTempSQL);

                     string strUpdateSQL = string.Empty;
                     string strInsertSQL = string.Empty;
                     string strInsertSQLVal = string.Empty;
                     string strExpCount = string.Empty;
                     for (int termCnt = 0; termCnt < dtTermText.Rows.Count; termCnt++)
                     {
                         strUpdateSQL = " UPDATE EXPORT_PREFERREDTERM_TEMP SET ";
                         strInsertSQL = " INSERT INTO EXPORT_PREFERREDTERM_TEMP ( CRFOBJECTID, VISITID, SECTIONNAME, MRROWID,   ";
                         strInsertSQLVal = "";
                         strExpCount = "";
                         strSQL = " SELECT count(*) value FROM EXPORT_PREFERREDTERM_TEMP WHERE SECTIONNAME = '" + strSectionName + "' AND CRFOBJECTID = " + dtTermText.Rows[termCnt]["CRFOBJECTID"].ToString() + "" +
                                  " AND VISITID = " + dtTermText.Rows[termCnt]["VISITID"].ToString() + " AND MRROWID = " + dtTermText.Rows[termCnt]["MRROWID"].ToString();
                         strExpCount = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));
                         string strTempAutoTermText = dtTermText.Rows[termCnt]["AUTOTERMTEXT"].ToString();

                         if (strTempAutoTermText.Length == 0)
                             continue;

                         string[] arrTempAutoTermText = strTempAutoTermText.Split(strSpltOpr, StringSplitOptions.None);

                         for (int tempTermCnt = 0; tempTermCnt < arrTempAutoTermText.Length; tempTermCnt++)
                         {
                             string strTempAutoTermValue = arrTempAutoTermText[tempTermCnt].Substring(0, arrTempAutoTermText[tempTermCnt].LastIndexOf("("));
                             strTempAutoTermValue = strTempAutoTermValue.Replace("'", "''");
                             //string strTempAutoTermValue = arrTempAutoTermText[tempTermCnt].Substring(0, arrTempAutoTermText[tempTermCnt].IndexOf("("));
                             strTempAutoTermText = arrTempAutoTermText[tempTermCnt].TrimEnd(')');
                             strTempAutoTermText = strTempAutoTermText.Remove(0, strTempAutoTermText.LastIndexOf('(') + 1);
                             //strTempAutoTermText = strTempAutoTermText.Remove(0, strTempAutoTermText.IndexOf('(') + 1);
                             strTempAutoTermText = strTempAutoTermText.Replace(" ", "");
                             if (rowsAffected > 0)
                             {
                                 string lstrDBColumnName = strTempFieldName + "_" + strTempAutoTermText + " = '" + strTempAutoTermValue;
                                 if (!strUpdateSQL.Contains(lstrDBColumnName))
                                     strUpdateSQL += strTempFieldName + "_" + strTempAutoTermText + " = '" + strTempAutoTermValue + "',";
                             }
                             else
                             {
                                 string lstrDBColumnName = strTempFieldName + "_" + strTempAutoTermText;
                                 if (!strInsertSQL.Contains(lstrDBColumnName))
                                 {
                                     strInsertSQL += strTempFieldName + "_" + strTempAutoTermText + ",";
                                     strInsertSQLVal += "'" + strTempAutoTermValue + "',";
                                 }
                             }
                         }
                         int retVal = 0;
                         if (Convert.ToInt32(strExpCount) > 0)
                         {
                             strUpdateSQL = strUpdateSQL.TrimEnd(',');
                             string lstrWhereCondition = "  WHERE UPPER(SECTIONNAME) = UPPER('" + strSectionName + "') AND CRFOBJECTID = '" + dtTermText.Rows[termCnt]["CRFOBJECTID"].ToString() + "' " +
                                         "  AND VISITID = '" + dtTermText.Rows[termCnt]["VISITID"].ToString() + "' AND MRROWID = '" + dtTermText.Rows[termCnt]["MRROWID"].ToString() + "'";

                             if (!strUpdateSQL.Contains(lstrWhereCondition))
                                 strUpdateSQL += lstrWhereCondition;
                             retVal = Convert.ToInt32(pobjDBHelper.ExecuteNonQuery(strUpdateSQL));
                         }
                         else
                         {
                             strInsertSQL = strInsertSQL.TrimEnd(',');
                             strInsertSQLVal = strInsertSQLVal.TrimEnd(',');
                             strInsertSQL += " ) VALUES ('" + dtTermText.Rows[termCnt]["CRFOBJECTID"].ToString() + "', '" + dtTermText.Rows[termCnt]["VISITID"].ToString() + "' " +
                                             " '" + strSectionName + "','" + dtTermText.Rows[termCnt]["MRROWID"].ToString() + "', " + strInsertSQLVal + " )";
                             retVal = Convert.ToInt32(pobjDBHelper.ExecuteNonQuery(strInsertSQL));
                         }
                     }
                 }

                return strPrefferedTermString;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private Hashtable FormHashTable(DataTable dt, int flag)
        {
            Hashtable ht = new Hashtable();
            foreach (DataRow drow in dt.Rows)
            {
                if (ht[drow[0].ToString()] == null)
                {
                    if (flag == 0)
                        ht.Add(drow[0].ToString(), drow[1].ToString());
                    else
                        ht.Add(drow[0].ToString(), drow[2].ToString());
                }
            }
            return ht;
        }

        private string GetFieldNames(DataTable dtSecInfo, string strMRFieldName, bool blnAppendAlias, string strFormatType, string strSectionID, string strCodelistType, ref string strFieldAliasNames)
        {
            string strFieldNames = string.Empty;
            for (int secCount = 0; secCount < dtSecInfo.Rows.Count; secCount++)
            {
                string strTempFieldName = dtSecInfo.Rows[secCount]["FIELDNAME"].ToString();

                string strTempFieldID = dtSecInfo.Rows[secCount]["FIELDID"].ToString();

                string strTempFieldLabel = dtSecInfo.Rows[secCount]["FIELDLABEL"].ToString();

                if (strTempFieldLabel.Length > 30)
                {
                    //strTempFieldLabel = strTempFieldLabel.Remove(30);
                    if (strGlobalFileType == "XPT" || strGlobalFileType == "TXT" || strGlobalFileType == "XML")
                        strTempFieldLabel = strTempFieldLabel.Remove(30);
                    else if (strTempFieldLabel.Length > 125)
                        strTempFieldLabel = strTempFieldLabel.Remove(125);
                }

                string strTempCodeListName = dtSecInfo.Rows[secCount]["CODELIST"].ToString().Trim();
                string strDataType = dtSecInfo.Rows[secCount]["DATATYPE"].ToString().Trim();

                //if (strSectionID != "0")
                //{
                //    strTempFieldID = strTempFieldID.Remove(0, strSectionID.Length);
                //}

                if (strTempFieldName == strMRFieldName)
                    continue;
                strFieldNames += "CRF." + strTempFieldName;

                if ((strDataType == "K" || strDataType == "R" || strDataType == "L" || strDataType == "I") && (strTempCodeListName != string.Empty && strTempCodeListName.ToUpper() != "NONE"))
                {
                    if (strCodelistType == "0")
                        strFieldAliasNames += "(select codename from CODELISTS a, allfieldlist b where codevalue = CRF." + strTempFieldName + " and fieldid = " + strTempFieldID + " and b.sectionid = " + strSectionID + " and A.CODELISTNAME = b.codelist AND b.VERSIONID = " + strVersionID + ")";
                    else
                        strFieldAliasNames += "(select codevalue from CODELISTS a, allfieldlist b where codevalue = CRF." + strTempFieldName + " and fieldid = " + strTempFieldID + " and b.sectionid = " + strSectionID + " and A.CODELISTNAME = b.codelist AND b.VERSIONID = " + strVersionID + ")";
                }
                else
                {
                    strFieldAliasNames += "CRF." + strTempFieldName;
                }
                if (blnAppendAlias)
                {
                    strFieldAliasNames += " AS \"";
                    if (strTempFieldLabel.Length>=30)
                    {
                        if (strGlobalFileType == "XPT" || strGlobalFileType == "TXT" || strGlobalFileType == "XML")
                            strTempFieldLabel = strTempFieldLabel.Substring(0, 30);
                        else if (strTempFieldLabel.Length > 125)
                            strTempFieldLabel = strTempFieldLabel.Substring(0, 125);
                    }
                    if (strFormatType == "0")
                        strFieldAliasNames += strTempFieldLabel;
                    else
                    {
                        strFieldAliasNames += strTempFieldName;
                    }
                    strFieldAliasNames += "\" ,";
                }
                strFieldNames += ",";
            }
            return strFieldNames;
        }

        private string GetMRFieldNames(string strMRFieldName, DBHelper pobjDBHelper, DataTable dtSecInfo, string strFormatType, bool blnAppendAlias, string strSectionID, string strCodelistType, ref string strMRColumnList)
        {
            string strMRFieldNames = string.Empty;
            DataTable dtMRFldInfo = GetMRFieldInfo(strMRFieldName, strSectionID, pobjDBHelper);

            for (int mrfldCnt = 0; mrfldCnt < dtMRFldInfo.Rows.Count; mrfldCnt++)
            {
                string strTempColumnName = dtMRFldInfo.Rows[mrfldCnt]["COLUMNNAME"].ToString();

                string strTempColumnLabel = dtMRFldInfo.Rows[mrfldCnt]["COLUMNLABEL"].ToString();

                string strColumnID = dtMRFldInfo.Rows[mrfldCnt]["COLUMNID"].ToString();

                string strCodelistName = dtMRFldInfo.Rows[mrfldCnt]["COLUMNCODELISTNAME"].ToString();

                if (strCodelistType == "0" && strCodelistName != "None" && strCodelistName.Trim() != "")
                {

                    strMRFieldNames += "( SELECT CODENAME FROM CODELISTS A, ALLMRTABLECOLUMNDETAILS B, ALLMRTABLEDETAILS C WHERE CODEVALUE =  CRFMT." + strTempColumnName + " AND COLUMNID=  " + strColumnID +
                                       " AND C.SECTIONID = " + strSectionID +
                                       " AND A.CODELISTNAME = B.COLUMNCODELISTNAME AND C.TABLEID = B.TABLEID AND B.VERSIONID =" + strVersionID + " AND C.VERSIONID =" + strVersionID + " ) ";

                }
                else
                    strMRFieldNames += " CRFMT." + strTempColumnName;
                if (strFormatType == "0")
                {
                    if (strTempColumnLabel.Length >= 30)
                    {
                        if (strGlobalFileType == "XPT" || strGlobalFileType == "TXT" || strGlobalFileType == "XML")
                            strTempColumnLabel = strTempColumnLabel.Substring(0, 30);
                        else if (strTempColumnLabel.Length > 125)
                            strTempColumnLabel = strTempColumnLabel.Substring(0, 125);
                    }
                    strMRColumnList += strTempColumnLabel;
                    if (blnAppendAlias)
                    {
                        if (strTempColumnLabel.Length >= 30)
                        {
                            if (strGlobalFileType == "XPT" || strGlobalFileType == "TXT" || strGlobalFileType == "XML")
                                strTempColumnLabel = strTempColumnLabel.Substring(0, 29);
                            else if (strTempColumnLabel.Length > 125)
                                strTempColumnLabel = strTempColumnLabel.Substring(0, 125);
                        }
                        strMRFieldNames += " AS \"" + strTempColumnLabel + "\" ";
                    }
                }
                else
                {
                    strMRColumnList += strTempColumnName;
                    if (blnAppendAlias)
                    {
                        strMRFieldNames += " AS \"" + strTempColumnName + "\" "; ;
                    }
                }
                strMRFieldNames += ",";
                strMRColumnList += ",";
            }

            return strMRFieldNames;
        }

        private void FormExportQuery(DBHelper pobjDBHelper, string strLoginID, string strTempSectionID, string strTempSectionName, bool blnSiteIDsPresent, 
                                 bool blnSubjectIDsPresent, string strTempubjectIDs, string strTempSiteIds, bool blnSplitSreMre, string strMRFieldName,
                                 bool blnAppendAlias, string strFormatType, string strHeaderFieldAliasNames, string strPrefferedTerms,
                                 string strHeaderTableName, string strHeaderFieldNames, string strMREPresent, string strCodelistType, ref string strSQL, string pstrVisitId, string pstrVisitName2)
        {
            DataTable dtSecInfo = new DataTable();
            string strCountCodedTerms = string.Empty;
            string strFieldNames = string.Empty;
            string strFieldAliasNames = string.Empty;
            string strMRFieldNames = string.Empty;
            string strMRColumnList = string.Empty;
            string strFieldNamesAlias = string.Empty;
            int cntCodedTerms = 0;
            string strTempSQL =string.Empty;
            string strSqlUSVisits = string.Empty;
            try
            {

                strSQL = "SELECT count(*) FROM CODEDTERMS WHERE SECTIONID ='" + strTempSectionID + "' AND {0}(MRETABLENAME, ' ') = ' '";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = string.Format(strSQL, "NVL");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = string.Format(strSQL, "ISNULL");
                }
                strCountCodedTerms = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));
                cntCodedTerms = Convert.ToInt32(strCountCodedTerms);
                if (!blnSplitSreMre)
                {
                    GetSectionFieldInfo(pobjDBHelper, strTempSectionID, strCodelistType,ref strFieldNamesAlias, ref dtSecInfo);
                    strFieldNames = GetFieldNames(dtSecInfo, strMRFieldName, blnAppendAlias, strFormatType, strTempSectionID, strCodelistType, ref strFieldAliasNames);
                }

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = " SELECT distinct upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                         " DECODE(sitetype,'E','Completed','P','Completed') STATUS, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SCREENINGID) SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                         " TO_CHAR(crfd.enrollmentdate, 'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,TO_CHAR(crfv.visitdate, 'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID,CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL,CRFVS.VISITID,";
                    strSqlUSVisits = " SELECT distinct upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                        //" DECODE(sitetype,'E','Completed','P','Completed') Status, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SUBJECTID) SubjectID, crfd.subjectinitials SUBJINIT, " +
                         " DECODE(sitetype,'E','Completed','P','Completed') STATUS, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SCREENINGID) SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                         " TO_CHAR(crfd.enrollmentdate, 'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,TO_CHAR(crfv.visitdate, 'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID,CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL,CRFVS.VISITID,";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = " SELECT distinct UPPER(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                         " CASE sitetype WHEN 'E' THEN 'Completed' WHEN 'P' THEN 'Completed' END STATUS, " +
                         " CASE WHEN CRFD.SubjectID IS NULL THEN CAST(CRFD.SCREENINGID AS VARCHAR) + '(S)' ELSE CRFD.SCREENINGID END SCREENINGID,CRFD.SUBJECTID, " +
                         " crfd.subjectinitials SUBJINIT, dbo.[fnFormatDate](crfd.enrollmentdate,'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME, AVL.VISITLABEL as VISITLABEL,dbo.[fnFormatDate](crfv.visitdate,'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID,CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL, CRFVS.VISITID,";
                    strSqlUSVisits = " SELECT distinct upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                                     " CASE sitetype WHEN 'E' THEN 'Completed' WHEN 'P' THEN 'Completed' END STATUS, " +
                                     " CASE WHEN CRFD.SubjectID IS NULL THEN CAST(CRFD.SCREENINGID AS VARCHAR) + '(S)' ELSE CRFD.SCREENINGID END SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                                     " dbo.[fnFormatDate](crfd.enrollmentdate,'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,UPPER(crfv.visitname) VISITLABEL, dbo.[fnFormatDate](crfv.visitdate,'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID, CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL,  CRFVS.VISITID, ";
                }

                //If MR not available then form the SRE query
                if (strMRFieldName.Equals("")) // FOR SRE ONLY -- Start
                {
                    if (strFormatType == "0")
                    {
                        strSQL += strFieldAliasNames;
                        strSqlUSVisits += strFieldAliasNames;
                    }
                    else
                    {
                        if ((strGlobalFileType == "XPT" || strGlobalFileType == "XML") && strGlobalFormatType == "0")
                        {
                            strSQL += strFieldAliasNames;
                            strSqlUSVisits += strFieldAliasNames;
                        }
                        else
                        {
                            if (strCodelistType == "0")
                            {
                                strSQL += strFieldAliasNames;
                                strSqlUSVisits += strFieldAliasNames;
                            }
                            else
                            {
                                strSQL += strFieldNames;
                                strSqlUSVisits += strFieldNames;
                            }
                        }
                    }
                    if (strHeaderFieldAliasNames.Length > 0)
                    {
                        if (strFormatType == "0")
                        {
                            strSQL += strHeaderFieldAliasNames;
                            strSqlUSVisits += strHeaderFieldAliasNames;
                        }
                        else
                        {
                            if ((strGlobalFileType == "XPT" || strGlobalFileType == "XML") && strGlobalFormatType == "0")
                            {
                                strSQL += strHeaderFieldAliasNames;
                                strSqlUSVisits += strHeaderFieldAliasNames;
                            }
                            else
                            {
                                if (strCodelistType == "0")
                                {
                                    strSQL += strHeaderFieldAliasNames;
                                    strSqlUSVisits += strHeaderFieldAliasNames;
                                }
                                else
                                {
                                    strSQL += strHeaderFieldNames;
                                    strSqlUSVisits += strHeaderFieldNames;
                                }
                            }

                        }
                    }
                    else if (strHeaderFieldNames.Length > 0 && strHeaderTableName.Equals(""))
                    {
                        strHeaderFieldNames = strHeaderFieldNames.TrimEnd(',');
                        string[] arrTempFldNames = strHeaderFieldNames.Split(',');
                        for (int tempCnt = 0; tempCnt < arrTempFldNames.Length; tempCnt++)
                        {
                            strSQL += "NULL,";
                            strSqlUSVisits += "NULL,";
                        }
                    }

                    if (strPrefferedTerms.Length > 0)
                    {
                        strSQL += strPrefferedTerms;
                        strSqlUSVisits += strPrefferedTerms;
                    }

                    strSQL = strSQL.Trim().TrimEnd(',');
                    strSqlUSVisits = strSqlUSVisits.Trim().TrimEnd(',');

                    //strSQL += " FROM crfdata crfd,site site1, ALLVISITLIST crfv, C R F_" + strTempSectionName + " crf ";
                    //if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                    //    strSQL += ", EXPORT_PREFERREDTERM_TEMP crfptexp";

                    //if (strHeaderFieldAliasNames.Length > 0)
                    //    strSQL += ", " + strHeaderTableName + " CRFH ";

                    //if (blnSubjectIDsPresent == false && strTempSiteIds != "")
                    //    strSQL += " WHERE SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";
                    //else
                    //    strSQL += " WHERE SUBJECTID IN (" + strTempubjectIDs + " )";

                    //strSQL += "   AND  CRFV.VISITID = CRF.VISITID AND  CRFD.SITEID = SITE1.SITEID " +
                    //            " AND CRFD.CRFOBJECTID = CRF.CRFOBJECTID ";
                    
                    //if (strHeaderFieldAliasNames.Length > 0)
                    //    strSQL += " AND CRF.CRFOBJECTID = CRFH.CRFOBJECTID AND CRF.VISITID = CRFH.VISITID  AND CRFH.SECTIONID = " + strTempSectionID;

                    strSQL += " FROM crfdata crfd ";
                    strSQL += "INNER JOIN site site1 ";
                    strSQL += "ON CRFD.SITEID = SITE1.SITEID ";
                    strSQL += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                    strSQL += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                    strSQL += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                    strSQL += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";

                    strSQL += "INNER JOIN ALLVISITLIST AVL ";        //Added AVL for Visit Label - bvelu, July 2nd 2020.
                    strSQL += "ON  CRFVS.VISITID = AVL.VISITID and AVL.VERSIONID = CRFD.CURRVERSIONID ";
                
                    strSQL += "INNER JOIN CRFVISITS crfv ";     //replaced allvisitlist with CRFVISITS for VisitDate, bvelu, June 10,2016.
                    strSQL += "ON  CRFV.VISITID = CRF.VISITID  AND CRFV.CRFOBJECTID = CRF.CRFOBJECTID ";

                    //INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C')
                    //AND CRFVS.SECTIONNAME = 'DIAGNOSIS' 

                    strSqlUSVisits += " FROM crfdata crfd ";
                    strSqlUSVisits += "INNER JOIN site site1 ";
                    strSqlUSVisits += "ON CRFD.SITEID = SITE1.SITEID ";
                    strSqlUSVisits += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                    strSqlUSVisits += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                    strSqlUSVisits += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                    strSqlUSVisits += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";
                    strSqlUSVisits += "INNER JOIN crfvisits crfv ";
                    strSqlUSVisits += "ON  CRFV.VISITID = CRF.VISITID ";
                    strSqlUSVisits += "INNER JOIN allsectionlist ALLSL ON  ALLSL.sectionid = '" + strTempSectionID + "'";

                    if (strHeaderFieldAliasNames.Length > 0)
                    {
                        strSQL += "INNER JOIN " + strHeaderTableName + " CRFH ";
                        strSQL += " ON CRFH.SECTIONID =  " + strTempSectionID;
                        strSQL += " AND CRF.CRFOBJECTID = CRFH.CRFOBJECTID AND CRF.VISITID = CRFH.VISITID";

                        strSqlUSVisits += "INNER JOIN " + strHeaderTableName + " CRFH ";
                        strSqlUSVisits += " ON CRFH.SECTIONID =  " + strTempSectionID;
                        strSqlUSVisits += " AND CRF.CRFOBJECTID = CRFH.CRFOBJECTID AND CRF.VISITID = CRFH.VISITID";

                    }
                    if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                    {

                        strSQL += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                        strSQL += "ON  CRFPTEXP.CRFOBJECTID = CRF.CRFOBJECTID AND CRFPTEXP.VISITID = CRF.VISITID ";

                        strSQL += " AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";

                        strSqlUSVisits += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                        strSqlUSVisits += "ON  CRFPTEXP.CRFOBJECTID = CRF.CRFOBJECTID AND CRFPTEXP.VISITID = CRF.VISITID ";
                        strSqlUSVisits += "AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";
                    }
                    if (mblnVisit)
                        strSqlUSVisits += " WHERE crfv.VISITID in (" + pstrVisitId + ") ";
                    else
                        strSqlUSVisits += " WHERE crfv.VISITID > 5999 ";

                    if (blnSubjectIDsPresent == false && strTempSiteIds != "")
                    {
                        strSQL += " WHERE SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";
                        strSqlUSVisits += " AND SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";


                        if (mblnVisit)
                            strSQL += "  AND  crfv.VISITID in(" + pstrVisitId + ")";
                    }
                    else
                    {
                        strSQL += " WHERE SUBJECTID IN (" + strTempubjectIDs + " )";
                        strSqlUSVisits += " AND SUBJECTID IN (" + strTempubjectIDs + " )";


                        if (mblnVisit)
                            strSQL += "  AND  crfv.VISITID in(" + pstrVisitId + ")";
                    }
                    strSQL = strSQL + " UNION " + strSqlUSVisits;
                    WriteExportLog("sqlfirstlevel - " + strSQL.ToString());
                    return;
                }// FOR SRE ONLY -- End

                strMRFieldNames = GetMRFieldNames(strMRFieldName, pobjDBHelper, dtSecInfo, strFormatType, blnAppendAlias, strTempSectionID, strCodelistType, ref strMRColumnList);

                if (strHeaderFieldAliasNames.Length > 0)
                {
                    if (strFormatType == "0")
                    {
                        strSQL += strHeaderFieldAliasNames;
                        strSqlUSVisits += strHeaderFieldAliasNames;
                    }
                    else
                    {
                        if ((strGlobalFileType == "XPT" || strGlobalFileType == "XML") && strGlobalFormatType == "0")
                        {
                            strSQL += strHeaderFieldAliasNames;
                            strSqlUSVisits += strHeaderFieldAliasNames;
                        }
                        else
                        {
                            if (strCodelistType == "0")
                            {
                                strSQL += strHeaderFieldAliasNames;
                                strSqlUSVisits += strHeaderFieldAliasNames;
                            }
                            else
                            {
                                strSQL += strHeaderFieldNames;
                                strSqlUSVisits += strHeaderFieldNames;
                            }
                        }
                    }
                }
                else if (strHeaderFieldNames.Length > 0 && strHeaderTableName.Equals(""))
                {
                    strHeaderFieldNames = strHeaderFieldNames.TrimEnd(',');
                    string[] arrTempFldNames = strHeaderFieldNames.Split(',');
                    for (int tempCnt = 0; tempCnt < arrTempFldNames.Length; tempCnt++)
                    {
                        strSQL += "NULL,";
                        strSqlUSVisits += "NULL,";
                    }
                }


                if (strFieldAliasNames.Length > 0)
                {
                    if (strFormatType == "0")
                    {
                        strSQL += strFieldAliasNames;
                        strSqlUSVisits += strFieldAliasNames;
                    }
                    else
                    {
                        if ((strGlobalFileType == "XPT" || strGlobalFileType == "XML") && strGlobalFormatType == "0")
                        {
                            strSQL += strFieldAliasNames;
                            strSqlUSVisits += strFieldAliasNames;
                        }
                        else
                        {
                            if (strCodelistType == "0")
                            {
                                strSQL += strFieldAliasNames;
                                strSqlUSVisits += strFieldAliasNames;
                            }
                            else
                            {
                                strSQL += strFieldNames;
                                strSqlUSVisits += strFieldNames;
                            }
                        }
                    }
                }

                strSQL += " crfmt.ROW_ID, crfmt.ROW_LABEL, " + strMRFieldNames;
                strSqlUSVisits += " crfmt.ROW_ID, crfmt.ROW_LABEL, " + strMRFieldNames;

                cntCodedTerms = Convert.ToInt32(strCountCodedTerms);
                if (!blnSplitSreMre)
                    cntCodedTerms = 1;
                if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                {
                    strSQL += strPrefferedTerms;
                    strSqlUSVisits += strPrefferedTerms;
                }

                strSQL = strSQL.Trim().TrimEnd(',');
                strSqlUSVisits = strSqlUSVisits.Trim().TrimEnd(',');
                strSQL += " FROM crfdata crfd ";
                strSQL += "INNER JOIN site site1 ";
                strSQL += "ON CRFD.SITEID = SITE1.SITEID ";
                strSQL += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                strSQL += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                strSQL += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                strSQL += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";

                strSQL += "INNER JOIN ALLVISITLIST AVL ";        //Added AVL for Visit Label - bvelu, July 2nd 2020.
                strSQL += "ON  CRFVS.VISITID = AVL.VISITID and AVL.VERSIONID = CRFD.CURRVERSIONID ";

                strSQL += "INNER JOIN CRFVISITS crfv ";     //replaced allvisitlist with CRFVISITS for VisitDate, bvelu, June 10,2016.
                strSQL += "ON  CRFV.VISITID = CRF.VISITID  AND CRFV.CRFOBJECTID = CRF.CRFOBJECTID ";
                strSQL += "INNER JOIN allsectionlist ALLSL ON  ALLSL.sectionid = '" + strTempSectionID + "'";
                strSQL += "LEFT JOIN CRF_" + strMRFieldName + " crfmt ";
                strSQL += "ON CRFMT.DELETED ='N' AND CRF.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRF.VISITID=CRFMT.VISITID ";

                strSqlUSVisits += " FROM crfdata crfd ";
                strSqlUSVisits += "INNER JOIN site site1 ";
                strSqlUSVisits += "ON CRFD.SITEID = SITE1.SITEID ";
                strSqlUSVisits += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                strSqlUSVisits += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                strSqlUSVisits += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                strSqlUSVisits += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";
                strSqlUSVisits += "INNER JOIN CRFVISITS crfv ";
                strSqlUSVisits += "ON  CRFV.VISITID = CRF.VISITID ";
                strSqlUSVisits += "INNER JOIN allsectionlist ALLSL ON  ALLSL.sectionid = '" + strTempSectionID + "'";
                strSqlUSVisits += "LEFT JOIN CRF_" + strMRFieldName + " crfmt ";
                strSqlUSVisits += "ON CRFMT.DELETED ='N' AND CRF.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRF.VISITID=CRFMT.VISITID ";

                if (strHeaderFieldAliasNames.Length > 0)
                {
                    strSQL += "INNER JOIN " + strHeaderTableName + " CRFH ";
                    strSQL += " ON CRFVS.SECTIONID = CRFH.SECTIONID AND  CRFH.SECTIONID =  " + strTempSectionID;
                    strSQL += " AND CRFVS.CRFOBJECTID = CRFH.CRFOBJECTID AND CRFVS.VISITID = CRFH.VISITID";

                    strSqlUSVisits += "INNER JOIN " + strHeaderTableName + " CRFH ";
                    strSqlUSVisits += " ON CRFVS.SECTIONID = CRFH.SECTIONID AND  CRFH.SECTIONID =  " + strTempSectionID;
                    strSqlUSVisits += " AND CRFVS.CRFOBJECTID = CRFH.CRFOBJECTID AND CRFVS.VISITID = CRFH.VISITID";
                }
                if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                {
                    strSQL += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                    strSQL += "ON  CRFPTEXP.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRFPTEXP.VISITID = CRFMT.VISITID AND CRFPTEXP.MRROWID = CRFMT.ROW_ID AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";

                    strSqlUSVisits += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                    strSqlUSVisits += "ON  CRFPTEXP.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRFPTEXP.VISITID = CRFMT.VISITID AND CRFPTEXP.MRROWID = CRFMT.ROW_ID AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";
                }
                if (mblnVisit)
                    strSqlUSVisits += " WHERE crfv.VISITID in (" + pstrVisitId + ") ";
                else
                    strSqlUSVisits += " WHERE crfv.VISITID > 5999 ";

                if (blnSubjectIDsPresent == false && strTempSiteIds != "")
                {
                    strSQL += " WHERE SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";
                    strSqlUSVisits += " AND SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";

                    if (mblnVisit)
                        strSQL += "  AND  crfv.VISITID in(" + pstrVisitId + ")";
                }
                else
                {
                    strSQL += " WHERE SUBJECTID IN (" + strTempubjectIDs + " )";
                    strSqlUSVisits += " AND SUBJECTID IN (" + strTempubjectIDs + " )";

                    if (mblnVisit)
                        strSQL += "  AND  crfv.VISITID in(" + pstrVisitId + ")";
                }
                strSQL = strSQL + " UNION " + strSqlUSVisits;
                WriteExportLog("sqlfinal - " + strSQL.ToString());
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }


        private void FormSplitedExportQuery(DBHelper pobjDBHelper, string strLoginID, string strTempSectionID, string strTempSectionName, bool blnSiteIDsPresent,
                               bool blnSubjectIDsPresent, string strTempubjectIDs, string strTempSiteIds, bool blnSplitSreMre, string strMRFieldName,
                               bool blnAppendAlias, string strFormatType, string strHeaderFieldAliasNames, string strPrefferedTerms,
                               string strHeaderTableName, string strHeaderFieldNames, string strMREPresent, string strPureMRE, string strCodelistType, ref string strSQL1, ref string strSQL2, string pstrVisitId, string pstrVisitName2)
        {
            DataTable dtSecInfo = null;
            string strCountCodedTerms = string.Empty;
            string strFieldNames = string.Empty;
            string strFieldAliasNames = string.Empty;
            string strMRFieldNames = string.Empty;
            string strSQL = string.Empty;
            string strMRColumnList = string.Empty;
            string strFieldNamesAlias = string.Empty;
            int cntCodedTerms = 0;
            string strSqlUSVisits1 = string.Empty;
            string strSqlUSVisits2 = string.Empty;
            try
            {
                dtSecInfo = new DataTable();
                strSQL = "SELECT count(*) FROM CODEDTERMS WHERE SECTIONID ='" + strTempSectionID + "' AND MRETABLENAME IS NOT NULL";
                strCountCodedTerms = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL));

                GetSectionFieldInfo(pobjDBHelper, strTempSectionID, strCodelistType, ref strFieldNamesAlias, ref dtSecInfo);
                strFieldNames = GetFieldNames(dtSecInfo, strMRFieldName, blnAppendAlias, strFormatType, strTempSectionID, strCodelistType, ref strFieldAliasNames);

                if (strPureMRE != "1")
                {
                    //SRE Query formation Part - START
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSQL1 = " SELECT DISTINCT upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                                     " DECODE(sitetype,'E','Completed','P','Completed') STATUS, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SCREENINGID) SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                                     " TO_CHAR(crfd.enrollmentdate, 'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VisitName,TO_CHAR(crfv.visitdate, 'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID, CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL, CRFVS.VISITID,";
                        strSqlUSVisits1 = " SELECT distinct upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                                        " DECODE(sitetype,'E','Completed','P','Completed') STATUS, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SCREENINGID) SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                                        " TO_CHAR(crfd.enrollmentdate, 'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,TO_CHAR(crfv.visitdate, 'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID, CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL, CRFVS.VISITID,";

                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSQL1 = " SELECT DISTINCT UPPER(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                                     " CASE sitetype WHEN 'E' THEN 'Completed' WHEN 'P' THEN 'Completed' END STATUS, " +
                                     " CASE WHEN CRFD.SubjectID IS NULL THEN CAST(CRFD.SCREENINGID AS VARCHAR) + '(S)' ELSE CRFD.SCREENINGID END SCREENINGID,CRFD.SUBJECTID, " +
                                     " crfd.subjectinitials SUBJINIT, dbo.[fnFormatDate](crfd.enrollmentdate,'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,AVL.VISITLABEL as VISITLABEL,dbo.[fnFormatDate](crfv.visitdate,'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID, CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL, CRFVS.VISITID,";
                        strSqlUSVisits1 = " SELECT distinct upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                                         " CASE sitetype WHEN 'E' THEN 'Completed' WHEN 'P' THEN 'Completed' END STATUS, " +
                                         " CASE WHEN CRFD.SubjectID IS NULL THEN CAST(CRFD.SCREENINGID AS VARCHAR) + '(S)' ELSE CRFD.SCREENINGID END SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                                         " dbo.[fnFormatDate](crfd.enrollmentdate,'dd-MON-yyyy')  ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,UPPER(crfv.visitname) VISITLABEL,dbo.[fnFormatDate](crfv.visitdate,'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID, CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL, CRFVS.VISITID, ";

                    }
                    if (strFieldAliasNames.Length > 0)
                    {
                        if (strFormatType == "0")
                        {
                            strSQL1 += strFieldAliasNames;
                            strSqlUSVisits1 += strFieldAliasNames;
                        }
                        else
                        {
                            if ((strGlobalFileType == "XPT" || strGlobalFileType == "XML") && strGlobalFormatType == "0")
                            {
                                strSQL1 += strFieldAliasNames;
                                strSqlUSVisits1 += strFieldAliasNames;
                            }
                            else
                            {
                                if (strCodelistType == "0")
                                {
                                    strSQL1 += strFieldAliasNames;
                                    strSqlUSVisits1 += strFieldAliasNames;
                                }
                                else
                                {
                                    strSQL1 += strFieldNames;
                                    strSqlUSVisits1 += strFieldNames;
                                }
                            }
                        }
                    }
                    if (strHeaderFieldAliasNames.Length > 0)
                    {
                        if (strFormatType == "0")
                        {
                            strSQL1 += strHeaderFieldAliasNames;
                            strSqlUSVisits1 += strHeaderFieldAliasNames;
                        }
                        else
                        {
                            if ((strGlobalFileType == "XPT" || strGlobalFileType == "XML") && strGlobalFormatType == "0")
                            {
                                strSQL1 += strHeaderFieldAliasNames;
                                strSqlUSVisits1 += strHeaderFieldAliasNames;
                            }
                            else
                            {
                                if (strCodelistType == "0")
                                {
                                    strSQL1 += strHeaderFieldAliasNames;
                                    strSqlUSVisits1 += strHeaderFieldAliasNames;
                                }
                                else
                                {
                                    strSQL1 += strHeaderFieldNames;
                                    strSqlUSVisits1 += strHeaderFieldNames;
                                }
                            }
                        }
                    }
                    else if (strHeaderFieldNames.Length > 0 && strHeaderTableName.Equals(""))
                    {
                        strHeaderFieldNames = strHeaderFieldNames.TrimEnd(',');
                        string[] arrTempFldNames = strHeaderFieldNames.Split(',');
                        for (int tempCnt = 0; tempCnt < arrTempFldNames.Length; tempCnt++)
                        {
                            strSQL1 += "NULL,";
                            strSqlUSVisits1 += "NULL,";
                        }
                    }

                    cntCodedTerms = Convert.ToInt32(strCountCodedTerms);

                    if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                    {
                        strSQL1 += strPrefferedTerms;
                        strSqlUSVisits1 += strPrefferedTerms;
                    }
                    strSQL1 = strSQL1.Trim().TrimEnd(',');
                    strSqlUSVisits1 = strSqlUSVisits1.Trim().TrimEnd(',');

                    //strSQL1 += " FROM crfdata crfd,site site1, ALLVISITLIST crfv, CRF_" + strTempSectionName + " crf ";
                    strSQL1 += " FROM crfdata crfd ";
                    strSQL1 += "INNER JOIN site site1 ";
                    strSQL1 += "ON CRFD.SITEID = SITE1.SITEID ";
                    strSQL1 += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                    strSQL1 += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                    strSQL1 += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                    strSQL1 += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";

                    strSQL1 += "INNER JOIN ALLVISITLIST AVL ";        //Added AVL for Visit Label - bvelu, July 2nd 2020.
                    strSQL1 += "ON  CRFVS.VISITID = AVL.VISITID and AVL.VERSIONID = CRFD.CURRVERSIONID ";

                    strSQL1 += "INNER JOIN CRFVISITS crfv ";        //replaced allvisitlist with CRFVISITS for VisitDate, bvelu, June 10,2016.
                    strSQL1 += "ON  CRFV.VISITID = CRF.VISITID  AND CRFV.CRFOBJECTID = CRF.CRFOBJECTID ";
                    strSQL1 += "INNER JOIN allsectionlist ALLSL ON  ALLSL.sectionid = '" + strTempSectionID + "'";

                    strSqlUSVisits1 += " FROM crfdata crfd ";
                    strSqlUSVisits1 += "INNER JOIN site site1 ";
                    strSqlUSVisits1 += "ON CRFD.SITEID = SITE1.SITEID ";
                    strSqlUSVisits1 += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                    strSqlUSVisits1 += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                    strSqlUSVisits1 += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                    strSqlUSVisits1 += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";
                    strSqlUSVisits1 += "INNER JOIN crfvisits crfv ";
                    strSqlUSVisits1 += "ON  CRFV.VISITID = CRF.VISITID ";
                    strSqlUSVisits1 += "INNER JOIN allsectionlist ALLSL ON  ALLSL.sectionid = '" + strTempSectionID + "'";


                    //if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                    //    strSQL1 += ", EXPORT_PREFERREDTERM_TEMP crfptexp";

                    //if (strHeaderFieldAliasNames.Length > 0)
                    //    strSQL1 += ", " + strHeaderTableName + " CRFH ";

                    if (strHeaderFieldAliasNames.Length > 0)
                    {
                        strSQL1 += "INNER JOIN " + strHeaderTableName + " CRFH ";
                        strSQL1 += " ON CRFH.SECTIONID =  " + strTempSectionID;
                        strSQL1 += " AND CRF.CRFOBJECTID = CRFH.CRFOBJECTID AND CRF.VISITID = CRFH.VISITID";

                        strSqlUSVisits1 += "INNER JOIN " + strHeaderTableName + " CRFH ";
                        strSqlUSVisits1 += " ON CRFH.SECTIONID =  " + strTempSectionID;
                        strSqlUSVisits1 += " AND CRF.CRFOBJECTID = CRFH.CRFOBJECTID AND CRF.VISITID = CRFH.VISITID";

                    }
                    if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                    {
                        strSQL1 += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                        strSQL1 += "ON  CRFPTEXP.CRFOBJECTID = CRF.CRFOBJECTID AND CRFPTEXP.VISITID = CRF.VISITID AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";

                        strSqlUSVisits1 += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                        strSqlUSVisits1 += "ON  CRFPTEXP.CRFOBJECTID = CRF.CRFOBJECTID AND CRFPTEXP.VISITID = CRF.VISITID AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";
                    }
                    if (mblnVisit)
                        strSqlUSVisits1 += " WHERE crfv.VISITID in(" + pstrVisitId + ")";
                    else
                        strSqlUSVisits1 += " WHERE crfv.VISITID > 5999 ";

                    if (blnSubjectIDsPresent == false && strTempSiteIds != "")
                    {
                        strSQL1 += " WHERE SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";
                        strSqlUSVisits1 += " AND SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";

                        if (mblnVisit)
                            strSQL1 += "  AND  crfv.VISITID in(" + pstrVisitId + ")";
                    }
                    else
                    {
                        strSQL1 += " WHERE SUBJECTID IN (" + strTempubjectIDs + " )";
                        strSqlUSVisits1 += " AND SUBJECTID IN (" + strTempubjectIDs + " )";

                        if (mblnVisit)
                            strSQL1 += "  AND  crfv.VISITID in(" + pstrVisitId + ")";
                    }

                    strSQL1 = strSQL1 + " UNION " + strSqlUSVisits1;

                    //if (strHeaderFieldAliasNames.Length > 0)
                    //    strSQL1 += " AND CRF.CRFOBJECTID = CRFH.CRFOBJECTID AND CRF.VISITID = CRFH.VISITID AND CRFH.SECTIONID = " + strTempSectionID;;
                                
                    // SRE Query formation part - END
                }

                //Return if MRE is not present
                if (strMRFieldName.Equals(""))
                    return;

                //MRE Query formation Part - START 
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL2 = " SELECT DISTINCT upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                              " DECODE(sitetype,'E','Completed','P','Completed') STATUS, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SCREENINGID) SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                              " TO_CHAR(crfd.enrollmentdate, 'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,TO_CHAR(crfv.visitdate, 'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID,CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL, CRFVS.VISITID,";
                    strSqlUSVisits2 = " SELECT distinct upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                        //" DECODE(sitetype,'E','Completed','P','Completed') Status, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SUBJECTID) SubjectID, crfd.subjectinitials SUBJINIT, " +
                         " DECODE(sitetype,'E','Completed','P','Completed') STATUS, DECODE(CRFD.SubjectID,NULL,CRFD.SCREENINGID || '(S)', CRFD.SCREENINGID) SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                         " TO_CHAR(crfd.enrollmentdate, 'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,TO_CHAR(crfv.visitdate, 'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID,CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL,CRFVS.VISITID,";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL2 = " SELECT DISTINCT UPPER(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                             " CASE sitetype WHEN 'E' THEN 'Completed' WHEN 'P' THEN 'Completed' END STATUS, " +
                             " CASE WHEN CRFD.SubjectID IS NULL THEN CAST(CRFD.SCREENINGID AS VARCHAR) + '(S)' ELSE CRFD.SCREENINGID END SCREENINGID,CRFD.SUBJECTID, " +
                             " crfd.subjectinitials SUBJINIT, dbo.[fnFormatDate](crfd.enrollmentdate,'dd-MON-yyyy') ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,AVL.VISITLABEL as VISITLABEL, dbo.[fnFormatDate](crfv.visitdate,'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID,CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL,CRFVS.VISITID, ";
                    strSqlUSVisits2 = " SELECT distinct upper(site1.siteidentifier) SITEIDENTIFIER, site1.invname INVESTIGATORNAME, " +
                                     " CASE sitetype WHEN 'E' THEN 'Completed' WHEN 'P' THEN 'Completed' END STATUS, " +
                                     " CASE WHEN CRFD.SubjectID IS NULL THEN CAST(CRFD.SCREENINGID AS VARCHAR) + '(S)' ELSE CRFD.SCREENINGID END SCREENINGID,CRFD.SUBJECTID, crfd.subjectinitials SUBJINIT, " +
                                     " dbo.[fnFormatDate](crfd.enrollmentdate,'dd-MON-yyyy')  ENROLLMENTDATE, UPPER(crfv.visitname) VISITNAME,UPPER(crfv.visitname) VISITLABEL,dbo.[fnFormatDate](crfv.visitdate,'dd-MON-yyyy') VISITDATE,CRFVS.SECTIONID, CRFVS.SECTIONNAME,CRFVS.SECTIONLABEL,CRFVS.VISITID, ";
                }
 
                strMRFieldNames = GetMRFieldNames(strMRFieldName, pobjDBHelper, dtSecInfo, strFormatType, blnAppendAlias, strTempSectionID, strCodelistType, ref strMRColumnList);

                if (strHeaderFieldAliasNames.Length > 0)
                {
                    if (strFormatType == "0")
                    {
                        strSQL2 += strHeaderFieldAliasNames;
                        strSqlUSVisits2 += strHeaderFieldAliasNames;
                    }
                    else
                    {
                        if ((strGlobalFileType == "XPT" || strGlobalFileType == "XML") && strGlobalFormatType == "0")
                        {
                            strSQL2 += strHeaderFieldAliasNames;
                            strSqlUSVisits2 += strHeaderFieldAliasNames;
                        }
                        else
                        {
                            if (strCodelistType == "0")
                            {
                                strSQL2 += strHeaderFieldAliasNames;
                                strSqlUSVisits2 += strHeaderFieldAliasNames;
                            }
                            else
                            {
                                strSQL2 += strHeaderFieldNames;
                                strSqlUSVisits2 += strHeaderFieldNames;
                            }
                        }
                    }
                }
                else if (strHeaderFieldNames.Length > 0 && strHeaderTableName.Equals(""))
                {
                    strHeaderFieldNames = strHeaderFieldNames.TrimEnd(',');
                    string[] arrTempFldNames = strHeaderFieldNames.Split(',');
                    for (int tempCnt = 0; tempCnt < arrTempFldNames.Length; tempCnt++)
                    {
                        strSQL2 += "NULL,";
                        strSqlUSVisits2 += "NULL,";
                    }
                }

                strSQL2 += " crfmt.ROW_ID, crfmt.ROW_LABEL, " + strMRFieldNames;
                strSqlUSVisits2 += " crfmt.ROW_ID, crfmt.ROW_LABEL, " + strMRFieldNames;

                cntCodedTerms = Convert.ToInt32(strCountCodedTerms);
                if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                    strSQL2 += strPrefferedTerms;

                strSQL2 = strSQL2.Trim().TrimEnd(',');
                strSqlUSVisits2 = strSqlUSVisits2.Trim().TrimEnd(',');

                strSQL2 += " FROM crfdata crfd ";
                strSQL2 += "INNER JOIN site site1 ";
                strSQL2 += "ON CRFD.SITEID = SITE1.SITEID ";
                strSQL2 += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                strSQL2 += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                strSQL2 += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                strSQL2 += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";

                strSQL2 += "INNER JOIN ALLVISITLIST AVL ";        //Added AVL for Visit Label - bvelu, July 2nd 2020.
                strSQL2 += "ON  CRFVS.VISITID = AVL.VISITID and AVL.VERSIONID = CRFD.CURRVERSIONID ";

                strSQL2 += "INNER JOIN CRFVISITS crfv ";        //replaced allvisitlist with CRFVISITS for VisitDate, bvelu, June 10,2016.
                strSQL2 += "ON  CRFV.VISITID = CRF.VISITID  AND CRFV.CRFOBJECTID = CRF.CRFOBJECTID ";
                strSQL2 += "INNER JOIN allsectionlist ALLSL ON  ALLSL.sectionid = '" + strTempSectionID + "'";
                strSQL2 += "LEFT JOIN CRF_" + strMRFieldName + " crfmt ";
                strSQL2 += "ON CRFMT.DELETED ='N' AND CRF.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRF.VISITID=CRFMT.VISITID ";

                strSqlUSVisits2 += " FROM crfdata crfd ";
                strSqlUSVisits2 += "INNER JOIN site site1 ";
                strSqlUSVisits2 += "ON CRFD.SITEID = SITE1.SITEID ";
                strSqlUSVisits2 += "INNER JOIN CRF_" + strTempSectionName + " crf ";
                strSqlUSVisits2 += "ON CRFD.CRFOBJECTID=CRF.CRFOBJECTID ";
                strSqlUSVisits2 += "INNER JOIN CRFVISITSECTIONS CRFVS ON  CRFVS.VISITID = CRF.VISITID  AND CRFVS.CRFOBJECTID = CRF.CRFOBJECTID AND CRFVS.STATUS in ('I','C') ";
                strSqlUSVisits2 += "AND CRFVS.SECTIONNAME = '" + strTempSectionName + "' ";
                strSqlUSVisits2 += "INNER JOIN CRFVISITS crfv ";
                strSqlUSVisits2 += "ON  CRFV.VISITID = CRF.VISITID ";
                strSqlUSVisits2 += "INNER JOIN allsectionlist ALLSL ON  ALLSL.sectionid = '" + strTempSectionID + "'";
                strSqlUSVisits2 += "LEFT JOIN CRF_" + strMRFieldName + " crfmt ";
                strSqlUSVisits2 += "ON CRFMT.DELETED ='N' AND CRF.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRF.VISITID=CRFMT.VISITID ";

                if (strHeaderFieldAliasNames.Length > 0)
                {
                    strSQL2 += " INNER JOIN " + strHeaderTableName + " CRFH ";
                    strSQL2 += " ON CRFMT.SECTIONID = CRFH.SECTIONID AND  CRFH.SECTIONID =  " + strTempSectionID;
                    strSQL2 += " AND CRFMT.CRFOBJECTID = CRFH.CRFOBJECTID AND CRFMT.VISITID = CRFH.VISITID";
                    strSqlUSVisits2 += "INNER JOIN " + strHeaderTableName + " CRFH ";
                    strSqlUSVisits2 += " ON CRFMT.SECTIONID = CRFH.SECTIONID AND  CRFH.SECTIONID =  " + strTempSectionID;
                    strSqlUSVisits2 += " AND CRFMT.CRFOBJECTID = CRFH.CRFOBJECTID AND CRFMT.VISITID = CRFH.VISITID";
                }
                if (strPrefferedTerms.Length > 0 && cntCodedTerms > 0)
                {
                    strSQL2 += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                    strSQL2 += "ON  CRFPTEXP.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRFPTEXP.VISITID = CRFMT.VISITID AND CRFPTEXP.MRROWID = CRFMT.ROW_ID AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";
                    strSqlUSVisits2 += " LEFT OUTER JOIN EXPORT_PREFERREDTERM_TEMP crfptexp ";
                    strSqlUSVisits2 += "ON  CRFPTEXP.CRFOBJECTID = CRFMT.CRFOBJECTID AND CRFPTEXP.VISITID = CRFMT.VISITID AND CRFPTEXP.MRROWID = CRFMT.ROW_ID AND CRFPTEXP.SECTIONNAME = '" + strTempSectionName + "'";
                }

                if (mblnVisit)
                    strSqlUSVisits2 += " WHERE crfv.VISITID in(" + pstrVisitId + ")";
                else
                    strSqlUSVisits2 += " WHERE crfv.VISITID > 5999 ";

                if (blnSubjectIDsPresent == false && strTempSiteIds != "")
                {
                    strSQL2 += " WHERE SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";
                    strSqlUSVisits2 += " AND SITE1.SITEIDENTIFIER IN (" + strTempSiteIds + " )";

                    if (mblnVisit)
                        strSQL2 += " AND crfv.VISITID in(" + pstrVisitId + ")";
                }
                else
                {
                    strSQL2 += " WHERE SUBJECTID IN (" + strTempubjectIDs + " )";
                    strSqlUSVisits2 += " AND SUBJECTID IN (" + strTempubjectIDs + " )";

                    if (mblnVisit)
                        strSQL2 += " AND crfv.VISITID in(" + pstrVisitId + ")";
                }
                strSQL2 = strSQL2 + " UNION " + strSqlUSVisits2;
                // MRE Query formation part -END
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private DataTable GetMRFieldInfo(string strMRFieldName, string pstrSectionID, DBHelper pobjDBHelper)
        {
            
            DataTable ldtblMRFIeldInfo = new DataTable();
            try
            {
                string strSQL = " SELECT B.COLUMNNAME, B.COLUMNLABEL,B.COLUMNID, B.COLUMNCODELISTNAME " +
                                " FROM ALLMRTABLEDETAILS A, ALLMRTABLECOLUMNDETAILS B WHERE A.TABLEID = B.TABLEID AND A.VERSIONID = B.VERSIONID AND A.SECTIONID = '" + pstrSectionID + "' AND A.VERSIONID = " + strVersionID;
                ldtblMRFIeldInfo = pobjDBHelper.FillDataTable(strSQL);
                return ldtblMRFIeldInfo;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }
        
        private string CompressFiles(string strPath, string strZipFiles, bool bSdtmExport = false)
        {
            try
            {
                string strZipFileName = string.Empty;
                if(bSdtmExport==false)
                    strZipFileName = strPath + "\\" + DateTime.Now.ToString("EXPORT_MM_dd_yyyy_hhmmssfff") + ".zip";
                else
                    strZipFileName = strPath + "\\" + DateTime.Now.ToString("SDTM_MM_dd_yyyy_hhmmssfff") + ".zip";

                string[] arrAllFiles = strZipFiles.Split(',');
                string strFileName = "";
                //FileStream fs;
                byte[] obuffer;
                ZipOutputStream zs = new ZipOutputStream(File.Create(strZipFileName));
                zs.SetLevel(9);
                ZipEntry oZipEntry;
                for (int index = 0; index < arrAllFiles.Length; ++index)
                {
                    strFileName = strPath + @"\" + arrAllFiles[index].Trim();
                    oZipEntry = new ZipEntry(arrAllFiles[index].Trim());
                    oZipEntry.DateTime = File.GetLastWriteTime(strFileName);

                    FileInfo fi = new FileInfo(strFileName);
                    oZipEntry.Size = fi.Length;

                    zs.PutNextEntry(oZipEntry);

                    /*
                     * fs = File.OpenRead(strFileName);
                    obuffer = new byte[fs.Length];
                    fs.Read(obuffer, 0, obuffer.Length);
                    zs.Write(obuffer, 0, obuffer.Length);
                    */
                    obuffer = new byte[4096];
                    using (FileStream fs = File.OpenRead(strFileName))
                    {
                        StreamUtils.Copy(fs, zs, obuffer);
                    }
                    //fs.Close();
                }
                zs.Finish();
                zs.Close();
                string strTempName = strZipFileName;
                return strZipFileName.Replace(strPath + @"\", "");

            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        private string CompressFilesForSdtm(string strZipPath,string strPath, string strZipFiles, bool bSdtmExport = false)
        {
            try
            {
                string strZipFileName = string.Empty;
                if (bSdtmExport == false)
                    strZipFileName = strZipPath + "\\" + DateTime.Now.ToString("EXPORT_MM_dd_yyyy_hhmmssfff") + ".zip";
                else
                    strZipFileName = strZipPath + "\\" + DateTime.Now.ToString("SDTM_MM_dd_yyyy_hhmmssfff") + ".zip";

                string[] arrAllFiles = strZipFiles.Split(',');
                string strFileName = "";
                //FileStream fs;
                byte[] obuffer;
                ZipOutputStream zs = new ZipOutputStream(File.Create(strZipFileName));
                zs.SetLevel(9);
                ZipEntry oZipEntry;
                for (int index = 0; index < arrAllFiles.Length; ++index)
                {
                    strFileName = strPath + @"\" + arrAllFiles[index].Trim();
                    oZipEntry = new ZipEntry(arrAllFiles[index].Trim());
                    oZipEntry.DateTime = File.GetLastWriteTime(strFileName);

                    FileInfo fi = new FileInfo(strFileName);
                    oZipEntry.Size = fi.Length;

                    zs.PutNextEntry(oZipEntry);

                    /*
                     * fs = File.OpenRead(strFileName);
                    obuffer = new byte[fs.Length];
                    fs.Read(obuffer, 0, obuffer.Length);
                    zs.Write(obuffer, 0, obuffer.Length);
                    */
                    obuffer = new byte[4096];
                    using (FileStream fs = File.OpenRead(strFileName))
                    {
                        StreamUtils.Copy(fs, zs, obuffer);
                    }
                    //fs.Close();
                }
                zs.Finish();
                zs.Close();
                string strTempName = strZipFileName;
                return strZipFileName.Replace(strZipPath + @"\", "");

            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        public void SendMail(string strTrialName, string strLoginID, string strSiteID, string strSubjectID, string strFormatType, 
                             string strSectionLabels, string strFileName, string strFileType, string strHeader,string strCodelistType)
        {
            CoreLibrary.Mail objMail = null;
            try
            {
                
                string strTimeZone = CoreLibrary.TimeZoneConversions.fn_GetTimeZone("GMT Standard Time");
                int diffVal = Convert.ToInt32(strTimeZone.Substring(strTimeZone.IndexOf('|')+1));
                string strCurrTime = System.DateTime.Now.ToUniversalTime().ToString("MM/dd/yyyy HH:mm:ss");
                DateTime objTime = System.DateTime.Now.ToUniversalTime().AddHours(diffVal);
                strTimeZone = objTime.ToString("MM/dd/yyyy HH:mm:ss");
                
                if (strFileType == "XPT")
                    strFileType = "SAS";
                else if(strFileType == "XML")
                    strFileType = "CDISC";
                string strSubject = "Requested Export file available - " + strFileType + " " + strHeader + ".";
                StringBuilder strMessage = new StringBuilder();
                
                strMessage.Append("The requested export file is available for download.");
                strMessage.Append("\r\nClick link to download the file.\r\n\r\n");

                strMessage.Append("</HTML>");
                strMessage.Append("<B>");
                strMessage.Append("File name:</B>&nbsp;");

                strMessage.Append("<A href=\"javascript:ShowExportedFile('");
                strMessage.Append(strFileName);
                strMessage.Append("')\">");
                strMessage.Append(strFileName);
                strMessage.Append("</A> ");
                strMessage.Append("\r\n");

                strMessage.Append("<B>");
                strMessage.Append("Generation date and time:</B>&nbsp;");
                strMessage.Append(strTimeZone);
                strMessage.Append(" GMT");
                strMessage.Append("\r\n");

                strMessage.Append("<B>");
                strMessage.Append("Table name(s):</B>&nbsp;");
                if (strSectionLabels.Length > 0)
                {
                    string[] arrSections = strSectionLabels.Split(',');
                    foreach(string str in arrSections)
                    {
                        strMessage.Append("&nbsp");
                        strMessage.Append("<LI>");
                        strMessage.Append("&nbsp");
                        strMessage.Append(str);
                        strMessage.Append("</LI>");
                    }
                }

                strMessage.Append("\r\n");
                strMessage.Append("<B>");
                strMessage.Append("Format:</B>&nbsp;");

                if (strFormatType == "0")
                {
                    strMessage.Append("Label");
                }
                else
                {
                    strMessage.Append("Field");
                }

                strMessage.Append("\r\n");

                strMessage.Append("<B>");
                strMessage.Append("Codelist Format:</B>&nbsp;");

                if (strCodelistType == "0")
                {
                    strMessage.Append("Code value");
                }
                else
                {
                    strMessage.Append("Code name");
                }


                strMessage.Append("\r\n");

                strMessage.Append("<B>");
                strMessage.Append("Filter:</B>\r\n");


                strMessage.Append("&nbsp;&nbsp;<B>");
                strMessage.Append("Site ID</B> = ");
                strMessage.Append(strSiteID);
                strMessage.Append("\r\n");
                strMessage.Append("&nbsp;&nbsp;<B>");
                strMessage.Append("Subject ID</B> = ");
                strMessage.Append(strSubjectID);
                strMessage.Append("\r\n");
                strMessage.Append("</HTML>");

                //Sending mail
                objMail = new CoreLibrary.Mail();
                int lintReturn = objMail.SendMailFromCTForms("1000", strTrialName, "SYSTEM", strLoginID, strSubject, strMessage.ToString(), strCurrTime);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        public void SendSdtmMail(string strTrialName, string strLoginID, string strSiteID, string strSubjectID, string strFormatType, string strFileName)
        {
            CoreLibrary.Mail objMail = null;
            try
            {

                string strTimeZone = CoreLibrary.TimeZoneConversions.fn_GetTimeZone("GMT Standard Time");
                int diffVal = Convert.ToInt32(strTimeZone.Substring(strTimeZone.IndexOf('|') + 1));
                string strCurrTime = System.DateTime.Now.ToUniversalTime().ToString("MM/dd/yyyy HH:mm:ss");
                DateTime objTime = System.DateTime.Now.ToUniversalTime().AddHours(diffVal);
                strTimeZone = objTime.ToString("MM/dd/yyyy HH:mm:ss");

                string strSubject = "Requested SDTM Export available - " + strFileName + ".";

                StringBuilder strMessage = new StringBuilder();

                strMessage.Append("The requested export file is available for download.");
                strMessage.Append("\r\nClick link to download the file.\r\n\r\n");

                strMessage.Append("</HTML>");
                strMessage.Append("<B>");
                strMessage.Append("File name:</B>&nbsp;");

                strMessage.Append("<A href=\"javascript:ShowExportedFile('");
                strMessage.Append(strFileName);
                strMessage.Append("')\">");
                strMessage.Append(strFileName);
                strMessage.Append("</A> ");
                strMessage.Append("\r\n");

                strMessage.Append("<B>");
                strMessage.Append("Generation date and time:</B>&nbsp;");
                strMessage.Append(strTimeZone);
                strMessage.Append(" GMT");
                strMessage.Append("\r\n");

                strMessage.Append("<B>");
                strMessage.Append("Table name(s):</B>&nbsp;");
                
                strMessage.Append("<B>");
                strMessage.Append("Export Format:</B>&nbsp;");

                if (strFormatType == "XPT")
                    strMessage.Append("SAS Transport");
                else if (strFormatType == "XLS")
                    strMessage.Append("Excel");

                strMessage.Append("\r\n");
                strMessage.Append("<B>");
                strMessage.Append("Filter:</B>\r\n");

                strMessage.Append("&nbsp;&nbsp;<B>");
                strMessage.Append("Site ID</B> = ");
                strMessage.Append(strSiteID);
                strMessage.Append("\r\n");
                strMessage.Append("&nbsp;&nbsp;<B>");
                strMessage.Append("Subject ID</B> = ");
                strMessage.Append(strSubjectID);
                strMessage.Append("\r\n");
                strMessage.Append("</HTML>");

                //Sending mail
                objMail = new CoreLibrary.Mail();
                int lintReturn = objMail.SendMailFromCTForms("1000", strTrialName, "SYSTEM", strLoginID, strSubject, strMessage.ToString(), strCurrTime);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        /// <summary>
        /// To write log entries into file
        /// </summary>
        /// <param name="strMessage"></param>
        public static void WriteExportLog(string strMessage)
        {
            try
			{
				StreamWriter objSW;
                objSW = File.AppendText("C:\\DatabaseExportLog.Log");
                objSW.WriteLine(System.DateTime.Now.ToString("MM-dd-yyyy hh:mm:ss") + " " + strMessage);
                objSW.Close();			
			}
            catch
            {
            }
        }


        public static  bool ProcessSingleMessage(string strMessage="")
        {
            try
            {
                //strMessage = @"1800;EXPORT;venkat;UTBSDTM;2;Sec2;0;N/A;N/A;xls;0;0";
                //strMessage = @"1800;EXPORT;venkat;venkat;1;DEMOGRAPHY;0;N/A;N/A;xls;0;0";
                //strMessage = @"1800;EXPORT;venkat;venkat;3;HISTORY1;0;N/A;N/A;xls;0;0";
                strMessage = @"1800;EXPORT;vasanth;Venkat;1,2,3,4,5,6,7,8,9,11,-100,-200;DEMOGRAPHY,DIAGNOSIS,HISTORY1,HISTORY2,HISTORY3,HISTORY4,HISTORY5,PREGNANTTEST,CALCULATION,BLMRE,Codelists,Subjectlists;0;N/A;N/A;SDTM.XPT;0;0;0;0,1,2,3,4,6000,8000;VISIT1,VISIT2,VISIT3,VISIT4,OVISIT5,UnScheduled Visits,Followup Visit";
                strMessage = @"1800;EXPORT;venkat;Venkat;1,2,3,4,5,6,7,8,9,11,-100,-200;DEMOGRAPHY,DIAGNOSIS,HISTORY1,HISTORY2,HISTORY3,HISTORY4,HISTORY5,PREGNANTTEST,CALCULATION,BLMRE,Codelists,Subjectlists;0;N/A;N/A;SDTM.XPT;0;0;0;0,1,2,3,4,6000,8000;VISIT1,VISIT2,VISIT3,VISIT4,OVISIT5,UnScheduled Visits,Followup Visit";
                strMessage = @"1800;EXPORT;Gowthami;CTMSOneB4;3,4,5,6,9,10,11,13,14,15,16,19,20,22,25,26,27,28,29,31,32,33,36,41,46,48,50,55,56,58,66,67,84,-100,-200;DOV,DSSIC,DM,SU,FA,MH,VS,PHYSICALEXAMINATIO,EG,LBHE,LBSR,LBBC,LBUR,DSSF,LBUSDA,IC,EC,DSRA,EX,VSP,XRAY,LBBAT,PC,BAT,PE,DSIC,ML,USVS,USPE,AE,CM,DSCOM,LBRE,Codelists,Subjectlists;0;Test;N/A;SDTM.XLS;0;0;0;0,1,2,3,4,5,6,7,8,9,10,6000,8000;Screening,P1DM1,P1D1,P1,P2DM1,P2D1,P2,P1D2,P2D2,EOSET,Ongoing,UnScheduled Visits,Followup Visit";
                strMessage = @"1800;EXPORT;Gowthami;CTMSOneB4;3,4,5,6,9,10,11,13,14,15,16,19,20,22,25,26,27,28,29,31,32,33,36,41,46,48,50,55,56,58,66,67,84,-100,-200;DOV,DSSIC,DM,SU,FA,MH,VS,PHYSICALEXAMINATIO,EG,LBHE,LBSR,LBBC,LBUR,DSSF,LBUSDA,IC,EC,DSRA,EX,VSP,XRAY,LBBAT,PC,BAT,PE,DSIC,ML,USVS,USPE,AE,CM,DSCOM,LBRE,Codelists,Subjectlists;0;Test;N/A;SDTM.XLS;0;0;0;0,1,2,3,4,5,6,7,8,9,10,6000,8000;Screening,P1DM1,P1D1,P1,P2DM1,P2D1,P2,P1D2,P2D2,EOSET,Ongoing,UnScheduled Visits,Followup Visit";
                strMessage = @"1800;EXPORT;GowthamiK;TestTrialB5;1,2,3,4,6,10,11,13,14,15,16,17,18,19,21,22,23,24,27,28,30,31,32,36,37,38,39,40,41,42,44,45,-100,-200;VD,ICD,DM,MH,COD,ECG,LC,IS,SPT,QUS,LB,ROC,CMA,MHA,LSM,RD,SMD,ACMA,GTA,SIEF,AE,CM,SC,PD,PE,SERO,SU,FS,ENROL,RETCOMP,LB1,VS,Codelists,Subjectlists;0;N/A;N/A;SDTM.XPT;0;0;0;0,1,2,3,4,5,6,7,8,9,10,11,6000,8000;ScreeningVisit,Visit01,Visit02,Visit03,Visit04,Visit05,Visit06,Visit07,Visit08,FollowUpVisit01,FollowUpVisit02,GeneralForms,UnScheduled Visits,Followup Visit";
                //VSSecNm

                DatabaseExportSAS.WriteToLogFile("","Start of ProcessSingleMessage");
                strMessage = strMessage.Replace("1800;EXPORT;", "");
                string[] arrMessageBody = strMessage.Split(';');
                string strLoginID = arrMessageBody[0];
                string strTrialName = arrMessageBody[1];//"SDTM2";//  
                string strSectionIds =arrMessageBody[2]; //"1";//     //      "4";//    "13";// "1";// "1"; //
                string strSectionNames = arrMessageBody[3]; //"Sec1";   ;// "HISTORY2";//   "VSSecNm";// "DEMOGRAPHY";// "DIAGNOSIS";// 
                string strFormatType = arrMessageBody[4];
                string strSiteIDs = arrMessageBody[5];
                string strSubjectIDs = arrMessageBody[6];
                string strFileType = arrMessageBody[7].ToUpper(); //SDTM.xpt
                //bool blnSplitSreMre = false;
                //bool blnCompressFlag = false;
                bool blnSplitSreMre = arrMessageBody[8] == "1" ? true : false;
                bool blnCompressFlag = arrMessageBody[9] == "1" ? true : false;
                string strCodelistType = "";// arrMessageBody[10];
                string lstrVisitIds = "";// arrMessageBody[11];
                string lstrVisitNames = "";// arrMessageBody[12];

                //LOGINID;TRIALNAME;SECTIONIDS;SECTIONNAMES;FORMATTYPE;SITEIDS;SUBJECTIDS;FILETYPE;SPLITMRESRE;COMPRESS
                //1800;EXPORT;prab1;TRIAL3;1;DEMOGRAPHY;0;N/A;N/A;xls;0;0
                if (strFileType == "SAS")
                    strFileType = "XPT";

                if (strFileType == "CDISC")
                    strFileType = "XML";

               //strFileType = "SDTM.XPT"; //0000
                //strFileType = "SDTM.XLS"; //0000

                DatabaseExportCommon objDBExportCommon = new DatabaseExportCommon();
                DataSet dtSet1 = new DataSet();
                DataSet dtSet2 = new DataSet();
                bool status = objDBExportCommon.ExportDataToFile(strTrialName, strLoginID, strSiteIDs, strSubjectIDs, strFormatType, strSectionIds, strSectionNames, blnSplitSreMre, blnCompressFlag, strFileType, strCodelistType, lstrVisitIds, lstrVisitNames);
                DatabaseExportSAS.WriteToLogFile("", "ProcessSingleMessage - After Calling mf_Export taToFile");
                //if (status == true)
                 //   LogNonCRFMessage(strTrialName, strSiteIDs, strSubjectIDs, strSectionNames, strLoginID, strFormatType);

                return status;
            }
            catch (Exception excp)
            {
                DatabaseExportSAS.WriteToLogFile("", "ProcessSingleMessage - Error - Inside Catch Block 2");
                DatabaseExportSAS.WriteToLogFile("", excp.ToString());
            }
            return false;
        }

        static void Main(string[] args)
        {
             Dictionary<string, int> dicVals = new Dictionary<string, int>();
            int iVal = 0;

            if (dicVals.TryGetValue("3333", out iVal) == false)
                dicVals.Add("3333", dicVals.Count);

            if (dicVals.TryGetValue("0000", out iVal) == false)
                dicVals.Add("0000", dicVals.Count);

            if (dicVals.TryGetValue("1111", out iVal) == false)
                dicVals.Add("1111", dicVals.Count);

            if (dicVals.TryGetValue("2222", out iVal) == false)
                dicVals.Add("2222", dicVals.Count);

            string strVal = dicVals.ElementAt(0).Key;
            strVal = dicVals.ElementAt(2).Key; 

            List<string> lst = new List<string>();
            lst.Add("44");
            lst.Add("33");
            lst.Add("22");
            lst.Add("11");
            lst.Add("00");
            strVal = lst[3];
            int idx = lst.IndexOf("2552");
            
            //foreach(var v in dicVals)
            //    v.
            ProcessSingleMessage();
        }
    }
}
