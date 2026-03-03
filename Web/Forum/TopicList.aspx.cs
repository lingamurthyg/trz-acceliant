/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Forum
File Name : TopicList.aspx.cs
Type : Forum Interface 
Description : This page is used to display the topics
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Oct-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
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

namespace Acceliant.Forum
{
    public partial class TopicList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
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
        string strRedirectPath = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();            
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Session["USERTIMEZONE"].ToString();

                DelMethodWithParam delParam = new DelMethodWithParam(GetTopicList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                GetPermissions();
                if (!IsPostBack)
                {
                    if (strSearchValue == "ALL" || strSearchValue.Trim() == string.Empty)
                    {
                        chkAll.Checked = true;
                        ViewState["Selected"] = "ALL";
                    }
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "SUMMARY ASC";

                    if (strSearchValue != "" && strSearchValue.ToUpper() != "ALL")
                    {
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and PRIVATEFLAG in (" + strSearchValue + ")";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    }
                    dbgTopicList.Attributes["SortExpression"] = "SUMMARY ASC,";
                    GetTopicList(1);
                }
                strRedirectPath = "DeleteTopic.aspx?PageSelected=Forum&ArticleIDs=" + hinhArticleIDSelected.Value + "&Topic=" + hinhTopicText.Value + "&AuthorLogin=" + hinhAuthorSelected.Value;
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
                string[] strarrResourceID = { "RES_LBL_CREATETOPIC", "RES_LBL_DELETETOPIC", "RES_MSG_CLICKCHKBOXNEXTTOTOPICTODEL", "RES_LBL_REPLIES", "RES_LBL_FORUMTOPICS", "RES_MSG_TOPICSFOUND", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_PUBLIC", "RES_LBL_PRIVATE", "RES_LBL_ALL","RES_LBL_STATUS" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable(); 
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                cmdCreate.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["DeleteMsg"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["Replies"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["ForumTopics"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["ForumTopicsFound"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["ForumTopicsSearchCreiteria"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["PUBLIC"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["PRIVATE"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();

                lblStatus.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + ": ";
                chkAll.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                chkPublic.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                chkPrivate.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();

                string[] strarrGridHeaderResourceId = { "RES_LBL_TOPIC","RES_LBL_REPLIES", "RES_LNK_LASTREPLYCAPS", "RES_LBL_CREATEDBY", "RES_LBL_CREATEDON", "RES_LBL_TYPE" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                dbgTopicList.Columns[1].HeaderText = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                dbgTopicList.Columns[2].HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgTopicList.Columns[3].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " (" + strTimeZone + ")";
                dbgTopicList.Columns[4].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgTopicList.Columns[5].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " (" + (strTimeZone) + ")";
                dbgTopicList.Columns[6].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if(dtblResources!=null)
                dtblResources.Dispose();                
            }
        }
        private void GetTopicList(int pIntCurrentPage)
        {
            string strSearchDisp = string.Empty;
            DataTable dtblTopics = null;
            string strResourceDesc = string.Empty;            
            try
            {
                Acceliant.CoreLibrary.Forum objForumList = new CoreLibrary.Forum();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblTopics = new DataTable();
                dtblTopics = objForumList.GetTopicList(strTrialName, strLoginID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblForumHeading.Text = ViewState["ForumTopics"].ToString() + " (" + intTotalRecords+")";
                //lblForumFound.Text = ViewState["ForumTopicsFound"].ToString() + " : " + intTotalRecords;
                dbgTopicList.EmptyDataText = ViewState["ForumTopicsSearchCreiteria"].ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgTopicList.DataSource = dtblTopics;
                dbgTopicList.DataBind();                
            }
            catch (Exception ExGetTopicList)
            {
                AccLogHandler.LogException(strTrialName, ExGetTopicList);
            }
            finally
            {
                if(dtblTopics!=null)
                dtblTopics.Dispose();
            }
        }
        protected void dbgTopicList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);                    
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhArticleID = (HiddenField)e.Row.Cells[0].FindControl("hinhArticleID");
                    HiddenField hinhAuthorLogin = (HiddenField)e.Row.Cells[0].FindControl("hinhAuthorLogin");
                    HiddenField hinhTopicText = (HiddenField)e.Row.Cells[0].FindControl("hinhTopicText");  
                    hinhArticleID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ARTICLEID"));
                    hinhAuthorLogin.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "AUTHORLOGIN"));
                    hinhTopicText.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TEXT"));
                    HyperLink lnkTopicID = (HyperLink)e.Row.Cells[0].FindControl("lnkTopicID");
                    Label lblUserName = (Label)e.Row.Cells[2].FindControl("lblUserName");
                    Label lblType = (Label)e.Row.Cells[4].FindControl("lblType");
                    Label lblrepliescount = (Label)e.Row.Cells[1].FindControl("lblrepliescount");                    

                    lblUserName.Text = (string)DataBinder.Eval(e.Row.DataItem, "USERFULLNAME");
                    lnkTopicID.Text = (string)DataBinder.Eval(e.Row.DataItem, "SUMMARY");
                    lblType.Text = (string)DataBinder.Eval(e.Row.DataItem, "TYPE");
                    lblrepliescount.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPLIESCOUNT"));
                    lnkTopicID.NavigateUrl = "EditTopic.aspx?PageSelected=Forum&ArticleID=" + hinhArticleID.Value + "&UserName=" + lblUserName.Text;
                    chkSelect.Attributes.Add("onclick","javascript:return SelectTopic('" + hinhArticleID.Value + "','" + chkSelect.ClientID + "','" + chkSelect.Checked + "','" + lnkTopicID.Text + "','" + hinhAuthorLogin.Value + "')");
                }
            }
            catch (Exception ExdbgTopicListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgTopicListRowDataBound);
            }
            finally
            {                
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
            DisplaySortedData(GetSortExpression(dbgTopicList, e));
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
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetTopicList(1);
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
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[0] is LinkButton)
                {
                    string sortOrder;
                    int sortOrderNo;
                    string column = ((LinkButton)dbgRow.Cells[i].Controls[0]).CommandArgument;
                    ((LinkButton)dbgRow.Cells[i].Controls[0]).CssClass = "GridHeaderLink";
                    SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                    if (sortOrderNo > 0)
                    {
                        if (sortOrder.Equals("ASC"))
                        {
                            System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                            imgUp.ImageUrl = "~/images/SortUp.png";
                            dbgRow.Cells[i].Controls.Add(imgUp);
                        }
                        else if (sortOrder.Equals("DESC"))
                        {
                            System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                            imgDown.ImageUrl = "~/images/SortDown.png";
                            dbgRow.Cells[i].Controls.Add(imgDown);
                        }
                    }
                }
            }
        }
        #endregion "Sorting Methods"
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            Server.Transfer("CreateTopic.aspx?PageSelected=Forum");
        }
        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            if (hinhArticleIDSelected.Value == "")
            {
                lblStatusMsg.Text = ViewState["DeleteMsg"].ToString();
            }
            else
            {
                Server.Transfer(strRedirectPath);
            }
        }
        protected void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkPublic_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkPrivate_CheckedChanged(object sender, EventArgs e)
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
                if (Convert.ToString(ViewState["Selected"]) == string.Empty)
                    ViewState["Selected"] = "ALL";
                strPreviousStatus = Convert.ToString(ViewState["Selected"]).ToUpper();
                if (chkPublic.Checked)
                    strStatus = "'F',";
                if (chkPrivate.Checked)
                    strStatus = strStatus + "'T',";                
                strStatus = strStatus.TrimEnd(',');
                if (strStatus == "'F','T'" || strStatus == string.Empty)
                {
                    strStatus = "ALL";
                    chkAll.Checked = true;
                    chkPublic.Checked = false;
                    chkPrivate.Checked = false;
                }
                else
                {
                    if (strPreviousStatus != "ALL" && chkAll.Checked == true)
                    {
                        chkAll.Checked = true;
                        chkPublic.Checked = false;
                        chkPrivate.Checked = false;
                        strStatus = "ALL";
                    }
                    else
                        chkAll.Checked = false;
                }
                ViewState["Selected"] = strStatus;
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
                //strSearchValue = string.Empty;
                //if (Convert.ToString(ViewState["Selected"]) == string.Empty)
                //    ViewState["Selected"] = "ALL";
                //strSearchValue = Convert.ToString(ViewState["Selected"]);

