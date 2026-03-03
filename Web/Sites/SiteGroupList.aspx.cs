/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : SiteGroupList.aspx.cs
Type : Site Interface 
Description : This page is used to list the site groups.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 05-Sep-2012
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
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;


namespace Acceliant.Sites
{
    public partial class SiteGroupList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
               
        protected void Page_Load(object sender, EventArgs e)
        {           
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();            
            if (!IsPostBack)
            {
                Localization();
                ViewState["SortExpression"] = "GROUPNAME ASC";
                dbgSiteGrpList.Attributes["SortExpression"] = "GROUPNAME ASC,";
                GetSiteGroupList();
            }
        }
       /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Localization
       Description : This method is used to load the data from resource files.
       Author : SARANYADEVI G
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Localization()
        {
            DataTable dtblResources = null;            
            try
            {
                string[] strarrResourceId = { "RES_LBL_GROUPS", "RES_LBL_SITELIST","RES_LBL_SITEGROUPS" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();            
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage,strarrResourceId);
                ViewState["GROUP"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["SITELIST"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["SiteGroups"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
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
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSiteGroupList
       Description : This method is used to get the list of groups.
       Author : SARANYADEVI G
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetSiteGroupList()
        {
            DataTable dtblGrplist = null;
            StringBuilder strQuery = new StringBuilder();
            try
            {
                dtblGrplist = new DataTable();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    Site objGrpSite = new Site();
                    dtblGrplist = objGrpSite.GetSiteGroupList(strTrialName, ViewState["SortExpression"].ToString());
                    lblTitle.Text = ViewState["SiteGroups"].ToString() + " (" + dtblGrplist.Rows.Count.ToString() + ") ";
                    //lblGroupsFound.Text = ViewState["OutCome"].ToString() + " : " + dtblGrplist.Rows.Count.ToString();
                    dbgSiteGrpList.DataSource = dtblGrplist;
                    dbgSiteGrpList.DataBind();
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT GROUPID,GROUPNAME FROM GROUPS ORDER BY " + ViewState["SortExpression"].ToString() + "");
                    DBHelper objDBHelper = new DBHelper(strTrialName);
                    dtblGrplist = objDBHelper.FillDataTable(strQuery.ToString());
                    lblTitle.Text = ViewState["SiteGroups"].ToString() + " (" + dtblGrplist.Rows.Count.ToString() + ") ";
                    //lblGroupsFound.Text = ViewState["OutCome"].ToString() + " : " +  dtblGrplist.Rows.Count.ToString();
                    dbgSiteGrpList.DataSource = dtblGrplist;
                    dbgSiteGrpList.DataBind();
                }
            }
            catch (Exception ExSiteGrpList)
            {
                AccLogHandler.LogException(strTrialName, ExSiteGrpList);
            }
            finally
            {
                if (dtblGrplist != null)
                    dtblGrplist.Dispose();
            }
        }
        protected void dbgSiteGrpList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strSiteList = string.Empty;
            string strSiteIds = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkHeaderGroup = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderGroup");
                    Label lblHeaderSite = (Label)e.Row.Cells[1].FindControl("lblHeaderSite");

                    lnkHeaderGroup.Text = ViewState["GROUP"].ToString();
                    lblHeaderSite.Text = ViewState["SITELIST"].ToString();

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HiddenField hinhGroupID = (HiddenField)e.Row.Cells[0].FindControl("hinhGroupID");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");
                    HyperLink lnkGroupName = (HyperLink)e.Row.Cells[0].FindControl("lnkGroupName");
                    hinhGroupID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GROUPID"));
                    Label lblSiteList = (Label)e.Row.Cells[1].FindControl("lblSiteList");

                    if (hinhGroupID.Value != "")
                    {
                        GetSiteIdsforGroup(strTrialName, Convert.ToInt32(hinhGroupID.Value), ref strSiteIds, ref strSiteList);
                        hinhSiteID.Value = strSiteIds;
                        lblSiteList.Text = strSiteList.TrimEnd(',');

                        lnkGroupName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GROUPNAME"));
                        lnkGroupName.NavigateUrl = "CreateUpdateSiteGroup.aspx?Mode=E&PageSelected=SiteGroup&GroupID=" + hinhGroupID.Value + "&SiteID=" + hinhSiteID.Value;
                    }
                }
            }
            catch (Exception ExdbgGroupSiteListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgGroupSiteListRowDataBound);
            }
            finally
            {
            }
        }
        private void GetSiteIdsforGroup(string pstrTrialName, int pintGroupId, ref string pstrSiteIds, ref string pstrSiteList)
        {
            string strSQL = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT  RTRIM((SELECT XMLAGG(XMLELEMENT(e,SITEID || ',')).EXTRACT('//text()').GetClobVal() SITEID FROM GROUPSITES WHERE GROUPSITES.GROUPID = " + pintGroupId + "),',') AS SITEID FROM GROUPS";
                }
                else
                {
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM GROUPSITES T WHERE GROUPID ='" + pintGroupId + "' FOR XML PATH('')),2,200000) AS SITEID";
                }
                pstrSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strSQL = string.Empty;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT XMLAGG(XMLELEMENT(e,SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() SITEIDENTIFIER FROM GROUPSITES INNER JOIN GROUPS ON GROUPSITES.GROUPID = GROUPS.GROUPID INNER JOIN SITE ON SITE.SITEID = GROUPSITES.SITEID WHERE GROUPS.GROUPID = " + pintGroupId + "";
                }
                else
                {
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS nvarchar)  FROM SITE T WHERE SITEID IN(" + pstrSiteIds + ") FOR XML PATH('')),2,200000) AS LISTOFSITES";
                }

                pstrSiteList = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetSiteIdsForGroup)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetSiteIdsForGroup);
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
            DisplaySortedData(GetSortExpression(dbgSiteGrpList, e));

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
            GetSiteGroupList();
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
                //LinkButton lnkSite = (LinkButton)dbgRow.Cells[i].FindControl("lnkSite");

                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }
                //((Label)dbgRow.Cells[1].Controls[indx]).CssClass = "GridHeaderLink";
                if (dbgRow.Cells[0].Controls.Count > 0 && dbgRow.Cells[0].Controls[indx] is LinkButton)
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
        #endregion "Sorting Methods"
    }
}