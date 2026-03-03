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
    public partial class MatchSDTMCodeValue : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strClientID = string.Empty;
        public DataTable dtblsdtmCodeMapped = null;
        public DataTable dtblSDTMCodeValuelist = null;
        int intTotalRecords = 0;        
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
       Author : vasanth
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                if (Request.QueryString["TrialCodeListName"] != null)
                    ViewState["TrialCodeListName"] = Request.QueryString["TrialCodeListName"].ToString();
                if (Request.QueryString["SDTMCodeListName"] != null)
                    ViewState["SDTMCodeListName"] = Request.QueryString["SDTMCodeListName"].ToString();
                if (Request.QueryString["CodeID"] != null)
                    ViewState["CodeID"] = Request.QueryString["CodeID"].ToString();
                if (Request.QueryString["ExtensibleStatus"] != null)
                    ViewState["ExtensibleStatus"] = Request.QueryString["ExtensibleStatus"].ToString();
                if (Request.QueryString["MappedStatusId"] != null)
                    hinhMappedStatusId.Value = Request.QueryString["MappedStatusId"].ToString();
                strLanguage = Session["Language"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                lblStatusMsg.Text = "";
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
            string[] strarrResourceId = new string[6];
            strarrResourceId[0] = "RES_LBL_TrialCodeListValue";
            strarrResourceId[1] = "RES_LBL_SDTMCodeListValue";
            strarrResourceId[2] = "RES_MSG_NOCODELISTVALUEMAPPING";
            strarrResourceId[3] = "RES_LBL_UPDATE";
            strarrResourceId[4] = "RES_LBL_ROWSUPDATEDSUCCESSFULLY";
            strarrResourceId[5] = "RES_LBL_CODEVALTITLE";
            using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId))
            {
                ViewState["TrialCodeListValue"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["SDTMCodeListValue"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["NoSection"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SAVE"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdUpdate.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblCodeValTitle.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
            }
        }
        #endregion
        protected void dbgGridDataList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    //label
                    Label lblTrialCodeListValueHeader = (Label)e.Row.Cells[0].FindControl("lblTrialCodeListValueHeader");
                    Label lblSDTMCodeListValueHeader = (Label)e.Row.Cells[1].FindControl("lblSDTMCodeListValueHeader");
                    lblTrialCodeListValueHeader.Text = ViewState["TrialCodeListValue"].ToString();
                    lblSDTMCodeListValueHeader.Text = ViewState["SDTMCodeListValue"].ToString();

                }
                else if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    #region Declaration of control
                    //label
                    Label lblTrialCodeListValue = (Label)e.Row.Cells[0].FindControl("lblTrialCodeListValue");                    
                    //DropDownList
                    DropDownList ddlSDTMCodeListValue = (DropDownList)e.Row.Cells[1].FindControl("ddlSDTMCodeListValue");   
                    //hiddenfield
                    HiddenField hinhSDTMCodeListValue = (HiddenField)e.Row.Cells[1].FindControl("hinhSDTMCodeListValue");
                    #endregion
                    #region Assigning and adding attributes to control

                    lblTrialCodeListValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODELISTVALUE")).Trim();
                    ddlSDTMCodeListValue.DataTextField = "SDTMCODELISTVALUE";
                    ddlSDTMCodeListValue.DataValueField = "SDTMCODELISTVALUE";
                    ddlSDTMCodeListValue.DataSource = dtblSDTMCodeValuelist;
                    ddlSDTMCodeListValue.DataBind();
                    ddlSDTMCodeListValue.Items.Insert(0, new ListItem(String.Empty, String.Empty));

                    if (dtblsdtmCodeMapped.Rows.Count != 0)
                    {
                        List<string> lstSDTMCodeValuelist = dtblsdtmCodeMapped.AsEnumerable().Where(r => r.Field<string>("TrialCodeListValue").Trim() == lblTrialCodeListValue.Text.Trim()).Where(r => r.Field<string>("SDTMCodeListValue") != null).Select(a => a.Field<string>("SDTMCodeListValue").ToString()).ToList();
                        string lstrSDTMCodeName = lstSDTMCodeValuelist.Count() > 0 ? lstSDTMCodeValuelist[0] : "";
                        ddlSDTMCodeListValue.SelectedValue = ddlSDTMCodeListValue.Items.FindByValue(lstrSDTMCodeName) != null ? lstrSDTMCodeName : "";
                        hinhSDTMCodeListValue.Value = ddlSDTMCodeListValue.SelectedValue;
                    }
                    if (ddlSDTMCodeListValue.SelectedValue.Trim() != string.Empty)
                    {
                        lblTrialCodeListValue.Style.Add("color", "green");
                    }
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
        private void GetGridDataList()
        {
            DataSet dsSection = null;
            DataTable dtblTrials = null;
            string strResourceDesc = string.Empty;            
            string lstrTrtName = string.Empty;
            bool bMapstatus = false;
            try
            {              
                SectionManagement objSection = new SectionManagement();
                dsSection = objSection.GetCodeListValueMapping(strTrialName, ViewState["TrialCodeListName"].ToString(), ViewState["SDTMCodeListName"].ToString(), ViewState["CodeID"].ToString(), ref intTotalRecords, ref bMapstatus);
                dtblTrials = dsSection.Tables[0];
                dtblsdtmCodeMapped = dsSection.Tables[1];
                ViewState["dtSDTMCodevalueMap"] = dtblsdtmCodeMapped;
                dtblSDTMCodeValuelist = dsSection.Tables[2];
                ViewState["dtblSDTMCodeValuelist"] = dtblSDTMCodeValuelist;
                ViewState["intTotalRecords"] = intTotalRecords;
                hinhbStatus.Value = bMapstatus == true ? "true" : "false";
                if (dtblTrials != null)
                {                   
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
        protected void cmdUpdate_Click(object sender, EventArgs e)
        {            
            DataTable dtUpdateSDTMCodevalueMap = (DataTable)ViewState["dtSDTMCodevalueMap"];
            DataTable dtUpdateSDTMCodevalueMapchange = dtUpdateSDTMCodevalueMap.Clone();
            dtblSDTMCodeValuelist = (DataTable)ViewState["dtblSDTMCodeValuelist"];
            bool bMapStatuschange=false;
            int count = dbgGridDataList.Rows.Count;
            for (int irowcount = 0; irowcount < count; irowcount++)
            {
                //Grid Code List Value
                Label lblTrialCodeListValue = (Label)dbgGridDataList.Rows[irowcount].Cells[0].FindControl("lblTrialCodeListValue");
                DropDownList ddlSDTMCodeListValue = (DropDownList)dbgGridDataList.Rows[irowcount].Cells[1].FindControl("ddlSDTMCodeListValue");
                HiddenField hinhSDTMCodeListValue = (HiddenField)dbgGridDataList.Rows[irowcount].Cells[1].FindControl("hinhSDTMCodeListValue");
               if (ddlSDTMCodeListValue.SelectedValue != hinhSDTMCodeListValue.Value || ViewState["ExtensibleStatus"].ToString().ToUpper() == "NO")
                {
                    string lsCodeSubValue =ddlSDTMCodeListValue.SelectedValue!=string.Empty? dtblSDTMCodeValuelist.AsEnumerable().Where(r => r.Field<string>("SDTMCODELISTVALUE").Trim() == ddlSDTMCodeListValue.SelectedValue).Select(a => a.Field<string>("SDTMCODESUBMISSIONVALUE").ToString()).ToList()[0]:string.Empty;
                    DataRow[] drow = dtUpdateSDTMCodevalueMap.Select("TrialCodeListValue='" + lblTrialCodeListValue.Text.Trim() + "'");
                    drow[0]["SDTMCodeListValue"] = ddlSDTMCodeListValue.SelectedValue;
                    drow[0]["SDTMCodeSubmissionValue"] = lsCodeSubValue;
                    drow[0]["Status"] = ddlSDTMCodeListValue.SelectedValue!=string.Empty?1:0;
                    dtUpdateSDTMCodevalueMapchange.Rows.Add(drow[0].ItemArray);
                    if (ddlSDTMCodeListValue.SelectedValue == string.Empty && bMapStatuschange==false)
                        bMapStatuschange = true;
                }
            }
            if (ViewState["ExtensibleStatus"].ToString().ToUpper() == "NO")
            {
                int RowExisitCount = dtUpdateSDTMCodevalueMapchange.AsEnumerable().Where(r => r.Field<int>("Status") == 0).Count();
                if (RowExisitCount > 0 && RowExisitCount < dtUpdateSDTMCodevalueMapchange.Rows.Count)
                {
                    for (int lstRowindex = 0; lstRowindex < dtUpdateSDTMCodevalueMapchange.Rows.Count; lstRowindex++)
                    {
                        dtUpdateSDTMCodevalueMapchange.Rows[lstRowindex]["Status"] = 0;
                    }
                }
            }
            if (dtUpdateSDTMCodevalueMapchange.Rows.Count > 0)
            {
                SectionManagement objSection = new SectionManagement();
                bool lbUpdateStatus=objSection.UpdateSDTMCodeValueMapped(strTrialName, dtUpdateSDTMCodevalueMapchange, bMapStatuschange,Convert.ToInt16(ViewState["intTotalRecords"]));
                lblStatusMsg.Text=lbUpdateStatus.Equals(true)?ViewState["RES_LBL_ROWSUPDATEDSUCCESSFULLY"].ToString():"";
                ScriptManager.RegisterClientScriptBlock(this.Page, typeof(Page), "script", "window.setTimeout(function() { document.getElementById('" + lblStatusMsg.ClientID + "').style.display = 'none' },3000);", true);
                GetGridDataList();
            }

        }
    }
}