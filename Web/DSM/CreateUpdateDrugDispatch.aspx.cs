
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : CreateUpdateDrugDispatch.aspx.cs
Type : DSM Interface 
Description : This page is used to create/update the Drug Dispatch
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
using System.Text;
using System.Xml;

namespace Acceliant.DSM
{
    public partial class CreateUpdateDrugDispatch : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        private int intTotalRecords = 0;

        public int intBatNOChecked = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strDispatchID = string.Empty;
        string strMode = string.Empty;
        string strClientID = string.Empty;
        public string strViewDrugMaster = string.Empty;
        public string strViewDrugDispatch = string.Empty;
        public string strCreateDrugMaster = string.Empty;
        public string strCreateDrugDispatch = string.Empty;
        public string strViewSiteReceipt = string.Empty;
        public string strCreateSiteReceipt = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                GetPermissions();
                Initialize();
                if (!IsPostBack)
                {
                    hinhIsAddClicked.Value = string.Empty;
                    if (ddlSiteList.Items.Count < 1)
                        GetSite();
                    if (string.IsNullOrEmpty(strDispatchID))
                    {
                        strMode = "CREATE";
                        ClearControls();


                    }
                    else
                    {
                        strMode = "UPDATE";
                        hdnRowCount.Value = dbgContainers.Rows.Count.ToString();
                        hinhValidRecordsCount.Value = hdnRowCount.Value;
                        GetDrugDispatchDetails();
                        if (dbgContainers.Rows.Count < 1)
                        {
                            SetInitialRow();
                        }
                    }
                    Localization();


                }

                foreach (GridViewRow row in dbgManBatNo.Rows)
                    {
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (chkSelect.Checked)
                        {
                        btnAddContainer.Attributes.Remove("disabled");
                        return;
                        }
                    }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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

        private void GetDrugDispatchDetails()
        {
            DataSet dsDrugDispatch = new DataSet();
            DBDSM objDSM = new DBDSM();
            dsDrugDispatch = objDSM.GetDrugDispatchDetails(strTrialName, strDispatchID);


            txtShipmentNo.Text = dsDrugDispatch.Tables[0].Rows[0]["SHIPMENTNO"].ToString();
            ddlSiteList.SelectedValue = dsDrugDispatch.Tables[0].Rows[0]["SITEID"].ToString();
            txtSiteAddress.Text = dsDrugDispatch.Tables[0].Rows[0]["SITEADDRESS"].ToString();
            txtInvestigator.Text = dsDrugDispatch.Tables[0].Rows[0]["INVESTIGATOR"].ToString();
            txtShipmentDate.Text = Convert.ToDateTime(dsDrugDispatch.Tables[0].Rows[0]["SHIPMENTDATE"]).ToString("yyyy-MM-dd");
            if (txtShipmentDate.Text.Equals("1900-01-01"))
                txtShipmentDate.Text = "";
            txtmailids.InnerText = dsDrugDispatch.Tables[0].Rows[0]["EMAILIDS"].ToString();
            txtVendor.Text = dsDrugDispatch.Tables[0].Rows[0]["VENDORNAME"].ToString();
            txtTempRange.Text = dsDrugDispatch.Tables[0].Rows[0]["TEMPRANGE"].ToString();
            txtTtlContainersNo.Text = dsDrugDispatch.Tables[0].Rows[0]["NOOFCONTAINERS"].ToString();
            txtShipmntReqNo.Text = dsDrugDispatch.Tables[0].Rows[0]["SHIPREQNUM"].ToString();

            ViewState["CONTAINERTABLE"] = dsDrugDispatch.Tables[1];
            dbgContainers.DataSource = dsDrugDispatch.Tables[1];
            dbgContainers.DataBind();
            hdnRowCount.Value = dbgContainers.Rows.Count.ToString();
            txtTtlContainersNo.Text = hdnRowCount.Value;
            hinhSelectContIDs.Value = hinhSelectContIDs.Value.Trim(',');
            hinhSelectContNums.Value = hinhSelectContNums.Value.Trim(',');

            hinhValidRecordsCount.Value = hdnRowCount.Value;
            int iIsacknowledged = dsDrugDispatch.Tables[0].Rows[0]["ISACKNOWLEDGED"] == DBNull.Value ? 0 : Convert.ToInt16(dsDrugDispatch.Tables[0].Rows[0]["ISACKNOWLEDGED"]);
            int iIsConfirmDispatch = dsDrugDispatch.Tables[0].Rows[0]["DISPATCHCONFIRM"] == DBNull.Value ? 0 : Convert.ToInt16(dsDrugDispatch.Tables[0].Rows[0]["DISPATCHCONFIRM"]);
            rblConfirmDisatch.SelectedIndex = iIsConfirmDispatch == 1 ? 0 : 1;
            if (strMode.Equals("UPDATE"))
            {
                if (iIsConfirmDispatch == 1)
                {
                    cmdCreate.Visible = false;
                    btnAddContainer.Visible = false;
                }
                else
                {
                if (iIsacknowledged > 0)
                    cmdCreate.Visible = false;
                else
                {
                    if (strCreateDrugDispatch.Equals("1"))
                    {
                        cmdCreate.Visible = true;                       
                    }
                    else
                        cmdCreate.Visible = false;
                }
            }
            }
            int iAvailable = 0;
            if (dsDrugDispatch.Tables[2] != null && dsDrugDispatch.Tables[2].Rows.Count > 0)
            {
                iAvailable = dsDrugDispatch.Tables[2].Rows[0]["AVAILABLE"] == DBNull.Value ? 0 : Convert.ToInt32(dsDrugDispatch.Tables[2].Rows[0]["AVAILABLE"]);


            }
            txtAvbCont.Text = iAvailable > 0 ? iAvailable.ToString() : "0";
            hinhAvailableCount.Value = (Convert.ToInt32(txtTtlContainersNo.Text) + Convert.ToInt32(txtAvbCont.Text)).ToString();

            GetManufactBatcNoList();

        }

