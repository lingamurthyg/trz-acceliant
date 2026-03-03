using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.Xml;
using System.Xml.XPath;
using System.EnterpriseServices;
using System.IO;
using System.Web;
using System.Data;
using System.Net;
using Acceliant.GlobalizationHandler;

namespace Acceliant.AcceliantSMSLibrary
{
    public class SMSGateWay
    {
        public void SendSMS(string pstrTrialName, string pstrMessage,string pstrToList, ref string strStatusMessage)
        {
            string strXMLFilePath = string.Empty;
            StringBuilder strURL = null;
            string[] strarrMsg = null;
            string strSuccess = "Successfully";
            XmlDocument xmlConfigFile = null;
            string strSender = string.Empty;
            try
            {
                xmlConfigFile = new XmlDocument();
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath("~\\TrialConfigFiles\\SMS.config"));
                strURL = new StringBuilder();
                XmlNodeList objXMLNodeList = xmlConfigFile.SelectNodes("configuration/smsconfig/sender");
                foreach (XmlNode xmlNode in objXMLNodeList)
                {
                    if(xmlNode.Attributes["ID"].Value.ToString() == pstrTrialName)
                    {
                        strSender = xmlNode.InnerText;
                        break;
                    }
                }
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/url").InnerText);
                strURL.Append("user=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/username").InnerText);
                strURL.Append("&pwd=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/password").InnerText);
                strURL.Append("&to=");
                strURL.Append(pstrToList);
                strURL.Append("&sid=");
                strURL.Append(strSender);
                strURL.Append("&msg=");
                strURL.Append(pstrMessage);
                strURL.Append("&fl=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/format").InnerText);
                GetExecutedResult(strURL.ToString(), ref strStatusMessage);
                if (strStatusMessage.IndexOf('+') > 0)
                {
                    strarrMsg = strStatusMessage.Split('+');
                    if (strarrMsg[3].ToString().Trim().Equals(strSuccess))
                    {
                        strStatusMessage = "Success";
                    }
                    else
                    {
                        strStatusMessage = "Failure";
                    }
                }
            }
            catch (Exception ex)
            {
                strStatusMessage = "Failure";
                //throw ex;
            }
            finally
            {
              strURL = null;
              if (xmlConfigFile != null)
              {
                  xmlConfigFile = null;
              }
            }
        }
        public static void GetExecutedResult(string pstrURL, ref string strResult)
        {
            string strPost = string.Empty;
            StreamWriter stmWriter = null;
            try
            {
                HttpWebRequest objRequest = (HttpWebRequest)WebRequest.Create(pstrURL);
                objRequest.Method = "POST";
                objRequest.ContentLength = strPost.Length;
                objRequest.ContentType = "application/x-www-form-urlencoded";
                stmWriter = new StreamWriter(objRequest.GetRequestStream());
                stmWriter.Write(strPost);
                HttpWebResponse objResponse = (HttpWebResponse)objRequest.GetResponse();
                using (StreamReader sr =
                new StreamReader(objResponse.GetResponseStream()))
                {
                    strResult = sr.ReadToEnd();
                    sr.Close();
                }
            }
            catch (Exception ex)
            {
               throw ex;
            }
            finally
            {
                if (stmWriter != null)
                {
                    stmWriter.Close();
                }
            }
        }
        #region SendSMSAPI
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SendSMSAPI
        Description   : Method is used to send the SMS from SMS GatewayHub
        Author        : Prakash Natarajan
        Arguments     : NA
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public static void SendSMSAPI(string pstrTrialName, string pstrMessage, string pstrToList, ref string strStatusMessage)
        {
            string strXMLFilePath = string.Empty;
            StringBuilder strURL = null;
            string[] strarrMsg = null;
            string strSuccess = string.Empty;
            XmlDocument xmlConfigFile = null;
            string strSender = string.Empty;            
            try
            {
                //Get Resource File Values
                GlobalizationManager objGlobal = new GlobalizationManager();
                SMSGateWay objConfig = new SMSGateWay();
                XmlDocument xmlResourceConfigFile = new XmlDocument();
                string strLanguage = string.Empty;
                objConfig.GetDataFromConfig(pstrTrialName, ref xmlResourceConfigFile);
                if (xmlResourceConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                {
                    strLanguage = xmlResourceConfigFile.SelectSingleNode("configuration/globalization/Language").InnerText;
                }
                objGlobal.GetResourceLabel(strLanguage, "RES_MSG_SUCCESSFULLY", ref strSuccess);
                
                //Get Resource File Values

                xmlConfigFile = new XmlDocument();
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath("~\\TrialConfigFiles\\SMS.config"));
                strURL = new StringBuilder();
                XmlNodeList objXMLNodeList = xmlConfigFile.SelectNodes("configuration/smsconfig/sender");
                foreach (XmlNode xmlNode in objXMLNodeList)
                {                    
                    strSender = xmlNode.InnerText;
                    break;                   
                }
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/url").InnerText);
                strURL.Append("APIKey=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/APIKey").InnerText);
                strURL.Append("&senderid=");
                strURL.Append(strSender);
                strURL.Append("&channel=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/channel").InnerText);
                strURL.Append("&DCS=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/DCS").InnerText);
                strURL.Append("&flashsms=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/flashsms").InnerText);
                strURL.Append("&number=");
                strURL.Append(pstrToList);
                strURL.Append("&text=");
                strURL.Append(pstrMessage);
                strURL.Append("&route=");
                strURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/route").InnerText);
                GetExecutedResult(strURL.ToString(), ref strStatusMessage);
                if (strStatusMessage.IndexOf('+') > 0)
                {
                    strarrMsg = strStatusMessage.Split('+');
                    if (strarrMsg[3].ToString().Trim().Equals(strSuccess))                
                        objGlobal.GetResourceLabel(strLanguage, "RES_MSG_SUCCESS", ref strStatusMessage);                         
                  
                    else                   
                        objGlobal.GetResourceLabel(strLanguage, "RES_MSG_FAILURE", ref strStatusMessage);                        
                   
                }
            }
            catch (Exception ex)
            {                
                throw ex;
            }           
        }
        #endregion

        #region SendSMSAPI
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SendSMS
        Description   : Method is used to send the SMS from ACL Mobile
        Author        : Prakash Natarajan
        Arguments     : NA
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public static void SendSMS(string pstrMessage, string pstrToList, ref string strStatusMessage)
        {
            StringBuilder lstrURL = null;
            XmlDocument xmlConfigFile = null;
            string lstrXMLFilePath = string.Empty;
            string lstrSuccess = string.Empty;
            string lstrFrom = string.Empty;
            string lstrTrialName = string.Empty;
            string[] lstrarrMsg = null;            
            try
            {
                //Get Resource File Values
                GlobalizationManager objGlobal = new GlobalizationManager();
                SMSGateWay objConfig = new SMSGateWay();
                XmlDocument xmlResourceConfigFile = new XmlDocument();
                string strLanguage = string.Empty;
                objConfig.GetDataFromConfig(lstrTrialName, ref xmlResourceConfigFile);
                if (xmlResourceConfigFile.SelectSingleNode("configuration/globalization/Language") != null)               
                    strLanguage = xmlResourceConfigFile.SelectSingleNode("configuration/globalization/Language").InnerText;               
                objGlobal.GetResourceLabel(strLanguage, "RES_MSG_SUCCESSFULLY", ref lstrSuccess);
                //Get Resource File Values

                xmlConfigFile = new XmlDocument();
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath("~\\TrialConfigFiles\\SMS.config"));
                lstrURL = new StringBuilder();
                XmlNodeList objXMLNodeList = xmlConfigFile.SelectNodes("configuration/smsconfig/from");
                foreach (XmlNode xmlNode in objXMLNodeList)
                {
                    lstrFrom = xmlNode.InnerText;
                    break;
                }
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/url").InnerText);
                lstrURL.Append("userId=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/userId").InnerText);
                lstrURL.Append("&pass=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/pass").InnerText);
                lstrURL.Append("&appid=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/appid").InnerText);
                lstrURL.Append("&subappid=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/subappid").InnerText);
                lstrURL.Append("&contenttype=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/contenttype").InnerText);
                lstrURL.Append("&to=");
                lstrURL.Append(pstrToList);
                lstrURL.Append("&from=");
                lstrURL.Append(lstrFrom);
                lstrURL.Append("&text=");
                lstrURL.Append(pstrMessage);
                lstrURL.Append("&selfid=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/selfid").InnerText);
                lstrURL.Append("&alert=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/alert").InnerText);
                lstrURL.Append("&dlrreq=");
                lstrURL.Append(xmlConfigFile.SelectSingleNode("configuration/smsconfig/dlreq").InnerText);              
                GetExecutedResult(lstrURL.ToString(), ref strStatusMessage);
                if (strStatusMessage.IndexOf('+') > 0)
                {
                    lstrarrMsg = strStatusMessage.Split('+');
                    if (lstrarrMsg[3].ToString().Trim().Equals(lstrSuccess))
                        objGlobal.GetResourceLabel(strLanguage, "RES_MSG_SUCCESS", ref strStatusMessage);

                    else
                        objGlobal.GetResourceLabel(strLanguage, "RES_MSG_FAILURE", ref strStatusMessage);

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetDataFromConfig
        Description   : Method is used to get the data from configuration file
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName, xmlConfigFile
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetDataFromConfig(string pstrTrialName, ref XmlDocument pxmlConfigFile)
        {
            string strContactNumber = string.Empty;
            string strEMailID = string.Empty;
            string strdefaultConfigFile = string.Empty;
            try
            {
                string strGetPath = string.Empty;
                string[] strarrPath;
                try
                {
                    strGetPath = HttpContext.Current.Request.ServerVariables["PATH_INFO"];
                    strarrPath = strGetPath.Split('/');

                    if (Convert.ToBoolean(File.Exists(HttpContext.Current.Server.MapPath("\\" + strarrPath[1].ToString()) + "\\TrialConfigFiles\\" + pstrTrialName + ".Config").ToString()))
                        strdefaultConfigFile = @"~\\TrialConfigFiles\\" + pstrTrialName + ".Config";
                    else
                        strdefaultConfigFile = @"~\\TrialConfigFiles\\Default.Config";
                    pxmlConfigFile.Load(HttpContext.Current.Server.MapPath(strdefaultConfigFile));
                }
                catch
                {
                    strGetPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
                    strGetPath = strGetPath.Replace("bin", "TrialConfigFiles");
                    strdefaultConfigFile = strGetPath + "\\" + pstrTrialName + ".Config";
                    if (Convert.ToBoolean(File.Exists(strGetPath + "\\" + pstrTrialName + ".Config").ToString()))
                        strdefaultConfigFile = strGetPath + "\\" + pstrTrialName + ".Config";
                    else
                        strdefaultConfigFile = strGetPath + "\\Default.Config";
                    pxmlConfigFile.Load(strdefaultConfigFile);
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }           
        }
    }
}
