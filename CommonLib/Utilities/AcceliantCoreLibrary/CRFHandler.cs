/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : CRFHandler.cs
Type : Business Object 
Description : This class is helps to perform CRF related operations.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Jul-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using System.Xml;
using System.Xml.XPath;
using System.Xml.Xsl;
using System.Web.UI.WebControls;
using System.IO;
using Acceliant.EventHandler;
using System.Collections;
using Acceliant.GlobalizationHandler;
using Acceliant.ExpressionEvalutor;

namespace Acceliant.CoreLibrary
{
    public class CRFHandler
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strReturnMsgImport = string.Empty;
        public string strDeviceType = string.Empty;
        string strCallFrom = string.Empty;
        string strSelectedFieldIDs = string.Empty;
        string strLoginID = string.Empty;
        public static string[] compareOperator = new string[] { "==", "<>", "<=", ">=", "<", ">", "!=" };
        bool blnImageCRFUpdate = false;
        DataTable dtblSREMsgData = new DataTable();
        string strChangeReason = string.Empty;
        string strFieldInfo = string.Empty;
        string strFieldTypeandMaxLen = string.Empty;
        string strFieldCodeList = string.Empty;
        string strVisitType = string.Empty;
        string strCurrentSectionID = string.Empty;
        ShowMRE enumMRE = ShowMRE.OnlyMRE;
        public static string strMREASSRE = string.Empty;
        public CRFHandler()
        {
        }

        public CRFHandler(string pstrCallFrom)
        {
            strCallFrom = pstrCallFrom;
        }
        public CRFHandler(string pstrCallFrom, string pstrFieldInfo, string pstrFieldTypeandMaxLen, string pstrFieldCodeList)
        {
            strCallFrom = pstrCallFrom;
            strFieldInfo = pstrFieldInfo;
            strFieldTypeandMaxLen = pstrFieldTypeandMaxLen;
            strFieldCodeList = pstrFieldCodeList;
        }

        public CRFHandler(string pstrCallFrom, string pstrSelectedFieldIDs)
        {
            strCallFrom = pstrCallFrom;
            strSelectedFieldIDs = pstrSelectedFieldIDs;
        }
        public CRFHandler(string pstrCallFrom, string pstrSelectedFieldIDs, string pstrLoginID)
        {
            strCallFrom = pstrCallFrom;
            strSelectedFieldIDs = pstrSelectedFieldIDs;
            strLoginID = pstrLoginID;
        }

