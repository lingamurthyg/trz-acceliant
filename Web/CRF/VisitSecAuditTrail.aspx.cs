/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : AuditTrials.aspx.cs
Type : Forum Interface 
Description : This page is used to display the audit Trial entries for visit and sections
Author : Venkatesan K 
Copyright : Trianz
Current Version : 0.01
Created on : 04-Apr-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription
0.01        12-Aug-2016     venkatesan.K  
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

namespace Acceliant.CRF
{
    public partial class VisitSecAuditTrail : System.Web.UI.Page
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
        delegate void DelMethodWithParam(int strParam);
        string strAdditionalWhereCondition = string.Empty;
        public string strColor = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Session["USERTIMEZONE"].ToString();

                DelMethodWithParam delParam = new DelMethodWithParam(GetAuditList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;

                    if (Request.QueryString["CRFObjectID"] != null)
                        hinhCRFObjectID.Value = Request.QueryString["CRFObjectID"].ToString();
                    if (Request.QueryString["VISITID"] != null)
                        HinhVisitID.Value = Request.QueryString["VISITID"].ToString();
                    if (Request.QueryString["SECTIONID"] != null)
                        HinhSectionID.Value = Request.QueryString["SECTIONID"].ToString();
                    if (Request.QueryString["SECTIONID"] != null)
                        HinhSectionID.Value = Request.QueryString["SECTIONID"].ToString();
                    if (Request.QueryString["FROMPAGE"] != null)
                        ViewState["FromPage"] = Request.QueryString["FROMPAGE"].ToString();
                    CheckPaperExist();
                    GetSubjectInfo();
                    Localization();
                    ViewState["SortExpression"] = "CRFTIMESTAMP DESC";
                    dbgAuditList.Attributes["SortExpression"] = "CRFTIMESTAMP DESC,";
                    GetAuditList(1);
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : Localization
      Description : This Method is used to assign localized text for controls and alerts
      Author : Venkatesan k
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] lstrarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_AUDIT", "RES_LBL_SUBJECT", "RES_LBL_SITEID", "RES_LBL_SCREENINGID", "RES_LBL_ID", "RES_LBL_INITIALS", "RES_MSG_NOPREVIOUSRECORD", "RES_MSG_NONEXTCORD" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();

