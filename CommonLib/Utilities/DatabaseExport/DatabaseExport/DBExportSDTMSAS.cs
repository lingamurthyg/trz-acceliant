/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Database SDTM Export
File Name : DB Export SDTMSAS.cs
Type : Business Object
Description : This class helps to export the data in SDTM SAS format.
Author : Suresh Tarlana
Copyright : Trianz
Current Version : 1.0
Created on : 01-Mar-2017
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         01-Mar-2017     Suresh Tarlan   Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using System.Collections;
using System.Data.Odbc;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Linq;

namespace Acceliant.DatabaseExport
{
    [Flags]
    public enum BF_VarInfo
    {
        ReqFld = 1,
        DEFAULT_VALUE = 2,
        APPEND_DATA = 4,
        SEQ = 8,
        Calc_Fld =16,
        Dom_PK = 32,
        Db_Fld = 64,
        LOOK_DATA = 128,
        FIELD_NAME_ONLY = 256,
        FIELD_LABEL_ONLY = 512,
        GRP_FLD = 1024
    }

    public enum PARTIALDATA
    {
        DF_INVALID = 0,
        YYYY = 2,
        MM = 4,
        DD = 8,

        DF_YYYYMMDD = YYYY | MM | DD, //Date Format

        //Partial Date Format supported by ISO 8601
        DF_YYYYMM = YYYY | MM,
        DF_YYYYDD = YYYY | DD,
        DF_DDMM = MM | DD,
        DF_YYYY = YYYY
    }

    
    class SdtmCLDtls
    {
        // Key - CodelistName
        //public string CodelistName = string.Empty; // Link(Trial.CodeListName,  SDTMMappedCodelList.TrialCodeListName);

        //Mapped Data
        //public int CodelistID; //PK
        public string SDTMCLNm = string.Empty;//Submission value // Link(SDTMMappedCodelList.SDTMCodeListName, SDTM_CODELISTS.CDISCSubmissionValue);
        public int status = 0;

        // SDTM additional data
        //public int CLID = 0;
        //public string CodelistExtensible = string.Empty;
        //public string CDISCSynonym = string.Empty;
        //public string CDISCDefinition = string.Empty;
        //public string NCIPreferredTerm = string.Empty;

        // Other fields for supporting
        internal List<SdtmCodeNameDtls> mlstCodeNms = null;
    }

    class SdtmSeqID
    {
        internal Dictionary<string, int> DicRowID  = new Dictionary<string,int>();
        internal int iLastSeqID = 0;
        internal int intIdx = 0;
    }

    class SdtmCodeNameDtls
    {
        // Trial Code Name details
        public string CodeName = string.Empty; // Link (Trial.CODELISTS.CodeName, SDTMMappedCodelList.TrialCodeListValue)
        public int CodeValue = -1; //TrialCodeListName

        //Mapping Data
        //public int CodelistID = 0; //FK
        public string SDTMCodeListValue = string.Empty;// Link (SDTMMappedCodelList.SDTMCodeListValue, SDTM_CODENAMES.NCIPreferredTerm);
        public int status = 0;

        // SDTM additional data
        public string CDISCSubmissionValue = string.Empty;
        //public string CDISCSynonym = string.Empty;
        //public string CDISCDefinition = string.Empty;
    }

    struct SuppDomain
    {
        internal int USUBJID2;
        internal int QVAL;
        internal int IDVARVAL;
        internal short IDVAR;
        internal short QNAM;
        //internal short QLABEL;
        //internal byte QORIG;
        //internal byte QEVAL;
    }

    class SdtmSection
    {
        // Section Specific Info
        // Key - TSecNm
        public string TSecNm = string.Empty;

        public int iSecId = -1;
        public int iVerID = -1;
        //Link(Trial.SecNm,  SDTM.TrialSecName);

        //Mapped Data
        //public int CodelistID; //PK
        public string strSDTMSecNm = string.Empty;//Submission value // Link(SDTMMappedCodelList.SDTMCodeListName, SDTM_CODELISTS.CDISCSubmissionValue);
        public int intMapStatus = 0;

//*************************************************************************************************************************************************
//*************************************************************************************************************************************************
        internal int OrdinalEnrolementDate = -1;
        // Common code - static for all sections in the trial
        internal Dictionary<string, SdtmCLDtls> dicCLs = null;
        internal Dictionary<int, int> dicVisits = null; //Key:VisitID value:VisitSequence

        // Supplimentatory dom
        internal Dictionary<string, SdtmVariable> dicAllVars2 = null;
        internal Dictionary<string, SdtmVariable> dicDomVars = null;
        internal Dictionary<string, SdtmVariable> dicSuppDomVars = null;// Key:FieldName
        internal Dictionary<string, SdtmVariable> dicSuppDomMetadata = new Dictionary<string, SdtmVariable>();
        internal string lstrStudyID = string.Empty;  // STUDYID + SubID

        // Supplimantory Data Set
        internal List<SuppDomain> lstSuppDmData = new List<SuppDomain>();// Ssupplimentary domian data in numeric format.

        internal Dictionary<string, Int64> ldicSeqNumSubID = new Dictionary<string, Int64>(); // Stores record sequence number and subject ID in numeric format
        internal Dictionary<string, SdtmSeqID> ldicSeqNumSubID2 = new Dictionary<string, SdtmSeqID>();
        internal Dictionary<string, int> dicIDVARVAL = new Dictionary<string, int>(); // use list - idx, indexof
        internal Dictionary<string, int> dicQVAL = new Dictionary<string, int>(); // use list - idx, indexof

        //Key fields for --SEQ generation
        internal int ciSiteID = -1;
        internal int ciVISITID = -1;
        internal int ciROWID = -1;
        internal bool bDomVarsExists = false;

        internal int iTmpID = 0; // used to generate unique ID for modules.
        internal int iMaxGrpVarsCnt = 1;
    }

    internal enum ControlType
    {   //Sre controls
        INVALID_CTRL_TYPE,
        Textbox,
        Multiline,
        Radio,
        Checkbox,
        Listbox,
        Combobox,
        Static,
        Paragraph,
        //Graphical controls
        ImageMapSingleSelect,
        ImageMapMultiSelect,
        Smileys,
        NumericScale,
        Slider,
        GroupingSlider,
        //mre specific controls
        MreElement,
        MreRadio,
        MreCheckbox
    };

    internal enum DataType
    {   //Sre controls
        INVALID_DATA_TYPE,
        Text,
        Integer,
        Float,
        Time,
        DateYYYYMMDD,
        DateDDMMYYYY,
        DateDDMMMYYYY,
        DateMMDDYYY
    };

    internal enum SASDataType
    {   //Sre controls
        NUMERIC,
        CHARACTER
    };

    class SdtmVariable
    {
        // Trial Variable Properties
        // Key - Trial Var Name
        internal string FldLbl = string.Empty; // Trial Var Label
        internal ControlType CtrlType = ControlType.INVALID_CTRL_TYPE;  // Trial var CtrlType
        internal DataType FldDataType = DataType.INVALID_DATA_TYPE;// Trial var DataType
        internal int MaxLen = 0; // Trial var Len
        internal string FldCLNm = string.Empty;
        internal bool IsMRE = false; // Additional member for operations

        // SDTM Variables and its info
        public string SdtmVarName = string.Empty;
        //public string SdtmVarLbl = string.Empty; // no need because only trial field labels needs to be considered.
        public string ObservationClass = string.Empty;
        //public string Origin = string.Empty;
        public string Role = string.Empty;
        public string Core = string.Empty;
        public string ControlledTerm = string.Empty; // CodeList Name, ISO, Derived etc
        public double SeqForOrder = -1; 
        public int intMapStatus = 0;
        // Vertical structure variables
        public int VGrpForVS = -1; // V.Struct
        public string GrpCLForVS = string.Empty; // Stores codelist name
        public int GrpFldNmIdx = -1;
        public string GrpCNForVS = string.Empty; // stroes the code name of selected codelist. CodeSubmissionValue
        public List<SdtmVariable> lstGrpVars = null;

        // Only for processing
        public BF_VarInfo BitFlag = BF_VarInfo.Db_Fld;
        public int Ordinal = -1; // Column index
        public string DefVale = string.Empty;
        public string strFldNm = string.Empty;//Trial Field Name

        //DatabaseExportCDISC Medta Data
        //public MetaData fldMetaData = null;
        internal SASDataType CDiskDataType = SASDataType.CHARACTER;
        internal short CDiskDataLen = 0;
        internal string QORIG = "CRF Page"; // 0 - CRF, 1 - Derived
        internal short VarID = -1;
        
        internal SdtmVariable(int pintID)
        {
            VarID = (short)pintID;
        }
    }

    //protected delegate bool WriteContent2(string pstrFldVal, SASDataType dataType);
    //protected delegate void AddRow2();

    //class DBExportSDTMSAS
    //{
    internal abstract class SdtmExport
    {
        protected int mintBF = 0;// Row Added
        protected int mintColIdx = 0;
        
        //Open the file and Add columns.
        abstract internal bool OpenBook(string pstrDirPath, string lstrFileName);
        abstract internal bool CloseBook();
        abstract protected bool OpenSheet(string pstrDirPath, string lstrSecName, Dictionary<string, SdtmVariable> dicVars, ref string strCreatedFileNames);
        abstract protected bool CloseSheet();
        abstract protected void UpdateMetaData(Dictionary<string, SdtmVariable> dicVars);
        abstract protected bool WriteContent(string pstrFldVal, SASDataType dataType, int iColIdx=-1);
        abstract protected void AddRow();

        //BL Functions
        protected long ExportCRFFldDataToSuppDm(SdtmSection secInfo)
        {
            long recordlength = 0;
            CharacterData cData = new CharacterData("");
            SdtmVariable v = null;
            Dictionary<string, SdtmSeqID> ldicSeq = secInfo.ldicSeqNumSubID2;//Key:SubjectID, First 32 bits(low)-Seq, Last 32 bits -SubjectID index
            Dictionary<string, SdtmVariable> dicVars = secInfo.dicAllVars2;
            Dictionary<string, int> dicIDVARVAL = secInfo.dicIDVARVAL;
            Dictionary<string, int> dicQVAL = secInfo.dicQVAL;
            string lstrStudyID = secInfo.lstrStudyID;
            string lstrDomNm = secInfo.strSDTMSecNm;
            string lstrTmp = string.Empty;

            ////Reset to 0 - --SEQ, for each loopup.
            //foreach (var v4 in ldicSeq){}
            //WriteContent2 Write Content = null;
            //AddRow2 AddRow = null;

            foreach (var dtRow in secInfo.lstSuppDmData) // FieldData
            {
                AddRow();

                // STUDYID
                WriteContent(lstrStudyID, SASDataType.CHARACTER);

                //RDOMAIN
                WriteContent(lstrDomNm, SASDataType.CHARACTER);

                //USUBJID 0000 
                if (dtRow.USUBJID2 >= 0)
                {
                    lstrTmp = ldicSeq.ElementAt(dtRow.USUBJID2).Key;
                    lstrTmp = string.Format("{0}-{1}", lstrStudyID, lstrTmp);
                    WriteContent(lstrTmp, SASDataType.CHARACTER);
                }

                // IDVAR
                if (dtRow.IDVAR >= 0)
                {
                    //ldicSeq.Values.Contains(0).
                    lstrTmp = dicVars.ElementAt(dtRow.IDVAR).Key;
                    WriteContent(lstrTmp, SASDataType.CHARACTER);
                }

                // IDVARVAL
                if (dtRow.IDVAR >= 0)
                {
                    lstrTmp = dicIDVARVAL.ElementAt(dtRow.IDVARVAL).Key;
                    WriteContent(lstrTmp, SASDataType.CHARACTER);
                }

                // QNAM
                lstrTmp = dicVars.ElementAt(dtRow.QNAM).Key;
                if (dicVars.TryGetValue(lstrTmp, out v))
                {
                    WriteContent(v.SdtmVarName, SASDataType.CHARACTER);
                    WriteContent(v.FldLbl, SASDataType.CHARACTER);
                    lstrTmp = dicQVAL.ElementAt(dtRow.QVAL).Key;
                    WriteContent(lstrTmp, SASDataType.CHARACTER);
                    WriteContent(v.QORIG, SASDataType.CHARACTER);
                }

                // QEVAL
                WriteContent("", SASDataType.CHARACTER);
            }

            return recordlength;
        }

