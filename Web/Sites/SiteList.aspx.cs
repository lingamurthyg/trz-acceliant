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
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Text;

namespace Acceliant.Sites
{
    public partial class SiteList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        string strSearchValue = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strAdditionalWhereCondition = string.Empty;
        string strSearchDisp = string.Empty;
        string stralertmsgoptional = string.Empty;
        DataView dviwSectionList = new DataView();
        DataTable dtblSiteOptionalSections = new DataTable();      
        string strFromPage = string.Empty;
        string strModifySitePermission = string.Empty;
        string strDeleteSitePermission = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }        
        protected void Page_Load(object sender, EventArgs e)
        {           
            try
            {
                strFromPage = Convert.ToString(Request["FromPage"]);
                if (strFromPage == "ADMIN")
                {
                    ViewState["FromPage"] = strFromPage;                   
                    dbgSiteList.Columns[2].Visible = false;
                    dbgSiteList.Columns[4].Visible = false;
                    dbgSiteList.Columns[5].Visible = false;
                    dbgSiteList.Columns[6].Visible = false;
                    dbgSiteList.Columns[7].Visible = false;
                    divStatusFilter.Visible = false;
                }
                else {
                    dbgSiteList.Columns[8].Visible = false;
                }
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strClientID = Convert.ToString(Session["ClientID"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetSiteList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);

                if (!IsPostBack)
                {
                    GetPermissions();  
                    if (strSearchValue == "ALL" || strSearchValue.Trim() == string.Empty)
                        chkAll.Checked = true;

                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "SITEIDENTIFIER ASC";

                    if (strSearchValue != "" && strSearchValue.ToUpper() != "ALL")
                    {
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and Status in (" + strSearchValue + ")";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                        ViewState["Selected"] = strSearchValue.ToUpper();
                    }
                    dbgSiteList.Attributes["SortExpression"] = "SITEIDENTIFIER ASC,";
                    GetSelectedStatus();
                    SetFilterStatus();
                    GetSiteList(1);
                    if (Convert.ToString(ViewState["DeleteSitePermission"]) != "1")
                        dbgSiteList.Columns[8].Visible = false;
                }
            }
            catch (Exception ExPageLoad)
            {
               AccLogHandler.LogException(strTrialName, ExPageLoad);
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
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3002,3009"))
                {
                    strDeleteSitePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                    strModifySitePermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                   
                    ViewState["ModifySitePermission"] = strModifySitePermission;
                    ViewState["DeleteSitePermission"] = strDeleteSitePermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }           
        }
        private void Localization()
        {                
            try
            {
                string[] lstrarrResourceID = { "RES_LBL_ALL", "RES_LBL_OPEN", "RES_LBL_ACTIVE", "RES_LBL_ENROLLMENTCLOSED", "RES_LBL_SITECLOSED", "RES_LBL_STATUS"};
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceID))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        ViewState["ALL"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["OPEN"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        ViewState["ACTIVE"] = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        ViewState["ENROLLMENTCLOSED"] = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        ViewState["SITECLOSED"] = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();

                        lblStatus.Text = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString() + ": ";
                        chkAll.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        chkOpen.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        chkActive.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        chkEnrollmentClosed.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        chkSiteClosed.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_RPTSITEIDENTIFIER",
                                                          "RES_LBL_SITENAME", 
                                                          "RES_LBL_RPTINVESTIGATORNAME",
                                                          "RES_LBL_VERSIONID",
                                                          "RES_LBL_STATUS",
                                                          "RES_LBL_CONTACTPERSON", 
                                                          "RES_LBL_PHONENUMBER",
                                                          "RES_LBL_OPTIONAL_SECTIONS",
                                                          "RES_MSG_BLANK",
                                                          "RES_LBL_MODJOBS_ACTIVE",
                                                          "RES_LBL_SITECLOSED",
                                                          "RES_LBL_ENROLLMENTCLOSED",   
                                                          "RES_LBL_OPEN",
                                                          "RES_LBL_TYPE",
                                                          "RES_MSG_NOCHANGESMADEDOT",
                                                          "RES_MSG_ERRUPDATINGPATIENT",
                                                          "RES_MSG_SITESTATUSUPDATEDSUCCESS",
                                                          "RES_LBL_SAVE",
                                                          "RES_LBL_DELETE",
                                                          "RES_MSG_CANNOTDELSITECONTAININGDOCS",
                                                          "RES_MSG_CANNOTDELSITEASSIGNEDUSERS",
                                                          "RES_MSG_CANNOTDELSITEASSOCIATEDWITHTRIALS",
                                                          "RES_LBL_SELETOPTIONALSECTIONS",
                                                          "RES_LBL_RPTINVESTIGATORNAME",
                                                          "RES_MSG_DELETESITES"
                                                      };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        if (!IsPostBack)
                        {

                            ViewState["RES_MSG_BLANK"] = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                            ViewState["RES_LBL_MODJOBS_ACTIVE"] = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString().ToUpper();
                            ViewState["RES_LBL_SITECLOSED"] = ldtblResources.Rows[10]["RESOURCEVALUE"].ToString().ToUpper();
                            ViewState["RES_LBL_ENROLLMENTCLOSED"] = ldtblResources.Rows[11]["RESOURCEVALUE"].ToString().ToUpper();
                            ViewState["RES_LBL_OPEN"] = ldtblResources.Rows[12]["RESOURCEVALUE"].ToString().ToUpper();
                        }

                        ViewState["SITEID"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["SITENAME"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        ViewState["INVESTIGATORNAME"] = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        ViewState["VERSIONID"] = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        ViewState["STATUS"] = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        ViewState["CONTACTPERSON"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        ViewState["PHONENUMBER"] = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                        ViewState["OPTIONAL_SECTIONS"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        ViewState["TYPE"] = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_NOCHANGESMADEDOT"] = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_ERRUPDATINGPATIENT"] = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_STATUSUPDATEDSUCCESS"] = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                        ViewState["RES_LBL_SAVE"] = ldtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                        ViewState["DELETE"] = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                        ViewState["CannotDelWithDocs"] = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                        ViewState["CannotDelWithUsers"] = ldtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                        ViewState["CannotDelWithTrials"] = ldtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                        ViewState["RES_LBL_SELETOPTIONALSECTIONS"] = ldtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                        ViewState["INVESTIGATORNAME"] = ldtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                        ViewState["RES_MSG_DELETESITES"] = ldtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_RETURNSSITEIDSSTARTSWITHAN", "RES_LBL_CRFVERSIONNOTCONFIGUREDSIGN", "RES_MSG_ENTERNUMBERORX", "RES_MSG_INVALIDSEARCHCRITERIA" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrWildCardmsgResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        lblSiteNameSearchResult.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + ldtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " " + ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        //    lblConfigureSites.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        ViewState["InvalidNum"] = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        ViewState["InvalidChars"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        lblSiteNameSearchResult.Text.Trim();
                        //    lblConfigureSites.Text.Trim();
                    }
                }

                string[] lstrarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_SITELIST", "RES_LBL_SITESFOUND", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_SITES" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrButtonResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        cmdFilter.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        cmdReset.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        ViewState["SiteList"] = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        ViewState["SitesFound"] = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        ViewState["NoSites"] = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        ViewState["Sites"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    }
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }           
        }
        private void GetSiteList(int pIntCurrentPage)
        {
            DataTable ldtblSites = null;                   
            try
            {
                string lstrTrialID = string.Empty;
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;            
                Site objSiteList = new Site();
                ldtblSites = new DataTable();
                if (Convert.ToString(ViewState["FromPage"]) == "ADMIN")             
                    ldtblSites = objSiteList.GetGlobalSiteList(strLoginID,lstrTrialID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(),strClientID,intStartNum, intEndNum, ref intTotalRecords);           
                else               
                    ldtblSites = objSiteList.GetSiteList(strTrialName, strLoginID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);            
                lblSiteListHeading.Text = ViewState["Sites"].ToString() + " (" + intTotalRecords + ") ";
                dbgSiteList.EmptyDataText = ViewState["NoSites"].ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;                
                dbgSiteList.DataSource = ldtblSites;
                dbgSiteList.DataBind();
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogException(strTrialName, ExSiteList);
            }
            finally
            {
                if(ldtblSites!=null)
                    ldtblSites.Dispose();                
            }
        }
        protected void dbgSiteList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrSites = string.Empty;
            string lstrStatus = string.Empty;
            string lstrVersionID = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkHeaderSiteID = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderSiteID");
                    LinkButton lnkHeaderSiteName = (LinkButton)e.Row.Cells[1].FindControl("lnkHeaderSiteName");                   
                    LinkButton lnkHeaderVersion = (LinkButton)e.Row.Cells[2].FindControl("lnkHeaderVersion");
                    LinkButton lnkHeaderType = (LinkButton)e.Row.Cells[3].FindControl("lnkHeaderType");
                    Label lblHeaderOptions = (Label)e.Row.Cells[4].FindControl("lblHeaderOptions");
                    Label lblHeaderStatus = (Label)e.Row.Cells[5].FindControl("lblHeaderStatus");
                    LinkButton lnkHeaderInvName = (LinkButton)e.Row.Cells[6].FindControl("lnkHeaderInvName");
                    Label lblHeaderSave = (Label)e.Row.Cells[7].FindControl("lblHeaderSave");
                    Label lblHeaderDelete = (Label)e.Row.Cells[8].FindControl("lblHeaderDelete");

                    lnkHeaderSiteID.Text =  ViewState["SITEID"].ToString();
                    lnkHeaderSiteName.Text =  ViewState["SITENAME"].ToString();                              
                    lnkHeaderType.Text = ViewState["TYPE"].ToString();
                    lnkHeaderVersion.Text = ViewState["VERSIONID"].ToString();
                    lblHeaderOptions.Text = ViewState["OPTIONAL_SECTIONS"].ToString();
                    lblHeaderStatus.Text = ViewState["STATUS"].ToString();
                    lnkHeaderInvName.Text = ViewState["INVESTIGATORNAME"].ToString();
                    lblHeaderSave.Text = ViewState["RES_LBL_SAVE"].ToString();
                    lblHeaderDelete.Text = Convert.ToString(ViewState["DELETE"]);

                    TextBox txtsiteid = (TextBox)e.Row.Cells[0].FindControl("txtsiteid");
                    TextBox txtsitename = (TextBox)e.Row.Cells[1].FindControl("txtsitename");
                    TextBox txtversionid = (TextBox)e.Row.Cells[2].FindControl("txtversionid");
                    TextBox txtSiteType = (TextBox)e.Row.Cells[3].FindControl("txtSiteType");
                    TextBox txtInvName = (TextBox)e.Row.Cells[6].FindControl("txtInvName");


                    DropDownList ddlStatusHeader = (DropDownList)e.Row.Cells[5].FindControl("ddlStatusHeader");
                    ddlStatusHeader.Visible = false;
                    ListItem StatusBlank = new ListItem(ViewState["RES_MSG_BLANK"].ToString(), "0,1");
                    ListItem StatusActive = new ListItem(ViewState["RES_LBL_MODJOBS_ACTIVE"].ToString(), "A");
                    ListItem StatusSiteClosed = new ListItem(ViewState["RES_LBL_SITECLOSED"].ToString(), "C");
                    ListItem StatusEnrollmentClosed = new ListItem(ViewState["RES_LBL_ENROLLMENTCLOSED"].ToString(), "E");
                    ListItem StatusOpen = new ListItem(ViewState["RES_LBL_OPEN"].ToString(), "O");
                  

                    ddlStatusHeader.Items.Clear();
                    ddlStatusHeader.Items.Add(StatusBlank);
                    ddlStatusHeader.Items.Add(StatusActive);
                    ddlStatusHeader.Items.Add(StatusSiteClosed);
                    ddlStatusHeader.Items.Add(StatusEnrollmentClosed);
                    ddlStatusHeader.Items.Add(StatusOpen);

                    txtsiteid.Text = Convert.ToString(ViewState["SiteIDText"]);
                    txtsitename.Text = Convert.ToString(ViewState["SiteNameText"]);
                    txtversionid.Text = Convert.ToString(ViewState["VersionIDText"]);
                    txtSiteType.Text = Convert.ToString(ViewState["TypeText"]);
                    txtInvName.Text = Convert.ToString(ViewState["InvNameText"]);
                    ddlStatusHeader.SelectedValue = Convert.ToString(ViewState["ddlStatusHeader"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblSiteID = (Label)e.Row.Cells[0].FindControl("lblSiteID");
                    HyperLink lnkSiteID = (HyperLink)e.Row.Cells[0].FindControl("lnkSiteID");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");
                    Label lblSiteName = (Label)e.Row.Cells[1].FindControl("lblSiteName");
                    Label lblSiteType = (Label)e.Row.Cells[3].FindControl("lblSiteType");
                    TextBox txtInvestigatorName = (TextBox)e.Row.Cells[6].FindControl("txtInvestigatorName");
                    Label lblInvestigatorName = (Label)e.Row.Cells[6].FindControl("lblInvestigatorName");
                    Label lblVersionID = (Label)e.Row.Cells[2].FindControl("lblVersionID");
                    LinkButton lnkOptions = (LinkButton)e.Row.Cells[4].FindControl("lnkOptions");
                    Label lblOptions = (Label)e.Row.Cells[4].FindControl("lblOptions");
                    
                    HiddenField hinhOptions = (HiddenField)e.Row.Cells[4].FindControl("hinhOptions");
                    HiddenField hinhOptionalSections = (HiddenField)e.Row.Cells[4].FindControl("hinhOptionalSections");
                    HiddenField hinhSubjectFlag = (HiddenField)e.Row.Cells[4].FindControl("hinhSubjectFlag");


                    lblSiteID.Text = (string)DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER");
                    hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    lblSiteName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITENAME"));
                    lblSiteType.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"));
                    lnkSiteID.Text = (string)DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER");
                    lnkSiteID.NavigateUrl = "CreateUpdateSite.aspx?Mode=E&FromPage=ADMIN&PageSelected=CreateSite&SiteID=" + hinhSiteID.Value;

                    if (Convert.ToString(ViewState["ModifySitePermission"]) != "1")
                        lnkSiteID.Style.Add("display", "none");
                    else
                        lblSiteID.Style.Add("display", "none");

                    if (Convert.ToString(ViewState["FromPage"]) != "ADMIN")
                    {
                       
                        lnkSiteID.Style.Add("display", "none");
                        lblSiteID.Style.Add("display", "");
                        lstrVersionID = DataBinder.Eval(e.Row.DataItem, "SITECRFVERSION").ToString();
                        lnkOptions.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                        lblOptions.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                        if(lnkOptions.Text.Trim()=="")
                            lnkOptions.Text= Convert.ToString(ViewState["RES_LBL_SELETOPTIONALSECTIONS"]);
                        if (lblOptions.Text.Trim() == "")
                            lblOptions.Text = Convert.ToString(ViewState["RES_LBL_SELETOPTIONALSECTIONS"]);
                        hinhOptions.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                        hinhOptionalSections.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                        hinhSubjectFlag.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTFLAG"));

                        txtInvestigatorName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INVNAME"));
                        lblInvestigatorName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INVNAME"));

                        if (lstrVersionID.Equals("0"))
                        {
                            lblVersionID.Text = "x";
                        }
                        else
                        {
                            lblVersionID.Text = lstrVersionID;
                        }

                        DropDownList ddlStatus = (DropDownList)e.Row.Cells[5].FindControl("ddlStatus");
                        ImageButton imgBtnEdit = (ImageButton)e.Row.Cells[7].FindControl("imgBtnEdit");
                        ImageButton imgBtnCancel = (ImageButton)e.Row.Cells[7].FindControl("imgBtnCancel");
                        ImageButton imgBtnSave = (ImageButton)e.Row.Cells[7].FindControl("imgBtnSave");
                        ListItem StatusOpen = new ListItem(Convert.ToString(ViewState["RES_LBL_OPEN"]), "O");
                        ListItem StatusActive = new ListItem(Convert.ToString(ViewState["RES_LBL_MODJOBS_ACTIVE"]), "A");
                        ListItem StatusEnrollmentClosed = new ListItem(Convert.ToString(ViewState["RES_LBL_ENROLLMENTCLOSED"]), "E");
                        ListItem StatusSiteClosed = new ListItem(Convert.ToString(ViewState["RES_LBL_SITECLOSED"]), "C");
                        Label lblSiteStatus = (Label)e.Row.Cells[5].FindControl("lblSiteStatus");
                        lblSiteStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                      

                        if (lblSiteStatus.Text.Trim() == "ACTIVE")
                        {
                            ddlStatus.Items.Add(StatusActive);
                            ddlStatus.Items.Add(StatusEnrollmentClosed);
                            ddlStatus.Items.Add(StatusSiteClosed);
                            ddlStatus.SelectedValue = "A";
                        }
                        else if (lblSiteStatus.Text.Trim() == "ENROLLMENT CLOSED")
                        {
                            ddlStatus.Items.Add(StatusActive);
                            ddlStatus.Items.Add(StatusEnrollmentClosed);
                            ddlStatus.Items.Add(StatusSiteClosed);
                            ddlStatus.SelectedValue = "E";
                        }
                        else if (lblSiteStatus.Text.Trim() == "SITE CLOSED")
                        {
                            ddlStatus.Items.Add(StatusSiteClosed);
                            ddlStatus.SelectedValue = "C";
                            imgBtnEdit.Style.Add("display", "none");
                        }

                        else if (lblSiteStatus.Text.Trim() == "OPEN")
                        {
                            ddlStatus.Items.Add(StatusOpen);
                            ddlStatus.Items.Add(StatusSiteClosed);                           
                            ddlStatus.SelectedValue = "O";
                        }
                        else if (lblSiteStatus.Text.Trim() == string.Empty)
                        {
                            ddlStatus.Visible = false;
                            imgBtnSave.Style.Add("display", "none");
                        }
                        if (hinhSubjectFlag.Value == "Y")
                        {
                            if (lnkOptions.Text == Convert.ToString(ViewState["RES_LBL_SELETOPTIONALSECTIONS"]))
                            {
                                lnkOptions.Text = "";
                                lblOptions.Text = "";
                            }
                            lnkOptions.Enabled = false;
                            lnkOptions.OnClientClick = "return false";                          
                        }
                        if (Convert.ToString(ViewState["ModifySitePermission"]) != "1")
                            imgBtnEdit.Style.Add("display", "none");                      
                        
                        imgBtnEdit.Attributes.Add("onclick", "javascript:return btnSaveCancelShow('" + lblOptions.ClientID + "','" + lnkOptions.ClientID + "','" + ddlStatus.ClientID + "','" + lblSiteStatus.ClientID + "','" + txtInvestigatorName.ClientID + "','" + lblInvestigatorName.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "');");
                        imgBtnCancel.Attributes.Add("onclick", "javascript:return btnEditShow('" + lblOptions.ClientID + "','" + lnkOptions.ClientID + "','" + ddlStatus.ClientID + "','" + lblSiteStatus.ClientID + "','" + txtInvestigatorName.ClientID + "','" + lblInvestigatorName.ClientID + "','" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "');");
                        lnkOptions.Attributes.Add("onclick", "javascript:return openOptionalSection('" + lnkOptions.ClientID + "','" + hinhOptions.ClientID + "','" + imgBtnSave.ClientID + "');");
                        ddlStatus.Attributes.Add("onchange", "javascript:return openStatusWindow('" + ddlStatus.ClientID + "','" + lblSiteStatus.ClientID + "','" + imgBtnSave.ClientID + "');");
                    }
                }
            }
            catch (Exception ExdbgSiteListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgSiteListRowDataBound);
            }            
        }

        protected void dbgSiteList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            string lstrOptionalSections = string.Empty;
            string lstrError = string.Empty;
          
            try
            {             
              
                Site objSiteList = new Site();
                if (e.CommandName.Equals("SAVESITE"))
                {               
                    GridViewRow row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                    DropDownList ddlStatus = (DropDownList)row.Cells[5].FindControl("ddlStatus");
                    Label lblSiteStatus = (Label)row.Cells[5].FindControl("lblSiteStatus");                    
                    HiddenField hinhOptions = (HiddenField)row.Cells[4].FindControl("hinhOptions");
                    HiddenField hinhOptionalSections = (HiddenField)row.Cells[4].FindControl("hinhOptionalSections");
                    Label lblInvestigatorName = (Label)row.Cells[6].FindControl("lblInvestigatorName");
                    TextBox txtInvestigatorName = (TextBox)row.Cells[6].FindControl("txtInvestigatorName");
                    lstrOptionalSections = hinhOptions.Value;
                    if (ddlStatus.SelectedItem.Text.Trim() == lblSiteStatus.Text.Trim() && hinhOptions.Value == hinhOptionalSections.Value && txtInvestigatorName.Text == lblInvestigatorName.Text)
                         ScriptManager.RegisterStartupScript(this,typeof(Page),"Alert","<script>alert('" + Convert.ToString(ViewState["RES_MSG_NOCHANGESMADEDOT"]) + "');</script>",false); 
                        
                    else
                    {
                        bool lblnRetVal = objSiteList.UpdateSiteStatus(strTrialName, Convert.ToInt32(e.CommandArgument), ddlStatus.SelectedValue, lstrOptionalSections, txtInvestigatorName.Text, ref lstrError);
                        if (!lblnRetVal)
                            lblMessage.Text = Convert.ToString(ViewState["RES_MSG_ERRUPDATINGPATIENT"]) + lstrError;
                        else
                            ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_STATUSUPDATEDSUCCESS"]) + "');</script>", false);                            
                    }
                    GetSiteList(Convert.ToInt32(ViewState["intCurrentPage"]));
                }
                if (e.CommandName.Equals("DELETESITE"))
                {
                    GridViewRow clickedRow = ((ImageButton)e.CommandSource).NamingContainer as GridViewRow;
                    DeleteSite(Convert.ToInt32(e.CommandArgument));
                    GetSiteList(Convert.ToInt32(ViewState["intCurrentPage"]));
                }
            }
            catch (Exception ExRowCommand)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExRowCommand);
            }
        }

        #region "Delete Sites"
        private bool DeleteSite(int SiteID)
        {
            bool lblnResult = true;
            string lstrMessage = string.Empty;
            try
            {
                CoreLibrary.Site objSite = new CoreLibrary.Site();
                lblnResult = objSite.DeleteSite(strLanguage, SiteID.ToString(), ref  lstrMessage);
                if (lstrMessage == string.Empty)
                    lstrMessage = Convert.ToString(ViewState["RES_MSG_DELETESITES"]);
                ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + lstrMessage + "');</script>", false);                
            }
            catch (Exception ExDeleteSite)
            {
                lblnResult = false;              
                AccLogHandler.LogException(strTrialName, ExDeleteSite);
            }
            return lblnResult;
        }
        #endregion
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the list
        Author : PRAKASH NATARAJAN
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgSiteList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the list
        Author : PRAKASH NATARAJAN
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] lstrSortColumns = null;
            string lstrSortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (lstrSortAttribute != String.Empty)
            {
                lstrSortColumns = lstrSortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (lstrSortAttribute.IndexOf(e.SortExpression) > 0 || lstrSortAttribute.StartsWith(e.SortExpression))
                lstrSortAttribute = ModifySortExpression(lstrSortColumns, e.SortExpression);
            else
                lstrSortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = lstrSortAttribute;
            return lstrSortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the list
        Author : PRAKASH NATARAJAN
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetSiteList(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the list
        Author : PRAKASH NATARAJAN
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string lstrAscSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string lstrDescSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int intLoop = 0; intLoop < sortColumns.Length; intLoop++)
            {
                if (lstrAscSortExpression.Equals(sortColumns[intLoop]))
                    sortColumns[intLoop] = lstrDescSortExpression;
                else if (lstrDescSortExpression.Equals(sortColumns[intLoop]))
                    sortColumns[intLoop] = lstrAscSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : PRAKASH NATARAJAN
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int intLoop = 0; intLoop < sortColumns.Length; intLoop++)
            {
                if (sortColumns[intLoop].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = intLoop + 1;
                    pstrSortOrder = sortColumns[intLoop].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : PRAKASH NATARAJAN
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */     
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] lstrSortColumns = pstrSortExpression.Split(',');
            string lstrFlag = string.Empty;
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                LinkButton lnkHeaderSiteID = (LinkButton)dbgRow.Cells[i].FindControl("lnkHeaderSiteID");
                LinkButton lnkHeaderSiteName = (LinkButton)dbgRow.Cells[i].FindControl("lnkHeaderSiteName");
                LinkButton lnkHeaderVersion = (LinkButton)dbgRow.Cells[i].FindControl("lnkHeaderVersion");                              
                int indx = 0;
                lstrFlag = "0";
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                    {
                        lstrFlag = "1";
                        break;
                    }
                    indx++;
                }

                if (lstrFlag == "1")
                {
                    if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string lstrSortOrder;
                        int lintSortOrderNo;
                        string lstrColumn = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                        SearchSortExpression(lstrSortColumns, lstrColumn, out lstrSortOrder, out lintSortOrderNo);
                        if (lintSortOrderNo > 0)
                        {
                            if (lstrSortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                            }
                            else if (lstrSortOrder.Equals("DESC"))
                            {
                                System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                                imgDown.ImageUrl = "~/images/SortDown.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                            }
                        }
                    }
                }
            }
        }
   
        #endregion "Sorting Methods"

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }        

        private void Filter()
        {            
            string lstrSiteIDSearchText = string.Empty;
            string lstrSiteNameSearchText = string.Empty;
            string lstrVersionIDSearchText = string.Empty;
            string lstrSiteTypeSearchText = string.Empty;
            string lstrStatus = string.Empty;
            string lstrversionID = string.Empty;
            string lstrInvNameSearchText = string.Empty;

            GridViewRow gvRow = dbgSiteList.HeaderRow;
            TextBox txtsiteid = (TextBox)gvRow.Cells[0].FindControl("txtsiteid");
            TextBox txtsitename = (TextBox)gvRow.Cells[1].FindControl("txtsitename");
            TextBox txtversionid = (TextBox)gvRow.Cells[2].FindControl("txtversionid");
            TextBox txtSiteType = (TextBox)gvRow.Cells[3].FindControl("txtSiteType");           
            DropDownList ddlStatusHeader = (DropDownList)gvRow.Cells[5].FindControl("ddlStatusHeader");
            TextBox txtInvName = (TextBox)gvRow.Cells[6].FindControl("txtInvName");

            ViewState["SiteIDText"] = "";
            ViewState["SiteNameText"] = "";
            ViewState["VersionIDText"] = "";
            ViewState["TypeText"] = "";
            ViewState["InvNameText"]="";

            if (txtsiteid.Text.Trim() != "")
            {
                lstrSiteIDSearchText = txtsiteid.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(SITEIDENTIFIER) like lower('" + lstrSiteIDSearchText + "') ";
                ViewState["SiteIDText"] = txtsiteid.Text;
            }
            if (txtsitename.Text.Trim() != "")
            {
                lstrSiteNameSearchText = txtsitename.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(SITENAME) like lower('" + lstrSiteNameSearchText + "') ";
                ViewState["SiteNameText"] = txtsitename.Text;
            } 
            if (txtSiteType.Text.Trim() != string.Empty)
            {
                lstrSiteTypeSearchText = txtSiteType.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(SITETYPE) like lower('" + lstrSiteTypeSearchText + "') ";
                ViewState["TypeText"] = txtSiteType.Text;
            }
            if (txtInvName.Text.Trim() != string.Empty)
            {
                lstrInvNameSearchText = txtInvName.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(INVNAME) like lower('" + lstrInvNameSearchText + "') ";
                ViewState["InvNameText"] = txtInvName.Text;
            }
            lstrversionID = txtversionid.Text.ToLower();

            if (txtversionid.Text.Trim() != "")
            {
                if (lstrversionID == "x")
                {
                    lstrVersionIDSearchText = txtversionid.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and ( SITECRFVERSION IS NULL)";
                }
                else
                {
                    lstrVersionIDSearchText = txtversionid.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and ( SITECRFVERSION like '" + lstrVersionIDSearchText + "')";
                }
                ViewState["VersionIDText"] = txtversionid.Text;
            }
            if (ddlStatusHeader.SelectedIndex > 0)
            {
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and ( STATUS ='" + ddlStatusHeader.SelectedValue + "')";
            }
            ViewState["ddlStatusHeader"] = ddlStatusHeader.SelectedValue;

            lstrStatus = Convert.ToString(ViewState["Selected"]);
            if (lstrStatus.ToUpper() != "ALL")
            {
                if (strAdditionalWhereCondition.Length > 0)
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and STATUS in (" + lstrStatus + ") ";
                else
                    strAdditionalWhereCondition = " and STATUS in (" + lstrStatus + ") ";
            }
                        
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            
        }

        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["SiteIDText"] = string.Empty;
            ViewState["SiteNameText"] = string.Empty;
            ViewState["VersionIDText"] = string.Empty;
            ViewState["ddlStatusHeader"] = string.Empty;
            ViewState["TypeText"] = string.Empty;
            ViewState["InvNameText"] = string.Empty;
            chkAll.Checked = true;
            chkActive.Checked = false;
            chkEnrollmentClosed.Checked = false;
            chkOpen.Checked = false;
            chkSiteClosed.Checked = false;
            ViewState["Selected"] = "ALL";
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }

        protected void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkOpen_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkActive_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkEnrollmentClosed_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkSiteClosed_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        private void SetFilterStatus()
        {
            string lstrStatus = string.Empty;
            string lstrPreviousStatus = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            try
            {
                lstrPreviousStatus = Convert.ToString(ViewState["Selected"]).ToUpper();
                if (chkOpen.Checked)
                    lstrStatus = "'O',";
                if (chkActive.Checked)
                    lstrStatus = lstrStatus + "'A',";
                if (chkEnrollmentClosed.Checked)
                    lstrStatus = lstrStatus + "'E',";
                if (chkSiteClosed.Checked)
                    lstrStatus = lstrStatus + "'C',";
                lstrStatus = lstrStatus.TrimEnd(',');
                if (lstrStatus == "'O','A','E','C'" || lstrStatus == string.Empty)
                {
                    lstrStatus = "ALL";
                    chkAll.Checked = true;
                    chkOpen.Checked = false;
                    chkActive.Checked = false;
                    chkEnrollmentClosed.Checked = false;
                    chkSiteClosed.Checked = false;
                }
                else
                {
                    if (lstrPreviousStatus != "ALL" && chkAll.Checked == true)
                    {
                        chkAll.Checked = true;
                        chkOpen.Checked = false;
                        chkActive.Checked = false;
                        chkEnrollmentClosed.Checked = false;
                        chkSiteClosed.Checked = false;
                        lstrStatus = "ALL";
                    }
                    else
                        chkAll.Checked = false;
                }
                ViewState["Selected"] = lstrStatus;
            }
            catch (Exception ExSetFilterStatus)
            {
                AccLogHandler.LogException(strTrialName, ExSetFilterStatus);
            }
        }

        private void GetSelectedStatus()
        {
            try
            {
                strSearchValue = string.Empty;
                if (Convert.ToString(ViewState["Selected"]) == string.Empty)
                    ViewState["Selected"] = "ALL";
                strSearchValue = Convert.ToString(ViewState["Selected"]);


                if (strSearchValue == "" || strSearchValue == "ALL")
                {
                    chkAll.Checked = true;
                }
                else
                {
                    chkAll.Checked = false;
                    string[] strarrStatus = strSearchValue.Split(',');
                    for (int iStatus = 0; iStatus < strarrStatus.Length; iStatus++)
                    {
                        if (strarrStatus[iStatus] == "'O'")
                            chkOpen.Checked = true;
                        if (strarrStatus[iStatus] == "'A'")
                            chkActive.Checked = true;
                        if (strarrStatus[iStatus] == "'E'")
                            chkEnrollmentClosed.Checked = true;
                        if (strarrStatus[iStatus] == "'C'")
                            chkSiteClosed.Checked = true;
                    }
                }
            }
            catch (Exception ExGetSelectedStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetSelectedStatus);
            }
        }
    }
}