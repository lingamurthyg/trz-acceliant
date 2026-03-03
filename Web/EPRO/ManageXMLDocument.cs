using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using Microsoft.Practices.EnterpriseLibrary.Caching;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using System.IO;

/// <summary>
/// This class is used to load the section xml.
/// </summary>
namespace Acceliant.EPRO
{
    public class ManageXMLDocument
    {
        string trialName = string.Empty;
        public static string[] compareOperator = new string[] { "==", "<>", "<=", ">=", "<", ">", "!=" };
        public ManageXMLDocument(string TrialName)
        {
            trialName = TrialName;
        }

        /// <summary>
        /// This class is used to get the section xml.
        /// </summary>
        /// <param name="sectionName">Section Name</param>
        /// <returns>section xml as string</returns>
        public string GetXML(string sectionName)
        {
            try
            {
                string xmlFilePath = string.Empty;
                XmlDocument xmlFormQuestions;
                ICacheManager cache = EnterpriseLibraryContainer.Current.GetInstance<ICacheManager>();
                xmlFormQuestions = (XmlDocument)cache[trialName + sectionName];
                xmlFormQuestions = null;
                if (xmlFormQuestions == null)
                {
                    xmlFormQuestions = new XmlDocument();
                    EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                    xmlFilePath = eproConfigItems.DataFilePath + "DeployedForms\\" + sectionName + ".xml";
                    xmlFormQuestions.Load(xmlFilePath);
                    cache.Add(trialName + sectionName, xmlFormQuestions);
                }
                return xmlFormQuestions.InnerXml.ToString();
            }
            catch
            {
                throw;
            }
        }

        public void GetUIRules(string fieldName, string section, ref XmlNode[] fieldRuleList)
        {
            try
            {
                XmlDocument uiRules = new XmlDocument();
                EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                string xmlFilePath = eproConfigItems.DataFilePath + "DeployedForms\\UIRules.xml";
                if (File.Exists(xmlFilePath))
                {
                    FileStream stream = new FileStream(xmlFilePath, FileMode.Open, FileAccess.Read);
                    uiRules.Load(xmlFilePath);
                    WriteToLog("xmlFilePath = " + xmlFilePath);

                    XmlNodeList ruleList = uiRules.SelectNodes("//Rule");
                    int maxRows = ruleList.Count;
                    fieldRuleList = new XmlNode[ruleList.Count];
                    int i = 0;
                    foreach (XmlNode xmlNode in ruleList)
                    {
                        string ruleText = xmlNode.SelectSingleNode("RuleText").InnerText.ToLower();
                        WriteToLog("ruleText = " + ruleText);
                        string compOperator = string.Empty;
                        for (int k = 0; k < compareOperator.Length; k++)
                        {
                            if (ruleText.ToLower().IndexOf(compareOperator[k]) != -1)
                            {
                                compOperator = compareOperator[k];
                                break;
                            }
                        }
                        string field = section + "." + fieldName;
                        WriteToLog("field = " + field);
                        WriteToLog("compOperator = " + compOperator);
                        if (!string.IsNullOrEmpty(compOperator))
                        {
                            string[] result = ruleText.Split(new string[] { compOperator }, StringSplitOptions.None);
                            if (result[0].Trim().ToLower() == field.ToLower())
                            {
                                fieldRuleList[i++] = xmlNode;
                            }
                        }
                        else
                        {
                            if (ruleText.ToLower().Contains(field.ToLower()))
                            {
                                fieldRuleList[i++] = xmlNode;
                            }
                        }
                    }
                    stream.Close();
                }
            }
            catch
            {
                throw;
            }
        }

        public void GetDerivedFormulas(string fieldId, string sectionId, ref XmlNode[] derivedFormulas)
        {
            try
            {
                XmlDocument xmlderivedFormulas = new XmlDocument();
                EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                string xmlFilePath = eproConfigItems.DataFilePath + "DeployedForms\\DerivedFields.xml";
                if (File.Exists(xmlFilePath))
                {
                    FileStream stream = new FileStream(xmlFilePath, FileMode.Open, FileAccess.Read);
                    xmlderivedFormulas.Load(xmlFilePath);
                    XmlNodeList ruleList = xmlderivedFormulas.SelectNodes("//DerivedFormula");
                    int maxRows = ruleList.Count;
                    derivedFormulas = new XmlNode[ruleList.Count];
                    int i = 0;
                    foreach (XmlNode xmlNode in ruleList)
                    {
                        string sourceFieldId = xmlNode.SelectSingleNode("SectionID").InnerText.ToLower() + xmlNode.SelectSingleNode("SourceFieldID").InnerText.ToLower();
                        WriteToLog("sourceFieldId = " + sourceFieldId);
                        if (sourceFieldId.ToLower() == fieldId.ToLower())
                        {
                            derivedFormulas[i++] = xmlNode;
                        }
                    }
                    stream.Close();
                }
            }
            catch
            {
                throw;
            }
        }

        private void WriteToLog(string logMessage)
        {
            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = System.IO.File.AppendText("C:\\EPROXmlReader.log");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }
        }

        public XmlDocument GetXMLforDerivedFormulas()
        {
            try
            {
                XmlDocument xmlderivedFormulas = new XmlDocument();
                EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                string xmlFilePath = eproConfigItems.DataFilePath + "DeployedForms\\DerivedFields.xml";
                if (File.Exists(xmlFilePath))
                {
                    FileStream stream = new FileStream(xmlFilePath, FileMode.Open, FileAccess.Read);
                    xmlderivedFormulas.Load(xmlFilePath);
                    stream.Close();
                }
                else
                {
                    xmlderivedFormulas = null;
                }
                return xmlderivedFormulas;
            }
            catch
            {
                throw;
            }
        }

        public XmlDocument GetXMLforUIRules()
        {
            try
            {
                XmlDocument xmlderivedFormulas = new XmlDocument();
                EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                string xmlFilePath = eproConfigItems.DataFilePath + "DeployedForms\\UIRules.xml";
                if (File.Exists(xmlFilePath))
                {
                    FileStream stream = new FileStream(xmlFilePath, FileMode.Open, FileAccess.Read);
                    xmlderivedFormulas.Load(xmlFilePath);
                    stream.Close();
                }
                else
                {
                    xmlderivedFormulas = null;
                }
                return xmlderivedFormulas;
            }
            catch
            {
                throw;
            }
        }
    }
}