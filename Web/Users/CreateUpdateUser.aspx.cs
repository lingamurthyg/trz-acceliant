/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : CreateUpdateUser.aspx.cs
Type : User Interface 
Description : This class is used to create a user and update the existing user
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 28-Aug-2012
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using System.Xml;
namespace Acceliant.Users
{
    public partial class CreateUpdateUser : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        public string strAllLocalized = string.Empty;
        string strUploadPath = string.Empty;
        string strBasePath = string.Empty;
        string strImage = string.Empty;
        public string strMode = string.Empty;
        string strUserId = string.Empty;
        string strPhotoNameWithPath = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strLMS = string.Empty;
        string strWebServiceURL = string.Empty;
        string strDisp = string.Empty;
        string strCreateUpdatePermission = string.Empty;
        string strDeletePermission = string.Empty;
        int intSitesCount = 0;
        int intSelectedSitesCount = 0;
        bool blnPassStatus = false;
        string strTrialAccessIds = string.Empty;
        string strTrialAccessNames = string.Empty;
        string lstrTrialName = string.Empty;
        string lstrTrialNameValue = string.Empty;
        public string strSiteAllocationPermission = string.Empty;
        public string strTrialAllocationPermission = string.Empty;
        public string strClientID = string.Empty;
        public StringBuilder strMsgBody=null;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                Localization();
                GetDataFromConfig();
                if (!IsPostBack)
                {
                    pnlSubject.Attributes.Add("style", "display:none");
                    GetSiteAccess();
                    GetRoleList();
                    GetTrialSiteCount();
                    if (strMode != string.Empty)
                        GetUserInfo();
                }
                strAllLocalized = ViewState["All"].ToString();
                #region "Page Permissions"
                if (strCreateUpdatePermission == "1")
                {
                    if (strMode == string.Empty)
                        cmdCreate.Visible = true;
                    else
                        cmdUpdate.Visible = true;
                }
                else
                {
                    if (strMode == string.Empty)
                        cmdCreate.Visible = false;
                    else
                        cmdUpdate.Visible = false;
                }
                if (Convert.ToString(ViewState["DeletedUser"]) == "1")
                    cmdUpdate.Visible = false;
                #endregion "Page Permissions"

