
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : DrugDispatchList.aspx.cs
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
    public partial class DrugDispatchList : AcceliantMaster.AccSortingPage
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
        public static string strCreateDrugDispatch = string.Empty;
        public string strViewSiteReceipt = string.Empty;
        public string strCreateSiteReceipt = string.Empty;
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
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                DBDSM objDSM = new DBDSM();
                dtblDSM = objDSM.GetDrugDispatchList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblDrugDispatchListHeading.Text = "Drug Dispatch List" + " (" + intTotalRecords + ")";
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
                    Label lblInvestigatorHeader = (Label)e.Row.Cells[1].FindControl("lblInvestigatorHeader");
                    Label lblShipmentDateHeader = (Label)e.Row.Cells[2].FindControl("lblShipmentDateHeader");
                    Label lblSITEIDHeader = (Label)e.Row.Cells[3].FindControl("lblSITEIDHeader");
                    Label lblNOOFCONTAINERSHeader = (Label)e.Row.Cells[4].FindControl("lblNOOFCONTAINERSHeader");
                    Label lblDispatchConfirmHeader = (Label)e.Row.Cells[5].FindControl("lblDispatchConfirmHeader");

                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string[] strarrResourceId = { "RES_LBL_SHIPMENTNO",
                                                  "RES_LBL_SHIPMENTDATE", 
                                                  "RES_LBL_INVESTIGATOR", 
                                                  "RES_LBL_SITEID",
                                                  "RES_LBL_CONTAINERNOS" ,
                                                  "RES_LBL_CONFIRMDISPATCH"
                                                };
                    using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
                    {
                        lnkShipmentNoHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        lblShipmentDateHeader.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        lblInvestigatorHeader.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        lblSITEIDHeader.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        lblNOOFCONTAINERSHeader.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        lblDispatchConfirmHeader.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    }
                    TextBox txtShipmentNo = (TextBox)e.Row.Cells[0].FindControl("txtShipmentNo");
                    txtShipmentNo.Text = "";


                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkShipmentNo = (LinkButton)e.Row.Cells[0].FindControl("lnkShipmentNo");
                    Label lblShipmentDate = (Label)e.Row.Cells[1].FindControl("lblShipmentDate");


                    Label lblInvestigator = (Label)e.Row.Cells[2].FindControl("lblInvestigator");
                    Label lblSITEID = (Label)e.Row.Cells[3].FindControl("lblSITEID");
                    Label lblNOOFCONTAINERS = (Label)e.Row.Cells[4].FindControl("lblNOOFCONTAINERS");
                    Label lblDispatchConfirm = (Label)e.Row.Cells[5].FindControl("lblDispatchConfirm");

                    lnkShipmentNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SHIPMENTNO"));
                    lblInvestigator.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INVESTIGATOR"));
                    lblSITEID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    lblNOOFCONTAINERS.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOOFCONTAINERS"));
                    string strDrugDispatchID = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMDRUGDISPATCHID"));
                    lnkShipmentNo.PostBackUrl = "CreateUpdateDrugDispatch.aspx?PageSelected=CreateUpdateDrugDispatch&DrugDispatchID=" + strDrugDispatchID;
                    lblShipmentDate.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "SHIPMENTDATE")).ToString("yyyy-MM-dd");
                    if (lblShipmentDate.Text.Equals("1900-01-01"))
                        lblShipmentDate.Text = "";

                   if (strCreateDrugDispatch.Equals("1"))
                        lnkShipmentNo.Enabled = true;
                    else
                        lnkShipmentNo.Enabled = false;

                    int iIsConfirmDispatch = DataBinder.Eval(e.Row.DataItem, "DISPATCHCONFIRM") != DBNull.Value ? Convert.ToInt16(DataBinder.Eval(e.Row.DataItem, "DISPATCHCONFIRM")) : 0;

                    if (iIsConfirmDispatch.Equals(1))
                        lblDispatchConfirm.Text = "Yes";
                    else
                                               lblDispatchConfirm.Text = "No";

                    ImageButton imbAuditTrail = (ImageButton)e.Row.Cells[6].FindControl("imbAuditTrail");
                    imbAuditTrail.Attributes.Add("onclick", "return OpenAuditTrialPage('DSMAuditTrialList.aspx?FromPage=DSMDRUGDISPATCH&ActId=" + strDrugDispatchID + "');");
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
    }
}