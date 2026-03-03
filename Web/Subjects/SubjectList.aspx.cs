/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : SubjectList.aspx.cs
Type : Forum Interface 
Description : This page is used to display the subjects
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Feb-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.1         09-Aug-2018     PY              CR2151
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
using System.Web.UI.HtmlControls;

namespace Acceliant.Subjects
{
    public partial class SubjectList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        int intTotalRecords = 0;
        int intCurrentPage = 1;
        string strSearchValue = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strAdditionalWhereCondition = string.Empty;
        string strSiteSearchText = string.Empty;
        string strInvNameSearchText = string.Empty;
        string strSubjectIDSearchText = string.Empty;
        string strInitialsSearchText = string.Empty;
        string strSearchDisp = string.Empty;
        string strSiteType = string.Empty;
        string strScreeningIDSearchText = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        protected void Page_PreInit(object sender, EventArgs e)
        {
            //Session["COLOR"] = "#4a8bc3";
            //Session["Theme"] = "Default";

            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string lstrSiteIdentifier = string.Empty;
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Session["USERTIMEZONE"].ToString();
                if (Session["SUBJECTFILTER"] == null)
                    Session["SUBJECTFILTER"] = string.Empty;
                cmdMarkComplete.Attributes.Add("onclick", "javascript:return SelectSubjects();");
                DelMethodWithParam delParam = new DelMethodWithParam(GetSubjectList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                string strSearchStatus = string.Empty;
                if (Convert.ToString(Request["SearchStatus"]) != null)
                    strSearchStatus = Convert.ToString(Request["SearchStatus"]);
                if (Convert.ToString(Request["SITETYPE"]) != null)
                    strSiteType = Convert.ToString(Request["SITETYPE"]);

                GetPermissions();
                if (Convert.ToString(Request["FromPage"]) == "Home")
                {
                    lstrSiteIdentifier = Convert.ToString(Request["SiteInfo"]);
                    strAdditionalWhereCondition = "and lower(SITEIDENTIFIER) in ('" + lstrSiteIdentifier + "')";
                    ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                }
                else
                {
                    strAdditionalWhereCondition = string.Empty;
                    ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                }
                if (!IsPostBack)
                {
                    Session["SUBJECTFILTER"] = string.Empty;
                    Session["FILTERTEXT"] = string.Empty;
                    ViewState["Selected"] = string.Empty;
                    Session["Selected"] = string.Empty;
                    if (Session["CurrentPage"] == null)
                        Session["CurrentPage"] = 1;

                    Localization();
                    if (Convert.ToString(Request["ErrCode"]) == "1")
                        ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_CREATESUBJECTRESTRICTION"]) + "');</script>", false);
                    //  MessageBox.Show(Convert.ToString(ViewState["RES_MSG_CREATESUBJECTRESTRICTION"]));
                    bool blnResult = IsCRFDeployed();
                    if (blnResult == true)
                    {
                        if (strSearchValue == "ALL" || strSearchValue.Trim() == string.Empty)
                        {
                            chkAll.Checked = true;
                        }
                        else
                        {
                            Session["Selected"] = strSearchValue;

                            if (strAdditionalWhereCondition.Length > 0)
                            {
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and UPPER(SUBJECTSTATUS) IN UPPER(" + strSearchValue + ") ";
                                else
                                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and UPPER(SUBJECTSTATUS) IN (" + strSearchValue + ") ";
                            }
                            else
                            {
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strAdditionalWhereCondition = " and  UPPER(SUBJECTSTATUS) IN UPPER(" + strSearchValue + ") ";
                                else
                                    strAdditionalWhereCondition = " and  UPPER(SUBJECTSTATUS) IN (" + strSearchValue + ") ";
                            }

                            if (strSiteType != "" && strSiteType != string.Empty)
                                strAdditionalWhereCondition = strAdditionalWhereCondition + " and SITETYPE='" + strSiteType + "' ";

                            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                        }

                        if (strSearchStatus == "-1000")
                        {
                            Session["SUBJECTFILTER"] = null;
                        }
                        if (Session["SortExpression"] == null)
                            ViewState["SortExpression"] = "SITEIDENTIFIER ASC";

                        dbgSubjectList.Attributes["SortExpression"] = "SITEIDENTIFIER ASC,";
                        GetSelectedStatus();
                        GetSubjectList(Convert.ToInt32(Session["CurrentPage"]));
                    }
                }

                if (Convert.ToString(ViewState["MarkCompletePermission"]) == "1")
                    cmdMarkComplete.Visible = true;
                else
                    cmdMarkComplete.Visible = false;
                GridViewRow gvRow = dbgSubjectList.HeaderRow;
                TextBox txtsite = null;
                TextBox txtinvname = null;
                TextBox txtsubjectid = null;
                TextBox txtinitials = null;
                if (gvRow != null)
                {
                    txtsite = (TextBox)gvRow.Cells[0].FindControl("txtsite");
                    txtinvname = (TextBox)gvRow.Cells[0].FindControl("txtinvname");
                    txtsubjectid = (TextBox)gvRow.Cells[0].FindControl("txtsubjectid");
                    txtinitials = (TextBox)gvRow.Cells[0].FindControl("txtinitials");
                    cmdFilter.Attributes.Add("onclick", "javascript:return ValidateSearch('" + txtsite.ClientID + "', '" + txtinvname.ClientID + "','" + txtsubjectid.ClientID + "','" + txtinitials.ClientID + "','" + ViewState["MsgFilterNoSpecialChars"].ToString() + "')");
                }
                if (lstrSiteIdentifier != string.Empty)
                    txtsite.Text = lstrSiteIdentifier;
                if (Convert.ToString(ViewState["ScreenFailurePermission"]) != "1")
                    dbgSubjectList.Columns[9].Visible = false;

            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private bool IsCRFDeployed()
        {
            bool blnResult = true;
            try
            {
                Subject objSubject = new Subject();
                int intCount = -1;
                objSubject.IsCRFDeployed(strTrialName, ref intCount);
                if (intCount > 0)
                {
                    pnlDeployed.Visible = true;
                    pnlCRFDeployed.Visible = false;
                    pnlDeployedfilter.Visible = true;
                    blnResult = true;
                }
                else
                {
                    pnlDeployed.Visible = false;
                    pnlCRFDeployed.Visible = true;
                    pnlDeployedfilter.Visible = false;
                    lblDeployedMsg.Text = "";
                    lblDeployedMsg.Text = ViewState["CRFDeployed"].ToString();
                    blnResult = false;
                }
            }
            catch (Exception ExIsCRFDeployed)
            {
                AccLogHandler.LogException(strTrialName, ExIsCRFDeployed);
            }
            finally
            {
            }
            return blnResult;
        }
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            string strCRFPrintPermission = string.Empty;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                Role objRole = new Role();
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2109,2405,2112,2110,2104,2105,2123,2125,2201");
                if (intRoleId != 12)
                    pnlFilters.Visible = true;
                if (dtblRole.Rows.Count > 0)
                {
                    ViewState["DeletePermission"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strCRFPrintPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["LockPermission"] = dtblRole.Rows[2]["PERMISSION"].ToString();
                    ViewState["ScreenFailurePermission"] = dtblRole.Rows[3]["PERMISSION"].ToString();
                    ViewState["ViewNotes"] = dtblRole.Rows[4]["PERMISSION"].ToString();
                    ViewState["ViewAttachements"] = dtblRole.Rows[5]["PERMISSION"].ToString();
                    ViewState["FreezePermission"] = dtblRole.Rows[6]["PERMISSION"].ToString();
                    ViewState["MarkCompletePermission"] = dtblRole.Rows[7]["PERMISSION"].ToString();
                    ViewState["ViewAuditLog"] = dtblRole.Rows[8]["PERMISSION"].ToString();
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LNK_SUBJECTS", "RES_LBL_LISTCAPS", "RES_LBL_BULKPAGETITLE", "RES_LBL_BULKPRINTTITLE", "RES_LBL_INDICATESSCREENING", "RES_TRMLIST_MRKCCOMPLETE_TT", "RES_MSG_FILTERNOSPECIALCHARS" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();

                if (ViewState["SubjectVal"].ToString().ToLower() == "subject")
                {
                    ViewState["Subject"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    ViewState["Subject"] = ViewState["SubjectVal"].ToString();
                }
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblIndicatesScreening.Text = "(S) " + dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdMarkComplete.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();

                string[] strarrGridHeaderResourceId = { "RES_LBL_SITE", "RES_LBL_RPTINVESTIGATORNAME", "RES_LBL_ID", "RES_LBL_SCREENINGID", "RES_LBL_INITIALS", "RES_LBL_STATUS", "RES_LBL_QUERYPROGRESS", "RES_LBL_ENROLLMENTDATE" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                dbgSubjectList.Columns[0].HeaderText = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[1].HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[2].HeaderText = ViewState["Subject"].ToString() + " " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[3].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[4].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[5].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[6].HeaderText = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[7].HeaderText = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();

                string[] strarrResourceID = { "RES_LBL_ENTRIESFOUND", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_AUDIT", "RES_LBL_REINSTATE", "RES_LBL_ENRLSUB_DISQ", "RES_LBL_NONE", "RES_LBL_SITE", "RES_LBL_RPTINVESTIGATORNAME", "RES_LBL_ID", "RES_LBL_INITIALS", "RES_LBL_STATUS", "RES_LBL_QUERYPROGRESS", "RES_LBL_ENROLLMENTDATE", "RES_MSG_ECRFNOTAVAILABLEFORANYSITE", "RES_MSG_SUBJECTCANNOTBEADDEDATTHISTIME", "RES_LBL_SCREENINGID" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                ViewState["EntriesFound"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["NoEntries"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["Audit"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["Reinstate"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["DisQualify"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["None"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["Site"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["Invname"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["ID"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["Initails"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["Status"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["QryProgress"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["EDate"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["CRFDeployed"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString() + dtblResources.Rows[14]["RESOURCEVALUE"].ToString().Replace("%%1%%", ViewState["Subject"].ToString());
                ViewState["ScreeningID"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();

                string[] strarrResourceId = new string[11];
                strarrResourceId[0] = "RES_LBL_STATUS";
                strarrResourceId[1] = "RES_LBL_ALL";
                strarrResourceId[2] = "RES_LBL_SCREENING";
                strarrResourceId[3] = "RES_LBL_SCREENFAILURE";
                strarrResourceId[4] = "RES_LBL_ENROLLED";
                strarrResourceId[5] = "RES_LBL_COMPLETED";
                strarrResourceId[6] = "RES_LBL_SIGNATUREREQUIRED";
                strarrResourceId[7] = "RES_LBL_SIGNED";
                strarrResourceId[8] = "RES_MSG_CLOSEDSITE";
                strarrResourceId[9] = "RES_MSG_CREATESUBJECTRESTRICTION";
                strarrResourceId[10] = "RES_LBL_DELETED";
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["ALL"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["SCREENING"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["SCREENFAILURE"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["ENROLLED"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["COMPLETED"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["SIGNATUREREQUIRED"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["SIGNED"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                hinhSiteClosedMsg.Value = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_CREATESUBJECTRESTRICTION"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                chkDeleted.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();

                lblStatus.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + ": ";
                chkAll.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                chkScreening.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                chkScreenfailure.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                chkEnrollment.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                chkCompleted.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                chkSigRequired.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                chkSigned.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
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
        private void GetSubjectList(int pIntCurrentPage)
        {
            string strSearchDisp = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblSubjects = null;
            try
            {
                intCurrentPage = pIntCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;

                if (Convert.ToString(ViewState["AdditionalWhereCondition"]) != null && Convert.ToString(ViewState["AdditionalWhereCondition"]) != string.Empty)
                    Session["SUBJECTFILTER"] = Convert.ToString(ViewState["AdditionalWhereCondition"]);
                else
                {
                    if (Session["SUBJECTFILTER"] == null)
                    {
                        Session["SUBJECTFILTER"] = string.Empty;
                    }
                }

                if (ViewState["SortExpression"] != null)
                    Session["SortExpression"] = Convert.ToString(ViewState["SortExpression"]).ToString();
                else
                {
                    if (Session["SortExpression"] == null)
                    {
                        Session["SortExpression"] = string.Empty;
                    }
                }
                Subject objSubjects = new Subject();
                dtblSubjects = new DataTable();
                string strSubjectIDs = string.Empty;
                if (Convert.ToString(Session["RoleID"]) == "12")
                {
                    CoreLibrary.User objUser = new User();
                    strSubjectIDs = objUser.GetUserSiteIds(strTrialName, strLoginID);
                }
                //  if (strSubjectIDs != string.Empty)
                dtblSubjects = objSubjects.GetSubjectList(strTrialName, strLoginID, strSubjectIDs, Session["SUBJECTFILTER"].ToString(), Session["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblSubjectListHeading.Text = ViewState["Subject"].ToString() + " (" + intTotalRecords + ")";
                dbgSubjectList.EmptyDataText = ViewState["NoEntries"].ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                Session["TOTALNOOFSUBJECTS"] = Convert.ToString(intTotalRecords);
                dbgSubjectList.DataSource = dtblSubjects;
                dbgSubjectList.DataBind();
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogException(strTrialName, ExSiteList);
            }
            finally
            {
                if (dtblSubjects != null)
                    dtblSubjects.Dispose();
            }
        }
        protected void dbgSubjectList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string strResourceDesc = string.Empty;
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkSite = (LinkButton)e.Row.Cells[0].FindControl("lnkSite");
                    LinkButton lnkInvName = (LinkButton)e.Row.Cells[1].FindControl("lnkInvName");
                    LinkButton lnkSubjectID = (LinkButton)e.Row.Cells[2].FindControl("lnkSubjectID");
                    LinkButton lnkScreeningID = (LinkButton)e.Row.Cells[3].FindControl("lnkScreeningID");
                    LinkButton lnkInitials = (LinkButton)e.Row.Cells[4].FindControl("lnkInitials");
                    LinkButton lnkStatus = (LinkButton)e.Row.Cells[5].FindControl("lnkStatus");
                    LinkButton lnkQryStatus = (LinkButton)e.Row.Cells[6].FindControl("lnkQryStatus");
                    LinkButton lnkEDate = (LinkButton)e.Row.Cells[7].FindControl("lnkEDate");
                    Label lblHeaderEnrollmentDate = (Label)e.Row.Cells[7].FindControl("lblHeaderEnrollmentDate");
                    Label lblHeaderScreenFailure = (Label)e.Row.Cells[9].FindControl("lblHeaderScreenFailure");
                    lnkSite.Text = ViewState["Site"].ToString();
                    lnkInvName.Text = ViewState["Invname"].ToString();
                    lnkSubjectID.Text = ViewState["Subject"].ToString() + " " + ViewState["ID"].ToString();
                    lnkScreeningID.Text = Convert.ToString(ViewState["ScreeningID"]);
                    lnkInitials.Text = ViewState["Initails"].ToString();
                    lnkStatus.Text = ViewState["Status"].ToString();
                    lnkQryStatus.Text = ViewState["QryProgress"].ToString();
                    lnkEDate.Text = ViewState["EDate"].ToString();
                    lblHeaderScreenFailure.Text = Convert.ToString(ViewState["SCREENFAILURE"]);

                    Common objCommon = new Common();
                    string strValues = string.Empty;
                    objCommon.GetInfoFromConfigFile(strTrialName, ref strValues);
                    string[] strarrVal = strValues.Split('&');
                    lblHeaderEnrollmentDate.Text = "(" + strarrVal[6] + ")";

                    TextBox txtsite = (TextBox)e.Row.Cells[0].FindControl("txtsite");
                    TextBox txtinvname = (TextBox)e.Row.Cells[1].FindControl("txtinvname");
                    TextBox txtsubjectid = (TextBox)e.Row.Cells[2].FindControl("txtsubjectid");
                    TextBox txtScreeningID = (TextBox)e.Row.Cells[3].FindControl("txtScreeningID");
                    TextBox txtinitials = (TextBox)e.Row.Cells[4].FindControl("txtinitials");
                    DisplaySortOrderImages(Session["SortExpression"].ToString(), e.Row);
                    if (Convert.ToString(Session["FILTERTEXT"]) != string.Empty)
                    {
                        string strFilterText = Convert.ToString(Session["FILTERTEXT"]);
                        string[] strarraFilterText = strFilterText.Split('|');

                        txtsite.Text = strarraFilterText[0];
                        txtinvname.Text = strarraFilterText[1];
                        txtsubjectid.Text = strarraFilterText[2];
                        txtScreeningID.Text = strarraFilterText[3];
                        txtinitials.Text = strarraFilterText[4];

                    }
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string lstrSiteStatus = string.Empty;
                    HiddenField hinhCRFObjectID = (HiddenField)e.Row.Cells[0].FindControl("hinhCRFObjectID");
                    HiddenField hinhSiteType = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteType");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");
                    Label lblSite = (Label)e.Row.Cells[0].FindControl("lblSite");
                    Label lblInvestigatorName = (Label)e.Row.Cells[1].FindControl("lblInvestigatorName");
                    LinkButton lnkSubjectID = (LinkButton)e.Row.Cells[2].FindControl("lnkSubjectID");
                    HiddenField hinhScreeningID = (HiddenField)e.Row.Cells[2].FindControl("hinhScreeningID");
                    Label lblVersionID = (Label)e.Row.Cells[2].FindControl("lblVersionID");
                    Label lblScreeningID = (Label)e.Row.Cells[3].FindControl("lblScreeningID");
                    Label lblInitials = (Label)e.Row.Cells[4].FindControl("lblInitials");
                    HiddenField hinhStatus = (HiddenField)e.Row.Cells[5].FindControl("hinhStatus");
                    Label lblStatus = (Label)e.Row.Cells[5].FindControl("lblStatus");
                    HiddenField hinhSubQryStatus = (HiddenField)e.Row.Cells[5].FindControl("hinhSubQryStatus");
                    HiddenField hinhCodingStatus = (HiddenField)e.Row.Cells[5].FindControl("hinhCodingStatus");
                    HiddenField hinhDeleteStatus = (HiddenField)e.Row.Cells[5].FindControl("hinhDeleteStatus");
                    ImageButton imgDelete = (ImageButton)e.Row.Cells[5].FindControl("imgDelete");
                    Image imgUnDelete = (Image)e.Row.Cells[5].FindControl("imgUnDelete");
                    ImageButton imbViewDeleted = (ImageButton)e.Row.Cells[5].FindControl("imbViewDeleted");
                    ImageButton imgLock = (ImageButton)e.Row.Cells[5].FindControl("imgLock");
                    ImageButton imgUnLock = (ImageButton)e.Row.Cells[5].FindControl("imgUnLock");
                    ImageButton imgFreeze = (ImageButton)e.Row.Cells[5].FindControl("imgFreeze");
                    ImageButton imgUnFreeze = (ImageButton)e.Row.Cells[5].FindControl("imgUnFreeze");
                    HyperLink lnkDisQualify = (HyperLink)e.Row.Cells[5].FindControl("lnkDisQualify");
                    HyperLink lnkReinstate = (HyperLink)e.Row.Cells[5].FindControl("lnkReinstate");
                    Label lblQueryProcess = (Label)e.Row.Cells[6].FindControl("lblQueryProcess");
                    HyperLink lnkQueryProcess = (HyperLink)e.Row.Cells[6].FindControl("lnkQueryProcess");
                    Label lblEnrollmentDate = (Label)e.Row.Cells[7].FindControl("lblEnrollmentDate");
                    ImageButton imgNotes = (ImageButton)e.Row.Cells[8].FindControl("imgNotes");
                    ImageButton imgAttachments = (ImageButton)e.Row.Cells[8].FindControl("imgAttachments");
                    ImageButton imgAuditTrail = (ImageButton)e.Row.Cells[8].FindControl("imgAuditTrail");
                    HiddenField hinhNotes = (HiddenField)e.Row.Cells[8].FindControl("hinhNotes");
                    HiddenField hinhAttachments = (HiddenField)e.Row.Cells[8].FindControl("hinhAttachments");
                    ImageButton imgScreenFailure = (ImageButton)e.Row.Cells[9].FindControl("imgScreenFailure");
                    ImageButton imgReinstate = (ImageButton)e.Row.Cells[9].FindControl("imgReinstate");
                    lnkQueryProcess.Visible = false;
                    lblQueryProcess.Visible = false;
                    hinhCRFObjectID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                    hinhSiteType.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"));
                    hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblInvestigatorName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INVNAME"));
                    imgLock.Visible = false;
                    imgUnLock.Visible = false;
                    imgFreeze.Visible = false;
                    imgUnFreeze.Visible = false;
                    lnkSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    hinhScreeningID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENINGID"));
                    hinhStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                    lblScreeningID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENINGID"));
                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS"));
                    lstrSiteStatus = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITESTATUS"));
                    //Enable ScreenFailure Button 
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS")) != "T" && Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"))=="E")
                    {
                        if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS")).ToUpper() != "COMPLETED") // System should not allow the user to screen fail a subject which is completed status 
                        {
                            if (SetScreenFailure(Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID")), Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CURRVERSIONID"))))
                            {
                                imgScreenFailure.ImageUrl = "../Images/ScreenFailure.png";
                                imgScreenFailure.Visible = true;
                            }
                        }
                    }
                    else if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS")) == "T")
                    {
                        imgReinstate.ImageUrl = "../Images/reinstate.png";
                        imgReinstate.Visible = true;
                    }

                    //Enable ScreenFailure Button 
                    switch (lblStatus.Text.ToUpper())
                    {
                        case "COMPLETED":
                            lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTCOMPLETED", ref strResourceDesc);
                            break;
                        case "SIGNED":
                            lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTSIGNED", ref strResourceDesc);
                            break;
                        case "SIGNATURE REQUIRED":
                            lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUBJECTLEFTTOP_MSG_SIGNREQ", ref strResourceDesc);
                            break;
                        case "ENROLLED":
                            lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTENROLLED", ref strResourceDesc);
                            break;
                        case "SCREENING":
                            lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTSCREENING", ref strResourceDesc);
                            break;
                        case "SCREEN FAILURE":
                            lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUBJECTLEFTTOP_MSG_SCREENFAIL", ref strResourceDesc);
                            break;
                        case "LOCKED":
                            lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOCKED", ref strResourceDesc);
                            break;
                    }
                    lblStatus.Text = lblStatus.Text.ToUpper();
                    lblInitials.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTINITIALS"));
                    lblQueryProcess.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYSTATUS"));
                    if (lnkSubjectID.Text == "")
                    {
                        lnkSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENINGID")) + " (s)";

                        if (Convert.ToString(ViewState["ScreenFailurePermission"]) == "1")
                        {
                            if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS")) == "T")
                            {
                                lnkDisQualify.Text = ViewState["Reinstate"].ToString();
                            }
                            else
                            {
                                lnkReinstate.Text = ViewState["DisQualify"].ToString();
                            }
                        }
                    }
                    else
                    {
                        if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS")).ToUpper() == SubjectStatus.COMPLETED.ToString() || Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS")).ToUpper() == SubjectStatus.SIGNED.ToString())
                        {
                            if (Convert.ToString(ViewState["FreezePermission"]) == "1")
                            {
                                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) == "Z")
                                {
                                    imgFreeze.Visible = true;
                                    imgFreeze.ImageUrl = "../Images/icon_freeze.png";
                                    imgFreeze.Attributes.Add("onclick", "javascript:return OpenFreezeUnFreeze('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + lblInitials.Text + "','" + lblQueryProcess.Text + "','" + hinhSiteType.Value + "','" + lstrSiteStatus + "')");
                                    imgDelete.Visible = false;
                                    imgUnDelete.Visible = false;
                                }
                                else
                                {
                                    imgUnFreeze.Visible = true;
                                    imgUnFreeze.ImageUrl = "../Images/icon_unfreeze.png";
                                    imgUnFreeze.Attributes.Add("onclick", "javascript:return OpenFreezeUnFreeze('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + lblInitials.Text + "','" + lblQueryProcess.Text + "','" + hinhSiteType.Value + "','" + lstrSiteStatus + "')");
                                }
                            }
                            if (Convert.ToString(ViewState["LockPermission"]) == "1")
                            {
                                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) == "L")
                                {
                                    imgLock.Visible = true;
                                    imgLock.ImageUrl = "../Images/icon_lock.png";
                                    imgLock.Attributes.Add("onclick", "javascript:return OpenLockUnLock('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + lblInitials.Text + "','" + lblQueryProcess.Text + "','" + hinhSiteType.Value + "','" + lstrSiteStatus + "')");
                                    imgFreeze.Visible = false;
                                    imgUnFreeze.Visible = false;
                                }
                                else
                                {
                                    imgUnLock.Visible = true;
                                    imgUnLock.ImageUrl = "../Images/icon_unlock.png";
                                    imgUnLock.Attributes.Add("onclick", "javascript:return OpenLockUnLock('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + lblInitials.Text + "','" + lblQueryProcess.Text + "','" + hinhSiteType.Value + "','" + lstrSiteStatus + "')");
                                }
                            }
                        }
                    }
                    lblVersionID.Text = "(V" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CURRVERSIONID")) + ".0)";
                    hinhSubQryStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBQUERYSTATUS"));
                    hinhCodingStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODINGSTATUS"));
                    hinhDeleteStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DELETEDSTATUS"));


                    if (lblQueryProcess.Text == "101")
                    {
                        lblQueryProcess.Visible = true;
                        lblQueryProcess.Text = ViewState["None"].ToString();
                    }
                    else
                    {
                        lnkQueryProcess.Visible = true;
                        string strProgress = string.Empty;
                        string strAssignTable = string.Empty;
                        string strAssignTable1 = string.Empty;
                        int intQryProgress = Convert.ToInt32(lblQueryProcess.Text);
                        DrawQueryProgress(hinhCRFObjectID.Value, intQryProgress, ref strAssignTable);
                        e.Row.Cells[6].Text = strAssignTable;
                    }
                    string[] strarrEDate = null;
                    lblEnrollmentDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "EDATE"));
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "EDATE")) != "")
                    {
                        Subject objSubjects = new Subject();
                        lblEnrollmentDate.Text = objSubjects.ChangeDateFormat(strTrialName, lblEnrollmentDate.Text);
                        strarrEDate = lblEnrollmentDate.Text.Split('&');
                        lblEnrollmentDate.Text = strarrEDate[0];
                    }
                    else
                    {
                        lblEnrollmentDate.Text = "---";
                    }
                    hinhNotes.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "HASNOTES"));
                    hinhAttachments.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "HASATTACHMENTS"));

                    if (hinhNotes.Value == "0")
                    {
                        imgNotes.ImageUrl = "../Images/nonotes.png";
                        imgNotes.Attributes.Add("onclick", "javascript:return OpenNotes('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + lblInitials.Text + "','" + lstrSiteStatus + "')");
                    }
                    else
                    {
                        imgNotes.ImageUrl = "../Images/notes.png";
                        imgNotes.Attributes.Add("onclick", "javascript:return OpenNotes('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + lblInitials.Text + "','" + lstrSiteStatus + "')");
                    }

                    if (hinhAttachments.Value == "0")
                    {
                        imgAttachments.ImageUrl = "../Images/noattach.png";
                        imgAttachments.Attributes.Add("onclick", "javascript:return OpenAttachments('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + lblInitials.Text + "','" + lstrSiteStatus + "')");
                    }
                    else
                    {
                        imgAttachments.ImageUrl = "../Images/attach.png";
                        imgAttachments.Attributes.Add("onclick", "javascript:return OpenAttachments('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + lblInitials.Text + "')");
                    }

                    if (ViewState["ViewNotes"].ToString() == "0")
                    {
                        imgNotes.Visible = false;
                    }

                    if (ViewState["ViewAttachements"].ToString() == "0")
                    {
                        imgAttachments.Visible = false;
                    }

                    if (ViewState["ViewAuditLog"].ToString() == "0")
                    {
                        imgAuditTrail.Visible = false;
                    }

                    imgDelete.Visible = false;
                    imgUnDelete.Visible = false;
                    imbViewDeleted.Visible = false;
                    string strType = string.Empty;

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) != "L")
                    {
                        if (hinhStatus.Value != "H" && Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS")).ToUpper() == SubjectStatus.COMPLETED.ToString())
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "Delete";
                                imgDelete.Visible = true;
                                imgDelete.ImageUrl = "../Images/delete.png";
                                imgDelete.Attributes.Add("onclick", "javascript:return OpenPopUp('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + hinhSiteType.Value + "','" + hinhSiteID.Value + "','" + lblStatus.Text + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + hinhSubQryStatus.Value + "','" + hinhDeleteStatus.Value + "','" + hinhCodingStatus.Value + "','" + strType + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "','" + lstrSiteStatus + "')");
                            }
                            else
                            {
                                imgDelete.Visible = false;
                            }
                        }
                        else if (hinhStatus.Value == "H")
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "UnDelete";
                                imgUnDelete.Visible = true;
                                imgUnDelete.ImageUrl = "../Images/undelete.png";
                                imgUnDelete.Attributes.Add("onclick", "javascript:return OpenPopUp('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + hinhSiteType.Value + "','" + hinhSiteID.Value + "','" + lblStatus.Text + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + hinhSubQryStatus.Value + "','" + hinhDeleteStatus.Value + "','" + hinhCodingStatus.Value + "','" + strType + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "','" + lstrSiteStatus + "')");
                                imbViewDeleted.Visible = false;
                            }
                            else
                            {
                                imgUnDelete.Visible = false;
                            }
                        }
                        else if (hinhDeleteStatus.Value == "Deleted")
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "ViewDeleted";
                                imbViewDeleted.Visible = true;
                                imbViewDeleted.ImageUrl = "../Images/ViewDeleted.png";
                            }
                            else
                            {
                                imgUnDelete.Visible = false;
                            }
                        }
                        else if (hinhStatus.Value != "H" && Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS")).ToUpper() == "SIGNATURE REQUIRED")
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "Delete";
                                imgDelete.Visible = true;
                                imgDelete.ImageUrl = "../Images/delete.png";
                                imgDelete.Attributes.Add("onclick", "javascript:return OpenPopUp('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + hinhSiteType.Value + "','" + hinhSiteID.Value + "','" + lblStatus.Text + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + hinhSubQryStatus.Value + "','" + hinhDeleteStatus.Value + "','" + hinhCodingStatus.Value + "','" + strType + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "','" + lstrSiteStatus + "')");
                            }
                            else
                            {
                                imgDelete.Visible = false;
                            }
                        }
                    }

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) != "L" && Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) != "Z")
                    {
                        if (hinhStatus.Value != "H" && Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS")).ToUpper() == SubjectStatus.COMPLETED.ToString())
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "Delete";
                                imgDelete.Visible = true;
                                imgDelete.ImageUrl = "../Images/delete.png";
                                imgDelete.Attributes.Add("onclick", "javascript:return OpenPopUp('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + hinhSiteType.Value + "','" + hinhSiteID.Value + "','" + lblStatus.Text + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + hinhSubQryStatus.Value + "','" + hinhDeleteStatus.Value + "','" + hinhCodingStatus.Value + "','" + strType + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "','" + lstrSiteStatus + "')");
                            }
                            else
                            {
                                imgDelete.Visible = false;
                            }
                        }
                        else if (hinhStatus.Value == "H")
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "UnDelete";
                                imgUnDelete.Visible = true;
                                imgUnDelete.ImageUrl = "../Images/undelete.png";
                                imgUnDelete.Attributes.Add("onclick", "javascript:return OpenPopUp('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + hinhSiteType.Value + "','" + hinhSiteID.Value + "','" + lblStatus.Text + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + hinhSubQryStatus.Value + "','" + hinhDeleteStatus.Value + "','" + hinhCodingStatus.Value + "','" + strType + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "','" + lstrSiteStatus + "')");
                                imbViewDeleted.Visible = false;
                            }
                            else
                            {
                                imgUnDelete.Visible = false;
                            }
                        }
                        else if (hinhDeleteStatus.Value == "Deleted")
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "ViewDeleted";
                                imbViewDeleted.Visible = true;
                                imbViewDeleted.ImageUrl = "../Images/ViewDeleted.png";
                            }
                            else
                            {
                                imgUnDelete.Visible = false;
                            }
                        }
                        else if (hinhStatus.Value != "H" && Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBSTATUS")).ToUpper() == "SIGNATURE REQUIRED")
                        {
                            if (ViewState["DeletePermission"].ToString() == "1")
                            {
                                strType = "Delete";
                                imgDelete.Visible = true;
                                imgDelete.ImageUrl = "../Images/delete.png";
                                imgDelete.Attributes.Add("onclick", "javascript:return OpenPopUp('" + hinhCRFObjectID.Value + "','" + lnkSubjectID.Text + "','" + hinhScreeningID.Value + "','" + hinhSiteType.Value + "','" + hinhSiteID.Value + "','" + lblStatus.Text + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + hinhSubQryStatus.Value + "','" + hinhDeleteStatus.Value + "','" + hinhCodingStatus.Value + "','" + strType + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "','" + lstrSiteStatus + "')");
                            }
                            else
                            {
                                imgDelete.Visible = false;
                            }
                        }
                    }
                    else
                    {
                        imgDelete.Visible = false;
                    }

                    imgAuditTrail.ImageUrl = "../Images/AuditTrail.png";
                    lnkDisQualify.NavigateUrl = "ScreenFailure.aspx?PageSelected=SubjectList&CRFObjectID=" + hinhCRFObjectID.Value + "&ScreeningID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENINGID")) + "&Initials=" + lblInitials.Text + "&Status=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS") + "&VersionID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "&SiteType=" + hinhSiteType.Value);
                    lnkReinstate.NavigateUrl = "ScreenFailure.aspx?PageSelected=SubjectList&CRFObjectID=" + hinhCRFObjectID.Value + "&ScreeningID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENINGID")) + "&Initials=" + lblInitials.Text + "&Status=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS") + "&VersionID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "&SiteType=" + hinhSiteType.Value);
                    imgScreenFailure.PostBackUrl = "ScreenFailure.aspx?PageSelected=SubjectList&CRFObjectID=" + hinhCRFObjectID.Value + "&ScreeningID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENINGID")) + "&Initials=" + lblInitials.Text + "&Status=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS") + "&VersionID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "&SiteType=" + hinhSiteType.Value + "&FromPage=SubjectList");
                    imgReinstate.PostBackUrl = "ScreenFailure.aspx?PageSelected=SubjectList&CRFObjectID=" + hinhCRFObjectID.Value + "&ScreeningID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENINGID")) + "&Initials=" + lblInitials.Text + "&Status=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS") + "&VersionID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "&SiteType=" + hinhSiteType.Value + "&FromPage=SubjectList");

                }
            }
            catch (Exception ExdbgAuditListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgAuditListRowDataBound);
            }
            finally
            {
            }
        }
        private void DrawQueryProgress(string strCRFObjectID, int intQryProgress, ref string strAssignTable)
        {
            try
            {
                string strTDBGColor = "#96C79E";
                strAssignTable = "<table border='0' cellspacing='0' cellpadding='0' bgcolor='#E4F0E6' align='left' style=' width:160px;'><tr style='height:12px;'>";
                for (int i = 1; i <= 100; i++)
                {
                    if (i > intQryProgress)
                    {
                        strTDBGColor = "transparent";
                    }
                    strAssignTable += "<td style='background-color:" + strTDBGColor + ";width:1%;' align='center' nowrap class='pagetext'>";

                    if (i == 50)
                    {
                        strAssignTable += "<a href='../Queries/QueryList.aspx?PageSelected=Sites&Module=Queries&SearchValue=ALL&CRFOBJECTID=" + strCRFObjectID + "'>" + intQryProgress.ToString() + "%</a>";
                    }
                    strAssignTable += "</td>";

                }
                strAssignTable += "</tr></table>";
            }
            catch (Exception ExQueryProgress)
            {
                AccLogHandler.LogException(strTrialName, ExQueryProgress);
            }
        }
        protected void dbgSubjectList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                lblStatusMsg.Text = "";
                if (e.CommandName == "NAVIGATE")
                {
                    Session["CRFOBJECTID"] = e.CommandArgument.ToString();
                    Response.Redirect("~/CRF/CRFDetails.aspx");
                }
                if (e.CommandName == "ViewDeleted")
                {
                    Session["CRFOBJECTID"] = e.CommandArgument.ToString();
                    Response.Redirect("~/CRF/SectionCRF.aspx?TRANID=CT101&DELETEDVIEW=Y");
                }
                if (e.CommandName == "AuditTrail")
                {
                    Server.Transfer("AuditTrail.aspx?CRFObjectID=" + Server.UrlEncode(e.CommandArgument.ToString()));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : SARANYADEVI G
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgSubjectList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : SARANYADEVI G
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : SARANYADEVI G
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;//Convert.ToInt32(Session["CurrentPage"]);
            ctlCustomPaging.FillPagination();
            //GetSubjectList(Convert.ToInt32(Session["CurrentPage"]));
            GetSelectedStatus();
            GetSubjectList(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : SARANYADEVI G
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (ascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : SARANYADEVI G
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : SARANYADEVI G
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            try
            {
                string[] sortColumns = pstrSortExpression.Split(',');
                for (int i = 0; i < dbgRow.Cells.Count; i++)
                {
                    //LinkButton  lnkSite =(LinkButton)dbgRow.Cells[i].FindControl("lnkSite");

                    int indx = 0;
                    foreach (Control ctrl in dbgRow.Cells[i].Controls)
                    {
                        if (ctrl is LinkButton)
                            break;
                        indx++;
                    }
                    if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string sortOrder;
                        int sortOrderNo;
                        string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                        SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                        if (sortOrderNo > 0)
                        {
                            if (sortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                            }
                            else if (sortOrder.Equals("DESC"))
                            {
                                System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                                imgDown.ImageUrl = "~/images/SortDown.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                            }
                        }
                    }
                }
            }

            catch (Exception ex)
            {
            }
        }
        #endregion "Sorting Methods"

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        private void Filter()
        {
            string strAdditionalWhereCondition = string.Empty;
            string strStatus = string.Empty;
            GridViewRow gvRow = dbgSubjectList.HeaderRow;
            TextBox txtsite = (TextBox)gvRow.Cells[0].FindControl("txtsite");
            TextBox txtinvname = (TextBox)gvRow.Cells[1].FindControl("txtinvname");
            TextBox txtsubjectid = (TextBox)gvRow.Cells[2].FindControl("txtsubjectid");
            TextBox txtScreeningID = (TextBox)gvRow.Cells[3].FindControl("txtScreeningID");
            TextBox txtinitials = (TextBox)gvRow.Cells[4].FindControl("txtinitials");
            string[] strarrSiteText = null;
            string[] strarrInvText = null;
            string[] strarrSubText = null;
            string[] strarrScreeningText = null;
            string[] strarrIntText = null;

            if (txtsite.Text.Trim() != string.Empty)
            {
                strSiteSearchText = txtsite.Text.ToLower().Replace('*', '%');
                if (strSiteSearchText.Contains('%'))
                {
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(SITEIDENTIFIER) like lower('" + strSiteSearchText.Trim() + "') ";
                }
                else
                {
                    strarrSiteText = strSiteSearchText.Split(',');
                    strSiteSearchText = string.Empty;
                    for (int lintLoop = 0; lintLoop < strarrSiteText.Length; lintLoop++)
                    {
                        strSiteSearchText = strSiteSearchText + "'" + strarrSiteText[lintLoop].Trim() + "',";
                    }
                    strSiteSearchText = strSiteSearchText.TrimEnd(',');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(SITEIDENTIFIER) in (" + strSiteSearchText.Trim() + ") ";
                }
            }
            if (txtinvname.Text.Trim() != string.Empty)
            {
                strInvNameSearchText = txtinvname.Text.ToLower().Replace('*', '%');
                if (strInvNameSearchText.Contains('%'))
                {
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "and lower(INVNAME) like lower('" + strInvNameSearchText.Trim() + "')  ";
                }
                else
                {
                    strarrInvText = strInvNameSearchText.Split(',');
                    strInvNameSearchText = string.Empty;
                    for (int lintLoop = 0; lintLoop < strarrInvText.Length; lintLoop++)
                    {
                        strInvNameSearchText = strInvNameSearchText + "'" + strarrInvText[lintLoop].Trim() + "',";
                    }
                    strInvNameSearchText = strInvNameSearchText.TrimEnd(',');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(INVNAME) in (" + strInvNameSearchText.Trim() + ")  ";
                }
            }
            if (txtsubjectid.Text.Trim() != string.Empty)
            {
                strSubjectIDSearchText = txtsubjectid.Text.ToLower().Replace('*', '%');
                if (strSubjectIDSearchText.Contains('%'))
                {
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "and (lower(SUBJECTID) like lower('"
                        + strSubjectIDSearchText.Trim() + "') OR lower(SCREENINGID) like ('" + strSubjectIDSearchText.Trim() + "')) ";
                }
                else
                {
                    strarrSubText = strSubjectIDSearchText.Split(',');
                    strSubjectIDSearchText = string.Empty;
                    for (int lintLoop = 0; lintLoop < strarrSubText.Length; lintLoop++)
                    {
                        strSubjectIDSearchText = strSubjectIDSearchText + "'" + strarrSubText[lintLoop].Trim() + "',";
                    }
                    strSubjectIDSearchText = strSubjectIDSearchText.TrimEnd(',');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "and (lower(SUBJECTID) like lower("
                        + strSubjectIDSearchText.Trim() + ") OR lower(SCREENINGID) in (" + strSubjectIDSearchText.Trim() + ")) ";
                }
            }
            if (txtScreeningID.Text.Trim() != string.Empty)
            {
                strScreeningIDSearchText = txtScreeningID.Text.ToLower().Replace('*', '%');
                if (strScreeningIDSearchText.Contains('%'))
                {
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "and (lower(SUBJECTID) like lower('"
                        + strScreeningIDSearchText.Trim() + "') OR lower(SCREENINGID) like ('" + strScreeningIDSearchText.Trim() + "')) ";
                }
                else
                {
                    strarrScreeningText = strScreeningIDSearchText.Split(',');
                    strScreeningIDSearchText = string.Empty;
                    for (int lintLoop = 0; lintLoop < strarrScreeningText.Length; lintLoop++)
                    {
                        strScreeningIDSearchText = strScreeningIDSearchText + "'" + strarrScreeningText[lintLoop].Trim() + "',";
                    }
                    strScreeningIDSearchText = strScreeningIDSearchText.TrimEnd(',');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "and (lower(SUBJECTID) like lower("
                        + strScreeningIDSearchText.Trim() + ") OR lower(SCREENINGID) in (" + strScreeningIDSearchText.Trim() + ")) ";
                }
            }
            if (txtinitials.Text.Trim() != string.Empty)
            {
                strInitialsSearchText = txtinitials.Text.ToLower().Replace('*', '%');
                if (strInitialsSearchText.Contains('%'))
                {
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "and lower(SUBJECTINITIALS) like lower('" + strInitialsSearchText.Trim() + "')  ";
                }
                else
                {
                    strarrIntText = strInitialsSearchText.Split(',');
                    strInitialsSearchText = string.Empty;
                    for (int lintLoop = 0; lintLoop < strarrIntText.Length; lintLoop++)
                    {
                        strInitialsSearchText = strInitialsSearchText + "'" + strarrIntText[lintLoop].Trim() + "',";
                    }
                    strInitialsSearchText = strInitialsSearchText.TrimEnd(',');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "and lower(SUBJECTINITIALS) in (" + strInitialsSearchText.Trim() + ")  ";
                }
            }

            if (Session["Selected"] == null)
            {
                Session["Selected"] = string.Empty;
            }


            if (Session["Selected"] != string.Empty)
            {
                strStatus = Convert.ToString(Session["Selected"]);
            }
            else
            {
                strStatus = Convert.ToString(ViewState["Selected"]);
            }
            if (strStatus.ToUpper() != "ALL")
            {
                if (strAdditionalWhereCondition.Length > 0)
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + "and UPPER(SUBJECTSTATUS) IN UPPER(" + strStatus + ")  ";
                    else
                        strAdditionalWhereCondition = strAdditionalWhereCondition + "and UPPER(SUBJECTSTATUS) IN (" + strStatus + ")  ";
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strAdditionalWhereCondition = "and  UPPER(SUBJECTSTATUS) IN UPPER(" + strStatus + ") ";
                    else
                        strAdditionalWhereCondition = "and  UPPER(SUBJECTSTATUS) IN (" + strStatus + ") ";
                }
            }

            Session["FILTERTEXT"] = txtsite.Text + "|" + txtinvname.Text + "|" + txtsubjectid.Text + "|" + txtScreeningID.Text + "|" + txtinitials.Text;
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            //GetSubjectList(Convert.ToInt32(Session["CurrentPage"]));
            GetSubjectList(1);
            ctlCustomPaging.intCurrentPage = 1;// Convert.ToInt32(Session["CurrentPage"]);
            ctlCustomPaging.FillPagination();

        }
        private void Reset()
        {
            Session["SUBJECTFILTER"] = string.Empty;
            Session["FILTERTEXT"] = string.Empty;
            Session["Selected"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            //GetSubjectList(Convert.ToInt32(Session["CurrentPage"]));
            GetSubjectList(1);
            ctlCustomPaging.intCurrentPage = 1;// Convert.ToInt32(Session["CurrentPage"]);
            ctlCustomPaging.FillPagination();
            chkAll.Checked = true;
            chkScreening.Checked = false;
            chkScreenfailure.Checked = false;
            chkEnrollment.Checked = false;
            chkCompleted.Checked = false;
            chkSigRequired.Checked = false;
            chkSigned.Checked = false;
            chkDeleted.Checked = false;
            ViewState["Selected"] = "ALL";

        }

        protected void cmdBulkLockUnLock_Click(object sender, EventArgs e)
        {
            Server.Transfer("BulkLockUnLock.aspx?PageSelected=SubjectList");
        }

        protected void cmdCRFBulkPrint_Click(object sender, EventArgs e)
        {
            Server.Transfer("CRFBulkPrint.aspx?PageSelected=SubjectList");
        }
        public enum SubjectStatus
        {
            COMPLETED = 1,
            SIGNED = 2
        }
        protected void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkScreening_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkScreenfailure_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkEnrollment_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkCompleted_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkSigRequired_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkSigned_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkDeleted_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        private void SetFilterStatus()
        {
            string strStatus = string.Empty;
            string strPreviousStatus = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            try
            {
                strPreviousStatus = Convert.ToString(ViewState["Selected"]).ToUpper();
                if (chkScreening.Checked)
                    strStatus = "'SCREENING',";
                if (chkScreenfailure.Checked)
                    strStatus = strStatus + "'SCREEN FAILURE',";
                if (chkEnrollment.Checked)
                    strStatus = strStatus + "'ENROLLED',";
                if (chkCompleted.Checked)
                    strStatus = strStatus + "'COMPLETED',";
                if (chkSigRequired.Checked)
                    strStatus = strStatus + "'SIGNATURE REQUIRED',";
                if (chkSigned.Checked)
                    strStatus = strStatus + "'SIGNED',";
                if (chkDeleted.Checked)
                    strStatus = strStatus + "'DELETED',";
                strStatus = strStatus.TrimEnd(',');

                if (strStatus == "'SCREENING','SCREEN FAILURE','ENROLLED','COMPLETED','SIGNATURE REQUIRED','SIGNED','DELETED'" || strStatus == string.Empty)
                {
                    strStatus = "ALL";
                    chkAll.Checked = true;
                    chkScreening.Checked = false;
                    chkScreenfailure.Checked = false;
                    chkEnrollment.Checked = false;
                    chkCompleted.Checked = false;
                    chkSigRequired.Checked = false;
                    chkSigned.Checked = false;
                    chkDeleted.Checked = false;
                }
                else
                {
                    if (strPreviousStatus != "ALL" && chkAll.Checked == true)
                    {
                        chkAll.Checked = true;
                        chkScreening.Checked = false;
                        chkScreenfailure.Checked = false;
                        chkEnrollment.Checked = false;
                        chkCompleted.Checked = false;
                        chkSigRequired.Checked = false;
                        chkSigned.Checked = false;
                        strStatus = "ALL";
                    }
                    else
                        chkAll.Checked = false;
                }
                ViewState["Selected"] = strStatus;
                Session["Selected"] = strStatus;
            }
            catch (Exception ExSetFilterStatus)
            {
                AccLogHandler.LogException(strTrialName, ExSetFilterStatus);
            }
        }

        private void GetSelectedStatus()
        {
            string strSessionStatus = string.Empty;
            try
            {
                strSearchValue = string.Empty;
                if (Convert.ToString(ViewState["Selected"]) == string.Empty)
                    ViewState["Selected"] = "ALL";
                strSearchValue = Convert.ToString(ViewState["Selected"]);


                strSessionStatus = Convert.ToString(Session["Selected"]).ToUpper();
                if (strSessionStatus == "" || strSessionStatus == "ALL")
                {
                    chkAll.Checked = true;
                }
                else
                {
                    chkAll.Checked = false;
                    string[] strarrStatus = strSessionStatus.Split(',');
                    for (int iStatus = 0; iStatus < strarrStatus.Length; iStatus++)
                    {
                        if (strarrStatus[iStatus] == "'SCREENING'")
                            chkScreening.Checked = true;
                        if (strarrStatus[iStatus] == "'SCREEN FAILURE'")
                            chkScreenfailure.Checked = true;
                        if (strarrStatus[iStatus] == "'ENROLLED'")
                            chkEnrollment.Checked = true;
                        if (strarrStatus[iStatus] == "'COMPLETED'")
                            chkCompleted.Checked = true;
                        if (strarrStatus[iStatus] == "'SIGNATURE REQUIRED'")
                            chkSigRequired.Checked = true;
                        if (strarrStatus[iStatus] == "'SIGNED'")
                            chkSigned.Checked = true;
                        if (strarrStatus[iStatus] == "'DELETED'")
                            chkDeleted.Checked = true;
                    }
                }
            }
            catch (Exception ExGetSelectedStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetSelectedStatus);
            }
        }

        #region SetScreenFailure
        /*
        ----------------------------------------------------------------------------------------
        Function Name : SetScreeningFailure
        Description   : Method is used to verify to check whether the subject 
                        having Screening Failure Option or not 
        Author        : Prakash Natarajan
        Arguments     : pstrSubjectID,pstrVersionID
        Returns       : bool
        ---------------------------------------------------------------------------------------
        */
        public bool SetScreenFailure(string pstrSubjectID, string pstrVersionID)
        {
            int lintFormFlow = 0;
            bool lblnStatus = false;
            try
            {
                int lScreenFailureCount = 0;
                VisitManagement objVisit = new VisitManagement();
                lintFormFlow = objVisit.GetFormFlowInfo(strTrialName, pstrVersionID);
                if (lintFormFlow == 0)
                {
                    lScreenFailureCount = objVisit.GetScreenFailureStatus(strTrialName, pstrSubjectID);
                    if (lScreenFailureCount > 0)
                        lblnStatus = false;
                    else
                        lblnStatus = true;
                }
                else
                    dbgSubjectList.Columns[9].Visible = false;
                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
        }
        #endregion SetScreenFailure
    }
}