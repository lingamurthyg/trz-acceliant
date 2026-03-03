/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTBImport
File Name : SubmitData.aspx.cs
Type : Business Object 
Description : This class is used Process the Flat file from Import and Submitting into Acceliant.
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
using Acceliant.EventHandler;

namespace Acceliant.UTBImport
{
    public partial class SubmitData : System.Web.UI.Page
    {
        private string strTrialName = string.Empty;
        private string strLoginID = string.Empty;

        private string strSiteIDValue = string.Empty;
        private string strSiteTypeValue = string.Empty;

        private string strSectionName = string.Empty;
        private string strIsMR = string.Empty; //string strIsMR = "Yes";
        private string strMRTableName = string.Empty;
        private string strMRFieldName = string.Empty;
        string strFormFlow = string.Empty;

        private long m_lVersionId = -1;
        private long m_lImportJobID = -1;
        private string m_strError = string.Empty;

        private bool m_bSubmit = true;
        private long dateStatus = 0;
        private string rowlabel = string.Empty;
        private long ColId = -1;
        private string m_strHeaderFields = string.Empty;
        private long lineNumber = -1;
        
        private StringHelper objStr = new StringHelper();
        private SubmitHelper objSubmit = null;
        private ImportHelper objImp = null;

        List<string> lstEventCheck = new List<string>();
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                #region Requested string strings got from UTB
                strTrialName = Request["TRIALNAME"];
                strLoginID = Request["LOGINID"];

                long l_lSitePos = long.Parse(Request["SITECOL"]);
                long l_lSubjectPos = long.Parse(Request["SUBJECTCOL"]);
                long VisitCol = long.Parse(Request["VISITCOL"]);
                long l_lSectionIDValue = long.Parse(Request["SECTIONCOL"]);
                strSectionName = Request["SECTIONNAME"];

                string strMultiVisitMap = Request["MULTIVISITMAP"];
                string strFileName = Request["FILENAME"];
                string strToken = Request["TOKEN"];

                strIsMR = Request["IsMR"];
                long l_lMRRowPos = long.Parse(Request["MRROW"]);
                string strMapFields = Request["MAPFIELDS"];
                string strMRMapDetails = Request["MRMAPFIELDS"];
                string strHeaderName = Request["TXTHEADERSECTIONAME"];
                strFormFlow = Request["TXTFORMFLOWAPPLICABLE"];

                long l_lScreeningDateCol = long.Parse(Request["SCREENINGCOL"]);
                long l_lInitialCol = long.Parse(Request["INITIALSCOL"]);
                #endregion

                objSubmit = new SubmitHelper(strTrialName, strLoginID);
                objImp = new ImportHelper(strTrialName, strLoginID);

                string strImportMapPath = string.Empty;
                objImp.GetImportMapPath(strTrialName, ref strImportMapPath);
                string strFilePath = strImportMapPath + "\\" + strFileName.ToString();
                m_lVersionId = Convert.ToInt64(objStr.GetSubstrBWChars(strFileName, "", "_"));
                m_lImportJobID = Convert.ToInt64(objStr.GetSubstrBWChars(strFileName, "_", "_"));
                
                //Requested thro UTB 

                int l_lLineCount = 0;
                int Counter = 0;

                //File IO Related
                string l_SubmitFile = string.Empty;
                string l_SubmitFile_Failed = string.Empty;

                string strVerifyLogDataRow = string.Empty;
                string strVerifyFile = strFilePath.Replace("Load", "VerifyLog");
                string[] arrVerifyLogDataRow = File.ReadAllLines(strVerifyFile);

                string strVerifyErrFile = strFilePath.Replace("Load", "VerifyLog_FAILED");
                string[] arrVerifyLogDataRow_FAILED = File.ReadAllLines(strVerifyErrFile);
                string strVerifyLogDataRow_FAILED = string.Empty;
                int nRowIndex_FAILED = -1;
                int nRowIndex = -1;
                //End of File IO Related

                Dictionary<int, string> dicVerifyLog = new Dictionary<int, string>();
                foreach (string strVerifyLog in arrVerifyLogDataRow)
                {
                    nRowIndex = GetDataRowIndexFromString(strVerifyLog);
                    dicVerifyLog.Add(nRowIndex, strVerifyLog);
                }

                Dictionary<int, string> dicVerifyLogFail = new Dictionary<int, string>();
                foreach (string strVerifyLogFail in arrVerifyLogDataRow_FAILED)
                {
                    nRowIndex_FAILED = GetDataRowIndexFromString(strVerifyLogFail);
                    dicVerifyLogFail.Add(nRowIndex_FAILED, strVerifyLogFail);
                }

                long l_lFieldCount = -1;
                bool l_bMultiVisit = false;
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

                string l_strFileHeader = "";
                SortedList<int, string> sortedMapFields = new SortedList<int, string>();
                SortedList<int, string> sortedMRMap = new SortedList<int, string>();

                string strMapName = objStr.GetSubStrByToken(ref strMapFields, ";");
                
                bool bMapFieldsSuccess = objStr.PairSortedList(ref sortedMapFields, strMapFields, ";");
                bool bMRMapSuccess = objStr.PairSortedList(ref sortedMRMap, strMRMapDetails, ";");

                long l_lHeaderCount = 0;
                foreach (int key in sortedMapFields.Keys)
                {
                    if (sortedMapFields[key].Contains("#2") == true)
                        l_lHeaderCount++;
                }

                long l_lSREFieldCount = objImp.GetSRECountForSection(l_lSectionIDValue, m_lVersionId);
                bool IsPureMREWithPaper = false;
                if (l_lHeaderCount != 0 && l_lSREFieldCount == 0)
                    IsPureMREWithPaper = true;
                if (sortedMRMap.Count != 0)
                        l_lFieldCount = sortedMRMap.Count + l_lHeaderCount;
                else
                        l_lFieldCount = sortedMapFields.Count;

                //Added Dictionaries for getting DB Data only one time and matching by looking up.
                Dictionary<long, string> dictFldDataType = new Dictionary<long, string>();
                Dictionary<long, string> dictFldCodeListName = new Dictionary<long, string>();
                Dictionary<long, long> dictFldLength = new Dictionary<long, long>();
                Dictionary<long, long> dictDateFormat = new Dictionary<long, long>();

                Dictionary<long, string> dictFldDataTypeMRE = new Dictionary<long, string>();
                Dictionary<long, string> dictFldCtrlTypeMRE = new Dictionary<long, string>();
                Dictionary<long, string> dictFldCodeListNameMRE = new Dictionary<long, string>();
                Dictionary<long, long> dictFldLengthMRE = new Dictionary<long, long>();
                Dictionary<long, long> dictDateFormatMRE = new Dictionary<long, long>();
                bool bSRESet = false; 
            
