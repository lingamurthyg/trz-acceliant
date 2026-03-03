using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Xml;
using EvoPdf.HtmlToPdf;
using EvoPdf.HtmlToPdf.PdfDocument;
using Microsoft.Win32;
using System.Data.Odbc;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using System.Net;
using System.Web;

using System.Collections;

namespace Acceliant.CoreLibrary
{
    public class CRFPrintPDF
    {
        string[][] marrVisitId;
        string[] marrSecVisitId;
        DBHelper mobjDBHelper = null;
        int intBookMarkCount = 0;
        string[] strBkmText = null;
        ExplicitDestination[] expDest = null;
        DataTable dtblBookMark = new DataTable();
        Bookmark bkparent = null;
        Bookmark bk = null;
        Bookmark bkChild = null;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strFilePath = string.Empty;
        string strSubjectID = string.Empty;
        string strCRFObjectID = string.Empty;
        string strSubjectInitials = string.Empty;
        string strSubjectIdentifier = string.Empty;
        string strSubjects = string.Empty;
        DataTable dblsection = new DataTable();
        
        public void CRFSubjectPrint(string pstrTrialName, string pstrLoginID, string strSites, string strCRFObjectIDs, string pstrPrintSeq, string pstrDataFilesPath, string pstrAppServerIPpath)
        {
            try
            {
                DataTable ldtblCRFs = GetCRFObjectIDs(pstrTrialName, strSites, strCRFObjectIDs);
                foreach (DataRow drow in ldtblCRFs.Rows)
                {
                    strCRFObjectID = Convert.ToString(drow["CRFOBJECTID"]);
                    strSubjectID = Convert.ToString(drow["SUBJECTID"]);
                    strSubjects = strSubjects + strSubjectID + ",";
                    strSubjectInitials = Convert.ToString(drow["SUBJECTINITIALS"]);
                    strSubjectIdentifier = Convert.ToString(drow["SITEIDENTIFIER"]);
                    marrVisitId = null;
                    GetAllVisits(pstrTrialName, strCRFObjectID, ref marrVisitId);
                    ConvertHtmltoPDF(pstrTrialName, pstrLoginID, strCRFObjectID, strSubjectID, strSubjectIdentifier, pstrDataFilesPath, pstrAppServerIPpath,"");
                    MergeVisits(strCRFObjectID, pstrTrialName);
                }
                strSubjects = strSubjects.TrimEnd(',');
                UpdateBulkPrintLog(pstrTrialName, pstrLoginID, pstrPrintSeq);
                SendMail(pstrTrialName, pstrLoginID, strSites);
            }
            catch (Exception exCRFSubjectPrint)
            {
                AccLogHandler.LogException(pstrTrialName, exCRFSubjectPrint);
                WriteToLog(exCRFSubjectPrint.Message);
            }
        }

        private DataTable GetCRFObjectIDs(string strTrialName, string strSiteIDs, string pstrCRFObjectIDs)
        {
            DataTable dtblCRFs = null;
            string lstrSQL = string.Empty;
            try
            {
                lstrSQL = "SELECT CRFOBJECTID, (CASE WHEN SUBJECTID IS NULL THEN NULL ELSE SCREENINGID END)AS SUBJECTID,B.SITEIDENTIFIER,A.SUBJECTINITIALS,A.VERSIONID,B.SITETYPE FROM CRFDATA A,SITE B WHERE A.SITEID= B.SITEID ";
                if (pstrCRFObjectIDs == string.Empty)
                {
                    strSiteIDs = "'" + strSiteIDs + "'";
                    strSiteIDs = strSiteIDs.Replace(",", "','");
                    if (strSiteIDs.Replace("'", "") != "-10000")
                        lstrSQL += " AND B.SITEID IN (" + strSiteIDs + ")";
                }
                else
                {
                    lstrSQL += "AND CRFOBJECTID IN (" + pstrCRFObjectIDs + ")";
                }
                DBHelper objDBHelper = new DBHelper(strTrialName);
                dtblCRFs = new DataTable();
                dtblCRFs = objDBHelper.FillDataTable(Convert.ToString(lstrSQL));
            }
            catch (Exception ExGetCRFObjectIDs)
            {
                AccLogHandler.LogException(strTrialName, ExGetCRFObjectIDs);
            }            
            return dtblCRFs;
        }

