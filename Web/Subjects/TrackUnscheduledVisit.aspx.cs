/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Track
File Name : TrackUnscheduleVisit.aspx.cs
Type : Track Interface 
Description : This page is used to display the sites
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date      Author        Change Description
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
    public partial class TrackUnscheduledVisit : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strSubjectID = string.Empty;
        DataTable dtblSectionList = null;
        string strTable = string.Empty;
        string strTableCheckBox = string.Empty;
        int intTrackRowNum = 0;
        public string strColor = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                if (Request.QueryString["CRFOBJECTID"] != null)
                    hinhCRFObjectID.Value = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["SUBJECTID"] != null)
                    strSubjectID = Request.QueryString["SUBJECTID"].ToString();

                hinhClose.Value = "0";

                if (!IsPostBack)
                {
                    Localization();
                    pnlUnscheduleVisit.Visible = false;
                    GetUnscheduledVisitList();
                }
                if (ddlVisitList.SelectedValue != "")
                {
                    GetUnscheduledSectionList();
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrButtonResourceId = { "RES_LBL_APPLYDATE", "RES_LBL_MARK", "RES_BTN_APPLY", "RES_LBL_TRACKING", "RES_LBL_UNSCHEDULEDVISITS", "RES_BTN_SUBJECTID", "RES_LBL_PLZSELECTDATE", "RES_MSG_SELETSTATUSTOBECHANGED", "RES_LBL_NOUNSCHEDULEVISIT", "RES_MSG_SELETSECTIONTOCHANGESTATUS", "RES_CRFTRCKPGDTLS_HDR_VII", "RES_CRFTRCKPGDTLS_HDR_VI", "RES_LBL_FOLLOWUP" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                lblDate.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " : ";
                lblMark.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " :";
                cmdApply.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblTitle.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : " + dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "/" + dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " | " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + " : " + strSubjectID;
                hinhErrMsg.Value = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + "| " + dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["NoUnscheduleVisit"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["SectionSelect"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblEntered.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblEntry.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();

                string[] strarrButtonResourceIds = { "RES_LBL_SELECT", "RES_LBL_RECEIVE", "RES_LBL_DUPLICATE", "RES_LBL_MISSING", "RES_LBL_NOENTRY", "RES_LBL_ARCHIVED", "RES_LBL_DELETED" };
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
        private void GetUnscheduledVisitList()
        {
            DataTable dtblVisitList = null;
            StringBuilder strQuery = new StringBuilder();
            try
            {
                DBTrack objDBTrack = new DBTrack();
                dtblVisitList = new DataTable();
                objDBTrack.GetUnscheduleVisitList(strTrialName, strLoginID, hinhCRFObjectID.Value, ref dtblVisitList);
                if (dtblVisitList.Rows.Count > 0)
                {
                    pnlUnscheduleVisit.Visible = true;
                }
                else
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["NoUnscheduleVisit"].ToString();
                }
                ddlVisitList.DataSource = dtblVisitList;
                ddlVisitList.DataTextField = "VISITNAME";
                ddlVisitList.DataValueField = "VISITID";
                ddlVisitList.DataBind();
            }
            catch (Exception ExGetUnscheduledVisitList)
            {
                AccLogHandler.LogException(strTrialName, ExGetUnscheduledVisitList);
            }
            finally
            {
                if (dtblVisitList != null)
                    dtblVisitList = null;
            }
        }
        private void GetUnscheduledSectionList()
        {
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DBTrack objDBTrack = new DBTrack();
                dtblSectionList = new DataTable();
                objDBTrack.GetTrackSectionList(strTrialName, strLoginID, hinhCRFObjectID.Value, ddlVisitList.SelectedValue, ref dtblSectionList);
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
                    td.Controls.Add(divText);
                    tr.Cells.Add(td);
                }
                tbl.Rows.Add(tr);
                System.IO.StringWriter oStringWriter = new System.IO.StringWriter();
                System.Web.UI.HtmlTextWriter oHtmlTextWriter = new System.Web.UI.HtmlTextWriter(oStringWriter);
                tbl.RenderControl(oHtmlTextWriter);
                strTable = oStringWriter.ToString();
                hinhVisitID.Value = ddlVisitList.SelectedValue;
                dbgTrackList.DataSource = objDBHelper.FillDataTable("SELECT CRFOBJECTID FROM CRFDATA WHERE CRFOBJECTID = " + hinhCRFObjectID.Value);
                dbgTrackList.DataBind();
            }
            catch (Exception ExGetUnscheduledSectionList)
            {
                AccLogHandler.LogException(strTrialName, ExGetUnscheduledSectionList);
            }
            finally
            {
            }
        }
        protected void dbgTrackList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strColor = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    HiddenField hinhSectionID = (HiddenField)e.Row.Cells[1].FindControl("hinhSectionID");
                    Label lblHeader = (Label)e.Row.Cells[1].FindControl("lblHeader");
                    lblHeader.Text = strTable;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField hinhTrackPageStatus = (HiddenField)e.Row.Cells[0].FindControl("hinhTrackPageStatus");
                    CheckBox chkRowCheck = (CheckBox)e.Row.Cells[0].FindControl("chkRowCheck");
                    Label lblRowCheck = (Label)e.Row.Cells[1].FindControl("lblRowCheck");
                    HiddenField hinhRowSectionID = (HiddenField)e.Row.Cells[1].FindControl("hinhRowSectionID");

                    Table tbl1 = new Table();
                    tbl1.CssClass = "TrackTableWidth";
                    TableRow tr1 = new TableRow();
                    for (int i = 0; i < dtblSectionList.Rows.Count; i++)
                    {
                        TableCell td1 = new TableCell();
                        hinhTrackPageStatus.Value = dtblSectionList.Rows[i]["CRFTRACKPAGESTATUS"].ToString();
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
                        HtmlInputCheckBox chk = new HtmlInputCheckBox();
                        HtmlGenericControl divText1 = new HtmlGenericControl();
                        chk.ID = "checkbox_" + i;
                        chk.Name = "checkbox_" + i;
                        chk.Value = dtblSectionList.Rows[i]["SECTIONID"].ToString();
                        td1.Controls.Add(chk);
                        tr1.Cells.Add(td1);
                        strColor = string.Empty;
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
            catch (Exception ExdbgTrackListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgTrackListRowDataBound);
            }
            finally
            {
            }
        }
        protected void dtlRowSection_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                CheckBox chkSectionsList = (CheckBox)e.Item.FindControl("chkSectionsList");
                HiddenField hinhSectionID = (HiddenField)e.Item.FindControl("hinhSectionID");
                HiddenField hinhTrackPageStatus = (HiddenField)e.Item.FindControl("hinhTrackPageStatus");
            }
        }
        protected void ddlVisitList_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetUnscheduledSectionList();
        }
        protected void cmdApply_Click(object sender, EventArgs e)
        {
            bool blnApply = Apply();
            if (blnApply == true)
            {
                hinhClose.Value = "1";
            }
        }
        private bool Apply()
        {
            string strSectionIDs = string.Empty;
            string strCRFObjectID = string.Empty;
            bool blnResult = false;
            try
            {
                Hashtable htblSubject = new Hashtable();
                strCRFObjectID = hinhCRFObjectID.Value;
                for (int jColumn = 0; jColumn < dtblSectionList.Rows.Count; jColumn++)
                {
                    if (Request["checkbox_" + jColumn.ToString()] != null)
                    {
                        strSectionIDs += Request["checkbox_" + jColumn.ToString()] + ",";
                    }
                }
                strSectionIDs = strSectionIDs.TrimEnd(',');
                if (strSectionIDs == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["SectionSelect"].ToString();
                    blnResult = false;
                }
                else
                {
                    htblSubject.Add(strCRFObjectID, strSectionIDs);
                    strSectionIDs = string.Empty;
                    Session["TRACKSELECTEDPAGES"] = htblSubject;
                    //htblSubject.Clear();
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
    }
}