        public CRFHandler(DataTable pdtblSREMsgData)
        {
            dtblSREMsgData = pdtblSREMsgData;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : TransformSREXML
        Description : To Transform XML and XSL for SRE (EDC)
        Author : Prabhakaran.K
        Arguments : None
        Returns : None
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void TransformSREXMLEDC(string pstrTrialName, Xml pxslContainer, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID,
                                   string pstrSectionID, bool pblnWithData, string pstrDelView, DataTable pdtblPrivileges, string pstrSectionStatus, ref string pstrSectionName,
                                   ref string pstrSectionLabel, ref string pstrSectionJS, string strFromPage)
        {
            try
            {
                TransformSREXML(pstrTrialName, pxslContainer, pstrVersionID, pstrCRFObjectID, pstrVisitID, pstrSectionID, false, false, pblnWithData, "E", pstrDelView,
                                pdtblPrivileges, pstrSectionStatus, ref pstrSectionName, ref pstrSectionLabel, ref pstrSectionJS, strFromPage);
            }
            catch (Exception exTransformSREXMLEDC)
            {
                throw exTransformSREXMLEDC;
            }

        }
        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : TransformSREXML
    Description : To Transform XML and XSL for SRE (PAPER)
    Author : Prabhakaran.K
    Arguments : None
    Returns : None
    --------------------------------------------------------------------------------------------------------------------------------
    */
        public void TransformSREXMLPAPER(string pstrTrialName, Xml pxslContainer, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID,
                                   string pstrSectionID, bool pblnHeader, bool pblnShowSecondPass, bool pblnWithData, string pstrDelView, DataTable pdtblPrivileges,
                                   string pstrSectionStatus, ref string pstrSectionName, ref string pstrSectionLabel, ref string pstrSectionJS, string strFromPage)
        {
            try
            {
                TransformSREXML(pstrTrialName, pxslContainer, pstrVersionID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pblnHeader, pblnShowSecondPass, pblnWithData, "P",
                                pstrDelView, pdtblPrivileges, pstrSectionStatus, ref pstrSectionName, ref pstrSectionLabel, ref pstrSectionJS, strFromPage);
            }
            catch (Exception exTransformSREXMLPAPER)
            {
                throw exTransformSREXMLPAPER;
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : TransformSREXML
Description : To Transform XML and XSL for SRE
Author : Prabhakaran.K
Arguments : None
Returns : None
--------------------------------------------------------------------------------------------------------------------------------
*/
        public void TransformSREXML(string pstrTrialName, Xml pxslContainer, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID,
                                   string pstrSectionID, bool pblnHeader, bool pblnShowSecondPass, bool pblnWithData, string pstrSiteType, string pstrDelView,
                                   DataTable pdtblPrivileges, string pstrSectionStatus, ref string pstrSectionName, ref string pstrSectionLabel, ref string pstrSectionJS, string pstrFrompage)
        {
            string strSQL = string.Empty;
            string pstrCurrentSectionID = pstrSectionID;
            StreamReader objStrmReader = null;
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                string strDataFilesPath = string.Empty;
                SectionManagement objSecMGMT = new SectionManagement();
                DataTable objDTSecData = new DataTable();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (pblnHeader)
                    pstrSectionID = "0";

                objSecMGMT.GetSectionNameAndLabelForSectionID(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrSectionName, ref pstrSectionLabel);
                strDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDataFilesPath = strDataFilesPath + pstrTrialName + "\\DeployedForms\\";


                if (pstrFrompage == "CRFPRINT")
                {
                    string strPath = strDataFilesPath + pstrSectionName.Trim() + pstrVersionID + "_P.xsl";
                    System.IO.FileInfo file = new System.IO.FileInfo(strPath);
                    if (file.Exists)
                    {
                        pxslContainer.TransformSource = strDataFilesPath + pstrSectionName.Trim() + pstrVersionID + "_P.xsl";
                    }
                    else
                    {
                        Common objCommon = new Common();
                        string strSizefind = string.Empty;
                        string strSizeReplace = string.Empty;
                        string strImage = string.Empty;
                        string strImageVisible = string.Empty;

                        string strFontsize = string.Empty;
                        string strFontstyle = string.Empty;
                        XmlDocument lxmlConfigFile = new XmlDocument();
                        objCommon.GetDataFromConfig(pstrTrialName, ref lxmlConfigFile);
                        XmlNode lobjXmlNodeFontSize = lxmlConfigFile.SelectSingleNode("configuration/crf/printfontsize");
                        XmlNode lobjXmlNodeFontStyle = lxmlConfigFile.SelectSingleNode("configuration/crf/printfontstyle");
                        if (lobjXmlNodeFontSize != null)
                            strFontsize = Convert.ToString(lobjXmlNodeFontSize.InnerText).ToUpper();
                        else
                            strFontsize = "17";

                        if (lobjXmlNodeFontStyle != null)
                            strFontstyle = Convert.ToString(lobjXmlNodeFontStyle.InnerText);
                        else
                            strFontstyle = "Times New Roman";

                        string text = File.ReadAllText(strDataFilesPath + pstrSectionName.Trim() + pstrVersionID + ".xsl");

                        //strSizefind = "STYLE=\"BACKGROUND:#FFFFFF;font-size:10pt;font-family:Arial\" SIZE= \"20\" MAXLENGTH= \"100\"";
                        //strSizeReplace = "STYLE=\"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt;font-family:" + strFontstyle + ";width:300px;\" SIZE= \"20\" MAXLENGTH= \"100\"";
                        //text = text.Replace(strSizefind, strSizeReplace);

                        //strSizefind = "STYLE=\"BACKGROUND:#FFFFFF;font-size:10pt;font-family:Arial\" SIZE= \"20\" MAXLENGTH= \"200\"";
                        //strSizeReplace = "STYLE=\"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt;font-family:" + strFontstyle + ";width:300px;\" SIZE= \"20\" MAXLENGTH= \"200\"";
                        //text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<Font FACE=\"Tahoma\" style=\"font-size:8pt;\"";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" style=\"font-size:" + strFontsize + "pt;\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<Font FACE=\"Arial\" style=\"font-size:10pt;\"";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" style=\"font-size:" + strFontsize + "pt;\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<Font FACE=\"Arial\" COLOR=\"#000000\" style=\"font-size:10pt\"";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" COLOR=\"#000000\" style=\"font-size:" + strFontsize + "pt\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<TABLE WIDTH = \"100%\" BORDER=\"0\" CELLPADDING=\"5\" CELLSPACING=\"0\">";
                        strSizeReplace = "<TABLE WIDTH = \"100%\" BORDER=\"0\" CELLPADDING=\"5\" CELLSPACING=\"0\" style=\"page-break-inside: avoid;\">";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "STYLE= \"BACKGROUND:#FFFFFF;font-size:10pt";
                        strSizeReplace = "STYLE= \"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strImage = "<img src=\"../Images/noqry.png\" border=\"0\" alt=\"No Query\">";
                        strImageVisible = "<img visible=\"false\" ";
                        text = text.Replace(strImage, string.Empty);

                        strSizefind = "<PRE>";
                        strSizeReplace = "";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = @"</PRE>";
                        strSizeReplace = "";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "STYLE=\"BACKGROUND:#FFFFFF;font-size:10pt;font-family:Arial\"";
                        strSizeReplace = "STYLE=\"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt;font-family:" + strFontstyle + "\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<Font FACE=\"Tahoma\" COLOR=\"#000000\" style=\"font-size:10pt\">";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" COLOR=\"#000000\" style=\"font-size:" + strFontsize + "pt\">";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "style=\"height:10px;\"";
                        strSizeReplace = "height=\"10px\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\" class=\"crfTextBox\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\" class=\"crfTextBoxModerate\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\" class=\"crfTextBoxLarge\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\" class=\"crfTextBoxSmall\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><xsl:attribute name=\"VALUE\">";
                        strSizeReplace = "";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "</xsl:attribute><!--TexttoTextAreaOnPrint-->";
                        strSizeReplace = "";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "</INPUT><!--TexttoTextAreaOnPrint-->";
                        strSizeReplace = "</TEXTAREA>";
                        text = text.Replace(strSizefind, strSizeReplace);

                        File.WriteAllText(strDataFilesPath + pstrSectionName.Trim() + pstrVersionID + "_P.xsl", text);
                        pxslContainer.TransformSource = strDataFilesPath + pstrSectionName.Trim() + pstrVersionID + "_P.xsl";
                    }
                }
                else
                    pxslContainer.TransformSource = strDataFilesPath + pstrSectionName.Trim() + pstrVersionID + ".xsl";


                BindSREXSLContainer(pstrTrialName, pxslContainer, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrCurrentSectionID, pstrVersionID, strDataFilesPath,
                                    pblnHeader, pblnShowSecondPass, pblnWithData, pstrSiteType, pstrDelView, pdtblPrivileges, pstrSectionStatus);

                objStrmReader = new StreamReader(strDataFilesPath + "ScriptFiles\\" + pstrSectionName.Trim() + pstrVersionID + ".js");
                pstrSectionJS = "<script language='javascript'>" + objStrmReader.ReadToEnd() + "</script>";
                objStrmReader.Close();
            }
            catch (Exception exTransformSREXML)
            {
                if (objStrmReader != null)
                {
                    objStrmReader.Close();
                }
                throw exTransformSREXML;
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : TransformMREXML
       Description : To Transform XML and XSL for MRE
       Author : Prabhakaran.K
       Arguments : None
       Returns : None
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public void TransformMREXMLEDC(string pstrTrialName, string pstrLanguage, Xml pxslContainer, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID,
                              string pstrSectionID, string pstrSectionName, string pstrMRTableName, string pstrXmlPrefix, ShowMRE penumMRE,
                              int pintNoofRows, string pstrSectionStatus, bool pblnWithData, string pstrEditRowID, int pIntCurrentPage, string pstrSearchString,
                              string pstrDelView, DataTable pdtblPrivileges, string pstrMREType, int pIntRecPerPage, ref int pIntTotRows, string pstrFrompage)
        {
            try
            {
                TransformMREXML(pstrTrialName, pstrLanguage, pxslContainer, pstrVersionID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrSectionName,
                                pstrMRTableName, pstrXmlPrefix, penumMRE, pintNoofRows, pstrSectionStatus, false, pblnWithData, pstrEditRowID, pIntCurrentPage,
                                pstrSearchString, pstrDelView, "E", pdtblPrivileges, pstrMREType, pIntRecPerPage, ref  pIntTotRows, pstrFrompage);
            }
            catch (Exception TransformMREXMLEDC)
            {
                throw TransformMREXMLEDC;
            }
        }

        public void TransformMREXMLPAPER(string pstrTrialName, string pstrLanguage, Xml pxslContainer, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID,
                             string pstrSectionID, string pstrSectionName, string pstrMRTableName, string pstrXmlPrefix, ShowMRE penumMRE,
                             int pintNoofRows, string pstrSectionStatus, bool pblnShowSecondPass, bool pblnWithData, string pstrEditRowID, int pIntCurrentPage, string pstrSearchString,
                             string pstrDelView, DataTable pdtblPrivileges, string pstrMREType, int pIntRecPerPage, ref int pIntTotRows, string pstrFrompage)
        {
            try
            {
                TransformMREXML(pstrTrialName, pstrLanguage, pxslContainer, pstrVersionID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrSectionName,
                                pstrMRTableName, pstrXmlPrefix, penumMRE, pintNoofRows, pstrSectionStatus, pblnShowSecondPass, pblnWithData, pstrEditRowID, pIntCurrentPage,
                                pstrSearchString, pstrDelView, "P", pdtblPrivileges, pstrMREType, pIntRecPerPage, ref pIntTotRows, pstrFrompage);
            }
            catch (Exception TransformMREXMLPAPER)
            {
                throw TransformMREXMLPAPER;
            }
        }

        public void TransformMREXML(string pstrTrialName, string pstrLanguage, Xml pxslContainer, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID,
                               string pstrSectionID, string pstrSectionName, string pstrMRTableName, string pstrXmlPrefix, ShowMRE penumMRE,
                               int pintNoofRows, string pstrSectionStatus, bool pblnShowSecondPass, bool pblnWithData, string pstrEditRowID,
                               int pIntCurrentPage, string pstrSearchString, string pstrDelView, string pstrSiteType, DataTable pdtblPrivileges,
                               string pstrMREType, int pIntRecPerPage, ref int pIntTotRows, string pstrFrompage)
        {
            string strSQL = string.Empty;
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                string strDataFilesPath = string.Empty;
                SectionManagement objSecMGMT = new SectionManagement();
                DataTable objDTSecData = new DataTable();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDataFilesPath = strDataFilesPath + pstrTrialName + "\\DeployedForms\\";

                if (pstrFrompage == "CRFPRINT")
                {
                    string strPath = strDataFilesPath + pstrXmlPrefix + "-" + pstrSectionName.Trim() + pstrVersionID + "_P.xsl";
                    System.IO.FileInfo file = new System.IO.FileInfo(strPath);
                    if (file.Exists)
                    {
                        pxslContainer.TransformSource = strDataFilesPath + pstrXmlPrefix + "-" + pstrSectionName.Trim() + pstrVersionID + "_P.xsl";
                    }
                    else
                    {
                        Common objCommon = new Common();
                        string strSizefind = string.Empty;
                        string strSizeReplace = string.Empty;
                        string strImage = string.Empty;
                        string strImageVisible = string.Empty;
                        string strFontsize = string.Empty;
                        string strFontstyle = string.Empty;
                        XmlDocument lxmlConfigFile = new XmlDocument();
                        objCommon.GetDataFromConfig(pstrTrialName, ref lxmlConfigFile);
                        XmlNode lobjXmlNodeFontSize = lxmlConfigFile.SelectSingleNode("configuration/crf/printfontsize");
                        XmlNode lobjXmlNodeFontStyle = lxmlConfigFile.SelectSingleNode("configuration/crf/printfontstyle");
                        if (lobjXmlNodeFontSize != null)
                            strFontsize = Convert.ToString(lobjXmlNodeFontSize.InnerText).ToUpper();
                        else
                            strFontsize = "17";

                        if (lobjXmlNodeFontStyle != null)
                            strFontstyle = Convert.ToString(lobjXmlNodeFontStyle.InnerText);
                        else
                            strFontstyle = "Times New Roman";

                        string text = File.ReadAllText(strDataFilesPath + pstrXmlPrefix + "-" + pstrSectionName.Trim() + pstrVersionID + ".xsl");

                        //strSizefind = "STYLE=\"BACKGROUND:#FFFFFF;font-size:10pt;font-family:Arial\" SIZE= \"20\" MAXLENGTH= \"100\"";
                        //strSizeReplace = "STYLE=\"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt;font-family:" + strFontstyle + ";width:300px;\" SIZE= \"20\" MAXLENGTH= \"100\"";
                        //text = text.Replace(strSizefind, strSizeReplace);

                        //strSizefind = "STYLE=\"BACKGROUND:#FFFFFF;font-size:10pt;font-family:Arial\" SIZE= \"20\" MAXLENGTH= \"200\"";
                        //strSizeReplace = "STYLE=\"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt;font-family:" + strFontstyle + ";width:300px;\" SIZE= \"20\" MAXLENGTH= \"200\"";
                        //text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<Font FACE=\"Tahoma\" style=\"font-size:8pt;\"";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" style=\"font-size:" + strFontsize + "pt;\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<Font FACE=\"Arial\" style=\"font-size:10pt;\"";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" style=\"font-size:" + strFontsize + "pt;\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<TABLE CELLPADDING=\"4\" CELLSPACING=\"1\" border=\"0\" style=\"width:100%\" class=\"dashboard_content\">";
                        strSizeReplace = "<TABLE CELLPADDING=\"4\" CELLSPACING=\"1\" border=\"0\" style=\"width:100%;page-break-inside: avoid;\" class=\"dashboard_content\">";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<TD width=\"40%\">";
                        strSizeReplace = "<TD width=\"40%\" style=\"page-break-inside: avoid;\">";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<TD style=\"height:10px;\" nowrap=\"true\">";
                        strSizeReplace = "<TD style=\"height:10px;page-break-inside: avoid;\" nowrap=\"true\">";
                        text = text.Replace(strSizefind, strSizeReplace);


                        strSizefind = "<Font FACE=\"Arial\" COLOR=\"#000000\" style=\"font-size:10pt\"";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" COLOR=\"#000000\" style=\"font-size:" + strFontsize + "pt\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "STYLE= \"BACKGROUND:#FFFFFF;font-size:10pt";
                        strSizeReplace = "STYLE= \"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strImage = "<img src=\"../Images/noqry.png\" border=\"0\" alt=\"No Query\">";
                        strImageVisible = "<img visible=\"false\" ";
                        text = text.Replace(strImage, string.Empty);

                        strSizefind = "class=\"crffieldtext\"";
                        strSizeReplace = "FACE=\"" + strFontstyle + "\" style=\"font-size:" + strFontsize + "pt;\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "class=\"field-text\"";
                        strSizeReplace = "style=\"font-family: '" + strFontstyle + "';font-size:" + strFontsize + "pt;\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "class=\"textbold\"";
                        strSizeReplace = "style=\"font-family: '" + strFontstyle + "';font-size:" + strFontsize + "pt;\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<PRE>";
                        strSizeReplace = "";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = @"</PRE>";
                        strSizeReplace = "";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "STYLE=\"BACKGROUND:#FFFFFF;font-size:10pt;font-family:Arial\"";
                        strSizeReplace = "STYLE=\"BACKGROUND:#FFFFFF;font-size:" + strFontsize + "pt;font-family:'" + strFontstyle + "'\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<Font FACE=\"Tahoma\" COLOR=\"#000000\" style=\"font-size:10pt\">";
                        strSizeReplace = "<Font FACE=\"" + strFontstyle + "\" COLOR=\"#000000\" style=\"font-size:" + strFontsize + "pt\">";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "style=\"height:10px;\"";
                        strSizeReplace = "height=\"10px\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\"  class=\"crfTextBox\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\"  class=\"crfTextBoxModerate\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\"  class=\"crfTextBoxLarge\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "<!--TexttoTextAreaOnPrint--><INPUT TYPE = \"TEXT\"  class=\"crfTextBoxSmall\"";
                        strSizeReplace = "<TEXTAREA ROWS=\"5\" COLS=\"50\"";
                        text = text.Replace(strSizefind, strSizeReplace);


                        strSizefind = "<xsl:attribute name=\"VALUE\"><xsl:value-of select=\"value\" /></xsl:attribute><!--TexttoTextAreaOnPrint-->";
                        strSizeReplace = "<xsl:value-of select=\"value\" />";
                        text = text.Replace(strSizefind, strSizeReplace);

                        strSizefind = "</INPUT><!--TexttoTextAreaOnPrint-->";
                        strSizeReplace = "</TEXTAREA>";
                        text = text.Replace(strSizefind, strSizeReplace);


                        File.WriteAllText(strDataFilesPath + pstrXmlPrefix + "-" + pstrSectionName.Trim() + pstrVersionID + "_P.xsl", text);
                        pxslContainer.TransformSource = strDataFilesPath + pstrXmlPrefix + "-" + pstrSectionName.Trim() + pstrVersionID + "_P.xsl";                       
                    }
                }
                else
                    pxslContainer.TransformSource = strDataFilesPath + pstrXmlPrefix + "-" + pstrSectionName.Trim() + pstrVersionID + ".xsl";


                //pxslContainer.TransformSource = strDataFilesPath + pstrXmlPrefix + "-" + pstrSectionName.Trim() + pstrVersionID + ".xsl";


                if (pstrXmlPrefix.Equals("MR"))
                    BindMREXSLContainer(pstrTrialName, pstrLanguage, pxslContainer, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                        strDataFilesPath, pstrMRTableName, penumMRE, pintNoofRows, pstrSectionStatus, pblnShowSecondPass, pblnWithData,
                                        pIntCurrentPage, pstrSearchString, pstrDelView, pstrSiteType, pdtblPrivileges, pstrMREType, pIntRecPerPage, ref pIntTotRows);
                else
                    BindMRESREXSLContainer(pstrTrialName, pxslContainer, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                           strDataFilesPath, pstrMRTableName, penumMRE, pintNoofRows, pstrSectionStatus, pblnShowSecondPass, pblnWithData,
                                           pstrEditRowID, pstrDelView, pstrSiteType, pdtblPrivileges, pstrMREType);
            }
            catch (Exception ExTransformSREXML)
            {
                throw ExTransformSREXML;
            }
        }

        /*
   -------------------------------------------------------------------------------------------------------------------------------------------------
   Function Name : GetMRETableDetails
   Description : To Get MRE Table Details
   Author : Prabhakaran.K
   Arguments : 
   Returns : 
   -------------------------------------------------------------------------------------------------------------------------------------------------
   */
        public void GetMRETableDetails(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, ref string pstrMRTableName, ref DataTable pdtMRETableDet)
        {
            string strSQL = string.Empty;

            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strMRTableID = string.Empty;
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRTableName, ref strMRTableID);
                //if (strMRTableID != "")
                GetMRTableColumnDetails(pstrTrialName, strMRTableID, ref pdtMRETableDet);
            }
            catch (Exception exGetMRETableDetails)
            {
                throw exGetMRETableDetails;
            }
        }


        /*
   -------------------------------------------------------------------------------------------------------------------------------------------------
   Function Name : GetMREData
   Description : To Get MRE data
   Author : Prabhakaran.K
   Arguments : 
   Returns : 
   -------------------------------------------------------------------------------------------------------------------------------------------------
   */
        public void GetMREData(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, ref DataTable pdtMREData)
        {
            string strSQL = string.Empty;

            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strMRTableID = string.Empty;
                string strMRETableName = string.Empty;
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref strMRETableName, ref strMRTableID);
                objSecMgmt.GetMREData(pstrTrialName, pstrCRFObjectID, pstrVisitID, strMRETableName, string.Empty, ref pdtMREData);
            }
            catch (Exception exGetMREData)
            {
                throw exGetMREData;
            }
        }

        /*
-------------------------------------------------------------------------------------------------------------------------------------------------
Function Name : GetMRTableColumnDetails
Description : To Get MRE table column details
Author : Prabhakaran.K
Arguments : 
Returns : 
-------------------------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetMRTableColumnDetails(string pstrTrialName, string pstrMRTableID, ref DataTable pdtMRColDetails)
        {

            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = "SELECT COLUMNID,COLUMNNAME, COLUMNLABEL,COLUMNDATATYPE FROM ALLMRTABLEDETAILS A , ALLMRTABLECOLUMNDETAILS B  WHERE A.TABLEID = " + pstrMRTableID + " AND A.TABLEID = B.TABLEID ";
                pdtMRColDetails = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception exGetMRTableColumnDetails)
            {
                throw exGetMRTableColumnDetails;
            }
        }

        private void CreateVisitFields(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrRowID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = "SELECT COUNT(*) FROM CRFVISITFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID = '" + pstrRowID + "'";
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                if (intCount == 0)
                {
                    if (Convert.ToInt32(pstrRowID) > 0)
                        strSQL = " INSERT INTO CRFVISITFIELDS(CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,CODELISTNAME) " +
                        " SELECT '" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "',COLUMNID,'" + pstrRowID + "',COLUMNCODELISTNAME FROM ALLMRTABLEDETAILS A, ALLMRTABLECOLUMNDETAILS B " +
                        " WHERE A.SECTIONID = " + pstrSectionID + " AND B.VERSIONID = " + pstrVersionID + " AND A.VERSIONID = " + pstrVersionID + " AND A.TABLEID = B.TABLEID ";
                    else
                        strSQL = " INSERT INTO CRFVISITFIELDS(CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,CODELISTNAME) " +
                                            " SELECT '" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "',FIELDID,'" + pstrRowID + "',CODELIST FROM ALLFIELDLIST " +
                                            " WHERE SECTIONID = " + pstrSectionID + " AND VERSIONID = " + pstrVersionID;
                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                }

            }
            catch (Exception exCreateVisitFields)
            {
                throw exCreateVisitFields;
            }
        }

        /*
-------------------------------------------------------------------------------------------------------------------------------------------------
Function Name : CreateMissingDataEntries
Description : To create missing data entries
Author : Prabhakaran.K
Arguments : 
Returns : 
-------------------------------------------------------------------------------------------------------------------------------------------------
*/
        public void CreateMissingDataEntries(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData,
                                          DataTable pdtblSREFieldList, string pstrPrevPass, DBHelper pobjDBHelper, IDbTransaction pobjTrans, string strloginid = "")
        {
            string strPassSuffix = "_PASS";
            string strMissingFldTableName = "CRFMISSINGFIELDS";
            string lstrQuery = string.Empty;
            try
            {
                if (pstrPrevPass.Equals("O"))
                {
                    strMissingFldTableName += strPassSuffix;
                }

                int intCount = 0;
                string strSQL = string.Empty;
                DataTable dtblOldMissingEntry = null;
                if (pdtblSREMissingData != null || pdtblMREMissingData != null)
                {
                    dtblOldMissingEntry = new DataTable();
                    DBParameterCollection objDBParam = new DBParameterCollection();
                    lstrQuery = string.Empty;
                    lstrQuery = "SELECT * FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " + " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                    if (strMREASSRE == "YES" && pdtblMREMissingData != null)
                        if (pdtblMREMissingData.Rows.Count > 0)
                            lstrQuery = lstrQuery + "AND ROW_ID=" + pdtblMREMissingData.Rows[0]["ROW_ID"];
                    IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(lstrQuery, objDBParam, pobjTrans);
                    dtblOldMissingEntry.Load(objIDReader);
                    objIDReader.Close();

                    foreach (DataRow drow in dtblOldMissingEntry.Rows)
                    {
                        if (pdtblSREMissingData != null)
                        {
                            DataRow[] drTmp = pdtblSREFieldList.Select(" FIELDID = '" + drow["FIELDID"].ToString() + "' ");

                            string strFieldName = string.Empty;
                            if (drTmp != null && drTmp.Count() > 0)
                            {
                                strFieldName = drTmp[0]["FIELDNAME"].ToString();

                                DataRow[] drowColl = pdtblSREMissingData.Select(" FIELDNAME = '" + strFieldName + "'");
                                if (drowColl.Length == 0)
                                {
                                    strSQL = "DELETE FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                             " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID='" + drow["FIELDID"].ToString() + "'";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                }
                            }
                        }

                        if (pdtblMREMissingData != null && pdtblMREMissingData.Rows.Count > 0)
                        {
                            DataRow[] drowColl = pdtblMREMissingData.Select("ROW_ID= '" + drow["ROW_ID"].ToString() + "'");
                            if (drowColl.Length == 0)
                            {
                                strSQL = "DELETE FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                         " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID='" + drow["ROW_ID"].ToString() + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            }
                        }
                    }

                }

                if (pdtblSREMissingData != null)
                {
                    if (pdtblSREMissingData.Rows.Count > 0)
                    {
                        foreach (DataRow drow in pdtblSREMissingData.Rows)
                        {
                            string strFieldID = pdtblSREFieldList.Select(" FIELDNAME = '" + drow["FIELDNAME"].ToString() + "'")[0]["FIELDID"].ToString();
                            strSQL = " SELECT COUNT(*) FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                     " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID='" + strFieldID + "'";
                            intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                            if (intCount == 0)
                            {
                                strSQL = "INSERT INTO " + strMissingFldTableName + " (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) VALUES " +
                                         "(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + "," + strFieldID + ",0, " +
                                         "'" + drow["MISSINGREASON"].ToString() + "','" + drow["MISSINGVALUE"].ToString() + "')";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            }
                            else
                            {
                                strSQL = " UPDATE " + strMissingFldTableName + " SET MISSINGREASON='" + drow["MISSINGREASON"].ToString() + "', MISSINGVALUE='" + drow["MISSINGVALUE"].ToString() + "' " +
                                         " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND FIELDID=" + strFieldID;
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            }
                        }
                    }
                }

                if (pdtblMREMissingData != null)
                {
                    Query objQuery = new Query();
                    if (pdtblMREMissingData.Rows.Count > 0)
                    {
                        foreach (DataRow drow in pdtblMREMissingData.Rows)
                        {
                            string strColumnID = string.Empty;
                            if (drow.Table.Columns.Contains("FIELDID"))
                                strColumnID = Convert.ToString(drow["FIELDID"]);

                            string strMRRowID = drow["ROW_ID"].ToString();
                            string strMRTableQuery = "SELECT FIELDID FROM ALLFIELDLIST  WHERE SECTIONID ='" + pstrSectionID + "' AND DATATYPE ='M'";
                            string strMRTableID = Convert.ToString(pobjDBHelper.ExecuteScalar(strMRTableQuery, pobjTrans));

                            if (strColumnID != string.Empty)  //checking the particular field is columnid or MR Tableid.
                            {
                                //This is for Field Level Missing for MRE COlumns
                                strSQL = " SELECT COUNT(*) FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                         " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID='" + strMRRowID + "' AND FIELDID='" + strColumnID + "'";
                                intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                                if (intCount == 0)
                                {
                                    strSQL = "INSERT INTO " + strMissingFldTableName + " (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) VALUES " +
                                             "(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + ",'" + strColumnID + "','" + strMRRowID + "', " +
                                             "'" + drow["MISSINGREASON"].ToString() + "','" + drow["MISSINGVALUE"].ToString() + "')";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                    objQuery.CloseQueriesDuringMREMissing(strloginid, pstrCRFObjectID, pstrVisitID, pstrSectionID, strColumnID, strMRRowID, "ROW", pobjDBHelper, pobjTrans);
                                }
                                else
                                {
                                    strSQL = " UPDATE " + strMissingFldTableName + " SET MISSINGREASON='" + drow["MISSINGREASON"].ToString() + "', MISSINGVALUE='" + drow["MISSINGVALUE"].ToString() + "' " +
                                             " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND ROW_ID='" + strMRRowID + "' AND FIELDID='" + strColumnID + "'";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                }

                            }
                            else
                            {
                                strSQL = " SELECT COUNT(*) FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                         " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID='" + strMRRowID + "'";
                                intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                                if (intCount == 0)
                                {
                                    strSQL = "INSERT INTO " + strMissingFldTableName + " (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) VALUES " +
                                             "(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + ",'" + strMRTableID + "','" + strMRRowID + "', " +
                                             "'" + drow["MISSINGREASON"].ToString() + "','" + drow["MISSINGVALUE"].ToString() + "')";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                    objQuery.CloseQueriesDuringMREMissing(strloginid, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", strMRRowID, "ROW", pobjDBHelper, pobjTrans);
                                }
                                else
                                {
                                    strSQL = " UPDATE " + strMissingFldTableName + " SET MISSINGREASON='" + drow["MISSINGREASON"].ToString() + "', MISSINGVALUE='" + drow["MISSINGVALUE"].ToString() + "' " +
                                             " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND ROW_ID='" + strMRRowID + "'";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception exCreateMissingDataEntries)
            {
                throw exCreateMissingDataEntries;
            }
        }



        private void CreateAuditTrailEntries(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                                             string pstrVersionID, string pstrLoginID, string pstrDeviceType,
                                             DataTable pdtSREData, DataTable pdtMREData, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData,
                                             DataTable pdtblSREOldData, DataTable pdtblMREOldData,
                                             DataTable pdtblSREOldMissingData, DataTable pdtblMREOldMissingData,
                                             DataTable pdtblSREFieldList, DataTable pdtblMREFieldList, DBHelper pobjDBHelper, IDbTransaction pobjTrans, AuditFlag penumAudit)
        {
            string strFieldID = string.Empty;
            string strOldFieldValue = string.Empty;
            string strComments = string.Empty;
            string strFieldValue = string.Empty;
            string strDescResourceID = string.Empty;
            string strResourceDesc = string.Empty;
            string lstrCloseComments = string.Empty;
            string lstrSiteType = string.Empty;
            GlobalizationManager objGlobal = new GlobalizationManager();
            Query objQuery = new Query();
            try
            {
                lstrCloseComments = objGlobal.GetResourceLabel(pstrLanguage, "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", ref strResourceDesc);
                string strSQL = "SELECT SITETYPE FROM SITE S,CRFDATA C WHERE C.CRFOBJECTID = " + pstrCRFObjectID + " AND S.SITEID = C.SITEID";
                lstrSiteType = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                switch (penumAudit)
                {
                    case AuditFlag.Submit:
                        strDescResourceID = "RES_LBL_SUBMITTED";
                        break;
                    case AuditFlag.ChangeData:
                        strDescResourceID = "RES_LBL_CHANGEDATA";
                        break;
                    case AuditFlag.FirstPass:
                        strDescResourceID = "RES_LBL_FIRSTPASSENTRY";
                        break;
                    case AuditFlag.SecondPass:
                        strDescResourceID = "RES_LBL_SECONDPASSENTRY";
                        break;
                    case AuditFlag.Resubmit:
                        strDescResourceID = "RES_AUDIT_RESUBMITTED";
                        break;
                    case AuditFlag.UIRuleExecution:
                        strDescResourceID = "RES_MSG_AFTEREXECUTINGUIRULE";
                        break;
                }
                if (pdtSREData != null)
                {
                    if (pdtSREData.Rows.Count > 0)
                    {
                        foreach (DataColumn dc in pdtSREData.Columns)
                        {
                            strFieldValue = pdtSREData.Rows[0][dc.ColumnName].ToString();
                            if (strFieldValue == "")
                            {

                                if (pdtblSREMissingData != null)
                                {
                                    DataRow[] drowColl = pdtblSREMissingData.Select("FIELDNAME='" + dc.ColumnName + "'");
                                    if (drowColl.Length > 0)
                                    {
                                        strFieldValue = drowColl[0]["MISSINGVALUE"].ToString();
                                        strComments = drowColl[0]["MISSINGREASON"].ToString();
                                    }
                                }
                            }

                            if (penumAudit == AuditFlag.ChangeData || penumAudit == AuditFlag.Resubmit || penumAudit == AuditFlag.UIRuleExecution)
                            {
                                if (dtblSREMsgData != null)
                                {
                                    if (dtblSREMsgData.Rows.Count > 0)
                                    {
                                        DataRow[] drowColl = dtblSREMsgData.Select("FIELDNAME='" + dc.ColumnName + "'");
                                        if (drowColl.Length > 0)
                                        {
                                            strComments = drowColl[0]["MESSAGE"].ToString();
                                            strDescResourceID = "RES_LBL_RULEOVERRIDENAUDIT";
                                        }
                                    }
                                }
                            }

                            if (penumAudit == AuditFlag.ChangeData || penumAudit == AuditFlag.Resubmit)
                            {
                                if (pdtblSREOldData != null)
                                    if (pdtblSREOldData.Rows.Count > 0)
                                    {
                                        strOldFieldValue = pdtblSREOldData.Rows[0][dc.ColumnName].ToString();
                                        if (strOldFieldValue == "" && pdtblSREOldMissingData != null)
                                        {
                                            strFieldID = pdtblSREFieldList.Select(" FIELDNAME ='" + dc.ColumnName + "'")[0]["FIELDID"].ToString();
                                            DataRow[] drowColl = pdtblSREOldMissingData.Select("FIELDID='" + strFieldID + "'");
                                            if (drowColl.Length > 0)
                                            {
                                                strOldFieldValue = drowColl[0]["MISSINGVALUE"].ToString();
                                            }
                                        }
                                    }
                            }
                            if (penumAudit == AuditFlag.ChangeData)
                            {
                                strComments = strChangeReason;
                            }
                            else if (penumAudit == AuditFlag.Resubmit && strOldFieldValue.Trim() != string.Empty)
                            {
                                strComments = string.Empty;
                            }
                            //if (strFieldValue != "" && strOldFieldValue != strFieldValue)
                            if (strOldFieldValue != strFieldValue)
                            {
                                if (strDeviceType == "UTB")
                                    strComments = "Change Data";
                                strFieldID = pdtblSREFieldList.Select(" COLUMNNAME = '" + dc.ColumnName + "'")[0]["FIELDID"].ToString();
                                //Bug#2321 Subjects: When doing change data, only the concerned changed field queries should be closed and reopened
                                //if (penumAudit == AuditFlag.Resubmit && strVisitType == Convert.ToString(VisitType.Ongoing))
                                {
                                    objQuery.CheckOpenQueryandCloseforField(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID, "0", lstrSiteType, lstrCloseComments, pobjDBHelper, pobjTrans);
                                }

                                //Getting the Complete Locked FieldList for the given Section
                                DataTable dtblLockedFieldList = new DataTable();
                                GetLockedFieldList(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblLockedFieldList, pobjDBHelper);

                                string lstrLockedFields = string.Empty;
                                for (int i = 0; i < dtblLockedFieldList.Rows.Count; i++)
                                {
                                    lstrLockedFields = lstrLockedFields + dtblLockedFieldList.Rows[i]["FIELDNAME"].ToString() + ",";
                                }

                                //Getting the Complete Freeze FieldList for the given Section
                                DataTable dtblFreezeFieldList = new DataTable();
                                GetFreezeFieldList(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblFreezeFieldList, pobjDBHelper);

                                string lstrFreezeFields = string.Empty;
                                for (int i = 0; i < dtblFreezeFieldList.Rows.Count; i++)
                                {
                                    lstrFreezeFields = lstrFreezeFields + dtblFreezeFieldList.Rows[i]["FIELDNAME"].ToString() + ",";
                                }

                                if (!(lstrFreezeFields.Contains(dc.ColumnName) == true || lstrLockedFields.Contains(dc.ColumnName) == true))
                                    CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID, "0", pstrVersionID,
                                                pstrLoginID, "A", pstrDeviceType, strFieldValue, strOldFieldValue, strDescResourceID, strComments, pobjDBHelper, pobjTrans);
                            }
                        }
                    }
                }
                if (pdtMREData != null)
                {
                    DataTable dtMREdetails = null;
                    string lstrSelectQuery = "SELECT DISTINCT TABLENAME,MRETYPE FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + pstrSectionID;
                    dtMREdetails = pobjDBHelper.FillDataTable(lstrSelectQuery);
                    string lstrTableName = string.Empty;
                    Int16 lintMREType = 0;
                    if(dtMREdetails!= null&&dtMREdetails.Rows.Count!=0)
                    {
                        lstrTableName = Convert.ToString(dtMREdetails.Rows[0]["TABLENAME"]);
                        lintMREType = Convert.ToInt16(dtMREdetails.Rows[0]["MRETYPE"]);                    
                    }
                    
                    
                    for (int iter = 0; iter < pdtMREData.Rows.Count; iter++)
                    {
                        string strMRRowID = pdtMREData.Rows[iter]["ROW_ID"].ToString();
                        //Verify whether particular row is locked or Frozen, bvelu, Aug 19,2016
                        bool bRowLocked = IsMrRowLockedOrFreeze(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, lstrTableName, strMRRowID, pobjDBHelper, pobjTrans);
                        if (bRowLocked == true)
                            continue;

                        bool blnFieldValuesPresent = false;
                        foreach (DataColumn dc in pdtMREData.Columns)
                        {
                            strFieldValue = pdtMREData.Rows[iter][dc.ColumnName].ToString();
                            strComments = string.Empty;
                            strOldFieldValue = string.Empty;
                            if (penumAudit == AuditFlag.ChangeData || penumAudit == AuditFlag.Resubmit || penumAudit == AuditFlag.UIRuleExecution)
                            {
                                if (iter < pdtblMREOldData.Rows.Count)
                                {
                                    if (pstrDeviceType == "UTB")
                                    {
                                        int iImpRowID = strMRRowID != null ? Convert.ToInt16(strMRRowID) : 1;
                                        strOldFieldValue = pdtblMREOldData.Rows[iImpRowID - 1][dc.ColumnName].ToString();
                                    }
                                    else
                                  {
                                        int itempRowID = Convert.ToInt32(pdtMREData.Rows[iter]["ROW_ID"]);
                                        if (itempRowID > 0 && pdtblMREOldData.Rows.Count >= itempRowID)
                                            strOldFieldValue = pdtblMREOldData.Rows[itempRowID - 1][dc.ColumnName].ToString();
                                    }
                                }
                            }

                            //if (strFieldValue != "" && dc.ColumnName != "ROW_ID" && strOldFieldValue != strFieldValue)
                            if (dc.ColumnName != "ROW_ID" && strOldFieldValue != strFieldValue)
                            {
                                blnFieldValuesPresent = true;
                                strFieldID = pdtblMREFieldList.Select(" COLUMNNAME = '" + dc.ColumnName + "'")[0]["COLUMNID"].ToString();
                                //Fixed the Sanity Issue from Bug #2321
                                //if (penumAudit == AuditFlag.Resubmit && strVisitType == Convert.ToString(VisitType.Ongoing) || penumAudit == AuditFlag.UIRuleExecution)
                                {
                                    objQuery.CheckOpenQueryandCloseforField(pstrTrialName, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID, strMRRowID, lstrSiteType, lstrCloseComments, pobjDBHelper, pobjTrans);
                                }
                                CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID, strMRRowID, pstrVersionID,
                                                pstrLoginID, "A", pstrDeviceType, strFieldValue, strOldFieldValue, strDescResourceID, strComments, pobjDBHelper, pobjTrans);
                            }
                        }

                        if (!blnFieldValuesPresent || GetMREASSREConfigurationData(pstrTrialName) == "YES")
                        {
                            if (pdtblMREMissingData != null)
                            {
                                DataRow[] drowColl = pdtblMREMissingData.Select("ROW_ID='" + strMRRowID + "'");
                                if (drowColl.Length > 0)
                                {
                                    for (int i = 0; i < drowColl.Length; i++)
                                    {
                                        strFieldValue = Convert.ToString(drowColl[i]["MISSINGVALUE"]);
                                        strComments = Convert.ToString(drowColl[i]["MISSINGREASON"]);
                                        strFieldID = Convert.ToString(drowColl[i]["FIELDID"]);
                                        if (penumAudit == AuditFlag.ChangeData || penumAudit == AuditFlag.Resubmit || penumAudit == AuditFlag.UIRuleExecution)
                                        {
                                            if (pdtblMREOldMissingData != null)
                                            {
                                                DataRow[] drowColl1 = pdtblMREOldMissingData.Select("ROW_ID='" + strMRRowID + "'");
                                                if (drowColl1.Length > 0)
                                                {
                                                    for (int j = 0; j < drowColl1.Length; j++)
                                                    {
                                                        if (Convert.ToString(drowColl[i]["FIELDID"]) == Convert.ToString(drowColl1[j]["FIELDID"]))
                                                            strOldFieldValue = Convert.ToString(drowColl1[j]["MISSINGVALUE"]);
                                                    }
                                                }
                                            }
                                            //strOldFieldValue = Convert.ToString(pdtblMREOldMissingData.Rows[iter]);
                                            //strOldFieldValue = Convert.ToString(pdtblMREOldMissingData.Rows[iter-1]);
                                        }
                                        if (strFieldValue != strOldFieldValue)
                                            CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID, strMRRowID, pstrVersionID,
                                            pstrLoginID, "A", pstrDeviceType, strFieldValue, strOldFieldValue, strDescResourceID, strComments, pobjDBHelper, pobjTrans);
                                    }
                                }
                            }
                        }

                    }

                    //pUT Audit trial Entries for already Saved records on submit for MRE paging
                    if (pstrDeviceType != "UTB" && penumAudit == AuditFlag.Submit && lintMREType!=2)
                    {
                        for (int iter = 0; iter < pdtblMREOldData.Rows.Count; iter++)
                        {
                            int iCount = 0;
                            string strMRRowID = pdtblMREOldData.Rows[iter]["ROW_ID"].ToString();
                            iCount = pdtMREData.Select("ROW_ID=" + strMRRowID).Length;
                            if (iCount == 0)
                            {
                                foreach (DataColumn dc in pdtblMREOldData.Columns)
                                {
                                    strOldFieldValue = string.Empty;
                                    strOldFieldValue = pdtblMREOldData.Rows[iter][dc.ColumnName].ToString();

                                    int iColumnCount = pdtblMREFieldList.Select(" COLUMNNAME = '" + dc.ColumnName + "'").Length;

                                    if (iColumnCount > 0 && dc.ColumnName != "ROW_ID" && strOldFieldValue != string.Empty)
                                    {
                                        strFieldID = pdtblMREFieldList.Select(" COLUMNNAME = '" + dc.ColumnName + "'")[0]["COLUMNID"].ToString();
                                        CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID, strMRRowID, pstrVersionID,
                                                   pstrLoginID, "A", pstrDeviceType, strOldFieldValue, "", strDescResourceID, strComments, pobjDBHelper, pobjTrans);
                                    }
                                }
                            }
                        }
                    }
                }

            }
            catch (Exception exCreateAudit)
            {
                throw exCreateAudit;
            }
        }


        private void InsertSectionData(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrSRETableName, string pstrMRETableName,
                                       DataTable pdtblSREData, DataTable pdtblMREData, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData,
                                       DataTable pdtblSREFieldList, DataTable pdtblMREFieldList,
                                       DBHelper pobjDBHelper, IDbTransaction pobjTrans, bool pblnHeader, string pstrPrevPass, DataTable pdtblRowLabelDet, ref bool pblnIncData)
        {
            string strSQL = string.Empty;
            int intCount = 0;
            string strFieldNames = string.Empty;
            string strFieldValues = string.Empty;
            string strTempFieldValue = string.Empty;
            string strPureMRE = "YES";
            string lstrSqlHeadetrPassTable = string.Empty;
            try
            {
                //Process SRE Data
                if (pdtblSREData != null)
                {
                    //CRFVisitFields entry
                    CreateVisitFields(pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, "0", pobjDBHelper, pobjTrans);

                    strSQL = "SELECT COUNT(*) FROM " + pstrSRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                    if (pblnHeader)
                        strSQL += " AND SECTIONID = '" + pstrSectionID + "'";
                    intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                    int nCountUTB = -1;

                    //Section table entry
                    if (intCount == 0)
                    {
                        if (pblnHeader)
                        {
                            strSQL = "INSERT INTO " + pstrSRETableName + " ({0} CRFOBJECTID,VISITID,SECTIONID,HEADERSTATUS) VALUES ({1} '" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "',1) ";
                            if (pstrVisitID == "99" && pstrSectionID == "0")
                            {
                                lstrSqlHeadetrPassTable = "INSERT INTO " + pstrSRETableName + "_PASS ({0} CRFOBJECTID,VISITID,SECTIONID,HEADERSTATUS) VALUES ({1} '" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "',1) ";
                            }
                        }
                        else
                            strSQL = "INSERT INTO " + pstrSRETableName + " ({0} CRFOBJECTID,VISITID) VALUES ({1} '" + pstrCRFObjectID + "','" + pstrVisitID + "') ";
                        nCountUTB = pdtblSREData.Columns.Count;
                        foreach (DataColumn objDCol in pdtblSREData.Columns)
                        {
                            strFieldNames += objDCol.ColumnName + ",";
                            strTempFieldValue = Convert.ToString(pdtblSREData.Rows[0][objDCol.ColumnName]);

                            if (!strTempFieldValue.Equals(""))
                            {
                                strFieldValues += "'" + strTempFieldValue + "',";
                            }
                            else
                            {
                                pblnIncData = true;
                                strFieldValues += "NULL,";
                            }
                        }
                        strSQL = string.Format(strSQL, strFieldNames, strFieldValues);
                        if (pstrVisitID == "99" && pstrSectionID == "0")
                        {
                            lstrSqlHeadetrPassTable = string.Format(lstrSqlHeadetrPassTable, strFieldNames, strFieldValues);
                        }
                        if (strDeviceType == "UTB")
                        {
                            strPureMRE = "NO";
                            strReturnMsgImport = "Successfully submitted the data";
                        }
                    }
                    else
                    {
                        //Getting the Complete Locked FieldList for the given Section
                        DataTable dtblLockedFieldList = new DataTable();
                        GetLockedFieldList(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblLockedFieldList, pobjDBHelper);

                        string lstrLockedFields = string.Empty;
                        for (int i = 0; i < dtblLockedFieldList.Rows.Count; i++)
                        {
                            lstrLockedFields = lstrLockedFields + dtblLockedFieldList.Rows[i]["FIELDNAME"].ToString() + ",";
                        }

                        //Getting the Complete Freeze FieldList for the given Section
                        DataTable dtblFreezeFieldList = new DataTable();
                        GetFreezeFieldList(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblFreezeFieldList, pobjDBHelper);

                        string lstrFreezeFields = string.Empty;
                        for (int i = 0; i < dtblFreezeFieldList.Rows.Count; i++)
                        {
                            lstrFreezeFields = lstrFreezeFields + dtblFreezeFieldList.Rows[i]["FIELDNAME"].ToString() + ",";
                        }
                        if (pblnHeader)
                        {
                            string lstrUpdateHeaderStatus = "UPDATE " + pstrSRETableName + " SET HEADERSTATUS = 0  WHERE CRFOBJECTID='" + pstrCRFObjectID + "'";
                            pobjDBHelper.ExecuteNonQuery(lstrUpdateHeaderStatus, pobjTrans);
                        }
                        strSQL = "UPDATE " + pstrSRETableName + " SET ";
                        nCountUTB = pdtblSREData.Columns.Count;
                        string lstrTremFieldData = string.Empty;
                        foreach (DataColumn objDCol in pdtblSREData.Columns)
                        {
                            if (lstrFreezeFields.Contains(objDCol.ColumnName) == true)
                                continue;
                            if (lstrLockedFields.Contains(objDCol.ColumnName) == true)
                                continue;
                            strSQL += objDCol.ColumnName + " = ";
                            lstrTremFieldData += objDCol.ColumnName + " = ";
                            strTempFieldValue = Convert.ToString(pdtblSREData.Rows[0][objDCol.ColumnName]);
                            if (!strTempFieldValue.Equals(""))
                            {
                                strSQL += "'" + strTempFieldValue + "',";
                                lstrTremFieldData += strTempFieldValue + "|";
                            }
                            else
                            {
                                pblnIncData = true;
                                strSQL += "NULL,";
                                lstrTremFieldData += "NULL|";
                            }
                        }
                        strSQL = strSQL.TrimEnd(',');
                        lstrTremFieldData = lstrTremFieldData.TrimEnd('|');
                        if (pblnHeader)
                        {
                            strSQL += ",HEADERSTATUS = 1 ";
                        }
                        strSQL += " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                        if (pblnHeader)
                            strSQL += " AND SECTIONID = '" + pstrSectionID + "'";
                        //Update change status in termvalue table - coding
                        UpdateChangeStatus(pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, "0", pobjDBHelper, pobjTrans, lstrTremFieldData);
                    }

                    if (strDeviceType != "UTB")
                    {
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                        if (lstrSqlHeadetrPassTable != string.Empty)
                            pobjDBHelper.ExecuteNonQuery(lstrSqlHeadetrPassTable, pobjTrans);
                    }
                    else if (nCountUTB != 0)
                    {
                        strPureMRE = "NO";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                        if (strReturnMsgImport.Equals(""))
                            strReturnMsgImport = "Successfully updated the data";
                    }

                    //Update the Derived Field
                    if (strDeviceType == "UTB")
                    {
                        DerivedField objDerivedField = new DerivedField();
                        string strquery = string.Format("SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID = {0} AND VERSIONID = {1}", pstrSectionID, pstrVersionID);
                        string strSectionName = Convert.ToString(pobjDBHelper.ExecuteScalar(strquery, pobjTrans));
                        //Updating the Derived Field
                        foreach (DataColumn objDCol in pdtblSREData.Columns)
                        {
                            //Get the FieldID for the given column
                            strquery = string.Format("SELECT FIELDID FROM ALLFIELDLIST WHERE SECTIONID = {0} AND VERSIONID = {1} AND FIELDNAME = '{2}'", pstrSectionID, pstrVersionID, objDCol.ColumnName);
                            string strFieldID = Convert.ToString(pobjDBHelper.ExecuteScalar(strquery, pobjTrans));
                            if (strFieldID != string.Empty)
                            {

                                strTempFieldValue = Convert.ToString(pdtblSREData.Rows[0][objDCol.ColumnName]);

                                //Check derived fields
                                bool blnIsDerived = objDerivedField.IsDerivedFieldFormulaSourceField(pstrTrialName, strFieldID, pstrSectionID, pstrVisitID,
                                        0, pstrVersionID, pobjDBHelper, pobjTrans);
                                if (blnIsDerived)
                                {
                                    objDerivedField.UpdateDerivedFieldValue(pstrTrialName, strFieldID, pstrSectionID, pstrVisitID, pstrVersionID, strSectionName, strTempFieldValue,
                                        pstrLoginID, pstrCRFObjectID, 0, true, pstrLanguage, pobjDBHelper, pobjTrans);
                                }
                            }
                        }
                    }

                }

                //MRE Data submission starts here
                if (!pstrMRETableName.Equals("") && pdtblMREData != null)
                {
                    string[] strarrRowLabelValues = null;
                    if (pdtblRowLabelDet != null)
                    {
                        if (pdtblRowLabelDet.Rows.Count > 0)
                            strarrRowLabelValues = pdtblRowLabelDet.Rows[0]["ROWLABELVALUE"].ToString().Split(';');
                    }
                    for (int iter = 0; iter < pdtblMREData.Rows.Count; iter++)
                    {
                        string strMRRowID = pdtblMREData.Rows[iter]["ROW_ID"].ToString();
                        string strRowLabelValue = string.Empty;
                        if (strarrRowLabelValues != null)
                        {
                            if (strarrRowLabelValues.Length > iter)
                            {
                                if (strDeviceType == "UTB")
                                {
                                    int iImpRowID = strMRRowID != null ? Convert.ToInt16(strMRRowID) : 1;
                                    strRowLabelValue = strarrRowLabelValues[iImpRowID - 1];
                                }
                                else
                                    strRowLabelValue = strarrRowLabelValues[iter];
                            }
                            else
                            {
                                if (strDeviceType == "UTB")
                                {
                                    int iImpRowID = strMRRowID != null ? Convert.ToInt16(strMRRowID) : 1;
                                    strRowLabelValue = strarrRowLabelValues[iImpRowID - 1];
                                }
                                else
                                    strRowLabelValue = strarrRowLabelValues[0];
                            }

                        }

                        //Verify whether particular row is locked or Frozen
                        bool bRowLocked = IsMrRowLockedOrFreeze(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRETableName, strMRRowID, pobjDBHelper, pobjTrans);

                        if (bRowLocked == false)
                        {
                            //Insert the Value for MR Rows
                            //CRFVisitFields entry
                            CreateVisitFields(pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, strMRRowID, pobjDBHelper, pobjTrans);

                            strSQL = "SELECT COUNT(*) FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'  AND ROW_ID = " + strMRRowID;
                            intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                            strFieldNames = "";
                            strFieldValues = "";
                            strTempFieldValue = "";
                            //Section table entry
                            if (intCount == 0)
                            {
                                //Inserting the New MR Row for MRE Table, insert the Row in SRE Table also.
                                if (strDeviceType == "UTB")
                                {
                                    strSQL = "SELECT COUNT(*) FROM " + pstrSRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                                    if (pblnHeader)
                                        strSQL += " AND SECTIONID = '" + pstrSectionID + "'";

                                    int intCnt = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                                    if (intCnt == 0)
                                    {
                                        strSQL = "INSERT INTO " + pstrSRETableName + " (CRFOBJECTID,VISITID) VALUES ('" + pstrCRFObjectID + "','" + pstrVisitID + "') ";
                                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

                                    }
                                }

                                strSQL = "INSERT INTO " + pstrMRETableName + " ({0} CRFOBJECTID,VISITID,SECTIONID, DELETED, ROW_LABEL) VALUES ({1} " + pstrCRFObjectID + "," + pstrVisitID + ", " + pstrSectionID + ",'N','" + strRowLabelValue + "') ";
                                foreach (DataColumn objDCol in pdtblMREData.Columns)
                                {
                                    strFieldNames += objDCol.ColumnName + ",";
                                    strTempFieldValue = Convert.ToString(pdtblMREData.Rows[iter][objDCol.ColumnName]);
                                    if (!strTempFieldValue.Equals(""))
                                    {
                                        strFieldValues += "'" + strTempFieldValue + "',";
                                    }
                                    else
                                    {
                                        pblnIncData = true;
                                        strFieldValues += "NULL,";
                                    }
                                }
                                strSQL = string.Format(strSQL, strFieldNames, strFieldValues);
                                if (strDeviceType == "UTB")
                                {
                                    if (strReturnMsgImport == "" || strPureMRE == "Yes")
                                        strReturnMsgImport = "Successfully submitted the data";
                                }
                            }
                            else
                            {
                                string lstrTremFieldData = string.Empty;
                                strSQL = "UPDATE " + pstrMRETableName + " SET ";
                                foreach (DataColumn objDCol in pdtblMREData.Columns)
                                {
                                    strSQL += objDCol.ColumnName + " = ";
                                    lstrTremFieldData += objDCol.ColumnName + " = ";
                                    strTempFieldValue = Convert.ToString(pdtblMREData.Rows[iter][objDCol.ColumnName]);
                                    if (!strTempFieldValue.Equals(""))
                                    {
                                        strSQL += "'" + strTempFieldValue + "',";
                                        lstrTremFieldData += strTempFieldValue + "|";
                                    }
                                    else
                                    {
                                        pblnIncData = true;
                                        strSQL += "NULL,";
                                        lstrTremFieldData += "NULL|";
                                    }
                                }
                                strSQL = strSQL.TrimEnd(',');
                                lstrTremFieldData = lstrTremFieldData.TrimEnd('|');
                                strSQL += " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'  AND ROW_ID=" + strMRRowID;
                                //Update change status in termvalue table - coding
                                UpdateChangeStatus(pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, strMRRowID, pobjDBHelper, pobjTrans, lstrTremFieldData);

                                if (strDeviceType == "UTB")
                                {
                                    if (strReturnMsgImport == "" || strPureMRE == "Yes")
                                        strReturnMsgImport = "Successfully updated the data";
                                }
                            }

                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

                            //Update the Derived Field
                            if (strDeviceType == "UTB")
                            {
                                DerivedField objDerivedField = new DerivedField();
                                //Updating the Derived Field
                                foreach (DataColumn objDCol in pdtblMREData.Columns)
                                {
                                    //Get the FieldID for the given column
                                    //SELECT COLUMNID from allmrtablecolumndetails where TABLEID = (SELECT TABLEID from allmrtabledetails where sectionid = 3) and VERSIONID = 1
                                    //string strquery = string.Format("SELECT COLUMNID from allmrtablecolumndetails where TABLEID = (SELECT TABLEID from allmrtabledetails where sectionid = {0}) AND VERSIONID = {1} AND COLUMNNAME = '{2}'", pstrSectionID, pstrVersionID, objDCol.ColumnName);
                                    string strquery = string.Format("SELECT COLUMNID from allmrtablecolumndetails where TABLEID = (SELECT TABLEID from allmrtabledetails where sectionid = {0} AND VERSIONID = {1} ) AND VERSIONID = {1} AND COLUMNNAME = '{2}'", pstrSectionID, pstrVersionID, objDCol.ColumnName);
                                    string strFieldID = Convert.ToString(pobjDBHelper.ExecuteScalar(strquery, pobjTrans));
                                    if (strFieldID != "")
                                    {
                                        strTempFieldValue = Convert.ToString(pdtblMREData.Rows[iter][objDCol.ColumnName]);

                                        strquery = string.Format("SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID = {0} AND VERSIONID = {1}", pstrSectionID, pstrVersionID);
                                        string strSectionName = Convert.ToString(pobjDBHelper.ExecuteScalar(strquery, pobjTrans));

                                        //Check derived fields
                                        bool blnIsDerived = objDerivedField.IsDerivedFieldFormulaSourceField(pstrTrialName, strFieldID, pstrSectionID, pstrVisitID,
                                            Convert.ToInt32(strMRRowID), pstrVersionID, pobjDBHelper, pobjTrans);
                                        if (blnIsDerived)
                                        {
                                            objDerivedField.UpdateDerivedFieldValue(pstrTrialName, strFieldID, pstrSectionID, pstrVisitID, pstrVersionID, strSectionName, strTempFieldValue,
                                                pstrLoginID, pstrCRFObjectID, Convert.ToInt32(strMRRowID), true, pstrLanguage, pobjDBHelper, pobjTrans);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                // Missing Data
                if (pstrSRETableName.Contains("_PASS"))
                {
                    pstrPrevPass = "O";
                }
                if (pdtblMREData != null)
                    if (strMREASSRE == "YES" && strDeviceType != "UTB")
                    {
                        string lstrMRRowID = string.Empty;
                        if (pdtblMREData.Rows.Count > 0)
                            lstrMRRowID = Convert.ToString(pdtblMREData.Rows[0]["ROW_ID"]);
                        CreateMissingDataEntriesMRASSRE(pstrCRFObjectID, pstrVisitID, pstrSectionID, pdtblSREMissingData, pdtblMREMissingData, pdtblSREFieldList, lstrMRRowID, pstrPrevPass, pobjDBHelper, pobjTrans, pstrLoginID);
                    }
                    else
                        CreateMissingDataEntries(pstrCRFObjectID, pstrVisitID, pstrSectionID, pdtblSREMissingData, pdtblMREMissingData, pdtblSREFieldList, pstrPrevPass, pobjDBHelper, pobjTrans, pstrLoginID);
                else
                    CreateMissingDataEntries(pstrCRFObjectID, pstrVisitID, pstrSectionID, pdtblSREMissingData, pdtblMREMissingData, pdtblSREFieldList, pstrPrevPass, pobjDBHelper, pobjTrans, pstrLoginID);

            }
            catch (Exception exInsertSectionData)
            {
                if (strDeviceType == "UTB")
                    strReturnMsgImport = "Failure";
                throw exInsertSectionData;
            }
        }


        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateSliderValue
        Description : To Submit CRF Data
        Author : Gowrishankar S
        Arguments : 
        Returns : 
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        public void UpdateSliderValue(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, bool pblnSecondPass, DBHelper pobjDBHelper, IDbTransaction pobjTrans, ref DataTable pdtSREData)
        {
            try
            {
                string lstrGroupSliderSQL = string.Empty;
                string strTempFieldValue = string.Empty;
                FieldManagement objField = new FieldManagement();
                if (pdtSREData != null)
                {

                    foreach (DataColumn objDCol in pdtSREData.Columns)
                    {
                        strTempFieldValue = Convert.ToString(pdtSREData.Rows[0][objDCol.ColumnName]);
                        objField.UpdateSliderFieldValue(pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, objDCol.ColumnName, pblnSecondPass, ref strTempFieldValue, pobjDBHelper, pobjTrans);
                        pdtSREData.Rows[0][objDCol.ColumnName] = strTempFieldValue;
                    }
                    pdtSREData.AcceptChanges();
                }
            }
            catch (Exception exUpdateSliderValue)
            {
                throw exUpdateSliderValue;
            }
        }

        /*
-------------------------------------------------------------------------------------------------------------------------------------------------
Function Name : SubmitCRFData
Description : To Submit CRF Data
Author : Prabhakaran.K
Arguments : 
Returns : 
-------------------------------------------------------------------------------------------------------------------------------------------------
*/
        public void SubmitCRFData(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSRETableName, string pstrMRETableName,
                                  DataTable pdtSREData, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData, DataTable pdtMREData, SubmitFlag penumSubmitFlag, string pstrVisitType, string pstrVersionID, bool pblnHeader,
                                  DataTable pdtblPaperInfo, string pstrDeviceType, string pstrLoginID, string pstrFormFlow, string pstrVisitDate, string pstrSecStatus, string pstrSiteType, string pstrEditRowID)
        {
            string strSQL = string.Empty;
            string strFieldNames = string.Empty;
            string strFieldValues = string.Empty;
            string strTempFieldValue = string.Empty;
            strDeviceType = pstrDeviceType;
            IDbTransaction objTrans = null;
            IDbConnection objConn = null;
            try
            {
                strVisitType = pstrVisitType;
                SectionManagement objSecMgmt = new SectionManagement();
                VisitManagement objVisitMgmt = new VisitManagement();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                EventNotifier objEventNotify = new EventNotifier();
                bool blnIncData = false;
                FieldManagement objFldMgmt = new FieldManagement();
                DataTable dtblSREFieldList = new DataTable();
                DataTable dtblMREFieldList = new DataTable();
                DataTable dtblCSRules = new DataTable();
                DataTable dtblHiddenSections = new DataTable();
                GlobalizationManager objGlobal = new GlobalizationManager();
                DataTable dtblSREOldData = new DataTable();
                DataTable dtblMREOldData = new DataTable();
                DataTable dtblSREMissingOldData = new DataTable();
                DataTable dtblMREMissingOldData = new DataTable();
                Query objQuery = new Query();
                Site objSite = new Site();
                string strResourceValue = string.Empty;
                string strResourceDesc = string.Empty;
                Subject objSubject = new Subject();
                string strPaperType = string.Empty;
                string strPrevPassEntered = string.Empty;
                AuditFlag enumAuditFlag;
                bool blnPaperProcessFlag = false;
                bool blnStatus = true;
                bool lblnSecondPass = false;
                if (pstrSRETableName.Contains("_PASS"))
                    lblnSecondPass = true;
                objFldMgmt.GetFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtblSREFieldList, objDBHelper);

                if (pdtMREData != null)
                    objFldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtblMREFieldList);

                objSecMgmt.GetCSRules(pstrTrialName, pstrVisitID, pstrSectionID, pstrVersionID, objDBHelper, ref dtblCSRules);

                strSQL = "SELECT ROWLABELVALUE FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + pstrSectionID + " AND ROWLABELVALUE IS NOT NULL";
                DataTable dtblRowLabelDet = objDBHelper.FillDataTable(strSQL);

                if ((pstrSecStatus == Convert.ToString(SectionStatus.Submitted) || pstrSecStatus == Convert.ToString(SectionStatus.SignatureRequired)) && pstrVisitType == Convert.ToString(VisitType.Ongoing))
                {
                    dtblSREOldData = objDBHelper.FillDataTable("SELECT * FROM " + pstrSRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'");
                    dtblSREMissingOldData = objDBHelper.FillDataTable("SELECT * FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID = 0");
                    if (pdtMREData != null)
                    {
                        dtblMREOldData = objDBHelper.FillDataTable("SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'");
                        dtblMREMissingOldData = objDBHelper.FillDataTable("SELECT * FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID > 0");
                    }
                }
                else //Submit
                {
                    if (pdtMREData != null)
                    {
                        dtblMREOldData = objDBHelper.FillDataTable("SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'");
                    }
                }

                objTrans = objConn.BeginTransaction();
                if (!pblnHeader)
                    UpdateSliderValue(pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, lblnSecondPass, objDBHelper, objTrans, ref pdtSREData);

                // below code Commented for Ongoing visit Resubmit
                //if (pstrSecStatus == SectionStatus.Submitted.ToString() || pstrSecStatus == SectionStatus.SignatureRequired.ToString())
                //{
                //    if(pstrEditRowID == string.Empty)
                //        objQuery.DeleteQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", string.Empty, pstrSiteType, "RESUBMIT", objDBHelper, objTrans, ref blnStatus);
                //    else
                //        objQuery.DeleteRowQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrEditRowID, "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", string.Empty, pstrSiteType, objDBHelper, objTrans, ref blnStatus, 'F');
                //}
                if (pdtblPaperInfo != null && !pblnHeader)
                {
                    strPaperType = pdtblPaperInfo.Rows[0]["PAPERTYPE"].ToString();
                    strPrevPassEntered = pdtblPaperInfo.Rows[0]["PREVPASSENTERED"].ToString();
                }

                strMREASSRE = GetMREASSREConfigurationData(pstrTrialName);
                InsertSectionData(pstrTrialName, pstrLoginID, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrSRETableName, pstrMRETableName, pdtSREData, pdtMREData, pdtblSREMissingData,
                                  pdtblMREMissingData, dtblSREFieldList, dtblMREFieldList, objDBHelper, objTrans, pblnHeader, strPrevPassEntered, dtblRowLabelDet, ref blnIncData);

                //update visit date
                if (pstrVisitDate != null)
                {
                    objVisitMgmt.UpdateVisitDate(pstrTrialName, pstrLanguage, pstrDeviceType, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrVisitDate, pstrVersionID, objDBHelper, objTrans);
                }

                //Update section status
                if (penumSubmitFlag == SubmitFlag.Save)
                {
                    objTrans.Commit();
                    return;
                }

                //If paper data available
                if (pdtblPaperInfo != null && !pblnHeader)
                {
                    strPaperType = pdtblPaperInfo.Rows[0]["PAPERTYPE"].ToString();
                    strPrevPassEntered = pdtblPaperInfo.Rows[0]["PREVPASSENTERED"].ToString();
                    blnPaperProcessFlag = ProcessPaperData(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pdtblPaperInfo, pstrVersionID, pstrSRETableName, pstrMRETableName, strPaperType,
                                                            strPrevPassEntered, blnIncData, dtblSREFieldList, dtblMREFieldList, objDBHelper, objTrans);
                }
                //else
                //{
                if (dtblCSRules.Rows.Count > 0 && !pblnHeader)
                {
                    objSecMgmt.ExecuteCSRules(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, dtblCSRules, dtblSREFieldList,
                                             pdtSREData, objDBHelper, objTrans);
                }
                //}

                if (pdtblPaperInfo == null || strPaperType == "SINGLE" || blnPaperProcessFlag)
                {
                    //update section status
                    string strSecStatus = blnIncData == true ? "I" : "C";
                    objSecMgmt.UpdateSectionStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strSecStatus, objDBHelper, objTrans);

                    //update visit status
                    objVisitMgmt.UpdateVisitStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, objDBHelper, objTrans);

                    //update subject status
                    int lintRandomization = 0;
                    lintRandomization = Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT COUNT(RNDMID) FROM RNDMPLAN", objTrans));
                    string lstrSubjectStatus = Convert.ToString(objDBHelper.ExecuteScalar("SELECT SUBJECTSTATUS FROM CRFDATA WHERE CRFOBJECTID=" + pstrCRFObjectID)).ToUpper();
                    if (strPaperType != string.Empty || lintRandomization == 0 || (lintRandomization > 0 && lstrSubjectStatus != "SCREENING"))
                        objSubject.UpdateSubjectStatus(pstrTrialName, pstrCRFObjectID, Convert.ToInt32(pstrVisitID), objDBHelper, objTrans);

                    //If formflow then move the cursor to next section
                    if (pstrFormFlow == "1" && pdtblPaperInfo == null)
                    {
                        string strNextVisitID = string.Empty;
                        string strNextSectionID = string.Empty;

                        CheckConditionalFlow(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, dtblSREFieldList, pdtSREData, pstrVersionID, objDBHelper, objTrans, ref strNextSectionID);

                        if (strNextSectionID.Equals(string.Empty) || strNextSectionID == pstrSectionID)
                        {
                            objVisitMgmt.GetNextVisitSectionInFormFlow(pstrTrialName, pstrCRFObjectID, pstrVisitID,
                                                                       pstrSectionID, pstrLoginID, pstrVersionID, objDBHelper, objTrans, ref strNextVisitID, ref strNextSectionID, ref strCurrentSectionID);
                        }
                        else
                        {
                            strNextVisitID = pstrVisitID;
                        }

                        if (!strNextVisitID.Equals("") && !strNextSectionID.Equals("") && pstrVisitType != VisitType.Ongoing.ToString() && pstrVisitType != VisitType.Followup.ToString())
                        {
                            if (strCurrentSectionID == string.Empty)
                                strCurrentSectionID = strNextSectionID;
                            objSecMgmt.UpdateCurrentSection(pstrTrialName, pstrCRFObjectID, strNextVisitID, strCurrentSectionID, objDBHelper, objTrans);

                            //UPDAING LAST VISIT SECTION
                            objVisitMgmt.UpdateLastVisitAndSection(pstrTrialName, pstrCRFObjectID, strNextVisitID, strNextSectionID, objDBHelper, objTrans);
                        }
                        else
                        {
                            if (pstrVisitType == VisitType.Screening.ToString())
                                objSubject.UpdateSubjectStatus(pstrTrialName, pstrCRFObjectID, "S", objDBHelper, objTrans);
                        }
                    }
                }

                //Create audit entries for SRE and MRE 
                if (pdtblPaperInfo == null)
                {
                    if ((pstrSecStatus == Convert.ToString(SectionStatus.Submitted) || pstrSecStatus == Convert.ToString(SectionStatus.SignatureRequired))
                        && pstrVisitType == Convert.ToString(VisitType.Ongoing))
                        enumAuditFlag = AuditFlag.Resubmit;
                    else
                        enumAuditFlag = AuditFlag.Submit;
                }
                else
                {
                    if (strPaperType == "SINGLE")
                        enumAuditFlag = AuditFlag.Submit;
                    else
                    {
                        if (strPrevPassEntered.Trim().Equals(""))
                        {
                            enumAuditFlag = AuditFlag.FirstPass;
                        }
                        else if (pstrSecStatus == Convert.ToString(SectionStatus.Submitted) && pstrVisitType == Convert.ToString(VisitType.Ongoing))
                        {
                            enumAuditFlag = AuditFlag.Resubmit;
                        }
                        else
                        {
                            enumAuditFlag = AuditFlag.SecondPass;
                        }
                    }
                }
                if (pblnHeader)
                    objFldMgmt.GetFieldInfo(pstrTrialName, "0", pstrVersionID, ref dtblSREFieldList, objDBHelper);

                //Compare Track and section headers - If not match then raise header query
                if (pdtblPaperInfo != null && blnPaperProcessFlag)
                    CompareTrackSectionHeaders(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrLoginID, pstrLanguage, objDBHelper, objTrans);


                CreateAuditTrailEntries(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrLoginID, pstrDeviceType,
                                        pdtSREData, pdtMREData, pdtblSREMissingData, pdtblMREMissingData, dtblSREOldData, dtblMREOldData, dtblSREMissingOldData, dtblMREMissingOldData, dtblSREFieldList, dtblMREFieldList,
                                        objDBHelper, objTrans, enumAuditFlag);

                //Commiting the transaction
                objTrans.Commit();

                //Post Event Message
                if ((pdtblPaperInfo == null || strPaperType == "SINGLE" || blnPaperProcessFlag) && (strDeviceType != "UTB"))
                {
                    AccLogHandler.LogMessage(pstrTrialName, strDeviceType);
                    ////1000;EDITCHECKS;CRFOBJECTID;TRIALNAME;VISITID;SECTIONID;FIELDID;FLAG
                    string strQueueMessage = "1000;EDITCHECKS;" + pstrCRFObjectID + ";" + pstrTrialName + ";" + pstrVisitID + ";" + pstrSectionID + ";0;0";
                    objEventNotify.PostMessage(pstrTrialName, QueueName.EventQueue, strQueueMessage);
                }
            }
            catch (Exception exSubmitData)
            {
                if (strDeviceType == "UTB")
                    strReturnMsgImport = "Failure";
                objTrans.Rollback();
                objConn.Close();
                AccLogHandler.LogException(pstrTrialName, exSubmitData);
            }
        }

        private bool ProcessPaperData(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, DataTable pdtblPaperInfo,
                                      string pstrVersionID, string pstrSRETableName, string pstrMRETableName, string pstrPaperType,
                                      string strPrevPassEntered, bool pblnIncData, DataTable pdtblSREFieldList, DataTable pdtblMREFieldList,
                                      DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strPassEnteredLoginID = pdtblPaperInfo.Rows[0]["CURRENTPASSLOGINID"].ToString();
                SectionManagement objSecMgmt = new SectionManagement();
                PassStatus enumPassStatus = PassStatus.NoPass;
                bool blnAdjPresent = false;
                bool blnProcessFlag = false;
                string strSecStatus = pblnIncData == true ? "I" : "C";
                if (pstrPaperType == "SINGLE")
                {
                    objSecMgmt.UpdateSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, PassStatus.NoPass, strPassEnteredLoginID, pobjDBHelper, pobjTrans);
                }
                else
                {
                    if (strPrevPassEntered.Trim().Equals(""))
                    {
                        //To update status to enrolled for first section submit of Deleted Subject
                        string strSQL = "UPDATE CRFDATA SET STATUS ='Q',PREVSTATUS = STATUS,SUBJECTSTATUS='Enrolled' WHERE CRFOBJECTID ='" + pstrCRFObjectID + "' AND STATUS='H'";
                        pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

                        objSecMgmt.UpdateSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, PassStatus.FirstPass, strPassEnteredLoginID, pobjDBHelper, pobjTrans);
                    }
                    else
                    {
                        blnAdjPresent = CreateAdjudicationInfo(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrSRETableName, pstrMRETableName,
                                        pdtblSREFieldList, pdtblMREFieldList, pobjDBHelper, pobjTrans);
                        if (blnAdjPresent)
                            enumPassStatus = PassStatus.SecondPass;
                        else
                            blnProcessFlag = true;
                        objSecMgmt.UpdateSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, enumPassStatus, strPassEnteredLoginID, pobjDBHelper, pobjTrans);

                        if (!blnProcessFlag)
                            objSecMgmt.UpdateSectionStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strSecStatus, pobjDBHelper, pobjTrans);
                    }
                }
                return blnProcessFlag;
            }
            catch (Exception exProcessPaperData)
            {
                throw exProcessPaperData;
            }
        }
        /*
     -------------------------------------------------------------------------------------------------------------------------------------------------
     Function Name : SubmitChangeData
     Description : To Submit Change Data
     Author : Prabhakaran.K
     Arguments : 
     Returns : 
     -------------------------------------------------------------------------------------------------------------------------------------------------
     */
        public void SubmitChangeData(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSRETableName, string pstrMRETableName,
                                    DataTable pdtblSREData, DataTable pdtblMREData, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData, string pstrVersionID, string pstrChangeReason, string pstrDeviceType,
                                    string pstrLoginID, string pstrVisitType, string pstrVisitDate, string pstrSiteType, string pstrEditRowID)
        {
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            try
            {
                strChangeReason = pstrChangeReason;
                string strSQL = string.Empty;
                string strFieldNames = string.Empty;
                string strFieldValues = string.Empty;
                string strTempFieldValue = string.Empty;
                SectionManagement objSecMgmt = new SectionManagement();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                EventNotifier objEventNotify = new EventNotifier();
                DataTable dtblSREOldData = new DataTable();
                DataTable dtblMREOldData = new DataTable();
                DataTable dtblSREMissingOldData = new DataTable();
                DataTable dtblMREMissingOldData = new DataTable();
                FieldManagement objFldMgmt = new FieldManagement();
                DataTable dtblSREFieldList = new DataTable();
                DataTable dtblMREFieldList = new DataTable();
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strResourceValue = string.Empty;
                string strResourceDesc = string.Empty;
                bool blnIncData = true;
                bool blnStatus = true;
                AuditFlag enumAudit = AuditFlag.ChangeData;
                VisitManagement objVisitMgmt = new VisitManagement();
                DataTable dtblCSRules = new DataTable();
                Query objQuery = new Query();
                bool lblnSecondPass = false;
                string lstrQuery = string.Empty;
                if (pstrSRETableName.Contains("_PASS"))
                    lblnSecondPass = true;
                strDeviceType = pstrDeviceType;

                objFldMgmt.GetFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtblSREFieldList, objDBHelper);

                objSecMgmt.GetCSRules(pstrTrialName, pstrVisitID, pstrSectionID, pstrVersionID, objDBHelper, ref dtblCSRules);

                if (pdtblMREData != null)
                {
                    objFldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtblMREFieldList);
                }

                dtblSREOldData = objDBHelper.FillDataTable("SELECT * FROM " + pstrSRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'");
                dtblSREMissingOldData = objDBHelper.FillDataTable("SELECT * FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID = 0");

                if (pdtblMREData != null && pstrDeviceType != "UTB")
                {
                    lstrQuery = string.Empty;
                    lstrQuery = "SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND DELETED='N'";
                    if (pstrEditRowID != string.Empty)
                        lstrQuery = lstrQuery + " AND ROW_ID=" + pstrEditRowID;
                    dtblMREOldData = objDBHelper.FillDataTable(lstrQuery);
                    lstrQuery = string.Empty;
                    lstrQuery = "SELECT * FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID ";
                    if (pstrEditRowID != string.Empty)
                        lstrQuery = lstrQuery + " =" + pstrEditRowID;
                    else
                        lstrQuery = lstrQuery + " > 0";
                    dtblMREMissingOldData = objDBHelper.FillDataTable(lstrQuery);
                }
                else if (pdtblMREData != null)
                {
                    dtblMREOldData = objDBHelper.FillDataTable("SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND DELETED='N'");
                    dtblMREMissingOldData = objDBHelper.FillDataTable("SELECT * FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID > 0");
                }
                objTrans = objConn.BeginTransaction();

                UpdateSliderValue(pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, lblnSecondPass, objDBHelper, objTrans, ref pdtblSREData);
                //Bug#2321 Subjects: When doing change data, only the concerned changed field queries should be closed and reopened
                //Delete queries -- Commenting the Code, bvelu, March 18,2019.
                //Reverting Bug#2321 : Closing #2421
                if (pstrEditRowID == string.Empty)
                    objQuery.CloseBlankQueryForEnteredData(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", string.Empty, pstrSiteType, "RESUBMIT", objDBHelper, objTrans, ref blnStatus);
                else
                    objQuery.CloseBlankQueryForEnteredDataRow(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrEditRowID, "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", string.Empty, pstrSiteType, objDBHelper, objTrans, ref blnStatus, 'F');

                strMREASSRE = GetMREASSREConfigurationData(pstrTrialName);
                InsertSectionData(pstrTrialName, pstrLoginID, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrSRETableName, pstrMRETableName, pdtblSREData, pdtblMREData,
                                  pdtblSREMissingData, pdtblMREMissingData, dtblSREFieldList, dtblMREFieldList, objDBHelper, objTrans, false, "", null, ref blnIncData);


                //update visit date
                objVisitMgmt.UpdateVisitDate(pstrTrialName, pstrLanguage, pstrDeviceType, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrVisitDate, pstrVersionID, objDBHelper, objTrans);

                if (pstrVisitType != VisitType.Ongoing.ToString())
                {
                    //Single audit enrty for change data reason
                    CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType,
                                     string.Empty, string.Empty, "RES_LBL_CHANGEDATA", pstrChangeReason, objDBHelper, objTrans);
                }
                else
                    enumAudit = AuditFlag.Resubmit;

                if (dtblCSRules.Rows.Count > 0)
                {
                    objSecMgmt.ExecuteCSRules(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, dtblCSRules, dtblSREFieldList,
                                                pdtblSREData, objDBHelper, objTrans);
                }

                //Audit entries for field data.
                CreateAuditTrailEntries(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrLoginID, pstrDeviceType, pdtblSREData,
                                        pdtblMREData, pdtblSREMissingData, pdtblMREMissingData, dtblSREOldData, dtblMREOldData, dtblSREMissingOldData, dtblMREMissingOldData,
                                        dtblSREFieldList, dtblMREFieldList, objDBHelper, objTrans, enumAudit);

                //Commiting the transaction
                objTrans.Commit();
                if (strDeviceType != "UTB")
                {
                    //1000;EDITCHECKS;CRFOBJECTID;TRIALNAME;VISITID;SECTIONID;FIELDID;FLAG
                    string strQueueMessage = "1000;EDITCHECKS;" + pstrCRFObjectID + ";" + pstrTrialName + ";" + pstrVisitID + ";" + pstrSectionID + ";0;0";
                    objEventNotify.PostMessage(pstrTrialName, QueueName.EventQueue, strQueueMessage);
                }

            }
            catch (Exception exSubmitChangeData)
            {
                if (strDeviceType == "UTB")
                    strReturnMsgImport = "Failure";
                objTrans.Rollback();
                objConn.Close();
                AccLogHandler.LogException(pstrTrialName, exSubmitChangeData);
            }
        }


        /*
  -------------------------------------------------------------------------------------------------------------------------------------------------
  Function Name : UpdateChangeStatus
  Description : To update change status in termvalue table for coding
  Author : Prabhakaran.K
  Arguments : 
  Returns : 
  -------------------------------------------------------------------------------------------------------------------------------------------------
  */
        public void UpdateChangeStatus(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID,
                                        DBHelper pobjDBHelper, IDbTransaction pobjTrans, string pstrTermFieldValue)
        {
            try
            {
                DataTable dtblCodedTerms = new DataTable();
                string strSQL = string.Empty;
                if (pstrTermFieldValue != string.Empty)
                {
                    string[] strarrTermFieldValues = pstrTermFieldValue.Split('|');
                    string strFieldsname = string.Empty;
                    string strFieldsvalue = string.Empty;
                    for (int intfields = 0; intfields < strarrTermFieldValues.Length; intfields++)
                    {
                        strFieldsname += "'" + strarrTermFieldValues[intfields].Split('=')[0].Trim() + "',";
                        strFieldsvalue += strarrTermFieldValues[intfields].Split('=')[1].Trim() + ",";
                    }
                    strFieldsname = strFieldsname.TrimEnd(',');
                    string strSelectSQL = "Select CRFOBJECTID,VISITID,SECTIONID,FIELDID,FIELDNAME,MRROWID,TERM from TERMVALUE WITH(NOLOCK) where CRFOBJECTID = " + pstrCRFObjectID;
                    strSelectSQL += " AND VISITID =" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + "AND UPPER(FIELDNAME) in (" + strFieldsname.ToUpper() + ") AND changestatus is null";
                    //if MRROWID given
                    if (!pstrMRRowID.Equals(string.Empty))
                    {
                        strSelectSQL += " AND MRROWID =" + pstrMRRowID;
                    }
                    DataTable dtblTermList = new DataTable();
                    dtblTermList = pobjDBHelper.FillDataTable(strSelectSQL.ToString());
                    string strFieldName = string.Empty;
                    string strFieldId = string.Empty;
                    string strTerm = string.Empty;
                    string strMRRowid = string.Empty;
                    for (int i = 0; i < dtblTermList.Rows.Count; i++)
                    {
                        strFieldName = dtblTermList.Rows[i]["FIELDNAME"].ToString();
                        strFieldId = dtblTermList.Rows[i]["FIELDID"].ToString();
                        strTerm = dtblTermList.Rows[i]["TERM"].ToString();
                        strMRRowid = dtblTermList.Rows[i]["MRROWID"].ToString();
                        for (int intfields = 0; intfields < strarrTermFieldValues.Length; intfields++)
                        {
                            string strFieltermsname = strarrTermFieldValues[intfields].Split('=')[0].Trim();
                            string strFieldtermvalue = strarrTermFieldValues[intfields].Split('=')[1].Trim();
                            if (strFieltermsname == strFieldName)
                            {
                                if (strTerm.ToUpper() != strFieldtermvalue.ToUpper())
                                {
                                    strSQL = "UPDATE TERMVALUE SET CHANGESTATUS = 'Y' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID =" + pstrVisitID + " AND SECTIONID=" + pstrSectionID;
                                    strSQL += " AND FIELDID IN (" + strFieldId + ")";
                                    strSQL += " AND MRROWID IN (" + strMRRowid + ")";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                }
                            }
                        }

                    }
                }
                else
                {
                    strSQL = "UPDATE TERMVALUE SET CHANGESTATUS = 'Y' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID =" + pstrVisitID + " AND SECTIONID=" + pstrSectionID;
                    string strFieldIDs = string.Empty;

                    //if fieldid given
                    if (pstrFieldID.Equals(string.Empty))
                    {
                        GetCodedTerms(pstrSectionID, pobjDBHelper, pobjTrans, ref dtblCodedTerms);
                        if (dtblCodedTerms.Rows.Count == 0)
                            return;

                        foreach (DataRow drCodedTerms in dtblCodedTerms.Rows)
                        {
                            strFieldIDs += drCodedTerms["FLDID"].ToString() + ",";
                        }
                        strFieldIDs = strFieldIDs.TrimEnd(',');
                        strSQL += " AND FIELDID IN (" + strFieldIDs + ")";
                    }
                    else
                    {
                        strSQL += " AND FIELDID =" + pstrFieldID;
                    }

                    //if MRROWID given
                    if (!pstrMRRowID.Equals(string.Empty))
                    {
                        strSQL += " AND MRROWID =" + pstrMRRowID;
                    }

                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

                }
            }
            catch (Exception exUpdateChangeStatus)
            {
                throw exUpdateChangeStatus;
            }
        }

        /*
 -------------------------------------------------------------------------------------------------------------------------------------------------
 Function Name : GetCodedTerms
 Description : To Get coded terms
 Author : Prabhakaran.K
 Arguments : 
 Returns : 
 -------------------------------------------------------------------------------------------------------------------------------------------------
 */
        private void GetCodedTerms(string pstrSectionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans, ref DataTable pdtblCodedTerms)
        {
            try
            {
                string strSQL = "SELECT FLDID,FLDNAME FROM CODEDTERMS WHERE SECTIONID = " + pstrSectionID;
                IDataReader objDataReader = pobjDBHelper.ExecuteDataReader(strSQL, new DBParameterCollection(), pobjTrans);
                pdtblCodedTerms.Load(objDataReader);
                objDataReader.Close();
            }
            catch (Exception exGetCodedTerms)
            {
                throw exGetCodedTerms;
            }
        }
        /*
  -------------------------------------------------------------------------------------------------------------------------------------------------
  Function Name : SubmitAdjudicatedData
  Description : To Submit Adjudicated Data
  Author : Prabhakaran.K
  Arguments : 
  Returns : 
  -------------------------------------------------------------------------------------------------------------------------------------------------
  */
        public void SubmitAdjudicatedData(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrDeviceType,
                                          string pstrLoginID)
        {
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            try
            {
                DataTable dtblAdjSRE = new DataTable();
                DataTable dtblAdjMRE = new DataTable();
                SectionManagement objSecMgmt = new SectionManagement();
                FieldManagement objFldMgmt = new FieldManagement();
                Subject objSubject = new Subject();
                VisitManagement objVisitMgmt = new VisitManagement();
                EventNotifier objEventNotify = new EventNotifier();
                DataTable dtblSREFieldList = new DataTable();
                DataTable dtblMREFieldList = new DataTable();
                string strTableName = string.Empty;
                string lstrMissingValue = string.Empty;
                string[] lstrarrMissingData = { "UNK", "NA", "ND", "OTH" };
                string lstrFinalValue = string.Empty;
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                blnImageCRFUpdate = true;
                GetAdjudicationLog(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, ref dtblAdjSRE, ref dtblAdjMRE);

                objTrans = objConn.BeginTransaction();
                if (dtblAdjSRE.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtblAdjSRE.Rows)
                    {
                        lstrMissingValue = string.Empty;
                        lstrFinalValue = string.Empty;
                        if (lstrarrMissingData.Contains(Convert.ToString(drow["FINALVAL"])))
                        {
                            lstrFinalValue = string.Empty;
                            lstrMissingValue = Convert.ToString(drow["FINALVAL"]);
                        }
                        else
                            lstrFinalValue = Convert.ToString(drow["FINALVAL"]);
                        objFldMgmt.UpdateFieldValue(pstrTrialName, pstrLanguage, pstrLoginID,
                                pstrDeviceType, pstrCRFObjectID, pstrVisitID,
                                pstrSectionID, drow["FIELDID"].ToString(), drow["FIELDNAME"].ToString(),
                                "0", pstrVersionID, lstrFinalValue, string.Empty, "A", "RES_ADJ_RESOLVED", lstrMissingValue, string.Empty, objDBHelper, objTrans);
                    }
                }

                if (dtblAdjMRE.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtblAdjMRE.Rows)
                    {
                        lstrMissingValue = string.Empty;
                        lstrFinalValue = string.Empty;
                        if (lstrarrMissingData.Contains(Convert.ToString(drow["FINALVAL"])))
                        {
                            lstrFinalValue = string.Empty;
                            lstrMissingValue = Convert.ToString(drow["FINALVAL"]);
                        }
                        else
                            lstrFinalValue = Convert.ToString(drow["FINALVAL"]);
                        objFldMgmt.UpdateFieldValue(pstrTrialName, pstrLanguage, pstrLoginID,
                                pstrDeviceType, pstrCRFObjectID, pstrVisitID,
                                pstrSectionID, drow["FIELDID"].ToString(), drow["FIELDNAME"].ToString(),
                                drow["ROW_ID"].ToString(), pstrVersionID, lstrFinalValue, string.Empty, "A", "RES_ADJ_RESOLVED", lstrMissingValue, string.Empty, objDBHelper, objTrans);
                    }
                }

                //Update Pass status
                objSecMgmt.UpdateSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, PassStatus.NoPass, pstrLoginID, objDBHelper, objTrans);

                //update section status
                string strSecStatus = "C"; // Section completed
                objSecMgmt.UpdateSectionStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strSecStatus, objDBHelper, objTrans);

                //update visit status
                objVisitMgmt.UpdateVisitStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, objDBHelper, objTrans);

                //update subject status
                objSubject.UpdateSubjectStatus(pstrTrialName, pstrCRFObjectID, Convert.ToInt32(pstrVisitID), objDBHelper, objTrans);

                //Compare Track and section headers - If not match then raise header query
                CompareTrackSectionHeaders(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrLoginID, pstrLanguage, objDBHelper, objTrans);

                objTrans.Commit();
                if (strDeviceType != "UTB")
                {
                    //Post Message to message queue
                    string strQueueMessage = "1000;EDITCHECKS;" + pstrCRFObjectID + ";" + pstrTrialName + ";" + pstrVisitID + ";" + pstrSectionID + ";0;0";
                    objEventNotify.PostMessage(pstrTrialName, QueueName.EventQueue, strQueueMessage);
                }
            }
            catch (Exception exSubmitAdjudicatedData)
            {
                objTrans.Rollback();
                objConn.Close();
                AccLogHandler.LogException(pstrTrialName, exSubmitAdjudicatedData);
            }
        }

        private void CompareTrackSectionHeaders(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                                                string pstrVersionID, string pstrLoginID, string pstrLanguage, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                FieldManagement objFldMgmt = new FieldManagement();
                SectionManagement objSecMgmt = new SectionManagement();
                string strHeaderSecID = "0";
                DataTable dtblFieldList = new DataTable();
                DataTable dtblHeaderData = new DataTable();
                string strFieldNames = string.Empty;
                string strSectionName = string.Empty;
                string strFieldID = string.Empty;
                Query objQuery = new Query();

                //Get Header Field list
                objFldMgmt.GetFieldInfo(pstrTrialName, strHeaderSecID, pstrVersionID, ref dtblFieldList, pobjDBHelper);

                //Get Section name
                strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, strHeaderSecID, pstrVersionID);

                foreach (DataRow drow in dtblFieldList.Rows)
                {
                    strFieldNames += drow["FIELDNAME"].ToString() + ",";
                }
                strFieldNames = strFieldNames.TrimEnd(',');

                string strSQL = "SELECT " + strFieldNames + " FROM CRF_" + strSectionName + " WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND SECTIONID IN (0," + pstrSectionID + ")  AND VISITID IN (99," + pstrVisitID + ") ORDER BY VISITID ASC ";
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblHeaderData.Load(objIDReader);
                objIDReader.Close();

                if (dtblHeaderData.Rows.Count == 2)
                {
                    for (int iterCol = 0; iterCol < dtblHeaderData.Columns.Count; iterCol++)
                    {
                        if (dtblHeaderData.Rows[0][iterCol].ToString().Trim() != dtblHeaderData.Rows[1][iterCol].ToString().Trim())
                        {
                            strFieldID = dtblFieldList.Select(" FIELDNAME = '" + dtblHeaderData.Columns[iterCol].ColumnName + "'")[0]["FIELDID"].ToString();
                            objQuery.RaiseHeaderQuery(pstrTrialName, pstrLoginID, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, strFieldID,
                                                    dtblHeaderData.Rows[0][iterCol].ToString(), strSectionName, pobjDBHelper, pobjTrans);
                        }
                    }
                }
            }
            catch (Exception exCompareTrackSectionHeaders)
            {
                throw exCompareTrackSectionHeaders;
            }
        }

        public void GetPrevNextSubject(string pstrTrialName, string pstrLoginID, string pstrCurrCRFObjectID, string pstrPrevNext, ref string pstrCRFObjectID)
        {
            try
            {
                Site objSite = new Site();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                DataTable dtblUserSites = objSite.GetAllSites(pstrTrialName, pstrLoginID);
                string strSQL = string.Empty;

                strSQL = " SELECT * FROM " +
                         " (SELECT A.CRFOBJECTID FROM CRFDATA A, CTUSERSITE B WHERE  A.SITEID = B.SITEID AND B.LOGINID = '" + pstrLoginID + "' AND A.CRFOBJECTID {0} " + pstrCurrCRFObjectID +
                        " UNION " +
                        " SELECT A.CRFOBJECTID FROM CRFDATA A , CTUSERSITE B WHERE B.SITEID = -10000  AND B.LOGINID = '" + pstrLoginID + "'  AND A.CRFOBJECTID {0} " + pstrCurrCRFObjectID + ") FILTERLIST ORDER BY CRFOBJECTID {1}";


                if (pstrPrevNext == "P")
                    strSQL = string.Format(strSQL, "<", "DESC");
                else
                    strSQL = string.Format(strSQL, ">", "ASC");

                object objCRFObjectID = objDBHelper.ExecuteScalar(strSQL);
                pstrCRFObjectID = string.Empty;

                if (objCRFObjectID != null)
                    pstrCRFObjectID = objCRFObjectID.ToString();
            }
            catch (Exception ExGetPrevNextSubject)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrevNextSubject);
            }
        }

        public void IsSubjectAccessible(string pstrTrialName, string pstrLoginID, string pstrSubjectID, ref bool pblnSubjectAccessible, ref string pstrCRFObjectID)
        {

            try
            {
                pblnSubjectAccessible = false;
                Site objSite = new Site();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                DataTable dtblUserSites = objSite.GetAllSites(pstrTrialName, pstrLoginID);
                string strSQL = " SELECT CRFOBJECTID FROM " +
                                " (SELECT A.CRFOBJECTID FROM CRFDATA A, CTUSERSITE B WHERE  A.SITEID = B.SITEID AND B.LOGINID = '" + pstrLoginID + "' AND A.SUBJECTID = '" + pstrSubjectID + "' " +
                                " UNION " +
                                " SELECT A.CRFOBJECTID FROM CRFDATA A , CTUSERSITE B WHERE B.SITEID = -10000  AND B.LOGINID = '" + pstrLoginID + "'  AND A.SUBJECTID  = '" + pstrSubjectID + "') FILTERLIST ";

                object objCRFObjectID = objDBHelper.ExecuteScalar(strSQL);
                pstrCRFObjectID = string.Empty;

                if (objCRFObjectID != null)
                {
                    pblnSubjectAccessible = true;
                    pstrCRFObjectID = objCRFObjectID.ToString();
                }
            }
            catch (Exception ExGetPrevNextSubject)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPrevNextSubject);
            }
        }

        /*
 -------------------------------------------------------------------------------------------------------------------------------------------------
 Function Name : CreateAdjudicationInfo
 Description : To Create Adjudication Info
 Author : Prabhakaran.K
 Arguments : 
 Returns : 
 -------------------------------------------------------------------------------------------------------------------------------------------------
 */
        public bool CreateAdjudicationInfo(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID,
                                           string pstrSRETableName, string pstrMRETableName, DataTable pdtblSREFieldList, DataTable pdtblMREFieldList,
                                           DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = string.Empty;
                string strSRETableFirstPass = pstrSRETableName.Replace("_PASS", "");
                string strSRETableSecondPass = pstrSRETableName;
                string strHeaderTableFirstPass = string.Empty;
                string strHeaderTableSecondPass = string.Empty;
                DataTable dtblSREFirstPass = new DataTable();
                DataTable dtblSRESecondPass = new DataTable();
                DataTable dtblHeaderFieldList = new DataTable();
                ArrayList arrAdjList = new ArrayList();
                string strInsertQry = string.Empty;
                string strFieldID = string.Empty;
                IDataReader objIDReader = null;
                DBParameterCollection objDBParam = new DBParameterCollection();
                SectionManagement objSecMgmt = new SectionManagement();
                FieldManagement objFldMgmt = new FieldManagement();
                DerivedField objDerivedField = new DerivedField();
                bool blnAdjPresent = false;
                bool lblnIsDerivedField = false;
                int lintExecutedResult = 0;
                strSQL = "DELETE FROM CRFADJUDICATIONLOG WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                lintExecutedResult = pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                //Create Adjudication log for header
                strHeaderTableFirstPass = "CRF_" + objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pstrVersionID);
                objFldMgmt.GetFieldInfo(pstrTrialName, "0", pstrVersionID, ref dtblHeaderFieldList, pobjDBHelper);

                strHeaderTableSecondPass = strHeaderTableFirstPass + "_PASS";
                strSQL = "SELECT * FROM " + strHeaderTableFirstPass + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                dtblSREFirstPass = pobjDBHelper.FillDataTable(strSQL);

                strSQL = "SELECT * FROM " + strHeaderTableSecondPass + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblSRESecondPass.Load(objIDReader);
                objIDReader.Close();

                foreach (DataColumn dcFirst in dtblSREFirstPass.Columns)
                {
                    if (dtblSREFirstPass.Rows[0][dcFirst.ColumnName].ToString() != dtblSRESecondPass.Rows[0][dcFirst.ColumnName].ToString())
                    {
                        DataRow[] drowcoll = dtblHeaderFieldList.Select(" FIELDNAME='" + dcFirst.ColumnName + "'");
                        if (drowcoll.Length > 0)
                            strFieldID = drowcoll[0]["FIELDID"].ToString();
                        else
                            continue;

                        strInsertQry = " INSERT INTO CRFADJUDICATIONLOG (CRFOBJECTID,VISITID,SECTIONID,FIRSTENTRY,SECONDENTRY,RESOLVESTATUS,FIELDID,ISHEADERENTRY) " +
                                       " VALUES " +
                                       " ('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + dtblSREFirstPass.Rows[0][dcFirst.ColumnName].ToString() + "'," +
                                       " '" + dtblSRESecondPass.Rows[0][dcFirst.ColumnName].ToString() + "', 'N'," +
                                       " '" + strFieldID + "','0')";
                        arrAdjList.Add(strInsertQry);
                    }
                }

                //Create Adjudication log for SRE
                dtblSREFirstPass = null;
                dtblSRESecondPass = null;
                dtblSREFirstPass = new DataTable();
                dtblSRESecondPass = new DataTable();
                strSQL = "SELECT * FROM " + strSRETableFirstPass + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'";
                objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblSREFirstPass.Load(objIDReader);
                objIDReader.Close();
                objIDReader.Dispose();

                strSQL = "SELECT * FROM " + strSRETableSecondPass + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'";
                objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblSRESecondPass.Load(objIDReader);
                objIDReader.Close();

                foreach (DataColumn dcFirst in dtblSREFirstPass.Columns)
                {
                    if (dtblSREFirstPass.Rows[0][dcFirst.ColumnName].ToString() != dtblSRESecondPass.Rows[0][dcFirst.ColumnName].ToString())
                    {
                        DataRow[] drowcoll = pdtblSREFieldList.Select(" FIELDNAME='" + dcFirst.ColumnName + "'");
                        if (drowcoll.Length > 0)
                            strFieldID = drowcoll[0]["FIELDID"].ToString();
                        else
                            continue;
                        string lstrFirstPassEntry = string.Empty;
                        string lstrSecondPassEntry = string.Empty;
                        if (!string.IsNullOrEmpty(Convert.ToString(dtblSREFirstPass.Rows[0][dcFirst.ColumnName])))
                            lstrFirstPassEntry = Convert.ToString(dtblSREFirstPass.Rows[0][dcFirst.ColumnName]);
                        else
                        {
                            strSQL = string.Empty;
                            strSQL = "SELECT MISSINGVALUE FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + strFieldID + "' AND ROW_ID=0";
                            lstrFirstPassEntry = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                        }
                        if (!string.IsNullOrEmpty(Convert.ToString(dtblSRESecondPass.Rows[0][dcFirst.ColumnName])))
                            lstrSecondPassEntry = Convert.ToString(dtblSRESecondPass.Rows[0][dcFirst.ColumnName]);
                        else
                        {
                            strSQL = string.Empty;
                            strSQL = "SELECT MISSINGVALUE FROM CRFMISSINGFIELDS_PASS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND FIELDID='" + strFieldID + "' AND ROW_ID=0";
                            lstrSecondPassEntry = Convert.ToString(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                        }
                        lblnIsDerivedField = objDerivedField.IsDerivedField(pstrTrialName, strFieldID, pstrSectionID, 0, pstrVersionID, pobjDBHelper, pobjTrans);
                        if (!lblnIsDerivedField)
                        {
                            strInsertQry = " INSERT INTO CRFADJUDICATIONLOG (CRFOBJECTID,VISITID,SECTIONID,FIRSTENTRY,SECONDENTRY,RESOLVESTATUS,FIELDID,ISHEADERENTRY) " +
                                           " VALUES " +
                                           " ('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + lstrFirstPassEntry + "'," +
                                           " '" + lstrSecondPassEntry + "', 'N'," +
                                           " '" + strFieldID + "','0')";
                            arrAdjList.Add(strInsertQry);
                        }
                    }
                }


                //Create Adjudication log for MissingData 
                dtblSREFirstPass = null;
                dtblSRESecondPass = null;
                dtblSREFirstPass = new DataTable();
                dtblSRESecondPass = new DataTable();
                strSQL = "SELECT * FROM  CRFMISSINGFIELDS WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblSREFirstPass.Load(objIDReader);
                objIDReader.Close();
                objIDReader.Dispose();


                strSQL = "SELECT * FROM CRFMISSINGFIELDS_PASS WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblSRESecondPass.Load(objIDReader);
                objIDReader.Close();

                int lintMaxRowCount = 0;
                string lstrFirstPassValue = string.Empty;
                string lstrSecondPassValue = string.Empty;
                string lstrSelectedFieldID = string.Empty;
                string lstrSelectedRowID = string.Empty;
                bool lblnCreateEntry = false;
                if (dtblSREFirstPass.Rows.Count >= dtblSRESecondPass.Rows.Count)
                {
                    lintMaxRowCount = dtblSREFirstPass.Rows.Count;
                }
                else
                {
                    lintMaxRowCount = dtblSRESecondPass.Rows.Count;
                }

                //foreach (DataColumn dcFirst in dtblSREFirstPass.Columns)
                //{
                //    for (int iter = 0; iter < lintMaxRowCount; iter++)
                //    {
                //        lblnCreateEntry = false;
                //        if (dcFirst.ColumnName == "MISSINGVALUE")
                //        {

                //            if (iter > (dtblSREFirstPass.Rows.Count - 1))
                //            {
                //                if (dtblSREFirstPass.Rows.Count >= iter + 1)
                //                {
                //                    lstrFirstPassValue = string.Empty;
                //                    lstrSecondPassValue = dtblSREFirstPass.Rows[iter][dcFirst.ColumnName].ToString();
                //                    lstrSelectedFieldID = dtblSRESecondPass.Rows[iter]["FIELDID"].ToString();
                //                    lblnCreateEntry = true;
                //                }
                //            }
                //            else if (iter > (dtblSRESecondPass.Rows.Count - 1))
                //            {
                //                lstrFirstPassValue = dtblSREFirstPass.Rows[iter][dcFirst.ColumnName].ToString();
                //                lstrSecondPassValue = string.Empty;
                //                lstrSelectedFieldID = dtblSREFirstPass.Rows[iter]["FIELDID"].ToString();
                //                lblnCreateEntry = true;
                //            }
                //            else
                //            {
                //                if (dtblSREFirstPass.Rows[iter][dcFirst.ColumnName].ToString() != dtblSRESecondPass.Rows[iter][dcFirst.ColumnName].ToString())
                //                {
                //                    lstrFirstPassValue = dtblSREFirstPass.Rows[iter][dcFirst.ColumnName].ToString();
                //                    lstrSecondPassValue = dtblSRESecondPass.Rows[iter][dcFirst.ColumnName].ToString();
                //                    lstrSelectedFieldID = dtblSRESecondPass.Rows[iter]["FIELDID"].ToString();
                //                    lblnCreateEntry = true;
                //                }
                //            }
                //        }

                //        if (lblnCreateEntry)
                //        {
                //            strInsertQry = " INSERT INTO CRFADJUDICATIONLOG (CRFOBJECTID,VISITID,SECTIONID,FIRSTENTRY,SECONDENTRY,RESOLVESTATUS,FIELDID,ISHEADERENTRY) " +
                //                           " VALUES " +
                //                           " ('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + lstrFirstPassValue + "'," +
                //                           " '" + lstrSecondPassValue + "', 'N'," +
                //                           " '" + lstrSelectedFieldID + "','0')";
                //            arrAdjList.Add(strInsertQry);
                //        }
                //    }
                //}

                //Create Adjudication log for MRE
                if (!pstrMRETableName.Trim().Equals(""))
                {
                    DataTable dtblMREFirstPass = new DataTable();
                    DataTable dtblMRESecondPass = new DataTable();
                    string strMRETableFirstPass = pstrMRETableName.Replace("_PASS", "");
                    string strMRETableSecondPass = pstrMRETableName;
                    lstrFirstPassValue = string.Empty;
                    lstrSecondPassValue = string.Empty;
                    lstrSelectedFieldID = string.Empty;
                    lstrSelectedRowID = string.Empty;

                    strSQL = "SELECT * FROM " + strMRETableFirstPass + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'";
                    objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                    dtblMREFirstPass.Load(objIDReader);
                    objIDReader.Close();
                    objIDReader.Dispose();

                    strSQL = "SELECT * FROM " + strMRETableSecondPass + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'";
                    objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                    dtblMRESecondPass.Load(objIDReader);
                    objIDReader.Close();

                    if (dtblMREFirstPass.Rows.Count >= dtblMRESecondPass.Rows.Count)
                    {
                        lintMaxRowCount = dtblMREFirstPass.Rows.Count;
                    }
                    else
                    {
                        lintMaxRowCount = dtblMRESecondPass.Rows.Count;
                    }

                    foreach (DataColumn dcFirst in dtblMREFirstPass.Columns)
                    {
                        for (int iter = 0; iter < lintMaxRowCount; iter++)
                        {
                            lblnCreateEntry = false;
                            DataRow[] drowcoll = pdtblMREFieldList.Select(" COLUMNNAME='" + dcFirst.ColumnName + "'");
                            if (drowcoll.Length > 0)
                                strFieldID = drowcoll[0]["COLUMNID"].ToString();
                            else
                                continue;

                            if (iter > (dtblMREFirstPass.Rows.Count - 1))
                            {
                                lstrFirstPassValue = string.Empty;
                                lstrSecondPassValue = dtblMRESecondPass.Rows[iter][dcFirst.ColumnName].ToString();
                                lstrSelectedRowID = dtblMRESecondPass.Rows[iter]["ROW_ID"].ToString();
                                lblnCreateEntry = true;
                            }
                            else if (iter > (dtblMRESecondPass.Rows.Count - 1))
                            {
                                lstrFirstPassValue = dtblMREFirstPass.Rows[iter][dcFirst.ColumnName].ToString();
                                lstrSecondPassValue = string.Empty;
                                lstrSelectedRowID = dtblMREFirstPass.Rows[iter]["ROW_ID"].ToString();
                                lblnCreateEntry = true;
                            }
                            else
                            {
                                if (dtblMREFirstPass.Rows[iter][dcFirst.ColumnName].ToString() != dtblMRESecondPass.Rows[iter][dcFirst.ColumnName].ToString())
                                {
                                    lstrFirstPassValue = dtblMREFirstPass.Rows[iter][dcFirst.ColumnName].ToString();
                                    lstrSecondPassValue = dtblMRESecondPass.Rows[iter][dcFirst.ColumnName].ToString();
                                    lstrSelectedRowID = dtblMRESecondPass.Rows[iter]["ROW_ID"].ToString();
                                    lblnCreateEntry = true;
                                }
                            }
                            if (lblnCreateEntry)
                            {
                                lblnIsDerivedField = objDerivedField.IsDerivedField(pstrTrialName, strFieldID, pstrSectionID, Convert.ToInt32(lstrSelectedRowID), pstrVersionID, pobjDBHelper, pobjTrans);
                                if (!lblnIsDerivedField)
                                {
                                    strInsertQry = " INSERT INTO CRFMREADJUDICATIONLOG (CRFOBJECTID,VISITID,SECTIONID,FIRSTENTRY,SECONDENTRY,RESOLVESTATUS,FIELDID,ROW_ID) " +
                                                   " VALUES " +
                                                   " ('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + lstrFirstPassValue + "'," +
                                                   " '" + lstrSecondPassValue + "', 'N'," +
                                                   " '" + strFieldID + "'," + lstrSelectedRowID + ")";
                                    arrAdjList.Add(strInsertQry);
                                }
                            }
                        }
                    }

                }

                if (arrAdjList.Count > 0)
                    blnAdjPresent = true;

                for (int iter = 0; iter < arrAdjList.Count; iter++)
                {
                    pobjDBHelper.ExecuteNonQuery(arrAdjList[iter].ToString(), pobjTrans);
                }
                return blnAdjPresent;
            }
            catch (Exception exCreateAdjudicationInfo)
            {
                throw exCreateAdjudicationInfo;
            }
        }

        public void AddRowAfterSubmit(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID,
                                      string pstrVisitID, string pstrSectionID, string pstrVersionID, string strDeviceType,
                                      string pstrMRTableName, string pstrQryDescription)
        {
            string strSQL = string.Empty;
            IDbTransaction objTrans = null;
            string strFieldIDs = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                FieldManagement objFldMgmt = new FieldManagement();
                DataTable dtblFieldList = new DataTable();
                objFldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtblFieldList);
                foreach (DataRow drow in dtblFieldList.Rows)
                {
                    strFieldIDs += drow["COLUMNID"].ToString() + ",";
                }
                strFieldIDs = strFieldIDs.TrimEnd(',');

                IDbConnection objConn = objDBHelper.GetConnObject();
                Query objQuery = new Query();
                objTrans = objConn.BeginTransaction();

                strSQL = " SELECT MAX(ROW_ID) FROM " + pstrMRTableName + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND " +
                         " VISITID = '" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "'";
                string strNextRowID = objDBHelper.ExecuteScalar(strSQL, objTrans).ToString();
                if (strNextRowID != string.Empty)
                {
                    //Insert new row
                    strNextRowID = (Convert.ToInt32(strNextRowID) + 1).ToString();
                    strSQL = "INSERT INTO " + pstrMRTableName + " (CRFOBJECTID,VISITID,SECTIONID, DELETED,ROW_ID) VALUES ( " +
                         "'" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','N','" + strNextRowID + "')";

                    objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                    //Raise query needs to be added here
                    objQuery.RaiseManualQuery(pstrTrialName, pstrLoginID, "", pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, strFieldIDs, string.Empty,
                                             pstrQryDescription, strNextRowID, string.Empty, objDBHelper, objTrans);

                    //Create audit entry
                    CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, strNextRowID,
                                    pstrVersionID, pstrLoginID, "A", strDeviceType, string.Empty, string.Empty, "RES_AUDITDESC_ADDROWAFTER",
                                    string.Empty, objDBHelper, objTrans);
                }
                objTrans.Commit();
            }
            catch (Exception ExAddRowAfterSubmit)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExAddRowAfterSubmit);
            }
        }

        private void SetSREPrivileges(DataTable pdtblPrivileges, XmlNode pxmlNode)
        {
            try
            {
                if (pdtblPrivileges.Rows.Count > 0)
                {
                    foreach (DataRow drow in pdtblPrivileges.Rows)
                    {
                        if (drow["PERMISSION"].ToString() == "1")
                            continue;

                        switch (drow["PRIVILEGEID"].ToString())
                        {
                            case "2001": //Raise queries.  
                                pxmlNode.SelectSingleNode("raise_query/value").InnerText = "NA";
                                break;
                            //case "2102": //View Monitor notes
                            //    pxmlNode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                            //    break;
                            case "2104": //Add Notes
                                pxmlNode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                                pxmlNode.SelectSingleNode("notes/value").InnerText = "NA";
                                break;
                            case "2105": //Add Attachements
                                pxmlNode.SelectSingleNode("attachments/value").InnerText = "NA";
                                break;
                            case "2108": //Change data without a query.  
                                pxmlNode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                break;
                            case "2112": //Lock/Unlock Subject data.  
                                pxmlNode.SelectSingleNode("lock_status/value").InnerText = "NA";
                                break;
                            case "2123": //Lock/Unlock Subject data.  
                                pxmlNode.SelectSingleNode("freeze_status/value").InnerText = "NA";
                                break;
                            case "2113": //Monitor/Un-Monitor Sections and Fields
                                pxmlNode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                                break;
                            case "2200": //Allow Global Update of fields.  
                                pxmlNode.SelectSingleNode("global_update/value").InnerText = "NA";
                                break;
                            case "2201": //Disable Audit Trial for fields.  
                                pxmlNode.SelectSingleNode("Audit_status/value").InnerText = "NA";
                                break;
                        }
                    }
                }
            }
            catch (Exception exSetSREPrivileges)
            {
                throw exSetSREPrivileges;
            }
        }

        private void SetMREPrivileges(DataTable pdtblPrivileges, XmlNode pxmlNode)
        {
            try
            {
                if (pdtblPrivileges.Rows.Count > 0)
                {
                    foreach (DataRow drow in pdtblPrivileges.Rows)
                    {
                        if (drow["PERMISSION"].ToString() == "1")
                            continue;

                        switch (drow["PRIVILEGEID"].ToString())
                        {
                            case "2001": //Raise queries.  
                                pxmlNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                                break;
                            //case "2102": //View Monitor notes
                            //    pxmlNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                            //    break;
                            case "2104": //Add Notes
                                pxmlNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                                pxmlNode.SelectSingleNode("mr_Notes").InnerText = "0";
                                break;
                            case "2105": //Add Attachements
                                pxmlNode.SelectSingleNode("mr_attachments").InnerText = "0";
                                break;
                            case "2108": //Change data without a query.  
                                pxmlNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                                if (pxmlNode.SelectSingleNode("row/mr_FldStatus") != null)
                                    pxmlNode.SelectSingleNode("row/mr_FldStatus").InnerText = "0";
                                if (pxmlNode.SelectSingleNode("row/column/mr_FldStatus") != null)
                                    if (pxmlNode.SelectNodes("row/column/mr_FldStatus").Count > 0)
                                    {
                                        for (int i = 0; i < pxmlNode.SelectNodes("row/column/mr_FldStatus").Count; i++)
                                        {
                                            pxmlNode.SelectNodes("row/column/mr_FldStatus")[i].InnerText = "0";
                                        }
                                    }
                                break;
                            case "2112": //Lock/Unlock Subject data.  
                                pxmlNode.SelectSingleNode("mr_FldlockUnlock").InnerText = "0";
                                break;
                            case "2113": //Monitor/Un-Monitor Sections and Fields
                                pxmlNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                                break;
                            case "2200": //Allow Global Update of fields.  
                                //pxmlNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                                pxmlNode.SelectSingleNode("mr_FldGlobalUpdate").InnerText = "0";
                                break;
                            case "2201": //Disable Audit Trial for fields.  
                                pxmlNode.SelectSingleNode("mr_Audit").InnerText = "0";
                                break;
                        }
                    }
                }
            }
            catch (Exception exSetMREPrivileges)
            {
                throw exSetMREPrivileges;
            }
        }

        private void BindSREXSLContainer(string pstrTrialName, Xml pxslContainer, string pstrSectionName, string pstrCRFObjectID, string pstrVisitID,
                                      string pstrSectionID, string pstrVersionID, string pstrDataFilesPath, bool pblnHeader, bool pblnShowSecondPass,
                                      bool pblnWithData, string pstrSiteType, string pstrDelView, DataTable pdtblPrivileges, string pstrSectionStatus)
        {
            string strSRETableName = string.Empty;
            string strHeaderTableName = string.Empty;
            string strFieldValue = string.Empty;
            string strFinalQueryStatus = string.Empty;
            string strFieldID = string.Empty;
            string strStatus = string.Empty;
            string strFldStatus = string.Empty;
            string strXmlModeFilter = string.Empty;
            string strDataFilesPath = string.Empty;
            try
            {
                XmlDocument objXmlDoc = new XmlDocument();
                MemoryStream objStream = new MemoryStream();
                GETSREXMLContent(pstrTrialName, ref objXmlDoc, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrDataFilesPath, pblnHeader,
                    pblnShowSecondPass, pblnWithData, pstrSiteType, pstrDelView, pdtblPrivileges, pstrSectionStatus);
                objXmlDoc.Save(objStream);
                objStream.Position = 0;
                XmlTextReader xTextRead = new XmlTextReader(objStream);
                xTextRead.XmlResolver = null;

                XPathDocument oXPathDocument = new XPathDocument(xTextRead);

                pxslContainer.XPathNavigator = objXmlDoc.CreateNavigator();
                pxslContainer.DataBind();
                pxslContainer.Dispose();
                objXmlDoc = null;
                objStream.Close();
                objStream.Dispose();
                xTextRead.Close();
            }
            catch (Exception exBindXSLContainer)
            {
                AccLogHandler.LogException(pstrTrialName, exBindXSLContainer);
            }
        }


        public void BindSREXSLContainer(string pstrTrialName, ref string pstrOutputHTML, string pstrSectionName, string pstrCRFObjectID, string pstrVisitID,
                                      string pstrSectionID, string pstrVersionID, string pstrDataFilesPath, bool pblnHeader, bool pblnShowSecondPass,
                                      bool pblnWithData, string pstrSiteType, string pstrDelView, DataTable pdtblPrivileges, string pstrSectionStatus)
        {
            string strSRETableName = string.Empty;
            string strHeaderTableName = string.Empty;
            string strFieldValue = string.Empty;
            string strFinalQueryStatus = string.Empty;
            string strFieldID = string.Empty;
            string strStatus = string.Empty;
            string strFldStatus = string.Empty;
            string strXmlModeFilter = string.Empty;
            string strDataFilesPath = string.Empty;
            try
            {
                XmlDocument objXmlDoc = new XmlDocument();
                MemoryStream objStream = new MemoryStream();
                GETSREXMLContent(pstrTrialName, ref objXmlDoc, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrDataFilesPath, pblnHeader,
                    pblnShowSecondPass, pblnWithData, pstrSiteType, pstrDelView, pdtblPrivileges, pstrSectionStatus);
                objXmlDoc.Save(objStream);
                objStream.Position = 0;
                StringWriter writer = new StringWriter();
                XslCompiledTransform transform = new XslCompiledTransform();
                string strXSLPath = pstrDataFilesPath + pstrSectionName + pstrVersionID + ".xsl";
                transform.Load(strXSLPath);
                transform.Transform(objXmlDoc, null, writer);
                pstrOutputHTML = writer.ToString();
                writer.Flush();
                writer.Close();
                objXmlDoc = null;
                objStream.Close();
                objStream.Dispose();
            }
            catch (Exception exBindXSLContainer)
            {
                AccLogHandler.LogException(pstrTrialName, exBindXSLContainer);
            }
        }

        private void GETSREXMLContent(string pstrTrialName, ref XmlDocument objXmlDoc, string pstrSectionName, string pstrCRFObjectID, string pstrVisitID,
                                 string pstrSectionID, string pstrVersionID, string pstrDataFilesPath, bool pblnHeader, bool pblnShowSecondPass,
                                 bool pblnWithData, string pstrSiteType, string pstrDelView, DataTable pdtblPrivileges, string pstrSectionStatus)
        {
            string strSRETableName = string.Empty;
            string strHeaderTableName = string.Empty;
            string strFieldValue = string.Empty;
            string strFinalQueryStatus = string.Empty;
            string strSectionMonitorStatus = string.Empty;
            string strMonitorStatus = string.Empty;
            string strSubjectEsigStatus = string.Empty;
            string strFieldID = string.Empty;
            string strStatus = string.Empty;
            string strFldStatus = string.Empty;
            string strXmlModeFilter = string.Empty;
            string strDataFilesPath = string.Empty;
            string lstrSubjectStatus = string.Empty;
            try
            {
                DBHelper objDBhelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                DataTable dtblSectionDT = new DataTable();
                DataTable dtblMissing = new DataTable();
                SectionManagement objSecMgmt = new SectionManagement();
                FieldManagement objFldMgmt = new FieldManagement();
                Subject objSubject = new Subject();
                Query objQry = new Query();
                DataTable dtblQueryTable = new DataTable();
                DataTable dtblNotesTable = new DataTable();
                DataTable dtblAttachTable = new DataTable();
                DataTable dtblFieldStatus = new DataTable();
                DataTable dtblLockStatus = new DataTable();
                DataTable dtblFreezeStatus = new DataTable();
                DataTable dtblMonitorStatus = new DataTable();

                bool lblnImageField = false;
                string lstrImageFieldIDs = string.Empty;
                int intESignCount = 0;
                objXmlDoc.XmlResolver = null;
                string strPassStatus = string.Empty;
                strSRETableName = "CRF_" + pstrSectionName;
                if (pstrDelView == "Y")
                {
                    strSRETableName += "_DELETE";
                }
                else
                {
                    if (pblnShowSecondPass)
                        strSRETableName += "_PASS";
                }
                if (pblnWithData)
                {
                    if (pblnHeader == true)
                    {
                        strHeaderTableName = strSRETableName;
                        //Getting Header table data
                        string strLoginID = System.Web.HttpContext.Current.Session["LoginID"].ToString();
                        objSecMgmt.GetSREHeaderData(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strHeaderTableName, strLoginID, ref dtblSectionDT, ref dtblMissing);
                    }
                    else
                    {
                        //Getting Section table data
                        objSecMgmt.GetSREData(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strSRETableName, ref dtblSectionDT, ref dtblMissing);
                    }
                    //Getting section query details
                    strFinalQueryStatus = objQry.GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBhelper);

                    objQry.GetQueriesForSectionID(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblQueryTable, pblnHeader);

                    //Getting section field status, monitor, lock , notes & attachment details

                    objFldMgmt.GetFieldInfoForTransformSRE(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblFieldStatus, ref dtblLockStatus, ref dtblFreezeStatus,
                                                           ref dtblMonitorStatus, ref dtblNotesTable, ref dtblAttachTable, ref intESignCount, objDBhelper);
                    //Getting Section level Monitor Status

                    objSubject.GetMonitorStatus("SECTION", pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, strFieldID, "", ref strSectionMonitorStatus, ref strMonitorStatus);

                    //Getting Subject Esig Status 
                    strSubjectEsigStatus = objSubject.GetSubjectEsigStatus(pstrTrialName, pstrCRFObjectID);
                    //Getting Subject Status 
                    lstrSubjectStatus = objSubject.GetSubjectStatus(pstrTrialName, pstrCRFObjectID);

                }
                objXmlDoc.Load(pstrDataFilesPath + pstrSectionName + pstrVersionID + ".xml");
                strXmlModeFilter = "section/field";
                if (strSelectedFieldIDs != string.Empty)
                {
                    objXmlDoc.SelectSingleNode("section/application/showallfields").InnerText = "N";
                    string[] strarrFields = strSelectedFieldIDs.Split(',');
                    for (int lintarrLoop = 0; lintarrLoop < strarrFields.Length; lintarrLoop++)
                    {
                        if (lintarrLoop == 0)
                            strXmlModeFilter = strXmlModeFilter + "[field_id=" + strarrFields[0].ToString() + "";
                        else
                            strXmlModeFilter = strXmlModeFilter + " or field_id=" + strarrFields[lintarrLoop].ToString() + "";
                    }
                    strXmlModeFilter = strXmlModeFilter + "]";
                }
                XmlNodeList xmlnodelist = objXmlDoc.SelectNodes(strXmlModeFilter);
                //Set icons based on sectionstatus
                if (pstrSectionStatus == SectionStatus.Incomplete.ToString() || pstrSectionStatus == SectionStatus.Deleted.ToString())
                    objXmlDoc.SelectSingleNode("section/showproperty").InnerText = "0";
                else
                    objXmlDoc.SelectSingleNode("section/showproperty").InnerText = "1";

                if (pstrSectionStatus == SectionStatus.Deleted.ToString())
                {
                    objXmlDoc.SelectSingleNode("section/showproperty").InnerText = "1";
                    objFldMgmt.GetFieldInfoForTransformSRE(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblFieldStatus, ref dtblLockStatus, ref dtblFreezeStatus,
                                                           ref dtblMonitorStatus, ref dtblNotesTable, ref dtblAttachTable, ref intESignCount, objDBhelper);

                    //Getting Subject Esig Status 
                    strSubjectEsigStatus = objSubject.GetSubjectEsigStatus(pstrTrialName, pstrCRFObjectID);

                }
                if (strCallFrom == "EPRO")
                {
                    objXmlDoc.SelectSingleNode("section/application/name").InnerText = "EPRO";
                }
                if (strCallFrom == "CRFPRINT")
                {
                    objXmlDoc.SelectSingleNode("section/application/page").InnerText = "P";
                    objXmlDoc.SelectSingleNode("section/application/fieldInfo").InnerText = strFieldInfo;
                    objXmlDoc.SelectSingleNode("section/application/fieldcontroltype").InnerText = strFieldTypeandMaxLen;
                    objXmlDoc.SelectSingleNode("section/application/fieldcodelist").InnerText = strFieldCodeList;
                }
                else
                    objXmlDoc.SelectSingleNode("section/application/page").InnerText = "C";
                foreach (XmlNode xmlnode in xmlnodelist)
                {
                    //Set Query to null
                    xmlnode.SelectSingleNode("query_status/value").InnerText = "N";
                    lblnImageField = false;
                    //Setting Image Map path
                    XmlNode objTempNode = xmlnode.SelectSingleNode("FieldImagePath");
                    if (objTempNode != null)
                    {
                        if (objTempNode.InnerText.Trim().Equals("Y"))
                        {
                            string strHost = System.Web.HttpContext.Current.Request.Url.Host;
                            if (strCallFrom != "CRFPRINT")
                                objTempNode.InnerText = "http://" + strHost + "/DataFiles/" + pstrTrialName + "/DeployedForms/images/";
                            lblnImageField = true;
                        }
                    }

                    if (dtblSectionDT.Rows.Count > 0)
                    {
                        XmlNode xnFldVal = xmlnode.SelectSingleNode("field_value");
                        XmlNode xnFldType = xmlnode.SelectSingleNode("ControlType");
                        strFieldID = xmlnode.SelectSingleNode("field_id").InnerText;

                        //Setting Privileges
                        SetSREPrivileges(pdtblPrivileges, xmlnode);

                        //Getting Field Status
                        strStatus = xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText;
                        if (strStatus != "NA")
                        {
                            DataRow[] drowColl = dtblFieldStatus.Select(" FIELDID = '" + strFieldID + "' AND STATUS = 'C' ");
                            if (drowColl.Length > 0)
                                strFldStatus = "Y";
                            else
                            {
                                strFldStatus = "N";
                            }
                            xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = strFldStatus;
                        }

                        xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = strStatus;

                        //Setting Query Status
                        strStatus = xmlnode.SelectSingleNode("query_status/value").InnerText;
                        lstrImageFieldIDs = string.Empty;
                        if (strStatus != "NA")
                        {
                            if (lblnImageField)
                            {
                                DataTable ldtblField = new DataTable();
                                objFldMgmt.GetImageFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref ldtblField);
                                for (int lintImgLoop = 0; lintImgLoop < ldtblField.Rows.Count; lintImgLoop++)
                                    lstrImageFieldIDs = lstrImageFieldIDs + Convert.ToString(ldtblField.Rows[lintImgLoop]["FIELDID"]) + ",";
                                lstrImageFieldIDs = lstrImageFieldIDs.Trim(',');
                            }
                            DataRow[] drowColl = null;
                            if (lstrImageFieldIDs == string.Empty)
                                drowColl = dtblQueryTable.Select(" FIELDID = '" + strFieldID + "' AND STATUS <> '" + strFinalQueryStatus + "'", "STATUSID ASC");
                            else
                                drowColl = dtblQueryTable.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND STATUS <> '" + strFinalQueryStatus + "'", "STATUSID ASC");
                            if (drowColl.Length > 0)
                            {
                                strStatus = drowColl[0]["STATUS"].ToString();
                                if (strStatus == "F")
                                {
                                    DataRow[] drowCollTemp = null;
                                    if (lstrImageFieldIDs == string.Empty)
                                        drowCollTemp = dtblQueryTable.Select(" FIELDID = '" + strFieldID + "' AND STATUS NOT IN ('F')", "STATUSID ASC");
                                    else
                                        drowCollTemp = dtblQueryTable.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND STATUS NOT IN ('F')", "STATUSID ASC");
                                    if (drowCollTemp.Length > 0)
                                    {
                                        strStatus = drowCollTemp[0]["STATUS"].ToString();
                                    }
                                }
                                if (strStatus == "P" || strStatus == "A")
                                {
                                    //xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                }
                            }
                            else
                            {
                                if (lstrImageFieldIDs == string.Empty)
                                    drowColl = dtblQueryTable.Select(" FIELDID = '" + strFieldID + "' AND STATUS = '" + strFinalQueryStatus + "'", "STATUSID ASC");
                                else
                                    drowColl = dtblQueryTable.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND STATUS = '" + strFinalQueryStatus + "'", "STATUSID ASC");
                                if (drowColl.Length > 0)
                                {
                                    strStatus = drowColl[0]["STATUS"].ToString();
                                    if (strStatus == "P" || strStatus == "A")
                                    {
                                        xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                    }
                                }
                                else
                                {
                                    if (strFldStatus.Equals("Y"))
                                        strStatus = "C";
                                    else
                                        strStatus = "N";
                                }
                            }
                        }
                        xmlnode.SelectSingleNode("query_status/value").InnerText = strStatus;


                        //Setting Notes status
                        strStatus = xmlnode.SelectSingleNode("notes/value").InnerText;
                        if (strStatus != "NA")
                        {
                            DataRow[] drowColl = null;
                            if (lstrImageFieldIDs == string.Empty)
                                drowColl = dtblNotesTable.Select(" FIELDID = '" + strFieldID + "' AND NOTESCOUNT > 0");
                            else
                                drowColl = dtblNotesTable.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND NOTESCOUNT > 0");
                            if (drowColl.Length > 0)
                                strStatus = "Y";
                            else
                                strStatus = "N";
                        }
                        xmlnode.SelectSingleNode("notes/value").InnerText = strStatus;


                        //Setting Attachment status
                        strStatus = xmlnode.SelectSingleNode("attachments/value").InnerText;
                        if (strStatus != "NA")
                        {
                            DataRow[] drowColl = null;
                            if (lstrImageFieldIDs == string.Empty)
                                drowColl = dtblAttachTable.Select(" FIELDID = '" + strFieldID + "' AND ATTACHCOUNT > 0");
                            else
                                drowColl = dtblAttachTable.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND ATTACHCOUNT > 0");
                            if (drowColl.Length > 0)
                                strStatus = "Y";
                            else
                                strStatus = "N";
                        }
                        xmlnode.SelectSingleNode("attachments/value").InnerText = strStatus;


                        //Setting Lock Status
                        if (intESignCount == 0)
                        {
                            strStatus = xmlnode.SelectSingleNode("lock_status/value").InnerText;
                            if (strStatus != "NA")
                            {
                                DataRow[] drowColl = null;
                                if (lstrImageFieldIDs == string.Empty)
                                    drowColl = dtblLockStatus.Select(" FIELDID = '" + strFieldID + "' AND LOCKSTATUS = 'L' ");
                                else
                                    drowColl = dtblLockStatus.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND LOCKSTATUS = 'L' ");
                                if (drowColl.Length > 0)
                                {
                                    xmlnode.SelectSingleNode("missing_data/applicable").InnerText = "NA";
                                    xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                                    xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                    xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                                    xmlnode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                                    //xmlnode.SelectSingleNode("notes/value").InnerText = "NA";
                                    //xmlnode.SelectSingleNode("attachments/value").InnerText = "NA";
                                    xmlnode.SelectSingleNode("freeze_status/value").InnerText = "NA";
                                    strStatus = "Y";
                                }
                                else
                                    strStatus = "N";
                            }
                            xmlnode.SelectSingleNode("lock_status/value").InnerText = strStatus;
                        }
                        else
                        {
                            xmlnode.SelectSingleNode("lock_status/value").InnerText = "NA";
                        }

                        //Setting Freeze Status
                        if (intESignCount == 0)
                        {
                            strStatus = xmlnode.SelectSingleNode("freeze_status/value").InnerText;
                            if (strStatus != "NA")
                            {
                                DataRow[] drowColl = null;
                                if (lstrImageFieldIDs == string.Empty)
                                    drowColl = dtblFreezeStatus.Select(" FIELDID = '" + strFieldID + "' AND FREEZESTATUS = 'Z' ");
                                else
                                    drowColl = dtblFreezeStatus.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND FREEZESTATUS = 'Z' ");
                                if (drowColl.Length > 0)
                                {
                                    xmlnode.SelectSingleNode("missing_data/applicable").InnerText = "NA";
                                    xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                                    xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                    xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                                    //xmlnode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                                    //xmlnode.SelectSingleNode("notes/value").InnerText = "NA";
                                    //xmlnode.SelectSingleNode("attachments/value").InnerText = "NA";
                                    strStatus = "Y";
                                }
                                else
                                    strStatus = "N";
                            }
                            xmlnode.SelectSingleNode("freeze_status/value").InnerText = strStatus;
                        }
                        else
                        {
                            xmlnode.SelectSingleNode("freeze_status/value").InnerText = "NA";
                        }


                        //Setting Monitor Status
                        strStatus = xmlnode.SelectSingleNode("monitor_status/value").InnerText;
                        if (strStatus != "NA")
                        {
                            DataRow[] drowColl = null;
                            if (lstrImageFieldIDs == string.Empty)
                                drowColl = dtblMonitorStatus.Select(" FIELDID = '" + strFieldID + "' AND MONITORSTATUS = 'M' ");
                            else
                                drowColl = dtblMonitorStatus.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND MONITORSTATUS = 'M' ");
                            if (drowColl.Length > 0)
                            {
                                strStatus = "Y";
                                //xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                                xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                                xmlnode.SelectSingleNode("missing_data/applicable").InnerText = "NA";
                            }
                            else
                                strStatus = "N";
                        }
                        xmlnode.SelectSingleNode("monitor_status/value").InnerText = strStatus;

                        //Setting Section Level Monitor Status
                        if (strSectionMonitorStatus == "M")
                        {
                            strStatus = "Y";
                            //xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                            xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                            xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                            xmlnode.SelectSingleNode("missing_data/applicable").InnerText = "NA";
                            //xmlnode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                        }

                        //Setting property based on section status
                        if (pstrSectionStatus == SectionStatus.Signed.ToString())
                        {
                            xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                            xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                            xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                        }

                        //Setting property based on Subject status
                        if (lstrSubjectStatus == "T")
                        {
                            xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                            xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                            xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";

                        }
                        //Setting field value
                        string strFldName = xmlnode.SelectSingleNode("columnname").InnerText.Trim();
                        {
                            strFieldValue = dtblSectionDT.Rows[0][strFldName].ToString().Trim();

                            string lstrGroupSliderSQL = string.Empty;
                            string strSliderValue = string.Empty;
                            if (xnFldType.InnerText.ToUpper() == "GROUPING SLIDER")
                            {
                                lstrGroupSliderSQL = "SELECT ";
                                if (!pblnShowSecondPass)
                                    lstrGroupSliderSQL = lstrGroupSliderSQL + " SELECTEDFIELDVALUE ";
                                else
                                    lstrGroupSliderSQL = lstrGroupSliderSQL + " SECONDPASSENTRY ";
                                lstrGroupSliderSQL = lstrGroupSliderSQL + " FROM GROUPSLIDERFIELDVALUE WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND FIELDID = " + strFieldID + " AND VERSIONID = " + pstrVersionID;
                                strSliderValue = Convert.ToString(objDBhelper.ExecuteScalar(lstrGroupSliderSQL));
                                if (strSliderValue != string.Empty)
                                    strFieldValue = strSliderValue;
                            }
                            xnFldVal.InnerText = strFieldValue;
                            if (strFieldValue.Equals(""))
                            {
                                DataRow[] drowCol = dtblMissing.Select("FIELDID = " + strFieldID);
                                if (drowCol.Length > 0)
                                {
                                    xmlnode.SelectSingleNode("missing_data/value").InnerText = drowCol[0]["MISSINGVALUE"].ToString();
                                    xmlnode.SelectSingleNode("missing_data/reason_value").InnerText = drowCol[0]["MISSINGREASON"].ToString();
                                }
                            }
                        }
                        xnFldVal = null;
                        xnFldType = null;
                    }
                    if (dtblSectionDT.Rows.Count == 0 && pstrSectionStatus == SectionStatus.Deleted.ToString())
                    {
                        strFieldID = xmlnode.SelectSingleNode("field_id").InnerText;
                        xmlnode.SelectSingleNode("attachments/value").InnerText = strStatus;
                        xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                        xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                        xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                        xmlnode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                        xmlnode.SelectSingleNode("freeze_status/value").InnerText = "NA";
                        xmlnode.SelectSingleNode("lock_status/value").InnerText = "NA";
                        //Setting Notes status
                        strStatus = xmlnode.SelectSingleNode("notes/value").InnerText;
                        if (strStatus != "NA")
                        {
                            DataRow[] drowColl = null;
                            if (lstrImageFieldIDs == string.Empty)
                                drowColl = dtblNotesTable.Select(" FIELDID = '" + strFieldID + "' AND NOTESCOUNT > 0");
                            else
                                drowColl = dtblNotesTable.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND NOTESCOUNT > 0");
                            if (drowColl.Length > 0)
                                strStatus = "Y";
                            else
                                strStatus = "N";
                        }
                        xmlnode.SelectSingleNode("notes/value").InnerText = strStatus;


                        //Setting Attachment status
                        strStatus = xmlnode.SelectSingleNode("attachments/value").InnerText;
                        if (strStatus != "NA")
                        {
                            DataRow[] drowColl = null;
                            if (lstrImageFieldIDs == string.Empty)
                                drowColl = dtblAttachTable.Select(" FIELDID = '" + strFieldID + "' AND ATTACHCOUNT > 0");
                            else
                                drowColl = dtblAttachTable.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND ATTACHCOUNT > 0");
                            if (drowColl.Length > 0)
                                strStatus = "Y";
                            else
                                strStatus = "N";
                        }
                        xmlnode.SelectSingleNode("attachments/value").InnerText = strStatus;
                    }
                    //Code to Check lock and freeze when visit cancelled
                    if (dtblSectionDT.Rows.Count == 0)
                    {
                        VisitManagement objVisit = new VisitManagement();
                        string lstrVisitStatus = string.Empty;
                        objVisit.GetVisitStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, ref lstrVisitStatus);
                        if (lstrVisitStatus == VisitStatus.Cancelled.ToString() || lstrVisitStatus == LockStatus.Locked.ToString() || lstrVisitStatus == FreezeStatus.Freeze.ToString())
                        {
                            objFldMgmt.GetFieldInfoForTransformSRE(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblFieldStatus, ref dtblLockStatus, ref dtblFreezeStatus,
                                                                  ref dtblMonitorStatus, ref dtblNotesTable, ref dtblAttachTable, ref intESignCount, objDBhelper);
                            strFieldID = xmlnode.SelectSingleNode("field_id").InnerText;
                            objXmlDoc.SelectSingleNode("section/showproperty").InnerText = "0";
                            if (lstrVisitStatus == LockStatus.Locked.ToString())
                            {
                                strStatus = xmlnode.SelectSingleNode("lock_status/value").InnerText;
                                if (strStatus != "NA")
                                {
                                    DataRow[] drowColl = null;
                                    if (lstrImageFieldIDs == string.Empty)
                                        drowColl = dtblLockStatus.Select(" FIELDID = '" + strFieldID + "' AND LOCKSTATUS = 'L' ");
                                    else
                                        drowColl = dtblLockStatus.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND LOCKSTATUS = 'L' ");
                                    if (drowColl.Length > 0)
                                    {
                                        xmlnode.SelectSingleNode("missing_data/applicable").InnerText = "NA";
                                        xmlnode.SelectSingleNode("attachments/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("notes/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("freeze_status/value").InnerText = "NA";
                                        //xmlnode.SelectSingleNode("lock_status/value").InnerText = "NA";
                                        strStatus = "Y";
                                    }
                                    else
                                        strStatus = "N";
                                }
                                xmlnode.SelectSingleNode("lock_status/value").InnerText = strStatus;
                            }
                            if (lstrVisitStatus == FreezeStatus.Freeze.ToString())
                            {
                                strStatus = xmlnode.SelectSingleNode("freeze_status/value").InnerText;
                                if (strStatus != "NA")
                                {
                                    DataRow[] drowColl = null;
                                    if (lstrImageFieldIDs == string.Empty)
                                        drowColl = dtblFreezeStatus.Select(" FIELDID = '" + strFieldID + "' AND FREEZESTATUS = 'Z' ");
                                    else
                                        drowColl = dtblFreezeStatus.Select(" FIELDID IN (" + lstrImageFieldIDs + ") AND FREEZESTATUS = 'Z' ");
                                    if (drowColl.Length > 0)
                                    {
                                        xmlnode.SelectSingleNode("missing_data/applicable").InnerText = "NA";
                                        xmlnode.SelectSingleNode("attachments/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("notes/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("monitor_status/value").InnerText = "NA";
                                        //xmlnode.SelectSingleNode("freeze_status/value").InnerText = "NA";
                                        xmlnode.SelectSingleNode("lock_status/value").InnerText = "NA";
                                        strStatus = "Y";
                                    }
                                    else
                                        strStatus = "N";
                                }
                                xmlnode.SelectSingleNode("freeze_status/value").InnerText = strStatus;
                            }
                        }
                    }
                    //Code to check Subject level Esigned
                    if (strSubjectEsigStatus == "SD")
                    {
                        xmlnode.SelectSingleNode("raise_query/value").InnerText = "NA";
                        xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = "NA";
                        xmlnode.SelectSingleNode("global_update/value").InnerText = "NA";
                    }
                }
                xmlnodelist = null;
                objXmlDoc.SelectSingleNode("section/visit_id").InnerText = pstrVisitID;
                objXmlDoc.SelectSingleNode("section/crfobjectid").InnerText = pstrCRFObjectID;
                if (pstrDelView == "Y")
                {
                    objXmlDoc.SelectSingleNode("section/showproperty").InnerText = "0";
                }
                if (strCallFrom == "EPRO")
                    objXmlDoc.SelectSingleNode("section/showproperty").InnerText = "0";
                string lstrSecPassStatus = string.Empty;
                objSecMgmt.GetPaperSubjectSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref lstrSecPassStatus);
                if (lstrSecPassStatus == "T")
                {
                    objXmlDoc.SelectSingleNode("section/showproperty").InnerText = "0";
                }
                if (strSelectedFieldIDs != string.Empty)
                {
                    bool lblnExist = false;
                    string[] strarrFields = strSelectedFieldIDs.Split(',');
                    xmlnodelist = objXmlDoc.SelectNodes("section/field");
                    for (int i = xmlnodelist.Count - 1; i >= 0; i--)
                    {
                        lblnExist = false;
                        strFieldID = xmlnodelist[i].SelectSingleNode("field_id").InnerText;
                        for (int lintarrLoop = 0; lintarrLoop < strarrFields.Length; lintarrLoop++)
                        {
                            if (strFieldID.Trim() == strarrFields[lintarrLoop].ToString().Trim())
                                lblnExist = true;
                        }
                        if (!lblnExist)
                        {
                            xmlnodelist[i].ParentNode.RemoveChild(xmlnodelist[i]);
                        }
                    }
                }
            }
            catch (Exception exBindXSLContainer)
            {
                AccLogHandler.LogException(pstrTrialName, exBindXSLContainer);
            }
        }

        private void BindMREXSLContainer(string pstrTrialName, string pstrLanguage, Xml pxslContainer, string pstrSectionName, string pstrCRFObjectID, string pstrVisitID,
                                     string pstrSectionID, string pstrVersionID, string pstrDataFilesPath, string pstrMRTableName, ShowMRE penumMRE,
                                     int pintNoofRows, string pstrSectionStatus, bool pblnShowSecondPass, bool pblnWithData, int pIntCurrentPage, string pstrSearchString,
                                     string pstrDelView, string pstrSiteType, DataTable pdtblPrivileges, string pstrMREType, int pIntRecPerPage, ref int pIntTotRows)
        {

            XmlDocument objXmlDoc = new XmlDocument();
            MemoryStream objStream = new MemoryStream();
            try
            {

                GetMREXMLContent(pstrTrialName, pstrLanguage, ref objXmlDoc, pstrSectionName, pstrCRFObjectID, pstrVisitID,
                                     pstrSectionID, pstrVersionID, pstrDataFilesPath, pstrMRTableName, penumMRE,
                                     pintNoofRows, pstrSectionStatus, pblnShowSecondPass, pblnWithData, pIntCurrentPage, pstrSearchString,
                                     pstrDelView, pstrSiteType, pdtblPrivileges, pstrMREType, pIntRecPerPage, ref pIntTotRows);

                objXmlDoc.Save(objStream);
                objStream.Position = 0;
                XmlTextReader xTextRead = new XmlTextReader(objStream);
                xTextRead.XmlResolver = null;

                XPathDocument oXPathDocument = new XPathDocument(xTextRead);

                pxslContainer.XPathNavigator = objXmlDoc.CreateNavigator();
                pxslContainer.DataBind();
                pxslContainer.Dispose();
                objXmlDoc = null;
                objStream.Close();
                objStream.Dispose();
                xTextRead.Close();
            }
            catch (Exception exBindXSLContainer)
            {
                AccLogHandler.LogException(pstrTrialName, exBindXSLContainer);
            }
        }

        public void BindMREXSLContainer(string pstrTrialName, string pstrLanguage, ref string pstrOutputHTML, string pstrSectionName, string pstrCRFObjectID, string pstrVisitID,
                                   string pstrSectionID, string pstrVersionID, string pstrDataFilesPath, string pstrMRTableName, ShowMRE penumMRE,
                                   int pintNoofRows, string pstrSectionStatus, bool pblnShowSecondPass, bool pblnWithData, int pIntCurrentPage, string pstrSearchString,
                                   string pstrDelView, string pstrSiteType, DataTable pdtblPrivileges, string pstrMREType, int pIntRecPerPage, ref int pIntTotRows)
        {
            string strSRETableName = string.Empty;
            string strHeaderTableName = string.Empty;
            string strFieldValue = string.Empty;
            string strFinalQueryStatus = string.Empty;
            string strFieldID = string.Empty;
            string strStatus = string.Empty;
            string strFldStatus = string.Empty;
            string strXmlModeFilter = string.Empty;
            string strDataFilesPath = string.Empty;
            try
            {
                XmlDocument objXmlDoc = new XmlDocument();
                MemoryStream objStream = new MemoryStream();
                GetMREXMLContent(pstrTrialName, pstrLanguage, ref objXmlDoc, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrDataFilesPath, pstrMRTableName, penumMRE,
                                   pintNoofRows, pstrSectionStatus, pblnShowSecondPass, pblnWithData, pIntCurrentPage, pstrSearchString,
                                   pstrDelView, pstrSiteType, pdtblPrivileges, pstrMREType, pIntRecPerPage, ref pIntTotRows);
                objXmlDoc.Save(objStream);
                objStream.Position = 0;
                StringWriter writer = new StringWriter();
                XslCompiledTransform transform = new XslCompiledTransform();
                string strXSLPath = pstrDataFilesPath + "MR-" + pstrSectionName + pstrVersionID + ".xsl";
                transform.Load(strXSLPath);
                transform.Transform(objXmlDoc, null, writer);
                pstrOutputHTML = writer.ToString();
                writer.Flush();
                writer.Close();
                objXmlDoc = null;
                objStream.Close();
                objStream.Dispose();
            }
            catch (Exception exBindMREXSLContainer)
            {
                AccLogHandler.LogException(pstrTrialName, exBindMREXSLContainer);
            }
        }

        private void GetMREXMLContent(string pstrTrialName, string pstrLanguage, ref XmlDocument objXmlDoc, string pstrSectionName, string pstrCRFObjectID, string pstrVisitID,
                                     string pstrSectionID, string pstrVersionID, string pstrDataFilesPath, string pstrMRTableName, ShowMRE penumMRE,
                                     int pintNoofRows, string pstrSectionStatus, bool pblnShowSecondPass, bool pblnWithData, int pIntCurrentPage, string pstrSearchString,
                                     string pstrDelView, string pstrSiteType, DataTable pdtblPrivileges, string pstrMREType, int pIntRecPerPage, ref int pIntTotRows)
        {
            try
            {
                DBHelper objDBhelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                SectionManagement objSecMgmt = new SectionManagement();
                DataTable dtMREData = new DataTable();
                GlobalizationManager objGlobal = new GlobalizationManager();
                DataTable dtblQueryTable = new DataTable();
                DataTable dtblNotesTable = new DataTable();
                DataTable dtblAttachTable = new DataTable();
                DataTable dtblFieldStatus = new DataTable();
                DataTable dtblLockStatus = new DataTable();
                DataTable dtblFreezeStatus = new DataTable();
                DataTable dtblMonitorStatus = new DataTable();
                DataTable dtblMisingTable = new DataTable();
                int intESignCount = 0;
                int intMRRowCount = 0;
                string strFinalQueryStatus = string.Empty;
                Query objQry = new Query();
                Subject objSubject = new Subject();
                SectionManagement objSection = new SectionManagement();
                FieldManagement objFldMgmt = new FieldManagement();
                string[] arrResourceIDs = { "RES_LBL_SEARCH", "RES_LBL_RESET", "RES_BTN_EDIT" };
                int intStartRow = 0;
                int intEndRow = 0;
                int intTotalMRRows = 0;
                string strSearchString = string.Empty;
                string strEnteredSearchValues = string.Empty;
                string strSubjectEsigStatus = string.Empty;
                string strSecEsigStatus = string.Empty;
                string lstrSubjectStatus = string.Empty;
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(pstrLanguage, arrResourceIDs);

                //Getting Subject Status 
                lstrSubjectStatus = objSubject.GetSubjectStatus(pstrTrialName, pstrCRFObjectID);

                if (pblnShowSecondPass)
                    pstrMRTableName += "_PASS";

                //Get Hidden Cols
                string[] strHiddenCols = null;
                if (strLoginID == string.Empty)
                {
                    if (System.Web.HttpContext.Current.Session["LoginID"] != null)
                    {
                        strLoginID = System.Web.HttpContext.Current.Session["LoginID"].ToString();
                        strHiddenCols = GetUserPref(pstrTrialName, strLoginID, pstrVisitID, pstrSectionID, objDBhelper);
                    }
                }
                else
                {
                    strHiddenCols = GetUserPref(pstrTrialName, strLoginID, pstrVisitID, pstrSectionID, objDBhelper);
                }
                if (pstrMREType == "DefinedSeries")
                    pblnWithData = true;
                if (pblnWithData)
                {
                    //Get MRE Type 

                    //Getting section query details
                    strFinalQueryStatus = objQry.GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBhelper);
                    objQry.GetMREQueriesForSectionID(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblQueryTable);

                    //Getting section field status, monitor, lock , notes & attachment details
                    objFldMgmt.GetRowInfoForTransformMRE(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRTableName, ref dtblFieldStatus, ref dtblFreezeStatus, ref dtblLockStatus,
                                                           ref dtblMonitorStatus, ref dtblNotesTable, ref dtblAttachTable, ref intESignCount);

                    //Getting Subject Esig Status 
                    strSubjectEsigStatus = objSubject.GetSubjectEsigStatus(pstrTrialName, pstrCRFObjectID);

                    //Getting Section Esig Status
                    strSecEsigStatus = objSection.GetEsignStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID);

                    //Added to check row level missing set for MRE

                    objFldMgmt.GetRowInfoForMissingMRE(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref dtblMisingTable);

                    if (!pstrSearchString.Trim().Equals(string.Empty))
                    {
                        strSearchString = pstrSearchString.Split('~')[0];
                        strEnteredSearchValues = pstrSearchString.Split('~')[1];
                    }
                    if (strCallFrom == "CRFDeletedRows")
                    {
                        objSecMgmt.GetMREDataForDeletedRows(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrMRTableName, strSearchString, ref dtMREData);
                        pIntTotRows = dtMREData.Rows.Count;
                    }
                    else
                    {
                        objSecMgmt.GetMREData(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrMRTableName, strSearchString, ref dtMREData);
                        #region MREAutoPopulation
                        //MRE AutoPopulation from other visit
                        MREAutoPopulation(pstrTrialName, pstrCRFObjectID, pstrSectionID, pstrVisitID, pstrMRTableName, strSearchString, ref dtMREData);
                        #endregion

                        intTotalMRRows = objSecMgmt.GetMaxRowCount(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRTableName);
                        pIntTotRows = dtMREData.Rows.Count;
                    }
                    
                    if (pstrMREType != MREType.DefinedSeries.ToString())
                    {
                        intStartRow = ((pIntCurrentPage - 1) * pIntRecPerPage) + 1;
                        intEndRow = (pIntCurrentPage) * pIntRecPerPage;
                    }
                    else
                    {
                        intStartRow = 1;
                        intEndRow = 1000;
                    }
                }
                objXmlDoc.Load(pstrDataFilesPath + "MR-" + pstrSectionName + pstrVersionID + ".xml");
                XmlNode xmlMRnode = objXmlDoc.SelectSingleNode("mr");
                SetMREPrivileges(pdtblPrivileges, xmlMRnode);
                if (strCallFrom == "EPRO")
                {
                    objXmlDoc.SelectSingleNode("mr/application/name").InnerText = "EPRO";
                }
                if (strCallFrom == "CRFPRINT")
                {
                    objXmlDoc.SelectSingleNode("mr/application/page").InnerText = "P";
                    objXmlDoc.SelectSingleNode("mr/application/fieldInfo").InnerText = strFieldInfo;
                    objXmlDoc.SelectSingleNode("mr/application/fieldcontroltype").InnerText = strFieldTypeandMaxLen;
                    objXmlDoc.SelectSingleNode("mr/application/fieldcodelist").InnerText = strFieldCodeList;
                }
                else
                    objXmlDoc.SelectSingleNode("mr/application/page").InnerText = "C";

                if (objXmlDoc.SelectSingleNode("mr/mr_row_propagation").InnerText.Trim() == "1")
                    objXmlDoc.SelectSingleNode("mr/mr_row_label").InnerText = "BLANK";
                XmlNode xmlnode = xmlMRnode.SelectSingleNode("row");
                SetMREPrivileges(pdtblPrivileges, xmlnode);
                XmlNode xmlCloneNode = objXmlDoc.ImportNode(xmlnode, true);
                XmlElement xEle = objXmlDoc.DocumentElement;
                string strMRRowID = string.Empty;

                for (int iter = 0; iter < dtMREData.Rows.Count; iter++)
                {
                    DataRow dr = dtMREData.Rows[iter];
                    XmlNode xNode = xmlnode;
                    if (iter != 0)
                    {
                        xNode = xmlCloneNode.Clone();
                        xEle.AppendChild(xNode);
                    }
                    strMRRowID = dr["ROW_ID"].ToString();
                    xNode.SelectSingleNode("rowid").InnerText = strMRRowID;

                    //Setting Query Status
                    string strStatus = string.Empty;
                    DataRow[] drowColl = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND STATUS NOT IN ('" + strFinalQueryStatus + "','F')");
                    if (drowColl.Length > 0)
                        strStatus = "Y";
                    else
                    {
                        strStatus = "N";
                    }
                    xNode.SelectSingleNode("querystatus").InnerText = strStatus;


                    //Setting Notes status
                    drowColl = dtblNotesTable.Select(" ROW_ID = '" + strMRRowID + "' AND NOTESCOUNT > 0");
                    if (drowColl.Length > 0)
                        strStatus = "1";
                    else
                        strStatus = "0";
                    xNode.SelectSingleNode("notespresent").InnerText = strStatus;


                    //Added to check missing set for row level for MRE
                    if (GetMREASSREConfigurationData(pstrTrialName) != "YES")
                        if (dtblMisingTable.Rows.Count > 0)
                        {
                            drowColl = dtblMisingTable.Select(" ROW_ID = '" + strMRRowID + "'");
                            if (drowColl.Length > 0)
                            {
                                xNode.SelectSingleNode("missing_data/value").InnerText = drowColl[0]["MISSINGVALUE"].ToString();
                                xNode.SelectSingleNode("missing_data/reason_value").InnerText = drowColl[0]["MISSINGREASON"].ToString();
                            }
                        }

                    //Setting Attachment status
                    drowColl = dtblAttachTable.Select(" ROW_ID = '" + strMRRowID + "' AND ATTACHCOUNT > 0");
                    if (drowColl.Length > 0)
                        strStatus = "1";
                    else
                        strStatus = "0";
                    xNode.SelectSingleNode("attachpresent").InnerText = strStatus;


                    //Setting Lock Status
                    if (intESignCount == 0)
                    {
                        drowColl = dtblLockStatus.Select(" ROW_ID = '" + strMRRowID + "' AND LOCKSTATUS = 'L' ");
                        if (drowColl.Length > 0)
                        {
                            xNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                            //xNode.SelectSingleNode("../mr_missingdata").InnerText = "0";
                            xNode.SelectSingleNode("missing_data/value").InnerText = "";
                            xNode.SelectSingleNode("mr_FldFreeze").InnerText = "0";
                            xNode.SelectSingleNode("mr_missingdata").InnerText = "0";
                            ////xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                            xNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                            //xNode.SelectSingleNode("mr_Notes").InnerText = "0";
                            //xNode.SelectSingleNode("mr_attachments").InnerText = "0";
                            //xNode.SelectSingleNode("mr_FldFreeze").InnerText = "0";
                            xNode.SelectSingleNode("showedit").InnerText = "0";
                            //xNode.SelectSingleNode("froze").InnerText = "0";
                            strStatus = "1";
                        }
                        else
                            strStatus = "0";
                        xNode.SelectSingleNode("locked").InnerText = strStatus;
                    }
                    else
                    {
                        xNode.SelectSingleNode("locked").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldlockUnlock").InnerText = "0";
                        //xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                    }


                    //Setting Freeze Status
                    if (intESignCount == 0)
                    {
                        drowColl = dtblFreezeStatus.Select(" ROW_ID = '" + strMRRowID + "' AND FREEZESTATUS = 'Z' ");
                        if (drowColl.Length > 0)
                        {
                            xNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                            //xNode.SelectSingleNode("../mr_missingdata").InnerText = "0";
                            xNode.SelectSingleNode("missing_data/value").InnerText = "";
                            xNode.SelectSingleNode("mr_missingdata").InnerText = "0";
                            ////xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                            xNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                            //xNode.SelectSingleNode("mr_Notes").InnerText = "0";
                            //xNode.SelectSingleNode("mr_attachments").InnerText = "0";
                            xNode.SelectSingleNode("showedit").InnerText = "0";
                            strStatus = "1";
                        }
                        else
                            strStatus = "0";
                        xNode.SelectSingleNode("froze").InnerText = strStatus;
                    }
                    else
                    {
                        xNode.SelectSingleNode("froze").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldFreeze").InnerText = "0";
                        //xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                    }


                    //Setting Monitor Status
                    drowColl = dtblMonitorStatus.Select(" ROW_ID = '" + strMRRowID + "' AND MONITORSTATUS = 'M' ");
                    if (drowColl.Length > 0)
                    {
                        strStatus = "1";
                        //xNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                        //xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                        //xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                        xNode.SelectSingleNode("showedit").InnerText = "0";
                    }
                    else
                        strStatus = "0";
                    xNode.SelectSingleNode("monitored").InnerText = strStatus;

                    //Based on Subject Status
                    if (lstrSubjectStatus == "T")
                    {
                        xNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldGlobalUpdate").InnerText = "0";

                    }

                    //Code to check Section level Esign
                    if (strSecEsigStatus == "SD")
                    {
                        xNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                    }


                    //Code to check Subject level Esign
                    if (strSubjectEsigStatus == "SD")
                    {
                        xNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                    }

                    if (strCallFrom == "CRFDeletedRows")
                    {
                        xNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                        xNode.SelectSingleNode("../mr_missingdata").InnerText = "0";
                        xNode.SelectSingleNode("missing_data/value").InnerText = "";
                        xNode.SelectSingleNode("mr_FldFreeze").InnerText = "0";
                        xNode.SelectSingleNode("mr_missingdata").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                        xNode.SelectSingleNode("mr_Notes").InnerText = "0";
                        xNode.SelectSingleNode("mr_attachments").InnerText = "0";
                        xNode.SelectSingleNode("mr_FldFreeze").InnerText = "0";
                        xNode.SelectSingleNode("showedit").InnerText = "0";
                        xNode.SelectSingleNode("editrowid").InnerText = "0";
                    }

                    foreach (XmlNode xCNode in xNode.SelectNodes("column"))
                    {
                        string strColName = xCNode.SelectSingleNode("column_name").InnerText;
                        string strColID = xCNode.SelectSingleNode("column_id").InnerText;
                        string strFldStatus = string.Empty;
                        xCNode.SelectSingleNode("value").InnerText = dr[strColName].ToString();
                        if (penumMRE == ShowMRE.MREasSRE || strCallFrom == "CRFDeletedRows")
                        {
                            xCNode.SelectSingleNode("column_disabled").InnerText = "0";
                        }

                        //Getting Field Status for change data
                        drowColl = dtblFieldStatus.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = 'C' ");
                        if (drowColl.Length > 0)
                            strStatus = "Y";
                        else
                        {
                            strStatus = "N";
                        }

                        //Getting Query details. if no query found then change data status will be added
                        drowColl = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS <> '" + strFinalQueryStatus + "' ");
                        if (drowColl.Length > 0)
                        {
                            strStatus = drowColl[0]["STATUS"].ToString();
                            if (strStatus == "F")
                            {
                                DataRow[] drowCollTemp = null;
                                drowCollTemp = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS <> 'F' ");
                                if (drowCollTemp.Length > 0)
                                {
                                    drowCollTemp = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = 'A' AND STATUS <> 'F' ");
                                    if (drowCollTemp.Length > 0)
                                    {
                                        strStatus = drowCollTemp[0]["STATUS"].ToString();
                                    }
                                    else
                                    {
                                        drowCollTemp = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = 'B' AND STATUS <> 'F' ");
                                        if (drowCollTemp.Length > 0)
                                        {
                                            strStatus = drowCollTemp[0]["STATUS"].ToString();
                                        }
                                        else
                                        {
                                            drowCollTemp = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = 'P' AND STATUS <> 'F' ");
                                            if (drowCollTemp.Length > 0)
                                            {
                                                strStatus = drowCollTemp[0]["STATUS"].ToString();
                                            }
                                            else
                                            {
                                                drowCollTemp = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = 'U' AND STATUS <> 'F' ");
                                                if (drowCollTemp.Length > 0)
                                                {
                                                    strStatus = drowCollTemp[0]["STATUS"].ToString();
                                                }
                                                else
                                                {
                                                    drowCollTemp = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = 'R' AND STATUS <> 'F' ");
                                                    if (drowCollTemp.Length > 0)
                                                    {
                                                        strStatus = drowCollTemp[0]["STATUS"].ToString();
                                                    }
                                                    else
                                                    {
                                                        drowCollTemp = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = 'S' AND STATUS <> 'F'");
                                                        if (drowCollTemp.Length > 0)
                                                        {
                                                            strStatus = drowCollTemp[0]["STATUS"].ToString();
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            drowColl = dtblQueryTable.Select(" ROW_ID = '" + strMRRowID + "' AND FIELDID = '" + strColID + "' AND STATUS = '" + strFinalQueryStatus + "' ");
                            if (drowColl.Length > 0)
                            {
                                strStatus = strFinalQueryStatus;
                            }

                        }

                        xCNode.SelectSingleNode("querystatus").InnerText = strStatus;

                        //To Hide columns
                        if (strHiddenCols != null)
                        {
                            int intPos = Array.IndexOf(strHiddenCols, strColID);
                            if (intPos > -1)
                            {
                                xCNode.SelectSingleNode("column_hide").InnerText = "1";
                            }
                        }
                    }
                }
                if (dtMREData.Rows.Count == 0)
                {
                    string strSQL = " SELECT COUNT(*) FROM " + pstrMRTableName + " WHERE CRFOBJECTID = " + pstrCRFObjectID +
                                    " AND VISITID= " + pstrVisitID + "";
                    intMRRowCount = Convert.ToInt16(objDBhelper.ExecuteScalar(strSQL));
                    if (intMRRowCount == 0)
                    {
                        for (int iter = 1; iter <= pintNoofRows; iter++)
                        {
                            XmlNode xNode = xmlnode;
                            if (iter != 1)
                            {
                                xNode = xmlnode.Clone();
                                xEle.AppendChild(xNode);
                            }
                            xNode.SelectSingleNode("rowid").InnerText = iter.ToString();
                            foreach (XmlNode xCNode in xNode.SelectNodes("column"))
                            {
                                string strColName = xCNode.SelectSingleNode("column_name").InnerText;
                                if (penumMRE == ShowMRE.MREasSRE)
                                {
                                    xCNode.SelectSingleNode("column_disabled").InnerText = "0";
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int iter = intMRRowCount + 1; iter <= intMRRowCount + pintNoofRows; iter++)
                        {
                            XmlNode xNode = xmlnode;
                            //if (iter != 1)
                            //{
                            //    xNode = xmlnode.Clone();
                            //    xEle.AppendChild(xNode);
                            //}
                            xNode.SelectSingleNode("rowid").InnerText = iter.ToString();
                            foreach (XmlNode xCNode in xNode.SelectNodes("column"))
                            {
                                string strColName = xCNode.SelectSingleNode("column_name").InnerText;
                                if (penumMRE == ShowMRE.MREasSRE)
                                {
                                    xCNode.SelectSingleNode("column_disabled").InnerText = "0";
                                }
                            }
                        }
                    }
                }
                xmlnode = objXmlDoc.SelectSingleNode("mr/crfobjectid");
                xmlnode.InnerText = pstrCRFObjectID;
                xmlnode = objXmlDoc.SelectSingleNode("mr/sectionid");
                xmlnode.InnerText = pstrSectionID;
                xmlnode = objXmlDoc.SelectSingleNode("mr/visitid");
                xmlnode.InnerText = pstrVisitID;
                xmlnode = objXmlDoc.SelectSingleNode("mr/startrow");
                xmlnode.InnerText = intStartRow.ToString();
                xmlnode = objXmlDoc.SelectSingleNode("mr/endrow");
                xmlnode.InnerText = intEndRow.ToString();
                xmlnode = objXmlDoc.SelectSingleNode("mr/showproperty");
                if (pstrSectionStatus == SectionStatus.Incomplete.ToString() || pstrSectionStatus == SectionStatus.Deleted.ToString() || pstrDelView == "Y"
                    || strCallFrom == "EPRO")
                {
                    xmlnode.InnerText = "0";
                }
                else
                {
                    xmlnode.InnerText = "1";
                }
                if (strCallFrom == "EPRO" || strCallFrom == "CRFDeletedRows")
                    xmlnode.InnerText = "0";
                string lstrSecPassStatus = string.Empty;
                objSecMgmt.GetPaperSubjectSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref lstrSecPassStatus);
                if (lstrSecPassStatus == "T")
                {
                    xmlnode.InnerText = "0";
                }
                //setting total row count including deleted rows
                xmlnode = objXmlDoc.SelectSingleNode("mr/totalrowcount");
                xmlnode.InnerText = intTotalMRRows.ToString();

                //if rows count greater than 0  then set the below properties
                if (dtMREData.Rows.Count > 0)
                {
                    xmlnode = objXmlDoc.SelectSingleNode("mr/defaultrowcount");
                    xmlnode.InnerText = dtMREData.Rows.Count.ToString();
                    xmlnode = objXmlDoc.SelectSingleNode("mr/submittedrowcount");
                    xmlnode.InnerText = dtMREData.Rows.Count.ToString();
                    if (penumMRE == ShowMRE.MREasSRE)
                    {
                        xmlnode = objXmlDoc.SelectSingleNode("mr/showmreassre");
                        xmlnode.InnerText = "1";
                    }

                    xmlnode = objXmlDoc.SelectSingleNode("mr/resource/edit");
                    xmlnode.InnerText = dtblResources.Select("RESOURCEID = 'RES_BTN_EDIT'")[0][1].ToString();
                    xmlnode = objXmlDoc.SelectSingleNode("mr/resource/search");
                    xmlnode.InnerText = dtblResources.Select("RESOURCEID = 'RES_LBL_SEARCH'")[0][1].ToString();
                    xmlnode = objXmlDoc.SelectSingleNode("mr/resource/reset");
                    xmlnode.InnerText = dtblResources.Select("RESOURCEID = 'RES_LBL_RESET'")[0][1].ToString();
                    xmlnode = objXmlDoc.SelectSingleNode("mr/showedit");
                    if (pstrDelView == "Y" || penumMRE == ShowMRE.OnlyMRE || strCallFrom == "CRFDeletedRows")
                    {
                        xmlnode.InnerText = "0";
                    }
                    else
                    {
                        xmlnode.InnerText = "1";
                    }
                    if (pstrSiteType == "P")
                    {
                        string strPassStatus = string.Empty;
                        string strPassEnteredLoginID = string.Empty;
                        objSecMgmt.GetSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref strPassStatus, null, null);
                        if (strPassStatus != "R")
                            xmlnode.InnerText = "0";
                    }
                }
            }
            catch (Exception exBindXSLContainer)
            {
                AccLogHandler.LogException(pstrTrialName, exBindXSLContainer);
            }

        }
        private void BindMRESREXSLContainer(string pstrTrialName, Xml pxslContainer, string pstrSectionName, string pstrCRFObjectID, string pstrVisitID,
                             string pstrSectionID, string pstrVersionID, string pstrDataFilesPath, string pstrMRTableName, ShowMRE penumMRE, int pintNoofRows,
                             string pstrSectionStatus, bool pblnShowSecondPass, bool pblnWithData, string pstrEditRowID, string pstrDelView,
                             string pstrSiteType, DataTable pdtblPrivileges, string pstrMREType)
        {

            try
            {
                DBHelper objDBhelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                XmlDocument objXmlDoc = new XmlDocument();
                MemoryStream objStream = new MemoryStream();
                SectionManagement objSecMgmt = new SectionManagement();
                DataTable dtblMREData = new DataTable();
                string strFinalQueryStatus = string.Empty;
                Query objQry = new Query();
                DataTable dtblQueryTable = new DataTable();
                DataTable dtblNotesTable = new DataTable();
                DataTable dtblAttachTable = new DataTable();
                DataTable dtblFieldStatus = new DataTable();
                DataTable dtblLockStatus = new DataTable();
                DataTable dtblFreezeStatus = new DataTable();
                DataTable dtblMonitorStatus = new DataTable();
                DataTable dtblMisingTable = new DataTable();
                int intESignCount = 0;
                FieldManagement objFldMgmt = new FieldManagement();
                SectionManagement objSection = new SectionManagement();
                Subject objSubject = new Subject();
                bool lblnDefinedSeries = false;
                string lstrVisitType = string.Empty;
                int lintTotalMRRows = 0;
                enumMRE = penumMRE;
                if (pstrDelView == "Y")
                {
                    pstrMRTableName += "_DELETE";
                }
                else
                {
                    if (pblnShowSecondPass)
                        pstrMRTableName += "_PASS";
                }

                if (pblnWithData)
                {
                    objSecMgmt.GetMREData(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrMRTableName, string.Empty, ref dtblMREData);

                    #region MREAutoPopulation
                    //MRE AutoPopulation from other visit
                    MREAutoPopulation(pstrTrialName, pstrCRFObjectID, pstrSectionID, pstrVisitID, pstrMRTableName, string.Empty, ref dtblMREData);
                    #endregion

                    VisitManagement objVisit = new VisitManagement();
                    objVisit.GetVisitType(pstrTrialName, pstrVisitID, pstrVersionID, ref lstrVisitType);
                }

                objXmlDoc.Load(pstrDataFilesPath + "MR-" + pstrSectionName + pstrVersionID + ".xml");
                XmlNode xmlMRnode = objXmlDoc.SelectSingleNode("mr");
                if (strCallFrom == "EPRO")
                {
                    objXmlDoc.SelectSingleNode("mr/application/name").InnerText = "EPRO";
                }
                if (strCallFrom == "CRFPRINT")
                {
                    objXmlDoc.SelectSingleNode("mr/application/page").InnerText = "P";
                    objXmlDoc.SelectSingleNode("mr/application/fieldInfo").InnerText = strFieldInfo;
                    objXmlDoc.SelectSingleNode("mr/application/fieldcontroltype").InnerText = strFieldTypeandMaxLen;
                    objXmlDoc.SelectSingleNode("mr/application/fieldcodelist").InnerText = strFieldCodeList;
                }
                else
                    objXmlDoc.SelectSingleNode("mr/application/page").InnerText = "C";

                if (objXmlDoc.SelectSingleNode("mr/mr_row_propagation").InnerText.Trim() == "1")
                {
                    objXmlDoc.SelectSingleNode("mr/mr_row_label").InnerText = "BLANK";
                    lblnDefinedSeries = false;
                }
                else
                    lblnDefinedSeries = true;
                SetMREPrivileges(pdtblPrivileges, xmlMRnode);
                XmlNode xmlnode = objXmlDoc.SelectSingleNode("mr/row");
                XmlElement xEle = objXmlDoc.DocumentElement;
                if (strCallFrom == "CRFPRINT")
                {
                    if (dtblMREData.Rows.Count != 0)
                        pintNoofRows = dtblMREData.Rows.Count;
                    XmlNode xNode = xmlnode;
                    xNode.SelectSingleNode("rowid").InnerText = "1";
                    if (strCallFrom == "CRFPRINT")
                    {
                        xNode.SelectSingleNode("editrowid").InnerText = "1";
                        xNode.SelectSingleNode("disprowid").InnerText = "1";
                    }
                }
                if (pstrEditRowID == string.Empty)
                {
                    for (int iter = 1; iter <= pintNoofRows; iter++)
                    {
                        XmlNode xNode = xmlnode;
                        if (iter != 1)
                        {
                            xNode = xmlnode.Clone();
                            xEle.AppendChild(xNode);
                        }

                        xNode.SelectSingleNode("rowid").InnerText = iter.ToString();
                        if (strCallFrom == "CRFPRINT")
                        {
                            xNode.SelectSingleNode("editrowid").InnerText = iter.ToString();
                            xNode.SelectSingleNode("disprowid").InnerText = iter.ToString();
                        }
                        else
                        {
                            if (!lblnDefinedSeries)
                            {
                                if (lstrVisitType == VisitType.Ongoing.ToString())
                                {
                                    int disprowid = 0;
                                    if (dtblMREData.Rows.Count > 0)
                                    {
                                        lintTotalMRRows = objSecMgmt.GetMaxRowCount(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRTableName);
                                        disprowid = lintTotalMRRows + 1;
                                    }
                                    else
                                        disprowid = (dtblMREData.Rows.Count + 1);

                                    xNode.SelectSingleNode("rowid").InnerText = disprowid.ToString();
                                    xNode.SelectSingleNode("editrowid").InnerText = disprowid.ToString();
                                    xNode.SelectSingleNode("disprowid").InnerText = disprowid.ToString();
                                }
                                else
                                {
                                    int disprowid = (dtblMREData.Rows.Count + 1);
                                    xNode.SelectSingleNode("rowid").InnerText = disprowid.ToString();
                                    xNode.SelectSingleNode("editrowid").InnerText = disprowid.ToString();
                                    xNode.SelectSingleNode("disprowid").InnerText = disprowid.ToString();
                                }
                            }
                        }

                        foreach (XmlNode xCNode in xNode.SelectNodes("column"))
                        {
                            string strColName = xCNode.SelectSingleNode("column_name").InnerText;

                            if (pstrMREType == MREType.DefinedSeries.ToString() && dtblMREData.Rows.Count > 0)
                            {
                                xCNode.SelectSingleNode("value").InnerText = dtblMREData.Rows[iter - 1][strColName].ToString();
                            }
                        }
                    }
                }
                else
                {
                    string[] arrEditRowID = pstrEditRowID.Split('|');
                    pstrEditRowID = arrEditRowID[0];

                    //Getting section query details
                    strFinalQueryStatus = objQry.GetFinalQueryStatus(pstrTrialName, pstrSiteType, objDBhelper);
                    objQry.GetMREFieldQueriesForRowID(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrEditRowID, ref dtblQueryTable);

                    //Getting section field status, monitor, lock , notes & attachment details
                    objFldMgmt.GetFieldInfoForTransformMRESRE(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrEditRowID, ref dtblFieldStatus, ref dtblFreezeStatus,
                                                              ref dtblLockStatus, ref dtblMonitorStatus, ref dtblNotesTable, ref dtblAttachTable, ref dtblMisingTable, ref intESignCount, objDBhelper);

                    //Getting Subject Esig Status 
                    string strSubjectEsigStatus = objSubject.GetSubjectEsigStatus(pstrTrialName, pstrCRFObjectID);

                    //Getting Section Esig Status
                    string strSecEsigStatus = objSection.GetEsignStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID);


                    string pstrDispRowID = arrEditRowID[1];
                    DataRow[] drowMREColl = dtblMREData.Select(" ROW_ID = '" + pstrEditRowID + "'");
                    if (drowMREColl.Length > 0)
                    {
                        XmlNode xNode = xmlnode;
                        xNode.SelectSingleNode("rowid").InnerText = pstrEditRowID;
                        xNode.SelectSingleNode("editrowid").InnerText = pstrEditRowID;
                        xNode.SelectSingleNode("disprowid").InnerText = pstrDispRowID;
                        foreach (XmlNode xCNode in xNode.SelectNodes("column"))
                        {
                            string strColumnID = xCNode.SelectSingleNode("column_id").InnerText;
                            string strColumnName = xCNode.SelectSingleNode("column_name").InnerText;
                            ////Getting Field Status
                            //string strStatus = xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText;
                            //if (strStatus != "NA")
                            //{
                            //    DataRow[] drowColl = dtblFieldStatus.Select(" FIELDID = '" + strFieldID + "' AND STATUS = 'C' ");
                            //    if (drowColl.Length > 0)
                            //        strFldStatus = "Y";
                            //    else
                            //    {
                            //        strFldStatus = "N";
                            //    }
                            //}
                            //xmlnode.SelectSingleNode("change_data_withoutqry/value").InnerText = strFldStatus;

                            //Setting Query Status
                            string strStatus = xCNode.SelectSingleNode("querystatus").InnerText;
                            if (strStatus != "NA")
                            {
                                DataRow[] drowQryColl = dtblQueryTable.Select(" FIELDID = '" + strColumnID + "' AND STATUS <> '" + strFinalQueryStatus + "'");
                                if (drowQryColl.Length > 0)
                                {
                                    strStatus = drowQryColl[0]["STATUS"].ToString();
                                    if (strStatus == "F")
                                    {
                                        DataRow[] drowCollTemp = null;
                                        drowCollTemp = dtblQueryTable.Select(" FIELDID = '" + strColumnID + "' AND STATUS <> 'F'");
                                        if (drowCollTemp.Length > 0)
                                        {
                                            strStatus = drowCollTemp[0]["STATUS"].ToString();
                                        }
                                    }
                                }
                                else
                                {
                                    drowQryColl = dtblQueryTable.Select(" FIELDID = '" + strColumnID + "' AND STATUS = '" + strFinalQueryStatus + "'");
                                    if (drowQryColl.Length > 0)
                                    {
                                        strStatus = drowQryColl[0]["STATUS"].ToString();
                                    }
                                    else
                                    {
                                        strStatus = "N";
                                    }
                                }
                            }
                            xCNode.SelectSingleNode("querystatus").InnerText = strStatus;


                            //Setting Notes status
                            DataRow[] drowColl = dtblNotesTable.Select(" FIELDID = '" + strColumnID + "' AND NOTESCOUNT > 0");
                            if (drowColl.Length > 0)
                                strStatus = "1";
                            else
                                strStatus = "0";
                            xCNode.SelectSingleNode("notespresent").InnerText = strStatus;


                            //Setting Attachment status
                            drowColl = dtblAttachTable.Select(" FIELDID = '" + strColumnID + "' AND ATTACHCOUNT > 0");
                            if (drowColl.Length > 0)
                                strStatus = "1";
                            else
                                strStatus = "0";
                            xCNode.SelectSingleNode("attachpresent").InnerText = strStatus;

                            //Setting Missing Values and Reasons
                            if (dtblMisingTable.Rows.Count > 0)
                            {
                                drowColl = dtblMisingTable.Select("FIELDID =" + strColumnID);
                                if (drowColl.Length > 0)
                                {
                                    if (drowMREColl[0][strColumnName].ToString().Trim() == string.Empty)
                                    {
                                        //xCNode.SelectSingleNode("mr_missingdata").InnerText = "0";
                                        xCNode.SelectSingleNode("missing_data/value").InnerText = Convert.ToString(drowColl[0]["MISSINGVALUE"]);
                                        xCNode.SelectSingleNode("missing_data/reason_value").InnerText = Convert.ToString(drowColl[0]["MISSINGREASON"]);
                                    }
                                }
                            }

                            //Setting Lock Status
                            if (intESignCount == 0)
                            {
                                drowColl = dtblLockStatus.Select(" FIELDID = '" + strColumnID + "' AND LOCKSTATUS = 'L' ");
                                if (drowColl.Length > 0)
                                {
                                    xCNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                                    xCNode.SelectSingleNode("mr_FldFreeze").InnerText = "0";
                                    //xCNode.SelectSingleNode("../mr_missingdata").InnerText = "0";
                                    //xCNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                                    //xCNode.SelectSingleNode("mr_Notes").InnerText = "0";
                                    //xCNode.SelectSingleNode("mr_attachments").InnerText = "0";
                                    xNode.SelectSingleNode("showedit").InnerText = "0";
                                    //xCNode.SelectSingleNode("froze").InnerText = "0";
                                    strStatus = "1";
                                }
                                else
                                    strStatus = "0";
                                xCNode.SelectSingleNode("locked").InnerText = strStatus;
                            }
                            else
                            {
                                xCNode.SelectSingleNode("locked").InnerText = "0";
                            }

                            //Setting Freeze Status
                            if (intESignCount == 0)
                            {
                                drowColl = dtblFreezeStatus.Select(" FIELDID = '" + strColumnID + "' AND FREEZESTATUS = 'Z' ");
                                if (drowColl.Length > 0)
                                {
                                    xCNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                                    //xCNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                                    //xCNode.SelectSingleNode("../mr_missingdata").InnerText = "0";
                                    //xCNode.SelectSingleNode("mr_FldMonitor").InnerText = "0";
                                    //xCNode.SelectSingleNode("mr_Notes").InnerText = "0";
                                    //xCNode.SelectSingleNode("mr_attachments").InnerText = "0";
                                    xNode.SelectSingleNode("showedit").InnerText = "0";
                                    strStatus = "1";
                                }
                                else
                                {
                                    strStatus = "0";
                                    xCNode.SelectSingleNode("froze").InnerText = strStatus;
                                }
                            }
                            else
                            {
                                xCNode.SelectSingleNode("froze").InnerText = "0";
                            }

                            //Setting Monitor Status

                            drowColl = dtblMonitorStatus.Select(" FIELDID = '" + strColumnID + "' AND MONITORSTATUS = 'M' ");
                            if (drowColl.Length > 0)
                            {
                                strStatus = "1";
                                xCNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                                xCNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                                xCNode.SelectSingleNode("mr_FldLock").InnerText = "0";
                                xCNode.SelectSingleNode("mr_FldGlobalUpdate").InnerText = "0";
                                xNode.SelectSingleNode("showedit").InnerText = "0";
                            }
                            else
                                strStatus = "0";
                            xCNode.SelectSingleNode("monitored").InnerText = strStatus;


                            string strColName = xCNode.SelectSingleNode("column_name").InnerText;
                            xCNode.SelectSingleNode("value").InnerText = drowMREColl[0][strColName].ToString();

                            //Code to check Section level Esign
                            if (strSecEsigStatus == "SD")
                            {
                                xCNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                                xCNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                                xNode.SelectSingleNode("showedit").InnerText = "0";
                            }

                            //Code to check Subject level Esign
                            if (strSubjectEsigStatus == "SD")
                            {
                                xCNode.SelectSingleNode("mr_QueryStatus").InnerText = "0";
                                xCNode.SelectSingleNode("mr_FldStatus").InnerText = "0";
                                xNode.SelectSingleNode("showedit").InnerText = "0";
                            }
                        }
                    }
                }
                xmlnode = objXmlDoc.SelectSingleNode("mr/crfobjectid");
                xmlnode.InnerText = pstrCRFObjectID;
                xmlnode = objXmlDoc.SelectSingleNode("mr/sectionid");
                xmlnode.InnerText = pstrSectionID;
                xmlnode = objXmlDoc.SelectSingleNode("mr/visitid");
                xmlnode.InnerText = pstrVisitID;
                xmlnode = objXmlDoc.SelectSingleNode("mr/showproperty");
                if (pstrSectionStatus == SectionStatus.Incomplete.ToString() || pstrSectionStatus == SectionStatus.Deleted.ToString() || pstrDelView == "Y" || strCallFrom == "EPRO")
                    xmlnode.InnerText = "0";
                else
                    xmlnode.InnerText = "1";
                if (strCallFrom == "EPRO")
                    xmlnode.InnerText = "0";
                string lstrSecPassStatus = string.Empty;
                objSecMgmt.GetPaperSubjectSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref lstrSecPassStatus);
                if (lstrSecPassStatus == "T")
                {
                    xmlnode.InnerText = "0";
                }
                if (dtblMREData.Rows.Count > 0)
                {
                    xmlnode = objXmlDoc.SelectSingleNode("mr/defaultrowcount");
                    xmlnode.InnerText = dtblMREData.Rows.Count.ToString();
                    xmlnode = objXmlDoc.SelectSingleNode("mr/submittedrowcount");
                    if (strCallFrom == "CRFPRINT")
                        xmlnode.InnerText = "0";
                    else
                        xmlnode.InnerText = dtblMREData.Rows.Count.ToString();
                }
                objXmlDoc.Save(objStream);

                objStream.Position = 0;
                XPathDocument oXPathDocument = new XPathDocument(objStream);

                pxslContainer.XPathNavigator = objXmlDoc.CreateNavigator();
                pxslContainer.DataBind();
                pxslContainer.Dispose();
                objXmlDoc = null;
                objStream.Close();
                objStream.Dispose();
            }
            catch (Exception exBindXSLContainer)
            {
                AccLogHandler.LogException(pstrTrialName, exBindXSLContainer);
            }
        }

        public void GetDefaultMRValue(string pstrTrialName, string pstrSectionName, string pstrVersionID, ref string lstrFieldInfo, ref string lstrFieldValues)
        {
            string lstrDataFilesPath = string.Empty;
            string strColName = string.Empty;
            string strColID = string.Empty;
            string strFieldValue = string.Empty;

            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                lstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                lstrDataFilesPath = lstrDataFilesPath + pstrTrialName + "\\DeployedForms\\";

                XmlDocument objXmlDoc = new XmlDocument();
                objXmlDoc.Load(lstrDataFilesPath + "MR-" + pstrSectionName + pstrVersionID + ".xml");
                XmlNode xmlMRnode = objXmlDoc.SelectSingleNode("mr");
                XmlNode xmlnode = xmlMRnode.SelectSingleNode("row");

                foreach (XmlNode xCNode in xmlnode.SelectNodes("column"))
                {
                    strColName = xCNode.SelectSingleNode("column_name").InnerText;
                    strColID = xCNode.SelectSingleNode("column_id").InnerText;
                    strFieldValue = xCNode.SelectSingleNode("value").InnerText;
                    lstrFieldInfo = lstrFieldInfo + "_" + strColName + "_" + strColID + "_~^|$";
                    lstrFieldValues = lstrFieldValues + strFieldValue + "~^|$";
                }
                lstrFieldInfo = lstrFieldInfo.TrimEnd('$');
                lstrFieldValues = lstrFieldValues.TrimEnd('$');
                lstrFieldInfo = lstrFieldInfo.TrimEnd('|');
                lstrFieldValues = lstrFieldValues.TrimEnd('|');
                lstrFieldInfo = lstrFieldInfo.TrimEnd('^');
                lstrFieldValues = lstrFieldValues.TrimEnd('^');
                lstrFieldInfo = lstrFieldInfo.TrimEnd('~');
                lstrFieldValues = lstrFieldValues.TrimEnd('~');
            }
            catch (Exception GetMRDefaultValue)
            {
                AccLogHandler.LogException(pstrTrialName, GetMRDefaultValue);
            }
        }
        public static string GetHtml(string xsltPath, string xml)
        {
            XmlDocument objXmlDoc = new XmlDocument();
            objXmlDoc.Load(xml);
            XmlNode testNode = objXmlDoc.SelectSingleNode("section/field[field_id=1201 or field_id=1202]");
            string strXML = "<section>";
            //XmlNodeList testNode = objXmlDoc.SelectNodes("section/field[field_id=1201]");
            strXML += testNode.OuterXml;
            strXML += "</section>";
            objXmlDoc.LoadXml(strXML);
            StringWriter writer = new StringWriter();
            XslCompiledTransform transform = new XslCompiledTransform();
            transform.Load(xsltPath);
            transform.Transform(objXmlDoc, null, writer);
            string strOutputHTML = writer.ToString();
            writer.Flush();
            writer.Close();
            return strOutputHTML;
        }

        public void GetImageMapField(string pstrTrialName, int pintCRFObjectID, int pintVisitID, int pintSectionID, int pintFieldID,
                     int pintVersionID, int pintMRRowID, ResolvePage penumResolvePage, ref string pstrField)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                CTAdmin objCTAdmin = new CTAdmin();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strDataFilesPath = string.Empty;
                string strTempPath = string.Empty;
                XmlDocument objXmlDoc = new XmlDocument();
                string strXMLPath = string.Empty;
                string strXSLPath = string.Empty;
                string strData = string.Empty;
                string strXML = string.Empty;
                string strMissingValue = string.Empty;
                string strMissingReason = string.Empty;
                string strSectionName = string.Empty;
                int lintFieldLoop = 0;
                int lintFieldID = 0;
                string lstrFieldName = string.Empty;
                objXmlDoc.XmlResolver = null;
                DataTable ldtblField = new DataTable();
                FieldManagement objFieldMgmt = new FieldManagement();

                strXML = "<section>" +
                "<section_id>" + pintSectionID.ToString() + "</section_id>" +
                "<visit_id>" + pintVisitID.ToString() + "</visit_id>";
                objFieldMgmt.GetImageFieldInfo(pstrTrialName, pintSectionID.ToString(), pintVersionID.ToString(), ref ldtblField);
                for (lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                {
                    lintFieldID = Convert.ToInt32(ldtblField.Rows[lintFieldLoop]["FIELDID"]);
                    lstrFieldName = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]);
                    if (lintFieldID > 700)
                        strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pintVersionID.ToString());
                    else
                        strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pintSectionID.ToString(), pintVersionID.ToString());

                    if (penumResolvePage != ResolvePage.Adjudication)
                    {
                        objSecMgmt.GetDataForField(pstrTrialName, pintCRFObjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(), pintMRRowID,
                                                   lstrFieldName, lintFieldID.ToString(), pintVersionID.ToString(), ref strData, ref strMissingValue, ref strMissingReason);
                    }

                    strDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");

                    strTempPath = pstrTrialName + "\\DeployedForms\\" + strSectionName.Trim() + pintVersionID.ToString();
                    strXMLPath = strDataFilesPath + strTempPath + ".xml";
                    strXSLPath = strDataFilesPath + strTempPath + ".xsl";

                    objXmlDoc.Load(strXMLPath);

                    XmlNodeList testNode = objXmlDoc.SelectNodes("section/field[field_id=" + lintFieldID.ToString() + "]");
                    for (int iter = 0; iter < testNode.Count; iter++)
                    {

                        XmlNode objXNode = testNode[iter].SelectSingleNode("fieldonly");
                        if (objXNode != null)
                            objXNode.InnerText = "Y";

                        objXNode = testNode[iter].SelectSingleNode("field_value");
                        if (objXNode != null)
                            objXNode.InnerText = strData.Trim();
                        objXNode = testNode[iter].SelectSingleNode("FieldImagePath");
                        if (objXNode != null)
                        {
                            if (objXNode.InnerText.Trim().Equals("Y"))
                            {
                                string strHost = System.Web.HttpContext.Current.Request.Url.Host;
                                objXNode.InnerText = "http://" + strHost + "/DataFiles/" + pstrTrialName + "/DeployedForms/images/";
                                //objXNode.InnerText = strDataFilesPath + pstrTrialName + "\\DeployedForms\\images\\";
                            }
                        }

                        strXML += testNode[iter].OuterXml;
                    }
                }

                if (pintMRRowID == 0)
                {
                    strXML += "</section>";
                }
                else
                {
                    strXML += "</mr>";
                }
                objXmlDoc.LoadXml(strXML);
                StringWriter writer = new StringWriter();
                XslCompiledTransform transform = new XslCompiledTransform();
                transform.Load(strXSLPath);
                transform.Transform(objXmlDoc, null, writer);
                string strOutputHTML = writer.ToString();
                writer.Flush();
                writer.Close();
                pstrField = strOutputHTML;
            }
            catch (Exception ExGetField)
            {
                throw ExGetField;
            }
        }

        public void GetField(string pstrTrialName, int pintCRFObjectID, int pintVisitID, int pintSectionID, DataTable pdtblField,
                             int pintVersionID, int pintMRRowID, ResolvePage penumResolvePage, ref string pstrField)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                CTAdmin objCTAdmin = new CTAdmin();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strDataFilesPath = string.Empty;
                string strTempPath = string.Empty;
                XmlDocument objXmlDoc = new XmlDocument();
                string strXMLPath = string.Empty;
                string strXSLPath = string.Empty;
                string strData = string.Empty;
                string strXML = string.Empty;
                string strMissingValue = string.Empty;
                string strMissingReason = string.Empty;
                string strSectionName = string.Empty;
                int lintFieldLoop = 0;
                int lintFieldID = 0;
                string lstrFieldName = string.Empty;
                objXmlDoc.XmlResolver = null;

                if (pintMRRowID == 0)
                {
                    strXML = "<section>" +
                    "<section_id>" + pintSectionID.ToString() + "</section_id>" +
                    "<visit_id>" + pintVisitID.ToString() + "</visit_id>";
                }
                else
                {
                    strXML = "<mr>" +
                    "<sectionid>" + pintSectionID.ToString() + "</sectionid>" +
                    "<visitid>" + pintVisitID.ToString() + "</visitid>";

                }
                for (lintFieldLoop = 0; lintFieldLoop < pdtblField.Rows.Count; lintFieldLoop++)
                {
                    lintFieldID = Convert.ToInt32(pdtblField.Rows[lintFieldLoop]["FIELDID"]);
                    lstrFieldName = Convert.ToString(pdtblField.Rows[lintFieldLoop]["FIELDNAME"]);
                    if (lintFieldID > 700)
                        strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pintVersionID.ToString());
                    else
                        strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pintSectionID.ToString(), pintVersionID.ToString());

                    if (penumResolvePage != ResolvePage.Adjudication)
                    {
                        objSecMgmt.GetDataForField(pstrTrialName, pintCRFObjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(), pintMRRowID,
                                                   lstrFieldName, lintFieldID.ToString(), pintVersionID.ToString(), ref strData, ref strMissingValue, ref strMissingReason);
                    }

                    strDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");

                    if (pintMRRowID == 0)
                    {
                        strTempPath = pstrTrialName + "\\DeployedForms\\" + strSectionName.Trim() + pintVersionID.ToString();
                        strXMLPath = strDataFilesPath + strTempPath + ".xml";
                        strXSLPath = strDataFilesPath + strTempPath + ".xsl";

                        objXmlDoc.Load(strXMLPath);

                        XmlNodeList testNode = objXmlDoc.SelectNodes("section/field[field_id=" + lintFieldID.ToString() + "]");
                        for (int iter = 0; iter < testNode.Count; iter++)
                        {

                            XmlNode objXNode = testNode[iter].SelectSingleNode("fieldonly");
                            if (objXNode != null)
                                objXNode.InnerText = "Y";

                            objXNode = testNode[iter].SelectSingleNode("field_value");
                            if (objXNode != null)
                                objXNode.InnerText = strData.Trim();
                            objXNode = testNode[iter].SelectSingleNode("FieldImagePath");
                            if (objXNode != null)
                            {
                                if (objXNode.InnerText.Trim().Equals("Y"))
                                {
                                    string strHost = System.Web.HttpContext.Current.Request.Url.Host;
                                    objXNode.InnerText = "http://" + strHost + "/DataFiles/" + pstrTrialName + "/DeployedForms/images/";
                                    //objXNode.InnerText = strDataFilesPath + pstrTrialName + "/DeployedForms/images/";
                                }
                            }

                            strXML += testNode[iter].OuterXml;
                        }
                    }
                    else
                    {
                        strTempPath = pstrTrialName + "\\DeployedForms\\";
                        strXMLPath = strDataFilesPath + strTempPath + "MR-" + strSectionName.Trim() + pintVersionID.ToString() + ".xml";
                        strXSLPath = strDataFilesPath + strTempPath + "MRSR-" + strSectionName.Trim() + pintVersionID.ToString() + ".xsl";

                        objXmlDoc.Load(strXMLPath);
                        strXML += "<row>";

                        XmlNode objXNode = objXmlDoc.SelectSingleNode("mr/row");
                        strXML += "<rowid>" + pintMRRowID.ToString() + "</rowid>";
                        XmlNode objColumnNode = objXNode.SelectSingleNode("column[column_id=" + lintFieldID.ToString() + "]");
                        objColumnNode.SelectSingleNode("fieldonly").InnerText = "Y";
                        objColumnNode.SelectSingleNode("value").InnerText = strData;
                        if (!strMissingValue.Equals(""))
                        {
                            objColumnNode.SelectSingleNode("value").InnerText = strMissingValue;
                            objColumnNode.SelectSingleNode("reason_value").InnerText = strMissingReason;
                        }
                        strXML += objColumnNode.OuterXml;
                        strXML += "</row>";
                    }
                }

                if (pintMRRowID == 0)
                {
                    strXML += "</section>";
                }
                else
                {
                    strXML += "</mr>";
                }
                objXmlDoc.LoadXml(strXML);
                StringWriter writer = new StringWriter();
                XslCompiledTransform transform = new XslCompiledTransform();
                transform.Load(strXSLPath);
                transform.Transform(objXmlDoc, null, writer);
                string strOutputHTML = writer.ToString();
                writer.Flush();
                writer.Close();
                pstrField = strOutputHTML;
            }
            catch (Exception ExGetField)
            {
                throw ExGetField;
            }
        }

        public void GetField(string pstrTrialName, int pintCRFObjectID, int pintVisitID, int pintSectionID, int pintFieldID,
                              int pintVersionID, int pintMRRowID, string pstrFieldName, ResolvePage penumResolvePage, ref string pstrField)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                CTAdmin objCTAdmin = new CTAdmin();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strDataFilesPath = string.Empty;
                string strTempPath = string.Empty;
                XmlDocument objXmlDoc = new XmlDocument();
                string strXMLPath = string.Empty;
                string strXSLPath = string.Empty;
                string strData = string.Empty;
                string strXML = string.Empty;
                string strMissingValue = string.Empty;
                string strMissingReason = string.Empty;
                string strSectionName = string.Empty;
                objXmlDoc.XmlResolver = null;
                string lstrFieldName = string.Empty;
                FieldManagement objFieldMgmt = new FieldManagement();
                string lstrControlType = string.Empty;
                string lstrCodeListName = string.Empty;
                string lstrDecodeValue = string.Empty;
                lstrControlType = objFieldMgmt.GetControlTypeForFieldID(pstrTrialName, pintSectionID, pintFieldID.ToString(), pintVersionID);
                bool lblnImageType = true;
                //if (penumResolvePage == ResolvePage.QueryResolve || penumResolvePage == ResolvePage.Adjudication)
                //    lblnImageType = false;
                //if (lblnImageType) 
                //{
                if (lstrControlType.ToUpper() == "IMAGEMAP")
                {
                    GetImageMapField(pstrTrialName, pintCRFObjectID, pintVisitID, pintSectionID, pintFieldID, pintVersionID, pintMRRowID, penumResolvePage, ref pstrField);
                    return;
                }
                //}
                if (pintFieldID > 700)
                    strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pintVersionID.ToString());
                else
                    strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pintSectionID.ToString(), pintVersionID.ToString());

                if (penumResolvePage != ResolvePage.Adjudication)
                {
                    if (lstrControlType.ToUpper() == "GROUPING SLIDER")
                    {
                        string lstrGroupSliderSQL = string.Empty;
                        lstrGroupSliderSQL = "SELECT SELECTEDFIELDVALUE FROM GROUPSLIDERFIELDVALUE WHERE CRFOBJECTID = " + pintCRFObjectID.ToString() + " AND VISITID = " + pintVisitID.ToString() + " AND SECTIONID = " + pintSectionID.ToString() + " AND FIELDID = " + pintFieldID.ToString() + " AND VERSIONID = " + pintVersionID.ToString();
                        strData = Convert.ToString(objDBHelper.ExecuteScalar(lstrGroupSliderSQL));
                    }
                    else
                    {
                        objSecMgmt.GetDataForField(pstrTrialName, pintCRFObjectID.ToString(), pintVisitID.ToString(), pintSectionID.ToString(), pintMRRowID,
                                                   pstrFieldName, pintFieldID.ToString(), pintVersionID.ToString(), ref strData, ref strMissingValue, ref strMissingReason);
                    }
                }

                strDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");

                if (pintMRRowID == 0)
                {
                    strTempPath = pstrTrialName + "\\DeployedForms\\" + strSectionName.Trim() + pintVersionID.ToString();
                    strXMLPath = strDataFilesPath + strTempPath + ".xml";
                    strXSLPath = strDataFilesPath + strTempPath + ".xsl";

                    objXmlDoc.Load(strXMLPath);
                    strXML = "<section>" +
                              "<section_id>" + pintSectionID.ToString() + "</section_id>" +
                              "<visit_id>" + pintVisitID.ToString() + "</visit_id>";

                    XmlNodeList testNode = objXmlDoc.SelectNodes("section/field[field_id=" + pintFieldID.ToString() + "]");
                    for (int iter = 0; iter < testNode.Count; iter++)
                    {
                        XmlNode objXNodeField = testNode[iter].SelectSingleNode("field_name");
                        lstrFieldName = objXNodeField.InnerText.Trim();
                        objXNodeField = testNode[iter].SelectSingleNode("codelist");
                        lstrCodeListName = objXNodeField.InnerText.Trim();
                        objXNodeField = testNode[iter].SelectSingleNode("columnname");
                        lstrDecodeValue = objXNodeField.InnerText.Trim();
                        XmlNode objXNode = testNode[iter].SelectSingleNode("fieldonly");
                        if (objXNode != null)
                            objXNode.InnerText = "Y";

                        objXNode = testNode[iter].SelectSingleNode("field_value");
                        if (objXNode != null)
                            objXNode.InnerText = strData.Trim();
                        objXNode = testNode[iter].SelectSingleNode("FieldImagePath");
                        if (objXNode != null)
                        {
                            if (objXNode.InnerText.Trim().Equals("Y"))
                            {
                                if (penumResolvePage != ResolvePage.QueryResolve && lstrControlType.ToUpper() == "IMAGEMAP")
                                {
                                    string strHost = System.Web.HttpContext.Current.Request.Url.Host;
                                    objXNode.InnerText = "http://" + strHost + "/DataFiles/" + pstrTrialName + "/DeployedForms/images/";
                                    //objXNode.InnerText = strDataFilesPath + pstrTrialName + "/DeployedForms/images/";
                                }
                            }
                        }
                        strXML += testNode[iter].OuterXml;
                    }
                    strXML += "</section>";
                }
                else
                {
                    strTempPath = pstrTrialName + "\\DeployedForms\\";
                    strXMLPath = strDataFilesPath + strTempPath + "MR-" + strSectionName.Trim() + pintVersionID.ToString() + ".xml";
                    strXSLPath = strDataFilesPath + strTempPath + "MRSR-" + strSectionName.Trim() + pintVersionID.ToString() + ".xsl";

                    objXmlDoc.Load(strXMLPath);
                    strXML = "<mr>" +
                              "<sectionid>" + pintSectionID.ToString() + "</sectionid>" +
                              "<visitid>" + pintVisitID.ToString() + "</visitid>" +
                              "<crfobjectid>" + pintCRFObjectID.ToString() + "</crfobjectid>" +
                              "<row>";

                    XmlNode objXNode = objXmlDoc.SelectSingleNode("mr/row");
                    strXML += "<rowid>" + pintMRRowID.ToString() + "</rowid>";
                    strXML += "<editrowid>" + pintMRRowID.ToString() + "</editrowid>";
                    strXML += "<disprowid>" + pintMRRowID.ToString() + "</disprowid>";
                    XmlNode objColumnNode = objXNode.SelectSingleNode("column[column_id=" + pintFieldID.ToString() + "]");
                    objColumnNode.SelectSingleNode("fieldonly").InnerText = "Y";
                    objColumnNode.SelectSingleNode("value").InnerText = strData;
                    if (!strMissingValue.Equals(""))
                    {
                        objColumnNode.SelectSingleNode("missing_data/value").InnerText = strMissingValue;
                        objColumnNode.SelectSingleNode("missing_data/reason_value").InnerText = strMissingReason;
                    }
                    strXML += objColumnNode.OuterXml;
                    strXML += "</row>";
                    strXML += "</mr>";
                }

                objXmlDoc.LoadXml(strXML);
                StringWriter writer = new StringWriter();
                XslCompiledTransform transform = new XslCompiledTransform();
                transform.Load(strXSLPath);
                transform.Transform(objXmlDoc, null, writer);
                string strOutputHTML = writer.ToString();
                StreamReader objStrmReader = null;
                string pstrSectionJS = string.Empty;
                strTempPath = pstrTrialName + "\\DeployedForms\\";
                objStrmReader = new StreamReader(strDataFilesPath + strTempPath + "ScriptFiles\\" + strSectionName.Trim() + pintVersionID + ".js");
                pstrSectionJS = "<script language='javascript'>" + objStrmReader.ReadToEnd() + "</script> ";
                objStrmReader.Close();
                strOutputHTML = pstrSectionJS + strOutputHTML;
                strOutputHTML = strOutputHTML.Replace("<script src=\"../css/annimg.js\" />", "<script src=\"../css/annimg.js\"></script>");
                strOutputHTML = strOutputHTML.Replace("<script src=\"../css/codebase/dhtmlxcommon.js\" />", "<script src=\"../css/codebase/dhtmlxcommon.js\"></script>");
                strOutputHTML = strOutputHTML.Replace("<script src=\"../css/codebase/dhtmlxslider.js\" />", "<script src=\"../css/codebase/dhtmlxslider.js\"></script>");
                strOutputHTML = strOutputHTML.Replace("<script src=\"../css/codebase/ext/dhtmlxslider_start.js\" />", "<script src=\"../css/codebase/ext/dhtmlxslider_start.js\"></script>");
                writer.Flush();
                writer.Close();
                //if ((penumResolvePage == ResolvePage.QueryResolve || penumResolvePage == ResolvePage.Adjudication) && lstrControlType.ToUpper() == "IMAGEMAP")
                //{
                //    strOutputHTML = lstrFieldName + "&#160;";
                //    lstrFieldName = lstrFieldName + pintSectionID.ToString() + pintVisitID.ToString();
                //    objFieldMgmt.GetDecodedValue(pstrTrialName, lstrCodeListName, ref lstrDecodeValue);
                //    if (Convert.ToString(strData.Trim()) == string.Empty)
                //    {
                //        strOutputHTML = strOutputHTML + "<INPUT TYPE=\"CHECKBOX\" class=\"checkbox\" VALUE=\"" + lstrDecodeValue.Trim() + "\" INDEX=\"0\" NAME=\"" + lstrFieldName + "\" ID=\"" + lstrFieldName + "\" />";
                //    }
                //    else
                //    {
                //        strOutputHTML = strOutputHTML + "<INPUT TYPE=\"CHECKBOX\" class=\"checkbox\" VALUE=\"" + lstrDecodeValue.Trim() + "\" INDEX=\"0\" CHECKED NAME=\"" + lstrFieldName + "\" ID=\"" + lstrFieldName + "\" />";
                //    }
                //}
                pstrField = strOutputHTML;
            }
            catch (Exception ExGetField)
            {
                throw ExGetField;
            }
        }

        public void CreateAuditTrail(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                                     string pstrFieldID, string pstrMRRowID, string pstrVersionID, string pstrLoginID,
                                     string pstrActionType, string pstrDeviceType, string pstrNewValue, string pstrOldValue,
                                     string pstrResourceID, string pstrComments, DBHelper pobjDBHelper, IDbTransaction pdbTrans)
        {
            try
            {
                AuditTrails objAudit = new AuditTrails();
                objAudit.LogCRFAuditTrails(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrMRRowID, pstrVersionID, pstrLoginID, pstrActionType,
                                           pstrDeviceType, pstrNewValue, pstrOldValue, pstrResourceID, pstrComments, pobjDBHelper, pdbTrans);

            }
            catch (Exception ExCreateAuditTrail)
            {
                throw ExCreateAuditTrail;
            }
        }

        public bool IsTrackHeaderDefined(string pstrTrialName, string pstrCRFObjectID, string pstrVersionID)
        {
            string strSQL = string.Empty;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pstrVersionID);
                strSQL = "SELECT COUNT(*) FROM CRF_" + strSectionName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='99' AND SECTIONID ='0'";
                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;
            }
            catch (Exception exIsTrackHeaderDefined)
            {
                throw exIsTrackHeaderDefined;
            }
        }

        public bool IsSectionsReceived(string pstrTrialName, string pstrCRFObjectID)
        {
            string strSQL = string.Empty;

            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFTRACKPAGESTATUS IN('1','5','6','8','9') AND CRFOBJECTID='" + pstrCRFObjectID + "'  AND SECTIONID <> 0";
                return Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL)) > 0 ? true : false;
            }
            catch (Exception exIsSectionsReceived)
            {
                throw exIsSectionsReceived;
            }
        }

        public void DeleteRowBeforeSubmit(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRTableName, string pstrRowIDs)
        {
            string strSQL = string.Empty;
            IDbTransaction objTrans = null;
            try
            {
                pstrRowIDs = pstrRowIDs.TrimEnd(',');
                string[] strarrRowIDs = pstrRowIDs.Split(',');
                if (strarrRowIDs.Length > 0)
                {
                    DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                    IDbConnection objConn = objDBHelper.GetConnObject();
                    objTrans = objConn.BeginTransaction();
                    foreach (string strRowID in strarrRowIDs)
                    {
                        strSQL = "DELETE FROM " + pstrMRTableName + " WHERE ROW_ID =" + strRowID + " AND CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                        objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                        strSQL = "UPDATE " + pstrMRTableName + " SET ROW_ID = ROW_ID-1 WHERE ROW_ID >" + strRowID + " AND CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                        objDBHelper.ExecuteNonQuery(strSQL, objTrans);
                    }
                    objTrans.Commit();
                }
            }
            catch (Exception exDeleteRow)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                throw exDeleteRow;
            }
        }

        public void DeleteRow(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID,
                              string pstrMRTableName, string pstrRowIDs, string pstrDelReason, string pstrSectionStatus)
        {
            string strSQL = string.Empty;
            IDbTransaction objTrans = null;
            bool blnStatus = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                Query objQuery = new Query();
                CRFHandler objCRFhandler = new CRFHandler();
                objCRFhandler.UpdateCRFDataDeleteStatus(pstrCRFObjectID, pstrVisitID, pstrSectionID, "", pstrRowIDs, objDBHelper, objTrans, "DELETEROW");
                strSQL = "UPDATE " + pstrMRTableName + " SET DELETED='Y' WHERE ROW_ID IN (" + pstrRowIDs + ") AND CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL);
                foreach (string strRowID in pstrRowIDs.Split(','))
                {
                    objQuery.DeleteRowQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, strRowID, "RES_MSG_QUERYCLOSEDDURINGDELETE", string.Empty, string.Empty, objDBHelper, objTrans, ref blnStatus, 'F');
                }
                if (!pstrRowIDs.Equals(string.Empty) && pstrSectionStatus != SectionStatus.Deleted.ToString() && pstrSectionStatus != SectionStatus.Incomplete.ToString())
                {
                    foreach (string strRowID in pstrRowIDs.Split(','))
                    {
                        CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, strRowID, pstrVersionID, pstrLoginID, "U", pstrDeviceType, string.Empty,
                                         string.Empty, "RES_LBL_ROWADELETEAFTERSUBMISSION", pstrDelReason, objDBHelper, objTrans);
                    }
                }
                objTrans.Commit();
            }
            catch (Exception exDeleteRow)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                throw exDeleteRow;
            }
        }

        public void GetAdjudicationSubjectList(string pstrTrialName, string pstrLoginID, ref DataTable pdtblAdjSubjectList)
        {
            string strSQL = string.Empty;

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                //strSQL = "SELECT DISTINCT SUBJECTID, CRFOBJECTID FROM " +
                //         " (SELECT SUBJECTID, A.CRFOBJECTID FROM CRFDATA A, CRFADJUDICATIONLOG  B,CRFPASSDETAIL C  WHERE A.CRFOBJECTID = B.CRFOBJECTID  AND A.CRFOBJECTID = C.CRFOBJECTID " +
                //         " AND B.CRFOBJECTID = C.CRFOBJECTID AND B.VISITID=C.VISITID AND B.SECTIONID=C.SECTIONID  AND C.LOGINID <> '" + pstrLoginID + "' " +
                //         "  UNION  " +
                //         " SELECT SUBJECTID, A.CRFOBJECTID FROM CRFDATA A, CRFMREADJUDICATIONLOG B,CRFPASSDETAIL C  WHERE A.CRFOBJECTID = B.CRFOBJECTID " +
                //         " AND A.CRFOBJECTID = C.CRFOBJECTID " +
                //         " AND B.CRFOBJECTID = C.CRFOBJECTID AND B.VISITID=C.VISITID AND B.SECTIONID=C.SECTIONID AND C.LOGINID  <> '" + pstrLoginID + "') A";

                strSQL = "SELECT DISTINCT CRFOBJ.CRFOBJECTID, CRFOBJ.SUBJECTID FROM ( SELECT DISTINCT(CRFA.CRFOBJECTID),CRFA.SUBJECTID, CRFAD.SECTIONID,CRFAD.VISITID FROM CRFDATA CRFA, " +
                            "CRFADJUDICATIONLOG CRFAD WHERE CRFA.CRFOBJECTID = CRFAD.CRFOBJECTID) CRFOBJ WHERE " +
                            "2 = (SELECT COUNT(*) FROM CRFPASSDETAIL CRFP WHERE " +
                            "CRFOBJ.CRFOBJECTID=CRFP.CRFOBJECTID AND CRFOBJ.SECTIONID=CRFP.SECTIONID AND " +
                            "CRFOBJ.VISITID=CRFP.VISITID AND CRFP.LOGINID <> '" + pstrLoginID + "')" +
                            "UNION " +
                            "SELECT DISTINCT CRFOBJ1.CRFOBJECTID, CRFOBJ1.SUBJECTID FROM ( " +
                            "SELECT DISTINCT(CRFA.CRFOBJECTID),CRFA.SUBJECTID, CRFMAD.SECTIONID,CRFMAD.VISITID FROM CRFDATA CRFA, " +
                            "CRFMREADJUDICATIONLOG CRFMAD WHERE CRFA.CRFOBJECTID = CRFMAD.CRFOBJECTID) CRFOBJ1 WHERE " +
                            "2 = (SELECT COUNT(*) FROM CRFPASSDETAIL CRFP1 WHERE " +
                            "CRFOBJ1.CRFOBJECTID=CRFP1.CRFOBJECTID AND CRFOBJ1.SECTIONID=CRFP1.SECTIONID AND " +
                            "CRFOBJ1.VISITID=CRFP1.VISITID AND CRFP1.LOGINID <> '" + pstrLoginID + "')";

                pdtblAdjSubjectList = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetSubjectSiteType)
            {
                throw ExGetSubjectSiteType;
            }
        }

        public void GetAllAggregateFormulas(string pstrTrialName, string pstrVisitID, string pstrSectionID, string pstrVersionID, ref DataTable pdtblAggFormuals)
        {
            string strSQL = string.Empty;

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSQL = " SELECT LABEL,FIELDNAME FROM DERIVEDFORMULA WHERE ALLROWS = '1' AND ISMR = '1'" +
                         " AND SectionID = " + pstrSectionID.ToString() +
                         " AND VersionID = " + pstrVersionID.ToString();

                pdtblAggFormuals = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetSubjectSiteType)
            {
                throw ExGetSubjectSiteType;
            }
        }

        public void GetAdjudicationSectionList(string pstrTrialName, string pstrCRFObjectID, ref DataTable pdtblAdjSectionList)
        {
            string strSQL = string.Empty;

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSQL = " SELECT DISTINCT B.VISITID, B.SECTIONID,D.VISITNAME,C.SECTIONLABEL,C.PAGENO, A.CRFOBJECTID, A.VERSIONID FROM CRFDATA A, CRFADJUDICATIONLOG B, ALLSECTIONLIST C, ALLVISITLIST D " +
                           " WHERE A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A.CRFOBJECTID = B.CRFOBJECTID  AND C.SECTIONID = B.SECTIONID AND D.VISITID = B.VISITID AND " +
                             " C.VERSIONID = A.CURRVERSIONID AND D.VERSIONID = A.CURRVERSIONID AND B.RESOLVESTATUS <> 'Y' UNION SELECT DISTINCT B1.VISITID, B1.SECTIONID,D1.VISITNAME,C1.SECTIONLABEL,C1.PAGENO, A1.CRFOBJECTID, A1.VERSIONID FROM CRFDATA A1, CRFMREADJUDICATIONLOG B1, ALLSECTIONLIST C1, ALLVISITLIST D1 " +
                           " WHERE A1.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A1.CRFOBJECTID = B1.CRFOBJECTID  AND C1.SECTIONID = B1.SECTIONID AND D1.VISITID = B1.VISITID AND " +
                             " C1.VERSIONID = A1.CURRVERSIONID AND D1.VERSIONID = A1.CURRVERSIONID AND B1.RESOLVESTATUS <> 'Y'";

                pdtblAdjSectionList = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetSubjectSiteType)
            {
                throw ExGetSubjectSiteType;
            }
        }
        public void GetDecodeValue(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, ref string strSelectedText)
        {
            string strSQL = string.Empty;

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL += "Select GetDecodeValue('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + pstrFieldID + "','" + strSelectedText + "') from dual";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL += "Select dbo.GetDecodeValue('" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','" + pstrFieldID + "','" + strSelectedText + "') ";

                strSelectedText = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetSubjectSiteType)
            {
                throw ExGetSubjectSiteType;
            }
        }


        public void GetAdjudicationLog(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, ref DataTable pdtblAdjSRE, ref DataTable pdtblAdjMRE)
        {
            string strSQL = string.Empty;

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                DataTable dtblTemp = new DataTable();
                DataTable dtblTemp1 = new DataTable();
                string strDefaultConnection = Configuration.DefaultConnection.ToUpper();

                strSQL = " SELECT A.FIELDID,FIELDNAME,FIELDLABEL,{0}GetDecodeValue(A.CRFOBJECTID,99,0,A.FIELDID,FIRSTENTRY) FIRSTENTRY," +
                         " {0}GetDecodeValue(A.CRFOBJECTID,99,0,A.FIELDID,SECONDENTRY) SECONDENTRY," +
                         " {0}GetDecodeValue(A.CRFOBJECTID,99,0,A.FIELDID,FINAL) FINAL,FIRSTENTRY FIRSTENTRYVAL,SECONDENTRY SECONDENTRYVAL,FINAL FINALVAL, " +
                         " '0' ROW_ID FROM CRFADJUDICATIONLOG A, ALLFIELDLIST B " +
                         " WHERE A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A.VISITID = '" + pstrVisitID + "'  AND A.SECTIONID='" + pstrSectionID + "'" +
                         " AND  B.SECTIONID = 0 " +
                         " AND A.FIELDID= B.FIELDID AND B.VERSIONID = '" + pstrVersionID + "' ORDER BY FIELDID ASC";

                if (strDefaultConnection == "ORACLE")
                    strSQL = string.Format(strSQL, string.Empty);

                if (strDefaultConnection == "SQLSERVER")
                    strSQL = string.Format(strSQL, "dbo.");

                pdtblAdjSRE = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT A.FIELDID,FIELDNAME,FIELDLABEL,{0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FIRSTENTRY) FIRSTENTRY," +
                         " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,SECONDENTRY)SECONDENTRY," +
                         " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FINAL) FINAL,FIRSTENTRY FIRSTENTRYVAL,SECONDENTRY SECONDENTRYVAL,FINAL FINALVAL, " +
                         " '0' ROW_ID FROM CRFADJUDICATIONLOG A, ALLFIELDLIST B WHERE " +
                         " A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A.VISITID = '" + pstrVisitID + "'   AND A.SECTIONID='" + pstrSectionID + "' " +
                         " AND  A.SECTIONID = B.SECTIONID " +
                         " AND A.FIELDID= B.FIELDID AND B.VERSIONID ='" + pstrVersionID + "' " +
                         " AND B.CONTROLTYPE != 'ImageMap' ORDER BY FIELDID ASC";

                if (strDefaultConnection == "ORACLE")
                    strSQL = string.Format(strSQL, string.Empty);

                if (strDefaultConnection == "SQLSERVER")
                    strSQL = string.Format(strSQL, "dbo.");

                dtblTemp = objDBHelper.FillDataTable(strSQL);

                strSQL = " SELECT ";
                if (strDefaultConnection == "SQLSERVER" && !blnImageCRFUpdate)
                    strSQL = strSQL + " TOP 1 ";
                strSQL = strSQL + "A.FIELDID,FIELDNAME,FIELDLABEL,{0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FIRSTENTRY) FIRSTENTRY,";
                strSQL = strSQL + " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,SECONDENTRY)SECONDENTRY,";
                strSQL = strSQL + " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FINAL) FINAL,FIRSTENTRY FIRSTENTRYVAL,SECONDENTRY SECONDENTRYVAL,FINAL FINALVAL, ";
                strSQL = strSQL + " '0' ROW_ID FROM CRFADJUDICATIONLOG A, ALLFIELDLIST B WHERE ";
                strSQL = strSQL + " A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A.VISITID = '" + pstrVisitID + "'   AND A.SECTIONID='" + pstrSectionID + "' ";
                strSQL = strSQL + " AND  A.SECTIONID = B.SECTIONID ";
                strSQL = strSQL + " AND A.FIELDID= B.FIELDID AND B.VERSIONID ='" + pstrVersionID + "' ";
                if (strDefaultConnection == strOracle && !blnImageCRFUpdate)
                    strSQL = strSQL + "AND ROWNUM = 1 ";
                strSQL = strSQL + " AND B.CONTROLTYPE = 'ImageMap' ORDER BY FIELDID ASC";

                if (strDefaultConnection == "ORACLE")
                    strSQL = string.Format(strSQL, string.Empty);

                if (strDefaultConnection == "SQLSERVER")
                    strSQL = string.Format(strSQL, "dbo.");

                dtblTemp1 = objDBHelper.FillDataTable(strSQL);
                pdtblAdjSRE.Merge(dtblTemp);
                pdtblAdjSRE.Merge(dtblTemp1);
                strSQL = " SELECT A.FIELDID, B.COLUMNNAME FIELDNAME,COLUMNLABEL FIELDLABEL,{0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FIRSTENTRY) FIRSTENTRY," +
                         " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,SECONDENTRY)SECONDENTRY, " +
                         " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FINAL) FINAL,FIRSTENTRY FIRSTENTRYVAL,SECONDENTRY SECONDENTRYVAL,FINAL FINALVAL, " +
                         " ROW_ID FROM CRFMREADJUDICATIONLOG A, ALLMRTABLECOLUMNDETAILS B , " +
                         " ALLMRTABLEDETAILS C WHERE  " +
                         " A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A.VISITID = '" + pstrVisitID + "'   AND A.SECTIONID='" + pstrSectionID + "' " +
                         " AND  A.SECTIONID = C.SECTIONID " +
                         " AND A.FIELDID= B.COLUMNID AND B.VERSIONID =1 " +
                         " AND B.TABLEID = C.TABLEID " +
                         " ORDER BY FIELDID ASC ";

                if (strDefaultConnection == "ORACLE")
                    strSQL = string.Format(strSQL, string.Empty);

                if (strDefaultConnection == "SQLSERVER")
                    strSQL = string.Format(strSQL, "dbo.");

                pdtblAdjMRE = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetSubjectSiteType)
            {
                throw ExGetSubjectSiteType;
            }
        }


        public void GetAdjImageFieldValue(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, ref DataTable pdtblAdjImageSRE)
        {
            string lstrSQL = string.Empty;

            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                DataTable dtblTemp = new DataTable();
                DataTable dtblTemp1 = new DataTable();
                string strDefaultConnection = Configuration.DefaultConnection.ToUpper();

                lstrSQL = " SELECT A.FIELDID,FIELDNAME,FIELDLABEL,{0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FIRSTENTRY) FIRSTENTRY," +
                         " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,SECONDENTRY)SECONDENTRY," +
                         " {0}GetDecodeValue(A.CRFOBJECTID,A.VISITID,A.SECTIONID,A.FIELDID,FINAL) FINAL,FIRSTENTRY FIRSTENTRYVAL,SECONDENTRY SECONDENTRYVAL,FINAL FINALVAL, " +
                         " '0' ROW_ID FROM CRFADJUDICATIONLOG A, ALLFIELDLIST B WHERE " +
                         " A.CRFOBJECTID = '" + pstrCRFObjectID + "' AND A.VISITID = '" + pstrVisitID + "'   AND A.SECTIONID='" + pstrSectionID + "' " +
                         " AND  A.SECTIONID = B.SECTIONID " +
                         " AND A.FIELDID= B.FIELDID AND B.VERSIONID ='" + pstrVersionID + "' " +
                         " AND B.CONTROLTYPE = 'ImageMap' ORDER BY FIELDID ASC";

                if (strDefaultConnection == "ORACLE")
                    lstrSQL = string.Format(lstrSQL, string.Empty);

                if (strDefaultConnection == "SQLSERVER")
                    lstrSQL = string.Format(lstrSQL, "dbo.");
                pdtblAdjImageSRE = objDBHelper.FillDataTable(lstrSQL);
            }
            catch (Exception ExGetAdjImageFieldValue)
            {
                throw ExGetAdjImageFieldValue;
            }
        }
        public void UpdateAdjResolveValue(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID,
                                          string pstrFinalValue, string pstrReason)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (Convert.ToInt32(pstrMRRowID) == 0)
                    strSQL = " UPDATE CRFADJUDICATIONLOG SET FINAL='" + pstrFinalValue + "', REASON = '" + pstrReason + "',  RESOLVESTATUS='Y' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND " +
                             " SECTIONID ='" + pstrSectionID + "' AND FIELDID ='" + pstrFieldID + "'";
                else
                    strSQL = " UPDATE CRFMREADJUDICATIONLOG SET FINAL='" + pstrFinalValue + "', REASON = '" + pstrReason + "', RESOLVESTATUS='Y' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND " +
                             " SECTIONID ='" + pstrSectionID + "' AND FIELDID ='" + pstrFieldID + "' AND ROW_ID ='" + pstrMRRowID + "'";

                objDBHelper.ExecuteNonQuery(strSQL);
            }
            catch (Exception ExUpdateAdjResolveValue)
            {
                AccLogHandler.LogException(pstrTrialName, ExUpdateAdjResolveValue);
            }
        }

        public void UpdateImageAdjResolveValue(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, int pintSelection, string pstrReason, DataTable pdtblImageField, DataTable pdtblField)
        {
            string strSQL = string.Empty;
            string lstrFinalValue = string.Empty;
            int lintFieldID = 0;
            int lintCount = 0;
            string lstrImageFieldIDs = string.Empty;
            int lintImgLoop = 0;
            try
            {
                for (lintImgLoop = 0; lintImgLoop < pdtblField.Rows.Count; lintImgLoop++)
                {
                    lstrImageFieldIDs = lstrImageFieldIDs + Convert.ToString(pdtblField.Rows[lintImgLoop]["FIELDID"]) + ",";
                }
                lstrImageFieldIDs = lstrImageFieldIDs.TrimEnd(',');
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                if (pintSelection == 3)
                {
                    for (lintImgLoop = 0; lintImgLoop < pdtblImageField.Rows.Count; lintImgLoop++)
                    {
                        lintFieldID = Convert.ToInt32(pdtblImageField.Rows[lintImgLoop]["FIELDID"]);
                        lstrFinalValue = Convert.ToString(pdtblImageField.Rows[lintImgLoop]["FINALVAL"]);
                        strSQL = "SELECT COUNT(*) FROM CRFADJUDICATIONLOG ";
                        strSQL = strSQL + "WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND " +
                                    " SECTIONID ='" + pstrSectionID + "' AND FIELDID ='" + lintFieldID.ToString() + "'";
                        lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                        if (lintCount > 0)
                        {
                            strSQL = " UPDATE CRFADJUDICATIONLOG SET FINAL='" + lstrFinalValue + "', REASON = '" + pstrReason + "', RESOLVESTATUS='Y' WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND " +
                                        " SECTIONID ='" + pstrSectionID + "' AND FIELDID ='" + lintFieldID.ToString() + "'";
                        }
                        else
                        {
                            strSQL = "INSERT INTO CRFADJUDICATIONLOG(CRFOBJECTID,VISITID,SECTIONID,FIRSTENTRY,SECONDENTRY,FINAL,RESOLVESTATUS,REASON,ISHEADERENTRY,FIELDID) ";
                            strSQL = strSQL + " VALUES(";
                            strSQL = strSQL + pstrCRFObjectID + ",";
                            strSQL = strSQL + pstrVisitID + ",";
                            strSQL = strSQL + pstrSectionID + ",'','',";
                            strSQL = strSQL + "'" + lstrFinalValue + "','Y',";
                            strSQL = strSQL + "'" + pstrReason + "','0',";
                            strSQL = strSQL + lintFieldID.ToString();
                            strSQL = strSQL + " )";
                        }
                        objDBHelper.ExecuteNonQuery(strSQL);
                    }
                }
                else
                {
                    strSQL = "UPDATE CRFADJUDICATIONLOG SET FINAL = ";
                    if (pintSelection == 1)
                        strSQL = strSQL + "FIRSTENTRY ";
                    else if (pintSelection == 2)
                        strSQL = strSQL + "SECONDENTRY ";
                    strSQL = strSQL + "WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID + " AND FIELDID IN (" + lstrImageFieldIDs + ")";
                    objDBHelper.ExecuteNonQuery(strSQL);
                }
            }
            catch (Exception ExUpdateAdjResolveValue)
            {
                AccLogHandler.LogException(pstrTrialName, ExUpdateAdjResolveValue);
            }
        }
        /*
-------------------------------------------------------------------------------------------------------------------------------------------------
Function Name : CloseAdjudication
Description : To Close Adjudication Info
Author : Prabhakaran.K
Arguments : 
Returns : 
-------------------------------------------------------------------------------------------------------------------------------------------------
*/
        public void CloseAdjudication(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID,
                                     string pstrVisitID, string pstrSectionID, string pstrVersionID)
        {
            string strSQL = string.Empty;
            string strMRTableName = string.Empty;
            string strMRTableID = string.Empty;
            IDbTransaction objTrans = null;
            string strSectionType = string.Empty;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strHeaderPassTableName = "CRF_" + objSecMgmt.GetSectionNameForSectionID(pstrTrialName, "0", pstrVersionID) + "_PASS";
                string strSREPassTableName = "CRF_" + objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID) + "_PASS";
                string strMREPassTableName = string.Empty;
                objSecMgmt.GetSectionType(pstrTrialName, pstrSectionID, pstrVersionID, ref strSectionType);
                if (strSectionType != SectionType.SRE.ToString())
                {
                    objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref strMRTableName, ref strMRTableID);

                    if (strMRTableName != string.Empty)
                    {
                        strMREPassTableName = strMRTableName + "_PASS";
                    }
                }
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();

                strSQL = "DELETE FROM CRFADJUDICATIONLOG WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "DELETE FROM CRFMREADJUDICATIONLOG WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "DELETE FROM CRFPASSDETAIL WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND " +
                         " PASSENTERED ='T'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "DELETE FROM CRFMISSINGFIELDS_PASS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "DELETE FROM " + strHeaderPassTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                strSQL = "DELETE FROM " + strSREPassTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                if (strMREPassTableName != string.Empty)
                {
                    strSQL = "DELETE FROM " + strMREPassTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                    objDBHelper.ExecuteNonQuery(strSQL, objTrans);
                }

                objSecMgmt.ResetSectionPassStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, objDBHelper, objTrans);

                CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, string.Empty, pstrVersionID, pstrLoginID,
                                 "U", pstrDeviceType, string.Empty, string.Empty, "RES_ADJ_CLOSED", string.Empty, objDBHelper, objTrans);
                objTrans.Commit();
            }
            catch (Exception ExCloseAdjudication)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExCloseAdjudication);
            }
        }

        private void CheckConditionalFlow(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,
                                          DataTable pdtblFieldList, DataTable pdtblData, string pstrVersionID, DBHelper pobjDBHelper, IDbTransaction pobjTrans,
                                          ref string pstrNextSectionID)
        {
            try
            {
                string strSQL = string.Empty;
                FieldManagement objFldMgmt = new FieldManagement();
                strSQL = " SELECT CONDITIONID,CONDITIONTEXT,YESSECTIONID,NOSECTIONID FROM CFORMFLOW WHERE VISITID=" + pstrVisitID +
                         " AND SECTIONID=" + pstrSectionID + " AND VERSIONID=" + pstrVersionID;

                DataTable dtblCFFlowRules = new DataTable();
                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblCFFlowRules.Load(objIDReader);
                objIDReader.Close();
                if (dtblCFFlowRules.Rows.Count == 0)
                    return;

                strSQL = " SELECT CONDITIONID,FIELDID,RULEOPERAND FROM CFFLOWRULESECTIONFIELDLIST WHERE VERSIONID=" + pstrVersionID;
                DataTable dtblCFFlowRuleFieldList = new DataTable();
                IDataReader objIDReader1 = pobjDBHelper.ExecuteDataReader(strSQL, objDBParam, pobjTrans);
                dtblCFFlowRuleFieldList.Load(objIDReader1);
                objIDReader1.Close();

                string strTempDataType = string.Empty;
                string strTempFieldName = string.Empty;
                string[,] lstrarrRule = null;
                int lintResult = 0;
                string lstrRuleResult = string.Empty;

                foreach (DataRow drow in dtblCFFlowRules.Rows)
                {
                    lintResult = 0;
                    lstrRuleResult = string.Empty;
                    DataRow[] drowColl = dtblCFFlowRuleFieldList.Select(" CONDITIONID= " + drow["CONDITIONID"].ToString());
                    lstrarrRule = new string[3, drowColl.Length];

                    for (int lintIter = 0; lintIter < drowColl.Length; lintIter++)
                    {
                        lstrarrRule[0, lintIter] = drowColl[lintIter]["RULEOPERAND"].ToString();
                        strTempFieldName += pdtblFieldList.Select(" FIELDID = '" + drowColl[lintIter]["FIELDID"].ToString() + "'")[0]["FIELDNAME"].ToString() + ",";
                        lstrarrRule[1, lintIter] = pdtblData.Rows[0][strTempFieldName.Trim().TrimEnd(',')].ToString();
                        strTempDataType = pdtblFieldList.Select(" FIELDID = '" + drowColl[lintIter]["FIELDID"].ToString() + "'")[0]["DATATYPE"].ToString();
                        lstrarrRule[2, lintIter] = strTempDataType;
                    }

                    CRuleInterpreter objRuleInterpret = new CRuleInterpreter();
                    objRuleInterpret.ExecuteRule(drow["CONDITIONTEXT"].ToString(), (object)lstrarrRule, out lintResult, out lstrRuleResult);

                    if (lintResult == 1)
                    {
                        if (drow["YESSECTIONID"].ToString().Equals("-1"))
                            pstrNextSectionID = pstrSectionID;
                        else
                            pstrNextSectionID = drow["YESSECTIONID"].ToString();
                    }
                    else
                    {
                        if (drow["NOSECTIONID"].ToString().Equals("-1"))
                            pstrNextSectionID = pstrSectionID;
                        else
                            pstrNextSectionID = drow["NOSECTIONID"].ToString();
                    }
                }
            }
            catch (Exception ExCheckConditionalFlow)
            {
                throw ExCheckConditionalFlow;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetReturnMessageForImport
        Description : returning the Message to Import Functionality
        Author : Balamurugan Velu
        Arguments : None
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public string GetReturnMessageForImport()
        {
            return strReturnMsgImport;
        }
        public void UpdateUserPref(string pstrTrialName, string pstrLoginID, string pstrVisitID, string pstrSectionID, string pstrColsToHide)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = " SELECT COUNT(*) CNT FROM CTUSERPREFERENCES WHERE LOGINID='" + pstrLoginID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "'";
                int intRecCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));

                if (intRecCount > 0)
                {
                    strSQL = " UPDATE CTUSERPREFERENCES SET HIDDENCOLS='" + pstrColsToHide + "' WHERE LOGINID='" + pstrLoginID + "' AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;
                }
                else
                {
                    strSQL = " INSERT INTO CTUSERPREFERENCES (LOGINID,VISITID,SECTIONID,HIDDENCOLS) VALUES('" + pstrLoginID + "'," + pstrVisitID + ", " + pstrSectionID + " , '" + pstrColsToHide + "')";
                }
                objDBHelper.ExecuteNonQuery(strSQL);
            }
            catch (Exception exUpdateUserPref)
            {
                AccLogHandler.LogException(pstrTrialName, exUpdateUserPref);
            }
        }

        public string[] GetUserPref(string pstrTrialName, string pstrLoginID, string pstrVisitID, string pstrSectionID)
        {
            string strSQL = string.Empty;
            string[] arrstrHiddenCols = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strSQL = " SELECT HIDDENCOLS FROM CTUSERPREFERENCES WHERE LOGINID='" + pstrLoginID + "' AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;
                object objHideCols = objDBHelper.ExecuteScalar(strSQL);
                if (objHideCols != null)
                {
                    arrstrHiddenCols = objHideCols.ToString().Split(',');
                }
                return arrstrHiddenCols;
            }
            catch (Exception exUpdateUserPref)
            {
                AccLogHandler.LogException(pstrTrialName, exUpdateUserPref);
                return null;
            }
        }

        public string[] GetUserPref(string pstrTrialName, string pstrLoginID, string pstrVisitID, string pstrSectionID, DBHelper pobjDBHelper)
        {
            string strSQL = string.Empty;
            string[] arrstrHiddenCols = null;
            try
            {
                strSQL = " SELECT HIDDENCOLS FROM CTUSERPREFERENCES WHERE LOGINID='" + pstrLoginID + "' AND VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;
                object objHideCols = pobjDBHelper.ExecuteScalar(strSQL);
                if (objHideCols != null)
                {
                    arrstrHiddenCols = objHideCols.ToString().Split(',');
                }
                return arrstrHiddenCols;
            }
            catch (Exception exUpdateUserPref)
            {
                AccLogHandler.LogException(pstrTrialName, exUpdateUserPref);
                return null;
            }
        }
        public string GetUIRulesforField(string pstrFieldName, string controlId, string controlType, string pstrFormName, string pstrTrialName, ref string pstrRuleText, ref string pstrDisableFields, ref string pstrRuleType)
        {
            try
            {
                //string fieldName = questionNode.SelectSingleNode("field_name").InnerText.ToLower();
                string fieldName = pstrFieldName;
                string sectionName = pstrFormName.ToLower();
                XmlNode[] uiRules = null;
                XmlDocument uiRulesDoc = new XmlDocument();
                GetUIRules(fieldName, pstrFormName, ref uiRules, pstrTrialName, controlId, controlType);
                string javascriptMethod = string.Empty;
                if (uiRules != null)
                {
                    for (int i = 0; i < uiRules.Length; i++)
                    {
                        if (uiRules[i] != null)
                        {

                            string ruleText = uiRules[i].SelectSingleNode("RuleText").InnerText.ToLower();
                            if (ruleText.Contains(sectionName + "." + fieldName))
                            {
                                ruleText = ruleText.Replace(sectionName + "." + fieldName, "ruletext");
                                pstrRuleText = ruleText;
                            }
                            else
                                pstrRuleText = uiRules[i].SelectSingleNode("RuleText").InnerText;
                            string sectionID = uiRules[i].SelectSingleNode("SectionID").InnerText;
                            string disableFields = uiRules[i].SelectSingleNode("DisableFileds").InnerText;
                            string RuleType = uiRules[i].SelectSingleNode("RuleType").InnerText;
                            //javascriptMethod = "UIRules('" + controlId + "','" + ruleText + "','" + disableFields + "','" + sectionID + "','" + controlType + "')";

                            pstrDisableFields = disableFields;
                            pstrRuleType = RuleType;
                        }
                    }
                }
                return javascriptMethod;
            }
            catch
            {
                throw;
            }
        }
        public void GetFieldInfo(string pstrTrialName, string pstrSectionID, string pstrFieldList, string pstrVersionID, ref DataTable pdtblFieldInfo)
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                string strSelectQuery = "SELECT FIELDID, FIELDNAME, CONTROLTYPE FROM ALLFIELDLIST WHERE ALLFIELDLIST.SECTIONID = '" + pstrSectionID + "' AND FIELDID IN (" + pstrFieldList + ") AND VERSIONID = '" + pstrVersionID + "'";
                pdtblFieldInfo = objDBHelper.FillDataTable(strSelectQuery);
            }
            catch (Exception ExGetFieldInfo)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetFieldInfo);
            }
        }

        public void GetUIRules(string fieldName, string section, ref XmlNode[] fieldRuleList, string pstrTrialName, string controlId, string controlType)
        {
            try
            {
                string strBasePath = string.Empty;
                XmlDocument uiRules = new XmlDocument();
                CTAdmin objCTAdmin = new CTAdmin();
                strBasePath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                string xmlFilePath = strBasePath + pstrTrialName + "/" + "DeployedForms\\UIRules.xml";
                if (File.Exists(xmlFilePath))
                {
                    FileStream stream = new FileStream(xmlFilePath, FileMode.Open, FileAccess.Read);
                    uiRules.Load(xmlFilePath);
                    XmlNodeList ruleList = uiRules.SelectNodes("//Rule");
                    int maxRows = ruleList.Count;
                    fieldRuleList = new XmlNode[ruleList.Count];
                    int i = 0;
                    foreach (XmlNode xmlNode in ruleList)
                    {
                        string ruleText = xmlNode.SelectSingleNode("RuleText").InnerText.ToLower();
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
                        if (!string.IsNullOrEmpty(compOperator))
                        {
                            string[] result = ruleText.Split(new string[] { compOperator }, StringSplitOptions.None);
                            if (result[0].Trim().ToLower() == field.ToLower())
                            {
                                string modifiedrule = string.Empty;
                                if (controlType.ToLower() == "radio")
                                    modifiedrule = "parseInt(radioval)";
                                else
                                    modifiedrule = "document.getElementById(\"" + controlId + "\").value";
                                string lstrReplace = string.Empty;
                                lstrReplace = modifiedrule + compOperator + result[1];
                                xmlNode.ChildNodes[2].InnerText = lstrReplace;
                                fieldRuleList[i++] = xmlNode;
                            }
                        }
                        else
                        {
                            if (ruleText.ToLower().Contains(field.ToLower()))
                            {
                                string modifiedrule = string.Empty;
                                if (controlType.ToLower() == "radio")
                                    modifiedrule = "parseInt(radioval)";
                                else
                                    modifiedrule = "document.getElementById(\"" + controlId + "\").value";
                                //xmlNode.ChildNodes[2].InnerText = xmlNode.ChildNodes[2].InnerText.ToLower();
                                string lstrReplace = xmlNode.ChildNodes[2].InnerText.Replace(field.ToLower(), modifiedrule);
                                xmlNode.ChildNodes[2].InnerText = lstrReplace;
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

        public void GetLockedFieldList(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblLockedField, DBHelper pobjDBHelper)
        {
            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT AFL.FIELDNAME FROM ALLFIELDLIST AFL,FIELDLOCK FL ";
                strSQL += "WHERE FL.CRFOBJECTID='" + pstrCRFObjectID + "' AND FL.VISITID='" + pstrVisitID + "' AND FL.SECTIONID='" + pstrSectionID + "'";
                strSQL += " and FL.LOCKSTATUS = 'L' AND AFL.SECTIONID = FL.SECTIONID AND AFL.FIELDID = FL.FIELDID";
                pdtblLockedField = pobjDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetLockedFieldList)
            {
                throw ExGetLockedFieldList;
            }
        }

        public void GetFreezeFieldList(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, ref DataTable pdtblFreezeField, DBHelper pobjDBHelper)
        {
            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT AFL.FIELDNAME FROM ALLFIELDLIST AFL,FIELDFREEZE FF ";
                strSQL += "WHERE FF.CRFOBJECTID='" + pstrCRFObjectID + "' AND FF.VISITID='" + pstrVisitID + "' AND FF.SECTIONID='" + pstrSectionID + "'";
                strSQL += " and FF.FREEZESTATUS = 'Z' AND AFL.SECTIONID = FF.SECTIONID AND AFL.FIELDID = FF.FIELDID";
                pdtblFreezeField = pobjDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetFreezeFieldList)
            {
                throw ExGetFreezeFieldList;
            }
        }

        public bool IsMrRowLockedOrFreeze(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMrTableName, string pstrMrRowID, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                //DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string strSQL = " SELECT COUNT(*) FROM " + pstrMrTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'";
                strSQL += " AND ROW_ID = '" + pstrMrRowID + "' AND (LOCKSTATUS = 'L' or FREEZESTATUS = 'Z')";
                int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                if (intCount == 0)
                    return false;
                else
                    return true;
            }
            catch (Exception ExGetLockedFieldList)
            {
                throw ExGetLockedFieldList;
            }
        }

        private void ClearData(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string pstrMRETableName,
                                       DataTable pdtblMREData, DataTable pdtblMREFieldList, DBHelper pobjDBHelper, IDbTransaction pobjTrans, DataTable pdtblRowLabelDet, ref bool pblnIncData)
        {
            string strSQL = string.Empty;
            int intCount = 0;
            string strFieldNames = string.Empty;
            string strFieldValues = string.Empty;
            string strTempFieldValue = string.Empty;
            string strPureMRE = "YES";
            try
            {
                if (!pstrMRETableName.Equals("") && pdtblMREData != null)
                {
                    string[] strarrRowLabelValues = null;
                    if (pdtblRowLabelDet != null)
                    {
                        if (pdtblRowLabelDet.Rows.Count > 0)
                            strarrRowLabelValues = pdtblRowLabelDet.Rows[0]["ROWLABELVALUE"].ToString().Split(';');
                    }
                    for (int iter = 0; iter < pdtblMREData.Rows.Count; iter++)
                    {
                        string strMRRowID = pdtblMREData.Rows[iter]["ROW_ID"].ToString();
                        string strRowLabelValue = string.Empty;
                        if (strarrRowLabelValues != null)
                        {
                            if (strarrRowLabelValues.Length > iter)
                                strRowLabelValue = strarrRowLabelValues[iter];
                            else
                                strRowLabelValue = strarrRowLabelValues[0];
                        }

                        //Verify whether particular row is locked or Frozen
                        bool bRowLocked = IsMrRowLockedOrFreeze(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRETableName, strMRRowID, pobjDBHelper, pobjTrans);

                        if (bRowLocked == false)
                        {
                            //Insert the Value for MR Rows
                            //CRFVisitFields entry

                            strSQL = "SELECT COUNT(*) FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "'  AND ROW_ID = " + strMRRowID;
                            intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                            strFieldNames = "";
                            strFieldValues = "";
                            strTempFieldValue = "";
                            strSQL = "UPDATE " + pstrMRETableName + " SET ";
                            int iSkipColumn = 0;
                            foreach (DataColumn objDCol in pdtblMREData.Columns)
                            {
                                iSkipColumn++;
                                if (iSkipColumn < 14) //Skip First Columns.
                                    continue;
                                strSQL += objDCol.ColumnName + " = ";
                                if (!strTempFieldValue.Equals(""))
                                {
                                    strSQL += "NULL,";
                                }
                                else
                                {
                                    pblnIncData = true;
                                    strSQL += "NULL,";
                                }
                            }
                            strSQL = strSQL.TrimEnd(',');
                            strSQL += " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'  AND ROW_ID=" + strMRRowID;
                            if (strDeviceType == "UTB")
                            {
                                if (strReturnMsgImport == "" || strPureMRE == "Yes")
                                    strReturnMsgImport = "Successfully updated the data";
                            }
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                        }
                    }
                }

            }
            catch (Exception exInsertSectionData)
            {
                if (strDeviceType == "UTB")
                    strReturnMsgImport = "Failure";
                throw exInsertSectionData;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : MREClearData
        Description : Clearing the MRE Data
        Author : Balamurugan Velu
        Arguments : None
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void MREClearData(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrVersionID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRETableName, DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            try
            {
                string strSQL = string.Empty;
                string strFieldNames = string.Empty;
                string strFieldValues = string.Empty;
                string strTempFieldValue = string.Empty;
                SectionManagement objSecMgmt = new SectionManagement();
                EventNotifier objEventNotify = new EventNotifier();
                DataTable dtblMREOldData = new DataTable();
                DataTable dtblMREMissingOldData = new DataTable();

                DataTable pdtblMREData = new DataTable();
                FieldManagement objFldMgmt = new FieldManagement();
                DataTable dtblMREFieldList = new DataTable();
                GlobalizationManager objGlobal = new GlobalizationManager();
                string strResourceValue = string.Empty;
                string strResourceDesc = string.Empty;
                bool blnIncData = true;

                AuditFlag enumAudit = AuditFlag.UIRuleExecution;
                VisitManagement objVisitMgmt = new VisitManagement();
                DataTable dtblCSRules = new DataTable();
                Query objQuery = new Query();
                strDeviceType = "System";
                objSecMgmt.GetCSRules(pstrTrialName, pstrVisitID, pstrSectionID, pstrVersionID, pobjDBHelper, ref dtblCSRules);

                objFldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtblMREFieldList);

                DBParameterCollection objDBParam = new DBParameterCollection();
                IDataReader objIDReader = pobjDBHelper.ExecuteDataReader("SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'", objDBParam, pobjTrans);
                dtblMREOldData.Load(objIDReader);
                objIDReader.Close();

                //dtblMREOldData = pobjDBHelper.FillDataTable("SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'");
                //dtblMREMissingOldData = pobjDBHelper.FillDataTable("SELECT * FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID > 0");
                objIDReader = pobjDBHelper.ExecuteDataReader("SELECT * FROM CRFMISSINGFIELDS WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "' AND ROW_ID > 0", objDBParam, pobjTrans);
                dtblMREMissingOldData.Load(objIDReader);
                objIDReader.Close();

                ClearData(pstrTrialName, pstrLoginID, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrMRETableName, dtblMREOldData,
                                  dtblMREFieldList, pobjDBHelper, pobjTrans, null, ref blnIncData);


                //pdtblMREData = pobjDBHelper.FillDataTable("SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'");
                objIDReader = pobjDBHelper.ExecuteDataReader("SELECT * FROM " + pstrMRETableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID='" + pstrSectionID + "'", objDBParam, pobjTrans);
                pdtblMREData.Load(objIDReader);
                objIDReader.Close();

                //Audit entries for field data.
                CreateAuditTrailEntries(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, pstrLoginID, "System", null,
                                        pdtblMREData, null, null, null, dtblMREOldData, null, dtblMREMissingOldData,
                                        null, dtblMREFieldList, pobjDBHelper, pobjTrans, enumAudit);
                if (strDeviceType != "UTB")
                {

                    //1000;EDITCHECKS;CRFOBJECTID;TRIALNAME;VISITID;SECTIONID;FIELDID;FLAG
                    string strQueueMessage = "1000;EDITCHECKS;" + pstrCRFObjectID + ";" + pstrTrialName + ";" + pstrVisitID + ";" + pstrSectionID + ";0;0";
                    objEventNotify.PostMessage(pstrTrialName, QueueName.EventQueue, strQueueMessage);
                }

            }
            catch (Exception exSubmitChangeData)
            {
                if (strDeviceType == "UTB")
                    strReturnMsgImport = "Failure";
                pobjTrans.Rollback();
                AccLogHandler.LogException(pstrTrialName, exSubmitChangeData);
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : DeleteMRERows
       Description : Clearing the MRE Data
       Author : Vasanth
       Arguments : None
       Returns : string
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public void DeleteMRERows(string pstrTrialName, string pstrLanguage, string pstrVersionID, string pstrLoginID, string pstrDeviceType, string pstrDelReason, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrMRTableName)
        {
            string strSQL = string.Empty;
            IDbTransaction objTrans = null;
            try
            {

                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                SectionManagement objSecMgmt = new SectionManagement();
                DataTable dtMREData = new DataTable();
                objSecMgmt.GetMREData(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrMRTableName, string.Empty, ref dtMREData);
                Query objQuery = new Query();
                bool blnStatus = false;
                foreach (DataRow rowR in dtMREData.Rows)
                {
                    objQuery.DeleteRowQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, rowR["Row_ID"].ToString(), "RES_MSG_QUERYCLOSEDDURINGDRESUBMIT", string.Empty, string.Empty, objDBHelper, objTrans, ref blnStatus, 'F');
                }
                strSQL = "DELETE FROM " + pstrMRTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL, objTrans);
                CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, string.Empty, pstrVersionID, pstrLoginID, "U", pstrDeviceType, string.Empty,
                                         string.Empty, "RES_LBL_CHANGEDATA", pstrDelReason, objDBHelper, objTrans);
                objTrans.Commit();
            }
            catch (Exception exDeleteRow)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                throw exDeleteRow;
            }
        }


        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetConfigurationData
      Description : Get the trialConfig data
      Author : Prakash Natarajan
      Arguments : pstrTrialName
      Returns : string
      --------------------------------------------------------------------------------------------------------------------------------
      */
        public static string GetMREASSREConfigurationData(string pstrTrialName)
        {
            string lstrResult = string.Empty;
            try
            {
                XmlDocument lxmlConfigFile = new XmlDocument();
                Common objCommon = new Common();
                objCommon.GetDataFromConfig(pstrTrialName, ref lxmlConfigFile);
                XmlNode lobjXmlNodeshowmreassre = lxmlConfigFile.SelectSingleNode("configuration/crf/showmreassre");
                if (lobjXmlNodeshowmreassre != null)
                    lstrResult = Convert.ToString(lobjXmlNodeshowmreassre.InnerText).ToUpper();
            }
            catch (Exception ex)
            {
                throw;
            }
            return lstrResult;
        }


        /*
-------------------------------------------------------------------------------------------------------------------------------------------------
Function Name : CreateMissingDataEntriesMRASSRE
Description : To create missing data entries MRASSRE
Author : Prakash Natarajan
Arguments : string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData,
            DataTable pdtblSREFieldList, string pstrMRRowID, string pstrPrevPass, DBHelper pobjDBHelper, IDbTransaction pobjTrans, string strloginid
Returns : 
-------------------------------------------------------------------------------------------------------------------------------------------------
*/
        public void CreateMissingDataEntriesMRASSRE(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData,
                                          DataTable pdtblSREFieldList, string pstrMRRowID, string pstrPrevPass, DBHelper pobjDBHelper, IDbTransaction pobjTrans, string strloginid = "")
        {
            string strPassSuffix = "_PASS";
            string strMissingFldTableName = "CRFMISSINGFIELDS";
            string lstrQuery = string.Empty;
            try
            {
                if (pstrPrevPass.Equals("O"))
                {
                    strMissingFldTableName += strPassSuffix;
                }

                int intCount = 0;
                string strSQL = string.Empty;
                DataTable dtblSREOldMissingEntry = null;
                DataTable dtblMREOldMissingEntry = null;
                if (pdtblSREMissingData != null)
                {
                    dtblSREOldMissingEntry = new DataTable();
                    DBParameterCollection objDBParam = new DBParameterCollection();
                    lstrQuery = string.Empty;
                    lstrQuery = "SELECT * FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " + " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID < 1";
                    IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(lstrQuery, objDBParam, pobjTrans);
                    dtblSREOldMissingEntry.Load(objIDReader);
                    objIDReader.Close();
                    foreach (DataRow drow in dtblSREOldMissingEntry.Rows)
                    {
                        DataRow[] drTmp = pdtblSREFieldList.Select(" FIELDID = '" + drow["FIELDID"].ToString() + "' ");
                        string strFieldName = string.Empty;
                        if (drTmp != null && drTmp.Count() > 0)
                        {
                            strFieldName = drTmp[0]["FIELDNAME"].ToString();
                            DataRow[] drowColl = pdtblSREMissingData.Select(" FIELDNAME = '" + strFieldName + "'");
                            if (drowColl.Length == 0)
                            {
                                strSQL = "DELETE FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                         " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID='" + drow["FIELDID"].ToString() + "'";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            }
                        }
                    }

                }
                if (pdtblMREMissingData != null)
                {
                    dtblMREOldMissingEntry = new DataTable();
                    DBParameterCollection objDBParam = new DBParameterCollection();
                    lstrQuery = string.Empty;
                    lstrQuery = "SELECT * FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " + " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID=" + pstrMRRowID;
                    IDataReader objIDReader = pobjDBHelper.ExecuteDataReader(lstrQuery, objDBParam, pobjTrans);
                    dtblMREOldMissingEntry.Load(objIDReader);
                    objIDReader.Close();

                    foreach (DataRow drow in dtblMREOldMissingEntry.Rows)
                    {
                        DataRow[] drowColl = pdtblMREMissingData.Select("FIELDID= '" + drow["FIELDID"].ToString() + "'");
                        if (drowColl.Length > 0)
                        {
                            strSQL = "DELETE FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                     " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID='" + pstrMRRowID + "' AND FIELDID= '" + drow["FIELDID"].ToString() + "'";
                            pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                        }

                    }

                }

                if (pdtblSREMissingData != null)
                {
                    if (pdtblSREMissingData.Rows.Count > 0)
                    {
                        foreach (DataRow drow in pdtblSREMissingData.Rows)
                        {
                            string strFieldID = pdtblSREFieldList.Select(" FIELDNAME = '" + drow["FIELDNAME"].ToString() + "'")[0]["FIELDID"].ToString();
                            strSQL = " SELECT COUNT(*) FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                     " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND FIELDID='" + strFieldID + "'";
                            intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));
                            if (intCount == 0)
                            {
                                strSQL = "INSERT INTO " + strMissingFldTableName + " (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) VALUES " +
                                         "(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + "," + strFieldID + ",0, " +
                                         "'" + drow["MISSINGREASON"].ToString() + "','" + drow["MISSINGVALUE"].ToString() + "')";
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            }
                            else
                            {
                                strSQL = " UPDATE " + strMissingFldTableName + " SET MISSINGREASON='" + drow["MISSINGREASON"].ToString() + "', MISSINGVALUE='" + drow["MISSINGVALUE"].ToString() + "' " +
                                         " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND FIELDID=" + strFieldID;
                                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                            }
                        }
                    }
                }

                if (pdtblMREMissingData != null)
                {
                    Query objQuery = new Query();
                    if (pdtblMREMissingData.Rows.Count > 0)
                    {
                        foreach (DataRow drow in pdtblMREMissingData.Rows)
                        {
                            string strColumnID = string.Empty;
                            if (drow.Table.Columns.Contains("FIELDID"))
                                strColumnID = Convert.ToString(drow["FIELDID"]);

                            string strMRRowID = drow["ROW_ID"].ToString();
                            string strMRTableQuery = "SELECT FIELDID FROM ALLFIELDLIST  WHERE SECTIONID ='" + pstrSectionID + "' AND DATATYPE ='M'";
                            string strMRTableID = Convert.ToString(pobjDBHelper.ExecuteScalar(strMRTableQuery, pobjTrans));

                            if (strColumnID != string.Empty)  //checking the particular field is columnid or MR Tableid.
                            {
                                //This is for Field Level Missing for MRE COlumns
                                strSQL = " SELECT COUNT(*) FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                         " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID='" + strMRRowID + "' AND FIELDID='" + strColumnID + "'";
                                intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                                if (intCount == 0)
                                {
                                    strSQL = "INSERT INTO " + strMissingFldTableName + " (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) VALUES " +
                                             "(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + ",'" + strColumnID + "','" + strMRRowID + "', " +
                                             "'" + drow["MISSINGREASON"].ToString() + "','" + drow["MISSINGVALUE"].ToString() + "')";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                    // objQuery.CloseQueriesDuringMREMissing(strloginid, pstrCRFObjectID, pstrVisitID, pstrSectionID, strColumnID, strMRRowID, "ROW", pobjDBHelper, pobjTrans);
                                }
                                else
                                {
                                    strSQL = " UPDATE " + strMissingFldTableName + " SET MISSINGREASON='" + drow["MISSINGREASON"].ToString() + "', MISSINGVALUE='" + drow["MISSINGVALUE"].ToString() + "' " +
                                             " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND ROW_ID='" + strMRRowID + "' AND FIELDID='" + strColumnID + "'";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                }

                            }
                            else
                            {
                                strSQL = " SELECT COUNT(*) FROM " + strMissingFldTableName + " WHERE CRFOBJECTID='" + pstrCRFObjectID + "' " +
                                         " AND VISITID = '" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "' AND ROW_ID='" + strMRRowID + "'";
                                intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strSQL, pobjTrans));

                                if (intCount == 0)
                                {
                                    strSQL = "INSERT INTO " + strMissingFldTableName + " (CRFOBJECTID,VISITID,SECTIONID,FIELDID,ROW_ID,MISSINGREASON,MISSINGVALUE) VALUES " +
                                             "(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + ",'" + strMRTableID + "','" + strMRRowID + "', " +
                                             "'" + drow["MISSINGREASON"].ToString() + "','" + drow["MISSINGVALUE"].ToString() + "')";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                    objQuery.CloseQueriesDuringMREMissing(strloginid, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", strMRRowID, "ROW", pobjDBHelper, pobjTrans);
                                }
                                else
                                {
                                    strSQL = " UPDATE " + strMissingFldTableName + " SET MISSINGREASON='" + drow["MISSINGREASON"].ToString() + "', MISSINGVALUE='" + drow["MISSINGVALUE"].ToString() + "' " +
                                             " WHERE CRFOBJECTID=" + pstrCRFObjectID + " AND VISITID=" + pstrVisitID + " AND SECTIONID=" + pstrSectionID + " AND ROW_ID='" + strMRRowID + "'";
                                    pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception exCreateMissingDataEntries)
            {
                throw exCreateMissingDataEntries;
            }
        }
        /*
        -------------------------------------------------------------------------------------------------------------------------------------------------
        Function Name : MREAutoPopulation
        Description :  MRE AutoPopulation from other visit
        Author : PY
        Arguments : string pstrTrialName, string pstrCRFObjectID, string pstrSectionID, string pstrVisitID, string pstrMRTableName, string strSearchString, DataTable dtMREData
        Returns : 
        -------------------------------------------------------------------------------------------------------------------------------------------------
        */
        private void MREAutoPopulation(string pstrTrialName, string pstrCRFObjectID, string pstrSectionID, string pstrVisitID, string pstrMRTableName, string strSearchString, ref DataTable dtMREData)
        {
            try
            {
                string strFieldId = string.Empty;
                string strFieldName = string.Empty;
                string strPrePopVisitID = string.Empty;
                string strMode = string.Empty;
                SectionManagement objSecMgmt = new SectionManagement();
                Common objCommon = new Common();
                XmlDocument objXMLDoc = new XmlDocument();
                objCommon.GetDataFromConfig(pstrTrialName, ref objXMLDoc);
                XmlNodeList objXmlNodeLst = objXMLDoc.SelectNodes("configuration/MREAutoPopulate/Customization");
                if (objXmlNodeLst != null)
                {
                    foreach (XmlNode xmlCustomization in objXmlNodeLst)
                    {
                        string strCustomization = xmlCustomization.InnerText;
                        string[] CustomizationArr = strCustomization.Split(',');
                        string strCustVisitID = CustomizationArr[0].Substring(8);
                        string strCustSectionID = CustomizationArr[1].Substring(10);
                        strMode = string.Empty;
                        if (CustomizationArr.Length > 3)
                        {
                            strFieldId = CustomizationArr[3].Substring(8);
                            strFieldName = CustomizationArr[4].Substring(10);
                            strMode = CustomizationArr[5].Substring(5);
                        }
                        if (pstrVisitID == strCustVisitID && pstrSectionID == strCustSectionID)
                        {
                            strPrePopVisitID = CustomizationArr[2].Substring(19);
                            break;
                        }
                    }
                }
                if (!string.IsNullOrEmpty(strPrePopVisitID))
                {
                    if (dtMREData.Rows.Count < 1)
                    {
                        objSecMgmt.GetMREData(pstrTrialName, pstrCRFObjectID, strPrePopVisitID, pstrMRTableName, strSearchString, ref dtMREData);
                        if (strFieldName != string.Empty && strFieldName.Length > 1)
                        {
                            foreach (DataColumn c in dtMREData.Columns)
                            {
                                if (c.Ordinal > 12)
                                {
                                    if (!strFieldName.Contains(c.ColumnName))
                                    {
                                        for (int i = 0; i < dtMREData.Rows.Count; i++)
                                        {
                                            dtMREData.Rows[i][c.ColumnName] = c.DefaultValue;
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (strMode.ToUpper().Equals("ALWAYS"))
                        {
                            DataTable dtPVMREData = new DataTable();
                            objSecMgmt.GetMREData(pstrTrialName, pstrCRFObjectID, strPrePopVisitID, pstrMRTableName, strSearchString, ref dtPVMREData);
                            if (strFieldName != string.Empty && strFieldName.Length > 1)
                            {
                                int iend = dtPVMREData.Rows.Count;

                                if (iend < 1)
                                {
                                    dtMREData.Rows.Clear();
                                }
                                else
                                {
                                    int iIndex = dtMREData.Rows.Count - 1;
                                    while (dtMREData.Rows.Count.Equals(iend + 1))
                                    {
                                        dtMREData.Rows[iIndex].Delete();
                                        dtMREData.AcceptChanges();
                                        iIndex = dtMREData.Rows.Count - 1;
                                    }
                                }
                                foreach (DataColumn c in dtMREData.Columns)
                                {
                                    if (c.Ordinal > 12)
                                    {
                                        if (!strFieldName.Contains(c.ColumnName))
                                        {
                                            for (int i = 0; i < dtMREData.Rows.Count; i++)
                                            {
                                                // dtMREData.Rows[i][c.ColumnName] = c.DefaultValue;
                                            }
                                        }
                                        else if (strFieldName.Contains(c.ColumnName))
                                        {
                                            for (int i = 0; i < iend; i++)
                                            {
                                                if (i < dtMREData.Rows.Count)
                                                    dtMREData.Rows[i][c.ColumnName] = dtPVMREData.Rows[i][c.ColumnName];
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {
                //do not do anything on exception.//And no autopopulation happens on exception
            }
        }
        /*
  -------------------------------------------------------------------------------------------------------------------------------------------------
  Function Name : UpdateCRFDataDeleteStatus
  Description : To update change status in termvalue table for coding
  Author : vasanth.m
  Arguments : 
  Returns : 
  -------------------------------------------------------------------------------------------------------------------------------------------------
  */
        public void UpdateCRFDataDeleteStatus(string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrMRRowID,
                                        DBHelper pobjDBHelper, IDbTransaction pobjTrans, string DeleteType)
        {
            try
            {
                DataTable dtblCodedTerms = new DataTable();
                string strSQL = string.Empty;
                if (DeleteType.ToUpper() == "DELETE")
                {
                    strSQL = "UPDATE TERMVALUE SET CHANGESTATUS = 'D' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID =" + pstrVisitID;
                    strSQL += " AND SECTIONID=" + pstrSectionID + " AND CHANGESTATUS IS NULL";
                }
                else if (DeleteType.ToUpper() == "DELETEROW")
                {
                    strSQL = "UPDATE TERMVALUE SET CHANGESTATUS = 'R' WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID =" + pstrVisitID;
                    strSQL += " AND SECTIONID=" + pstrSectionID + " AND CHANGESTATUS IS NULL";
                }
                else
                {
                    strSQL = "UPDATE TERMVALUE SET CHANGESTATUS = NULL WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID =" + pstrVisitID;
                    strSQL += " AND SECTIONID=" + pstrSectionID + " AND CHANGESTATUS ='D'";
                }
                string strFieldIDs = string.Empty;

                //if fieldid given
                if (pstrFieldID.Equals(string.Empty))
                {
                    GetCodedTerms(pstrSectionID, pobjDBHelper, pobjTrans, ref dtblCodedTerms);
                    if (dtblCodedTerms.Rows.Count == 0)
                        return;

                    foreach (DataRow drCodedTerms in dtblCodedTerms.Rows)
                    {
                        strFieldIDs += drCodedTerms["FLDID"].ToString() + ",";
                    }
                    strFieldIDs = strFieldIDs.TrimEnd(',');
                    strSQL += " AND FIELDID IN (" + strFieldIDs + ")";
                }
                else
                {
                    strSQL += " AND FIELDID =" + pstrFieldID;
                }

                //if MRROWID given
                if (!pstrMRRowID.Equals(string.Empty))
                {
                    strSQL += " AND MRROWID in(" + pstrMRRowID + ")";
                }

                pobjDBHelper.ExecuteNonQuery(strSQL, pobjTrans);

            }
            catch (Exception exUpdateCRFDataDeleteStatus)
            {
                throw exUpdateCRFDataDeleteStatus;
            }
        }

        public void AddRowAfterSubmitWithUpdateCurrPage(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID,
                                      string pstrVisitID, string pstrSectionID, string pstrVersionID, string strDeviceType,
                                      string pstrMRTableName, int pintRecPerPage, string pstrQryDescription)
        {
            string strSQL = string.Empty;
            IDbTransaction objTrans = null;
            string strFieldIDs = string.Empty;
            int intTotalRecords = 0;
            int intLastPage = 1;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                FieldManagement objFldMgmt = new FieldManagement();
                DataTable dtblFieldList = new DataTable();
                SectionManagement objSecMgmt = new SectionManagement();
                objFldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtblFieldList);
                foreach (DataRow drow in dtblFieldList.Rows)
                {
                    strFieldIDs += drow["COLUMNID"].ToString() + ",";
                }
                strFieldIDs = strFieldIDs.TrimEnd(',');

                IDbConnection objConn = objDBHelper.GetConnObject();
                Query objQuery = new Query();
                objTrans = objConn.BeginTransaction();

                strSQL = " SELECT MAX(ROW_ID) FROM " + pstrMRTableName + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND " +
                         " VISITID = '" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "'";
                string strNextRowID = objDBHelper.ExecuteScalar(strSQL, objTrans).ToString();
                if (strNextRowID != string.Empty)
                {
                    //Insert new row
                    strNextRowID = (Convert.ToInt32(strNextRowID) + 1).ToString();
                    strSQL = "INSERT INTO " + pstrMRTableName + " (CRFOBJECTID,VISITID,SECTIONID, DELETED,ROW_ID) VALUES ( " +
                         "'" + pstrCRFObjectID + "','" + pstrVisitID + "','" + pstrSectionID + "','N','" + strNextRowID + "')";

                    objDBHelper.ExecuteNonQuery(strSQL, objTrans);

                    strSQL = " SELECT COUNT(ROW_ID) FROM " + pstrMRTableName + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND " +
                         " VISITID = '" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "' AND UPPER(DELETED) = 'N'";
                    string strTotalRecords = objDBHelper.ExecuteScalar(strSQL, objTrans).ToString();
                    intTotalRecords = Convert.ToInt32(strTotalRecords);

                    if (intTotalRecords <= pintRecPerPage)
                        intLastPage = 1;
                    else
                    {
                        if (intTotalRecords % pintRecPerPage == 0)
                        {
                            intLastPage = (intTotalRecords / pintRecPerPage);
                        }
                        else
                        {
                            intLastPage = (Convert.ToInt32(intTotalRecords / pintRecPerPage)) + 1;
                        }
                    }

                    //Update Current Page
                    objSecMgmt.UpdateCurrentPage(pstrTrialName, Convert.ToString(intLastPage), pstrCRFObjectID, pstrVisitID, pstrSectionID, objDBHelper, objTrans);

                    //Raise query needs to be added here
                    objQuery.RaiseManualQuery(pstrTrialName, pstrLoginID, "", pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, strFieldIDs, string.Empty,
                                             pstrQryDescription, strNextRowID, string.Empty, objDBHelper, objTrans);

                    //Create audit entry
                    CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, strNextRowID,
                                    pstrVersionID, pstrLoginID, "A", strDeviceType, string.Empty, string.Empty, "RES_AUDITDESC_ADDROWAFTER",
                                    string.Empty, objDBHelper, objTrans);
                }
                objTrans.Commit();
            }
            catch (Exception ExAddRowAfterSubmit)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(pstrTrialName, ExAddRowAfterSubmit);
            }
        }

        public void DeleteRowWithUpdateCurrPage(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrDeviceType, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID,
                              string pstrMRTableName, string pstrRowIDs, string pstrDelReason, int pintRecPerPage, int pintCurrentPage, string pstrSectionStatus)
        {
            string strSQL = string.Empty;
            IDbTransaction objTrans = null;
            bool blnStatus = false;
            int intTotalRecords = 0;
            int intLastPage = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                SectionManagement objSecMgmt = new SectionManagement();
                IDbConnection objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                Query objQuery = new Query();
                CRFHandler objCRFhandler = new CRFHandler();
                objCRFhandler.UpdateCRFDataDeleteStatus(pstrCRFObjectID, pstrVisitID, pstrSectionID, "", pstrRowIDs, objDBHelper, objTrans, "DELETEROW");
                strSQL = "UPDATE " + pstrMRTableName + " SET DELETED='Y' WHERE ROW_ID IN (" + pstrRowIDs + ") AND CRFOBJECTID='" + pstrCRFObjectID + "' AND VISITID='" + pstrVisitID + "' AND SECTIONID ='" + pstrSectionID + "'";
                objDBHelper.ExecuteNonQuery(strSQL);
                foreach (string strRowID in pstrRowIDs.Split(','))
                {
                    objQuery.DeleteRowQuery(pstrTrialName, pstrLanguage, pstrLoginID, pstrCRFObjectID, pstrVisitID, pstrSectionID, strRowID, "RES_MSG_QUERYCLOSEDDURINGDELETE", string.Empty, string.Empty, objDBHelper, objTrans, ref blnStatus, 'F');
                }
                if (!pstrRowIDs.Equals(string.Empty) && pstrSectionStatus != SectionStatus.Deleted.ToString() && pstrSectionStatus != SectionStatus.Incomplete.ToString())
                {
                    foreach (string strRowID in pstrRowIDs.Split(','))
                    {
                        CreateAuditTrail(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, string.Empty, strRowID, pstrVersionID, pstrLoginID, "U", pstrDeviceType, string.Empty,
                                         string.Empty, "RES_LBL_ROWADELETEAFTERSUBMISSION", pstrDelReason, objDBHelper, objTrans);
                    }
                }

                strSQL = " SELECT COUNT(ROW_ID) FROM " + pstrMRTableName + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND " +
                         " VISITID = '" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "' AND UPPER(DELETED) = 'N'";
                string strTotalRecords = objDBHelper.ExecuteScalar(strSQL, objTrans).ToString();
                intTotalRecords = Convert.ToInt32(strTotalRecords);

                if (intTotalRecords <= pintRecPerPage || intTotalRecords == 0)
                    pintCurrentPage = 1;
                else
                {
                    if (intTotalRecords % pintRecPerPage == 0)
                    {
                        intLastPage = (intTotalRecords / pintRecPerPage);
                    }
                    else
                    {
                        intLastPage = (Convert.ToInt32(intTotalRecords / pintRecPerPage)) + 1;
                    }

                    if (pintCurrentPage > intLastPage)
                    {
                        pintCurrentPage = pintCurrentPage - 1;
                    }
                }

                //Update Current Page
                objSecMgmt.UpdateCurrentPage(pstrTrialName, Convert.ToString(pintCurrentPage), pstrCRFObjectID, pstrVisitID, pstrSectionID, objDBHelper, objTrans);

                objTrans.Commit();
            }
            catch (Exception exDeleteRow)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                throw exDeleteRow;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UnMonitorWhenChangeData
       Description : This method used to  change to Unmonitor Status, both section level when doing change data.
       Author : Balamurugan Velu
       Arguments : pstrTrialName, pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrloginid,pstrlanguage,pstrFieldSec
       Returns : void
       --------------------------------------------------------------------------------------------------------------------------------
        */
        public void UnMonitorWhenChangeData(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID,string pstrloginid, string pstrlanguage, string pstrUnMonNotes, string pstrversionid, string pstrDescription, IDbTransaction pobjTrans)
        {
            string strDescription = "RES_LBL_UNMONITORED";
            StringBuilder strQuery = new StringBuilder();
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            AuditTrails objAuditTrial = new AuditTrails();
            //NotifyGroup objNotifyGroup = new NotifyGroup();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            dconUpdate = objDBHelper.GetConnObject();
            if (pobjTrans == null)
            {
                dtrUpdate = dconUpdate.BeginTransaction();
            }
            else
            {
                dtrUpdate = pobjTrans;
            }
            try
            {
                strQuery.Append("UPDATE CRFVISITSECTIONS SET MONITORSTATUS = 'N' WHERE CRFOBJECTID='" + pstrCRFObjectID + "'");
                strQuery.Append(" AND VISITID='" + pstrVisitID + "'");
                strQuery.Append(" AND SECTIONID='" + pstrSectionID + "' AND MONITORSTATUS = 'M'");
                int intResult = 0;
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                if (intResult > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO SECTIONNOTES(CRFOBJECTID,VISITID,SECTIONID,TIMESTAMP,NOTES,PRIORITY,LOGINID) VALUES(");
                    strQuery.Append(" '" + pstrCRFObjectID + "',");
                    strQuery.Append(" '" + pstrVisitID + "',");
                    strQuery.Append(" '" + pstrSectionID + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");
                    strQuery.Append(" ,'" + pstrUnMonNotes + "',");
                    strQuery.Append(" 'N','" + pstrloginid + "'");
                    strQuery.Append(" )");
                    int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    objAuditTrial.LogCRFAuditTrails(pstrTrialName, pstrlanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", pstrversionid, pstrloginid, "N", "DeskTop", "", "", strDescription, pstrDescription, objDBHelper, dtrUpdate);
                    if (pobjTrans == null)
                    {
                        dtrUpdate.Commit();
                    }
                }
                
            }
            catch (Exception ExUnMonitorWhenChangeData)
            {
                throw ExUnMonitorWhenChangeData;
            }

        }
    }
}
