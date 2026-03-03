/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : UserTrialsPopup.aspx.cs
Type : DBTrials Interface 
Description : This page is used to display the Trials
Author : Prakash Natarajan
Copyright : Trianz
Current Version : 0.00
Created on : 06-Sep-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date           Author                Change Description
0.01    29-April-2016   Prakash Natarajan   CodeReview Comments Fixed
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

namespace Acceliant.TrialManagement
{
    public partial class UserTrialsPopup : System.Web.UI.Page
    {
        
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 25;
        int intCurrentPage = 1;
        int intChecked = 0;
        int intTotalRecords = 0;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strClientCode = string.Empty;
        string strClientID = string.Empty;
        public string strColor = string.Empty;
        delegate void DelMethodWithParam(int strParam);     
        
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {
                bool lblnStatus = false;
                CoreLibrary.Login objLogin = new CoreLibrary.Login();               
             
                lblnStatus = objLogin.ValidateSession(strClientCode, strLoginID, Session["SESSIONID"].ToString());
                if (!lblnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }

                ViewState["intCurrentPage"] = intCurrentPage;
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Localization();
                GetTrialList(1);
            }
            cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd('" + ViewState["MsgAdd"].ToString() + "');");
        }

        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author :  Prakash Natarajan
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
                strColor = Session["COLOR"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strClientCode = Convert.ToString(Session["ClientCode"]);
                strClientID = Convert.ToString(Session["ClientID"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetTrialList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (!IsPostBack)
                {
                    if (Request.QueryString["FromPage"] != null)
                        hinhFromPage.Value = Request.QueryString["FromPage"].ToString();
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["TrialIDs"] != null)
                        hinhTrialIds.Value = Request.QueryString["TrialIDs"].ToString();
                    if (hinhTrialIds.Value != string.Empty)
                        hinhTrialIds.Value = hinhTrialIds.Value + ",";
                    if (Request.QueryString["TrialIDs"] != null)
                        hinhTrialIdsExist.Value = Request.QueryString["TrialIDs"].ToString();
                    if (hinhTrialIdsExist.Value != string.Empty)
                        hinhTrialIdsExist.Value = hinhTrialIdsExist.Value + ",";
                    if (Request.QueryString["TrialName"] != null)
                        hinhTrialNames.Value = Request.QueryString["TrialName"].ToString();
                    if (hinhTrialNames.Value != string.Empty)
                        hinhTrialNames.Value = hinhTrialNames.Value + ",";
                    if (Request.QueryString["SelectionMode"] != null)
                        ViewState["SelectionMode"] = Request.QueryString["SelectionMode"].ToString();
                    if (Request.QueryString["imgBtn"] != null)
                        hinhSaveButton.Value = Request.QueryString["imgBtn"].ToString();
                    if(Request.QueryString["trialList"] != null)
                       hinhTrialList.Value = Request.QueryString["trialList"].ToString();      
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strClientID, exInitialize);
            }           
        }
        #endregion Initialize

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This method is used to get resource List
        Author :  Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_TRIALNAME", "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_MSG_DOYOUWANTTOCANCEL", "RES_MSG_SELECTEDTRIALS", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_ADDTRIALS" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                    ViewState["TrialName"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdFilter.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    cmdAdd.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    ViewState["MsgCancel"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblSelectedTrials.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    ViewState["NoSections"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    ViewState["MsgAdd"] = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strClientID, ExLocalization);
            }           
        }
        #endregion Localization

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTrialList
        Description : This method is used to getting the trial list
        Author :  Prakash Natarajan
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetTrialList(int pIntCurrentPage)
        {
            DataTable ldtblTrials = null;
            StringBuilder lstrQuery = new StringBuilder();
            string lstrAdditionalWhere = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper();
                lstrAdditionalWhere = ViewState["AdditionalWhereCondition"].ToString();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;                      

                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT TRIALID,TRIALNAME,STATUS,RANK FROM (SELECT TRIALID,TRIALNAME,STATUS,ROW_NUMBER() OVER(ORDER BY TRIALNAME ASC) AS RANK FROM CTTRIALS WHERE CLIENTID=" + strClientID + " AND STATUS='P'");
                if (Convert.ToInt32(lstrAdditionalWhere.Length) > 0)
                {
                    lstrQuery.Append("" + lstrAdditionalWhere + "");
                }
                lstrQuery.Append(" )STATUS");
                ldtblTrials = objDBHelper.FillDataTable(lstrQuery.ToString());
                intTotalRecords = ldtblTrials.Rows.Count;
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lstrQuery.Append(" WHERE RANK BETWEEN " + intStartNum.ToString() + " AND " + intEndNum);
                lstrQuery.Append(" ORDER BY RANK ASC ");
                ldtblTrials = new DataTable();
                ldtblTrials = objDBHelper.FillDataTable(lstrQuery.ToString());
                dbgUserTrialsList.EmptyDataText = ViewState["NoSections"].ToString();             
                dbgUserTrialsList.DataSource = ldtblTrials;
                dbgUserTrialsList.DataBind();
                lblTitle.Text = lblSelectedTrials.Text + " : " + intTotalRecords;
                CheckBox chkHeader = (CheckBox)dbgUserTrialsList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (dbgUserTrialsList.Rows.Count == 0)              
                    chkHeader.Checked = false;              
                else if (dbgUserTrialsList.Rows.Count == intChecked)             
                    chkHeader.Checked = true;               
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strClientID, ExSiteList);
            }
            finally
            {
                if (ldtblTrials != null)
                    ldtblTrials.Dispose();
            }
        }
        #endregion Localization

        protected void dbgUserTrialsPopupList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrTrialIDs = hinhTrialIds.Value.TrimEnd(',');
            string[] lstrarrTrialIDs = lstrTrialIDs.Split(',');          
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderTrialName = (Label)e.Row.Cells[1].FindControl("lblHeaderTrialName");                 
                    lblHeaderTrialName.Text = ViewState["TrialName"].ToString();                 
                    TextBox txtTrialName = (TextBox)e.Row.Cells[1].FindControl("txtTrialName");
                    txtTrialName.Text = Convert.ToString(ViewState["TrialNameText"]);
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgUserTrialsList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhTrialID = (HiddenField)e.Row.Cells[0].FindControl("hinhTrialID");
                    hinhTrialID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALID"));
                    HiddenField hinhTrialName = (HiddenField)e.Row.Cells[0].FindControl("hinhTrialName");
                    hinhTrialName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALNAME"));
                    chkSelect.Attributes.Add("onclick", "javascript:return AddOptSections('" + hinhTrialID.Value + "','" + hinhTrialName.Value + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgUserTrialsList.ClientID + "')");

                    Label lblTrialName = (Label)e.Row.Cells[1].FindControl("lblTrialName");                  
                    lblTrialName.Text = DataBinder.Eval(e.Row.DataItem, "TRIALNAME").ToString();

                    for (int i = 0; i < lstrarrTrialIDs.Length; i++)
                    {
                        if (lstrarrTrialIDs[i] == hinhTrialID.Value)
                        {
                            chkSelect.Checked = true;
                            // chkSelect.Enabled = false;
                            intChecked = intChecked + 1;
                        }
                    }

                }
            }
            catch (Exception ExdbgSiteListRowDataBound)
            {
                AccLogHandler.LogPageException(strClientID, ExdbgSiteListRowDataBound);
            }          
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void Reset()
        {
            try
            {
                ViewState["TrialNameText"] = string.Empty;
                ViewState["AdditionalWhereCondition"] = string.Empty;
                GetTrialList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExReset)
            {
                AccLogHandler.LogPageException(strClientID, ExReset);
            } 
        }
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }

        #region Filter
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Filter
        Description : This method is used to filter the trial list
        Author :  Prakash Natarajan
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void Filter()
        {
            try
            {
                string lstrAdditionalWhereCondition = string.Empty;
                GridViewRow gvRow = dbgUserTrialsList.HeaderRow;
                TextBox txtTrialName = (TextBox)gvRow.Cells[1].FindControl("txtTrialName");
                if (txtTrialName.Text.Trim() != string.Empty)
                {
                    strTrialName = txtTrialName.Text.Replace('*', '%');
                    lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + "and lower(TrialName) like lower('" + strTrialName + "')";
                    ViewState["TrialNameText"] = txtTrialName.Text;
                }
                ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
                GetTrialList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExReset)
            {
                AccLogHandler.LogPageException(strClientID, ExReset);
            }
        }
        #endregion Filter
    }
}