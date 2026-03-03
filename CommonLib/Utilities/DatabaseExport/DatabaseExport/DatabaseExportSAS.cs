/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Database Export
File Name : DatabaseExportSAS.cs
Type : Business Object
Description : This class helps to export the data in SAS format.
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
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.IO;
using System.Collections;
using System.Data.Odbc;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.DatabaseExport
{
    public class DatabaseExportSAS
    {
        BinaryWriter bWriter = null;
        public const int CN_TYPE_NATIVE = 0;
        public const int CN_TYPE_XPORT = 1;
        public const int CN_TYPE_IEEEB = 2;
        public const int CN_TYPE_IEEEL = 3;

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

        // converts a native double to IBM mainframe floating-point numbers and stored in 8 bytes.
        // on success returns 0 othersize non-zero.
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

        public static void WriteToLogFile(string pstrTrialNm, string pstrMsg)
        {
            //try
            //{
            //    //LogHandler.Acc`LogHandler.LogMessage(pstrTrialNm, pstrMsg);
            //}
            //catch { }

            try
            {
                StreamWriter strmWriter = new StreamWriter("c:\\SDTM.txt", true);
                strmWriter.WriteLine(DateTime.Now.ToString() + " TrialName : " + pstrTrialNm + " Msg : " + pstrMsg);
                strmWriter.Flush();
                strmWriter.Close();
            }
            catch { }
        }


        public bool ExportDataToSAS(string strTrialName, DBHelper pobjDBHelper, string strSQL, string strFileNameWithPath, string strSecName)
        {
            WriteToLogFile("UTBSDTM", strSQL);

            DataTable dtData = null;
            SASHelper objSASHelper = null;
            string strDataToDump = string.Empty;
            //strFileNameWithPath = "C:\\A.xpt";
            bWriter = new BinaryWriter(new FileStream(strFileNameWithPath, FileMode.Create));
            string strCurrTime = System.DateTime.Now.ToString("ddMMMyy:hh:mm:ss");
            try
            {
                IDbConnection dconGroup = pobjDBHelper.GetConnObject();
                IDataReader drdrGroup = null;
                objSASHelper = new SASHelper();
                dtData = pobjDBHelper.FillDataTable(strSQL);
                objSASHelper.createStandardHeaders(strCurrTime, bWriter);
                DataSet objDSet = new DataSet();
                objDSet.Tables.Add(dtData);
                drdrGroup = pobjDBHelper.ExecuteDataReader(strSQL, dconGroup);
                DataTable dtSchema = drdrGroup.GetSchemaTable();
                //BugIDE1832 - Default Value is coming for NULL Integer Fields and NULL Date Fields.
                //bvelu, May 10,2017.
                Hashtable htSectionFieldLst = new Hashtable();
                htSectionFieldLst = GetSectionFieldList(pobjDBHelper, strSecName);

                //Hashtable htSecFldCodeLstDetails = new Hashtable();
                //htSecFldCodeLstDetails = GetSectionFieldAndCodelist(pobjDBHelper, strSecName);

                Hashtable htSectionMRFieldLst = new Hashtable();
                htSectionMRFieldLst = GetSectionMRFieldList(pobjDBHelper, strSecName);
                

                //DataTable dtSchema = objDBMgr.RetrieveSchema(strConnectionString,str SQL);
                //added hashtable for Field list to verify the data type of each fields (Date Types are i) MMDDYYYY ii) DDMMYYYY iii) DDMONYYYY iv) YYYYDDMM
                //Field List hashtable will be passed to "Extract Data and Extract Meta Data to write into SAS format".
                //bvelu, May 23rd,2016.
                createDataset(strSecName.ToUpper(), strCurrTime, objDSet, dtSchema, htSectionFieldLst, htSectionMRFieldLst);
                bWriter.Flush();
                bWriter.Close();
                return true;
            }
            catch (Exception objEx)
            {
                bWriter.Flush();
                bWriter.Close();
                throw objEx;
            }
        }

        //added hashtable for Field list to verify the data type of each fields (Date Types are i) MMDDYYYY ii) DDMMYYYY iii) DDMONYYYY iv) YYYYDDMM
        //Field List hashtable will be passed to "Extract Data and Extract Meta Data to write into SAS format".
        //bvelu, May 23rd,2016.
        private void createDataset(string sectionName, string dateTime, DataSet dtSet, DataTable dtSchema, Hashtable htFieldList, Hashtable htMRFieldList)
        {
            Hashtable metaDataList = new Hashtable();
            SASHelper objSASHelper = new SASHelper();
            CharacterData elementMemberHeader = objSASHelper.createMemberHeader();
            CharacterData elementDescriptorHeader = objSASHelper.createDescriptorHeader();
            CharacterData elementMemberHeaderData = objSASHelper.createMemberHeaderData(sectionName, "SAS 6", "WIN.NT", dateTime);
            CharacterData elementDateModified = objSASHelper.createDateModified(dateTime);
            CharacterData elementObservationHeader = objSASHelper.createObservationHeader();
            metaDataList = mf_extractMetaData(dtSchema, htFieldList, htMRFieldList, sectionName);
            CharacterData elementNameStr = objSASHelper.createNameStrHeader(Convert.ToInt16(metaDataList.Count));

            elementMemberHeader.writeContents(bWriter);
            elementDescriptorHeader.writeContents(bWriter);
            elementMemberHeaderData.writeContents(bWriter);
            elementDateModified.writeContents(bWriter);
            elementNameStr.writeContents(bWriter);

            Hashtable OrderedMetaDataList = objSASHelper.GetOrderedMetaList(metaDataList);
            for (int item = OrderedMetaDataList.Count - 1; item >= 0; item--)
            {
                MetaData data = (MetaData)OrderedMetaDataList[item];
                data.writeContents(bWriter);
            }
            CharacterData objPadElement = objSASHelper.mf_createPadding(metaDataList.Count * 140);
            objPadElement.writeContents(bWriter);
            elementObservationHeader.writeContents(bWriter);
            Hashtable DataHash = mf_extractData(dtSet, metaDataList, htFieldList, htMRFieldList);
            int Count = DataHash.Count;

            long recordlength = 0;
            for (int item = 0; item < DataHash.Count; item++)
            {
                if (DataHash[item].GetType().ToString().IndexOf("NumericData") > -1)
                {
                    NumericData nData = (NumericData)DataHash[item];
                    nData.WriteContents(bWriter);
                    recordlength = recordlength + nData.getSize();
                }
                else
                {
                    CharacterData cData = (CharacterData)DataHash[item];
                    cData.writeContents(bWriter);
                    recordlength = recordlength + cData.getSize();
                }
            }
            objPadElement = objSASHelper.mf_createPadding(recordlength);
            objPadElement.writeContents(bWriter);
        }

        //added hashtable for Field list to verify the data type of each fields (Date Types are i) MMDDYYYY ii) DDMMYYYY iii) DDMONYYYY iv) YYYYDDMM
        //bvelu, May 23rd,2016.
        private Hashtable mf_extractData(DataSet dtSet, Hashtable OrderedMetaDataList, Hashtable htSecFieldLst, Hashtable htSecMRFieldLst)
        {
            Hashtable hashData = new Hashtable();
            int Counter = 0;
            if ((dtSet.Tables[0] != null) && (dtSet.Tables[0].Rows.Count > 0))
            {
                DataTable dtTable = dtSet.Tables[0];
                int fieldCount = dtTable.Columns.Count;
                long recordCount = dtTable.Rows.Count;
                recordCount = 0;
                foreach (DataRow dtRow in dtTable.Rows)
                {
                    for (int i = 0; i < fieldCount; i++)
                    {
                        string strDataType = "";
                        string strCodeList = "";
                        string strPartialDate = "";
                        char[] splitCode = new char[] { '$' }; //if you have more then one split sign you can add here
                        string[] output;

                        string fieldName = dtTable.Columns[i].ColumnName.ToString();
                        MetaData data = (MetaData)OrderedMetaDataList[i];
                        short dataType = data.getType();
                        object fieldValue = dtRow[i];
                        //added Enrolllment date and visitdate as Date Formats for SAS Type
                        //bvelu, June 10th,2016.
                        if (fieldName == "ENROLLMENTDATE" || fieldName == "VISITDATE")
                            strDataType = "E";
                        else if (fieldName == "SECTIONID" || fieldName == "VISITID" || fieldName == "ROW_ID")
                            strDataType = "I";
                        else
                            strDataType = "";
                        object objDataType = htSecFieldLst[fieldName];

                        if (objDataType == null)
                            objDataType = htSecMRFieldLst[fieldName];

                        if (objDataType != null)
                        {
                            string origInput = objDataType.ToString();
                            output = origInput.Split(splitCode, StringSplitOptions.None);
                            strDataType = output[0];
                            strCodeList = output[1];
                            strPartialDate = output[2];
                        }
                        //else
                          //  strDataType = dtTable.Rows[i][5].ToString();
                        //Added Partial Date as Part of SAS Export
                        //bvelu, July 6th,2017

                        if ((strDataType == "D" || strDataType == "C" || strDataType == "Y" || strDataType == "E") && strPartialDate != "1")
                        {
                            if (fieldValue != null)
                            {
                                try
                                {
                                    char chDataType = (char)strDataType.ToCharArray().GetValue(0);
                                    DateTime dCurentDate = new DateTime(1983, 02, 18);
                                    DateTime dateReference = new DateTime(1960, 01, 01);
                                    DateTime dtValue = new DateTime();
                                    string strFieldValue = fieldValue.ToString();

                                    string strResult = DateConversionToMMDDYYYY(strFieldValue, chDataType, ref dtValue);

                                    if (strResult == "")
                                    {
                                        TimeSpan t = dtValue - dateReference;
                                        int dSe = t.Days;
                                        fieldValue = dSe;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    int x1 = -1;
                                }
                            }
                            NumericData ndata;
                            if ((fieldValue != null) && (fieldValue != System.DBNull.Value))
                            {
                                double dblFieldValue = Convert.ToDouble(fieldValue);
                                double dblRetFldValue;
                                ConvertIeeXpt(dblFieldValue, out dblRetFldValue);
                                ndata = new NumericData(dblRetFldValue);
                            }
                            else
                            {
                                ndata = new NumericData();
                            }
                            hashData.Add(Counter, ndata);
                        }
                        else if ((strDataType == "D" || strDataType == "C" || strDataType == "Y" || strDataType == "E") && strPartialDate == "1")
                        {
                            //Added Partial Date as Part of SAS Export
                            //bvelu, July 6th,2017
                            CharacterData cData;
                            if ((fieldValue != null) && (fieldValue != System.DBNull.Value) && fieldValue.ToString().Length > 0)
                            {
                                cData = new CharacterData(fieldValue.ToString(), data.getVariableLength());
                            }
                            else
                            {
                                cData = new CharacterData("", data.getVariableLength());
                            }
                            hashData.Add(Counter, cData);
                        }
                        else if (dataType == Convert.ToInt16(MetaData.type.NUMERIC))
                        {
                            if ((strCodeList == "None" || strCodeList == "NULL" || strCodeList == "") && (strDataType != "H"))
                            {
                                //treating them as Numeric.
                                NumericData ndata;
                                if ((fieldValue != null) && (fieldValue != System.DBNull.Value))
                                {
                                    double dblFieldValue = Convert.ToDouble(fieldValue);
                                    double dblRetFldValue;
                                    ConvertIeeXpt(dblFieldValue, out dblRetFldValue);
                                    ndata = new NumericData(dblRetFldValue);
                                }
                                else
                                {
                                    ndata = new NumericData();
                                }
                                hashData.Add(Counter, ndata);
                            }
                            else
                            {
                                //treating them as Codelist associated Variables.    
                                CharacterData cData;
                                if ((fieldValue != null) && (fieldValue != System.DBNull.Value) && fieldValue.ToString().Length > 0)
                                {
                                    cData = new CharacterData(fieldValue.ToString(), data.getVariableLength());
                                }
                                else
                                {
                                    cData = new CharacterData("", data.getVariableLength());
                                }
                                hashData.Add(Counter, cData);
                            }
                        }
                        else
                        {
                            CharacterData cData;
                            if ((fieldValue != null) && (fieldValue != System.DBNull.Value) && fieldValue.ToString().Length > 0)
                            {
                                cData = new CharacterData(fieldValue.ToString(), data.getVariableLength());
                            }
                            else
                            {
                                cData = new CharacterData("", data.getVariableLength());
                            }
                            hashData.Add(Counter, cData);
                        }
                        Counter++;
                    }
                    recordCount++;
                }
            }
            return hashData;
        }

        //added hashtable for Field list to verify the data type of each fields (Date Types are i) MMDDYYYY ii) DDMMYYYY iii) DDMONYYYY iv) YYYYDDMM
        //bvelu, May 23rd,2016.
        private Hashtable mf_extractMetaData(DataTable dtTable, Hashtable htSecFieldDtls, Hashtable htSecMRFieldDtls, string strSectionName)
        {
            long offset = 0;
            int count = dtTable.Rows.Count;
            long size = 0, lActualCnt = 0;
            string fieldName = "";
            string dataType = "";
            MetaData.type dtype;
            Hashtable objMetaHash = new Hashtable();
            
            for (int i = 0; i < count; i++)
            {
                MetaData objMeta = new MetaData();
                fieldName = dtTable.Rows[i][0].ToString();

                string strDataType = "";
                string strCodeList = "";
                string strPartialDate = "";
                char[] splitCode = new char[] { '$' }; //if you have more then one split sign you can add here
                string[] output;

                string temp = dtTable.Columns[0].ColumnName.ToString();
                temp = dtTable.Columns[5].ColumnName.ToString();
                temp = dtTable.Columns[2].ColumnName.ToString();

                dataType = dtTable.Rows[i][5].ToString();
                size = Convert.ToInt64(dtTable.Rows[i][2]);
                objMeta.setName(fieldName);
                objMeta.setLabel(fieldName);
                //added Enrolllment date and visitdate as Date Formats for SAS Type
                if (fieldName == "ENROLLMENTDATE" || fieldName == "VISITDATE")
                    strDataType = "E";
                else if (fieldName == "SECTIONID" || fieldName == "VISITID" || fieldName == "ROW_ID")
                    strDataType = "I";
                else
                    strDataType = "";
                object objDataType = htSecFieldDtls[fieldName];
                if (objDataType == null)
                    objDataType = htSecMRFieldDtls[fieldName];
                if (objDataType != null)
                {
                    string origInput = objDataType.ToString();
                    output = origInput.Split(splitCode, StringSplitOptions.None);
                    strDataType = output[0];
                    strCodeList = output[1];
                    strPartialDate = output[2];

                    if (strDataType == "I")
                    {
                        //if the field list is integer and codelist associated, treat it as Character only.
                        //Other than that field list (without codelist), treat them as Numeric
                        if (strCodeList == "None" || strCodeList == "NULL" || strCodeList == "")
                            strDataType = strDataType.ToString();   //treating them as Numeric.
                        else
                            strDataType = dtTable.Rows[i][5].ToString();    // treating them as Character field.
                    }
                    else if (strDataType == "F")   //if it is float or Time, go with Numeric
                    {
                        strDataType = strDataType.ToString(); //treating them as Numeric.
                    }
                    else if (!(strDataType == "D" || strDataType == "C" || strDataType == "Y" || strDataType == "E"))
                        strDataType = dtTable.Rows[i][5].ToString();
                    else if (strDataType == "H")
                    {
                        strDataType = dtTable.Rows[i][5].ToString();
                    }
                    else if (strPartialDate == "1")
                        strDataType = dtTable.Rows[i][5].ToString();
                }
                
                switch (strDataType)
                {
                    case "System.Decimal":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        break;
                    case "T":
                        dtype = MetaData.type.UNKNOWN;
                        size = 8;
                        break;
                    case "I":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        break;
                    case "F":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        break;
                    case "D":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        objMeta.setFormatName("MMDDYY");
                        objMeta.setInputFormatName("MMDDYY");
                        break;
                    case "C":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        objMeta.setFormatName("DDMMYY");
                        objMeta.setInputFormatName("DDMMYY");
                        break;
                    case "Y":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        objMeta.setFormatName("YYMMDD");
                        objMeta.setInputFormatName("YYMMDD");
                        break;
                    case "E":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        objMeta.setFormatName("DATE");
                        objMeta.setInputFormatName("DATE");
                        break;
                    case "H":
                        dtype = MetaData.type.NUMERIC;
                        size = 8;
                        break;
                    default:
                        dtype = MetaData.type.CHARACTER;
                        break;
                }
                objMeta.setType(dtype); //ntype, may be 1 - Numeric, 2 - Character, 3 - Unknown
                objMeta.setVariableLength(Convert.ToInt16(size));//nlng
                objMeta.setVariableIndex(Convert.ToInt16(lActualCnt));//nvar0

                objMeta.setFormatFieldLength((short)0); //nfl
                objMeta.setPositionInObservation(offset);   //npos
                offset += size;
                objMetaHash.Add(i, objMeta);
                lActualCnt++;
            }
            return objMetaHash;
        }

        public Hashtable GetSectionFieldList(DBHelper pobjDBHelper, string strSectionName)
        {
            DataTable dtFieldDetails = null;
            try
            {
                //Added Partial Date as Part of SAS Export
                //bvelu, July 6th,2017
                //SELECT fl.fieldname, fl.datatype from allfieldlist fl, allsectionlist sl where sl.sectionid = fl.sectionid and (sl.sectionname = 'Demography' or sl.sectionid = 0)
                string strQuery = "SELECT fl.fieldname as fieldname, fl.datatype,fl.codelist,fl.PARTIALDATE from allfieldlist fl, allsectionlist sl where sl.sectionid = fl.sectionid and (sl.sectionname = '" + strSectionName + "' or sl.sectionid = 0)";
                dtFieldDetails = new DataTable();
                dtFieldDetails = pobjDBHelper.FillDataTable(strQuery);
                return FormHashTable(dtFieldDetails, 0);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        //BugIDE1832 - Default Value is coming for NULL Integer Fields and NULL Date Fields.
        //bvelu, May 10,2017.
        public Hashtable GetSectionMRFieldList(DBHelper pobjDBHelper, string strSectionName)
        {
            DataTable dtMRFieldDetails = null;
            try
            {
                //Added Partial Date as Part of SAS Export
                //bvelu, July 6th,2017
                //SELECT AMC.COLUMNNAME, AMC.COLUMNFIELDDATATYPE FROM ALLMRTABLECOLUMNDETAILS AMC, ALLSECTIONLIST SL, ALLMRTABLEDETAILS AMR
                //WHERE SL.SECTIONID = AMR.SECTIONID AND AMR.TABLEID = AMC.TABLEID AND (SL.SECTIONNAME = 'BLMRE' OR SL.SECTIONID = 0)
                string strQuery = "SELECT AMC.COLUMNNAME, AMC.COLUMNFIELDDATATYPE,AMC.COLUMNCODELISTNAME,AMC.PARTIALDATE FROM ALLMRTABLECOLUMNDETAILS AMC, ALLSECTIONLIST SL, ALLMRTABLEDETAILS AMR ";
                strQuery = strQuery + "WHERE SL.SECTIONID = AMR.SECTIONID AND AMR.TABLEID = AMC.TABLEID AND (SL.SECTIONNAME = '" + strSectionName + "' or sl.sectionid = 0)";
                dtMRFieldDetails = new DataTable();
                dtMRFieldDetails = pobjDBHelper.FillDataTable(strQuery);
                return FormHashTable(dtMRFieldDetails, 0);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        public Hashtable GetSectionFieldAndCodelist(DBHelper pobjDBHelper, string strSectionName)
        {
            DataTable dtFieldCodelistDet = null;
            try
            {
                //SELECT fl.fieldname, fl.datatype from allfieldlist fl, allsectionlist sl where sl.sectionid = fl.sectionid and (sl.sectionname = 'Demography' or sl.sectionid = 0)
                string strQuery = "SELECT fl.fieldname as fieldname, fl.codelist from allfieldlist fl, allsectionlist sl where sl.sectionid = fl.sectionid and (sl.sectionname = '" + strSectionName + "' or sl.sectionid = 0)";
                dtFieldCodelistDet = new DataTable();
                dtFieldCodelistDet = pobjDBHelper.FillDataTable(strQuery);
                return FormHashTable(dtFieldCodelistDet, 1);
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
                    //Added Partial Date as Part of SAS Export
                    //bvelu, July 6th,2017
                    if (flag == 0)
                        ht.Add(drow[0].ToString(), drow[1].ToString() + "$" + drow[2].ToString() + "$" + drow[3].ToString());
                    else
                        ht.Add(drow[0].ToString(), drow[1].ToString());
                }
            }
            return ht;
        }

        private string DateConversionToMMDDYYYY(string strDate, char strOldDateType, ref DateTime myDate)
        {
            if (strDate == "")
                return "Empty Date";

            string l_strNewDateFormat = "";

            int l_iDate = 0, l_iMonth = 0, l_iYear = 0;
            Hashtable l_htDateStrings = new Hashtable();


            switch (strOldDateType)
            {
                case 'D':
                    l_htDateStrings = SplitString(strDate, Convert.ToString("/"));
                    l_iMonth = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                    l_iDate = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
                    l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                    break;
                case 'C':
                    l_htDateStrings = SplitString(strDate, Convert.ToString("/"));
                    l_iMonth = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
                    l_iDate = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                    l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                    break;
                case 'Y':
                    l_htDateStrings = SplitString(strDate, Convert.ToString("/"));
                    l_iMonth = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
                    l_iDate = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                    l_iYear = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                    break;
                case 'E':
                    {
                        l_htDateStrings = SplitString(strDate, Convert.ToString("-"));
                        int i, pos = 0;
                        string[] Months = new string[] { "JAN", "FEB", "MAR", "APR", "MAY", "JUN", "JUL", "AUG", "SEP", "OCT", "NOV", "DEC", "999" };
                        string strMonth = (string)l_htDateStrings[1];
                        strMonth = strMonth.ToUpper();
                        for (i = 0; i < 12; i++)
                        {
                            if (strMonth.CompareTo(Months[i]) == 0)
                            {
                                pos = i;
                                break;
                            }
                        }
                        l_iMonth = pos + 1;
                        l_iDate = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
                        l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
                        break;
                    }

            }

            if (l_iMonth >= 1)
            {
                if (l_iMonth > 12)
                    return l_strNewDateFormat = "Err- Invalid Month";
            }
            else
                return l_strNewDateFormat = "Err- Invalid Month";

            if (l_iDate >= 1)
            {
                if (l_iDate > 31)
                    return l_strNewDateFormat = "Err- Invalid Date";
            }
            else
                return l_strNewDateFormat = "Err- Invalid Date";

            if (l_iYear >= 1)
            {
                if (l_iYear < 1900)
                    return l_strNewDateFormat = "Err- Invalid Year";

                if (l_iYear > 9999)
                    return l_strNewDateFormat = "Err- Invalid Year";
            }
            else
                return l_strNewDateFormat = "Err- Invalid Year";

            try
            {
                myDate = new DateTime(l_iYear, l_iMonth, l_iDate);

            }
            catch (ArgumentOutOfRangeException ex)
            {
                l_strNewDateFormat = ex.ToString();
                return l_strNewDateFormat = "Err- Invalid Date! Enter date in MM/DD/YYYY format";
            }
            return l_strNewDateFormat;
        }

        private Hashtable SplitString(string p_Input, string p_Delimiter)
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
    }
}
