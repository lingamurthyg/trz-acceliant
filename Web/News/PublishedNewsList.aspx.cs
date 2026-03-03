/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : News
File Name : PublishedNewsList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the published News articles
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 05-Sep-2012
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.News
{
    public partial class PublishedNewsList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strLanguage = string.Empty;
        int intPageNumber = 1;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        public string strMsgUserSearchNoSpecialChars = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strEditPermission = string.Empty;
        string strDeletePermission = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "PUBLISHDATE DESC";
                    FilterReadNews();
                    dbgReadNewsList.Attributes["SortExpression"] = "PUBLISHDATE DESC,";
                }
                if (strDeletePermission == "1")
                {
                    cmdDelete.Attributes.Add("onclick", "javascript:return CheckSelect('" + lblMessage.ClientID + "','" + ViewState["AlertNewsArticleToDelete"].ToString() + "','" + ViewState["AlertDeleteArticles"].ToString() + "');");
                    cmdDelete.Visible = true;
                }
                else
                    cmdDelete.Visible = false;
                if (strEditPermission == "1")
                {
                    cmdEdit.Attributes.Add("onclick", "javascript:return checkEditBoxStatus('" + lblMessage.ClientID + "','" + ViewState["AlertSelectNewsArticleToEdit"].ToString() + "','" + ViewState["AlertSelectNewsArticle"].ToString() + "');");
                    cmdEdit.Visible = true;
                }
                else
                    cmdEdit.Visible = false;
                if (Convert.ToInt32(ViewState["CreateArticle"]) == 1)
                {
                    cmdCreateArticle.Visible = true;
                }
                else
                {
                    cmdCreateArticle.Visible = false;
                }
            }
            catch (Exception ExNewsListPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExNewsListPageLoad);
            }
        }
        #region "User Defined Functions"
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
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1202,1203,1200");
                if (dtblRole.Rows.Count > 0)
                {
                    strEditPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strDeletePermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["CreateArticle"] = dtblRole.Rows[2]["PERMISSION"].ToString();
                    ViewState["strEditPermission"] = strEditPermission;
                    ViewState["strDeletePermission"] = strDeletePermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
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
                lblMessage.Visible = true;
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                DelMethodWithParam delParam = new DelMethodWithParam(GetReadNewsList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (Convert.ToString(ViewState["strEditPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strEditPermission = ViewState["strEditPermission"].ToString();
                    strDeletePermission = ViewState["strDeletePermission"].ToString();
                }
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
            int intLoop = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[21];
                strarrResourceId[0] = "RES_LBL_READNEWSPAGETITLE";
                strarrResourceId[1] = "RES_MSG_ACCESSTODELETENEWSDENIED";
                strarrResourceId[2] = "RES_MSG_DELETEARTICLESPERMANENTLY";
                strarrResourceId[3] = "RES_MSG_SELECTANEWSARTICLETOEDIT";
                strarrResourceId[4] = "RES_MSG_SELECTONENEWSARTICLE";
                strarrResourceId[5] = "RES_LBL_PUBLISHEDARTICLES";
                strarrResourceId[6] = "RES_LBL_SELECTALLLINK";
                strarrResourceId[7] = "RES_LBL_CLEARALLLINK";
                strarrResourceId[8] = "RES_BTN_EDIT";
                strarrResourceId[9] = "RES_BTN_DELETE";
                strarrResourceId[10] = "RES_LBL_HEADLINES";
                strarrResourceId[11] = "RES_LBL_PUBLISHEDDATETIME";
                strarrResourceId[12] = "RES_LBL_SUBMITTEDBY";
                strarrResourceId[13] = "RES_LNK_PUBLISHEDNEWS";
                strarrResourceId[14] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[15] = "RES_LBL_FILTER";
                strarrResourceId[16] = "RES_LBL_RESET";
                strarrResourceId[17] = "RES_LBL_ARTICLESFOUND";
                strarrResourceId[18] = "RES_MSG_NORECORDSTOPUBLISH";
                strarrResourceId[19] = "RES_MSG_SELECTNEWSARTICLETODELETE";
                strarrResourceId[20] = "RES_LNK_CREATEARTICLE";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                //lblReadNewsHeading.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["ReadNewsList"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["EntriesFound"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["AlertNewsArticleToDelete"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["AlertDeleteArticles"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["AlertSelectNewsArticleToEdit"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["AlertSelectNewsArticle"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdEdit.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                cmdCreateArticle.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_HEADLINES"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_PUBLISHEDDATETIME"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString() + "(" + Convert.ToString(Session["USERTIMEZONE"]) + ")";
                ViewState["RES_LBL_SUBMITTEDBY"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                dbgReadNewsList.EmptyDataText = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                string[] strarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_ALLNEWSTITLETRNGWITHAN" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrWildCardmsgResourceId);
                for (intLoop = 0; intLoop < dtblResources.Rows.Count; intLoop++)
                {
                    lblUserNameSearchResult.Text = lblUserNameSearchResult.Text + " " + dtblResources.Rows[intLoop]["RESOURCEVALUE"].ToString();
                }
                lblUserNameSearchResult.Text.Trim();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMailList
        Description : To List selected type mails
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetReadNewsList(int pIntCurrentPage)
        {
            DataTable dtblMail = new DataTable();
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                CoreLibrary.News objNews = new CoreLibrary.News();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                objNews.GetReadNewsList(strTrialName, pdbltzdiff, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords, ref dtblMail);
                lblReadNewsHeading.Text = ViewState["ReadNewsList"].ToString() + " (" + intTotalRecords.ToString() + ")";
                //lblNewsFound.Text = ViewState["EntriesFound"].ToString() + " : " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgReadNewsList.DataSource = dtblMail;
                dbgReadNewsList.DataBind();
            }
            catch (Exception GetReadNewsList)
            {
                AccLogHandler.LogException(strTrialName, GetReadNewsList);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterMails
        Description : To filter selected type mails
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterReadNews()
        {
            try
            {
                strAdditionalWhereCondition = string.Empty;
                string strUserSearchText = string.Empty;
                string strStatus = string.Empty;
                GridViewRow gvRow = dbgReadNewsList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtNewsTitle = (TextBox)gvRow.Cells[1].FindControl("txtNewsTitle");
                    TextBox txtNewsCreatedBy = (TextBox)gvRow.Cells[2].FindControl("txtNewsCreatedBy");
                    if (txtNewsTitle.Text.Trim() != string.Empty)
                    {
                        strUserSearchText = txtNewsTitle.Text.Replace('*', '%');
                        strAdditionalWhereCondition = " where upper(NEWSTITLE) like upper('" + strUserSearchText + "') ";
                    }
                    ViewState["txtNewsTitle"] = txtNewsTitle.Text.Trim();
                    if (txtNewsCreatedBy.Text.Trim() != string.Empty)
                    {
                        strUserSearchText = txtNewsCreatedBy.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " and LOGINID like '" + strUserSearchText + "' ";
                        else
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " WHERE LOGINID like '" + strUserSearchText + "' ";
                    }
                    ViewState["txtNewsCreatedBy"] = txtNewsCreatedBy.Text.Trim();
                }
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetReadNewsList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterReadNews)
            {
                AccLogHandler.LogException(strTrialName, ExFilterReadNews);
            }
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
            try
            {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["txtNewsTitle"] = string.Empty;
            ViewState["txtNewsCreatedBy"] = string.Empty;
            GetReadNewsList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            }
            catch (Exception ExReset)
            {
                AccLogHandler.LogException(strTrialName, ExReset);
            }
        }
        #endregion "User Defined Functions"
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgReadNewsList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the list
        Author : GOWRISHANKAR S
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
        Description : This Method is used to display sorted data for the list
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
            GetReadNewsList(1);
            //dviwUserList.Sort = sortExpression;
            //dbgUserList.DataSource = dviwUserList;
            //dbgUserList.DataBind();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the list
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int intLoop = 0; intLoop < sortColumns.Length; intLoop++)
            {
                if (ascSortExpression.Equals(sortColumns[intLoop]))
                    sortColumns[intLoop] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[intLoop]))
                    sortColumns[intLoop] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : GOWRISHANKAR S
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
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            try
            {
                CoreLibrary.Common objCommon = new Common();
                objCommon.DisplaySortOrderImages(pstrSortExpression, dbgRow);
            }
            catch (Exception ExDisplaySortOrderImages)
            {
                AccLogHandler.LogMessage(strTrialName, ExDisplaySortOrderImages.ToString());
            }
        }
        #endregion "Sorting Methods"
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterReadNews();
            }
            catch (Exception ExcmdFilterClick)
            {
                AccLogHandler.LogException(strTrialName, ExcmdFilterClick);
            }
            finally
            {
            }
        }

        protected void dbgReadNewsList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgReadNewsList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    LinkButton lkbNewsTitle = (LinkButton)e.Row.Cells[1].FindControl("lkbNewsTitle");
                    LinkButton lkbLoginID = (LinkButton)e.Row.Cells[2].FindControl("lkbLoginID");
                    LinkButton lkbPublishedDate = (LinkButton)e.Row.Cells[3].FindControl("lkbPublishedDate");
                    lkbNewsTitle.Text = Convert.ToString(ViewState["RES_LBL_HEADLINES"]);
                    lkbLoginID.Text = Convert.ToString(ViewState["RES_LBL_SUBMITTEDBY"]);
                    lkbPublishedDate.Text = Convert.ToString(ViewState["RES_LBL_PUBLISHEDDATETIME"]);

                    TextBox txtNewsTitle = (TextBox)e.Row.Cells[1].FindControl("txtNewsTitle");
                    TextBox txtNewsCreatedBy = (TextBox)e.Row.Cells[2].FindControl("txtNewsCreatedBy");
                    txtNewsTitle.Text = Convert.ToString(ViewState["txtNewsTitle"]);
                    txtNewsCreatedBy.Text = Convert.ToString(ViewState["txtNewsCreatedBy"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhNewsId = (HiddenField)e.Row.Cells[0].FindControl("hinhNewsId");
                    HyperLink lnkNewsTitle = (HyperLink)e.Row.Cells[1].FindControl("lnkNewsTitle");
                    Label lblLoginId = (Label)e.Row.Cells[2].FindControl("lblLoginId");
                    Label lblPublishedDate = (Label)e.Row.Cells[3].FindControl("lblPublishedDate");
                    hinhNewsId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NEWSITEMID"));
                    lnkNewsTitle.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NEWSTITLE"));
                    lnkNewsTitle.NavigateUrl = "DisplayPubNews.aspx?PageSelected=News&Mode=E&NEWSITEMID=" + hinhNewsId.Value;
                    lblLoginId.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblPublishedDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PUBLISHDATE"));
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgReadNewsList.ClientID + "')");
                }
            }
            catch (Exception ExdbgReadNewsListRowBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgReadNewsListRowBound);
            }
            finally
            {
            }
        }
        public void FuncDel()
        {
            bool blnEditChk;
            string strNewsItemIds = string.Empty;
            int intNewsItemId = 0;
            int intExeucteResult = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                foreach (GridViewRow dbgRow in dbgReadNewsList.Rows)
                {
                    intNewsItemId = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhNewsId")).Value);
                    blnEditChk = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;
                    if (blnEditChk)
                    {
                        strNewsItemIds = strNewsItemIds + "," + intNewsItemId.ToString();
                    }
                }
                if (strNewsItemIds.Length > 0)
                {
                    strNewsItemIds = strNewsItemIds.TrimStart(',');
                    intExeucteResult = objDBHelper.ExecuteNonQuery("DELETE FROM NEWSPAGEPUBLISHED WHERE NEWSITEMID IN ( " + strNewsItemIds + ")");
                }
            }
            catch (Exception exFuncDel)
            {
                AccLogHandler.LogException(strTrialName, exFuncDel);
            }
            finally
            {
            }
            GetReadNewsList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        public void FuncEdit()
        {
            bool blnEditChk;
            int intNewsItemId = 0;
            foreach (GridViewRow dbgRow in dbgReadNewsList.Rows)
            {
                intNewsItemId = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhNewsId")).Value);
                blnEditChk = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;
                if (blnEditChk)
                {
                    Server.Transfer("EditPublishedNews.aspx?PageSelected=News&NewsID=" + intNewsItemId.ToString());
                    break;
                }
            }
        }
        protected void cmdEdit_Click(object sender, EventArgs e)
        {
            FuncEdit();
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            FuncDel(); 
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}