                //if (strSearchValue == string.Empty)
                //{
                //    //lblSiteListSubHeading.Text = ViewState["SiteList"].ToString() + " ( " + ViewState["ALL"].ToString() + " ) - ";
                //}
                //else
                //{

                //    if (strSearchValue.ToUpper().Contains("ALL") || strSearchValue.Contains("'F','T'"))
                //        strSearchDisp = strSearchDisp + ViewState["ALL"].ToString() + ", ";
                //    else
                //    {
                //        if (strSearchValue.Contains("'F'"))
                //            strSearchDisp = strSearchDisp + ViewState["PUBLIC"].ToString() + ", ";
                //        if (strSearchValue.Contains("'T'"))
                //            strSearchDisp = strSearchDisp + ViewState["PRIVATE"].ToString() + ", ";                        
                //    }
                //    strSearchDisp = strSearchDisp.TrimEnd(' ', ',');
                //}
            }
            catch (Exception ExGetSelectedStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetSelectedStatus);
            }
        }
        private void Filter()
        {
            string strStatus = string.Empty;
            strStatus = Convert.ToString(ViewState["Selected"]);
            if (strStatus.ToUpper() != "ALL")
            {                
                if (strAdditionalWhereCondition.Length > 0)
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and PRIVATEFLAG in (" + strStatus + ") ";
                else
                    strAdditionalWhereCondition = " and PRIVATEFLAG in (" + strStatus + ") ";
            }

            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetTopicList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        #region GetPermissions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description   : This Method is used to get permission for the users to view reports
        Author        : Venkatesan.K
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;
            Role objRole = null;
            try
            {
                dtblRole = new DataTable();
                objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1302,1303");
                if (dtblRole.Rows.Count > 0)
                {
                    ViewState["CreateForum"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["DeleteForum"] = dtblRole.Rows[1]["PERMISSION"].ToString();

                    if ((Convert.ToString(ViewState["CreateForum"])) == "0")
                        cmdCreate.Visible = false;
                    if ((Convert.ToString(ViewState["DeleteForum"])) == "0")
                        cmdDelete.Visible = false;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (objRole != null)
                {
                    objRole = null;
                }
                if (dtblRole != null)
                {
                    dtblRole.Dispose();
                }
            }
        }
        #endregion
    }
}