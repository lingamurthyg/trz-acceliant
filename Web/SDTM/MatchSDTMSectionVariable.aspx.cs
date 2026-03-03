/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : SDTM
File Name : MatchSDTMSectionVariable.aspx.cs
Type : User Interface 
Description : This page is used for Section Variable Mapping
Author : Vasanth.M 
Copyright : Trianz
Current Version : 0.00
Created on : 24-Jan-2017
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author            ChangeDescription
--------------------------------------------------------------------------------------------------------------------------------
*/
using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Acceliant.SDTM
{
    public partial class MatchSDTMSectionVariable : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public DataTable dtblsdtmSecVariableMapped = null;
        public DataTable dtblSDTMSecVariablelist = null;
        public DataTable dtblSDTMVariableGrouplist = null;
        public DataTable dtblSDTMSectionOrigin = null;
        public DataTable dtblSDTMSectionRole = null;
        public DataTable dtblSDTMSectionCore = null;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {                
                Localization();
                GetGridDataList();                
            }
            
        }
        #region Initialize
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : Initialize
Description : This method is used to Initialize all the entry level variables and controls
Author : Vasanth M
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void Initialize()
        {
            try
            {
                if (Request.QueryString["TrialSectionName"] != null)
                    ViewState["TrialSectionName"] = Request.QueryString["TrialSectionName"].ToString();
                if (Request.QueryString["SDTMSectionName"] != null)
                {
                    ViewState["SDTMSectionName"] = Request.QueryString["SDTMSectionName"].ToString();
                    Session["SDTMSectionName"] = Request.QueryString["SDTMSectionName"].ToString();
                }
                if (Request.QueryString["CodeID"] != null)
                    ViewState["CodeID"] = Request.QueryString["CodeID"].ToString();
                if (Request.QueryString["SDTMMAPPEDSTATUS"] != null)
                    ViewState["SDTMMAPPEDSTATUS"] = Request.QueryString["SDTMMAPPEDSTATUS"].ToString();
                if (Request.QueryString["VersionId"] != null)
                    ViewState["VersionId"] = Request.QueryString["VersionId"].ToString();
                if (Request.QueryString["MappedStatusId"] != null)
                    hinhMappedStatusId.Value = Request.QueryString["MappedStatusId"].ToString();
                strLanguage = Session["Language"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                lblStatusMsg.Text = "";
                cmdUpdate.Attributes.Add("onclick", "javascript:return fcnCheck('"+dbgGridDataList.ClientID+"');");
                GetDatatablefromConfigXML(strTrialName, "SDTMSectionOrigin", ref dtblSDTMSectionOrigin);
                GetDatatablefromConfigXML(strTrialName, "SDTMSectionRole", ref dtblSDTMSectionRole);
                GetDatatablefromConfigXML(strTrialName, "SDTMSectionCore", ref dtblSDTMSectionCore);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }
        #endregion
        #region Localization
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : Localization
      Description : This Method is used to assign localized text for controls and alerts
      Author : VASANTH M
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string[] strarrResourceId = new string[20];
            strarrResourceId[0] = "RES_LBL_TrialSectionVariable";
            strarrResourceId[1] = "RES_LBL_SDTMSectionVariable";
            strarrResourceId[2] = "RES_LBL_UPDATE";
            strarrResourceId[3] = "RES_LBL_ROWSUPDATEDSUCCESSFULLY";
            strarrResourceId[4] = "RES_LBL_SectionVariableTITLE";
            strarrResourceId[5] = "RES_MSG_INVALIDSDTMSECTIONLENGTH";
            strarrResourceId[6] = "RES_LBL_COMMENT";
            strarrResourceId[7] = "RES_LBL_SDTM_Origin";
            strarrResourceId[8] = "RES_LBL_SDTM_Role";
            strarrResourceId[9] = "RES_LBL_Variable_Group";
            strarrResourceId[10] = "RES_LBL_Vertical_Group";
            strarrResourceId[11] = "RES_LBL_Code_Value";
            strarrResourceId[12] = "RES_LBL_SDTM_Core";
            strarrResourceId[13] = "RES_MSG_INVALIDSDTMCodelist";
            strarrResourceId[14] = "RES_MSG_INVALIDZeroGrouping";
            strarrResourceId[15] = "RES_MSG_INVALIDSDTMGroupingLength";
            strarrResourceId[16] = "RES_LBL_VariableLabel";
            strarrResourceId[17] = "RES_LBL_Type";
            strarrResourceId[18] = "RES_LBL_ControlledTerms";
            strarrResourceId[19] = "RES_LBL_Description";
            
            using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
            {
                ViewState["TrialSectionVariable"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["SDTMSectionVariable"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_UPDATE"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdUpdate.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblCodeValTitle.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString()+" - " + ViewState["SDTMSectionName"].ToString();
                hinhValidstringlength.Value = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_Comment"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SDTM_Origin"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                 ViewState["RES_LBL_SDTM_Role"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_Variable_Group"]= dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_Vertical_Group"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_Code_Value"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SDTM_Core"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                hinhValidCodelist.Value=dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                hinhValidZeroGrouping.Value=dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                hinhValidGroupingLength.Value = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                hinhVariableLabel.Value= dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
            hinhTypeLabel.Value= dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
            hinhControlledTermsLabel.Value= dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
            hinhDescriptionLabel.Value = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
            }
        }
        #endregion
        protected void dbgGridDataList_RowCommand(object sender, GridViewCommandEventArgs e)
        {

        }
        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    //label
                    Label lblTrialSecVariableHeader = (Label)e.Row.Cells[0].FindControl("lblTrialSecVariableHeader");
                    Label lblSDTMSecVariableHeader = (Label)e.Row.Cells[1].FindControl("lblSDTMSecVariableHeader");                    
                    Label lblSDTMSecOriginHeader = (Label)e.Row.Cells[2].FindControl("lblSDTMSecOriginHeader");
                    Label lblSDTMSecRoleHeader = (Label)e.Row.Cells[3].FindControl("lblSDTMSecRoleHeader");                    
                    Label lblSDTMVariableGroupHeader = (Label)e.Row.Cells[4].FindControl("lblSDTMVariableGroupHeader");
                    Label lblCodeListValueHeader = (Label)e.Row.Cells[5].FindControl("lblCodeListValueHeader");
                    Label lblSDTMVerticalGroupHeader = (Label)e.Row.Cells[6].FindControl("lblSDTMVerticalGroupHeader");
                    Label lblSDTMSecCommentHeader = (Label)e.Row.Cells[7].FindControl("lblSDTMSecCommentHeader");
                    Label lblSDTMSecCoreHeader = (Label)e.Row.Cells[8].FindControl("lblSDTMSecCoreHeader");
                    
                    lblTrialSecVariableHeader.Text = ViewState["TrialSectionVariable"].ToString();
                    lblSDTMSecVariableHeader.Text = ViewState["SDTMSectionVariable"].ToString();
                    lblSDTMSecOriginHeader.Text = ViewState["RES_LBL_SDTM_Origin"].ToString();
                    lblSDTMSecRoleHeader.Text = ViewState["RES_LBL_SDTM_Role"].ToString();
                    lblSDTMSecCommentHeader.Text = ViewState["RES_LBL_Comment"].ToString();
                    lblSDTMVariableGroupHeader.Text = ViewState["RES_LBL_Variable_Group"].ToString();
                    lblSDTMVerticalGroupHeader.Text = ViewState["RES_LBL_Vertical_Group"].ToString();
                    lblCodeListValueHeader.Text=ViewState["RES_LBL_Code_Value"].ToString();
                    lblSDTMSecCoreHeader.Text = ViewState["RES_LBL_SDTM_Core"].ToString();

                }
                else if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    #region Declaration of control
                    //label
                    Label lblTrialSecVariable = (Label)e.Row.Cells[0].FindControl("lblTrialSecVariable");
                    Label CodelistIdentify = (Label)e.Row.Cells[0].FindControl("CodelistIdentify");
                    
                    //DropDownList
                    DropDownList ddlSDTMSectionVariable = (DropDownList)e.Row.Cells[1].FindControl("ddlSDTMSectionVariable");
                    DropDownList ddlSDTMSectionOrigin = (DropDownList)e.Row.Cells[2].FindControl("ddlSDTMSectionOrigin");
                    DropDownList ddlSDTMSectionRole = (DropDownList)e.Row.Cells[3].FindControl("ddlSDTMSectionRole");
                    DropDownList ddlSDTMSVariableGroup = (DropDownList)e.Row.Cells[4].FindControl("ddlSDTMSVariableGroup");
                    DropDownList ddlCodelistValue = (DropDownList)e.Row.Cells[5].FindControl("ddlCodelistValue");
                    DropDownList ddlSDTMSectionCore = (DropDownList)e.Row.Cells[8].FindControl("ddlSDTMSectionCore");
                        
                    //hiddenfield
                    HiddenField hinhSDTMSecVariable = (HiddenField)e.Row.Cells[1].FindControl("hinhSDTMSecVariable");
                    HiddenField hinhSDTMSecOrigin = (HiddenField)e.Row.Cells[2].FindControl("hinhSDTMSecOrigin");
                    HiddenField hinhSDTMSecRole = (HiddenField)e.Row.Cells[3].FindControl("hinhSDTMSecRole");
                    HiddenField hinhSDTMVariableGroup = (HiddenField)e.Row.Cells[4].FindControl("hinhSDTMVariableGroup");
                    HiddenField hinhCodelistValue = (HiddenField)e.Row.Cells[5].FindControl("hinhCodelistValue");
                    HiddenField hinhSDTMVerticalGroup = (HiddenField)e.Row.Cells[6].FindControl("hinhSDTMVerticalGroup");
                    HiddenField hinhSDTMSecComment = (HiddenField)e.Row.Cells[7].FindControl("hinhSDTMSecComment");
                    HiddenField hinhSDTMSecCore = (HiddenField)e.Row.Cells[8].FindControl("hinhSDTMSecCore");
                
                        
                    //textbox
                    TextBox txtSdtmSecVariable = (TextBox)e.Row.Cells[1].FindControl("txtSdtmSecVariable");
                    TextBox txtSDTMSVerticalGroup = (TextBox)e.Row.Cells[6].FindControl("txtSDTMSVerticalGroup");
                    TextBox txtSdtmComment = (TextBox)e.Row.Cells[7].FindControl("txtSdtmComment");

                    ddlSDTMSectionVariable.Attributes.Add("onChange", "DisplayTexts('" + txtSdtmSecVariable.ClientID + "','" + ddlSDTMSectionVariable.ClientID + "','" + ddlSDTMSectionRole.ClientID + "','" + hinhSDTMSecRole.ClientID + "','" + ddlSDTMSectionCore.ClientID + "','" + hinhSDTMSecCore.ClientID + "');");
                    ddlSDTMSectionVariable.Style.Add("Height", "21.5px");
                    #endregion
                    #region Assigning and adding attributes to control

                    lblTrialSecVariable.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TrialSecVariableName")).Trim();

                    
                    ddlSDTMSectionOrigin.DataSource = dtblSDTMSectionOrigin;
                    ddlSDTMSectionOrigin.DataTextField = "SDTMSectionOrigin_text";
                    ddlSDTMSectionOrigin.DataValueField = "SDTMSectionOrigin_text";
                    ddlSDTMSectionOrigin.DataBind();
                    ddlSDTMSectionOrigin.Items.Insert(0, new ListItem("", ""));

                    ddlSDTMSectionRole.DataSource = dtblSDTMSectionRole;
                    ddlSDTMSectionRole.DataTextField = "SDTMSectionRole_text";
                    ddlSDTMSectionRole.DataValueField = "SDTMSectionRole_text";
                    ddlSDTMSectionRole.DataBind();
                    ddlSDTMSectionRole.Items.Insert(0, new ListItem("", ""));

                    ddlSDTMSectionCore.DataSource = dtblSDTMSectionCore;
                    ddlSDTMSectionCore.DataTextField = "SDTMSectionCore_text";
                    ddlSDTMSectionCore.DataValueField = "SDTMSectionCore_text";
                    ddlSDTMSectionCore.DataBind();
                    ddlSDTMSectionCore.Items.Insert(0, new ListItem("", ""));
                    
                    if (ViewState["SDTMMAPPEDSTATUS"].ToString()!="0")
                    {
                    ddlSDTMSectionVariable.DataTextField = "SDTMSECVARIABLE";
                    ddlSDTMSectionVariable.DataValueField = "OriginRole";
                    ddlSDTMSectionVariable.DataSource = dtblSDTMSecVariablelist;
                    ddlSDTMSectionVariable.DataBind();
                    ddlSDTMSectionVariable.Items.Insert(0, new ListItem(String.Empty, "||"));
                    }
                    ddlSDTMSVariableGroup.DataTextField = "SDTMCODELISTNAME";
                    ddlSDTMSVariableGroup.DataValueField = "SDTMCODELISTNAME";
                    ddlSDTMSVariableGroup.DataSource = dtblSDTMVariableGrouplist;
                    ddlSDTMSVariableGroup.DataBind();
                    ddlSDTMSVariableGroup.Items.Insert(0, new ListItem(String.Empty, String.Empty));

                    txtSdtmSecVariable.Attributes.Add("onkeyup", "javascript:return EnableOriginRole('" + txtSdtmSecVariable.ClientID + "','" + ddlSDTMSectionVariable.ClientID + "','" + ddlSDTMSectionRole.ClientID + "','" + hinhSDTMSecRole.ClientID + "','" + ddlSDTMSectionCore.ClientID + "','" + hinhSDTMSecCore.ClientID + "');");

                    if (dtblsdtmSecVariableMapped.Rows.Count != 0)
                    {
                        string[][] lstArrSDTMCode = dtblsdtmSecVariableMapped.Rows.OfType<DataRow>().Where(r => r.Field<string>("TrialSecVariableName").Trim() == lblTrialSecVariable.Text.Trim()).Where(r => r.Field<string>("SDTMSecVariableName") != null).Select(x => new string[] { x.Field<string>("SDTMSecVariableName").ToString(), x.Field<string>("Origin").ToString(), x.Field<string>("Role").ToString(), x.Field<string>("Comments").ToString(), x.Field<string>("VariableGroup").ToString(), x.Field<string>("Core").ToString(), x.Field<int>("VerticalGroup").ToString(), x.Field<string>("CodeSubmissionValue").ToString(), x.Field<string>("CodeList").ToString() }).ToArray();
                       
                       
                            int iArrCount= lstArrSDTMCode.Count();
                            string lstrSDTMCodeName = iArrCount > 0 ? lstArrSDTMCode[0][0] : "";
                            string lstrSDTMOrigin = iArrCount > 0 ? lstArrSDTMCode[0][1] : "";
                            string lstrSDTMRole = iArrCount > 0 ? lstArrSDTMCode[0][2] : "";
                            string lstrSDTMComments = iArrCount > 0 ? lstArrSDTMCode[0][3] : "";
                            string lstrSDTMVariableGroup=iArrCount > 0 ? lstArrSDTMCode[0][4] : "";
                            string lstrCore = iArrCount > 0 ? lstArrSDTMCode[0][5] : "";
                            string lstrVerticalGroup = iArrCount > 0 ? lstArrSDTMCode[0][6] : "";
                            string lstrCodelist = iArrCount > 0 ? lstArrSDTMCode[0][7] : "";
                            string lstrAllFieldCodeList = iArrCount > 0 ? lstArrSDTMCode[0][8] : "";
                            string lstrSDTMOriginRole = lstrSDTMCodeName + "|" + lstrSDTMRole + "|" + lstrCore;
                            ddlSDTMSectionVariable.SelectedValue = ddlSDTMSectionVariable.Items.FindByValue(lstrSDTMOriginRole) != null ? lstrSDTMOriginRole : "";
                            txtSdtmSecVariable.Text = lstrSDTMCodeName;
                            hinhSDTMSecVariable.Value = lstrSDTMCodeName;

                            ddlSDTMSectionOrigin.SelectedValue = ddlSDTMSectionOrigin.Items.FindByValue(lstrSDTMOrigin) != null ? lstrSDTMOrigin : "";
                            hinhSDTMSecOrigin.Value=ddlSDTMSectionOrigin.SelectedValue;
                            ddlSDTMSectionRole.SelectedValue = ddlSDTMSectionRole.Items.FindByValue(lstrSDTMRole) != null ? lstrSDTMRole : "";
                            hinhSDTMSecRole.Value=ddlSDTMSectionRole.SelectedValue;
                            txtSdtmComment.Text=lstrSDTMComments;
                            hinhSDTMSecComment.Value=lstrSDTMComments;
                            ddlSDTMSectionCore.SelectedValue = ddlSDTMSectionCore.Items.FindByValue(lstrCore) != null ? lstrCore : "";
                            hinhSDTMSecCore.Value=lstrCore;
                            ddlSDTMSVariableGroup.SelectedValue = ddlSDTMSVariableGroup.Items.FindByValue(lstrSDTMVariableGroup) != null ? lstrSDTMVariableGroup : "";
                            hinhSDTMVariableGroup.Value = ddlSDTMSVariableGroup.SelectedValue;
                            
                        string selectedVariableGroup= ddlSDTMSVariableGroup.SelectedValue;
                        if(selectedVariableGroup!=string.Empty)
                        {
                            SectionManagement objSection = new SectionManagement();
                            DataTable dtCodelistvalue=objSection.GetCodeListValue(strTrialName,selectedVariableGroup);
                            ddlCodelistValue.DataTextField = "SDTMCODELISTVALUE";
                            ddlCodelistValue.DataValueField = "SDTMCODESUBMISSIONVALUE";
                            ddlCodelistValue.DataSource = dtCodelistvalue;
                            ddlCodelistValue.DataBind();
                            ddlCodelistValue.Items.Insert(0, new ListItem(String.Empty, String.Empty));
                            ddlCodelistValue.SelectedValue = ddlCodelistValue.Items.FindByValue(lstrCodelist) != null ? lstrCodelist : "";
                            hinhCodelistValue.Value = ddlCodelistValue.SelectedValue;
                        }
                        if (lstArrSDTMCode.Count() == 0)
                        {
                            string[][] lstArrSDTMCode1 = dtblsdtmSecVariableMapped.Rows.OfType<DataRow>().Where(r => r.Field<string>("TrialSecVariableName").Trim() == lblTrialSecVariable.Text.Trim()).Select(x => new string[] {x.Field<int>("VerticalGroup").ToString(), x.Field<string>("CodeList").ToString() }).ToArray();
                            iArrCount = lstArrSDTMCode1.Count();
                            lstrVerticalGroup = iArrCount > 0 ? lstArrSDTMCode1[0][0] : "";
                            lstrAllFieldCodeList = iArrCount > 0 ? lstArrSDTMCode1[0][1] : "";

                        }
                        txtSDTMSVerticalGroup.Text = lstrVerticalGroup;
                        hinhSDTMVerticalGroup.Value = lstrVerticalGroup;
                        if (lstrAllFieldCodeList.ToUpper() != "NONE")
                        {
                            CodelistIdentify.Style.Remove("display");  
                            //CodelistIdentify.Attributes.Add("disabled", "false");
                            ddlSDTMSVariableGroup.Attributes.Add("disabled", "true");
                            ddlCodelistValue.Attributes.Add("disabled", "true");
                        }
                    }
                    if (ddlSDTMSectionVariable.SelectedValue!="||")
                    {
                        ddlSDTMSectionRole.Attributes.Add("disabled", "true");
                        ddlSDTMSectionCore.Attributes.Add("disabled", "true");
                    }
                    
                    if (txtSdtmSecVariable.Text.Trim() != string.Empty && ddlSDTMSectionVariable.SelectedValue.Trim().Split('|')[0] == txtSdtmSecVariable.Text.Trim())
                        lblTrialSecVariable.Style.Add("color", "green");
                    else
                        lblTrialSecVariable.Style.Add("color", "red");
                    #endregion
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #region GetGridDataList
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetGridDataList
Description : This Method is used to get Grid Data
Author : Vasanth M
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetGridDataList()
        {
            DataSet dsSection = null;
            DataTable dtblTrials = null;
            bool bMapstatus = false;
            try
            {
                SectionManagement objSection = new SectionManagement();
                dsSection = objSection.GetSDTMSecVariableMapping(strTrialName, ViewState["TrialSectionName"].ToString(), ViewState["SDTMSectionName"].ToString(), ViewState["CodeID"].ToString(), ViewState["SDTMMAPPEDSTATUS"].ToString(), ViewState["VersionId"].ToString(), ref bMapstatus);
                hinhbStatus.Value = bMapstatus == true ? "true" : "false";
                dtblTrials = dsSection.Tables[0];
                dtblsdtmSecVariableMapped = dsSection.Tables[1];
                ViewState["dtblsdtmSecVariableMapped"] = dtblsdtmSecVariableMapped;
                dtblSDTMSecVariablelist = dsSection.Tables[2];
                dtblSDTMVariableGrouplist = dsSection.Tables[3];
                if (dtblTrials != null)
                {
                    dbgGridDataList.DataSource = dtblTrials;
                    dbgGridDataList.DataBind();
                }
                hinhRoleUpdate.Value = "";
                hinhCoreUpdate.Value = "";
                hinhTriggerRow.Value = "";
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion
        protected void cmdUpdate_Click(object sender, EventArgs e)
        {
            DataTable dtUpdateSDTMSecVariableMap = (DataTable)ViewState["dtblsdtmSecVariableMapped"];
            DataTable dtUpdateSDTMSecVariableMapchange = dtUpdateSDTMSecVariableMap.Clone();
            int count = dbgGridDataList.Rows.Count;
            for (int irowcount = 0; irowcount < count; irowcount++)
            {
                //Grid Code List Value
                //label
                Label lblTrialSecVariable = (Label)dbgGridDataList.Rows[irowcount].Cells[0].FindControl("lblTrialSecVariable");
                //textbox
                TextBox txtSdtmSecVariable = (TextBox)dbgGridDataList.Rows[irowcount].Cells[1].FindControl("txtSdtmSecVariable");
                TextBox txtSDTMSVerticalGroup = (TextBox)dbgGridDataList.Rows[irowcount].Cells[6].FindControl("txtSDTMSVerticalGroup");
                TextBox txtSdtmComment = (TextBox)dbgGridDataList.Rows[irowcount].Cells[7].FindControl("txtSdtmComment");
                //dropdownlist
                DropDownList ddlSDTMSectionVariable = (DropDownList)dbgGridDataList.Rows[irowcount].Cells[1].FindControl("ddlSDTMSectionVariable");
                DropDownList ddlSDTMSectionOrigin = (DropDownList)dbgGridDataList.Rows[irowcount].Cells[2].FindControl("ddlSDTMSectionOrigin");
                DropDownList ddlSDTMSectionRole = (DropDownList)dbgGridDataList.Rows[irowcount].Cells[3].FindControl("ddlSDTMSectionRole");
                DropDownList ddlSDTMSVariableGroup = (DropDownList)dbgGridDataList.Rows[irowcount].Cells[4].FindControl("ddlSDTMSVariableGroup");
                DropDownList ddlCodelistValue = (DropDownList)dbgGridDataList.Rows[irowcount].Cells[5].FindControl("ddlCodelistValue");
                DropDownList ddlSDTMSectionCore = (DropDownList)dbgGridDataList.Rows[irowcount].Cells[8].FindControl("ddlSDTMSectionCore");
                //hidden
                HiddenField hinhSDTMSecVariable = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[1].FindControl("hinhSDTMSecVariable");
                HiddenField hinhSDTMSecOrigin = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[2].FindControl("hinhSDTMSecOrigin");
                HiddenField hinhSDTMSecRole = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[3].FindControl("hinhSDTMSecRole");
                HiddenField hinhSDTMVariableGroup = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[4].FindControl("hinhSDTMVariableGroup");
                HiddenField hinhCodelistValue = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[5].FindControl("hinhCodelistValue");
                HiddenField hinhSDTMVerticalGroup = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[6].FindControl("hinhSDTMVerticalGroup");
                HiddenField hinhSDTMSecComment = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[7].FindControl("hinhSDTMSecComment");
                HiddenField hinhSDTMSecCore = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[8].FindControl("hinhSDTMSecCore");
                int iRoleCompare = hinhRoleUpdate.Value.Split('|').Where(s => string.Compare(irowcount.ToString(), s, true) == 0).Count();
                int iCoreCompare = hinhCoreUpdate.Value.Split('|').Where(s => string.Compare(irowcount.ToString(), s, true) == 0).Count();

                if (txtSdtmSecVariable.Text.Trim().ToUpper() != hinhSDTMSecVariable.Value.ToUpper() || (txtSdtmSecVariable.Text.Trim() != string.Empty && hinhSDTMSecVariable.Value != string.Empty && txtSdtmSecVariable.Text.Trim().ToUpper() == hinhSDTMSecVariable.Value.ToUpper() && (txtSdtmComment.Text.ToUpper().Trim() != hinhSDTMSecComment.Value.ToUpper().Trim() || ddlSDTMSectionOrigin.SelectedValue != hinhSDTMSecOrigin.Value || iRoleCompare > 0 || iCoreCompare>0 || txtSDTMSVerticalGroup.Text.Trim() != hinhSDTMVerticalGroup.Value || ddlSDTMSVariableGroup.SelectedValue != hinhSDTMVariableGroup.Value || ddlCodelistValue.SelectedValue != hinhCodelistValue.Value)))
                {                   
                    DataRow[] drow = dtUpdateSDTMSecVariableMap.Select("TrialSecVariableName='" + lblTrialSecVariable.Text.Trim() + "'");
                    
                    drow[0]["SDTMSecVariableName"] = txtSdtmSecVariable.Text.Trim().ToUpper();                   
                    drow[0]["Origin"] = txtSdtmSecVariable.Text.Trim()!=""?ddlSDTMSectionOrigin.SelectedValue:"";
                    drow[0]["Role"] = txtSdtmSecVariable.Text.Trim()!=""?hinhSDTMSecRole.Value:"";
                    drow[0]["Comments"] = txtSdtmSecVariable.Text.Trim() != "" ? txtSdtmComment.Text : "";
                    drow[0]["VariableGroup"] = txtSdtmSecVariable.Text.Trim() != "" ? ddlSDTMSVariableGroup.SelectedValue : "";
                    drow[0]["VerticalGroup"] = txtSdtmSecVariable.Text.Trim() != "" ? txtSDTMSVerticalGroup.Text.Trim()!=""?txtSDTMSVerticalGroup.Text.Trim():"0" : "0";
                    drow[0]["Core"] = txtSdtmSecVariable.Text.Trim() != "" ? hinhSDTMSecCore.Value : "";
                    drow[0]["CodeSubmissionValue"] = txtSdtmSecVariable.Text.Trim() != "" ? ddlCodelistValue.SelectedValue : "";
                    
                    int intMappingStatus = 0;
                    int intEditedStatus = 0;

                    string lstrSDTMOriginRole = txtSdtmSecVariable.Text.ToUpper() + "|" + hinhSDTMSecRole.Value + "|" + hinhSDTMSecCore.Value;
                    if (ddlSDTMSectionVariable.Items.FindByValue(lstrSDTMOriginRole) != null && ddlSDTMSectionVariable.Items.FindByValue(lstrSDTMOriginRole).Value != string.Empty && ddlSDTMSectionVariable.Items.FindByValue(lstrSDTMOriginRole).Value != "||")
                    {
                        intMappingStatus = 1;
                        intEditedStatus = 0;
                    }
                    else if(txtSdtmSecVariable.Text!=string.Empty)
                    {
                        intMappingStatus = 0;
                        intEditedStatus = 1;
                    }
                    drow[0]["MappedStatus"] = intMappingStatus;
                    drow[0]["EditedStatus"] = intEditedStatus;
                    dtUpdateSDTMSecVariableMapchange.Rows.Add(drow[0].ItemArray);
                }
            }
            if (dtUpdateSDTMSecVariableMapchange.Rows.Count > 0)
            {
                SectionManagement objSection = new SectionManagement();
                bool lbUpdateStatus=objSection.UpdateSDTMSecVariableMapping(strTrialName, dtUpdateSDTMSecVariableMapchange);
                lblStatusMsg.Text = lbUpdateStatus.Equals(true) ? ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"].ToString() : "";
                ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "script", "window.setTimeout(function() { document.getElementById('" + lblStatusMsg.ClientID + "').style.display = 'none' },3000);", true);               
            }
            GetGridDataList();
        }
        #region GetSectionVariableDetails
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetSectionVariableDetails
Description : This web Method is used to get Section Variable Details
Author : Vasanth M
Arguments : SDTMVaraiableName,SDTMCore
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        [WebMethod(enableSession:true)]
        public static string GetSectionVariableDetails(string SDTMVaraiableName, string SDTMCore)
        {           
            if (HttpContext.Current.Session["SDTMSectionName"] != null)
            {
                string strSectionVariable = HttpContext.Current.Session["SDTMSectionName"].ToString();
                SectionManagement objSection = new SectionManagement();
                string strDetails = objSection.GetVariableDetails(SDTMVaraiableName, strSectionVariable, SDTMCore);//ViewState["SDTMSectionName"].ToString()
                if (strDetails.Contains("|"))
                {
                    return strDetails;
                }
            }
            
            return"No Record Found";
        }
        #endregion
        protected void ddlSDTMSVariableGroup_SelectedIndexChanged(object sender, EventArgs e)
        {           
            int rowindex=Convert.ToInt16(hinhTriggerRow.Value);
            Label lblTrialSecVariable = (Label)dbgGridDataList.Rows[rowindex].Cells[0].FindControl("lblTrialSecVariable");
            DropDownList ddlCodelistValue = (DropDownList)dbgGridDataList.Rows[rowindex].Cells[5].FindControl("ddlCodelistValue");
            HiddenField hinhCodelistValue = (HiddenField)dbgGridDataList.Rows[rowindex].Cells[5].FindControl("hinhCodelistValue");
            DropDownList ddlSDTMSVariableGroup = (DropDownList)dbgGridDataList.Rows[rowindex].Cells[4].FindControl("ddlSDTMSVariableGroup");
            ddlCodelistValue.Items.Clear();
            SectionManagement objSection = new SectionManagement();
            DataTable dtCodelistvalue = objSection.GetCodeListValue(strTrialName, ddlSDTMSVariableGroup.SelectedValue);
            ddlCodelistValue.DataTextField = "SDTMCODELISTVALUE";
            ddlCodelistValue.DataValueField = "SDTMCODESUBMISSIONVALUE";
            ddlCodelistValue.DataSource = dtCodelistvalue;
            ddlCodelistValue.DataBind();
            ddlCodelistValue.Items.Insert(0, new ListItem(String.Empty, String.Empty));
            ddlCodelistValue.SelectedValue ="";
            hinhCodelistValue.Value = ddlCodelistValue.SelectedValue;       
        }
        #region GetDatatablefromConfigXML
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetDatatablefromConfigXML
Description : This Method is used to get SDTMSectionOrigin lst from config file
Author : Vasanth M
Arguments : pstrTrialName,pstrTablename
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetDatatablefromConfigXML(string pstrTrialName,string pstrTablename,ref DataTable ddlDataTable)
        {
            try
            {
                Common lobjCommon = new Common();
                XmlDocument lobjXMLDoc = new XmlDocument();
                lobjCommon.GetDataFromConfig(pstrTrialName, ref lobjXMLDoc);
                XmlNodeReader lxmlReader = new XmlNodeReader(lobjXMLDoc);
                DataSet ldsXml = new DataSet();
                ldsXml.ReadXml(lxmlReader);
                ddlDataTable = ldsXml.Tables[pstrTablename];
                
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(pstrTrialName, Ex);
            }
        }
        #endregion
    }
}