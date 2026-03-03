/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : MarkComplete.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the users list as Addressbook
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 27-Nov-2015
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
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Subjects
{
    public partial class MarkComplete : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        DBHelper objDBHelperSites = null;
        string strJScript = string.Empty;
        public int intChecked = 0;
        public string strHeaderCheckBoxName = string.Empty;
        public string strColor = string.Empty;
        VisitManagement objVisit = new VisitManagement();
        DataTable dtblVisits = new DataTable();
        DataTable dtblVisitSections = new DataTable();
        string strMarkPermission = string.Empty;
        public static bool bNotAllSectionPermission = false;
        protected void Page_Load(object sender, EventArgs e)
        {
            strColor = Convert.ToString(Session["COLOR"]);
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strRoleID = Convert.ToString(Session["RoleID"]);
            CoreLibrary.Login objLogin = new CoreLibrary.Login();
            bool blnStatus = false;
            blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
            if (!blnStatus)
            {
                Session["TranID"] = "CTP004";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                return;
            }
            Initialize();
            hinhValueLoadType.Value = "Inside";
            GetPermissions();
            if (!IsPostBack)
            {
                hinhValueLoadType.Value = "OnLoad";
                ViewState["intCurrentPage"] = intCurrentPage;
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Localization();
                GetInCompleteSubjectList(1);
            }
            GetPermissions();
            cmdMarkComplete.Attributes.Add("onclick", "javascript:return fnMarkComplete('" + Convert.ToString(ViewState["RES_MSG_PLZSELETATLEASTONEUSER"]) + "');");
            //cmdClose.Attributes.Add("onclick", "javascript:return fnClose('" + ViewState["MsgCancel"].ToString() + "');");
            lblSelectedSubjects.Text = Convert.ToString(ViewState["SELECTEDUSERS"]);
            if (Convert.ToString(ViewState["strMarkPermission"]) == "0")
            {
                pnlSubject.Visible = false;
                pnlMessage.Visible = true;
            }
            else
            {
                pnlSubject.Visible = true;
                pnlMessage.Visible = false;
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetInCompleteSubjectList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (!IsPostBack)
                {
                    if (Request.QueryString["FromPage"] != null)
                        ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                    ViewState["PageType"] = string.Empty;
                    if (Request.QueryString["PageType"] != null)
                        ViewState["PageType"] = Request.QueryString["PageType"].ToString();


                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["UserIds"] != null)
                        hinhCRFObjectIDs.Value = Request.QueryString["UserIds"].ToString();
                    if (hinhCRFObjectIDs.Value != string.Empty)
                        hinhCRFObjectIDs.Value = hinhCRFObjectIDs.Value + ",";
                    if (Request.QueryString["UserNames"] != null)
                        hinhSubjects.Value = Request.QueryString["UserNames"].ToString();
                    if (hinhSubjects.Value != string.Empty)
                        hinhSubjects.Value = hinhSubjects.Value + ",";
                    hinhCRFObjectIDs.Value = hinhSubjects.Value;
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strTrialName, exInitialize);
            }
            finally
            {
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
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[28];
                strarrResourceId[0] = "RES_LBL_SUBJECTLISTPAGETITLE";
                strarrResourceId[1] = "RES_IMG_SUBJECTLEFTTOP_TTIP_SUBJECTLIST";
                strarrResourceId[2] = "RES_LNK_SUBJECTS";
                strarrResourceId[3] = "RES_LBL_TEXT1";
                strarrResourceId[4] = "RES_LBL_TEXT2";
                strarrResourceId[5] = "RES_LBL_FILTER";
                strarrResourceId[6] = "RES_BTN_CLOSE";
                strarrResourceId[7] = "RES_LBL_SUBJECTID";
                strarrResourceId[8] = "RES_LBL_WILDCARDSEARCH";
                strarrResourceId[9] = "RES_LNK_SUBJECTS";
                strarrResourceId[10] = "RES_RRUN_SELIDNOTFOUND_I";
                strarrResourceId[11] = "RES_LBL_SUBJECTINITIALS";
                strarrResourceId[12] = "RES_TRMLIST_MRKCCOMPLETE_TT";
                strarrResourceId[13] = "RES_MSG_DOYOUWANTTOCANCEL";
                strarrResourceId[14] = "RES_LBL_RESET";
                strarrResourceId[15] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[16] = "RES_MSG_SELECTSUBJECT";
                strarrResourceId[17] = "RES_LBL_SUBJETSTATUS";
                strarrResourceId[18] = "RES_LBL_SITE";
                strarrResourceId[19] = "RES_BTN_SAVE";
                strarrResourceId[20] = "RES_LBL_INCOMPLETESUBJECT";
                strarrResourceId[21] = "RES_LBL_MARKEDSUBJECTS";
                strarrResourceId[22] = "RES_LBL_BULKMARKCOMPLETEDSUBJECTS";
                strarrResourceId[23] = "RES_LBL_BULKMARKRESTREDSUBJECTS";
                strarrResourceId[24] = "RES_LBL_RESTORE";
                strarrResourceId[25] = "RES_MSG_NOREQUIREDPRIVILEGE";
                strarrResourceId[26] = "RES_LBL_BULKMARKCOMPLETEDSECTION";
                strarrResourceId[27] = "RES_LBL_BULKMARKCOMPLETEDVISIT";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString(); ;
                ViewState["MarkCompleteTitle"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdShow.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdMarkComplete.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                //cmdClose.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJECTID"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MsgCancel"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["SELECTEDUSERS"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                //dbgSubjectList.Columns[2].HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJECTINITIALS"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                //dbgSubjectList.Columns[1].HeaderText = Convert.ToString(ViewState["RES_LBL_SUBJECTID"]);

                dbgSubjectList.EmptyDataText = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELETATLEASTONEUSER"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBJETSTATUS"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SITE"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                radInComplete.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                radRestore.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_BULKMARKCOMPLETEDSUBJECTS"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_BULKMARKRESTREDSUBJECTS"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["MarkComplete"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["MarkCompleteRestore"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                lblMsgStatus.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_BULKMARKCOMPLETEDSECTION"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_BULKMARKCOMPLETEDVISIT"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, exLocalization);
            }
            finally
            {
                dtblResources.Dispose();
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
            DataTable dtblRole = null;
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2125");
                if (dtblRole.Rows.Count > 0)
                {
                    strMarkPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["strMarkPermission"] = strMarkPermission;
                }
                bNotAllSectionPermission = objRole.IsRoleHaveFormAccess(strTrialName, strRoleID);
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                {
                    dtblRole.Dispose();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetInCompleteSubjectList
        Description : This Method is used to get incomplete status subject list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetInCompleteSubjectList(int pIntCurrentPage)
        {
            DataTable dtblSubjects = new DataTable();
            string strResourceDesc = string.Empty;
            string strUserIds = hinhSubjects.Value.TrimEnd(',');
            string[] strarrUserIds = strUserIds.Split(',');
            char lchrSelected = 'M';
            if (radRestore.Checked)
                lchrSelected = 'R';
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                Subject objSubjects = new Subject();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblSubjects = objSubjects.GetInCompleteSubjectList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), intStartNum, intEndNum, ref intTotalRecords, strLoginID, lchrSelected);
                lblMarkCompleteHeading.Text = Convert.ToString(ViewState["MarkCompleteTitle"]) + " (" + intTotalRecords.ToString() + ")";
                //lblUsersFound.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USERSFOUND", ref strResourceDesc) + " : " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                objDBHelperSites = new DBHelper(strTrialName);
                dbgSubjectList.DataSource = dtblSubjects;
                dbgSubjectList.DataBind();
                if (dtblSubjects.Rows.Count == intChecked && dtblSubjects.Rows.Count != 0)
                {
                    CheckBox chkHeader = (CheckBox)dbgSubjectList.HeaderRow.Cells[0].FindControl("chkHeader");
                    chkHeader.Checked = true;
                }
                if (dtblSubjects.Rows.Count == 0)
                    cmdMarkComplete.Visible = false;
                else
                {
                    if (radRestore.Checked)
                        cmdMarkComplete.Visible = false;
                    else
                        cmdMarkComplete.Visible = true;
                }
            }
            catch (Exception exGetUserList)
            {
                AccLogHandler.LogPageException(strTrialName, exGetUserList);
            }
            finally
            {
                dtblSubjects.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterUsers
        Description : This Method is used to filter the user list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterUsers()
        {
            strAdditionalWhereCondition = string.Empty;
            string strUserSearchText = string.Empty;
            string strStatus = string.Empty;
            GridViewRow gvRow = dbgSubjectList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtSearchSite = (TextBox)gvRow.Cells[1].FindControl("txtSearchSite");
                if (txtSearchSite.Text.Trim() != string.Empty)
                {
                    strUserSearchText = txtSearchSite.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(SITEIDENTIFIER) like upper('" + strUserSearchText + "') ";
                }
                ViewState["txtSearchSite"] = txtSearchSite.Text.Trim();
                TextBox txtSearchSubject = (TextBox)gvRow.Cells[2].FindControl("txtSearchSubject");
                if (txtSearchSubject.Text.Trim() != string.Empty)
                {
                    strUserSearchText = txtSearchSubject.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and (upper(SUBJECTID) like upper('" + strUserSearchText + "') OR upper(SCREENINGID) like upper('" + strUserSearchText + "')) ";
                }
                ViewState["txtSearchSubject"] = txtSearchSubject.Text.Trim();
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;


            cmdMarkComplete.Text = Convert.ToString(ViewState["MarkComplete"]);
            GetInCompleteSubjectList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void dbgSubjectList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strUserIds = hinhCRFObjectIDs.Value.TrimEnd(',');
            string[] strarrUserIds = strUserIds.Split(',');
            int i = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Image imgDivSubject = (Image)e.Row.Cells[0].FindControl("imgDivSubject");
                    HiddenField hinhCRFObjectID = (HiddenField)e.Row.Cells[1].FindControl("hinhCRFObjectID");
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    Label lblSiteIdentifierHeader = (Label)e.Row.Cells[1].FindControl("lblSiteIdentifierHeader");
                    TextBox txtSearchSite = (TextBox)e.Row.Cells[1].FindControl("txtSearchSite");
                    txtSearchSite.Text = Convert.ToString(ViewState["txtSearchSite"]);
                    Label lblSubjectIDHeader = (Label)e.Row.Cells[2].FindControl("lblSubjectIDHeader");
                    TextBox txtSearchSubject = (TextBox)e.Row.Cells[2].FindControl("txtSearchSubject");
                    txtSearchSubject.Text = Convert.ToString(ViewState["txtSearchSubject"]);
                    Label lblSubjectInitialHeader = (Label)e.Row.Cells[3].FindControl("lblSubjectInitialHeader");
                    Label lblSubjectStatusHeader = (Label)e.Row.Cells[4].FindControl("lblSubjectStatusHeader");
                    lblSiteIdentifierHeader.Text = Convert.ToString(ViewState["RES_LBL_SITE"]);
                    lblSubjectIDHeader.Text = Convert.ToString(ViewState["RES_LBL_SUBJECTID"]);
                    lblSubjectInitialHeader.Text = Convert.ToString(ViewState["RES_LBL_SUBJECTINITIALS"]);
                    lblSubjectStatusHeader.Text = Convert.ToString(ViewState["RES_LBL_SUBJETSTATUS"]);
                    strHeaderCheckBoxName = chkHeader.ClientID;
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgSubjectList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    chkHeader.Visible = true;
                    if (bNotAllSectionPermission)
                        chkHeader.Enabled = false;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Image imgDivSubject = (Image)e.Row.Cells[0].FindControl("imgDivSubject");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhCRFObjectID = (HiddenField)e.Row.Cells[0].FindControl("hinhCRFObjectID");
                    Label lblSiteIdentifier = (Label)e.Row.Cells[1].FindControl("lblSiteIdentifier");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[1].FindControl("hinhSiteID");
                    Label lblSubjectID = (Label)e.Row.Cells[2].FindControl("lblSubjectID");
                    Label lblSubjectInitials = (Label)e.Row.Cells[3].FindControl("lblSubjectInitials");
                    Label lblSubjectStatus = (Label)e.Row.Cells[4].FindControl("lblSubjectStatus");
                    GridView dbgVisits = (GridView)e.Row.Cells[5].FindControl("dbgVisits");
                    dbgVisits.ShowHeader = false;
                    lblSiteIdentifier.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lblSubjectInitials.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTINITIALS"));
                    lblSubjectStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTSTATUS"));
                    hinhCRFObjectID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    imgDivSubject.ID = "img" + hinhCRFObjectID.Value;
                    imgDivSubject.ImageUrl = "../Images/nodeclose.png";
                    imgDivSubject.Attributes.Add("onclick", "javascript:return divexpandcollapse('div" + hinhCRFObjectID.Value + "','" + imgDivSubject.ClientID + "')");
                    string lstrQueryCount = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QRYCOUNT"));
                    chkSelect.Visible = true;
                    chkSelect.Attributes.Add("onclick", "javascript:return AddSubject('" + hinhCRFObjectID.Value + "','" + lblSubjectID.Text + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgSubjectList.ClientID + "','" + lstrQueryCount + "')");
                    for (i = 0; i < strarrUserIds.Length; i++)
                    {
                        if (strarrUserIds[i].Trim() == hinhCRFObjectID.Value)
                        {
                            chkSelect.Checked = true;
                            intChecked = intChecked + 1;
                        }
                    }
                    char lchrSelected = 'M';
                    if (radRestore.Checked)
                        lchrSelected = 'R';
                    if (bNotAllSectionPermission)
                        chkSelect.Enabled = false;
                    objVisit.GetSubjectVisitsToMarkComplete(strTrialName, hinhCRFObjectID.Value, lchrSelected, ref dtblVisits, strRoleID);
                    dbgVisits.DataSource = dtblVisits;
                    dbgVisits.DataBind();
                }
            }
            catch (Exception exdbgUserListRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, exdbgUserListRowDataBound);
            }
            finally
            {
            }
        }

        protected void dbgVisits_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblVisitHeader = (Label)e.Row.Cells[1].FindControl("lblVisitHeader");
                    lblVisitHeader.Text = Convert.ToString(ViewState["VisitHeader"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Image imgDivVisit = (Image)e.Row.Cells[0].FindControl("imgDivVisit");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkVisit");
                    GridView dbgSections = (GridView)e.Row.Cells[2].FindControl("dbgSections");
                    dbgSections.ShowHeader = false;
                    HiddenField hinhCRFObjectID = (HiddenField)e.Row.Cells[1].FindControl("hinhCRFObjectID");
                    HiddenField hinhVisitID = (HiddenField)e.Row.Cells[1].FindControl("hinhVisitID");
                    Label lblVisitName = (Label)e.Row.Cells[1].FindControl("lblVisitName");
                    lblVisitName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME"));
                    hinhCRFObjectID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    hinhVisitID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITID"));
                    imgDivVisit.ID = "img" + hinhCRFObjectID.Value + hinhVisitID.Value;
                    imgDivVisit.ImageUrl = "../Images/nodeclose.png";
                    imgDivVisit.Attributes.Add("onclick", "javascript:return divexpandcollapse('div" + hinhCRFObjectID.Value.ToString() + hinhVisitID.Value.ToString() + "','" + imgDivVisit.ClientID + "')");
                    char lchrSelected = 'M';
                    if (radRestore.Checked)
                        lchrSelected = 'R';
                    if (bNotAllSectionPermission)
                        chkSelect.Enabled = false;
                    objVisit.GetVisitSectionsToMarkComplete(strTrialName, hinhCRFObjectID.Value, hinhVisitID.Value, lchrSelected, ref dtblVisitSections, strRoleID);
                    dbgSections.DataSource = dtblVisitSections;
                    dbgSections.DataBind();
                    if (!(dtblVisitSections != null && dtblVisitSections.Rows.Count > 0))
                        e.Row.Visible = false;

                }
            }
            catch (Exception ExdbgVisits)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgVisits);
            }
        }
        protected void dbgSections_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblSectionHeader = (Label)e.Row.Cells[1].FindControl("lblSectionHeader");
                    lblSectionHeader.Text = Convert.ToString(ViewState["SectionHeader"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Image imgDivVisit = (Image)e.Row.Cells[0].FindControl("imgDivVisit");
                    HiddenField hinhCRFObjectID = (HiddenField)e.Row.Cells[1].FindControl("hinhCRFObjectID");
                    HiddenField hinhVisitID = (HiddenField)e.Row.Cells[1].FindControl("hinhVisitID");
                    HiddenField hinhSectionID = (HiddenField)e.Row.Cells[1].FindControl("hinhSectionID");
                    Label lblSectionName = (Label)e.Row.Cells[1].FindControl("lblSectionName");
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL"));
                    hinhCRFObjectID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    hinhVisitID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITID"));
                    hinhSectionID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                }
            }
            catch (Exception ExdbgVisits)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgVisits);
            }
        }
        protected void cmdShow_Click(object sender, EventArgs e)
        {
            FilterUsers();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description : This Method is used to reset the selection
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["txtSearchSubject"] = string.Empty;
            ViewState["txtSearchSite"] = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            radInComplete.Checked = true;
            radRestore.Checked = false;
            GetInCompleteSubjectList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdMarkComplete_Click(object sender, EventArgs e)
        {
            try
            {
                UpdateMarkCompleteStatus();
                hinhCRFObjectIDs.Value = string.Empty;
                hinhSubjects.Value = string.Empty;
                GetInCompleteSubjectList(1);
            }
            catch (Exception ExcmdMarkComplete)
            {
                AccLogHandler.LogPageException(strTrialName, ExcmdMarkComplete);
            }
        }

        private void UpdateMarkCompleteStatus()
        {
            char lchrSelected = 'M';
            string lstrComments = Convert.ToString(ViewState["RES_LBL_BULKMARKCOMPLETEDSUBJECTS"]);
            Subject objSubject = new Subject();
            string lstrDeviceType = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
            string lstrCrfObjectIDs = string.Empty;
            string lstrSubjectVisits = string.Empty;
            string lstrSubjectSections = string.Empty;
            string lstrCRFObjectID = string.Empty;
            string lstrVisitID = string.Empty;
            string lstrSectionID = string.Empty;
            int intvstid;
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            try
            {
                if (radRestore.Checked)
                {
                    lchrSelected = 'R';
                    lstrComments = Convert.ToString(ViewState["RES_LBL_BULKMARKRESTREDSUBJECTS"]);
                }

                objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                foreach (GridViewRow dbgSubjectRow in dbgSubjectList.Rows)
                {
                    CheckBox chkSelectSubject = ((CheckBox)dbgSubjectRow.FindControl("chkSelect"));
                    GridView dbgVisits = ((GridView)dbgSubjectRow.FindControl("dbgVisits"));
                    lstrCRFObjectID = ((HiddenField)dbgSubjectRow.FindControl("hinhCRFObjectID")).Value.Trim();
                    if (chkSelectSubject.Checked)
                        lstrCrfObjectIDs = lstrCrfObjectIDs + lstrCRFObjectID + ",";
                    else
                    {
                        objConn = objDBHelper.GetConnObject();
                        objTrans = objConn.BeginTransaction();
                        lstrSubjectVisits = string.Empty;
                        foreach (GridViewRow dbgVisitRow in dbgVisits.Rows)
                        {
                            CheckBox chkVisit = ((CheckBox)dbgVisitRow.FindControl("chkVisit"));
                            GridView dbgSections = ((GridView)dbgVisitRow.FindControl("dbgSections"));
                            lstrVisitID = ((HiddenField)dbgVisitRow.FindControl("hinhVisitID")).Value.Trim();
                            intvstid = Convert.ToInt16(lstrVisitID);
                            if (chkVisit.Checked)
                            {
                                lstrSubjectVisits = lstrSubjectVisits + lstrVisitID + ",";
                            }
                            else
                            {
                                lstrSubjectSections = string.Empty;
                                foreach (GridViewRow dbgSectionRow in dbgSections.Rows)
                                {
                                    CheckBox chkSection = ((CheckBox)dbgSectionRow.FindControl("chkSection"));
                                    lstrSectionID = ((HiddenField)dbgSectionRow.FindControl("hinhSectionID")).Value.Trim();
                                    if (chkSection.Checked)
                                        lstrSubjectSections = lstrSubjectSections + lstrSectionID + ",";
                                }
                                if (lstrSubjectSections.Trim() != string.Empty)
                                {
                                    lstrSubjectSections = lstrSubjectSections.Trim().TrimEnd(',');
                                    objSubject.BulkSubjectSectionMarkComplete(strTrialName, strLoginID, strLanguage, lstrDeviceType, lstrCRFObjectID, lstrVisitID, lstrSubjectSections, lchrSelected, Convert.ToString(ViewState["RES_LBL_BULKMARKCOMPLETEDSECTION"]), objDBHelper, objTrans);
                                    objSubject.UpdateSubjectStatusForMarkComplete(strTrialName, lstrCRFObjectID, intvstid, objDBHelper, objTrans);

                                }
                            }
                        }
                        if (lstrSubjectVisits.Trim() != string.Empty)
                        {
                            lstrSubjectVisits = lstrSubjectVisits.Trim().TrimEnd(',');
                            objSubject.BulkSubjectVisitMarkComplete(strTrialName, strLoginID, strLanguage, lstrDeviceType, lstrCRFObjectID, lstrSubjectVisits, lchrSelected, Convert.ToString(ViewState["RES_LBL_BULKMARKCOMPLETEDVISIT"]), objDBHelper, objTrans);
                            objSubject.UpdateSubjectStatusForMarkComplete(strTrialName, lstrCRFObjectID, 1, objDBHelper, objTrans);
                        }
                        if (objTrans != null)
                        {
                            objTrans.Commit();
                            objConn.Close();
                            objConn.Dispose();
                            objConn = null;
                            objTrans.Dispose();
                            objTrans = null;
                        }
                    }
                }
                if (lstrCrfObjectIDs.Trim() != string.Empty)
                {
                    if (objTrans == null)
                    {
                        objConn = objDBHelper.GetConnObject();
                        objTrans = objConn.BeginTransaction();
                    }
                    lstrCrfObjectIDs = lstrCrfObjectIDs.Trim().TrimEnd(',');
                    objSubject.BulkSubjectMarkComplete(strTrialName, strLoginID, strLanguage, lstrDeviceType, lstrCrfObjectIDs, lchrSelected, Convert.ToString(ViewState["RES_LBL_BULKMARKCOMPLETEDSUBJECTS"]), objDBHelper, objTrans);
                    string[] llstrCRFObjectIDs = lstrCrfObjectIDs.Split(',');
                    objSubject.UpdateBulkSubjectStatusForMarkComplete(strTrialName, llstrCRFObjectIDs, 1, objDBHelper, objTrans);
                    objTrans.Commit();
                    objConn.Close();
                    objConn.Dispose();
                    objTrans.Dispose();
                }
            }
            catch (Exception ExMarkComplete)
            {
                if (objTrans != null)
                {
                    objTrans.Rollback();
                    objConn.Close();
                    objConn.Dispose();
                    objTrans.Dispose();
                }
                AccLogHandler.LogPageException(strTrialName, ExMarkComplete);
            }

        }
    }
}