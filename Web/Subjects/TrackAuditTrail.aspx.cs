/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Track
File Name : TrackAuditTrails.aspx.cs
Type : Track Interface 
Description : This page is used to display the audit Trial entries
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 29-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription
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
    public partial class TrackAuditTrail : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;        
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);   

                DelMethodWithParam delParam = new DelMethodWithParam(GetAuditList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
               
                if (!IsPostBack)
                {
                    ViewState["TIMEZONE"] = Session["USERTIMEZONE"];
                    if (Request.QueryString["CRFOBJECTID"] != null)
                        hinhCRFObjectID.Value = Request.QueryString["CRFOBJECTID"].ToString();

                    ViewState["SortExpression"] = "APPLYDATE ASC";
                    GetSubjectInfo();
                    Localization();  
                    GetAuditList(1);
                    dbgAuditList.Attributes["SortExpression"] = "APPLYDATE ASC,";
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void GetSubjectInfo()
        {
            DataTable dtblSubjects = null;
            try
            {
                Subject objSubjects = new Subject();
                dtblSubjects = new DataTable();
                dtblSubjects = objSubjects.GetSubjectinfo(strTrialName, hinhCRFObjectID.Value);
                ViewState["SubjectID"] = dtblSubjects.Rows[0]["SUBJECTID"].ToString();
                ViewState["ScreeningID"] = dtblSubjects.Rows[0]["SCREENINGID"].ToString();
                if (ViewState["SubjectID"].ToString() != "")
                {
                    lblSubjectIDVal.Text = ViewState["SubjectID"].ToString();
                }
                else
                {
                    lblSubjectIDVal.Text = ViewState["ScreeningID"].ToString();
                }
                lblInitialsVal.Text = dtblSubjects.Rows[0]["SUBJECTINITIALS"].ToString();
                lblSiteIDVal.Text = dtblSubjects.Rows[0]["SITEIDENTIFIER"].ToString();
            }
            catch (Exception ExGetSubjectInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetSubjectInfo);
            }
            finally
            {
                if (dtblSubjects != null)
                    dtblSubjects.Dispose();
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_AUDIT", "RES_LBL_SUBJECT", "RES_LBL_SITEID", "RES_LBL_SCREENINGID", "RES_LBL_ID", "RES_LBL_INITIALS", "RES_MSG_NOPREVIOUSRECORD", "RES_MSG_NONEXTCORD" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);                            

                if (ViewState["SubjectID"].ToString() == "")
                {
                    lblSubjecID.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + " :";
                }
                else
                {
                    lblSubjecID.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + " :";
                }
                lblSiteID.Text = "| " + dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " :";
                lblInitials.Text = "| " + dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + " :";
                ViewState["PreviousRecord"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["NextRecord"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();

                string[] strarrResourceID = { "RES_LBL_AUDITTRIAL", "RES_LBL_SEARCHCRITERIANOTFOUND" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);                
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["NoEntries"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();

                string[] strarrGridHeaderResourceId = { "RES_LBL_VISIT", "RES_LBL_SECTION","RES_CRFTRCKPGDTLS_ACTTYP","RES_CRFTRCKPGDTLS_ACTDT","RES_LBL_APPLYDATE", "RES_LBL_USER" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["Visit"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["Section"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["ActionStatus"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["ActionDate"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["Applydate"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["User"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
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
        private void GetAuditList(int pIntCurrentPage)
        {
            DataTable dtblAudits = null;
            StringBuilder strQuery = new StringBuilder();
            int intTotalRecords = 0;
            try
            {
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblAudits = new DataTable();
                DBTrack objDBTrack = new DBTrack();

                dtblAudits = objDBTrack.GetAuditList(strTrialName,ViewState["SortExpression"].ToString(), hinhCRFObjectID.Value, intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgAuditList.EmptyDataText = ViewState["NoEntries"].ToString();
                dbgAuditList.DataSource = dtblAudits;
                dbgAuditList.DataBind();
            }
            catch (Exception ExAuditList)
            {
                AccLogHandler.LogException(strTrialName, ExAuditList);
            }
            finally
            {
                if (dtblAudits != null)
                    dtblAudits.Dispose();
            }
        }
        protected void dbgAuditList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkHeaderVisitName = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderVisitName");
                    LinkButton lnkHeaderSectionName = (LinkButton)e.Row.Cells[1].FindControl("lnkHeaderSectionName");
                    LinkButton lnkHeaderActionStatus = (LinkButton)e.Row.Cells[2].FindControl("lnkHeaderActionStatus");
                    LinkButton lnkHeaderActionDate = (LinkButton)e.Row.Cells[3].FindControl("lnkHeaderActionDate");
                    LinkButton lnkHeaderApplyDate = (LinkButton)e.Row.Cells[4].FindControl("lnkHeaderApplyDate");
                    LinkButton lnkHeaderUser = (LinkButton)e.Row.Cells[5].FindControl("lnkHeaderUser");

                    lnkHeaderVisitName.Text = ViewState["Visit"].ToString();
                    lnkHeaderSectionName.Text = ViewState["Section"].ToString();
                    lnkHeaderActionStatus.Text = ViewState["ActionStatus"].ToString();
                    lnkHeaderActionDate.Text = ViewState["ActionDate"].ToString();
                    lnkHeaderApplyDate.Text = ViewState["Applydate"].ToString();
                    lnkHeaderUser.Text = ViewState["User"].ToString();
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                    int lintMinutes = Convert.ToInt32(pdbltzdiff * 60);
                    Label lblVisitName = (Label)e.Row.Cells[0].FindControl("lblVisitName");
                    Label lblSectionName = (Label)e.Row.Cells[1].FindControl("lblSectionName");
                    Label lblActionStatus = (Label)e.Row.Cells[2].FindControl("lblActionStatus");
                    Label lblActionDate = (Label)e.Row.Cells[3].FindControl("lblActionDate");
                    Label lblApplyDate = (Label)e.Row.Cells[4].FindControl("lblApplyDate");
                    Label lblUser = (Label)e.Row.Cells[5].FindControl("lblUser");

                    lblVisitName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME"));
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    lblActionStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ACTIONSTATUS"));
                    lblActionDate.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "ACTIONDATE")).AddMinutes(lintMinutes).ToString("dd-MMM-yyyy HH:mm:ss") + " " + ViewState["TIMEZONE"].ToString();
                    lblApplyDate.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "APPLYDATE")).AddMinutes(lintMinutes).ToString("dd-MMM-yyyy HH:mm:ss") + " " + ViewState["TIMEZONE"].ToString();
                    lblUser.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "USERID"));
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
        protected void cmdPrev_Click(object sender, EventArgs e)
        {
            bool blnPrev = SelectRecord("Prev");
            if (blnPrev == true)
            {
                GetSubjectInfo();
                GetAuditList(1);
            }
        }
        protected void cmdNext_Click(object sender, EventArgs e)
        {
            bool blnNext = SelectRecord("Next");
            if (blnNext == true)
            {
                GetSubjectInfo();
                GetAuditList(1);
            }
        }
        private bool SelectRecord(String strval)
        {
            string SiteIds = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblSites = null;
            DataTable dtblCRFObjectIds = null;
            bool blnReturn = false;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                lblStatusMsg.Text = "";
                
                dtblSites = new DataTable();
                strQuery.Length = 0;
                strQuery.Append("SELECT SITEID FROM SITE WHERE SITETYPE='P'");
                dtblSites = objDBHelper.FillDataTable(strQuery.ToString());
                for (int iSites = 0; iSites < dtblSites.Rows.Count; iSites++)
                {
                    SiteIds = SiteIds + dtblSites.Rows[iSites]["SITEID"].ToString()+",";
                }
                SiteIds = SiteIds.TrimEnd(',');

                strQuery.Length = 0;
                strQuery.Append("SELECT CRFOBJECTID FROM CRFDATA WHERE SITEID IN (" + SiteIds + ")ORDER BY SUBJECTID ");
                
                dtblCRFObjectIds = new DataTable();
                dtblCRFObjectIds = objDBHelper.FillDataTable(strQuery.ToString());
                if (strval == "Prev")
                {
                    int j;
                    for (j = 0; j < dtblCRFObjectIds.Rows.Count; j++)
                    {
                        if (dtblCRFObjectIds.Rows[j]["CRFOBJECTID"].ToString() == hinhCRFObjectID.Value)
                        {
                            break;
                        }
                    }

                    if (j == 0)
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["PreviousRecord"].ToString();
                        blnReturn = false;
                    }
                    else
                    {
                        j = j - 1;
                        hinhCRFObjectID.Value = dtblCRFObjectIds.Rows[j]["CRFOBJECTID"].ToString();
                    }
                }
                else
                {
                    int k;
                    int intFlag = 0;
                    for (k = 0; k < dtblCRFObjectIds.Rows.Count; k++)
                    {
                        if (dtblCRFObjectIds.Rows[k]["CRFOBJECTID"].ToString() == hinhCRFObjectID.Value)
                        {
                            intFlag = 1;
                        }
                        if (intFlag == 1)
                        {
                            if (dtblCRFObjectIds.Rows[k]["CRFOBJECTID"].ToString() != hinhCRFObjectID.Value)
                            {
                                break;
                            }
                        }
                    }
                    int kadd = k + 1;
                    if (kadd > dtblCRFObjectIds.Rows.Count)
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["NextRecord"].ToString();
                        blnReturn = false;
                    }
                    else
                    {
                        hinhCRFObjectID.Value = dtblCRFObjectIds.Rows[k]["CRFOBJECTID"].ToString();
                    }
                }
                blnReturn = true;
            }
            catch (Exception ExPrev)
            {
                blnReturn = false;
                AccLogHandler.LogException(strTrialName, ExPrev);
            }
            finally
            {
                if (dtblCRFObjectIds != null)
                    dtblCRFObjectIds.Dispose();
                if (dtblSites != null)
                    dtblSites.Dispose();
            }
            return blnReturn;
        }
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            try
            {
                DisplaySortedData(GetSortExpression(dbgAuditList, e));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            try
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
            catch (Exception)
            {
                // AccLogHandler.LogMessage(strTrialName, ExDisplaySortOrderImages.ToString());
                throw;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetAuditList(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            try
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
            catch (Exception)
            {
                // AccLogHandler.LogMessage(strTrialName, ExDisplaySortOrderImages.ToString());
                throw;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            try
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
            catch (Exception)
            {
                // AccLogHandler.LogMessage(strTrialName, ExDisplaySortOrderImages.ToString());
                throw;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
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
                        int lstrSortOrderNo;
                        string lstrColumn = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                        SearchSortExpression(lstrSortColumns, lstrColumn, out lstrSortOrder, out lstrSortOrderNo);
                        if (lstrSortOrderNo > 0)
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
                };
            }
        }
        #endregion "Sorting Methods"

    }
}