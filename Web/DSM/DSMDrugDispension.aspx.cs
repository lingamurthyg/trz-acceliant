
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DSM
File Name : DSMSubContainers.aspx.cs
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


namespace Acceliant.DSM
{
    public partial class DrugDispension : System.Web.UI.Page
    {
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
                    GetDrugDispensionDetails(strCRFObjectID, strVisitId, strSiteID);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        protected void GetDrugDispensionDetails(string strCRFObjectID, string strVisitId, string strSiteID)
        {

            lblStatusMsg.Text = "";
            DBDSM objDSM = new DBDSM();
            DataSet dsDrugDispense = new DataSet();


            dsDrugDispense = objDSM.GetDrugDispensionDetails(strTrialName, strCRFObjectID, Convert.ToInt32(strVisitId), strLoginID, ref iDSMDrugAllocationID);
            if (dsDrugDispense != null && dsDrugDispense.Tables.Count > 0)
            {
                if (dsDrugDispense.Tables["DrugAllocPrev"] != null && dsDrugDispense.Tables["DrugAllocPrev"].Rows.Count > 0)
                {
                    txtContNumsAllct.Text = dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERSALLOCATED"] == DBNull.Value ? string.Empty : dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERSALLOCATED"].ToString().Trim(',');
                    hinhContIdsAllct.Value = dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERIDSALLOCATED"] == DBNull.Value ? string.Empty : dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERIDSALLOCATED"].ToString().Trim(',');
                    txtContNumsDispend.Text = dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERSDISPENSED"] == DBNull.Value ? string.Empty : dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERSDISPENSED"].ToString().Trim(',');
                    hinhContIdsDispd.Value = dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERIDSDISPENSED"] == DBNull.Value ? string.Empty : dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CONTAINERIDSDISPENSED"].ToString().Trim(',');
                    txtCapsulesRemaining.Text = dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CAPSULESREMAINING"] == DBNull.Value ? string.Empty : dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CAPSULESREMAINING"].ToString();
                    txtCapsulesGiven.Text = dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CAPSULESGIVEN"] == DBNull.Value ? string.Empty : dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CAPSULESGIVEN"].ToString();
                    txtCapsulesNeeded.Text = dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CAPSULESNEEDED"] == DBNull.Value ? string.Empty : dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["CAPSULESNEEDED"].ToString();
                    if (dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["ASSGCONTDISPENSED"] == DBNull.Value)
                        rblAsgnContDispensed.Items[0].Selected = true;
                    else if (Convert.ToBoolean(dsDrugDispense.Tables["DrugAllocPrev"].Rows[0]["ASSGCONTDISPENSED"]).Equals(true))
                    {
                        rblAsgnContDispensed.Items[0].Selected = true; rblAsgnContDispensed.Items[1].Selected = false;
                        hinhContIdsDispd.Value = hinhContIdsAllct.Value;
                        txtContNumsDispend.Text = txtContNumsAllct.Text;
                    }
                    else
                    {
                        rblAsgnContDispensed.Items[0].Selected = false; rblAsgnContDispensed.Items[1].Selected = true;
                    }

                    if (dsDrugDispense.Tables["DrugAllocCont"] != null && dsDrugDispense.Tables["DrugAllocCont"].Rows.Count > 0)
                    {
                        dbgContainersList.DataSource = dsDrugDispense.Tables["DrugAllocCont"];
                        dbgContainersList.DataBind();
                    }
                    else
                    {
                        dbgContainersList.DataSource = null;
                        dbgContainersList.DataBind();
                    }
                }
                else
                {
                    ViewState["CONTAINERIDSALLOCATED"] = "";
                    ClearControls();
                    lblStatusMsg.Text = "No Data available to Show!";
                    cmdCreate.Visible = false;
                }
            }
            else
            {
                ViewState["CONTAINERIDSALLOCATED"] = "";
                ClearControls();
                lblStatusMsg.Text = "No Data available to Show!";
                cmdCreate.Visible = false;
            }

        }
        private void ClearControls()
        {
            // txtVisitName.Text = string.Empty;
            txtContNumsAllct.Text = string.Empty;
            txtContNumsDispend.Text = string.Empty;
            rblAsgnContDispensed.Items[0].Selected = true;
            lblStatusMsg.Text = string.Empty;
            dbgContainersList.DataSource = null;
            dbgContainersList.DataBind();
        }
        private void Initialize()
        {
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);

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
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] lstrarrResourceId = {   "RES_LBL_DSMSUBJECTCONTDISPDET",
                                                 "RES_LBL_REQFIELDSMARKEDWITHASTERIK",
                                                 "RES_LBL_DSMCONTDISPDETAILS",
                                                 "RES_BTN_SUBJECTID",
                                                 "RES_LBL_VISITNAME",
                                                 "RES_LBL_DSMCONTNOALLOCT",
                                                 "RES_LBL_DSMUNALLCONTNODISP",
                                                 "RES_LBL_DSMCONTASSGNDISP",
                                                 "RES_LBL_RADIOYES",
                                                 "RES_LBL_RADIONO",
                                                 "RES_LBL_SAVE",
                                                 "RES_LBL_CANCEL"
                                             };
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    lblHeading.Text = "Drug Compliance"; //dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMandatory.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblSubContainerDetails.Text = "Compliance Details";// dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblSubject.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblVisitName.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblContNumsAllct.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblContNumsDispend.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    lblAsgnContDispensed.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    rblAsgnContDispensed.Items[0].Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    rblAsgnContDispensed.Items[1].Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    cmdCreate.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    lblCapsulesNeeded.Text = "Capsules Needed";
                    lblCapsulesGiven.Text = "Capsules Given";
                    lblCapsulesRemaining.Text = "Capsules Remaining";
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

            DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId);
            DataTable dtContainers = new DataTable();
            dtContainers.Columns.Add(new DataColumn("CONTAINERID", typeof(string)));
            dtContainers.Columns.Add(new DataColumn("CONTAINERNUM", typeof(string)));
            dtContainers.Columns.Add(new DataColumn("STATUS", typeof(string)));
            dtContainers.Columns.Add(new DataColumn("REMAININGCAP", typeof(string)));

            if (ValidateControls())
            {
                 DBDSM objDSM = new DBDSM();
                string strContainersNo = string.Empty;
                string strContainersID = string.Empty;
                string strStatus = string.Empty;
                string strRemaining = string.Empty;
                int iCapsulesRemaining = 0;
                foreach (GridViewRow row in dbgContainersList.Rows)
                {
                    strContainersID = ((HiddenField)row.Cells[1].FindControl("hdnContainerID")).Value;
                    strContainersNo = ((Label)row.Cells[1].FindControl("lblContainerNum")).Text;
                    strStatus = ((DropDownList)row.Cells[2].FindControl("ddlContainerStatus")).SelectedItem.Value;
                    TextBox txtRemaining = ((TextBox)row.Cells[3].FindControl("txtRemainingCapsule"));
                    strRemaining = txtRemaining.Text;
                    dtContainers.Rows.Add();
                    dtContainers.Rows[row.RowIndex]["CONTAINERID"] = strContainersID;
                    dtContainers.Rows[row.RowIndex]["CONTAINERNUM"] = strContainersNo;
                    dtContainers.Rows[row.RowIndex]["STATUS"] = strStatus;
                    dtContainers.Rows[row.RowIndex]["REMAININGCAP"] = strRemaining;
                    if (!string.IsNullOrEmpty(strRemaining))
                        iCapsulesRemaining = iCapsulesRemaining + Convert.ToInt32(strRemaining);
                    if (strStatus.Equals("DISPENSED"))
                        txtRemaining.Attributes.Remove("readonly");
                    else
                        txtRemaining.Attributes.Add("readonly", "readonly");
                }

                lblnRetVal = objDSM.SaveDrugDispension(strTrialName, strCRFObjectID, strVisitId, iCapsulesRemaining, dtContainers, strLoginID);

                if (lblnRetVal)
                    lstrMessage = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                else
                    lstrMessage = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();                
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
        //    int iPreviousVisitId = 0; int iCurrentVisitOrder = 0; string strCurrentVisitName = string.Empty;
        //    lblStatusMsg.Text = "";
        //    CoreLibrary.DSM objDSM = new CoreLibrary.DSM();
        //    if (ddlSubject.SelectedIndex > 0)
        //    {

        //        DataTable dtPreviousVisit = objDSM.GetPreviousVisitDetails(strTrialName, ddlSubject.SelectedItem.Value);
        //        if (dtPreviousVisit != null && dtPreviousVisit.Rows.Count > 0)
        //        {
        //            iPreviousVisitId = Convert.ToInt32(dtPreviousVisit.Rows[0]["VISITID"]);

        //            ViewState["strVisitId"] = iPreviousVisitId.ToString();
        //            iCurrentVisitOrder = Convert.ToInt32(dtPreviousVisit.Rows[0]["VISITORDER"]);
        //            strCurrentVisitName = dtPreviousVisit.Rows[0]["VISITNAME"].ToString();
        //            txtVisitName.Text = strCurrentVisitName;
        //        }
        //        if (iPreviousVisitId > 0)
        //        {
        //            DataTable dtSiteDetails = objDSM.GetSubjectSiteDetails(strTrialName, ddlSubject.SelectedItem.Value);
        //            if (dtSiteDetails != null && dtSiteDetails.Rows.Count > 0)
        //                ViewState["strSiteID"] = dtSiteDetails.Rows[0][1].ToString();
        //            GetDrugDispensionDetails(ddlSubject.SelectedItem.Value, iPreviousVisitId.ToString(), Convert.ToString(ViewState["strSiteID"]));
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
        protected void dbgContainersList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderSNum = (Label)e.Row.Cells[0].FindControl("lblHeaderSNum");
                    lblHeaderSNum.Text = "SNo";
                    Label lblHeaderContainerNum = (Label)e.Row.Cells[1].FindControl("lblHeaderContainerNum");
                    lblHeaderContainerNum.Text = "Container IDs";
                    Label lblHeaderContainerStatus = (Label)e.Row.Cells[2].FindControl("lblHeaderContainerStatus");
                    lblHeaderContainerStatus.Text = "Status";
                    Label lblHeaderRemainingCapsule = (Label)e.Row.Cells[3].FindControl("lblHeaderRemainingCapsule");
                    lblHeaderRemainingCapsule.Text = "Remaining";
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSNum = (Label)e.Row.Cells[0].FindControl("lblSNum");
                    lblSNum.Text = (e.Row.RowIndex + 1).ToString();
                    Label lblContainerNum = (Label)e.Row.Cells[1].FindControl("lblContainerNum");
                    HiddenField hdnContainerID = (HiddenField)e.Row.Cells[1].FindControl("hdnContainerID");
                    lblContainerNum.Text = DataBinder.Eval(e.Row.DataItem, "CONTAINERIDNO").ToString();
                    hdnContainerID.Value = DataBinder.Eval(e.Row.DataItem, "DSMDRUGCONTAINERID").ToString();
                    DropDownList ddlContainerStatus = (DropDownList)e.Row.Cells[2].FindControl("ddlContainerStatus");

                    string ddlStr = DataBinder.Eval(e.Row.DataItem, "STATUS").ToString();
                    ddlContainerStatus.SelectedValue = ddlStr;

                    TextBox txtRemainingCapsule = (TextBox)e.Row.Cells[3].FindControl("txtRemainingCapsule");
                    object objRemainingCapsule = DataBinder.Eval(e.Row.DataItem, "REMAININGCAP");
                    if (objRemainingCapsule != null && objRemainingCapsule.ToString().Length > 0)
                        txtRemainingCapsule.Text = objRemainingCapsule.ToString();
                    else
                        txtRemainingCapsule.Text = "";
                    ddlContainerStatus.Attributes.Add("OnChange", "javascript:return CalculateRemaining('" + ddlContainerStatus.ClientID + "','" + txtRemainingCapsule.ClientID + "','" + txtRemainingCapsule.Text + "')");

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException("", ex);
            }
        }


    }
}