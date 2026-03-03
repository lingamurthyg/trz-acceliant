/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : UTBImport
File Name : StringHelper.cs
Type : Helper Class 
Description : This class is used for string related functionalities in VerifyData and SubmitData.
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
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.CoreLibrary
{
    public class StringHelper
    {
        public StringHelper()
        {

        }
        public string GetSubString(ref string pstrSource)
        {
            int nPos = -1;
            string str1 = string.Empty;
            try
            {
                nPos = pstrSource.IndexOf(';');
                if (nPos != -1)
                {
                    str1 = pstrSource.Substring(0, nPos);
                    pstrSource = pstrSource.Substring(nPos + 1);
                    return str1;
                }
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return string.Empty;
            }
            return "";
        }
        public string GetSubStrByToken(ref string pstrSource, string pstrtoken)
        {
            int nPos = -1;
            string str1 = string.Empty;
            try
            {
                nPos = pstrSource.IndexOf(pstrtoken);
                if (nPos != -1)
                {
                    str1 = pstrSource.Substring(0, nPos);
                    pstrSource = pstrSource.Substring(nPos + 1);
                    return str1;
                }
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return string.Empty;
            }
            return "";
        }

        public int CountStringOccurrences(string pstrtext, string pstrpattern)
        {
            // Loop through all instances of the string 'text'.
            int count = 0;
            int i = 0;
            try
            {
                while ((i = pstrtext.IndexOf(pstrpattern, i)) != -1)
                {
                    i += pstrpattern.Length;
                    count++;
                }
                return count;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return 0;
            }
            
        }
        public string GetSubstrBWChars(string pstrSource, string pstrCh1, string pstrCh2)
        {
            string results = string.Empty; 
            try
            {
                if(pstrCh1 != string.Empty)
                    results = pstrSource.Substring(pstrSource.IndexOf(pstrCh1) + 1, pstrSource.LastIndexOf(pstrCh2) - pstrSource.IndexOf(pstrCh1) - 1);
                else
                    results = pstrSource.Substring(0, pstrSource.IndexOf(pstrCh2));
                return results;
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return "";
            }
        }
        public bool PairSortedList(ref SortedList<string, int> sorted, string pstrInput, string pstrDelimiter)
        {
            StringTokenizer Token = new StringTokenizer(pstrInput, pstrDelimiter);
            int count = 0;
            try
            {
                while (Token.HasMoreTokens())
                {
                    string strComplete = Token.NextToken();
                    int nPos = strComplete.IndexOf('#');
                    string strKey = strComplete.Substring(0, nPos);
                    string strValue = strComplete.Substring(nPos + 1);
                    int lValue = Convert.ToInt32(strValue);
                    sorted.Add(strKey, lValue);
                    count++;
                }
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return false;
            }
            return true;
        }

        public bool PairSortedList(ref SortedList<int, string> sorted, string pstrInput, string pstrDelimiter)
        {
            StringTokenizer Token = new StringTokenizer(pstrInput, pstrDelimiter);
            int count = 0;
            try
            {
                while (Token.HasMoreTokens())
                {
                    string strComplete = Token.NextToken();
                    int nPos = strComplete.IndexOf('#');
                    string strKey = strComplete.Substring(0, nPos);
                    int lKey = Convert.ToInt32(strKey);
                    string strValue = strComplete.Substring(nPos + 1);
                    sorted.Add(lKey, strValue);
                    count++;
                }
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return false;
            }
            return true;
        }
        public Hashtable PairQueryString(string pstrInput, string pstrDelimiter)
        {
            StringTokenizer Token = new StringTokenizer(pstrInput, pstrDelimiter);
            Hashtable hash = new Hashtable();
            int count = 0;
            try
            {
                while (Token.HasMoreTokens())
                {
                    string strComplete = Token.NextToken();
                    int nPos = strComplete.IndexOf('=');
                    string strKey = strComplete.Substring(0, nPos);
                    string strValue = strComplete.Substring(nPos + 1);
                    hash.Add(strKey, strValue);
                    count++;
                }
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return null;
            }
            return hash;
        }
        public Hashtable SplitString(string pstrInput, string pstrDelimiter)
        {
            StringTokenizer Token = new StringTokenizer(pstrInput, pstrDelimiter);
            Hashtable hash = new Hashtable();
            int count = 0;
            try
            {
                while (Token.HasMoreTokens())
                {
                    hash.Add(count, Token.NextToken());
                    count++;
                }
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return null;
            }
            return hash;
        }
        public Hashtable SplitString2(string pstrInput, string pstrDelimiter)
        {
            StringTokenizer Token = new StringTokenizer(pstrInput, pstrDelimiter);
            Hashtable hash = new Hashtable();
            int count = 0;
            try
            {
                while (Token.HasMoreTokens())
                {
                    string l_tempstr = Token.NextToken();
                    string[] split = l_tempstr.Split(',');
                    hash.Add(split[0], split[1]);
                    count++;
                }
            }
            catch (Exception excp)
            {
                AccLogHandler.LogException("", excp);
                return null;
            }
            return hash;
        }
    }
}
