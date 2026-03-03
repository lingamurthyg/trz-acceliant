
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : DSMSiteReceiptList.aspx.cs
Type : DSM Interface 
Description : This page is used to list the Drug Dispatch
Author : PY 
Copyright : Trianz
Current Version : 0.00
Created on : 1-NOV-2017
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author            ChangeDescription
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;

namespace Acceliant.DSM
{
    public partial class DSMSiteReceiptList : AcceliantMaster.AccSortingPage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        int intRecPerPage = 0;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        public string strMsgUserSearchNoSpecialChars = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strSiteList = string.Empty;
        string strUserList = string.Empty;
        public string strViewDrugMaster = string.Empty;
        public string strViewDrugDispatch = string.Empty;
        public string strCreateDrugMaster = string.Empty;
        public string strCreateDrugDispatch = string.Empty;
        public string strViewSiteReceipt = string.Empty;
        public static string strCreateSiteReceipt = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            Initialize();
            try
            {
                if (!IsPostBack)
                {
                    GetPermissions();
                    if (Session["CurrentPage"] == null)
                        Session["CurrentPage"] = 1;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "SHIPMENTNO ASC";
                    GetGridDataList(1);
                    dbgGridDataList.Attributes["SortExpression"] = "SHIPMENTNO ASC";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }

        }

        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : Localization
         Description : This Method is used to assign localized text for controls and alerts
         Author : Venkatesan k
         Arguments : N/A
         Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Localization()
        {
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[2];
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
                {
                    cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetPermissions
         Description : This Method is used to get permission for the Sites
         Author : Venkatesan k
         Arguments : N/A
         Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
      */
        private void GetPermissions()
        {
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "60101,60102,60103,60104,60105,60106"))
                {
                    if (ldtblRole != null && ldtblRole.Rows.Count > 0)
                    {
                        strCreateDrugMaster = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strViewDrugMaster = ldtblRole.Rows[1]["PERMISSION"].ToString();

                        strCreateDrugDispatch = ldtblRole.Rows[2]["PERMISSION"].ToString();
                        strViewDrugDispatch = ldtblRole.Rows[3]["PERMISSION"].ToString();

                        strCreateSiteReceipt = ldtblRole.Rows[4]["PERMISSION"].ToString();
                        strViewSiteReceipt = ldtblRole.Rows[5]["PERMISSION"].ToString();

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGridDataList
        Description : To List selected type trials
        Author : Venkatesan k
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataTable dtblDSM = null;
            intStartNum = intEndNum = intTotalRecords = 0;
            string strAdditionalWhereCondition = string.Empty;
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                DBDSM objDSM = new DBDSM();
                strAdditionalWhereCondition = ViewState["AdditionalWhereCondition"].ToString();
                strAdditionalWhereCondition = strAdditionalWhereCondition.Replace("UPPER(SHIPMENTNO)", "UPPER(DSM.SHIPMENTNO)");
                strAdditionalWhereCondition = strAdditionalWhereCondition.Replace("upper(SHIPMENTNO)", "UPPER(DSM.SHIPMENTNO)");

                dtblDSM = objDSM.GetSiteReceiptList(strTrialName, strLoginID, strAdditionalWhereCondition, ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblSiteReceiptListHeading.Text = "Site Receipt List" + " (" + intTotalRecords + ")";
                dbgGridDataList.DataSource = dtblDSM;
                dbgGridDataList.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the list
        Author : Venkatesan k
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgGridDataList, e));
        }


        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterGrid(new string[,] { { "txtShipmentNo", "SHIPMENTNO" } });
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
            Reset(new string[] { "txtShipmentNo" });
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
           Function Name : Initialize
           Description : This method is used to Initialize all the entry level variables and controls
           Author : Venkatesan k
           Arguments : N/A
           Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }


        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkShipmentNoHeader = (LinkButton)e.Row.Cells[0].FindControl("lnkShipmentNoHeader");
                    Label lblReceiptAckHeader = (Label)e.Row.Cells[1].FindControl("lblReceiptDateHeader");
                    Label lblIntactContainersHeader = (Label)e.Row.Cells[2].FindControl("lblIntactContainersHeader");
                    Label lblDamageContainersHeader = (Label)e.Row.Cells[3].FindControl("lblDamageContainersHeader");
                    Label lblDamageContainerNoHeader = (Label)e.Row.Cells[4].FindControl("lblDamageContainerNoHeader");

                    lnkShipmentNoHeader.Text = "Shipment No";
                    lblReceiptAckHeader.Text = "Receipt Date ";
                    lblIntactContainersHeader.Text = "Intact Containers";
                    lblDamageContainersHeader.Text = "Damage Containers";
                    lblDamageContainerNoHeader.Text = "No of Damaged Containers";
                    // lblDamageReasonHeader.Text = "Damage Reason";

                    TextBox txtShipmentNo = (TextBox)e.Row.Cells[0].FindControl("txtShipmentNo");
                    txtShipmentNo.Text = "";


                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkShipmentNo = (LinkButton)e.Row.Cells[0].FindControl("lnkShipmentNo");
                    Label lblReceiptDate = (Label)e.Row.Cells[1].FindControl("lblReceiptDate");
                    Label lblIntactContainers = (Label)e.Row.Cells[2].FindControl("lblIntactContainers");
                    Label lblDamageContainers = (Label)e.Row.Cells[3].FindControl("lblDamageContainers");
                    Label lblDamageContainerNo = (Label)e.Row.Cells[4].FindControl("lblDamageContainerNo");

                    lnkShipmentNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SHIPMENTNO"));
                    lblReceiptDate.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "RECEIPTDATE")).ToString("yyyy-MM-dd");
                    if (lblReceiptDate.Text.Equals("1900-01-01"))
                        lblReceiptDate.Text = "";
                    lblIntactContainers.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INTACTCONTAINERS")).Trim(',');
                    lblDamageContainers.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DAMAGECONTAINERS")).Trim(',');
                    lblDamageContainerNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOOFDAMAGECONTAINER"));
                    string strSiteReceiptID = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMDRUGRECEIPTACKID"));
                    lnkShipmentNo.PostBackUrl = "CreateUpdateDSMSiteReceipt.aspx?PageSelected=CreateUpdateSiteReceipt&SiteReceiptID=" + strSiteReceiptID;
                    if (strCreateSiteReceipt.Equals("1"))
                        lnkShipmentNo.Enabled = true;
                    else
                        lnkShipmentNo.Enabled = false;

                    ImageButton imbAuditTrail = (ImageButton)e.Row.Cells[5].FindControl("imbAuditTrail");
                    imbAuditTrail.Attributes.Add("onclick", "return OpenAuditTrialPage('DSMAuditTrialList.aspx?FromPage=DSMDRUGRECEIPTACK&ActId=" + strSiteReceiptID + "');");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
    }
}