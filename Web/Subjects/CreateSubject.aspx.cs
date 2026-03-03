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

namespace Acceliant.Subjects
{
    public partial class CreateSubject : System.Web.UI.Page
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
        bool blnAllSitesClosed = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString(); 
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                GetTrialDetails();
                CreateSubjectRestriction();
                if (!IsPostBack)
                {
                    if (Request.QueryString["CRFObjectID"] != null)
                        hinhCRFObjectID.Value = Request.QueryString["CRFObjectID"].ToString();

                    if (Request.QueryString["SiteType"] != null)
                        hinhSiteType.Value = Request.QueryString["SiteType"].ToString();

                    if (Request.QueryString["SelectedVal"] != null)
                        hinhSelectedVal.Value = Request.QueryString["SelectedVal"].ToString();

                    bool blnVal = GetInfoFromConfigFile();
                    if (blnVal == false)
                    {
                        pnlSubject.Visible = false;
                    }
                    Localization();
                    if (blnAllSitesClosed)                  
                        lblStatusMsg.Text = Convert.ToString(ViewState["RES_MSG_ALLSITECLOSED"]);             
                  
                }
                txtScreeningID.MaxLength = Convert.ToInt32(hinhFixedSubjectIdLength.Value);
                cmdSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteID.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhSiteType.Value + "','" + hinhCRFObjectID.ClientID + "','" + hinhSitesSeqCount.ClientID + "')");
                ddlSiteList.Attributes.Add("onchange", "javascript:return OnChangeSites('" + ddlSiteList.SelectedValue + "','" + ddlSiteList.ClientID + "','" + hinhSitesSeqCount.ClientID + "','" + hinhGenerateUniqueSeqForSite.ClientID + "','" + hinhAppendSiteId.ClientID + "','" + hinhFixedSubjectIdLength.ClientID + "','" + hinhAppendTextDelimiter.ClientID + "','" + hinhScreeningID.ClientID + "','" + txtScreeningID.ClientID + "')");
                txtScreeningDate.Attributes.Add("onfocus","javascript:return ChangeDateFormat();");
                if(hinhSubjectInitialCapture.Value=="YES")
                {
                this.txtFirstInitial.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtMiddleInitial.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLastInitial.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                }
                this.txtScreeningDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.ddlSiteList.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtSiteID.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");            
               
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private bool GetInfoFromConfigFile()
        {
            StringBuilder strQuery = new StringBuilder();
            string strVal = string.Empty;
            DataTable dtblSites = null;         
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
            string strInfixText = string.Empty;
            bool blnReturn = false;
            string strAllowUserToChangeSubjectId = string.Empty;
            bool lblnClearScreenID = false;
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
                dtblSites = objSite.GetSitesForSiteType(strTrialName, strLoginID,hinhSiteType.Value, ref intTotalRecords);
                if (dtblSites.Rows.Count == 0)
                {
                    blnAllSitesClosed = true;
                    return false;
                }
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
                    if (strAllowUserToChangeSubjectId != string.Empty)
                        hinhAllowUserToChangeSubjectId.Value = strarrVal[0].ToUpper();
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
                    hinhSubjectInitialCapture.Value = strarrVal[7];
                    hinhsInfixText.Value = strarrVal[8];
                    strInfixText = strarrVal[8];
                    hinhSubjectInitialCapture.Value = hinhSubjectInitialCapture.Value != string.Empty ? hinhSubjectInitialCapture.Value.ToUpper() : hinhSubjectInitialCapture.Value;
                    if (hinhSubjectInitialCapture.Value!="YES")
                    {
                        txtFirstInitial.ReadOnly = true;
                        txtMiddleInitial.ReadOnly = true;
                        txtLastInitial.ReadOnly = true;
                    }

                    if (strAppendTextDelimiter == "_" || strAppendTextDelimiter == "-" || strAppendTextDelimiter == "")
                    {
                        if (strAllowUserToChangeSubjectId.ToUpper() == "NO")
                        {
                            txtScreeningID.ReadOnly = true;
                            lblnClearScreenID = true;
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
                            lblnClearScreenID = false;
                        }
                        if (strGenerateUniqueSeqForSite.ToUpper() == "YES")
                        {
                            blnFlag = true;
                            strNewSubjectID = "";
                            lblnClearScreenID = true;
                        }
                        if (strGenerateUniqueSeqForSite.ToUpper() == "NO" && strAppendSiteId.ToUpper() == "YES")
                        {
                            blnFlag = true;
                            lblnClearScreenID = true;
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
                        if (lblnClearScreenID)
                            txtScreeningID.Text = string.Empty;
                        else
                            txtScreeningID.Text = strNewSubjectID;
                        hinhScreeningID.Value = strNewSubjectID;
                        hinhScreeningIDOld.Value = strValue;


                        if (intTotalRecords <= 8)  //intTotalRecords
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
                            objSubjects.GetMaxSubjectIdSeqForSites(strTrialName, strSiteIds, strAppendTextDelimiter, ref strSites, strInfixText);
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
                if(dtblSites!=null)
                    dtblSites.Dispose();                
            }
            return blnReturn;
        }       
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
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
                strarrResourceId[16] = "RES_MSG_INVALIDSUBJECTINITIALS";
                strarrResourceId[17] = "RES_MSG_SUBJECTINITIALSAREMANDATORY";
                strarrResourceId[18] = "RES_MSG_ENTERVALIDSITEIDSEELISTOFSITES";
                strarrResourceId[19] = "RES_MSG_ENTERVALIDDATEINFORMAT";
                strarrResourceId[20] = "RES_MSG_DATACANNOTBELATERTHANTODAY";
                strarrResourceId[21] = "RES_MSG_ALLSITECLOSED";
                strarrResourceId[22] = "RES_MSG_SCREENINGIDCANNOTBEEMPTY";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                if (ViewState["SubjectVal"].ToString().ToLower() == "subject")
                {
                    ViewState["Subject"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    ViewState["Subject"] = ViewState["SubjectVal"].ToString();
                }
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + ViewState["Subject"].ToString();
                lblLegend.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + ViewState["Subject"].ToString();
                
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
                string strDate = dtblResources.Rows[19]["RESOURCEVALUE"].ToString() +","+ hinhScreeningDateFormat.Value;
                hinhErrMsg.Value = dtblResources.Rows[16]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[17]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + strDate + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_ALLSITECLOSED"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                hinhScreeningIDErrMsg.Value = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();    
                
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
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            string lstrRedirectPath = string.Empty;
           
            bool blnCreate = CreateSubjects();
            if(blnCreate == true)
            {
                lstrRedirectPath = string.Empty;
                lstrRedirectPath="~/CRF/CRFDetails.aspx";
                if (hinhSiteType.Value == "E")
                    Server.Transfer(lstrRedirectPath);
                else
                {
                    lstrRedirectPath = string.Empty;
                    lstrRedirectPath = "../Subjects/TrackList.aspx?PageSelected=Track&OPENHEADER=YES&VISITNAME=&VISITID=&TRACKCRFOBJECTID=" + hinhCRFObjectID.Value;
                    Server.Transfer(lstrRedirectPath);
                }
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        private bool CreateSubjects()
        {
            string strSiteID = string.Empty;
            string strSiteIdentifier =string.Empty;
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

                string strInitails = txtFirstInitial.Text.ToUpper() + txtMiddleInitial.Text.ToUpper() + txtLastInitial.Text.ToUpper();
                Common objCommon = new Common();
                string strVal = string.Empty;
                objCommon.GetInfoFromConfigFile(strTrialName, ref strVal);
                string[] strarrValue = strVal.Split('&');
                string strAllowUserToChangeSubjectId = strarrValue[0];
                Subject objSubject = new Subject();
                if (strAllowUserToChangeSubjectId.ToUpper() == "YES")
                {
                    if (hinhScreeningID.Value.Trim() != txtScreeningID.Text.Trim())
                    {
                        hinhScreeningID.Value = txtScreeningID.Text.Trim();
                    }

                }
                objSubject.CreateSubject(strTrialName, strLoginID, strLanguage, hinhScreeningID.Value, hinhScreeningDate.Value, strInitails, strSiteID, hinhCRFObjectID.Value, "", strSiteIdentifier, strFromPage, null, null, ref strError);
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
        private void NavigateToList()
        {
            Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
        }

        #region Get the Trial Details
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialDetails
        Description   : Method is used to get the trial details
        Author        : Prakash Natarajan
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetTrialDetails()
        {
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                DataTable dtblTrialDetails = objCTAdmin.GetTrialDetails(strTrialName);
                if (dtblTrialDetails.Rows.Count > 0)
                    Session["PATIENTCOUNT"] = Convert.ToString(dtblTrialDetails.Rows[0]["PlannedNoPatients"]);
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(strTrialName, exTrialID);
            }

        }
        #endregion

        public void CreateSubjectRestriction()
        {
            if (Convert.ToString(Session["PATIENTCOUNT"]) != string.Empty && Convert.ToString(Session["TOTALNOOFSUBJECTS"]) != string.Empty)
            {
                if (Convert.ToInt32(Session["PATIENTCOUNT"]) > 0)
                {
                    if (Convert.ToInt32(Session["PATIENTCOUNT"]) <= Convert.ToInt32(Session["TOTALNOOFSUBJECTS"]))
                    {                      
                        Response.Redirect("SubjectList.aspx?PageSelected=SubjectList&ErrCode=1", false);
                        System.Web.HttpContext.Current.ApplicationInstance.CompleteRequest();
                    }
                }
            }
        }
    }
}