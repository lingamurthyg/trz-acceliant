using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.AcceliantMaster;

namespace Acceliant.Sites
{
    public partial class SiteGroupListPopup : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;       
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strColor = string.Empty;
        int intChecked = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                if (!IsPostBack)
                {
                    ViewState["SortExpression"] = "GROUPNAME ASC";
                    if (Request.QueryString["FromPage"] != null)
                        ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["GrpIds"] != null)
                        hinhGrpIds.Value = Request.QueryString["GrpIds"].ToString();
                    if (hinhGrpIds.Value != string.Empty)
                        hinhGrpIds.Value = hinhGrpIds.Value + ",";
                    if (Request.QueryString["GrpNames"] != null)
                        hinhGrpNames.Value = Request.QueryString["GrpNames"].ToString();
                    if (hinhGrpNames.Value != string.Empty)
                        hinhGrpNames.Value = hinhGrpNames.Value + ",";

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
                    GetSiteGroupList(1);
                }
                cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd('" + ViewState["MsgAdd"].ToString() + "');");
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
                string[] strarrGridHeaderResourceId = { "RES_LBL_GROUPS", "RES_LBL_SITELIST" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["GROUPNAME"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["SITELIST"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();

                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_LBL_WILDCHARSEARCHFORSITEIDS", "RES_MSG_SELECTEDGROUPS", "RES_MSG_DOYOUWANTTOCANCEL","RES_LBL_ADDGROUPMSG","RES_LBL_SITEGRPSGROUPSFOUNDCOLON", "RES_LBL_SEARCHCRITERIANOTFOUND"};
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdAdd.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblSelectedSites.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["MsgCancel"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["MsgAdd"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["SiteGroupColon"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["NoGroups"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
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
        private void GetSiteGroupList(int pIntCurrentPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblGrplist = null;
            try
            {                
                dtblGrplist = new DataTable();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    Site objSiteList = new Site();
                    dtblGrplist = objSiteList.GetSiteGroupList(strTrialName, ViewState["SortExpression"].ToString());
                    dbgSiteGroupList.DataSource = dtblGrplist;
                    dbgSiteGroupList.DataBind();
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT GROUPID,GROUPNAME FROM GROUPS ORDER BY GROUPNAME");
                    DBHelper objDBHelper = new DBHelper(strTrialName);
                    dtblGrplist = objDBHelper.FillDataTable(strQuery.ToString());
                    dbgSiteGroupList.DataSource = dtblGrplist;
                    dbgSiteGroupList.DataBind();
                }
                lblTitle.Text = ViewState["SiteGroupColon"].ToString() + " " + dtblGrplist.Rows.Count.ToString();
                dbgSiteGroupList.EmptyDataText = ViewState["NoGroups"].ToString();
                CheckBox chkHeader = (CheckBox)dbgSiteGroupList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (dtblGrplist.Rows.Count == 0)
                {
                    chkHeader.Checked = false;
                }
                //else if (dtblGrplist.Rows.Count == intChecked)
                //{
                //    chkHeader.Checked = true;
                //}
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strTrialName, ExSiteList);
            }
            finally
            {
                if(dtblGrplist!=null)
                    dtblGrplist.Dispose();                
            }
        }
        protected void dbgSiteGroupList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strGrpIDs = hinhGrpIds.Value.TrimEnd(',');
            string[] strarrGrpIDs = strGrpIDs.Split(',');
            int i = 0;
            string strSiteList = string.Empty;
            string strSiteIds = string.Empty;
            try
            {                
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderGroup = (Label)e.Row.Cells[1].FindControl("lblHeaderGroup");
                    Label lblHeaderSiteID = (Label)e.Row.Cells[2].FindControl("lblHeaderSiteID");

                    lblHeaderGroup.Text = ViewState["GROUPNAME"].ToString();
                    lblHeaderSiteID.Text = ViewState["SITELIST"].ToString();

                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgSiteGroupList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhGrpID = (HiddenField)e.Row.Cells[0].FindControl("hinhGrpID");
                    hinhGrpID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GROUPID"));
                    HiddenField hinhGrpName = (HiddenField)e.Row.Cells[0].FindControl("hinhGrpName");
                    hinhGrpName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GROUPNAME"));
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");

                    Label lblGroupName = (Label)e.Row.Cells[1].FindControl("lblGroupName");
                    Label lblSiteList = (Label)e.Row.Cells[2].FindControl("lblSiteList");                    
                    chkSelect.Attributes.Add("onclick", "javascript:return AddGroups('" + hinhGrpID.Value + "','" + hinhGrpName.Value + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgSiteGroupList.ClientID + "')");
                    lblGroupName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GROUPNAME"));
 
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                        lblSiteList.Text = (string)DataBinder.Eval(e.Row.DataItem, "LISTOFSITES");
                    }
                    else
                    {
                        GetSiteIdsforGroup(strTrialName, Convert.ToInt32(hinhGrpID.Value), ref strSiteIds, ref strSiteList);
                        hinhSiteID.Value = strSiteIds;
                        lblSiteList.Text = strSiteList;
                    }
                    for (i = 0; i < strarrGrpIDs.Length; i++)
                    {
                        if (strarrGrpIDs[i] == hinhGrpID.Value)
                            chkSelect.Checked = true;
                            intChecked = intChecked + 1;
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
        private void GetSiteIdsforGroup(string pstrTrialName, int pintGroupId, ref string pstrSiteIds, ref string pstrSiteList)
        {
            string strSQL = string.Empty;            
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS varchar)  FROM GROUPSITES T WHERE GROUPID ='" + pintGroupId + "' FOR XML PATH('')),2,200000) AS SITEID";
                pstrSiteIds = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS varchar)  FROM SITE T WHERE SITEID IN(" + pstrSiteIds + ") FOR XML PATH('')),2,200000) AS LISTOFSITES";
                }
                else
                {
                    strSQL = "SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS nvarchar)  FROM SITE T WHERE SITEID IN(" + pstrSiteIds + ") FOR XML PATH('')),2,200000) AS LISTOFSITES";
                }
                pstrSiteList = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetSiteIdsForGroup)
            {
                AccLogHandler.LogPageException(pstrTrialName, ExGetSiteIdsForGroup);
            }
            finally
            {                
            }
        }        
    }
}