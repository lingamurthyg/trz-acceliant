/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant DataAccessLayer
File Name : Configuration.cs
Type : DBLayer Object
Description : 
Author : Trianz
Copyright : Trianz
Current Version : 1.0
Created on : 11-Jul-2012
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         11-Jul-2012     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */
using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Web;
using System.Xml;
using Microsoft.Win32;
using System.IO;

namespace Acceliant.DataHandler
{
    public static class Configuration
    {
        const string DEFAULTobjConnection_KEY = "defaultConnection";
        public static string DefaultConnection
        {
            get
            {
                string strReturn = string.Empty;
                if (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location).Contains("Temporary ASP.NET Files"))
                {
                    strReturn = ConfigurationManager.AppSettings[DEFAULTobjConnection_KEY];
                }
                else
                {
                    string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                    string strDataFileName = strBasePath + "\\Web.Config";
                    ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                    configFileMap.ExeConfigFilename = strDataFileName;
                    System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                    strReturn = config.AppSettings.Settings[DEFAULTobjConnection_KEY].Value.ToString();
                }
                return strReturn;
            }
        }

        public static string ProviderName
        {
            get
            {
                string strReturn = string.Empty;
                if (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location).Contains("Temporary ASP.NET Files"))
                {
                    strReturn = ConfigurationManager.ConnectionStrings[DefaultConnection].ProviderName;
                }
                else
                {
                    string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                    string strDataFileName = strBasePath + "\\Web.Config";
                    ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                    configFileMap.ExeConfigFilename = strDataFileName;
                    System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                    strReturn = config.ConnectionStrings.ConnectionStrings[DefaultConnection].ProviderName;
                }
                return strReturn;
            }
        }

        public static string ConnectionString
        {
            get
            {
                string strReturn = string.Empty;
                if (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location).Contains("Temporary ASP.NET Files"))
                {
                    strReturn = ConfigurationManager.ConnectionStrings[DefaultConnection].ConnectionString;
                }
                else
                {
                    string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                    string strDataFileName = strBasePath + "\\Web.Config";
                    ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                    configFileMap.ExeConfigFilename = strDataFileName;
                    System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                    strReturn = config.ConnectionStrings.ConnectionStrings[DefaultConnection].ConnectionString;
                }
                return strReturn;
            }
        }

        public static string GetConnectionString(string connectionName)
        {
            try
            {
                string strReturn = string.Empty;
                if (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location).Contains("Temporary ASP.NET Files"))
                {
                    strReturn = ConfigurationManager.ConnectionStrings[connectionName].ConnectionString;
                }
                else
                {
                    string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                    string strDataFileName = strBasePath + "\\Web.Config";
                    ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                    configFileMap.ExeConfigFilename = strDataFileName;
                    System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                    strReturn = config.ConnectionStrings.ConnectionStrings[connectionName].ConnectionString;
                }
                return strReturn;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }

        public static string GetProviderName(string connectionName)
        {
            try
            {
                string strReturn = string.Empty;
                if (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location).Contains("Temporary ASP.NET Files"))
                {
                    strReturn = ConfigurationManager.ConnectionStrings[connectionName].ProviderName;
                }
                else
                {
                    string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                    string strDataFileName = strBasePath + "\\Web.Config";
                    ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                    configFileMap.ExeConfigFilename = strDataFileName;
                    System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                    strReturn = config.ConnectionStrings.ConnectionStrings[connectionName].ProviderName;
                }
                return strReturn;
            }
            catch (Exception objEx)
            {
                throw objEx;
            }

        }
        private static void WriteToLog(string logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText("C:\\ConfigTest.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }

        public static string GetPasswordEncryptionStatus
        {
            get
            {
                string strReturn = string.Empty;
                if (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location).Contains("Temporary ASP.NET Files"))
                {
                    strReturn = ConfigurationManager.AppSettings["PasswordEncryption"].Trim();
                }
                else
                {
                    string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                    string strDataFileName = strBasePath + "\\Web.Config";
                    ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                    configFileMap.ExeConfigFilename = strDataFileName;
                    System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                    AppSettingsSection section = (config.GetSection("appSettings") as AppSettingsSection);
                    strReturn = section.Settings["PasswordEncryption"].Value;
                }
                return strReturn;
            }            
        }


        public static string GetSMTPClientHostAddress
        {
            get
            {
                string strReturn = string.Empty;
                if (Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location).Contains("Temporary ASP.NET Files"))
                {
                    strReturn = ConfigurationManager.AppSettings["SMTPHostAddress"].Trim();
                }
                else
                {
                    string strExecutionPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    string strBasePath = strExecutionPath.Remove(strExecutionPath.LastIndexOf('\\'));
                    string strDataFileName = strBasePath + "\\Web.Config";                  
                    ExeConfigurationFileMap configFileMap = new ExeConfigurationFileMap();
                    configFileMap.ExeConfigFilename = strDataFileName;
                    System.Configuration.Configuration config = ConfigurationManager.OpenMappedExeConfiguration(configFileMap, ConfigurationUserLevel.None);
                    AppSettingsSection section = (config.GetSection("appSettings") as AppSettingsSection);
                    strReturn = section.Settings["SMTPHostAddress"].Value;                   
                }
                return strReturn;
            }
        }


    }
}