        // use Data Reader
        protected long ExportCRFFldDataToDM(DataTable dtTable, SdtmSection secInfo)
        {
            object lobjFldVal = null;
            SdtmVariable v = null;
            string lstrCLNm = string.Empty;
            Dictionary<string, Int64> ldicSeq = secInfo.ldicSeqNumSubID;//Key:SubjectID, First 32 bits(low)-Seq, Last 32 bits -SubjectID index
            string lstrSubjecID = string.Empty;
            Dictionary<string, SdtmVariable> dicVars = secInfo.dicDomVars;
            int iRowSeq = 0;
            int lintTmp = 0;
            string lstrIDValFldNm = string.Empty;
            SdtmVariable varTmp = null;
            if (dicVars.TryGetValue("REQ.SEQ", out varTmp))
                lstrIDValFldNm = "REQ.SEQ";// varTmp.Sdtm Var Name; // 

            int lintDmVarsCnt = dicVars.Count;
            int iDTRowIdx = -1;
            int iVarIdx = -1;
            //Write Content2 Write Content = null;
            //AddRow2 AddRow = null;
            bool bIsGrpVar = false;

            //IsMRE
            List<int> lstRowID = new List<int>();
            // Check for MRE Mapped MRE column.
            // if not mapped skip other second row onwards.
            if (secInfo.strSDTMSecNm == "VS")
                bIsGrpVar = bIsGrpVar;

            string strColNm = string.Empty;
            int  iMREColEx = -1;
            foreach (DataColumn c in dtTable.Columns)
            {
                strColNm = c.ColumnName;
                if (strColNm == "ROW_ID")
                {
                    iMREColEx = c.Ordinal;
                    break;
                }
            }

            bool bMREColMapped = false;
            if (iMREColEx != -1)
            {
                foreach (var v2 in dicVars)
                {
                    if (v2.Value.Ordinal >= 0 && v2.Value.IsMRE)
                    {
                        bMREColMapped = true;
                        break;
                    }
                }
            }
            //ROW_ID
            List<string> lstMRRidx = new List<string>();
            string lstrRowSREData = string.Empty;
            StringBuilder lstrbSREData = new StringBuilder();
            bool bSkipRow = false;
            try
            {
                foreach (DataRow dtRow in dtTable.Rows) // FieldData
                {
                    iDTRowIdx++;
                    bSkipRow = false;

                    //if (iMREColEx >= 0 && bMREColMapped == false)
                   // if (bMREColMapped)
                    {
                        // lstrRowIdx = ConvertToStr(dtRow[iMREColEx], "");
                        // if(lstrRowIdx.Length>0)
                        {
                            lstrbSREData.Clear();
                            foreach (var v7 in dicVars)
                            {
                                if (v7.Value.Ordinal >= 0)// && v7.Value.IsMRE == false)
                                {
                                    lstrbSREData.Append(ConvertToStr(dtRow[v7.Value.Ordinal], ""));
                                    lstrbSREData.Append('|');
                                }
                            }

                            lstrRowSREData = lstrbSREData.ToString();
                            if (lstMRRidx.Contains(lstrRowSREData) == false)
                                lstMRRidx.Add(lstrRowSREData);
                            else
                                bSkipRow = true;
                        }
                    }
                  


                    lstrSubjecID = string.Empty;
                    if (secInfo.bDomVarsExists && bSkipRow==false)
                    {
                        iVarIdx = -1;
                        for (int idx = 0; idx < secInfo.iMaxGrpVarsCnt; idx++)
                        {
                            iVarIdx++;

                            AddRow();
                            int iColIdx = -1;
                            foreach (var v2 in dicVars)
                            {
                                bIsGrpVar = false;
                                iColIdx++;
                                v = v2.Value;
                                if ((v.BitFlag & BF_VarInfo.GRP_FLD) == BF_VarInfo.GRP_FLD)
                                {
                                    if (v.lstGrpVars != null)
                                    {
                                        if (idx < v.lstGrpVars.Count)
                                        {
                                            bIsGrpVar = true;
                                            v = v.lstGrpVars[idx];
                                        }
                                        else
                                        {
                                            WriteToLogFile("", "Unknow error-it should not happen");
                                        }
                                    }
                                }

                                // if (lobjFldVal == "CM")
                                //    lobjFldVal = null
                                
                                lobjFldVal = null;

                                if (v.Ordinal < 0) // Non DB Fields
                                { // Special fields
                                    if ((v.BitFlag & BF_VarInfo.DEFAULT_VALUE) == BF_VarInfo.DEFAULT_VALUE)
                                        lobjFldVal = v.DefVale;

                                    // __SEQ , #SubjectWise Conter# - studyid,SiteID,SubID,VisitID,SecID,FldNm/ColNm, RowID, 
                                    if ((v.BitFlag & BF_VarInfo.SEQ) == BF_VarInfo.SEQ)
                                    {
                                        if (lstrSubjecID.Length < 1)
                                            WriteToLogFile("", "Warrning : Subject ID should come first i.e. prior to --SEQ.");
                                        else
                                        {
                                            GetSeqNumAndSubID2(secInfo, dtRow, ref lstrSubjecID, out iRowSeq, out lintTmp);
                                            lobjFldVal = iRowSeq.ToString();
                                        }
                                    }
                                }
                                else
                                {
                                    lobjFldVal = dtRow[v.Ordinal]; // DB Field Value

                                    //if (v2.Key == "REQ.VISITDY")
                                    //    lobjFldVal = "29-JAN-2017";

                                    if ((lobjFldVal == null) || (lobjFldVal == System.DBNull.Value) || (lobjFldVal.ToString().Length < 1))
                                        lobjFldVal = string.Empty;
                                    else
                                    {
                                        // handles codelist items/date/float/time data type/text/int.
                                        bool bRetVal = GetFieldValue(v.FldDataType, secInfo, ref lobjFldVal, v, false);
                                        if (bRetVal == false)// && (bIsGrpVar || idx==0))  // either unmapped or non-standard data and time variables.
                                        {
                                            // how to display unmapped group variable name in supp data set. Height unitis of trial or VSRESU.  0000
                                            if (idx == 0 || bIsGrpVar)
                                                WriteToSuppDS(false, dtRow, secInfo, lstrSubjecID, lstrIDValFldNm, iRowSeq.ToString(), v.strFldNm, ConvertToStr(lobjFldVal, ""));
                                            lobjFldVal = string.Empty;
                                        }

                                        if ((v.BitFlag & BF_VarInfo.Calc_Fld) == BF_VarInfo.Calc_Fld)
                                        {
                                            if (v2.Key == "REQ.VISITDY")
                                            {
                                                string strSceeningDate = GetFieldValue(secInfo.OrdinalEnrolementDate, dtRow, "");
                                                string strVisitDate = ConvertToStr(lobjFldVal, "");
                                                int iRetVal = -1;
                                                if (CalculateVisitDays(strSceeningDate, strVisitDate, out iRetVal))
                                                    lobjFldVal = iRetVal.ToString();
                                            }
                                        }

                                        if ((v.BitFlag & BF_VarInfo.LOOK_DATA) == BF_VarInfo.LOOK_DATA)
                                        {
                                            if (v2.Key == "REQ.VISITNUM")
                                            {
                                                int iViSeqVal = ConvertToInt(lobjFldVal, -1);
                                                if (iViSeqVal != -1)
                                                {
                                                    if (secInfo.dicVisits.TryGetValue(iViSeqVal, out iViSeqVal))
                                                        lobjFldVal = iViSeqVal.ToString();
                                                }
                                            }
                                        }

                                        if ((v.BitFlag & BF_VarInfo.APPEND_DATA) == BF_VarInfo.APPEND_DATA)
                                        {
                                            if (v2.Key == "REQ.USUBJID")
                                            {
                                                lstrSubjecID = lobjFldVal.ToString();
                                                lobjFldVal = v.DefVale + lstrSubjecID;
                                            }
                                        }
                                    } // end of if condition - not null
                                }

                                //Write Field Value to file.
                                WriteContent(ConvertToStr(lobjFldVal, ""), v.CDiskDataType, iColIdx);
                            } // end of for loop - Vars
                        } // end of for loop - group variables
                    } // end of if cond - bDomVarsExists

                    if (lintDmVarsCnt < 1)
                        GetSeqNumAndSubID2(secInfo, dtRow, ref lstrSubjecID, out iRowSeq, out lintTmp);

                    //Write Unmapped fiels data to supplimentory dataset.
                    WriteToSuppDS(true, dtRow, secInfo, lstrSubjecID, lstrIDValFldNm, iRowSeq.ToString(), string.Empty, string.Empty);
                } // end of for loop - data rows.
            }
            catch (Exception ex)
            {
                return 0;
            }
            return 0;
        }

