/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : SiteList.aspx.cs
Type : Site Interface 
Description : This page is used to display the sites
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 28-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription
0.01        12-Aug-2013     SaranyaDevi.G   CodeReview comments Fixed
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
//using Sites.gyaansolLMS;

namespace Acceliant.Sites
{
    public partial class CreateUpdateSite : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;
        string stralertmsg = string.Empty;
        string stralertmsgoptional = string.Empty;
        string strMode = string.Empty;
        string strSiteID = string.Empty;
        string strSavePermission = string.Empty;
        string strDeletePermission = string.Empty;
        Site objSite = new Site();
        public string strSiteList = string.Empty;
        public string strCreateList = string.Empty;
        public string strSiteConfig = string.Empty;
        public string strViewSitePermission = string.Empty;
        public string strSiteListMaster = string.Empty;
        public string strClientID = string.Empty;
        string strSiteType = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {
                rbEDC.Checked = true;
                Localization();
            }
            if (strMode == "E") // "E" - Edit Mode
            {
                cmdCreate.Visible = false;
                if (strSavePermission == "1")
                    cmdSave.Visible = true;
                else
                    cmdSave.Visible = false;
                if (!IsPostBack)
                    GetSiteInfo();
            }
            else
                cmdSave.Visible = false;
            CTAdmin objCTAdmin = new CTAdmin();
            string lstrPaperType = objCTAdmin.GetTrialType(strTrialName);
            if (lstrPaperType.ToUpper() == "NO")
            {
                rbPaper.Checked = false;
                rbPaper.Enabled = false;
            }
            if (strMode != string.Empty)
            {
                strSiteType = "E";
                if (rbPaper.Checked == true)
                {
                    rbEDC.Checked = false;
                    strSiteType = "P";
                }
                           
               // cboStatus.Attributes.Add("onchange", "javascript:ValidateStatusChange('" + cboStatus.SelectedValue + "','" + cboStatus.ClientID + "','" + Convert.ToString(ViewState["ActiveToEnrollMent"]) + "','" + Convert.ToString(ViewState["EnrollMentToActive"]) + "','" + Convert.ToString(ViewState["ToSiteClosed"]) + "','" + IsOpenQueryExist + "','" + Convert.ToString(ViewState["RES_MSG_OPENQUERYFORSITE"]) + "')");
            }
            if (Convert.ToString(Request["FromPage"]) == "ADMIN")
            {
                strSiteListMaster = "1";
                strCreateList = "1";
            }
            else
            {
                Query objQuery = new Query();
                bool IsOpenQueryExist = objQuery.IsOpenQueryExistForSite(strTrialName, strSiteID, strSiteType);
                strSiteList = "1";
                strSiteConfig = "1";

            }
        }
        private void Initialize()
        {            
            try
            {     
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                strMode = Convert.ToString(ViewState["Mode"]);
                if (Request.QueryString["SiteID"] != null)
                    ViewState["SiteID"] = Request.QueryString["SiteID"].ToString();
                strSiteID = Convert.ToString(ViewState["SiteID"]);
                //ControlVisibility(false);
                if (Convert.ToString(ViewState["SavePermission"]) == string.Empty || Convert.ToString(ViewState["DeletePermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strSavePermission = ViewState["SavePermission"].ToString();
                    strDeletePermission = ViewState["DeletePermission"].ToString();
                }

                this.txtsiteidentifier.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtsiteidentifier.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtsitename.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txttrialexp.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtAddress1.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtAddress2.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtCity.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtState.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtCountry.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtZipCode.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtFax.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtWork.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtOther.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtFName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtTitle.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtEmail.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtcpmobile.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtCPFax.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtCPWork.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtcpother.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            try
            {
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3001,3002"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strSavePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strDeletePermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        ViewState["SavePermission"] = strSavePermission;
                        ViewState["DeletePermission"] = strDeletePermission;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
        }
        public void Localization()
        {            
            try
            {               
                string[] lstrarrResourceIDs = { "RES_LBL_CREATESITE", "RES_LBL_REQFIELDSMARKEDWITHASTERIK", "RES_LBL_SITEDETAILS", "RES_LBL_RPTINVESTIGATORNAME",
                                                 "RES_LBL_RPTSITEIDENTIFIER", "RES_LBL_SITENAME", "RES_LBL_TRIALPROPERTY", "RES_LBL_EXPERIENCE", "RES_LBL_ADDRESSDETAILS", 
                                                 "RES_LBL_ADDRESS1", "RES_LBL_ADDRESS2", "RES_LBL_CITY", "RES_LBL_STATEPROVINCE", "RES_LBL_COUNTRY", "RES_LBL_ZIPCODE", 
                                                 "RES_LBL_WORK", "RES_LBL_FAX", "RES_LBL_OTHER", "RES_LBL_CONTACTPERSONDETAILS", "RES_LBL_FIRSTNAME", "RES_LBL_LASTNAME",
                                                 "RES_LBL_TITLESUFFIX", "RES_LBL_EMAIL", "RES_LBL_MOBILE", "RES_LBL_ASSIGNOPTIONALSECTION", "RES_LBL_SELECTALL", 
                                                 "RES_LBL_SELETOPTIONALSECTIONS", "RES_LBL_CLEAR", "RES_LBL_REMOVESECTIONSCOLON", "RES_LBL_CLICKONTHECLEARBUTTON", 
                                                 "RES_LBL_CREATE", "RES_LBL_CANCEL", "RES_MSG_ENTRYEXCEEDLENGTH", "RES_LNK_ALL", "RES_LBL_SAVE", "RES_LBL_ACTIVE", 
                                                 "RES_LBL_ENROLLMENTCLOSED", "RES_LBL_SITECLOSED", "RES_LBL_DELETE", "RES_LBL_STATUS", "RES_MSG_SUMMARYHEADING", 
                                                 "RES_LBL_PHONENO", "RES_LBL_EXAMPLEMDPHDETC", "RES_LBL_PHONENOEXAMPLE", "RES_MSG_CLOSEENROLLMENTCONFIRMATION", 
                                                 "RES_MSG_CHANGESITETOACTIVESTATUS", "RES_MSG_CLOSESITECONFIRMATION", "RES_MSG_OPENQUERYFORSITE" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceIDs))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        if (strMode == "")                      
                            lblTitle.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();                      
                        lblMandatory.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        lblSiteDetails.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        lblSiteID.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        lblSiteName.Text = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        lblTrialType.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                        lblTrialExp.Text = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        lblAddressDetails.Text = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                        lblAddress1.Text = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                        lblAddress2.Text = ldtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                        lblCity.Text = ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                        lblState.Text = ldtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                        lblCountry.Text = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                        lblZipCode.Text = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                        lblWork.Text = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                        lblFax.Text = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                        lblOther.Text = ldtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                        lblcpdetails.Text = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                        lblFirstName.Text = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                        lblLastName.Text = ldtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                        lblcpTitle.Text = ldtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                        lblEmail.Text = ldtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                        lblcpwork.Text = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                        lblcpfax.Text = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                        lblcpmobile.Text = ldtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                        lblcpother.Text = ldtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                        cmdCreate.Text = ldtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                        cmdCancel.Text = ldtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                        stralertmsg = ldtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                        stralertmsgoptional = ldtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                        cmdSave.Text = ldtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                        vsumGroups.HeaderText = ldtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                        lblPhoneNo.Text = ldtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                        lblCPPhoneNo.Text = ldtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_OPENQUERYFORSITE"] = ldtblResources.Rows[47]["RESOURCEVALUE"].ToString();
                    }
                }
              
                #region "AlertMessages"
                string[] lstrarrAlertResourceIDs = new string[36];
                lstrarrAlertResourceIDs[0] = "RES_MSG_INVNAMEEMPTY";
                lstrarrAlertResourceIDs[1] = "RES_MSG_INVNAMESPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[2] = "RES_MSG_SITEIDCANNOTBEEMPTY";
                lstrarrAlertResourceIDs[3] = "RES_MSG_SITEIDINVALIDCHARS";
                lstrarrAlertResourceIDs[4] = "RES_MSG_SITENAMESPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[5] = "RES_MSG_TRIALEXPEXCEEDS";
                lstrarrAlertResourceIDs[6] = "RES_MSG_TRIALEXPSPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[7] = "RES_MSG_ADDRESS1";
                lstrarrAlertResourceIDs[8] = "RES_MSG_ADDRESS1SPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[9] = "RES_MSG_ADDRESS2SPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[10] = "RES_MSG_CITYEMPTY";
                lstrarrAlertResourceIDs[11] = "RES_MSG_CITYSPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[12] = "RES_MSG_STATEEMPTY";
                lstrarrAlertResourceIDs[13] = "RES_MSG_STATESPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[14] = "RES_MSG_COUNTRYEMPTY";
                lstrarrAlertResourceIDs[15] = "RES_MSG_COUNTRYSPECIALCHARSNUMBERS";
                lstrarrAlertResourceIDs[16] = "RES_MSG_ZIPEMPTY";
                lstrarrAlertResourceIDs[17] = "RES_MSG_ZIPSPECIALCHARS";
                lstrarrAlertResourceIDs[18] = "RES_MSG_WORKEMPTY";
                lstrarrAlertResourceIDs[19] = "RES_MSG_WORKPHNOSPECIALCHARS";
                lstrarrAlertResourceIDs[20] = "RES_MSG_FAXEEMPTY";
                lstrarrAlertResourceIDs[21] = "RES_MSG_FAXNOSPECIALCHARS";
                lstrarrAlertResourceIDs[22] = "RES_MSG_OTHERNO";
                lstrarrAlertResourceIDs[23] = "RES_MSG_FIRSTNAMENOSPECIALCHARS";
                lstrarrAlertResourceIDs[24] = "RES_MSG_LASTNAMENOSPECIALCHARS";
                lstrarrAlertResourceIDs[25] = "RES_MSG_TITLENOSPECIALCHARS";
                lstrarrAlertResourceIDs[26] = "RES_MSG_MOBILEONLYNUMBERS";
                lstrarrAlertResourceIDs[27] = "RES_MSG_EMAILSTARTINGCHAR";
                lstrarrAlertResourceIDs[28] = "RES_MSG_ENTERAVALIDEMAIL";
                lstrarrAlertResourceIDs[29] = "RES_MSG_SITEIDDUPLICATE";
                lstrarrAlertResourceIDs[30] = "RES_LBLSITECOLON";
                lstrarrAlertResourceIDs[31] = "RES_MSG_CANNOTDELSITEASSOCIATEDWITHGRPS";
                lstrarrAlertResourceIDs[32] = "RES_MSG_CANNOTDELSITECONTAININGDOCS";
                lstrarrAlertResourceIDs[33] = "RES_MSG_CANNOTDELSITEASSIGNEDUSERS";
                lstrarrAlertResourceIDs[34] = "RES_LBL_OPEN";
                lstrarrAlertResourceIDs[35] = "RES_LBL_SITECLOSED";
                using (DataTable ldtblAlertResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrAlertResourceIDs))
                {
                    if (ldtblAlertResources != null && ldtblAlertResources.Rows.Count > 0)
                    {
                        hinhSiteIdrerrmsg.Value = ldtblAlertResources.Rows[2]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[3]["RESOURCEVALUE"].ToString();
                        hinhSiteNameerrmsg.Value = ldtblAlertResources.Rows[4]["RESOURCEVALUE"].ToString();
                        hinhtrialexperrmsg.Value = ldtblAlertResources.Rows[5]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[6]["RESOURCEVALUE"].ToString();
                        hinhaddress1errmsg.Value = ldtblAlertResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[8]["RESOURCEVALUE"].ToString();
                        hinhaddress2errmsg.Value = ldtblAlertResources.Rows[9]["RESOURCEVALUE"].ToString();
                        hinhcityerrmsg.Value = ldtblAlertResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[11]["RESOURCEVALUE"].ToString();
                        hinhstateerrmsg.Value = ldtblAlertResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[13]["RESOURCEVALUE"].ToString();
                        hinhcountryerrmsg.Value = ldtblAlertResources.Rows[14]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[15]["RESOURCEVALUE"].ToString();
                        hinhzipcodeerrmsg.Value = ldtblAlertResources.Rows[16]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[17]["RESOURCEVALUE"].ToString();
                        hinhWorkerrmsg.Value = ldtblAlertResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[19]["RESOURCEVALUE"].ToString();
                        hinhFaxerrmsg.Value = ldtblAlertResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[21]["RESOURCEVALUE"].ToString();
                        hinhOthererrmsg.Value = ldtblAlertResources.Rows[22]["RESOURCEVALUE"].ToString();
                        hinhFirstNameerrmsg.Value = ldtblAlertResources.Rows[23]["RESOURCEVALUE"].ToString();
                        hinhLastNameerrmsg.Value = ldtblAlertResources.Rows[24]["RESOURCEVALUE"].ToString();
                        hinhTitleErrMsg.Value = ldtblAlertResources.Rows[25]["RESOURCEVALUE"].ToString();
                        hinhMobileErrMsg.Value = ldtblAlertResources.Rows[26]["RESOURCEVALUE"].ToString();
                        hinhWorkPhoneErrMsg.Value = ldtblAlertResources.Rows[19]["RESOURCEVALUE"].ToString();
                        hinhCPFaxErrMsg.Value = ldtblAlertResources.Rows[21]["RESOURCEVALUE"].ToString();
                        hinhCPOtherErrMsg.Value = ldtblAlertResources.Rows[22]["RESOURCEVALUE"].ToString();
                        hinhEMailErrMsg.Value = ldtblAlertResources.Rows[27]["RESOURCEVALUE"].ToString() + "|" + ldtblAlertResources.Rows[28]["RESOURCEVALUE"].ToString();
                        ViewState["SitesDuplicate"] = ldtblAlertResources.Rows[29]["RESOURCEVALUE"].ToString();
                        ViewState["SitesColon"] = ldtblAlertResources.Rows[30]["RESOURCEVALUE"].ToString();
                        ViewState["CannotDelWithGroups"] = ldtblAlertResources.Rows[31]["RESOURCEVALUE"].ToString();
                        ViewState["CannotDelWithDocs"] = ldtblAlertResources.Rows[32]["RESOURCEVALUE"].ToString();
                        ViewState["CannotDelWithUsers"] = ldtblAlertResources.Rows[33]["RESOURCEVALUE"].ToString();
                    }
                }
                #endregion "AlertMessages"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }            
        }

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool lblnCreate = CreateNewSite();
            if (lblnCreate == true)
            {
                if (Convert.ToString(Session["LMSActive"]) == "YES")
                {
                    objSite.UpdateSiteLMS(Convert.ToString(Session["LMSActive"]), Convert.ToString(Session["LMSWEBSERVICEURL"]), txtsiteidentifier.Text, txtsitename.Text);
                }
                NavigateToListPage();
            }
        }
        private bool CreateNewSite()
        {
            bool lblnResult = true;
            string lstrSiteType = string.Empty;
            string lstrSiteStatus = string.Empty;
            string lstrCreateSiteMessage = string.Empty;
            Site objNewSite = new Site();

            try
            {
                //"E" - EDC, "P" - Paper
                if (rbEDC.Checked == true)
                {
                    rbPaper.Checked = false;
                    lstrSiteType = "E";
                }
                if (rbPaper.Checked == true)
                {
                    rbEDC.Checked = false;
                    lstrSiteType = "P";
                }
                lstrSiteStatus = "O"; //First Time Status will be Open

                lblnResult = objNewSite.CreateNewSite(strLoginID, strClientID, lstrSiteType, "",
                                         txtsitename.Text, txtsiteidentifier.Text, txttrialexp.Text, txtAddress1.Text, txtAddress2.Text, txtCity.Text,
                                         txtState.Text, txtCountry.Text, txtZipCode.Text, txtWork.Text, txtFax.Text, txtOther.Text,
                                         txtFName.Text, txtLName.Text, txtTitle.Text, txtEmail.Text, txtCPWork.Text, txtCPFax.Text, txtcpmobile.Text, 
                                         txtcpother.Text, hinhOptionalSections.Value,strLanguage, ref lstrCreateSiteMessage);
                if (lblnResult == false)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = lstrCreateSiteMessage;
                }

            }
            catch (Exception Excreatesite)
            {
                lblnResult = false;
                AccLogHandler.LogException(strClientID, Excreatesite);
            }
            return lblnResult;
        }
        private void GetSiteInfo()
        {
            DataTable ldtblSites = null;
            string lstrSiteType = string.Empty;
            string lstrOptionalSectionText = string.Empty;
            string lstrOptionalSectionValue = string.Empty;
            try
            {
                txtsiteidentifier.Enabled = false;
                Site objSiteList = new Site();
               // ldtblSites = new DataTable();
                hinhMode.Value = strMode;
                ldtblSites = objSiteList.GetSiteInformation(strSiteID);
                lblTitle.Text = ViewState["SitesColon"].ToString() + " " + ldtblSites.Rows[0]["SITEIDENTIFIER"].ToString();
                strSiteID = ldtblSites.Rows[0]["SITEID"].ToString();
                hinhSiteID.Value = ldtblSites.Rows[0]["SITEID"].ToString();
                txtsiteidentifier.Text = ldtblSites.Rows[0]["SITEIDENTIFIER"].ToString();
                hinhOldSiteIdentifier.Value = ldtblSites.Rows[0]["SITEIDENTIFIER"].ToString();
                txtsitename.Text = ldtblSites.Rows[0]["SITENAME"].ToString();
                txttrialexp.Text = ldtblSites.Rows[0]["SITETRIALEXP"].ToString();
                txtFName.Text = ldtblSites.Rows[0]["CPFIRSTNAME"].ToString();
                txtLName.Text = ldtblSites.Rows[0]["CPLASTNAME"].ToString();
                txtTitle.Text = ldtblSites.Rows[0]["CPTITLE"].ToString();
                txtEmail.Text = ldtblSites.Rows[0]["CPEMAIL"].ToString();
                txtCPWork.Text = ldtblSites.Rows[0]["CPWORKPHONE"].ToString();
                txtCPFax.Text = ldtblSites.Rows[0]["CPFAXNO"].ToString();
                txtcpmobile.Text = ldtblSites.Rows[0]["CPMOBILE"].ToString();
                txtcpother.Text = ldtblSites.Rows[0]["CPOTHERPHONE"].ToString();
                txtState.Text = ldtblSites.Rows[0]["SITESTATE"].ToString();
                txtCountry.Text = ldtblSites.Rows[0]["SITECOUNTRY"].ToString();
                txtCity.Text = ldtblSites.Rows[0]["SITECITY"].ToString();
                txtZipCode.Text = ldtblSites.Rows[0]["SITEZIPCODE"].ToString();
                txtWork.Text = ldtblSites.Rows[0]["SITEPHONE"].ToString();
                txtFax.Text = ldtblSites.Rows[0]["SITEFAXNO"].ToString();
                txtOther.Text = ldtblSites.Rows[0]["SITEOTHERPHONE"].ToString();
                txtAddress1.Text = ldtblSites.Rows[0]["SITEADDRESS1"].ToString();
                txtAddress2.Text = ldtblSites.Rows[0]["SITEADDRESS2"].ToString();
                lstrSiteType = ldtblSites.Rows[0]["SITETYPE"].ToString();
                if (lstrSiteType == "E")
                {
                    rbEDC.Checked = true;
                    rbEDC.Enabled = false;
                    rbPaper.Enabled = false;
                }
                else
                {
                    rbPaper.Checked = true;
                    rbPaper.Enabled = false;
                    rbEDC.Enabled = false;
                }
            }
            catch (Exception ExGetSiteInfo)
            {
               AccLogHandler.LogException(strTrialName, ExGetSiteInfo);
            }          
        }
        protected void cmdSave_Click(object sender, EventArgs e)
        {
            bool lblnSave = UpdateSite();
            if (lblnSave == true)
            {
                if (Convert.ToString(Session["LMSActive"]) == "YES")
                {
                    objSite.UpdateSiteLMS(Convert.ToString(Session["LMSActive"]), Convert.ToString(Session["LMSWEBSERVICEURL"]), txtsiteidentifier.Text, txtsitename.Text);
                }
                NavigateToListPage();
            }

        }
        private bool UpdateSite()
        {
            string lstrSiteID = string.Empty;
            string lstrStatus = string.Empty;
            string lstrSiteType = string.Empty;
            bool lblnResult = true;
            Site objUpdateSite = new Site();
            string lstrUpdateSiteMessage = string.Empty;
            try
            {
                lstrSiteID = hinhSiteID.Value;
                //"E" - EDC, "P" - Paper
                if (rbEDC.Checked == true)
                {
                    rbPaper.Checked = false;
                    lstrSiteType = "E";
                }
                if (rbPaper.Checked == true)
                {
                    rbEDC.Checked = false;
                    lstrSiteType = "P";
                }
                lstrStatus = "O";
                lblnResult = objUpdateSite.UpdateSite(lstrSiteID, strClientID, lstrStatus, txtsitename.Text, txtsiteidentifier.Text, txttrialexp.Text, txtAddress1.Text, txtAddress2.Text, txtCity.Text,
                                        txtState.Text, txtCountry.Text, txtZipCode.Text, txtWork.Text, txtFax.Text, txtOther.Text,
                                        txtFName.Text, txtLName.Text, txtTitle.Text, txtEmail.Text, txtCPWork.Text, txtCPFax.Text,
                                        txtcpmobile.Text, txtcpother.Text, hinhOptionalSections.Value, lstrSiteType,strLanguage, ref lstrUpdateSiteMessage);
                if (lblnResult == false)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = lstrUpdateSiteMessage;
                }
            }
            catch (Exception ExUpdateSite)
            {
                lblnResult = false;
                AccLogHandler.LogException(strClientID, ExUpdateSite);
            }
            return lblnResult;
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();
        }
        protected void NavigateToListPage()
        {
            Server.Transfer("SiteList.aspx?PageSelected=Sites&FromPage=ADMIN");
        }
    }
}