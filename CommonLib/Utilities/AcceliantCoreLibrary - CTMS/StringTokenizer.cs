/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : DerivedFieldParser.cs
Type : Business Object 
Description : class for separating string into tokens where each token is separated by a specific character.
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
using System.IO;
using System.Collections;
using System.Text;

namespace Acceliant.CoreLibrary
{
    public class StringTokenizer
    {
        private int m_CurrIndex;
        private int m_NumTokens;
        private ArrayList m_tokens;
        private string m_StrSource;
        private string m_StrDelimiter;

        public StringTokenizer(string p_source, string p_delimiter)
        {
            this.m_tokens = new ArrayList(10);
            this.m_StrSource = p_source;
            this.m_StrDelimiter = p_delimiter;

            if (p_delimiter.Length == 0)
            {
                this.m_StrDelimiter = " ";
            }
            this.Tokenize();
        }
        private void Tokenize()
        {
            string tempSource = this.m_StrSource;
            string tok = "";
            this.m_NumTokens = 0;
            this.m_tokens.Clear();
            this.m_CurrIndex = 0;

            if (tempSource.IndexOf(this.m_StrDelimiter) < 0 && tempSource.Length > 0)
            {
                this.m_NumTokens = 1;
                this.m_CurrIndex = 0;
                this.m_tokens.Add(tempSource);
                this.m_tokens.TrimToSize();
                tempSource = "";
            }
            else if (tempSource.IndexOf(this.m_StrDelimiter) < 0 && tempSource.Length <= 0)
            {
                this.m_NumTokens = 0;
                this.m_CurrIndex = 0;
                this.m_tokens.TrimToSize();
            }
            while (tempSource.IndexOf(this.m_StrDelimiter) >= 0)
            {
                if (tempSource.IndexOf(this.m_StrDelimiter) == 0)
                {
                    if (tempSource.Length > this.m_StrDelimiter.Length)
                    {
                        tempSource = tempSource.Substring(this.m_StrDelimiter.Length);
                    }
                    else
                    {
                        tempSource = "";
                    }
                }
                else
                {
                    tok = tempSource.Substring(0, tempSource.IndexOf(this.m_StrDelimiter));
                    this.m_tokens.Add(tok);
                    if (tempSource.Length > (this.m_StrDelimiter.Length + tok.Length))
                    {
                        tempSource = tempSource.Substring(this.m_StrDelimiter.Length + tok.Length);
                    }
                    else
                    {
                        tempSource = "";
                    }
                }
            }
            if (tempSource.Length > 0)
            {
                this.m_tokens.Add(tempSource);
            }
            this.m_tokens.TrimToSize();
            this.m_NumTokens = this.m_tokens.Count;
        }

        public int CountTokens()
        {
            return this.m_tokens.Count;
        }

        public bool HasMoreTokens()
        {
            if (this.m_CurrIndex <= (this.m_tokens.Count - 1))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public string NextToken()
        {
            String retString = "";
            if (this.m_CurrIndex <= (this.m_tokens.Count - 1))
            {
                retString = (string)m_tokens[m_CurrIndex];
                this.m_CurrIndex++;
                return retString;
            }
            else
            {
                return null;
            }
        }

        public string Source
        {
            get
            {
                return this.m_StrSource;
            }
        }

        public string Delim
        {
            get
            {
                return this.m_StrDelimiter;
            }
        }
    }
}