        static internal bool GetTimeInISO8601Format(string pstrTime, ref string pstrNewTime)
        {
            if (pstrTime == null || pstrTime == "")
            {
                pstrNewTime = "";
                return true;
            }

            try
            {
                int iLen = pstrTime.Length;
                int hh =0 , mm = 0, ss = 0;
                // Check : in time and its valid format
                if (iLen == 4)
                {
                    hh = Convert.ToInt32(pstrTime.Substring(0, 2));
                    mm = Convert.ToInt32(pstrTime.Substring(2, 2));
                }
                else if(iLen == 6)
                {
                    hh = Convert.ToInt32(pstrTime.Substring(0, 2));
                    mm = Convert.ToInt32(pstrTime.Substring(2, 2));
                    ss = Convert.ToInt32(pstrTime.Substring(4, 2));
                }

                // Try converting the fld time data  to identify error that are not handled, .net framework will handle
                TimeSpan ts = new TimeSpan(hh, mm, ss);

                // no exception means valide time so return time in text format
                pstrNewTime = string.Format("{0:00}:{1:00}:{2:00}", hh, mm, ss);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        static internal bool GetDDMMYYYYAsNum(string strDate, ref int l_iDate, ref int l_iMonth, ref int l_iYear)
        {
            if (strDate == "" || strDate == null)
                return false;

            string[] larrDateParts = strDate.Split('-');
            try
            {
                int pos = -1;
                string[] Months = new string[] { "999", "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
                string strMonth = (string)larrDateParts[1];
                strMonth = strMonth.Trim().ToUpper();
                for (pos = 0; pos < Months.Length; pos++)
                {
                    if (strMonth.CompareTo(Months[pos]) == 0)
                    {
                        l_iMonth = pos;
                        l_iDate = (int)Convert.ChangeType(larrDateParts[0], typeof(int));
                        l_iYear = (int)Convert.ChangeType(larrDateParts[2], typeof(int));
                        return true;
                    }
                }
                return false;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                return false;
            }
        }

        static internal bool GetDateInISO8601Format(string strDate, DataType strOldDateType, ref string pstrNewData)
        {
            // ISO8601 format - 2003-12-15
            // Verify how partial data is stored in DB.

            if (strDate == "" || strDate == null)
            {
                pstrNewData = "";
                return true;
            }

            string l_strNewDateFormat = "";

            PARTIALDATA bfDate = PARTIALDATA.DF_INVALID;
            int l_iDate = 0, l_iMonth = 0, l_iYear = 0;
            Hashtable l_htDateStrings = new Hashtable();

            try
            {
                switch (strOldDateType)
                {
                    case DataType.DateMMDDYYY:
                        l_htDateStrings = SplitString(strDate, Convert.ToString("/"));
                        l_iMonth = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                        l_iDate = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
                        l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                        break;
                    case DataType.DateDDMMYYYY:
                        l_htDateStrings = SplitString(strDate, Convert.ToString("/"));
                        l_iMonth = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
                        l_iDate = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                        l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                        break;
                    case DataType.DateYYYYMMDD:
                        l_htDateStrings = SplitString(strDate, Convert.ToString("/"));
                        l_iMonth = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
                        l_iDate = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                        l_iYear = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                        break;
                    case DataType.DateDDMMMYYYY:
                        {
                            l_htDateStrings = SplitString(strDate, Convert.ToString("-"));
                            int pos = -1;
                            string[] Months = new string[] { "999", "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC" };
                            string strMonth = (string)l_htDateStrings[1];
                            strMonth = strMonth.Trim().ToUpper();
                            for (pos = 0; pos < Months.Length; pos++)
                            {
                                if (strMonth.CompareTo(Months[pos]) == 0)
                                    break;
                            }

                            if (pos == 0)
                                l_iMonth = 99; //Partial month
                            else if (pos >= Months.Length)
                                l_iMonth = 77;// invalide month
                            else
                                l_iMonth = pos;

                            l_iDate = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                            l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                            break;
                        }
                }

                if (l_iMonth == 999)
                    l_iMonth = 99;

                if (l_iMonth != 99)
                {
                    if (l_iMonth >= 1)
                    {
                        if (l_iMonth > 12)
                            return false;
                    }
                    else
                        return false;
                    bfDate = bfDate | PARTIALDATA.DD;
                }

                if (l_iDate != 99)
                {
                    if (l_iDate >= 1)
                    {
                        if (l_iDate > 31)
                            return false;
                    }
                    else
                        return false;
                    bfDate = bfDate | PARTIALDATA.MM;
                }

                if (l_iYear != 9999)
                {
                    if (l_iYear >= 1)
                    {
                        if (l_iYear < 1900)
                            return false;

                        if (l_iYear > 9999)
                            return false;
                    }
                    else
                        return false;
                    bfDate = bfDate | PARTIALDATA.YYYY;
                }


                DateTime myDate = new DateTime(
                    l_iYear == 9999 ? 2001 : l_iYear,
                    l_iMonth == 99 ? 1 : l_iMonth,
                    l_iDate == 99 ? 1 : l_iDate); // Try converting to date format, if any error handling is missing Dot Net Frame work will take care :).

                switch (bfDate)
                {
                    case PARTIALDATA.DF_YYYYMMDD:
                        pstrNewData = string.Format("{0:0000}-{1:00}-{2:00}", l_iYear, l_iMonth, l_iDate);
                        break;
                    case PARTIALDATA.DF_YYYYMM:
                        pstrNewData = string.Format("{0:0000}-{1:00}", l_iYear, l_iMonth);
                        break;
                    case PARTIALDATA.DF_YYYYDD:
                        pstrNewData = string.Format("{0:0000}---{1:00}", l_iYear, l_iDate);
                        break;
                    case PARTIALDATA.DF_DDMM:
                        pstrNewData = string.Format("--{0:00}-{1:00}", l_iMonth, l_iDate);
                        break;
                    case PARTIALDATA.DF_YYYY:
                        pstrNewData = string.Format("{0:0000}", l_iYear);
                        break;
                    default:
                        return false; // Non-ISO 8601 format date as per 'CDISC SDTM Implementation Guide (Version 3.1.2)'
                }
            }
            catch (ArgumentOutOfRangeException ex)
            {
                l_strNewDateFormat = ex.ToString();
                return false;
            }

            return true;
        }

        static internal Hashtable SplitString(string p_Input, string p_Delimiter)
        {
            StringTokenizer Token = new StringTokenizer(p_Input, p_Delimiter);
            Hashtable hash = new Hashtable();
            int count = 0;
            while (Token.HasMoreTokens())
            {
                hash.Add(count, Token.NextToken());
                count++;
            }
            return hash;
        }

        internal static void WriteToLogFile(string pstrTrialNm, string pstrMsg)
        {
            DatabaseExportSAS.WriteToLogFile(pstrTrialNm, pstrMsg);
        }

        public static int ConvertToInt(object Value2, int DefVal)
        {
            if (Value2 == DBNull.Value)
                return DefVal;

            if (Value2 == null)
                return DefVal;

            try
            {
                return Convert.ToInt32(Value2);
            }
            catch (Exception)
            {
                return DefVal;
            }
        }

        public static string ConvertToStr(object Value2, string DefVal)
        {
            if (Value2 == null)
                return DefVal;

            if (Value2 == DBNull.Value)
                return DefVal;
            try
            {
                return Value2.ToString();
            }
            catch (Exception)
            {
                return DefVal;
            }
        }

        public static double ConvertToDouble(object Value2, double DefVal)
        {
            if (Value2 == DBNull.Value)
                return DefVal;

            if (Value2 == null)
                return DefVal;

            try
            {
                return Convert.ToDouble(Value2);
            }
            catch (Exception)
            {
                return DefVal;
            }
        }

        public static bool ConvertToBool(object Value2, bool DefVal)
        {
            if (Value2 == DBNull.Value)
                return DefVal;

            if (Value2 == null)
                return DefVal;

            try
            {
                return Convert.ToBoolean(Value2);
            }
            catch (Exception)
            {
                return DefVal;
            }
        }

        public bool GetCodeListDetails(ref Dictionary<string, SdtmCLDtls> dicCLs, DBHelper pobjDBHelper)
        {
            try
            {
                if (dicCLs == null)
                    dicCLs = new Dictionary<string, SdtmCLDtls>();

                string lstrTCLName = string.Empty;
                string lstrTCNName = string.Empty;
                // Get Trial Code List and code names details from DB.
                using (IDataReader reader = pobjDBHelper.ExecuteDataReader("select CODELISTNAME,CODENAME,CODEVALUE from codelists", pobjDBHelper.GetConnObject()))
                {
                    if (reader != null)
                    {
                        SdtmCLDtls cl = null;

                        //Trial Code List and Code names
                        while (reader.Read())
                        {
                            lstrTCLName = reader.GetValue(0).ToString().Trim().ToUpper();
                            if (dicCLs.TryGetValue(lstrTCLName, out cl) == false)
                            {
                                cl = new SdtmCLDtls();
                                dicCLs.Add(lstrTCLName, cl);
                            }

                            //Add code names
                            SdtmCodeNameDtls cnDtls = new SdtmCodeNameDtls();
                            cnDtls.CodeName = reader.GetValue(1).ToString().Trim().ToUpper();
                            cnDtls.CodeValue = Convert.ToInt32(reader.GetValue(2).ToString().Trim());
                            if (cl.mlstCodeNms == null)
                                cl.mlstCodeNms = new List<SdtmCodeNameDtls>();

                            cl.mlstCodeNms.Add(cnDtls);
                        }
                    }
                }

                // Trail Mapped Code List Details.
                using (IDataReader drdrSdtmCL = pobjDBHelper.ExecuteDataReader("SELECT CodelistID, TrialCodeListName, SDTMCodeListName, Status FROM SDTMMappedCodeList", pobjDBHelper.GetConnObject()))
                {
                    if (drdrSdtmCL != null)
                    {
                        SdtmCLDtls cl = null;

                        //Trial Code List and Code names
                        while (drdrSdtmCL.Read())
                        {
                            lstrTCLName = drdrSdtmCL.GetValue(1).ToString().Trim().ToUpper();
                            if (dicCLs.TryGetValue(lstrTCLName, out cl) == false)
                                continue;//not mapped so conti nue.

                            //Add code names
                            cl.SDTMCLNm = drdrSdtmCL.GetValue(2).ToString().Trim().ToUpper();
                            //cl.CodelistID = Convert.ToInt32(drdrSdtmCL.GetValue(3).ToString().Trim());
                            cl.status = ConvertToInt(drdrSdtmCL.GetValue(3), 0);
                        }
                    }
                }

                // Trial Mapped Code Name Details
                using (IDataReader drdrSdtmCn = pobjDBHelper.ExecuteDataReader("SELECT cl.TrialCodeListName as TCLNM, cn.TrialCodeListValue as TCodeName, cn.SDTMCodeListValue, cn.SDTMCodeSubmissionValue, cn.Status, cn.CodeListID FROM SDTMMappedCodeListValue cn, SDTMMappedCodeList cl where cl. CodelistID = cn.CodelistID", pobjDBHelper.GetConnObject()))
                {
                    if (drdrSdtmCn != null)
                    {
                        SdtmCLDtls cl = null;

                        //Trial Code List and Code names
                        while (drdrSdtmCn.Read())
                        {
                            lstrTCLName = drdrSdtmCn.GetValue(0).ToString().Trim().ToUpper();
                            if (dicCLs.TryGetValue(lstrTCLName, out cl) == false)
                                continue;//never happens but safer side
                            lstrTCNName = drdrSdtmCn.GetValue(1).ToString().Trim().ToUpper();
                            foreach (var cn in cl.mlstCodeNms)
                            {
                                if (cn.CodeName == lstrTCNName)
                                {
                                    //cn.SDTMCodeListValue = drdrSdtmCn.GetValue(2).ToString().Trim().ToUpper();
                                    cn.CDISCSubmissionValue = drdrSdtmCn.GetValue(3).ToString().Trim().ToUpper();
                                    cn.status = ConvertToInt(drdrSdtmCn.GetValue(4), 0);
                                    break;
                                }
                            }
                        }
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }

        public void UpdateSdtmSeqForOrder(ref Dictionary<string, SdtmVariable> dicVars, string strDomNm)
        {
            // Update SeqForOrder for Variables in main group
            StringBuilder bstrWhere = new StringBuilder();
            string lstrTVarNm = string.Empty;
            // Build the where candition 
            foreach (var v in dicVars.Values)
            {
                if (v.intMapStatus != 0)
                {
                    if (bstrWhere.Length < 1)
                        bstrWhere.Append(" where ( VariableName = '--SEQ' or ");
                    else
                        bstrWhere.Append(" or ");

                    bstrWhere.Append(string.Format("VariableName = '{0}'", v.SdtmVarName));
                }
            }

            if (bstrWhere.Length > 0)
            {   // order by v.secid, cast( Seq ForOrder as INT) asc //order by  v.secid, cast(Seq ForOrder as INT) asc
                bstrWhere.AppendFormat(") and v.SecID=s.Secid and (s.DataSetName = '' or s.DataSetName='{0}') order by cast(SeqForOrder as INT) asc", strDomNm);
                string lstrSQL = "SELECT  VariableName FROM SDTM_ALLFIELDLIST v, SDTM_ALLSECTIONLIST s" + bstrWhere.ToString(); //, v.SECID as SECID, Seq ForOrder
                DBHelper lobjDBH = new DBHelper();
                DataTable dt = lobjDBH.FillDataTable(lstrSQL);
                if (dt != null && dt.Rows != null)
                {
                    int lintSeqForOrder = 0;
                    List<string> llstVars = new List<string>();
                    foreach (DataRow r in dt.Rows)
                    {
                        lstrTVarNm = r[0].ToString().Trim().ToUpper();

                        if (lstrTVarNm == "--SEQ")
                            lstrTVarNm = strDomNm + "SEQ";

                        if (llstVars.Contains(lstrTVarNm))
                            continue;

                        foreach (var v in dicVars.Values)
                        {
                            if (v.SdtmVarName == lstrTVarNm)
                            {
                                lintSeqForOrder++;
                                v.SeqForOrder = lintSeqForOrder;// ConvertToInt(r[2], varNm.Seq ForOrder);
                                break;
                            }
                        }

                        //if (dicVars.TryGetValue(lstrTVarNm, out varNm) == false)
                        //    continue;

                        llstVars.Add(lstrTVarNm);
                    }
                }
            }
        }

        public bool GetVariablesAndMappingDetails(SdtmSection secInfo, ref Dictionary<string, SdtmVariable> dicVars, DBHelper pobjDBHelper)
        {
            try
            {
                int iVerID = secInfo.iVerID;//ConvertToInt(pobjDBHelper.ExecuteScalar(string.Format("select max(versionid) from ALLSECTIONLIST where sectionname = '{0}'", secInfo.TSecNm)), -1); 
                int iSecID = secInfo.iSecId;
                SdtmVariable varNm = null;
                string lstrSecNm = secInfo.TSecNm;
                string lstrTVarNm = string.Empty;
  
                // Get ALL Trial section variable names(SRE and MRE) details from DB.
                string lstrSQL = string.Format(@"SELECT 'false' as IsMRE, FIELDLABEL, FIELDNAME, CODELIST, DATATYPE, MAXLEN, CONTROLTYPE, 1.0 as SeqForOrd, %%physloc%% AS PhysLoc 
 FROM ALLFIELDLIST where VERSIONID = {0} and sectionid={1} and CONTROLTYPE<>'MRElement'
 union 
 SELECT 'true' as IsMRE, COLUMNLABEL as FIELDLABEL,COLUMNNAME as FIELDNAME, COLUMNCODELISTNAME as CODELIST 
 ,COLUMNFIELDDATATYPE as DATATYPE, COLUMNMAXLENGTH as MAXLEN, COLUMNDATATYPE as CONTROLTYPE, COLUMNSEQUENCE + 0.1 as SeqForOrd, %%physloc%% AS PhysLoc 
 FROM ALLMRTABLECOLUMNDETAILS  where VERSIONID = {0} and tableid = (
 SELECT TABLEID FROM ALLMRTABLEDETAILS where sectionid={1} and VERSIONID={0}) order by IsMRE,PhysLoc", iVerID, iSecID);

                using (IDataReader reader = pobjDBHelper.ExecuteDataReader(lstrSQL, pobjDBHelper.GetConnObject()))
                {
                    if (reader != null)
                    {
                        bool lblnFound = false;
                        int lintSeq = 2001;
                        while (reader.Read())
                        {
                            lblnFound = false;
                            lstrTVarNm = reader.GetValue(2).ToString().Trim().ToUpper();
                            if (dicVars.TryGetValue(lstrTVarNm, out varNm) == false)
                            {
                                lblnFound = true;
                                varNm = new SdtmVariable(dicVars.Count);
                            }

                            // Initialize the variable props
                            varNm.IsMRE = ConvertToBool(reader.GetValue(0), false);
                            varNm.FldLbl = reader.GetValue(1).ToString().Trim();
                            varNm.MaxLen = ConvertToInt(reader.GetValue(5), 0);
                            varNm.FldCLNm = reader.GetValue(3).ToString().Trim();
                            varNm.SeqForOrder = lintSeq++; //ConvertToInt(reader.GetValue(7), 0) + 
                            InitControlType(ref varNm, reader.GetValue(6).ToString());
                            InitDataType(ref varNm, reader.GetValue(4).ToString());

                            if(lblnFound)
                                dicVars.Add(lstrTVarNm, varNm);
                        }
                    }
                }

                lstrSQL = string.Format("SELECT fl.FIELDNAME FROM DERIVEDFORMULA df, ALLFIELDLIST fl where df.VERSIONID=fl.VERSIONID and df.SECTIONID = fl.SECTIONID and df.FIELDID = fl.FIELDID and df.SECTIONID = {0} and df.VERSIONID = {1}", secInfo.iSecId, secInfo.iVerID);
                using (IDataReader drdrSdtmVars = pobjDBHelper.ExecuteDataReader(lstrSQL, pobjDBHelper.GetConnObject()))
                {
                    if (drdrSdtmVars != null)
                    {
                        while (drdrSdtmVars.Read())
                        {
                            lstrTVarNm = drdrSdtmVars.GetValue(0).ToString().Trim().ToUpper();
                            if (dicVars.TryGetValue(lstrTVarNm, out varNm) == false)
                                continue;
                            varNm.QORIG = "Derived";
                        }
                    }
                }

                lstrSQL = string.Format(@"SELECT TrialSecVariableName as FldNm, SDTMSecVariableName as VarNm, Origin, Role, Comments, secVars.MappedStatus, VariableGroup, VerticalGroup, Core, CodeSubmissionValue 
  FROM SDTMMappedSecVariable secVars, SDTMMappedSec sec where secVars.SDTMSecID = sec.SDTMID and sec.TrialSecName= '{0}'", lstrSecNm);

                using (IDataReader drdrSdtmVars = pobjDBHelper.ExecuteDataReader(lstrSQL, pobjDBHelper.GetConnObject()))
                {
                    if (drdrSdtmVars != null)
                    {
                        while (drdrSdtmVars.Read())
                        {
                            lstrTVarNm = drdrSdtmVars.GetValue(0).ToString().Trim().ToUpper();
                            if (dicVars.TryGetValue(lstrTVarNm, out varNm) == false)
                                continue;
                           
                            // Initialize the variable props
                            varNm.SdtmVarName = drdrSdtmVars.GetValue(1).ToString().Trim();
                            varNm.intMapStatus = ConvertToInt(drdrSdtmVars.GetValue(5), 0);

                            // Vertical struct variables
                            varNm.GrpCLForVS = ConvertToStr(drdrSdtmVars.GetValue(6), ""); // VariableGroup - Codelist name(VSTESTCD) 
                            varNm.VGrpForVS = ConvertToInt(drdrSdtmVars.GetValue(7), 0); // VerticalGroup - 1 or 0
                            varNm.GrpCNForVS = ConvertToStr(drdrSdtmVars.GetValue(9), ""); // CodeSubmissionValue - HEIGHT

                            varNm.QORIG = ConvertToStr(drdrSdtmVars.GetValue(2), varNm.QORIG);
                            if (varNm.QORIG.Length < 1)
                                varNm.QORIG = "CRF Page";

                            varNm.Role = drdrSdtmVars.GetValue(3).ToString().Trim();
                            varNm.Core = drdrSdtmVars.GetValue(8).ToString().Trim();
                        }
                    }
                }

                foreach (var vn in dicVars)
                {
                    if (vn.Value.SdtmVarName.Length < 1)
                        vn.Value.SdtmVarName = vn.Key;
                }

                // Fetch lable from CTAdmin ALL Fld List table
                //// Load these variable from CTAdmin sdtmallfldlist
                //not needed because we need to take trial labels only for submission for both mapped and unmapped - varNm.SdtmVarLbl = drdrSdtmVars.GetValue().ToString().Trim();
                //varNm.ControlledTerm = drdrSdtmVars.GetValue().ToString().Trim();
                //varNm.Seq ForOrder = ConvertToDouble(drdrSdtmVars.GetValue(), 0.0);
                //varNm.ObservationClass = drdrSdtmVars.GetValue().ToString().Trim();
                UpdateSdtmSeqForOrder(ref dicVars, secInfo.strSDTMSecNm);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }

        public delegate bool MyDelegate<T>(ref T pobj, IDataReader re);
        public delegate bool DicDelegate<T>(ref Dictionary<string, T> pObj, IDataReader re);

        public bool LoadObjectFromDB<T>(ref DBHelper pobjDBHelper, string lstrSQL, ref T pObj, MyDelegate<T> del1)
        {
            try
            {
                using (IDataReader reader = pobjDBHelper.ExecuteDataReader(lstrSQL, pobjDBHelper.GetConnObject()))
                {
                    if (reader != null)
                    {
                        while (reader.Read())
                        {
                            if (del1(ref pObj, reader) == false)
                                break;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }

        public bool LoadKeyValFromDB<T>(ref DBHelper pobjDBHelper, string lstrSQL, ref Dictionary<string, T> pObj, DicDelegate<T> del1)
        {
            try
            {
                using (IDataReader reader = pobjDBHelper.ExecuteDataReader(lstrSQL, pobjDBHelper.GetConnObject()))
                {
                    if (reader != null)
                    {
                        while (reader.Read())
                        {
                            if (del1(ref pObj, reader) == false)
                                break;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }

        public bool FillVisitList(ref Dictionary<string, int> pObj, IDataReader re)
        {
            try
            {
                int iVal = ConvertToInt(re.GetValue(0), 0);
                string lstrNm = ConvertToStr(re.GetValue(1), "").Trim().ToUpper();
                pObj[lstrNm] = iVal;
            }
            catch (Exception ex)
            {
                WriteToLogFile("", "Not able to parse visit id and name, Please check." + ex.Message);
            }
            return true;
        }

        public bool FillVisitList(ref SdtmSection pObjSecInfo, IDataReader re)
        {
            try
            {
                int iVal = ConvertToInt(re.GetValue(0), 0);
                //string lstrNm = ConvertToStr(re.GetValue(1), "").Trim().ToUpper();
                pObjSecInfo.dicVisits[iVal] = ++pObjSecInfo.iTmpID;
            }
            catch (Exception ex)
            {
                WriteToLogFile("", "Not able to parse visit id and name, Please check." + ex.Message);
            }
            return true;
        }

        public bool GetValueFromDB(ref DBHelper pobjDBHelper, string lstrSQL, ref string pstrVal)
        {
            try
            {
                object lobjTmp = pobjDBHelper.ExecuteScalar(lstrSQL);
                if (lobjTmp == DBNull.Value || lobjTmp == null)
                    return false;

                pstrVal = lobjTmp.ToString().Trim();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }

        internal static void InitDataType(ref SdtmVariable fld, string strDataType)
        {
            strDataType = strDataType.Trim().ToLower();// this field is either codelistname or datatype for field
            if (strDataType == "t" || strDataType == "text") // "T";
                fld.FldDataType = DataType.Text;
            else if (strDataType == "i" || strDataType == "integer") //"I";
                fld.FldDataType = DataType.Integer;
            else if (strDataType == "f" || strDataType == "float")  // "F";
                fld.FldDataType = DataType.Float;
            else if (strDataType == "e" || strDataType == "date(dd-mmm-yyyy)") // "E";
                fld.FldDataType = DataType.DateDDMMMYYYY;
            else if (strDataType == "c" || strDataType == "date(dd-mm-yyyy)")
                fld.FldDataType = DataType.DateDDMMYYYY;// "C";            
            else if (strDataType == "d" || strDataType == "date(mm-dd-yyyy)") //"D";
                fld.FldDataType = DataType.DateMMDDYYY;
            else if (strDataType == "y" || strDataType == "date(yyyy-mm-dd)") //"Y";
                fld.FldDataType = DataType.DateYYYYMMDD;
            else if (strDataType == "h" || strDataType == "time(hhmm)") //"H";
                fld.FldDataType = DataType.Time;
            else
                fld.FldDataType = DataType.INVALID_DATA_TYPE;
            //else if (fld.CtrlType == ControlType.MreElement)
            //    fld.FldDataType = "M";
            if (fld.CtrlType == ControlType.Paragraph || fld.CtrlType == ControlType.Static)
                fld.FldDataType = DataType.Text;
        }

        internal static void InitControlType(ref SdtmVariable varNm, string strCtrlType)
        {
            strCtrlType = strCtrlType.Trim().ToLower();
            if (strCtrlType == "edit" || strCtrlType == "textbox" || strCtrlType == "derived field")
            {
                varNm.CtrlType = ControlType.Textbox;
                //if (strCtrlType == "derived field")
                //    fld.m_lIsDerived = 1;
            }
            else if (strCtrlType == "numericscale")
                varNm.CtrlType = ControlType.NumericScale;
            else if (strCtrlType == "grouping slider")
                varNm.CtrlType = ControlType.GroupingSlider;
            else if (strCtrlType == "slider")
                varNm.CtrlType = ControlType.Slider;
            else if (strCtrlType == "listbox")
                varNm.CtrlType = ControlType.Listbox;
            else if (strCtrlType == "combobox")
                varNm.CtrlType = ControlType.Combobox;
            else if (strCtrlType == "multiline")
                varNm.CtrlType = ControlType.Multiline;
            else if (strCtrlType == "radio" || strCtrlType == "radiobutton" || strCtrlType == "radio group")
                varNm.CtrlType = ControlType.Radio;
            else if (strCtrlType == "smileys")
                varNm.CtrlType = ControlType.Smileys;
            else if (strCtrlType == "imagemap-singleselect" || strCtrlType == "imagemap-multiselect")
            {
                if (strCtrlType == "imagemap-singleselect")
                    varNm.CtrlType = ControlType.ImageMapSingleSelect;
                else
                    varNm.CtrlType = ControlType.ImageMapMultiSelect;
            }
            else if (strCtrlType == "check" || strCtrlType == "checkbox" || strCtrlType == "checkbox group")
                varNm.CtrlType = ControlType.Checkbox;
            else if (strCtrlType == "paragraph")
                varNm.CtrlType = ControlType.Paragraph;
            else if (strCtrlType == "static label")
                varNm.CtrlType = ControlType.Static;
            else if (strCtrlType == "mrelement")
                varNm.CtrlType = ControlType.MreElement;
            else
                varNm.CtrlType = ControlType.INVALID_CTRL_TYPE;
        }

        bool FillSdtmSecObject(ref SdtmSection pobj, IDataReader re)
        {
            try
            {
                pobj.iSecId = ConvertToInt(re.GetValue(0), -1);
                pobj.iVerID = ConvertToInt(re.GetValue(1), -1);
                pobj.strSDTMSecNm = re.GetValue(2).ToString().Trim();
                pobj.intMapStatus = ConvertToInt(re.GetValue(3), -1);

                if (pobj.strSDTMSecNm == null || pobj.strSDTMSecNm.Trim().Length < 1)
                    pobj.strSDTMSecNm = pobj.TSecNm; 

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return false;
        }

        public SdtmVariable AddFeildToList2(ref List<SdtmVariable> pLstVars, string pstrFldNm, string pstrSdtmVarName, string pstrFldLbl,
            DataType dataType, int pintMaxLen, string pstrDefVal, BF_VarInfo bfFlag, double iSeqForOrd, int iVgpID = -1)
        {
            if (pLstVars == null)
                pLstVars = new List<SdtmVariable>();
            SdtmVariable lobjSdtmVar = new SdtmVariable(pLstVars.Count);
            lobjSdtmVar.FldLbl = pstrFldLbl;
            lobjSdtmVar.CtrlType = ControlType.Textbox;
            lobjSdtmVar.FldDataType = dataType;
            lobjSdtmVar.MaxLen = pintMaxLen;
            lobjSdtmVar.SdtmVarName = pstrSdtmVarName;
            lobjSdtmVar.SeqForOrder = iSeqForOrd;
            //lobjSdtmVar.SdtmVarLbl = lobjSdtmVar.FldLbl;
            lobjSdtmVar.intMapStatus = 1;
            lobjSdtmVar.DefVale = pstrDefVal;
            if (iVgpID >= 0)
                lobjSdtmVar.VGrpForVS = iVgpID;

            lobjSdtmVar.BitFlag = bfFlag;
            pLstVars.Add(lobjSdtmVar);
            return lobjSdtmVar;
        }

        public SdtmVariable AddFeildToList(ref Dictionary<string, SdtmVariable> pdicVars, string pstrFldNm, string pstrSdtmVarName, string pstrFldLbl,
            DataType dataType, int pintMaxLen, string pstrDefVal, BF_VarInfo bfFlag)
        {
            SdtmVariable lobjSdtmVar = new SdtmVariable(pdicVars.Count);
            lobjSdtmVar.FldLbl = pstrFldLbl;
            lobjSdtmVar.CtrlType = ControlType.Textbox;
            lobjSdtmVar.FldDataType = dataType;
            lobjSdtmVar.MaxLen = pintMaxLen;
            lobjSdtmVar.SdtmVarName = pstrSdtmVarName;
            //lobjSdtmVar.SdtmVarLbl = lobjSdtmVar.FldLbl;
            lobjSdtmVar.intMapStatus = 1;
            lobjSdtmVar.DefVale = pstrDefVal;
            lobjSdtmVar.BitFlag = bfFlag;
            pdicVars.Add(pstrFldNm, lobjSdtmVar);
            return lobjSdtmVar;
        }

        public void AddMandatoryFields(ref Dictionary<string, SdtmVariable> pdicVars, ref SdtmSection psecInfo)
        {
            string lstrFldNm = string.Empty;
            // STUDYID, USUBJID, DOMAIN, and --SEQ are required in all domains based on the general observation classes
            // STUDYID 
            AddFeildToList(ref pdicVars, "REQ.STUDYID", "STUDYID", "Study Identifier", DataType.Text, 30, psecInfo.lstrStudyID,
                BF_VarInfo.DEFAULT_VALUE | BF_VarInfo.Dom_PK);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.STUDYID", "STUDYID", "Study Identifier", DataType.Text, 30, psecInfo.lstrStudyID,
                BF_VarInfo.DEFAULT_VALUE | BF_VarInfo.Dom_PK);

            // DOMAIN
            AddFeildToList(ref pdicVars, "REQ.DOMAIN", "DOMAIN", "Domain Abbreviation", DataType.Text, 2, psecInfo.strSDTMSecNm.Trim().ToUpper(),
                BF_VarInfo.DEFAULT_VALUE | BF_VarInfo.Dom_PK);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.DOMAIN", "RDOMAIN", "Domain Abbreviation", DataType.Text, 20 /* 0000 */, psecInfo.strSDTMSecNm.Trim().ToUpper(),
                BF_VarInfo.DEFAULT_VALUE | BF_VarInfo.Dom_PK);

            // USUBJID
            AddFeildToList(ref pdicVars, "REQ.USUBJID", "USUBJID", "Unique Subject Identifier", DataType.Text, 40, string.Format("{0}-", psecInfo.lstrStudyID),
                BF_VarInfo.APPEND_DATA | BF_VarInfo.Db_Fld | BF_VarInfo.Dom_PK);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.USUBJID", "USUBJID", "Unique Subject Identifier", DataType.Text, 40, string.Format("{0} - ", psecInfo.lstrStudyID),
                BF_VarInfo.APPEND_DATA | BF_VarInfo.Db_Fld | BF_VarInfo.Dom_PK);

            // --SEQ - Add only if Supp dataset exists
            // Note 0000 : Add this field only if SecCnt>1 or MrePresent 
            // SUBJECTID_SITEID_VISITID_SECTIONID_FLD.NM/ColNm_ROWID
            AddFeildToList(ref pdicVars, "REQ.SEQ", psecInfo.strSDTMSecNm + "SEQ", "Sequence Number", DataType.Integer, 8, "", BF_VarInfo.SEQ | BF_VarInfo.Dom_PK);

            // Note 0000 : Add these field only if Sec.Cnt>1
            // Suresh - add these variables only if the section exists in more than one visit.
            // VISITNUM - VISIT Sequence
            lstrFldNm = "REQ.VISITNUM";
            SdtmVariable lobjSdtmVar = new SdtmVariable(pdicVars.Count);
            lobjSdtmVar.FldLbl = "Visit Number";
            lobjSdtmVar.CtrlType = ControlType.Textbox;
            lobjSdtmVar.FldDataType = DataType.Integer;
            lobjSdtmVar.MaxLen = 8;
            lobjSdtmVar.SdtmVarName = "VISITNUM";
            lobjSdtmVar.intMapStatus = 1;
            lobjSdtmVar.BitFlag = BF_VarInfo.Dom_PK | BF_VarInfo.LOOK_DATA;
            pdicVars.Add(lstrFldNm, lobjSdtmVar);

            // VISIT NAME
            lstrFldNm = "REQ.VISIT";
            lobjSdtmVar = new SdtmVariable(pdicVars.Count);
            lobjSdtmVar.FldLbl = "Visit Name";
            lobjSdtmVar.CtrlType = ControlType.Textbox;
            lobjSdtmVar.FldDataType = DataType.Text;
            lobjSdtmVar.MaxLen = 20; //SDTM 20
            lobjSdtmVar.SdtmVarName = "VISIT";
            lobjSdtmVar.intMapStatus = 1;
            lobjSdtmVar.BitFlag = BF_VarInfo.Db_Fld | BF_VarInfo.Dom_PK;
            pdicVars.Add(lstrFldNm, lobjSdtmVar);

            // VISITDY - anned study day of the visit based upon RFSTDTC(Subject Reference Start Date/Time) in Demographics. 
            // Note VISITDY should not be populated for unplanned visits.
            lstrFldNm = "REQ.VISITDY";
            lobjSdtmVar = new SdtmVariable(pdicVars.Count);
            lobjSdtmVar.FldLbl = "Planned Study Day of Visit";
            lobjSdtmVar.CtrlType = ControlType.Textbox;
            lobjSdtmVar.FldDataType = DataType.Integer;
            lobjSdtmVar.MaxLen = 8;
            lobjSdtmVar.SdtmVarName = "VISITDY";
            lobjSdtmVar.intMapStatus = 1;
            lobjSdtmVar.BitFlag = BF_VarInfo.Calc_Fld | BF_VarInfo.Dom_PK; // Calulation field
            pdicVars.Add(lstrFldNm, lobjSdtmVar);


            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.IDVAR", "IDVAR", "Identifying Variable", DataType.Text, 8, "", BF_VarInfo.DEFAULT_VALUE);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.IDVARVAL", "IDVARVAL", "Identifying Variable Value", DataType.Text, 200, "", BF_VarInfo.DEFAULT_VALUE);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.QNAM", "QNAM", "Qualifier Variable Name", DataType.Text, 8, "", BF_VarInfo.DEFAULT_VALUE);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.QLABEL", "QLABEL", "Qualifier Variable Label", DataType.Text, 40, "", BF_VarInfo.DEFAULT_VALUE);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.QVAL", "QVAL", "Data Value", DataType.Text, 200, "", BF_VarInfo.DEFAULT_VALUE);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.QORIG", "QORIG", "Origin", DataType.Text, 12, "", BF_VarInfo.DEFAULT_VALUE);
            AddFeildToList(ref psecInfo.dicSuppDomMetadata, "REQ.QEVAL", "QEVAL", "Evaluator", DataType.Text, 200, "", BF_VarInfo.DEFAULT_VALUE);
        }

        public void MapDBColumns(ref DataTable dtTbl1, ref Dictionary<string, SdtmVariable> dicVars, SdtmSection secInfo)
        {
            string lstrColNm = string.Empty;
            SdtmVariable lobjVarT = null;

            int iColCnt = dtTbl1.Columns.Count;
            foreach (DataColumn col in dtTbl1.Columns)
            //foreach (DataRow col in dtTbl1.Rows)
            {
                lstrColNm = col.ColumnName.Trim().ToUpper();

                if (lstrColNm == "DRUGNAME")
                    iColCnt = iColCnt;

                if (col.Ordinal < 12)
                {
                    if (lstrColNm == "VISITID")
                    {
                        if (dicVars.TryGetValue("REQ.VISITNUM", out lobjVarT))
                        {
                            lobjVarT.Ordinal = col.Ordinal;
                            secInfo.ciVISITID = col.Ordinal;
                            continue;
                        }
                    }

                    if (lstrColNm == "VISITNAME")
                    {
                        if (dicVars.TryGetValue("REQ.VISIT", out lobjVarT))
                        {
                            lobjVarT.Ordinal = col.Ordinal;
                            continue;
                        }
                    }

                    if (lstrColNm == "ENROLLMENTDATE")
                    {
                        secInfo.OrdinalEnrolementDate = col.Ordinal;
                        continue;
                    }

                    if (lstrColNm == "VISITDATE")
                    {
                        if (dicVars.TryGetValue("REQ.VISITDY", out lobjVarT))
                        {
                            lobjVarT.Ordinal = col.Ordinal;
                            continue;
                        }
                    }

                    if (lstrColNm == "SUBJECTID")
                    {
                        if (dicVars.TryGetValue("REQ.USUBJID", out lobjVarT))
                        {
                            lobjVarT.Ordinal = col.Ordinal;
                            continue;
                        }
                    }

                    if (lstrColNm == "SITEIDENTIFIER")
                        secInfo.ciSiteID = col.Ordinal;
                }

                if (lstrColNm == "ROW_ID")
                    secInfo.ciROWID = col.Ordinal;

                
                if (dicVars.TryGetValue(lstrColNm, out lobjVarT))
                {
                    if(lobjVarT.Ordinal<0)
                        lobjVarT.Ordinal = col.Ordinal;
                }
                //else
                //    WriteToLogFile("", "Error - Some of the column data is missing...");
            }

            // Check any field is not mapped
            foreach (var aa in dicVars.Values)
            {
                string strSdtmFldNm = aa.SdtmVarName;
                string strFldNm = aa.strFldNm;
                if (aa.Ordinal < 0)
                {
                    //BF_VarInfo dd = ;
                    if ((aa.BitFlag & BF_VarInfo.Db_Fld) == BF_VarInfo.Db_Fld)
                        WriteToLogFile("TrialName", string.Format("Section Field is not mapped. SectionName:{0}, FieldName:{1}", secInfo.TSecNm, aa.strFldNm));
                }
            }
        }

        public class sortVariablesBySeqForOrder : IComparer<SdtmVariable>
        {
            public int Compare(SdtmVariable a, SdtmVariable b)
            {
                string aDispIdx = string.Format("{0:000}", a.SeqForOrder);
                string bDispIdx = string.Format("{0:000}", b.SeqForOrder);
                return aDispIdx.CompareTo(bDispIdx);
            }
        }

        void SortDictionaryBySeqForOrder(ref Dictionary<string, SdtmVariable> dicVars)
        {
            List<SdtmVariable> lstVars = new List<SdtmVariable>();
            foreach (var v in dicVars)
            {
                v.Value.strFldNm = v.Key;
                lstVars.Add(v.Value);
            }

            double iMaxToOffset = 0;
            // max seqOrdy of Req Fiels
            foreach (var lv2 in lstVars)
            {
                if ((lv2.BitFlag & BF_VarInfo.Dom_PK) == BF_VarInfo.Dom_PK)
                    iMaxToOffset = Math.Max(iMaxToOffset, lv2.SeqForOrder);
            }

            foreach (var lv3 in lstVars)
            {
                if ((lv3.BitFlag & BF_VarInfo.Dom_PK) != BF_VarInfo.Dom_PK)
                    lv3.SeqForOrder = lv3.SeqForOrder + iMaxToOffset;
            }

            lstVars.Sort(new sortVariablesBySeqForOrder());
            dicVars = new Dictionary<string, SdtmVariable>();
            foreach (var lv in lstVars)
                dicVars.Add(lv.strFldNm, lv);
        }

        public void SortAndGroupVariables(ref SdtmSection secInfo, ref Dictionary<string, SdtmVariable> dicVars, out Dictionary<string, SdtmVariable> dicDom, out Dictionary<string, SdtmVariable> dicSuppDom)
        {
            dicDom = null;
            dicSuppDom = null;

            List<SdtmVariable> lstDom = new List<SdtmVariable>();
            List<SdtmVariable> lstSuppDom = new List<SdtmVariable>();
            bool blnDomVarsAdded = false;
            bool blnSuppDom = false;
            foreach(var v in dicVars)
            {
                v.Value.strFldNm = v.Key;
                if(v.Value.intMapStatus==0)
                {
                    lstSuppDom.Add(v.Value);
                    blnSuppDom = true;
                }
                else
                {
                   // if((v.Value.BitFlag & BF_VarInfo.Dom_PK)==BF_VarInfo.Dom_PK)
                    //    lstSuppDom.Add(v.Value);

                    lstDom.Add(v.Value);
                }
            }

            // Standard Domain
            lstDom.Sort(new sortVariablesBySeqForOrder());
            dicDom = new Dictionary<string,SdtmVariable>();
            foreach (var ldv in lstDom)
            {
                if ((ldv.BitFlag & BF_VarInfo.Db_Fld) == BF_VarInfo.Db_Fld)
                {
                    if ((ldv.BitFlag & BF_VarInfo.Dom_PK) != BF_VarInfo.Dom_PK)
                        blnDomVarsAdded = true;
                }

                dicDom.Add(ldv.strFldNm, ldv);
            }

            secInfo.bDomVarsExists = blnDomVarsAdded;

            if (secInfo.bDomVarsExists == false)
            {
                SdtmVariable lobjTmp = null;

                if(dicVars.TryGetValue("REQ.VISITNUM", out lobjTmp))
                    lstSuppDom.Add(lobjTmp);
                if (dicVars.TryGetValue("REQ.VISIT", out lobjTmp))
                    lstSuppDom.Add(lobjTmp);
                if (dicVars.TryGetValue("REQ.VISITDY", out lobjTmp))
                    lstSuppDom.Add(lobjTmp);
            }
            
            
            // Supp Domain
            if(blnSuppDom)
            {
                lstSuppDom.Sort(new sortVariablesBySeqForOrder());
                dicSuppDom = new Dictionary<string,SdtmVariable>();
                foreach(var lv in lstSuppDom)
                    dicSuppDom.Add(lv.strFldNm, lv);
            }
        }

        public void GetGroupVariables(ref SdtmSection secInfo, out Dictionary<string, List<string>> dicGrpVars)
        {
            Dictionary<string, string> dicVarCnt = new Dictionary<string, string>();
            //Dictionary<string, SdtmVariable> ldicDMs = secInfo.dicDomVars;
            dicGrpVars = new Dictionary<string, List<string>>();
            secInfo.iMaxGrpVarsCnt = 1;//Init to default value
            //Group variables i.e. add variabls to each group.

            if (secInfo.strSDTMSecNm == "VS")
                dicVarCnt = dicVarCnt;

            foreach (var dmVar in secInfo.dicDomVars)
            {
                string lstrGrpNm = dmVar.Value.SdtmVarName.Trim().ToUpper();
                if (dmVar.Value.intMapStatus > 0 && lstrGrpNm.Length > 0) // mapped and grouped variables to be processed.
                {
                    string lstrFirstGrpVarNm = string.Empty;
                    if (dicVarCnt.TryGetValue(lstrGrpNm, out lstrFirstGrpVarNm) == false)
                        dicVarCnt.Add(lstrGrpNm, dmVar.Key.Trim().ToUpper());// Add first grp variable
                    else
                    {
                        List<string> lstGrpVarNms = null;

                        // Add Label Group Name
                        // Add VGrp Code List Name grp
                        string strVGrpCLNm = dmVar.Value.GrpCLForVS.Trim().ToUpper();
                        if (strVGrpCLNm.Length > 0)
                        {
                            if (dicGrpVars.TryGetValue(strVGrpCLNm, out lstGrpVarNms) == false)
                            {
                                if (strVGrpCLNm != "USUBJID" && strVGrpCLNm != "DOMAIN" && strVGrpCLNm != "VISITNUM" && strVGrpCLNm != "STUDYID" && strVGrpCLNm != "VISIT" && strVGrpCLNm != "VISITDY")
                                {
                                    lstGrpVarNms = new List<string>();
                                    dicGrpVars.Add(strVGrpCLNm, lstGrpVarNms);
                                }
                            }
                        }

                        // Add Name Group Name
                        // if grp field code value exits for field 
                        string strVGrpCNNm = dmVar.Value.GrpCNForVS.Trim().ToUpper();
                        if (strVGrpCNNm.Length > 0)
                        {
                            if (strVGrpCLNm.Length > 0)
                            {
                                strVGrpCNNm = strVGrpCLNm.Substring(0, strVGrpCLNm.Length - 2);
                                //Check Fiel name exists with the same name or not.

                                //Generate uniqe column name
                                string lstrTmp = strVGrpCNNm.ToUpper();
                                bool bFound = false;
                                for (int idx = 1; idx < 1024; idx++)
                                {
                                    bFound = false;
                                    foreach (var vn in secInfo.dicDomVars)
                                    {
                                        if (lstrTmp == vn.Value.SdtmVarName)
                                        {
                                            bFound = true;
                                            dmVar.Value.GrpFldNmIdx = idx;
                                            lstrTmp = string.Format("{0}{1}", strVGrpCNNm, idx);
                                            break;
                                        }
                                    }
                                    if (bFound == false)
                                    {
                                        strVGrpCNNm = lstrTmp;
                                        break;
                                    }
                                }

                                if (dicGrpVars.TryGetValue(strVGrpCNNm, out lstGrpVarNms) == false)
                                {
                                    if (strVGrpCNNm != "USUBJID" && strVGrpCNNm != "DOMAIN" && strVGrpCNNm != "VISITNUM" && strVGrpCNNm != "STUDYID" && strVGrpCNNm != "VISIT" && strVGrpCNNm != "VISITDY")
                                    {
                                        lstGrpVarNms = new List<string>();
                                        dicGrpVars.Add(strVGrpCNNm, lstGrpVarNms);
                                    }
                                }
                            }
                        }


                        //Add Result/Name group
                        if (dicGrpVars.TryGetValue(lstrGrpNm, out lstGrpVarNms) == false)
                        {
                            if (lstrGrpNm != "USUBJID" && lstrGrpNm != "DOMAIN" && lstrGrpNm != "VISITNUM" && lstrGrpNm != "STUDYID" && lstrGrpNm != "VISIT" && lstrGrpNm != "VISITDY")
                            {
                                lstGrpVarNms = new List<string>();
                                lstGrpVarNms.Add(lstrFirstGrpVarNm);
                                dicGrpVars.Add(lstrGrpNm, lstGrpVarNms);
                            }
                        }

                        if (lstGrpVarNms != null)
                        {
                            if (lstGrpVarNms.Contains(dmVar.Key.Trim().ToUpper()) == false)
                            {
                                lstGrpVarNms.Add(dmVar.Key.Trim().ToUpper());
                                secInfo.iMaxGrpVarsCnt = Math.Max(secInfo.iMaxGrpVarsCnt, lstGrpVarNms.Count);
                            }
                        }
                    }
                }
            }
        }

        public void AddMissingVarsToGroup(string strMainGrpNm, ref Dictionary<string, SdtmVariable> ldicDMs, ref Dictionary<string, List<string>> dicGrpVars)
        {
            SdtmVariable MainGrpVar;
            try
            {
                if (ldicDMs.TryGetValue(strMainGrpNm, out MainGrpVar))
                {
                    // Loop thr all the groups
                    foreach (var grp in dicGrpVars)
                    {
                        // check whether its main grp because it is already processed, other groups should be rowed as per main grp
                        if (grp.Key != strMainGrpNm)
                        {
                            SdtmVariable OthGrpVar;
                            if (ldicDMs.TryGetValue(grp.Key, out OthGrpVar))
                            {
                                //Loop thr main grp variabls and map other grp items for display in row as per VGrpID
                                foreach (var mGrpVar in MainGrpVar.lstGrpVars)
                                {
                                    bool oGrpVarFound = false;
                                    double mVGrpID = mGrpVar.VGrpForVS;
                                    foreach (var othgrpvar in OthGrpVar.lstGrpVars)
                                    {
                                        if (mVGrpID == othgrpvar.VGrpForVS)// Verify by VGrpID
                                        {
                                            othgrpvar.SeqForOrder = mGrpVar.SeqForOrder;
                                            oGrpVarFound = true;
                                            break;
                                        }
                                    }

                                    //Add the missing variable it is .
                                    if (oGrpVarFound == false)
                                        AddFeildToList2(ref OthGrpVar.lstGrpVars, "VS.Miss.BLNK.Fld", "", "", OthGrpVar.FldDataType, OthGrpVar.MaxLen, "", BF_VarInfo.DEFAULT_VALUE,
                                            mGrpVar.SeqForOrder);
                                }
                            }
                        }
                    }

                    foreach (var grp2 in dicGrpVars)
                    {
                        SdtmVariable OthGrpVar;
                        if (ldicDMs.TryGetValue(grp2.Key, out OthGrpVar))
                        {
                            OthGrpVar.lstGrpVars.Sort(new sortVariablesBySeqForOrder());
                        }
                    }
                }

                // sortVariablesBySeqForOrder

            }
            catch (Exception eX)
            {
                WriteToLogFile("", eX.Message);
            }
        }

        public void GroupVerticalStructureVariables(ref SdtmSection secInfo)
        {
            if (secInfo.intMapStatus == 0)
                return;
           //  if("DSRA"==secInfo.strSDTMSecNm)

            // Vertical grouping code here
            Dictionary<string, List<string>> dicGrpVars = null;//// Key-GrpName,Value - List of vars. Stores Grp name and its variables.
            GetGroupVariables(ref secInfo, out dicGrpVars);
            if (dicGrpVars.Count < 1) // secInfo.iMaxGrpVarsCnt<2 || 
                return;// if vertical struct not present no processing needed

            // Vertical display order(Row wise - as per the order of the variable it was created or sdtm order4display- only one group, other grp items should be rowed as per vgrp
            // code list associated variables - max control
            SdtmVariable varTmp;
            SdtmVariable varGrpVar;
            string lstrGrpNm = string.Empty;
            int iMaxCLItemsGrp = 0;
            string lstrMaxCLItemsGrpNm = string.Empty;

            try
            {
                foreach (var grp in dicGrpVars)// loop thr groups
                {
                    // Add group var to doamin list to main domain.
                    lstrGrpNm = grp.Key;
                    varGrpVar = AddFeildToList(ref secInfo.dicDomVars, lstrGrpNm, lstrGrpNm, lstrGrpNm, DataType.Text, 30 /* 0000 need to calc len */, "", BF_VarInfo.GRP_FLD | BF_VarInfo.Db_Fld);
                    if (secInfo.dicAllVars2.Keys.Contains(lstrGrpNm) == false)
                        secInfo.dicAllVars2.Add(lstrGrpNm, varGrpVar);// Add same to all var list for lookups
                    else
                        iMaxCLItemsGrp = iMaxCLItemsGrp;

                    varGrpVar.SeqForOrder = 9999;
                    foreach (var grpVar in grp.Value) // loop thr group variables and add to group variables list
                    {
                        if (secInfo.dicDomVars.TryGetValue(grpVar, out varTmp))
                        {
                            secInfo.dicDomVars.Remove(grpVar);// Remove the Group variable

                            if (varGrpVar.lstGrpVars == null)
                                varGrpVar.lstGrpVars = new List<SdtmVariable>();

                            varGrpVar.lstGrpVars.Add(varTmp); // Add the variable to Group
                            // Group column SeqForOrder as per design.
                            varGrpVar.SeqForOrder = Math.Min(varGrpVar.SeqForOrder, varTmp.SeqForOrder);

                            int iBF_CLCN = 0;

                            // if grp field code list exits for field
                            string strGrpNmLbl = varTmp.GrpCLForVS.Trim().ToUpper();
                            if (strGrpNmLbl.Length > 0)
                            {
                                iBF_CLCN = iBF_CLCN | 2;
                                if (varGrpVar.lstGrpVars.Count > iMaxCLItemsGrp)
                                {
                                    iMaxCLItemsGrp = varGrpVar.lstGrpVars.Count;
                                    lstrMaxCLItemsGrpNm = lstrGrpNm;
                                }
                            }

                            string strGrpNmForNms = string.Empty;
                            // if grp field code value exits for field 
                            string lstrVrpCN = varTmp.GrpCNForVS.Trim().ToUpper();
                            if (lstrVrpCN.Length > 0)
                            {
                                if (strGrpNmLbl.Length > 0)
                                {
                                    if (varTmp.GrpFldNmIdx < 0)
                                        strGrpNmForNms = strGrpNmLbl.Substring(0, strGrpNmLbl.Length - 2);
                                    else
                                        strGrpNmForNms = string.Format(strGrpNmLbl.Substring(0, strGrpNmLbl.Length - 2), varTmp.GrpFldNmIdx);
                                }

                                iBF_CLCN = iBF_CLCN | 1;
                                if (varGrpVar.lstGrpVars.Count > iMaxCLItemsGrp)
                                {
                                    iMaxCLItemsGrp = varGrpVar.lstGrpVars.Count;
                                    lstrMaxCLItemsGrpNm = lstrGrpNm;
                                }
                            }
                            SdtmVariable LblGrp = null;
                            switch (iBF_CLCN)  //CL only - Fld Labels only need to display
                            {
                                case 1:
                                    if (secInfo.dicDomVars.TryGetValue(strGrpNmForNms, out LblGrp))
                                    {
                                        LblGrp.SeqForOrder = varGrpVar.SeqForOrder - 0.0001;
                                        AddFeildToList2(ref LblGrp.lstGrpVars, "FLD.LBL." + varTmp.FldCLNm, "FLD.LBL." + varTmp.FldCLNm, varTmp.FldLbl,
                                         DataType.Text, 140 /* 0000 */, varTmp.FldLbl, BF_VarInfo.DEFAULT_VALUE,
                                         varTmp.SeqForOrder, varTmp.VGrpForVS);

                                    }
                                    break;
                                case 2:  // CN only - Fld Name only need to display
                                    if (secInfo.dicDomVars.TryGetValue(strGrpNmLbl, out LblGrp))
                                    {
                                        LblGrp.SeqForOrder = varGrpVar.SeqForOrder - 0.0002;
                                        AddFeildToList2(ref LblGrp.lstGrpVars, "FLD.NM." + varTmp.FldCLNm, "FLD.NM." + varTmp.FldCLNm, lstrVrpCN,
                                        DataType.Text, 140 /* 0000 */, varTmp.FldLbl, BF_VarInfo.DEFAULT_VALUE,
                                        varTmp.SeqForOrder, varTmp.VGrpForVS);
                                    }
                                    break;
                                case 3: // CL.CN both -  Label and Name needs to display

                                    if (secInfo.dicDomVars.TryGetValue(strGrpNmLbl, out LblGrp))
                                    {
                                        LblGrp.SeqForOrder = varGrpVar.SeqForOrder - 0.0002;
                                        AddFeildToList2(ref LblGrp.lstGrpVars, "FLD.NM." + varTmp.strFldNm, "FLD.NM." + lstrVrpCN, lstrVrpCN,
                                          DataType.Text, 140 /* 0000 */, lstrVrpCN, BF_VarInfo.DEFAULT_VALUE,
                                          varTmp.SeqForOrder, varTmp.VGrpForVS);
                                    }

                                    if (secInfo.dicDomVars.TryGetValue(strGrpNmForNms, out LblGrp))
                                    {
                                        LblGrp.SeqForOrder = varGrpVar.SeqForOrder - 0.0001;
                                        AddFeildToList2(ref LblGrp.lstGrpVars, "FLD.LBL." + varTmp.strFldNm, "FLD.LBL." + lstrVrpCN, varTmp.FldLbl,
                                             DataType.Text, 140 /* 0000 */, varTmp.FldLbl, BF_VarInfo.DEFAULT_VALUE,
                                             varTmp.SeqForOrder, varTmp.VGrpForVS);
                                    }
                                    break;
                                default:
                                    break;
                            }


                            // if code name only exists then add "name" group only and its SeqForOrder should be -0.0002
                            //init vgrp, ordinal, BF flag, SeqForOrder, parent grpname for ColDisplay Order

                            // if codelist and code name exits - add "lable" group  and its SeqForOrder should be -0.0001
                            // if codelist name alone given take the field  parent control field able, if CL and CN is present they code list able should be displayed.

                            //if codelist associated group then add two more group for name and lables and modify the field name, labels as per , 
                            // BF should be static text type i.e. non db field., udate VGp as well
                        }
                    }

                    // sort the rows in first group
                    // Update SeqForOrder for Variables in main group
                    //Other grps var's should be order as per first grp and vgrp value.
                }

                // Update SeqForOrder for Grp Variables Variables in main group
                UpdateSdtmSeqForOrder(ref secInfo.dicDomVars, secInfo.strSDTMSecNm);
                SortDictionaryBySeqForOrder(ref secInfo.dicDomVars);
                // Add missing row items(null) for other group variables
                AddMissingVarsToGroup(lstrMaxCLItemsGrpNm, ref secInfo.dicDomVars, ref dicGrpVars);

                //Update group variable order for display
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public bool ExportData(string strTrialName, DBHelper pobjDBHelper, string strSQL, string pstrDirPath, string strSecName, ref string strCreatedFileNames)
        {
            DataTable dtData = null;
            try
            {
                dtData = pobjDBHelper.FillDataTable(strSQL);

                #region SDTM Process Code
                //{
                Dictionary<string, SdtmVariable> dicVars = new Dictionary<string, SdtmVariable>();// Key:FieldName
                SdtmSection secInfo = new SdtmSection();
                if (GetValueFromDB(ref pobjDBHelper, "SELECT TrialName, DrugName FROM Trials", ref secInfo.lstrStudyID) == false || secInfo.lstrStudyID.Length < 1)
                {
                    MessageBox.Show("Study ID can't be blank or null.");
                    return false;
                }

                string lstrSQL = string.Format(@"select TrialSec.sectionid, TrialSec.versionid, SDTMSecName, MappedStatus from ALLSECTIONLIST TrialSec, SDTMMappedSec SdtmSec where TrialSec.sectionname = '{0}' and SdtmSec.TrialsecName = TrialSec.sectionname order by versionid desc", strSecName);
                secInfo.TSecNm = strSecName;
                LoadObjectFromDB<SdtmSection>(ref pobjDBHelper, lstrSQL, ref secInfo, FillSdtmSecObject);

                if (secInfo.dicCLs == null)
                    GetCodeListDetails(ref secInfo.dicCLs, pobjDBHelper);

                // Pull visit name, visit seq from Trial DB.
                if (secInfo.dicVisits == null)
                {
                    secInfo.dicVisits = new Dictionary<int, int>();
                    secInfo.iTmpID = 0;// Reset the ID to zero to generate from 1. 1000
                    lstrSQL = string.Format("select VISITID,VISITNAME from ALLVISITLIST where versionid={0} order by visitid asc;", secInfo.iVerID);
                    LoadObjectFromDB<SdtmSection>(ref pobjDBHelper, lstrSQL, ref secInfo, FillVisitList);
                    //LoadKeyValFromDB<int>(ref pobjDBHelper, lstrSQL, ref secInfo.dicVisits, FillVisitList);
                    //int iViSeqNum = 1001;
                    //foreach (var vi2 in secInfo.dicVisits)
                    //    vi2.Value = iViSeqNum++;
                }

                // 0000 Pull visit section details and count section cnt.
                //SELECT COUNT(VISITID) FROM ALLVISITSECTIONSLIST WHERE SECTIONID=1 AND VERSIONID=1;

                AddMandatoryFields(ref dicVars, ref secInfo); // Add mandatory Fields Export Dataset - STUDYID, DOMAIN, USUBJID.
                GetVariablesAndMappingDetails(secInfo, ref dicVars, pobjDBHelper);

                // Initialize column index for all variables.
                //MapDBColumns(ref dtSchema, ref dicVars);
                MapDBColumns(ref dtData, ref dicVars, secInfo);

                
                // Step: Sort and divide the variable as per Seq4DispOrder.
                // Order the variables as per seq number only standard domins - divide into two groups i.e. standard and supp dataset, sort the data per group.
                SortAndGroupVariables(ref secInfo, ref dicVars, out secInfo.dicDomVars, out secInfo.dicSuppDomVars);
                secInfo.dicAllVars2 = dicVars;

                GroupVerticalStructureVariables(ref secInfo);

                // Add Supp domain fields - all fields.

                // Get Mandatory Field Data from DB.

                // Acceliant Mandatory field data - SUBJECTID, SITEID, VISITNAME & VISITSE, Planned Visit Data, INVESTIGATORNAME, STATUS(Only completed), SUBJINIT, ENROLLMENTDATE.
                // Add mandatory fields to Datatable
                // Add optional required fields - add __SEQ only if supp__ domian data exists.
                // Ordinal_ColIdx, Seq ForOrder

                // Finalize the order of display of information.
                // Process data record by record data
                //}
                #endregion

                // Domain variables
                if (secInfo.bDomVarsExists)
                    OpenSheet(pstrDirPath, secInfo.strSDTMSecNm, secInfo.dicDomVars, ref strCreatedFileNames);

                if (strSecName == "VS")
                    strSecName = "VS";
                ExportCRFFldDataToDM(dtData, secInfo);
                CloseSheet();

                if (secInfo.lstSuppDmData != null && secInfo.lstSuppDmData.Count > 0)
                {
                    OpenSheet(pstrDirPath, "Supp" + secInfo.strSDTMSecNm, secInfo.dicSuppDomMetadata, ref strCreatedFileNames);
                    ExportCRFFldDataToSuppDm(secInfo);
                    CloseSheet();
                }

                return true;
            }
            catch (Exception objEx)
            {
                
                throw objEx;
            }
        }

        static internal bool CalculateVisitDays(string pstrScreeningDate, string pstrVisitDate, out int pintViDays)
        {
            pintViDays = -1;
            if (pstrVisitDate == null || pstrVisitDate.Length < 1 || pstrScreeningDate == null || pstrScreeningDate.Length < 0)
                return false;

            try
            {
                int lintScDD = -1, lintScMM = -1, lintScYYYY = -1;
                int lintViDD = -1, lintViMM = -1, lintViYYYY = -1;
                if (GetDDMMYYYYAsNum(pstrScreeningDate, ref lintScDD, ref lintScMM, ref lintScYYYY))
                {
                    if (GetDDMMYYYYAsNum(pstrVisitDate, ref lintViDD, ref lintViMM, ref lintViYYYY))
                    {
                        DateTime dtScreeningDate = new DateTime(lintScYYYY, lintScMM, lintScDD);
                        DateTime dtVisitDate = new DateTime(lintViYYYY, lintViMM, lintViDD);
                        TimeSpan t = dtVisitDate - dtScreeningDate;
                        pintViDays = t.Days;
                    }
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            return false;
        }

        //Write unmapped variable details to supp dataset.
        static public void WriteToSuppDS(bool pblnAddSuppRecords, DataRow drRow, SdtmSection secInfo, string pstrUSubId,
            string pstrIdVarNm/*Seq Fld Idx*/, string pstrIdVarVal /* Seq Val */,
            string pstrQNm/* Supp Fld Name */, string pstrQVal/* Supp Fld Val */
            )
        {
            bool lblnSuppRecords = true;
            Dictionary<string, SdtmVariable> dicVars = null;
            if (pblnAddSuppRecords)
                dicVars = secInfo.dicSuppDomVars;
            else
            {
                lblnSuppRecords = false;
                SdtmVariable lobjVar = null;
                if (secInfo.dicAllVars2.TryGetValue(pstrQNm, out lobjVar))
                {
                    dicVars = new Dictionary<string, SdtmVariable>();
                    dicVars.Add(pstrQNm, lobjVar);
                }
                else
                    WriteToLogFile("", "Error: Field doesn't exits in the current section.");
            }

            if (dicVars == null || dicVars.Count < 0)
                return;

            // Handle supp data set variable data led also.
            Dictionary<string, Int64> dicUSujId = secInfo.ldicSeqNumSubID;
            Dictionary<string, int> dicIDVARVAL = secInfo.dicIDVARVAL;
            Dictionary<string, int> dicQVAL = secInfo.dicQVAL;

            //dicUSujId

            SuppDomain objSuppDm = new SuppDomain();
            Dictionary<string, SdtmVariable> dicAllVars = secInfo.dicAllVars2;
            SdtmVariable varTmp = null;
            int lintTmp = 0;
            string lstrQNm = string.Empty;
            //foreach (var sdm in secInfo.dicSuppDomVars)
            foreach (var sdm in dicVars)
            {
                if (sdm.Value.IsMRE == false)
                {
                    string strRowID = GetFieldValue(secInfo.ciROWID, drRow, "1");
                    if (strRowID != "1")
                        continue;
                }
                
                // Initialize USUBJID member - objSuppDm.USUBJID
                pstrUSubId = string.Empty;
                GetSeqNumAndSubID2(secInfo, drRow, ref pstrUSubId, out lintTmp, out objSuppDm.USUBJID2);                

                // --SEQ Variable and its Field Value
                if (pstrIdVarNm != null && pstrIdVarNm.Length > 0)
                {
                    // Initialize IDVAR member  -   --SEQ variable name
                    if (dicAllVars.TryGetValue(pstrIdVarNm, out varTmp) == false)
                    {
                        varTmp = new SdtmVariable(dicAllVars.Count);
                        varTmp.strFldNm = pstrIdVarNm;
                        varTmp.BitFlag = BF_VarInfo.FIELD_NAME_ONLY;
                        dicAllVars.Add(pstrIdVarNm, varTmp);
                    }
                    objSuppDm.IDVAR = varTmp.VarID;

                    // Initialize IDVARVAL member  - --SEQ Value
                    //objSuppDm.IDVARVAL = lintTmp;
                    if (dicIDVARVAL.TryGetValue(lintTmp.ToString(), out objSuppDm.IDVARVAL) == false)
                    {
                        objSuppDm.IDVARVAL = dicIDVARVAL.Count;
                        dicIDVARVAL.Add(lintTmp.ToString(), objSuppDm.IDVARVAL);
                    }
                }

                // QNAME - storing bit string variables by Split
                lstrQNm = sdm.Value.strFldNm;
                if ("DRGNAME" == lstrQNm)
                    lstrQNm = lstrQNm;

                if (dicAllVars.TryGetValue(lstrQNm, out varTmp) == false)
                {
                    varTmp = new SdtmVariable(dicAllVars.Count);
                    varTmp.strFldNm = lstrQNm;
                    varTmp.BitFlag = BF_VarInfo.FIELD_NAME_ONLY;
                    dicAllVars.Add(lstrQNm, varTmp);
                }
                objSuppDm.QNAM = varTmp.VarID;


                // Value related coding needs to be done

                // Initialize QVAL member
                if (lblnSuppRecords)
                {
                    object lobjFldVal = null;

                    if (sdm.Value.Ordinal >= 0)
                    {
                        lobjFldVal = drRow[sdm.Value.Ordinal];
                        if ((lobjFldVal == null) || (lobjFldVal == System.DBNull.Value) || (lobjFldVal.ToString().Length < 1))
                        {
                            //lobjFldVal = lobjFldVal;
                            continue; //0000 uncomment this line
                        }
                        else
                            GetFieldValue(sdm.Value.FldDataType, secInfo, ref lobjFldVal, sdm.Value, false);
                    }
                    else
                    {
                        lobjFldVal = lobjFldVal;
                    }

                    pstrQVal = ConvertToStr(lobjFldVal, "");
                    if (pstrQVal.Length < 1)
                    {
                        continue; //0000 uncomment this line
                    }
                }

                if ((sdm.Value.BitFlag & BF_VarInfo.LOOK_DATA) == BF_VarInfo.LOOK_DATA)
                {
                    if (sdm.Key == "REQ.VISITNUM")
                    {
                        int iViSeqVal = ConvertToInt(pstrQVal, 0);
                        if (secInfo.dicVisits.TryGetValue(iViSeqVal, out iViSeqVal))
                            pstrQVal = iViSeqVal.ToString();
                    }
                }

                if (dicQVAL.TryGetValue(pstrQVal, out objSuppDm.QVAL) == false)
                {
                    objSuppDm.QVAL = dicQVAL.Count;
                    dicQVAL.Add(pstrQVal, objSuppDm.QVAL);
                }

                secInfo.lstSuppDmData.Add(objSuppDm);
            }
        }
    
        static internal string GetFieldValue(int ColIdx, DataRow dtRow, string defVal)
        {
            if(ColIdx<0)
                return defVal;

            try
            {
                return ConvertToStr(dtRow[ColIdx], defVal);
            }
            catch(Exception)
            {
                WriteToLogFile("", "Column index out of bound");
            }
            return defVal;
        }

        public static bool GetSeqNumAndSubID2(SdtmSection secInfo, DataRow dtRow, ref string pstrSubNm, out int iRowSeq, out int pintSubID)
        {
            iRowSeq = 1;
            pintSubID = secInfo.ldicSeqNumSubID2.Count;
            Dictionary<string, SdtmVariable> dicVars = secInfo.dicAllVars2;
            
            //Try to fetch the data from row recordset
            if (pstrSubNm.Length < 1)
            {
                SdtmVariable varTmp = null;
                if (dicVars.TryGetValue("REQ.USUBJID", out varTmp))
                {
                    if (varTmp.Ordinal >= 0)
                        pstrSubNm = ConvertToStr(dtRow[varTmp.Ordinal], "");
                }
            }

            if (pstrSubNm.Length < 1)
            {
                WriteToLogFile("", "Error : Required field Subject ID is missing.");
                return false;
            }
            else
            {
                SdtmSeqID lintTmp = null;
                iRowSeq = -1;

                string strSiteID = GetFieldValue(secInfo.ciSiteID, dtRow, "");
                string strVisitID = GetFieldValue(secInfo.ciVISITID, dtRow, "");
                string strRowID = GetFieldValue(secInfo.ciROWID, dtRow, "1");
                //string lstrKeyFldValUpdated = string.Format("{0}.{1}.{2}.{3}", strSiteID, strVisitID, strRowID);

                if(secInfo.ldicSeqNumSubID2.TryGetValue(pstrSubNm, out lintTmp)==false)
                {
                    lintTmp = new SdtmSeqID();
                    lintTmp.intIdx = secInfo.ldicSeqNumSubID2.Count; 
                    secInfo.ldicSeqNumSubID2.Add(pstrSubNm,  lintTmp);
                }
                pintSubID = lintTmp.intIdx;
                string lstrKeyForSeq = string.Format("{0}.{1}.{2}", strSiteID, strVisitID, strRowID);
                if (lintTmp.DicRowID.TryGetValue(lstrKeyForSeq, out iRowSeq))
                    return true;

                iRowSeq = lintTmp.iLastSeqID + 1;
                lintTmp.DicRowID.Add(lstrKeyForSeq, iRowSeq);
                lintTmp.iLastSeqID = iRowSeq;
                // SeqID Key(Generate unique SeqID per "CRFObjecID,SiteID,VISITID,SECID,ROWID". if present return else generate new - max + 1.

                // SRE dup Data (SRE MRE combination) - CRFObjecID,SiteID,VISITID,SECID,FLDNM,ROWID
                 //SiteID,VISITID,FLDNM,ROWID
            }

            return true;
        }

        static internal bool GetFieldValue(DataType fldDataType, SdtmSection secInfo, ref object lobjFldVal, SdtmVariable v, bool bSuppDm)
        {
            if (fldDataType == DataType.Time)
            {
                string lstrTimeInIOS8601Fromat = string.Empty;
                if (GetTimeInISO8601Format(lobjFldVal.ToString(), ref lstrTimeInIOS8601Fromat))
                    lobjFldVal = lstrTimeInIOS8601Fromat;
                else
                {
                    if (bSuppDm == false)
                        return false;
                }
            }
            else if (fldDataType == DataType.DateDDMMMYYYY || fldDataType == DataType.DateDDMMYYYY ||
                fldDataType == DataType.DateMMDDYYY || fldDataType == DataType.DateYYYYMMDD)
            {
                string lstrDateInIOS8601Fromat = string.Empty;
                if (GetDateInISO8601Format(lobjFldVal.ToString(), fldDataType, ref lstrDateInIOS8601Fromat))
                    lobjFldVal = lstrDateInIOS8601Fromat;
                else
                {
                    if (bSuppDm == false)
                        return false;
                }
            }
            else if (fldDataType == DataType.Integer && v.CtrlType != ControlType.Textbox)
            {
                //CodeList Associated and integer data type values needs to be transformed. like checkbox, radio, combo,listbox data needs to be transformed.
                string lstrCLNm = v.FldCLNm.Trim().ToUpper();
                if (lstrCLNm == "NONE" || lstrCLNm == "NULL" || lstrCLNm == "") { }
                else
                {
                    // other than check and radion control validation write here.
                    int iFldCodeValue = ConvertToInt(lobjFldVal, -1);
                    if (iFldCodeValue >= 0)
                    {
                        SdtmCLDtls clItems = null;
                        if (secInfo.dicCLs.TryGetValue(lstrCLNm, out clItems))
                        {
                            foreach (var c in clItems.mlstCodeNms)
                            {
                                if (c.CodeValue == iFldCodeValue)
                                {
                                    //if (c.status == 1 || bSuppDm)
                                    if (c.status == 1)
                                        lobjFldVal = c.CDISCSubmissionValue;
                                    else
                                        lobjFldVal = c.CodeName;

                                    // return true; // uncomment this line after testing 0000000

                                    if (c.status == 1 || bSuppDm)
                                        return true;
                                    else
                                        return false;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        protected void ProcessMetaData(Dictionary<string, SdtmVariable> dicVars)
        {
            long size = 0;
            string fieldName = string.Empty;
            DataType fldDataType = DataType.INVALID_DATA_TYPE;
            
            foreach (var v in dicVars.Values)
            {
                fieldName = v.SdtmVarName;
                if (fieldName == "SECTIONID" || fieldName == "VISITID" || fieldName == "ROW_ID")
                {
                    v.MaxLen = 8;
                    v.FldDataType = DataType.Integer;
                }

                size = Convert.ToInt64(v.MaxLen);
                fldDataType = v.FldDataType;

                if (fldDataType == DataType.Integer && v.CtrlType != ControlType.Textbox)
                {
                    size = 140;// SDTM max codelist code name length(submission value)
                    fldDataType = DataType.Text;   //treating them as Numeric.
                }

                switch (fldDataType)
                {
                    case DataType.Integer:
                    case DataType.Float:
                        v.CDiskDataType = SASDataType.NUMERIC;
                        size = 8;
                        break;
                    default: //DataType.Text:
                        if (DataType.DateDDMMMYYYY == fldDataType)
                            size = 10;

                        if (size > 200)
                            size = 200;
                        //dtype = MetaData.type.UNKNOWN;
                        v.CDiskDataType = SASDataType.CHARACTER;
                        break;
                }
                v.CDiskDataLen = Convert.ToInt16(size);
            }
        }
    }

    internal  class SdtmSASExport : SdtmExport
    {
        private BinaryWriter mbWriter = null;

        private SASHelper objSASHelper = new SASHelper();
        private NumericData ndata = new NumericData();
        private CharacterData cData = new CharacterData("");
        
        private double dblRetFldValue;
        private double dblFieldValue;

        private int recordlength = 0;
        private int[] iColLen = null;

        private const int CN_TYPE_NATIVE = 0;
        private const int CN_TYPE_XPORT = 1;
        private const int CN_TYPE_IEEEB = 2;
        private const int CN_TYPE_IEEEL = 3;

        static void Reverse(byte[] pbytArr, int pintLen)
        {
            int i, j;
            byte save;
            /*static*/
            int one = 1;

            ////#if !defined(BIG_ENDIAN) && !defined(LITTLE_ENDIAN)
            byte[] bytOne = BitConverter.GetBytes(one);
            if (bytOne[bytOne.Length - 1] == 1) //sizeof(one)
                return;
            ////#endif

            j = pintLen / 2;
            for (i = 0; i < j; i++)
            {
                save = pbytArr[i];
                pbytArr[i] = pbytArr[pintLen - i - 1];
                pbytArr[pintLen - i - 1] = save;
            }
        }

        /* int GetNativeType() -  Tries to identify the native format type. */
        static int GetNativeType()
        {
            byte[,] float_reps = {{ 0x41, 0x10, 0, 0, 0, 0, 0, 0 }, 
                                  { 0x3f, 0xf0, 0, 0, 0, 0, 0, 0 }, 
                                  { 0, 0, 0, 0, 0, 0, 0xf0, 0x3f }};
            double one = 1.00;
            byte[] byeArr = BitConverter.GetBytes(one);
            bool blnFound = false;
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    blnFound = (float_reps[i, j] == byeArr[j]);
                    if (blnFound == false)
                        break;
                }

                if (blnFound)
                    return (i + 1);
            }
            return (-1);
        }

        static void MemSet(byte[] pbytArr, byte val, int size)
        {
            for (int idx = 0; idx < size; idx++)
                pbytArr[idx] = val;
        }

        static void MemoryCopy(byte[] bytArrDst, int idxDstStart, byte[] bytArrSrc, int idxSrcStart, int size)
        {
            for (int idx = 0; idx < size; idx++)
            {
                bytArrDst[idxDstStart] = bytArrSrc[idxSrcStart];
                idxDstStart++;
                idxSrcStart++;
            }
        }

        /**
        Ieee2Xpt
        converts IEEE to transport
        rc = Ieee2Xpt(to_ieee,p_data)
        */
        static void Ieee2Xpt(byte[] pbytIeee, byte[] pbytXpt)
        {
            int shift;
            byte misschar = 0;
            int ieee_exp = 0;
            uint xport1, xport2;
            uint ieee1 = 0; //unsigned long => ulong 000
            int intSizeOfULong = 4;
            uint ieee2 = 0;
            byte[] ieee8 = new byte[8];

            pbytIeee.CopyTo(ieee8, 0);

            {
                byte[] byeieee1 = BitConverter.GetBytes(ieee1);
                byte[] byeieee2 = BitConverter.GetBytes(ieee2);
                MemoryCopy(byeieee1, intSizeOfULong - 4, ieee8, 0, 4);
                Reverse(byeieee1, intSizeOfULong);
                MemoryCopy(byeieee2, intSizeOfULong - 4, ieee8, 4, 4);
                Reverse(byeieee2, intSizeOfULong);
                ieee1 = BitConverter.ToUInt32(byeieee1, 0);
                ieee2 = BitConverter.ToUInt32(byeieee2, 0);
            }

            MemSet(pbytXpt, 0, 8);
            if (ieee8[0] == 0xff && ieee8[1] == 0xff)
            {
                misschar = (byte)~ieee8[2];
                if (misschar == 0xd2)
                    pbytXpt[0] = 0x6d;
                else
                    pbytXpt[0] = misschar;
                return;
            }

            xport1 = ieee1 & 0x000fffff;
            bool doret = true;
            if ((0 == (xport2 = ieee2)) && ieee1 == 0)
            {
                ieee_exp = 0;
                doret = false; // goto doret;
            }

            if (doret == true)
            {
                shift = (int)(ieee_exp = (int)(((ieee1 >> 16) & 0x7ff0) >> 4) - 1023) & 3;
                xport1 |= 0x00100000;
                if (shift != 0)
                {
                    xport1 = (xport1 << shift) | ((byte)(((ieee2 >> 24) & 0xe0) >> (5 + (3 - shift))));
                    xport2 <<= shift;
                }

                int iii = ((((ieee_exp >> 2) + 65) | (int)((ieee1 >> 24) & 128)) << 24);
                xport1 = xport1 | (uint)iii;
            }

            if (-260 <= ieee_exp && ieee_exp <= 248)
            {
                byte[] bytArrxport1 = BitConverter.GetBytes(xport1);
                Reverse(bytArrxport1, intSizeOfULong);
                MemoryCopy(pbytXpt, 0, bytArrxport1, intSizeOfULong - 4, 4);
                byte[] bytArrxport2 = BitConverter.GetBytes(xport2);
                Reverse(bytArrxport2, intSizeOfULong);
                MemoryCopy(pbytXpt, 4, bytArrxport2, intSizeOfULong - 4, 4);
                return;
            }
            MemSet(pbytXpt, 0xff, 8);
            if (ieee_exp > 248)
                pbytXpt[0] = 127;
            return;
        }

        static int ConvertIeeXpt(double? pdblFrom, out double pdblTo)
        {
            byte[] lbytTo = new byte[8];
            pdblTo = 0;
            if (pdblFrom == null || pdblFrom.HasValue != true)
            {
                MemSet(lbytTo, 0, 8);
                lbytTo[0] = 0x2e;
                pdblTo = BitConverter.ToDouble(lbytTo, 0);
                return 0;
            }

            byte[] lbytArrTemp = new byte[8];
            byte[] lbytArrFrom = BitConverter.GetBytes(pdblFrom.Value);

            int FromType = GetNativeType();
            int ToType = CN_TYPE_XPORT;

            switch (FromType)
            {
                case CN_TYPE_IEEEL:
                    if (ToType == CN_TYPE_IEEEL)
                        break;
                    //reverse the string
                    for (int i = 7; i >= 0; i--)
                    {
                        lbytArrTemp[7 - i] = lbytArrFrom[i]; //This changes the IEEEL fromat lbytTo IEEEB format
                    }
                    lbytArrFrom = lbytArrTemp;
                    FromType = CN_TYPE_IEEEB; //mark the lbytArrFrom type as IEEEB
                    break;
                case CN_TYPE_XPORT:
                case CN_TYPE_IEEEB:
                    break;
                default:
                    return -1;
            }

            switch (ToType)
            {
                case CN_TYPE_XPORT:
                case CN_TYPE_IEEEB:
                case CN_TYPE_IEEEL:
                    break;
                default:
                    return -2;
            }

            if (FromType == ToType)
            {
                lbytArrFrom.CopyTo(lbytTo, 0);
                pdblTo = BitConverter.ToDouble(lbytTo, 0);
                return 0;
            }

            switch (FromType)
            {
                case CN_TYPE_IEEEB:
                    if (ToType == CN_TYPE_XPORT)
                        Ieee2Xpt(lbytArrFrom, lbytTo);
                    else
                        lbytArrFrom.CopyTo(lbytTo, 0);
                    break;
                case CN_TYPE_XPORT:
                    //xpt2ieee(lbytArrFrom, lbytTo);
                    break;
            }

            if (ToType == CN_TYPE_IEEEL)
            {
                lbytTo.CopyTo(lbytArrTemp, 0);
                for (int i = 7; i >= 0; i--)
                {
                    lbytTo[7 - i] = lbytArrTemp[i];
                }
            }
            pdblTo = BitConverter.ToDouble(lbytTo, 0);
            return 0;
        }

        //Override methods      
        internal override bool OpenBook(string pstrDirPath, string lstrFileName)
        {
            return true;
        }

        internal override bool CloseBook()
        {
            return true;
        }

        protected override bool OpenSheet(string pstrDirPath, string lstrSecName, Dictionary<string, SdtmVariable> dicVars, ref string strCreatedFileNames)
        {
            string lstrFileNm = string.Format(pstrDirPath, lstrSecName);
            strCreatedFileNames = strCreatedFileNames + Path.GetFileName(lstrFileNm) + ",";
            
            string strCurrTime = System.DateTime.Now.ToString("ddMMMyy:hh:mm:ss");
            mbWriter = new BinaryWriter(new FileStream(lstrFileNm, FileMode.Create));
            CharacterData elementMemberHeader = objSASHelper.createMemberHeader();
            CharacterData elementDescriptorHeader = objSASHelper.createDescriptorHeader();
            CharacterData elementMemberHeaderData = objSASHelper.createMemberHeaderData(lstrSecName, "SAS 6", "WIN.NT", strCurrTime);
            CharacterData elementDateModified = objSASHelper.createDateModified(strCurrTime);
            CharacterData elementObservationHeader = objSASHelper.createObservationHeader();
            CharacterData elementNameStr = objSASHelper.createNameStrHeader(Convert.ToInt16(dicVars.Count));

            objSASHelper.createStandardHeaders(strCurrTime, mbWriter);
            elementMemberHeader.writeContents(mbWriter);
            elementDescriptorHeader.writeContents(mbWriter);
            elementMemberHeaderData.writeContents(mbWriter);
            elementDateModified.writeContents(mbWriter);
            elementNameStr.writeContents(mbWriter);

            // ******************** Write the field meta data ****************************
            UpdateMetaData(dicVars);

            //Write the pad byes - Metadata header should be multiples of 80 bytes.
            CharacterData objPadElement = objSASHelper.mf_createPadding(dicVars.Count * 140);
            objPadElement.writeContents(mbWriter);

            //write the observation header
            elementObservationHeader.writeContents(mbWriter);

            //Write the Data
           // long recordlength = WriteFieldDataToXpt(dtblData, secInfo, bWriter);

            return true;
        }     

        protected override void UpdateMetaData(Dictionary<string, SdtmVariable> dicVars)
        {
            ProcessMetaData(dicVars);

            long offset = 0;
            long size = 0, lActualCnt = 0;
            string fieldName = string.Empty;
            MetaData objMeta = new MetaData();
            iColLen = new int[dicVars.Values.Count];
            foreach (var v2 in dicVars.Values)
            {
                objMeta.init();
                size = v2.CDiskDataLen;
                objMeta.setName(v2.SdtmVarName);
                objMeta.setLabel(v2.FldLbl);
                if (v2.CDiskDataType == SASDataType.CHARACTER)
                    objMeta.setType(MetaData.type.CHARACTER);
                else
                    objMeta.setType(MetaData.type.NUMERIC);

                objMeta.setVariableLength(v2.CDiskDataLen);
                objMeta.setVariableIndex(Convert.ToInt16(lActualCnt));
                objMeta.setFormatFieldLength((short)0);
                objMeta.setPositionInObservation(offset);
                offset += size;

                //Write the Field Meta data.
                objMeta.writeContents(mbWriter);
                iColLen[lActualCnt] = (int)size;
                lActualCnt++;
            }
        }

        protected override bool WriteContent(string pstrFldVal, SASDataType dataType, int iColIdx = -1)
        {
            if (mbWriter == null)
                return true;

            if (iColIdx >= 0)
            {
                if(iColIdx!=mintColIdx)
                    mintColIdx = iColIdx;
            }

            if (iColLen != null && mintColIdx >= iColLen.Length)
                return false;

            
            int pintLen = iColLen[mintColIdx];
            int pintColIdx = mintColIdx; 
            // 0000 remove this line
            if (pstrFldVal.Length > pintLen)
                pstrFldVal = pstrFldVal.Substring(0, pintLen);

            mintColIdx++;

            if ((pstrFldVal == null) || (pstrFldVal.ToString().Length < 1))
            {
                if (dataType == SASDataType.NUMERIC)
                    ndata.Init();
                else
                    cData.Init("", pintLen);
            }
            else
            {
                if (dataType == SASDataType.NUMERIC)
                {
                    dblFieldValue = Convert.ToDouble(pstrFldVal);
                    ConvertIeeXpt(dblFieldValue, out dblRetFldValue);
                    ndata.Init(dblRetFldValue);
                }
                else
                    cData.Init(pstrFldVal, pintLen);
            }

            if(pintLen!=cData.getSize())
                pintLen = pintLen;

            if (dataType == SASDataType.NUMERIC)
            {
                ndata.WriteContents(mbWriter);
                recordlength = recordlength + ndata.getSize();
            }
            else
            {
                cData.writeContents(mbWriter);
                recordlength = recordlength + cData.getSize();
            }
            return true;
        }

        protected override bool CloseSheet()
        {
            if (mbWriter == null)
                return true;

            //Write the pad byes - Field data should be multiples of 80 bytes.
            cData = objSASHelper.mf_createPadding(recordlength);
            cData.writeContents(mbWriter);

            //Flush the data
            mbWriter.Flush();
            mbWriter.Close();
            mbWriter = null;
            //iColLen
            recordlength = 0;
            return true;
        }

        protected override void AddRow()
        {
            mintColIdx = 0;
        }
    }

    internal class SdtmXlsExport : SdtmExport
    {
        System.IO.StreamWriter excelDoc = null;

        protected override bool WriteContent(string pstrFldVal, SASDataType dataType, int iColIdx = -1)
        {
            if (excelDoc == null)
                return true;

            if ((pstrFldVal == null) || (pstrFldVal.ToString().Length < 1))
            {
                excelDoc.Write("<Cell ss:StyleID=\"StringLiteral\">" + "<Data ss:Type=\"String\">");
                excelDoc.Write("");
                excelDoc.Write("</Data></Cell>");
            }
            else
            {
                if (dataType == SASDataType.NUMERIC)
                {
                    excelDoc.Write("<Cell ss:StyleID=\"Integer\">" +
                        "<Data ss:Type=\"Number\">");
                    excelDoc.Write(pstrFldVal.ToString());
                    excelDoc.Write("</Data></Cell>");

                    //Flot data
                    //case "System.Decimal":
                    //case "System.Double":
                    //    excelDoc.Write("<Cell ss:StyleID=\"Decimal\">" +
                    //        "<Data ss:Type=\"Number\">");
                    //    excelDoc.Write(x[y].ToString());
                    //    excelDoc.Write("</Data></Cell>");
                    //    break;
                }
                else
                {
                    string XMLstring = pstrFldVal.ToString();
                    XMLstring = XMLstring.Trim();
                    XMLstring = XMLstring.Replace("&", "&amp;");
                    XMLstring = XMLstring.Replace(">", "&gt;");
                    XMLstring = XMLstring.Replace("<", "&lt;");
                    XMLstring = XMLstring.Replace("'", "&apos;");
                    XMLstring = XMLstring.Replace("\"", "&quot;");
                    excelDoc.Write("<Cell ss:StyleID=\"StringLiteral\">" +
                        "<Data ss:Type=\"String\">");
                    excelDoc.Write(XMLstring);
                    excelDoc.Write("</Data></Cell>");
                }
            }

            return true;
        }

        internal override bool OpenBook(string pstrDirPath, string lstrFileName)
        {
            string strFileNameWithPath = string.Format(pstrDirPath, lstrFileName);
            excelDoc = new System.IO.StreamWriter(strFileNameWithPath, true);
            const string startExcelXML = "<xml>\r\n<Workbook " +
                      "xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"\r\n" +
                      " xmlns:o=\"urn:schemas-microsoft-com:office:office\"\r\n " +
                      "xmlns:x=\"urn:schemas-microsoft-com:office:" +
                      "excel\"\r\n xmlns:ss=\"urn:schemas-microsoft-com:" +
                      "office:spreadsheet\">\r\n <Styles>\r\n " +
                      "<Style ss:ID=\"Default\" ss:Name=\"Normal\">\r\n " +
                      "<Alignment ss:Vertical=\"Bottom\"/>\r\n <Borders/>" +
                      "\r\n <Font/>\r\n <Interior/>\r\n <NumberFormat/>" +
                      "\r\n <Protection/>\r\n </Style>\r\n " +
                      "<Style ss:ID=\"BoldColumn\">\r\n <Font " +
                      "x:Family=\"Swiss\" ss:Bold=\"1\"/>\r\n </Style>\r\n " +
                      "<Style     ss:ID=\"StringLiteral\">\r\n <NumberFormat" +
                      " ss:Format=\"@\"/>\r\n </Style>\r\n <Style " +
                      "ss:ID=\"Decimal\">\r\n <NumberFormat " +
                      "ss:Format=\"0\"/>\r\n </Style>\r\n " +
                      "<Style ss:ID=\"Integer\">\r\n <NumberFormat " +
                      "ss:Format=\"0\"/>\r\n </Style>\r\n <Style " +
                      "ss:ID=\"DateLiteral\">\r\n <NumberFormat " +
                      "ss:Format=\"mm/dd/yyyy;@\"/>\r\n </Style>\r\n " +
                      "</Styles>\r\n ";

            excelDoc.Write(startExcelXML);

            return true;
        }

        internal override bool CloseBook()
        {
            const string endExcelXML = "</Workbook>";
            //if (strPos == "L" || strPos == "O")
            {
                excelDoc.Write(endExcelXML);
            }

            excelDoc.Close();
            return true;
        }

        protected override bool OpenSheet(string pstrDirPath, string lstrSecName, Dictionary<string, SdtmVariable> dicVars, ref string strCreatedFileNames)
        {
            string lstrFileNm = string.Format(pstrDirPath, lstrSecName);
            strCreatedFileNames = strCreatedFileNames + Path.GetFileName(lstrFileNm) + ",";
            //Add sheet.
            string strXMLReadOnly = "NO"; // 943_0000 
            if (strXMLReadOnly == "YES")
                excelDoc.Write("<Worksheet ss:Name=\"" + lstrSecName + "\" ss:Protected=\"1\">");
            else
                excelDoc.Write("<Worksheet ss:Name=\"" + lstrSecName + "\">");

            excelDoc.Write("<Table>");
            mintBF = mintBF | 2;
            //Add Field data
            UpdateMetaData(dicVars);
            return true;
        }

        protected override void UpdateMetaData(Dictionary<string, SdtmVariable> dicVars)
        {
            if((mintBF & 2) != 2)
                return;
            ProcessMetaData(dicVars);
            //Write Column Headers
            excelDoc.Write("<Row>");
            foreach(var v in dicVars.Values)
            {
                excelDoc.Write("<Cell ss:StyleID=\"BoldColumn\"><Data ss:Type=\"String\">");
                excelDoc.Write(v.SdtmVarName);
                excelDoc.Write("</Data></Cell>");
            }
            excelDoc.Write("</Row>");
        }

        protected override bool CloseSheet()
        {
            if ((mintBF & 2) != 2)
                return true;

            if ((mintBF & 1) == 1)
            {
                mintBF = mintBF - 1;
                excelDoc.Write("</Row>");
            }

            mintBF = mintBF - 2;
            excelDoc.Write("</Table>");
            excelDoc.Write(" </Worksheet>");
            return true;
        }

        protected override void AddRow()
        {
            if ((mintBF & 2) != 2)
                return;

            if((mintBF&1)==1)
                excelDoc.Write("</Row>");

            mintBF = mintBF | 1;
            excelDoc.Write("<Row>"); //ID=" + rowCount + "
        }
    }
}