                #region Parsing the Flat File got from UTB
                foreach (string line in File.ReadAllLines(strFilePath))
                {
                    string strFollowupVisit = string.Empty;
                    l_lLineCount++;

                    if (dicVerifyLog.TryGetValue(l_lLineCount, out strVerifyLogDataRow)==false)
                    {
                        if (dicVerifyLogFail.TryGetValue(l_lLineCount, out strVerifyLogDataRow_FAILED))
                        {
                            l_SubmitFile_Failed += strVerifyLogDataRow_FAILED + ";\n";
                            continue; // PARSE THE NEXT LINE
                        }
                        else
                        {
                            continue; // VerifyLog and VerifyLogFailed both not having the data for this row. PARSE THE NEXT LINE, 
                        }
                    }

                    Counter++;

                    int l_FileIndex = 0;

                    string l_strTemp = "";
                    string l_strFieldNames = "";
                    m_strError = "Data errors found ";
                    m_strHeaderFields = "";
                    int l_lRowIndex = 0;
                    long l_lColValueCount = 0;
                    long count = 0;

                    string l_strSite = "";
                    string l_strSub = "";
                    string l_strVi = VisitCol.ToString();

                    string l_strMRRowID = "";
                    string l_strInitials = "";
                    string l_strScreeningDate = "";

                    long l_TempFieldCount = 0;
                    if (l_lInitialCol != -1 && l_lScreeningDateCol != -1)
                    {
                        l_TempFieldCount = 4;
                    }
                    else
                    {
                        l_TempFieldCount = 2;
                    }

                    if (l_lMRRowPos != -1)
                        l_TempFieldCount++;
                    if (l_bMultiVisit)
                        l_TempFieldCount++;

                    l_strFileHeader = line.ToString();  //Assigning for processing l_strFileHeader

                    while (true)
                    {
                        int checkBoxValue = 0;
                        string l_strRest = "";
                        string str = "";
                        //Iterating thro Row and parse the details and compare them with Map Details got.
                        if (l_strFileHeader == "")
                            break;

                        //to find delimiter index
                        l_FileIndex = l_strFileHeader.IndexOf(strToken);
                        if (l_FileIndex != -1)
                        {
                            str = l_strFileHeader.Substring(0, l_FileIndex).Trim();
                            l_strRest = l_strFileHeader.Substring(l_FileIndex + 1);
                            if (ColId == count)
                            {
                                rowlabel = "$/$ROW_LABEL#/@" + str;
                            }
                        }
                        else//for last column in file
                        {
                            str = l_strFileHeader.Trim();
                            l_strRest = "";
                        }

                        //checking column id
                        string strMappedRow = "";
                        long l_lHeader = -1;
                        #region SRE Validation
                        bool bGetvalue = sortedMapFields.TryGetValue(l_lRowIndex, out strMappedRow);
                        if (bGetvalue)
                        {
                            string strError = "";
                            //string strMapFields = "HistExistLessColumn;2#MRETABLE1#1;";
                            string strFieldName = objStr.GetSubStrByToken(ref strMappedRow, "#");
                            l_lHeader = Convert.ToInt64(strMappedRow);

                            string l_strFldDataType = "";
                            string fldCodelist1 = "";

                            if (Counter == 1)
                            {
                                objSubmit.CheckDataType(strFieldName, l_lSectionIDValue, ref l_strFldDataType, ref fldCodelist1, ref strError);
                                dictFldDataType.Add(l_lRowIndex, l_strFldDataType);
                                if (l_strFldDataType == "M")
                                {
                                    fldCodelist1 = "None";
                                }
                                dictFldCodeListName.Add(l_lRowIndex, fldCodelist1);
                            }
                            else
                            {
                                dictFldDataType.TryGetValue(l_lRowIndex, out l_strFldDataType);
                                dictFldCodeListName.TryGetValue(l_lRowIndex, out fldCodelist1);
                            }

                            string codeName1 = "";
                            long codeValue1 = -1;
                            if (!(fldCodelist1 == "None" || fldCodelist1 == ""))
                            {
                                if (str == "")
                                    codeValue1 = -1;
                                else
                                {
                                    codeValue1 = Convert.ToInt16(str);
                                    objSubmit.GetCodeName(fldCodelist1, codeValue1, ref codeName1, ref strError);
                                    if (codeName1 == "")
                                    {
                                        m_strError = m_strError + "- Wrong code value entered";
                                    }
                                }
                            }

                            long l_lFldLength1 = -1;
                            if (Counter == 1)
                            {
                                objSubmit.GetFieldLength(strFieldName, l_lSectionIDValue, ref l_lFldLength1, ref strError);
                                dictFldLength.Add(l_lRowIndex, l_lFldLength1);
                            }
                            else
                            {
                                dictFldLength.TryGetValue(l_lRowIndex, out l_lFldLength1);
                            }

                            //Code for Text Validaton - bvelu
                            bool bFieldValidate = false;
                            bFieldValidate = IsFieldLengthValidate(l_strFldDataType, ref str, l_lFldLength1);
                            if (bFieldValidate == false)
                            {
                                string strFldSize = "Field Data exceeds the allowed field length in row - " + l_lLineCount.ToString();
                                m_strError = m_strError + "- Field data exceeds length";
                                dateStatus = 1; //Setting as Invalid Time Format
                            }
                            //Code for Text Validation Ends Above - bvelu

                            //Code done for Time validation - bvelu
                            bool bTimeValidation = false;
                            bTimeValidation = IsTimeValidate(l_strFldDataType, ref str);
                            if (bTimeValidation == false)
                            {
                                m_strError = m_strError + "- Invalid time data";
                                dateStatus = 1; //Setting as Invalid Time Format
                            }
                            //Code for Time Validation Ends Above - bvelu

                            //Code for Date Validation - bvelu
                            bool bDateValidation = false;
                            bDateValidation = IsDateValidate(l_strFldDataType, Counter, ref dictDateFormat, l_lRowIndex, l_lLineCount, ref str);
                            if (bDateValidation == false)
                            {
                                string dateValid = "For MR - Invalid Date Format in row %d " + l_lLineCount.ToString();
                                m_strError = m_strError + "- Invalid date format";
                                dateStatus = 1;
                            }
                            //Code for Date Validation Ends Above - bvelu

                            if (l_strFldDataType != "M")
                            {
                                if (l_lHeader != 2)
                                    l_strFieldNames += strFieldName + "#/@" + str + "$/$";
                                else
                                    m_strHeaderFields += strFieldName + "#/@" + str + "$/$";
                                l_lColValueCount++;
                                bSRESet = true;
                            }
                        }
                        #endregion

                        //MRE Validation - bvelu
                        /*Code for MR fields import starts here...............*/
                        string strMRMap = "";
                        #region MRE Validation
                        bool bGetMRvalue = sortedMRMap.TryGetValue(l_lRowIndex, out strMRMap);
                        long lHeader = -1;
                        if (bGetMRvalue)
                        {
                            strMRFieldName = objStr.GetSubStrByToken(ref strMRMap, "#").Trim();
                            strMRTableName = strMRFieldName;
                            lHeader = Convert.ToInt64(objStr.GetSubStrByToken(ref strMRMap, "#"));
                            string m_strCol = objStr.GetSubStrByToken(ref strMRMap, "#");
                            long lRowID = Convert.ToInt64(strMRMap);

                            string mrType = "";
                            //string strHAH = "#@#";
                            //string strDSD = "$/$";
                            int index = l_strFieldNames.IndexOf(strMRFieldName);
                            string fldname = m_strCol.ToString().Trim();

                            string fldCtrlType = "";
                            long l_lMRFldLength = -1;
                            string fldDataType = "";
                            string MRdataType = "";
                            string fldCodeListNameMR = "";
                            string fldCodelistTemp = "";
                            string strError = "";
                            if (Counter == 1)
                            {
                                DataRow drMrColumnDet = objSubmit.GetMRTableColumnDetails(fldname, l_lSectionIDValue, m_lVersionId.ToString(), ref strError);
                                if (drMrColumnDet == null)
                                {
                                    return;
                                }

                                fldCtrlType = drMrColumnDet["COLUMNDATATYPE"].ToString();
                                l_lMRFldLength = Convert.ToInt64(drMrColumnDet["COLUMNMAXLENGTH"]);
                                fldDataType = drMrColumnDet["COLUMNFIELDDATATYPE"].ToString();
                                fldCodeListNameMR = drMrColumnDet["COLUMNCODELISTNAME"].ToString();

                                dictFldCtrlTypeMRE.Add(l_lRowIndex, fldCtrlType);
                                dictFldLengthMRE.Add(l_lRowIndex, l_lMRFldLength);
                                dictFldDataTypeMRE.Add(l_lRowIndex, fldDataType);
                                dictFldCodeListNameMRE.Add(l_lRowIndex, fldCodeListNameMR);
                                fldCodelistTemp = fldCodeListNameMR;
                            }
                            else
                            {
                                dictFldCtrlTypeMRE.TryGetValue(l_lRowIndex, out fldCtrlType);
                                dictFldLengthMRE.TryGetValue(l_lRowIndex, out l_lMRFldLength);
                                dictFldDataTypeMRE.TryGetValue(l_lRowIndex, out MRdataType);
                                fldDataType = MRdataType;

                                dictFldCodeListNameMRE.TryGetValue(l_lRowIndex, out fldCodeListNameMR);
                                fldCodelistTemp = fldCodeListNameMR;
                            }

                            mrType = fldDataType;
                            if (mrType.CompareTo("") == 0)
                            {
                                //believe it should never hit here.
                                mrType = "T";
                            }

                            bool bFieldValidationForMR = false;
                            bFieldValidationForMR = IsFieldLengthValidate(fldDataType, ref str, l_lMRFldLength);
                            if (bFieldValidationForMR == false)
                            {
                                m_strError = m_strError + "- Field Data Exceeds the Data Length in MR Field";
                                dateStatus = 1;
                            }

                            //Code for MR - Time field validation.......
                            bool bTimeValidationForMR = false;
                            bTimeValidationForMR = IsTimeValidate(fldDataType, ref str);
                            if (bTimeValidationForMR == false)
                            {
                                m_strError = m_strError + "- Invalid time data in MR Field";
                                dateStatus = 1; //Setting as Invalid Time Format
                            }
                            //Code for MR - Time validation ends here

                            // Code for MR- Date validation
                            bool bDateValidationForMR = false;
                            bDateValidationForMR = IsDateValidate(fldDataType, Counter, ref dictDateFormatMRE, l_lRowIndex, l_lLineCount, ref str);
                            if (bDateValidationForMR == false)
                            {
                                string dateValid = "For MR - Invalid Date Format in row %d " + l_lLineCount.ToString();
                                m_strError = m_strError + "- Invalid date format in MR";
                                dateStatus = 1;
                            }
                            //Code for MR - Date validation ends here

                            string code = "";
                            string codeNameMR = "";
                            long codeValueMR = -1;

                            /*Code for Codelist validation in MR Combo Box
                            */
                            if ((fldCodelistTemp != "None") && (fldCodelistTemp == "ComboBox" || fldCodelistTemp == "ListBox" || fldCodelistTemp == "Radio" || fldCodelistTemp == "Check"))
                            {
                                if (str.CompareTo("") == 0)
                                {
                                    codeValueMR = -1;
                                    code = " ";
                                }
                                else
                                {
                                    codeValueMR = Convert.ToInt64(str);
                                    objSubmit.GetCodeName(fldCodelistTemp, codeValueMR, ref codeNameMR, ref strError);
                                    if (codeNameMR == "")
                                    {
                                        m_strError = m_strError + "- Wrong code value entered";
                                    }
                                    code = codeNameMR;
                                    //hr = ko->m_pIFlowChart->mf_GetCodeName(m_lVersionId, fldCodeListName, codeValue, &codeNameMR);
                                }

                                str = code;
                                if (fldCodelistTemp == "Check")
                                {
                                    checkBoxValue = 1;
                                }
                                else
                                {
                                    checkBoxValue = 0;
                                }
                            }
                            /*Code for Codelist validation ends here*/

                            if (index == -1)
                            {
                                if (checkBoxValue == 1)
                                {
                                    l_strFieldNames += strMRFieldName + "#@#" + "$/$" + str + "#/@" + str + "#/#";
                                }
                                else
                                {
                                    l_strFieldNames += strMRFieldName + "#@#" + "$/$" + m_strCol + "#/@" + str + "#/#";
                                }
                            }
                            else
                            {
                                if (checkBoxValue == 1)
                                {
                                    m_strCol = str;
                                }
                                int index1 = l_strFieldNames.IndexOf("#/#", index);

                                //Issue with Import for MRE checkboxes - START
                                //As the Field Name and Label for Check box group items can be different,
                                //Retrieve the "Field Name" for this "Field Label" from "MRFIELDCODELISTMAP" table
                                string strFldName = "";
                                string strFldLabel = m_strCol;
                                //ko->m_pIFormsDesigner->GetChkFldNameForLabelForMRECBG(m_lVersionId, l_lSectionID, strFldLabel, &strFldName); //DWBDCom_000
                                if (strFldLabel.CompareTo("") != 0)
                                {
                                    strMRFieldName = strFldLabel;
                                }
                                l_strTemp = "$/$" + strMRFieldName + "#/@" + str + "#/#";

                                string strTemp = objStr.GetSubStrByToken(ref l_strFieldNames, "#/#");
                                l_strFieldNames = strTemp;
                                l_strFieldNames = l_strFieldNames.Insert(index1, l_strTemp);
                            }
                            if (bSRESet != true)
                            {
                                l_lColValueCount++;
                            }
                            else
                            {
                                bSRESet = false;
                            }
                        }
                        #endregion

                        //for multi visit
                        if (l_bMultiVisit)
                        {
                            string l_strCheckMessage = "Row does not have mapped visit";
                        }

                        if (l_bMultiVisit)
                        {
                            if (l_lRowIndex == lVisitIndex)
                            {
                                int lVisitId = 0;
                                bool bFind = sortedMultiVisit.ContainsKey(str);
                                if (bFind)
                                {
                                    sortedMultiVisit.TryGetValue(str, out lVisitId);
                                    l_strVi = lVisitId.ToString();
                                }
                                else
                                {
                                    strFollowupVisit = str;
                                }

                                l_lColValueCount++;
                            }
                        }
                        //End of Multi Visit

                        //for site
                        if (l_lRowIndex == l_lSitePos)
                        {
                            l_strSite = str.ToString();
                            l_lColValueCount++;
                        }

                        //for subject
                        if (l_lRowIndex == l_lSubjectPos)
                        {
                            l_strSub = str.ToString();
                            l_lColValueCount++;
                        }
                        //mr row id
                        if (l_lRowIndex == l_lMRRowPos)
                        {
                            l_strMRRowID = str;
                            l_lColValueCount++;

                            //Add one more Column Count for Pure MRE
                            if(IsPureMREWithPaper == true)
                                l_lColValueCount++;
                        }
                        //For Initial Column
                        if (l_lInitialCol != -1)
                        {
                            if (l_lRowIndex == l_lInitialCol)
                            {
                                l_strInitials = str;
                                l_lColValueCount++;
                            }
                        }
                        //For Screening Date Column
                        if (l_lScreeningDateCol != -1)
                        {
                            if (l_lRowIndex == l_lScreeningDateCol)
                            {
                                l_strScreeningDate = str;
                                l_lColValueCount++;
                            }
                        }

                        if (l_lColValueCount == (l_lFieldCount + l_TempFieldCount))
                        {
                            long lPos = l_strFieldNames.IndexOf("#/#");
                            if (lPos != -1)
                            {
                                string strTemp = objStr.GetSubStrByToken(ref l_strFieldNames, "#/#");
                                l_strFieldNames = strTemp;
                            }
                            if (m_strHeaderFields.Length > 0)
                            {
                                lPos = m_strHeaderFields.IndexOf("#/#");
                                if (lPos != -1)
                                {
                                    string strTemp = objStr.GetSubStrByToken(ref m_strHeaderFields, "#/#");
                                    m_strHeaderFields = strTemp;
                                }
                            }
                            lineNumber = l_lLineCount;

                            String l_strVerifyLog123 = strVerifyLogDataRow;
                            long lenn = m_strHeaderFields.Length;

                            if (l_strFieldNames.Length == 0)
                            {
                                m_strError = m_strError + "- No value is entered for any acceliant fields ";
                                dateStatus = 1;
                            }                          
                            string strError = "";
                            if (SubmitImport(l_strSite, l_strSub, l_lSectionIDValue.ToString(), l_strVi, strFollowupVisit, ref l_SubmitFile, ref l_SubmitFile_Failed, l_lLineCount, l_strFieldNames, m_strHeaderFields, l_strVerifyLog123, l_strMRRowID, l_strInitials, l_strScreeningDate, ref strError) == false)
                            {
                            
                            }
                            else
                            {
                            }
                            break;
                        }

                        //End of the Code
                        l_strFileHeader = l_strRest;
                        l_lRowIndex++;
                        count++;
                    }   //End of While loop
                }
                /*EDITCHECKS fire start*/
                //WriteToLog("lstEventCheck count" + lstEventCheck.Count);
                for (int index = 0; index < lstEventCheck.Count; index++)
                {
                   //WriteToLog("lstEventCheck index" + index);
                    ////1000;EDITCHECKS;CRFOBJECTID;TRIALNAME;VISITID;SECTIONID;FIELDID;FLAG
                    //visit|section|crfid 
                   // WriteToLog("lstEventCheck[index]" + lstEventCheck[index]);
                    string[] arrstrData = lstEventCheck[index].Split('|');
                    string strQueueMessage = "1000;EDITCHECKS;" + arrstrData[2] + ";" + strTrialName + ";" + arrstrData[0] + ";" + arrstrData[1] + ";0;0";
                    EventNotifier objEventNotify = new EventNotifier();
                    objEventNotify.PostMessage(strTrialName, QueueName.EventQueue, strQueueMessage);  
                }

