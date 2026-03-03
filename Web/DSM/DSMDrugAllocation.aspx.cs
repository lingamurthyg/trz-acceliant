
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : DrugAllocation.aspx.cs
Type : DSM Interface 
Description : This page is used to create/update the Drug Allocation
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


namespace Acceliant.DSM
{
    public partial class DrugAllocation : System.Web.UI.Page
    {

        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 25;
        int intCurrentPage = 1;
        int intChecked = 0;
        int intTotalRecords = 0;

        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strCRFObjectID = string.Empty;
        string strVisitId = string.Empty;
        string strSiteID = string.Empty;
        string strMode = string.Empty;
        static int iDSMDrugAllocationID;
        public int iCapsulesPerContainer = 0;
        public string strColor = string.Empty;
        public string strFromPage = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    //ViewState["strSiteID"] = string.Empty;
                    //ViewState["strVisitId"] = string.Empty;
                    Localization();
                    //if (ddlSubject.Items.Count < 1)
                    //    GetSubjects();
                    ClearControls();
                    ShowDrugAllocationDetails(strCRFObjectID, strVisitId, strSiteID);

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        private void ClearControls()
        {
            // txtVisitName.Text = string.Empty;
            //   txtContNumsAllctPV.Text = string.Empty;
            //   txtCapsulesGivenPV.Text = string.Empty;
            txtCapsulesRemainingPV.Text = string.Empty;
            txtCapsulesNeededCV.Text = string.Empty;
            txtTtlContNoAllctCV.Text = string.Empty;
            txtContNumsAllctCV.Text = string.Empty;
            lblStatusMsg.Text = string.Empty;
            txtCapsulesGivenCV.Text = string.Empty;

            txtUnAllContNumsDispd.Text = string.Empty;
            rblAsgnContDispensed.Items[0].Selected = true;
            divUnAllContNumsDispensed.Style.Add("display", "none");
            hinhContainerNums.Value = string.Empty;
            hinhContainerIds.Value = string.Empty;

            txtDispenseRemarks.Text = string.Empty;
            rblPartialDispense.Items[0].Selected = true;
            txtPartialRemarks.Text = string.Empty;
        }
        private void Initialize()
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                intRecPerPage = 5;
                DelMethodWithParam delParam = new DelMethodWithParam(GetContainerList);
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Request.QueryString["CRFOBJECTID"] != null)
                    strCRFObjectID = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VISITID"] != null)
                    strVisitId = Request.QueryString["VISITID"].ToString();
                if (Request.QueryString["SITEID"] != null)
                    strSiteID = Request.QueryString["SITEID"].ToString();
                if (Request.QueryString["SUBJECTID"] != null)
                    txtSubject.Text = Request.QueryString["SUBJECTID"].ToString();
                if (Request.QueryString["VISITNAME"] != null)
                    txtVisitName.Text = Request.QueryString["VISITNAME"].ToString();