        private bool UpdateBulkPrintLog(string strTrialName, string strUserID, string strPrintSeq)
        {
            bool blnResult = true;
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "UPDATE BULKPRINTLOG SET STATUS=1,PRINTENDTIME=SYSDATE WHERE PRINTLOGID=" + strPrintSeq;
                }
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "UPDATE BULKPRINTLOG SET STATUS=1,PRINTENDTIME=GETDATE() WHERE PRINTLOGID=" + strPrintSeq;
                }
                objDBHelper.ExecuteNonQuery(Convert.ToString(strSQL));
                blnResult = true;
            }
            catch (Exception ExUpdateBulkPrintLog)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExUpdateBulkPrintLog);
            }
            finally
            {
            }
            return blnResult;
        }

        public void SendMail(string strTrialName, string strLoginID, string strSites)
        {
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strSubjectMessage = string.Empty;
            StringBuilder strMessage = new StringBuilder();
            try
            {
                Mail objMail = new Mail();
                strSubjectMessage = "Requested Print files.";

                strMessage.Append("<HTML><BODY>");
                strMessage.Append("<B>");
                strMessage.Append("The requested print files are available in the below path.");
                strMessage.Append("</B><br>");
                strMessage.Append("<A href='#'>AcceliantDataFiles/" + strTrialName + "/PrintQueue/SITEID/</A>");
                strMessage.Append("<br><br>");
                if (strSites != string.Empty)
                {
                    strMessage.Append("<B>Selected site(s):</B><BR>");
                    if (strSites == "-10000")
                        strMessage.Append("ALL");
                    else
                        strMessage.Append(strSites);
                }
                if (strSubjects != string.Empty)
                {
                    strMessage.Append(strSubjects);
                }

                strMessage.Append("</BODY></HTML>");

                //Sending mail
                objMail.SendMailFromCTForms("1000", strTrialName, strLoginID, strLoginID, strSubjectMessage, Convert.ToString(strMessage), strUTCDateTime);
            }
            catch (Exception ExSendMail)
            {
                AccLogHandler.LogException(strTrialName, ExSendMail);
            }
        }
              
        
        #region GetAllVisits
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetAllVisits
        Description   : Method is get All visit for the CRFObjectid
        Author        : S.MOHAMMED KABIR REBAI
        Arguments     : pstrarrCRFObjectID ,marrVisitId
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void GetAllVisits(string pstrTrialName, string pstrarrCRFObjectID, ref string[][] marrVisitId)
        {
            DataTable ldtlAllVisits = new DataTable();
            try
            {
                mobjDBHelper = new DBHelper();
                mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string lstrSQL = "select visitid,VISITNAME,crfobjectid from crfvisits where crfobjectid =" + pstrarrCRFObjectID + "order by visitid, visitorder";
                //   string lstrSQL = "select crfvisits.visitid,crfvisits.visitname, allsectionlist.sectionname from crfvisitsections inner join crfvisits on crfvisits.visitid = crfvisitsections.visitid and crfvisits.crfobjectid = crfvisitsections.crfobjectid inner join allsectionlist on allsectionlist.sectionid = crfvisitsections.sectionid where crfvisits.crfobjectid = " + pstrarrCRFObjectID + "   order by crfvisits.visitid";
                ldtlAllVisits = mobjDBHelper.FillDataTable(lstrSQL);
                marrVisitId = ldtlAllVisits.Rows.OfType<DataRow>().Select(r => ldtlAllVisits.Columns.OfType<DataColumn>().Select(c => Convert.ToString(r[c.ColumnName])).ToArray()).ToArray();
            }
            catch (Exception exGetAllVisits)
            {
                AccLogHandler.LogException(pstrTrialName, exGetAllVisits);
                WriteToLog(exGetAllVisits.Message);
                WriteToLog(exGetAllVisits.StackTrace);
            }
            finally
            {
                if (mobjDBHelper != null)
                    mobjDBHelper = null;
            }
        }

        #endregion GetAllVisits

        #region GetAllVisitSection
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetAllVisitsSection
        Description   : Method is get All visit for the CRFObjectid
        Author        : S.MOHAMMED KABIR REBAI
        Arguments     : pstrarrCRFObjectID ,pintRoleID,marrVisitId
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void GetAllVisitSection(string pstrTrialName, int pintRoleID, ref DataTable dtblSection)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;
            string lstrTrialType = string.Empty;
            string lstrTYpe = string.Empty; 
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrTYpe = "P";
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT A.VISITID,B.SECTIONID,B.SECTIONNAME FROM ALLVISITSECTIONSLIST A JOIN ALLSECTIONLIST B ON A.SECTIONID = B.SECTIONID JOIN ALLVISITLIST C ON A.VISITID = C.VISITID ";
                if (lstrTYpe != "P")
                    strQuery = strQuery + " WHERE A.VISITID!= 99 AND B.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS D WHERE D.ACCESSTYPE=0 AND D.ROLEID=" + pintRoleID + ")";
                else
                    strQuery = strQuery + " WHERE A.VISITID!= 99 ";
                dtblSection = objDBHelper.FillDataTable(strQuery);
            }
            catch (Exception ex)
            {
                WriteToLog(ex.StackTrace);
                AccLogHandler.LogException(pstrTrialName, ex);

            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        #endregion GetAllVisits
            
    

        public string[] RemoveDuplicates(string[] myList)
        {
            System.Collections.ArrayList newList = new System.Collections.ArrayList();
            try
            {    
                foreach (string str in myList)
                    if (!newList.Contains(str))
                        newList.Add(str);                
            }
            catch (Exception exRemoveDuplicates)
            {               
                WriteToLog(exRemoveDuplicates.StackTrace);
            }
            return (string[])newList.ToArray(typeof(string));
        }
                
        private string GetPathToSavePDF(string pstrTrialName, string pstrSubjectID, string pstrDataFilesPath, string pstrSiteIdentifier)
        {
            string strFileNameWithPath = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            int intPrintSeq;
            try
            {
                #region "Sequence from Dual"
                strQuery.Length = 0;
                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT PRINT_SEQ.NEXTVAL FROM DUAL");
                }
                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("SELECT NEXT VALUE FOR PRINT_SEQ");
                }
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                intPrintSeq = Convert.ToInt32(objDBHelper.ExecuteScalar(Convert.ToString(strQuery)));
                #endregion "Sequence from Dual"
                strFileNameWithPath = pstrDataFilesPath + pstrTrialName + "\\PrintQueue\\" + pstrSiteIdentifier + "\\CRF_" + pstrSiteIdentifier + "_" + pstrSubjectID + "_" + Convert.ToString(intPrintSeq);
            }
            catch (Exception ExGetPathToSavePDF)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetPathToSavePDF);
            }
            finally
            {
            }
            return strFileNameWithPath;
        }
        
        #region WriteToLog
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : WriteToLog
        Description   : Method is used to Write Exception Log
        Author        : S.MOHAMMED KABIR REBAI
        Arguments     : pstrLogMessage
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void WriteToLog(string pstrLogMessage)
        {
            StreamWriter lobjLogStreamWriter = null;
            try
            {
                lobjLogStreamWriter = File.AppendText("D:\\PDFGenerator.txt");
                lobjLogStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), pstrLogMessage);
                lobjLogStreamWriter.Close();
            }
            catch (Exception)
            {
                if (lobjLogStreamWriter != null)
                    lobjLogStreamWriter.Close();
            }
        }

        #endregion WriteToLog        


        #region PrintBlankEntireCRF
        public void PrintBlankEntireCRF(string pstrTrialName, string pstrCRFObjectIDs, string pstrLoginID, string pstrUrlConvert,double intTimeZoneDiff,ref string pstrFileNameWithPath)
        {
            string lstrdefaultConfigFile = string.Empty;
            XmlDocument lxmlConfigFile = new XmlDocument();
            string strAppServerIPpath = string.Empty;
            string strDataFilesPath = string.Empty;
            CTAdmin objAdmin = new CTAdmin();
            VisitManagement objVisit = new VisitManagement();
            DataTable dtblVisitList = new DataTable();
            DataTable dtblSectionList = new DataTable();
            DataTable dtblTempField = new DataTable();
            DataTable dtblFieldInfo = new DataTable();
            DataTable dtblTemp = new DataTable();
            DataTable dtblTempSection = new DataTable();
            DataTable dtblEsigInfo = new DataTable();
            string lstrQuery = string.Empty;
            try
            {
                strDataFilesPath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                marrVisitId = null;
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery = "SELECT ROLEID FROM CTUSER WHERE LOGINID='" + pstrLoginID + "'";
                int lintRoleID = Convert.ToInt16(objDBHelper.ExecuteScalar(lstrQuery));
                objVisit.GetAllVisitsForASubject(pstrTrialName, pstrCRFObjectIDs, lintRoleID,intTimeZoneDiff, ref dtblVisitList, ref dtblSectionList, ref dtblEsigInfo, ref dtblFieldInfo);               
                ConvertEntireBlankCRFHtmltoPDF(pstrTrialName, pstrLoginID, strCRFObjectID, dtblVisitList, dtblSectionList, strDataFilesPath, strAppServerIPpath, pstrUrlConvert);
                MergeVisits(strCRFObjectID, pstrTrialName);
                pstrFileNameWithPath = strFilePath + "_" + strCRFObjectID + ".pdf";
                strSubjects = strSubjects.TrimEnd(',');
                // SendMail(pstrTrialName, pstrLoginID, strSites);
            }
            catch (Exception exPrintEntireCRF)
            {
                AccLogHandler.LogException(pstrTrialName, exPrintEntireCRF);
                WriteToLog(exPrintEntireCRF.Message);
            }
        }
        #endregion PrintBlankEntireCRF

        #region ConvertEntireBlankCRFHtmltoPDF
        public void ConvertEntireBlankCRFHtmltoPDF(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, DataTable dtblVisitList, DataTable dtblSectionList, string pstrDataFilesPath, string pstrAppServerIPpath, string pstrURlConvert)
        {
            string lstrErrSubjectId = string.Empty;
            EvoPdf.HtmlToPdf.PdfDocument.Document lobjDocument = null;
            string strDataFilesPath = string.Empty;
            string pstrSubjectID = "000";
            int lintPageFooterNo = 0;
            try
            {
                mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strFilePath = GetPathToSavePDF(pstrTrialName, "000", pstrDataFilesPath, "");
                int lintDestLoop = 0;
                string strFileNameWithPath = string.Empty;
                marrVisitId = dtblVisitList.Rows.OfType<DataRow>().Select(x => new string[] { x.Field<Decimal>("VISITID").ToString(), x.Field<string>("VISITNAME").ToString() }).ToArray();
                string strVisitSectionID = string.Empty;
                #region Visitwise Split
                for (int i = 0; i < marrVisitId.Length; ++i)
                {
                    DataRow[] drSection = dtblSectionList.Select("VISITID = " + marrVisitId[i][0] + "");
                    for (int k = 0; k < drSection.Count(); k++)
                    {
                        strVisitSectionID = string.Empty;

                        #region Document Properties
                        lobjDocument = new EvoPdf.HtmlToPdf.PdfDocument.Document();
                        lobjDocument.LicenseKey = "Jg0UBhUVBhURFwYUCBYGFRcIFxQIHx8fHw==";
                        lobjDocument.CompressionLevel = PdfCompressionLevel.Normal;
                        lobjDocument.Margins = new Margins(50, 20, 10, 10);
                        lobjDocument.ViewerPreferences.HideToolbar = false;
                        lobjDocument.JpegCompressionEnabled = true;
                        PdfPage lobjPDFPage = lobjDocument.Pages.AddNewPage(PageSize.Letter, new Margins(50, 20, 10, 10), PdfPageOrientation.Portrait);
                        PdfFont lobjPDFFont = lobjDocument.Fonts.Add(new System.Drawing.Font(new System.Drawing.FontFamily("Times New Roman"), 10, System.Drawing.GraphicsUnit.Point));

                        #endregion Document Properties

                        AddElementResult lobjAddResult;
                        HtmlToPdfElement lobjHtmlToPdfElement;
                        string lstrUrlToConvert = string.Empty;
                        strVisitSectionID = marrVisitId[i][0] + "*" + drSection[k][1];

                        if (pstrURlConvert != "")
                        {
                            lstrUrlToConvert = pstrURlConvert + "&SECSEL=" + strVisitSectionID + "";
                        }
                        else
                        {
                            lstrUrlToConvert = " http://" + pstrAppServerIPpath + "/Acceliant/CRF/CRFPrintPreview.aspx?BOOKMARK=YES&DISPTYPE=SECTION&CRFOBJECTID=" + pstrCRFObjectID + "&VERSIONID=1&SUBJECTINITIAL=" + strSubjectInitials + "&SITETYPE=&OPTIONSELECTED=&SUBJECTID=" + pstrSubjectID + "&VISITSEL=&SECSEL=" + strVisitSectionID + "&SELOPTION=S&DATAOPTION=True&NOTESOPTION=F&MREASSRE=1&TRIALNAME=" + pstrTrialName + "&LOGINID=Admin&LANGUAGE=english&INCLUDEAUDIT=NO&CHKFIELDINFO=0&CHKFIELDTYPEANDMAXLEN=0&CHKFIELDCODELIST=0";
                        }

                        lobjHtmlToPdfElement = new HtmlToPdfElement(lstrUrlToConvert);
                        lobjHtmlToPdfElement.InternalLinksEnabled = false;
                        lobjHtmlToPdfElement.NavigationTimeout = 10000000;
                        lobjHtmlToPdfElement.FitWidth = true;
                        lobjHtmlToPdfElement.EmbedFonts = true;
                        lobjHtmlToPdfElement.LiveUrlsEnabled = false;
                        lobjHtmlToPdfElement.JavaScriptEnabled = true;
                        lobjHtmlToPdfElement.StretchToFit = false;
                        lobjHtmlToPdfElement.AvoidImageBreak = true;
                        lobjHtmlToPdfElement.AvoidTextBreak = true;
                        lobjHtmlToPdfElement.PdfBookmarkOptions.HtmlElementSelectors = new string[] { "div" };
                        lobjPDFPage.Document.CompressionLevel = PdfCompressionLevel.Best;
                        dblsection = dtblSectionList;
                        expDest = new ExplicitDestination[dblsection.Rows.Count];
                        lobjAddResult = lobjPDFPage.AddElement(lobjHtmlToPdfElement);
                        lobjDocument.ViewerPreferences.PageMode = ViewerPageMode.UseOutlines;
                        strFileNameWithPath = strFilePath + "_" + Convert.ToString(marrVisitId[i][0]) + "_" + Convert.ToString(drSection[k][1]) + ".pdf";
                        for (int lintLoop = 0; lintLoop < lobjDocument.Bookmarks.Count; ++lintLoop)
                        {
                            if (lobjDocument.Bookmarks[lintLoop].Text.Trim().Contains(">>"))
                            {
                                expDest[lintDestLoop] = lobjDocument.Bookmarks[lintLoop].Destination;
                                lintDestLoop++;
                            }
                        }
                        while (lobjDocument.Bookmarks.Count > 0)
                        {
                            lobjDocument.Bookmarks.Remove(0);
                        }

                        PdfPage pdfPage;
                        pdfPage = lobjDocument.Pages[0];
                        ExplicitDestination expdest = new ExplicitDestination(pdfPage);
                        bkChild = lobjDocument.AddBookmark(Convert.ToString(marrVisitId[i][1] + ">>" + drSection[k][4]), expdest);
                        //// pagenumber added in pdf document
                        //for (int j = 0; j < lobjDocument.Pages.Count; j++)
                        //{
                        //    lintPageFooterNo = lintPageFooterNo + 1;
                        //    // create a template to be added in the header and footer
                        //    lobjDocument.Pages[j].CustomFooterTemplate = lobjDocument.AddTemplate(lobjDocument.Pages[j].ClientRectangle.Width, 15);
                        //    // add page number to the footer
                        //    TextElement pageNumberText = new TextElement(lobjDocument.Pages[j].CustomFooterTemplate.ClientRectangle.Width - 30, 20, Convert.ToString(lintPageFooterNo), lobjPDFFont);
                        //    lobjDocument.Pages[j].CustomFooterTemplate.AddElement(pageNumberText);
                        //}
                        //// pagenumber added in pdf document
                        lobjDocument.Save(strFileNameWithPath);

                        lobjDocument.Close();
                        lobjDocument = null;
                        GC.Collect();
                    }
                #endregion
                }
                //close the PDF document to release the resources
            }
            catch (Exception exConvertHtmltoPDF)
            {
                if (lstrErrSubjectId != pstrCRFObjectID)
                    lstrErrSubjectId = pstrCRFObjectID;
                lobjDocument.Close();
                lobjDocument = null;
                WriteToLog(exConvertHtmltoPDF.Message);
                WriteToLog(pstrCRFObjectID);
                WriteToLog(exConvertHtmltoPDF.StackTrace);
                AccLogHandler.LogException(pstrTrialName, exConvertHtmltoPDF);
            }

        }
        #endregion ConvertEntireBlankCRFHtmltoPDF

        #region PrintEntireCRF
        public void PrintEntireCRF(string pstrTrialName, string pstrCRFObjectIDs, string pstrLoginID, string pstrUrlConvert, ref string pstrFileNameWithPath)
        {
            string lstrdefaultConfigFile = string.Empty;
            XmlDocument lxmlConfigFile = new XmlDocument();
            string strAppServerIPpath = string.Empty;
            string strDataFilesPath = string.Empty;
            CTAdmin objAdmin = new CTAdmin();
            try
            {
                strDataFilesPath = objAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                DataTable ldtblCRFs = GetCRFObjectIDs(pstrTrialName, "", pstrCRFObjectIDs);
                string lstrVisitselect = string.Empty;
                string lstrSecVisitselect = string.Empty;
                string lstrSectionselect = string.Empty;
                var strURL = pstrUrlConvert.Replace("/CRFPrintPreview.aspx?","");
                if(strURL.Contains("&SECSEL="))
                {
                    lstrSecVisitselect = strURL.Split(new string[] { "&SECSEL=" }, StringSplitOptions.None)[1].Split(new string[] { "&" }, StringSplitOptions.None)[0];
                    var arrSecvisits=lstrSecVisitselect.Split(';');
                    marrSecVisitId = null;
                    marrSecVisitId = new string[arrSecvisits.Length];
                    for (int secIndex = 0; secIndex < arrSecvisits.Length; secIndex++)
                    {
                        var arrTempVisitSec=arrSecvisits[secIndex].Split('*');
                        lstrVisitselect += lstrVisitselect == string.Empty ? arrTempVisitSec[0] : "," + arrTempVisitSec[0];
                        marrSecVisitId[secIndex] = arrSecvisits[secIndex];
                    }
                }
                else if (strURL.Contains("&VISITSEL="))
                {
                    lstrVisitselect = strURL.Split(new string[] { "&VISITSEL=" }, StringSplitOptions.None)[1].Split(new string[] { "&" }, StringSplitOptions.None)[0];
                }
                foreach (DataRow drow in ldtblCRFs.Rows)
                {
                    strCRFObjectID = Convert.ToString(drow["CRFOBJECTID"]);
                    strSubjectID = Convert.ToString(drow["SUBJECTID"]);
                    strSubjects = strSubjects + strSubjectID + ",";
                    strSubjectInitials = Convert.ToString(drow["SUBJECTINITIALS"]);
                    strSubjectIdentifier = Convert.ToString(drow["SITEIDENTIFIER"]);

                    marrVisitId = null;
                    if (lstrVisitselect == string.Empty)
                        GetAllVisits(pstrTrialName, strCRFObjectID, ref marrVisitId);
                    else
                        GetSpeficVisits(pstrTrialName, strCRFObjectID, lstrVisitselect, ref marrVisitId);

                    ConvertHtmltoPDF(pstrTrialName, pstrLoginID, strCRFObjectID, strSubjectID, strSubjectIdentifier, strDataFilesPath, strAppServerIPpath, pstrUrlConvert);
                    MergeVisits(strCRFObjectID, pstrTrialName);
                    pstrFileNameWithPath = strFilePath + "_" + strCRFObjectID + ".pdf";
                }

                strSubjects = strSubjects.TrimEnd(',');
                // SendMail(pstrTrialName, pstrLoginID, strSites);
            }
            catch (Exception exPrintEntireCRF)
            {
                AccLogHandler.LogException(pstrTrialName, exPrintEntireCRF);
                WriteToLog(exPrintEntireCRF.Message);
            }
        }
        #endregion PrintEntireCRF

        #region ConvertHtmltoPDF
        public void ConvertHtmltoPDF(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrSubjectID, string pstrSiteIdentifier, string pstrDataFilesPath, string pstrAppServerIPpath, string pstrURlConvert)
        {
            string lstrErrSubjectId = string.Empty;
            EvoPdf.HtmlToPdf.PdfDocument.Document lobjDocument = null;
            string strDataFilesPath = string.Empty;
            try
            {
                mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strFilePath = GetPathToSavePDF(pstrTrialName, pstrSubjectID, pstrDataFilesPath, pstrSiteIdentifier);
                int lintDestLoop = 0;
                int lintPageFooterNo = 0;
                string strFileNameWithPath = string.Empty;
                string strVisitSectionID = string.Empty;               
                #region Visitwise Split
                GetAllVisitSection(pstrTrialName,pstrCRFObjectID, ref dblsection);
                for (int i = 0; i < marrVisitId.Length; ++i)
                {
                    string lstrSectionID = string.Empty;
                    if (marrSecVisitId != null && marrSecVisitId.Count()>0)
                    {
                        var tempVisit = marrVisitId[i][0];
                        var tempsecvisit = marrSecVisitId.Select(a => a).Where(a=>a.Contains(marrVisitId[i][0] + "*")).ToArray();
                        for (int index = 0; index < tempsecvisit.Length; index++)
                        {
                            lstrSectionID += lstrSectionID==string.Empty?tempsecvisit[index].ToString().Split('*')[1]:","+tempsecvisit[index].ToString().Split('*')[1];

                        }
                    }
                    DataRow[] drSection = null;
                    if (lstrSectionID==string.Empty)
                    {
                        drSection=dblsection.Select("VISITID = " + marrVisitId[i][0] + "");
                    }
                    else
                    {
                        drSection = dblsection.Select("VISITID = " + marrVisitId[i][0] + " AND SECTIONID IN (" + lstrSectionID + ")", "TABORDER ASC");
                    }
                    for (int k = 0; k < drSection.Count(); k++)
                    {
                        strVisitSectionID = string.Empty;
                        #region Document Properties
                        lobjDocument = new EvoPdf.HtmlToPdf.PdfDocument.Document();
                        lobjDocument.LicenseKey = "Jg0UBhUVBhURFwYUCBYGFRcIFxQIHx8fHw==";
                        lobjDocument.CompressionLevel = PdfCompressionLevel.Normal;
                        lobjDocument.Margins = new Margins(50, 20, 10, 10);
                        lobjDocument.ViewerPreferences.HideToolbar = false;
                        lobjDocument.JpegCompressionEnabled = true;
                        PdfPage lobjPDFPage = lobjDocument.Pages.AddNewPage(PageSize.Letter, new Margins(50, 20, 10, 10), PdfPageOrientation.Portrait);
                        PdfFont lobjPDFFont = lobjDocument.Fonts.Add(new System.Drawing.Font(new System.Drawing.FontFamily("Times New Roman"), 10, System.Drawing.GraphicsUnit.Point));
                        #endregion Document Properties

                        AddElementResult lobjAddResult;
                        HtmlToPdfElement lobjHtmlToPdfElement;
                        string lstrUrlToConvert = string.Empty;
                        strVisitSectionID = marrVisitId[i][0] + "*" + drSection[k][1];

                        if (pstrURlConvert != "")
                        {
                            if (pstrURlConvert.Contains("&SECSEL="))
                            {
                                string lstrSecVisitselect = pstrURlConvert.Split(new string[] { "&SECSEL=" }, StringSplitOptions.None)[1].Split(new string[] { "&" }, StringSplitOptions.None)[0];
                                var tempURL=pstrURlConvert.Replace(lstrSecVisitselect, "");
                                tempURL=tempURL.Replace("&SECSEL=", "&SECSEL=" + strVisitSectionID);
                                lstrUrlToConvert = tempURL;
                            }
                            else
                                 lstrUrlToConvert = pstrURlConvert + "&SECSEL=" + strVisitSectionID + "";

                            
                        }
                        else
                        {
                            string lstrMRASSRE = CRFHandler.GetMREASSREConfigurationData(pstrTrialName);                           
                            if (lstrMRASSRE == "YES")
                                lstrMRASSRE = "1";
                            else
                                lstrMRASSRE = "0";
                            lstrUrlToConvert = " http://" + pstrAppServerIPpath + "/Acceliant/CRF/CRFPrintPreview.aspx?BOOKMARK=YES&DISPTYPE=SECTION&CRFOBJECTID=" + pstrCRFObjectID + "&VERSIONID=1&SUBJECTINITIAL=" + strSubjectInitials + "&SITETYPE=&OPTIONSELECTED=&SUBJECTID=" + pstrSubjectID + "&VISITSEL=&SECSEL=" + strVisitSectionID + "&SELOPTION=S&DATAOPTION=True&NOTESOPTION=F&MREASSRE=" + lstrMRASSRE + "&TRIALNAME=" + pstrTrialName + "&LOGINID=Admin&LANGUAGE=english&INCLUDEAUDIT=NO&CHKFIELDINFO=0&CHKFIELDTYPEANDMAXLEN=0&CHKFIELDCODELIST=0";                        
                        }

                        lobjHtmlToPdfElement = new HtmlToPdfElement(lstrUrlToConvert);
                        lobjHtmlToPdfElement.InternalLinksEnabled = false;
                        lobjHtmlToPdfElement.NavigationTimeout = 10000000;
                        lobjHtmlToPdfElement.FitWidth = true;
                        lobjHtmlToPdfElement.EmbedFonts = true;
                        lobjHtmlToPdfElement.LiveUrlsEnabled = false;
                        lobjHtmlToPdfElement.JavaScriptEnabled = true;
                        lobjHtmlToPdfElement.StretchToFit = false;
                        lobjHtmlToPdfElement.PdfBookmarkOptions.HtmlElementSelectors = new string[] { "div" };
                        lobjHtmlToPdfElement.AvoidTextBreak = true;
                        lobjHtmlToPdfElement.AvoidImageBreak = true;
                        lobjPDFPage.Document.CompressionLevel = PdfCompressionLevel.Best;
                        expDest = new ExplicitDestination[dblsection.Rows.Count];
                        lobjAddResult = lobjPDFPage.AddElement(lobjHtmlToPdfElement);
                        lobjDocument.ViewerPreferences.PageMode = ViewerPageMode.UseOutlines;
                        strFileNameWithPath = strFilePath + "_" + Convert.ToString(marrVisitId[i][0]) + "_" + Convert.ToString(drSection[k][1]) + ".pdf";
                        for (int lintLoop = 0; lintLoop < lobjDocument.Bookmarks.Count; ++lintLoop)
                        {
                            if (lobjDocument.Bookmarks[lintLoop].Text.Trim().Contains(">>"))
                            {
                                expDest[lintDestLoop] = lobjDocument.Bookmarks[lintLoop].Destination;
                                lintDestLoop++;
                            }
                        }
                        while (lobjDocument.Bookmarks.Count > 0)
                        {
                            lobjDocument.Bookmarks.Remove(0);
                        }

                        PdfPage pdfPage;
                        pdfPage = lobjDocument.Pages[0];
                        ExplicitDestination expdest = new ExplicitDestination(pdfPage);
                        bkChild = lobjDocument.AddBookmark(Convert.ToString(marrVisitId[i][1] + ">>" + drSection[k][3]), expdest);

                        ////pagenumber added in pdf document
                        //for (int j = 0; j < lobjDocument.Pages.Count; j++)
                        //{
                        //    lintPageFooterNo = lintPageFooterNo + 1;
                        //    // create a template to be added in the header and footer
                        //    lobjDocument.Pages[j].CustomFooterTemplate = lobjDocument.AddTemplate(lobjDocument.Pages[j].ClientRectangle.Width, 15);
                        //    // add page number to the footer
                        //    TextElement pageNumberText = new TextElement(lobjDocument.Pages[j].CustomFooterTemplate.ClientRectangle.Width - 15, 20, Convert.ToString(lintPageFooterNo), lobjPDFFont);
                        //    lobjDocument.Pages[j].CustomFooterTemplate.AddElement(pageNumberText);
                        //    lobjDocument.Pages[j].CustomFooterTemplate.Height = 30;
                        //}
                        ////pagenumber added in pdf document


                        lobjDocument.Save(strFileNameWithPath);
                        lobjDocument.Close();
                        lobjDocument = null;
                        GC.Collect();
                    }
                #endregion
                }
                //close the PDF document to release the resources
            }
            catch (Exception exConvertHtmltoPDF)
            {
                if (lstrErrSubjectId != pstrCRFObjectID)
                    lstrErrSubjectId = pstrCRFObjectID;
                lobjDocument.Close();
                lobjDocument = null;
                WriteToLog(exConvertHtmltoPDF.Message);
                WriteToLog(pstrCRFObjectID);
                WriteToLog(exConvertHtmltoPDF.StackTrace);
                AccLogHandler.LogException(pstrTrialName, exConvertHtmltoPDF);
            }

        }
        #endregion ConvertHtmltoPDF

        #region GetAllVisitSection
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetAllVisitsSection
        Description   : Method is get All visit for the CRFObjectid
        Author        : S.MOHAMMED KABIR REBAI
        Arguments     : pstrarrCRFObjectID ,marrVisitId
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void GetAllVisitSection(string pstrTrialName,string pstrCRFObjectID, ref DataTable dtblSection)
        {
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = " SELECT CURRVERSIONID FROM CRFDATA where crfobjectid = " + pstrCRFObjectID;
                string strCurrVersionID = objDBHelper.ExecuteScalar(strQuery).ToString();
                strQuery = "SELECT A.VISITID,B.SECTIONID,B.SECTIONNAME,B.SECTIONLABEL,A.TABORDER FROM ALLVISITSECTIONSLIST A JOIN ALLSECTIONLIST B ON A.SECTIONID = B.SECTIONID JOIN ALLVISITLIST C ON A.VISITID = C.VISITID WHERE A.VISITID!= 99 and A.Versionid=" + strCurrVersionID + " and B.versionid=" + strCurrVersionID + " and C.versionid=" + strCurrVersionID;
                strQuery = strQuery + " UNION SELECT VISITID,SECTIONID,SECTIONNAME,SECTIONLABEL,TABORDER FROM CRFVISITSECTIONS where visitid >5999 order by VISITID,TABORDER";
                dtblSection = objDBHelper.FillDataTable(strQuery);
            }
            catch (Exception exGetAllVisitSection)
            {
                AccLogHandler.LogException(pstrTrialName, exGetAllVisitSection);
                WriteToLog(exGetAllVisitSection.StackTrace);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        #endregion GetAllVisits

        #region MergeVisits
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : MergeVisits
        Description   : Method is Merge the multi Visits pdf 
        Author        : S.MOHAMMED KABIR REBAI
        Arguments     : pstrarrCRFObjectID ,pstrDrivePath
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void MergeVisits(string pstrarrCRFObjectID, string pstrTrialName)
        {
            EvoPdf.HtmlToPdf.PdfDocument.Document lobjMergeDoc = new EvoPdf.HtmlToPdf.PdfDocument.Document();
            lobjMergeDoc.AutoCloseAppendedDocs = true;
            string lstrOutputFilePath = string.Empty;            
            lobjMergeDoc.LicenseKey = "Jg0UBhUVBhURFwYUCBYGFRcIFxQIHx8fHw==";
            try
            {
                for (int i = 0; i < marrVisitId.Length; ++i)
                {
                    string lstrSectionID = string.Empty;
                    if (marrSecVisitId != null && marrSecVisitId.Count() > 0)
                    {
                        var tempVisit = marrVisitId[i][0];
                        var tempsecvisit = marrSecVisitId.Select(a => a).Where(a => a.Contains(marrVisitId[i][0] + "*")).ToArray();
                        for (int index = 0; index < tempsecvisit.Length; index++)
                        {
                            lstrSectionID += lstrSectionID == string.Empty ? tempsecvisit[index].ToString().Split('*')[1] : "," + tempsecvisit[index].ToString().Split('*')[1];

                        }
                    }
                   DataRow[] result =null;
                    if (lstrSectionID == string.Empty)
                    {
                        result = dblsection.Select("VISITID = " + marrVisitId[i][0] + "");
                    }
                    else
                    {
                        result = dblsection.Select("VISITID = " + marrVisitId[i][0] + " AND SECTIONID IN (" + lstrSectionID + ")", "TABORDER ASC");
                    }
                    for (int k = 0; k < result.Length; k++)
                    {
                        string lstrMergeDocPath = strFilePath + "_" + marrVisitId[i][0].ToString() + "_" + result[k][1].ToString() + ".pdf";
                        EvoPdf.HtmlToPdf.PdfDocument.Document lobjAddDoc = new EvoPdf.HtmlToPdf.PdfDocument.Document(strFilePath + "_" + marrVisitId[i][0].ToString() + "_" + result[k][1].ToString() + ".pdf");
                        lobjMergeDoc.AppendDocument(lobjAddDoc);
                    }
                }


                ExplicitDestination[] expDest = new ExplicitDestination[lobjMergeDoc.Bookmarks.Count];
                string[] strBkmText = new string[lobjMergeDoc.Bookmarks.Count];

                for (int lintLoop = 0; lintLoop < lobjMergeDoc.Bookmarks.Count; ++lintLoop)
                {
                    if (lobjMergeDoc.Bookmarks[lintLoop].Text.Trim().Contains(">>"))
                    {

                        expDest[lintLoop] = lobjMergeDoc.Bookmarks[lintLoop].Destination;
                        strBkmText[lintLoop] = lobjMergeDoc.Bookmarks[lintLoop].Text;
                        //lintDestLoop++;
                    }
                }
                while (lobjMergeDoc.Bookmarks.Count > 0)
                {
                    lobjMergeDoc.Bookmarks.Remove(0);
                }

                string strBookMarkText = string.Empty;
                string strSectionName = string.Empty;
                string strVisitName = string.Empty;
                string strPrevVisitName = string.Empty;
                Bookmark bkparent = null;
                Bookmark bk = null;
                Bookmark bkChild = null;
                int intBookMarkCount = 0;
                try
                {
                    for (intBookMarkCount = 0; intBookMarkCount < strBkmText.Length; intBookMarkCount++)
                    {
                        strBookMarkText = strBkmText[intBookMarkCount].Replace(">>", "^");
                        string[] strBookMark = strBookMarkText.Split('^');
                        strVisitName = strBookMark[0].ToString();
                        if (intBookMarkCount == 0)
                        {
                            bkparent = lobjMergeDoc.AddBookmark("BY VISIT", expDest[intBookMarkCount]);
                        }
                        if (strPrevVisitName != strVisitName)
                        {
                            bk = lobjMergeDoc.AddBookmark(strVisitName, expDest[intBookMarkCount], bkparent);
                            strPrevVisitName = strVisitName;
                        }
                        if (strBookMark.Length == 2)
                        {
                            strSectionName = strBookMark[1].ToString();
                            bkChild = lobjMergeDoc.AddBookmark(strSectionName, expDest[intBookMarkCount], bk);
                        }
                    }
                }
                catch (Exception ex)
                {
                    WriteToLog(ex.Message);
                    WriteToLog(ex.StackTrace);
                }

                lobjMergeDoc.Save(strFilePath + "_" + strCRFObjectID + ".pdf");
                if (lobjMergeDoc != null)
                {
                    lobjMergeDoc.Close();
                    lobjMergeDoc = null;
                    GC.Collect();
                }
                for (int i = 0; i < marrVisitId.Length; ++i)
                {
                    DataRow[] result2 = dblsection.Select("VISITID = " + marrVisitId[i][0] + "");
                    for (int k = 0; k < result2.Length; k++)
                    {
                        if (System.IO.File.Exists(strFilePath + "_" + marrVisitId[i][0].ToString() + "_" + result2[k][1].ToString() + ".pdf"))
                            System.IO.File.Delete(strFilePath + "_" + marrVisitId[i][0].ToString() + "_" + result2[k][1].ToString() + ".pdf");
                    }
                }
            }
            catch (Exception ex)
            {
                WriteToLog(ex.Message);
                WriteToLog(ex.StackTrace);
            }
        }
        #endregion MergeVisits

        #region GetSpeficVisits
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSpeficVisits
        Description   : Method is get All visit for the CRFObjectid
        Author        : M.vasanth
        Arguments     : pstrarrCRFObjectID ,marrVisitId
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void GetSpeficVisits(string pstrTrialName, string pstrarrCRFObjectID, string pstrVisitid, ref string[][] marrVisitId)
        {
            DataTable ldtlAllVisits = new DataTable();
            try
            {
                mobjDBHelper = new DBHelper();
                mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                string lstrSQL = "select visitid,VISITNAME,crfobjectid from crfvisits where crfobjectid =" + pstrarrCRFObjectID + " and visitid in (" + pstrVisitid + ") order by visitid, visitorder";
                //   string lstrSQL = "select crfvisits.visitid,crfvisits.visitname, allsectionlist.sectionname from crfvisitsections inner join crfvisits on crfvisits.visitid = crfvisitsections.visitid and crfvisits.crfobjectid = crfvisitsections.crfobjectid inner join allsectionlist on allsectionlist.sectionid = crfvisitsections.sectionid where crfvisits.crfobjectid = " + pstrarrCRFObjectID + "   order by crfvisits.visitid";
                ldtlAllVisits = mobjDBHelper.FillDataTable(lstrSQL);
                marrVisitId = ldtlAllVisits.Rows.OfType<DataRow>().Select(r => ldtlAllVisits.Columns.OfType<DataColumn>().Select(c => Convert.ToString(r[c.ColumnName])).ToArray()).ToArray();
            }
            catch (Exception exGetAllVisits)
            {
                AccLogHandler.LogException(pstrTrialName, exGetAllVisits);
                WriteToLog(exGetAllVisits.Message);
                WriteToLog(exGetAllVisits.StackTrace);
            }
            finally
            {
                if (mobjDBHelper != null)
                    mobjDBHelper = null;
            }
        }

        #endregion GetAllVisits
    }
}