                /*EDITCHECKS fire end*/
                #endregion
                string[] strarrFiles = Directory.GetFiles(strImportMapPath);
                foreach (string strfiles in strarrFiles)
                {
                    File.Delete(strfiles);
                }

                Response.Write(l_SubmitFile + "SPLIT" + l_SubmitFile_Failed + "ZYX");
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogMessage(strTrialName, exPageLoad.Message.ToString());
                Response.Write(strTrialName + "-" + exPageLoad.Message.ToString() + ";" + "SPLIT");
                Response.Write(strTrialName + "-" + exPageLoad.Message.ToString() + ";" + "ZYX");
            }
            return;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name   : SubmitImport
        Description     : This method used to validate the fields values before submitting into CRF Page
        Author : Balamurugan Velu
        Arguments : pstrSiteName,pstrSubjectID,pstrSectionID,pstrVisitID,pstrFollowupVisit,pstrSubmitFile,pstrSubmitFile_Failed,l_lLineCount,pstrFldValue,pstrHeaderFldValue,pstrVerifyLog,pstrMRRow,pstrInitialsValue,pstrScreenDateValue
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool SubmitImport(string pstrSiteName, string pstrSubjectID, string pstrSectionID, string pstrVisitID,string pstrFollowupVisit, ref string pstrSubmitFile, ref string pstrSubmitFile_Failed, long l_lLineCount, string pstrFldValue,string pstrHeaderFldValue, string pstrVerifyLog, string pstrMRRow, string pstrInitialsValue, string pstrScreenDateValue, ref string pstrError)
        {
            string strCheckMessage = "";

            string strFieldValue = "";
            if (ColId != -1)
                pstrFldValue = pstrFldValue + rowlabel;
            if (pstrFldValue == "2")
                strFieldValue = "4";
            else
                strFieldValue = pstrFldValue;

            string strStatusValue = "";
            string strMRStatusValue = "";
            string strHeaderValue = m_strHeaderFields;
            string txtSiteTypeValue = "E";

            #region Checking the Verification Log
            if (pstrVerifyLog.Length > 0)
            {
                if ((pstrVerifyLog.IndexOf("Data exist for section") < 0) &&
                    (pstrVerifyLog.IndexOf("Data does not exist for section") < 0) &&
                    (pstrVerifyLog.IndexOf("MRRowid does not exist") < 0) &&
                    (pstrVerifyLog.IndexOf("MRRowid  exist") < 0) &&
                    (pstrVerifyLog.IndexOf("Section is deleted") < 0) &&
                    (pstrVerifyLog.IndexOf("Subject not present") < 0)
                    )
                {
                    pstrSubmitFile_Failed += pstrVerifyLog + ";\n";
                    m_bSubmit = true;
                    return true;
                }
            }

            int l_lIndex = pstrVerifyLog.IndexOf(",");
            string strNormalLogStatus = "";
            string strMrLogStatus = "";
            if (l_lIndex != -1)
            {
                strNormalLogStatus = pstrVerifyLog.Substring(0, l_lIndex);
                strMrLogStatus = pstrVerifyLog.Substring((pstrVerifyLog.Length - l_lIndex) - 1);
                if (strNormalLogStatus.CompareTo("Data exist for section") == 0)
                    strStatusValue = "UPDATE";
                else
                    strStatusValue = "NEW";

                if (strMrLogStatus.CompareTo("MRRowid  exist") == 0)
                    strMRStatusValue = "UPDATE";
                else
                    strMRStatusValue = "NEW";

                if (strNormalLogStatus.CompareTo("Section is deleted") == 0)
                {
                    strStatusValue = "NEW";
                }
            }
            else
            {
                if (pstrVerifyLog.IndexOf("Data exist for section") >= 0)
                    strStatusValue = "UPDATE";
                else
                    strStatusValue = "NEW";

                if (pstrVerifyLog.IndexOf("MRRowid  exist") >= 0)
                    strMRStatusValue = "UPDATE";
                else
                    strMRStatusValue = "NEW";
                if (pstrVerifyLog.IndexOf("Section is deleted") >= 0)
                {
                    strStatusValue = "NEW";
                }
            }

            #endregion

            #region Site Validation
            //Verify the Given Site is deleted, closed, or Site Enrollment is closed.
            DataRow drSite = objImp.GetSiteDetails(pstrSiteName, ref pstrError);
            if (drSite == null)
            {
                pstrSubmitFile_Failed += "Site does not exist;\n";
                m_bSubmit = false;
                return true;
            }

            string strSiteCRFVersion = drSite["SITECRFVERSION"].ToString();
            if (strSiteCRFVersion == null || strSiteCRFVersion == "")
            {
                pstrError = "Site is not Configured";
                pstrSubmitFile_Failed += "Site is not Configured;\n";
                return true;
            }

            string strSiteIdentifier = drSite["SITEIDENTIFIER"].ToString();
            string strSiteStatus = drSite["STATUS"].ToString();
            strSiteIDValue = drSite["SITEID"].ToString();
            strSiteTypeValue = drSite["SITETYPE"].ToString();
            if (strSiteStatus == "Y")
                pstrError = "Site is deleted";
            else if (strSiteStatus == "C")
                pstrError = "Site is closed";
            else if (strSiteStatus == "E")
                pstrError = "Site enrollment is closed";
            if (pstrError != "")
            {
                pstrSubmitFile_Failed += pstrError + ";\n";
                m_bSubmit = false;
                return true;
            }

            if (m_strError.IndexOf("Wrong code value entered") >= 0)
            {
                pstrSubmitFile_Failed += "[" + lineNumber.ToString() + "] Wrong code value entered for one or more columns;\n";
                m_bSubmit = false;
                return m_bSubmit;
            }
            string strTemp = "Subject not present";

            if ((pstrMRRow == "1" || pstrMRRow == "") && (pstrVerifyLog.IndexOf(strTemp) >= 0))
            {
                if (pstrInitialsValue != "" && pstrScreenDateValue != "" && txtSiteTypeValue == "E")
                {
                    string l_lstrDate = pstrScreenDateValue;
                    /*Validations for 1. Initial Length  2. Special Characters	3. Date Type/Format	*/
                    if (pstrInitialsValue.Length > 3)
                    {
                        pstrSubmitFile_Failed += "Invalid Initials;\n";
                        m_bSubmit = true;
                        return m_bSubmit;
                    }

                    else if (CheckForSpecialChars(pstrInitialsValue, false))
                    {
                        pstrSubmitFile_Failed += "Initials should not contain special characters;\n";
                        m_bSubmit = true;
                        return m_bSubmit;
                    }
                    else if (CheckForSpecialChars(pstrSubjectID, true))
                    {
                        pstrSubmitFile_Failed += "Subject Name should not contain special characters;\n";
                        m_bSubmit = true;
                        return m_bSubmit;
                    }
                    else if (!mf_CheckForProperDate(ref l_lstrDate, 1))
                    {
                        pstrSubmitFile_Failed += "Invalid Screening Date;\n";
                        m_bSubmit = true;
                        return m_bSubmit;
                    }
                    else
                    {
                        long l_lNewCRFObjectId = 0;
                        bool l_bStat = false;
                        l_bStat = CreateSubjectFromImport(strSiteIDValue, strSiteIdentifier, pstrSubjectID, pstrInitialsValue, pstrScreenDateValue, ref l_lNewCRFObjectId);
                        if (l_bStat == true)
                        {
                            //Setting the Created Subject into the subject Table for Processing.
                        }
                        else
                        {
                            pstrSubmitFile_Failed += "Unable to Create Subject. Please Check for Data Integrity;\n";
                            m_bSubmit = true;
                            return m_bSubmit;
                        }

                    }
                }
                else
                {
                    pstrSubmitFile_Failed += pstrVerifyLog.ToString() + ";\n";
                    m_bSubmit = true;
                    return m_bSubmit;
                }
            }
            #endregion  

            //Subject Verification Before Submitting the Data to the Particular Subject - bvelu
            //Verify the Given Subject is deleted, locked, disqualified or signed.
            #region Subject Validation
            DataRow drSubject = objImp.GetSubjectDetails(strSiteIDValue, pstrSubjectID,strFormFlow, ref pstrError);
            if (drSubject == null)
            {
                pstrSubmitFile_Failed += pstrVerifyLog.ToString() + ";\n";
                m_bSubmit = false;
                return true;
            }
            string strSubStatus = drSubject["STATUS"].ToString();
            string strLockStatus = drSubject["LOCKSTATUS"].ToString();
            string strESigStatus = drSubject["ESIGSTATUS"].ToString();

            if (strSubStatus == "H")
                strCheckMessage = "Subject is deleted";
            else if (strLockStatus == "L")
                strCheckMessage = "Subject is locked";
            else if (strLockStatus == "T")
                strCheckMessage = "Subject is disqualified";
            else if (strESigStatus == "SD")
                strCheckMessage = "Subject is signed";
            if (strCheckMessage != "")
            {
                pstrSubmitFile_Failed += strCheckMessage + ";\n";
                m_bSubmit = true;
                return true;
            }
            //No Validation Error on Subject, go with Visit Validation
            string strCRFObjectIDValue = drSubject["CRFOBJECTID"].ToString();
            #endregion

            //Verify the Visit 
            #region Visit Validation
            //Verify whether Followup Visit or Not
            if (pstrFollowupVisit != "")
            {
                objImp.GetFollowupVisitID(strCRFObjectIDValue, pstrFollowupVisit, ref pstrVisitID);
            }

            //Verify the Visit Locked or Cancelled
            DataRow drVisit = objImp.GetVisitDetails(strCRFObjectIDValue, pstrVisitID, ref pstrError);
            if (drVisit == null)
            {
                strCheckMessage = pstrError.ToString();
                pstrSubmitFile_Failed += strCheckMessage + ";\n";
                m_bSubmit = true;
                //Dont return, instead look for Follow up Visits, will be writing later.
                //Check if it is a Follow up visit the get the actual Visit ID from Acceliant side.
                return false;
            }
            string strVisitStatus = drSubject["STATUS"].ToString();
            string strVisitLock = drSubject["LOCKSTATUS"].ToString();
            if (strVisitStatus == "A")
                strCheckMessage = "Visit is cancelled";
            else if (strVisitLock == "L")
                strCheckMessage = "Visit is locked";
            else if (strVisitLock == "H")
                strCheckMessage = "Visit is deleted";

            if (strCheckMessage != "")
            {
                pstrSubmitFile_Failed += strCheckMessage + ";\n";
                m_bSubmit = true;
                return false;
            }
            #endregion
            //End of Visit Validation

            string strRecievedFromSubmit = "";
            //Directly go for Submitting the Data Values already got.
            if (dateStatus == 0)
            {
                strRecievedFromSubmit = SubmitCRF(strSiteIDValue, strSiteTypeValue, strCRFObjectIDValue, pstrSubjectID, pstrVisitID, pstrSectionID, strFieldValue, pstrHeaderFldValue, pstrMRRow, strStatusValue, strMRStatusValue);
            }
            else
            {
                strRecievedFromSubmit += "Row " + lineNumber.ToString() + "Not Imported;\n";
            }

            string strFinalLog = "[" + lineNumber.ToString() + "]  " + strRecievedFromSubmit;
            string[] arrSuccList = new string[] {   "Successfully submitted the data;", 
                                                    "Successfully updated the data;", 
                                                    "Successfully submitted the data;Successfully updated the data;",
                                                    "Successfully updated the data;Successfully submitted the data;",
                                                    "Successfully updated the data;Successfully updated the data;",
                                                    "Successfully submitted the data;Successfully submitted the data;"};
            if (strRecievedFromSubmit.CompareTo(arrSuccList[0]) != 0 &&
                strRecievedFromSubmit.CompareTo(arrSuccList[1]) != 0 &&
                strRecievedFromSubmit.CompareTo(arrSuccList[2]) != 0 &&
                strRecievedFromSubmit.CompareTo(arrSuccList[3]) != 0 &&
                strRecievedFromSubmit.CompareTo(arrSuccList[4]) != 0
                )
            {
                m_bSubmit = false;
            }

            if (m_bSubmit == false)
                pstrSubmitFile_Failed += strFinalLog + "\n";
            else
                pstrSubmitFile += strFinalLog + "\n";
            if (m_bSubmit)
            {
                //visit|section|crfid  
                string lstrLstAddChk=pstrVisitID+"|"+pstrSectionID+"|"+strCRFObjectIDValue;
                if(lstEventCheck.IndexOf(lstrLstAddChk)==-1)
                    lstEventCheck.Add(lstrLstAddChk); 
            }
            return m_bSubmit;
        }

