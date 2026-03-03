/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : DBCoding.cs
Type : Coding Interface 
Description : 
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 16-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Xml;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.ServiceModel;
using Acceliant.CoreLibrary.CodingServiceImp;


namespace Acceliant.Coding
{
    public class DBCoding
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string pstrCodingEngine = string.Empty;
        Common objCommon = new Common();
        XmlDocument objXMLDoc = new XmlDocument();
      

        public void GetPacePath(string pstrTrialName, ref string pstrPacePath)
        {
            CTAdmin objAdmin = null;
            try
            {
                objAdmin = new CTAdmin();
                pstrPacePath = objAdmin.GetAttribDetails(pstrTrialName, "cttrialterms", "PACEPATH");
            }
            catch (Exception ExGetPacePath)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPacePath);
            }
            finally
            {
                if (objAdmin != null)
                    objAdmin = null;
            }            
        }
        public void GetAuditTerm(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID, ref string pstrXMLPaceResponse)
        {
                  
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                pstrCodingEngine= GetCodingServiceActive();     
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-AUDIT-TRAIL</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-audit-trail acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' />";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    pstrXMLPaceResponse = proxy.GetAuditTrail(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-AUDIT-TRAIL.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (System.Threading.ThreadAbortException exThread)
            {
            }
            catch (Exception ExGetAuditTerm)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetAuditTerm);
            }
            finally
            {
            }            
        }
        public void GetDictionaryTerms(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID,string pstrFieldValue, ref string pstrXMLPaceResponse)
        {
           
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();  
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-DICTIONARY-TERMS</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-dictionary-terms acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' >";
                strXMLRequest = strXMLRequest + "<dictionary-serach>";
                strXMLRequest = strXMLRequest + "<s-field field-name='pace_c_code' value='" + pstrFieldValue + "' s-type='literal' />";
                strXMLRequest = strXMLRequest + "</dictionary-serach>";
                strXMLRequest = strXMLRequest + "</get-dictionary-terms>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    pstrXMLPaceResponse = proxy.GetDictionaryTerms(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-DICTIONARY-TERMS.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExGetDictionaryTerms)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDictionaryTerms);
            }
            finally
            {
            }
        }
        public void GetCTermStatusList(string pstrTrialName, string pstrLoginID, string pstrDictCode, string pstrDictClass, int pintPageNum, string pstrPageSize, string pstrNotCodedList, string pstrForReviewList, string pstrProvisionalList, string pstrCompletedList, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-C-TERM-STATUS-LIST</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-c-term-status-list dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' trial-id='" + pstrTrialName + "' page-num='" + pintPageNum + "' page-size='" + pstrPageSize + "'>";
                strXMLRequest = strXMLRequest + "<term-filter>";
                strXMLRequest = strXMLRequest + "</term-filter>";
                strXMLRequest = strXMLRequest + "<status-filter include-notcoded='" + pstrNotCodedList + "' include-for-review='" + pstrForReviewList + "' include-provisional='" + pstrProvisionalList + "' include-completed='" + pstrCompletedList + "' />";
                strXMLRequest = strXMLRequest + "</get-c-term-status-list>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                filecontent = strPacePath + "/GET-C-TERM-STATUS-LIST.ashx";
                using (var client = new WebClient())
                {
                    client.Encoding = ASCIIEncoding.UTF8;
                    pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                }
            }
            catch (Exception ExGetCTermStatusList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetCTermStatusList);
            }
            finally
            {
            }
        }
        public void GetVTermStatusList(string pstrTrialName, string pstrLoginID, string pstrDictCode, string pstrDictClass, int pintPageNum, string pstrPageSize, string pstrNotCodedList, string pstrForReviewList, string pstrProvisionalList, string pstrCompletedList, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-V-TERM-STATUS-LIST</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-v-term-status-list dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' trial-id='" + pstrTrialName + "' page-num='" + pintPageNum + "' page-size='" + pstrPageSize + "'>";
                strXMLRequest = strXMLRequest + "<term-filter>";
                strXMLRequest = strXMLRequest + "</term-filter>";
                strXMLRequest = strXMLRequest + "<status-filter include-notcoded='" + pstrNotCodedList + "' include-for-review='" + pstrForReviewList + "' include-provisional='" + pstrProvisionalList + "' include-completed='" + pstrCompletedList + "' />";
                strXMLRequest = strXMLRequest + "</get-v-term-status-list>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                filecontent = strPacePath + "/GET-V-TERM-STATUS-LIST.ashx";
                using (var client = new WebClient())
                {
                    client.Encoding = ASCIIEncoding.UTF8;
                    pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                }
            }
            catch (Exception ExGetVTermStatusList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetVTermStatusList);
            }
            finally
            {
            }
        }
        public void GetSubjectStatusList(string pstrTrialName, string pstrLoginID, string pstrDictCode, string pstrDictClass, int pintPageNum, string pstrPageSize, string pstrNotCodedList, string pstrForReviewList, string pstrProvisionalList, string pstrCompletedList, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-SUBJECT-STATUS-LIST</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-subject-status-list dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' trial-id='" + pstrTrialName + "' page-num='" + pintPageNum + "' page-size='" + pstrPageSize + "'>";
                strXMLRequest = strXMLRequest + "<term-filter>";
                strXMLRequest = strXMLRequest + "</term-filter>";
                strXMLRequest = strXMLRequest + "<status-filter include-notcoded='" + pstrNotCodedList + "' include-for-review='" + pstrForReviewList + "' include-provisional='" + pstrProvisionalList + "' include-completed='" + pstrCompletedList + "' />";
                strXMLRequest = strXMLRequest + "</get-subject-status-list>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                filecontent = strPacePath + "/GET-SUBJECT-STATUS-LIST.ashx";
                using (var client = new WebClient())
                {
                    pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                }
            }
            catch (Exception ExGetSubjectStatusList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSubjectStatusList);
            }
            finally
            {
            }
        }
        public void GetDictionarySearchUI(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID, ref string pstrXMLPaceResponse)
        {            
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();  
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-DICTIONARY-SEARCH-UI</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-dictionary-search-ui acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' />";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.GetDictionarySearchUI(strXMLRequest);
                }
                else
                {
                     filecontent = strPacePath + "/GET-DICTIONARY-SEARCH-UI.ashx";
                     using (var client = new WebClient())
                     {
                       pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                     }
                }
            }
            catch (Exception ExGetDictionaryTerms)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDictionaryTerms);
            }
            finally
            {
            }
        }
        public void GetSearchDictionaryTerms(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID,string pstrFieldNamesAndValues, ref string pstrXMLPaceResponse)
        {            
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            string[] strarrFieldValues;
            string[] strarrFieldNames;
            string[] strarrFieldNamesAndValues;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();   
                GetPacePath(pstrTrialName, ref strPacePath);
                strarrFieldNamesAndValues = pstrFieldNamesAndValues.Split('^');

                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-DICTIONARY-TERMS</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-dictionary-terms acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' >";
                strXMLRequest = strXMLRequest + "<dictionary-serach>";
                for (int ifield = 0; ifield < strarrFieldNamesAndValues.Length; ifield++)
                {
                    strarrFieldValues = strarrFieldNamesAndValues[ifield].Split('~');
                    strarrFieldNames = strarrFieldValues[0].Split(':');
                    if (strarrFieldValues[1] != "")
                    {
                        if (strarrFieldNames[1] == "text")
                        {

                            strXMLRequest = strXMLRequest + "<s-field field-name='" + strarrFieldNames[0] + "' value='" + strarrFieldValues[1] + "' s-type='like' />";
                        }
                        else
                        {
                            if (strarrFieldValues[1] != "ALL")
                            {
                                strXMLRequest = strXMLRequest + "<s-field field-name='" + strarrFieldNames[0] + "' value='" + strarrFieldValues[1] + "' s-type='literal' />";
                            }
                        }
                    }
                }
                strXMLRequest = strXMLRequest + "</dictionary-serach></get-dictionary-terms>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.GetSearchDictionaryTerms(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-DICTIONARY-TERMS.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExGetDictionaryTerms)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetDictionaryTerms);
            }
            finally
            {
            }
        }
        public void AcceptTerm(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID, string pstrCTermID, string pstrCTermCode,string pstrFromPage, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();  
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>ACCEPT-TERM</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<accept-term acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' c-term-id='" + pstrCTermID + "' c-term-code='" + pstrCTermCode + "' From-Page ='" + pstrFromPage + "'/>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.AcceptTerm(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/ACCEPT-TERM.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExAcceptTerm)
            {
                AccLogHandler.LogException(pstrTrialName, ExAcceptTerm);
            }
            finally
            {
            }
        }
        public void QuickManualAcceptTerm(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID, string pstrCTermText, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();  
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>ACCEPT-TERM</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<accept-term acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' >";
                strXMLRequest = strXMLRequest + "<c-term-text><![CDATA[" + pstrCTermText.ToUpper() + "]]></c-term-text></accept-term>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.QuickAcceptTerm(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/ACCEPT-TERM.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse =  client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExQuickManualAcceptTerm)
            {
                AccLogHandler.LogException(pstrTrialName, ExQuickManualAcceptTerm);
            }
            finally
            {
            }
        }
        public void GetSuggestionList(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID, string pstrFilterVal, string pstrPhraseFilterVal,string pstrStrength, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();  
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-SUGGESTION</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-suggestion acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' >";
                if (pstrCodingEngine == "YES")
                {
                    strXMLRequest = strXMLRequest + "<filter>";

                    if (pstrFilterVal != "" && pstrPhraseFilterVal != "")
                    {
                        if (pstrFilterVal != "Select Any One" && pstrPhraseFilterVal != "Select Any One")
                        {
                            strXMLRequest = strXMLRequest + "<filter-item type='FilterByKeyPhrase' query-string='" + pstrFilterVal + "' />";

                            strXMLRequest = strXMLRequest + "<filter-item type='FilterByKey' query-string='" + pstrPhraseFilterVal + "' />";
                        }
                        else if (pstrFilterVal != "Select Any One")
                        {
                            strXMLRequest = strXMLRequest + "<filter-item type='FilterByKeyPhrase' query-string='" + pstrFilterVal + "' />";

                        }
                        else if (pstrPhraseFilterVal != "Select Any One")
                        {
                            strXMLRequest = strXMLRequest + "<filter-item type='FilterByKey' query-string='" + pstrPhraseFilterVal + "' />";
                        }
                    }
                    if (pstrStrength != "")
                    {
                        strXMLRequest = strXMLRequest + "<filter-item type='standard' query-string='" + pstrStrength + "'/>";

                    }
                    strXMLRequest = strXMLRequest + "</filter>";
                }
                else
                {
                    if (pstrFilterVal != "")
                    {
                        strXMLRequest = strXMLRequest + "<filter> <type><![CDATA[query]]></type> <query-string><![CDATA[concept like '%" + pstrFilterVal + "%']]></query-string></filter>";
                    }
                    else if (pstrPhraseFilterVal != "")
                    {
                        strXMLRequest = strXMLRequest + "<filter> <type><![CDATA[query]]></type> <query-string><![CDATA[" + pstrPhraseFilterVal + "]]></query-string></filter>";
                    }
                    else
                    {
                        strXMLRequest = strXMLRequest + "<filter type='standard' query-string='" + pstrStrength + "'/>";
                    }
                }
                strXMLRequest = strXMLRequest + "</get-suggestion>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.GetSuggestion(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-SUGGESTION.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExGetSuggestionList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSuggestionList);
            }
            finally
            {
            }
        }
        public void GetProtocolTermsList(string pstrTrialName, string pstrLoginID, string pstrDictCode, string pstrDictClass, int pintPageNum, int pintPageSize, string pstrSortField, string pstrSubjectIDs, string pstrVerbatimTerm, string pstrLLTTerms, string pstrCodedByFilter, string pstrJobIDFilter, string pstrNotCodedList, string pstrForReviewList, string pstrProvisionalList, string pstrCompletedList,string pstrSectionName, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();  
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                //strXMLRequest = "<?xml version='1.0' encoding='UTF-8'?>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-PROTOCOL-TERMS-LIST</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-protocol-terms-list dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' trial-id='" + pstrTrialName + "' page-num='" + pintPageNum + "' page-size='" + pintPageSize + "' sort-order='" + pstrSortField + "' for-export-yn='N'>";
                strXMLRequest = strXMLRequest + "<term-filter>";
                strXMLRequest = strXMLRequest + "<s-field field-name='site-id' value='' s-type='literal' />";
                if (pstrSubjectIDs != "" || pstrVerbatimTerm != "" || pstrLLTTerms != "" || pstrSectionName!="")
                {
                    if (pstrSubjectIDs != "")
                    {
                        strXMLRequest = strXMLRequest + "<s-field field-name='subject-id' value='" + pstrSubjectIDs + "' s-type='like' />";
                    }
                    if (pstrVerbatimTerm != "")
                    {
                        strXMLRequest = strXMLRequest + "<s-field field-name='v-term' value='" + pstrVerbatimTerm + "' s-type='like' />";
                    }
                    if (pstrLLTTerms != "")
                    {
                        strXMLRequest = strXMLRequest + "<s-field field-name='c-term' value='" + pstrLLTTerms + "' s-type='like' />";
                    }
                    if (pstrSectionName != "")
                    {
                        strXMLRequest = strXMLRequest + "<s-field field-name='section-name' value='" + pstrSectionName + "' s-type='like' />";
                    }
                }
                if (pstrCodedByFilter != "")
                {
                    strXMLRequest = strXMLRequest + "<s-field field-name='coded-by' value='" + pstrCodedByFilter + "' s-type='like' />";
                }
                if (pstrJobIDFilter != "")
                {
                    strXMLRequest = strXMLRequest + "<s-field field-name='pace-job-id' value='" + pstrJobIDFilter + "' s-type='literal' />";
                }

                strXMLRequest = strXMLRequest + "</term-filter>";
                strXMLRequest = strXMLRequest + "<status-filter include-notcoded='" + pstrNotCodedList + "' include-for-review='" + pstrForReviewList + "' include-provisional='" + pstrProvisionalList + "' include-completed='" + pstrCompletedList + "' />";
                strXMLRequest = strXMLRequest + "</get-protocol-terms-list>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.GetProtocolTermList(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-PROTOCOL-TERMS-LIST.ashx";                
                    using (var client = new WebClient())
                    {
                        client.Encoding = ASCIIEncoding.UTF8;
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExGetProtocolTermsList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetProtocolTermsList);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : RejectTerm
        Description : This method used to reject the term.
        Author : SARANYADEVI G
        Arguments : pstrTrialName, pstrLoginID, pintJobID, pintPaceJobID, pintVTermID, pintCTermID, pintCTermCode
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void RejectTerm(string pstrTrialName, string pstrLoginID, string pstrJobID, string pstrPaceJobID, string pstrVTermID, string pstrCTermID, string pstrCTermCode)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            string strXMLPaceResponse = string.Empty;
            try
            {
                pstrCodingEngine = GetCodingServiceActive();  
                GetPacePath(pstrTrialName, ref strPacePath);
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>REJECT-TERM</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<reject-term acceliant-trial-id='" + pstrTrialName + "' acceliant-job-id='" + pstrJobID + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' c-term-id='" + pstrCTermID + "' c-term-code='" + pstrCTermCode + "'/>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    strXMLPaceResponse = proxy.RejectTerm(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/REJECT-TERM.ashx";
                    using (var client = new WebClient())
                    {
                        strXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExRejectTerm)
            {
                AccLogHandler.LogException(pstrTrialName, ExRejectTerm);                
            }
            finally
            {                
            }
        }
        public void UpdateCRF(string pstrTrialName, string pstrLoginID, string pstrPaceJobID, string pstrDictCode, string pstrDictClass, int pintPageNum, int pintPageSize, string pstrSortField, string pstrSubjectIDs, string pstrVerbatimTerm, string pstrLLTTerms, string pstrCodedByFilter, string pstrJobIDFilter, ref string pstrXMLPaceJobListResponse, ref string pstrXMLPaceTermsResponse, ref string pstrXMLPaceExportResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                GetPacePath(pstrTrialName, ref strPacePath);
                pstrCodingEngine = GetCodingServiceActive();  

                #region "GET-CODING-JOB-STATUS"
                strXMLRequest = "";
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-CODING-JOB-STATUS</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-coding-job-status dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' acceliant-trial-id='" + pstrTrialName + "' />";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceJobListResponse = proxy.GetCodingJobStatus(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-CODING-JOB-STATUS.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceJobListResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }

                #endregion "GET-CODING-JOB-STATUS"

                #region "GET-PROTOCOL-TERMS-LIST"
                strXMLRequest = "";
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-PROTOCOL-TERMS-LIST</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-protocol-terms-list dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' trial-id='" + pstrTrialName + "' page-num='" + pintPageNum + "' page-size='" + pintPageSize + "' sort-order='" + pstrSortField + "' for-export-yn='Y'>";
                strXMLRequest = strXMLRequest + "<term-filter>";
                strXMLRequest = strXMLRequest + "<s-field field-name='site-id' value='' s-type='literal' />";
                if (pstrJobIDFilter != "" || pstrSubjectIDs != "" || pstrVerbatimTerm != "" || pstrLLTTerms != "" || pstrCodedByFilter != "" || pstrPaceJobID != "")
                {
                    strXMLRequest = strXMLRequest + "<s-field field-name='v-term' value='" + pstrVerbatimTerm + "' s-type='like' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='subject-id' value='" + pstrSubjectIDs + "' s-type='like' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='visit-id' value='' s-type='literal' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='section-id' value='' s-type='literal' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='field-name' value='' s-type='literal' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='pace-job-id' value='" + pstrPaceJobID + "' s-type='literal' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='coded-by' value='" + pstrCodedByFilter + "' s-type='literal' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='confidence' value='' s-type='gt' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='c-term' value='" + pstrLLTTerms + "' s-type='like' />";
                    strXMLRequest = strXMLRequest + "<s-field field-name='coding-date' value='' s-type='lt' />";
                }
                strXMLRequest = strXMLRequest + "</term-filter>";
                strXMLRequest = strXMLRequest + "<status-filter include-notcoded='N' include-for-review='N' include-provisional='Y' include-completed='Y' />";
                strXMLRequest = strXMLRequest + "</get-protocol-terms-list>";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";
                            
                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);                   
                    proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceTermsResponse = proxy.GetProtocolTermList(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-PROTOCOL-TERMS-LIST.ashx";
                    using (var client = new WebClient())
                    {
                        client.Encoding = ASCIIEncoding.UTF8;
                        pstrXMLPaceTermsResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
                #endregion "GET-PROTOCOL-TERMS-LIST"

                #region "GET-EXPORT-STRUCTURE"
                strXMLRequest = "";
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>GET-EXPORT-STRUCTURE</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<get-export-structure dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' />";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                
                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceExportResponse = proxy.GetExportStructure(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/GET-EXPORT-STRUCTURE.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceExportResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
                #endregion "GET-EXPORT-STRUCTURE"
            }
            catch (Exception ExUpdateCRF)
            {
                AccLogHandler.LogException(pstrTrialName, ExUpdateCRF);
            }
            finally
            {
            }
        }
        public void UpdateCodingStatus(string pstrTrialName, string pstrLoginID, string pstrDictCode, string pstrDictClass, string pstrPaceJobID, string pstrVTermID, string pstrCTermCode, string pstrStatus, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                GetPacePath(pstrTrialName, ref strPacePath);
                pstrCodingEngine = GetCodingServiceActive();  
                strXMLRequest = "";
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>UPDATE-CODING-STATUS</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<update-coding-status dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' trial-id='" + pstrTrialName + "' pace-job-id='" + pstrPaceJobID + "' v-term-id='" + pstrVTermID + "' c-term-code='" + pstrCTermCode + "' coding-status='" + pstrStatus + "' />";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.UpdateCodingStatus(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/UPDATE-CODING-STATUS.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExGetSuggestionList)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSuggestionList);
            }
            finally
            {
            }
        }
        public void GetCodingJobStatus(string pstrTrialName, string pstrLoginID, string pstrDictCode, string pstrDictClass, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                GetPacePath(pstrTrialName, ref strPacePath);
                pstrCodingEngine = GetCodingServiceActive();  
                if (strPacePath.ToLower().Contains("servername"))
                {
                    pstrXMLPaceResponse = "ServerName";
                }
                else
                {
                    strXMLRequest = "<xml>";
                    strXMLRequest = strXMLRequest + "<pace-req>";
                    strXMLRequest = strXMLRequest + "<pace-rqh>";
                    strXMLRequest = strXMLRequest + "<method-name>GET-CODING-JOB-STATUS</method-name>";
                    strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                    strXMLRequest = strXMLRequest + "</pace-rqh>";
                    strXMLRequest = strXMLRequest + "<pace-rqb>";
                    strXMLRequest = strXMLRequest + "<get-coding-job-status dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' acceliant-trial-id='" + pstrTrialName + "' />";
                    strXMLRequest = strXMLRequest + "</pace-rqb>";
                    strXMLRequest = strXMLRequest + "</pace-req>";
                    strXMLRequest = strXMLRequest + "</xml>";

                    if (pstrCodingEngine == "YES")
                    {
                        BasicHttpBinding binding = new BasicHttpBinding();
                        EndpointAddress address = new EndpointAddress(strPacePath);
                        CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                        binding.MaxReceivedMessageSize = 2147483647;
                        binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                        pstrXMLPaceResponse = proxy.GetCodingJobStatus(strXMLRequest);
                    }
                    else
                    {
                        filecontent = strPacePath + "/GET-CODING-JOB-STATUS.ashx";
                        using (var client = new WebClient())
                        {
                            pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                        }
                    }
                }
            }
            catch (Exception ExGetCodingJobStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetCodingJobStatus);
            }
            finally
            {
            }
        }
        public void DeleteCodingJob(string pstrTrialName, string pstrLoginID, string pstrDictCode, string pstrDictClass, string pstrPaceJobID, ref string pstrXMLPaceResponse)
        {
            string strPacePath = string.Empty;
            string strXMLRequest = string.Empty;
            string filecontent = string.Empty;
            try
            {
                GetPacePath(pstrTrialName, ref strPacePath);
                pstrCodingEngine = GetCodingServiceActive();  
                strXMLRequest = "<xml>";
                strXMLRequest = strXMLRequest + "<pace-req>";
                strXMLRequest = strXMLRequest + "<pace-rqh>";
                strXMLRequest = strXMLRequest + "<method-name>DELETE-CODING-JOB</method-name>";
                strXMLRequest = strXMLRequest + "<user-id>" + pstrLoginID + "</user-id>";
                strXMLRequest = strXMLRequest + "</pace-rqh>";
                strXMLRequest = strXMLRequest + "<pace-rqb>";
                strXMLRequest = strXMLRequest + "<delete-coding-job dict-code='" + pstrDictCode + "' dict-class='" + pstrDictClass + "' pace-job-id='" + pstrPaceJobID + "' />";
                strXMLRequest = strXMLRequest + "</pace-rqb>";
                strXMLRequest = strXMLRequest + "</pace-req>";
                strXMLRequest = strXMLRequest + "</xml>";

                if (pstrCodingEngine == "YES")
                {
                    BasicHttpBinding binding = new BasicHttpBinding();
                    EndpointAddress address = new EndpointAddress(strPacePath);
                    CodingServiceImpClient proxy = new CodingServiceImpClient(binding, address);
                    binding.MaxReceivedMessageSize = 2147483647;
                    binding.ReaderQuotas.MaxStringContentLength = 2147483647;
                    pstrXMLPaceResponse = proxy.DeleteCodingJob(strXMLRequest);
                }
                else
                {
                    filecontent = strPacePath + "/DELETE-CODING-JOB.ashx";
                    using (var client = new WebClient())
                    {
                        pstrXMLPaceResponse = client.UploadString(filecontent, strXMLRequest);
                    }
                }
            }
            catch (Exception ExGetCodingJobStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetCodingJobStatus);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateJobStatus
        Description : This method used to update the job status
        Author : SARANYADEVI G
        Arguments : pstrTrialName,pstrJobID,pstrPaceJobID
        Returns : String
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool UpdateJobStatus(string pstrTrialName, string pstrJobID, string pstrPaceJobID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strSQL = "";
                if (pstrJobID == "")
                {
                    strSQL = "UPDATE TBLJOBLIST SET UPDATEJOBSTATUS = 'N' WHERE PACEJOBID IN (" + pstrPaceJobID + ") AND CODING_STATUS!='N/A'";
                }
                else
                {
                    strSQL = "UPDATE TBLJOBLIST SET UPDATEJOBSTATUS = 'N' WHERE JOBID IN (" + pstrJobID + ") AND CODING_STATUS!='N/A'";
                }

                int result = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                return true;
            }
            catch (Exception ExUpdateJobStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExUpdateJobStatus);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDictTerms
        Description : This method used to get the DictTerms.
        Author : SARANYADEVI G
        Arguments : pstrTrialName
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetDictTerms(string pstrTrialName,ref DataTable dtblDictionary)
        {
            string strQuery = string.Empty;
            //DataTable dtblDictionary = null;
            string strDictID = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                strQuery = "SELECT DISTINCT(DICTID),DICTNAME,DICT_CLASS,DICT_CODE FROM CODEDTERMS ORDER BY DICTID";
                dtblDictionary = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                dtblDictionary = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblDictionary.Rows.Count > 0)
                {
                    strDictID = dtblDictionary.Rows[0]["DICTID"].ToString();
                }
            }
            catch (Exception ExRejectTerm)
            {
                AccLogHandler.LogException(pstrTrialName, ExRejectTerm);                
            }
            finally
            {
                if(objDBHelper!=null)
                    objDBHelper = null;
                if (dtblDictionary != null)
                    dtblDictionary.Dispose();
            }
            return strDictID;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetJobStatus
        Description : This method used to get the job status
        Author : SARANYADEVI G
        Arguments : pstrTrialName,strDictID
        Returns : String
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool GetJobStatus(string pstrTrialName, string pstrDictID, ref string pstrStatus)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            string strSQL = string.Empty;
            int intCount = 0;
            try
            {
                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM (SELECT DISTINCT B.JOBID  FROM TBLJOBLIST A, JOBLISTTRAN B WHERE A.UPDATEJOBSTATUS='N' AND B.DICTID='" + pstrDictID + "' AND A.JOBID=B.JOBID)";
                if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = strSQL + "CodingTable";
                }                

                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intCount > 0)
                {
                    pstrStatus = "true";
                }
                else
                {
                    pstrStatus = "false";
                }
                return true;
            }
            catch (Exception ExGetJobStatus)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetJobStatus);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }       
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CheckCodingResponse
        Description : This method used to get the check coding response
        Author : SARANYADEVI G
        Arguments : pstrTrialName, pstrXMLPaceResponse, pstrMethodName
        Returns : String
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string CheckCodingResponse(string pstrTrialName, string pstrXMLPaceResponse, string pstrMethodName)
        {
            string strPaceResponseStatus = string.Empty;
            string strStatus = string.Empty;
            try
            {
                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(pstrXMLPaceResponse);
                XmlNode objCodingStatus = objXMLResponse.SelectSingleNode("//pace-res/pace-rsh/status");
                strPaceResponseStatus = objCodingStatus.Attributes["code"].InnerText;

                switch (pstrMethodName)
                {
                    #region Error Codes for GET-CODING-JOB-STATUS
                    case "GET-CODING-JOB-STATUS":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-300":
                                    strStatus = "Missing Required Information";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Trial ID";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for GET-DICTIONARY-TEMPLATE-LIST
                    case "GET-DICTIONARY-TEMPLATE-LIST":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-300":
                                    strStatus = "Missing Required Information";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Dictionary ID";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for SUBMIT-CODING-JOB
                    case "SUBMIT-CODING-JOB":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-10":
                                    strStatus = "Dictionary Temporarily Offline";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-300":
                                    strStatus = "Missing Required Information";
                                    break;
                                case "-500":
                                    strStatus = "Invalid thesaurus ID";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Confidence Level";
                                    break;
                                case "-700":
                                    strStatus = "Invalid Acceliant Trial ID";
                                    break;
                                case "-800":
                                    strStatus = "Invalid Acceliant Job ID";
                                    break;
                                case "-900":
                                    strStatus = "Invalid URL";
                                    break;
                                case "-1000":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-1100":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-1200":
                                    strStatus = "Invalid Suggestion Flag";
                                    break;
                                case "-1300":
                                    strStatus = "Invalid Compatible";
                                    break;
                                case "-1400":
                                    strStatus = "Invalid Dictionary ID";
                                    break;
                                case "-1500":
                                    strStatus = "Invalid Default Suggestion Strength";
                                    break;
                                case "-1600":
                                    strStatus = "Invalid Default Coding Status";
                                    break;
                                case "-1700":
                                    strStatus = "Invalid Dict Version Strategy";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for DELETE-CODING-JOB
                    case "DELETE-CODING-JOB":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-10":
                                    strStatus = "Dictionary Temporarily Offline";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-300":
                                    strStatus = "Missing Required Information";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Pace Job ID";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for GET-PROTOCOL-TERMS-LIST
                    case "GET-PROTOCOL-TERMS-LIST":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Trial ID";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-700":
                                    strStatus = "Invalid Page Number";
                                    break;
                                case "-800":
                                    strStatus = "Invalid Page Size";
                                    break;
                                case "-900":
                                    strStatus = "Invalid Sort Order";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for UPDATE-CODING-STATUS
                    case "UPDATE-CODING-STATUS":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-10":
                                    strStatus = "Dictionary Temporarily Offline";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Coding Status";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-700":
                                    strStatus = "Invalid Trial Id";
                                    break;
                                case "-800":
                                    strStatus = "Invalid Pace Job Id";
                                    break;
                                case "-900":
                                    strStatus = "Invalid Verbatim term Id";
                                    break;
                                case "-1000":
                                    strStatus = "Invalid Classification Term Code";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for GET-SUBJECT-STATUS-LIST
                    case "GET-SUBJECT-STATUS-LIST":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Trial Id";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-700":
                                    strStatus = "Invalid Page Number";
                                    break;
                                case "-800":
                                    strStatus = "Invalid Page Size";
                                    break;
                                case "-900":
                                    strStatus = "Invalid Verbatim term Id";
                                    break;
                                case "-1000":
                                    strStatus = "Invalid Classification Term Code";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for GET-V-TERM-STATUS-LIST
                    case "GET-V-TERM-STATUS-LIST":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Trial Id";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-700":
                                    strStatus = "Invalid Page Number";
                                    break;
                                case "-800":
                                    strStatus = "Invalid Page Size";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for GET-C-TERM-STATUS-LIST
                    case "GET-C-TERM-STATUS-LIST":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Trial Id";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-700":
                                    strStatus = "Invalid Page Number";
                                    break;
                                case "-800":
                                    strStatus = "Invalid Page Size";
                                    break;
                            }
                            break;
                        }
                    #endregion

                    #region Error Codes for GET-EXPORT-STRUCTURE
                    case "GET-EXPORT-STRUCTURE":
                        {
                            switch (strPaceResponseStatus)
                            {
                                case "0":
                                    strStatus = "Internal Failure: Unknown Error";
                                    break;
                                case "100":
                                    strStatus = "Success";
                                    break;
                                case "-200":
                                    strStatus = "Invalid Message Format";
                                    break;
                                case "-400":
                                    strStatus = "Invalid Trial Id";
                                    break;
                                case "-500":
                                    strStatus = "Invalid Dictionary Code";
                                    break;
                                case "-600":
                                    strStatus = "Invalid Dictionary Class";
                                    break;
                                case "-700":
                                    strStatus = "Invalid Page Number";
                                    break;
                                case "-800":
                                    strStatus = "Invalid Page Size";
                                    break;
                                case "-900":
                                    strStatus = "Invalid Sort Order";
                                    break;
                            }
                            break;
                        }
                    #endregion
                }
                return strStatus;
            }
            catch (Exception ExCheckCodingResponse)
            {
                AccLogHandler.LogException(pstrTrialName, ExCheckCodingResponse);
                return "Error";
            }
            finally
            {
                // dtblTopicList.Dispose();
            }
        }
        
        # region 
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCodingServiceActive
        Description : This method used to get the Coding Service Active
        Author : Mohammed Kabir Rebai S
        Arguments : 
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public string  GetCodingServiceActive()
        {
            try
            {
                objCommon.GetDataFromConfig(Convert.ToString(HttpContext.Current.Session["TrialName"]), ref objXMLDoc);
                XmlNode objXmlNode = objXMLDoc.SelectSingleNode("configuration/coding");
                if (objXmlNode != null)
                {
                    pstrCodingEngine = Convert.ToString(objXmlNode.FirstChild.InnerText).ToUpper();
                }                
            }
            catch(Exception exGetCodingServiceActive)
            {
                AccLogHandler.LogException(Convert.ToString(HttpContext.Current.Session["TrialName"]), exGetCodingServiceActive);
            }
            return pstrCodingEngine;
        }

        # endregion 
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDictdetails
        Description : This method used to get the DictTerms.
        Author : Vasanth M
        Arguments : pstrTrialName
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetDictdetails(string pstrTrialName, string pstrDicCode, ref DataTable dtblDictionary)
        {
            string strQuery = string.Empty;
            //DataTable dtblDictionary = null;
            string strDictID = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                strQuery = "SELECT DISTINCT(DICTID),DICTNAME,DICT_CLASS,DICT_CODE FROM CODEDTERMS where DICT_CODE='" + pstrDicCode + "' ORDER BY DICTID";
                dtblDictionary = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                dtblDictionary = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblDictionary.Rows.Count > 0)
                {
                    strDictID = dtblDictionary.Rows[0]["DICTID"].ToString();
                }
            }
            catch (Exception ExRejectTerm)
            {
                AccLogHandler.LogException(pstrTrialName, ExRejectTerm);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
                if (dtblDictionary != null)
                    dtblDictionary.Dispose();
            }
            return strDictID;
        }
    }
}