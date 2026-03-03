using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using System.IO;
using System.Web;
using System.EnterpriseServices;
using System.Reflection;
using System.Data;
using System.Xml.Linq;

namespace Acceliant.GlobalizationHandler
{
    public class GlobalizationManager
    {
        /// <summary>
        /// GetResourceLabel
        /// </summary>
        /// <param name="strLanguage"></param>
        /// <param name="strResourceID"></param>
        /// <returns></returns>
        public string GetResourceLabel(string strLanguage, string strResourceID, ref string strResourceDesc)
        {
            XDocument xmlLinqDoc = new XDocument();
            string strResourceLabel = string.Empty;
            try
            {
                GetXMLDocument(strLanguage, 0, ref xmlLinqDoc);
                XElement xEle = xmlLinqDoc.XPathSelectElement("//Resource[@ID=\'" + strResourceID + "\']");
                if (xEle != null)
                {
                    strResourceLabel = xEle.Attribute("Value").Value;
                    strResourceDesc = xEle.Attribute("Description").Value;
                }
                xmlLinqDoc = null;
                return strResourceLabel;
            }
            catch (Exception objEx)
            {
                WriteToLog(objEx.ToString());
                xmlLinqDoc = null;
                return null;
            }
        }

        /// <summary>
        /// GetMultipleResourceLabels
        /// </summary>
        /// <param name="strLanguage"></param>
        /// <param name="strResourceIDs"></param>
        /// <returns></returns>
        public DataTable GetMultipleResourceLabels(string strLanguage, string[] strResourceIDs)
        {
            XDocument xmlLinqDoc = new XDocument();
            string test = string.Empty;
            try
            {
                GetXMLDocument(strLanguage, 0, ref xmlLinqDoc);
                DataTable dtResLables = new DataTable("Resources");
                dtResLables.Columns.Add("RESOURCEID");
                dtResLables.Columns.Add("RESOURCEVALUE");
                dtResLables.Columns.Add("RESOURCEDESC");
                foreach (string strResourceID in strResourceIDs)
                {
                    test = strResourceID;
                    XElement xEle = xmlLinqDoc.XPathSelectElement("//Resource[@ID=\'" + strResourceID + "\']");
                    DataRow drow = dtResLables.NewRow();
                    drow[0] = strResourceID;
                    if (xEle != null)
                    {
                        drow[1] = xEle.Attribute("Value").Value;
                        drow[2] = xEle.Attribute("Description").Value;
                    }
                    dtResLables.Rows.Add(drow);
                }
                xmlLinqDoc = null;
                return dtResLables;
            }
            catch (Exception objEx)
            {
                WriteToLog(objEx.ToString());
                xmlLinqDoc = null;
                return null;
            }
        }

        /// <summary>
        /// GetMultipleResourceLabels
        /// </summary>
        /// <param name="strLanguage"></param>
        /// <param name="strResourceIDs"></param>
        /// <returns></returns>
        public DataTable GetResourceLabelsForOthers(string strLanguage, string[] strResourceIDs)
        {
            XDocument xmlLinqDoc = new XDocument();
            string test = string.Empty;
            try
            {
                GetXMLDocument(strLanguage, 1, ref xmlLinqDoc);
                DataTable dtResLables = new DataTable("Resources");
                dtResLables.Columns.Add("RESOURCEID");
                dtResLables.Columns.Add("RESOURCEVALUE");
                dtResLables.Columns.Add("RESOURCEDESC");
                foreach (string strResourceID in strResourceIDs)
                {
                    test = strResourceID;
                    XElement xEle = xmlLinqDoc.XPathSelectElement("//Resource[@ID=\'" + strResourceID + "\']");
                    DataRow drow = dtResLables.NewRow();
                    drow[0] = strResourceID;
                    drow[1] = xEle.Attribute("Value").Value;
                    drow[2] = xEle.Attribute("Description").Value;
                    dtResLables.Rows.Add(drow);
                }
                xmlLinqDoc = null;
                return dtResLables;
            }
            catch (Exception objEx)
            {
                WriteToLog(objEx.ToString());
                xmlLinqDoc = null;
                return null;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="strLanguage"></param>
        /// <returns></returns>
        private void GetXMLDocument(string strLanguage, int intFlag, ref XDocument xmlDoc)
        {
            string strXMLFilePath = string.Empty;
            if (intFlag == 0)
                strXMLFilePath = HttpContext.Current.Server.MapPath("~\\ResourceFiles\\Resource_" + strLanguage + ".xml");
            else
            {
                string strAssemblyName = System.Reflection.Assembly.GetExecutingAssembly().Location;
                strAssemblyName = Path.GetDirectoryName(strAssemblyName);
                strAssemblyName = strAssemblyName.Replace("bin\\Debug", "");
                strAssemblyName = strAssemblyName.Replace("bin\\Release", "");
                strAssemblyName = strAssemblyName.Replace("\\bin", "\\");
                strXMLFilePath = strAssemblyName + "ResourceFiles\\Resource_" + strLanguage + ".xml";
            }
            xmlDoc = XDocument.Load(strXMLFilePath);
        }

        private void WriteToLog(string logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("C:\\ResourceMgr.log");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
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