                //radReset.Visible = false;
                lblMsgStatus.Visible = false;
                if (strMode != string.Empty)
                {
                    ViewState["RES_MSG_USERACTIVATIONCONFIRMATION"] = Convert.ToString(ViewState["RES_MSG_USERACTIVATIONCONFIRMATION"]).Replace("%%1%%", txtFirstName.Text.Trim());
                    cboStatus.Attributes.Add("onchange", "javascript:ValidateStatusChange('" + cboStatus.ClientID + "','" + Convert.ToString(ViewState["RES_MSG_USERACTIVATIONCONFIRMATION"]) + "','" + Convert.ToString(ViewState["RES_MSG_SUSPENDUSERCONFIRMATION"]) + "','" + Convert.ToString(ViewState["RES_MSG_DELETEUSERCONFIRMATION"]) + "','" + Convert.ToString(ViewState["ExistingStatus"]) + "')");
                }

            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
            finally
            {
            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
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
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3301,3302,3706,3707"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strCreateUpdatePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strDeletePermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        strSiteAllocationPermission = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        strTrialAllocationPermission = ldtblRole.Rows[3]["PERMISSION"].ToString();

                        ViewState["CreatePermission"] = strCreateUpdatePermission;
                        ViewState["DeletePermission"] = strDeletePermission;
                        ViewState["SiteAllocationPermission"] = strSiteAllocationPermission;
                        ViewState["TrialAllocationPermission"] = strTrialAllocationPermission;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLMS = Convert.ToString(Session["LMSActive"]).ToUpper();
                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                strMode = Convert.ToString(ViewState["Mode"]);
                if (Request.QueryString["UserId"] != null)
                    ViewState["UserId"] = Request.QueryString["UserId"].ToString();
                strUserId = Convert.ToString(ViewState["UserId"]);
                strClientID = Convert.ToString(Session["ClientID"]);
                cmdCreate.Visible = true;
                cmdExcludeSite.Enabled = false;
                cmdExcludeReset.Enabled = false;
                if (strMode != string.Empty)
                {
                    strDisp = string.Empty;
                    ControlVisibility(true);
                    txtLoginId.ReadOnly = true;
                    cmdCreate.Visible = false;
                    pnlPasswordMsg.Visible = true;
                    pnlConfirmPasswordMsg.Visible = true;
                    pnlStatus.Visible = true;
                    lblLoginIdMandatory.Visible = false;
                    lblPasswordMandatory.Visible = false;
                    lblConfirmPasswordMandatory.Visible = false;
                    pnlDeleteMsg.Visible = true;
                    lblDeleteMsg.Visible = true;
                    pnlUserPhoto.Visible = true;
                }
                else
                {
                    strDisp = "none";
                    ControlVisibility(false);
                    imgPicture.Visible = false;
                    radLMSNo.Checked = true;
                    vcstLoginId.Visible = true;
                    vcstPassword.Visible = true;
                    lblLoginIdMandatory.Visible = true;
                    lblPasswordMandatory.Visible = true;
                    lblConfirmPasswordMandatory.Visible = true;
                    pnlPasswordMsg.Style["display"] = "none";
                    pnlConfirmPasswordMsg.Style["display"] = "none";
                    pnlStatus.Style["display"] = "none";
                    pnlDeleteMsg.Style["display"] = "none";
                    pnlUserPhoto.Style["display"] = "none";
                }
                if (strLMS == string.Empty || strLMS == "NO")
                    pnlLMS.Style["display"] = "none";
                else
                    pnlLMS.Visible = false;
                if (Convert.ToString(ViewState["CreatePermission"]) == string.Empty || Convert.ToString(ViewState["DeletePermission"]) == string.Empty
                    || Convert.ToString(ViewState["SiteAllocationPermission"]) == string.Empty || Convert.ToString(ViewState["TrialAllocationPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strCreateUpdatePermission = ViewState["CreatePermission"].ToString();
                    strDeletePermission = ViewState["DeletePermission"].ToString();
                    strSiteAllocationPermission = Convert.ToString(ViewState["SiteAllocationPermission"]);
                    strTrialAllocationPermission = Convert.ToString(ViewState["TrialAllocationPermission"]);
                }

                #region "Javascript Assingment"
                txtSelectedSites.Attributes.Add("onfocus", "this.blur();");
                txtSelectedSites.Attributes.Add("onkeyup", "this.blur();");
                txtSelectedSites.Attributes.Add("onmouseup", "this.blur();");

                txtSelectedSites.Attributes.Add("onblur", "javascript:return CheckExcludeSites('" + txtSelectedSites.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "');");
                cmdExcludeReset.Attributes.Add("onclick", "javascript:return ExcludeSiteReset('" + txtSelectedSites.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "');");
                cmdExcludeSite.Attributes.Add("onclick", "javascript:return SelectExcludeSites('" + txtSelectedSites.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "');");
                //cboRole.Attributes.Add("onchange", "javascript:return CheckSubjects('" + pnlSubject.ClientID + "','" + cboRole.ClientID + "','" + txtSelectedSites.ClientID + "','" + hinhSelectedSiteIDs.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + txtSelectSubjects.ClientID + "','" + hinhSelectSubjectIDs.ClientID + "','" + radSelectAll.ClientID + "','" + radSelectSites.ClientID + "','" + radSelectGroups.ClientID + "','" + radReset.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "','" + hinhAssignSiteType.ClientID + "');");
                //radSelectAll.Attributes.Add("onclick", "javascript:return SetSelectAll('" + txtSelectedSites.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "','" + radSelectAll.ClientID + "','" + radSelectSites.ClientID + "','" + radSelectGroups.ClientID + "','" + radReset.ClientID + "');");
                //radSelectSites.Attributes.Add("onclick", "javascript:return SetExcludeSitesStatus('SITE','" + txtSelectedSites.ClientID + "','" + hinhSelectedSiteIDs.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "','" + radSelectAll.ClientID + "','" + radSelectSites.ClientID + "','" + radSelectGroups.ClientID + "','" + radReset.ClientID + "');");
                //radSelectGroups.Attributes.Add("onclick", "javascript:return SetSelectGroup('GROUP','" + txtSelectedSites.ClientID + "','" + hinhSelectedSiteIDs.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "','" + radSelectAll.ClientID + "','" + radSelectSites.ClientID + "','" + radSelectGroups.ClientID + "','" + radReset.ClientID + "');");
                //radReset.Attributes.Add("onclick", "javascript:return SiteReset('" + txtSelectedSites.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "','" + radSelectAll.ClientID + "','" + radSelectSites.ClientID + "','" + radSelectGroups.ClientID + "','" + radReset.ClientID + "');");
                cboRole.Attributes.Add("onchange", "javascript:return CheckSubjects('" + pnlSubject.ClientID + "','" + cboRole.ClientID + "','" + txtSelectedSites.ClientID + "','" + hinhSelectedSiteIDs.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + txtSelectSubjects.ClientID + "','" + hinhSelectSubjectIDs.ClientID + "','" + cmdSelectAll.ClientID + "','" + cmdSelectSites.ClientID + "','" + cmdSelectGroups.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "','" + hinhAssignSiteType.ClientID + "');");
                cmdSelectAll.Attributes.Add("onclick", "javascript:return SetSelectAll('" + txtSelectedSites.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "');");
                cmdSelectSites.Attributes.Add("onclick", "javascript:return SetExcludeSitesStatus('SITE','" + txtSelectedSites.ClientID + "','" + hinhSelectedSiteIDs.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "');");
                cmdSelectGroups.Attributes.Add("onclick", "javascript:return SetSelectGroup('GROUP','" + txtSelectedSites.ClientID + "','" + hinhSelectedSiteIDs.ClientID + "','" + hinhAssignSiteType.ClientID + "','" + txtExcludeSites.ClientID + "','" + hinhExcludeSiteIDs.ClientID + "','" + cmdExcludeSite.ClientID + "','" + cmdExcludeReset.ClientID + "');");
                string lstrPswdControls = lblPasswordMandatory.ClientID + '|' + lblPassword.ClientID+'|' + txtLoginPasword.ClientID;
                string lstrConfirmPswdControls = lblConfirmPasswordMandatory.ClientID + '|' + lblConfirmPassword.ClientID + '|' + txtConfirmPassword.ClientID;
                imbADUserList.Attributes.Add("onclick", "javascript:return openADUserListWindow('" + txtFirstName.ClientID + "','" + txtLastName.ClientID + "','" + txtLoginId.ClientID + "','" + txtEMail.ClientID + "','" + txtWorkPhone.ClientID + "','" + txtFax.ClientID + "','" + lstrPswdControls + "','" + lstrConfirmPswdControls + "','" + hinhUserType.ClientID + "');");
                cmdSelectSubjects.Attributes.Add("onclick", "javascript:return AssignSubjects('" + txtSelectSubjects.ClientID + "','" + hinhSelectSubjectIDs.ClientID + "');");
                txtSelectSubjects.Attributes.Add("readonly", "readonly");
                cmdSelectTrials.Attributes.Add("onclick", "javascript:return SetSelectTrials('" + txtSelectedTrials.ClientID + "','" + hinhSelectedTrialIDs.ClientID + "');");
                #region "ValidationSummaryOnSubmit"
                this.txtFirstName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLastName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtTitle.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.fuPicture.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtEMail.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtWorkPhone.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtFax.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtOtherPhone.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.cboRole.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtSelectedSites.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLoginId.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLoginPasword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtConfirmPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                #endregion "ValidationSummaryOnSubmit"


                if (strTrialAllocationPermission != "1")
                    cmdSelectTrials.Enabled = false;
                if (strSiteAllocationPermission != "1")
                    cmdSelectSites.Enabled = false;
                cmdSelectAll.Enabled = false;
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            Common objCommon = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                if (!IsPostBack)
                {
                    #region "TimeZoneInfo"
                    objCommon = new Common();
                    objCommon.FillTimeZoneInfo(strTrialName, strLanguage, ref cboTimeZone);
                    #endregion "TimeZoneInfo"
                    #region "Page Resources"
                    string[] strarrResourceId = new string[68];
                    strarrResourceId[0] = "RES_LBL_CREATEUSER";
                    strarrResourceId[1] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                    strarrResourceId[2] = "RES_LBL_USERDETAILS";
                    strarrResourceId[3] = "RES_LBL_FIRSTNAME";
                    strarrResourceId[4] = "RES_LBL_LASTNAME";
                    strarrResourceId[5] = "RES_LBL_TITTLESUFFIX";
                    strarrResourceId[6] = "RES_LBL_EXAMPLEMDPHDETC";
                    strarrResourceId[7] = "RES_LBL_PICTURE";
                    strarrResourceId[8] = "RES_LBL_EMAIL";
                    strarrResourceId[9] = "RES_LBL_PHONENO";
                    strarrResourceId[10] = "RES_LBL_WORK";
                    strarrResourceId[11] = "RES_LBL_FAX";
                    strarrResourceId[12] = "RES_LBL_MOBILE";
                    strarrResourceId[13] = "RES_LBL_CONFIGURATIONS";
                    strarrResourceId[14] = "RES_LBL_ASSIGNAROLE";
                    strarrResourceId[15] = "RES_LBL_ASSIGNSITEACCESS";
                    strarrResourceId[16] = "RES_LBL_INDICATESSITEGRP";
                    strarrResourceId[17] = "RES_LBL_SELECTALLSITES";
                    strarrResourceId[18] = "RES_LBL_SELECTALLTHESITES";
                    strarrResourceId[19] = "RES_LBL_SELECTSITES";
                    strarrResourceId[20] = "RES_LBL_SHOWSALLTHESITES";
                    strarrResourceId[21] = "RES_BTN_SELECTSITEGROUP";
                    strarrResourceId[22] = "RES_LBL_RESET";
                    strarrResourceId[23] = "RES_BTN_REMOVESITES";
                    strarrResourceId[24] = "RES_LBL_DELIDSINTHEABOVETEXTBOX";
                    strarrResourceId[25] = "RES_LBL_EXCLUDELISTOFSITES";
                    strarrResourceId[26] = "RES_LBL_SELECTSITES";
                    strarrResourceId[27] = "RES_LBL_SHOWSALLTHESITES";
                    strarrResourceId[28] = "RES_LBL_CANCEL";
                    strarrResourceId[29] = "RES_LBL_USERTIMEZONE";
                    strarrResourceId[30] = "RES_LBL_LMSSTATUS";
                    strarrResourceId[31] = "RES_CBO_LMS_TRAINED";
                    strarrResourceId[32] = "RES_CBO_LMS_NOTTRAINED";
                    strarrResourceId[33] = "RES_LBL_LOGINDETAILS";
                    strarrResourceId[34] = "RES_LBL_LOGINIDWITHSPACE";
                    strarrResourceId[35] = "RES_LBL_PASSWORDSMALL";
                    strarrResourceId[36] = "RES_LBL_CONFIRMPASSWORD";
                    strarrResourceId[37] = "RES_LBL_CREATE";
                    strarrResourceId[38] = "RES_LBL_USERSTATUS";
                    strarrResourceId[39] = "RES_LBL_CANNOTREACTIVATEDELETEDUSERS";
                    strarrResourceId[40] = "RES_LBL_ACTIVE";
                    strarrResourceId[41] = "RES_LBL_SUSPENDED";
                    strarrResourceId[42] = "RES_LBL_DELETED";
                    strarrResourceId[43] = "RES_BTN_SAVECHANGES";
                    strarrResourceId[44] = "RES_LBL_PRINT";
                    strarrResourceId[45] = "RES_LBL_ENTERONLYTOCHANGEPWD";
                    strarrResourceId[46] = "RES_LBL_USER";
                    strarrResourceId[47] = "RES_SELJBS_PAGE_HEADER";
                    strarrResourceId[48] = "RES_LBL_ASSIGNSUBJECTACCESS";
                    strarrResourceId[49] = "RES_LBL_ALL";
                    strarrResourceId[50] = "RES_MSG_CHANGESTOUSERSAVED";
                    strarrResourceId[51] = "RES_MSG_UNABLETOCREATEUSER";
                    strarrResourceId[52] = "RES_MSG_UNABLETOUPDATEUSER";
                    strarrResourceId[53] = "RES_AUDIT_FAILEDTOCREATEUSER";
                    strarrResourceId[54] = "RES_AUDIT_FAILEDTOMODIFYUSER";
                    strarrResourceId[55] = "RES_MSG_UNABLETOUPDATEUSER";
                    strarrResourceId[56] = "RES_MSG_USERACTIVATIONCONFIRMATION";
                    strarrResourceId[57] = "RES_MSG_SUSPENDUSERCONFIRMATION";
                    strarrResourceId[58] = "RES_MSG_DELETEUSERCONFIRMATION";
                    strarrResourceId[59] = "RES_LBL_ADDUSERAD";
                    strarrResourceId[60] = "RES_MSG_CHOOSEDIFFEMAILID";
                    strarrResourceId[61] = "RES_AUDIT_USERDETAILS";
                    strarrResourceId[62] = "RES_LBL_ASSIGNTRIALACCESS";
                    strarrResourceId[63] = "RES_LBL_SELECTALLTRIALS";
                    strarrResourceId[64] = "RES_LBL_SELECTTRIALS";
                    strarrResourceId[65] = "RES_LBL_EXCLUDELISTOFTRIALS";
                    strarrResourceId[66] = "RES_MSG_CANNOTASSIGNMORETHANONETRIAL";
                    strarrResourceId[67] = "RES_MSG_ACCUSRNAMEPSWD";

                    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                    strAllLocalized = dtblResources.Rows[49]["RESOURCEVALUE"].ToString().ToUpper();
                    ViewState["All"] = dtblResources.Rows[49]["RESOURCEVALUE"].ToString().ToUpper();
                    if (strMode == string.Empty)
                        lblCreateUserHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMsgMandatory.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblUserDetails.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblFirstName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblLastName.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblTitle.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblTitleExample.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    lblPicture.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lblImage.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lblEMail.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblPhoneNumber.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    lblWorkPhone.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    lblFax.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    lblMobileNo.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    lblLoginIDetails.Text = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                    lblLoginId.Text = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                    lblPassword.Text = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                    lblPasswordMsg.Text = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                    lblConfirmPassword.Text = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                    lblConfirmPasswordMsg.Text = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                    lblStatus.Text = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                    lblDeleteMsg.Text = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                    lblConfigurations.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    lblAssignRole.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    lblAssignSiteAccess.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    lblbIndicatesiteGroup.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    //radSelectAll.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    //radSelectSites.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    //radSelectGroups.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                    //radReset.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    cmdSelectAll.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    cmdSelectSites.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    cmdSelectGroups.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();

                    //lblRemoveMsg.Text = "<b>" + dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + "</b> " + dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    lblExcludeSites.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                    cmdExcludeSite.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    cmdExcludeReset.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    lblTimeZone.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                    lblLMSStatus.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                    cmdCreate.Text = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                    cmdUpdate.Text = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                    cmdPrint.Text = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                    lblAssignSubjectAccess.Text = dtblResources.Rows[48]["RESOURCEVALUE"].ToString();
                    cmdSelectSubjects.Text = dtblResources.Rows[47]["RESOURCEVALUE"].ToString();

                    imbADUserList.ImageUrl = "~/Images/aduser.png";
                    imbADUserList.AlternateText = dtblResources.Rows[59]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_CHOOSEDIFFEMAILID"] = dtblResources.Rows[60]["RESOURCEVALUE"].ToString();
                    ViewState["RES_AUDIT_USERDETAILS"] = dtblResources.Rows[61]["RESOURCEVALUE"].ToString();

                    cboStatus.Items.Clear();
                    cboStatus.Items.Add(new ListItem(dtblResources.Rows[40]["RESOURCEVALUE"].ToString(), "1"));
                    cboStatus.Items.Add(new ListItem(dtblResources.Rows[41]["RESOURCEVALUE"].ToString(), "0"));
                    if (strDeletePermission == "1")
                        cboStatus.Items.Add(new ListItem(dtblResources.Rows[42]["RESOURCEVALUE"].ToString(), "2"));
                    radLMSYes.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                    radLMSNo.Text = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_CHANGESTOUSERSAVED"] = dtblResources.Rows[50]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_UNABLETOCREATEUSER"] = dtblResources.Rows[51]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_UNABLETOUPDATEUSER"] = dtblResources.Rows[52]["RESOURCEVALUE"].ToString();
                    ViewState["RES_AUDIT_FAILEDTOCREATEUSER"] = dtblResources.Rows[53]["RESOURCEVALUE"].ToString();
                    ViewState["RES_AUDIT_FAILEDTOMODIFYUSER"] = dtblResources.Rows[54]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_UNABLETOUPDATEUSER"] = dtblResources.Rows[55]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_USERACTIVATIONCONFIRMATION"] = dtblResources.Rows[56]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_SUSPENDUSERCONFIRMATION"] = dtblResources.Rows[57]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_DELETEUSERCONFIRMATION"] = dtblResources.Rows[58]["RESOURCEVALUE"].ToString();

                    lblAssignTrialAccess.Text = dtblResources.Rows[62]["RESOURCEVALUE"].ToString();
                    cmdSelectTrials.Text = dtblResources.Rows[64]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_CANNOTASSIGNMORETHANONETRIAL"] = dtblResources.Rows[66]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_ACCUSRNAMEPSWD"] = dtblResources.Rows[67]["RESOURCEVALUE"].ToString();
                    //    cmdSelectAllTrials.Text = dtblResources.Rows[63]["RESOURCEVALUE"].ToString();