        /*
        -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name   : SubmitCRF
        Description     : This method used to Submit the field values into CRF Page
        Author : Balamurugan Velu
        Arguments : pstrSiteNumber, pstrSiteType, pstrCRFObjectID, pstrSubjectID, pstrVisitId, pstrSecId, pstrFieldValues,pstrHeaderFieldValues, pstrRowId, pstrUpdate, pstrMRUpdate
        Returns : success or error message
        ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------
        */
        private string SubmitCRF(string pstrSiteNumber, string pstrSiteType, string pstrCRFObjectID, string pstrSubjectID, string pstrVisitId, string pstrSecId, string pstrFieldValues,string pstrHeaderFieldValues, string pstrRowId, string pstrUpdate, string pstrMRUpdate)
        {
            string strFinalSubmitRet = "";
            string strRet = "";
            CRFHandler objCRFHandler = new CRFHandler();
            VisitManagement objVisitMgmt = new VisitManagement();
            SectionManagement objSecMgmt = new SectionManagement();
            try
            {
                string sectionName = strSectionName;
                string numSectionToDisplay = pstrSecId;

                string strHeaderSectionName = "";
                string strEOF = "";
                string strXMLMRFileName = "";

                string strVisitIDofSection = pstrVisitId;
                string strfieldValues = pstrFieldValues;
                string updstatus = pstrUpdate;
                long numSiteID = 0;
                
                if (pstrSiteNumber != "")
                {
                    numSiteID = long.Parse(pstrSiteNumber);
                }
                
                bool bMultiRec = strIsMR.ToUpper() == "YES" ? true : false;
                DataTable dtblSRE = new DataTable();
                DataTable dtblMRE = null;

                if (objSubmit.CheckHiddenSection(pstrCRFObjectID, pstrVisitId, pstrSecId))
                {
                    strFinalSubmitRet += "Section is hidden." + ";\n";
                    return strFinalSubmitRet;
                }
                if (objSubmit.CheckOptionalSection(pstrCRFObjectID, pstrVisitId, pstrSecId))
                {
                    strFinalSubmitRet += "Section is not associate with given site." + ";\n";
                    return strFinalSubmitRet;
                }

                strXMLMRFileName = "MR-" + sectionName.Trim() + ".xml";

                //Paper Related and other, frame here, bvelu
                DataTable dtblPaperInfo = null;
                string strFormFlowApp = strFormFlow.ToUpper() == "YES" ? "1" : "0";
                string strVisitType = string.Empty;
                objVisitMgmt.GetVisitType(strTrialName, pstrVisitId, m_lVersionId.ToString(), ref strVisitType);
                if (pstrSiteType == "P")
                {
                    strFormFlowApp = "0";
                    dtblPaperInfo = new DataTable();
                    dtblPaperInfo.Columns.Add("PAPERTYPE");
                    dtblPaperInfo.Columns.Add("PREVPASSENTERED");
                    dtblPaperInfo.Columns.Add("CURRENTPASSLOGINID");
                    DataRow drow = dtblPaperInfo.NewRow();
                    drow["PAPERTYPE"] = "SINGLE";
                    drow["PREVPASSENTERED"] = string.Empty;
                    drow["CURRENTPASSLOGINID"] = strLoginID;
                    dtblPaperInfo.Rows.Add(drow);
                }

                if (bMultiRec == true)
                {
                    #region Parsing and Submitting MRE Part
                    string MR_TABLENAME = "";
                    string MR_TABLEID = "";
                    objSecMgmt.GetMRTableNameAndID(strTrialName, pstrSecId, m_lVersionId.ToString(), ref MR_TABLENAME, ref MR_TABLEID);
                    if (objImp.CheckMRRowCount(MR_TABLENAME, pstrCRFObjectID))
                    {
                        strFinalSubmitRet += "MR Rows cannot exceed more than 1000." + ";\n";
                        return strFinalSubmitRet;
                    }

                    string strMRFldName = "";
                    int chk = 0;
                    chk = strfieldValues.ToString().IndexOf("#@#", 1);
                    if (chk > 0)//For MR Part of MRE
                    {
                        Hashtable htblMRsplitFields = objStr.SplitString(strfieldValues.ToString(), "$/$");
                        bool bMrPart = false;
                        dtblMRE = new DataTable();
                        DataRow objSREDRow = dtblSRE.NewRow();
                        DataRow objMREDRow = dtblMRE.NewRow();
                        int rowid = -1;
                        if (pstrRowId.ToString() != "0" && pstrRowId.ToString() != "")
                        {
                            rowid = Convert.ToInt32(pstrRowId);
                        }
                        else
                        {
                            rowid = objSecMgmt.GetMaxRowCount(strTrialName, pstrCRFObjectID, pstrVisitId, pstrSecId, MR_TABLENAME);
			                rowid++;
						}
                        dtblMRE.Columns.Add("ROW_ID");

                        for (int j = 0; j < htblMRsplitFields.Count; j++)
                        {
                            int chk1 = 0;
                            chk1 = htblMRsplitFields[j].ToString().IndexOf("#@#", 1);
                            if (chk1 > 0)
                            {
                                bMrPart = true;
                                strMRFldName = htblMRsplitFields[j].ToString().Substring(0, chk1);
                            }
                            else if (bMrPart == false) //This is MR Part of MRE
                            {
                                Hashtable htblNonMRsplits = objStr.SplitString(htblMRsplitFields[j].ToString(), "#/@");
                                for (int k = 0; k < htblNonMRsplits.Count; k = k + 2)
                                {
                                    dtblSRE.Columns.Add(htblNonMRsplits[k].ToString());
                                    if (htblNonMRsplits[k + 1] != null)
                                        objSREDRow[htblNonMRsplits[k].ToString()] = htblNonMRsplits[k + 1].ToString();
                                    else
                                        objSREDRow[htblNonMRsplits[k].ToString()] = "";
                                }//for

                            }
                            else if (bMrPart == true)
                            {
                                Hashtable htblMRsplits = objStr.SplitString(htblMRsplitFields[j].ToString(), "#/@");
                                for (int k = 0; k < htblMRsplits.Count; k = k + 2)
                                {
                                    dtblMRE.Columns.Add(htblMRsplits[k].ToString());
                                    if (htblMRsplits[k + 1] != null)
                                        objMREDRow[htblMRsplits[k].ToString()] = htblMRsplits[k + 1].ToString();
                                    else
                                        objMREDRow[htblMRsplits[k].ToString()] = "";
                                }//for

                            }//else
                        }

                        dtblSRE.Rows.Add(objSREDRow);
                        dtblMRE.Rows.Add(objMREDRow);
                        dtblMRE.Rows[0]["ROW_ID"] = rowid;
                    }

                    //Above the values are split. Now Format and insert,So now the input parameters are split
                    //Below was moved from bottom to close queries even before submit header is called 
                    if (pstrRowId.ToString() == "1")
                    {
                        if (pstrMRUpdate != "NEW")
                        {
                            strRet = objImp.UpdateQueryForImport(pstrCRFObjectID, strVisitIDofSection, numSectionToDisplay, "1", "0", "0", pstrSiteType);
                        }
                    }

                    if (pstrSiteType == "P")
                    {
                        //Get Header Section Name for the Acceliant.
                        objImp.GetHeaderSectionName(strTrialName, m_lVersionId.ToString(), ref strHeaderSectionName);
                        //Check if it is I record of MR then submit Header
                        if (pstrHeaderFieldValues != null && pstrHeaderFieldValues.Length > 0)
                        {
                            if (pstrRowId.ToString() == "1") // For MR call only when MR is 1
                            {
                                DataTable dtblHeader = new DataTable();
                                strRet = GetDataTableForHeader(pstrHeaderFieldValues,ref dtblHeader);
                                objCRFHandler.SubmitCRFData(strTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + strHeaderSectionName, MR_TABLENAME, dtblHeader, null, null, null,
                                            SubmitFlag.Submit, strVisitType, m_lVersionId.ToString(), true, dtblPaperInfo, "UTB", strLoginID, strFormFlowApp, string.Empty, string.Empty,
                                            pstrSiteType, string.Empty);
                                //strFinalSubmitRet += objCRFHandler.GetReturnMessageForImport() + ";";
                            }
                        }//header
                    }
                    if (pstrMRUpdate != "NEW")
                    {
                        objCRFHandler.SubmitChangeData(strTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + sectionName, MR_TABLENAME, 
                            dtblSRE,dtblMRE,null, null, m_lVersionId.ToString(), "Changed Data",  "UTB",strLoginID, strVisitType, string.Empty, pstrSiteType, pstrRowId);
                    }
                    else
                    {
                    objCRFHandler.SubmitCRFData(strTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + sectionName, MR_TABLENAME, dtblSRE, null, null, dtblMRE,
                                                SubmitFlag.Submit, strVisitType, m_lVersionId.ToString(), false, dtblPaperInfo, "UTB", strLoginID, strFormFlowApp, string.Empty, string.Empty, pstrSiteType, string.Empty);
                    }
                    strFinalSubmitRet += objCRFHandler.GetReturnMessageForImport() + ";";
                    if (pstrRowId != "" && pstrRowId != "-1") // If MR Part proceed with submission
                    {
                        //Writing into CRFIMPORTLOG, bvelu,
                        //strRet = objImp.CreateImportLogs(pstrCRFObjectID, strVisitIDofSection, numSectionToDisplay, m_lImportJobID.ToString(), strEOF);
                        //if (pstrRowId.ToString() == "1")
                        strRet = objImp.InsertImportDataDetails(m_lImportJobID.ToString(), strVisitIDofSection, numSectionToDisplay, pstrCRFObjectID);

                        if (strEOF.ToUpper() == "TRUE")
                            strRet = objSubmit.DeleteImportedLogs(m_lImportJobID);
                    }
                    #endregion
                }
                else
                {
                    #region Parsing and Submitting SRE Part
                    //Multi Record = False
                    string TABLENAME = "CRF_" + sectionName.Trim();
                    DataRow objSREDRow = dtblSRE.NewRow();
                    Hashtable htblsplitFields = objStr.SplitString(strfieldValues.ToString(), "$/$");
                    for (int j = 0; j < htblsplitFields.Count; j++)
                    {
                        Hashtable htblNonMRsplits = objStr.SplitString(htblsplitFields[j].ToString(), "#/@");
                        for (int k = 0; k < htblNonMRsplits.Count; k = k + 2)
                        {
                            dtblSRE.Columns.Add(htblNonMRsplits[k].ToString());
                            if (htblNonMRsplits[k + 1] != null)
                                objSREDRow[htblNonMRsplits[k].ToString()] = htblNonMRsplits[k + 1].ToString();
                            else
                                objSREDRow[htblNonMRsplits[k].ToString()] = "";

                        }//for
                    }
                    dtblSRE.Rows.Add(objSREDRow);

                    //For paper Subject
                    if (pstrSiteType == "P")
                    {
                        //Get Header Section Name for the Acceliant.
                        objImp.GetHeaderSectionName(strTrialName, m_lVersionId.ToString(), ref strHeaderSectionName);
                        if (pstrHeaderFieldValues != null && pstrHeaderFieldValues.Length > 0)
                        {
                            DataTable dtblHeader = new DataTable();
                            strRet = GetDataTableForHeader(pstrHeaderFieldValues, ref dtblHeader);
                            objCRFHandler.SubmitCRFData(strTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + strHeaderSectionName, "", dtblHeader, null, null, null,
                                        SubmitFlag.Submit, strVisitType, m_lVersionId.ToString(), true, dtblPaperInfo, "UTB", strLoginID, strFormFlowApp, string.Empty, string.Empty,
                                        pstrSiteType, string.Empty);
                            //strFinalSubmitRet += objCRFHandler.GetReturnMessageForImport() + ";";
                        }//header
                    }
                    if (updstatus != "NEW")
                    {
                        objCRFHandler.SubmitChangeData(strTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + sectionName, "", dtblSRE,
                                null, null, null, m_lVersionId.ToString(), "Changed Data", "UTB", strLoginID, strVisitType, string.Empty, pstrSiteType, string.Empty);
                    }
                    else
                    {
                        objCRFHandler.SubmitCRFData(strTrialName, "english", pstrCRFObjectID, pstrVisitId, pstrSecId, "CRF_" + sectionName, "", dtblSRE,
                                null, null, dtblMRE, SubmitFlag.Submit, strVisitType, m_lVersionId.ToString(), false, dtblPaperInfo, "UTB", strLoginID,
                                strFormFlowApp, string.Empty, string.Empty, pstrSiteType, string.Empty);
                    }
                    
                    strFinalSubmitRet += objCRFHandler.GetReturnMessageForImport() + ";";
                    if (updstatus != "NEW")
                    {
                        strRet = objImp.UpdateQueryForImport(pstrCRFObjectID, strVisitIDofSection, numSectionToDisplay, "1", "0", "0", pstrSiteType);
                    }
                    
                    //Writing into CRFIMPORTLOG, bvelu,
                    //strRet = objImp.CreateImportLogs(pstrCRFObjectID, strVisitIDofSection, numSectionToDisplay, m_lImportJobID.ToString(), strEOF);
                    //if (pstrRowId.ToString() == "1")
                    strRet = objImp.InsertImportDataDetails(m_lImportJobID.ToString(), strVisitIDofSection, numSectionToDisplay,pstrCRFObjectID);

                    if (strEOF.ToUpper() == "TRUE")
                        strRet = objSubmit.DeleteImportedLogs(m_lImportJobID);
                    #endregion
                }
                //end of NON MR Part
            }//try
            catch (Exception excp)
            {
                WriteToLog("Exception in SubmitCRF = " + excp.InnerException.ToString());
                AccLogHandler.LogException(strTrialName, excp);
                strFinalSubmitRet = excp.Message.ToString();
            }
            finally
            {
            }
            return strFinalSubmitRet;
        }

