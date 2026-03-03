/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : DrugContainerPopup.aspx.cs
Type : DSM Interface
Description : This page is used to display the Drug Containers
Author : PY
Copyright : Trianz
Current Version : 0.00
Created on : 06-Nov-2017
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date           Author                Change Description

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

namespace Acceliant.DSM
{
    public partial class DrugContainerPopup : System.Web.UI.Page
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
        public string strContainerNum = string.Empty;
        string strDispatchID = string.Empty;
        string strDrugDispensionID = string.Empty;
        string strBATNOIDS = string.Empty;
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
                GetContainerList(1);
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetContainerList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (Request.QueryString["ctl"] != null)
                    hinhContainerGrid.Value = Request.QueryString["ctl"].ToString();
                if (Request.QueryString["FromPage"] != null)
                    hinhFromPage.Value = Request.QueryString["FromPage"].ToString();
                if (Request.QueryString["ctlId"] != null)
                    hinhValue.Value = Request.QueryString["ctlId"].ToString();
                if (Request.QueryString["ctlTxt"] != null)
                    hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                if (!IsPostBack)
                {
                    if (Request.QueryString["ContainerIds"] != null)
                        hinhContainerIds.Value = Request.QueryString["ContainerIds"].ToString().Trim();
                    if (hinhContainerIds.Value != string.Empty)
                        hinhContainerIds.Value = hinhContainerIds.Value + ",";
                    if (Request.QueryString["ContainerNums"] != null)
                        hinhContainerNums.Value = Request.QueryString["ContainerNums"].ToString().Trim();
                    if (hinhContainerNums.Value != string.Empty)
                        hinhContainerNums.Value = hinhContainerNums.Value + ",";
                }
                if (Request.QueryString["SelectionMode"] != null)
                    ViewState["SelectionMode"] = Request.QueryString["SelectionMode"].ToString();
                if (Request.QueryString["DrugDispatchID"] != null)
                    strDispatchID = Request.QueryString["DrugDispatchID"].ToString();
                if (Request.QueryString["DrugDispensionID"] != null)
                    strDrugDispensionID = Request.QueryString["DrugDispensionID"].ToString();
                if (Request.QueryString["ctlCTN"] != null)
                    hinhctlCTN.Value = Request.QueryString["ctlCTN"].ToString();

