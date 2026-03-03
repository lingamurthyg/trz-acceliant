
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : CreateUpdateDSMSiteReceipt.aspx.cs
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
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;


namespace Acceliant.DSM
{
    public partial class CreateUpdateDSMSiteReceipt : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public string strViewDrugMaster = string.Empty;
        public string strViewDrugDispatch = string.Empty;
        public string strCreateDrugMaster = string.Empty;
        public string strCreateDrugDispatch = string.Empty;
        public string strViewSiteReceipt = string.Empty;
        public string strCreateSiteReceipt = string.Empty;
        int intRecPerPage = 0;
        private int intTotalRecords = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strSiteReceiptID = string.Empty;
        string strMode = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                GetPermissions();
                Initialize();
                if (!IsPostBack)
                {
                    hinhIsAddClicked.Value = string.Empty;
                    if (string.IsNullOrEmpty(strSiteReceiptID))
                    {
                        strMode = "CREATE";
                        ddlShipmentNo.Visible = true;
                        txtShipmentNo.Visible = false;
                        if (ddlShipmentNo.Items.Count < 1)
                            GetUnAckShipmentNos();
                        ClearControls();
                    }
                    else
                    {
                        strMode = "UPDATE";
                        ddlShipmentNo.Visible = false;
                        txtShipmentNo.Visible = true;
                        GetSiteReceiptDetails();


                    }
                    if (dbgContainers.Rows.Count > 0)
                        hdnRowCount.Value = dbgContainers.Rows.Count.ToString();
                    else
                        LoadContainerdg();

                    Localization();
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
        private void Initialize()
        {
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                strClientID = Convert.ToString(Session["ClientID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);

                if (Request.QueryString["SiteReceiptID"] != null)
                    strSiteReceiptID = Request.QueryString["SiteReceiptID"].ToString();
                if (string.IsNullOrEmpty(strSiteReceiptID))
                    strMode = "CREATE";
                else
                    strMode = "UPDATE";
                // txtTtlContainersNo.Attributes.Add("onblur", "javascript:return CheckAdd('" + hdnRowCount.ClientID + "','" + txtTtlContainersNo.ClientID + "','" + btnAddContainer.ClientID + "')");
                btnAddContainer.Attributes.Add("onclick", "javascript:return openPopUpWindow('" + hinhDrugDispatchID.ClientID + "','" + dbgContainers.ClientID + "','" +
                    hinhSelectContNums.ClientID + "','" + hinhSelectContIDs.ClientID + "','" + txtTtlContainersNo.ClientID + "','" + hinhIsAddClicked.ClientID + "');");
                //  ddlShipmentNo.Attributes.Add("OnChange", "javascript:return GetSelectedDrugDispatchID('" + ddlShipmentNo.ClientID + "','" + hinhDrugDispatchID.ClientID + "')");
                rblShpmtIntactDamage.Attributes.Add("OnChange", "javascript:return ShowDamagedContainers()");

                if (strCreateSiteReceipt.Equals("1"))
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
        private void GetSiteReceiptDetails()
        {
            DataSet dsSiteReceipt = new DataSet();
            DBDSM objDSM = new DBDSM();
            dsSiteReceipt = objDSM.GetSiteReceiptDetails(strTrialName, strSiteReceiptID);

            hinhDrugDispatchID.Value = dsSiteReceipt.Tables[0].Rows[0]["DSMDRUGDISPATCHID"].ToString();
            txtShipmentNo.Text = dsSiteReceipt.Tables[0].Rows[0]["SHIPMENTNO"].ToString();
            txtRecDate.Text = Convert.ToDateTime(dsSiteReceipt.Tables[0].Rows[0]["RECEIPTDATE"]).ToString("yyyy-MM-dd");
            if (txtRecDate.Text.Equals("1900-01-01"))
                txtRecDate.Text = "";
            txtmailids.InnerText = dsSiteReceipt.Tables[0].Rows[0]["EMAILIDS"].ToString();
            rblShpmtIntactDamage.SelectedValue = dsSiteReceipt.Tables[0].Rows[0]["IMPCONDITION"].ToString();
            if (rblShpmtIntactDamage.SelectedValue.Equals("INTACT"))
                divDamagedContainers.Style.Add("display", "none");
            else
                divDamagedContainers.Style.Add("display", "");
            //txtDamageReason.Text = dsSiteReceipt.Tables[0].Rows[0]["DAMAGEREASON"].ToString();
            txtTtlContainersNo.Text = dsSiteReceipt.Tables[0].Rows[0]["NOOFDAMAGECONTAINER"].ToString();

            ViewState["CONTAINERTABLE"] = dsSiteReceipt.Tables[1];
            dbgContainers.DataSource = dsSiteReceipt.Tables[1];
            dbgContainers.DataBind();
            hinhSelectContIDs.Value = hinhSelectContIDs.Value.Trim(',');
            hinhSelectContNums.Value = hinhSelectContNums.Value.Trim(',');
            hdnRowCount.Value = dbgContainers.Rows.Count.ToString();

        }
        private void ClearControls()
        {
            txtShipmentNo.Text = "";
            txtRecDate.Text = "";
            txtmailids.InnerText = "";
            rblShpmtIntactDamage.SelectedIndex = 0;
            //txtDamageReason.Text = "";
            txtTtlContainersNo.Text = "";
            divDamagedContainers.Style.Add("display", "none");

        }

        private void Localization()
        {
            try
            {
                string lstrPageSelected = string.Empty;
                string[] lstrarrResourceId = new string[21];
                lstrarrResourceId[0] = "RES_LBL_SITERECEIPTCREATE";
                lstrarrResourceId[1] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                lstrarrResourceId[2] = "RES_LBL_SHIPMENTDETAILS";
                lstrarrResourceId[3] = "RES_LBL_SHIPMENTNO";
                lstrarrResourceId[4] = "RES_LBL_SITERECPTACKDATE";
                lstrarrResourceId[5] = "RES_LBL_IMPTEMP";
                lstrarrResourceId[6] = "RES_LBL_INTACTDAMAGE";
                lstrarrResourceId[7] = "RES_LBL_DAMAGEREASON";
                lstrarrResourceId[8] = "RES_LBL_DAMAGEDCONTDET";
                lstrarrResourceId[9] = "RES_LBL_SNOHDR";
                lstrarrResourceId[10] = "RES_LBL_CONTAINERSIDNO";
                lstrarrResourceId[11] = "RES_LBL_ADDCONTAINER";
                lstrarrResourceId[12] = "RES_LBL_ACKNOWLEDGE";
                lstrarrResourceId[13] = "RES_LBL_UPDATE";
                lstrarrResourceId[14] = "RES_LBL_CANCEL";
                lstrarrResourceId[15] = "RES_LBL_DAMAGEDCONTNOS";
                lstrarrResourceId[16] = "RES_LBL_INTACT";
                lstrarrResourceId[17] = "RES_LBL_DAMAGE";
                lstrarrResourceId[18] = "RES_LBL_CONTAINERS";
                lstrarrResourceId[19] = "RES_MSG_MANDATORYFIELDSNEEDTOBEFILLED";
                lstrarrResourceId[20] = "RES_LBL_DSMDEPOTEMAIL";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMandatory.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblShipmentDetails.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblShipmentNo.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblRecDate.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    //lblImpTemp.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblIntactDamage.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    // lblDamageReason.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lblDamagedContDet.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblDamagedContsNo.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    ViewState["lblSNoHdr"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    ViewState["lblContainersIDHdr"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    btnAddContainer.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    if (strMode.Equals("UPDATE"))
                        cmdCreate.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    else
                        cmdCreate.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    rblShpmtIntactDamage.Items[0].Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    rblShpmtIntactDamage.Items[1].Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    lblDamagedContID.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    hinhErrMsg.Value = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    lblmail.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                }
              
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetUnAckShipmentNos()
        {
            DataTable dtblShipments = new DataTable();
             DBDSM objDSM = new DBDSM();
            dtblShipments = objDSM.GetUnAckShipmentNos(strTrialName, strLoginID);
            ddlShipmentNo.DataSource = dtblShipments;
            ddlShipmentNo.DataTextField = "SHIPMENTNO";
            ddlShipmentNo.DataValueField = "DSMDRUGDISPATCHID";
            ddlShipmentNo.DataBind();
            ddlShipmentNo.Items.Insert(0, new ListItem("Select Shipment", "", true));
        }

        protected void dbgContainers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {

                    Label lblSNoHdr = (Label)e.Row.Cells[0].FindControl("lblSNoHdr");
                    Label lblContainersIDHdr = (Label)e.Row.Cells[1].FindControl("lblDamagedContNumHdr");
                    lblSNoHdr.Text = "S.No.";
                    lblContainersIDHdr.Text = "Container ID";
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSNo = (Label)e.Row.Cells[0].FindControl("lblSNo");
                    TextBox txtDamagedContNum = (TextBox)e.Row.Cells[1].FindControl("txtDamagedContNum");
                    HiddenField hinhDamagedContID = (HiddenField)e.Row.Cells[1].FindControl("hinhDamagedContID");
                    lblSNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SNO"));
                    txtDamagedContNum.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CONTAINERNUM"));
                    hinhDamagedContID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMDRUGCONTAINERID"));
                    hinhSelectContIDs.Value = hinhSelectContIDs.Value + hinhDamagedContID.Value + ",";
                    hinhSelectContNums.Value = hinhSelectContNums.Value + txtDamagedContNum.Text + ",";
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
            string strShipmentNo = string.Empty;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string lstrPageSelected = string.Empty;
            string[] lstrarrResourceId = new string[3];
            lstrarrResourceId[0] = "RES_LBL_DDERRORMESSAGE";
            lstrarrResourceId[1] = "RES_LBL_SAVEDSUCCESSFULLY";
            lstrarrResourceId[2] = "RES_LBL_SAVEFAILED";

            DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId);
            if (ValidateControls())
            {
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
                        strContainersID = ((HiddenField)row.Cells[1].FindControl("hinhDamagedContID")).Value;
                        strContainersNo = ((TextBox)row.Cells[1].FindControl("txtDamagedContNum")).Text;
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
                    for (int i = 0; i < linttrtcnt; i++)
                    {
                        strContainersID = Request.Form["cphMain_cphDSM_dbgContainers_hinhDamagedContID_" + i].ToString();
                        strContainersNo = Request.Form["cphMain_cphDSM_dbgContainers_txtDamagedContNum_" + i].ToString();
                        if (!string.IsNullOrWhiteSpace(strContainersID))
                        {
                            ldtContainersId.Rows.Add();
                            ldtContainersId.Rows[i]["CONTAINERNUM"] = strContainersNo;
                            ldtContainersId.Rows[i]["CONTAINERID"] = strContainersID;
                        }
                    }
                }
                if (ddlShipmentNo.Visible)
                {
                    if (ddlShipmentNo.SelectedIndex > -1)
                    {
                        hinhDrugDispatchID.Value = ddlShipmentNo.SelectedValue;
                        strShipmentNo = ddlShipmentNo.SelectedItem.Text;
                    }
                    else
                    {
                        MessageBox.Show("Select shipmentno");
                        ddlShipmentNo.Focus();
                    }
                }
                else
                {
                    strShipmentNo = txtShipmentNo.Text;
                }
                 DBDSM objDSM = new DBDSM();
                if (rblShpmtIntactDamage.SelectedItem.Value.Equals("INTACT"))
                    linttrtcnt = 0;
                else
                {
                    if (ldtContainersId != null && ldtContainersId.Rows.Count > 0)
                        linttrtcnt = ldtContainersId.Rows.Count;
                    else
                        linttrtcnt = 0;
                }

                lblnRetVal = objDSM.SaveSiteReceipt(strTrialName, strSiteReceiptID, hinhDrugDispatchID.Value.ToString(), strShipmentNo, txtRecDate.Text, "",
                 rblShpmtIntactDamage.SelectedItem.Value, Convert.ToString(linttrtcnt), //txtDamageReason.Text, 
                 strLoginID, ldtContainersId,txtmailids.InnerText);
                if (lblnRetVal)
                {
                    lstrMessage = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    //if (strMode.Equals("CREATE"))

                    int iResult = sendEmail(ldtContainersId);
                    if (iResult > 0)
                        MessageBox.Show(lstrMessage);
                    else if (iResult == 0)
                        MessageBox.Show("No email Id configured to send email." + lstrMessage);
                    else
                        MessageBox.Show("Error sending email." + lstrMessage);
                    Response.Redirect("DSMSiteReceiptList.aspx?PageSelected=SiteReceiptList", false);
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
                string[] lstrArr = new string[2];
                lstrArr = objDSM.GetDepotEmailIdForSiteReceipt(strTrialName).Split('|');

                //string lstrEmailID = lstrArr[1].ToString();
                string lstrEmailID = txtmailids.InnerText;
                string lstrDepotName = lstrArr[0].ToString();
                lstrDepotName = lstrDepotName == string.Empty ? "Depot" : lstrDepotName;
                string strShipmentNo = string.Empty;
                if (ddlShipmentNo.Visible)
                {
                    strShipmentNo = ddlShipmentNo.SelectedItem.Text;
                }
                else
                {
                    strShipmentNo = txtShipmentNo.Text;
                }

                if (!string.IsNullOrWhiteSpace(lstrEmailID))
                {
                    sbMailContent.Length = 0;
                    sbMailContent.Append("<html><head><title>{0}</title><style type='text/css'>.stl1{width: 210px;text-align: justify;}.stl2 {width: 60px;text-align: center;}</style></head><body>");
                    sbMailContent.Append("<div class='WordSection1'><p><span>{1}</span></p><p><span>{2}</span></p><table border='1' width='800'>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>1. </span></p></td><td class='stl1'><p><span>{3}</span></p></td><td><p><b><span>{4}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>2. </span></p></td><td class='stl1'><p><span>{5}</span></p></td><td><p><b><span>{6}</span></b></p></td></tr>");
                   // sbMailContent.Append("<tr><td class='stl2'><p><span>3. </span></p></td><td class='stl1'><p><span>{7}</span></p></td><td><p><b><span>{8}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>3. </span></p></td><td class='stl1'><p><span>{9}</span></p></td><td><p><b><span>{10}</span></b></p></td></tr>");

                    string[] strarrMailContent = new string[15];
                    strarrMailContent[0] = "Drug Site Acknowledgement";
                   // strarrMailContent[1] = "Dear " + lstrDepotName + ", ";
                    strarrMailContent[1] = "Dear Team, ";
                    strarrMailContent[2] = "This is to inform you that, Drugs has been received with the below particulars: ";
                    strarrMailContent[3] = lblShipmentNo.Text;
                    strarrMailContent[4] = strShipmentNo;
                    strarrMailContent[5] = lblRecDate.Text;
                    strarrMailContent[6] = txtRecDate.Text;
                   // strarrMailContent[7] = lblImpTemp.Text;
                   // strarrMailContent[8] = txtImpTemp.Text;
                    strarrMailContent[9] = lblIntactDamage.Text;
                    strarrMailContent[10] = rblShpmtIntactDamage.SelectedItem.Text;

                    if (rblShpmtIntactDamage.SelectedItem.Value.Equals("DAMAGE"))
                    {
                        sbMailContent.Append("<tr><td class='stl2'><p><span>4. </span></p></td><td class='stl1'><p><span>{11}</span></p></td><td> <div style='white-space: normal; word-break: break-all; word-wrap: break-word;'>");
                        sbMailContent.Append("<b><span>{12}</span></b></div></td></tr></table><p><span>&nbsp;</span></p><p><span>{13}</span></p><p><span>{14}</span></p></div></body></html>");
                        strarrMailContent[11] = lblDamagedContDet.Text;
                        strarrMailContent[12] = string.Join(",", dtContainer.AsEnumerable().Select(r => r["CONTAINERNUM"]));
                    }
                    else
                    {
                        sbMailContent.Append("</table><p><span>&nbsp;</span></p><p><span>{13}</span></p><p><span>{14}</span></p></div></body></html>");
                        strarrMailContent[11] = "";
                        strarrMailContent[12] = "";
                    }
                    strarrMailContent[13] = "Best regards, ";
                    strarrMailContent[14] = "IP Management Team";

                    strMailContent = sbMailContent.ToString();
                    for (int i = 0; i < strarrMailContent.Length; i++)
                    {
                        strMailContent = strMailContent.Replace("{" + i + "}", strarrMailContent[i]);
                    }
                    if (lstrEmailID != string.Empty)
                    {
                        SMTPNotify objSMTPNotify = new SMTPNotify();
                        objSMTPNotify.SendSMTPNotify(lstrEmailID, strMailContent, "Site Acknowledgement");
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
            if (strMode.Equals("CREATE"))
            {
                if (ddlShipmentNo.SelectedIndex < 1)
                {
                    return false;
                }
            }

            return true;
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            if (strMode.Equals("CREATE"))
                ClearControls();
            else
                Response.Redirect("DSMSiteReceiptList.aspx?PageSelected=SiteReceiptList", false);

        }

        private void LoadContainerdg()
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
                hinhSelectContIDs.Value = "";
                hinhSelectContNums.Value = "";
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void ddlShipmentNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            hinhDrugDispatchID.Value = ddlShipmentNo.SelectedItem.Value;
            ClearControls();
        }
    }
}