        private void GetManufactBatcNoList()
        {

            hinhBatNoAllIds.Value = "";
            hinhBatNoIds.Value = "";
            DataTable dtblBatcNoList = new DataTable();
            DBDSM objDSM = new DBDSM();
            string lstrAdditionalWhere = string.Empty;
            try
            {

                dtblBatcNoList = objDSM.GetManufactBatcNoList(strTrialName, strLoginID, strDispatchID);

                dbgManBatNo.DataSource = dtblBatcNoList;
                dbgManBatNo.DataBind();


                CheckBox chkHeader = (CheckBox)dbgManBatNo.HeaderRow.Cells[0].FindControl("chkHeader");
                if (dbgManBatNo.Rows.Count == 0)
                {
                    chkHeader.Checked = false;
                }
                else if (dbgManBatNo.Rows.Count == intBatNOChecked)
                {
                    chkHeader.Checked = true;
                }
                if (intBatNOChecked > 0)
                {
                    btnAddContainer.Attributes.Remove("disabled");
                }
                else
                {
                    btnAddContainer.Attributes.Add("disabled", "true");
                }

            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strClientID, ExSiteList);
            }
            finally
            {
                if (dtblBatcNoList != null)
                    dtblBatcNoList.Dispose();
            }
        }

        private void ClearControls()
        {
            txtShipmentNo.Text = "";
            ddlSiteList.SelectedIndex = 0;
            txtSiteAddress.Text = "";
            txtInvestigator.Text = "";
            txtShipmentDate.Text = "";
            txtVendor.Text = "";
            txtTempRange.Text = "";
            txtTtlContainersNo.Text = "";
            txtmailids.InnerText = "";
            SetInitialRow();
            DataSet dsDrugDispatch = new DataSet();
             DBDSM objDSM = new DBDSM();
            dsDrugDispatch = objDSM.GetDrugDispatchDetails(strTrialName, string.Empty);
            if (dsDrugDispatch != null && dsDrugDispatch.Tables[0] != null && dsDrugDispatch.Tables[0].Rows.Count > 0)
            {
                int iAvailable = dsDrugDispatch.Tables[0].Rows[0]["AVAILABLE"] == DBNull.Value ? 0 : Convert.ToInt32(dsDrugDispatch.Tables[0].Rows[0]["AVAILABLE"]);
                txtAvbCont.Text = iAvailable > 0 ? iAvailable.ToString() : "0";
            }
            else
                txtAvbCont.Text = "0";
            hinhAvailableCount.Value = txtAvbCont.Text;


            GetManufactBatcNoList();


        }
        private void Initialize()
        {
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                if (Request.QueryString["DrugDispatchID"] != null)
                    strDispatchID = Request.QueryString["DrugDispatchID"].ToString();

                if (string.IsNullOrEmpty(strDispatchID))
                    strMode = "CREATE";
                else
                    strMode = "UPDATE";
                //txtTtlContainersNo.Attributes.Add("onblur", "javascript:return CheckAdd();");
                // ddlSiteList.Attributes.Add("onchange", "javascript:return CheckAddOnDDChange();");
                ddlSiteList.Attributes.Add("onchange", "javascript:CheckAddOnDDChange();");

                btnAddContainer.Attributes.Add("onclick", "javascript:return openPopUpWindow('" + hinhBatNoIds.ClientID + "','" + dbgContainers.ClientID + "','" +
                     hinhSelectContNums.ClientID + "','" + hinhSelectContIDs.ClientID + "','" + txtTtlContainersNo.ClientID + "','" + hinhIsAddClicked.ClientID + "');");

                if (strCreateDrugDispatch.Equals("1"))
                {
                    cmdCreate.Visible = true;
                    cmdCreate.Attributes.Add("onclick", "javascript:return ClientValidation();");
                }
                else
                    cmdCreate.Visible = false;
               
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void Localization()
        {
            try
            {
                string lstrPageSelected = string.Empty;
                string[] lstrarrResourceId = new string[26];
                lstrarrResourceId[0] = "RES_LBL_DRUGDISPATCHCREATE";
                lstrarrResourceId[1] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                lstrarrResourceId[2] = "RES_LBL_SHIPMENTDETAILS";
                lstrarrResourceId[3] = "RES_LBL_SHIPMENTNO";
                lstrarrResourceId[4] = "RES_LBL_SITEID";
                lstrarrResourceId[5] = "RES_LBL_SITEADDRESS";
                lstrarrResourceId[6] = "RES_LBL_INVESTIGATOR";
                lstrarrResourceId[7] = "RES_LBL_CAPSULESNO";
                lstrarrResourceId[8] = "RES_LBL_SHIPMENTDATE";
                lstrarrResourceId[9] = "RES_LBL_VENDOR";
                lstrarrResourceId[10] = "RES_LBL_IMPTEMP";
                lstrarrResourceId[11] = "RES_LBL_CONTAINERDET";
                lstrarrResourceId[12] = "RES_LBL_CONTAINERNOS";
                lstrarrResourceId[13] = "RES_LBL_CONTAINERS";
                lstrarrResourceId[14] = "RES_LBL_ADDCONTAINER";
                lstrarrResourceId[15] = "RES_LBL_UPDATE";
                lstrarrResourceId[16] = "RES_LBL_CREATE";
                lstrarrResourceId[17] = "RES_LBL_CANCEL";
                lstrarrResourceId[18] = "RES_LBL_SNOHDR";
                lstrarrResourceId[19] = "RES_LBL_CONTAINERSIDNO";
                lstrarrResourceId[20] = "RES_MSG_POSINT";
                lstrarrResourceId[21] = "RES_LBL_AVAILABLECONTAINERS";
                lstrarrResourceId[22] = "RES_MSG_MANDATORYFIELDSNEEDTOBEFILLED";
                lstrarrResourceId[23] = "RES_LBL_CONFIRMDISPATCH";
                lstrarrResourceId[24] = "RES_LBL_DSMDEPOTEMAIL";
                lstrarrResourceId[25] = "RES_LBL_SHIPMNTREQNO";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMandatory.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblShipmentDetails.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblShipmentNo.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblSiteID.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblSiteAddress.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblInvestigator.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    //           lblCapsulesNo.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lblShipmentDate.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblVendor.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    lblTempRange.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    lblContainerDetails.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    lblContainersNo.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    lblContainersID.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    btnAddContainer.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    if (strMode.Equals("UPDATE"))
                        cmdCreate.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    else
                        cmdCreate.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    ViewState["lblSNoHdr"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    ViewState["lblContainersIDHdr"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    hinhposint.Value = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                    lblAvbCont.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                    hinhErrMsg.Value = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    lblConfirmDisatch.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                    lblmail.Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    lblShipmntReqNo.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSite()
        {
            DataTable dtblSites = null;
            dtblSites = new DataTable();
            Site objSite = new Site();
            dtblSites = objSite.GetSitesForSiteType(strTrialName, strLoginID, hinhSiteType.Value, ref intTotalRecords);
            ddlSiteList.DataSource = dtblSites;
            ddlSiteList.DataTextField = "SITEIDENTIFIER";
            ddlSiteList.DataValueField = "SITEID";
            ddlSiteList.DataBind();
            ddlSiteList.Items.Insert(0, new ListItem("Select Sites", "", true));
        }
        protected void dbgContainers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {

                    Label lblSNoHdr = (Label)e.Row.Cells[0].FindControl("lblSNoHdr");
                    Label lblContainersIDHdr = (Label)e.Row.Cells[1].FindControl("lblContainersIDHdr");
                    lblSNoHdr.Text = "S.No.";
                    lblContainersIDHdr.Text = "Container ID";
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSNo = (Label)e.Row.Cells[0].FindControl("lblSNo");
                    TextBox txtContainerNum = (TextBox)e.Row.Cells[1].FindControl("txtContainerNum");
                    HiddenField hinhDSMDRUGCONTAINERID = (HiddenField)e.Row.Cells[1].FindControl("hinhDSMDRUGCONTAINERID");
                    lblSNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SNO"));
                    txtContainerNum.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CONTAINERNUM"));
                    //if (!string.IsNullOrEmpty(txtContainerNum.Text))
                    //    txtContainerNum.Enabled = false;
                    hinhDSMDRUGCONTAINERID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMDRUGCONTAINERID"));
                    hinhSelectContIDs.Value = hinhSelectContIDs.Value + hinhDSMDRUGCONTAINERID.Value + ",";
                    hinhSelectContNums.Value = hinhSelectContNums.Value + txtContainerNum.Text + ",";
                }
            }
            catch (Exception ex)
            {

            }
        }
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool lblnRetVal = false;
            string lstrRuleIds = string.Empty;
            string lstrMessage = string.Empty;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string lstrPageSelected = string.Empty;
            string[] lstrarrResourceId = new string[3];
            lstrarrResourceId[0] = "RES_LBL_DDERRORMESSAGE";
            lstrarrResourceId[1] = "RES_LBL_SAVEDSUCCESSFULLY";
            lstrarrResourceId[2] = "RES_LBL_SAVEFAILED";

            DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId);
            if (ValidateControls())
            {
                /* int linttrtcnt = Convert.ToInt16(hdnRowCount.Value);
                DataTable ldtContainersId = new DataTable();
                ldtContainersId.Columns.Add(new DataColumn("CONTAINERNUM", typeof(string)));
                ldtContainersId.Columns.Add(new DataColumn("CONTAINERID", typeof(string)));
                string strContainersNo = string.Empty;
                string strContainersID = string.Empty;
                //Loop through the GridView and copy rows.
                foreach (GridViewRow row in dbgContainers.Rows)
                {
                    strContainersNo = ((TextBox)row.Cells[1].FindControl("txtContainerNum")).Text;
                    // strContainersNo = ((Label)row.Cells[0].FindControl("lblSNo")).Text;
                    // strContainersNo = strContainersNo.PadLeft(3, '0');
                    HiddenField hinhDSMDRUGCONTAINERID = (HiddenField)row.Cells[1].FindControl("hinhDSMDRUGCONTAINERID");
                    int index = hinhDSMDRUGCONTAINERID.Value.IndexOf(',');
                    strContainersID = index < 0 ? hinhDSMDRUGCONTAINERID.Value : hinhDSMDRUGCONTAINERID.Value.Substring(0, hinhDSMDRUGCONTAINERID.Value.IndexOf(','));
                    if (!string.IsNullOrWhiteSpace(strContainersNo))
                    {
                        ldtContainersId.Rows.Add();
                        ldtContainersId.Rows[row.RowIndex]["CONTAINERNUM"] = strContainersNo;
                        ldtContainersId.Rows[row.RowIndex]["CONTAINERID"] = strContainersID;
                    }
                }
                int ltempcnt = Convert.ToInt16(dbgContainers.Rows.Count);
                //If new Row added values are assigned here
                int iCounter = ldtContainersId.Rows.Count;
                for (int i = ltempcnt; i < linttrtcnt; i++)
                {
                    strContainersID = string.Empty;
                    //strContainersNo = (i + 1).ToString().PadLeft(4, '0');
                    strContainersNo = Request.Form["cphMain_cphDSM_dbgContainers_txtContainerNum_" + i].ToString();
                    if (!string.IsNullOrWhiteSpace(strContainersNo))
                    {
                        ldtContainersId.Rows.Add();
                        ldtContainersId.Rows[iCounter]["CONTAINERNUM"] = strContainersNo;
                        ldtContainersId.Rows[iCounter]["CONTAINERID"] = string.Empty;
                        iCounter++;
                    }
                 }*/

                int linttrtcnt = hinhSelectContIDs.Value.ToString().Split(',').Length;
                DataTable ldtContainersId = new DataTable();
                ldtContainersId.Columns.Add(new DataColumn("CONTAINERNUM", typeof(string)));
                ldtContainersId.Columns.Add(new DataColumn("CONTAINERID", typeof(string)));
                string strContainersNo = string.Empty;
                string strContainersID = string.Empty;

                if (string.IsNullOrEmpty(hinhIsAddClicked.Value))
                {
                    foreach (GridViewRow row in dbgContainers.Rows)
                    {
                        strContainersID = ((HiddenField)row.Cells[1].FindControl("hinhDSMDRUGCONTAINERID")).Value;
                        strContainersNo = ((TextBox)row.Cells[1].FindControl("txtContainerNum")).Text;
                        if (!string.IsNullOrWhiteSpace(strContainersID))
                        {
                            ldtContainersId.Rows.Add();
                            ldtContainersId.Rows[row.RowIndex]["CONTAINERNUM"] = strContainersNo;
                            ldtContainersId.Rows[row.RowIndex]["CONTAINERID"] = strContainersID;
                        }
                    }
                }
                else
                {
                    if (Request.Form["cphMain_cphDSM_dbgContainers_hinhDSMDRUGCONTAINERID_0"] != null)
                    {
                        for (int i = 0; i < linttrtcnt; i++)
                        {
                            strContainersID = Request.Form["cphMain_cphDSM_dbgContainers_hinhDSMDRUGCONTAINERID_" + i].ToString();
                            strContainersNo = Request.Form["cphMain_cphDSM_dbgContainers_txtContainerNum_" + i].ToString();
                            //strContainersNo = (i + 1).ToString().PadLeft(4, '0');
                            if (!string.IsNullOrWhiteSpace(strContainersID))
                            {
                                ldtContainersId.Rows.Add();
                                ldtContainersId.Rows[i]["CONTAINERNUM"] = strContainersNo;
                                ldtContainersId.Rows[i]["CONTAINERID"] = strContainersID;
                            }
                        }
                    }
                    else
                    {
                        foreach (GridViewRow row in dbgContainers.Rows)
                        {
                            strContainersID = ((HiddenField)row.Cells[1].FindControl("hinhDSMDRUGCONTAINERID")).Value;
                            strContainersNo = ((TextBox)row.Cells[1].FindControl("txtContainerNum")).Text;
                            if (!string.IsNullOrWhiteSpace(strContainersID))
                            {
                                ldtContainersId.Rows.Add();
                                ldtContainersId.Rows[row.RowIndex]["CONTAINERNUM"] = strContainersNo;
                                ldtContainersId.Rows[row.RowIndex]["CONTAINERID"] = strContainersID;
                            }
                        }
                    }
                }
                ////Previously added rows are removed
                //if (dbgGridTreatment.Rows.Count > linttrtcnt)
                //{
                //    for (int i = linttrtcnt; i < dbgGridTreatment.Rows.Count; i++)
                //    {
                //        ldtblTreatment.Rows[i].Delete();
                //    }
                //}
                txtTtlContainersNo.Text = ldtContainersId.Rows.Count.ToString();

                string strDrugMasterid = string.Empty;
                foreach (GridViewRow row in dbgManBatNo.Rows)
                {
                    HiddenField hinhDSMMASTERID = (HiddenField)row.Cells[0].FindControl("hinhDSMMASTERID");
                    CheckBox chkSelect = (CheckBox)row.Cells[0].FindControl("chkSelect");
                    if (chkSelect.Checked)
                    {
                        strDrugMasterid = strDrugMasterid + hinhDSMMASTERID.Value + ",";
                    }
                }
                strDrugMasterid = strDrugMasterid.Trim(',');
                 DBDSM objDSM = new DBDSM();
                lblnRetVal = objDSM.SaveDrugDispatch(strTrialName, strDispatchID, txtShipmentNo.Text, ddlSiteList.SelectedValue, txtSiteAddress.Text, txtInvestigator.Text,// txtCapsulesNo.Text,
                    txtShipmentDate.Text, txtVendor.Text, txtTempRange.Text, txtTtlContainersNo.Text, strLoginID, ldtContainersId, txtmailids.InnerText, txtShipmntReqNo.Text, rblConfirmDisatch.SelectedItem.Value,
                    strDrugMasterid);
                if (lblnRetVal)
                {
                    lstrMessage = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    //if (strMode.Equals("CREATE"))
                    if (rblConfirmDisatch.SelectedItem.Value == "1")
                    {
                    int iResult = sendEmail(ldtContainersId);
                    if (iResult > 0)
                        MessageBox.Show(lstrMessage);
                    else if (iResult == 0)
                        MessageBox.Show("No email Id configured to send email." + lstrMessage);
                    else
                        MessageBox.Show("Error sending email." + lstrMessage);
                    }
                    Response.Redirect("DrugDispatchList.aspx?PageSelected=DrugDispatchList", false);
                }
                else
                {
                    lstrMessage = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    MessageBox.Show(lstrMessage);
                }
            }
            else
            {
                lstrMessage = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                MessageBox.Show(lstrMessage);

            }
        }
        private int sendEmail(DataTable dtContainer)
        {
            try
            {
                 DBDSM objDSM = new DBDSM();
                string strMailContent = string.Empty;
                StringBuilder sbMailContent = new StringBuilder();
                //string lstrEmailID = objDSM.GetSiteEmailIdForDSM(ddlSiteList.SelectedItem.Value, strClientID);
                string lstrEmailID = txtmailids.InnerText;
                if (!string.IsNullOrWhiteSpace(lstrEmailID))
                {
                    sbMailContent.Length = 0;
                    sbMailContent.Append("<html><head><title>{0}</title><style type='text/css'>.stl1{width: 210px;text-align: justify;}.stl2 {width: 60px;text-align: center;}</style></head><body>");
                    sbMailContent.Append("<div class='WordSection1'><p><span>{1}</span></p><p><span>{2}</span></p><table border='1' width='800'>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>1. </span></p></td><td class='stl1'><p><span>{3}</span></p></td><td><p><b><span>{4}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>2. </span></p></td><td class='stl1'><p><span>{5}</span></p></td><td><p><b><span>{6}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>3. </span></p></td><td class='stl1'><p><span>{7}</span></p></td><td><p><b><span>{8}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>4. </span></p></td><td class='stl1'><p><span>{9}</span></p></td><td><p><b><span>{10}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>5. </span></p></td><td class='stl1'><p><span>{11}</span></p></td><td><p><b><span>{12}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>6. </span></p></td><td class='stl1'><p><span>{13}</span></p></td><td><p><b><span>{14}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>7. </span></p></td><td class='stl1'><p><span>{23}</span></p></td><td><p><b><span>{24}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>8. </span></p></td><td class='stl1'><p><span>{15}</span></p></td><td><p><b><span>{16}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>9. </span></p></td><td class='stl1'><p><span>{17}</span></p></td><td><p><b><span>{18}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>10. </span></p></td><td class='stl1'><p><span>{19}</span></p></td><td><div style='white-space: normal; word-break: break-all; word-wrap: break-word;'>");
                    sbMailContent.Append("<b><span>{20}</span></b></div></td></tr></table><p><span>&nbsp;</span></p><p><span>{21}</span></p><p><span>{22}</span></p></div></body></html>");

                    string[] strarrMailContent = new string[27];
                    strarrMailContent[0] = "Drug Dispatch Notification";
                    //strarrMailContent[1] = "Dear " + txtInvestigator.Text + ", ";
                    strarrMailContent[1] = "Dear Team, ";
                    strarrMailContent[2] = "This is to inform you that, Drugs has been dispatched with the below particulars: ";
                    strarrMailContent[3] = lblShipmentNo.Text;
                    strarrMailContent[4] = txtShipmentNo.Text;
                    strarrMailContent[5] = lblSiteID.Text;
                    strarrMailContent[6] = ddlSiteList.SelectedItem.Text;
                    strarrMailContent[7] = lblSiteAddress.Text;
                    strarrMailContent[8] = txtSiteAddress.Text;
                    strarrMailContent[9] = lblInvestigator.Text;
                    strarrMailContent[10] = txtInvestigator.Text;
                    strarrMailContent[11] = lblShipmentDate.Text;
                    strarrMailContent[12] = txtShipmentDate.Text;
                    strarrMailContent[13] = lblVendor.Text;
                    strarrMailContent[14] = txtVendor.Text;
                    strarrMailContent[15] = lblTempRange.Text;
                    strarrMailContent[16] = txtTempRange.Text;
                    strarrMailContent[17] = lblContainersNo.Text;
                    strarrMailContent[18] = txtTtlContainersNo.Text;
                    strarrMailContent[19] = lblContainerDetails.Text;
                    strarrMailContent[20] = string.Join(",", dtContainer.AsEnumerable().Select(r => r["CONTAINERNUM"]));
                    strarrMailContent[21] = "Best regards, ";
                    strarrMailContent[22] = "IP Management Team";
                    strarrMailContent[23] = lblShipmntReqNo.Text;
                    strarrMailContent[24] = txtShipmntReqNo.Text;
                    strMailContent = sbMailContent.ToString();
                    for (int i = 0; i < strarrMailContent.Length; i++)
                    {
                        strMailContent = strMailContent.Replace("{" + i + "}", strarrMailContent[i]);
                    }
                    if (lstrEmailID != string.Empty)
                    {
                        SMTPNotify objSMTPNotify = new SMTPNotify();
                        objSMTPNotify.SendSMTPNotify(lstrEmailID, strMailContent, "Drug Dispatch Notification");
                    }
                }
                else
                {
                    return 0;
                    //lblStatusMsg.Text = "No email Id configured to send email.";
                }
                return 1;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        private bool ValidateControls()
        {
            //if (txtShipmentNo.Text.Trim() == "")
            //{
            //    lblStatusMsg.Text = "Shipment No cannot be empty.";
            //    return false;
            //}

            //if (ddlSiteList.SelectedIndex == 0)
            //    MessageBox.Show("Select site");

            return true;
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            if (strMode.Equals("CREATE"))
                ClearControls();
            else
                Response.Redirect("DrugDispatchList.aspx?PageSelected=DrugDispatchList", false);

        }

        private void SetInitialRow()
        {
            try
            {
                DataTable ldtblInitial = new DataTable();
                DataRow dr = null;

                ldtblInitial.Columns.Add(new DataColumn("SNO", typeof(string)));
                ldtblInitial.Columns.Add(new DataColumn("CONTAINERNUM", typeof(string)));
                ldtblInitial.Columns.Add(new DataColumn("DSMDRUGCONTAINERID", typeof(string)));
                dr = ldtblInitial.NewRow();
                dr["SNO"] = "1";
                dr["CONTAINERNUM"] = dr["DSMDRUGCONTAINERID"] = string.Empty;
                ldtblInitial.Rows.Add(dr);
                ViewState["CONTAINERTABLE"] = ldtblInitial;
                dbgContainers.DataSource = ldtblInitial;
                dbgContainers.DataBind();
                hdnRowCount.Value = dbgContainers.Rows.Count.ToString();
                hinhValidRecordsCount.Value = "0";

                hinhSelectContIDs.Value = "";
                hinhSelectContNums.Value = "";

            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void ddlSiteList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlSiteList.SelectedIndex > 0)
            {
                 DBDSM objDSM = new DBDSM();
                txtInvestigator.Text = objDSM.GetSiteInvestigatorForDSM(strTrialName, ddlSiteList.SelectedItem.Value, strClientID);
                txtSiteAddress.Text = objDSM.GetSiteAddressForDSM(ddlSiteList.SelectedItem.Value, strClientID);
                txtTtlContainersNo.Text = "";
                SetInitialRow();
            }
            else
            {
                txtInvestigator.Text = "";
                txtSiteAddress.Text = "";
                txtTtlContainersNo.Text = "";
            }
        }
        protected void dbgManBatNo_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (e.Row.RowType == DataControlRowType.Header)
                {

                    Label lblSNoHdr = (Label)e.Row.Cells[1].FindControl("lblManBatNoHdr");
                    lblSNoHdr.Text = "Batch Number";
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgManBatNo.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    TextBox txtManBatNo = (TextBox)e.Row.Cells[1].FindControl("txtManBatNo");
                    HiddenField hinhDSMMASTERID = (HiddenField)e.Row.Cells[0].FindControl("hinhDSMMASTERID");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    txtManBatNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MANUFACBATCHNO"));
                    hinhDSMMASTERID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMMASTERID"));
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + hinhDSMMASTERID.Value + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgManBatNo.ClientID + "');");

                    hinhBatNoAllIds.Value = hinhBatNoAllIds.Value + hinhDSMMASTERID.Value + ",";

                    if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "STATUSCOUNT")) > 0)
                    {
                        chkSelect.Checked = true;
                        intBatNOChecked = intBatNOChecked + 1;
                        hinhBatNoIds.Value = hinhBatNoIds.Value + hinhDSMMASTERID.Value + ",";
                    }
                    else
                        chkSelect.Checked = false;
                    if (chkSelect.Checked)
                    {
                        chkSelect.Enabled = false;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }
    }
}