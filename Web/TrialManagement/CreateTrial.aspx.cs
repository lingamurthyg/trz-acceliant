/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Trial Creation
File Name : CreateTrial.aspx.cs
Type : Site Interface 
Description : This page is used to create  trial
Author : venkatesan k
Copyright : Trianz
Current Version : 0.00
Created on :
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.DataHandler;
using System.Data;
using System.Text;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using TrialManagement.APIService;
using Acceliant.CoreLibrary;
using System.Xml;


namespace Acceliant.TrialManagement
{
    public partial class CreateTrial : System.Web.UI.Page
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strAccDataPath = string.Empty;
        string strAccInstPath = string.Empty;
        string strAppServerIP = string.Empty;
        string strOracleInstPath = string.Empty;
        public string strLanguage = string.Empty;
        string strCreateTrialPermission = string.Empty;
        string strModifyTrialPermission = string.Empty;
        string strSiteAllocationPermission = string.Empty;
        string strUserAllocationPermission = string.Empty;
        public string pnlAppend = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            
            if (!IsPostBack)
            {
                if (Convert.ToString(ViewState["FromPage"]) == "TrialList")
                {
                    cmdCreate.Text = "Update";
                    ReadConfig();
                    pnltrialstatus.Visible = true;
                }
                GetInstallationPath();
                Localization();
                GetPermissions();
                ddlGEnUniqSeq.Attributes.Add("OnChange", "javscript:return UniqueSequenceChange('" + ddlGEnUniqSeq.ClientID + "','" + ddlAppendSiteID.ClientID + "')");
                ddlAppendSiteID.Attributes.Add("OnChange", "javascript:return AppendSiteIDChange('" + ddlAppendSiteID.ClientID + "','" + ddlGEnUniqSeq.ClientID + "')");
                ddlUserSubID.Attributes.Add("OnChnage", "javascript:return UserSubIDChange ('" + ddlUserSubID.ClientID + "')");
                txtStartDate.Attributes.Add("readonly", "readonly");
                txtCompletionDate.Attributes.Add("readonly", "readonly");
                txtProtocolDate.Attributes.Add("readonly", "readonly");
                chkPaper.Attributes.Add("onclick", "javascript:PaperClick('" + chkPaper.ClientID + "','" + ddlpapertype.ClientID + "')");                
            }

        }
        private void Initialize()
        {
            try
            {
                if (Convert.ToString(Session["ClientID"]) == "")
                {
                    //Session["ClientID"] = "ACC_1@";
                    Session["ClientID"] = "3";
                }
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                strAccDataPath = System.Configuration.ConfigurationManager.AppSettings["DataFolderPath"].Trim();
                strAppServerIP = System.Configuration.ConfigurationManager.AppSettings["AppServerIP"].Trim();
                strAccInstPath = System.Configuration.ConfigurationManager.AppSettings["AcceliantInstallationPath"].Trim();
                strOracleInstPath = System.Configuration.ConfigurationManager.AppSettings["OracleInstalledPath"].Trim();
                if (!string.IsNullOrEmpty(Request.QueryString["TrialName"]))
                    ViewState["TrialName"] = Request.QueryString["TrialName"].ToString();
                if (!string.IsNullOrEmpty(Request.QueryString["PageSelected"]))
                    ViewState["FromPage"] = Request.QueryString["PageSelected"].ToString();
                this.txtTrialName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtQueueServer.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtaccesscode.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtdrugname.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtsponsor.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtStartDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtCompletionDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtpatients.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtProtocol.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtsites.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtProtocolDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtProtocolVer.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtPhaseNumber.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException("", exInitialize);
            }
            finally
            {
            }
        }
        private void GetInstallationPath()
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            string strInstanceName = string.Empty;
            DataTable dtblInstanceName = new DataTable();
            string strRemoveString = string.Empty;
            DataTable dtblClientName = new DataTable();          
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    string strConn = Configuration.ConnectionString;
                    string[] strarrValues = strConn.Split(';');
                    if (strarrValues.Length > 0)
                    {
                        foreach (string str in strarrValues)
                        {
                            if (str.ToUpper().IndexOf("DATA SOURCE") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                //txtInstanceName.Text = strarrTemp[1].Trim();
                                ViewState["Instancename"] = strarrTemp[1].Trim();
                            }
                        }
                    }
                   
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    DataTable dtblCodDB;
                    strQuery = "SELECT SERVERPROPERTY('INSTANCEDEFAULTPATH') AS [INSTANCENAME]";
                    dtblInstanceName = objDBHelper.FillDataTable(strQuery.ToString());
                    if (dtblInstanceName.Rows.Count > 0)
                    {
                        strInstanceName = dtblInstanceName.Rows[0]["INSTANCENAME"].ToString();
                    }
                    strRemoveString = @"\MSSQL\DATA\";
                    strInstanceName = strInstanceName.Replace(strRemoveString, "");
                    int lintIndex = strInstanceName.LastIndexOf("\\");
                    //txtInstanceName.Text = strInstanceName.Substring(lintIndex);
                    //txtInstanceName.Text = txtInstanceName.Text.Trim('\\');
                    ViewState["Instancename"] = strInstanceName.Substring(lintIndex).ToString().Trim('\\');
                    ViewState["SQLInstallationPath"] = strInstanceName.Substring(0, lintIndex).ToString().Trim();
                    //txtPath.Text = strInstanceName.Replace(txtInstanceName.Text, "");
                    //txtPath.Text = txtPath.Text.Trim('\\');
                    strQuery = "";
                    strQuery = "SELECT NAME FROM master.dbo.sysdatabases WHERE ('[' + name + ']' = 'coding' OR name = 'coding')";
                    dtblCodDB = objDBHelper.FillDataTable(strQuery.ToString());
                    if (dtblCodDB.Rows.Count > 0)
                    {
                        pnlcoding.Visible = false;
                    }
                    else
                    {
                        pnlcoding.Visible = true;
                    }
                    strQuery = "";
                    strQuery = "SELECT NAME FROM master.dbo.sysdatabases WHERE ('[' + name + ']' = 'CTADMIN' OR name = 'CTADMIN')";
                    dtblCodDB = objDBHelper.FillDataTable(strQuery.ToString());
                    if (dtblCodDB.Rows.Count > 0)
                    {
                        ViewState["CTAdminDB"] = "No";
                    }
                    else
                    {
                        ViewState["CTAdminDB"] = "Yes";
                    }
                }               
                strQuery = "";
                strQuery = "SELECT CLIENTNAME FROM CLIENTMASTER WHERE CLIENTID = '" + Session["ClientID"].ToString() + "'";
                txtClientName.Text = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));              

            }
            catch (Exception ExGetInstallationPath)
            {
                AccLogHandler.LogException("", ExGetInstallationPath);
            }
            finally
            {
            }
        }
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                string[] strarrResourceId = new string[72];
                strarrResourceId[0] = "RES_LBL_DBAUSERNAME";
                strarrResourceId[1] = "RES_LBL_DBAPASSWORD";
                strarrResourceId[2] = "RES_LBL_TRIALNAME";
                strarrResourceId[3] = "RES_LBL_PACESERVER";
                strarrResourceId[4] = "RES_LBL_QUEUESERVER";
                strarrResourceId[5] = "RES_LBL_ACCDATAFOLDERPATH";
                strarrResourceId[6] = "RES_LBL_ACCFOLDERPATH";
                strarrResourceId[7] = "RES_LBL_ORACLEPATH";
                strarrResourceId[8] = "RES_LBL_SQLPATH";
                strarrResourceId[9] = "RES_LBL_INSTANCENAME";
                strarrResourceId[10] = "RES_LBL_CREATE";
                strarrResourceId[11] = "RES_LBL_CANCEL";
                strarrResourceId[12] = "RES_LBL_INDICATESMANDATORY";
                strarrResourceId[13] = "RES_LBL_CREATETRIAL";
                strarrResourceId[14] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[15] = "RES_LBL_TRIALSUCCESS";
                strarrResourceId[16] = "RES_LBL_INVALIDACCDATAFOLDERPATH";
                strarrResourceId[17] = "RES_LBL_INVALIDACCFOLDERPATH";
                strarrResourceId[18] = "RES_LBL_ISTRIALCREATED";
                strarrResourceId[19] = "RES_LBL_DBAUSERNAMEEMPTY";
                strarrResourceId[20] = "RES_LBL_DBAPWDEMPTY";
                strarrResourceId[21] = "RES_LBL_TRIALNAMEEMPTY";
                strarrResourceId[22] = "RES_LBL_PACEEMPTY";
                strarrResourceId[23] = "RES_LBL_QUEUEEMPTY";
                strarrResourceId[24] = "RES_LBL_ACCDATAPATHEMPTY";
                strarrResourceId[25] = "RES_LBL_ACCFOLDERPATHEMPTY";
                strarrResourceId[26] = "RES_LBL_ORACLEPATHEMPTY";
                strarrResourceId[27] = "RES_LBL_SQLPATHEMPTY";
                strarrResourceId[28] = "RES_LBL_INSTANCEEMPTY";
                strarrResourceId[29] = "RES_LBL_UPDATE";
                strarrResourceId[30] = "RES_LBL_UPDATETRIAL";
                strarrResourceId[31] = "RES_MSG_ACCESSNOEMTPY";
                strarrResourceId[32] = "RES_MSG_DRUGNAMENOEMTPY";
                strarrResourceId[33] = "RES_MSG_SPONSORNOEMTPY";
                strarrResourceId[34] = "RES_MSG_STARTDTNOEMTPY";
                strarrResourceId[35] = "RES_MSG_COMPLDTNOEMTPY";
                strarrResourceId[36] = "RES_MSG_PATIENTSNOEMTPY";
                strarrResourceId[37] = "RES_MSG_SITESNOEMTPY";
                strarrResourceId[38] = "RES_MSG_PROTOCOLNOEMTPY";
                strarrResourceId[39] = "RES_MSG_PROVERNOEMTPY";
                strarrResourceId[40] = "RES_MSG_SAMPLE";
                strarrResourceId[41] = "RES_MSG_SAMPLEIP";
                strarrResourceId[42] = "RES_LBL_TRIALDET";
                strarrResourceId[43] = "RES_LBL_CLIENT";
                strarrResourceId[44] = "RES_LBL_TRIALLAN";
                strarrResourceId[45] = "RES_LBL_USERSUBID";
                strarrResourceId[46] = "RES_LBL_GENUNI";
                strarrResourceId[47] = "RES_LBL_APPSITEID";
                strarrResourceId[48] = "RES_LBL_APPTEXT";
                strarrResourceId[49] = "RES_LBL_SUBIDLEN";
                strarrResourceId[50] = "RES_LBL_APPTEXDEL";
                strarrResourceId[51] = "RES_LBL_SCREENDAT";
                strarrResourceId[52] = "RES_LBL_MREASSRE";
                strarrResourceId[53] = "RES_LBL_CASECON";
                strarrResourceId[54] = "RES_LBL_TRIALPROP";
                strarrResourceId[55] = "RES_LBL_DRUGNAME";
                strarrResourceId[56] = "RES_LBL_SPONSORNAME";
                strarrResourceId[57] = "RES_LBL_STARTDATE";
                strarrResourceId[58] = "RES_LBL_COMPLETIONDATE";
                strarrResourceId[59] = "RES_LBL_PLANNEDPAT";
                strarrResourceId[60] = "RES_LBL_PLANNEDSITE";
                strarrResourceId[61] = "RES_LBL_PRODATE";
                strarrResourceId[62] = "RES_LBL_PROVERSION";
                strarrResourceId[63] = "RES_LBL_PHASENUM";
                strarrResourceId[64] = "RES_LBL_TRIALTYPE";
                strarrResourceId[65] = "RES_LBL_TRIALSTATUS";
                strarrResourceId[66] = "RES_MSG_PHASENOEMTPY";
                strarrResourceId[67] = "RES_LBL_ACCESS";
                strarrResourceId[68] = "RES_LBL_PRONUM";
                strarrResourceId[69] = "RES_LBL_PAPERTYPE";
                strarrResourceId[70] = "RES_MSG_PRODTNOEMTPY";
                strarrResourceId[71] = "RES_LBL_CREATECODDB";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblUserName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblPassword.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblTrialName.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblPaceServer.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblQueueServer.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    pnlOracle.Visible = true;
                    //lblPath.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    //hinhPathErrMsg.Value = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    //pathexample.Text = "e.g: D:\\app\\acceliantuser\\oradata";
                    //txtInstanceName.ReadOnly = true;
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    //lblPath.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    //hinhPathErrMsg.Value = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    // pathexample.Text = "e.g: C:\\Program Files\\Microsoft SQL Server";
                    //txtInstanceName.ReadOnly = true;
                }
                //lblInstanceName.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                if (Convert.ToString(ViewState["FromPage"]) != "TrialList")
                {
                    cmdCreate.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    lblTitle.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    //lbllegend.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    cmdCreate.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                    lblTitle.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                    //lbllegend.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                }
                cmdCancel.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblMandatory.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["TrialSuccess"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["AccDataFolderPath"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["AccFolderPath"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["TrialExist"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                hinhUserNameErrMsg.Value = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                hinhPasswordErrMsg.Value = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                hinhTrialNameErrMsg.Value = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                hinhPaceServerErrMsg.Value = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                hinhQueueServerErrMsg.Value = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                hinhaccesscode.Value = dtblResources.Rows[31]["RESOURCEVALUE"].ToString(); 
                hinhdrugname.Value = dtblResources.Rows[32]["RESOURCEVALUE"].ToString(); 
                hinhsponsor.Value = dtblResources.Rows[33]["RESOURCEVALUE"].ToString(); 
                hinhstartdate.Value = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                hinhCompletionDate.Value = dtblResources.Rows[35]["RESOURCEVALUE"].ToString(); 
                hinhpatients.Value = dtblResources.Rows[36]["RESOURCEVALUE"].ToString(); 
                hinhsites.Value = dtblResources.Rows[37]["RESOURCEVALUE"].ToString(); 
                hinhprotocol.Value = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                hinhProtocolDate.Value = dtblResources.Rows[70]["RESOURCEVALUE"].ToString(); 
                hinhprotocolver.Value = dtblResources.Rows[39]["RESOURCEVALUE"].ToString(); 
                hinhphase.Value = dtblResources.Rows[66]["RESOURCEVALUE"].ToString(); 
                lblExample1.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString(); 
                lblExample2.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString(); 
                lblExample3.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                lblExample4.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString(); 
                lblUserDetails.Text = dtblResources.Rows[42]["RESOURCEVALUE"].ToString(); 
                lblClientName.Text = dtblResources.Rows[43]["RESOURCEVALUE"].ToString(); 
                lblaccesscode.Text = dtblResources.Rows[67]["RESOURCEVALUE"].ToString(); 
                lbltriallanguage.Text = dtblResources.Rows[44]["RESOURCEVALUE"].ToString(); 
                lblUserSubID.Text = dtblResources.Rows[45]["RESOURCEVALUE"].ToString(); 
                lblGEnUniqSeq.Text = dtblResources.Rows[46]["RESOURCEVALUE"].ToString(); 
                lblAppendSiteID.Text = dtblResources.Rows[47]["RESOURCEVALUE"].ToString();
                lblAppendText.Text = dtblResources.Rows[48]["RESOURCEVALUE"].ToString(); 
                lblSubIDLen.Text = dtblResources.Rows[49]["RESOURCEVALUE"].ToString(); 
                lblAppendTextDelimiter.Text = dtblResources.Rows[50]["RESOURCEVALUE"].ToString(); 
                lblDateFormat.Text = dtblResources.Rows[51]["RESOURCEVALUE"].ToString(); 
                lblshowmreassre.Text = dtblResources.Rows[52]["RESOURCEVALUE"].ToString(); 
                lblcase.Text = dtblResources.Rows[53]["RESOURCEVALUE"].ToString(); 
                lblcoding.Text = dtblResources.Rows[71]["RESOURCEVALUE"].ToString();
                lblTrialProperties.Text = dtblResources.Rows[54]["RESOURCEVALUE"].ToString(); 
                lblDrugName.Text = dtblResources.Rows[55]["RESOURCEVALUE"].ToString(); 
                lblSponsor.Text = dtblResources.Rows[56]["RESOURCEVALUE"].ToString(); 
                lblstartDate.Text = dtblResources.Rows[57]["RESOURCEVALUE"].ToString();
                lblCompletionDate.Text = dtblResources.Rows[58]["RESOURCEVALUE"].ToString(); 
                lblpatients.Text = dtblResources.Rows[59]["RESOURCEVALUE"].ToString(); 
                lblSites.Text = dtblResources.Rows[60]["RESOURCEVALUE"].ToString(); 
                lblProtocol.Text = dtblResources.Rows[68]["RESOURCEVALUE"].ToString(); 
                lblProtocolDate.Text = dtblResources.Rows[61]["RESOURCEVALUE"].ToString(); 
                lblProtocolVer.Text = dtblResources.Rows[62]["RESOURCEVALUE"].ToString(); 
                lblPhaseNumber.Text = dtblResources.Rows[63]["RESOURCEVALUE"].ToString(); 
                lblTrialType.Text = dtblResources.Rows[64]["RESOURCEVALUE"].ToString(); 
                lblpapertype.Text = dtblResources.Rows[69]["RESOURCEVALUE"].ToString(); 
                lbltrialstatus.Text = dtblResources.Rows[65]["RESOURCEVALUE"].ToString(); 
                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException("", ExLocalization);
            }
            finally
            {
                objGlobalization = null;
                dtblResources.Dispose();
            }
        }
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            lblStatusMsg.Text = "";
            CoreLibrary.TrialManagement objDBTrials = new CoreLibrary.TrialManagement();          
            try
            {
                if (Convert.ToString(ViewState["FromPage"]) != "TrialList")
                {
                    bool blntrialexist = false;
                    string strtrialexist = string.Empty;
                    lblStatusMsg.Text = "";
                    Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                    blntrialexist = objLogin.VerifyTrialName(txtTrialName.Text.Trim());
                    if (blntrialexist == true)
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = "'" + txtTrialName.Text + "' " + ViewState["TrialExist"].ToString();
                    }
                    else
                        blntrialexist = IsTrialExist(ref strtrialexist);
                    if (blntrialexist == true)
                    {
                        bool blnreadbatfile = UpdateBatchFile("addtrial");

                        if (blnreadbatfile == true)
                        {

                            bool blnreadsqlfile = UpdateSQLFile();
                            if (blnreadsqlfile == true)
                            {
                                bool blnexecute = ExecuteScriptFile(Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text + @"\addtrial.bat");
                                if (blnexecute == true)
                                {
                                    bool blnvalidate = ValidateSharedData();
                                    if (blnvalidate == true)
                                    {
                                        bool blnreplace = ReplaceDefaultTrail();
                                        bool blnreplacecon = UpdateDefaultConfig();
                                        if (blnreplace == true)
                                        {
                                            bool blndel = DeleteBatchFile();
                                            bool blnInserTrialData = objDBTrials.InsertTrialData(txtTrialName.Text.Trim(), Convert.ToString(Session["ClientID"]), txtdrugname.Text.Trim(), txtStartDate.Text.ToString(),
                                                                                                  txtCompletionDate.Text.ToString(), Convert.ToInt16(txtpatients.Text.Trim()),
                                                                                                  Convert.ToInt16(txtsites.Text.Trim()), txtsponsor.Text.Trim(), txtProtocol.Text.Trim(), txtProtocolDate.Text.Trim(), txtPhaseNumber.Text.Trim(), txtProtocolVer.Text.Trim());
                                            lblStatusMsg.Text = "";
                                            lblStatusMsg.Text = ViewState["TrialSuccess"].ToString();
                                            Response.Redirect("DashBoard.aspx");
                                        }
                                        if (chkCodDB.Checked == true)
                                        {
                                            ReadCodingBatchFile();
                                            ExecuteCodingScriptFile();
                                        }

                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    UpdateDefaultConfig();
                    if (Convert.ToString(ViewState["AccessCode"]) != txtaccesscode.Text)
                    {
                        DBHelper objDBHelper = new DBHelper();
                        string strquery = string.Empty;
                        strquery = "update CTTrialTerms set CTTrialTerms.keyvalue = '" + txtaccesscode.Text + "' from CTTrialTerms inner join CTTrials on CTTrials.trialid = CTTrialTerms.trialid ";
                        strquery = strquery + " where CTTrials.trialname = '" + Convert.ToString(ViewState["TrialName"]) + "' and CTTrialTerms.keyname = 'ACCESSCODE'";
                        objDBHelper.ExecuteNonQuery(strquery);
                    }
                    if (Convert.ToString(ViewState["TrialStatus"]) != ddltrialstatus.SelectedValue.ToString())
                    {
                        bool blnupdatestatus = objDBTrials.UpdateTrialStatus(txtTrialName.Text.Trim(),Session["ClientID"].ToString(),ddltrialstatus.SelectedValue.ToString(),Session["LoginID"].ToString());

                    }
                    Response.Redirect("UserTrialList.aspx?PageSelected=CreateTrial&Module=TrialList");
                }
            }
            catch (Exception ExcmdCreate_Click)
            {
                AccLogHandler.LogException("", ExcmdCreate_Click);                            
            }           
        }
        private bool ValidateSharedData()
        {
            string strFromDirectory = string.Empty;
            string strToDirectory = string.Empty;
            try
            {
                lblStatusMsg.Text = "";
                if (Directory.Exists(strAccDataPath.ToString()) == false)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["AccDataFolderPath"].ToString();
                    return false;
                }
                if (Directory.Exists(strAccInstPath.ToString()) == false)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["AccFolderPath"].ToString();
                    return false;
                }
                strFromDirectory = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + "DefaultTrial";
                strToDirectory = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text;
                Directory.CreateDirectory(strToDirectory);
                bool blnCopy = CopyDirectory(strFromDirectory, strToDirectory);
                if (blnCopy != true)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ExValidateSharedData)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while copying Datafiles";
                AccLogHandler.LogMessage("", "Failed while copying Datafiles : " + ExValidateSharedData);
                return false;
            }
        }
        private bool CopyDirectory(string pstrFromDirectory, string pstrToDirectory)
        {
            try
            {
                DirectoryInfo dfCopy = new DirectoryInfo(pstrFromDirectory);
                foreach (FileInfo fCopy in dfCopy.GetFiles())
                {
                    fCopy.CopyTo(Path.Combine(pstrToDirectory, fCopy.Name));
                }
                foreach (DirectoryInfo dfInfo in dfCopy.GetDirectories())
                {
                    string strSubDirectory = Path.Combine(pstrToDirectory, dfInfo.Name);
                    Directory.CreateDirectory(strSubDirectory);
                    CopyDirectory(dfInfo.FullName, strSubDirectory);
                }
                return true;
            }
            catch (Exception ExCopyDirectory)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while copying sub Datafiles";
                AccLogHandler.LogMessage("", "Failed while copying sub files :" + ExCopyDirectory);
                return false;
            }
        }

        private bool ReplaceDefaultTrail()
        {
            try
            {
                string readcontents, readcontents1;
                if (Directory.Exists(strAccInstPath))
                {
                    string filepath = Convert.ToString(strAccInstPath) + "\\defaulttrial.aspx";
                    StreamReader sr1 = new StreamReader(new FileStream(filepath, FileMode.Open, FileAccess.Read));
                    readcontents = sr1.ReadToEnd();
                    readcontents1 = readcontents.Replace("defaulttrial", txtTrialName.Text);
                    sr1.Close();
                    StreamWriter sw = File.AppendText(Convert.ToString(strAccInstPath) + "\\" + txtTrialName.Text + ".aspx");
                    sw.WriteLine(readcontents1);
                    sw.Close();
                }
                return true;
            }
            catch (Exception ExReplaceDefaultTrail)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while updating DefaultTrial";
                AccLogHandler.LogMessage("", "Failed while updating DefaultTrial :" + ExReplaceDefaultTrail);
                return false;
            }

        }
        private void ReadConfig()
        {
            DataTable dtbConfig = null;
            DataTable dtbtrialproperties = null;
            string strQuery = string.Empty;
            string strpapertype = string.Empty;
            int intpapersitecnt = 0;
            DBHelper objDBHelper = new DBHelper();
            DBHelper objTrialDBHelper = new DBHelper(Convert.ToString(ViewState["TrialName"]));
            string lstrdefaultConfigFile = string.Empty;
            XmlDocument lxmlConfigFile = new XmlDocument();
            lstrdefaultConfigFile = @"~\\TrialConfigFiles\\";

            if (File.Exists(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile + ViewState["TrialName"] + ".Config")))
                lstrdefaultConfigFile = lstrdefaultConfigFile + ViewState["TrialName"] + ".Config";
            else
                lstrdefaultConfigFile = lstrdefaultConfigFile + "Default.Config";

            lxmlConfigFile.Load(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile));
            XmlNode lobjXmlNode = lxmlConfigFile.SelectSingleNode("configuration/CodingRequestPath");
            if (lobjXmlNode != null)
            {
                txtPaceServer.Text = Convert.ToString(lobjXmlNode.InnerText);
                ViewState["CodingServer"] = Convert.ToString(lobjXmlNode.InnerText);
            }
            txtTrialName.Text = ViewState["TrialName"].ToString();
            strQuery = "SELECT ctqueuemgmtsystem.keyvalue as QueueIP,CTTrialTerms.keyvalue as ACCESSCODE from ctqueuemgmtsystem inner join CTTrials on CTTrials.trialid = ctqueuemgmtsystem.trialid";
            strQuery = strQuery + " inner join CTTrialTerms on CTTrialTerms.trialid = CTTrials.trialid where CTTrials.trialname = '" + ViewState["TrialName"] + "' and CTTrialTerms.keyname = 'ACCESSCODE'";
            dtbConfig = objDBHelper.FillDataTable(strQuery);
            if (dtbConfig.Rows.Count > 0)
            {
                txtQueueServer.Text = dtbConfig.Rows[0]["QueueIP"].ToString();
                ViewState["QueueServer"] = dtbConfig.Rows[0]["QueueIP"].ToString();
                txtaccesscode.Text = dtbConfig.Rows[0]["ACCESSCODE"].ToString();
                ViewState["AccessCode"] = dtbConfig.Rows[0]["ACCESSCODE"].ToString();
            }
            XmlNode lobjXmlNodelanguage = lxmlConfigFile.SelectSingleNode("configuration/globalization/Language");
            if (lobjXmlNodelanguage != null)
            {
                ddltriallanguage.SelectedValue = Convert.ToString(lobjXmlNodelanguage.InnerText);
                ViewState["TrialLanguage"] = Convert.ToString(lobjXmlNodelanguage.InnerText);
            }
            XmlNode lobjXmlNodeusersubid = lxmlConfigFile.SelectSingleNode("configuration/subjects/AllowUserToChangeSubjectId");
            if (lobjXmlNodeusersubid != null)
            {
                ddlUserSubID.SelectedValue = Convert.ToString(lobjXmlNodeusersubid.InnerText);
                ViewState["UserSubID"] = Convert.ToString(lobjXmlNodeusersubid.InnerText);
            }
            XmlNode lobjXmlNodeUniqueSite = lxmlConfigFile.SelectSingleNode("configuration/subjects/GenerateUniqueSeqForSite");
            if (lobjXmlNodeUniqueSite != null)
            {
                ddlGEnUniqSeq.SelectedValue = Convert.ToString(lobjXmlNodeUniqueSite.InnerText);
                ViewState["UniqueSeq"] = Convert.ToString(lobjXmlNodeUniqueSite.InnerText);
            }
            XmlNode lobjXmlNodeAppSiteID = lxmlConfigFile.SelectSingleNode("configuration/subjects/AppendSiteId");
            if (lobjXmlNodeAppSiteID != null)
            {
                ddlAppendSiteID.SelectedValue = Convert.ToString(lobjXmlNodeAppSiteID.InnerText);
                ViewState["AppendSiteID"] = Convert.ToString(lobjXmlNodeAppSiteID.InnerText);
            }
            XmlNode lobjXmlNodeAppText = lxmlConfigFile.SelectSingleNode("configuration/subjects/AppendText");
            if (lobjXmlNodeAppText != null)
            {
                txtAppendText.Text = Convert.ToString(lobjXmlNodeAppText.InnerText);
                ViewState["AppendText"] = Convert.ToString(lobjXmlNodeAppText.InnerText);
            }
            else
            {
                trappendtext.Visible = false;
            }
            XmlNode lobjXmlNodeAppTextdel = lxmlConfigFile.SelectSingleNode("configuration/subjects/AppendTextDelimiter");
            if (lobjXmlNodeAppTextdel != null)
            {
                ddlAppendTextDelimiter.SelectedValue = Convert.ToString(lobjXmlNodeAppTextdel.InnerText);
                ViewState["AppendTextDelimeter"] = Convert.ToString(lobjXmlNodeAppTextdel.InnerText);
            }
            XmlNode lobjXmlNodedateformat = lxmlConfigFile.SelectSingleNode("configuration/subjects/ScreeningDateFormat");
            if (lobjXmlNodedateformat != null)
            {
                ddlDateFormat.SelectedValue = Convert.ToString(lobjXmlNodedateformat.InnerText);
                ViewState["ScreeningDateFormat"] = Convert.ToString(lobjXmlNodedateformat.InnerText);
            }
            XmlNode lobjXmlNodesubidlength = lxmlConfigFile.SelectSingleNode("configuration/subjects/FixedSubjectIdLength");
            if (lobjXmlNodesubidlength != null)
            {
                txtSubIDLen.Text = Convert.ToString(lobjXmlNodesubidlength.InnerText);
                ViewState["SubjectIdLength"] = Convert.ToString(lobjXmlNodesubidlength.InnerText);
            }
            XmlNode lobjXmlNodemreassre = lxmlConfigFile.SelectSingleNode("configuration/crf/showmreassre");
            if (lobjXmlNodemreassre != null)
            {
                ddlmreassre.SelectedValue = Convert.ToString(lobjXmlNodemreassre.InnerText);
                ViewState["MREASSRE"] = Convert.ToString(lobjXmlNodemreassre.InnerText);
            }
            XmlNode lobjXmlNodeCase = lxmlConfigFile.SelectSingleNode("configuration/crf/insertdatacase");
            if (lobjXmlNodeCase != null)
            {
                ddlCaseConversion.SelectedValue = Convert.ToString(lobjXmlNodeCase.InnerText);
                ViewState["CaseConverion"] = Convert.ToString(lobjXmlNodeCase.InnerText);
            }
            strQuery = "";
            if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
            {
                strQuery = "SELECT TOP 1 CRFOBJECTID FROM CRFDATA";
            }
            else if (Configuration.DefaultConnection.ToUpper() == strOracle)
            {
                strQuery = "SELECT  CRFOBJECTID FROM CRFDATA WHERE ROWNUM = 1";
            }
            string strsub = Convert.ToString(objTrialDBHelper.ExecuteScalar(strQuery));
            if (strsub != "")
            {
                txtTrialName.Enabled = false;
                txtPaceServer.Enabled = false;
                ddltriallanguage.Enabled = false;
                ddlUserSubID.Enabled = false;
                ddlGEnUniqSeq.Enabled = false;
                ddlAppendSiteID.Enabled = false;
                txtAppendText.Enabled = false;
                txtSubIDLen.Enabled = false;
                ddlAppendTextDelimiter.Enabled = false;
                ddlDateFormat.Enabled = false;
                //chkCTAdminDB.Enabled = false;
                chkCodDB.Enabled = false;
            }
            else
            {
                txtTrialName.Enabled = false;

            }
            strQuery = "";
            strQuery = "SELECT TRIALNAME,CLIENTID,STATUS,DRUGNAME,STARTDATE,PLANNEDCOMPLETIONDATE,PLANNEDNOPATIENTS,PLANNEDNOSITES,SPONSORNAME,PHASENO,PROTOCOLNO,PROTOCOLDATE,PROTOCOLVERNO FROM CTTRIALS WHERE TRIALNAME = '" + ViewState["TrialName"] + "' AND CLIENTID = '" + Convert.ToString(Session["ClientID"]) + "'";
            dtbtrialproperties = objDBHelper.FillDataTable(strQuery);
            ViewState["TrialStatus"] = Convert.ToString(dtbtrialproperties.Rows[0]["STATUS"]);
            string strTrialStatus = string.Empty;
            if (Convert.ToString(ViewState["TrialStatus"]) == "P")
            {
                strTrialStatus = "Active";
                ddltrialstatus.Items.Insert(0, new ListItem("Active", "P"));
                ddltrialstatus.Items.Insert(1, new ListItem("Suspend", "R"));
                ddltrialstatus.Items.Insert(2, new ListItem("Close", "S"));
                ddltrialstatus.Items.Insert(3, new ListItem("Terminate", "T"));
            }
            else if (Convert.ToString(ViewState["TrialStatus"]) == "R")
            {
                strTrialStatus = "Suspended";
                ddltrialstatus.Items.Insert(0, new ListItem("Suspend", "R"));
                ddltrialstatus.Items.Insert(1, new ListItem("Resume", "P"));
                ddltrialstatus.Items.Insert(2, new ListItem("Close", "S"));
                ddltrialstatus.Items.Insert(3, new ListItem("Terminate", "T"));
            }
            else if (Convert.ToString(ViewState["TrialStatus"]) == "S")
            {
                strTrialStatus = "Closed";
                EnableFalse();
                ddltrialstatus.Items.Insert(0, new ListItem("Close", "S"));
            }
            else if (Convert.ToString(ViewState["TrialStatus"]) == "T")
            {
                strTrialStatus = "Terminated";
                EnableFalse();
                ddltrialstatus.Items.Insert(0, new ListItem("Terminate", "R"));
            }
            lblStatusMsg.Text = "Trial is ...'" + strTrialStatus.ToString() + "'";
            txtdrugname.Text = Convert.ToString(dtbtrialproperties.Rows[0]["DRUGNAME"]);
            txtStartDate.Text = DateTime.Parse(dtbtrialproperties.Rows[0]["STARTDATE"].ToString()).ToString("MM/dd/yyyy");
            txtCompletionDate.Text = DateTime.Parse(dtbtrialproperties.Rows[0]["PLANNEDCOMPLETIONDATE"].ToString()).ToString("MM/dd/yyyy");
            txtpatients.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PLANNEDNOPATIENTS"]);
            txtsponsor.Text = Convert.ToString(dtbtrialproperties.Rows[0]["SPONSORNAME"]);
            txtsites.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PLANNEDNOSITES"]);
            txtPhaseNumber.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PHASENO"]);
            txtProtocol.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PROTOCOLNO"]);
            txtProtocolDate.Text = DateTime.Parse(Convert.ToString(dtbtrialproperties.Rows[0]["PROTOCOLDATE"])).ToString("MM/dd/yyyy");
            txtProtocolVer.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PROTOCOLVERNO"]);
            //To get PaperSitetype
            strQuery = "";
            strQuery = "select keyvalue from cttrialterms inner join  CTTRIALS  on CTTRIALS.trialid = cttrialterms.trialid where keyname = 'TRIALPAPER' and CTTRIALS.trialname ='" + ViewState["TrialName"] + "' and CLIENTID = '" + Convert.ToString(Session["ClientID"]) + "'";
            strpapertype = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            if (strpapertype == "No")
            {
                chkPaper.Checked = false;
                trpapertype.Style.Add("display", "none");
            }
            else
            {
                chkPaper.Checked = true;
                trpapertype.Style.Add("display", "");
                if (strpapertype == "Single")
                {
                    ddlpapertype.Items.Remove("Single");
                    ddlpapertype.Items.Remove("DualInteractive");
                    ddlpapertype.Items.Remove("DualBlinded");
                    ddlpapertype.Items.Insert(0, new ListItem("Single"));
                    ddlpapertype.Items.Insert(1, new ListItem("DualInteractive"));
                    ddlpapertype.Items.Insert(2, new ListItem("DualBlinded"));                   
                }
                else if (strpapertype == "DualInteractive")
                {
                    ddlpapertype.Items.Remove("Single");
                    ddlpapertype.Items.Remove("DualInteractive");
                    ddlpapertype.Items.Remove("DualBlinded");
                    ddlpapertype.Items.Insert(0, new ListItem("DualInteractive"));
                    ddlpapertype.Items.Insert(1, new ListItem("Single"));
                    ddlpapertype.Items.Insert(2, new ListItem("DualBlinded")); 
                }
                else if (strpapertype == "DualBlinded")
                {
                    ddlpapertype.Items.Remove("Single");
                    ddlpapertype.Items.Remove("DualInteractive");
                    ddlpapertype.Items.Remove("DualBlinded");
                    ddlpapertype.Items.Insert(0, new ListItem("DualBlinded"));
                    ddlpapertype.Items.Insert(1, new ListItem("Single"));
                    ddlpapertype.Items.Insert(2, new ListItem("DualInteractive")); 
                }
            }
            //To get count of paper section associated for the trial
            strQuery = "";
            strQuery = "select count(*) as associatedcount from CTTRIALSITES inner join site on site.siteid = CTTRIALSITES.siteid ";
            strQuery  = strQuery + " inner join cttrials on cttrials.trialid = CTTRIALSITES.trialid ";
            strQuery = strQuery + " where sitetype = 'P' and trialname = '" + ViewState["TrialName"] + "' and cttrials.CLIENTID='" + Convert.ToString(Session["ClientID"]) + "'";
            intpapersitecnt = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery));
            if (intpapersitecnt == 0)
            {
                chkPaper.Enabled = true;
            }
            else
            {
                chkPaper.Enabled = false;
                //To get count of submitted paper section associated for the trial
                int intsubcount = 0;
                strQuery = "";
                strQuery = "select Count(*) as SubmitCount from crfvisitsections inner join crfdata on crfdata.crfobjectid = crfvisitsections.crfobjectid ";
                strQuery = strQuery + " inner join site on site.siteid = crfdata.siteid where site.sitetype = 'P' and crfvisitsections.status in('I','C')";
                intsubcount = Convert.ToInt16(objTrialDBHelper.ExecuteScalar(strQuery));
                if (intsubcount == 0)
                {
                    ddlpapertype.Enabled = true;
                }
                else
                {
                    ddlpapertype.Enabled = false;
                }
            }
            
        }
        private bool UpdateDefaultConfig()
        {
            try
            {
                if (Convert.ToString(ViewState["FromPage"]) != "TrialList")
                {
                    //CreateTrial
                    string readcontents, readcontents1;
                    if (Directory.Exists(Convert.ToString(strAccInstPath)))
                    {
                        string filepath = Convert.ToString(strAccInstPath) + "\\TrialConfigFiles\\default.config";
                        StreamReader sr1 = new StreamReader(new FileStream(filepath, FileMode.Open, FileAccess.Read));
                        readcontents = sr1.ReadToEnd();
                        readcontents1 = readcontents.Replace("<CodingRequestPath>172.16.50.57</CodingRequestPath>", "<CodingRequestPath>" + Convert.ToString(strAppServerIP) + "</CodingRequestPath>");
                        //readcontents1 = readcontents1.Replace("<LoginDialogCustomerCareInfo>support.india@trianz.com</LoginDialogCustomerCareInfo >", "<LoginDialogCustomerCareInfo>" + Convert.ToString(txtCustomerInfo.Text.Trim()) + "</LoginDialogCustomerCareInfo >");
                        //readcontents1 = readcontents1.Replace("<LoginDialogCustomerCarePhone>1-408-844-2218</LoginDialogCustomerCarePhone >", "<LoginDialogCustomerCarePhone>" + Convert.ToString(txtCustomerPh.Text.Trim()) + "</LoginDialogCustomerCarePhone >");
                        readcontents1 = readcontents1.Replace("<AllowUserToChangeSubjectId>No</AllowUserToChangeSubjectId>", "<AllowUserToChangeSubjectId>" + ddlUserSubID.SelectedValue.ToString() + "</AllowUserToChangeSubjectId>");
                        readcontents1 = readcontents1.Replace("<GenerateUniqueSeqForSite>Yes</GenerateUniqueSeqForSite>", "<GenerateUniqueSeqForSite>" + ddlGEnUniqSeq.SelectedValue.ToString() + "</GenerateUniqueSeqForSite>");
                        readcontents1 = readcontents1.Replace("<AppendSiteId>No</AppendSiteId>", "<AppendSiteId>" + ddlAppendSiteID.SelectedValue.ToString() + "</AppendSiteId>");
                        readcontents1 = readcontents1.Replace("<AppendTextDelimiter>-</AppendTextDelimiter>", "<AppendTextDelimiter>" + ddlAppendTextDelimiter.SelectedValue.ToString() + "</AppendTextDelimiter>");
                        readcontents1 = readcontents1.Replace("<ScreeningDateFormat>DD-MON-YYYY</ScreeningDateFormat>", "<ScreeningDateFormat>" + ddlDateFormat.SelectedValue.ToString() + "</ScreeningDateFormat>");
                        readcontents1 = readcontents1.Replace("<Language>english</Language>", "<Language>" + ddltriallanguage.SelectedValue.ToString() + "</Language>");
                        readcontents1 = readcontents1.Replace("<showmreassre>no</showmreassre>", "<showmreassre>" + ddlmreassre.SelectedValue.ToString() + "</showmreassre>");
                        readcontents1 = readcontents1.Replace("<insertdatacase>NORMAL</insertdatacase>", "<insertdatacase>" + ddlCaseConversion.SelectedValue.ToString() + "</insertdatacase>");
                        if (txtSubIDLen.Text != "")
                        {
                            readcontents1 = readcontents1.Replace("<FixedSubjectIdLength>5</FixedSubjectIdLength>", "<FixedSubjectIdLength>" + Convert.ToString(txtSubIDLen.Text.Trim()) + "</FixedSubjectIdLength>");
                        }
                        sr1.Close();
                        StreamWriter sw = File.AppendText(Convert.ToString(strAccInstPath) + "\\TrialConfigFiles\\" + txtTrialName.Text + ".config");
                        sw.WriteLine(readcontents1);
                        sw.Close();
                    }
                    return true;
                }
                else
                {
                    //UpdateTrial
                    string readcontents, readcontents1;
                    if (Directory.Exists(Convert.ToString(strAccInstPath)))
                    {
                        //string filepath = Convert.ToString(strAccInstPath) + "\\TrialConfigFiles\\default.config";
                        string filepath = Convert.ToString(strAccInstPath) + "\\TrialConfigFiles\\" + txtTrialName.Text + ".config";
                        StreamReader sr1 = new StreamReader(new FileStream(filepath, FileMode.Open, FileAccess.Read));
                        readcontents = sr1.ReadToEnd();
                        readcontents1 = readcontents.Replace("<CodingRequestPath>" + ViewState["CodingServer"] + "</CodingRequestPath>", "<CodingRequestPath>" + Convert.ToString(strAppServerIP) + "</CodingRequestPath>");
                        readcontents1 = readcontents1.Replace("<AllowUserToChangeSubjectId>" + ViewState["UserSubID"] + "</AllowUserToChangeSubjectId>", "<AllowUserToChangeSubjectId>" + ddlUserSubID.SelectedValue.ToString() + "</AllowUserToChangeSubjectId>");
                        readcontents1 = readcontents1.Replace("<GenerateUniqueSeqForSite>" + ViewState["UniqueSeq"] + "</GenerateUniqueSeqForSite>", "<GenerateUniqueSeqForSite>" + ddlGEnUniqSeq.SelectedValue.ToString() + "</GenerateUniqueSeqForSite>");
                        readcontents1 = readcontents1.Replace("<AppendSiteId>" + ViewState["AppendSiteID"] + "</AppendSiteId>", "<AppendSiteId>" + ddlAppendSiteID.SelectedValue.ToString() + "</AppendSiteId>");
                        readcontents1 = readcontents1.Replace("<AppendTextDelimiter>" + ViewState["AppendTextDelimeter"] + "</AppendTextDelimiter>", "<AppendTextDelimiter>" + ddlAppendTextDelimiter.SelectedValue.ToString() + "</AppendTextDelimiter>");
                        readcontents1 = readcontents1.Replace("<ScreeningDateFormat>" + ViewState["ScreeningDateFormat"] + "</ScreeningDateFormat>", "<ScreeningDateFormat>" + ddlDateFormat.SelectedValue.ToString() + "</ScreeningDateFormat>");
                        readcontents1 = readcontents1.Replace("<Language>" + ViewState["TrialLanguage"] + "</Language>", "<Language>" + ddltriallanguage.SelectedValue.ToString() + "</Language>");
                        readcontents1 = readcontents1.Replace("<showmreassre>" + ViewState["MREASSRE"] + "</showmreassre>", "<showmreassre>" + ddlmreassre.SelectedValue.ToString() + "</showmreassre>");
                        readcontents1 = readcontents1.Replace("<insertdatacase>" + ViewState["CaseConverion"]  + "</insertdatacase>", "<insertdatacase>" + ddlCaseConversion.SelectedValue.ToString() + "</insertdatacase>");
                        if (txtSubIDLen.Text != "")
                        {
                            readcontents1 = readcontents1.Replace("<FixedSubjectIdLength>" + ViewState["SubjectIdLength"] + "</FixedSubjectIdLength>", "<FixedSubjectIdLength>" + Convert.ToString(txtSubIDLen.Text.Trim()) + "</FixedSubjectIdLength>");
                        }
                        sr1.Close();
                        StreamWriter sw = File.AppendText(Convert.ToString(strAccInstPath) + "\\TrialConfigFiles\\" + txtTrialName.Text + ".config");
                        sw.WriteLine(readcontents1);
                        sw.Close();
                    }
                    return true;
                }
            }
            catch (Exception ExReplaceDefaultConfig)
            {
                WriteToLog("Exception" + ExReplaceDefaultConfig);
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while updating DefaultConfig";
                AccLogHandler.LogMessage("", "Failed while updating DefaultConfig :" + ExReplaceDefaultConfig);
                return false;
            }
        }
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);                
                dtblRole = new DataTable();
                Acceliant.CoreLibrary.Role objRole = new Acceliant.CoreLibrary.Role();
                dtblRole = objRole.GetGlobalPrivilege(intRoleId, strClientID, "3700,3701,3702,3703,3704,3705");
                if (dtblRole.Rows.Count > 0)
                {
                    strCreateTrialPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strModifyTrialPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strSiteAllocationPermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                    strUserAllocationPermission = dtblRole.Rows[3]["PERMISSION"].ToString();

                    ViewState["CreateTrialPermission"] = strCreateTrialPermission;
                    ViewState["ModifyTrialPermission"] = strModifyTrialPermission;
                    ViewState["SiteAllocationPermission"] = strSiteAllocationPermission;
                    ViewState["UserAllocationPermission"] = strUserAllocationPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException("CTMSADMIN", ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
            }
        }

        private bool IsTrialExist(ref string pstrTrialExist)
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                lblStatusMsg.Text = "";
                strQuery = "";
                strQuery = " SELECT COUNT(*) FROM CTTRIALS WHERE UPPER(TRIALNAME) LIKE UPPER('" + txtTrialName.Text.Trim() + "')";
                int intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                if (intResult > 0)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = "'" + txtTrialName.Text + "' " + ViewState["TrialExist"].ToString();
                    return false;
                }
                return true;
            }
            catch (Exception ExIsTrialExist)
            {
                AccLogHandler.LogMessage("", "IsTrialExist failed :" + ExIsTrialExist);
                return false;
            }
            finally
            {
                objDBHelper = null;
            }
        }
        private bool UpdateBatchFile(string pstrBatchFile)
        {
            string strFileName = string.Empty;
            StreamReader srFileRead;
            bool blnAccessRight = true;
            try
            {

                string strTrialFolderPath = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text;
                if (Directory.Exists(strTrialFolderPath))
                {
                    Directory.Delete(strTrialFolderPath, true);
                }
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    Directory.CreateDirectory(strTrialFolderPath);
                    CopyDirectory(Convert.ToString(strAccDataPath) + "\\DataFiles\\DefaultTrialScript\\Oracle", strTrialFolderPath);

                    strFileName = strTrialFolderPath + "\\" + pstrBatchFile + ".bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();
                    strFileContent = strFileContent.Replace("SYSPWD", txtpassword.Text);
                    strFileContent = strFileContent.Replace("SYS", txtUserName.Text);
                    strFileContent = strFileContent.Replace("INSTANCE_NAME", Convert.ToString(ViewState["Instancename"]));
                    

                    StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\" + pstrBatchFile + ".bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();                  
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    Directory.CreateDirectory(strTrialFolderPath);
                    CopyDirectory(Convert.ToString(strAccDataPath) + "\\DataFiles\\DefaultTrialScript\\SQLServer", strTrialFolderPath);
                    strFileName = strTrialFolderPath + "\\" + pstrBatchFile + ".bat";
                    srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();

                    string strConn = Configuration.ConnectionString;
                    string[] strarrValues = strConn.Split(';');
                    string strServerName = string.Empty;
                    string strPassword = string.Empty;
                    if (strarrValues.Length > 0)
                    {
                        foreach (string str in strarrValues)
                        {
                            if (str.ToUpper().IndexOf("DATA SOURCE") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strServerName = strarrTemp[1].Trim();
                                //ViewState["Servername"] = strarrTemp[1].Trim();
                            }
                            if (str.ToUpper().IndexOf("PASSWORD") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strPassword = strarrTemp[1].Trim();
                            }
                        }
                    }

                    strFileContent = strFileContent.Replace("<ServerName>", strServerName);
                    strFileContent = strFileContent.Replace("<Password>", strPassword);
                    strFileContent = strFileContent.Replace("<TRIALNAME>", txtTrialName.Text);

                    StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\" + pstrBatchFile + ".bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();                
                }
                return true;
            }
            catch (Exception ExReadBatchFile)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while replacing values in batch files";
                AccLogHandler.LogMessage("", "Failed while replacing values in batch files:" + ExReadBatchFile);
                return false;
            }
        }
        private bool ReadCodingBatchFile()
        {
            string strTrialFolderPath = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text;
            try
            {
                if (Directory.Exists(strTrialFolderPath + "\\CodingEngineScript"))
                {
                    string strFileName = strTrialFolderPath + "\\CodingEngineScript\\RunCodingDBCreation.bat";
                    StreamReader srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();
                    string strConn = Configuration.ConnectionString;
                    string[] strarrValues = strConn.Split(';');
                    string strServerName = string.Empty;
                    string strPassword = string.Empty;
                    if (strarrValues.Length > 0)
                    {
                        foreach (string str in strarrValues)
                        {
                            if (str.ToUpper().IndexOf("DATA SOURCE") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strServerName = strarrTemp[1].Trim();
                            }
                            if (str.ToUpper().IndexOf("PASSWORD") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strPassword = strarrTemp[1].Trim();
                            }
                        }
                    }

                    strFileContent = strFileContent.Replace("<servername>", strServerName);
                    strFileContent = strFileContent.Replace("<password>", strPassword);

                    StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\CodingEngineScript\\RunCodingDBCreation.bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();
                }
                else
                {
                }

                return true;
            }
            catch (Exception ExReadCodingBatchFile)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while replacing values in Coding batch files";
                AccLogHandler.LogMessage("", "Failed while replacing values in Coding batch files:" + ExReadCodingBatchFile);
                return false;
            }
        }
        private bool DeleteBatchFile()
        {
            string strFileName = string.Empty;
            strFileName = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text;
            DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
            FileInfo[] fname = dirinfo.GetFiles();
            try
            {
                foreach (FileInfo f in fname)
                {
                    if (f.Extension.ToUpper().Equals(".SQL"))
                    {
                        f.Delete();
                    }
                    if (f.Extension.ToUpper().Equals(".bat"))
                    {
                        f.Delete();
                    }
                }
                return true;
            }
            catch (Exception ExDeleteBatchFile)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while deleting batch and SQL files after Trial Creation ";
                AccLogHandler.LogMessage("", "Failed while deleting batch and SQL files after Trial Creation  :" + ExDeleteBatchFile);
                return false;
            }
        }
        private bool UpdateSQLFile()
        {
            string strFileName = string.Empty;
            try
            {
                strFileName = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text;
                DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                FileInfo[] fname = dirinfo.GetFiles();

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    foreach (FileInfo f in fname)
                    {
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContent = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContent = strFileContent.Replace(@"D:\App", strOracleInstPath.Trim());
                            strFileContent = strFileContent.Replace("<TRIALNAME>", txtTrialName.Text);
                            strFileContent = strFileContent.Replace("<INSTANCENAME>", Convert.ToString(ViewState["Instancename"]));
                            strFileContent = strFileContent.Replace(@"\\ServerName\ShareName\datafiles\", "" + Convert.ToString(strAccDataPath) + @"\datafiles\");
                            if (txtPaceServer.Text != "")
                            {
                                //strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + txtPaceServer.Text + @"/pace/V2.0O/AIM");
                                strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + txtPaceServer.Text + @"/CodingEngine/CodingServiceImp.svc");
                            }
                            if (chkPaper.Checked == true && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace(@"Paper1", @"" + ddlpapertype.SelectedValue.Trim() + "");
                            }
                            else
                            {
                                strFileContent = strFileContent.Replace(@"Paper1", @"No");
                            }

                            strFileContent = strFileContent.Replace("ACCELIANT_QUEUESERVER", txtQueueServer.Text);
                            if (txtaccesscode.Text != "" && (f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace(@"1111", @"" + txtaccesscode.Text.Trim() + "");
                            }
                            strFileContent = strFileContent.Replace("<CLIENTCODE>", Session["ClientID"].ToString());
                            strFileContent = strFileContent.Replace("<DRUGNAME>", txtdrugname.Text.Trim());
                            
                            //strFileContent = strFileContent.Replace("<STARTDATE>", Convert.ToDateTime(txtStartDate.Text.Trim()).ToString("dd-MM-yyyy HH24:MI:SS"));
                            //strFileContent = strFileContent.Replace("<COMPLETIONDATE>", Convert.ToDateTime(txtCompletionDate.Text.Trim()).ToString("dd-MM-yyyy HH24:MI:SS"));
                            strFileContent = strFileContent.Replace("<STARTDATE>", "to_date('" + txtStartDate.Text.Trim() + "','mm-dd-yyyy')");
                            strFileContent = strFileContent.Replace("<COMPLETIONDATE>","to_date('" +txtCompletionDate.Text.Trim() + "','mm-dd-yyyy')");
                            strFileContent = strFileContent.Replace("<PATIENTS>", txtpatients.Text.Trim());
                            strFileContent = strFileContent.Replace("<PLANNEDSITE>", txtsites.Text.Trim());
                            strFileContent = strFileContent.Replace("<SPONSORNAME>", txtsponsor.Text.Trim());
                            strFileContent = strFileContent.Replace("<PHASENO>", txtPhaseNumber.Text.Trim());
                            strFileContent = strFileContent.Replace("<PROTOCOLNO>", txtProtocol.Text.Trim());
                            strFileContent = strFileContent.Replace("<PROTOCOLDATE>", "to_date('" + txtProtocolDate.Text.Trim() + "','mm-dd-yyyy')");
                            strFileContent = strFileContent.Replace("<PROTOCOLVERNO>", txtProtocolVer.Text.Trim());
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContent);
                            srWrite.Close();
                        }
                    }

                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    foreach (FileInfo f in fname)
                    {
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContent = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContent = strFileContent.Replace("<TRIALNAME>", txtTrialName.Text);
                            strFileContent = strFileContent.Replace("<INSTANCENAME>", ViewState["Instancename"].ToString());
                            strFileContent = strFileContent.Replace("c:\\program files\\microsoft sql server", Convert.ToString(ViewState["SQLInstallationPath"]));
                            //strReadContents1 = strReadContents1.Replace(@"COMMON_STORAGE_DIR=\\ServerName\ShareName", "COMMON_STORAGE_DIR=" + txtAccDataPath.Text);
                            strFileContent = strFileContent.Replace(@"\\ServerName\ShareName\datafiles\", "" + Convert.ToString(strAccDataPath) + @"\datafiles\");
                            if (txtPaceServer.Text != "")
                            {
                                //strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + txtPaceServer.Text + @"/pace/V2.0O/AIM");
                                strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + txtPaceServer.Text + @"/CodingEngine/CodingServiceImp.svc");

                            }
                            strFileContent = strFileContent.Replace("ACCELIANT_QUEUESERVER", txtQueueServer.Text);
                            //if (txtaccesscode.Text != "" &&  f.FullName.Substring(f.FullName.LastIndexOf("\\") ,f.FullName.Length) =="CreateStudywithCTADMIN.sql")
                            if (txtaccesscode.Text != "" && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace(@"1111", @"" + txtaccesscode.Text.Trim() + "");
                            }
                            if (chkPaper.Checked == true && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace(@"Paper1", @"" + ddlpapertype.SelectedValue.Trim() + "");
                            }
                            else
                            {
                                strFileContent = strFileContent.Replace(@"Paper1", @" ");
                            }
                            strFileContent = strFileContent.Replace(@"<CLIENTCODE>", @"" + Session["ClientID"].ToString() + "");
                            strFileContent = strFileContent.Replace(@"<DRUGNAME>", @"" + txtdrugname.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<STARTDATE>", @"" + txtStartDate.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<COMPLETEIONDATE>", @"" + txtCompletionDate.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<PATIENTS>", @"" + txtpatients.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<PLANNEDSITE>", @"" + txtsites.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<SPONSORNAME>", @"" + txtsponsor.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<PHASENO>", @"" + txtPhaseNumber.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<PROTOCOLNO>", @"" + txtProtocol.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<PROTOCOLDATE>", @"" + txtProtocolDate.Text.Trim() + "");
                            strFileContent = strFileContent.Replace(@"<PROTOCOLVERNO>", @"" + txtProtocolVer.Text.Trim() + "");
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContent);
                            srWrite.Close();
                        }
                    }
                }
                return true;
            }
            catch (Exception ExReadSQLFile)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while updating values in SQL File ";
                AccLogHandler.LogMessage("", "Failed while updating values in SQL File :" + ExReadSQLFile);
                return false;
            }
        }
        public bool ExecuteScriptFile(string strFilePath)
        {
            try
            {
                int response = 0;
                string serverfilePath;
                //if (Configuration.DefaultConnection.ToUpper() == strOracle)
                //{
                //    string[] strarrValues = txtAccDataPath.Text.Split('\\');
                //    serverfilePath = Convert.ToString(strarrValues[2].Trim());
                //}
                //else
                //{
                serverfilePath = Convert.ToString(strAppServerIP);
                //}
                //if (Convert.ToString(ViewState["CTAdminDB"]) == "Yes")
                //{
                //     string filePath = @"D:\AcceliantData\datafiles\" + txtTrialName.Text + @"\BuildCTAdmin.bat";
                //     AcceliantAPIService accWebMethods = new AcceliantAPIService();
                //     accWebMethods.Url = string.Format(@"http://{0}/Acceliant/AcceliantAPI/AcceliantAPIService.asmx", serverfilePath);
                //     response = accWebMethods.TrialCreation(filePath);
                //     if (response == 0)
                //     {
                //         lblStatusMsg.Text = "";
                //         lblStatusMsg.Text = "Failed while executing batch file ";
                //         return false;
                //     }
                //     return true;
                // }                
                //else
                //{
                string filePath = @"D:\AcceliantData\datafiles\" + txtTrialName.Text + @"\AddTrial.bat";
                AcceliantAPIService accWebMethods = new AcceliantAPIService();
                accWebMethods.Url = string.Format(@"http://{0}/Acceliant/AcceliantAPI/AcceliantAPIService.asmx", serverfilePath);
                response = accWebMethods.TrialCreation(filePath);
                if (response == 0)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = "Failed while executing batch file ";
                    return false;
                }
                return true;
                //}
            }
            catch (Exception ExExecute)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while executing batch file ";
                AccLogHandler.LogMessage("", "Failed while executing batch file :" + ExExecute);
                return false;
            }
        }
        public bool ExecuteCodingScriptFile()
        {
            try
            {
                string strFileName = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text + "\\CodingEngineScript";
                DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                FileInfo[] fname = dirinfo.GetFiles();
                foreach (FileInfo f in fname)
                {
                    if (f.Extension.ToUpper().Equals(".SQL"))
                    {
                        StreamReader srRead = new StreamReader(f.FullName);
                        string strFileContent = srRead.ReadToEnd();
                        srRead.Close();
                        strFileContent = strFileContent.Replace("<INSTANCENAME>", ViewState["Instancename"].ToString());
                        StreamWriter srWrite = new StreamWriter(f.FullName);
                        srWrite.Write(strFileContent);
                        srWrite.Close();
                    }
                }
                int response = 0;
                string serverfilePath = Convert.ToString(strAppServerIP);
                string filePath = Convert.ToString(strAccDataPath) + "\\DataFiles\\" + txtTrialName.Text + @"\CodingEngineScript\RunCodingDBCreation.bat";
                AcceliantAPIService accWebMethods = new AcceliantAPIService();
                accWebMethods.Url = string.Format(@"http://{0}/Acceliant/AcceliantAPI/AcceliantAPIService.asmx", serverfilePath);
                response = accWebMethods.TrialCreation(filePath);
                if (response == 0)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = "Failed while executing Coding batch file ";
                    return false;
                }
                return true;
            }
            catch (Exception ExExecuteCodingScriptFile)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = "Failed while executing Coding  batch file ";
                AccLogHandler.LogMessage("", "Failed while executing  Coding batch file :" + ExExecuteCodingScriptFile);
                return false;
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserTrialList.aspx?PageSelected=CreateTrial&Module=TrialList");
        }
        private void WriteToLog(string logMessage)
        {

            string lstrFileName = @"D:\" + "TrialCreation_" + DateTime.Now.ToString("d MMM yyyy") + ".log";
            StreamWriter logStreamWriter = null;
            try
            {
                if (!File.Exists(lstrFileName))
                {
                    using (StreamWriter sw = File.CreateText(lstrFileName))
                    {
                        logStreamWriter = File.AppendText(lstrFileName);
                        logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                        logStreamWriter.Close();
                    }
                }
                else
                {
                    logStreamWriter = File.AppendText(lstrFileName);
                    logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), logMessage);
                    logStreamWriter.Close();
                }

            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }
        }

        private void EnableFalse()
        {
            txtTrialName.Enabled = false;
            txtPaceServer.Enabled = false;
            txtQueueServer.Enabled = false;
            txtaccesscode.Enabled = false;
            ddltriallanguage.Enabled = false;
            ddlUserSubID.Enabled = false;
            ddlGEnUniqSeq.Enabled = false;
            ddlAppendSiteID.Enabled = false;
            txtAppendText.Enabled = false;
            txtSubIDLen.Enabled = false;
            ddlAppendTextDelimiter.Enabled = false;
            ddlDateFormat.Enabled = false;
            txtdrugname.Enabled = false;
            txtsponsor.Enabled = false;
            txtStartDate.Enabled = false;
            txtCompletionDate.Enabled = false;
            txtpatients.Enabled = false;
            txtsites.Enabled = false;
            txtProtocol.Enabled = false;
            txtProtocolDate.Enabled = false;
            txtPhaseNumber.Enabled = false;
            chkPaper.Enabled = false;
            ddlpapertype.Enabled = false;
            ddltrialstatus.Enabled = false;
        }

        protected void ddlUserSubID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlUserSubID.SelectedValue == "Yes")
            {
                // pnlappendtext.Visible = false;
            }
            else
            {
                // pnlappendtext.Visible = true;
            }
        }

        //protected void chkPaper_CheckedChanged(object sender, EventArgs e)
        //{
        //    ddlpapertype.Items.Insert(0, new ListItem("Single"));
        //    ddlpapertype.Items.Insert(1, new ListItem("DualInteractive"));
        //    ddlpapertype.Items.Insert(2, new ListItem("DualBlinded"));  
        //    ddlpapertype.Items.re
        //}
    }
}