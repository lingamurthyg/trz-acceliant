/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Common
File Name : Common.cs
Type : Common Interface 
Description : This class is used to display all common methods
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Feb-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;
using System.IO;
using System.Collections;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;


namespace Acceliant.CoreLibrary
{
    public class Common
    {
        public const string ORACLEDB = "ORACLE";
        public const string SQLSERVERDB = "SQLSERVER";

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetLocalizedString
        Description : This method used to get the Localized string.
        Author : SARANYADEVI G
        Arguments : pstrTrialName
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetLocalizedString(string pstrTrialName,string pstrLanguage,string pstrLocalizedString)
        {
            StringBuilder strQuery = new StringBuilder();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblDictionary = new DataTable();
            string strLocalizedString = string.Empty;
            string strResourceDesc=string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                switch (pstrLocalizedString.ToLower())
                {
                    case "submitted":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SUBMITTED", ref strResourceDesc);
                        break;
                    case "ecrf attachment":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_ECRFATTACHMENT", ref strResourceDesc);
                        break;
                    case "ecrf notes":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_ECRFNOTES", ref strResourceDesc);
                        break;
                    case "ecrf signed":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_ECRFSIGNED", ref strResourceDesc);
                        break;
                    case "section signed":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECTIONSIGNED", ref strResourceDesc);
                        break;
		            case "enrollment":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_ENROLLMENT", ref strResourceDesc);
                        break;                        
		            case "initial entry":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_INITIALENTRY", ref strResourceDesc);
                        break;                                 
		            case "rule overridden":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_RULEOVERRIDENAUDIT", ref strResourceDesc);
                        break;
		            case "resolved query":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_RESOLVEDQUERY", ref strResourceDesc);
                        break;
		            case "changedata":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_CHANGEDATA", ref strResourceDesc);
                        break;
		            case "change data":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_CHANGEDATA", ref strResourceDesc);
                        break;
		            case "field attachment":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_FIELDATTACHMENT", ref strResourceDesc);
                        break;
		            case "section attachment":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECTIONATTACHMENT", ref strResourceDesc);
                        break;
		            case "first pass entry":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_FIRSTPASSENTRY", ref strResourceDesc);
                        break;
		            case "second pass entry":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECONDPASSENTRY", ref strResourceDesc);
                        break;
		            case "data locked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_DATALOCKED", ref strResourceDesc);
                        break;
		            case "visit locked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_VISITLOCKED", ref strResourceDesc);
                        break;
		            case "section locked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECTIONLOCKED", ref strResourceDesc);
                        break;
		            case "visit unlocked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_VISITUNLOCKED", ref strResourceDesc);
                        break;
		            case "section unlocked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECTIONUNLOCKED", ref strResourceDesc);
                        break;
		            case "data unlocked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_DATAUNLOCKED", ref strResourceDesc);
                        break;
		            case "section undeleted":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECTIONUNDELETED", ref strResourceDesc);
                        break;
		            case "section deleted":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECTIONDELETED", ref strResourceDesc);
                        break;
		            case "value adjudicated":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_VALUEADJUDICATED", ref strResourceDesc);
                        break;
		            case "un-cancelled visit":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_UNCANCELLEDVISIT", ref strResourceDesc);
                        break;
		            case "cancelled visit":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_CANCELLEDVISIT", ref strResourceDesc);
                        break;
		            case "crf locked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_CRFLOCKED", ref strResourceDesc);
                        break;
		            case "crf unlocked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_CRFUNLOCKED", ref strResourceDesc);
                        break;
		            case "un-monitored":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_UNMONITORED", ref strResourceDesc);
                        break;
		            case "added unscheduled visit":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_ADDEDUNSCHEDULEDVISIT", ref strResourceDesc);
                        break;
		            case "monitored":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_MONITORED", ref strResourceDesc);
                        break;
		            case "monitoring notes":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_CRFPRNTPREVW_NOTSMONTR", ref strResourceDesc);
                        break;
		            case "un-monitoring notes":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_UNMONITORINGNOTES", ref strResourceDesc);
                        break;
		            case "field notes":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_FIELDNOTES", ref strResourceDesc);
                        break;
		            case "row added after submission":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_ROWAFTERSUBMISSION", ref strResourceDesc);
                        break;
		            case "section notes":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SECNOTES", ref strResourceDesc);
                        break;		                
		            case "site locked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SITELOCK", ref strResourceDesc);
                        break;		                
		            case "site unlocked":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_SITEUNLOCK", ref strResourceDesc);
                        break;		                
		            case "derivedfield":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_DERIVEDFLD", ref strResourceDesc);
                        break;		               
		            case "added followup visit":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_ADDEDFOLLOWUPVISIT", ref strResourceDesc);
                        break;		               
		            case "rename followup visit":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_RENAMEFOLLOWUPVISIT", ref strResourceDesc);
                        break;		               
		            case "visit attachment":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_VISITATTACHMENT", ref strResourceDesc);
                        break;		                
		            case "visit notes":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_VISITNOTES", ref strResourceDesc);
                        break;		                
		            case "data changed without a query":
                        strLocalizedString = objGlobalization.GetResourceLabel(pstrLanguage,"RES_LBL_DATACHANGEWITHOUTQRY", ref strResourceDesc);
                        break;  
                 }
                //string strLocalizedStrings = objGlobalization.GetResourceLabel(pstrLanguage, strLocalizedString, ref strResourceDesc);
                return strLocalizedString;
            }
            catch (Exception ExLocalizedString)
            {
                AccLogHandler.LogException(pstrTrialName, ExLocalizedString);
                return "Error";
            }
            finally
            {
                objDBHelper = null;
                dtblDictionary.Dispose();
            }
        }        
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
                    if (Convert.ToBoolean(File.Exists(strGetPath +  "\\" + pstrTrialName + ".Config").ToString()))
                        strdefaultConfigFile = strGetPath + "\\" + pstrTrialName + ".Config";
                    else
                        strdefaultConfigFile = strGetPath + "\\Default.Config";
                    pxmlConfigFile.Load(strdefaultConfigFile);
                }
               
            }
            catch (Exception exLogin)
            {
                AccLogHandler.LogException(pstrTrialName, exLogin);
            }
            finally
            {
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetInfoFromConfigFile
        Description : This method used to get the values from congif file.
        Author : SARANYADEVI G
        Arguments : pstrTrialName
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetInfoFromConfigFile(string pstrTrialName,ref string strString)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                string strGetPath = string.Empty;
                string strdefaultConfigFile = string.Empty;
                string strAllowUserToChangeSubjectId = string.Empty;
                string strGenerateUniqueSeqForSite = string.Empty;
                string strAppendSiteId = string.Empty;
                string strFixedSubjectIdLength = string.Empty;
                string strAppendText = string.Empty;
                string strAppendTextDelimiter = string.Empty;
                string strScreeningDateFormat = string.Empty;
                string strSubjectInitialCapture = string.Empty;
                string strInfixText = string.Empty;

                string[] strarrPath;
                strGetPath = HttpContext.Current.Request.ServerVariables["PATH_INFO"];
                strarrPath = strGetPath.Split('/');

                if (Convert.ToBoolean(File.Exists(HttpContext.Current.Server.MapPath("\\" + strarrPath[1].ToString()) + "\\TrialConfigFiles\\" + pstrTrialName + ".Config").ToString()))
                    strdefaultConfigFile = @"~\\TrialConfigFiles\\" + pstrTrialName + ".Config";
                else
                    strdefaultConfigFile = @"~\\TrialConfigFiles\\Default.Config";

                //HardCoded Code // strdefaultConfigFile = "../Subjects/TrialConfigFiles/Default.Config";

                XmlDocument xmlConfigFile = new XmlDocument();
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath(strdefaultConfigFile));
                //HardCoded Code //xmlConfigFile.Load(strdefaultConfigFile);

                XmlNodeList xmlAllowUserToChangeSubjectId = xmlConfigFile.GetElementsByTagName("AllowUserToChangeSubjectId");
                foreach (XmlNode xn in xmlAllowUserToChangeSubjectId)
                {
                    strAllowUserToChangeSubjectId = xn.InnerText;
                }

                XmlNodeList xmlGenerateUniqueSeqForSite = xmlConfigFile.GetElementsByTagName("GenerateUniqueSeqForSite");
                foreach (XmlNode xn1 in xmlGenerateUniqueSeqForSite)
                {
                    strGenerateUniqueSeqForSite = xn1.InnerText;
                }

                XmlNodeList xmlAppendSiteId = xmlConfigFile.GetElementsByTagName("AppendSiteId");
                foreach (XmlNode xn2 in xmlAppendSiteId)
                {
                    strAppendSiteId = xn2.InnerText;
                }

                XmlNodeList xmlFixedSubjectIdLength = xmlConfigFile.GetElementsByTagName("FixedSubjectIdLength");
                foreach (XmlNode xn3 in xmlFixedSubjectIdLength)
                {
                    strFixedSubjectIdLength = xn3.InnerText;
                }

                XmlNodeList xmlAppendText = xmlConfigFile.GetElementsByTagName("AppendText");
                foreach (XmlNode xn4 in xmlAppendText)
                {
                    strAppendText = xn4.InnerText;
                }

                XmlNodeList xmlAppendTextDelimiter = xmlConfigFile.GetElementsByTagName("AppendTextDelimiter");
                foreach (XmlNode xn5 in xmlAppendTextDelimiter)
                {
                    strAppendTextDelimiter = xn5.InnerText;
                }

                XmlNodeList xmlScreeningDateFormat = xmlConfigFile.GetElementsByTagName("ScreeningDateFormat");
                foreach (XmlNode xn5 in xmlScreeningDateFormat)
                {
                    strScreeningDateFormat = xn5.InnerText;
                }
                XmlNodeList xmlSubjectInitialCapture = xmlConfigFile.GetElementsByTagName("SubjectInitialCapture");
                foreach (XmlNode xn6 in xmlSubjectInitialCapture)
                {
                    strSubjectInitialCapture = xn6.InnerText;                    
                }
                strSubjectInitialCapture = strSubjectInitialCapture != string.Empty && strSubjectInitialCapture != null ? strSubjectInitialCapture : "YES";//If Tag not present in the Config file
                XmlNodeList xmlInfixText = xmlConfigFile.GetElementsByTagName("InfixText");
                foreach (XmlNode xn7 in xmlInfixText)
                {
                    strInfixText = xn7.InnerText;
                }
                strInfixText = strInfixText != null ? strInfixText : string.Empty;//If Tag not present 

                strString = strAllowUserToChangeSubjectId + "&" + strGenerateUniqueSeqForSite + "&" + strAppendSiteId + "&" + strFixedSubjectIdLength + "&"
                    + strAppendText + "&" + strAppendTextDelimiter + "&" + strScreeningDateFormat + "&" + strSubjectInitialCapture + "&" + strInfixText;

                return strString;
            }
            catch (Exception ExGetInfoFromConfigFile)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetInfoFromConfigFile);
                return "Error";
            }
            finally
            {
                objDBHelper = null;                
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ReplaceLocalizedText
        Description : Loads the localized text for the corresponding Resource ID, and replaces the %%i%% with dynamic value passed through second parameter - array
        Author : GOWRISHANKAR S
        Arguments : LocalizedText, string[] pstrarrContent
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public string ReplaceLocalizedText(string pstrTrialName, string LocalizedText, string[] pstrarrContent)
        {
            string strFind = string.Empty;
            string strReplace = string.Empty;
            string strResult = string.Empty;
            try
            {
                for (int index = 0; index < pstrarrContent.Length; index++)
                {
                    strFind = "%%" + (index + 1).ToString() + "%%";
                    strReplace = pstrarrContent[index].ToString();
                    LocalizedText = LocalizedText.Replace(strFind, strReplace);
                }
                return LocalizedText;
            }
            catch (Exception ExReplaceLocalizedText)
            {
                AccLogHandler.LogException(pstrTrialName, ExReplaceLocalizedText);
                return strResult;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : TimeZoneInfo
        Description : Loads the localized text for the time zone
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, strLanguage, cboTimeZone
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void FillTimeZoneInfo(string pstrTrialName, string strLanguage, ref DropDownList cboTimeZone)
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            int lintTimeZoneLoop = 0;
            try
            {
                string[] strarrTimeZoneResoruceId = new string[39];
                string[] strarrTimeZoneResoruceValue = new string[39];
                strarrTimeZoneResoruceId[0] = "RES_LBL_GMTHAWAII";
                strarrTimeZoneResoruceId[1] = "RES_LBL_GMTALASKA";
                strarrTimeZoneResoruceId[2] = "RES_LBL_GMTTIJUANA";
                strarrTimeZoneResoruceId[3] = "RES_LBL_GMTMOUNTAINTIME";
                strarrTimeZoneResoruceId[4] = "RES_LBL_GMTARIZONA";
                strarrTimeZoneResoruceId[5] = "RES_LBL_GMTCENTRALTIME";
                strarrTimeZoneResoruceId[6] = "RES_LBL_GMTBOGOTA";
                strarrTimeZoneResoruceId[7] = "RES_LBL_GMTINDIANAEAST";
                strarrTimeZoneResoruceId[8] = "RES_LBL_GMTEASTERNTIME";
                strarrTimeZoneResoruceId[9] = "RES_LBL_GMTCARACASLAPAZ";
                strarrTimeZoneResoruceId[10] = "RES_LBL_GMTNEWFOUNDLAND";
                strarrTimeZoneResoruceId[11] = "RES_LBL_GMTBUENOSAIRES";
                strarrTimeZoneResoruceId[12] = "RES_LBL_GMTGREENWICHDUBLIN";
                strarrTimeZoneResoruceId[13] = "RES_LBL_GMTCASABLANCA";
                strarrTimeZoneResoruceId[14] = "RES_LBL_GMTBRUSSELS";
                strarrTimeZoneResoruceId[15] = "RES_LBL_GMTAMSTERDAM";
                strarrTimeZoneResoruceId[16] = "RES_LBL_GMTBRATISLAVA";
                strarrTimeZoneResoruceId[17] = "RES_LBL_GMTBELGRADE";
                strarrTimeZoneResoruceId[18] = "RES_LBL_GMTHELSINKI";
                strarrTimeZoneResoruceId[19] = "RES_LBL_GMTATHENS";
                strarrTimeZoneResoruceId[20] = "RES_LBL_GMTBAGHDAD";
                strarrTimeZoneResoruceId[21] = "RES_LBL_GMTNAIROBI";
                strarrTimeZoneResoruceId[22] = "RES_LBL_GMTABUDUBAI";
                strarrTimeZoneResoruceId[23] = "RES_LBL_GMTBAKU";
                strarrTimeZoneResoruceId[24] = "RES_LBL_GMTISLAMABAD";
                strarrTimeZoneResoruceId[25] = "RES_LBL_GMTBOMBAY";
                strarrTimeZoneResoruceId[26] = "RES_LBL_GMTCOLOMBO";
                strarrTimeZoneResoruceId[27] = "RES_LBL_GMTALMATY";
                strarrTimeZoneResoruceId[28] = "RES_LBL_GMTBANGKOK";
                strarrTimeZoneResoruceId[29] = "RES_LBL_GMTPERTH";
                strarrTimeZoneResoruceId[30] = "RES_LBL_GMTTAIPEI";
                strarrTimeZoneResoruceId[31] = "RES_LBL_GMTSINGAPORE";
                strarrTimeZoneResoruceId[32] = "RES_LBL_GMTBEIJING";
                strarrTimeZoneResoruceId[33] = "RES_LBL_GMTOSAKA";
                strarrTimeZoneResoruceId[34] = "RES_LBL_GMTSEOUL";
                strarrTimeZoneResoruceId[35] = "RES_LBL_GMTADELAIDE";
                strarrTimeZoneResoruceId[36] = "RES_LBL_GMTCANBERRA";
                strarrTimeZoneResoruceId[37] = "RES_LBL_GMTMAGADAN";
                strarrTimeZoneResoruceId[38] = "RES_LBL_GMTAUCKLAND";
                strarrTimeZoneResoruceValue[0] = "HST";
                strarrTimeZoneResoruceValue[1] = "AST";
                strarrTimeZoneResoruceValue[2] = "PST";
                strarrTimeZoneResoruceValue[3] = "MST";
                strarrTimeZoneResoruceValue[4] = "PNT";
                strarrTimeZoneResoruceValue[5] = "CST";
                strarrTimeZoneResoruceValue[6] = "IET1";
                strarrTimeZoneResoruceValue[7] = "IET2";
                strarrTimeZoneResoruceValue[8] = "EST";
                strarrTimeZoneResoruceValue[9] = "PRT";
                strarrTimeZoneResoruceValue[10] = "CNT";
                strarrTimeZoneResoruceValue[11] = "AGT";
                strarrTimeZoneResoruceValue[12] = "GMT";
                strarrTimeZoneResoruceValue[13] = "GMT1";
                strarrTimeZoneResoruceValue[14] = "ECT1";
                strarrTimeZoneResoruceValue[15] = "ECT2";
                strarrTimeZoneResoruceValue[16] = "ECT3";
                strarrTimeZoneResoruceValue[17] = "ECT4";
                strarrTimeZoneResoruceValue[18] = "EET1";
                strarrTimeZoneResoruceValue[19] = "EET2";
                strarrTimeZoneResoruceValue[20] = "EAT1";
                strarrTimeZoneResoruceValue[21] = "EAT2";
                strarrTimeZoneResoruceValue[22] = "NET1";
                strarrTimeZoneResoruceValue[23] = "NET2";
                strarrTimeZoneResoruceValue[24] = "PLT";
                strarrTimeZoneResoruceValue[25] = "IST";
                strarrTimeZoneResoruceValue[26] = "BST1";
                strarrTimeZoneResoruceValue[27] = "BST2";
                strarrTimeZoneResoruceValue[28] = "VST";
                strarrTimeZoneResoruceValue[29] = "CTT1";
                strarrTimeZoneResoruceValue[30] = "CTT2";
                strarrTimeZoneResoruceValue[31] = "CTT3";
                strarrTimeZoneResoruceValue[32] = "CTT4";
                strarrTimeZoneResoruceValue[33] = "JST1";
                strarrTimeZoneResoruceValue[34] = "JST2";
                strarrTimeZoneResoruceValue[35] = "ACT";
                strarrTimeZoneResoruceValue[36] = "AET";
                strarrTimeZoneResoruceValue[37] = "SST";
                strarrTimeZoneResoruceValue[38] = "NST";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrTimeZoneResoruceId);
                cboTimeZone.Items.Clear();
                for (lintTimeZoneLoop = 0; lintTimeZoneLoop < dtblResources.Rows.Count; lintTimeZoneLoop++)
                    cboTimeZone.Items.Add(new ListItem(dtblResources.Rows[lintTimeZoneLoop]["RESOURCEVALUE"].ToString(), strarrTimeZoneResoruceValue[lintTimeZoneLoop]));
                cboTimeZone.SelectedValue = "GMT";
            }
            catch (Exception ExTimeZoneInfo)
            {
                AccLogHandler.LogException(pstrTrialName, ExTimeZoneInfo);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }
                if (dbgRow.Cells[i].Controls.Count > indx)
                {
                    if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string sortOrder;
                        int sortOrderNo;
                        string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        //((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "LinkStyleBold";
                        SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                        if (sortOrderNo > 0)
                        {
                            if (sortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                Table tbl = new Table();
                                TableRow tblrow = new TableRow();
                                TableCell tblcell = new TableCell();
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                            }
                            else if (sortOrder.Equals("DESC"))
                            {
                                System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                                imgDown.ImageUrl = "~/images/SortDown.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                            }
                        }
                    }
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }


        #region Get Configuration Information from Default.config
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetDataFromConfig
        Description   : Method is used to get the data from configuration file
        Author        : S.Mohammed Kabir Rebai
        Arguments     : pstrTrailName
        Returns       : Hashtable
        ----------------------------------------------------------------------------------------------
        */
        public Hashtable GetLMSLanguageFromConfig(string pstrTrailName)
        {
            string strContactNumber = string.Empty;
            string strEMailID = string.Empty;
            string strdefaultConfigFile = string.Empty;
            Common objCommon = null;
            Hashtable hashtable = new Hashtable();
            try
            {
                objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(pstrTrailName, ref xmlConfigFile);
              
                if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                {

                    hashtable["Language"] = xmlConfigFile.SelectSingleNode("configuration/globalization/Language").InnerText;
                    hashtable["LMSActive"] = Convert.ToString(xmlConfigFile.SelectSingleNode("configuration/lms/active").InnerText).ToUpper();
                    hashtable["LMSURL"] = xmlConfigFile.SelectSingleNode("configuration/lms/url").InnerText;
                    hashtable["LMSWEBSERVICEURL"]=xmlConfigFile.SelectSingleNode("configuration/lms/webservice").InnerText;  
                }
               
            }
            catch (Exception exGetDataFromConfig)
            {
                AccLogHandler.LogPageException(pstrTrailName, exGetDataFromConfig);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
            return hashtable;
        }
        #endregion

        #region Get Configuration Information from Version.config
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetVersionDetails
        Description   : Method is used to get the data from Version.config file
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public string GetVersionDetails()
        {
            string defaultConfigFile = string.Empty;
            string strVersion;
            strVersion = "";
            try
            {
                XmlDocument xmlConfigFile = new XmlDocument();
                
                  
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath("~\\Portal\\Version.Config"));
                if (xmlConfigFile.SelectSingleNode("configuration").SelectSingleNode("version") != null)
                {
                    
                    strVersion = xmlConfigFile.SelectSingleNode("configuration/version").InnerText;
                }

                           }
            catch (Exception exLogin)
            {
                AccLogHandler.LogException("Mobile", exLogin);
               
            }

            return strVersion;
        }
        #endregion

        #region Insert data table into SQL
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : InsertDataToTable
        Description   : Method is used to Insert record from data table to Db
        Author        : Bhavya D
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool InsertDataToTable(string pstrTrialName, DataTable pdtblOfflineData)
        {
            string defaultConfigFile = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                string _connection = objDBHelper.ConnectionString;
                  //  DataHandler.Configuration.ConnectionString;

                using (var bulkCopy = new SqlBulkCopy(_connection, SqlBulkCopyOptions.KeepIdentity))
                {
                    // my DataTable column names match my SQL Column names, so I simply made this loop. However if your column names don't match, just pass in which datatable name matches the SQL column name in Column Mappings
                    foreach (DataColumn col in pdtblOfflineData.Columns)
                    {
                        bulkCopy.ColumnMappings.Add(col.ColumnName, col.ColumnName);
                    }
                    bulkCopy.BulkCopyTimeout = 600;
                    bulkCopy.DestinationTableName = "OfflineTable1";
                    bulkCopy.WriteToServer(pdtblOfflineData);
                }
                return true;
            }
            catch (Exception exDataInsert)
            {
                AccLogHandler.LogException("Mobile", exDataInsert);
                return false;
            }
        }
        #endregion
        #region GetComparedValue
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : GetComparedValue
          Description : This method used to get the array comparison value
          Author : PRAKASH NATARAJAN
          Arguments :  pstrExistingValue, pstrNewValue, pstrAction
          Returns : string
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public static string GetComparedValue(string pstrExistingValue, string pstrNewValue, string pstrAction)
        {
            StringBuilder lstrComparedValue = new StringBuilder();
            try
            {                
                string[] lstrarrExistingValue = pstrExistingValue.Split(',');
                string[] lstrarrNewValue = pstrNewValue.Split(',');

                if (pstrAction == "DeAllocation")
                {
                    lstrComparedValue.Length = 0;
                    for (int i = 0; i < lstrarrExistingValue.Length; i++)
                    {
                        if (lstrarrNewValue.Contains(lstrarrExistingValue[i]) == false)
                        {
                            if (lstrComparedValue.ToString() == string.Empty)
                                lstrComparedValue.Append(lstrarrExistingValue[i]);
                            else
                                lstrComparedValue.Append("," + lstrarrExistingValue[i]);
                        }
                    }
                }
                else if (pstrAction == "Allocation")
                {
                    lstrComparedValue.Length = 0;
                    for (int i = 0; i < lstrarrNewValue.Length; i++)
                    {
                        if (lstrarrExistingValue.Contains(lstrarrNewValue[i]) == false)
                        {
                            if (lstrComparedValue.ToString() == string.Empty)
                                lstrComparedValue.Append(lstrarrNewValue[i]);
                            else
                                lstrComparedValue.Append("," + lstrarrNewValue[i]);
                        }
                    }
                }
            }
            catch (Exception ExGetComparedValue)
            {
                AccLogHandler.LogPageException("CTADMIN", ExGetComparedValue);
            }
            return lstrComparedValue.ToString();
        }
        #endregion

        #region CheckDeviceType
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : CheckDeviceType
          Description : This method used to get the devicetype where the application running
          Author : PRAKASH NATARAJAN
          Arguments : 
          Returns : string
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public static string CheckDeviceType()
        {
            string lstrIdentityID = string.Empty;
            try
            {              
                if (HttpContext.Current.Request.Browser.IsMobileDevice)
                    lstrIdentityID = "Mobile";
                else
                    lstrIdentityID = "Laptop or Desktop";
            }
            catch (Exception ExCheckDeviceType)
            { AccLogHandler.LogPageException("CTADMIN", ExCheckDeviceType); }
            return lstrIdentityID;
        }
        #endregion CheckDeviceType


        #region DecodeString
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : DecodeString
          Description : This method used to get Decode the given String
          Author : PRAKASH NATARAJAN
          Arguments : pstrDecodeString
          Returns : string
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public static string DecodeString(string pstrDecodeString)
        {
            string lstrValue = string.Empty;
            try
            {            
                byte[] data = Convert.FromBase64String(pstrDecodeString);
                lstrValue = Encoding.UTF8.GetString(data);               
            }
            catch (Exception ExDecodeString)
            {
                AccLogHandler.LogPageException("CTADMIN", ExDecodeString); 
            }
            return lstrValue;
        }
        #endregion CheckDeviceType

        #region DecodeString
        /*
          --------------------------------------------------------------------------------------------------------------------------------
          Function Name : DoubleDecodeString
          Description : This method used to get Decode the given String
          Author : PRAKASH NATARAJAN
          Arguments : pstrDecodeString
          Returns : string
          --------------------------------------------------------------------------------------------------------------------------------
          */
        public static string DoubleDecodeString(string pstrDecodeString)
        {
            string lstrDecodedString = string.Empty;
            try
            {
                string lstrValue = string.Empty;
                byte[] data = Convert.FromBase64String(pstrDecodeString);
                lstrValue = Encoding.UTF8.GetString(data);
                byte[] da = Convert.FromBase64String(lstrValue);
                lstrDecodedString = Encoding.UTF8.GetString(da);
            }
            catch (Exception ExDecodeString)
            {
                AccLogHandler.LogPageException("CTADMIN", ExDecodeString);
            }
            return lstrDecodedString;
        }
        #endregion CheckDeviceType

    }
}
