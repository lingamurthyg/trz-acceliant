/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : DerivedFieldParser.cs
Type : Business Object 
Description : This class is used to parse the derived field value.
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Jul-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.IO;
using System.Collections;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
namespace Acceliant.CoreLibrary
{
    public class DerivedFieldParser
    {
        string strLanguage = string.Empty;
        string strTrialName = string.Empty;
        GlobalizationManager objGlobalization = new GlobalizationManager();
        string lstrResourceDesc = string.Empty;
        public DerivedFieldParser(string pstrTrialName, string pstrLanguage)
        {
            strTrialName = pstrTrialName;
            strLanguage = pstrLanguage;
        }

        public string FormulaParser(string strFormula)
        {
            string strResult = string.Empty;
            string strTemp = string.Empty;
            string strTemp2 = string.Empty;
            string strError = string.Empty;
            int intLength, intIndex1, intIndex2;
            intLength = strFormula.Length;
            int l_iMathFun = 0, l_iDateFun = 0;

            int l_iUnitConvert = 0, l_iTypeCon = 0;
            intIndex1 = 0; intIndex2 = 0;
            double dblWeight = 0.0;
            double dblHeight = 0.0;
            double dblFirstVal, dblSecondVal, dblFinal;
            try
            {
                if (strFormula.IndexOf("SUM") == 0)
                    l_iMathFun = 5;
                else if (strFormula.IndexOf("ADD") == 0)
                    l_iMathFun = 1;
                else if (strFormula.IndexOf("SUBTRACT") == 0)
                    l_iMathFun = 2;
                else if (strFormula.IndexOf("MULTIPLY") == 0)
                    l_iMathFun = 3;
                else if (strFormula.IndexOf("DIVIDE") == 0)
                    l_iMathFun = 4;
                else if (strFormula.IndexOf("AVERAGE") == 0)
                    l_iMathFun = 6;

                else if (strFormula.IndexOf("MIN") == 0)
                    l_iMathFun = 7;
                else if (strFormula.IndexOf("MAX") == 0)
                    l_iMathFun = 8;

                else if (strFormula.IndexOf("DATECONVERT") == 0)
                    l_iDateFun = 1;
                else if (strFormula.IndexOf("AGE") == 0)
                    l_iDateFun = 2;

                else if (strFormula.IndexOf("KGSTOGMS") == 0)
                    l_iUnitConvert = 1;
                else if (strFormula.IndexOf("KGSTOLBS") == 0)
                    l_iUnitConvert = 2;
                else if (strFormula.IndexOf("GMSTOMGMS") == 0)
                    l_iUnitConvert = 3;
                else if (strFormula.IndexOf("FTTOCM") == 0)
                    l_iUnitConvert = 4;
                else if (strFormula.IndexOf("CMTOFT") == 0)
                    l_iUnitConvert = 5;
                else if (strFormula.IndexOf("LBSTOKGS") == 0)
                    l_iUnitConvert = 6;
                else if (strFormula.IndexOf("INTTODBL") == 0)
                    l_iTypeCon = 1;
                else if (strFormula.IndexOf("DBLTOINT") == 0)
                    l_iTypeCon = 2;
                else if (strFormula.IndexOf("BMI_KG_AND_MT") == 0)
                {
                    intIndex1 = strFormula.IndexOf("(", 0, intLength);
                    intIndex2 = strFormula.IndexOf(")", 0, intLength);
                    strTemp = strFormula.Substring(intIndex1 + 1, (intIndex2 - intIndex1) - 1);
                    string[] arrSPlit = strTemp.Split(',');
                    dblWeight = Convert.ToDouble(arrSPlit[0]);
                    dblHeight = Convert.ToDouble(arrSPlit[1]);
                    dblFirstVal = dblWeight;
                    dblSecondVal = Convert.ToDouble(dblHeight) * Convert.ToDouble(dblHeight);
                    dblFinal = Math.Round((dblFirstVal / dblSecondVal), 2);
                    strResult = Convert.ToString(dblFinal);
                    return strResult;

                }

                else if (strFormula.IndexOf("BMI_LB_AND_IN") == 0)
                {
                    intIndex1 = strFormula.IndexOf("(", 0, intLength);
                    intIndex2 = strFormula.IndexOf(")", 0, intLength);
                    strTemp = strFormula.Substring(intIndex1 + 1, (intIndex2 - intIndex1) - 1);
                    string[] arrSPlit = strTemp.Split(',');


                    dblWeight = Convert.ToDouble(arrSPlit[0]);
                    dblHeight = Convert.ToDouble(arrSPlit[1]);
                    dblFirstVal = Convert.ToDouble(dblWeight / 2.2);
                    dblHeight = Math.Round((dblHeight * 0.0254), 2);
                    dblSecondVal = Convert.ToDouble(dblHeight) * Convert.ToDouble(dblHeight);
                    dblFinal = Math.Round((dblFirstVal / dblSecondVal), 2);
                    strResult = Convert.ToString(dblFinal);
                    return strResult;

                }
                intIndex1 = strFormula.IndexOf("(", 0, intLength);
                intIndex2 = strFormula.IndexOf(")", 0, intLength);
                if ((intIndex2 == -1) || (intIndex1 == -1))
                {
                    strError = objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_NUM_ARGUMENTS",ref  lstrResourceDesc);
                    return strError.ToString();
                }
                strTemp = strFormula.Substring(intIndex1 + 1, (intIndex2 - intIndex1) - 1);

                string l_strCheck = "";
                if (l_iDateFun == 1)
                {
                    l_strCheck = DateConvertionSpecialCharsCheck(strTemp, l_iDateFun);
                    if (l_strCheck != "")
                    {
                        strError = l_strCheck;
                        return strError.ToString();
                    }
                    string strDateString = DateConversions(strTemp);
                    strResult = strDateString.ToString();
                    return strResult;
                }

                if (l_iDateFun == 2)
                {
                    l_strCheck = DateConvertionSpecialCharsCheck(strTemp, l_iDateFun);
                    if (l_strCheck != "")
                    {
                        strError = l_strCheck;
                        return strError.ToString();
                    }
                    string strDateString = Age(strTemp);
                    strResult = strDateString.ToString();
                    return strResult;
                }
                bool l_bCheck = true;
                l_bCheck = SpecialCharsCheck(strTemp, l_iUnitConvert);
                if (l_bCheck == false)
                {
                    strError = objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_NUM_ARGUMENTS", ref  lstrResourceDesc);
                    return strError.ToString();
                }
                double l_dTotal = 0;

                if (l_iMathFun == 1)
                    l_dTotal = Add(strTemp);
                else if (l_iMathFun == 2)
                    l_dTotal = Subtract(strTemp);
                else if (l_iMathFun == 3)
                    l_dTotal = Multiply(strTemp);
                else if (l_iMathFun == 4)
                {
                    l_dTotal = Divide(strTemp);
                    if (l_dTotal == -1)
                    {
                        strError = objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_CANNOT_DIVIDE_BY_ZERO", ref  lstrResourceDesc);
                        return strError.ToString();
                    }
                }
                else if (l_iMathFun == 5)
                {
                    l_dTotal = Sum(strTemp);
                }
                else if (l_iMathFun == 6)
                    l_dTotal = Average(strTemp);

                else if (l_iMathFun == 7)
                {
                    l_dTotal = Minimum(strTemp);
                }
                else if (l_iMathFun == 8)
                {
                    l_dTotal = Maximum(strTemp);
                }

                    /* KGSTOGMS = 1;
                       KGSTOLBS = 2;			
                       GMSTOMGMS = 3;			
                       FTTOCM = 4;			
                       CMTOFT =5
                    */

                else if (l_iUnitConvert == 1)
                {
                    l_dTotal = KGSTOGMS(strTemp);
                }
                else if (l_iUnitConvert == 2)
                {
                    l_dTotal = KGSTOLBS(strTemp);
                }
                else if (l_iUnitConvert == 3)
                {
                    l_dTotal = GMSTOMGMS(strTemp);
                }
                else if (l_iUnitConvert == 4)
                {
                    l_dTotal = FTTOCM(strTemp);
                }
                else if (l_iUnitConvert == 5)
                {
                    l_dTotal = CMTOFT(strTemp);
                }
                else if (l_iUnitConvert == 6)
                {
                    l_dTotal = LBSTOKGS(strTemp);
                }
                else if (l_iTypeCon == 1)
                {
                    l_dTotal = INTTODBL(strTemp);
                }
                else if (l_iTypeCon == 2)
                {
                    l_dTotal = DBLTOINT(strTemp);
                }
                if (l_iMathFun != 0 || l_iUnitConvert != 0)
                    strTemp2 = (string)Convert.ChangeType(string.Format("{0:0.##}", l_dTotal), typeof(string));
                else
                    strTemp2 = (string)Convert.ChangeType(l_dTotal, typeof(string));
                strResult = strTemp2.ToString();
                //}
            }
            catch (Exception exFormulaParser)
            {
                AccLogHandler.LogMessage("", exFormulaParser.ToString());
            }
            finally
            {
                objGlobalization = null;
            }
            return strResult;
        }
        private string DateConvertionSpecialCharsCheck(string strSum, int iDateFun)
        {
            string l_strCheck = "";
            int l_iLength = 0;
            l_iLength = strSum.Length;

            if (iDateFun != 2)
            {
                if (strSum.IndexOf(",", 0, l_iLength) == -1)
                {
                    l_strCheck = objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_NUM_ARGUMENTS", ref  lstrResourceDesc);
                    return l_strCheck;
                }
            }
            if (iDateFun == 2)
            {
                if (strSum.IndexOf("-", 0, l_iLength) >= 0)
                {
                    l_strCheck = objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE_FORMAT", ref  lstrResourceDesc);
                    return l_strCheck;
                }
            }
            char[] l_cString = strSum.ToCharArray();
            char l_cStringChar;
            for (int iCount = 0; iCount < l_iLength; iCount++)
            {
                l_cStringChar = l_cString[iCount];

                if (l_cStringChar == ',' || l_cStringChar == '/' || l_cStringChar == '-' || l_cStringChar == '0'
                    || l_cStringChar == '1' || l_cStringChar == '2' || l_cStringChar == '3'
                    || l_cStringChar == '4' || l_cStringChar == '5' || l_cStringChar == '6'
                    || l_cStringChar == '7' || l_cStringChar == '8' || l_cStringChar == '9'
                    || l_cStringChar == 'D' || l_cStringChar == 'M' || l_cStringChar == 'Y')
                    l_strCheck = "";
                else
                {
                    l_strCheck = objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE_FORMAT", ref  lstrResourceDesc);
                    return l_strCheck;
                }
            }
            return l_strCheck;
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
        private double Sum(string strSum)
        {
            string strOperators = ",";
            char[] chrDelimiters = strOperators.ToCharArray();

            double l_dTotal = 0;
            Hashtable l_htStrings = new Hashtable();
            Hashtable l_htMulStrings = new Hashtable();
            Hashtable l_htAddValues = new Hashtable();
            Hashtable l_htMulValues = new Hashtable();
            foreach (char chrDlt in chrDelimiters)
            {
                if (chrDlt == ',')
                {
                    l_htStrings = SplitString(strSum, Convert.ToString(chrDlt));
                }
            }

            for (int i = 0; i < l_htStrings.Count; i++)
            {
                string strData;
                strData = (string)Convert.ChangeType(l_htStrings[i], typeof(string));
                l_htAddValues.Add(i, strData);

            }
            for (int i = 0; i < l_htAddValues.Count; i++)
            {
                l_dTotal = l_dTotal + (double)Convert.ChangeType(l_htAddValues[i], typeof(double));
            }
            return l_dTotal;
        }
        private double Average(string strSum)
        {
            string strOperators = ",";
            char[] chrDelimiters = strOperators.ToCharArray();

            double l_dTotal = 0;
            Hashtable l_htStrings = new Hashtable();
            Hashtable l_htAddValues = new Hashtable();
            foreach (char chrDlt in chrDelimiters)
            {
                if (chrDlt == ',')
                {
                    l_htStrings = SplitString(strSum, Convert.ToString(chrDlt));
                }
            }

            for (int i = 0; i < l_htStrings.Count; i++)
            {
                string strData;
                strData = (string)Convert.ChangeType(l_htStrings[i], typeof(string));
                l_htAddValues.Add(i, strData);
            }
            for (int i = 0; i < l_htAddValues.Count; i++)
            {
                l_dTotal = l_dTotal + (double)Convert.ChangeType(l_htAddValues[i], typeof(double));
            }
            l_dTotal = l_dTotal / l_htAddValues.Count;
            return l_dTotal;
        }
        private double Subtract(string strSum)
        {
            string strOperators = ",";
            char[] chrDelimiters = strOperators.ToCharArray();

            double l_dTotal = 0;
            Hashtable l_htStrings = new Hashtable();
            Hashtable l_htSubtractValues = new Hashtable();
            foreach (char chrDlt in chrDelimiters)
            {
                if (chrDlt == ',')
                {
                    l_htStrings = SplitString(strSum, Convert.ToString(chrDlt));
                }
            }

            for (int i = 0; i < l_htStrings.Count; i++)
            {
                string strData;
                strData = (string)Convert.ChangeType(l_htStrings[i], typeof(string));
                l_htSubtractValues.Add(i, strData);
            }

            l_dTotal = (double)Convert.ChangeType(l_htSubtractValues[0], typeof(double)) - (double)Convert.ChangeType(l_htSubtractValues[1], typeof(double));
            return l_dTotal;
        }
        private double Add(string strSum)
        {
            string strOperators = ",";

            char[] chrDelimiters = strOperators.ToCharArray();

            double l_dTotal = 0;
            Hashtable l_htStrings = new Hashtable();
            Hashtable l_htAddValues = new Hashtable();
            foreach (char chrDlt in chrDelimiters)
            {
                if (chrDlt == ',')
                {
                    l_htStrings = SplitString(strSum, Convert.ToString(chrDlt));
                }
            }

            for (int i = 0; i < l_htStrings.Count; i++)
            {
                string strData;
                strData = (string)Convert.ChangeType(l_htStrings[i], typeof(string));
                l_htAddValues.Add(i, strData);
            }

            l_dTotal = (double)Convert.ChangeType(l_htAddValues[0], typeof(double)) + (double)Convert.ChangeType(l_htAddValues[1], typeof(double));
            return l_dTotal;
        }
        private double Multiply(string strSum)
        {
            string strOperators = ",";
            char[] chrDelimiters = strOperators.ToCharArray();

            double l_dTotal = 0;
            Hashtable l_htStrings = new Hashtable();
            Hashtable l_htAddValues = new Hashtable();
            foreach (char chrDlt in chrDelimiters)
            {
                if (chrDlt == ',')
                {
                    l_htStrings = SplitString(strSum, Convert.ToString(chrDlt));
                }
            }

            for (int i = 0; i < l_htStrings.Count; i++)
            {
                string strData;
                strData = (string)Convert.ChangeType(l_htStrings[i], typeof(string));
                l_htAddValues.Add(i, strData);
            }

            l_dTotal = (double)Convert.ChangeType(l_htAddValues[0], typeof(double)) * (double)Convert.ChangeType(l_htAddValues[1], typeof(double));
            return l_dTotal;
        }
        private double Divide(string strSum)
        {
            string strOperators = ",";
            char[] chrDelimiters = strOperators.ToCharArray();

            //strSum.Split();
            double l_dTotal = 0;
            Hashtable l_htStrings = new Hashtable();
            Hashtable l_htAddValues = new Hashtable();
            foreach (char chrDlt in chrDelimiters)
            {
                if (chrDlt == ',')
                {
                    l_htStrings = SplitString(strSum, Convert.ToString(chrDlt));
                }
            }

            for (int i = 0; i < l_htStrings.Count; i++)
            {
                string strData;
                strData = (string)Convert.ChangeType(l_htStrings[i], typeof(string));
                l_htAddValues.Add(i, strData);
            }

            if ((double)Convert.ChangeType(l_htAddValues[1], typeof(double)) == 0.0)
            {
                return l_dTotal = -1;
            }
            l_dTotal = (double)Convert.ChangeType(l_htAddValues[0], typeof(double)) / (double)Convert.ChangeType(l_htAddValues[1], typeof(double));
            return l_dTotal;
        }

        //The following function signature changed to check the Unit Convert functions
        private bool SpecialCharsCheck(string strSum, int l_iUnitConvert)
        {
            bool l_bCheck = true;
            int l_iLength = 0;
            l_iLength = strSum.Length;

            if (strSum.IndexOf("--", 0, l_iLength) >= 0)
            {
                l_bCheck = false;
                return l_bCheck;
            }

            char[] l_cString = strSum.ToCharArray();
            char l_cStringChar;
            for (int iCount = 0; iCount < l_iLength; iCount++)
            {
                l_cStringChar = l_cString[iCount];
                if (l_iUnitConvert > 0)
                {
                    if (l_cStringChar == '.' || l_cStringChar == '-' || l_cStringChar == '0'
                        || l_cStringChar == '1' || l_cStringChar == '2' || l_cStringChar == '3'
                        || l_cStringChar == '4' || l_cStringChar == '5' || l_cStringChar == '6'
                        || l_cStringChar == '7' || l_cStringChar == '8' || l_cStringChar == '9'
                        )
                        l_bCheck = true;
                    else
                    {
                        l_bCheck = false;
                        return l_bCheck;
                    }
                }
                else
                {
                    if (l_cStringChar == ',' || l_cStringChar == '.' || l_cStringChar == '-' || l_cStringChar == '0'
                        || l_cStringChar == '1' || l_cStringChar == '2' || l_cStringChar == '3'
                        || l_cStringChar == '4' || l_cStringChar == '5' || l_cStringChar == '6'
                        || l_cStringChar == '7' || l_cStringChar == '8' || l_cStringChar == '9'
                        )
                        l_bCheck = true;
                    else
                    {
                        l_bCheck = false;
                        return l_bCheck;
                    }
                }
            }
            return l_bCheck;
        }
        private string DateConversions(string strDate)
        {
            string l_strNewDateFormat = "";
            int l_iDate = 0, l_iMonth = 0, l_iYear = 0;
            Hashtable l_htStrings = new Hashtable();
            Hashtable l_htDateStrings = new Hashtable();
            l_htStrings = SplitString(strDate, Convert.ToString(","));

            string strData = "", strDateFormat = "";
            strData = (string)Convert.ChangeType(l_htStrings[1], typeof(string));
            strDateFormat = (string)Convert.ChangeType(l_htStrings[0], typeof(string));

            l_htDateStrings = SplitString(strData, Convert.ToString("/"));

            l_iMonth = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
            if (l_iMonth >= 1)
            {
                if (l_iMonth > 12)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_MONTH", ref  lstrResourceDesc);
            }
            else
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_MONTH", ref  lstrResourceDesc);

            l_iDate = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
            if (l_iDate >= 1)
            {
                if (l_iDate > 31)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE", ref  lstrResourceDesc);
            }
            else
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE", ref  lstrResourceDesc);

            l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
            if (l_iYear >= 1)
            {
                if (l_iYear < 1900)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_YEAR", ref  lstrResourceDesc);

                if (l_iYear > 9999)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_YEAR", ref  lstrResourceDesc);
            }
            else
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_YEAR", ref  lstrResourceDesc);

            DateTime myDT;
            try
            {
                myDT = new DateTime(l_iYear, l_iMonth, l_iDate);

            }
            catch (ArgumentOutOfRangeException ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                l_strNewDateFormat = ex.ToString();
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE_ENTER_DATE", ref  lstrResourceDesc);
            }


            switch (strDateFormat.Trim())
            {
                case "DDMMYY":
                    l_strNewDateFormat = myDT.ToString("dd") + "/" + myDT.ToString("MM") + "/" + myDT.ToString("yy");
                    break;
                case "DDMMYYYY":
                    l_strNewDateFormat = myDT.ToString("dd") + "/" + myDT.ToString("MM") + "/" + myDT.Year;
                    break;
                case "DDMMMYYYY":
                    l_strNewDateFormat = myDT.ToString("dd") + "-" + myDT.ToString("MMM") + "-" + myDT.Year;
                    break;
                case "MMYY":
                    l_strNewDateFormat = myDT.ToString("MM") + "/" + myDT.ToString("yy");
                    break;
                case "MMYYYY":
                    l_strNewDateFormat = myDT.ToString("MM") + "/" + myDT.Year;
                    break;
                case "YYYYMMDD":
                    l_strNewDateFormat = myDT.Year + "/" + myDT.ToString("MM") + "/" + myDT.ToString("dd");
                    break;
                case "MMDDYYYY":
                    l_strNewDateFormat = myDT.ToString("MM") + "/" + myDT.ToString("dd") + "/" + myDT.Year;
                    break;
                default:
                    l_strNewDateFormat = "Err- Invalid Date Formatt";
                    break;
            }
            return l_strNewDateFormat;
        }
        private double Minimum(string strArgs)
        {
            double min = 0;
            try
            {
                string[] sListArgs = strArgs.Split(new char[] { ',' }, 128);
                int count = sListArgs.Length;
                min = Convert.ToDouble(sListArgs[0]);
                for (int i = 1; i < count; i++)
                {
                    min = Math.Min(min, Convert.ToDouble(sListArgs[i]));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                min = -1;
                return min;
            }
            return min;
        }
        private double Maximum(string strArgs)
        {
            double max = 0;
            try
            {
                string[] sListArgs = strArgs.Split(new char[] { ',' }, 128);
                int count = sListArgs.Length;
                max = Convert.ToDouble(sListArgs[0]);
                for (int i = 1; i < count; i++)
                {
                    max = Math.Max(max, Convert.ToDouble(sListArgs[i]));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                max = -1;
                return max;
            }

            return max;
        }
        private double KGSTOGMS(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToDouble(strArgs) * 1000;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private double KGSTOLBS(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToDouble(strArgs) * 2.204;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private double LBSTOKGS(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToDouble(strArgs) / 2.204;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private double GMSTOMGMS(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToDouble(strArgs) * 1000;
            }

            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private double FTTOCM(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToDouble(strArgs) * 30.48;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private double CMTOFT(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToDouble(strArgs) / 30.48;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private double INTTODBL(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToDouble(strArgs + ".00");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private double DBLTOINT(string strArgs)
        {
            double Result = 0;
            try
            {
                Result = Convert.ToInt32(Convert.ToDouble(strArgs));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.ToString());
                Result = -1;
                return Result;
            }

            return Result;
        }
        private string Age(string strDate)
        {
            string l_strNewDateFormat = "";
            int l_iDate = 0, l_iMonth = 0, l_iYear = 0;
            Hashtable l_htDateStrings = new Hashtable();

            l_htDateStrings = SplitString(strDate, Convert.ToString("/"));

            l_iMonth = (int)Convert.ChangeType(l_htDateStrings[0], typeof(int));
            if (l_iMonth >= 1)
            {
                if (l_iMonth > 12)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_MONTH", ref  lstrResourceDesc);

            }
            else
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_MONTH", ref  lstrResourceDesc);	

            l_iDate = (int)Convert.ChangeType(l_htDateStrings[1], typeof(int));
            if (l_iDate >= 1)
            {
                if (l_iDate > 31)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE", ref  lstrResourceDesc);
            }
            else
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE", ref  lstrResourceDesc);

            l_iYear = (int)Convert.ChangeType(l_htDateStrings[2], typeof(int));
            if (l_iYear >= 1)
            {
                if (l_iYear < 1900)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_YEAR", ref  lstrResourceDesc);

                if (l_iYear > 9999)
                    return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_YEAR", ref  lstrResourceDesc);
            }
            else
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_YEAR", ref  lstrResourceDesc);

            DateTime myDT;
            try
            {
                myDT = new DateTime(l_iYear, l_iMonth, l_iDate);
            }
            catch (ArgumentOutOfRangeException ex)
            {
                l_strNewDateFormat = ex.ToString();
                return objGlobalization.GetResourceLabel(strLanguage, "RES_ERR_INVALID_DATE_ENTER_DATE", ref  lstrResourceDesc);
            }
            //DateTime newDate = DateTime.Now;
            //TimeSpan ts = newDate - myDT;
            //int l_iage = (int)Convert.ChangeType(((ts.Days - 1) / 365), typeof(int));
            int l_iage = CalculateAge(myDT);
            l_strNewDateFormat = l_iage.ToString();
            return l_strNewDateFormat;
        }

        ///Merging the changes from 6.4.3, bvelu, June 12,2015.
        /// Calculate the Age of a person given the birthdate.
        ///
        private int CalculateAge(DateTime adtDateOfBirth)
        {
            // get current date.
            DateTime adtCurrentDate = DateTime.Now;
            int aintNoOfMonths = -1;
            int aintNoOfDays = -1;
            int aintNoOfYears = -1;

            // find the literal difference
            aintNoOfDays = adtCurrentDate.Day - adtDateOfBirth.Day;
            aintNoOfMonths = adtCurrentDate.Month - adtDateOfBirth.Month;
            aintNoOfYears = adtCurrentDate.Year - adtDateOfBirth.Year;

            if (aintNoOfDays < 0)
            {
                aintNoOfDays += DateTime.DaysInMonth(adtCurrentDate.Year, adtCurrentDate.Month);
                aintNoOfMonths--;
            }

            if (aintNoOfMonths < 0)
            {
                aintNoOfMonths += 12;
                aintNoOfYears--;
            }
            return aintNoOfYears;
        }
    }
}