                rblAsgnContDispensed.Attributes.Add("OnChange", "javascript:return ShowUnAllocatedContainers()");
                // btnAddContainer.Attributes.Add("onclick", "javascript:return openPopUpWindow('" + hinhDrugAllocateID.ClientID + "','" + hinhSelectContNums.ClientID + "','" + hinhSelectContIDs.ClientID + "','" + txtUnAllContNumsDispd.ClientID + "');");
                //cmdOK.Attributes.Add("onclick", "javascript:return fnOK('" + strCTRLID + "');");
                cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd();");
                // cmdClose.Attributes.Add("onclick", "javascript:return fnClose();");
                if ((GetCreateDrugAllocatePermission()).Equals("1"))
                    cmdCreate.Visible = true;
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
                string[] lstrarrResourceId = new string[22];
                lstrarrResourceId[0] = "RES_LBL_DSMSUBJECTCONTALLODET";
                lstrarrResourceId[1] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                lstrarrResourceId[2] = "RES_LBL_DSMCONTALLCTDETAILS";
                lstrarrResourceId[3] = "RES_CRFTRCKPGDTLS_SUBID";
                lstrarrResourceId[4] = "RES_LBL_VISITNAME";
                lstrarrResourceId[5] = "RES_LBL_DSMCONTNUMSALLTPV";
                lstrarrResourceId[6] = "RES_LBL_DSMCAPSULESPVGIVEN";
                lstrarrResourceId[7] = "RES_LBL_DSMCAPSULESREMAINPV";
                lstrarrResourceId[8] = "RES_LBL_DSMCAPSULESNEEDEDCV";
                lstrarrResourceId[9] = "RES_LBL_DSMCONTNOSALLTCV";
                lstrarrResourceId[10] = "RES_LBL_DSMCONTNUMSALLTCV";
                lstrarrResourceId[11] = "RES_LBL_SAVE";
                lstrarrResourceId[12] = "RES_LBL_CANCEL";
                lstrarrResourceId[13] = "RES_LBL_DSMCAPSULESGIVENCV";
                lstrarrResourceId[14] = "RES_MSG_POSINT";
                lstrarrResourceId[15] = "RES_LBL_DSMUNALLCONTNODISP";
                lstrarrResourceId[16] = "RES_LBL_DSMCONTASSGNDISP";
                lstrarrResourceId[17] = "RES_LBL_RADIOYES";
                lstrarrResourceId[18] = "RES_LBL_RADIONO";
                lstrarrResourceId[19] = "RES_LBL_DSMCONTDISPREMARKS";
                lstrarrResourceId[20] = "RES_LBL_DSMCONTDISPPARTIAL";
                lstrarrResourceId[21] = "RES_LBL_DSMCONTDISPPARTIALREMARKS";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    lblHeading.Text = "Drug Allocation";// dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMandatory.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblSubContainerDetails.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblSubject.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblVisitName.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    // lblContNumsAllctPV.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    // lblCapsulesGivenPV.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    lblCapsulesRemainingPV.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lblCapsulesNeededCV.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblTtlContNoAllctCV.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    lblContNumsAllctCV.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    cmdCreate.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    lblCapsulesGivenCV.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    hinhposint.Value = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();

