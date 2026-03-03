using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Caching;
using Microsoft.Practices.EnterpriseLibrary.Caching;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using System.Xml;
using System.Configuration;

/// <summary>
/// This class is a Singleton class used to load the config fields from configuration file.
/// </summary>
namespace Acceliant.EPRO
{
    public class EproConfigItems : EPROBasePage
    {
        #region varibles
        private static EproConfigItems eproConfigItems;
        string dataFilePath = string.Empty;
        string helpDeskMailID = string.Empty;
        string errorMessage = string.Empty;
        #endregion

        /// <summary>
        /// Private constructor
        /// </summary>
        /// <param name="TrialName">TrialName</param>
        private EproConfigItems(string TrialName)
        {
            XmlNode node = GetConfigElements(TrialName);
            if (node != null)
            {
                if (node.SelectSingleNode("DataFilesPath") != null)
                {
                    dataFilePath = node.SelectSingleNode("DataFilesPath").InnerText.Trim();
                }
                if (node.SelectSingleNode("HelpDeskMailID") != null)
                {
                    helpDeskMailID = node.SelectSingleNode("HelpDeskMailID").InnerText.Trim();
                }
            }
            else
            {
                errorMessage = "Trial is not exist or not configured";
            }
        }

        /// <summary>
        /// This method is static method which is used to load the config items and put it in cache.
        /// </summary>
        /// <param name="TrialName">Trial Name</param>
        /// <returns>EproConfigItems class</returns>
        public static EproConfigItems GetEproConfigItemsObject(string TrialName)
        {
            ICacheManager cache = EnterpriseLibraryContainer.Current.GetInstance<ICacheManager>();
            eproConfigItems = (EproConfigItems)cache[TrialName];
            eproConfigItems = null;
            if (eproConfigItems == null)
            {
                eproConfigItems = new EproConfigItems(TrialName);
                cache.Add(TrialName, eproConfigItems);
            }
            return eproConfigItems;
        }

        private XmlNode GetConfigElements(string TrialName)
        {
            try
            {
                XmlDocument xmlConfigFile = new XmlDocument();
                string configFilePath = Server.MapPath("~") + "\\Epro_Config.xml";
                xmlConfigFile.Load(configFilePath);
                XmlNode node = xmlConfigFile.SelectSingleNode("Trials").SelectSingleNode(TrialName);

                return node;
            }
            catch
            {
                throw;
            }
        }

        public string FullyQualifiedApplicationPath
        {
            get
            {
                //Return variable declaration
                string appPath = null;

                //Getting the current context of HTTP request
                HttpContext context = HttpContext.Current;

                //Checking the current context content
                if (context != null)
                {
                    //Formatting the fully qualified website url/name
                    appPath = string.Format("{0}://{1}{2}{3}", context.Request.Url.Scheme, context.Request.Url.Host, context.Request.Url.Port == 80 ? string.Empty : ":" + context.Request.Url.Port, context.Request.ApplicationPath);

                }

                return appPath;
            }
        }
        public string DataFilePath
        {
            get { return dataFilePath; }
        }
        public string HelpDeskMailID
        {
            get { return helpDeskMailID; }
        }
        public string ErrorMessage
        {
            get { return errorMessage; }
        }

    }
}