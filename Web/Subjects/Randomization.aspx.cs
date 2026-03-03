/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : Randimization.aspx.cs
Type : Trial Interface 
Description : This page is used to get randomized details
Author : Venkatesan.k 
Copyright : Trianz
Current Version : 0.00
Created on : 13-September-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author            ChangeDescription
 1.0      02-Feb-2018     PY                 Randamization Field Factor and DSM Changes
 1.1      19-Apr-2018     PY                 Randamization Criteria Changes
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;


namespace Acceliant.Subjects
{
    public partial class Randomization : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strSectionid = string.Empty;
        string strFieldid = string.Empty;
        string strsection = string.Empty;
        string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public string strCreateRandomization = string.Empty;
        public string strUpdateRandomization = string.Empty;
        protected void Page_Render(object sender, EventArgs e)
        {
            Page.ClientScript.RegisterForEventValidation(ddlSubGroupFactor.ClientID);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    GetCodeFieldList();
                    GetCount();
                    GetSectionList();
                }
                radContainerAlocation.Attributes.Add("OnChange", "javscript:return SetContainerAllocationGridColumn('" + radContainerAlocation.ClientID + "','" + dbgGridTreatment.ClientID + "');");
                ddlPermutationtype.Attributes.Add("OnChange", "javscript:return SetGridColumn('" + ddlPermutationtype.ClientID + "','" + dbgGridTreatment.ClientID + "');");
                ddlRandomMethod.Attributes.Add("OnChange", "javscript:return SetBlockChanges('" + ddlRandomMethod.ClientID + "','" + ddlPermutationtype.ClientID + "','" + dbgGridTreatment.ClientID + "');");
                ddlsubgrp.Attributes.Add("OnChange", "javscript:return SetSubGrp('" + ddlsubgrp.ClientID + "','" + txtComDepth.ClientID + "');");
                //   ClientScript.RegisterClientScriptBlock(this.GetType(), "OnLoad", "javascript:return SetContainerAllocationOnLoad('" + radContainerAlocation.ClientID + "','" + dbgGridTreatment.ClientID + "')");
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "SetContainerAllocationOnLoad('" + radContainerAlocation.ClientID + "','" + dbgGridTreatment.ClientID + "');", true);
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
        }

        private void GetCodeFieldList()
        {
            DataTable ldtblField = null;
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();

                ldtblField = objRandom.GetFieldListToRandomize(strTrialName);
                ddlFieldList.DataSource = ldtblField;
                ddlFieldList.DataValueField = "ID";
                ddlFieldList.DataTextField = "TEXT";
                ddlFieldList.DataBind();
                ddlFieldList.Items.Insert(0, new ListItem("", "0"));
                ddlFieldList.SelectedIndex = 0;
            }
            catch (Exception)
            {

            }
            finally
            {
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
                string[] lstrarrResourceId = new string[55];
                lstrarrResourceId[0] = "RES_LBL_CRRANDOMIZATION";
                lstrarrResourceId[1] = "RES_LBL_UPRANDOMIZATION";
                lstrarrResourceId[2] = "RES_LBL_SEEDRNDMNUMBER";
                lstrarrResourceId[3] = "RES_LBL_RNDMMETHOD";
                lstrarrResourceId[4] = "RES_LBL_PERMTYPE";
                lstrarrResourceId[5] = "RES_LBL_RNDMTRT";
                lstrarrResourceId[6] = "RES_LBL_TRTADDROW";
                lstrarrResourceId[7] = "RES_LBL_TRTREMOVEROW";
                lstrarrResourceId[8] = "RES_LBL_RNDMTOTALSUB";
                lstrarrResourceId[9] = "RES_LBL_RNDMIMBALANCE";
                lstrarrResourceId[10] = "RES_LBL_RNDMCODEPATTERN";
                lstrarrResourceId[11] = "RES_LBL_RNDMPREFIX";
                lstrarrResourceId[12] = "RES_LBL_RNDMSUFFUX";
                lstrarrResourceId[13] = "RES_LBL_RNDMBLKSIZE";
                lstrarrResourceId[14] = "RES_LBL_RNDMCHKSITE";
                lstrarrResourceId[15] = "RES_LBL_RNDMGENPLAN";
                lstrarrResourceId[16] = "RES_LBL_RNDMUPDATEPLAN";
                lstrarrResourceId[17] = "RES_MSG_TRTDTL";
                lstrarrResourceId[18] = "RES_MSG_TOTSUB";
                lstrarrResourceId[19] = "RES_MSG_SUBSITES";
                lstrarrResourceId[20] = "RES_MSG_SUBLESSTRT";
                lstrarrResourceId[21] = "RES_MSG_SUBSITEGRSUB";
                lstrarrResourceId[22] = "RES_MSG_POSINT";
                lstrarrResourceId[23] = "RES_LBL_GRTRTNAME";
                lstrarrResourceId[24] = "RES_LBL_GRTRTWEIGHTAGE";
                lstrarrResourceId[25] = "RES_LBL_GRSITENAME";
                lstrarrResourceId[26] = "RES_LBL_GRSITEID";
                lstrarrResourceId[27] = "RES_LBL_GRSUB";
                lstrarrResourceId[28] = "RES_MSG_PLNSAVED";
                lstrarrResourceId[29] = "RES_MSG_PLNUPDT";
                lstrarrResourceId[30] = "RES_MSG_BLKSIZE";
                lstrarrResourceId[31] = "RES_MSG_BLKMULTRT";
                lstrarrResourceId[32] = "RES_MSG_SUBMULBLK";
                lstrarrResourceId[33] = "RES_LBL_SECTION";
                lstrarrResourceId[34] = "RES_TRMLIST_SECID";
                lstrarrResourceId[35] = "RES_TRMLIST_FLDNM";
                lstrarrResourceId[36] = "RES_LBL_FLDID";
                lstrarrResourceId[37] = "RES_LBL_RPTCODENAME";
                lstrarrResourceId[38] = "RES_LBL_RPTCODEVALUE";
                lstrarrResourceId[39] = "RES_LBL_WGHPERCENTAGE";
                lstrarrResourceId[40] = "RES_MSG_SECFLDDETAILS";
                lstrarrResourceId[41] = "RES_MSG_COMDEPVALUE";
                lstrarrResourceId[42] = "RES_MSG_COMDEPWEIGHTAGE";
                lstrarrResourceId[43] = "RES_MSG_COMDEPGREATER";
                lstrarrResourceId[44] = "RES_LBL_SUBCNTLESS";
                lstrarrResourceId[45] = "RES_LBL_CAPSULEALLOCATION";
                lstrarrResourceId[46] = "RES_MSG_SUBFIELDS";
                lstrarrResourceId[47] = "RES_MSG_SUBLESSTRTFIELD";
                lstrarrResourceId[48] = "RES_MSG_SUBFIELDGRSUB";
                lstrarrResourceId[49] = "RES_MSG_SELECTFIELD";
                lstrarrResourceId[50] = "RES_LBL_VISIT";
                lstrarrResourceId[51] = "RES_LBL_SECTION";
                lstrarrResourceId[52] = "RES_LBL_FIELD";
                lstrarrResourceId[53] = "RES_LBL_RPTVALUE";
                lstrarrResourceId[54] = "RES_MSG_RANDOMCRITERIAERR";

                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    lblTitle.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdGenerate.Text = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    lblRandomNumber.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblRandomMethod.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblPermutationType.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblTreatement.Text = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    btnAdd.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    btnRemove.Text = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lblnoofsub.Text = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblimbalance.Text = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    lbltrCode.Text = ldtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    // lblPrefix.Text = ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    // lblsuffix.Text = ldtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    lblBlkSize.Text = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    //lblsite.Text = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    hinhEnterTrt.Value = ldtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    hinhEntTotSub.Value = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    hinhNoSubSites.Value = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    hinhSubSiteNo.Value = ldtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                    hinhSiteGreater.Value = ldtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                    hinhposint.Value = ldtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_GRTRTNAME"] = ldtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_GRTRTWEIGHTAGE"] = ldtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_GRSITENAME"] = ldtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_GRSITEID"] = ldtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_GRSUB"] = ldtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    ViewState["Plan Saved"] = ldtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                    ViewState["Plan Updated"] = ldtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                    ViewState["Create Plan"] = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    ViewState["Update Plan"] = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    ViewState["Create Plan Title"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    ViewState["Update Plan Title"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    hinhBlkSize.Value = ldtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                    hinhblkMulTrt.Value = ldtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                    hinhSubMulBlk.Value = ldtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_SECTION"] = ldtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                    ViewState["RES_TRMLIST_SECID"] = ldtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                    ViewState["RES_TRMLIST_FLDNM"] = ldtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_FLDID"] = ldtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_RPTCODENAME"] = ldtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_RPTCODEVALUE"] = ldtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_WGHPERCENTAGE"] = ldtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                    hinhSecFld.Value = ldtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                    hinhCombDepth.Value = ldtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                    hinhCombDepthWEightage.Value = ldtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                    hinhCombDepthGreater.Value = ldtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                    HinhSubCntLess.Value = ldtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                    lblContainerAlocation.Text = ldtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                    hinhNoSubField.Value = ldtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                    hinhSubFieldNo.Value = ldtblResources.Rows[47]["RESOURCEVALUE"].ToString();
                    hinhFieldGreater.Value = ldtblResources.Rows[48]["RESOURCEVALUE"].ToString();
                    hinhFieldSelect.Value = ldtblResources.Rows[49]["RESOURCEVALUE"].ToString();

                    lblcVisit.Text = ldtblResources.Rows[50]["RESOURCEVALUE"].ToString();
                    lblcSection.Text = ldtblResources.Rows[51]["RESOURCEVALUE"].ToString();
                    lblcField.Text = ldtblResources.Rows[52]["RESOURCEVALUE"].ToString();
                    lblcValue.Text = ldtblResources.Rows[53]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_RANDOMCRITERIAERR"] = ldtblResources.Rows[54]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException("", ExLocalization);
            }
            finally
            {
                objGlobalization = null;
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
            int lintRoleId = 0;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable dtblTrials = Acceliant.CoreLibrary.Role.GetGlobalPrivilege(lintRoleId, strClientID, "21000,21001"))
                    if (dtblTrials.Rows.Count > 0)
                    {
                        strCreateRandomization = dtblTrials.Rows[0]["PERMISSION"].ToString();
                        strUpdateRandomization = dtblTrials.Rows[1]["PERMISSION"].ToString();
                    }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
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
            strLanguage = Session["Language"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strClientID = Convert.ToString(Session["ClientID"]);
            GetPermissions();
            #region "Page Permissions"
            if (strCreateRandomization == "1")
                cmdGenerate.Visible = true;
            else
                cmdGenerate.Visible = false;
            #endregion "Page Permissions"
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : SetInitialRow
       Description : This method is used to set two rows for treatment grid
       Author : Venkatesan k
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void SetInitialRow()
        {
            DataTable ldtblInitial = new DataTable();
            DataRow dr = null;
            DataRow dr1 = null;
            ldtblInitial.Columns.Add(new DataColumn("Column1", typeof(string)));
            ldtblInitial.Columns.Add(new DataColumn("Column2", typeof(string)));
            ldtblInitial.Columns.Add(new DataColumn("Column3", typeof(string)));
            ldtblInitial.Columns.Add(new DataColumn("Column4", typeof(string)));
            dr = ldtblInitial.NewRow();
            dr["Column1"] = string.Empty;
            dr["Column2"] = string.Empty;
            dr["Column3"] = string.Empty;
            dr["Column4"] = string.Empty;
            ldtblInitial.Rows.Add(dr);
            dr1 = ldtblInitial.NewRow();
            dr1["Column1"] = string.Empty;
            dr1["Column2"] = string.Empty;
            dr1["Column3"] = string.Empty;
            dr1["Column4"] = string.Empty;
            ldtblInitial.Rows.Add(dr1);
            ViewState["CurrentTable"] = ldtblInitial;
            dbgGridTreatment.DataSource = ldtblInitial;
            dbgGridTreatment.DataBind();
            hdnRowCount.Value = "2";
        }
        protected void cmdAddRow_Click(object sender, EventArgs e)
        {
            trdbgGridsubgroup.Style.Add("display", "");
            trpnlSgDetails.Style.Add("display", "");
            trpnlSubGrpType.Style.Add("display", "");
            if (ddlsubgrp.SelectedValue == "Group by Combination Depth")
                trpnlCombDepth.Style.Add("display", "");
            else
                trpnlCombDepth.Style.Add("display", "none");
            DataTable ldtblAddRow = null;
            try
            {
                if (ddlGetSection.SelectedValue == "" || ddlGetField.SelectedValue == "")
                {
                    lblStatusMsg.Text = hinhSecFld.Value;
                    trdbgGridsubgroup.Style.Add("display", "");
                    if (ddlsubgrp.SelectedValue == "Group by Combination Depth")
                        trpnlCombDepth.Style.Add("display", "");
                    else
                        trpnlCombDepth.Style.Add("display", "none");
                }
                else
                {
                    if (Convert.ToString(ViewState["strSectionid"]) == "")
                        ViewState["strSectionid"] = ddlGetSection.SelectedValue;
                    else
                        ViewState["strSectionid"] = ViewState["strSectionid"].ToString() + ',' + ddlGetSection.SelectedValue;
                    if (Convert.ToString(ViewState["strFieldid"]) == "")
                        ViewState["strFieldid"] = ddlGetField.SelectedValue;
                    else
                        ViewState["strFieldid"] = ViewState["strFieldid"].ToString() + ',' + ddlGetField.SelectedValue;
                    Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                    if (ddlsubgrp.SelectedValue == "Group by Combination Depth")
                        ldtblAddRow = objRandom.GetSubGroupCombDepth(strTrialName, ViewState["strSectionid"].ToString(), ViewState["strFieldid"].ToString());
                    else
                        ldtblAddRow = objRandom.GetSubGroup(strTrialName, ViewState["strSectionid"].ToString(), ViewState["strFieldid"].ToString());
                    ViewState["CurrentTable"] = ldtblAddRow;
                    dbgGridsubgroup.DataSource = ldtblAddRow;
                    dbgGridsubgroup.DataBind();
                    //Set Previous Data on Postbacks
                    SetPreviousData();
                    HinhFldCount.Value = ViewState["strFieldid"].ToString().Split(',').Length.ToString();
                }
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetBlockChanges('" + ddlRandomMethod.ClientID + "','" + ddlPermutationtype.ClientID + "','" + dbgGridTreatment.ClientID + "');", true);
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetSubGrp('" + ddlsubgrp.ClientID + "','" + txtComDepth.ClientID + "')", true);
            }
            catch (Exception exAddRow_Click)
            {
                AccLogHandler.LogException(strTrialName, exAddRow_Click);
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : SetPreviousData
       Description : This method is used to set previous grid entries while loading
       Author : Venkatesan k
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void SetPreviousData()
        {
            int lintrowIndex = 0;
            if (ViewState["CurrentTable"] != null)
            {
                DataTable dtblPrevData = (DataTable)ViewState["CurrentTable"];
                if (dtblPrevData.Rows.Count > 0)
                {
                    for (int i = 0; i < dtblPrevData.Rows.Count; i++)
                    {
                        Label lblSection = (Label)dbgGridsubgroup.Rows[lintrowIndex].Cells[1].FindControl("lblSection");
                        Label lblField = (Label)dbgGridsubgroup.Rows[lintrowIndex].Cells[2].FindControl("lblField");
                        Label lblCodeName = (Label)dbgGridsubgroup.Rows[lintrowIndex].Cells[3].FindControl("lblCodeName");
                        lblSection.Text = dtblPrevData.Rows[i]["sectionlabel"].ToString();
                        lblField.Text = dtblPrevData.Rows[i]["fieldname"].ToString();
                        lblCodeName.Text = dtblPrevData.Rows[i]["codename"].ToString();
                        lintrowIndex++;
                    }
                }
            }
        }
        protected void dbgGridsubgroup_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {

                if (e.Row.RowType == DataControlRowType.Header)
                {
                    e.Row.Cells[0].Text = ViewState["RES_LBL_SECTION"].ToString();
                    e.Row.Cells[1].Text = ViewState["RES_TRMLIST_SECID"].ToString();
                    e.Row.Cells[2].Text = ViewState["RES_TRMLIST_FLDNM"].ToString();
                    e.Row.Cells[3].Text = ViewState["RES_LBL_FLDID"].ToString();
                    e.Row.Cells[4].Text = ViewState["RES_LBL_RPTCODENAME"].ToString();
                    e.Row.Cells[5].Text = ViewState["RES_LBL_RPTCODEVALUE"].ToString();
                    e.Row.Cells[6].Text = ViewState["RES_LBL_WGHPERCENTAGE"].ToString();
                    if (ddlsubgrp.SelectedValue == "Group by Combination Depth")
                    {
                        e.Row.Cells[6].Visible = false;
                        e.Row.Cells[4].Visible = false;
                    }
                    else
                    {
                        e.Row.Cells[6].Visible = true;
                        e.Row.Cells[4].Visible = true;
                    }

                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string lstrrownum = e.Row.ToString();
                    Label lblSection = (Label)e.Row.Cells[1].FindControl("lblSection");
                    Label lblSectionID = (Label)e.Row.Cells[1].FindControl("lblSectinID");
                    Label lblField = (Label)e.Row.Cells[2].FindControl("lblField");
                    Label lblFieldID = (Label)e.Row.Cells[2].FindControl("lblFieldID");
                    Label lblCodeName = (Label)e.Row.Cells[3].FindControl("lblCodeName");
                    Label lblCodeValue = (Label)e.Row.Cells[3].FindControl("lblCodeValue");
                    TextBox txtWeightage = (TextBox)e.Row.Cells[4].FindControl("txtWeightage");
                    string lstrnewsec = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "sectionlabel"));
                    if (strsection == "")
                    {
                        lblSection.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "sectionlabel"));
                        strsection = lblSection.Text;
                    }
                    else if (strsection != Convert.ToString(DataBinder.Eval(e.Row.DataItem, "sectionlabel")))
                    {
                        lblSection.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "sectionlabel"));
                        strsection = lblSection.Text;
                    }
                    else
                    {
                        lblSection.Text = "";
                    }
                    lblField.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "fieldname"));
                    lblCodeName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "codename"));
                    lblSectionID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "sectionid"));
                    lblFieldID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "fieldid"));
                    lblCodeValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CodeValue"));
                    txtWeightage.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "Weightage"));
                    if (ddlsubgrp.SelectedValue == "Group by Combination Depth")
                        txtWeightage.Visible = false;
                    else
                        txtWeightage.Visible = true;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        protected void dbgGridSite_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (Convert.ToString(ViewState["RanPlan"]) == "Not Generated")
                {
                    if (e.Row.RowType == DataControlRowType.Header)
                    {
                        e.Row.Cells[0].Text = ViewState["RES_LBL_GRSITENAME"].ToString();
                        e.Row.Cells[1].Text = ViewState["RES_LBL_GRSITEID"].ToString();
                        e.Row.Cells[2].Text = ViewState["RES_LBL_GRSUB"].ToString();
                    }
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        Label lblSite = (Label)e.Row.Cells[1].FindControl("lblSite");
                        Label lblSiteID = (Label)e.Row.Cells[2].FindControl("lblSiteID");
                        lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITENAME"));
                        lblSiteID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    }
                }
                else if (Convert.ToString(ViewState["RanPlan"]) == "Plan Generated")
                {
                    if (e.Row.RowType == DataControlRowType.Header)
                    {
                        e.Row.Cells[0].Text = ViewState["RES_LBL_GRSITENAME"].ToString();
                        e.Row.Cells[1].Text = ViewState["RES_LBL_GRSITEID"].ToString();
                        e.Row.Cells[2].Text = ViewState["RES_LBL_GRSUB"].ToString();
                    }
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        Label lblSite = (Label)e.Row.Cells[0].FindControl("lblSite");
                        Label lblSiteID = (Label)e.Row.Cells[1].FindControl("lblSiteID");
                        TextBox txtsubsite = (TextBox)e.Row.Cells[2].FindControl("txtsubsite");
                        lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITENAME"));
                        lblSiteID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                        txtsubsite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOOFSUBJECTS"));
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        protected void dbgGridTreatment_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (Convert.ToString(ViewState["RanPlan"]) == "Not Generated")
                {
                    if (e.Row.RowType == DataControlRowType.Header)
                    {
                        e.Row.Cells[0].Text = ViewState["RES_LBL_GRTRTNAME"].ToString();
                        e.Row.Cells[1].Text = ViewState["RES_LBL_GRTRTWEIGHTAGE"].ToString();
                        e.Row.Cells[2].Text = "Capsules Per Visit";
                        e.Row.Cells[3].Text = "Capsules Per Bottle";

                    }
                }
                else if (Convert.ToString(ViewState["RanPlan"]) == "Plan Generated")
                {
                    if (e.Row.RowType == DataControlRowType.Header)
                    {
                        e.Row.Cells[0].Text = ViewState["RES_LBL_GRTRTNAME"].ToString();
                        e.Row.Cells[1].Text = ViewState["RES_LBL_GRTRTWEIGHTAGE"].ToString();
                        e.Row.Cells[2].Text = "Capsules Per Visit";
                        e.Row.Cells[3].Text = "Capsules Per Bottle";
                    }
                    if (e.Row.RowType == DataControlRowType.DataRow)
                    {
                        string rownum = e.Row.ToString();
                        TextBox txtname = (TextBox)e.Row.Cells[0].FindControl("txtname");
                        TextBox txtWeightage = (TextBox)e.Row.Cells[1].FindControl("txtitemWeightage");
                        TextBox txtCapsulesPerVisit = (TextBox)e.Row.Cells[2].FindControl("txtcapsulespervisit");
                        TextBox txtCapsulesPerContainer = (TextBox)e.Row.Cells[3].FindControl("txtcapsulesineachcontainer");
                        txtname.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TREATMENTNAME"));
                        txtWeightage.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "WEIGHTAGE"));
                        txtCapsulesPerVisit.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CAPSULESNEEDEDPERVISIT"));
                        txtCapsulesPerContainer.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CAPSULESPERCONTAINER"));
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        /*
     --------------------------------------------------------------------------------------------------------------------------------
     Function Name : GetSectionList
     Description : This method is used to set section list
     Author : Venkatesan k
     Arguments : N/A
     Returns : N/A
     --------------------------------------------------------------------------------------------------------------------------------
     */
        private void GetSectionList()
        {
            DataTable ldtblSection = null;
            DataTable ldtblField = null;
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                ldtblSection = objRandom.GetSections(strTrialName);
                ddlGetSection.DataSource = ldtblSection;
                ddlGetSection.DataValueField = "sectionid";
                ddlGetSection.DataTextField = "sectionlabel";
                ddlGetSection.DataBind();
                //ListItem li = new ListItem("", "");
                //ddlGetSection.Items.Insert(0, li);

                ldtblField = objRandom.GetOnlyFields(strTrialName);
                ddlGetField.DataSource = ldtblField;
                ddlGetField.DataValueField = "fieldid";
                ddlGetField.DataTextField = "fieldname";
                ddlGetField.DataBind();
            }
            catch (Exception ExGetRoleList)
            {
                AccLogHandler.LogException(strTrialName, ExGetRoleList);
            }
            finally
            {
                if (ldtblSection != null)
                    ldtblSection.Dispose();
                if (ldtblSection != null)
                    ldtblSection = null;
            }
        }
        protected void ddlSubGroupFactor_SelectedIndexChanged(object sender, EventArgs e)
        {
            pnlSiteList.Style.Add("display", "none"); pnlFieldList.Style.Add("display", "none");
            DataTable ldtblSiteListRandom = null;
            DataTable ldtblplan = new DataTable();
            DataTable ldtblTrt = new DataTable();
            DataTable ldtblsite = new DataTable();
            DataTable ldtblstratified = new DataTable();
            DataTable ldtFieldList = new DataTable();
            Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
            try
            {
                if (ddlRandomMethod.SelectedValue == "Stratified")
                {
                    trdbgGridsubgroup.Style.Add("display", "");
                    trpnlSubGrpType.Style.Add("display", "");
                    trpnlSgDetails.Style.Add("display", "");
                    if (ddlsubgrp.SelectedValue == "Group by Combination Depth")
                        trpnlCombDepth.Style.Add("display", "");
                    else
                        trpnlCombDepth.Style.Add("display", "none");
                }
                if (ddlSubGroupFactor.SelectedItem.Value.Equals("1"))//Site
                {
                    if (Convert.ToString(ViewState["RanPlan"]) == "Not Generated")
                    {
                        ldtblSiteListRandom = objRandom.GetSiteListRandom(strTrialName);
                        if (ldtblSiteListRandom.Rows.Count >= 1)
                        {
                            dbgGridSite.DataSource = ldtblSiteListRandom;
                            dbgGridSite.DataBind();
                            // pnlSiteList.Visible = true;
                            pnlSiteList.Style.Add("display", "");

                        }
                    }
                    else if (Convert.ToString(ViewState["RanPlan"]) == "Plan Generated")
                    {
                        ldtblsite = objRandom.GetRandomizedSiteList(strTrialName);
                        if (ldtblsite.Rows.Count >= 1)
                        {
                            dbgGridSite.DataSource = ldtblsite;
                            dbgGridSite.DataBind();
                            //pnlSiteList.Visible = true;
                            pnlSiteList.Style.Add("display", "");

                        }
                        else
                        {
                            ldtblSiteListRandom = objRandom.GetSiteListRandom(strTrialName);
                            if (ldtblSiteListRandom.Rows.Count >= 1)
                            {
                                dbgGridSite.DataSource = ldtblSiteListRandom;
                                dbgGridSite.DataBind();
                                //  pnlSiteList.Visible = true;
                                pnlSiteList.Style.Add("display", "");
                            }
                        }
                    }

                }
                else if (ddlSubGroupFactor.SelectedItem.Value.Equals("2"))//Field
                {
                    if (Convert.ToString(ViewState["RanPlan"]) == "Not Generated")
                    {
                        GetCodeFieldList();
                        pnlFieldList.Style.Add("display", "");
                    }
                    else if (Convert.ToString(ViewState["RanPlan"]) == "Plan Generated")
                    {
                        ldtFieldList = objRandom.GetRandomizedFieldList(strTrialName);
                        //  pnlFieldList.Visible = true;

                        pnlFieldList.Style.Add("display", "");
                        if (ldtFieldList.Rows.Count >= 1)
                        {
                            string strSelectedValue = ldtFieldList.Rows[0]["VISITID"] + "-" + ldtFieldList.Rows[0]["SECTIONID"] + "-" + ldtFieldList.Rows[0]["FIELDID"] + "-" + ldtFieldList.Rows[0]["CODELISTNAME"];
                            ddlFieldList.SelectedIndex = ddlFieldList.Items.IndexOf(((ListItem)ddlFieldList.Items.FindByValue(strSelectedValue)));
                            dbgGridField.DataSource = ldtFieldList;
                            dbgGridField.DataBind();
                            dbgGridField.Visible = true;
                        }
                        else
                        {
                            dbgGridField.Visible = false;
                            ddlFieldList.SelectedIndex = 0;
                        }
                    }
                }

                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetBlockChanges('" + ddlRandomMethod.ClientID + "','" + ddlPermutationtype.ClientID + "','" + dbgGridTreatment.ClientID + "');", true);
                ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetSubGrp('" + ddlsubgrp.ClientID + "','" + txtComDepth.ClientID + "');", true);
            }
            catch (Exception Excmd_chksiteCheckedChange)
            {
                AccLogHandler.LogException(strTrialName, Excmd_chksiteCheckedChange);
            }
        }
        protected void ddlGetSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            trpnlSubGrpType.Style.Add("display", "");
            trpnlSgDetails.Style.Add("display", "");
            if (ddlsubgrp.SelectedValue == "Group by Combination Depth")
                trpnlCombDepth.Style.Add("display", "");
            else
                trpnlCombDepth.Style.Add("display", "none");
            if (Convert.ToString(ViewState["RanPlan"]) == "Plan Generated")
            {
                trdbgGridsubgroup.Style.Add("display", "");
            }
            DataTable ldtbField = null;
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                ldtbField = objRandom.GetFields(strTrialName, Convert.ToInt16(ddlGetSection.SelectedValue));
                ddlGetField.DataSource = ldtbField;
                ddlGetField.DataValueField = "fieldid";
                ddlGetField.DataTextField = "fieldname";
                ddlGetField.DataBind();
                //ListItem li = new ListItem("", "");
                //ddlGetField.Items.Insert(0, li);
            }
            catch (Exception ExGetRoleList)
            {
                AccLogHandler.LogException(strTrialName, ExGetRoleList);
            }
            finally
            {
                if (ldtbField != null)
                    ldtbField.Dispose();
                if (ldtbField != null)
                    ldtbField = null;
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : TreatmentTable
       Description : This method is used to return treament grid while updating
       Author : Venkatesan k
       Arguments : N/A
       Returns : datatable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        protected DataTable TreatmentTable()
        {
            //Create a new DataTable.
            DataTable ldtblTreatment = new DataTable("Treatment");
            //Add columns to DataTable.
            foreach (TableCell cell in dbgGridTreatment.HeaderRow.Cells)
            {
                ldtblTreatment.Columns.Add(cell.Text);
            }
            int linttrtcnt = Convert.ToInt16(hdnRowCount.Value);

            //Loop through the GridView and copy rows.
            foreach (GridViewRow row in dbgGridTreatment.Rows)
            {
                ldtblTreatment.Rows.Add();
                for (int i = 0; i < row.Cells.Count; i++)
                {
                    TextBox txtname = (TextBox)row.Cells[i].FindControl("txtname");
                    ldtblTreatment.Rows[row.RowIndex][0] = txtname.Text.ToString();
                    if ((ddlRandomMethod.SelectedItem.Value.ToString() == "Simple" && ddlPermutationtype.SelectedItem.Value.ToString() == "Balanced") || (ddlRandomMethod.SelectedItem.Value.ToString() == "Stratified" && ddlPermutationtype.SelectedItem.Value.ToString() == "Balanced"))
                    {
                        TextBox txtitemWeightage = (TextBox)row.Cells[i].FindControl("txtitemWeightage");
                        ldtblTreatment.Rows[row.RowIndex][1] = txtitemWeightage.Text.ToString();
                    }
                    else
                    {
                        ldtblTreatment.Rows[row.RowIndex][1] = null;
                    }
                    if (radContainerAlocation.SelectedItem.Value.ToString() == "Yes")
                    {
                        TextBox txtCapPerVisit = (TextBox)row.Cells[i].FindControl("txtcapsulespervisit");
                        ldtblTreatment.Rows[row.RowIndex][2] = txtCapPerVisit.Text.ToString();
                        TextBox txtCapPerContainer = (TextBox)row.Cells[i].FindControl("txtcapsulesineachcontainer");
                        ldtblTreatment.Rows[row.RowIndex][3] = txtCapPerContainer.Text.ToString();
                    }
                    else
                    {
                        ldtblTreatment.Rows[row.RowIndex][2] = null;
                        ldtblTreatment.Rows[row.RowIndex][3] = null;
                    }
                }
            }
            //If new Row added values are assigned here
            if (linttrtcnt > dbgGridTreatment.Rows.Count)
            {
                for (int i = dbgGridTreatment.Rows.Count + 1; i <= linttrtcnt; i++)
                {
                    ldtblTreatment.Rows.Add();
                    ldtblTreatment.Rows[i - 1][0] = Request.Form["cphMain_cphSubjects_dbgGridTreatment_txtname_" + i].ToString();
                    if (ddlRandomMethod.SelectedItem.Value.ToString() == "Simple" && ddlPermutationtype.SelectedItem.Value.ToString() == "Balanced")
                        ldtblTreatment.Rows[i - 1][1] = Request.Form["cphMain_cphSubjects_dbgGridTreatment_txtitemWeightage_" + i].ToString();
                    else
                        ldtblTreatment.Rows[i - 1][1] = null;
                    if (radContainerAlocation.SelectedItem.Value.ToString() == "Yes")
                    {
                        ldtblTreatment.Rows[i - 1][2] = Request.Form["cphMain_cphSubjects_dbgGridTreatment_txtcapsulespervisit_" + i].ToString(); ;
                        ldtblTreatment.Rows[i - 1][3] = Request.Form["cphMain_cphSubjects_dbgGridTreatment_txtcapsulesineachcontainer_" + i].ToString(); ;
                    }
                    else
                    {
                        ldtblTreatment.Rows[i - 1][2] = null;
                        ldtblTreatment.Rows[i - 1][3] = null;
                    }
                }
            }
            //Previously added rows are removed
            if (dbgGridTreatment.Rows.Count > linttrtcnt)
            {
                for (int i = linttrtcnt; i < dbgGridTreatment.Rows.Count; i++)
                {
                    ldtblTreatment.Rows[i].Delete();
                }
            }
            return ldtblTreatment;
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : SiteList
       Description : This method is used to return site list table
       Author : Venkatesan k
       Arguments : N/A
       Returns : datatable
       --------------------------------------------------------------------------------------------------------------------------------
       */
        protected DataTable SiteList()
        {
            //Create a new DataTable.
            DataTable ldtblSiteList = new DataTable("Site");
            if (ddlSubGroupFactor.SelectedItem.Value.Equals("Site") && dbgGridSite.Rows.Count >= 1)
            {
                //Add columns to DataTable.

                foreach (TableCell cell in dbgGridSite.HeaderRow.Cells)
                {
                    ldtblSiteList.Columns.Add(cell.Text);
                }

                //Loop through the GridView and copy rows.
                foreach (GridViewRow row in dbgGridSite.Rows)
                {
                    ldtblSiteList.Rows.Add();
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        Label lblSiteName = (Label)row.Cells[i].FindControl("lblSite");
                        ldtblSiteList.Rows[row.RowIndex][0] = lblSiteName.Text.ToString();
                        Label lblSiteID = (Label)row.Cells[i].FindControl("lblSiteID");
                        ldtblSiteList.Rows[row.RowIndex][1] = lblSiteID.Text.ToString();
                        TextBox txtsubsite = (TextBox)row.Cells[i].FindControl("txtsubsite");
                        ldtblSiteList.Rows[row.RowIndex][2] = txtsubsite.Text.ToString();
                    }
                }
            }
            return ldtblSiteList;
        }


        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : StratifiedTable
      Description : This method is used to load  stratified grid
      Author : Venkatesan k
      Arguments : N/A
      Returns : datatable
      --------------------------------------------------------------------------------------------------------------------------------
      */
        protected DataTable StratifiedTable()
        {
            //Create a new DataTable.
            DataTable ldtblStratified = new DataTable("Stratified");
            //Add columns to DataTable.
            if (dbgGridsubgroup.Rows.Count >= 1)
            {
                foreach (TableCell cell in dbgGridsubgroup.HeaderRow.Cells)
                {
                    ldtblStratified.Columns.Add(cell.Text);
                }

                //Loop through the GridView and copy rows.
                foreach (GridViewRow row in dbgGridsubgroup.Rows)
                {
                    ldtblStratified.Rows.Add();
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        Label lblSecID = (Label)row.Cells[i].FindControl("lblSectinID");
                        ldtblStratified.Rows[row.RowIndex][1] = lblSecID.Text.ToString();
                        Label lblFieldID = (Label)row.Cells[i].FindControl("lblFieldID");
                        ldtblStratified.Rows[row.RowIndex][3] = lblFieldID.Text.ToString();
                        Label lblCodeValue = (Label)row.Cells[i].FindControl("lblCodeValue");
                        ldtblStratified.Rows[row.RowIndex][5] = lblCodeValue.Text.ToString();
                        TextBox txtWeightage = (TextBox)row.Cells[i].FindControl("txtWeightage");
                        ldtblStratified.Rows[row.RowIndex][6] = txtWeightage.Text.ToString();
                    }
                }
            }
            return ldtblStratified;
        }
        protected void cmdGeneretae_Click(object sender, EventArgs e)
        {
            DataTable ldtblTreatemt = TreatmentTable();
            DataTable ldtblStratified = StratifiedTable();
            DataTable ldtblSiteList = SiteList();
            DataTable ldtblFieldList = FieldList();
            DataTable ldtblCriteriaList = CriteriaList();

            string lstrConAllocation = "";
            string lstrRandomNumber = (txtRandomNumber.Text == "") ? null : txtRandomNumber.Text.Trim();
            string lstrNoOfSub = (txtNoOfSub.Text == "") ? null : txtNoOfSub.Text.Trim();
            string lstrimbalance = (txtimbalance.Text == "") ? null : txtimbalance.Text.Trim();
            string lstrBlkSize = (txtBlkSize.Text == "") ? null : txtBlkSize.Text.Trim();
            if (radContainerAlocation.SelectedItem.Value.ToString() == "Yes")
                lstrConAllocation = "True";
            else
                lstrConAllocation = "False";
            bool blnValidate;

            int intSubGroupFactor = 0;
            if (ddlSubGroupFactor.SelectedItem.Value.Equals("Site"))
                intSubGroupFactor = 1;
            else if (ddlSubGroupFactor.SelectedItem.Value.Equals("Field"))
                intSubGroupFactor = 2;
            Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
            if (ddlcVisit.SelectedIndex > 0)
            {
                if(ddlcSection.SelectedIndex<1 ||ddlcField.SelectedIndex<1 || ddlcValue.SelectedIndex < 1)
                {
                    lblStatusMsg.Text = ViewState["RES_MSG_RANDOMCRITERIAERR"] != null ? Convert.ToString(ViewState["RES_MSG_RANDOMCRITERIAERR"]) : "";
                    return;
                }
            }
            try
            {
                if (Convert.ToString(ViewState["RanPlan"]) == "Not Generated")
                {
                    blnValidate = objRandom.GenerateRanPlan(strTrialName, Convert.ToInt32(lstrRandomNumber), ddlRandomMethod.SelectedItem.Value.ToString(), ddlPermutationtype.SelectedItem.Value.ToString(),
                                                              Convert.ToInt32(lstrNoOfSub), Convert.ToInt32(lstrimbalance), Convert.ToString(txttrCode.Text), Convert.ToInt16(lstrBlkSize),
                                                              ddlSubGroupFactor.SelectedItem.Value, ddlsubgrp.SelectedItem.Value.ToString(), Convert.ToString(txtComDepth.Text), lstrConAllocation,
                                                              ldtblTreatemt, ldtblSiteList, ldtblStratified, ldtblFieldList, ldtblCriteriaList);
                    blnValidate = objRandom.GenerateRandomizationPlan(strTrialName);
                    if (blnValidate == true)
                    {
                        lblStatusMsg.Text = ViewState["Plan Saved"].ToString();
                        GetCount();
                    }
                }
                else if (Convert.ToString(ViewState["RanPlan"]) == "Plan Generated")
                {
                    blnValidate = objRandom.UpdateRanPlan(strTrialName, Convert.ToInt32(lstrRandomNumber), ddlRandomMethod.SelectedItem.Value.ToString(), ddlPermutationtype.SelectedItem.Value.ToString(),
                                                              Convert.ToInt32(lstrNoOfSub), Convert.ToInt32(lstrimbalance), Convert.ToString(txttrCode.Text), Convert.ToInt16(lstrBlkSize),
                                                              ddlSubGroupFactor.SelectedItem.Value, ddlsubgrp.SelectedItem.Value.ToString(), Convert.ToString(txtComDepth.Text), lstrConAllocation,
                                                              ldtblTreatemt, ldtblSiteList, ldtblStratified, ldtblFieldList, ldtblCriteriaList);
                    blnValidate = objRandom.GenerateRandomizationPlan(strTrialName);
                    if (blnValidate == true)
                    {
                        lblStatusMsg.Text = ViewState["Plan Updated"].ToString();
                        GetCount();
                    }
                }
            }
            catch (Exception ExcmdGeneretae_Click)
            {
                AccLogHandler.LogException(strTrialName, ExcmdGeneretae_Click);
            }
        }

        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetCount
      Description : This method is used to load all fields while updating randmozation
      Author : Venkatesan k
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        protected void GetCount()
        {
            int lintPlanCnt = 0;
            int lintSubCnt = 0;
            string lstrRandType = string.Empty;
            string lstrPermType = string.Empty;
            string lstrSubGrpType = string.Empty;
            string lstrConAllocation = string.Empty;
            DataTable ldtblplan = new DataTable();
            DataTable ldtblTrt = new DataTable();
            DataTable ldtblsite = new DataTable();
            DataTable ldtFieldList = new DataTable();
            DataTable ldtblstratified = new DataTable();
            DataTable ldtblSecFldId = new DataTable();
            DataTable ldtCriteriaList = new DataTable();
            ViewState["RanPlan"] = "Not Generated";
            ViewState["RanSubject"] = "Not Randomized";
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                lintSubCnt = objRandom.RansubCnt(strTrialName);
                lintPlanCnt = objRandom.RanPlanCnt(strTrialName);
                if (lintPlanCnt > 0)
                {
                    ViewState["RanPlan"] = "Plan Generated";
                    lblTitle.Text = ViewState["Update Plan Title"].ToString();
                    cmdGenerate.Text = ViewState["Update Plan"].ToString();
                }
                if (lintSubCnt > 0)
                {
                    ViewState["RanSubject"] = "Subject Randomized";
                    ReadOnly();
                }

                if (ViewState["RanPlan"] == "Plan Generated")
                {
                    objRandom.GetPlanDetails(strTrialName, ref ldtblplan, ref ldtblTrt, ref ldtblsite, ref ldtblstratified, ref ldtFieldList, ref ldtCriteriaList);

                    if (ldtblplan.Rows.Count >= 1)
                    {
                        txtRandomNumber.Text = ldtblplan.Rows[0]["SEEDNO"].ToString();
                        lstrRandType = ldtblplan.Rows[0]["RANDOMTYPE"].ToString();
                        lstrPermType = ldtblplan.Rows[0]["PERMUTATIONTYPE"].ToString();
                        lstrConAllocation = ldtblplan.Rows[0]["CONTAINERALLOCATION"].ToString();
                        txtNoOfSub.Text = ldtblplan.Rows[0]["TOTALSUBJECTS"].ToString();
                        txttrCode.Text = ldtblplan.Rows[0]["TREATMENTCODEPATTERN"].ToString();
                        //txtsuffix.Text = ldtblplan.Rows[0]["TREATMENTCODESUFFIX"].ToString();
                        if (ldtblplan.Rows[0]["IMBALANCEAMOUNT"].ToString() == "0")
                            txtimbalance.Text = "";
                        else
                            txtimbalance.Text = ldtblplan.Rows[0]["IMBALANCEAMOUNT"].ToString();
                        if (ldtblplan.Rows[0]["RANDOMIZEBLOCKSIZE"].ToString() == "0")
                            txtBlkSize.Text = "";
                        else
                            txtBlkSize.Text = ldtblplan.Rows[0]["RANDOMIZEBLOCKSIZE"].ToString();
                        switch (lstrRandType)
                        {
                            case "Simple":
                                ddlRandomMethod.Items.Clear();
                                ddlRandomMethod.Items.Insert(0, new ListItem("Simple"));
                                ddlRandomMethod.Items.Insert(1, new ListItem("Block"));
                                ddlRandomMethod.Items.Insert(2, new ListItem("Stratified"));
                                pnlimbalance.Visible = false;
                                trpnlblck.Style.Add("display", "none");
                                break;
                            case "Block":
                                ddlRandomMethod.Items.Clear();
                                ddlRandomMethod.Items.Insert(0, new ListItem("Block"));
                                ddlRandomMethod.Items.Insert(1, new ListItem("Simple"));
                                ddlRandomMethod.Items.Insert(2, new ListItem("Stratified"));
                                ddlPermutationtype.Enabled = false;
                                pnlimbalance.Visible = false;
                                trpnlblck.Style.Add("display", "");
                                break;
                            case "Stratified":
                                ddlRandomMethod.Items.Clear();
                                ddlRandomMethod.Items.Insert(0, new ListItem("Stratified"));
                                ddlRandomMethod.Items.Insert(1, new ListItem("Simple"));
                                ddlRandomMethod.Items.Insert(2, new ListItem("Block"));
                                pnlimbalance.Visible = false;
                                trpnlblck.Style.Add("display", "none");
                                trpnlSubGrpType.Style.Add("display", "");
                                trpnlSgDetails.Style.Add("display", "");
                                break;
                        }
                        switch (lstrPermType)
                        {
                            case "Balanced":
                                ddlPermutationtype.Items.Clear();
                                ddlPermutationtype.Items.Insert(0, new ListItem("Balanced"));
                                ddlPermutationtype.Items.Insert(1, new ListItem("Random"));
                                break;
                            case "Random":
                                ddlPermutationtype.Items.Clear();
                                ddlPermutationtype.Items.Insert(0, new ListItem("Random"));
                                ddlPermutationtype.Items.Insert(1, new ListItem("Balanced"));
                                break;
                        }
                        if (lstrConAllocation == "True")
                            radContainerAlocation.SelectedIndex = 0;
                        else
                            radContainerAlocation.SelectedIndex = 1;
                    }
                    if (ldtblTrt.Rows.Count >= 1)
                    {
                        hdnRowCount.Value = ldtblTrt.Rows.Count.ToString();
                        dbgGridTreatment.DataSource = ldtblTrt;
                        dbgGridTreatment.DataBind();
                    }


                    if (ldtblstratified.Rows.Count >= 1)
                    {
                        ldtblSecFldId = objRandom.GetSectionFields(strTrialName);
                        if (ldtblSecFldId.Rows.Count >= 1)
                        {
                            ViewState["strSectionid"] = ldtblSecFldId.Rows[0]["sectionid"].ToString();
                            ViewState["strFieldid"] = ldtblSecFldId.Rows[0]["fieldid"].ToString();
                        }
                        lstrSubGrpType = ldtblplan.Rows[0]["SUBGROUPTYPE"].ToString();
                        if (lstrSubGrpType == "Group by Combination Depth")
                        {
                            trpnlCombDepth.Style.Add("display", "");
                            ddlsubgrp.Items.Clear();
                            ddlsubgrp.Items.Insert(0, new ListItem("Group by Combination Depth"));
                            ddlsubgrp.Items.Insert(1, new ListItem("Group by Weightage"));
                            txtComDepth.Text = ldtblplan.Rows[0]["COMBINATIONDEPTH"].ToString(); ;
                        }
                        else
                        {
                            trpnlCombDepth.Style.Add("display", "none");
                            ddlsubgrp.Items.Clear();
                            ddlsubgrp.Items.Insert(0, new ListItem("Group by Weightage"));
                            ddlsubgrp.Items.Insert(1, new ListItem("Group by Combination Depth"));
                        }
                        trpnlSubGrpType.Style.Add("display", "");
                        trpnlSgDetails.Style.Add("display", "");
                        dbgGridsubgroup.DataSource = ldtblstratified;
                        dbgGridsubgroup.DataBind();
                        HinhFldCount.Value = ViewState["strFieldid"].ToString().Split(',').Length.ToString();
                    }


                    if (lstrRandType.Equals("Simple") && lstrPermType.Equals("Balanced"))
                    {
                        pnlSubGroup.Visible = true;
                        ddlSubGroupFactor.Items.Clear();
                        ddlSubGroupFactor.Items.Insert(0, new ListItem("", "0"));
                        ddlSubGroupFactor.Items.Insert(1, new ListItem("Site", "1"));
                        ddlSubGroupFactor.Items.Insert(2, new ListItem("Field", "2"));
                    }
                    else
                    {
                        pnlSubGroup.Visible = true;
                        ddlSubGroupFactor.Items.Clear();
                        ddlSubGroupFactor.Items.Insert(0, new ListItem("", "0"));
                        ddlSubGroupFactor.Items.Insert(1, new ListItem("Site", "1"));
                    }
                    string strSubGroupFactor = ldtblplan.Rows[0]["SUBGROUPFACTOR"] != DBNull.Value ? Convert.ToString(ldtblplan.Rows[0]["SUBGROUPFACTOR"]) : "0";
                    if (ddlSubGroupFactor.Visible && ddlSubGroupFactor.Items.Count > 0)
                    {

                        if (strSubGroupFactor.Equals("1"))//Site
                        {
                            ddlSubGroupFactor.SelectedIndex = 1;
                            if (ldtblsite.Rows.Count >= 1)
                            {

                                pnlSiteList.Visible = true;
                                pnlSiteList.Style.Add("display", "");
                                dbgGridSite.DataSource = ldtblsite;
                                dbgGridSite.DataBind();
                            }

                        }
                        else if (strSubGroupFactor.Equals("2"))//Field
                        {
                            ddlSubGroupFactor.SelectedIndex = 2;
                            // pnlFieldList.Visible = true;
                            pnlFieldList.Style.Add("display", "");
                            if (ldtFieldList.Rows.Count > 0)
                            {
                                string strSelectedValue = ldtFieldList.Rows[0]["VISITID"] + "-" + ldtFieldList.Rows[0]["SECTIONID"] + "-" + ldtFieldList.Rows[0]["FIELDID"] + "-" + ldtFieldList.Rows[0]["CODELISTNAME"];
                                ddlFieldList.SelectedIndex = ddlFieldList.Items.IndexOf(((ListItem)ddlFieldList.Items.FindByValue(strSelectedValue)));
                                dbgGridField.DataSource = ldtFieldList;
                                dbgGridField.DataBind();
                            }
                            else
                            {
                                ddlFieldList.SelectedIndex = 0;
                            }
                        }
                        else//None
                        {
                            ddlSubGroupFactor.SelectedIndex = 0;
                            //pnlSiteList.Visible = false;
                            //pnlFieldList.Visible = false;
                            pnlSiteList.Style.Add("display", "none");
                            pnlFieldList.Style.Add("display", "none");
                        }
                    }
                    else
                    {
                        //pnlSiteList.Visible = false;
                        //pnlFieldList.Visible = false;
                        pnlSiteList.Style.Add("display", "none");
                        pnlFieldList.Style.Add("display", "none");
                    }

                    //Randomization Criteria
                    GetCriteriaVisitList();
                    if (ldtCriteriaList.Rows.Count > 0)
                    {
                        string lstrVisitid = ldtCriteriaList.Rows[0]["VISITID"] != DBNull.Value ? Convert.ToString(ldtCriteriaList.Rows[0]["VISITID"]) : "";
                        ddlcVisit.SelectedIndex = ddlcVisit.Items.IndexOf(((ListItem)ddlcVisit.Items.FindByValue(lstrVisitid)));

                        if (ddlcVisit.SelectedIndex > 0)
                        {
                            GetCriteriaSectionList(ddlcVisit.SelectedItem.Value);
                            string lstrSectionid = ldtCriteriaList.Rows[0]["SECTIONID"] != DBNull.Value ? Convert.ToString(ldtCriteriaList.Rows[0]["SECTIONID"]) : "";
                            ddlcSection.SelectedIndex = ddlcSection.Items.IndexOf(((ListItem)ddlcSection.Items.FindByValue(lstrSectionid)));
                        }
                        if (ddlcSection.SelectedIndex > 0)
                        {
                            GetCriteriaFieldList(ddlcSection.SelectedItem.Value);
                            string lstrFieldid = "";
                            if (ldtCriteriaList.Rows[0]["FIELDID"] != DBNull.Value && ldtCriteriaList.Rows[0]["FIELDNAME"] != DBNull.Value)
                                lstrFieldid = Convert.ToString(ldtCriteriaList.Rows[0]["FIELDID"]) + "|" + Convert.ToString(ldtCriteriaList.Rows[0]["FIELDNAME"]);
                            ddlcField.SelectedIndex = ddlcField.Items.IndexOf(((ListItem)ddlcField.Items.FindByValue(lstrFieldid)));
                        }
                        if (ddlcField.SelectedIndex > 0)
                        {
                            GetCriteriaCodeValueList(ddlcSection.SelectedItem.Value, ddlcField.SelectedItem.Value);
                            string lstrCodeValue = "";
                            if (ldtCriteriaList.Rows[0]["CODELISTNAME"] != DBNull.Value && ldtCriteriaList.Rows[0]["CODEVALUE"] != DBNull.Value)
                                lstrCodeValue = Convert.ToString(ldtCriteriaList.Rows[0]["CODELISTNAME"]) + "|" + Convert.ToString(ldtCriteriaList.Rows[0]["CODEVALUE"]);
                            ddlcValue.SelectedIndex = ddlcValue.Items.IndexOf(((ListItem)ddlcValue.Items.FindByValue(lstrCodeValue)));
                        }
                    }


                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetBlockChanges('" + ddlRandomMethod.ClientID + "','" + ddlPermutationtype.ClientID + "','" + dbgGridTreatment.ClientID + "');", true);
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetSubGrp('" + ddlsubgrp.ClientID + "','" + txtComDepth.ClientID + "')", true);
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetContainerAllocationGridColumn('" + radContainerAlocation.ClientID + "','" + dbgGridTreatment.ClientID + "')", true);
                    ScriptManager.RegisterStartupScript(this.Page, Page.GetType(), "text", "SetGridColumn('" + ddlPermutationtype.ClientID + "','" + dbgGridTreatment.ClientID + "')", true);
                }
                else if (ViewState["RanPlan"] == "Not Generated")
                {
                    SetInitialRow();
                    //Randomization Criteria
                    GetCriteriaVisitList();
                }

            }
            catch (Exception ExcmdGetCount)
            {
                AccLogHandler.LogException(strTrialName, ExcmdGetCount);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("SubjectList.aspx?PageSelected=SubjectList", false);
            }
            catch (Exception ExcmdCancel_Click)
            {
                AccLogHandler.LogException(strTrialName, ExcmdCancel_Click);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ReadOnly
        Description : This method is used to make enable false when randomization plan cant be updated
        Author : Venkatesan k
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void ReadOnly()
        {
            txtRandomNumber.Enabled = false;
            ddlRandomMethod.Enabled = false;
            ddlPermutationtype.Enabled = false;
            dbgGridTreatment.Enabled = false;
            btnAdd.Visible = false;
            txtNoOfSub.Enabled = false;
            txtimbalance.Enabled = false;
            txttrCode.Enabled = false;
            // txtsuffix.Enabled = false;
            txtBlkSize.Enabled = false;
            radContainerAlocation.Enabled = false;
            ddlSubGroupFactor.Enabled = false;
            ddlFieldList.Enabled = false;
            dbgGridField.Enabled = false;
            dbgGridSite.Enabled = false;
            cmdGenerate.Visible = false;
            ddlsubgrp.Enabled = false;
            txtComDepth.Enabled = false;

            //Randomization Criteria
            ddlcVisit.Enabled = false;
            ddlcSection.Enabled = false;
            ddlcField.Enabled = false;
            ddlcValue.Enabled = false;
        }

        protected DataTable FieldList()
        {
            //Create a new DataTable.
            DataTable ldtblfieldList = new DataTable("Field");
            if (ddlSubGroupFactor.SelectedItem.Value.Equals("2"))
            {
                string[] strArr = ddlFieldList.SelectedItem.Value.Split('-');

                ldtblfieldList.Columns.Add("VISITID");
                ldtblfieldList.Columns.Add("SECTIONID");
                ldtblfieldList.Columns.Add("FIELDID");
                ldtblfieldList.Columns.Add("CODELISTNAME");
                ldtblfieldList.Columns.Add("CODEVALUE");
                ldtblfieldList.Columns.Add("NOOFSUBJECTS");
                //Loop through the GridView and copy rows.
                foreach (GridViewRow row in dbgGridField.Rows)
                {
                    ldtblfieldList.Rows.Add();
                    ldtblfieldList.Rows[row.RowIndex]["VISITID"] = strArr[0];
                    ldtblfieldList.Rows[row.RowIndex]["SECTIONID"] = strArr[1];
                    ldtblfieldList.Rows[row.RowIndex]["FIELDID"] = strArr[2];
                    ldtblfieldList.Rows[row.RowIndex]["CODELISTNAME"] = strArr[3];
                    ldtblfieldList.Rows[row.RowIndex]["CODEVALUE"] = ((HiddenField)row.Cells[0].FindControl("hinhCodeValue")).Value.ToString();
                    ldtblfieldList.Rows[row.RowIndex]["NOOFSUBJECTS"] = ((TextBox)row.Cells[1].FindControl("txtsubfield")).Text.ToString();
                }
            }
            return ldtblfieldList;
        }

        protected void ddlFieldList_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable ldtFieldList = new DataTable();
            if (ddlFieldList.SelectedIndex > 0)
            {

                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();

                string[] strArr = ddlFieldList.SelectedItem.Value.Split('-');

                ldtFieldList = objRandom.GetSelectedFieldList(strTrialName, strArr[0], strArr[1], strArr[2]);

                if (ldtFieldList.Rows.Count >= 1)
                {

                    dbgGridField.Visible = true;
                    dbgGridField.DataSource = ldtFieldList;
                    dbgGridField.DataBind();
                }
            }
            else
            {
                dbgGridField.Visible = false;
            }

        }
        protected void dbgGridField_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    e.Row.Cells[0].Style.Add("text-align", "center"); e.Row.Cells[1].Style.Add("text-align", "center");
                    e.Row.Cells[0].Text = "Field Value";
                    e.Row.Cells[1].Text = ViewState["RES_LBL_GRSUB"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblFieldName = (Label)e.Row.Cells[0].FindControl("lblFieldName");
                    HiddenField hinhCodeValue = (HiddenField)e.Row.Cells[0].FindControl("hinhCodeValue");
                    TextBox txtsubsite = (TextBox)e.Row.Cells[1].FindControl("txtsubfield");
                    lblFieldName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODENAME"));
                    hinhCodeValue.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODEVALUE"));
                    txtsubsite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOOFSUBJECTS"));
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }

        #region Randomization Criteria
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCriteriaVisitList
        Description : This method is used to load ddlcVisit dropdown
        Author : PY
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetCriteriaVisitList()
        {
            DataTable ldtblVisit = null;
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();

                ldtblVisit = objRandom.GetRandomCriteriaVisitList(strTrialName);
                ddlcVisit.DataSource = ldtblVisit;
                ddlcVisit.DataValueField = "VISITID";
                ddlcVisit.DataTextField = "VISITNAME";
                ddlcVisit.DataBind();
                ddlcVisit.Items.Insert(0, new ListItem("", ""));
                ddlcVisit.SelectedIndex = 0;
            }
            catch (Exception)
            {

            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCriteriaSectionList
        Description : This method is used to load ddlcsection dropdown
        Author : PY
        Arguments : pstrVisitid
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetCriteriaSectionList(string pstrVisitid)
        {
            DataTable ldtblSection = null;
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                ldtblSection = objRandom.GetRandomCriteriaSectionList(strTrialName, pstrVisitid);
                ddlcSection.DataSource = ldtblSection;
                ddlcSection.DataValueField = "SECTIONID";
                ddlcSection.DataTextField = "SECTIONLABEL";
                ddlcSection.DataBind();
                ddlcSection.Items.Insert(0, new ListItem("", ""));
                ddlcSection.SelectedIndex = 0;
            }
            catch (Exception)
            {

            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCriteriaVisitList
        Description : This method is used to load ddlcfield dropdown
        Author : PY
        Arguments : pstrSectionid
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetCriteriaFieldList(string pstrSectionid)
        {
            DataTable ldtblField = null;
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                ldtblField = objRandom.GetRandomCriteriaFieldList(strTrialName, pstrSectionid);
                ddlcField.DataSource = ldtblField;
                ddlcField.DataValueField = "FIELDID";
                ddlcField.DataTextField = "FIELDLABEL";
                ddlcField.DataBind();
                ddlcField.Items.Insert(0, new ListItem("", ""));
                ddlcField.SelectedIndex = 0;
            }
            catch (Exception)
            {

            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCriteriaVisitList
        Description : This method is used to load ddlcValue dropdown
        Author : PY
        Arguments : pstrSectionid,pstrFieldid
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetCriteriaCodeValueList(string pstrSectionid, string pstrFieldid)
        {
            DataTable ldtblCodeValue = null;
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                ldtblCodeValue = objRandom.GetRandomCriteriaCodeValueList(strTrialName, pstrSectionid, pstrFieldid.Split('|')[0]);
                ddlcValue.DataSource = ldtblCodeValue;
                ddlcValue.DataValueField = "CODEVALUE";
                ddlcValue.DataTextField = "CODENAME";
                ddlcValue.DataBind();
                ddlcValue.Items.Insert(0, new ListItem("", ""));
                ddlcValue.SelectedIndex = 0;
            }
            catch (Exception)
            {

            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ddlcVisit_SelectedIndexChanged
        Description : This method is used to load ddlcsection dropdown
        Author : PY
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void ddlcVisit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcSection.Items.Count > 0)
                ddlcSection.Items.Clear();
            if (ddlcField.Items.Count > 0)
                ddlcField.Items.Clear();
            if (ddlcValue.Items.Count > 0)
                ddlcValue.Items.Clear();

            if (ddlcVisit.SelectedIndex > 0)
            {
                GetCriteriaSectionList(ddlcVisit.SelectedItem.Value);
            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ddlcSection_SelectedIndexChanged
        Description : This method is used to load ddlcfield dropdown
        Author : PY
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void ddlcSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcField.Items.Count > 0)
                ddlcField.Items.Clear();
            if (ddlcValue.Items.Count > 0)
                ddlcValue.Items.Clear();
            if (ddlcSection.SelectedIndex > 0)
            {
                GetCriteriaFieldList(ddlcSection.SelectedItem.Value);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ddlcField_SelectedIndexChanged
        Description : This method is used to load ddlcValue dropdown
        Author : PY
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void ddlcField_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcValue.Items.Count > 0)
                ddlcValue.Items.Clear();
            if (ddlcField.SelectedIndex > 0)
            {
                GetCriteriaCodeValueList(ddlcSection.SelectedItem.Value, ddlcField.SelectedItem.Value);
            }
        }

        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : CriteriaList
    Description : This method is used to return Criteria grid
    Author : PY
    Arguments : N/A
    Returns : DataTable
    --------------------------------------------------------------------------------------------------------------------------------
    */
        protected DataTable CriteriaList()
        {
            //Create a new DataTable.
            DataTable ldtblCriteriaList = new DataTable("Criteria");
            ldtblCriteriaList.Columns.Add("VISITID");
            ldtblCriteriaList.Columns.Add("SECTIONID");
            ldtblCriteriaList.Columns.Add("FIELDID");
            ldtblCriteriaList.Columns.Add("FIELDNAME");
            ldtblCriteriaList.Columns.Add("CODELISTNAME");
            ldtblCriteriaList.Columns.Add("CODEVALUE");
            if (ddlcValue.SelectedIndex > 0)
            {
            ldtblCriteriaList.Rows.Add();
            ldtblCriteriaList.Rows[0]["VISITID"] = ddlcVisit.SelectedItem.Value;
            ldtblCriteriaList.Rows[0]["SECTIONID"] = ddlcSection.SelectedItem.Value;
            ldtblCriteriaList.Rows[0]["FIELDID"] = ddlcField.SelectedItem.Value.Split('|')[0];
            ldtblCriteriaList.Rows[0]["FIELDNAME"] = ddlcField.SelectedItem.Value.Split('|')[1];

            ldtblCriteriaList.Rows[0]["CODELISTNAME"] = ddlcValue.SelectedItem.Value.Split('|')[0];
            ldtblCriteriaList.Rows[0]["CODEVALUE"] = ddlcValue.SelectedItem.Value.Split('|')[1];
            }
            return ldtblCriteriaList;
        }
        #endregion
    }
}