        #region Internal Helper Functionalities
        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : CreateSubjectFromImport
        Description     : This method used to Create Subject for given Subject Identifier
        Author          : Balamurugan Velu
        Arguments       : pstrSiteID, pstrSiteIdentifier, pstrSubID, pstrInitialVal, pstrScreenDateVal 
        Returns         : CRFObjectID
        --------------------------------------------------------------------------------------------------
        */
        bool CreateSubjectFromImport(string pstrSiteID, string pstrSiteIdentifier, string pstrSubID, string pstrInitialVal, string pstrScreenDateVal, ref long plCRFObjId)
        {
            try
            {
                string strError = string.Empty;
                Subject objSubject = new Subject();
                string strCRFObjectID = objSubmit.GetCRFSeqID(strTrialName);
                
                DateTime _date;
                string day = "";
                _date = DateTime.Parse(pstrScreenDateVal);
                day = _date.ToString("dd-MMM-yyyy");

                if (objSubject.CreateSubject(strTrialName, strLoginID, "English", pstrSubID, day, pstrInitialVal, pstrSiteID, strCRFObjectID, "UTB", pstrSiteIdentifier,
                                        "EDC", null, null, ref strError) == true)
                {
                    plCRFObjId = Convert.ToInt64(strCRFObjectID);
                }
                else if (objImp.GetCRFObjectID(pstrSubID, m_lVersionId.ToString(), strFormFlow, ref plCRFObjId) == true)
                {
                    return true;
                }

            }
            catch (Exception exCreateSubjectFromImport)
            {
                AccLogHandler.LogMessage(strTrialName, exCreateSubjectFromImport.Message.ToString());
                return false;
            }
            return true;
        }

        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : GetDataTableForHeader
        Description     : This method used to get Values for header Table
        Author          : Balamurugan Velu
        Arguments       : pstrHeaderFields 
        Returns         : pdtblHeader
        --------------------------------------------------------------------------------------------------
        */
        private string GetDataTableForHeader(string pstrHeaderFields,ref DataTable pdtblHeader)
        {
            try
            {
                Hashtable htblsplitFields = objStr.SplitString(pstrHeaderFields, "$/$");
                DataRow objHeaderRow = pdtblHeader.NewRow();
                for (int i = 0; i < htblsplitFields.Count; i++)
                {
                    Hashtable htblHeaderFieldName = objStr.SplitString(htblsplitFields[i].ToString(), "#/@");
                    pdtblHeader.Columns.Add(htblHeaderFieldName[0].ToString());
                    objHeaderRow[htblHeaderFieldName[0].ToString()] = htblHeaderFieldName[1].ToString();
                }
                pdtblHeader.Rows.Add(objHeaderRow);
                return "SUCCESS";
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException(strTrialName, excp);
                return "FAILURE";
            }
        }

        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : GetDataRowIndexFromString
        Description     : This method used to get Row Index for the String in a file
        Author          : Balamurugan Velu
        Arguments       : pstrSource 
        Returns         : int
        --------------------------------------------------------------------------------------------------
        */
        private int GetDataRowIndexFromString(string pstrSource)
        {
            int idxLeft = -1;
            int idxRight = -1;
            if (pstrSource.Length > 0)
            {
                String strRowIndex = "";
                idxLeft = pstrSource.IndexOf("[");
                if (idxLeft == -1)
                    return -1;
                if (idxLeft >= 0)
                    idxRight = pstrSource.IndexOf("]");
                if (idxRight > idxLeft)
                    strRowIndex = pstrSource.Substring(idxLeft + 1, idxRight - 1); // For taking consideration of more than 10 rows also, bvelu
                return Convert.ToInt32(strRowIndex);
            }
            return -1;
        }

        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : CheckForSpecialChars
        Description     : This method used to verify the special characters in a string
        Author          : Balamurugan Velu
        Arguments       : pstrItemName, p_bForSubjectID
        Returns         : bool
        --------------------------------------------------------------------------------------------------
        */
        private bool CheckForSpecialChars(string pstrItemName, bool p_bForSubjectID)
        {
            string l_strInvalidEntriesForSubjectID = "\"/;<>(),*+=~!@%&,:\"[]{#}\\|.^?$\'";
            string l_strInvalidEntries = "-\"/;<>(),*+=~!@%&,:\"[]{#}\\|.^?$\'";
            char[] ch1 = pstrItemName.ToCharArray();
            int index = 0;
            string strInvalid = "";
            if (p_bForSubjectID)
                strInvalid = l_strInvalidEntriesForSubjectID;
            else
                strInvalid = l_strInvalidEntries;
            while (index < ch1.Length)
            {
                int nPos = strInvalid.IndexOf(ch1[index]);
                if (nPos != -1)
                {
                    return true;
                }
                index++;
            }
            return false;
        }
        #endregion

