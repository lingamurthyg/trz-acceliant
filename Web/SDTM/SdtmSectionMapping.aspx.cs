/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Export
File Name : SdtmSectionMapping.aspx.cs
Type : User Interface 
Description : This page is used for SDTM Section Mapping
Author : Vasanth.M 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jan-2017
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author            ChangeDescription
--------------------------------------------------------------------------------------------------------------------------------
*/

using Acceliant.CoreLibrary;
using Acceliant.DataHandler;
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
    public partial class SdtmSectionMapping : AcceliantMaster.AccSortingPage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public DataTable dtblSdtm = null;
        public DataTable dtblSdtmMapped = null;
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
                Subject objSubject = new Subject();
                int intCount = -1;
                bool status = GetMappedStatus();
                objSubject.IsCRFDeployed(strTrialName, ref intCount);
                if (status & intCount > 0)
                {                    
                    if (!IsPostBack)
                    {
                        LoadFieldlist();
                        ViewState["AdditionalWhereCondition"] = string.Empty;
                        ViewState["SortExpression"] = "ALLSECTIONLIST.SECTIONNAME ASC";
                        dbgGridDataList.Attributes["SortExpression"] = "ALLSECTIONLIST.SECTIONNAME ASC,";
                        Localization();
                        GetGridDataList(1);
                    }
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
                mdtblFieldlist.Columns.Add("MappedStatus");
                mdtblFieldlist.Columns.Add("EditedStatus");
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
         Description : Method is used to get the localized string for globalization
         Author : vasanth
         Arguments : N/A
         Returns : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string[] strarrResourceId = new string[8];
            strarrResourceId[0] = "RES_LBL_SSMSectionName";
            strarrResourceId[1] = "RES_LBL_SSMSdtmMapping";
            strarrResourceId[2] = "RES_MSG_NOSDTMSECTION";
            strarrResourceId[3] = "RES_LBL_ROWSINSERTEDSUCCESSFULLY";
            strarrResourceId[4] = "RES_LBL_ROWSUPDATEDSUCCESSFULLY";
            strarrResourceId[5] = "RES_LBL_EDIT";
            strarrResourceId[6] = "RES_MSG_INVALIDSDTMSECTIONLENGTH";
            strarrResourceId[7] = "RES_LBL_Variable_Mapped_Status";
                        
            using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
            {
                ViewState["SectionName"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["SdtmSectionMap"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["NoSection"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROWSINSERTEDSUCCESSFULLY"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_EDIT"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                hinhValidstringlength.Value = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_Variable_Mapped_Status"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString(); 
            }
            string lstrVersionID = string.Empty;
            SectionManagement objSection = new SectionManagement();
            objSection.GetDeployedVersionID(Session["TrialName"].ToString(), ref lstrVersionID);
            ViewState["VersionID"] = lstrVersionID;
        }
        #endregion
        protected void dbgGridDataList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName.Equals("ImgBtnSave"))
            {
                GridViewRow Row = (GridViewRow)((Control)e.CommandSource).NamingContainer;
                TextBox txtSdtmMapping = (TextBox)Row.Cells[1].FindControl("txtSdtmMapping");
                DropDownList ddlSdtmMapping = (DropDownList)Row.Cells[1].FindControl("ddlSdtmMapping");
                int intMappingStatus = 0;
                int intEditedStatus = 0;              
                if (ddlSdtmMapping.Items.FindByValue(txtSdtmMapping.Text) != null && ddlSdtmMapping.Items.FindByValue(txtSdtmMapping.Text).Value != string.Empty)
                {
                    intMappingStatus = 1;
                    intEditedStatus = 0;
                }
                else if (txtSdtmMapping.Text != string.Empty)
                {
                    intMappingStatus = 0;
                    intEditedStatus = 1;
                }
                Label lblSectionName = (Label)Row.Cells[0].FindControl("lblSectionName");
                mdtblFieldlist = (DataTable)ViewState["Fieldlist"];
                mdtblFieldlist.Rows.Add(lblSectionName.Text.Trim(), txtSdtmMapping.Text.Trim(), intMappingStatus, intEditedStatus);
                Acceliant.CoreLibrary.SectionManagement objSection = new Acceliant.CoreLibrary.SectionManagement();
                bool lbUpdateSDTMstatus = objSection.UpdateSDTMMappedSec(strTrialName, mdtblFieldlist, ViewState["VersionID"].ToString());
                lblStatusMsg.Text = lbUpdateSDTMstatus == true ? ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"].ToString() : "";
                ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "script", "window.setTimeout(function() { document.getElementById('" + lblStatusMsg.ClientID + "').style.display = 'none' },3000);", true);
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
                    Label lblSectionNameHeader = (Label)e.Row.Cells[0].FindControl("lblSectionNameHeader");
                    Label lblSdtmSectionMapHeader = (Label)e.Row.Cells[1].FindControl("lblSdtmSectionMapHeader");
                    Label lblHeaderSave = (Label)e.Row.Cells[2].FindControl("lblHeaderSave");
                    Label lblMappedStatusHeader = (Label)e.Row.Cells[3].FindControl("lblMappedStatusHeader");   
                    lblSectionNameHeader.Text = ViewState["SectionName"].ToString();
                    lblSdtmSectionMapHeader.Text = ViewState["SdtmSectionMap"].ToString();
                    lblHeaderSave.Text = ViewState["RES_LBL_EDIT"].ToString();
                    lblMappedStatusHeader.Text = ViewState["RES_LBL_Variable_Mapped_Status"].ToString();
                   
                }
                else if (e.Row.RowType == DataControlRowType.DataRow)
                {                         
                    #region Declaration of control
                    //label
                    Label lblSectionName = (Label)e.Row.Cells[0].FindControl("lblSectionName");
                    Label lblMappedStatusName = (Label)e.Row.Cells[3].FindControl("lblMappedStatusName");                     
                    //imgbutton
                    ImageButton imgBtnEdit = (ImageButton)e.Row.Cells[2].FindControl("imgBtnEdit");
                    ImageButton imgBtnCancel = (ImageButton)e.Row.Cells[2].FindControl("imgBtnCancel");
                    ImageButton imgBtnSave = (ImageButton)e.Row.Cells[2].FindControl("imgBtnSave");                    
                    //hyperlink
                    LinkButton lnkSectionName = (LinkButton)e.Row.Cells[0].FindControl("lnkSectionName"); 
                    //textbox
                    TextBox txtSdtmMapping = (TextBox)e.Row.Cells[1].FindControl("txtSdtmMapping");
                    //DropDownList
                    DropDownList ddlSdtmMapping = (DropDownList)e.Row.Cells[1].FindControl("ddlSdtmMapping");
                    //hidddenfield
                    HiddenField hinhSdtmSectionMapping = (HiddenField)e.Row.Cells[1].FindControl("hinhSdtmSectionMapping");                   
                    #endregion 
                    #region Assigning and adding attributes to control
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME")).Trim();
                    if (dtblSdtm.Rows.Count > 0)
                    {
                        ddlSdtmMapping.DataTextField = "SDTMSECTIONNAME";
                        ddlSdtmMapping.DataValueField = "SDTMSECTIONNAME";
                        ddlSdtmMapping.DataSource = dtblSdtm;
                        ddlSdtmMapping.DataBind();
                    }
                    imgBtnEdit.Attributes.Add("onclick", "javascript:return btnSaveCancelShow('" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "','" + hinhSdtmSectionMapping.ClientID + "','" + ddlSdtmMapping.ClientID + "','" + txtSdtmMapping.ClientID + "');");
                    imgBtnCancel.Attributes.Add("onclick", "javascript:return btnCanceltoEditShow('" + imgBtnSave.ClientID + "','" + imgBtnCancel.ClientID + "','" + imgBtnEdit.ClientID + "','" + hinhSdtmSectionMapping.ClientID + "','" + txtSdtmMapping.ClientID + "','" + ddlSdtmMapping.ClientID + "','" + lblSectionName .ClientID+ "');");
                    imgBtnSave.Attributes.Add("onclick", "javascript:return btnSavetoEditShow('" + txtSdtmMapping.ClientID + "','" + hinhSdtmSectionMapping.ClientID + "');");
                    ddlSdtmMapping.Attributes.Add("onChange", "DisplayTexts('" + txtSdtmMapping.ClientID + "','" + ddlSdtmMapping.ClientID + "');");
                    ddlSdtmMapping.Style.Add("Height", "21px");        
                    string lstrSDTMCodeId = null;
                    string lstrSDTMMAPPEDSTATUS = null;
                    if (dtblSdtmMapped.Rows.Count != 0)
                    {
                        List<string> lstSDTMCodeNamelist = dtblSdtmMapped.AsEnumerable().Where(r => r.Field<string>("TrialSecName").Trim() == lblSectionName.Text.Trim()).Where(r => r.Field<string>("SDTMSecName") != null).Select(a => a.Field<string>("SDTMSecName").ToString()).ToList();
                        lstrSDTMCodeId = dtblSdtmMapped.AsEnumerable().Where(r => r.Field<string>("TrialSecName").Trim() == lblSectionName.Text.Trim()).Select(a => a.Field<int>("SDTMID").ToString()).ToList()[0];
                        lstrSDTMMAPPEDSTATUS = dtblSdtmMapped.AsEnumerable().Where(r => r.Field<string>("TrialSecName").Trim() == lblSectionName.Text.Trim()).Select(a => a.Field<int>("MAPPEDSTATUS").ToString()).ToList()[0];
                        List<string> lstVariableMapStatuslist = dtblSdtmMapped.AsEnumerable().Where(r => r.Field<string>("TrialSecName").Trim() == lblSectionName.Text.Trim()).Select(a => a.Field<int>("VariableMapStatus").ToString()).ToList();  
                        string lstrSDTMCodeName = lstSDTMCodeNamelist.Count() > 0 ? lstSDTMCodeNamelist[0] : "";
                        ddlSdtmMapping.SelectedValue = ddlSdtmMapping.Items.FindByValue(lstrSDTMCodeName) != null ? lstrSDTMCodeName : "";
                        txtSdtmMapping.Text = lstrSDTMCodeName;
                        hinhSdtmSectionMapping.Value = lstrSDTMCodeName;
                        if (lstVariableMapStatuslist.Count() > 0)
                        {
                            lblMappedStatusName.Text = lstVariableMapStatuslist[0] == "0" ? "Not Mapped" : "Mapped";
                            string lstrcolor = lstVariableMapStatuslist[0] == "0" ? "red" : "green";
                            lblMappedStatusName.Style.Add("color", lstrcolor);
                        }
                    }
                    if (txtSdtmMapping.Text.Trim() != string.Empty && ddlSdtmMapping.SelectedValue.Trim() == txtSdtmMapping.Text.Trim())
                    {
                        lblSectionName.Style.Add("color", "green");
                        txtSdtmMapping.Style.Add("color", "green");
                    }
                    else
                    {
                        lblSectionName.Style.Add("color", "red");
                        txtSdtmMapping.Style.Add("color", "red");
                    }
                    if (txtSdtmMapping.Text.Trim()!=string.Empty)
                    {
                        lnkSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME")).Trim();
                        lnkSectionName.Attributes.Add("onclick", "javascript:return OpenCodeValue('" + lblSectionName.ClientID + "','" + hinhSdtmSectionMapping.ClientID + "','" + lstrSDTMCodeId + "','" + lstrSDTMMAPPEDSTATUS + "','" + ViewState["VersionID"].ToString() + "','" + lblMappedStatusName.ClientID + "');");
                        lnkSectionName.Style.Add("display", "");
                        lnkSectionName.Style.Add("color", ddlSdtmMapping.SelectedValue.Trim() != string.Empty?"green":"red");
                        lblSectionName.Style.Add("display", "none");                        
                    }
                        txtSdtmMapping.Attributes.Add("disabled", "true");
                        ddlSdtmMapping.Attributes.Add("disabled", "true");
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
        Description : To List the Trial Section name
        Author : Vasanth M
        Arguments : pIntCurrentPage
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
                ViewState["AdditionalWhereCondition"]="WHERE VersionID="+ViewState["VersionID"].ToString();
                Acceliant.CoreLibrary.SectionManagement objSection = new Acceliant.CoreLibrary.SectionManagement();
                dsSection = objSection.GetSDTMSectionMappings(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords, ViewState["VersionID"].ToString());
                if (dsSection.Tables.Count > 0)
                {
                    dtblTrials = dsSection.Tables[0];
                    dtblSdtmMapped = dsSection.Tables[1];
                    dtblSdtm = dsSection.Tables[2];
                }
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                ViewState["intTotalRecords"] = intTotalRecords;
                lblTitle.Text = "SDTM Section Mapping List" + " (" + intTotalRecords + ")";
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
        #region GetMappedStatus
        /*
         --------------------------------------------------------------------------------------------------------------------------------
         Function Name : GetMappedStatus
         Description : Method is used to get the Mapped status
         Author : vasanth
         Arguments : N/A
         Returns : N/A
         --------------------------------------------------------------------------------------------------------------------------------
         */
        private bool GetMappedStatus()
        {
            bool bMapstatus = false;
            try
            {
                SectionManagement objSection = new SectionManagement();
                bMapstatus = objSection.MappingCheck();
                return bMapstatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                bMapstatus = false;
                return bMapstatus;
            }
        }
        #endregion
    }
}