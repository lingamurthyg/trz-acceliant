using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Xml;
using System.IO;
using System.Collections.Generic;
using Acceliant.LogHandler;
/// <summary>
/// Summary description for EproResourceManager
/// </summary>
namespace Acceliant.EPRO
{
    public class EproResourceManager
    {
        string trialName = string.Empty;
        public EproResourceManager(string TrialName)
        {
            trialName = TrialName;
        }

        public string LoadResource(string resID)
        {
            EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
            string xmlFilePath = eproConfigItems.DataFilePath + "\\Resource_Epro.xml";

            try
            {
                FileStream stream = new FileStream(xmlFilePath, FileMode.Open);
                XmlDocument doc = new XmlDocument();
                doc.Load(stream);
                XmlNode selNode = doc.SelectSingleNode("//Resource[@ID=\'" + resID + "\']");
                string resValue = selNode.Attributes[1].Value;
                stream.Close();
                return resValue;
            }
            catch (Exception ExLoadResource)
            {
                AccLogHandler.LogEproException(trialName, ExLoadResource);
            }
            return "";
        }

        public Dictionary<string, string> LoadEproResources(string langID, ref string errorMsg)
        {
            EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
            string xmlFilePath = string.Empty;
            if (!string.IsNullOrEmpty(langID))
            {
                xmlFilePath = eproConfigItems.DataFilePath + "EPRO\\Resource\\Resource_Epro_" + langID + ".xml";
            }
            else
            {
                xmlFilePath = eproConfigItems.DataFilePath + "EPRO\\Resource\\Resource_Epro.xml";
            }
            Dictionary<string, string> resourceKeyValue = new Dictionary<string, string>();
            try
            {
                if (File.Exists(xmlFilePath))
                {
                    FileStream stream = new FileStream(xmlFilePath, FileMode.Open);
                    XmlDocument doc = new XmlDocument();
                    doc.Load(stream);
                    XmlNodeList selNodeList = doc.SelectNodes("//Resource");
                    int maxRows = selNodeList.Count;
                    foreach (XmlNode xmlNode in selNodeList)
                    {
                        resourceKeyValue[xmlNode.Attributes[0].Value] = xmlNode.Attributes[1].Value;
                    }
                    stream.Close();
                }
                else
                {
                    errorMsg = "Resource file not found";
                }
            }
            catch(Exception ExLoadEproResources)
            {
                errorMsg = ExLoadEproResources.Message;
                //throw;
            }
            return resourceKeyValue;
        }
    }
}