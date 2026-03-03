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
        
        public void CRFSubjectPrint(string pstrTrialName, string pstrLoginID, string strSites, string strCRFObjectIDs, string pstrPrintSeq, string pstrDataFilesPath, string pstrAppServerIPpath)
        {
            try
            {
                DataTable ldtblCRFs = GetCRFObjectIDs(pstrTrialName, strSites, strCRFObjectIDs);
                foreach (DataRow drow in ldtblCRFs.Rows)
                {
                    strCRFObjectID = drow["CRFOBJECTID"].ToString();
                    strSubjectID = drow["SUBJECTID"].ToString();
                    strSubjects = strSubjects + strSubjectID + ",";
                    strSubjectInitials = drow["SUBJECTINITIALS"].ToString();
                    strSubjectIdentifier = drow["SITEIDENTIFIER"].ToString();
                    marrVisitId = null;
                    GetAllVisits(pstrTrialName, strCRFObjectID, ref marrVisitId);
                    ConvertHtmltoPDF(pstrTrialName, pstrLoginID, strCRFObjectID, strSubjectID, strSubjectIdentifier, pstrDataFilesPath, pstrAppServerIPpath);
                    MergeVisits(strCRFObjectID, pstrTrialName);
                }
                strSubjects = strSubjects.TrimEnd(',');
                UpdateBulkPrintLog(pstrTrialName, pstrLoginID, pstrPrintSeq);
                SendMail(pstrTrialName, pstrLoginID, strSites);
            }
            catch (Exception ex)
            {
                WriteToLog(ex.Message);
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
                dtblCRFs = objDBHelper.FillDataTable(lstrSQL.ToString());
            }
            catch (Exception ExGetCRFObjectIDs)
            {
                AccLogHandler.LogException(strTrialName, ExGetCRFObjectIDs);
            }
            finally
            {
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
                objDBHelper.ExecuteNonQuery(strSQL.ToString());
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
                objMail.SendMailFromCTForms("1000", strTrialName, strLoginID, strLoginID, strSubjectMessage, strMessage.ToString(), strUTCDateTime);
            }
            catch (Exception objEx)
            {
                throw objEx;
            }
        }

        public void ConvertHtmltoPDF(string pstrTrialName, string pstrLoginID, string pstrCRFObjectID, string pstrSubjectID, string pstrSiteIdentifier, string pstrDataFilesPath, string pstrAppServerIPpath)
        {
            string lstrErrSubjectId = string.Empty;
            EvoPdf.HtmlToPdf.PdfDocument.Document lobjDocument = null;
            string strDataFilesPath = string.Empty;
            try
            {
                mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                strFilePath = GetPathToSavePDF(pstrTrialName, pstrSubjectID, pstrDataFilesPath, pstrSiteIdentifier);
                int lintDestLoop = 0;
                string strFileNameWithPath = string.Empty;
                #region Visitwise Split
                for (int i = 0; i < marrVisitId.Length; ++i)
                {
                    #region Document Properties
                    lobjDocument = new EvoPdf.HtmlToPdf.PdfDocument.Document();
                    lobjDocument.LicenseKey = "Jg0UBhUVBhURFwYUCBYGFRcIFxQIHx8fHw==";
                    lobjDocument.CompressionLevel = PdfCompressionLevel.Normal;
                    lobjDocument.Margins = new Margins(10, 10, 0, 0);
                    lobjDocument.ViewerPreferences.HideToolbar = false;
                    lobjDocument.JpegCompressionEnabled = true;
                    PdfPage lobjPDFPage = lobjDocument.Pages.AddNewPage(PageSize.Letter, new Margins(10, 10, 0, 0), PdfPageOrientation.Portrait);
                    PdfFont lobjPDFFont = lobjDocument.Fonts.Add(new System.Drawing.Font(new System.Drawing.FontFamily("Times New Roman"), 10, System.Drawing.GraphicsUnit.Point));

                    #endregion Document Properties

                    AddElementResult lobjAddResult;
                    HtmlToPdfElement lobjHtmlToPdfElement;
                    string lstrUrlToConvert = string.Empty;

                    lstrUrlToConvert = "http://" + pstrAppServerIPpath + "/Acceliant/CRF/CRFPrintPreview.aspx?BOOKMARK=YES&DISPTYPE=SECTION&CRFOBJECTID=" + pstrCRFObjectID + "&VERSIONID=1&SUBJECTINITIAL=" + strSubjectInitials + "&SITETYPE=&OPTIONSELECTED=&SUBJECTID=" + pstrSubjectID + "&VISITSEL=" + marrVisitId[i][0] + "&SECSEL=&SELOPTION=V&DATAOPTION=true&NOTESOPTION=F&MREASSRE=0&TRIALNAME=" + pstrTrialName + "&LOGINID=Admin&LANGUAGE=English&INCLUDEAUDIT=NO&COLORCODE=#178a7b";

                    lobjHtmlToPdfElement = new HtmlToPdfElement(lstrUrlToConvert);
                    lobjHtmlToPdfElement.NavigationTimeout = 10000000;
                    lobjHtmlToPdfElement.FitWidth = true;
                    lobjHtmlToPdfElement.EmbedFonts = true;
                    lobjHtmlToPdfElement.LiveUrlsEnabled = true;
                    lobjHtmlToPdfElement.JavaScriptEnabled = true;
                    lobjHtmlToPdfElement.StretchToFit = false;
                    lobjHtmlToPdfElement.PdfBookmarkOptions.HtmlElementSelectors = new string[] { "div" };
                    lobjPDFPage.Document.CompressionLevel = PdfCompressionLevel.Best;

                    mobjDBHelper = new DBHelper(pstrTrialName, SchemaName.TRIAL);
                    string lstrSQL = string.Empty;
                    lstrSQL = "select allsectionlist.sectionname from crfvisitsections inner join crfvisits on crfvisits.visitid = crfvisitsections.visitid and crfvisits.crfobjectid = crfvisitsections.crfobjectid inner join allsectionlist on allsectionlist.sectionid = crfvisitsections.sectionid where crfvisits.crfobjectid = " + pstrCRFObjectID + "and crfvisits.visitid=" + marrVisitId[i][0] + " order by crfvisits.visitid";
                    dtblBookMark = mobjDBHelper.FillDataTable(lstrSQL);
                    strBkmText = new string[dtblBookMark.Rows.Count];
                    expDest = new ExplicitDestination[dtblBookMark.Rows.Count];


                    lobjAddResult = lobjPDFPage.AddElement(lobjHtmlToPdfElement);
                    lobjDocument.ViewerPreferences.PageMode = ViewerPageMode.UseOutlines;
                    strFileNameWithPath = strFilePath + "_" + marrVisitId[i][0].ToString() + ".pdf";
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


                    //if (i == 0)
                    //{
                    //    bkparent = lobjDocument.AddBookmark("BY VISIT", expdest);
                    //    bk = lobjDocument.AddBookmark(marrVisitId[i][1], expdest, bkparent);
                    //}
                    //else
                        bk = lobjDocument.AddBookmark(marrVisitId[i][1], expdest);

                    for (var j = 0; j < dtblBookMark.Rows.Count; j++)
                    {
                        string dsd = Convert.ToString(dtblBookMark.Rows[j][0]);
                        lobjDocument.AddBookmark(dsd, expDest[j], bk);
                        //lobjMergeDoc.Bookmarks.AddNewBookmark(Convert.ToString(dtblBookMark.Rows[j][0]), expdest);
                    }

                    lobjDocument.Save(strFileNameWithPath);

                    lobjDocument.Close();
                    lobjDocument = null;
                    GC.Collect();
                }
                #endregion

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
                marrVisitId = ldtlAllVisits.Rows.OfType<DataRow>().Select(r => ldtlAllVisits.Columns.OfType<DataColumn>().Select(c => r[c.ColumnName].ToString()).ToArray()).ToArray();
            }
            catch (Exception exGetAllVisits)
            {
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
                    string lstrMergeDocPath = strFilePath + "_" + marrVisitId[i][0].ToString() + ".pdf";
                    EvoPdf.HtmlToPdf.PdfDocument.Document lobjAddDoc = new EvoPdf.HtmlToPdf.PdfDocument.Document(strFilePath + "_" + marrVisitId[i][0].ToString() + ".pdf");
                    lobjMergeDoc.AppendDocument(lobjAddDoc);                   
                }
                lobjMergeDoc.Save(strFilePath + ".pdf");               
                if (lobjMergeDoc != null)
                {
                    lobjMergeDoc.Close();
                    lobjMergeDoc = null;
                    GC.Collect();
                }
                for (int i = 0; i < marrVisitId.Length; ++i)
                    if (System.IO.File.Exists(strFilePath + "_" + marrVisitId[i][0].ToString() + ".pdf"))
                        System.IO.File.Delete(strFilePath + "_" + marrVisitId[i][0].ToString() + ".pdf");
            }
            catch (Exception exMergeSubject)
            {
                WriteToLog(exMergeSubject.Message);
                WriteToLog(exMergeSubject.StackTrace);
            }
        }

        #endregion MergeVisits

        public string[] RemoveDuplicates(string[] myList)
        {
            System.Collections.ArrayList newList = new System.Collections.ArrayList();

            foreach (string str in myList)
                if (!newList.Contains(str))
                    newList.Add(str);
            return (string[])newList.ToArray(typeof(string));

            //http://10.10.11.16/cliantha/CTForms/CRFPrintPreview.asp?CRFObjectID=5&TrialName=ZYDPLA2&LoginID=Admin&PrnOpt=1&DataOpt=0&VisitNum=0&DisplaySRE=0&SecID=undefined&NotesOpt=1&UTZ=GMT&TZDIFF=0

            //urlToConvert = "http://" + txtServer.Text + "/Acceliant/CRF/CRFPrintPreview.asp?CRFObjectID=" + pstrCRFObjectID + "&TrialName=" + txtTrialName.Text + "&LoginID=" + txtUserId.Text + "&PrnOpt=1&DataOpt=0&VisitNum=" + arrVisitId[i].ToString() + "&DisplaySRE=1&SecID=0&NotesOpt=0&UTZ=GMT Standard Time&TZDIFF=0&PDFMAIL=1&INCLUDEAUDIT=YES&FromPage=BulkPrint";

            // urlToConvert = "http://" + txtServer.Text + "/Acceliant/CTForms/CRFPrintPreview.asp?CRFObjectID=" + pstrCRFObjectID + "&TrialName=" + txtTrialName.Text + "&LoginID=" + txtUserId.Text + "&PrnOpt=1&DataOpt=0&VisitNum=" + marrVisitId[i].ToString() + "&DisplaySRE=1&SecID=0&NotesOpt=0&UTZ=GMT Standard Time&TZDIFF=0&PDFMAIL=1&INCLUDEAUDIT=YES&FromPage=BulkPrint";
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
                intPrintSeq = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                #endregion "Sequence from Dual"
                strFileNameWithPath = pstrDataFilesPath + pstrTrialName + "\\PrintQueue\\" + pstrSiteIdentifier + "\\CRF_" + pstrSiteIdentifier + "_" + pstrSubjectID + "_" + intPrintSeq.ToString();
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

    }
}
