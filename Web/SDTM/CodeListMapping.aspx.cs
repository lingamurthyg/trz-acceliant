/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Export
File Name : CodeListMapping.aspx.cs
Type : User Interface 
Description : This page is used for Code List Mapping
Author : Vasanth.M 
Copyright : Trianz
Current Version : 0.00
Created on : 03-Feb-2017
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
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Acceliant.SDTM
{
    public partial class CodeListMapping : AcceliantMaster.AccSortingPage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public DataTable dtblsdtmCodeMapped = null;
        public DataTable dtblCodeNamelist = null;        
        private DataTable mdtblFieldlist = null;
        int intRecPerPage = 0;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    LoadFieldlist();
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "CodeListName ASC";
                    dbgGridDataList.Attributes["SortExpression"] = "CodeListName ASC,";
                    Localization();
                    GetGridDataList(1);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            } 
        }
        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : vasanth
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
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
            lblStatusMsg.Text = "";

        }
        #endregion
        #region LoadFieldlist
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : LoadFieldlist
         Description : This Method is used to Load Field list columns in Datatable
         Author : vasanth
         Arguments : N/A
         Returns : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private void LoadFieldlist()
        {
            try
            {
                mdtblFieldlist = new DataTable();
                mdtblFieldlist.Columns.Add("TrialSecName");
                mdtblFieldlist.Columns.Add("SDTMSecName");
                ViewState["Fieldlist"] = mdtblFieldlist;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
        }
        #endregion
        #region Localization
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Localization
       Description : this  Method is used to get the localized string for globalization
       Author : vasanth
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string[] strarrResourceId = new string[9];
            strarrResourceId[0] = "RES_LBL_CodeListName";
            strarrResourceId[1] = "RES_LBL_CodeListMapping";
            strarrResourceId[2] = "RES_MSG_NOCODELISTMAPPING";
            strarrResourceId[3] = "RES_MSG_NOCHANGESMADEDOT";
            strarrResourceId[4] = "RES_LBL_ROWSINSERTEDSUCCESSFULLY";
            strarrResourceId[5] = "RES_LBL_ROWSUPDATEDSUCCESSFULLY";
            strarrResourceId[6] = "RES_LBL_MappedStatus";
            strarrResourceId[7] = "RES_LBL_EDIT";
            strarrResourceId[8] = "RES_LBL_EXTENSTATUS";

            using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
            {
                ViewState["CodeListName"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["CodeListMapping"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["NoSection"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                hinhNoChangesMadeDot.Value = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROWSINSERTEDSUCCESSFULLY"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["MappedStatus"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_EDIT"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_EXTENSTATUS"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
            }
        }        
        #endregion
        protected void dbgGridDataList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("ImgBtnSave"))
            {
                GridViewRow lgrdvwRow = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                DropDownList ddlSDTMCodeMapping = (DropDownList)lgrdvwRow.Cells[1].FindControl("ddlSDTMCodeMapping");
                Label lblCodeListName = (Label)lgrdvwRow.Cells[0].FindControl("lblCodeListName");
                SectionManagement objSection = new SectionManagement();
                bool lbUpdateSDTMstatus = objSection.UpdateSDTMCodeNameMapped(strTrialName, lblCodeListName.Text.Trim(), ddlSDTMCodeMapping.SelectedValue.Trim());
                lblStatusMsg.Text = lbUpdateSDTMstatus == true ? ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"].ToString() : "";
                ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "script", "window.setTimeout(function() { document.getElementById('" + lblStatusMsg.ClientID + "').style.display = 'none' },4000);", true);
                GetGridDataList(Convert.ToInt16(ViewState["intCurrentPage"]));
            }
        }
        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    //label
                    Label lblCodeListNameHeader = (Label)e.Row.Cells[0].FindControl("lblCodeListNameHeader");
                    Label lblSDTMCodeMapHeader = (Label)e.Row.Cells[1].FindControl("lblSDTMCodeMapHeader");
                    Label lblMappedStatusHeader = (Label)e.Row.Cells[4].FindControl("lblMappedStatusHeader");
                    Label lblHeaderSave = (Label)e.Row.Cells[2].FindControl("lblHeaderSave");
                    Label lblExtensibleStatusHeader = (Label)e.Row.Cells[3].FindControl("lblExtensibleStatusHeader");                    

                    lblCodeListNameHeader.Text = ViewState["CodeListName"].ToString();
                    lblSDTMCodeMapHeader.Text = ViewState["CodeListMapping"].ToString();
                    lblMappedStatusHeader.Text = ViewState["MappedStatus"].ToString();
                    lblHeaderSave.Text = ViewState["RES_LBL_EDIT"].ToString();
                    lblExtensibleStatusHeader.Text = ViewState["RES_LBL_EXTENSTATUS"].ToString();

                }
                else if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    #region Declaration of control
                    //label
                    Label lblCodeListName = (Label)e.Row.Cells[0].FindControl("lblCodeListName");
                    Label lblMappedStatusName = (Label)e.Row.Cells[4].FindControl("lblMappedStatusName");
                    Label lblExtensibleStatusName = (Label)e.Row.Cells[3].FindControl("lblExtensibleStatusName");
                    //imgbutton
                    ImageButton imgBtnEdit = (ImageButton)e.Row.Cells[2].FindControl("imgBtnEdit");
                    ImageButton imgBtnCancel = (ImageButton)e.Row.Cells[2].FindControl("imgBtnCancel");
                    ImageButton imgBtnSave = (ImageButton)e.Row.Cells[2].FindControl("imgBtnSave");
                    //DropDownList
                    DropDownList ddlSDTMCodeMapping = (DropDownList)e.Row.Cells[1].FindControl("ddlSDTMCodeMapping");

                    //hidddenfield
                    HiddenField hinhSDTMCodeMapping = (HiddenField)e.Row.Cells[1].FindControl("hinhSDTMCodeMapping");
                    //hyperlink
                    LinkButton lnkCodeListName = (LinkButton)e.Row.Cells[0].FindControl("lnkCodeListName");

                    #endregion
                    #region Assigning and adding attributes to control
                    lblCodeListName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODELISTNAME")).Trim();
                    imgBtnEdit.Attributes.Add("onclick", "javascript:return btnSaveCancelShow('" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "','" + hinhSDTMCodeMapping.ClientID + "','" + ddlSDTMCodeMapping.ClientID + "');");
                    imgBtnCancel.Attributes.Add("onclick", "javascript:return btnCanceltoEditShow('" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "','" + hinhSDTMCodeMapping.ClientID + "','" + ddlSDTMCodeMapping.ClientID + "');");
                    imgBtnSave.Attributes.Add("onclick", "javascript:return btnSavetoEditShow('" + ddlSDTMCodeMapping.ClientID + "','" + hinhSDTMCodeMapping.ClientID + "');");
                    ddlSDTMCodeMapping.DataTextField = "SDTMCODELISTNAME";
                    ddlSDTMCodeMapping.DataValueField = "SDTMCODELISTNAME";
                    ddlSDTMCodeMapping.DataSource = dtblCodeNamelist;
                    ddlSDTMCodeMapping.DataBind();
                    ddlSDTMCodeMapping.Items.Insert(0, new ListItem(String.Empty, String.Empty));
                    string lstrSDTMCodeId = null;
                    if (dtblsdtmCodeMapped.Rows.Count != 0)
                    {
                       List<string> lstSDTMCodeNamelist = dtblsdtmCodeMapped.AsEnumerable().Where(r => r.Field<string>("TrialCodeListName").Trim() == lblCodeListName.Text.Trim()).Where(r => r.Field<string>("SDTMCodeListName") !=null).Select(a => a.Field<string>("SDTMCodeListName").ToString()).ToList();
                       List<string> lstSDTMCodeStatuslist = dtblsdtmCodeMapped.AsEnumerable().Where(r => r.Field<string>("TrialCodeListName").Trim() == lblCodeListName.Text.Trim()).Select(a => a.Field<int>("Status").ToString()).ToList();
                       lstrSDTMCodeId = dtblsdtmCodeMapped.AsEnumerable().Where(r => r.Field<string>("TrialCodeListName").Trim() == lblCodeListName.Text.Trim()).Select(a => a.Field<int>("CodelistID").ToString()).ToList()[0];
                       string lstrSDTMCodeName = lstSDTMCodeNamelist.Count() > 0 ? lstSDTMCodeNamelist[0] : ""; 
                        if(lstSDTMCodeStatuslist.Count() > 0)
                        {
                            lblMappedStatusName.Text = lstSDTMCodeStatuslist[0] == "0" ? "Not Mapped" : "Mapped";
                            string lstrcolor = lstSDTMCodeStatuslist[0] == "0" ? "red" : "green";
                            lblMappedStatusName.Style.Add("color", lstrcolor);
                        }
                        ddlSDTMCodeMapping.SelectedValue = ddlSDTMCodeMapping.Items.FindByValue(lstrSDTMCodeName) != null ? lstrSDTMCodeName : "";
                    }
                    hinhSDTMCodeMapping.Value = ddlSDTMCodeMapping.SelectedValue;
                    if (ddlSDTMCodeMapping.SelectedValue.Trim() != string.Empty)
                    {                        
                        ddlSDTMCodeMapping.Style.Add("color", "green");
                        lnkCodeListName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODELISTNAME")).Trim();
                        lnkCodeListName.Attributes.Add("onclick", "javascript:return OpenCodeValue('" + lblCodeListName.ClientID + "','" + hinhSDTMCodeMapping.ClientID + "','" + lstrSDTMCodeId + "','" + lblMappedStatusName.ClientID +"','" + lblExtensibleStatusName.ClientID + "');");
                        lnkCodeListName.Style.Add("display", "");
                        lnkCodeListName.Style.Add("color", "green");
                        lblCodeListName.Style.Add("display", "none");
                        lblExtensibleStatusName.Text = dtblCodeNamelist.AsEnumerable().Where(r => r.Field<string>("SDTMCODELISTNAME").Trim() == ddlSDTMCodeMapping.SelectedValue.Trim()).Select(a => a.Field<string>("EXTENSIBLE").ToString()).ToList()[0]; 
                    }
                    ddlSDTMCodeMapping.Attributes.Add("disabled", "true");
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
       Description : This Method is used to get grid data for the trial
       Author : vasanth
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataSet dsSection = null;
            DataTable dtblTrials = null;
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            intStartNum = 0;
            intEndNum = 0;
            string lstrTrtName = string.Empty;
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                SectionManagement objSection = new SectionManagement();
                dsSection = objSection.GetCodeListMappings(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                if(dsSection.Tables.Count>0)
                {
                dtblTrials = dsSection.Tables[0];
                dtblsdtmCodeMapped = dsSection.Tables[1];
                dtblCodeNamelist = dsSection.Tables[2];
                }
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                ViewState["intTotalRecords"] = intTotalRecords;
                lblTitle.Text = "Code Mapping List" + " (" + intTotalRecords + ")";
                if (dtblTrials != null)
                {
                    if (dtblTrials.Rows.Count == 0)
                    {
                        lblStatusMsg.Text = ViewState["NoSection"].ToString();
                    }

                    dbgGridDataList.DataSource = dtblTrials;
                    dbgGridDataList.DataBind();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion
        
    }
}