                    //  lblExcludeTrials.Text = dtblResources.Rows[65]["RESOURCEVALUE"].ToString();
                    //  cmdExcludeTrial.Text = dtblResources.Rows[64]["RESOURCEVALUE"].ToString();
                    // cmdExcludeResetTrial.Text =dtblResources.Rows[22]["RESOURCEVALUE"].ToString();

                    #endregion "Page Resources"
                }
                #region "Alert Messages"
                string[] strarrAlertResourceId = new string[58];
                strarrAlertResourceId[0] = "RES_MSG_WORKPHNOSPECIALCHARS";
                strarrAlertResourceId[1] = "RES_MSG_WORKPHEXCEEDS20CHARS";
                strarrAlertResourceId[2] = "RES_MSG_WORKPHSTARTINGCHAR";
                strarrAlertResourceId[3] = "RES_MSG_ENTERMEANINGFULDATAINWORKPH";
                strarrAlertResourceId[4] = "RES_MSG_OTHERPHNOSPECIALCHARS";
                strarrAlertResourceId[5] = "RES_MSG_OTHERPHEXCEEDS20CHARS";
                strarrAlertResourceId[6] = "RES_MSG_OTHERPHSTARTINGCHAR";
                strarrAlertResourceId[7] = "RES_MSG_ENTERMEANINGFULDATAFORHOMEPH";
                strarrAlertResourceId[8] = "RES_MSG_FAXNOSPECIALCHARS";
                strarrAlertResourceId[9] = "RES_MSG_FAXEXCEEDS20CHARS";
                strarrAlertResourceId[10] = "RES_MSG_FAXSTARTINGCHAR";
                strarrAlertResourceId[11] = "RES_MSG_ENTERMEANINGFULDATAFORFAX";
                strarrAlertResourceId[12] = "RES_MSG_LOGINIDEMPTY";
                strarrAlertResourceId[13] = "RES_MSG_FIRSTNAMEEMPTY";
                strarrAlertResourceId[14] = "RES_MSG_LASTNAMEEMPTY";
                strarrAlertResourceId[15] = "RES_MSG_LOGINIDNOSPECIALCHARS";
                strarrAlertResourceId[16] = "RES_MSG_LOGINIDALPHANUMCHAR";
                strarrAlertResourceId[17] = "RES_MSG_LOGINIDSTARTINGCHAR";
                strarrAlertResourceId[18] = "RES_MSG_FIRSTNAMENOSPECIALCHARS";
                strarrAlertResourceId[19] = "RES_MSG_FIRSTNAMESTARTINGCHAR";
                strarrAlertResourceId[20] = "RES_MSG_LASTNAMEEXCEEDS30CHARS";
                strarrAlertResourceId[21] = "RES_MSG_LASTNAMENOSPECIALCHARS";
                strarrAlertResourceId[22] = "RES_MSG_LASTNAMESTARTINGCHAR";
                strarrAlertResourceId[23] = "RES_MSG_TITLEEXCEEDS30CHARS";
                strarrAlertResourceId[24] = "RES_MSG_TITLEINVALIDCHARS";
                strarrAlertResourceId[25] = "RES_MSG_TITLENOSPECIALCHARS";
                strarrAlertResourceId[26] = "RES_MSG_USERSHLDBEASSIGNEDTOROLE";
                strarrAlertResourceId[27] = "RES_MSG_INVALIDSITEIDVERIFY";
                strarrAlertResourceId[28] = "RES_MSG_SITENAMEINVALIDCHARS";
                strarrAlertResourceId[29] = "RES_MSG_SITENAMENOSPECIALCHARS";
                strarrAlertResourceId[30] = "RES_MSG_PASSWORDCANNOTBEEMPTY";
                strarrAlertResourceId[31] = "RES_MSG_PWDNOSPECIALCHARS";
                strarrAlertResourceId[32] = "RES_MSG_PWDSHLDCONTAINATLEASTONENUM";
                strarrAlertResourceId[33] = "RES_MSG_PWDCHARRANGE6TO50";
                strarrAlertResourceId[34] = "RES_MSG_ONLYJPEGGIFBMPALLOWED";
                strarrAlertResourceId[35] = "RES_MSG_PICFILEPATHEXCEEDS256CHARS";
                strarrAlertResourceId[36] = "RES_MSG_ENTERAVALIDEMAIL";
                strarrAlertResourceId[37] = "RES_MSG_EMAILNOSPECCHARS";
                strarrAlertResourceId[38] = "RES_MSG_EMAILEXCEEDS255CHARS";
                strarrAlertResourceId[39] = "RES_MSG_EMAILSTARTINGCHAR";
                strarrAlertResourceId[40] = "RES_MSG_ENTERAVALIDEMAIL";
                strarrAlertResourceId[41] = "RES_MSG_ALLSITESCANNOTBEEXCLUDED";
                strarrAlertResourceId[42] = "RES_MSG_SELECTSITEGRPSFROMLIST";
                strarrAlertResourceId[43] = "RES_MSG_ONEORMORESITESNOTVALID";
                strarrAlertResourceId[44] = "RES_MSG_NEWPWDNOTCORRECTLYCONFIRMED";
                strarrAlertResourceId[45] = "RES_MSG_ALLSITESAREEXCLUDED";
                strarrAlertResourceId[46] = "RES_MSG_ENTRYEXCEEDS50CHARS";
                strarrAlertResourceId[47] = "RES_MSG_THEENTRYEXCEEDS50CHARS";
                strarrAlertResourceId[48] = "RES_MSG_ENTRYEXCEEDS50CHARS";
                strarrAlertResourceId[49] = "RES_MSG_THEENTRYEXCEEDS50CHARS";
                strarrAlertResourceId[50] = "RES_MSG_FIRSTNAMEEXCEEDS30CHARS";
                strarrAlertResourceId[51] = "RES_MSG_USERSHLDBEASSIGNEDTOSITE";
                strarrAlertResourceId[52] = "RES_MSG_SUMMARYHEADING";
                strarrAlertResourceId[53] = "RES_MSG_LOGINIDCHARRANGE5TO15";
                strarrAlertResourceId[54] = "RES_MSG_LOGINIDSYSTEMNOTALLOWED";
                strarrAlertResourceId[55] = "RES_MSG_USERSHLDBEASSIGNEDTOTRIAL";
                strarrAlertResourceId[56] = "RES_MSG_EMAILIDEMPTY";
                strarrAlertResourceId[57] = "RES_MSG_WORKPHNNOCANNOTBEEMPTY";

                //strarrAlertResourceId[52] = "RES_MSG_SELECTSITESORSUBJECTS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrAlertResourceId);
                hinhFirstNameErrMsg.Value = dtblResources.Rows[13]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[50]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                hinhLastNameErrMsg.Value = dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                hinhTitleErrMsg.Value = dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[24]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                hinhLoginIdErrMsg.Value = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[53]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[54]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                hinhPasswordErrMsg.Value = dtblResources.Rows[30]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[31]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[32]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                hinhConfirmPasswordErrMsg.Value = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                hinhRoleErrMsg.Value = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                hinhSitesErrMsg.Value = dtblResources.Rows[51]["RESOURCEVALUE"].ToString();
                hinhPhotoErrMsg.Value = dtblResources.Rows[34]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                hinhEMailErrMsg.Value = dtblResources.Rows[36]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[37]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[38]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[39]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[40]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[56]["RESOURCEVALUE"].ToString();
                hinhWorkPhoneErrMsg.Value = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[57]["RESOURCEVALUE"].ToString();
                hinhOtherPhoneErrMsg.Value = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                hinhFaxErrMsg.Value = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                vsumUser.HeaderText = dtblResources.Rows[52]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_ALLSITESCANNOTBEEXCLUDED"] = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                hinhTrialsErrMsg.Value = dtblResources.Rows[55]["RESOURCEVALUE"].ToString();
                #endregion "Alert Messages"

            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
                if (objCommon != null)
                    objCommon = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ControlVisibility
        Description : This method is used to set true/false for selected controls visibility
        Author : GOWRISHANKAR S
        Arguments : pblnVisibility
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ControlVisibility(bool pblnVisibility)
        {
            try
            {
                cmdUpdate.Visible = pblnVisibility;
                cmdPrint.Visible = pblnVisibility;
                imgPicture.Visible = pblnVisibility;
                cmdPrint.Attributes.Add("onclick", "javascript:return fnPrint();");
            }
            catch (Exception exControlVisibility)
            {
                AccLogHandler.LogException(strTrialName, exControlVisibility);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserInfo
        Description : This method is used to Get User Into to Edit the User
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetUserInfo()
        {
            DataTable dtblUsers = null;
            string strResourceDesc = string.Empty;
            GlobalizationManager objGlobalization = null;
            CTAdmin objCTAdmin = null; ;
            User objUser = null;
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            string strAssignedSiteIDs = string.Empty;
            try
            {
                #region "User Info"
                objGlobalization = new GlobalizationManager();
                objCTAdmin = new CTAdmin();
                objUser = new User();
                if (strTrialName == string.Empty)
                    strTrialName = strClientID;
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                dtblUsers = objUser.GetGlobalUserInfo(strUserId, strClientID);
                lblCreateUserHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USER", ref strResourceDesc) + ": ";
                lblCreateUserHeading.Text = lblCreateUserHeading.Text + dtblUsers.Rows[0]["LASTNAME"].ToString() + " " + dtblUsers.Rows[0]["FIRSTNAME"].ToString();
                txtFirstName.Text = dtblUsers.Rows[0]["FIRSTNAME"].ToString();
                txtLastName.Text = dtblUsers.Rows[0]["LASTNAME"].ToString();
                txtTitle.Text = dtblUsers.Rows[0]["TITLE"].ToString();
                txtLoginPasword.ReadOnly = false;
                txtConfirmPassword.ReadOnly = false;
                if (Convert.ToString(dtblUsers.Rows[0]["USERTYPE"]) == "D")
                {
                    txtLoginPasword.Attributes.Add("readonly", "readonly");
                    txtConfirmPassword.Attributes.Add("readonly", "readonly");
                    hinhUserType.Value = "1";
                }
                if (dtblUsers.Rows[0]["PICTURE"].ToString() == "")
                {
                    imgPicture.ImageUrl = string.Empty;
                    pnlUserPhoto.Style["display"] = "none";
                    imgPicture.Visible = false;
                }
                else
                {
                    imgPicture.ImageUrl = "~/viewfile.aspx?FilePath=" + strBasePath + "DefaultTrial" + "/" + "UserImages/" + dtblUsers.Rows[0]["PICTURE"].ToString();
                    pnlUserPhoto.Visible = true;
                    imgPicture.Visible = true;
                }
                txtEMail.Text = Convert.ToString(dtblUsers.Rows[0]["EMAILID"]);
                txtWorkPhone.Text = Convert.ToString(dtblUsers.Rows[0]["WORKPHONENO"]);
                txtFax.Text = Convert.ToString(dtblUsers.Rows[0]["FAXNO"]);
                txtOtherPhone.Text = Convert.ToString(dtblUsers.Rows[0]["HOMEPHONENO"]);
                txtLoginId.Text = strUserId;
                ViewState["ExistingStatus"] = Convert.ToString(dtblUsers.Rows[0]["ISACTIVE"]);
                if (Convert.ToString(dtblUsers.Rows[0]["ISACTIVE"]) == "2")
                {
                    cboStatus.Items.RemoveAt(0);
                    cboStatus.Items.RemoveAt(0);
                    ViewState["DeletedUser"] = "1";
                }
                else
                {
                    if (strCreateUpdatePermission != "1")
                    {
                        if (Convert.ToString(dtblUsers.Rows[0]["ISACTIVE"]) == "1")
                        {
                            cboStatus.Items.RemoveAt(1);
                            cboStatus.Items.RemoveAt(1);
                        }
                        else if (Convert.ToString(dtblUsers.Rows[0]["ISACTIVE"]) == "0")
                        {
                            cboStatus.Items.RemoveAt(0);
                            cboStatus.Items.RemoveAt(1);
                        }
                    }
                }

                cboStatus.SelectedValue = Convert.ToString(dtblUsers.Rows[0]["ISACTIVE"]);

                cboRole.SelectedValue = Convert.ToString(dtblUsers.Rows[0]["ROLEID"]);
                cboTimeZone.SelectedValue = Convert.ToString(dtblUsers.Rows[0]["TIMEZONE"]);
                if (Convert.ToString(dtblUsers.Rows[0]["LMSPASSSTATUS"]) == "1")
                    radLMSYes.Checked = true;
                else
                    radLMSNo.Checked = true;
                #endregion "User Info"
                objDBHelper = new DBHelper();
                #region "GetAssignedSites"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + strUserId + "' AND CTUSERSITE.CLIENTID= '" + strClientID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND LOGINID = '" + strUserId + "' AND T.CLIENTID= '" + strClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                strAssignedSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                strAssignedSiteIDs = strAssignedSiteIDs.Trim().TrimEnd(',');
                if (strAssignedSiteIDs != "-10000")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'I' AND STATUS <> 'Y' AND SITE.DELETED <>'Y' AND LOGINID = '" + strUserId + "' AND CTUSERSITE.CLIENTID= '" + strClientID + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'I' AND SITE.STATUS <> 'Y' AND SITE.DELETED <>'Y' AND LOGINID = '" + strUserId + "' AND T.CLIENTID= '" + strClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                    strAssignedSiteIDs = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    strAssignedSiteIDs = strAssignedSiteIDs.Trim().TrimEnd(',');
                }
                if (strAssignedSiteIDs == "-10000")
                {
                    txtSelectedSites.Text = strAllLocalized;
                    hinhAssignSiteType.Value = "ALL";
                    //radSelectAll.Checked = true;
                    txtExcludeSites.ReadOnly = false;
                    if (Convert.ToString(ViewState["SiteAllocationPermission"]) == "1")
                    {
                        cmdExcludeSite.Enabled = true;
                        cmdExcludeReset.Enabled = true;
                    }
                }
                else if (strAssignedSiteIDs != string.Empty)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE SITEID IN (" + strAssignedSiteIDs + ")";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS varchar)  FROM SITE T WHERE SITEID IN (" + strAssignedSiteIDs + ") FOR XML PATH('')),2,200000) AS SingleCol";
                    txtSelectedSites.Text = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    txtSelectedSites.Text = txtSelectedSites.Text.Trim().TrimEnd(',');
                    hinhSelectedSiteIDs.Value = strAssignedSiteIDs;
                    hinhAssignSiteType.Value = "SITE";
                    //radSelectSites.Checked = true;
                    cmdExcludeSite.Enabled = false;
                    cmdExcludeReset.Enabled = false;
                }
                #endregion "GetAssignedSites"

                #region "GetExcludedSites"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTUSERSITE.SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM CTUSERSITE LEFT OUTER JOIN SITE ON SITE.SITEID = CTUSERSITE.SITEID WHERE ASSIGNTYPE = 'E' AND STATUS <> 'Y' AND LOGINID = '" + strUserId + "' AND CTUSERSITE.CLIENTID= '" + strClientID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM CTUSERSITE T LEFT OUTER JOIN SITE ON SITE.SITEID = T.SITEID WHERE ASSIGNTYPE = 'E' AND SITE.STATUS <> 'Y' AND LOGINID = '" + strUserId + "' AND T.CLIENTID= '" + strClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                hinhExcludeSiteIDs.Value = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                hinhExcludeSiteIDs.Value = hinhExcludeSiteIDs.Value.Trim().TrimEnd(',');
                if (hinhExcludeSiteIDs.Value.Trim() != string.Empty)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM SITE WHERE SITEID IN (" + hinhExcludeSiteIDs.Value + ")";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS varchar)  FROM SITE T WHERE SITEID IN (" + hinhExcludeSiteIDs.Value + ") FOR XML PATH('')),2,200000) AS SingleCol";
                    txtExcludeSites.Text = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                    txtExcludeSites.Text = txtExcludeSites.Text.Trim().TrimEnd(',');
                    cmdExcludeSite.Enabled = true;
                    cmdExcludeReset.Enabled = true;
                }
                #endregion "GetExcludedSites"
                pnlSubject.Attributes.Add("style", "display:none");
                if (cboRole.SelectedValue == "12")
                {
                    hinhAssignSiteType.Value = "SUBJECT";
                    cmdSelectSites.Enabled = false;
                    txtExcludeSites.ReadOnly = true;
                    cmdExcludeSite.Enabled = false;
                    cmdExcludeReset.Enabled = false;
                }
                else
                    cboRole.Items.Remove(cboRole.Items.FindByText("Super Proxy"));

                #region "GetAssignedTrials"

                //Trial Ids
                strSelectQuery = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALUSERS.TRIALID || ',')).EXTRACT('//text()').GetClobVal() TRIALID FROM CTTRIALUSERS LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALUSERS.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + strUserId + "' AND CTTRIALUSERS.STATUS=1 AND CTTRIALS.CLIENTID='" + strClientID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TRIALID] AS nvarchar)  FROM CTTRIALUSERS T LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = T.TRIALID WHERE T.LOGINID = '" + strUserId + "' AND T.STATUS=1 AND CTTRIALS.CLIENTID='" + strClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                hinhSelectedTrialIDs.Value = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                hinhSelectedTrialIDs.Value = hinhSelectedTrialIDs.Value.Trim().TrimEnd(',');
                hinhExistingTrialIDs.Value = hinhSelectedTrialIDs.Value;


                //Trial Names
                strSelectQuery = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,CTTRIALS.TRIALNAME || ',')).EXTRACT('//text()').GetClobVal() TRIALID FROM CTTRIALUSERS LEFT OUTER JOIN CTTRIALS ON CTTRIALS.TRIALID = CTTRIALUSERS.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + strUserId + "' AND CTTRIALUSERS.STATUS=1 AND CTTRIALS.CLIENTID='" + strClientID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TRIALNAME] AS nvarchar)  FROM CTTRIALS T LEFT OUTER JOIN CTTRIALUSERS ON CTTRIALUSERS.TRIALID = T.TRIALID WHERE CTTRIALUSERS.LOGINID = '" + strUserId + "' AND CTTRIALUSERS.STATUS=1 AND T.CLIENTID='" + strClientID + "' FOR XML PATH('')),2,200000) AS SingleCol";
                txtSelectedTrials.Text = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                txtSelectedTrials.Text = txtSelectedTrials.Text.Trim().TrimEnd(',');
                hinhExistingTrials.Value = txtSelectedTrials.Text;

                #endregion "GetAssignedTrials"

            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblUsers.Dispose();
                objDBHelper = null;
                objGlobalization = null;
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteAccess
        Description : This method is used to Get User Site Access Level
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetSiteAccess()
        {
            string strSiteAccess = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            User objUser = null;
            try
            {
                objUser = new User();
                strSiteAccess = objUser.GetUserSiteAccess(strLoginID, strClientID);
                if (strSiteAccess.ToUpper() == "ALL")
                {
                    cmdSelectAll.Visible = true;
                }
                else
                {
                    //radSelectAll.Visible = false;
                    cmdSelectAll.Visible = false;
                    hinhAssignSiteType.Value = string.Empty;
                }
            }
            catch (Exception ExGetSiteAccess)
            {
                AccLogHandler.LogException(strTrialName, ExGetSiteAccess);
            }
            finally
            {
                if (objUser != null)
                {
                    objUser = null;
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRoleList
        Description : This Method is used to get role list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetRoleList()
        {
            DataTable dtblRole = null;
            Role objRole = null;
            try
            {
                objRole = new Role();
                dtblRole = objRole.GetAllRoles(strClientID);
                cboRole.DataValueField = "ROLEID";
                cboRole.DataTextField = "ROLENAME";
                cboRole.DataSource = dtblRole;
                cboRole.DataBind();
                ListItem li = new ListItem("", "");
                cboRole.Items.Insert(0, li);
            }
            catch (Exception ExGetRoleList)
            {
                AccLogHandler.LogException(strTrialName, ExGetRoleList);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
                if (objRole != null)
                    objRole = null;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetTrialSiteCount
       Description : This Method is used to get trial and site count
       Author : PRAKASH NATARAJAN
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetTrialSiteCount()
        {
            int lintTrialCount = 0;
            int lintSiteCount = 0;
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                lstrQuery = "SELECT COUNT(*) FROM CTTRIALS WHERE CLIENTID=" + strClientID + "";
                lintTrialCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                if (lintTrialCount > 0)
                    cmdSelectTrials.Visible = true;
                else
                    cmdSelectTrials.Visible = false;
                lstrQuery = string.Empty;
                lstrQuery = "SELECT COUNT(*) FROM SITE WHERE CLIENTID=" + strClientID + "";
                lintSiteCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                if (lintSiteCount > 0)
                {
                    cmdSelectSites.Visible = true;
                    cmdSelectAll.Visible = true;
                }
                else
                {
                    cmdSelectSites.Visible = false;
                    cmdSelectAll.Visible = false;
                }
            }
            catch (Exception ExVerifyEMailID)
            {
                throw ExVerifyEMailID;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : VerifyEMailID
        Description : This Method is used to verify email id
        Author : GOWRISHANKAR S
        Arguments : objDBHelper
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool VerifyEMailID(DBHelper pobjDBHelper)
        {
            string lstrQuery = string.Empty;
            int intCount = 0;
            bool lblnMailStatus = true;
            try
            {
                if (txtEMail.Text.Trim() != string.Empty)
                {
                    lstrQuery = "SELECT COUNT(*) MAILCOUNT FROM CTUSER WHERE UPPER(EMAILID) = UPPER('" + txtEMail.Text.Trim() + "') and LOGINID <> '" + txtLoginId.Text.Trim() + "'";
                    intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(lstrQuery.ToString()));
                    if (intCount > 0)
                    {
                        lblMsgStatus.Text = Convert.ToString(ViewState["RES_MSG_CHOOSEDIFFEMAILID"]);
                        lblMsgStatus.Visible = true;
                        lblnMailStatus = false;
                    }
                }
            }
            catch (Exception ExVerifyEMailID)
            {
                throw ExVerifyEMailID;
            }
            finally
            {
            }
            return lblnMailStatus;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : VerifySites
        Description : This Method is used to verfiy sites
        Author : GOWRISHANKAR S
        Arguments : pobjDBHelper, pstrSelectedSites
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string VerifySites(DBHelper pobjDBHelper, string pstrSelectedSites)
        {
            string lstrQuery = string.Empty;
            DataTable dtblSites = null;
            Acceliant.CoreLibrary.Site objSite = null;
            string strInvalidSites = string.Empty;
            string[] strarrSites = null;
            try
            {
                objSite = new Site();
                dtblSites = objSite.GetAllSites(strTrialName, strLoginID);
                intSitesCount = dtblSites.Rows.Count;
                strarrSites = pstrSelectedSites.Split(',');
                intSelectedSitesCount = strarrSites.Length;
                for (int intIndex = 0; intIndex < strarrSites.Length; intIndex++)
                {
                    if (dtblSites.Select("SITEIDENTIFIER = '" + strarrSites[intIndex] + "'").Length == 0)
                        strInvalidSites = strInvalidSites + strarrSites[intIndex] + ",";
                }
                strInvalidSites = strInvalidSites.TrimEnd(',');
            }
            catch (Exception ExVerifySites)
            {
                throw ExVerifySites;
            }
            finally
            {
                if (objSite != null)
                    objSite = null;
            }
            return strInvalidSites;
        }



        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LMSUpdateUser
        Description : This Method is used to update user in LMS
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrFirstName, pstrLastName, pstrEMail, pblnUserStatus, pstrRoleID, pstrSiteIDs
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string LMSUpdateUser(string pstrTrialName, string pstrLoginID, string pstrFirstName, string pstrLastName, string pstrEMail, bool pblnUserStatus, string pstrRoleID)
        {
            gyaansolLMS.GyaanEduTRIANZServices objLMS = null;
            string lstrReturn = string.Empty;
            string lstrSiteIDS = string.Empty;
            try
            {
                User objULMSser = new User("LMSSERVICE");
                lstrSiteIDS = objULMSser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                objLMS = new gyaansolLMS.GyaanEduTRIANZServices();
                objLMS.Url = Convert.ToString(Session["LMSWEBSERVICEURL"]);
                lstrReturn = objLMS.UpdateUser(pstrTrialName, pstrLoginID, pstrFirstName, pstrLastName, pstrEMail, pblnUserStatus, pstrRoleID, lstrSiteIDS, blnPassStatus);
            }
            catch (Exception ExLMS)
            {
                string strLMSError = ExLMS.ToString();
            }
            finally
            {
                if (objLMS != null)
                    objLMS = null;
            }
            return lstrReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LogNonCRFMessage
        Description : This Method is used to update user in LMS
        Author : GOWRISHANKAR S
        Arguments : pstrTrialName, pstrLoginID, pstrFirstName, pstrLastName, pstrEMail, pblnUserStatus, pstrRoleID, pstrSiteIDs
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LogNonCRFMessage(string pstrComponentName, string pstrMessageType, string pstrEventType, string pstrIdentityID, string[] pstrarrContent, string strLogMessage)
        {
            EventNotifier objEventNotifier = null;
            Common objCommon = null;
            string strUTCDateTime = string.Empty;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objEventNotifier = new EventNotifier();
                objCommon = new Common();
                if (strLogMessage == string.Empty)
                    strLogMessage = objCommon.ReplaceLocalizedText(strTrialName, Convert.ToString(ViewState["RES_AUDIT_USERDETAILS"]), pstrarrContent);
                objEventNotifier.LogNonCRFMessage(strTrialName, pstrComponentName, pstrMessageType, strLoginID, strUTCDateTime, pstrEventType, pstrIdentityID, strLogMessage, QueueName.AuditLogQueue);
            }
            catch (Exception ExLogNonCRFMessage)
            {
                throw ExLogNonCRFMessage;
            }
            finally
            {
                if (objEventNotifier != null)
                    objEventNotifier = null;
                if (objCommon != null)
                    objCommon = null;
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveUserInfo
        Description : This Method is used to Add a new User
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool SaveUserInfo()
        {
            string lstrVwAllSites = string.Empty;
            string lstrUserType = string.Empty;
            string lstrSelectedSiteIds = string.Empty;
            string lstrLMS = string.Empty;
            string lstrMsgStatus = string.Empty;
            string lstrAssignType = string.Empty;
            string lstrLMSStatus = string.Empty;
            bool lblnSaveStatus = false;
            bool lblnSaveUser = true;
            string[] lstrarrNoOfTrials = null;
            try
            {
                User objUser = new User();
                lstrVwAllSites = Convert.ToString(ViewState["All"]);
                if (radLMSYes.Checked)
                    lstrLMSStatus = "1";
                else if (radLMSNo.Checked)
                    lstrLMSStatus = "0";
                lstrAssignType = hinhAssignSiteType.Value.ToUpper();
                if (cboRole.SelectedValue == "12")
                {
                    lstrarrNoOfTrials = hinhSelectedTrialIDs.Value.Split(',');
                    if (lstrarrNoOfTrials.Length > 1)
                    {
                        txtSelectedTrials.Focus();
                        lstrMsgStatus = Convert.ToString(ViewState["RES_MSG_CANNOTASSIGNMORETHANONETRIAL"]);
                        lblnSaveStatus = false;
                        lblnSaveUser = false;
                    }
                }
                bool blnFileUpload = UploadFileToDisk();
                if (lblnSaveUser)
                    lblnSaveStatus = objUser.SaveUserInfo(strTrialName, strClientID, lstrVwAllSites, strLanguage, strLoginID, txtFirstName.Text, txtLastName.Text,
                                    txtTitle.Text, strImage, txtEMail.Text, txtWorkPhone.Text, txtOtherPhone.Text, txtFax.Text, txtLoginId.Text, txtLoginPasword.Text,
                                    cboRole.SelectedValue, lstrAssignType, txtSelectedSites.Text, lstrSelectedSiteIds, txtExcludeSites.Text.Trim(), cboTimeZone.SelectedValue, lstrLMSStatus, hinhUserType.Value,
                                    cboStatus.SelectedValue, hinhSelectedTrialIDs.Value, txtSelectedTrials.Text, ref lstrMsgStatus);

                // send login credentials to the user ** start **
                if (lblnSaveStatus == true && Convert.ToString(hinhUserType.Value) != "1" && Convert.ToString(ViewState["CredentialsToMail"]) == "YES")
                {
                    if (txtEMail.Text.Trim() != string.Empty)
                    {
                        string lstrMsgBody = string.Empty;
                        lstrMsgBody = NotifyUserCredentials();
                        SMTPNotify objSMTPNotify = new SMTPNotify();
                        string lstrSendEmailStatus = objSMTPNotify.SendSMTPNotify(txtEMail.Text.Trim(), lstrMsgBody, "Accelaint Credentials");
                        if (lstrSendEmailStatus == "SUCCESS")
                            lblnSaveStatus = true;
                        else
                        {
                            string[] lstrarrEmailErrMsg = hinhEMailErrMsg.Value.Split('|');
                            lstrMsgStatus = lstrarrEmailErrMsg[4];
                            lblnSaveStatus = false;
                        }
                    }
                }
                // send login credentials to the user ** end **

                if (lblnSaveStatus == false){
                    lblMsgStatus.Text = lstrMsgStatus;
                    lblMsgStatus.Visible = true;
                }
                return lblnSaveStatus;
            }
            catch (Exception ExSaveUserInfo)
            {
                lblnSaveStatus = false;
                AccLogHandler.LogException(strTrialName, ExSaveUserInfo);
                return lblnSaveStatus;
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateUserInfo
        Description : This Method is used to update the edited User
        Author :  PRAKASH NATARAJAN
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool UpdateUserInfo()
        {

            string lstrTrialName = string.Empty;
            string lstrVwAllSites = string.Empty;
            string lstrUserType = string.Empty;
            string lstrSelectedSiteIds = string.Empty;
            string lstrLMS = string.Empty;
            string lstrMsgStatus = string.Empty;
            string lstrAssignType = string.Empty;
            string lstrLMSStatus = string.Empty;
            bool lblnUpdateStatus = false;
            bool lblnUpdateUser = true;
            string[] lstrarrNoOfTrials = null;
            try
            {
                User objUser = new User();
                lstrVwAllSites = Convert.ToString(ViewState["All"]);
                lstrAssignType = hinhAssignSiteType.Value.ToUpper();
                if (radLMSYes.Checked)
                    lstrLMSStatus = "1";
                else if (radLMSNo.Checked)
                    lstrLMSStatus = "0";
                if (cboRole.SelectedValue == "12")
                {
                    lstrarrNoOfTrials = hinhSelectedTrialIDs.Value.Split(',');
                    if (lstrarrNoOfTrials.Length > 1)
                    {
                        txtSelectedTrials.Focus();
                        lstrMsgStatus = Convert.ToString(ViewState["RES_MSG_CANNOTASSIGNMORETHANONETRIAL"]);
                        lblnUpdateStatus = false;
                        lblnUpdateUser = false;
                    }
                }
                bool blnFileUpload = UploadFileToDisk();
                if (lblnUpdateUser)
                    lblnUpdateStatus = objUser.UpdateUserInfo(lstrTrialName, strClientID, lstrVwAllSites, strLanguage, strLoginID, txtFirstName.Text, txtLastName.Text,
                                      txtTitle.Text, strImage, txtEMail.Text, txtWorkPhone.Text, txtOtherPhone.Text, txtFax.Text, txtLoginId.Text, txtLoginPasword.Text, txtConfirmPassword.Text,
                                      cboRole.SelectedValue, lstrAssignType, txtSelectedSites.Text, lstrSelectedSiteIds, txtExcludeSites.Text.Trim(), cboTimeZone.SelectedValue, lstrLMSStatus, hinhUserType.Value,
                                      cboStatus.SelectedValue, txtSelectedTrials.Text, hinhExistingTrials.Value, hinhSelectedTrialIDs.Value, hinhExistingTrialIDs.Value, ref lstrMsgStatus);

                // send login credentials to the user ** start **
                if (lblnUpdateStatus == true && Convert.ToString(hinhUserType.Value) != "1" && Convert.ToString(ViewState["CredentialsToMail"]) == "YES")
                {
                    if (txtEMail.Text.Trim() != string.Empty && txtLoginPasword.Text != string.Empty)
                    {
                        string lstrMsgBody = string.Empty;
                        lstrMsgBody = NotifyUserCredentials();
                        SMTPNotify objSMTPNotify = new SMTPNotify();
                        string lstrSendEmailStatus = objSMTPNotify.SendSMTPNotify(txtEMail.Text.Trim(), lstrMsgBody, "Accelaint Credentials");
                        if (lstrSendEmailStatus == "SUCCESS")
                            lblnUpdateStatus = true;
                        else
                        {
                            string[] lstrarrEmailErrMsg = hinhEMailErrMsg.Value.Split('|');
                            lstrMsgStatus = lstrarrEmailErrMsg[4];
                            lblnUpdateStatus = false;
                        }
                    }
                }
                // send login credentials to the user ** end **

                if (lblnUpdateStatus == false)
                {
                    lblMsgStatus.Text = lstrMsgStatus;
                    lblMsgStatus.Visible = true;
                }
            }
            catch (Exception ExUpdateUserInfo)
            {
                lblnUpdateStatus = false;
                AccLogHandler.LogException(lstrTrialName, ExUpdateUserInfo);
                return lblnUpdateStatus;
            }
            return lblnUpdateStatus;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateToList
        Description : This Method is used to Navigate away from the current page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateToList()
        {
            Server.Transfer("~/Users/UserList.aspx?PageSelected=UserList&SearchStatus=-1000&SearchValue=ALL&FromPage=ADMIN");
        }
                #endregion "User Defined Functions"

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool blnSaveStatus = false;
            blnSaveStatus = SaveUserInfo();
            if (blnSaveStatus)
            {
                NavigateToList();
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }

        protected void cmdUpdate_Click(object sender, EventArgs e)
        {
            bool blnUpdate = false;
            blnUpdate = UpdateUserInfo();
            if (blnUpdate)
            {
                NavigateToList();
            }
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : UploadFileToDisk
      Description : This Method is used to upload
      Author : GOWRISHANKAR S
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private bool UploadFileToDisk()
        {
            CTAdmin objCTAdmin = null;
            try
            {
                objCTAdmin = new CTAdmin();
                if (strTrialName == string.Empty)
                    strTrialName = strClientID;
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                if (strBasePath != null)
                {
                    if (fuPicture.PostedFile.ContentLength > 0)
                    {
                        strImage = fuPicture.FileName;
                        strUploadPath = strBasePath + "DefaultTrial" + "/" + "UserImages/" + strImage;
                        fuPicture.SaveAs(strUploadPath);
                        return true;
                    }
                }
                return false;
            }
            catch (Exception exUploadFileToDisk)
            {
                AccLogHandler.LogException(strTrialName, exUploadFileToDisk);
                return false;
            }
            finally
            {
                if (objCTAdmin != null)
                    objCTAdmin = null;
            }

        }


        #region Get Configuration Information from Default.config
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetDataFromConfig
        Description   : Method is used to get the data from configuration file
        Author        : Prakash Natarajan
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void GetDataFromConfig()
        {
            string strContactNumber = string.Empty;
            string strEMailID = string.Empty;
            string strdefaultConfigFile = string.Empty;
            string lstrUserIPAddress = string.Empty;
            Common objCommon = null;
            try
            {
                objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null && xmlConfigFile.SelectSingleNode("configuration/CredentialsToMail/active") != null)
                    ViewState["CredentialsToMail"] = Convert.ToString(xmlConfigFile.SelectSingleNode("configuration/CredentialsToMail/active").InnerText).ToUpper();

            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }
        #endregion

        #region NotifyUserCredentials
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : NotifyUserCredentials
        Description   : Method is used to frame the messagebody for send user credentials
        Author        : Prakash Natarajan
        Arguments     : N/A
        Returns       : string
        ----------------------------------------------------------------------------------------------
        */
        public string NotifyUserCredentials()
        {
            try
            {
                string lstrPath = string.Empty;
                lstrPath = HttpContext.Current.Request.Url.GetLeftPart(UriPartial.Authority) + HttpContext.Current.Request.ApplicationPath;
                strMsgBody = new StringBuilder();             
                strMsgBody.Append("<HTML>");               
                strMsgBody.Append("<BODY>");
                strMsgBody.Append("<p><b>Dear " + txtLoginId.Text + ",</b></p>");
                strMsgBody.Append("<P align='justify'><FONT SIZE='2' style='FONT-FAMILY: Arial'>");
                strMsgBody.Append("Your account for " + txtSelectedTrials.Text.ToUpper() + " Trial/Trials has been created and find the below credentials: <br><br>");
                strMsgBody.Append("<b>URL : </b> "+ lstrPath+"/Portal/Login.aspx<br><br>");
                strMsgBody.Append("<pre><b>Trial Name(s) : </b>" + txtSelectedTrials.Text.ToUpper() + "<br>");
                strMsgBody.Append("<b>User Name     : </b>" + txtLoginId.Text + "<br>");
                strMsgBody.Append("<b>Password      : </b>" + txtLoginPasword.Text + "<br>");
                strMsgBody.Append("<b>Client Code   : </b>" + Convert.ToString(Session["ClientCode"]) + "<br>");
                strMsgBody.Append("(Please change the password when the system prompts)<br></pre>");
                strMsgBody.Append("</FONT></P>");
                strMsgBody.Append("</BODY>");
                strMsgBody.Append("</HTML>");               
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            return Convert.ToString(strMsgBody);
        }
        #endregion NotifyUserCredentials
    }
}

