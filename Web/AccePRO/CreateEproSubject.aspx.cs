/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : CreateSubject.aspx.cs
Type : Forum Interface 
Description : This page is used to display the audit Trial entries
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Feb-2013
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

namespace Acceliant.AccePRO
{
    public partial class CreateEproSubject : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        private int intTotalRecords = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strEproLoginIDAlphanumeric = string.Empty;
        public string strEproLoginIDNotExceedFifteen = string.Empty;
        public string strEproLoginIDMinimumFive = string.Empty;
        public string strEproLoginIDMand = string.Empty;
        public string strEproPwdAlphaNumeric = string.Empty;
        public string strEproPwdNotMoreFifty = string.Empty;
        public string strEproPwdMinSix = string.Empty;
        public string strEproPwdMand = string.Empty;
        public string strColor = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                if (Request.QueryString["FromPage"] != null)
                    ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                ViewState["PageType"] = string.Empty;
                if (Request.QueryString["PageType"] != null)
                    ViewState["PageType"] = Request.QueryString["PageType"].ToString();
                if (Request.QueryString["PATIENTID"] != null)
                    ViewState["PATIENTID"] = Request.QueryString["PATIENTID"].ToString();
                hinhSuccess.Value = "";
                if (!IsPostBack)
                {
                    if (Request.QueryString["CRFObjectID"] != null)
                        hinhCRFObjectID.Value = Request.QueryString["CRFObjectID"].ToString();

                    if (Request.QueryString["SiteType"] != null)
                        hinhSiteType.Value = Request.QueryString["SiteType"].ToString();

                    if (Request.QueryString["SelectedVal"] != null)
                        hinhSelectedVal.Value = Request.QueryString["SelectedVal"].ToString();
                    GetInfoFromConfigFile();
                }
                Localization();
                cmdSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteID.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhSiteType.Value + "','" + hinhCRFObjectID.ClientID + "','" + hinhSitesSeqCount.ClientID + "')");
                ddlSiteList.Attributes.Add("onchange", "javascript:return OnChangeSites('" + ddlSiteList.SelectedValue + "','" + ddlSiteList.ClientID + "','" + hinhSitesSeqCount.ClientID + "','" + hinhGenerateUniqueSeqForSite.ClientID + "','" + hinhAppendSiteId.ClientID + "','" + hinhFixedSubjectIdLength.ClientID + "','" + hinhAppendTextDelimiter.ClientID + "','" + hinhScreeningID.ClientID + "','" + txtScreeningID.ClientID + "')");
                txtScreeningDate.Attributes.Add("onfocus", "javascript:return ChangeDateFormat();");
                this.txtFirstInitial.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtMiddleInitial.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLastInitial.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtScreeningDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.ddlSiteList.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtSiteID.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");

            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetInfoFromConfigFile
        Description : This method is used to get information from config file
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool GetInfoFromConfigFile()
        {
            StringBuilder strQuery = new StringBuilder();
            string strVal = string.Empty;
            DataTable dtblSites = null;
            string strAllowUserToChangeSubjectId = string.Empty;
            string strGenerateUniqueSeqForSite = string.Empty;
            string strAppendSiteId = string.Empty;
            string strFixedSubjectIdLength = string.Empty;
            string strAppendText = string.Empty;
            string strAppendTextDelimiter = string.Empty;
            string strScreeningDateFormat = string.Empty;
            string strNewSubjectID = string.Empty;
            string strSubIDTemp = string.Empty;
            string strValue = string.Empty;
            string strSiteIds = string.Empty;
            string strSites = string.Empty;
            bool blnReturn = false;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                Common objCommon = new Common();
                Subject objSubjects = new Subject();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                Site objSite = new Site();

                DateTime dt = DateTime.Today;
                hinhDate.Value = dt.ToString("MM/dd/yyyy");

                GlobalizationManager objGlobalization = new GlobalizationManager();
                DataTable dtblResources = new DataTable();
                string strResourceDesc = string.Empty;
                ViewState["ALLOWEDSPECIALCHARS"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUBJECTALLOWEDSPECIALCHAR", ref strResourceDesc);

                ViewState["TrialPaperVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "TRIALPAPER");
                ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
                dtblSites = new DataTable();
                dtblSites = objSite.GetSitesForSiteType(strTrialName, strLoginID, hinhSiteType.Value, ref intTotalRecords);

                #region "Sequence from Dual"
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT CRFOBJECTID_SEQ.NEXTVAL FROM DUAL");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("SELECT NEXT VALUE FOR CRFOBJECTID_SEQ");
                }
                strValue = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                hinhCRFObjectID.Value = strValue;
                Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                #endregion "Sequence from Dual"

                bool blnFlag = false;

                objCommon.GetInfoFromConfigFile(strTrialName, ref strVal);
                string[] strarrVal = strVal.Split('&');
                strAllowUserToChangeSubjectId = strarrVal[0];
                strGenerateUniqueSeqForSite = strarrVal[1];
                strAppendSiteId = strarrVal[2];
                strFixedSubjectIdLength = strarrVal[3];
                strAppendText = strarrVal[4];
                strAppendTextDelimiter = strarrVal[5];
                strScreeningDateFormat = strarrVal[6];
                txtScreeningDate.Text = strScreeningDateFormat;
                hinhScreeningDateFormat.Value = strScreeningDateFormat;
                hinhGenerateUniqueSeqForSite.Value = strarrVal[1];
                hinhAppendSiteId.Value = strarrVal[2];
                hinhFixedSubjectIdLength.Value = strarrVal[3];
                hinhAppendTextDelimiter.Value = strarrVal[5];

                if (strAppendTextDelimiter == "_" || strAppendTextDelimiter == "-")
                {
                    if (strAllowUserToChangeSubjectId.ToUpper() == "NO")
                    {
                        txtScreeningID.ReadOnly = true;
                    }
                    if (strGenerateUniqueSeqForSite.ToUpper() == "NO" && strAppendSiteId.ToUpper() == "NO")
                    {
                        blnFlag = false;
                        if (strAppendText != "")
                        {
                            strNewSubjectID = strAppendText;
                            if (strAppendTextDelimiter != "")
                            {
                                strNewSubjectID = strNewSubjectID + strAppendTextDelimiter;
                            }
                        }
                    }
                    if (strGenerateUniqueSeqForSite.ToUpper() == "YES")
                    {
                        blnFlag = true;
                        strNewSubjectID = "";
                    }
                    if (strGenerateUniqueSeqForSite.ToUpper() == "NO" && strAppendSiteId.ToUpper() == "YES")
                    {
                        blnFlag = true;
                    }
                    if (strFixedSubjectIdLength != "-1" && strFixedSubjectIdLength != "" && strFixedSubjectIdLength != "0")
                    {
                        int intCount;
                        intCount = Convert.ToInt32(strFixedSubjectIdLength) - Convert.ToInt32(strValue.Length);
                        for (int index = 0; index < intCount; index++)
                        {
                            strSubIDTemp = strSubIDTemp + "0";
                        }
                    }
                    strNewSubjectID = strNewSubjectID + strSubIDTemp + strValue;
                    txtScreeningID.Text = strNewSubjectID;
                    hinhScreeningID.Value = strNewSubjectID;
                    hinhScreeningIDOld.Value = strValue;


                    if (intTotalRecords <= 8)
                    {
                        ddlSiteList.Visible = true;
                        cmdSites.Visible = false;
                        txtSiteID.Visible = false;
                        ddlSiteList.Items.Add(new ListItem("Select Sites", "", true));
                        for (int intlist = 0; intlist < dtblSites.Rows.Count; intlist++)
                        {

                            ddlSiteList.Items.Add(new ListItem(dtblSites.Rows[intlist]["COMBINEDNAME"].ToString(), dtblSites.Rows[intlist]["COMBINEDVALUE"].ToString()));
                        }
                    }
                    else
                    {
                        ddlSiteList.Visible = false;
                        txtSiteID.Visible = true;
                        cmdSites.Visible = true;
                        if (strGenerateUniqueSeqForSite.ToUpper() == "YES" || strAppendSiteId.ToUpper() == "YES")
                        {
                            txtSiteID.ReadOnly = true;
                        }
                    }
                    for (int intSite = 0; intSite < dtblSites.Rows.Count; intSite++)
                    {
                        strSiteIds = strSiteIds + "'" + dtblSites.Rows[intSite]["SITEID"].ToString() + "'" + ",";
                    }
                    strSiteIds = strSiteIds.TrimEnd(',');

                    if (blnFlag == true)
                    {
                        objSubjects.GetMaxSubjectIdSeqForSites(strTrialName, strSiteIds, strAppendTextDelimiter, ref strSites);
                    }
                    else
                    {
                        objSubjects.GetSubjectsCountForSites(strTrialName, strSiteIds, ref strSites);
                    }
                    hinhSitesSeqCount.Value = strSites;
                    blnReturn = true;
                }
                else
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["ALLOWEDSPECIALCHARS"].ToString();
                    blnFlag = false;
                }
            }
            catch (Exception ExGetInformationFromConfigFile)
            {
                blnReturn = false;
                AccLogHandler.LogException(strTrialName, ExGetInformationFromConfigFile);
            }
            finally
            {
                if (dtblSites != null)
                    dtblSites.Dispose();
            }
            return blnReturn;
        }       
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This method is used to get localized strings
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            
            string lstrResourceDesc = string.Empty;
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[23];
                strarrResourceId[0] = "RES_LBL_CREATE";
                strarrResourceId[1] = "RES_LBL_SUBJECT";
                strarrResourceId[2] = "RES_BTN_EDC";
                strarrResourceId[3] = "RES_LBL_PAPER";
                strarrResourceId[4] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[5] = "RES_LBL_SCREENINGID";
                strarrResourceId[6] = "RES_LBL_INITIALS";
                strarrResourceId[7] = "RES_LBL_SITEID";
                strarrResourceId[8] = "RES_LBL_SCREENINGDATE";
                strarrResourceId[9] = "RES_LBL_CANCEL";
                strarrResourceId[10] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[11] = "RES_LBL_SELECTSITES";
                strarrResourceId[12] = "RES_LBL_SCREENINGIDEXISTS";
                strarrResourceId[13] = "RES_LBL_PLZENTERUNIQUEID";
                strarrResourceId[14] = "RES_MSG_MAINFRM_ALRT_CRFNOTCONF_I";
                strarrResourceId[15] = "RES_MSG_MAINFRM_ALRT_CRFNOTCONF_II";
                strarrResourceId[16] = "RES_LBL_CRTEPRO_LGNID";
                strarrResourceId[17] = "RES_LBL_ESIGN_PASWD";

                strarrResourceId[18] = "RES_MSG_INVALIDSUBJECTINITIALS";
                strarrResourceId[19] = "RES_MSG_SUBJECTINITIALSAREMANDATORY";
                strarrResourceId[20] = "RES_MSG_ENTERVALIDSITEIDSEELISTOFSITES";
                strarrResourceId[21] = "RES_MSG_ENTERVALIDDATEINFORMAT";
                strarrResourceId[22] = "RES_MSG_DATACANNOTBELATERTHANTODAY";    
            
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblLoginID.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                lblPassword.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();

                if (Convert.ToString(ViewState["SubjectVal"]).ToLower() == "subject")
                {
                    ViewState["Subject"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    ViewState["Subject"] = Convert.ToString(ViewState["SubjectVal"]);
                }
                if (hinhSiteType.Value == "E")
                {
                    lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + ViewState["Subject"].ToString();
                    lblLegend.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + ViewState["Subject"].ToString();
                }
                else
                {
                    lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " " + ViewState["Subject"].ToString();
                    lblLegend.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " " + ViewState["Subject"].ToString();
                }
                lblMandatory.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();                
                lblScreeningID.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblInitials.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblSiteID.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblScreeningDate.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdSites.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["ScreeningUnique"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["SiteNotConfigured"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["SiteNotConfigured1"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();

                string strDate = dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "," + hinhScreeningDateFormat.Value;
                hinhErrMsg.Value = dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + strDate + "|" + dtblResources.Rows[22]["RESOURCEVALUE"].ToString();

                strEproLoginIDAlphanumeric = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDALPHANUMERIC", ref lstrResourceDesc);
                strEproLoginIDNotExceedFifteen = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDNOTEXCEEDFIFTEEN", ref lstrResourceDesc);
                strEproLoginIDMinimumFive = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDMINIMUMFIVE", ref lstrResourceDesc);
                strEproLoginIDMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDMANDATORY", ref lstrResourceDesc);
                strEproPwdAlphaNumeric = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDALPHANUMERIC", ref lstrResourceDesc);
                strEproPwdNotMoreFifty = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDNOTMORETHANFIFTY", ref lstrResourceDesc);
                strEproPwdMinSix = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDMINIMUMSIX", ref lstrResourceDesc);
                strEproPwdMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDMANDATORY", ref lstrResourceDesc);
                ViewState["RES_MSG_LOGINCANNOTBEDUPLICATE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINCANNOTBEDUPLICATE", ref lstrResourceDesc);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }     

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool blnCreate = false;
            bool blnEproUserExists = false;
            bool blnCreateEproUser = false;
            string lstrEmailId = string.Empty;
            string lstrFirstName = string.Empty;
            string lstrLastName = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                CoreLibrary.ePROSubjects objEproSubjects = new CoreLibrary.ePROSubjects();
                blnEproUserExists = objEproSubjects.IsUserExists(strTrialName, txtLoginID.Text.Trim(), objDBHelper);
                if (!blnEproUserExists)
                {
                    blnCreate = CreateSubjects(objDBHelper);
                    if (blnCreate)
                    {
                        blnCreateEproUser = objEproSubjects.CreateEproUser(strTrialName, strLoginID, txtLoginID.Text.Trim(), txtPassword.Text.Trim(), Convert.ToString(ViewState["PATIENTID"]), hinhCRFObjectID.Value, ref lstrEmailId, ref lstrFirstName, ref lstrLastName, objDBHelper);
                        if (blnCreateEproUser)
                        {
                            SendNotification(lstrEmailId, lstrFirstName, lstrLastName);
                            //NavigateToList();
                        }
                    }
                }
                else
                {
                    lblStatusMsg.Visible = true;
                    lblStatusMsg.Text = Convert.ToString(ViewState["RES_MSG_LOGINCANNOTBEDUPLICATE"]);
                    hinhSuccess.Value = "0";
                }
                objEproSubjects = null;
            }
            catch (Exception ExcmdCreate)
            {
                AccLogHandler.LogPageException(strTrialName, ExcmdCreate);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null; 
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateSubjects
        Description : This method is used to send mail notifiacation to the epro user
        Author : GOWRISHANKAR S
        Arguments : string pstrEmailId, string pstrFirstName, string pstrLastName
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SendNotification(string pstrEmailId, string pstrFirstName, string pstrLastName)
        {
            string lstrSubject = string.Empty;
            string lstrMessage = string.Empty;
            string lstrMailSendStatus = string.Empty;
            string lstrResourceDesc = string.Empty;
            try
            {
                SMTPNotify objSMTPNotify = new SMTPNotify();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lstrSubject = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_SUBJCT_I", ref lstrResourceDesc);
                lstrSubject = lstrSubject + "(" + strTrialName + ")" + objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_SUBJCT_II", ref lstrResourceDesc);
                lstrMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_MAIL_I", ref lstrResourceDesc)+"<BR><BR>";
                lstrMessage = lstrMessage + objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_MAIL_II", ref lstrResourceDesc)+"<BR><BR>";
                lstrMessage = lstrMessage + objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_MAIL_III", ref lstrResourceDesc) + txtLoginID.Text.Trim() + "<BR>";
                lstrMessage = lstrMessage + objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_MAIL_IV", ref lstrResourceDesc) + txtPassword.Text.Trim() + "<BR><BR>";
                lstrMessage = lstrMessage + objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_MAIL_V", ref lstrResourceDesc) + "<BR><BR>";
                lstrMessage = lstrMessage + objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_MAIL_VI", ref lstrResourceDesc) + "<BR><BR>";
                lstrMessage = lstrMessage + strTrialName + objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAINFRMEPRO_MAIL_VII", ref lstrResourceDesc);
                try
                {
                    lstrMailSendStatus = objSMTPNotify.SendSMTPNotify(pstrEmailId, lstrMessage, lstrSubject);
                    if (lstrMailSendStatus != "SUCCESS")
                    {
                        lblStatusMsg.Visible = true;
                        lblStatusMsg.Text = lstrMailSendStatus;
                        hinhSuccess.Value = "0";
                    }
                }
                catch
                {
                    lblStatusMsg.Visible = true;
                    lblStatusMsg.Text = lstrMailSendStatus;
                }
                objSMTPNotify = null;
                hinhSuccess.Value = "1";
            }
            catch (Exception ExSendNotification)
            {
                AccLogHandler.LogPageException(strTrialName, ExSendNotification);
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateSubjects
        Description : This method is used to create a subject for epro
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool CreateSubjects(DBHelper objDBHelper)
        {
            string strSiteID = string.Empty;
            string strSiteIdentifier = string.Empty;
            string strFromPage = string.Empty;
            string strError = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            bool blnResult = true;
            try
            {
                if (ddlSiteList.Visible == true)
                {
                    foreach (ListItem lstItem in ddlSiteList.Items)
                    {
                        if (lstItem.Selected == true)
                        {
                            string[] strarrVal = lstItem.Value.Split('^');
                            strSiteID = strarrVal[1];
                            hinhSiteType.Value = strarrVal[2];
                        }
                    }
                }
                else
                {
                    strSiteID = hinhSiteIDs.Value;
                }

                if (txtSiteID.Text != "")
                {
                    strSiteIdentifier = txtSiteID.Text;
                }

                if (hinhSiteType.Value == "E")
                {
                    strFromPage = "EDC";
                }
                else
                {
                    strFromPage = "PAPER";
                }

                string strInitails = txtFirstInitial.Text + txtMiddleInitial.Text + txtLastInitial.Text;
                Subject objSubject = new Subject();

                objSubject.CreateSubject(strTrialName, strLoginID, strLanguage, hinhScreeningID.Value, hinhScreeningDate.Value, strInitails, strSiteID, hinhCRFObjectID.Value, "", strSiteIdentifier, strFromPage, objDBHelper, null, ref strError);
                if (strError != "")
                {
                    if (strError == "SCREENINGIDALREADYEXIST")
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["ScreeningUnique"].ToString();
                        blnResult = false;
                    }
                    else if (strError == "SITENOTCONFIGURED")
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["SiteNotConfigured"].ToString() + " " + strSiteIdentifier + ViewState["SiteNotConfigured1"].ToString();
                        blnResult = false;
                    }
                }
            }
            catch (Exception ExCreateSubjects)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExCreateSubjects);
            }
            finally
            {
            }
            return blnResult;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateToList
        Description : This method is used to call close window
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateToList()
        {
            hinhSuccess.Value = "1";
        }        
    }
}