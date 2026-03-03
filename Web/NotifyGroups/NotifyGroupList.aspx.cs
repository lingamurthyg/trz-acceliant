/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : NotifyGroups
File Name : NotifyGroupList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the user group list
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Sep-2012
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
namespace Acceliant.NotifyGroups
{
    public partial class NotifyGroupList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        public string strViewPermission = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            Initialize();
            if (!IsPostBack)
            {
                ViewState["intCurrentPage"] = "1";
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Localization();
                if (strSearchValue != "" && strSearchValue.ToUpper() != "ALL")
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and IsActive = " + strSearchValue + " ";
                ViewState["SortExpression"] = "NAME ASC";
                GetGroupList(1);
                dbgGroupList.Attributes["SortExpression"] = "NAME ASC,";
            }          
        }

        #region "User Defined Functions"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method used to Initialize all the entry level variables and controls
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetGroupList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                    strViewPermission = ViewState["ViewPermission"].ToString();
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
        Description : This Method used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            int i = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[10];
                strarrResourceId[0] = "RES_LBL_NOTIFICATIONGROUPS";
                strarrResourceId[1] = "RES_LBL_GROUPSFOUND";
                strarrResourceId[2] = "RES_LBL_CREATENEWGROUP";
                strarrResourceId[3] = "RES_BTN_SETNOTIFICATIONSTATUS";
                strarrResourceId[4] = "RES_LBL_GROUP";
                strarrResourceId[5] = "RES_LBL_USERLIST";
                strarrResourceId[6] = "RES_LBL_FILTER";
                strarrResourceId[7] = "RES_LBL_RESET";
                strarrResourceId[8] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[9] = "RES_MSG_FILTERNOSPECIALCHARS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["NOTIFICATIONGROUPS"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                //lblGroupListHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " : ";
                ViewState["GROUPSFOUND"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdShow.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["lblGroup"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["lblUserList"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                //dbgGroupList.Columns[0].HeaderText = ViewState["lblGroup"].ToString();
                //dbgGroupList.Columns[1].HeaderText = ViewState["lblUserList"].ToString();
                dbgGroupList.EmptyDataText = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                string[] strarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_ALLNOTIFYGROUPSTRNGWITHAN" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrWildCardmsgResourceId);
                for (i = 0; i < dtblResources.Rows.Count; i++)
                {
                    lblUserNameSearchResult.Text = lblUserNameSearchResult.Text + " " + dtblResources.Rows[i]["RESOURCEVALUE"].ToString();
                }
                lblUserNameSearchResult.Text.Trim();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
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
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "3304");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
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
        Function Name : GetGroupList
        Description : This Method is used to get group list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetGroupList(int pIntCurrentPage)
        {
            DataTable dtblGroups = new DataTable();
            string strResourceDesc = string.Empty;
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                NotifyGroup objNotifyGroup = new NotifyGroup();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblGroups = objNotifyGroup.GetGroupList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblGroupListHeading.Text = ViewState["NOTIFICATIONGROUPS"].ToString() + " (" + intTotalRecords.ToString() + ")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgGroupList.DataSource = dtblGroups;
                dbgGroupList.DataBind();
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblGroups.Dispose();
            }
        }
        #endregion "User Defined Functions"
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgGroupList, e));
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
            GetGroupList(1);
            //dviwUserList.Sort = sortExpression;
            //dbgUserList.DataSource = dviwUserList;
            //dbgUserList.DataBind();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : GOWRISHANKAR S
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
        Author : GOWRISHANKAR S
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
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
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
                    //((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "LinkStyleBold";
                    SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                    if (sortOrderNo > 0)
                    {
                        if (sortOrder.Equals("ASC"))
                        {
                            System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                            imgUp.ImageUrl = "~/images/SortUp.png";
                            Table tbl = new Table();
                            TableRow tblrow = new TableRow();
                            TableCell tblcell = new TableCell();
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
        protected void cmdCreateMewGroup_Click(object sender, EventArgs e)
        {
            Server.Transfer("AddUpdateNotifyGroup.aspx?PageSelected=NotifyGroup");
        }

        protected void cmdSetNotificationStatus_Click(object sender, EventArgs e)
        {
            Server.Transfer("NotifyStatus.aspx?PageSelected=NotifyStatus");
        }

        protected void cmdShow_Click(object sender, EventArgs e)
        {
            FilterUsers();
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
            GridViewRow gvRow = dbgGroupList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtGroupName = (TextBox)gvRow.Cells[0].FindControl("txtGroupName");
                if (txtGroupName.Text.Trim() != string.Empty)
                {
                    strUserSearchText = txtGroupName.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(NAME) like upper('" + strUserSearchText + "') ";
                }
                ViewState["txtGroupName"] = txtGroupName.Text.Trim();
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetGroupList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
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
            ViewState["txtGroupName"] = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            GetGroupList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void dbgGroupList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lkbGroupName = (LinkButton)e.Row.Cells[0].FindControl("lkbGroupName");
                    TextBox txtGroupName = (TextBox)e.Row.Cells[0].FindControl("txtGroupName");
                    LinkButton lkbUsers = (LinkButton)e.Row.Cells[1].FindControl("lkbUsers");
                    lkbGroupName.Text = Convert.ToString(ViewState["lblGroup"]);
                    lkbUsers.Text = Convert.ToString(ViewState["lblUserList"]);
                    txtGroupName.Text = Convert.ToString(ViewState["txtGroupName"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkGroupName = (HyperLink)e.Row.Cells[0].FindControl("lnkGroupName");
                    HiddenField hinhGroupId = (HiddenField)e.Row.Cells[0].FindControl("hinhGroupId");
                    Label lblUsers = (Label)e.Row.Cells[1].FindControl("lblUsers");
                    lnkGroupName.Text = (string)DataBinder.Eval(e.Row.DataItem, "NAME");
                    hinhGroupId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ADDRESSID"));
                    if (strViewPermission=="1")
                        lnkGroupName.NavigateUrl = "AddUpdateNotifyGroup.aspx?PageSelected=NotifyGroupList&Mode=E&GroupId=" + hinhGroupId.Value;
                    lblUsers.Text = (string)DataBinder.Eval(e.Row.DataItem, "SMTPADDRESS");
                }
            }
            catch (Exception ExdbgGroupListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgGroupListRowDataBound);
            }
            finally
            {
            }
        }
    }
}