using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.CoreLibrary;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;


namespace Acceliant.DSM
{
    public partial class DrugMasterList : AcceliantMaster.AccSortingPage
    {
        delegate void DelMethodWithParam(int strParam);
        int intRecPerPage = 0;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strLoginID = string.Empty;
        string strClientID = string.Empty;
        public string strViewDrugMaster = string.Empty;
        public string strViewDrugDispatch = string.Empty;
        public string strCreateDrugMaster = string.Empty;
        public string strCreateDrugDispatch = string.Empty;
        public string strViewSiteReceipt = string.Empty;
        public string strCreateSiteReceipt = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            strLanguage = Session["Language"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLoginID = Session["LoginID"].ToString();
            strClientID = Convert.ToString(Session["ClientID"]);
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
            //Set method reference to a user control delegate
            this.ctlCustomPaging.PageMethodWithParamRef = delParam;
            ctlCustomPaging.intRecPerPage = intRecPerPage;
            GetPermissions();

            if (strViewDrugMaster.Equals("0"))
            {
                if (strViewDrugDispatch.Equals("1"))
                    Response.Redirect("DrugDispatchList.aspx?PageSelected=DrugDispatchList");
                else if (strViewSiteReceipt.Equals("1"))
                    Response.Redirect("DSMSiteReceiptList.aspx?PageSelected=SiteReceiptList");
            }
            else
            {
                GetGridDataList(1);
            }
        }

        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataSet dsTrials = new DataSet();
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                DBDSM objDSM = new DBDSM();
                dsTrials = objDSM.GetDSMMasterList(strTrialName, intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblTitle.Text = "Drug Master List" + " (" + intTotalRecords + ")";
                dbgGridDataList.DataSource = dsTrials.Tables[0];
                dbgGridDataList.DataBind();

                dbgContainerDetails.DataSource = dsTrials.Tables[1];
                dbgContainerDetails.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }

        }
        private void GetPermissions()
        {
            try
            {
                int lintRoleId = 0; strClientID = Convert.ToString(Session["ClientID"]);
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

        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {

                    Label lblHProject = (Label)e.Row.Cells[0].FindControl("lblHProject");
                    Label lblHRecDate = (Label)e.Row.Cells[1].FindControl("lblHRecDate");
                    Label lblHDrug = (Label)e.Row.Cells[2].FindControl("lblHDrug");
                    Label lblHManufaturer = (Label)e.Row.Cells[3].FindControl("lblHManufaturer");

                    Label lblHManufaBatNo = (Label)e.Row.Cells[4].FindControl("lblHManufaBatNo");
                    Label lblHExpiryRetestDate = (Label)e.Row.Cells[5].FindControl("lblHExpiryRetestDate");

                    Label lblHContainers = (Label)e.Row.Cells[6].FindControl("lblHContainers");
                    // Label lblHCapsules = (Label)e.Row.Cells[5].FindControl("lblHCapsules");
                    Label lblHDepotName = (Label)e.Row.Cells[7].FindControl("lblHDepotName");
                    Label lblHLocationDepot = (Label)e.Row.Cells[8].FindControl("lblHLocationDepot");
                    Label lblHeaderSave = (Label)e.Row.Cells[9].FindControl("lblHeaderSave");
                    Label lblHRemngContainers = (Label)e.Row.Cells[10].FindControl("lblHRemngContainers");

                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string[] strarrResourceId = { "RES_LBL_PROJNO",
                                                  "RES_LBL_SITERECPTACKDATE", 
                                                  "RES_LBL_DSMDRUG", 
                                                  "RES_LBL_DSMMANUFACTURER",
                                                  "RES_LBL_MANUFACTURINGBATCHNO", 
                                                  "RES_LBL_EXPRETESETDATE", 
                                                  "RES_LBL_DSMDEPOTNAME", 
                                                  "RES_LBL_DSMDEPOTLOCATION", 
                                                  "RES_LBL_DSMTOTALCONTAINERS", 
                                                  "RES_LBL_REMAININGBOTTLE" 
                                                };
                    using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
                    {
                        lblHProject.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString(); // "Project";
                        lblHRecDate.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString(); //  "Date of Receipt";
                        lblHDrug.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString(); //  "Drug";
                        lblHManufaturer.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString(); //  "Manufacturer";
                        lblHManufaBatNo.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString(); //  "Manufacturing Batch no./Lot no.";
                        lblHExpiryRetestDate.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString(); //  "Expiry/Re-Test Date";                      
                        lblHDepotName.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString(); //  "Depot Name";
                        lblHLocationDepot.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString(); // "Depot Location";
                        lblHContainers.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString(); // "Total Bottles";
                        lblHRemngContainers.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString(); // "Remaining Bottles";
                    }


                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkProjectNo = (LinkButton)e.Row.Cells[0].FindControl("lnkProjectNo");
                    Label lblRecDate = (Label)e.Row.Cells[1].FindControl("lblRecDate");
                    Label lblDrugID = (Label)e.Row.Cells[2].FindControl("lblDrugID");
                    Label lblDrug = (Label)e.Row.Cells[2].FindControl("lblDrug");
                    Label lblManufaturer = (Label)e.Row.Cells[3].FindControl("lblManufaturer");

                    Label lblManufaBatno = (Label)e.Row.Cells[4].FindControl("lblManufaBatno");
                    Label lblExpiryRetestDate = (Label)e.Row.Cells[5].FindControl("lblExpiryRetestDate");

                    Label lblContainers = (Label)e.Row.Cells[6].FindControl("lblContainers");
                    Label lblRemngContainers = (Label)e.Row.Cells[7].FindControl("lblRemngContainers");
                    //  Label lblCapsules = (Label)e.Row.Cells[6].FindControl("lblCapsules");
                    Label lblDepotName = (Label)e.Row.Cells[8].FindControl("lblDepotName");
                    Label lblLocationDepot = (Label)e.Row.Cells[9].FindControl("lblLocationDepot");


                    lnkProjectNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PROJECT"));
                    lblRecDate.Text = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "RECEIPTDATE")).ToString("yyyy-MM-dd");
                    if (lblRecDate.Text.Equals("1900-01-01"))
                        lblRecDate.Text = "";

                    lblDrug.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DRUGNAME"));
                    lblDrugID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMMASTERID"));
                    lblManufaturer.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MANUFACTURER"));

                    lblManufaBatno.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MANUFACBATCHNO"));

                    string strDatetype = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DATETYPE"));
                    string strDate = string.Empty;
                    if (strDatetype == "0")
                    {
                        strDate = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "EXPIRYDATE"));
                        lblExpiryRetestDate.Text = Convert.ToDateTime(strDate).ToString("MMM-yyyy").Trim();
                    }
                    else if (strDatetype == "1")
                    {
                        strDate = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RETESTDATE"));
                        lblExpiryRetestDate.Text = Convert.ToDateTime(strDate).ToString("MMM-yyyy").Trim();

                    }
                    if (lblExpiryRetestDate.Text.Equals("Jan-1900"))
                        lblExpiryRetestDate.Text = "";
                    lblContainers.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TOTALNOOFCONTAINERS"));

                    int iRemaining = 0;
                    int iDispatched = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "DISPATCHED"));

                    iRemaining = Convert.ToInt32(lblContainers.Text.Trim()) - iDispatched;

                    lblRemngContainers.Text = Convert.ToString(iRemaining);

                    //lblCapsules.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CAPSULES"));
                    lblDepotName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DEPOTNAME"));
                    lblLocationDepot.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DEPOTLOCATION"));
                    lnkProjectNo.PostBackUrl = "CreateUpdateDrugMaster.aspx?FromPage=DrugMasterList&PageSelected=CreateUpdateDrugMaster&DrugID=" + lblDrugID.Text + " &Module=DSM";
                    if (strCreateDrugMaster.Equals("1"))
                        lnkProjectNo.Enabled = true;
                    else
                        lnkProjectNo.Enabled = false;
                    ImageButton imbAuditTrail = (ImageButton)e.Row.Cells[10].FindControl("imbAuditTrail");
                    imbAuditTrail.Attributes.Add("onclick", "return OpenAuditTrialPage('DSMAuditTrialList.aspx?FromPage=DSMMASTER&ActId=" + lblDrugID.Text + "');");


                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            try
            {
                DisplaySortedData(GetSortExpression(dbgGridDataList, e));
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void dbgContainerDetails_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    ((Label)e.Row.Cells[0].FindControl("lblHdrReceived")).Text = "Total Containers Received";
                    ((Label)e.Row.Cells[1].FindControl("lblHdrDispatched")).Text = "Total Containers Dispatched";
                    ((Label)e.Row.Cells[2].FindControl("lblHdrRemaining")).Text = "Total Containers Remaining";
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    int iReceived = 0; int iDispatched = 0;
                    ((Label)e.Row.Cells[0].FindControl("lblReceived")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RECEIVED"));
                    ((Label)e.Row.Cells[1].FindControl("lblDispatched")).Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DISPATCHED"));

                    iReceived = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "RECEIVED"));
                    iDispatched = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "DISPATCHED"));
                    ((Label)e.Row.Cells[2].FindControl("lblRemaining")).Text = (iReceived - iDispatched) > 0 ? (iReceived - iDispatched).ToString() : "0"; ;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
    }
}