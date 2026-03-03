using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Linq;
using System.IO;
using System.Reflection;
using Acceliant.LogHandler;

namespace TrialCreation
{
    public class Globalization
    {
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
                    drow[1] = xEle.Attribute("Value").Value;
                    drow[2] = xEle.Attribute("Description").Value;
                    dtResLables.Rows.Add(drow);
                }
                xmlLinqDoc = null;
                return dtResLables;
            }
            catch (Exception objEx)
            {
                AccLogHandler.LogMessage("", "Failed while getting data :" + objEx);
                xmlLinqDoc = null;
                return null;
            }
        }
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
    }
}