                if (ViewState["SubjectVal"].ToString().ToLower() == "subject")
                {
                    ViewState["Subject"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    ViewState["Subject"] = ViewState["SubjectVal"].ToString();
                }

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

                string[] lstrarrResourceID = { "RES_LBL_AUDITTRIAL", "RES_LBL_ENTRIESFOUND", "RES_LBL_SEARCHCRITERIANOTFOUND" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceID);
                ViewState["AuditTrial"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["NoEntries"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();

                string[] lstrarrGridHeaderResourceId = { "RES_LBL_USER", "RES_LBL_DATEANDTIME", "RES_LBL_CRFFLDAUDTRL_DEVC", "RES_LBL_VERSION", "RES_LBL_VISIT", "RES_LBL_SECTION", "RES_LBL_FIELD", "RES_LBL_RPTOLDVALUE", "RES_LBL_RPTNEWVALUE", "RES_LBL_STATUS", "RES_LBL_COMMENT", "RES_LBL_MODIFIED" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId);
                ViewState["User"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["DateTime"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["Device"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["Version"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["Visit"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["Section"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["Field"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["OldValue"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["NewValue"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["Status"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["Comments"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["Modified"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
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
        private void CheckPaperExist()
        {
            CTAdmin objAdmin = new CTAdmin();
            ViewState["TrialPaperVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "TRIALPAPER");
            ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSubjectInfo
        Description : This Method is used to get subject information
        Author : Venkatesan k
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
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
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAuditList
        Description : This Method is used to get audit trial list
        Author : Venkatesan k
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAuditList(int pIntCurrentPage)
        {
            DataTable dtblAudits = null;
            try
            {
                double ldbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                Subject objSubjects = new Subject();
                dtblAudits = new DataTable();
                if (HinhSectionID.Value != "")
                {
                    ViewState["AdditionalWhereCondition"] = ViewState["AdditionalWhereCondition"].ToString() + "and lower(VISITID) like lower('" + HinhVisitID.Value + "') and lower(SECTIONID) like lower('" + HinhSectionID.Value + "')";
                }
                else
                {
                    ViewState["AdditionalWhereCondition"] = ViewState["AdditionalWhereCondition"].ToString() + "and lower(VISITID) like lower('" + HinhVisitID.Value + "')";
                }
                dtblAudits = objSubjects.GetAuditList(strTrialName, strLoginID, ldbltzdiff, hinhCRFObjectID.Value, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                if (ViewState["TrialPaperVal"].ToString() == "No")
                {
                    lblHeading.Text = " eCRF " + ViewState["AuditTrial"].ToString() + " (" + intTotalRecords + ")" + " -";
                }
                else
                {
                    lblHeading.Text = " CRF " + ViewState["AuditTrial"].ToString() + " (" + intTotalRecords + ")" + " -";
                }
                dbgAuditList.EmptyDataText = ViewState["NoEntries"].ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                if (dtblAudits != null)
                    if (dtblAudits.Rows.Count > 0)
                    {
                        // Get all DataRows where the name is the name you want.
                        IEnumerable<DataRow> rows = dtblAudits.Rows.Cast<DataRow>().Where(r => r["DESCRIPTION"].ToString() == "Data Changed through Adjudication.");
                        // Loop through the rows and change the name.
                        rows.ToList().ForEach(r => r.SetField("OLDVALUE", string.Empty));
                    }
                dbgAuditList.DataSource = dtblAudits;
                dbgAuditList.DataBind();
                if (Convert.ToString(ViewState["FromPage"]) == "Section")
                {
                    dbgAuditList.Columns[5].Visible = false;
                }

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
                    LinkButton lnkHeaderUser = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderUser");
                    LinkButton lnkHeaderTime = (LinkButton)e.Row.Cells[1].FindControl("lnkHeaderTime");
                    LinkButton lnkHeaderDevice = (LinkButton)e.Row.Cells[2].FindControl("lnkHeaderDevice");
                    LinkButton lnkHeaderVersionID = (LinkButton)e.Row.Cells[3].FindControl("lnkHeaderVersionID");
                    LinkButton lnkHeaderVisitName = (LinkButton)e.Row.Cells[4].FindControl("lnkHeaderVisitName");
                    LinkButton lnkHeaderSectionName = (LinkButton)e.Row.Cells[5].FindControl("lnkHeaderSectionName");
                    LinkButton lnkHeaderFieldName = (LinkButton)e.Row.Cells[6].FindControl("lnkHeaderFieldName");
                    LinkButton lnkHeaderOldValue = (LinkButton)e.Row.Cells[7].FindControl("lnkHeaderOldValue");
                    LinkButton lnkHeaderNewValue = (LinkButton)e.Row.Cells[8].FindControl("lnkHeaderNewValue");
                    LinkButton lnkHeaderDescription = (LinkButton)e.Row.Cells[9].FindControl("lnkHeaderDescription");
                    LinkButton lnkHeaderComments = (LinkButton)e.Row.Cells[10].FindControl("lnkHeaderComments");

                    lnkHeaderUser.Text = ViewState["User"].ToString();
                    lnkHeaderTime.Text = ViewState["DateTime"].ToString();
                    lnkHeaderDevice.Text = ViewState["Device"].ToString();
                    lnkHeaderVersionID.Text = ViewState["Version"].ToString();
                    lnkHeaderVisitName.Text = ViewState["Visit"].ToString();
                    lnkHeaderSectionName.Text = ViewState["Section"].ToString();
                    lnkHeaderFieldName.Text = ViewState["Field"].ToString();
                    lnkHeaderOldValue.Text = ViewState["OldValue"].ToString();
                    lnkHeaderNewValue.Text = ViewState["NewValue"].ToString();
                    lnkHeaderDescription.Text = ViewState["Status"].ToString();
                    lnkHeaderComments.Text = ViewState["Comments"].ToString();

                    TextBox txtLoginID = (TextBox)e.Row.Cells[0].FindControl("txtLoginID");
                    TextBox txtDateTime = (TextBox)e.Row.Cells[1].FindControl("txtDateTime");
                    TextBox txtDevice = (TextBox)e.Row.Cells[2].FindControl("txtDevice");
                    TextBox txtVersionID = (TextBox)e.Row.Cells[3].FindControl("txtVersionID");
                    TextBox txtVisitName = (TextBox)e.Row.Cells[4].FindControl("txtVisitName");
                    TextBox txtSectionName = (TextBox)e.Row.Cells[5].FindControl("txtSectionName");
                    TextBox txtFieldName = (TextBox)e.Row.Cells[6].FindControl("txtFieldName");
                    TextBox txtOldValue = (TextBox)e.Row.Cells[7].FindControl("txtOldValue");
                    TextBox txtNewValue = (TextBox)e.Row.Cells[8].FindControl("txtNewValue");
                    TextBox txtDescription = (TextBox)e.Row.Cells[9].FindControl("txtDescription");
                    TextBox txtComments = (TextBox)e.Row.Cells[10].FindControl("txtComments");


                    txtLoginID.Text = Convert.ToString(ViewState["LoginIDText"]);
                    txtDateTime.Text = Convert.ToString(ViewState["DateTimeText"]);
                    txtDevice.Text = Convert.ToString(ViewState["DeviceText"]);
                    txtVersionID.Text = Convert.ToString(ViewState["VersionIDText"]);
                    txtVisitName.Text = Convert.ToString(ViewState["VisitNameText"]);
                    txtSectionName.Text = Convert.ToString(ViewState["SectionNameText"]);
                    txtFieldName.Text = Convert.ToString(ViewState["FieldNameText"]);
                    txtOldValue.Text = Convert.ToString(ViewState["OldValueText"]);
                    txtNewValue.Text = Convert.ToString(ViewState["NewValueText"]);
                    txtDescription.Text = Convert.ToString(ViewState["DescriptionText"]);
                    txtComments.Text = Convert.ToString(ViewState["CommentsText"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblUser = (Label)e.Row.Cells[0].FindControl("lblUser");
                    Label lblTimeStamp = (Label)e.Row.Cells[1].FindControl("lblTimeStamp");
                    Label lblDevice = (Label)e.Row.Cells[2].FindControl("lblDevice");
                    Label lblVersion = (Label)e.Row.Cells[3].FindControl("lblVersion");
                    Label lblVisitName = (Label)e.Row.Cells[4].FindControl("lblVisitName");
                    Label lblSectionName = (Label)e.Row.Cells[5].FindControl("lblSectionName");
                    Label lblFieldName = (Label)e.Row.Cells[6].FindControl("lblFieldName");
                    Label lblOldValue = (Label)e.Row.Cells[7].FindControl("lblOldValue");
                    Label lblNewValue = (Label)e.Row.Cells[8].FindControl("lblNewValue");
                    Label lblStatus = (Label)e.Row.Cells[9].FindControl("lblStatus");
                    Label lblComments = (Label)e.Row.Cells[10].FindControl("lblComments");

                    double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                    int lintMinutes = Convert.ToInt32(pdbltzdiff * 60);
                    lblUser.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME")) + " ( " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID")) + " )";
                    lblTimeStamp.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP")) + " " + strTimeZone;
                    lblDevice.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DEVICETYPE")).ToUpper();
                    lblVersion.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID"));
                    lblVisitName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME"));
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL"));
                    lblFieldName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));
                    lblOldValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OLDVALUE"));
                    lblNewValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VALUE"));
                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                    lblComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch (Exception ExdbgAuditListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgAuditListRowDataBound);
            }
            finally
            {
                Int32 dsd = dbgAuditList.Columns.Count;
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
            DisplaySortedData(GetSortExpression(dbgAuditList, e));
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
            string[] lsortColumns = null;
            string lsortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (lsortAttribute != String.Empty)
            {
                lsortColumns = lsortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (lsortAttribute.IndexOf(e.SortExpression) == 0 || lsortAttribute.StartsWith(e.SortExpression))
                lsortAttribute = ModifySortExpression(lsortColumns, e.SortExpression);
            else
                lsortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = lsortAttribute;
            return lsortAttribute;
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
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetAuditList(1);
            //dviwUserList.Sort = sortExpression;
            //dbgUserList.DataSource = dviwUserList;
            //dbgUserList.DataBind();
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
            string lstrascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string lstrdescSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (lstrascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = lstrdescSortExpression;
                else if (lstrdescSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = lstrascSortExpression;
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
            string[] lsortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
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
                    SearchSortExpression(lsortColumns, column, out sortOrder, out sortOrderNo);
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
        #endregion "Sorting Methods"

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Filter
        Description : This Method is used filtering in audit list
        Author : Venkatesan k
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Filter()
        {
            string lstrAdditionalWhereCondition = string.Empty;
            string lstrLoginIDSearchText = string.Empty;
            string lstrDateTimeSearchText = string.Empty;
            string lstrDeviceSearchText = string.Empty;
            string lstrVersionIDSearchText = string.Empty;
            string lstrVisitNameSearchText = string.Empty;
            string lstrSectionNameSearchText = string.Empty;
            string lstrFieldNameSearchText = string.Empty;
            string lstrOldValueSearchText = string.Empty;
            string lstrNewValueSearchText = string.Empty;
            string lstrStatus = string.Empty;
            string lstrCommentsSearchText = string.Empty;

            GridViewRow gvRow = dbgAuditList.HeaderRow;
            TextBox txtLoginID = (TextBox)gvRow.Cells[0].FindControl("txtLoginID");
            TextBox txtDateTime = (TextBox)gvRow.Cells[1].FindControl("txtDateTime");
            TextBox txtDevice = (TextBox)gvRow.Cells[2].FindControl("txtDevice");
            TextBox txtVersionID = (TextBox)gvRow.Cells[3].FindControl("txtVersionID");
            TextBox txtVisitName = (TextBox)gvRow.Cells[4].FindControl("txtVisitName");
            TextBox txtSectionName = (TextBox)gvRow.Cells[5].FindControl("txtSectionName");
            TextBox txtFieldName = (TextBox)gvRow.Cells[6].FindControl("txtFieldName");
            TextBox txtOldValue = (TextBox)gvRow.Cells[7].FindControl("txtOldValue");
            TextBox txtNewValue = (TextBox)gvRow.Cells[8].FindControl("txtNewValue");
            TextBox txtDescription = (TextBox)gvRow.Cells[9].FindControl("txtDescription");
            TextBox txtComments = (TextBox)gvRow.Cells[10].FindControl("txtComments");

            if (txtLoginID.Text.Trim() != string.Empty)
            {
                lstrLoginIDSearchText = txtLoginID.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(LOGINID) like lower('" + lstrLoginIDSearchText + "') ";
                ViewState["LoginIDText"] = txtLoginID.Text;
            }
            if (txtDateTime.Text.Trim() != string.Empty)
            {
                lstrDateTimeSearchText = txtDateTime.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(TIMESTAMP) like lower('" + lstrDateTimeSearchText + "') ";
                ViewState["DateTimeText"] = txtDateTime.Text;
            }
            if (txtDevice.Text.Trim() != string.Empty)
            {
                lstrDeviceSearchText = txtDevice.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(DEVICETYPE) like lower('" + lstrDeviceSearchText + "') ";
                ViewState["DeviceText"] = txtDevice.Text;
            }
            if (txtVersionID.Text.Trim() != string.Empty)
            {
                lstrVersionIDSearchText = txtVersionID.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(VERSIONID) like lower('" + lstrVersionIDSearchText + "') ";
                ViewState["VersionIDText"] = txtVersionID.Text;
            }
            if (txtVisitName.Text.Trim() != string.Empty)
            {
                lstrVisitNameSearchText = txtVisitName.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(VISITNAME) like lower('" + lstrVisitNameSearchText + "') ";
                ViewState["VisitNameText"] = txtVisitName.Text;
            }
            if (txtSectionName.Text.Trim() != string.Empty)
            {
                lstrSectionNameSearchText = txtSectionName.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(SECTIONLABEL) like lower('" + lstrSectionNameSearchText + "') ";
                ViewState["SectionNameText"] = txtSectionName.Text;
            }
            if (txtFieldName.Text.Trim() != string.Empty)
            {
                lstrFieldNameSearchText = txtFieldName.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(FIELDNAME) like lower('" + lstrFieldNameSearchText + "') ";
                ViewState["FieldNameText"] = txtFieldName.Text;
            }
            if (txtOldValue.Text.Trim() != string.Empty)
            {
                lstrOldValueSearchText = txtOldValue.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(OLDVALUE) like lower('" + lstrOldValueSearchText + "') ";
                ViewState["OldValueText"] = txtOldValue.Text;
            }
            if (txtNewValue.Text.Trim() != string.Empty)
            {
                lstrNewValueSearchText = txtNewValue.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(VALUE) like lower('" + lstrNewValueSearchText + "') ";
                ViewState["NewValueText"] = txtNewValue.Text;
            }
            if (txtDescription.Text.Trim() != string.Empty)
            {
                lstrStatus = txtDescription.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(DESCRIPTION) like lower('" + lstrStatus + "') ";
                ViewState["DescriptionText"] = txtDescription.Text;
            }
            if (txtComments.Text.Trim() != string.Empty)
            {
                lstrCommentsSearchText = txtComments.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(COMMENTS) like lower('" + lstrCommentsSearchText + "') ";
                ViewState["CommentsText"] = txtComments.Text;
            }


            ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
            GetAuditList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset.
        Description : This Method is used reseting to old list after filter
        Author : Venkatesan k
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["LoginIDText"] = string.Empty;
            ViewState["DateTimeText"] = string.Empty;
            ViewState["DeviceText"] = string.Empty;
            ViewState["VersionIDText"] = string.Empty;
            ViewState["VisitNameText"] = string.Empty;
            ViewState["SectionNameText"] = string.Empty;
            ViewState["FieldNameText"] = string.Empty;
            ViewState["OldValueText"] = string.Empty;
            ViewState["NewValueText"] = string.Empty;
            ViewState["DescriptionText"] = string.Empty;
            ViewState["CommentsText"] = string.Empty;
            GetAuditList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdPrev_Click(object sender, EventArgs e)
        {
            bool lblnPrev = SelectRecord("Prev");
            if (lblnPrev == true)
            {
                GetSubjectInfo();
                GetAuditList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
        }
        protected void cmdNext_Click(object sender, EventArgs e)
        {
            bool lblnNext = SelectRecord("Next");
            if (lblnNext == true)
            {
                GetSubjectInfo();
                GetAuditList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
        }

        private bool SelectRecord(String strval)
        {
            string lstrSiteIds = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblSites = null;
            DataTable dtblCRFObjectIds = null;
            bool lblnReturn = false;
            try
            {
                lblStatusMsg.Text = "";
                Site objSite = new Site();
                dtblSites = new DataTable();
                dtblSites = objSite.GetAllSites(strTrialName, strLoginID);
                for (int i = 0; i < dtblSites.Rows.Count; i++)
                {
                    lstrSiteIds = lstrSiteIds + dtblSites.Rows[i]["SITEID"].ToString() + ",";
                }
                lstrSiteIds = lstrSiteIds.TrimEnd(',');

                strQuery.Length = 0;
                strQuery.Append("SELECT CRFOBJECTID FROM CRFDATA WHERE SITEID IN (" + lstrSiteIds + ")ORDER BY SUBJECTID ");
                DBHelper objDBHelper = new DBHelper(strTrialName);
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
                        lblnReturn = false;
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
                        lblnReturn = false;
                    }
                    else
                    {
                        hinhCRFObjectID.Value = dtblCRFObjectIds.Rows[k]["CRFOBJECTID"].ToString();
                    }
                }
                lblnReturn = true;
            }
            catch (Exception ExPrev)
            {
                lblnReturn = false;
                AccLogHandler.LogException(strTrialName, ExPrev);
            }
            finally
            {
                if (dtblCRFObjectIds != null)
                    dtblCRFObjectIds.Dispose();
                if (dtblSites != null)
                    dtblSites.Dispose();
            }
            return lblnReturn;
        }
        private enum AuditTrailStatus
        {
            SubjectInitials = 1,
            ScreeningID = 2,
            SiteAssignment = 3,
            SubjectID = 4,
            ScreeningDate = 5,
            EnrollmentDate = 6,
            InitialEntry = 7,
            Enrollment = 8
        }

    }
}