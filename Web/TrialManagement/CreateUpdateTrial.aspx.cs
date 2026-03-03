/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Trial Creation
File Name : CreateUpdateTrial.aspx.cs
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
using System.Net;


namespace Acceliant.TrialManagement
{
    public partial class CreateTrial : System.Web.UI.Page
    {
        string strAccDataPath = string.Empty;
        string strAccInstPath = string.Empty;
        string strAppServerIP = string.Empty;
        string strSharedDrive = string.Empty;
        string strOracleInstPath = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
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
                chkTrialType.Attributes.Add("OnChange", "javascript:PaperClick('" + chkTrialType.ClientID + "','" + ddlpapertype.ClientID + "')");
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
           Function Name : Initialize
           Description : This method is used to Initialize all the entry level variables and controls
           Author : Venkatesan k
           Arguments : N/A
           Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                strLanguage = Session["Language"].ToString();
                strAccDataPath = System.Configuration.ConfigurationManager.AppSettings["DataFolderPath"].Trim();
                strAppServerIP = System.Configuration.ConfigurationManager.AppSettings["AppServerIP"].Trim();
                strAccInstPath = System.Configuration.ConfigurationManager.AppSettings["AcceliantInstallationPath"].Trim();
                strSharedDrive = System.Configuration.ConfigurationManager.AppSettings["SharedDrive"].Trim();
                strOracleInstPath = System.Configuration.ConfigurationManager.AppSettings["OracleInstalledPath"].Trim();
                if (!string.IsNullOrEmpty(Request.QueryString["TrialName"]))
                    ViewState["TrialName"] = Request.QueryString["TrialName"].ToString();
                if (!string.IsNullOrEmpty(Request.QueryString["FromPage"]))
                    ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                this.txtTrialName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtQueueServer.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtaccesscode.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.chkTrialType.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException("", exInitialize);
            }

        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetInstallationPath
       Description : To get client name,SQL Instaled path and instance name
       Author : Venkatesan k
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetInstallationPath()
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            string strInstanceName = string.Empty;
            DataTable dtblInstanceName = null;
            string strRemoveString = string.Empty;
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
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
                                ViewState["Instancename"] = strarrTemp[1].Trim();
                            }
                        }
                    }

                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    DataTable dtblCodDB = null;
                    strQuery = "SELECT SERVERPROPERTY('INSTANCEDEFAULTPATH') AS [INSTANCENAME]";
                    dtblInstanceName = objDBHelper.FillDataTable(strQuery.ToString());
                    if (dtblInstanceName.Rows.Count > 0)
                    {
                        strInstanceName = dtblInstanceName.Rows[0]["INSTANCENAME"].ToString();
                    }
                    strRemoveString = @"\MSSQL\DATA\";
                    strInstanceName = strInstanceName.Replace(strRemoveString, "");
                    int lintIndex = strInstanceName.LastIndexOf("\\");
                    ViewState["Instancename"] = strInstanceName.Substring(lintIndex).ToString().Trim('\\');
                    ViewState["SQLInstallationPath"] = strInstanceName.Substring(0, lintIndex).ToString().Trim();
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
                }
                strQuery = "";
                strQuery = "SELECT CLIENTNAME FROM CLIENTMASTER WHERE CLIENTID = '" + Session["ClientID"].ToString() + "'";
                txtClientName.Text = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
            }
            catch (Exception ExGetInstallationPath)
            {
                AccLogHandler.LogException("", ExGetInstallationPath);
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Localization
       Description : This Method is used to assign localized text for controls and alerts
       Author : Venkatesan k
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                string[] strarrResourceId = new string[85];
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
                strarrResourceId[72] = "RES_LBL_SELTRIALTYPE";
                strarrResourceId[73] = "RES_MSG_FAILDATAFILES";
                strarrResourceId[74] = "RES_MSG_FAILDEFAULTCONFIG";
                strarrResourceId[75] = "RES_MSG_FAILREPLACEBATCH";
                strarrResourceId[76] = "RES_MSG_FAILREPLACECODINGBATCH";
                strarrResourceId[77] = "RES_MSG_FAILUPDATESQL";
                strarrResourceId[78] = "RES_MSG_FAILEXECBATCH";
                strarrResourceId[79] = "RES_MSG_FAILEXECCODINGBATCH";
                strarrResourceId[80] = "RES_MSG_FAILDELETEBATCH";
                strarrResourceId[81] = "RES_MSG_SYSNAME";
                strarrResourceId[82] = "RES_MSG_TRIALNAMEINVALID";
                strarrResourceId[83] = "RES_LBL_SiteTypeEDCError";
                strarrResourceId[84] = "RES_LBL_SiteTypePaperError";
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
                {

                    lblUserName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblPassword.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblTrialName.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblPaceServer.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblQueueServer.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB && Convert.ToString(ViewState["FromPage"]) != "TrialList")
                    {
                        pnlOracle.Visible = true;

                    }

                    if (Convert.ToString(ViewState["FromPage"]) != "TrialList")
                    {
                        cmdCreate.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                        lblTitle.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    }
                    else
                    {
                        cmdCreate.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                        lblTitle.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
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
                    hinhTrialNameErrMsg.Value = dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[82]["RESOURCEVALUE"].ToString();
                    hinhQueueServerErrMsg.Value = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                    hinhaccesscode.Value = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                    lblExample1.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                    lblExample2.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                    lblExample3.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                    lblExample4.Text = dtblResources.Rows[81]["RESOURCEVALUE"].ToString();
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
                    Hiddentrialtypemsg.Value = dtblResources.Rows[72]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[83]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[84]["RESOURCEVALUE"].ToString();
                    ViewState["FailCopyDataFiles"] = dtblResources.Rows[73]["RESOURCEVALUE"].ToString();
                    ViewState["FailUpdateDefault"] = dtblResources.Rows[74]["RESOURCEVALUE"].ToString();
                    ViewState["Failvaluebatch"] = dtblResources.Rows[75]["RESOURCEVALUE"].ToString();
                    ViewState["FailvalueCodingbatch"] = dtblResources.Rows[76]["RESOURCEVALUE"].ToString();
                    ViewState["FailUpdateSQl"] = dtblResources.Rows[77]["RESOURCEVALUE"].ToString();
                    ViewState["FailExecBatch"] = dtblResources.Rows[78]["RESOURCEVALUE"].ToString();
                    ViewState["FailExecCodingBatch"] = dtblResources.Rows[79]["RESOURCEVALUE"].ToString();
                    ViewState["FailDeleteBatch"] = dtblResources.Rows[80]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException("", ExLocalization);
            }
            finally
            {
                objGlobalization = null;
            }
        }
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            WriteToLog("Onclick");
            lblStatusMsg.Text = "";
            string strpatients = string.Empty;
            string strnosites = string.Empty;
            string strphaseno = string.Empty;
            Acceliant.CoreLibrary.TrialManagement objDBTrials = new Acceliant.CoreLibrary.TrialManagement();
            string serverfilePath = string.Empty;
            if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB || Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
            {                    
                WriteToLog("Before Config" + serverfilePath);
                serverfilePath = System.Configuration.ConfigurationManager.AppSettings["DBServerIP"].Trim();
                WriteToLog("After Config " + serverfilePath);
                    IPAddress[] ipaddress = Dns.GetHostAddresses(serverfilePath);
                    foreach (IPAddress ip4 in ipaddress.Where(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
                    {
                        serverfilePath=Convert.ToString(ip4);
                    }
                    WriteToLog("After Dns " + serverfilePath);
                
            }
            try
            {
                int lintStatus = 0;
                string pstrTrialName = txtTrialName.Text.Trim();
                string pstrInstancename = Convert.ToString(ViewState["Instancename"]);
                string pstrSQLInstallationPath = Convert.ToString(ViewState["SQLInstallationPath"]);
                if (Convert.ToString(ViewState["FromPage"]) != "TrialList")
                {
                    bool blntrialexist = false;
                    string strtrialexist = string.Empty;                    
                    blntrialexist = IsTrialExist();
                    if (blntrialexist == true)
                    {
                        bool blnvalidate = CopyAcceliantDataFiles();
                        if (blnvalidate == true)
                        {  
                            try
                            {
                                string pstrAccShareDataPath = strAccDataPath;                               
                                string pstrPassword = txtUserName.Text;
                                string pstrUserName = txtpassword.Text;                                
                                string pstrOracleInstPath = strOracleInstPath;                                
                                string pstrPaceServer = txtPaceServer.Text;
                                string pstrTrialPaperType = string.Empty;
                                string pstrTrialEDCType = string.Empty;
                                string strPaperType = string.Empty;
                                if ((chkTrialType.Items.FindByText("Paper").Selected) == true)
                                {
                                     pstrTrialPaperType = "Paper"; 
                                    strPaperType = ddlpapertype.SelectedValue.Trim();
                                }
                                if ((chkTrialType.Items.FindByText("EDC").Selected) == true)
                                {
                                    pstrTrialEDCType = "EDC";
                                }
                                string pstrPapertype = strPaperType;
                                string pstrQueueServer = txtQueueServer.Text;
                                string pstrAccesscode = txtaccesscode.Text.Trim();
                                string pstrClientID = Convert.ToString(Session["ClientID"]);
                                string pstrDrugname = txtdrugname.Text.Trim();
                                string pstrStartDate = txtStartDate.Text.ToString();
                                string pstrCompletionDate = txtCompletionDate.Text.ToString();
                                string pstrPatients = txtpatients.Text.Trim();
                                string pstrSites = txtsites.Text.Trim();
                                string pstrSponsor = txtsponsor.Text.Trim();
                                string pstrPhaseNumber = txtPhaseNumber.Text.Trim();
                                string pstrProtocol = txtProtocol.Text.Trim();
                                string pstrProtocolDate = txtProtocolDate.Text.Trim();
                                string pstrProtocolVer = txtProtocolVer.Text.Trim();

                                 WriteToLog("run batchfile for trial creation start");
                                AcceliantAPIService accWebMethods = new AcceliantAPIService();
                                accWebMethods.Url = string.Format(@"http://{0}/Acceliant/AcceliantAPI/AcceliantAPIService.asmx", serverfilePath);
                                WriteToLog(accWebMethods.Url);
                                lintStatus = accWebMethods.BatchFileTrialCreation(pstrTrialName, pstrPassword, pstrUserName, pstrInstancename,
                                pstrSQLInstallationPath, pstrPaceServer, pstrTrialEDCType,pstrTrialPaperType, pstrPapertype, pstrQueueServer, pstrAccesscode, pstrClientID, pstrDrugname,
                                pstrStartDate, pstrCompletionDate, pstrPatients, pstrSites, pstrSponsor, pstrPhaseNumber, pstrProtocol, pstrProtocolDate, pstrProtocolVer, pstrAccShareDataPath);
                                WriteToLog("lintStatus " + lintStatus.ToString());
                                WriteToLog("run batchfile for trial creation end");
           
                            }
                            catch (Exception Exrunbatchfile)
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["FailExecBatch"].ToString();
                                AccLogHandler.LogMessage("", "Failed while executing  batch file :" + Exrunbatchfile);
                            }
                                        lblStatusMsg.Text = "";
                                        switch(lintStatus)
                                        {
                                            case 1:
                                                strpatients = (txtpatients.Text == "") ? null : txtpatients.Text.Trim();
                                                strnosites = (txtsites.Text == "") ? null : txtsites.Text.Trim();
                                                strphaseno = (txtPhaseNumber.Text == "") ? null : txtPhaseNumber.Text.Trim();
                                                blnvalidate = objDBTrials.InsertTrialData(txtTrialName.Text.Trim(), Convert.ToString(Session["ClientID"]), txtdrugname.Text.Trim(), txtStartDate.Text.ToString(),
                                                                                                  txtCompletionDate.Text.ToString(), Convert.ToInt16(strpatients),
                                                                                                  Convert.ToInt16(strnosites), txtsponsor.Text.Trim(), txtProtocol.Text.Trim(), txtProtocolDate.Text.Trim(), Convert.ToInt16(strphaseno), txtProtocolVer.Text.Trim());
                                                 blnvalidate = UpdateDefaultConfig();
                                            if (chkCodDB.Checked == true)
                                            {
                                                lintStatus = 0;
                                                try
                                                {
                                                    WriteToLog("runbatchfile for Coding creation start");
                                                    AcceliantAPIService accWebMethods = new AcceliantAPIService();
                                                    if (txtPaceServer.Text!="")
                                                    {
                                                        serverfilePath = txtPaceServer.Text.Trim();                                                               
                                                        IPAddress[] ipaddress = Dns.GetHostAddresses(serverfilePath);
                                                        foreach (IPAddress ip4 in ipaddress.Where(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
                                                        {
                                                            serverfilePath = Convert.ToString(ip4);
                                                        }

                                                    }
                                                    accWebMethods.Url = string.Format(@"http://{0}/Acceliant/AcceliantAPI/AcceliantAPIService.asmx", serverfilePath);
                                                    WriteToLog(accWebMethods.Url);
                                                    lintStatus = accWebMethods.BatchFileCodingCreation(pstrTrialName, pstrInstancename, pstrSQLInstallationPath);
                                                    WriteToLog("lintStatus " + lintStatus.ToString());
                                                    WriteToLog("runbatchfile for Coding creation end");
                                                    if (lintStatus == 7)
                                                    {
                                                        lblStatusMsg.Text = ViewState["FailvalueCodingbatch"].ToString();
                                                    }
                                                    else if (lintStatus == 8)
                                                    {
                                                        lblStatusMsg.Text = ViewState["FailExecCodingBatch"].ToString();
                                                    }

                                                }
                                                catch (Exception Exrunbatchfile)
                                                {
                                                    lblStatusMsg.Text = "";
                                                    lblStatusMsg.Text = ViewState["FailExecBatch"].ToString();
                                                    AccLogHandler.LogMessage("", "Failed while executing  batch file :" + Exrunbatchfile);
                                                }
                                                
                                            }
                                           
                                            lblStatusMsg.Text = "";
                                            lblStatusMsg.Text = ViewState["TrialSuccess"].ToString();
                                            Response.Redirect("UserTrialList.aspx?PageSelected=TrialList&Module=TrialList", false);
                                                break;
                                            case 2:
                                                lblStatusMsg.Text="Error";
                                                break;
                                            case 3:
                                                lblStatusMsg.Text = ViewState["FailCopyDataFiles"].ToString();
                                                break;
                                            case 4:
                                                lblStatusMsg.Text = ViewState["Failvaluebatch"].ToString();
                                                break;
                                            case 5:
                                                lblStatusMsg.Text = ViewState["FailUpdateSQl"].ToString();
                                                break;
                                            case 6:
                                                lblStatusMsg.Text = ViewState["FailExecBatch"].ToString();
                                                break;

                                        } 
                        }
                    }
                    else
                    {
                        lblStatusMsg.Text = "'" + txtTrialName.Text + "' " + ViewState["TrialExist"].ToString();
                    }
                }
                else
                {
                    bool blnUpdateTrial = true;                                      
                    blnUpdateTrial = UpdateDefaultConfig();
                    bool blnaccesscode = objDBTrials.UpdateTrialProperties(txtdrugname.Text.Trim(), txtsponsor.Text.Trim(), txtStartDate.Text.Trim(), txtCompletionDate.Text.Trim(),txtpatients.Text.Trim(),txtsites.Text.Trim(), txtProtocol.Text.Trim(), txtProtocolDate.Text.Trim(), txtProtocolVer.Text.Trim(), txtPhaseNumber.Text.Trim(), Convert.ToString(ViewState["TrialName"]));
                    if (Convert.ToString(ViewState["AccessCode"]) != txtaccesscode.Text)
                    {
                        blnUpdateTrial = objDBTrials.UpdateAccessCode(txtaccesscode.Text.Trim(), Convert.ToString(ViewState["TrialName"]));
                    }
                    if (Convert.ToString(ViewState["CodingServer"]) != txtPaceServer.Text)
                    {
                        blnUpdateTrial = objDBTrials.UpdatePaceServerIP(txtPaceServer.Text.Trim(), Convert.ToString(ViewState["TrialName"]));
                    }
                    if (Convert.ToString(ViewState["QueueServer"]) != txtQueueServer.Text)
                    {
                        blnUpdateTrial = objDBTrials.UpdateQueueServer(txtQueueServer.Text.Trim(), Convert.ToString(ViewState["TrialName"]));
                    }   
                    if (Convert.ToString(ViewState["TrialStatus"]) != ddltrialstatus.SelectedValue.ToString())
                    {
                        blnUpdateTrial = objDBTrials.UpdateTrialStatus(txtTrialName.Text.Trim(), Session["ClientID"].ToString(), ddltrialstatus.SelectedValue.ToString(), Session["LoginID"].ToString());
                    }
                    if ((chkTrialType.Items.FindByText("Paper").Selected) == true)
                    {
                        blnUpdateTrial = objDBTrials.UpdatePaperType(txtTrialName.Text.Trim(), Session["ClientID"].ToString(), ddlpapertype.SelectedValue.Trim());
                    }
                    else
                    {
                        blnUpdateTrial = objDBTrials.UpdatePaperType(txtTrialName.Text.Trim(), Session["ClientID"].ToString(), "No");
                    }
                    if ((chkTrialType.Items.FindByText("EDC").Selected) == true)
                    {
                        blnUpdateTrial = objDBTrials.UpdateEDCType(txtTrialName.Text.Trim(), Session["ClientID"].ToString(), "Yes");
                    }
                    else
                    {
                        blnUpdateTrial = objDBTrials.UpdateEDCType(txtTrialName.Text.Trim(), Session["ClientID"].ToString(), "No");
                    }
                    if (chkCodDB.Checked == true)
                    {
                        //ReadCodingBatchFile();
                        //ExecuteCodingScriptFile();
                    try
                        {
                            WriteToLog("runbatchfile");
                            //string serverfilePath = Convert.ToString(strAppServerIP);
                            AcceliantAPIService accWebMethods = new AcceliantAPIService();
                            if (txtPaceServer.Text != "")
                            {
                                serverfilePath = txtPaceServer.Text.Trim();
                                IPAddress[] ipaddress = Dns.GetHostAddresses(serverfilePath);
                                foreach (IPAddress ip4 in ipaddress.Where(ip => ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
                                {
                                    serverfilePath = Convert.ToString(ip4);
                                }

                            }
                            accWebMethods.Url = string.Format(@"http://{0}/Acceliant/AcceliantAPI/AcceliantAPIService.asmx", serverfilePath);
                            WriteToLog(accWebMethods.Url);
                            lintStatus = accWebMethods.BatchFileCodingCreation(pstrTrialName, pstrInstancename, pstrSQLInstallationPath);
                            if (lintStatus == 7)
                            {
                                lblStatusMsg.Text = ViewState["FailvalueCodingbatch"].ToString();
                            }
                            else if (lintStatus == 8)
                            {
                                lblStatusMsg.Text = ViewState["FailExecCodingBatch"].ToString();
                            }

                        }
                        catch (Exception Exrunbatchfile)
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["FailExecBatch"].ToString();
                            AccLogHandler.LogMessage("", "Failed while executing  batch file :" + Exrunbatchfile);
                        }                                                   
                        
                    }
                    Response.Redirect("UserTrialList.aspx?PageSelected=TrialList&Module=TrialList", false);
                }               
            }              
            catch (Exception ExcmdCreate_Click)
            {
                AccLogHandler.LogException("", ExcmdCreate_Click);
            }           
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : CopyAcceliantDataFiles
       Description : This Method is used to Copy data files from sefault trial folder and create new folder for trial and paste all files into it
       Author : PRAKASH NATARAJAN
       Arguments : N/A
       Returns : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool CopyAcceliantDataFiles()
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
                if (Directory.Exists(strToDirectory))
                {
                    Directory.Delete(strToDirectory, true);
                }
                Directory.CreateDirectory(strToDirectory);
                bool blnCopy = CopyDirectory(strFromDirectory, strToDirectory);
                return blnCopy;
            }
            catch (Exception ExValidateSharedData)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = ViewState["FailCopyDataFiles"].ToString();
                AccLogHandler.LogMessage("", "Failed while copying Datafiles : " + ExValidateSharedData);
                return false;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : CopyDirectory
       Description : This Method is used to Copy files from one folder to another folder
       Author : Venkatesan k
       Arguments : N/A
       Returns : bool
       --------------------------------------------------------------------------------------------------------------------------------
       */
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
                lblStatusMsg.Text = ViewState["FailCopyDataFiles"].ToString();
                AccLogHandler.LogMessage("", "Failed while copying sub files :" + ExCopyDirectory);
                return false;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ReadConfig
        Description : This Method is used to read all config  file data.
        Author : Venkatesan k
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ReadConfig()
        {
            DataTable dtbConfig = null;
            DataTable dtbtrialproperties = null;
            string strQuery = string.Empty;
            string strpapertype = string.Empty;
            string strEDCtype = string.Empty;
            int intpapersitecnt = 0;
            int intEDCsitecnt = 0;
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
            if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
            {
                strQuery = "";
                strQuery = "SELECT charindex('Coding',CTTrialTerms.keyvalue) from CTTrialTerms inner join CTTrials on CTTrials.trialid = CTTrialTerms.trialid";
                strQuery = strQuery + " where CTTrials.trialname = '" + ViewState["TrialName"] + "' and CTTrialTerms.keyname = 'PACEPATH'";
                int lintlegth = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (lintlegth > 0)
                {
                    strQuery = "";
                    strQuery = "SELECT substring(CTTrialTerms.keyvalue,8,charindex('Coding',CTTrialTerms.keyvalue)-9) as PACEPATH from CTTrialTerms inner join CTTrials on CTTrials.trialid = CTTrialTerms.trialid";
                    strQuery = strQuery + " where CTTrials.trialname = '" + ViewState["TrialName"] + "' and CTTrialTerms.keyname = 'PACEPATH'";
                    dtbConfig = objDBHelper.FillDataTable(strQuery);
                    txtPaceServer.Text = dtbConfig.Rows[0]["PACEPATH"].ToString();
                    ViewState["CodingServer"] = dtbConfig.Rows[0]["PACEPATH"].ToString();
                }
                else
                {
                    txtPaceServer.Text = "";
                }
            }
            else
            {
                strQuery = "";
                strQuery = "SELECT INSTR(CTTrialTerms.keyvalue,'Coding') from CTTrialTerms inner join CTTrials on CTTrials.trialid = CTTrialTerms.trialid";
                strQuery = strQuery + " where CTTrials.trialname = '" + ViewState["TrialName"] + "' and CTTrialTerms.keyname = 'PACEPATH'";
                int lintlegth = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (lintlegth > 0)
                {
                    strQuery = "";
                    strQuery = "SELECT SUBSTR(CTTrialTerms.keyvalue,8,INSTR(CTTrialTerms.keyvalue,'Coding')-9) as PACEPATH from CTTrialTerms inner join CTTrials on CTTrials.trialid = CTTrialTerms.trialid";
                    strQuery = strQuery + " where CTTrials.trialname = '" + ViewState["TrialName"] + "' and CTTrialTerms.keyname = 'PACEPATH'";
                    dtbConfig = objDBHelper.FillDataTable(strQuery);
                    txtPaceServer.Text = dtbConfig.Rows[0]["PACEPATH"].ToString();
                    ViewState["CodingServer"] = dtbConfig.Rows[0]["PACEPATH"].ToString();
                }
                else
                {
                    txtPaceServer.Text = "";
                }
            }

            txtTrialName.Text = ViewState["TrialName"].ToString();
            strQuery = "";
            dtbConfig = null;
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
             if (txtAppendText.Text != "")
                    trappendtext.Style.Add("display", "");
                else
                    trappendtext.Style.Add("display", "none");   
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
            if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
            {
                strQuery = "SELECT TOP 1 CRFOBJECTID FROM CRFDATA";
            }
            else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
            {
                strQuery = "SELECT CRFOBJECTID FROM  CRFDATA WHERE ROWNUM = 1";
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
            if (dtbtrialproperties.Rows.Count > 0)
            {
                ViewState["TrialStatus"] = Convert.ToString(dtbtrialproperties.Rows[0]["STATUS"]);
            }
            string strTrialStatus = string.Empty;
            string strstaus = Convert.ToString(ViewState["TrialStatus"]);
            if (strstaus == "P")
            {
                strTrialStatus = "Active";
                ddltrialstatus.Items.Insert(0, new ListItem("Active", "P"));
                ddltrialstatus.Items.Insert(1, new ListItem("Suspend", "R"));
                ddltrialstatus.Items.Insert(2, new ListItem("Close", "S"));
                ddltrialstatus.Items.Insert(3, new ListItem("Terminate", "T"));
            }
            else if (strstaus == "R")
            {
                strTrialStatus = "Suspended";
                ddltrialstatus.Items.Insert(0, new ListItem("Suspend", "R"));
                ddltrialstatus.Items.Insert(1, new ListItem("Resume", "P"));
                ddltrialstatus.Items.Insert(2, new ListItem("Close", "S"));
                ddltrialstatus.Items.Insert(3, new ListItem("Terminate", "T"));
            }
            else if (strstaus == "S")
            {
                strTrialStatus = "Closed";
                EnableFalse();
                ddltrialstatus.Items.Insert(0, new ListItem("Close", "S"));
            }
            else if (strstaus == "T")
            {
                strTrialStatus = "Terminated";
                EnableFalse();
                ddltrialstatus.Items.Insert(0, new ListItem("Terminate", "R"));
            }
            txtdrugname.Text = Convert.ToString(dtbtrialproperties.Rows[0]["DRUGNAME"]);
            if (Convert.ToString(dtbtrialproperties.Rows[0]["STARTDATE"]) != "")
                txtStartDate.Text = DateTime.Parse(dtbtrialproperties.Rows[0]["STARTDATE"].ToString()).ToString("MM/dd/yyyy");
            else
                txtStartDate.Text = "";
            if (Convert.ToString(dtbtrialproperties.Rows[0]["PLANNEDCOMPLETIONDATE"]) != "")
                txtCompletionDate.Text = DateTime.Parse(dtbtrialproperties.Rows[0]["PLANNEDCOMPLETIONDATE"].ToString()).ToString("MM/dd/yyyy");
            else
                txtCompletionDate.Text = "";
            txtpatients.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PLANNEDNOPATIENTS"]);
            txtsponsor.Text = Convert.ToString(dtbtrialproperties.Rows[0]["SPONSORNAME"]);
            txtsites.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PLANNEDNOSITES"]);
            txtPhaseNumber.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PHASENO"]);
            txtProtocol.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PROTOCOLNO"]);
            if (Convert.ToString(dtbtrialproperties.Rows[0]["PROTOCOLDATE"]) != "")
                txtProtocolDate.Text = DateTime.Parse(Convert.ToString(dtbtrialproperties.Rows[0]["PROTOCOLDATE"])).ToString("MM/dd/yyyy");
            else
                txtProtocolDate.Text = "";
            txtProtocolVer.Text = Convert.ToString(dtbtrialproperties.Rows[0]["PROTOCOLVERNO"]);
            //To get EDCtype
            strQuery = "";
            strQuery = "select keyvalue from cttrialterms inner join  CTTRIALS  on CTTRIALS.trialid = cttrialterms.trialid where keyname = 'TRIALEDC' and CTTRIALS.trialname ='" + ViewState["TrialName"] + "' and CLIENTID = '" + Convert.ToString(Session["ClientID"]) + "'";
            strEDCtype = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            if (strEDCtype == "Yes")
            {
                chkTrialType.Items.FindByText("EDC").Selected = true;
            }
            else
            {
                chkTrialType.Items.FindByText("EDC").Selected = false;
            }
            //To get PaperSitetype
            strQuery = "";
            strQuery = "select keyvalue from cttrialterms inner join  CTTRIALS  on CTTRIALS.trialid = cttrialterms.trialid where keyname = 'TRIALPAPER' and CTTRIALS.trialname ='" + ViewState["TrialName"] + "' and CLIENTID = '" + Convert.ToString(Session["ClientID"]) + "'";
            strpapertype = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            if (strpapertype == "No")
            {
                chkTrialType.Items.FindByText("Paper").Selected = false;
                trpapertype.Style.Add("display", "none");
            }
            else
            {
                chkTrialType.Items.FindByText("Paper").Selected = true;
                trpapertype.Style.Add("display", "");
                if (strpapertype == "Single")
                {
                    ddlpapertype.Items.Clear();
                    ddlpapertype.Items.Insert(0, new ListItem("Single"));
                    ddlpapertype.Items.Insert(1, new ListItem("DualInteractive"));
                    ddlpapertype.Items.Insert(2, new ListItem("DualBlinded"));
                }
                else if (strpapertype == "DualInteractive")
                {
                    ddlpapertype.Items.Clear();
                    ddlpapertype.Items.Insert(0, new ListItem("DualInteractive"));
                    ddlpapertype.Items.Insert(1, new ListItem("Single"));
                    ddlpapertype.Items.Insert(2, new ListItem("DualBlinded"));
                }
                else if (strpapertype == "DualBlinded")
                {
                    ddlpapertype.Items.Clear();
                    ddlpapertype.Items.Insert(0, new ListItem("DualBlinded"));
                    ddlpapertype.Items.Insert(1, new ListItem("Single"));
                    ddlpapertype.Items.Insert(2, new ListItem("DualInteractive"));
                }
            }
            //To get count of paper section associated for the trial
            strQuery = "";
            if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
            {
                strQuery = "SELECT TOP 1 CRFOBJECTID FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITETYPE = 'P'";
            }
            else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
            {
                strQuery = "SELECT CRFOBJECTID FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITETYPE = 'P' AND ROWNUM = 1";
            }

            intpapersitecnt = Convert.ToInt16(objTrialDBHelper.ExecuteScalar(strQuery));
            if (intpapersitecnt == 0)
            {
                chkTrialType.Items.FindByText("Paper").Enabled = true;
                ddlpapertype.Enabled = true;
            }
            else
            {
                chkTrialType.Items.FindByText("Paper").Enabled = false;
                ddlpapertype.Enabled = false;
            }
            //To get count of EDC section associated for the trial
            strQuery = "";
            if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
            {
                strQuery = "SELECT TOP 1 CRFOBJECTID FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITETYPE = 'E'";
            }
            else if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
            {
                strQuery = "SELECT CRFOBJECTID FROM CRFDATA INNER JOIN SITE ON SITE.SITEID = CRFDATA.SITEID WHERE SITETYPE = 'E' AND ROWNUM = 1";
            }
            intEDCsitecnt = Convert.ToInt16(objTrialDBHelper.ExecuteScalar(strQuery));
            if (intEDCsitecnt == 0)
            {
                chkTrialType.Items.FindByText("EDC").Enabled = true;
            }
            else
            {
                chkTrialType.Items.FindByText("EDC").Enabled = false;
            }

            if (chkTrialType.Items.FindByText("EDC").Selected || chkTrialType.Items.FindByText("Paper").Selected)
            {
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                    strQuery="SELECT XMLAGG(XMLELEMENT(e,A.SITETYPE || ',')).EXTRACT('//text()').GetClobVal() SITETYPE from (select distinct(SITETYPE) as SITETYPE from SITE where SITEID in (SELECT SITEID FROM CTTRIALSITES WHERE TRIALID = (select TRIALID from CTTRIALS where TrialName='"+Convert.ToString(ViewState["TrialName"])+"')))A";
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                    strQuery="SELECT SUBSTRING((SELECT ',' + CAST(A.SITETYPE AS nvarchar)  from (select distinct(SITETYPE) as SITETYPE from SITE where SITEID in (SELECT SITEID FROM CTTRIALSITES WHERE TRIALID = (select TRIALID from CTTRIALS where TrialName='"+Convert.ToString(ViewState["TrialName"])+"')))A FOR XML PATH('')),2,200000) AS SITEID";
                hinhSiteType.Value = string.Empty;
                hinhSiteType.Value = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateDefaultConfig
        Description : This Method is used to create and update config file for newly created trial.
        Author : Venkatesan k
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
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
                             string lstrdefaultConfigFile = @"~\\TrialConfigFiles\\";
                             if (File.Exists(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile + "default.Config")))
                             {
                                 lstrdefaultConfigFile = lstrdefaultConfigFile + "default.Config";
                                 StreamReader sr1 = new StreamReader(new FileStream(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile), FileMode.Open, FileAccess.Read));
                                 readcontents = sr1.ReadToEnd();
                                 readcontents1 = readcontents.Replace("<CodingRequestPath>CodingServerIP</CodingRequestPath>", "<CodingRequestPath>" + Convert.ToString(strAppServerIP) + "</CodingRequestPath>");
                                 readcontents1 = readcontents1.Replace("<AllowUserToChangeSubjectId>No</AllowUserToChangeSubjectId>", "<AllowUserToChangeSubjectId>" + ddlUserSubID.SelectedValue.ToString() + "</AllowUserToChangeSubjectId>");
                                 readcontents1 = readcontents1.Replace("<AllowUserToChangeSubjectId>Yes</AllowUserToChangeSubjectId>", "<AllowUserToChangeSubjectId>" + ddlUserSubID.SelectedValue.ToString() + "</AllowUserToChangeSubjectId>");
                                 readcontents1 = readcontents1.Replace("<GenerateUniqueSeqForSite>Yes</GenerateUniqueSeqForSite>", "<GenerateUniqueSeqForSite>" + ddlGEnUniqSeq.SelectedValue.ToString() + "</GenerateUniqueSeqForSite>");
                                 readcontents1 = readcontents1.Replace("<GenerateUniqueSeqForSite>No</GenerateUniqueSeqForSite>", "<GenerateUniqueSeqForSite>" + ddlGEnUniqSeq.SelectedValue.ToString() + "</GenerateUniqueSeqForSite>");
                                 readcontents1 = readcontents1.Replace("<AppendSiteId>No</AppendSiteId>", "<AppendSiteId>" + ddlAppendSiteID.SelectedValue.ToString() + "</AppendSiteId>");
                                 readcontents1 = readcontents1.Replace("<AppendSiteId>Yes</AppendSiteId>", "<AppendSiteId>" + ddlAppendSiteID.SelectedValue.ToString() + "</AppendSiteId>");
                                 readcontents1 = readcontents1.Replace("<AppendTextDelimiter>-</AppendTextDelimiter>", "<AppendTextDelimiter>" + ddlAppendTextDelimiter.SelectedValue.ToString() + "</AppendTextDelimiter>");
                                 readcontents1 = readcontents1.Replace("<ScreeningDateFormat>DD-MON-YYYY</ScreeningDateFormat>", "<ScreeningDateFormat>" + ddlDateFormat.SelectedValue.ToString() + "</ScreeningDateFormat>");
                                 readcontents1 = readcontents1.Replace("<Language>english</Language>", "<Language>" + ddltriallanguage.SelectedValue.ToString() + "</Language>");
                                 readcontents1 = readcontents1.Replace("<showmreassre>No</showmreassre>", "<showmreassre>" + ddlmreassre.SelectedValue.ToString() + "</showmreassre>");
                                 readcontents1 = readcontents1.Replace("<showmreassre>Yes</showmreassre>", "<showmreassre>" + ddlmreassre.SelectedValue.ToString() + "</showmreassre>");
                                 readcontents1 = readcontents1.Replace("<insertdatacase>NORMAL</insertdatacase>", "<insertdatacase>" + ddlCaseConversion.SelectedValue.ToString() + "</insertdatacase>");
                                 if (txtSubIDLen.Text != "")
                                 {
                                     readcontents1 = readcontents1.Replace("<FixedSubjectIdLength>5</FixedSubjectIdLength>", "<FixedSubjectIdLength>" + Convert.ToString(txtSubIDLen.Text.Trim()) + "</FixedSubjectIdLength>");
                                 }
                                 if (txtAppendText.Text != "")
                                 {
                                     readcontents1 = readcontents1.Replace("<AppendText></AppendText>", "<AppendText>" + Convert.ToString(txtAppendText.Text.Trim()) + "</AppendText>");
                                 }
                                 sr1.Close();
                             }
                             else
                             {
                                 lstrdefaultConfigFile = Convert.ToString(strAccInstPath) + "\\TrialConfigFiles\\default.config";
                                 StreamReader sr1 = new StreamReader(new FileStream(lstrdefaultConfigFile, FileMode.Open, FileAccess.Read));
                                 readcontents = sr1.ReadToEnd();
                                 readcontents1 = readcontents.Replace("<CodingRequestPath>CodingServerIP</CodingRequestPath>", "<CodingRequestPath>" + Convert.ToString(strAppServerIP) + "</CodingRequestPath>");
                                 readcontents1 = readcontents1.Replace("<AllowUserToChangeSubjectId>No</AllowUserToChangeSubjectId>", "<AllowUserToChangeSubjectId>" + ddlUserSubID.SelectedValue.ToString() + "</AllowUserToChangeSubjectId>");
                                 readcontents1 = readcontents1.Replace("<AllowUserToChangeSubjectId>Yes</AllowUserToChangeSubjectId>", "<AllowUserToChangeSubjectId>" + ddlUserSubID.SelectedValue.ToString() + "</AllowUserToChangeSubjectId>");
                                 readcontents1 = readcontents1.Replace("<GenerateUniqueSeqForSite>Yes</GenerateUniqueSeqForSite>", "<GenerateUniqueSeqForSite>" + ddlGEnUniqSeq.SelectedValue.ToString() + "</GenerateUniqueSeqForSite>");
                                 readcontents1 = readcontents1.Replace("<GenerateUniqueSeqForSite>No</GenerateUniqueSeqForSite>", "<GenerateUniqueSeqForSite>" + ddlGEnUniqSeq.SelectedValue.ToString() + "</GenerateUniqueSeqForSite>");
                                 readcontents1 = readcontents1.Replace("<AppendSiteId>No</AppendSiteId>", "<AppendSiteId>" + ddlAppendSiteID.SelectedValue.ToString() + "</AppendSiteId>");
                                 readcontents1 = readcontents1.Replace("<AppendSiteId>Yes</AppendSiteId>", "<AppendSiteId>" + ddlAppendSiteID.SelectedValue.ToString() + "</AppendSiteId>");
                                 readcontents1 = readcontents1.Replace("<AppendTextDelimiter>-</AppendTextDelimiter>", "<AppendTextDelimiter>" + ddlAppendTextDelimiter.SelectedValue.ToString() + "</AppendTextDelimiter>");
                                 readcontents1 = readcontents1.Replace("<ScreeningDateFormat>DD-MON-YYYY</ScreeningDateFormat>", "<ScreeningDateFormat>" + ddlDateFormat.SelectedValue.ToString() + "</ScreeningDateFormat>");
                                 readcontents1 = readcontents1.Replace("<Language>english</Language>", "<Language>" + ddltriallanguage.SelectedValue.ToString() + "</Language>");
                                 readcontents1 = readcontents1.Replace("<showmreassre>No</showmreassre>", "<showmreassre>" + ddlmreassre.SelectedValue.ToString() + "</showmreassre>");
                                 readcontents1 = readcontents1.Replace("<showmreassre>Yes</showmreassre>", "<showmreassre>" + ddlmreassre.SelectedValue.ToString() + "</showmreassre>");
                                 readcontents1 = readcontents1.Replace("<insertdatacase>NORMAL</insertdatacase>", "<insertdatacase>" + ddlCaseConversion.SelectedValue.ToString() + "</insertdatacase>");
                                 if (txtSubIDLen.Text != "")
                                 {
                                     readcontents1 = readcontents1.Replace("<FixedSubjectIdLength>5</FixedSubjectIdLength>", "<FixedSubjectIdLength>" + Convert.ToString(txtSubIDLen.Text.Trim()) + "</FixedSubjectIdLength>");
                                 }
                                 if (txtAppendText.Text != "")
                                 {
                                     readcontents1 = readcontents1.Replace("<AppendText></AppendText>", "<AppendText>" + Convert.ToString(txtAppendText.Text.Trim()) + "</AppendText>");
                                 }
                                 sr1.Close();
                             }
                                                       
                             lstrdefaultConfigFile = @"~\\TrialConfigFiles\\";
                             if (File.Exists(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile + "default.Config")))
                             {
                                 StreamWriter sw = File.AppendText(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile + txtTrialName.Text + ".config"));
                                 sw.WriteLine(readcontents1);
                                 sw.Close();
                             }
                             else
                             {
                                 StreamWriter sw = File.AppendText(Convert.ToString(strAccInstPath) + "\\TrialConfigFiles\\" + txtTrialName.Text + ".config");
                                 sw.WriteLine(readcontents1);
                                 sw.Close();
                             }

                         }
                    return true;
                }
                else
                {
                    //UpdateTrial
                    string readcontents;
                    string lstrdefaultConfigFile = @"~\\TrialConfigFiles\\";
                    if (File.Exists(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile + ViewState["TrialName"] + ".Config")))
                        lstrdefaultConfigFile = lstrdefaultConfigFile + ViewState["TrialName"] + ".Config";
                    else
                        lstrdefaultConfigFile = lstrdefaultConfigFile + "Default.Config";
                    if (File.Exists(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile)))
                    {
                        string filepath = HttpContext.Current.Server.MapPath(lstrdefaultConfigFile);
                        StreamReader sr1 = new StreamReader(new FileStream(filepath, FileMode.Open, FileAccess.Read));
                        readcontents = sr1.ReadToEnd();
                        sr1.Close();
                        readcontents = readcontents.Replace("<CodingRequestPath>" + ViewState["CodingServer"] + "</CodingRequestPath>", "<CodingRequestPath>" + Convert.ToString(strAppServerIP) + "</CodingRequestPath>");
                        readcontents = readcontents.Replace("<AllowUserToChangeSubjectId>" + ViewState["UserSubID"] + "</AllowUserToChangeSubjectId>", "<AllowUserToChangeSubjectId>" + ddlUserSubID.SelectedValue.ToString() + "</AllowUserToChangeSubjectId>");
                        readcontents = readcontents.Replace("<GenerateUniqueSeqForSite>" + ViewState["UniqueSeq"] + "</GenerateUniqueSeqForSite>", "<GenerateUniqueSeqForSite>" + ddlGEnUniqSeq.SelectedValue.ToString() + "</GenerateUniqueSeqForSite>");
                        readcontents = readcontents.Replace("<AppendSiteId>" + ViewState["AppendSiteID"] + "</AppendSiteId>", "<AppendSiteId>" + ddlAppendSiteID.SelectedValue.ToString() + "</AppendSiteId>");
                        readcontents = readcontents.Replace("<AppendTextDelimiter>" + ViewState["AppendTextDelimeter"] + "</AppendTextDelimiter>", "<AppendTextDelimiter>" + ddlAppendTextDelimiter.SelectedValue.ToString() + "</AppendTextDelimiter>");
                        readcontents = readcontents.Replace("<ScreeningDateFormat>" + ViewState["ScreeningDateFormat"] + "</ScreeningDateFormat>", "<ScreeningDateFormat>" + ddlDateFormat.SelectedValue.ToString() + "</ScreeningDateFormat>");
                        readcontents = readcontents.Replace("<Language>" + ViewState["TrialLanguage"] + "</Language>", "<Language>" + ddltriallanguage.SelectedValue.ToString() + "</Language>");
                        readcontents = readcontents.Replace("<showmreassre>" + ViewState["MREASSRE"] + "</showmreassre>", "<showmreassre>" + ddlmreassre.SelectedValue.ToString() + "</showmreassre>");
                        readcontents = readcontents.Replace("<insertdatacase>" + ViewState["CaseConverion"] + "</insertdatacase>", "<insertdatacase>" + ddlCaseConversion.SelectedValue.ToString() + "</insertdatacase>");
                        if (txtSubIDLen.Text != "")
                        {
                            readcontents = readcontents.Replace("<FixedSubjectIdLength>" + ViewState["SubjectIdLength"] + "</FixedSubjectIdLength>", "<FixedSubjectIdLength>" + Convert.ToString(txtSubIDLen.Text.Trim()) + "</FixedSubjectIdLength>");
                        }
                        if (txtAppendText.Text != "")
                        {
                            readcontents = readcontents.Replace("<AppendText>" + ViewState["AppendText"] + "</AppendText>", "<AppendText>" + Convert.ToString(txtAppendText.Text.Trim()) + "</AppendText>");
                        }
                        StreamWriter sw = new StreamWriter(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile));
                        sw.WriteLine(readcontents);
                        sw.Close();
                    }
                    return true;
                }
            }
            catch (Exception ExReplaceDefaultConfig)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = ViewState["FailUpdateDefault"].ToString();
                AccLogHandler.LogMessage("", "Failed while updating DefaultConfig :" + ExReplaceDefaultConfig);
                return false;
            }
        }
        /*
         --------------------------------------------------------------------------------------------------------------------------------
          Function Name : GetPermissions
          Description : This Method is used to get permission for the Sites
          Author : Venkatesan k
          Arguments : N/A
          Returns : N/A
         --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetPermissions()
        {
            string strCreateTrialPermission = string.Empty;
            string strModifyTrialPermission = string.Empty;
            string strSiteAllocationPermission = string.Empty;
            string strUserAllocationPermission = string.Empty;
            int intRoleId = 0;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable dtblTrials = Acceliant.CoreLibrary.Role.GetGlobalPrivilege(intRoleId, strClientID, "3700,3701,3702,3703,3704,3705"))
                    if (dtblTrials.Rows.Count > 0)
                    {
                        strCreateTrialPermission = dtblTrials.Rows[0]["PERMISSION"].ToString();
                        strModifyTrialPermission = dtblTrials.Rows[1]["PERMISSION"].ToString();
                        strSiteAllocationPermission = dtblTrials.Rows[2]["PERMISSION"].ToString();
                        strUserAllocationPermission = dtblTrials.Rows[3]["PERMISSION"].ToString();

                        ViewState["CreateTrialPermission"] = strCreateTrialPermission;
                        ViewState["ModifyTrialPermission"] = strModifyTrialPermission;
                        ViewState["SiteAllocationPermission"] = strSiteAllocationPermission;
                        ViewState["UserAllocationPermission"] = strUserAllocationPermission;
                    }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : IsTrialExist
        Description : This Method is used to check already trial exist with same name.
        Author : Venkatesan k
        Arguments : pstrTrialExist
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool IsTrialExist()
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                lblStatusMsg.Text = string.Empty;
                strQuery = string.Empty;
                strQuery = " SELECT COUNT(*) FROM CTTRIALS WHERE UPPER(TRIALNAME) LIKE UPPER('" + txtTrialName.Text.Trim() + "')";
                int intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                if (intResult > 0)
                {
                    return false;
                }
                
                strQuery = string.Empty;
                strQuery = "SELECT COUNT(CLIENTCODE) FROM CLIENTMASTER WHERE UPPER(CLIENTCODE)=UPPER('" + txtTrialName.Text.Trim() + "')";
                intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                if (intResult > 0)
                {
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

        /*
        --------------------------------------------------------------------------------------------------------------------------------
         Function Name : DeleteBatchFile
         Description : This Method is used to delete batch file after trial creation
         Author : Venkatesan k
         Arguments : N/A
         Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
      */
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
                    if (f.Extension.ToUpper().Equals(".BAT"))
                    {
                        f.Delete();
                    }
                }
                return true;
            }
            catch (Exception ExDeleteBatchFile)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = ViewState["FailDeleteBatch"].ToString();
                AccLogHandler.LogMessage("", "Failed while deleting batch and SQL files after Trial Creation  :" + ExDeleteBatchFile);
                return false;
            }
        }    

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("UserTrialList.aspx?PageSelected=TrialList&Module=TrialList");
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
        Function Name : EnableFalse
        Description : This Method is used to set enable false
        Author : Venkatesan k
        Arguments : N/A
        Returns :N/A
       --------------------------------------------------------------------------------------------------------------------------------
     */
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
            chkTrialType.Items.FindByText("Paper").Enabled = false;
            chkTrialType.Items.FindByText("EDC").Enabled = false;
            ddlpapertype.Enabled = false;
            ddltrialstatus.Enabled = false;
        }

        private void WriteToLog(string p_logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText(@"C:\\TrialCreation.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), p_logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
    }
}