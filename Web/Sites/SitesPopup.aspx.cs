/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : SitesPopup.aspx.cs
Type : Site Interface 
Description : This page is used to display the sites
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Sep-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date      Author        Change Description
0.01    12-Aug-2013   SaranyaDevi   CodeReview Comments Fixed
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

namespace Acceliant.Sites
{
    public partial class SitesPopup : System.Web.UI.Page
    {
        int intStartNum = 0;     
        int intEndNum = 0;
        int intRecPerPage = 25;
        int intChecked = 0;
        int intTotalRecords = 0;
        int intCurrentPage = 1;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strClientCode = string.Empty;      
        delegate void DelMethodWithParam(int strParam);
        public string strColor = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {  
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();            
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strClientID = Convert.ToString(Session["ClientID"]);
                string lstrSelMode = string.Empty;
                string lstrSearchValue = string.Empty;             
                DelMethodWithParam delParam = new DelMethodWithParam(GetSiteList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    lstrSearchValue = Convert.ToString(Request["SearchValue"]);

                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "SITEIDENTIFIER ASC";

                    if (Request.QueryString["FromPage"] != null)
                        hinhFromPage.Value = Request.QueryString["FromPage"].ToString();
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
                        ViewState["SelectionMode"] = Request.QueryString["SelectionMode"].ToString();
                    if (Request.QueryString["CRFObjectID"] != null)
                        hinhCRFObjectID.Value = Request.QueryString["CRFObjectID"].ToString();
                    if (Request.QueryString["SiteType"] != null)
                        hinhSiteType.Value = Request.QueryString["SiteType"].ToString();
                    if (Request.QueryString["SitesSeq"] != null)
                        hinhSitesSequence.Value = Request.QueryString["SitesSeq"].ToString();
                    if (Request.QueryString["BulkLockMode"] != null)
                        hinhBulkMode.Value = Request.QueryString["BulkLockMode"].ToString();
                    if (Request.QueryString["BulkFreezeMode"] != null)
                        hinhBulkMode.Value = Request.QueryString["BulkFreezeMode"].ToString();
                    if (Request.QueryString["BulkMonitorMode"] != null)
                        hinhBulkMode.Value = Request.QueryString["BulkMonitorMode"].ToString();
                    if (Request.QueryString["BulkEsignMode"] != null)
                        hinhBulkMode.Value = Request.QueryString["BulkEsignMode"].ToString();
                    if (Request.QueryString["imgBtn"] != null)
                          hinhSaveButton.Value = Request.QueryString["imgBtn"].ToString();
                     if (Request.QueryString["SiteIDs"] != null)
                         hinhSiteIdsExist.Value = Request.QueryString["SiteIDs"].ToString();
                     if (hinhSiteIdsExist.Value != string.Empty)
                         hinhSiteIdsExist.Value = hinhSiteIdsExist.Value + ",";
                     if (Request.QueryString["TrialID"] != null)
                         hinhTrialID.Value = Request.QueryString["TrialId"].ToString();

                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    if (strTrialName == string.Empty)
                        strClientCode = Convert.ToString(Session["ClientCode"]);
                    else
                        strClientCode = strTrialName;
                    blnStatus = objLogin.ValidateSession(strClientCode, strLoginID, Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                        return;
                    }

                    lstrSelMode = Convert.ToString(ViewState["SelectionMode"]);
                    hinhSelectionMode.Value = lstrSelMode;

                    Localization();
                    GetSiteList(1);               
                }
                if (hinhFromPage.Value == "CreateSubject")
                    cmdAdd.Visible = false;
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
            try
            {
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_RPTSITEIDENTIFIER", "RES_LBL_TYPE" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                    if (dtblResources != null && dtblResources.Rows.Count > 0)
                    {
                        ViewState["SiteID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["Type"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_LBL_WILDCHARSEARCHFORSITEIDS", "RES_MSG_SELECTEDSITES", "RES_LBL_ADDSITES","RES_MSG_DOYOUWANTTOCANCEL" };
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrButtonResourceId))
                {
                    if (dtblResources != null && dtblResources.Rows.Count > 0)
                    {
                        cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        cmdAdd.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        cmdClose.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        lblWildcardSearch.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        lblSelectedSites.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        ViewState["MsgAdd"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                        ViewState["MsgCancel"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrMessages = { "RES_LBL_SITELISTSITESFOUND", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_MSG_NOSITESTOUNLOCK", "RES_MSG_NOSITESTOLOCK", "RES_MSG_NOSITESTOUNLOCK", "RES_MSG_NOSITESTOLOCK", "RES_MSG_NOSITESTOMONITOR", "RES_MSG_NOSITESTOUNMONITOR", "RES_MSG_NOSITESTOSIGN", "RES_MSG_NOSITESTOREVOKE" };
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrMessages))
                {
                    if (dtblResources != null && dtblResources.Rows.Count > 0)
                    {
                        ViewState["SitesNotFound"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["SearchCriteriaNotFound"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        ViewState["SitesUnLock"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        ViewState["SitesLock"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        ViewState["SitesUnFreeze"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        ViewState["SitesFreeze"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        ViewState["SitesMonitor"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                        ViewState["SitesUnMonitor"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        ViewState["SitesEsign"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                        ViewState["SitesRevoke"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    }
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }           
        }
        private void GetSiteList(int pIntCurrentPage)
        {
            DataTable ldtblSites = null;
            string lstrSiteIds = string.Empty;
            StringBuilder lstrQuery = new StringBuilder();
            string lstrVal = string.Empty;                       
            string lstrAllowUserToChangeSubjectId = string.Empty;
            string lstrGenerateUniqueSeqForSite = string.Empty;
            string lstrAppendSiteId = string.Empty;
            string lstrFixedSubjectIdLength = string.Empty;
            string lstrAppendText = string.Empty;
            string lstrAppendTextDelimiter = string.Empty;
            string lstrScreeningDateFormat = string.Empty;
            string lstrNewSubjectID = string.Empty;
            string lstrSubIDTemp = string.Empty;
            string lstrValue = string.Empty;
            string lstrSites = string.Empty;
            string lstrTrialID = string.Empty;
            bool lblnFlag = false;
            try
            {
                lstrTrialID = hinhTrialID.Value;
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                ldtblSites = new DataTable();
                Site objSiteList = new Site();

                if(strTrialName==string.Empty)
                    ldtblSites = objSiteList.GetGlobalSiteList(strLoginID, lstrTrialID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), strClientID, intStartNum, intEndNum, ref intTotalRecords);
                else if (hinhFromPage.Value != "BulkEsignRevoke" && hinhFromPage.Value != "BulkMonitorUnMonitor" && hinhFromPage.Value != "BulkLockUnLock" && hinhFromPage.Value != "BulkFreezeUnFreeze" && hinhFromPage.Value != "CreateSubject" && hinhSiteType.Value == "")             
                    ldtblSites = objSiteList.GetSiteList(strTrialName, strLoginID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                else if (hinhFromPage.Value == "BulkEsignRevoke" || hinhFromPage.Value == "BulkMonitorUnMonitor" || hinhFromPage.Value == "BulkLockUnLock" || hinhFromPage.Value == "BulkFreezeUnFreeze")                
                    ldtblSites = objSiteList.GetSiteStatus(strTrialName, strLoginID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), hinhBulkMode.Value, intStartNum, intEndNum, ref intTotalRecords);               
                else
                {
                    ldtblSites = objSiteList.GetSiteListForSiteType(strTrialName, strLoginID, ViewState["AdditionalWhereCondition"].ToString(), hinhSiteType.Value, ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                    for (int intSite = 0; intSite < ldtblSites.Rows.Count; intSite++)
                    {
                        lstrSiteIds = lstrSiteIds + "'" + ldtblSites.Rows[intSite]["SITEID"].ToString() + "'" + ",";
                    }
                    lstrSiteIds = lstrSiteIds.TrimEnd(',');
                }
                lblTitle.Text = Convert.ToString(ViewState["SitesNotFound"].ToString()) + " " + intTotalRecords;
                dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SearchCriteriaNotFound"]);
                if (hinhFromPage.Value == "BulkLockUnLock")
                {
                    if (intTotalRecords == 0 && Convert.ToString(ViewState["AdditionalWhereCondition"]) == "")
                    {
                        if (hinhBulkMode.Value == "U")
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesUnLock"]);
                        }
                        else
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesLock"]);
                        }
                    }
                }
                if (hinhFromPage.Value == "BulkFreezeUnFreeze")
                {
                    if (intTotalRecords == 0 && Convert.ToString(ViewState["AdditionalWhereCondition"]) == "")
                    {
                        if (hinhBulkMode.Value == "X")
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesUnFreeze"]);
                        }
                        else
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesFreeze"]);
                        }
                    }
                }
                if (hinhFromPage.Value == "BulkMonitorUnMonitor")
                {
                    if (intTotalRecords == 0 && Convert.ToString(ViewState["AdditionalWhereCondition"]) == "")
                    {
                        if (hinhBulkMode.Value == "N")
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesUnMonitor"]);
                        }
                        else
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesMonitor"]);
                        }
                    }
                }
                if (hinhFromPage.Value == "BulkEsignRevoke")
                {
                    if (intTotalRecords == 0 && Convert.ToString(ViewState["AdditionalWhereCondition"]) == "")
                    {
                        if (hinhBulkMode.Value == "E")
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesEsign"]);
                        }
                        else
                        {
                            dbgSiteList.EmptyDataText = Convert.ToString(ViewState["SitesRevoke"]);
                        }
                    }
                }

                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgSiteList.DataSource = ldtblSites;
                dbgSiteList.DataBind();
                CheckBox chkHeader = (CheckBox)dbgSiteList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (ldtblSites.Rows.Count == 0)
                {                    
                    chkHeader.Checked = false;
                }
                else if (ldtblSites.Rows.Count == intChecked)
                {
                    chkHeader.Checked = true;
                }
                Common objCommon = new Common();                       
                if (hinhFromPage.Value == "CreateSubject")
                {
                    objCommon.GetInfoFromConfigFile(strTrialName, ref lstrVal);
                    string[] strarrVal = lstrVal.Split('&');
                    lstrAllowUserToChangeSubjectId = strarrVal[0];
                    lstrGenerateUniqueSeqForSite = strarrVal[1];
                    lstrAppendSiteId = strarrVal[2];
                    lstrFixedSubjectIdLength = strarrVal[3];
                    lstrAppendText = strarrVal[4];
                    lstrAppendTextDelimiter = strarrVal[5];
                    lstrScreeningDateFormat = strarrVal[6];
                    lstrValue = hinhCRFObjectID.Value;                   

                    if (lstrAllowUserToChangeSubjectId.ToUpper() == "NO")
                    {
                        //txtScreeningID.ReadOnly = true;
                    }
                    if (lstrGenerateUniqueSeqForSite.ToUpper() == "NO" && lstrAppendSiteId.ToUpper() == "NO")
                    {
                        lblnFlag = false;
                        if (lstrAppendText != "")
                        {
                            lstrNewSubjectID = lstrAppendText;
                            if (lstrAppendTextDelimiter != "")
                            {
                                lstrNewSubjectID = lstrNewSubjectID +lstrAppendTextDelimiter;
                            }
                        }
                    }
                    if (lstrGenerateUniqueSeqForSite.ToUpper() == "YES")
                    {
                        lblnFlag = true;
                        lstrNewSubjectID = "";
                    }
                    if (lstrGenerateUniqueSeqForSite.ToUpper() == "NO" && lstrAppendSiteId.ToUpper() == "YES")
                    {
                        lblnFlag = true;
                    }
                    if (lstrFixedSubjectIdLength != "-1" && lstrFixedSubjectIdLength != "" && lstrFixedSubjectIdLength != "0")
                    {
                        int intCount;
                        intCount = Convert.ToInt32(lstrFixedSubjectIdLength) - Convert.ToInt32(lstrValue.Length);
                        for (int index = 0; index < intCount; index++)
                        {
                            lstrSubIDTemp = lstrSubIDTemp + "0";
                        }
                    }
                    lstrNewSubjectID = lstrNewSubjectID + lstrSubIDTemp + lstrValue;
                    Subject objSubjects = new Subject();         
                    if (lblnFlag == true)
                    {
                        objSubjects.GetMaxSubjectIdSeqForSites(strTrialName, lstrSiteIds, lstrAppendTextDelimiter, ref lstrSites);
                    }
                    else
                    {
                        objSubjects.GetSubjectsCountForSites(strTrialName, lstrSiteIds, ref lstrSites);
                    }
                    hinhSitesSeqCount.Value = lstrSites;                     
                }
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strTrialName, ExSiteList);
            }
            finally
            {
                if(ldtblSites!=null)
                    ldtblSites.Dispose();
            }
        }
        protected void dbgSiteList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrSiteIDs = hinhSiteIds.Value.TrimEnd(',');
            string[] lstrarrSiteIDs = lstrSiteIDs.Split(',');
            int i = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    Label lblHeaderSiteID = (Label)e.Row.Cells[1].FindControl("lblHeaderSiteID");
                    Label lblHeaderType = (Label)e.Row.Cells[2].FindControl("lblHeaderType");

                    lblHeaderSiteID.Text = ViewState["SiteID"].ToString();
                    lblHeaderType.Text = ViewState["Type"].ToString();

                    TextBox txtsiteid = (TextBox)e.Row.Cells[1].FindControl("txtsiteid");
                    TextBox txtSiteType = (TextBox)e.Row.Cells[2].FindControl("txtSiteType");

                    txtsiteid.Text = Convert.ToString(ViewState["SiteIDText"]);
                    txtSiteType.Text = Convert.ToString(ViewState["TypeText"]);

                    chkHeader.Visible = false;
                    if (hinhSelectionMode.Value == "M")
                    {
                        chkHeader.Visible = true;
                    }                    
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgSiteList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSiteID = (CheckBox)e.Row.Cells[0].FindControl("chkSiteID");
                    RadioButton rbSiteID = (RadioButton)e.Row.Cells[0].FindControl("rbSiteID"); 
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");
                    hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    HiddenField hinhSiteType = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteType");

                    Label lblSiteIdentifier = (Label)e.Row.Cells[1].FindControl("lblSiteIdentifier");
                    Label lblSiteType = (Label)e.Row.Cells[2].FindControl("lblSiteType");
                    HiddenField hinhSiteIdentifier = (HiddenField)e.Row.Cells[1].FindControl("hinhSiteIdentifier");
                    hinhSiteIdentifier.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblSiteIdentifier.Text = DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER").ToString();
                    lblSiteType.Text = DataBinder.Eval(e.Row.DataItem, "SITETYPE").ToString();
                    if (hinhFromPage.Value == "BulkLockUnLock" || hinhFromPage.Value == "BulkFreezeUnFreeze" || hinhFromPage.Value == "BulkMonitorUnMonitor" || hinhFromPage.Value == "BulkEsignRevoke")
                    {
                        hinhSiteType.Value = "";
                    }
                    else
                    {
                        hinhSiteType.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"));
                    }

                    if (hinhSelectionMode.Value == "M")
                    {
                        chkSiteID.Visible = true;
                       // chkSiteID.Attributes.Add("Value", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID")));
                        chkSiteID.InputAttributes.Add("Value", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID")));
                        chkSiteID.Attributes.Add("onclick", "javascript:return AddSiteID('" + hinhSiteID.Value + "','" + hinhSiteIdentifier.Value + "', '" + chkSiteID.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgSiteList.ClientID + "')");                    
                        rbSiteID.Visible = false;
                        for (i = 0; i < lstrarrSiteIDs.Length; i++)
                        {
                            if (lstrarrSiteIDs[i] == hinhSiteID.Value)
                            {
                                chkSiteID.Checked = true;
                                intChecked = intChecked + 1;
                            }
                        }   
                    }
                    else
                    {
                        chkSiteID.Visible = false;
                        rbSiteID.Attributes.Add("value", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID")));
                        rbSiteID.Visible = true;
                        rbSiteID.Attributes.Add("onclick", "javascript:return SelectSingleSite('" + rbSiteID.ClientID + "','" + hinhSiteID.Value + "','" + hinhSiteIdentifier.Value + "','" + hinhSiteType.Value + "');");
                        for (i = 0; i < lstrarrSiteIDs.Length; i++)
                        {
                            if (lstrarrSiteIDs[i] == hinhSiteID.Value)
                            {
                                rbSiteID.Checked = true;
                                intChecked = intChecked + 1;
                            }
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
            string lstrAdditionalWhereCondition = string.Empty;
            string lstrSiteIDSearchText = string.Empty;
            string lstrSiteTypeSearchText = string.Empty;          
            GridViewRow gvRow = dbgSiteList.HeaderRow;
            TextBox txtsiteid = (TextBox)gvRow.Cells[1].FindControl("txtsiteid");
            TextBox txtSiteType = (TextBox)gvRow.Cells[2].FindControl("txtSiteType");
            ViewState["SiteIDText"] = "";
            ViewState["TypeText"] = "";

            if (hinhFromPage.Value == "BulkLockUnLock" || hinhFromPage.Value == "BulkFreezeUnFreeze" )
            {
                if (txtsiteid.Text.Trim() != string.Empty)
                {
                    lstrSiteIDSearchText = txtsiteid.Text.Replace('*', '%');
                    lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(A.siteidentifier) like lower('" + lstrSiteIDSearchText + "') ";
                    ViewState["SiteIDText"] = txtsiteid.Text;
                }                
            }
            else
            {
                if (txtsiteid.Text.Trim() != string.Empty)
                {
                    lstrSiteIDSearchText = txtsiteid.Text.Replace('*', '%');
                    lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(siteidentifier) like lower('" + lstrSiteIDSearchText + "') ";
                    ViewState["SiteIDText"] = txtsiteid.Text;
                }

                if (txtSiteType.Text.Trim() != string.Empty)
                {
                    lstrSiteTypeSearchText = txtSiteType.Text.Replace('*', '%');
                    lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(SITETYPE) like lower('" + lstrSiteTypeSearchText + "') ";
                    ViewState["TypeText"] = txtSiteType.Text;
                }
            }
            ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        private void Reset()
        {
            ViewState["SiteIDText"] = string.Empty;
            ViewState["TypeText"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GetSiteList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
    }
}