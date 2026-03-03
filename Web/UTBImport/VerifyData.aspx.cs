/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTBImport
File Name : VerifyData.aspx.cs
Type : Business Object 
Description : This class is used to Verify the Import Map Details matching with the Flat file.
Author : Balamurugan Velu
Copyright : Trianz
Current Version : 0.00
Created on : 10-Oct-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;
using Acceliant;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.UTBImport
{
    public partial class VerifyData : System.Web.UI.Page
    {
        private string strTrialName = string.Empty;
        private string strLoginID = string.Empty;
        private long m_lVersionId = -1;
        private long m_lImportJobID = -1;

        string strFormFlow = string.Empty;
        
        private StringHelper objStr = new StringHelper();
        private ImportHelper objImp = null;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                #region Requested string strings got from UTB
                
                strTrialName = Request["TRIALNAME"];
                strLoginID = Request["LOGINID"];
                
                long l_lSitePos = long.Parse(Request["SITEID"]);
                long l_lSubjectPos = long.Parse(Request["SUBJECTCOL"]);
                long l_lVisitID = long.Parse(Request["VISITCOL"]);
                long l_lSectionID = long.Parse(Request["SECTIONCOL"]);

                string strSectionName = Request["SECTIONNAME"];
                string strFileName = Request["FILENAME"];
                string strToken = Request["TOKEN"];
                string strMultiVisitMap = Request["MULTIVISITMAP"];

                string strIsMR = Request["IsMR"];
                long l_lMRRowPos = long.Parse(Request["MRROW"]);
                string strHeaderName = Request["TXTHEADERSECTIONAME"];
                strFormFlow = Request["TXTFORMFLOWAPPLICABLE"];
                #endregion

                objImp = new ImportHelper(strTrialName, strLoginID);

                string strImportMapPath = string.Empty;
                objImp.GetImportMapPath(strTrialName, ref strImportMapPath);
                string strFilePath = strImportMapPath + "\\" + strFileName.ToString();
                m_lVersionId = Convert.ToInt64(objStr.GetSubstrBWChars(strFileName, "", "_"));
                m_lImportJobID = Convert.ToInt64(objStr.GetSubstrBWChars(strFileName, "_", "_"));

                bool l_bMultiVisit = false;
                //End of File IO Related
                long lVisitIndex = -1;
                if (strMultiVisitMap != "")
                {
                    l_bMultiVisit = true;
                    string strVisitIndex = objStr.GetSubStrByToken(ref strMultiVisitMap, ";");
                    if (strVisitIndex != "")
                        lVisitIndex = Convert.ToInt64(strVisitIndex);
                }

                SortedList<string, int> sortedMultiVisit = new SortedList<string, int>();
                bool l_bMulti = objStr.PairSortedList(ref sortedMultiVisit, strMultiVisitMap, ";");
                long l_lLineCount = 0;

                string strResponse = "";
                #region Parsing the Flat File got from UTB
                foreach (string line in File.ReadAllLines(strFilePath))
                {
                    string strFollowupVisit = string.Empty;
                    long TempColIndex = 0;
                    int l_FileIndex;
                    int l_lRowIndex = 0;
                    long l_lColValueCount = 0;
                    if (l_bMultiVisit)
                        TempColIndex++;

                    string l_strSecIDValue     = string.Empty;
                    string l_strSubIDValue     = string.Empty;
                    string l_strVisitIDValue      = string.Empty;
                    string l_strSiteNameValue    = string.Empty;
                    string l_strRowIDValue   = string.Empty;

                    if (l_lMRRowPos != -1)
                    {
                        TempColIndex++;
                        l_strRowIDValue = l_lMRRowPos.ToString();
                    }

                    l_strSecIDValue = l_lSectionID.ToString();
                    l_strVisitIDValue = l_lVisitID.ToString();
                    l_lLineCount++;
                    string l_strFileHeader = line;
                    while (true)
                    {
                        if (l_strFileHeader.CompareTo("") == 0)
                            break;
                        string l_strRestOfLine, strFlatFileValue;
                        //to find delimiter index
                        l_FileIndex = l_strFileHeader.IndexOf(strToken);
                        if (l_FileIndex != -1)
                        {
                            strFlatFileValue = l_strFileHeader.Substring(0, l_FileIndex).Trim();
                            l_strRestOfLine = l_strFileHeader.Substring(l_FileIndex + 1);
                        }
                        else//for last column in file
                        {
                            strFlatFileValue = l_strFileHeader.Trim();
                            l_strRestOfLine = "";
                        }
                        if (l_lRowIndex == l_lSitePos)
                        {
                            l_strSiteNameValue = strFlatFileValue;
                            l_lColValueCount++;
                        }
                        //for subject
                        if (l_lRowIndex == l_lSubjectPos)
                        {
                            l_strSubIDValue = strFlatFileValue;
                            l_lColValueCount++;
                        }
                        //for mr row id
                        if (l_lRowIndex == l_lMRRowPos)
                        {
                            l_strRowIDValue = strFlatFileValue;
                            l_lColValueCount++;
                        }

                        //for Multi Visit
                        if (l_bMultiVisit)
                        {
                            if (l_lRowIndex == lVisitIndex)
                            {
                                //TempColIndex = 1;
                                int lVisitId = 0;
                                bool bFind = sortedMultiVisit.ContainsKey(strFlatFileValue);
                                if (bFind)
                                {
                                    sortedMultiVisit.TryGetValue(strFlatFileValue, out lVisitId);
                                    l_strVisitIDValue = lVisitId.ToString();
                                }
                                else
                                {
                                    strFollowupVisit = strFlatFileValue;
                                }
                                l_lColValueCount++;
                            }
                        }

                        if (l_lColValueCount == 2 + TempColIndex)
                        {
                            string strErrorMsg = string.Empty;
                            bool bVerifyRes = VerifyImport(l_strSiteNameValue, l_strSubIDValue, l_strVisitIDValue, strFollowupVisit, l_strSecIDValue, strSectionName, strIsMR, l_strRowIDValue, strHeaderName, ref strErrorMsg);
                            strResponse += strErrorMsg + ";";
                            break;
                        }
                        l_strFileHeader = l_strRestOfLine;
                        l_lRowIndex++;
                    }   //End of While Loop
                }
                #endregion
                Response.Write(strResponse + "ZYX");
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogMessage(strTrialName, exPageLoad.Message.ToString());
                Response.Write(strTrialName + "-" + exPageLoad.Message.ToString() + ";" + "ZYX");
            }
        }

        /*
        ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name    : VerifyImport
        Description      : This method used to Verify the Importing Flat File Content
        Author           : Balamurugan Velu
        Arguments        : pstrSite, pstrSub, pstrVisitID, pstrFollowupVisit, pstrSecID, pstrSectionName, strIsMR, strRowID, pstrHeaderName, pstrCheckMessage
        Returns          : bool
        ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        private bool VerifyImport(string pstrSite, string pstrSub, string pstrVisitID, string pstrFollowupVisit, string pstrSecID, string pstrSectionName, string strIsMR,string strRowID, string pstrHeaderName, ref string pstrCheckMessage)
        {
            string strSiteIDValue = string.Empty;
            string strCRFObjectIDValue = "";
            string strSiteTypeValue = "";
            string strError = "";
            long l_lRowID = -1;

            SectionManagement objSecMgmt = new SectionManagement();
            if(strIsMR == "YES")
                l_lRowID = Convert.ToInt64(strRowID);

            #region Site Validation
            //Verify the Given Site is deleted, closed, or Site Enrollment is closed.
            DataRow drSite = objImp.GetSiteDetails(pstrSite,ref strError);
            if (drSite == null)
            {
                pstrCheckMessage = strError.ToString();
                return false;
            }

            string strSiteCRFVersion = drSite["SITECRFVERSION"].ToString();
            if (strSiteCRFVersion == null || strSiteCRFVersion == "")
            {
                pstrCheckMessage = "Site is not Configured";
                return false;
            }

            string strSiteIdentifier = drSite["SITEIDENTIFIER"].ToString();
            string strSiteStatus = drSite["STATUS"].ToString();
            if (strSiteStatus == "Y")
                pstrCheckMessage = "Site is deleted";
            else if (strSiteStatus == "C")
                pstrCheckMessage = "Site is closed";
            else if (strSiteStatus == "E")
                pstrCheckMessage = "Site enrollment is closed";
            
            if (pstrCheckMessage != "")
            {
                return false;
            }
            #endregion

            //No Site Validation Error, go with Subjects
            strSiteIDValue = drSite["SITEID"].ToString();
            strSiteTypeValue = drSite["SITETYPE"].ToString();
            
            #region Subject Validation
            //Verify the Given Subject is deleted, locked, disqualified or signed.
            DataRow drSubject = objImp.GetSubjectDetails(strSiteIDValue, pstrSub,strFormFlow, ref strError);
            if (drSubject == null)
            {
                pstrCheckMessage = strError.ToString();
                return false;
            }
            string strSubStatus = drSubject["STATUS"].ToString();
            string strLockStatus = drSubject["LOCKSTATUS"].ToString();
            string strESigStatus = drSubject["ESIGSTATUS"].ToString();
            if (strSubStatus == "H")
                pstrCheckMessage = "Subject is deleted";
            else if (strLockStatus == "L")
                pstrCheckMessage = "Subject is locked";
            else if (strLockStatus == "T")
                pstrCheckMessage = "Subject is disqualified";
            else if (strESigStatus == "SD")
                pstrCheckMessage = "Subject is signed";

            if (pstrCheckMessage != "")
            {
                return false;
            }
            #endregion

            //No Validation Error on Subject, go with Visit Validation
            strCRFObjectIDValue = drSubject["CRFOBJECTID"].ToString();

            #region Visit Validation
            //Verify if it is folllowup Visit, Get Visit ID from Follow up Visit Name
            if (pstrFollowupVisit != "")
            {
                objImp.GetFollowupVisitID(strCRFObjectIDValue, pstrFollowupVisit, ref pstrVisitID);
            }

            if (pstrVisitID == "")
            {
                pstrCheckMessage = "Visit does not exist";
                return false;
            }

            //Verify the Visit Locked or Cancelled
            DataRow drVisit = objImp.GetVisitDetails(strCRFObjectIDValue, pstrVisitID, ref strError);
            string strVisitStatus = drSubject["STATUS"].ToString();
            string strVisitLock = drSubject["LOCKSTATUS"].ToString();
            if (strVisitStatus == "A")
                pstrCheckMessage = "Visit is cancelled";
            else if (strVisitLock == "L")
                pstrCheckMessage = "Visit is locked";
            else if (strVisitLock == "H")
                pstrCheckMessage = "Visit is deleted";

            if (pstrCheckMessage != "")
            {
                return false;
            }
            #endregion

            //Visit Validation also success, go with Section Level Validation,
            //Verify Import section
            string MR_TABLENAME = "";

            bool bMultiRec = false;
            if (strIsMR.ToUpper() == "YES")
            {
                bMultiRec = true;
            }
            if (bMultiRec == true)
            {
                string MR_TABLEID = "";
                objSecMgmt.GetMRTableNameAndID(strTrialName, pstrSecID, m_lVersionId.ToString(), ref MR_TABLENAME, ref MR_TABLEID);
                if (objImp.CheckMRRowCount(MR_TABLENAME, strCRFObjectIDValue))
                {
                    pstrCheckMessage = "MR Rows cannot exceed more than 1000." + ";";
                    return false;
                }
                //MR_TABLENAME = "CRF_" + pstrMRFieldName.Trim();
            }


            string strSectionStatus = "";
            long numSiteID = 0;
            numSiteID = long.Parse(strSiteIDValue);

            //Section Validation
            if (l_lRowID == -1 || l_lRowID == 0)
            {
                //For SRE Verification
                string strRetImport = objImp.VerifyImportSection(strSiteTypeValue, strCRFObjectIDValue, pstrVisitID, pstrSecID, pstrSectionName, pstrHeaderName, strFormFlow, ref strSectionStatus);
                if (strRetImport == "SUCCESS")
                {
                    pstrCheckMessage = strSectionStatus.Trim();
                    return true;
                }
                else
                {
                    pstrCheckMessage = strSectionStatus.Trim();
                    return false;
                }
            }
            else
            {
                //For MRE Section Verification
                string strRetImport = objImp.VerifyImportSection(strSiteTypeValue, strCRFObjectIDValue, pstrVisitID, pstrSecID, pstrSectionName, pstrHeaderName, strFormFlow, ref strSectionStatus);
                if (strRetImport == "SUCCESS")
                {
                    pstrCheckMessage = strSectionStatus.Trim();
                    if (strIsMR.ToUpper() == "YES")
                    {
                        //MR_TABLENAME = "CRF_" + pstrSectionName.Trim();
                        string strRowIDStatus = "";
                        string strReturnMsg = objImp.GetRowIDStatus(MR_TABLENAME, numSiteID.ToString(), strCRFObjectIDValue, pstrVisitID, pstrSecID, strRowID, ref strRowIDStatus);
                        if (strReturnMsg == "SUCCESS")
                        {
                            if (l_lRowID != -1)
                            {
                                if (strSectionStatus == "Data does not exist for section" ||
                                    strSectionStatus == "Data exist for section")
                                {
                                    strSectionStatus = "#" + strRowIDStatus;
                                    pstrCheckMessage = strSectionStatus;
                                }
                            }
                            else
                            {
                                strSectionStatus = "#" + strRowIDStatus;
                                pstrCheckMessage = strSectionStatus;
                            }
                            return true;
                        }
                        else
                        {
                            pstrCheckMessage = strSectionStatus;
                            return false;
                        }
                    }
                }
                else
                {
                    pstrCheckMessage = strSectionStatus;
                    return false;
                }
                
            }
            return true;
            //End of Verify Import section
        }
    }
}