        #region Date Functionalities
        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : IsFieldLengthValidate
        Description     : This method used to validate field length
        Author          : Balamurugan Velu
        Arguments       : pstrFldDataType, plFieldLength
        Returns         : bool
        --------------------------------------------------------------------------------------------------
        */
        private bool IsFieldLengthValidate(string pstrFldDataType, ref string pstr, long plFieldLength)
        {
            if (pstrFldDataType == "T" || pstrFldDataType == "I" || pstrFldDataType == "F")
            {
                if (plFieldLength > 0)
                {
                    if (pstr.Length > plFieldLength)
                    {
                        return false;
                    }
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        /*
        --------------------------------------------------------------------------------------------------
        Function Name   : IsTimeValidate
        Description     : This method used to validate the time
        Author          : Balamurugan Velu
        Arguments       : pstrFldDataType
        Returns         : bool
        --------------------------------------------------------------------------------------------------
        */
        private bool IsTimeValidate(string pstrFldDataType, ref string pstr)
        {
            string strTime = "";
            if (pstrFldDataType.CompareTo("H") == 0)
            {
                strTime = pstr.Replace(":", "");
                if ((strTime.Length != 4) && (strTime.Length != 0))
                {
                    m_strError = m_strError + "- Invalid time data";
                    dateStatus = 1; //Setting as Invalid Time Format
                    return false;
                }
                else
                {
                    //Pending Need to Do
                    long lHour = Convert.ToInt64(pstr.Substring(0, 2));
                    long lMin = Convert.ToInt64(pstr.Substring(2, 2));
                    if ((lHour > 23 || lHour < 0) || (lMin > 60 || lMin < 0))
                    {
                        m_strError = m_strError + "- Invalid time data";
                        dateStatus = 1; //Setting as Invalid Time Format
                        return false;
                    }
                }
            }
            return true;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------
        Function Name   : IsDateValidate
        Description     : This method used to validate the date
        Author          : Balamurugan Velu
        Arguments       : pstrFldDataType, p_lCounter, Dictionary<long, long> p_dictDateFormat, l_lRowIndex, l_lLineCount, string pRetStr
        Returns         : bool
        ------------------------------------------------------------------------------------------------------------------------------------
        */
        private bool IsDateValidate(string pstrFldDataType, long p_lCounter, ref Dictionary<long, long> p_dictDateFormat, long l_lRowIndex, long l_lLineCount, ref string pRetStr)
        {
            long lDateFormat = -1;
            if (pstrFldDataType.CompareTo("D") == 0)
                lDateFormat = 1;
            else if (pstrFldDataType.CompareTo("C") == 0)
                lDateFormat = 2;
            else if (pstrFldDataType.CompareTo("Y") == 0)
                lDateFormat = 3;
            else if (pstrFldDataType.CompareTo("E") == 0)
                lDateFormat = 4;

            //Code for Date Validation starts here.....bvelu
            if (pstrFldDataType.CompareTo("E") == 0 || pstrFldDataType.CompareTo("D") == 0 || pstrFldDataType.CompareTo("Y") == 0 || pstrFldDataType.CompareTo("C") == 0)
            {
                if (p_lCounter == 1)
                {
                    p_dictDateFormat.Add(l_lRowIndex, lDateFormat);
                }
                else
                {
                    p_dictDateFormat.TryGetValue(l_lRowIndex, out lDateFormat);
                }
                //user is able to import the data even the date foramt is enter wrong in flatfile
                if (mf_CheckPrimaryDateFormat(pRetStr, lDateFormat) == false)
                {
                    string dateValid = "Invalid Date Format in row %d " + l_lLineCount.ToString();
                    m_strError = m_strError + "- Invalid date format";
                    dateStatus = 1;
                    return false;
                }
                else
                {
                    //user is able to import the data even the date foramt is enter wrong in flatfile
                    string l_strYear = "";
                    string l_strMM = "";
                    string l_strDD = "";
                    pRetStr = pRetStr.Replace("/", "");
                    pRetStr = pRetStr.Replace("-", "");
                    pRetStr = pRetStr.Replace(" ", "");

                    if (pRetStr.Length >= 8)
                    {
                        string temp = pRetStr;
                        if (lDateFormat == 3)
                        {
                            l_strYear = temp.Substring(0, 4);
                            l_strMM = temp.Substring(4, 2);
                            l_strDD = temp.Substring(6, 2);
                        }
                        else if (lDateFormat == 1)
                        {
                            l_strMM = temp.Substring(0, 2);
                            l_strDD = temp.Substring(2, 2);
                            l_strYear = temp.Substring(4, 4);
                        }
                        else if (lDateFormat == 2)
                        {
                            l_strDD = temp.Substring(0, 2);
                            l_strMM = temp.Substring(2, 2);
                            l_strYear = temp.Substring(4, 4);
                            //strFlatFileValue=l_strDD+"/"+l_strMM+"/"+l_strYear;
                        }
                        else if (lDateFormat == 4)
                        {
                            l_strDD = temp.Substring(0, 2);
                            l_strMM = temp.Substring(2, 3);
                            l_strYear = temp.Substring(5, 4);
                        }
                        if ((pstrFldDataType == "D") || (pstrFldDataType == "C") || (pstrFldDataType == "Y"))
                        {
                            if (lDateFormat == 4)
                            {
                                long i, pos = 0;
                                string[] Months = new string[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "999" };
                                for (i = 0; i < 12; i++)
                                {
                                    if (l_strMM.CompareTo(Months[i]) == 0)
                                    {
                                        pos = i;
                                        break;
                                    }
                                }
                                pos = pos + 1;

                                if (l_strDD.Length > 0)
                                {
                                    if (pstrFldDataType == "D")
                                    {
                                        pRetStr = pos.ToString() + "/" + l_strDD + "/" + l_strYear;
                                    }
                                    else if (pstrFldDataType == "C")
                                    {
                                        pRetStr = l_strDD + "/" + pos.ToString() + "/" + l_strYear;
                                    }
                                    else if (pstrFldDataType == "Y")
                                    {
                                        pRetStr = l_strYear + "/" + pos.ToString() + "/" + l_strDD;
                                    }

                                }
                                else
                                {
                                    string csD = "";
                                    string csM = "";
                                    string csY = "";
                                    csD = pRetStr.Substring(0, 2) + "/";
                                    csM = pRetStr.Substring(2, 2) + "/";
                                    csY = pRetStr.Substring(4, 4);
                                    pRetStr = csD + csM + csY;
                                }
                            }
                            else
                            {
                                if (pstrFldDataType == "D")
                                    pRetStr = l_strMM + "/" + l_strDD + "/" + l_strYear;
                                else if (pstrFldDataType == "C")
                                    pRetStr = l_strDD + "/" + l_strMM + "/" + l_strYear;
                                else if (pstrFldDataType == "Y")
                                    pRetStr = l_strYear + "/" + l_strMM + "/" + l_strDD;
                            }

                            bool check = false;
                            if (pstrFldDataType == "D")
                            {
                                check = mf_CheckForProperDate(ref pRetStr, 1);
                            }
                            else if (pstrFldDataType == "C")
                            {
                                check = mf_CheckForProperDate(ref pRetStr, 2);
                            }
                            else if (pstrFldDataType == "Y")
                            {
                                check = mf_CheckForProperDate(ref pRetStr, 3);
                            }

                            if ((pRetStr.Length == 10))
                            {
                                if (pRetStr.IndexOf("99") >= 0)
                                    check = true;
                            }
                            if (pRetStr.Length < 5)
                                check = true;
                            if (check == false)
                            {
                                string dateValid = "Invalid Date Format in row %d " + l_lLineCount.ToString();
                                m_strError = m_strError + "- Invalid date format";
                                dateStatus = 1;
                                return false;
                            }
                        }
                        else if (pstrFldDataType == "E")
                        {
                            if (lDateFormat != 4)
                            {
                                long lenvar = l_strMM.Length;
                                string[] Months = new string[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "999" };
                                if (lenvar > 13)
                                    lenvar = 13;
                                //The Following line is modified to Insert the Date data in right format i.e., dd-mon-yyyy format. Durga on 27/Aug/04
                                if (l_strDD.Length > 0)
                                    pRetStr = l_strDD + "-" + Months[lenvar - 1] + "-" + l_strYear;
                                else
                                {
                                    string csD = "";
                                    string csM = "";
                                    string csY = "";
                                    csD = pRetStr.Substring(0, 2) + "-";
                                    csM = pRetStr.Substring(2, 3) + "-";
                                    csY = pRetStr.Substring(5, 4);
                                    pRetStr = csD + csM + csY;
                                }

                            }
                            else
                            {
                                pRetStr = l_strDD + "-" + l_strMM + "-" + l_strYear;
                            }

                            bool check = mf_CheckForProperDate(ref pRetStr, 4);
                            if (pRetStr.Length == 11)
                            {
                                if (pRetStr.IndexOf("99") >= 0)
                                    check = true;
                            }
                            if (pRetStr.Length < 5)
                                check = true;
                            if (check == false)
                            {
                                string dateValid = "Invalid Date Format in row %d " + l_lLineCount.ToString();
                                m_strError = m_strError + "- Invalid date format";
                                dateStatus = 1;
                                return false;
                            }
                        }
                    }
                }
            }/*Code for Date Validation ends here*/
            return true;
        }

        /*
        ------------------------------------------------------------------------------------------------------------------------------------
        Function Name   : mf_CheckPrimaryDateFormat
        Description     : This method used to check the Primary Date Format
        Author          : Balamurugan Velu
        Arguments       : pstrDate, plDateFormat
        Returns         : bool
        ------------------------------------------------------------------------------------------------------------------------------------
        */
        private bool mf_CheckPrimaryDateFormat(string pstrDate, long plDateFormat)
        {
            bool bValidPrimaryDateFormat = false;
            int nDateLength = pstrDate.Length;
            if (nDateLength > 0)
            {
                pstrDate = pstrDate.Trim();
            }

            if (pstrDate.CompareTo("") == 0)
                return true;

            switch (plDateFormat)
            {
                case 1: //DATE1 Format : MM/DD/YYYY
                case 2: //DATE2 Format : DD/MM/YYYY
                    {
                        if ((nDateLength == 8) || (nDateLength == 10))
                        {
                            if (nDateLength == 10)
                            {
                                if ((pstrDate.Substring(2, 1) == "/") && (pstrDate.Substring(5, 1) == "/"))
                                    bValidPrimaryDateFormat = true;
                            }
                            else
                                bValidPrimaryDateFormat = true;
                        }
                        break;
                    }
                case 3: //DATE3 Format : YYYY/MM/DD
                    {
                        if ((nDateLength == 8) || (nDateLength == 10))
                        {
                            if (nDateLength == 10)
                            {
                                if ((pstrDate.Substring(4, 1) == "/") && (pstrDate.Substring(7, 1) == "/"))
                                    bValidPrimaryDateFormat = true;
                            }
                            else
                                bValidPrimaryDateFormat = true;
                        }
                        break;
                    }
                case 4: //DATE4 Format : DD-MON-YYYY
                    {
                        if (nDateLength == 11)
                        {
                            if ((pstrDate.Substring(2, 1) == "-") && (pstrDate.Substring(6, 1) == "-"))
                                bValidPrimaryDateFormat = true;

                            if (bValidPrimaryDateFormat)
                            {
                                string strDate4Month = pstrDate.Substring(3, 3);
                                if (char.IsLetterOrDigit(strDate4Month, 1) == false)
                                {
                                    return false;
                                }
                            }
                        }
                        break;
                    }
            }

            if (bValidPrimaryDateFormat)
            {
                pstrDate = pstrDate.Replace("/", "");
                pstrDate = pstrDate.Replace("-", "");
                pstrDate = pstrDate.Replace(" ", "");
                pstrDate = pstrDate.Trim();
                long lDateTrimLength = pstrDate.Length;

                if ((plDateFormat == 4) && (lDateTrimLength != 9))
                    return false;

                if ((plDateFormat != 4) && (lDateTrimLength != 8))
                    return false;

                string chDateChar;

                for (int nIndex = 0; nIndex < lDateTrimLength; nIndex++)
                {
                    chDateChar = pstrDate.Substring(nIndex, 1);
                    if ((plDateFormat == 4) && ((nIndex == 2) || (nIndex == 3) || (nIndex == 4)))
                    {
                        if (Char.IsDigit(chDateChar, 0))
                            return false;
                        continue;
                    }

                    if (!Char.IsDigit(chDateChar, 0))
                        return true;
                }
            }

            return bValidPrimaryDateFormat;
        }

        /*
        -------------------------------------------------------------------------------
        Function Name   : mf_CheckForProperDate
        Description     : This method used to check for the Proper Date
        Author          : Balamurugan Velu
        Arguments       : pstrOpText, plDateFormat
        Returns         : bool
        -------------------------------------------------------------------------------
        */
        private bool mf_CheckForProperDate(ref string pstrOpText, long plDateFormat)
        {
            long l_Day = 0;
            long l_Year = 0;
            long l_MonthNumber = 0;
            string strDate = pstrOpText;
            //op2Text += "^";
            bool l_IsValidDate = false;

            if (plDateFormat == 1) //Format is MM/DD/YYYY
            {
                l_MonthNumber = Convert.ToInt64(objStr.GetSubStrByToken(ref strDate, "/"));
                l_Day = Convert.ToInt64(objStr.GetSubStrByToken(ref strDate, "/"));
                l_Year = Convert.ToInt64(strDate);
                l_IsValidDate = mf_ValidateDate(l_Day, l_MonthNumber, l_Year, 1);
                if (l_IsValidDate)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else if (plDateFormat == 2) //Format is DD/MM/YYYY
            {
                l_Day = Convert.ToInt64(objStr.GetSubStrByToken(ref strDate, "/"));
                l_MonthNumber = Convert.ToInt64(objStr.GetSubStrByToken(ref strDate, "/"));
                l_Year = Convert.ToInt64(strDate);
            }
            else if (plDateFormat == 3) //Format is YYYY/MM/DD
            {
                l_Year = Convert.ToInt64(objStr.GetSubStrByToken(ref strDate, "/"));
                l_MonthNumber = Convert.ToInt64(objStr.GetSubStrByToken(ref strDate, "/"));
                l_Day = Convert.ToInt64(strDate);
            }
            else if (plDateFormat == 4) //Format is DD-MON-YYYY
            {
                l_Day = Convert.ToInt64(objStr.GetSubStrByToken(ref strDate, "-"));
                string strMonth = objStr.GetSubStrByToken(ref strDate, "-");
                mf_GetMonthNumber(ref strMonth, ref l_MonthNumber);
                l_Year = Convert.ToInt64(strDate);
            }
            l_IsValidDate = mf_ValidateDate(l_Day, l_MonthNumber, l_Year, 0);
            if (l_IsValidDate)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /*
        -------------------------------------------------------------------------------
        Function Name   : mf_ValidateDate
        Description     : This method used to Validate the Date
        Author          : Balamurugan Velu
        Arguments       : pl_Day, pl_Month, pl_Year, pl_Option
        Returns         : bool
        -------------------------------------------------------------------------------
        */
        private bool mf_ValidateDate(long pl_Day, long pl_Month, long pl_Year, int pl_Option)
        {
            long l_Remainder;
            l_Remainder = pl_Year % 4;
            // Discard bad dates at the very beginning
            if ((pl_Day > 31) || (pl_Day < 1) || (pl_Month < 1) || (pl_Month > 12) || (pl_Year < 1900) || (pl_Year > 2100))
            {
                return false;
            }

            // No Of Days in February cannot be more than 28, unless it is a leap year
            if (((pl_Month == 2) && (pl_Day > 28)) && (l_Remainder != 0))
            {
                return false;
            }

            // No Of Days in February cannot be more than 29, for a leap year
            if (((pl_Month == 2) && (pl_Day > 29)) && (l_Remainder == 0))
            {
                return false;
            }

            // Check whether no. of days are proper in a month
            if (((pl_Month == 4) || (pl_Month == 6) || (pl_Month == 9) || (pl_Month == 11)) && (pl_Day == 31))
            {
                return false;
            }
            return true;
        }

        /*
        -------------------------------------------------------------------------------
        Function Name   : mf_GetMonthNumber
        Description     : This method used to Get the index of the Month
        Author          : Balamurugan Velu
        Arguments       : pstrToken, pl_retMonthNumber
        Returns         : bool
        -------------------------------------------------------------------------------
        */
        private bool mf_GetMonthNumber(ref string pstrToken, ref long pl_retMonthNumber)
        {
            string[] Months = new string[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
            for (long l_Count = 0; l_Count < 12; l_Count++)
            {
                if (Months[l_Count].CompareTo(pstrToken.ToUpper()) == 0)
                {
                    pl_retMonthNumber = l_Count + 1;
                    return true;
                }
            }
            return false;
        }
        #endregion

        private void WriteToLog(string p_logMessage)
        {
            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText(@"C:\\SubmitData.txt");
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
