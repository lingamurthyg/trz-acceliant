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
    public partial class DSMAuditTrialList : AcceliantMaster.AccSortingPage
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
        delegate void DelMethodWithParam(int strParam);

        string strFromPage = string.Empty;
        string strActId = string.Empty;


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
                GetGridDataList(1);
            }

        }

        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author :  PY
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Request.QueryString["FromPage"] != null)
                    strFromPage = Request.QueryString["FromPage"].ToString();
                if (Request.QueryString["ActId"] != null)
                    strActId = Request.QueryString["ActId"].ToString();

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
        Author :  PY
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_MSG_DOYOUWANTTOCANCEL", "RES_MSG_SELECTEDTRIALS", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_ADDTRIALS" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {

                    cmdFilter.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    // cmdAdd.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    // ViewState["MsgCancel"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    // lblSelectedContainers.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    // ViewState["NoSections"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    //  ViewState["MsgAdd"] = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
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
        Author :  PY
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataTable dtblContainers = new DataTable();
            DBDSM objDSM = new DBDSM();
            string lstrAdditionalWhere = string.Empty;
            try
            {

                lstrAdditionalWhere = ViewState["AdditionalWhereCondition"].ToString();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblContainers = objDSM.GetDSMAuditTrialList(strFromPage, strActId, strTrialName, lstrAdditionalWhere, intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;

                dbgGridDataList.EmptyDataText = "";
                dbgGridDataList.DataSource = dtblContainers;
                dbgGridDataList.DataBind();
                lblDSMAuditTrialHeading.Text = "DSM Audit Trial List" + " (" + intTotalRecords + ")";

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

        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    ((Label)e.Row.Cells[0].FindControl("lblSNoHeader")).Text = "SNo";
                    ((Label)e.Row.Cells[1].FindControl("lblFieldHeader")).Text = "Field";
                    ((Label)e.Row.Cells[2].FindControl("lblOldValueHeader")).Text = "Old Value";
                    ((Label)e.Row.Cells[3].FindControl("lblNewValueHeader")).Text = "New Value";
                    ((Label)e.Row.Cells[4].FindControl("lblModifiedByHeader")).Text = "User";
                    ((Label)e.Row.Cells[5].FindControl("lblModifiedDateHeader")).Text = "DateTime";

                    ((TextBox)e.Row.Cells[1].FindControl("txtField")).Text = Convert.ToString(ViewState["txtField"]);
                    ((TextBox)e.Row.Cells[2].FindControl("txtOldValue")).Text = Convert.ToString(ViewState["txtOldValue"]);
                    ((TextBox)e.Row.Cells[3].FindControl("txtNewValue")).Text = Convert.ToString(ViewState["txtNewValue"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    ((Label)e.Row.Cells[0].FindControl("lblSNo")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SNO"));
                    ((Label)e.Row.Cells[1].FindControl("lblField")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELD"));
                    ((Label)e.Row.Cells[2].FindControl("lblOldValue")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OLDVALUE"));
                    ((Label)e.Row.Cells[3].FindControl("lblNewValue")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NEWVALUE"));
                    ((Label)e.Row.Cells[4].FindControl("lblModifiedBy")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MODIFIEDBY"));
                    ((Label)e.Row.Cells[5].FindControl("lblModifiedDate")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MODIFIEDDATE"));


                }
            }
            catch (Exception ExdbgSiteListRowDataBound)
            {
                AccLogHandler.LogPageException(strClientID, ExdbgSiteListRowDataBound);
            }
        }



        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Filter
        Description : This method is used to filter the trial list
        Author :  PY
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterGrid(new string[,] { { "txtField", "FIELD" }, { "txtOldValue", "OLDVALUE" }, { "txtNewValue", "NEWVALUE" } });
                if (Convert.ToString(ViewState["FilterErrorMessage"]) != string.Empty)
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["FilterErrorMessage"]) + "');</script>", false);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset(new string[] { "txtField", "txtOldValue", "txtNewValue" });
        }


    }
}