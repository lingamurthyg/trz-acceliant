/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : ExportImport.aspx.cs
Type : Site Interface 
Description : This page is used to Export and Import Sites, Users and Roles.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 07-Sep-2012
Last Modified on : 21-Nov-2012
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author Change       Description
0.01        21-Nov-2012     SaranyaDevi.G       Bug-19 Fixed
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.DataHandler;
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;


namespace Acceliant.Sites
{
    public partial class ExportImport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                rbexport.Checked = true;
            
                if (!IsPostBack)
                {
                    Localization();
                    LoadExportImport();
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            string[] strarrResourceID = { "RES_LBL_EXPORTIMPORTSITES", "RES_BTN_EXPORTSITES", "RES_BTN_IMPORTSITES", "RES_MSG_CANNOTIMPORTTOACTIVETRIAL", "RES_BTN_SUBMIT", "RES_LBL_CANCEL", "RES_MSG_NOTALLITEMSIMPORTED", "RES_MSG_SUMMARYHEADING", "RES_MSG_SELECTFILETOIMPORT","RES_MSG_INVALIDXMLFILETOIMPORT","RES_MSG_XMLFILECOMPLETEMSG" };
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblLegend.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblExport.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblImport.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblNote.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["NotImported"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["SummaryText"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();                
                ViewState["FileNotImported"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["InvalidXML"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["XMLFileMessage"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();                
            }
        }
        private void LoadExportImport()
        {
            StringBuilder strQuery = new StringBuilder();
            int intCount = 0;
            try
            {
                if (rbexport.Checked == true)
                {
                    rbimport.Checked = false;
                    FileUpload.Enabled = false;
                }
                else
                {
                    rbexport.Checked = false;
                }
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(STATUS) FROM SITE WHERE STATUS <> 'O'");
                DBHelper objDBHelper = new DBHelper(strTrialName);
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intCount > 0)
                {
                    rbimport.Checked = false;
                    rbimport.Enabled = false;
                    FileUpload.Enabled = false;
                }
                else
                {
                    rbimport.Enabled = true;
                    FileUpload.Enabled = true;
                }
            }
            catch (Exception ExLoad)
            {
                AccLogHandler.LogException(strTrialName, ExLoad);
            }
            finally
            {                
            }
        }
        protected void cmdSubmit_Click(object sender, EventArgs e)
        {                        
            if (rbexport.Checked == true && rbimport.Checked == false)
            {
                bool blnExportdata = ExportData();
                if (blnExportdata == true)
                {
                    SendMailFromCTForms();
                }
            }
            else if (rbimport.Checked == true)
            {
                bool ValidEntry = Validation();
                if (ValidEntry == true)
                {
                    UploadFile();
                }
            }            
        }
        private bool Validation()
        {
            if (FileUpload.FileContent.Length == 0)
            {
                lblStatusMsg.Text = "";
                lblSummary.Text = ViewState["SummaryText"].ToString();
                lblStatusMsg.Text = ViewState["FileNotImported"].ToString();
                return false;
            }
            return true;
        }
        private void UploadFile()
        {
            string strDirBasePath = string.Empty;
            bool blnImport = false;
            try
            {
                CTAdmin objAdmin = new CTAdmin();            
                strDirBasePath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDirBasePath = strDirBasePath + strTrialName + "\\AdminImport\\";
                
                if (FileUpload.PostedFile.ContentLength > 0)
                {
                    FileUpload.SaveAs(strDirBasePath + FileUpload.FileName);
                }
                blnImport = ImportData(FileUpload.FileName);
            }
            catch (Exception ExUploadFile)
            {
                AccLogHandler.LogException(strTrialName, ExUploadFile);
            }
            finally
            {                
            }
            if (blnImport == true)
            {
                NavigateToListPage();
            }
        }
        private bool ExportData()
        {
            string strDirBasePath = string.Empty;
            DataSet dsetExport = null;
            DataSet dsetResources = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();            
            string strResourceDesc = string.Empty;            
            string strSQLSites = string.Empty;
            string strSQLUsers = string.Empty;
            string strSQLRoles = string.Empty;
            string strSQLResources = string.Empty;
            string strExport = string.Empty;
            bool blnResult = false;
            try
            {
                DateTime dt = DateTime.Today;
                string strDate = dt.ToString("MMM-dd-yyyy").ToUpper();
                CTAdmin objAdmin = new CTAdmin();
                strDirBasePath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDirBasePath = strDirBasePath + strTrialName + "\\AdminExport\\" + strTrialName + "(" + strDate + ")" + ".xml";
                ViewState["FileNameWithPath"] = strDirBasePath;
                ViewState["FileName"] = strTrialName + "(" + strDate + ")" + ".xml";
                strExport = "<TRIAL NAME = '" + strTrialName + "'>";

                #region "Exports Site Details"
                strSQLSites = "SELECT SITENAME,SITEIDENTIFIER,INVNAME,SITETRIALEXP,SITETYPE,STATUS,SITEADDRESS1,SITEADDRESS2,SITECITY,SITESTATE,SITECOUNTRY,SITEZIPCODE,SITEPHONE,SITEOTHERPHONE,SITEFAXNO,CPFIRSTNAME,CPLASTNAME,CPTITLE,CPOTHERPHONE,CPWORKPHONE,CPMOBILE,CPFAXNO,CPEMAIL,SITECRFVERSION FROM SITE WHERE STATUS <>'Y' ORDER BY SITEID ASC";
                dsetExport = new DataSet();
                DBHelper objDBHelper = new DBHelper(strTrialName);            
                dsetExport = objDBHelper.FillDataSet(strSQLSites);
                strExport = strExport + "\r\n" + "<SITES>";
                for (int i = 0; i < dsetExport.Tables[0].Rows.Count; i++)
                {
                    strSQLSites = "SITENAME = '" + dsetExport.Tables[0].Rows[i][0].ToString() + "'";
                    strSQLSites = strSQLSites + " SITEIDENTIFIER = '" + dsetExport.Tables[0].Rows[i][1].ToString() + "'";
                    strSQLSites = strSQLSites + " INVNAME = '" + dsetExport.Tables[0].Rows[i][2].ToString() + "'";
                    strSQLSites = strSQLSites + " SITETRIALEXP = '" + dsetExport.Tables[0].Rows[i][3].ToString() + "'";
                    strSQLSites = strSQLSites + " SITETYPE = '" + dsetExport.Tables[0].Rows[i][4].ToString() + "'";
                    strSQLSites = strSQLSites + " STATUS = '" + dsetExport.Tables[0].Rows[i][5].ToString() + "'";
                    strSQLSites = strSQLSites + " SITEADDRESS1 = '" + dsetExport.Tables[0].Rows[i][6].ToString() + "'";
                    strSQLSites = strSQLSites + " SITEADDRESS2 = '" + dsetExport.Tables[0].Rows[i][7].ToString() + "'";
                    strSQLSites = strSQLSites + " SITECITY = '" + dsetExport.Tables[0].Rows[i][8].ToString() + "'";
                    strSQLSites = strSQLSites + " SITESTATE = '" + dsetExport.Tables[0].Rows[i][9].ToString() + "'";
                    strSQLSites = strSQLSites + " SITECOUNTRY = '" + dsetExport.Tables[0].Rows[i][10].ToString() + "'";
                    strSQLSites = strSQLSites + " SITEZIPCODE = '" + dsetExport.Tables[0].Rows[i][11].ToString() + "'";
                    strSQLSites = strSQLSites + " SITEPHONE = '" + dsetExport.Tables[0].Rows[i][12].ToString() + "'";
                    strSQLSites = strSQLSites + " SITEOTHERPHONE = '" + dsetExport.Tables[0].Rows[i][13].ToString() + "'";
                    strSQLSites = strSQLSites + " SITEFAXNO = '" + dsetExport.Tables[0].Rows[i][14].ToString() + "'";
                    strSQLSites = strSQLSites + " CPFIRSTNAME = '" + dsetExport.Tables[0].Rows[i][15].ToString() + "'";
                    strSQLSites = strSQLSites + " CPLASTNAME = '" + dsetExport.Tables[0].Rows[i][16].ToString() + "'";
                    strSQLSites = strSQLSites + " CPTITLE = '" + dsetExport.Tables[0].Rows[i][17].ToString() + "'";
                    strSQLSites = strSQLSites + " CPOTHERPHONE = '" + dsetExport.Tables[0].Rows[i][18].ToString() + "'";
                    strSQLSites = strSQLSites + " CPWORKPHONE = '" + dsetExport.Tables[0].Rows[i][19].ToString() + "'";
                    strSQLSites = strSQLSites + " CPMOBILE = '" + dsetExport.Tables[0].Rows[i][20].ToString() + "'";
                    strSQLSites = strSQLSites + " CPFAXNO = '" + dsetExport.Tables[0].Rows[i][21].ToString() + "'";
                    strSQLSites = strSQLSites + " CPEMAIL = '" + dsetExport.Tables[0].Rows[i][22].ToString() + "'";
                    strSQLSites = strSQLSites + " SITECRFVERSION = '" + dsetExport.Tables[0].Rows[i][23].ToString() + "'";

                    strSQLSites = "<SITE " + strSQLSites + "/>";
                    strExport = strExport + "\r\n" + strSQLSites;
                }
                strExport = strExport + "\r\n" + "</SITES>";
                dsetExport.Dispose();
                #endregion "Exports Site Details"

                #region "Exports User Details"
                strSQLUsers = "SELECT A.LOGINID,B.FIRSTNAME,B.LASTNAME,B.PASSWORD,B.WORKPHONENO,B.HOMEPHONENO,B.FAXNO,B.EMAILID,A.ISACTIVE,B.PICTURE,B.TIMEZONE,B.TITLE,A.ROLENAME,A.SITELIST,B.LMSPASSSTATUS,B.SEQQTNID,B.SEQANS,B.LOCKED,B.ROLEID,B.SEQQTNID2,B.SEQANS2 FROM USERLISTVIEW A,CTUSER B WHERE A.LOGINID IN (SELECT DISTINCT LOGINID FROM CTUSER WHERE ISACTIVE<>2) AND A.LOGINID = B.LOGINID";
                dsetExport = new DataSet();
                dsetExport = objDBHelper.FillDataSet(strSQLUsers.ToString());
                strExport = strExport + "\r\n" + "<USERS>";
                for (int i = 0; i < dsetExport.Tables[0].Rows.Count; i++)
                {
                    strSQLUsers = "LOGINID ='" + dsetExport.Tables[0].Rows[i][0].ToString() + "'";
                    strSQLUsers = strSQLUsers + " FIRSTNAME ='" + dsetExport.Tables[0].Rows[i][1].ToString() + "'";
                    strSQLUsers = strSQLUsers + " LASTNAME ='" + dsetExport.Tables[0].Rows[i][2].ToString() + "'";
                    strSQLUsers = strSQLUsers + " PASSWORD ='" + dsetExport.Tables[0].Rows[i][3].ToString() + "'";
                    strSQLUsers = strSQLUsers + " WORKPHONENO ='" + dsetExport.Tables[0].Rows[i][4].ToString() + "'";
                    strSQLUsers = strSQLUsers + " HOMEPHONENO ='" + dsetExport.Tables[0].Rows[i][5].ToString() + "'";
                    strSQLUsers = strSQLUsers + " FAXNO ='" + dsetExport.Tables[0].Rows[i][6].ToString() + "'";
                    strSQLUsers = strSQLUsers + " EMAILID ='" + dsetExport.Tables[0].Rows[i][7].ToString() + "'";
                    strSQLUsers = strSQLUsers + " ISACTIVE ='" + dsetExport.Tables[0].Rows[i][8].ToString() + "'";
                    strSQLUsers = strSQLUsers + " PICTURE ='" + dsetExport.Tables[0].Rows[i][9].ToString() + "'";
                    strSQLUsers = strSQLUsers + " TIMEZONE ='" + dsetExport.Tables[0].Rows[i][10].ToString() + "'";
                    strSQLUsers = strSQLUsers + " TITLE ='" + dsetExport.Tables[0].Rows[i][11].ToString() + "'";
                    strSQLUsers = strSQLUsers + " ROLENAME ='" + dsetExport.Tables[0].Rows[i][12].ToString() + "'";
                    if (dsetExport.Tables[0].Rows[i][13].ToString() == "ALL")
                    {
                        strSQLUsers = strSQLUsers + " SITELIST = '-10000'";
                    }
                    else
                    {
                        strSQLUsers = strSQLUsers + " SITELIST = '" + dsetExport.Tables[0].Rows[i][13].ToString() + "'";
                    }
                    strSQLUsers = strSQLUsers + " LMSPASSSTATUS ='" + dsetExport.Tables[0].Rows[i][14].ToString() + "'";
                    strSQLUsers = strSQLUsers + " SEQQTNID ='" + dsetExport.Tables[0].Rows[i][15].ToString() + "'";
                    strSQLUsers = strSQLUsers + " SEQANS ='" + dsetExport.Tables[0].Rows[i][16].ToString() + "'";
                    strSQLUsers = strSQLUsers + " LOCKED ='" + dsetExport.Tables[0].Rows[i][17].ToString() + "'";
                    strSQLUsers = strSQLUsers + " ROLEID ='" + dsetExport.Tables[0].Rows[i][18].ToString() + "'";
                    strSQLUsers = strSQLUsers + " SEQQTNID2 ='" + dsetExport.Tables[0].Rows[i][19].ToString() + "'";
                    strSQLUsers = strSQLUsers + " SEQANS2 ='" + dsetExport.Tables[0].Rows[i][20].ToString() + "'";
                    strSQLUsers = "<USER " + strSQLUsers + "/>";
                    strExport = strExport + "\r\n" + strSQLUsers;                   
                }
                strExport = strExport + "\r\n" + "</USERS>";
                dsetExport.Dispose();
                #endregion "Exports User Details"

                #region "Exports Role Details"
                strSQLRoles = "SELECT ROLEID,ROLENAME,ROLETIMESTAMP,LASTUPDATEDLOGINID FROM CTROLE WHERE ISDELETED = 0 ORDER BY UPPER(ROLENAME)";
                dsetExport = new DataSet();
                dsetExport = objDBHelper.FillDataSet(strSQLRoles.ToString());
                strExport = strExport + "\r\n" + "<ROLES>";
                for (int i = 0; i < dsetExport.Tables[0].Rows.Count; i++)
                {
                    strSQLRoles = "<ROLE ROLEID ='" + dsetExport.Tables[0].Rows[i][0].ToString() + "' ROLENAME ='" + dsetExport.Tables[0].Rows[i][1].ToString() + "' ROLETIMESTAMP='" + dsetExport.Tables[0].Rows[i][2].ToString() + "' LASTUPDATEDLOGINID='" + dsetExport.Tables[0].Rows[i][3].ToString() + "' >";
                    strExport = strExport + "\r\n" + strSQLRoles;
                    strSQLResources = "SELECT PRIVILEGEID,PERMISSION FROM CTROLERESOURCE WHERE ROLEID='" + dsetExport.Tables[0].Rows[i][0].ToString() + "'";
                    dsetResources = new DataSet();
                    dsetResources = objDBHelper.FillDataSet(strSQLResources.ToString());
                    for (int j = 0; j < dsetResources.Tables[0].Rows.Count; j++)
                    {
                        strSQLResources = "<PRIVILEGE PRIVILEGEID = '" + dsetResources.Tables[0].Rows[j][0].ToString() + "' PERMISSION = '" + dsetResources.Tables[0].Rows[j][1].ToString() + "' />";
                        strExport = strExport + "\r\n" + strSQLResources;
                    }
                    strExport = strExport + "\r\n" + "</ROLE>";
                }
                strExport = strExport + "\r\n" + "</ROLES>";
                #endregion "Exports Role Details"
                strExport = strExport + "\r\n" + "</TRIAL>";
                StreamWriter objFile = new StreamWriter(strDirBasePath);
                if (strExport != string.Empty)
                    objFile.Write(strExport);
                objFile.Close();
                
                MessageBox.Show(ViewState["XMLFileMessage"].ToString());
                blnResult = true;
                              
            }
            catch (Exception ExSubmitData)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExSubmitData);                
            }
            finally
            {
                if(dsetExport!=null)
                    dsetExport.Dispose();
                if (dsetResources != null)
                    dsetResources.Dispose();                
            }
            return blnResult;
        }
        private bool SendMailFromCTForms()
        {
            string strUTCDateTime = TimeZoneUtility.GetUTC();            
            string strSubject = string.Empty;
            bool blnResult = false;
            string strMessage = string.Empty;
            try
            {
                Mail objMail = new Mail();
                strSubject = "Requested Site/User Export file available.";
                strMessage = "The requested site/user export file is available for download.";
                strMessage +=  "\r\nClick the link to download the file.\r\n\r\n";
                strMessage +=  "</HTML><B>Generation date and time:</B>&nbsp;";
                strMessage +=  strUTCDateTime + " GMT \r\n <B>File name:</B>&nbsp;";
                strMessage +=  "<A href=\"javascript:ShowSiteExportedFile('";
                strMessage += ViewState["FileName"].ToString();
                strMessage += "')\">" + ViewState["FileName"].ToString() + "</A>";
                objMail.SendMailFromCTForms(strSessionID, strTrialName, strLoginID, strLoginID, strSubject, strMessage, strUTCDateTime);
                blnResult = true;
            }
            catch (Exception ExSendMail)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExSendMail);                
            }
            finally
            {
            }
            return blnResult;
        }
        private bool ImportData(string strFileName)
        {
            string strBasePath = string.Empty;
            string strDirBasePath = string.Empty;
            DBHelper objDBHelper = null;
            DataSet dsetImports = null;
            IDbConnection dconImportData = null;
            IDbTransaction dtrImportData = null;
            StringBuilder strQuery = new StringBuilder();
            int intValue = 0;
            int intCount = 0;
            int intCountUser = 0;
            int intLoginID = 0;
            int intResult = 0;
            int intFolderID = 0;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string[] strarrSites = null;
            int intSiteID = 0;
            bool FileNotImported = false;
            string strImport = string.Empty;
            bool blnResult = false;
            try
            {
                CTAdmin objAdmin = new CTAdmin();            
                strBasePath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDirBasePath = strBasePath + strTrialName + "\\AdminImport\\" + strFileName;
                dsetImports = new DataSet();
                dsetImports.ReadXml(strDirBasePath);
                string Path = strBasePath + strTrialName + "\\AdminImport\\ImportLog.txt";
                string strLog = "<B>FILENAME : " + strFileName + "</B><BR><B>ITEMS NOT IMPORTED :</B><BR>";                          

                #region "Imports Site Details"
                objDBHelper = new DBHelper(strTrialName);
                dconImportData = objDBHelper.GetConnObject();
                dtrImportData = dconImportData.BeginTransaction();
                for (int i = 0; i < dsetImports.Tables[2].Rows.Count; i++)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(SITEIDENTIFIER) FROM SITE WHERE UPPER(SITEIDENTIFIER)=UPPER('" + dsetImports.Tables[2].Rows[i][1].ToString() + "')");
                    intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrImportData));
                    if (intCount > 0)
                    {
                        strImport = strImport + "SITE:" + dsetImports.Tables[2].Rows[i][1].ToString() + "<BR>";
                        FileNotImported = true;
                        continue;
                    }                    
                    if (i < dsetImports.Tables[2].Rows.Count)
                    {
                        #region "Sequence from Dual for SiteID"
                        strQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strQuery.Append("SELECT SITEID_SEQ.NEXTVAL FROM DUAL");
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strQuery.Append("SELECT NEXT VALUE FOR SITEID_SEQ");
                        }
                        intValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        #endregion "Sequence from Dual for SiteID"
                        #region "Insertion into Site"
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO SITE(SITEID,SITENAME,SITEIDENTIFIER,INVNAME,SITETRIALEXP,SITETYPE,STATUS,SITEADDRESS1,SITEADDRESS2,SITECITY,SITESTATE,SITECOUNTRY,SITEZIPCODE,SITEPHONE,SITEOTHERPHONE,SITEFAXNO,CPFIRSTNAME,CPLASTNAME,CPTITLE,CPOTHERPHONE,CPWORKPHONE,CPMOBILE,CPFAXNO,CPEMAIL,SITECRFVERSION)");
                        strQuery.Append("VALUES('" + intValue + "','" + dsetImports.Tables[2].Rows[i][0].ToString() + "','" + dsetImports.Tables[2].Rows[i][1].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][2].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][3].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][4].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][5].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][6].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][7].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][8].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][9].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][10].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][11].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][12].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][13].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][14].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][15].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][16].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][17].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][18].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][19].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][20].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][21].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][22].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[2].Rows[i][23].ToString() + "')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(),dtrImportData);
                        #endregion "Insertion into Site"
                        #region "Sequence from Dual for FolderID"
                        strQuery.Length = 0;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strQuery.Append("SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL");
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strQuery.Append("SELECT NEXT VALUE FOR DOCID_SEQ");
                        }
                        intFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        #endregion "Sequence from Dual for FolderID"
                        #region "Insertion into Folder"
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO FOLDER(FOLDERID,NAME,SITEID,CREATEDTIME,LASTMODIFIED,PARENTFOLDERID,HEIGHT,DELETED,CREATORNAME)");
                        strQuery.Append("VALUES('" + intFolderID + "','" + dsetImports.Tables[2].Rows[i][2].ToString() + "','" + intValue + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                        strQuery.Append("'" + intFolderID + "', '0','N' ,'" + strLoginID + "')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrImportData);
                        #endregion "Insertion into Folder"
                   }                                      
                }
                #endregion "Imports Site Details"

                #region "Imports User Details"
                for (int i = 0; i < dsetImports.Tables[4].Rows.Count; i++)
                {
                    #region "Verify LoginId"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(LOGINID) USERCOUNT FROM CTUSER WHERE UPPER(LOGINID) = UPPER('" + dsetImports.Tables[4].Rows[i][0].ToString() + "')");
                    intCountUser = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrImportData));
                    if (intCountUser <= 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(LOGINID) USERCOUNT FROM EPRO_CTUSER WHERE UPPER(LOGINID) = UPPER('" + dsetImports.Tables[4].Rows[i][0].ToString() + "')");
                        intLoginID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrImportData));
                    }
                    if (intLoginID > 0 || intCountUser > 0)
                    {
                        strImport = strImport + "USER:" + dsetImports.Tables[4].Rows[i][1].ToString() + "<BR>";
                        FileNotImported = true;
                        continue;
                    }
                    #endregion "Verify LoginId"

                    if (i < dsetImports.Tables[4].Rows.Count)
                    {
                        #region "Insert User Info"
                        strQuery.Length = 0;
                        strQuery.Append("INSERT into CTUSER(LOGINID,USERTIMESTAMP,FIRSTNAME,LASTNAME,PASSWORD,PASSWORDCHANGEDATE,WORKPHONENO,HOMEPHONENO,FAXNO,EMAILID,ISACTIVE,PICTURE,TIMEZONE,TITLE,LMSPASSSTATUS,SEQQTNID,SEQANS,LOCKED,ROLEID,ISFIRSTLOGIN,LASTUPDATEDLOGINID,SEQQTNID2,SEQANS2)");
                        strQuery.Append("VALUES('" + dsetImports.Tables[4].Rows[i][0].ToString() + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][1].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][2].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][3].ToString() + "',");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][4].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][5].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][6].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][7].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][8].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][9].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][10].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][11].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][14].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][15].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][16].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][17].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][18].ToString() + "', '1','" + strLoginID + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][19].ToString() + "',");
                        strQuery.Append("'" + dsetImports.Tables[4].Rows[i][20].ToString() + "')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrImportData);
                        #endregion "Insert User Info"

                        #region "Insert into CTUSERSITE"
                        if (dsetImports.Tables[4].Rows[i][13].ToString() == "-10000")
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO CTUSERSITE(LOGINID,SITEID,ASSIGNTYPE)");
                            strQuery.Append("VALUES('" + dsetImports.Tables[4].Rows[i][0].ToString() + "', '-10000', 'I' )");
                            intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrImportData);
                        }
                        else
                        {
                            string strSites = dsetImports.Tables[4].Rows[i][13].ToString();
                            strarrSites = strSites.Split(',');
                            strQuery.Length = 0;
                            for (int j = 0; j < strarrSites.Length; j++)
                            {
                                strQuery.Length = 0;
                                strQuery.Append("SELECT SITEID FROM SITE WHERE SITEIDENTIFIER='" + strarrSites[j].ToString() + "'");
                                intSiteID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(),dtrImportData));

                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO CTUSERSITE(LOGINID,SITEID,ASSIGNTYPE)");
                                strQuery.Append("VALUES('" + dsetImports.Tables[4].Rows[i][0].ToString() + "', '" + intSiteID + "', 'I' )");
                                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrImportData);
                            }

                        }
                        #endregion "Insert into CTUSERSITE"
                    }                    
                }
                #endregion "Imports User Details"

                #region "Imports Roles Details"
                for (int i = 0; i < dsetImports.Tables[6].Rows.Count; i++)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(ROLEID) FROM CTROLE WHERE UPPER(ROLEID)=UPPER('" + dsetImports.Tables[6].Rows[i][1].ToString() + "')");
                    intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrImportData));
                    if (intCount > 0)
                    {
                        strImport = strImport + "ROLE:" + dsetImports.Tables[6].Rows[i][1].ToString() + "<BR>";
                        FileNotImported = true;
                        continue;
                    }

                    if (i < dsetImports.Tables[6].Rows.Count)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO CTROLE(ROLEID,ROLENAME,ROLETIMESTAMP,ISDELETED,LASTUPDATEDLOGINID)VALUES('" + dsetImports.Tables[6].Rows[i][1].ToString() + "','" + dsetImports.Tables[6].Rows[i][2].ToString() + "',");//'" + dsetImports.Tables[6].Rows[i][3].ToString() + "','0','" + strLoginID + "')");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                        strQuery.Append(" '0', '" + strLoginID + "')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrImportData);

                        for (int j = 0; j < dsetImports.Tables[7].Rows.Count; j++)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO CTROLERESOURCE(ROLEID,PRIVILEGEID,PERMISSION)VALUES('" + dsetImports.Tables[6].Rows[i][1].ToString() + "','" + dsetImports.Tables[7].Rows[j][0].ToString() + "','" + dsetImports.Tables[7].Rows[j][1].ToString() + "')");
                            intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrImportData);
                        }
                    }
                }
                #endregion "Imports Roles Details"
                
                StreamWriter objFile = new StreamWriter(Path);                
                strLog = strLog + strImport;
                objFile.Write(strLog);
                objFile.Close();
                dtrImportData.Commit();
                if (FileNotImported == true)
                {
                    Response.Write("<script>if(!confirm('" + ViewState["NotImported"] + "'));{window.open('../Sites/ViewLogFile.aspx','','width=550,height=400, screenx=50,screeny=150,left=50,top=50,toolbar=1,resizable=1,scrollbars=1');}</script>");
                    blnResult= true;
                }
                blnResult = true;
            }
            catch (Exception ExSubmitData)
            {
                blnResult = false;
                if(dtrImportData!=null)
                    dtrImportData.Rollback();
                AccLogHandler.LogException(strTrialName, ExSubmitData);
                lblStatusMsg.Text = "";
                lblSummary.Text = ViewState["SummaryText"].ToString();
                lblStatusMsg.Text = ViewState["InvalidXML"].ToString();                
            }
            finally
            {
                if(dsetImports != null)
                    dsetImports = null;
                if (objDBHelper != null)
                    dtrImportData = null;
                objDBHelper.GetConnObject().Close();                
                objDBHelper = null;
            }
            return blnResult;
        }    
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();
        }
        protected void NavigateToListPage()
        {
            Server.Transfer("SiteList.aspx?PageSelected=SiteList");
        } 
    }
}