                    lblUnAllContNumsDispd.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    lblAsgnContDispensed.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    rblAsgnContDispensed.Items[0].Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    rblAsgnContDispensed.Items[1].Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    lblDispenseRemarks.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    lblPartialDispense.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                    lblPartialRemarks.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        private void GetSubjects()
        {
            //DataTable dtblSubjects = null;
            //dtblSubjects = new DataTable();
            //CoreLibrary.DSM objDSM = new CoreLibrary.DSM();
            //dtblSubjects = objDSM.GetSubjectsForDSM(strTrialName);
            //ddlSubject.DataSource = dtblSubjects;
            //ddlSubject.DataTextField = "SUBJECTID";
            //ddlSubject.DataValueField = "CRFOBJECTID";
            //ddlSubject.DataBind();
            //ddlSubject.Items.Insert(0, new ListItem("Select Subject", "", true));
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
            //strVisitId = Convert.ToString(ViewState["strVisitId"]);
            // strCRFObjectID = ddlSubject.SelectedItem.Value;
            DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId);
            if (ValidateControls())
            {

                 DBDSM objDSM = new DBDSM();

                int iCapsulesRemainingCV, iCapsulesGivenCV, iCapsulesNeededCV;
                iCapsulesRemainingCV = iCapsulesGivenCV = iCapsulesNeededCV = 0;

                iCapsulesGivenCV = Convert.ToInt32(txtCapsulesGivenCV.Text);
                iCapsulesNeededCV = Convert.ToInt32(txtCapsulesNeededCV.Text);
                if (iCapsulesGivenCV > iCapsulesNeededCV)
                    iCapsulesRemainingCV = iCapsulesGivenCV - iCapsulesNeededCV;


                string strContainersDispensed = string.Empty;
                int iNoContainersDispensed = 0;
                int iAssgContanDispensed = 1; int iPartialDispense = 0;
                if (rblAsgnContDispensed.Items[0].Selected)
                    iAssgContanDispensed = 1;
                else
                    iAssgContanDispensed = 0;

                if (rblPartialDispense.Items[0].Selected)
                    iPartialDispense = 0;
                else
                    iPartialDispense = 1;
                if (iAssgContanDispensed.Equals(0))
                {
                    strContainersDispensed = hinhContainerIds.Value.Trim(',');
                    iNoContainersDispensed = strContainersDispensed.Split(',').Length;
                }
                int iCapsulesPerContainer = ViewState["CapsulesPerContainer"] == null ? 0 : Convert.ToInt32(ViewState["CapsulesPerContainer"]);
                if (!string.IsNullOrEmpty(hinhDrugAllocateID.Value))
                    iDSMDrugAllocationID = Convert.ToInt32(hinhDrugAllocateID.Value);
                if (iDSMDrugAllocationID > 0)
                {
                    lblnRetVal = objDSM.UpdateDrugAllocation(strTrialName, iDSMDrugAllocationID, iCapsulesNeededCV, iCapsulesGivenCV, iCapsulesRemainingCV, hinhContIdsAllct.Value, txtTtlContNoAllctCV.Text,
                         iAssgContanDispensed, strContainersDispensed, iNoContainersDispensed, txtDispenseRemarks.Text, iPartialDispense, txtPartialRemarks.Text, strLoginID);
                }
                else
                {
                    lblnRetVal = objDSM.SaveDrugAllocation(strTrialName, strCRFObjectID, strVisitId, iCapsulesNeededCV, iCapsulesGivenCV, iCapsulesRemainingCV, hinhContIdsAllct.Value, txtTtlContNoAllctCV.Text,
                          iAssgContanDispensed, strContainersDispensed, iNoContainersDispensed, txtDispenseRemarks.Text, iPartialDispense, txtPartialRemarks.Text, strLoginID, iCapsulesPerContainer);
                }
                if (lblnRetVal)
                    lstrMessage = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                else
                    lstrMessage = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ShowDrugAllocationDetails(strCRFObjectID, strVisitId, strSiteID);
                // Response.Redirect("DrugDispatchList.aspx?PageSelected=DrugDispatchList", false);
            }
            else
            {
                lstrMessage = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
            }

        }

        private bool ValidateControls()
        {
            return true;
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("../DSM/DSMDrugAllocationList.aspx?PageSelected=DrugAllocationList", false);
        }

        //protected void ddlSubject_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    int iCurrentVisitId = 0; int iCurrentVisitOrder = 0; string strCurrentVisitName = string.Empty;
        //    lblStatusMsg.Text = "";
        //    CoreLibrary.DSM objDSM = new CoreLibrary.DSM();
        //    if (ddlSubject.SelectedIndex > 0)
        //    {

        //        DataTable dtCurrentVisit = objDSM.GetCurrentVisitDetails(strTrialName, ddlSubject.SelectedItem.Value);
        //        if (dtCurrentVisit != null && dtCurrentVisit.Rows.Count > 0)
        //        {
        //            iCurrentVisitId = Convert.ToInt32(dtCurrentVisit.Rows[0]["VISITID"]);

        //            ViewState["strVisitId"] = iCurrentVisitId.ToString();
        //            iCurrentVisitOrder = Convert.ToInt32(dtCurrentVisit.Rows[0]["VISITORDER"]);
        //            strCurrentVisitName = dtCurrentVisit.Rows[0]["VISITNAME"].ToString();
        //            txtVisitName.Text = strCurrentVisitName;
        //        }
        //        if (iCurrentVisitId > 0)
        //        {
        //            DataTable dtSiteDetails = objDSM.GetSubjectSiteDetails(strTrialName, ddlSubject.SelectedItem.Value);
        //            if (dtSiteDetails != null && dtSiteDetails.Rows.Count > 0)
        //                ViewState["strSiteID"] = dtSiteDetails.Rows[0][1].ToString();
        //            ShowDrugAllocationDetails(ddlSubject.SelectedItem.Value, iCurrentVisitId.ToString(), Convert.ToString(ViewState["strSiteID"]));
        //        }
        //        else
        //        {
        //            ClearControls();
        //            lblStatusMsg.Text = "No Visit Data available to Show!";
        //        }
        //    }
        //    else
        //    {
        //        ClearControls();
        //        lblStatusMsg.Text = "Select Subject";
        //    }
        //}

        protected void ShowDrugAllocationDetails(string strCRFObjectID, string strVisitId, string strSiteID)
        {
            string strCurrentVisitName = string.Empty;
            lblStatusMsg.Text = "";
             DBDSM objDSM = new DBDSM();
            DataSet dsDrugAllocate = new DataSet();
            dsDrugAllocate = objDSM.GetDrugAllocationDetails(strTrialName, strCRFObjectID, Convert.ToInt32(strVisitId), strLoginID, ref iDSMDrugAllocationID);

            if (dsDrugAllocate != null && dsDrugAllocate.Tables.Count > 0)
            {

                if (dsDrugAllocate.Tables["DrugAllocCurrent"] != null && dsDrugAllocate.Tables["DrugAllocCurrent"].Rows.Count > 0)
                {
                    hinhDrugAllocateID.Value = iDSMDrugAllocationID.ToString();
                    txtCapsulesNeededCV.Text = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CAPSULESNEEDED"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CAPSULESNEEDED"].ToString();
                    txtTtlContNoAllctCV.Text = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["NOOFCONTAINERSALLOCATED"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["NOOFCONTAINERSALLOCATED"].ToString();
                    txtContNumsAllctCV.Text = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERSALLOCATED"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERSALLOCATED"].ToString().Trim(',');
                    hinhContIdsAllct.Value = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERIDSALLOCATED"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERIDSALLOCATED"].ToString().Trim(',');
                    txtCapsulesGivenCV.Text = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CAPSULESGIVEN"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CAPSULESGIVEN"].ToString();
                    ViewState["CapsulesPerContainer"] = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CAPSULESPERCONTAINER"] == DBNull.Value ? 25 : Convert.ToInt32(dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CAPSULESPERCONTAINER"]);

                    if (dsDrugAllocate.Tables["DrugAllocPrev"] != null && dsDrugAllocate.Tables["DrugAllocPrev"].Rows.Count > 0)
                    {
                        txtCapsulesRemainingPV.Text = dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESREMAINING"] == DBNull.Value ? "0" : dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESREMAINING"].ToString();

                    }
                    else
                        txtCapsulesRemainingPV.Text = "0";


                    if (dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["ASSGCONTDISPENSED"] == DBNull.Value)
                        rblAsgnContDispensed.Items[0].Selected = true;
                    else if (Convert.ToBoolean(dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["ASSGCONTDISPENSED"]).Equals(true))
                    {
                        rblAsgnContDispensed.Items[0].Selected = true; rblAsgnContDispensed.Items[1].Selected = false;
                    }
                    else
                    {
                        rblAsgnContDispensed.Items[0].Selected = false; rblAsgnContDispensed.Items[1].Selected = true;
                    }

                    if (rblAsgnContDispensed.Items[1].Selected)
                    {
                        divUnAllContNumsDispensed.Style.Add("display", "");

                        hinhContainerNums.Value = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERSDISPENSED"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERSDISPENSED"].ToString();
                        hinhContainerIds.Value = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERIDSDISPENSED"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["CONTAINERIDSDISPENSED"].ToString() + ",";

                        txtUnAllContNumsDispd.Text = hinhContainerNums.Value.Trim(',');
                    }
                    else
                    {
                        divUnAllContNumsDispensed.Style.Add("display", "none");
                        hinhContainerNums.Value = string.Empty;
                        hinhContainerIds.Value = string.Empty;
                        txtUnAllContNumsDispd.Text = "";
                    }
                    txtDispenseRemarks.Text = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["DISPENSEREMARKS"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["DISPENSEREMARKS"].ToString();
                    if (dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["ISPARTIALDISPENSE"] == DBNull.Value)
                        rblPartialDispense.Items[0].Selected = true;
                    else if (Convert.ToBoolean(dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["ISPARTIALDISPENSE"]).Equals(true))
                        rblPartialDispense.Items[1].Selected = true;
                    else
                        rblPartialDispense.Items[0].Selected = true;
                    txtPartialRemarks.Text = dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["PARTIALDISPENSEREMARKS"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocCurrent"].Rows[0]["PARTIALDISPENSEREMARKS"].ToString();
                }
                else if (dsDrugAllocate.Tables["DrugAllocPrev"] != null && dsDrugAllocate.Tables["DrugAllocPrev"].Rows.Count > 0)
                {
                    hinhDrugAllocateID.Value = "";
                    txtCapsulesNeededCV.Text = dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESNEEDED"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESNEEDED"].ToString();
                    txtCapsulesRemainingPV.Text = dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESREMAINING"] == DBNull.Value ? string.Empty : dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESREMAINING"].ToString();
                    ViewState["CapsulesPerContainer"] = dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESPERCONTAINER"] == DBNull.Value ? 25 : Convert.ToInt32(dsDrugAllocate.Tables["DrugAllocPrev"].Rows[0]["CAPSULESPERCONTAINER"]);

                    if (!string.IsNullOrEmpty(txtCapsulesNeededCV.Text))
                    {
                        int iCapsulesPerContainer = ViewState["CapsulesPerContainer"] == null ? 25 : Convert.ToInt32(ViewState["CapsulesPerContainer"]);
                        int iCapsulesRemaining = txtCapsulesRemainingPV.Text == string.Empty ? 0 : Convert.ToInt32(txtCapsulesRemainingPV.Text);
                        int iCapsulesPerVisit = Convert.ToInt32(txtCapsulesNeededCV.Text) - iCapsulesRemaining;
                        txtTtlContNoAllctCV.Text = Convert.ToInt16(Math.Ceiling(Convert.ToDecimal(iCapsulesPerVisit) / Convert.ToDecimal(iCapsulesPerContainer))).ToString();
                        if (!string.IsNullOrEmpty(txtCapsulesNeededCV.Text))
                        {
                            int iContAllctCV = txtTtlContNoAllctCV.Text == string.Empty ? 0 : Convert.ToInt32(txtTtlContNoAllctCV.Text);
                            txtTtlContNoAllctCV.Text = iContAllctCV.ToString();
                            AllocateConatiner();
                        }
                    }
                    hinhContainerNums.Value = string.Empty;
                    hinhContainerIds.Value = string.Empty;
                    txtUnAllContNumsDispd.Text = string.Empty; //txtUnAllContNumsDispd.Enabled = false;
                    rblAsgnContDispensed.Items[0].Selected = true; //rblAsgnContDispensed.Enabled = false;
                    txtDispenseRemarks.Text = string.Empty; //txtDispenseRemarks.Enabled = false;
                    rblPartialDispense.Items[0].Selected = true; //rblPartialDispense.Enabled = false;
                    txtPartialRemarks.Text = string.Empty; //txtPartialRemarks.Enabled = false;
                }
                hinhCapsulesPerContainer.Value = ViewState["CapsulesPerContainer"] == null ? "25" : Convert.ToString(ViewState["CapsulesPerContainer"]);
                GetContainerList(1);
            }
            else
            {
                hinhDrugAllocateID.Value = "";
                ViewState["CONTAINERIDSALLOCATED"] = "";
                ClearControls();
                lblStatusMsg.Text = "No Bottle Data available to Show!";
            }
        }

        private string GetCreateDrugAllocatePermission()
        {
            string strCreateDrugAllocate = "0";
            try
            {
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, Convert.ToString(Session["ClientID"]), "60108"))
                {
                    if (ldtblRole != null && ldtblRole.Rows.Count > 0)
                    {
                        strCreateDrugAllocate = ldtblRole.Rows[0]["PERMISSION"].ToString();

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return strCreateDrugAllocate;
        }

        protected void txtTtlContNoAllctCV_TextChanged(object sender, EventArgs e)
        {
            lblStatusMsg.Text = "";
            //if (ddlSubject.SelectedIndex > 0)
            //{
            //    lblStatusMsg.Text = "Select Subject";
            //}
            //else
            //{
            //    AllocateConatiner();
            //}

            if (txtSubject.Text.Length > 0)
            {
                AllocateConatiner();
            }
            else
            {
                lblStatusMsg.Text = "Select Subject";
            }
        }

        private void AllocateConatiner()
        {
            int iCapsulesPerContainer = ViewState["CapsulesPerContainer"] == null ? 0 : Convert.ToInt32(ViewState["CapsulesPerContainer"]);
            int iContAllctCV = txtTtlContNoAllctCV.Text == string.Empty ? 0 : Convert.ToInt32(txtTtlContNoAllctCV.Text);
            int iCapsulesRemainingPV = txtCapsulesRemainingPV.Text == string.Empty ? 0 : Convert.ToInt32(txtCapsulesRemainingPV.Text);

            lblStatusMsg.Text = "";
             DBDSM objDSM = new DBDSM();
            string strErrorMessage = string.Empty;
            string[] strContainersAllocated = objDSM.RandomizeContainers(strTrialName, strSiteID, iContAllctCV, ref strErrorMessage);

            if (string.IsNullOrEmpty(strErrorMessage))
            {
                hinhContIdsAllct.Value = strContainersAllocated[0];
                txtContNumsAllctCV.Text = strContainersAllocated[1];
                txtCapsulesGivenCV.Text = ((iContAllctCV * iCapsulesPerContainer) + iCapsulesRemainingPV).ToString();
            }
            else
            {
                hinhContIdsAllct.Value = "";
                txtCapsulesGivenCV.Text = txtTtlContNoAllctCV.Text = "0";
                txtContNumsAllctCV.Text = "";
                lblStatusMsg.Text = strErrorMessage;
            }
            //if (iContAllctCV > 0)
            //{
            //    int iCapsulesNeededCV = txtCapsulesNeededCV.Text == string.Empty ? 0 : Convert.ToInt32(txtCapsulesNeededCV.Text);
            //    int iCapsulesGivenCV = txtCapsulesGivenCV.Text == string.Empty ? 0 : Convert.ToInt32(txtCapsulesGivenCV.Text);
            //    if (iCapsulesNeededCV > iCapsulesGivenCV)
            //    {
            //        MessageBox.Show("Please check. Capsules given is less than capsules needed.");
            //    }
            //}
        }

        protected void CalculateCapsulesGiven(object sender, EventArgs e)
        {
            lblStatusMsg.Text = "";
            int iCapsulesPerContainer, iContAllctCV, iCapsulesRemainingPV, iCapsulesGivenCV = 0;
            iCapsulesPerContainer = ViewState["CapsulesPerContainer"] == null ? 0 : Convert.ToInt32(ViewState["CapsulesPerContainer"]);
            hinhCapsulesPerContainer.Value = iCapsulesPerContainer.ToString();
            iContAllctCV = txtTtlContNoAllctCV.Text == string.Empty ? 0 : Convert.ToInt32(txtTtlContNoAllctCV.Text);
            if (iContAllctCV > 0)
            {
                iCapsulesRemainingPV = txtCapsulesRemainingPV.Text == string.Empty ? 0 : Convert.ToInt32(txtCapsulesRemainingPV.Text);
                iCapsulesGivenCV = (iContAllctCV * iCapsulesPerContainer) + iCapsulesRemainingPV;
                int iCapsulesNeededCV = txtCapsulesNeededCV.Text == string.Empty ? 0 : Convert.ToInt32(txtCapsulesNeededCV.Text);
                txtCapsulesGivenCV.Text = iCapsulesGivenCV.ToString();
                if (iCapsulesGivenCV < iCapsulesNeededCV)
                {
                    lblStatusMsg.Text = "Please check. Capsules given is less than capsules needed.";
                }
            }
        }

        private void GetContainerList(int pIntCurrentPage)
        {
            DataTable dtblContainers = new DataTable();
             DBDSM objDSM = new DBDSM();
            string lstrAdditionalWhere = string.Empty;
            try
            {

                lstrAdditionalWhere = "";
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;

                dtblContainers = objDSM.GetAllocationContainerList(strSiteID, strTrialName, lstrAdditionalWhere, intStartNum, intEndNum, ref intTotalRecords, hinhDrugAllocateID.Value);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                ctlCustomPaging.intCurrentPage = intCurrentPage;
                if (intCurrentPage.Equals(1))
                    ctlCustomPaging.FillPagination();
                ViewState["intTotalRecords"] = intTotalRecords;
                hinhTotalRowCount.Value = intTotalRecords.ToString();
                dbgContainersList.EmptyDataText = "No Bottles available..";
                dbgContainersList.DataSource = dtblContainers;
                dbgContainersList.DataBind();


                //lblTitle.Text = lblSelectedContainers.Text + " : " + intTotalRecords;
                CheckBox chkHeader = (CheckBox)dbgContainersList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (dbgContainersList.Rows.Count == 0)
                    chkHeader.Checked = false;
                else if (dbgContainersList.Rows.Count == intChecked)
                    chkHeader.Checked = true;
                if (rblAsgnContDispensed.Items[1].Selected)
                {
                    divUnAllContNumsDispensed.Style.Add("display", "");
                    if (pIntCurrentPage > 0)
                    {
                        divtable.Style.Add("display", "");
                        txtUnAllContNumsDispd.Text = hinhContainerNums.Value.Trim(',');
                        cmdAdd.Text = "Close";
                    }
                }
                else
                {
                    divUnAllContNumsDispensed.Style.Add("display", "none");
                    divtable.Style.Add("display", "none");
                    txtUnAllContNumsDispd.Text = "";
                    cmdAdd.Text = "Add";
                }
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException("", ExSiteList);
            }
            finally
            {
                if (dtblContainers != null)
                    dtblContainers.Dispose();
            }
        }
        protected void dbgContainersPopupList_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            string lstrContainerIds = hinhContainerIds.Value.TrimEnd(',');
            string[] lstrarrContainerIds = lstrContainerIds.Split(',');
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderContainerNum = (Label)e.Row.Cells[1].FindControl("lblHeaderContainerNum");
                    lblHeaderContainerNum.Text = "Bottle No";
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
                    hinhContainerAllNums.Value = hinhContainerAllNums.Value + hinhContainerNum.Value + ",";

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
                AccLogHandler.LogPageException("", ExdbgSiteListRowDataBound);
            }
        }
    }
}