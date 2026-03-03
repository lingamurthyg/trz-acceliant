/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Track
File Name : TrackList.aspx.cs
Type : Forum Interface 
Description : This page is used to display the subjects
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Feb-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections;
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
    public partial class TrackList : System.Web.UI.Page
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
        string strVisitID = string.Empty;
        string strVisitName = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strAdditionalWhereCondition = string.Empty;
        string strSiteSearchText = string.Empty;
        string strSubjectIDSearchText = string.Empty;
        DataTable dtblSectionList = null;
        DataTable dtblSubjects = null;
        string strTable = string.Empty;
        string strTableCheckBox = string.Empty;
        int intTrackRowNum = 0;
        public string strHeader = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);

                DelMethodWithParam delParam = new DelMethodWithParam(GetTrackList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (Convert.ToString(Request["OPENHEADER"]) != null)
                    strHeader = Convert.ToString(Request["OPENHEADER"]);

                if (!IsPostBack)
                {
                    GetTrackVisit();
                    Localization();
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;

                    ViewState["SortExpression"] = "SITEIDENTIFIER DESC";
                    dbgTrackList.Attributes["SortExpression"] = "SITEIDENTIFIER DESC,";
                    GetTrackList(intCurrentPage);
                    if (hinhSelectedValue.Value == "")
                    {
                        if (strHeader == "YES")
                        {
                            CallHeaderPopUp();
                        }
                    }
                }
                GetPermissions();
              
                imgDateAlert.ImageUrl = "~/Images/Alert.png";
                imgDateAlert.Attributes.Add("style", "Visibility:hidden");
                imgStatusAlert.ImageUrl = "~/Images/Alert.png";
                imgStatusAlert.Attributes.Add("style", "Visibility:hidden");

                // cmdFilter.Attributes.Add("onclick", "javascript:return SelectedValue(1);");
                cmdApply.Attributes.Add("onclick", "javascript:return SelectedValue(2);");
                txtDate.Attributes.Add("readonly", "readonly");

            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void CallHeaderPopUp()
        {
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT VERSIONID FROM CRFDATA WHERE CRFOBJECTID=" + Convert.ToString(Request["TRACKCRFOBJECTID"]));
                int intVersionID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                string strOpenURL = "ShowPopup(750,500,'../CRF/CRFHeader.aspx?CRFOBJECTID=" + Convert.ToString(Request["TRACKCRFOBJECTID"]) + "&FROMPAGE=TRACK&VERSIONID=" + intVersionID + "')";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", strOpenURL, true);
            }
            catch (Exception ExCallHeaderPopUp)
            {
                AccLogHandler.LogException(strTrialName, ExCallHeaderPopUp);
            }
            finally
            {
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_TRACKING", "RES_LBL_VISITNAME", "RES_LBL_ENTRIESFOUND", "RES_LBL_APPLYDATE", "RES_LBL_MARK", "RES_BTN_APPLY", "RES_LBL_AUDIT", "RES_LBL_SITE", "RES_BTN_SUBJECTID", "RES_LBL_PLZSELECTDATE", "RES_MSG_SELETSTATUSTOBECHANGED", "RES_MSG_SELETSECTIONTOCHANGESTATUS", "RES_CRFTRCKPGDTLS_HDR_VII", "RES_CRFTRCKPGDTLS_HDR_VI", "RES_MSG_DATACANNOTBELATERTHANTODAY", "RES_MSG_CLOSESECTIONQUERY" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["Heading"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["VisitName"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblVisitName.Text = ViewState["VisitName"].ToString() + " : ";
                lblDate.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + " : ";
                lblMark.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + " : ";
                cmdApply.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["Audit"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["Site"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["Subject"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[11]["RESOURCEVALUE"].ToString() + "| " + dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["SectionSelect"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblEntered.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                lblEntry.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["CloseSectionQuery"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();


                string[] strarrButtonResourceIds = { "RES_LBL_SELECT", "RES_LBL_RECEIVE", "RES_LBL_DUPLICATE", "RES_LBL_MISSING", "RES_LBL_NOENTRY", "RES_LBL_ARCHIVED", "RES_LBL_DELETED", "RES_MSG_FILTERNOSPECIALCHARS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceIds);
                ddlStatus.DataSource = dtblResources;
                ddlStatus.DataValueField = "RESOURCEDESC";
                ddlStatus.DataTextField = "RESOURCEVALUE";
                ddlStatus.DataBind();

                lblReceive.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblDuplicate.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblMissing.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblNoEntry.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblArchived.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblDeleted.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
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
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                Role objRole = new Role();
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2302");
                ViewState["Permission"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                if (Convert.ToString(ViewState["Permission"]) != "1")
                {
                    pnlNoPrivilege.Visible = false;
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
        private void GetTrackVisit()
        {
            DataTable dtblVisits = null;
            try
            {
                DateTime dt = DateTime.Today;
                hinhDate.Value = dt.ToString("MM/dd/yyyy");

                DBTrack objDBTrack = new DBTrack();
                objDBTrack.GetAllTrackVisits(strTrialName, ref dtblVisits);
                strVisitID = dtblVisits.Rows[0]["VISITID"].ToString();
                strVisitName = dtblVisits.Rows[0]["VISITNAME"].ToString();
                ddlVisits.DataSource = dtblVisits;
                ddlVisits.DataTextField = "VISITNAME";
                ddlVisits.DataValueField = "VISITID";
                ddlVisits.DataBind();
            }
            catch (Exception ExGetTrackVisit)
            {
                AccLogHandler.LogException(strTrialName, ExGetTrackVisit);
            }
            finally
            {
                if (dtblVisits != null)
                    dtblVisits.Dispose();
            }
        }
        private void GetTrackList(int pIntCurrentPage)
        {
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DBTrack objDBTrack = new DBTrack();
                ViewState["CURRPAGE"] = pIntCurrentPage;
                intCurrentPage = pIntCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;

                strVisitID = ddlVisits.SelectedValue;
                strQuery.Length = 0;
                strQuery.Append("SELECT DISTINCT  ALLSECTIONLIST.SECTIONID, ALLSECTIONLIST.SECTIONNAME,ALLSECTIONLIST.SECTIONLABEL FROM ALLSECTIONLIST ");
                strQuery.Append("INNER JOIN ALLVISITSECTIONSLIST ON ALLVISITSECTIONSLIST.SECTIONID = ALLSECTIONLIST.SECTIONID ");
                strQuery.Append("AND ALLVISITSECTIONSLIST.VISITID = '" + strVisitID + "' ORDER BY SECTIONID");
                dtblSectionList = objDBHelper.FillDataTable(strQuery.ToString());
                dtblSubjects = new DataTable();
                objDBTrack.GetTrackList(strTrialName, strLoginID, Convert.ToString(ViewState["AdditionalWhereCondition"]), Convert.ToString(ViewState["SortExpression"]), intStartNum, intEndNum, ref intTotalRecords, ref dtblSubjects);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblSubjectListHeading.Text = ViewState["Heading"].ToString() + " (" + Convert.ToString(intTotalRecords) + ") - " + ViewState["VisitName"].ToString() + " : " + ddlVisits.SelectedItem.Text;
                intTrackRowNum = 0;
                Table tbl = new Table();
                tbl.CssClass = "TrackTableWidth";
                TableRow tr = new TableRow();
                for (int i = 0; i < dtblSectionList.Rows.Count; i++)
                {
                    TableCell td = new TableCell();
                    td.CssClass = "TrackHeaderWidth";
                    HtmlInputCheckBox chk = new HtmlInputCheckBox();
                    HtmlGenericControl divText = new HtmlGenericControl();
                    divText.InnerText = dtblSectionList.Rows[i]["SECTIONLABEL"].ToString();
                    chk.ID = "checkboxcol_" + i;
                    chk.Name = "checkboxcol_" + i;
                    chk.Value = dtblSectionList.Rows[i]["SECTIONID"].ToString();
                    chk.Attributes.Add("onclick", "ColumnClick('checkboxcol_" + i + "','" + i + "','" + dtblSubjects.Rows.Count + "')");
                    td.Controls.Add(chk);
                    td.Controls.Add(divText);
                    tr.Cells.Add(td);
                }
                tbl.Rows.Add(tr);
                System.IO.StringWriter oStringWriter = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter oHtmlTextWriter = new System.Web.UI.HtmlTextWriter(oStringWriter);
                tbl.RenderControl(oHtmlTextWriter);
                strTable = oStringWriter.ToString();
                dbgTrackList.DataSource = dtblSubjects;
                dbgTrackList.DataBind();
            }
            catch (Exception ExGetTrackList)
            {
                AccLogHandler.LogException(strTrialName, ExGetTrackList);
            }
            finally
            {
                if (dtblSubjects != null)
                    dtblSubjects.Dispose();
            }
        }
        protected void dbgTrackList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strColor = string.Empty;
            DataTable dtblTrackStatus = new DataTable();
            try
            {
                DBTrack objDBTrack = new DBTrack();
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkSite = (LinkButton)e.Row.Cells[0].FindControl("lnkSite");
                    LinkButton lnkSubjectID = (LinkButton)e.Row.Cells[1].FindControl("lnkSubjectID");
                    Label lblHeader = (Label)e.Row.Cells[3].FindControl("lblHeader");

                    lblHeader.Text = strTable;
                    lnkSite.Text = ViewState["Site"].ToString();
                    lnkSubjectID.Text = ViewState["Subject"].ToString();

                    TextBox txtsite = (TextBox)e.Row.Cells[0].FindControl("txtsite");
                    TextBox txtsubjectid = (TextBox)e.Row.Cells[1].FindControl("txtsubjectid");
                    txtsite.Text = Convert.ToString(ViewState["SiteText"]);
                    txtsubjectid.Text = Convert.ToString(ViewState["SubjectText"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField hinhTrackPageStatus = (HiddenField)e.Row.Cells[0].FindControl("hinhTrackPageStatus");
                    HiddenField hinhCRFObjectID = (HiddenField)e.Row.Cells[0].FindControl("hinhCRFObjectID");
                    HiddenField hinhSiteType = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteType");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");
                    Label lblSite = (Label)e.Row.Cells[0].FindControl("lblSite");
                    LinkButton lnkSubjectID = (LinkButton)e.Row.Cells[1].FindControl("lnkSubjectID");
                    Label lblVersionID = (Label)e.Row.Cells[1].FindControl("lblVersionID");
                    ImageButton imgUnschedule = (ImageButton)e.Row.Cells[2].FindControl("imgUnschedule");
                    ImageButton imgHeader = (ImageButton)e.Row.Cells[2].FindControl("imgHeader");
                    ImageButton imgAuditTrail = (ImageButton)e.Row.Cells[2].FindControl("imgAuditTrail");
                    CheckBox chkRowCheck = (CheckBox)e.Row.Cells[2].FindControl("chkRowCheck");
                    Label lblRowCheck = (Label)e.Row.Cells[3].FindControl("lblRowCheck");

                    hinhCRFObjectID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    Session["CRFOBJECTID"] = hinhCRFObjectID.Value;
                    hinhSiteType.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"));
                    hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITE"));
                    lnkSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lnkSubjectID.CausesValidation = false;
                    lblVersionID.Text = "(V" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + ".0)";
                    //lnkAuditTrial.Text = ViewState["Audit"].ToString();
                    //lnkAuditTrial.NavigateUrl = "TrackAuditTrail.aspx?CRFOBJECTID=" + hinhCRFObjectID.Value;

                    imgUnschedule.ImageUrl = "../Images/UnscheduleIcon.gif";
                    imgHeader.ImageUrl = "../Images/editCRFIcon.png";
                    imgAuditTrail.ImageUrl = "../Images/AuditTrail.png";
                    imgAuditTrail.Attributes.Add("onclick", "javascript:return SelectedValue(1);");
                    imgUnschedule.Attributes.Add("onclick", "javascript:return OpenUnschedulePage('TrackUnscheduledVisit.aspx?CRFOBJECTID=" + hinhCRFObjectID.Value + "&SUBJECTID=" + lnkSubjectID.Text + "')");
                    imgHeader.Attributes.Add("onclick", "javascript:return OpenCRFHeader('../CRF/CRFHeader.aspx?CRFOBJECTID=" + hinhCRFObjectID.Value + "&FROMPAGE=TRACK&VERSIONID=" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID")) + "')");
                    objDBTrack.GetTrackSectionList(strTrialName, strLoginID, hinhCRFObjectID.Value, strVisitID, ref dtblTrackStatus);
                    Table tbl1 = new Table();
                    tbl1.CssClass = "TrackTableWidth";
                    TableRow tr1 = new TableRow();
                    string strSectionID1 = string.Empty;
                    string strTrackSectionID = string.Empty;
                    for (int i = 0; i < dtblSectionList.Rows.Count; i++)
                    {
                        strSectionID1 = dtblSectionList.Rows[i]["SECTIONID"].ToString();
                        TableCell td1 = new TableCell();
                        for (int j = 0; j < dtblTrackStatus.Rows.Count; j++)
                        {
                            strColor = string.Empty;
                            strTrackSectionID = dtblTrackStatus.Rows[j]["SECTIONID"].ToString();
                            hinhTrackPageStatus.Value = dtblTrackStatus.Rows[j]["CRFTRACKPAGESTATUS"].ToString();
                            if (strSectionID1 == strTrackSectionID)
                            {
                                switch (hinhTrackPageStatus.Value)
                                {
                                    case "1":
                                        strColor = "TrackReceive";
                                        break;
                                    case "2":
                                        strColor = "TrackMissing";
                                        break;
                                    case "3":
                                        strColor = "TrackNoEntry";
                                        break;
                                    case "4":
                                        strColor = "TrackDuplicate";
                                        break;
                                    case "5":
                                        strColor = "TrackEntry";
                                        break;
                                    case "6":
                                        strColor = "TrackEntered";
                                        break;
                                    case "7":
                                        strColor = "TrackArchived";
                                        break;
                                    case "8":
                                        strColor = "TrackDeleted";
                                        break;
                                    case "9":
                                        strColor = "TrackReceive";
                                        break;
                                }
                                td1.CssClass = strColor;
                            }
                        }
                        HtmlInputCheckBox chk = new HtmlInputCheckBox();
                        HtmlGenericControl divText1 = new HtmlGenericControl();
                        chk.ID = "checkbox_" + intTrackRowNum + "_" + i;
                        chk.Name = "checkbox_" + intTrackRowNum + "_" + i;
                        chk.Value = dtblSectionList.Rows[i]["SECTIONID"].ToString();
                        td1.Controls.Add(chk);
                        tr1.Cells.Add(td1);
                        chk.Attributes.Add("onclick", "javascript:SectionClick('" + chk.ClientID + "','checkboxcol_" + i + "','" + chkRowCheck.ClientID + "','" + intTrackRowNum + "','" + dtblSectionList.Rows.Count + "');");
                    }
                    tbl1.Rows.Add(tr1);
                    System.IO.StringWriter oStringWriter1 = new System.IO.StringWriter();
                    System.Web.UI.HtmlTextWriter oHtmlTextWriter1 = new System.Web.UI.HtmlTextWriter(oStringWriter1);
                    tbl1.RenderControl(oHtmlTextWriter1);
                    strTableCheckBox = oStringWriter1.ToString();

                    lblRowCheck.Text = strTableCheckBox;
                    chkRowCheck.Attributes.Add("onclick", "javascript:RowClick('" + chkRowCheck.ClientID + "','" + intTrackRowNum + "','" + dtblSectionList.Rows.Count + "');");
                    intTrackRowNum++;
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
        protected void cmdApply_Click(object sender, EventArgs e)
        {
            GetTrackList(Convert.ToInt32(ViewState["CURRPAGE"]));
            bool blnApply = Apply();
            if (blnApply == true)
            {
                Server.Transfer("TrackPageStatus.aspx?PageSelected=SubjectList&VISITNAME=" + ddlVisits.SelectedItem.Text + "&VISITID=" + ddlVisits.SelectedValue + "&STATUS=" + ddlStatus.SelectedValue + "&ACTIONSTATUS=" + ddlStatus.SelectedItem.Text);
            }

        }
        private bool Apply()
        {
            string strSectionIDs = string.Empty;
            string strCRFObjectID = string.Empty;
            string strSiteId = string.Empty;
            string strSiteIdentifier = string.Empty;
            string strTrackPageStatus = string.Empty;
            bool blnResult = false;
            StringBuilder strQuery = new StringBuilder();
            string strSectionId = string.Empty;
            bool blnQueryExists = false;
            Query objquery = new Query();
            string strSiteType = string.Empty;
            try
            {
                int intFlag = -1;
                Hashtable htblSubject = new Hashtable();
                for (int iRow = 0; iRow < dtblSubjects.Rows.Count; iRow++)
                {
                    strSectionId = string.Empty;
                    intFlag = 0;
                    strCRFObjectID = dtblSubjects.Rows[iRow]["CRFOBJECTID"].ToString();
                    strSiteType = dtblSubjects.Rows[iRow]["SITETYPE"].ToString();


                    for (int jColumn = 0; jColumn < dtblSectionList.Rows.Count; jColumn++)
                    {
                        if (Request["checkbox_" + iRow.ToString() +"_"+ jColumn.ToString()] != null)
                        {
                            strSectionIDs += Request["checkbox_" + iRow.ToString() + "_" + jColumn.ToString()] + ",";
                            blnQueryExists = objquery.IsOpenQueryExist(strTrialName, strCRFObjectID, strVisitID, Request["checkbox_" + iRow.ToString() +"_"+ jColumn.ToString()], strSiteType);
                            intFlag = 1;
                        }
                    }
                    strSectionIDs = strSectionIDs.TrimEnd(',');
                    if (intFlag == 1)
                    {
                        htblSubject.Add(strCRFObjectID, strSectionIDs);
                    }
                    strSectionIDs = string.Empty;
                    strCRFObjectID = string.Empty;
                }
                if (htblSubject.Count == 0)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["SectionSelect"].ToString();
                    blnResult = false;
                }
                else if (blnQueryExists)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = Convert.ToString(ViewState["CloseSectionQuery"]);
                    blnResult = false;
                }
                else
                {
                    Session["TRACKSELECTEDPAGES"] = htblSubject;
                    blnResult = true;
                }
            }
            catch (Exception ExApply)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExApply);
            }
            finally
            {
            }
            return blnResult;
        }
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
            GridViewRow gvRow = dbgTrackList.HeaderRow;
            TextBox txtsite = (TextBox)gvRow.Cells[0].FindControl("txtsite");
            TextBox txtsubjectid = (TextBox)gvRow.Cells[1].FindControl("txtsubjectid");

            if (txtsite.Text.Trim() != string.Empty)
            {
                strSiteSearchText = txtsite.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(S.SITEIDENTIFIER) like lower('" + strSiteSearchText + "') ";
                ViewState["SiteText"] = txtsite.Text;
            }
            if (txtsubjectid.Text.Trim() != string.Empty)
            {
                strSubjectIDSearchText = txtsubjectid.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + "and lower(SUBJECTID) like lower('" + strSubjectIDSearchText + "') ";
                ViewState["SubjectText"] = txtsubjectid.Text;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetTrackList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["SiteText"] = string.Empty;
            ViewState["SubjectText"] = string.Empty;
            GetTrackList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void dbgTrackList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "NAVIGATE")
            {
                Session["CRFOBJECTID"] = e.CommandArgument.ToString();
                //Response.Redirect("~/CRF/SectionCRF.aspx?TRANID=CT101");
                Response.Redirect("~/CRF/CRFDetails.aspx");
            }
            if (e.CommandName == "AuditTrail")
            {
                hinhSelectedValue.Value = "1";
                Server.Transfer("TrackAuditTrail.aspx?PageSelected=Track&CRFOBJECTID=" + Server.UrlEncode(e.CommandArgument.ToString()));
            }
        }
        protected void ddlVisits_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetTrackList(1);
        }
    }
}