                if (Request.QueryString["BATNOIDS"] != null)
                    strBATNOIDS = Request.QueryString["BATNOIDS"].ToString();
                if (strBATNOIDS != string.Empty)
                    strBATNOIDS = strBATNOIDS.Trim(',');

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
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_TRIALNAME", "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_MSG_DOYOUWANTTOCANCEL", 
                                                           "RES_MSG_SELECTEDTRIALS", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_ADDBOTTLE" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                    ViewState["txtContainerNum"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdFilter.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    cmdAdd.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    ViewState["MsgCancel"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblTitle.Text = "Total Containers";
                    lblSelectedContainers.Text = " Selected Containers ";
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
        private void GetContainerList(int pIntCurrentPage)
        {
            DataTable dtblContainers = new DataTable();
             DBDSM objDSM = new DBDSM();
            string lstrAdditionalWhere = string.Empty;
            try
            {

                lstrAdditionalWhere =ViewState["AdditionalWhereCondition"].ToString();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                if (hinhFromPage.Value.Equals("SiteReceipt"))
                    dtblContainers = objDSM.GetPopUpContainerList(1, strDispatchID, strTrialName, lstrAdditionalWhere, intStartNum, intEndNum, ref intTotalRecords);
                else if (hinhFromPage.Value.Equals("DrugDispension"))
                    dtblContainers = objDSM.GetPopUpContainerList(2, strDrugDispensionID, strTrialName, lstrAdditionalWhere, intStartNum, intEndNum, ref intTotalRecords);

                else if (hinhFromPage.Value.Equals("DrugDispatch"))
                    dtblContainers = objDSM.GetPopUpContainerList(3, strBATNOIDS, strTrialName, lstrAdditionalWhere, intStartNum, intEndNum, ref intTotalRecords);


                dbgContainersList.EmptyDataText = ViewState["NoSections"].ToString();
                dbgContainersList.DataSource = dtblContainers;
                dbgContainersList.DataBind();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                hinhTotalRowCount.Value = intTotalRecords.ToString();

                lblTitle.Text = "Total Containers : " + intTotalRecords;
                CheckBox chkHeader = (CheckBox)dbgContainersList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (dbgContainersList.Rows.Count == 0)
                    chkHeader.Checked = false;
                else if (dbgContainersList.Rows.Count == intChecked)
                    chkHeader.Checked = true;

                hinhContainerNums.Value = hinhContainerNums.Value;
                hinhContainerIds.Value = hinhContainerIds.Value;
                if (hinhFromPage.Value.Equals("DrugDispatch"))
                {
                    dtblContainers = null;
                    dtblContainers = objDSM.GetPopUpContainerListALL(3, strBATNOIDS, strTrialName);
                    if (dtblContainers != null && dtblContainers.Rows.Count > 0)
                    {
                        hinhTotalRowCount.Value = dtblContainers.Rows.Count.ToString(); 
                        hinhContainerAllIds.Value = string.Join(",", dtblContainers.AsEnumerable().Select(r => r["DSMDRUGCONTAINERID"]));
                        hinhContainerAllNums.Value = string.Join(",", dtblContainers.AsEnumerable().Select(r => r["CONTAINERIDNO"]));

                        if (hinhContainerAllIds.Value.Length > 0)
                            hinhContainerAllIds.Value = hinhContainerAllIds.Value + ",";
                        if (hinhContainerAllNums.Value.Length > 0)
                            hinhContainerAllNums.Value = hinhContainerAllNums.Value + ",";
                    }
                }
                else if (hinhFromPage.Value.Equals("SiteReceipt"))
                {
                    dtblContainers = null;
                    dtblContainers = objDSM.GetPopUpContainerListALL(1, strDispatchID, strTrialName);
                    if (dtblContainers != null && dtblContainers.Rows.Count > 0)
                    {
                        hinhTotalRowCount.Value = dtblContainers.Rows.Count.ToString();
                        hinhContainerAllIds.Value = string.Join(",", dtblContainers.AsEnumerable().Select(r => r["DSMDRUGCONTAINERID"]));
                        hinhContainerAllNums.Value = string.Join(",", dtblContainers.AsEnumerable().Select(r => r["CONTAINERIDNO"]));

                        if (hinhContainerAllIds.Value.Length > 0)
                            hinhContainerAllIds.Value = hinhContainerAllIds.Value + ",";
                        if (hinhContainerAllNums.Value.Length > 0)
                            hinhContainerAllNums.Value = hinhContainerAllNums.Value + ",";
                    }
                }
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strClientID, ExSiteList);
            }
            finally
            {
                if (dtblContainers != null)
                    dtblContainers.Dispose();
            }
        }
        #endregion Localization

        protected void dbgContainersPopupList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrContainerIds = hinhContainerIds.Value.TrimEnd(',');
            string[] lstrarrContainerIds = lstrContainerIds.Split(',');
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderContainerNum = (Label)e.Row.Cells[1].FindControl("lblHeaderContainerNum");
                    lblHeaderContainerNum.Text = "Container No";
                    TextBox txtContainerNum = (TextBox)e.Row.Cells[1].FindControl("txtContainerNum");
                    //txtContainerNum.Text = Convert.ToString(ViewState["txtContainerNum"]);
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgContainersList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhContainerId = (HiddenField)e.Row.Cells[0].FindControl("hinhContainerId");
                    hinhContainerId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMDRUGCONTAINERID"));
                    HiddenField hinhContainerNum = (HiddenField)e.Row.Cells[0].FindControl("hinhContainerNum");
                    hinhContainerNum.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CONTAINERIDNO"));
                    chkSelect.Attributes.Add("onclick", "javascript:return AddRules('" + hinhContainerId.Value + "','" + hinhContainerNum.Value + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgContainersList.ClientID + "')");

                    Label lblContainerNum = (Label)e.Row.Cells[1].FindControl("lblContainerNum");
                    lblContainerNum.Text = DataBinder.Eval(e.Row.DataItem, "CONTAINERIDNO").ToString();


                    hinhContainerAllIds.Value = hinhContainerAllIds.Value + hinhContainerId.Value + ",";
                    hinhContainerAllNums.Value = hinhContainerAllNums.Value + lblContainerNum.Text + ",";

                    for (int i = 0; i < lstrarrContainerIds.Length; i++)
                    {
                        if (lstrarrContainerIds[i] == hinhContainerId.Value)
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
                ViewState["CONTAINERIDNO"] = string.Empty;
                ViewState["AdditionalWhereCondition"] = string.Empty;
                GetContainerList(1);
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
                GridViewRow gvRow = dbgContainersList.HeaderRow;
                TextBox txtContainerNum = (TextBox)gvRow.Cells[1].FindControl("txtContainerNum");
                if (txtContainerNum.Text.Trim() != string.Empty)
                {
                    strContainerNum = txtContainerNum.Text.Replace('*', '%');
                    lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " and lower(CONTAINERIDNO) like lower('" + strContainerNum + "')";
                    ViewState["CONTAINERIDNO"] = txtContainerNum.Text;
                }
                ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
                GetContainerList(1);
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