using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System.Data;
using Acceliant.CoreLibrary;
using System.Xml;
using System.Text;

namespace Acceliant.DSM
{
    public partial class CreateUpdateDrugMaster : System.Web.UI.Page
    {
        public string strLanguage = string.Empty;
        public string strMode = string.Empty;
        public string strClientID = string.Empty;
        string strTrialName = string.Empty;
        public string strViewDrugMaster = string.Empty;
        public string strViewDrugDispatch = string.Empty;
        public string strCreateDrugMaster = string.Empty;
        public string strCreateDrugDispatch = string.Empty;
        public string strViewSiteReceipt = string.Empty;
        public string strCreateSiteReceipt = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            GetPermissions();
            Initialize();
            int intDrugMasterID = 0;

            if (!IsPostBack)
            {
                if (Convert.ToString(ViewState["FromPage"]) == "DrugMasterList")
                {
                    if (Convert.ToString(Request.QueryString["DrugID"].ToString()) != "")
                    {
                        intDrugMasterID = Convert.ToInt16(Request.QueryString["DrugID"].ToString());
                        ViewState["DrugMasterID"] = intDrugMasterID;
                    }
                    GetDrugMasterInfo(intDrugMasterID);

                    if (txttotalContainers.Text != "")
                    {
                        int itotalContainers = Convert.ToInt32(txttotalContainers.Text);
                        if (itotalContainers > 0)
                        {
                            txtFrom.Enabled = false;
                            txtTo.Enabled = false;
                            txttotalContainers.Enabled = false;
                        }
                    }
                }
                else
                {
                    DBDSM objDSM = new DBDSM();

                    DataTable dtDrugMasterInfo = new DataTable();
                    dtDrugMasterInfo = objDSM.GetDrugMasterInfoByTrialName(strTrialName);
                    if (dtDrugMasterInfo != null && dtDrugMasterInfo.Rows.Count > 0)
                    {
                        txtProjectNo.Text = dtDrugMasterInfo.Rows[0]["PROJECT"].ToString().Trim();
                        if (txtProjectNo.Text.Trim() == string.Empty)
                    txtProjectNo.Text = strTrialName;
                        //txtProjectNo.Text = txtProjectNo.Text.Replace('_', '-');
                        txtDrug.Text = dtDrugMasterInfo.Rows[0]["DRUGNAME"].ToString().Trim();
                        txtStrength.Text = dtDrugMasterInfo.Rows[0]["STRENGTH"].ToString().Trim();
                        txtManufacturer.Text = dtDrugMasterInfo.Rows[0]["MANUFACTURER"].ToString().Trim();
                        TxtSponsor.Text = dtDrugMasterInfo.Rows[0]["SPONSOR"].ToString().Trim();
                        txtprovided.Text = dtDrugMasterInfo.Rows[0]["PROVIDEDIN"].ToString().Trim();
                        txtDepotName.Text = dtDrugMasterInfo.Rows[0]["DEPOTNAME"].ToString().Trim();
                        TxtDepotLocation.Text = dtDrugMasterInfo.Rows[0]["DEPOTLOCATION"].ToString().Trim();
                        txtDepotEmail.InnerText = dtDrugMasterInfo.Rows[0]["DEPOTEMAIL"].ToString().Trim();
                        txtunitsincontainer.Text = dtDrugMasterInfo.Rows[0]["UNITSINCONTAINERS"].ToString().Trim();

                    }
                    else
                    {
                        txtProjectNo.Text = strTrialName;
                        //txtProjectNo.Text = txtProjectNo.Text.Replace('_', '-');
                    txtDrug.Text = "";
                    txtStrength.Text = "";
                    txtManufacturer.Text = "";
                    TxtSponsor.Text = "";
                    txtprovided.Text = "";
                    txtDepotName.Text = "";
                    TxtDepotLocation.Text = "";
                        // txtDepotEmail.InnerText = "";
                    rblverification.SelectedIndex = 0;
                        // Txtreadyfordispatch.Text = ""; 
                        rblreadyfordispatch.SelectedIndex = 0;
                    txttotalContainers.Text = "";
                    txtunitsincontainer.Text = "";
                    }
                    SetInitialRow();
                }
                Localization();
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
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                strTrialName = Session["TrialName"].ToString();
                if (!string.IsNullOrEmpty(Request.QueryString["ClientName"]))
                {
                    ViewState["ClientName"] = Request.QueryString["ClientName"].ToString().Trim();
                    strMode = Convert.ToString(ViewState["ClientName"]);
                }
                else
                {
                    strMode = string.Empty;
                }
                if (!string.IsNullOrEmpty(Request.QueryString["FromPage"]))
                    ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                if (strCreateDrugMaster.Equals("1"))
                {
                    cmdCreate.Visible = true;
                    cmdCreate.Attributes.Add("onclick", "javascript:return ClientValidation();");
                }
                else
                    cmdCreate.Visible = false;
                txttotalContainers.Attributes.Add("onchange", "javascript:return CheckAdd();");
                // txttotalContainers.Attributes.Add("onchange", "javascript:return CheckAdd();");
                txtFrom.Attributes.Add("onchange", "javascript:return CalculateTotalContainers();");
                txtTo.Attributes.Add("onchange", "javascript:return CalculateTotalContainers();");

            }
            /*Exception Handling - Code review comment fix*/
            catch (Exception)
            {
                //AccLogHandler.LogException(strClientID, exInitialize);
                throw;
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
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                string[] strarrResourceId = new string[33];
                strarrResourceId[0] = "RES_LBL_CREATE";
                strarrResourceId[1] = "RES_LBL_CANCEL";
                strarrResourceId[2] = "RES_LBL_DRUGLISTMASTERDETAILS";
                strarrResourceId[3] = "RES_LBL_PROJNO";
                strarrResourceId[4] = "RES_LBL_DSMDRUG";
                strarrResourceId[5] = "RES_LBL_DSMSTRENGTH";
                strarrResourceId[6] = "RES_LBL_DSMMANUFACTURER";
                strarrResourceId[7] = "RES_LBL_DSMSPONSOR";
                strarrResourceId[8] = "RES_LBL_DSMPROVIDEDIN";
                strarrResourceId[9] = "RES_LBL_DSMDEPOTNAME";
                strarrResourceId[10] = "RES_LBL_DSMDEPOTLOCATION";
                strarrResourceId[11] = "RES_LBL_DSMVERIFICATION";
                strarrResourceId[12] = "RES_LBL_DSMDISPATCHREADY";
                strarrResourceId[13] = "RES_LBL_DSMCONTAINERDETAILS";
                strarrResourceId[14] = "RES_LBL_DSMTOTALCONTAINERS";
                strarrResourceId[15] = "RES_LBL_DSMCONPROVIDED";
                strarrResourceId[16] = "RES_LBL_DSMUNITSINCON";
                strarrResourceId[17] = "RES_LBL_DSMCAPSULES";
                strarrResourceId[18] = "RES_LBL_UPDATE";
                strarrResourceId[19] = "RES_LBL_RADIOYES";
                strarrResourceId[20] = "RES_LBL_RADIONO";
                strarrResourceId[21] = "RES_LBL_DSMDEPOTEMAIL";
                strarrResourceId[22] = "RES_MSG_POSINT";
                strarrResourceId[23] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[24] = "RES_MSG_MANDATORYFIELDSNEEDTOBEFILLED";
                strarrResourceId[25] = "RES_LBL_DRUGLISTMASTERCREATE";
                strarrResourceId[26] = "RES_LBL_CONTAINERS";
                strarrResourceId[27] = "RES_LBL_SNOHDR";
                strarrResourceId[28] = "RES_LBL_CONTAINERSIDNO";
                strarrResourceId[29] = "RES_LBL_MANUFACTURINGBATCHNO";
                strarrResourceId[30] = "RES_LBL_MANUFATURINGDATE";
                strarrResourceId[31] = "RES_LBL_DATETYPE";
                strarrResourceId[32] = "RES_LBL_CONTAINERDET";

                /*Product Modular Changes end*/
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
                {
                    cmdCreate.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblUserDetails.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    if (Convert.ToString(ViewState["FromPage"]) == "DrugMasterList")
                        cmdCreate.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    lblProjectNo.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblDrug.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblStrength.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblManufacturer.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    lblSponsor.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lbltotalContainers.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    lblprovided.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblDepotName.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    lblDepotLocation.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    lblverification.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();

                    lblreadyfordispatch.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    lblContainerDetails.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    lbltotalContainers.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    //lblContainersProvided.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    lblunitsincontainer.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    //lblCapsules.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    rblverification.Items[0].Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    rblverification.Items[1].Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                    lblDepotEmail.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                    hinhposint.Value = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    lblMandatory.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                    hinhErrMsg.Value = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    lblTitle.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                    lblContainersID.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();

                    ViewState["lblSNoHdr"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    ViewState["lblContainersIDHdr"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                    lblmnfctBtchNo.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                    lblManufacturingDate.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                    lblDateType.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                    ViewState["lblBottleDetails"] = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                objGlobalization = null;
            }
        }


        protected void cmdCreate_Click(object sender, EventArgs e)
        {
             DBDSM objDSM = new DBDSM();
            bool retVal = true;
            try
            {
                int linttrtcnt = Convert.ToInt16(hdnRowCount.Value);
                DataTable ldtContainersId = new DataTable();
                string lstrMessage = string.Empty;
                ldtContainersId.Columns.Add(new DataColumn("CONTAINERNUM", typeof(string)));
                ldtContainersId.Columns.Add(new DataColumn("CONTAINERID", typeof(string)));
                string strContainersNo = string.Empty;
                string strContainersID = string.Empty;
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] lstrarrResourceId = new string[3];
                lstrarrResourceId[0] = "RES_LBL_DDERRORMESSAGE";
                lstrarrResourceId[1] = "RES_LBL_SAVEDSUCCESSFULLY";
                lstrarrResourceId[2] = "RES_LBL_SAVEFAILED";
                DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId);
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
                }
                txttotalContainers.Text = ldtContainersId.Rows.Count.ToString();



                if (Convert.ToString(ViewState["FromPage"]) != "DrugMasterList")
                {
                    //txtProjectNo.Text.Replace('-', '_')// strTrialName
                    retVal = objDSM.SaveDrugMaster(strTrialName, txtProjectNo.Text, txtDrug.Text, txtStrength.Text, txtManufacturer.Text, TxtSponsor.Text,
                             txtprovided.Text, txtDepotName.Text, TxtDepotLocation.Text, txtDepotEmail.InnerText, rblverification.SelectedItem.Value, rblreadyfordispatch.SelectedItem.Value, txttotalContainers.Text,
                                     txtunitsincontainer.Text, txtRecDate.Text.ToString(), Session["LoginID"].ToString(), ldtContainersId, txtmnfctBtchNo.Text,
                                     txthinManufacturingDate.Text, rdbtnDateType.SelectedItem.Value, txthinDateType.Text);
                    if (!retVal)
                    {
                        //lblStatusMsg.Text = pstrmsg;

                    }
                    else if (retVal)
                    {
                        lstrMessage = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        int iResult = sendEmail(ldtContainersId);
                        if (iResult > 0)
                            MessageBox.Show(lstrMessage);
                        else if (iResult == 0)
                            MessageBox.Show("No email Id configured to send email." + lstrMessage);
                        else
                            MessageBox.Show("Error sending email." + lstrMessage);
                        Response.Redirect("DrugMasterList.aspx?PageSelected=DrugMasterList", false);
                    }
                }
                else
                {
                    //txtProjectNo.Text.Replace('-', '_')//strTrialName
                    retVal = objDSM.UpdateDrugMaster(strTrialName, Convert.ToInt16(ViewState["DrugMasterID"].ToString()), txtProjectNo.Text, txtDrug.Text, txtStrength.Text, txtManufacturer.Text, TxtSponsor.Text,
                             txtprovided.Text, txtDepotName.Text, TxtDepotLocation.Text, txtDepotEmail.InnerText, rblverification.SelectedItem.Value, rblreadyfordispatch.SelectedItem.Value, txttotalContainers.Text,
                                     txtunitsincontainer.Text, txtRecDate.Text.ToString(), Session["LoginID"].ToString(), ldtContainersId, txtmnfctBtchNo.Text,
                                     txthinManufacturingDate.Text, rdbtnDateType.SelectedItem.Value, txthinDateType.Text);
                    if (!retVal)
                    {
                        //lblStatusMsg.Text = pstrmsg;

                    }
                    else if (retVal)
                    {
                        lstrMessage = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        int iResult = sendEmail(ldtContainersId);
                        if (iResult > 0)
                            MessageBox.Show(lstrMessage);
                        else if (iResult == 0)
                            MessageBox.Show("No email Id configured to send email." + lstrMessage);
                        else
                            MessageBox.Show("Error sending email." + lstrMessage);
                        Response.Redirect("DrugMasterList.aspx?PageSelected=DrugMasterList", false);
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strClientID, Ex);
            }
        }
        private int sendEmail(DataTable dtContainer)
        {
            try
            {
                DBDSM objDSM = new DBDSM();
                string strMailContent = string.Empty;
                StringBuilder sbMailContent = new StringBuilder();
                string lstrEmailID = txtDepotEmail.InnerText;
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
                    // sbMailContent.Append("<tr><td class='stl2'><p><span>7. </span></p></td><td class='stl1'><p><span>{15}</span></p></td><td><p><b><span>{16}</span></b></p></td></tr>");
                    sbMailContent.Append("<tr><td class='stl2'><p><span>7. </span></p></td><td class='stl1'><p><span>{17}</span></p></td><td><div style='white-space: normal; word-break: break-all; word-wrap: break-word;'>");
                    sbMailContent.Append("<b><span>{18}</span></b></div></td></tr></table><p><span>&nbsp;</span></p><p><span>{19}</span></p><p><span>{20}</span></p></div></body></html>");
                    string[] strarrMailContent = new string[27];
                    strarrMailContent[0] = "Drug Master Notification";
                    //strarrMailContent[1] = "Dear " + txtDepotName.Text + ", ";
                    strarrMailContent[1] = "Dear Team, ";
                    strarrMailContent[2] = "This is to inform you that, Drugs has been Created with the below particulars: ";
                    strarrMailContent[3] = lblProjectNo.Text;
                    strarrMailContent[4] = txtProjectNo.Text;
                    strarrMailContent[5] = lblmnfctBtchNo.Text;
                    strarrMailContent[6] = txtmnfctBtchNo.Text;
                    strarrMailContent[7] = lblManufacturingDate.Text;
                    strarrMailContent[8] = Convert.ToDateTime(txthinManufacturingDate.Text).ToString("MMM-yyyy");
                    if (rdbtnDateType.SelectedItem.Value == "0")
                        strarrMailContent[9] = "Expiry Date ";
                    else if (rdbtnDateType.SelectedItem.Value == "1")
                        strarrMailContent[9] = "Re-Test Date ";
                    strarrMailContent[10] = Convert.ToDateTime(txthinDateType.Text).ToString("MMM-yyyy");
                    strarrMailContent[11] = lblRecDate.Text;
                    strarrMailContent[12] = txtRecDate.Text;
                    strarrMailContent[13] = lbltotalContainers.Text;
                    strarrMailContent[14] = txttotalContainers.Text;
                    strarrMailContent[17] = ViewState["lblBottleDetails"].ToString();
                    strarrMailContent[18] = string.Join(",", dtContainer.AsEnumerable().Select(r => r["CONTAINERNUM"]));
                    strarrMailContent[19] = "Best regards, ";
                    strarrMailContent[20] = "IP Management Team";
                    strMailContent = sbMailContent.ToString();
                    for (int i = 0; i < strarrMailContent.Length; i++)
                    {
                        strMailContent = strMailContent.Replace("{" + i + "}", strarrMailContent[i]);
                    }
                    if (lstrEmailID != string.Empty)
                    {
                        SMTPNotify objSMTPNotify = new SMTPNotify();
                        objSMTPNotify.SendSMTPNotify(lstrEmailID, strMailContent, "Drug Master Notification");
                    }
                }
                else
                {
                    return 0;
                }
                return 1;
            }
            catch (Exception)
            {
                return -1;
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("DrugMasterList.aspx?PageSelected=DrugMasterList");
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
          Function Name : GetDrugMasterInfo
          Description : This method is used to get Drug Master information
          Author : Venkatesan k
          Arguments : N/A
          Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void GetDrugMasterInfo(int intDrugID)
        {
            DataSet dtblDSMMaster = null;
             DBDSM objDSM = new DBDSM();
            try
            {
                dtblDSMMaster = objDSM.GetDrugMasterInfo(strTrialName, intDrugID);
                if (dtblDSMMaster != null && dtblDSMMaster.Tables.Count > 0)
                {
                    if (dtblDSMMaster.Tables[0] != null && dtblDSMMaster.Tables[0].Rows.Count > 0)
                    {
                        txtProjectNo.Text = dtblDSMMaster.Tables[0].Rows[0]["PROJECT"].ToString().Trim();
                if (txtProjectNo.Text.Trim() == string.Empty)
                    txtProjectNo.Text = strTrialName;
                        //txtProjectNo.Text = txtProjectNo.Text.Replace('_', '-');
                        txtDrug.Text = dtblDSMMaster.Tables[0].Rows[0]["DRUGNAME"].ToString().Trim();
                        txtStrength.Text = dtblDSMMaster.Tables[0].Rows[0]["STRENGTH"].ToString().Trim();
                        txtManufacturer.Text = dtblDSMMaster.Tables[0].Rows[0]["MANUFACTURER"].ToString().Trim();
                        TxtSponsor.Text = dtblDSMMaster.Tables[0].Rows[0]["SPONSOR"].ToString().Trim();
                        txtprovided.Text = dtblDSMMaster.Tables[0].Rows[0]["PROVIDEDIN"].ToString().Trim();
                        txtDepotName.Text = dtblDSMMaster.Tables[0].Rows[0]["DEPOTNAME"].ToString().Trim();
                        TxtDepotLocation.Text = dtblDSMMaster.Tables[0].Rows[0]["DEPOTLOCATION"].ToString().Trim();
                        txtDepotEmail.InnerText = dtblDSMMaster.Tables[0].Rows[0]["DEPOTEMAIL"].ToString().Trim();
                        txtmnfctBtchNo.Text = dtblDSMMaster.Tables[0].Rows[0]["MANUFACBATCHNO"].ToString().Trim();
                        txthinManufacturingDate.Text = dtblDSMMaster.Tables[0].Rows[0]["MANUFACTURINGDATE"] != DBNull.Value ?
                            Convert.ToDateTime(dtblDSMMaster.Tables[0].Rows[0]["MANUFACTURINGDATE"]).ToString("yyyy-MM-dd").Trim() : "";
                        if (txthinManufacturingDate.Text.Equals("1900-01-01"))
                            txthinManufacturingDate.Text = "";

                        if (!string.IsNullOrEmpty(txthinManufacturingDate.Text))
                        {
                            txtManufacturingDate.Text = Convert.ToDateTime(txthinManufacturingDate.Text).ToString("MMM-yyyy");
                        }

                        if (dtblDSMMaster.Tables[0].Rows[0]["DATETYPE"].ToString().ToUpper() == "0")
                        {
                            txthinDateType.Text = dtblDSMMaster.Tables[0].Rows[0]["EXPIRYDATE"] != DBNull.Value ?
                                Convert.ToDateTime(dtblDSMMaster.Tables[0].Rows[0]["EXPIRYDATE"]).ToString("yyyy-MM-dd").Trim() : "";
                            rdbtnDateType.SelectedIndex = 0;
                        }
                        else if (dtblDSMMaster.Tables[0].Rows[0]["DATETYPE"].ToString().ToUpper() == "1")
                        {
                            txthinDateType.Text = dtblDSMMaster.Tables[0].Rows[0]["RETESTDATE"] != DBNull.Value ?
                                Convert.ToDateTime(dtblDSMMaster.Tables[0].Rows[0]["RETESTDATE"]).ToString("yyyy-MM-dd").Trim() : "";
                            rdbtnDateType.SelectedIndex = 1;
                        }
                        if (txthinDateType.Text.Equals("1900-01-01"))
                            txthinDateType.Text = "";

                        if (!string.IsNullOrEmpty(txthinDateType.Text))
                        {
                            txtDateType.Text = Convert.ToDateTime(txthinDateType.Text).ToString("MMM-yyyy");
                        }

                        if (dtblDSMMaster.Tables[0].Rows[0]["CONFIRMATIONREQUIRED"].ToString().ToUpper() == "YES")
                    rblverification.SelectedIndex = 0;
                else
                    rblverification.SelectedIndex = 1;

                        if (dtblDSMMaster.Tables[0].Rows[0]["DISPATCHREADY"].ToString().ToUpper() == "YES")
                            rblreadyfordispatch.SelectedIndex = 0;
                        else
                            rblreadyfordispatch.SelectedIndex = 1;

                        //Txtreadyfordispatch.Text = dtblDSMMaster.Tables[0].Rows[0]["DISPATCHREADY"].ToString().Trim();
                        txttotalContainers.Text = dtblDSMMaster.Tables[0].Rows[0]["TOTALNOOFCONTAINERS"].ToString().Trim();
                        txtunitsincontainer.Text = dtblDSMMaster.Tables[0].Rows[0]["UNITSINCONTAINERS"].ToString().Trim();

                        txtRecDate.Text = dtblDSMMaster.Tables[0].Rows[0]["RECEIPTDATE"] != DBNull.Value ?
                            Convert.ToDateTime(dtblDSMMaster.Tables[0].Rows[0]["RECEIPTDATE"].ToString().Trim()).ToString("yyyy-MM-dd") : "";
                        if (txtRecDate.Text.Equals("1900-01-01"))
                            txtRecDate.Text = "";
                    }
                    if (dtblDSMMaster.Tables[0] != null && dtblDSMMaster.Tables[1].Rows.Count > 0)
                    {
                        ViewState["CONTAINERTABLE"] = dtblDSMMaster.Tables[1];
                        dbgContainers.DataSource = dtblDSMMaster.Tables[1];
                        dbgContainers.DataBind();
                        hdnRowCount.Value = dbgContainers.Rows.Count.ToString();
                        hinhValidRecordsCount.Value = hdnRowCount.Value;
                        hdngridviewRowCount.Value = dbgContainers.Rows.Count.ToString();
                    }
                    else
                    {
                        SetInitialRow();
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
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
                    if (!string.IsNullOrEmpty(txtContainerNum.Text))
                        txtContainerNum.Enabled = false;
                    hinhDSMDRUGCONTAINERID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DSMDRUGCONTAINERID"));
                    if (ViewState["IPManagement"] != null && Convert.ToString(ViewState["IPManagement"]) != string.Empty)
                    {
                        if (Convert.ToString(ViewState["IPManagement"]).Equals("CLINNEX"))
                        {
                            txtContainerNum.Attributes.Add("onkeypress", "javascript:return onlyNos(event,this);");
                            txtContainerNum.MaxLength = 4;
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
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
                hdngridviewRowCount.Value = dbgContainers.Rows.Count.ToString();
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}