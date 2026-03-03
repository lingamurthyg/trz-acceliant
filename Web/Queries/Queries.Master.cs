/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : Queries.master.cs
Type : User Interface 
Description : Thsi page is used to diaplay the Queries master details
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Jun-2013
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
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Queries
{
    public partial class QueriesMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strBackFillSites = string.Empty;
        public string strBackFillInvestigator = string.Empty;
        public string strBackFillPrintLog = string.Empty;
        public string strBackFillPrintDraftLog = string.Empty;
        public string strBackFillGlobalUpdate = string.Empty;
        public string strBackFillBulkFax = string.Empty;
        public string strBackFillFaxLog = string.Empty;
        public string strBackFillBulkQueryClose = string.Empty;
        public string strQueriesViewPermission = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                //if (hinhDisplayFlag.Value.Trim() == "Sites" || hinhDisplayFlag.Value.Trim() == "Investigator")
                //    pnlSitesInvestigator.Visible = true;
                //else
                //    pnlSitesInvestigator.Visible = false;
                if (Convert.ToString(ViewState["strQueriesViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strQueriesViewPermission = ViewState["strQueriesViewPermission"].ToString();
                }
                Localization();
                if (!IsPostBack)
                {
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    if (Convert.ToString(Session["Selected"]) != string.Empty)
                        FilterList();
                    else
                        GetSiteList();
                }
            }
            catch (Exception ExUserMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExUserMasterPageLoad);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteList
        Description : This Method is used to get site list for the logged in user
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void GetSiteList()
        {
            string strResourceDesc = string.Empty;
            try
            {
                DBQuery objDBQuery = new DBQuery();
                //rptSiteList.DataSource = objDBQuery.GetUserSiteList(strTrialName, strLoginID, ViewState["AdditionalWhereCondition"].ToString()); 
                //rptSiteList.DataBind();
            }
            catch (Exception ExGetSiteList)
            {
                AccLogHandler.LogException(strTrialName, ExGetSiteList);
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
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2000");
                //2000 - View Queries.  
                if (dtblRole.Rows.Count > 0)
                {
                    strQueriesViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["strQueriesViewPermission"] = strQueriesViewPermission;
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
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            string strBackFill = "selectedlist-bg";
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[11];
                strarrResourceId[0] = "RES_LNK_QUERIES";
                strarrResourceId[1] = "RES_LBL_SITES";
                strarrResourceId[2] = "RES_LBL_INVESTIGATOR";
                strarrResourceId[3] = "RES_LBL_PRINTLOG";
                strarrResourceId[4] = "RES_LBL_PRINTDRAFTLOG";
                strarrResourceId[5] = "RES_LBL_CRFQLST_UPDT";
                strarrResourceId[6] = "RES_LBL_FILTER";
                strarrResourceId[7] = "RES_LBL_RESET";
                strarrResourceId[8] = "RES_LBL_BULKFAX";
                strarrResourceId[9] = "RES_LBL_FAXLOG";
                strarrResourceId[10] = "RES_LBL_BULKQUERYCLOSE";
                
                
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                //lblModuleName.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                if (hinhDisplayFlag.Value.Trim() == "Sites" || hinhDisplayFlag.Value.Trim()==string.Empty)
                {
                    PageSelected = "Sites";
                    strBackFillSites = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "Investigator")
                {
                    PageSelected = "Investigator";
                    strBackFillInvestigator = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "PrintLog")
                {
                    PageSelected = "PrintLog";
                    strBackFillPrintLog = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "PrintDraftLog")
                {
                    PageSelected = "PrintDraftLog";
                    strBackFillPrintDraftLog = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "GlobalUpdateList")
                {
                    PageSelected = "GlobalUpdateList";
                    strBackFillGlobalUpdate = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "FAX")
                {
                    PageSelected = "FAX";
                    strBackFillBulkFax = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "FaxLog")
                {
                    PageSelected = "FaxLog";
                    strBackFillFaxLog = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "BulkQueryClose")
                {
                    PageSelected = "BulkQueryClose";
                    strBackFillBulkQueryClose = strBackFill;
                }
                lnkSites.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkInvestigator.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkPrintLog.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkPrintDraftLog.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lnkGlobalUpdate.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                //lnkBulkFax.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                //lnkFaxLog.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lnkBulkQueryClose.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                //cmdFilter.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                //cmdReset.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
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

        protected void rptSiteList_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {

                    HyperLink lnkSite = (HyperLink)e.Item.FindControl("lnkSite");
                    lnkSite.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SITEIDENTIFIER"));
                    if (hinhDisplayFlag.Value.Trim() == "Sites")
                        lnkSite.NavigateUrl = "~/Queries/QueryList.aspx?PageSelected=Sites&SearchType=S&SearchValue=" + Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SITEID")) + "&SITENAMEDISP=" + Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SITEIDENTIFIER"));
                    else
                        lnkSite.NavigateUrl = "~/Queries/QueryList.aspx?PageSelected=Investigator&SearchType=I&SearchValue=" + Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SITEID")) + "&SITENAMEDISP=" + Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SITEIDENTIFIER"));
                }
            }
            catch (Exception ExrptPrivilegeItemDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExrptPrivilegeItemDataBound);
            }
            finally
            {
            }
        }
        //protected void dbgList_RowDataBound(object sender, GridViewRowEventArgs e)
        //{
        //    if (e.Row.RowType == DataControlRowType.DataRow)
        //    {
        //        HiddenField hinhSiteId = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteId");
        //        HyperLink lnkSite = (HyperLink)e.Row.Cells[0].FindControl("lnkSite");
        //        HyperLink lnkInvestigator = (HyperLink)e.Row.Cells[0].FindControl("lnkInvestigator");
        //        hinhSiteId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
        //        lnkSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
        //        lnkInvestigator.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INVNAME"));
        //        lnkSite.NavigateUrl = "~/Queries/QueryList.aspx?PageSelected=Sites&SearchType=S&SearchValue=" + hinhSiteId.Value;
        //        lnkInvestigator.NavigateUrl = "~/Queries/QueryList.aspx?PageSelected=Investigator&SearchType=I&SearchValue=" + hinhSiteId.Value;
        //    }
        //}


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
            //txtFilter.Text = string.Empty;
            Session["Selected"] = string.Empty;
            GetSiteList();
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterQueries
        Description : This Method is used to filter query list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterList()
        {
            string strSearchText = string.Empty;
            string strAdditionalWhereCondition = string.Empty;
            try
            {
                //if (txtFilter.Text.Trim() != string.Empty)
                //{
                //    strSearchText = txtFilter.Text.Replace('*', '%');
                //    if (hinhDisplayFlag.Value.Trim() == "Sites")
                //        strAdditionalWhereCondition = " AND UPPER(SITEIDENTIFIER) like upper('" + strSearchText + "') ";
                //    else
                //        strAdditionalWhereCondition = " AND UPPER(INVNAME) like upper('" + strSearchText + "') ";
                //}
                //Session["Selected"] = txtFilter.Text.Trim();
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetSiteList();
            }
            catch (Exception ExFilterList)
            {
                AccLogHandler.LogException(strTrialName, ExFilterList);
            }
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterList();
        }
    }
}