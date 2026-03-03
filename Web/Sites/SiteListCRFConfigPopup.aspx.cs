/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : SelectSiteList.aspx.cs
Type : Site Interface 
Description : This page is used to display the sites
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Sep-2012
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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Sites
{
    public partial class SiteListCRFConfigPopup : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 25;
        private int intTotalRecords = 0;
        string strAdditionalWhereCondition = string.Empty;
        int intCurrentPage = 0;        
        delegate void DelMethodWithParam(int strParam);
        int intChecked = 0;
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

                DelMethodWithParam delParam = new DelMethodWithParam(GetSiteList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["SortExpression"] = "SITEIDENTIFIER ASC";

                    if (Request.QueryString["FromPage"] != null)
                        ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["SiteIDs"] != null)
                        hinhSiteIds.Value = Request.QueryString["SiteIDs"].ToString();
                    if (hinhSiteIds.Value != string.Empty)
                        hinhSiteIds.Value = hinhSiteIds.Value + ",";
                    if (Request.QueryString["SiteIdentifiers"] != null)
                        hinhSiteIdentifiers.Value = Request.QueryString["SiteIdentifiers"].ToString();
                    if (hinhSiteIdentifiers.Value != string.Empty)
                        hinhSiteIdentifiers.Value = hinhSiteIdentifiers.Value + ",";
                    if (Request.QueryString["SelectionMode"] != null)
                        hinhSelectionMode.Value = Request.QueryString["SelectionMode"].ToString();
                    if (Request.QueryString["SelectedVersion"] != null)
                        hinhSelectedVersion.Value = Request.QueryString["SelectedVersion"].ToString();

                    hinhSelectionMode.Value = "M";
                    //hinhSelectedVersion.Value = "2";
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                        return;
                    }
                
                    Localization();
                    GetSiteList(1);                
                }
                cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd();");
                cmdClose.Attributes.Add("onclick", "javascript:return fnClose('" + ViewState["MsgCancel"].ToString() + "');");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrGridHeaderResourceId = { "RES_LBL_RPTSITEIDENTIFIER", "RES_LBL_INVESTIGATOR", "RES_LBL_VERSIONID" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["SiteID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["InvName"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["Version"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();


                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_LBL_WILDCHARSEARCHFORSITEIDS", "RES_MSG_SELECTEDSITES", "RES_MSG_DOYOUWANTTOCANCEL", "RES_LBL_SITELISTSITESFOUND", "RES_LBL_SEARCHCRITERIANOTFOUND" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdAdd.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblSelectedSites.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["MsgCancel"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["SitesFound"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["NoSites"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
            }
        }
        private void GetSiteList(int pIntCurrentPage)
        {
            DataTable dtblSites = null;
            string strversionID = string.Empty;
            try
            {
                Site objSiteList = new Site();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;

                if (hinhSelectedVersion.Value == "")
                {
                    strversionID = hinhSelectedVersion.Value.ToLower();
                    if(strversionID == "X")
                    {
                        strAdditionalWhereCondition = strAdditionalWhereCondition + "and ( SITECRFVERSION IS NULL)";
                    }
                    else
                    {
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and ( SITECRFVERSION ='" + strversionID + "' and SITECRFVERSION < '" + strversionID + "')";                        
                    }
                }
                else
                {
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and ( SITECRFVERSION IS NULL OR SITECRFVERSION < '" + hinhSelectedVersion.Value + "' )";
                }
                dtblSites = new DataTable();
                dtblSites = objSiteList.GetSiteList(strTrialName, strLoginID, strAdditionalWhereCondition, ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblTitle.Text = ViewState["SitesFound"].ToString()  + " " + dtblSites.Rows.Count.ToString();
                dbgSiteList.EmptyDataText = ViewState["NoSites"].ToString();
                //intTotalRecords = dtblSites.Rows.Count;
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgSiteList.DataSource = dtblSites;
                dbgSiteList.DataBind();
                CheckBox chkHeader = (CheckBox)dbgSiteList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (dtblSites.Rows.Count == 0)
                {
                    chkHeader.Checked = false;
                }
                else if (dtblSites.Rows.Count == intChecked)
                {
                    chkHeader.Checked = true;
                }

            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strTrialName, ExSiteList);
            }
            finally
            {
                dtblSites.Dispose();               
            }
        }
        protected void dbgSiteList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strSiteIDs = hinhSiteIds.Value.TrimEnd(',');
            string[] strarrSiteIDs = strSiteIDs.Split(',');
            int i = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderSiteID = (Label)e.Row.Cells[1].FindControl("lblHeaderSiteID");
                    Label lblHeaderInvName = (Label)e.Row.Cells[2].FindControl("lblHeaderInvName");
                    Label lblHeaderVersion = (Label)e.Row.Cells[3].FindControl("lblHeaderVersion");

                    lblHeaderSiteID.Text = ViewState["SiteID"].ToString();
                    lblHeaderInvName.Text = ViewState["InvName"].ToString();
                    lblHeaderVersion.Text = ViewState["Version"].ToString();

                    TextBox txtsiteid = (TextBox)e.Row.Cells[1].FindControl("txtsiteid");
                    TextBox txtinvname = (TextBox)e.Row.Cells[2].FindControl("txtinvname");

                    txtsiteid.Text = Convert.ToString(ViewState["SiteIDText"]);
                    txtinvname.Text = Convert.ToString(ViewState["InvNameText"]);

                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");                    
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgSiteList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSiteID = (CheckBox)e.Row.Cells[0].FindControl("chkSiteID");
                    RadioButton rbSiteID = (RadioButton)e.Row.Cells[0].FindControl("rbSiteID");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");
                    hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    HiddenField hinhSiteIdentifier = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteIdentifier");
                    hinhSiteIdentifier.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    Label lblSiteIdentifier = (Label)e.Row.Cells[1].FindControl("lblSiteIdentifier");
                    Label lblInvName = (Label)e.Row.Cells[2].FindControl("lblInvName");
                    Label lblVersion = (Label)e.Row.Cells[3].FindControl("lblVersion");

                    lblSiteIdentifier.Text = DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER").ToString();
                    lblInvName.Text = DataBinder.Eval(e.Row.DataItem, "INVNAME").ToString();
                    lblVersion.Text = DataBinder.Eval(e.Row.DataItem, "SITECRFVERSION").ToString();
                    chkSiteID.InputAttributes.Add("Value", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID")));
                    chkSiteID.Attributes.Add("onclick", "javascript:return AddSiteID('" + hinhSiteID.Value + "','" + hinhSiteIdentifier.Value + "', '" + chkSiteID.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgSiteList.ClientID + "')");
                    for (i = 0; i < strarrSiteIDs.Length; i++)
                    {
                        if (strarrSiteIDs[i] == hinhSiteID.Value)
                        {
                            chkSiteID.Checked = true;
                            intChecked = intChecked + 1;
                        }
                    }                  
                }
            }
            catch (Exception ExdbgSiteListRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgSiteListRowDataBound);
            }
            finally
            {
                
            }
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        private void Filter()
        {
            string strSiteIDSearchText = string.Empty;
            string strVersionIDSearchText = string.Empty;
            string strInvNameSearchText = string.Empty;
            string strStatus = string.Empty;
            string strversionID = string.Empty;
            GridViewRow gvRow = dbgSiteList.HeaderRow;
            TextBox txtsiteid = (TextBox)gvRow.Cells[1].FindControl("txtsiteid");
            TextBox txtinvname = (TextBox)gvRow.Cells[2].FindControl("txtinvname");

            if (txtsiteid.Text.Trim() != string.Empty)
            {
                strSiteIDSearchText = txtsiteid.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(siteidentifier) like lower('" + strSiteIDSearchText + "') ";
                ViewState["SiteIDText"] = txtsiteid.Text;
            }            
            
            if (txtinvname.Text.Trim() != string.Empty)
            {
                strInvNameSearchText = txtinvname.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(INVNAME) like lower('" + strInvNameSearchText + "') ";
                ViewState["InvNameText"] = txtinvname.Text;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["SiteIDText"] = string.Empty;
            ViewState["InvNameText"] = string.Empty;    
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }      

    }
}