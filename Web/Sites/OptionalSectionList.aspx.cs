using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Text;
using System.Web.UI.WebControls;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.ExceptionHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Sites
{
    public partial class OptionalSectionList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;

        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        int intCurrentPage = 1;
        int intChecked = 0;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        public string strColor = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {            
            Initialize();
            if (!IsPostBack)
            {
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool lblnStatus = false;
                lblnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!lblnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                ViewState["intCurrentPage"] = intCurrentPage;
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Localization();
                GetOptionalSectionList(1);
            }               
                cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd('" + ViewState["MsgAdd"].ToString() + "');"); 

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : SARANYADEVI G
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strColor = Session["COLOR"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                
                DelMethodWithParam delParam = new DelMethodWithParam(GetOptionalSectionList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (!IsPostBack)
                {
                    if (Request.QueryString["FromPage"] != null)
                        hinhFromPage.Value = Request.QueryString["FromPage"].ToString();
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["SectionIds"] != null)
                        hinhSecIds.Value = Request.QueryString["SectionIds"].ToString();
                    if (hinhSecIds.Value != string.Empty)
                        hinhSecIds.Value = hinhSecIds.Value + ",";
                    if (Request.QueryString["SectionIds"] != null)
                        hinhSecIdsExist.Value = Request.QueryString["SectionIds"].ToString();
                    if (hinhSecIdsExist.Value != string.Empty)
                        hinhSecIdsExist.Value = hinhSecIdsExist.Value + ",";                    
                    if (Request.QueryString["SectionNames"] != null)
                        hinhSecNames.Value = Request.QueryString["SectionNames"].ToString();
                    if (hinhSecNames.Value != string.Empty)
                        hinhSecNames.Value = hinhSecNames.Value + ",";
                    if (Request.QueryString["SelectionMode"] != null)
                        ViewState["SelectionMode"] = Request.QueryString["SelectionMode"].ToString();
                    if (Request.QueryString["imgBtn"] != null)
                        hinhSaveButton.Value = Request.QueryString["imgBtn"].ToString();               
                }
            }
            catch (Exception exInitialize)
            {                
               AccLogHandler.LogPageException(strTrialName, exInitialize);
            }
            finally
            {
            }
        }
        private void Localization()
        {           
            try
            {
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_SECTIONNAME", "RES_LBL_SECTIONLABEL", "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_MSG_DOYOUWANTTOCANCEL", "RES_MSG_SELECTEDSECTIONS", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_ADDSECTIONS" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        ViewState["SectionName"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["SectionLabel"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        dbgOptionalSectionList.Columns[1].HeaderText = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        dbgOptionalSectionList.Columns[2].HeaderText = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        cmdFilter.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        cmdReset.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        cmdAdd.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        ViewState["MsgCancel"] = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                        lblSelectedSections.Text = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        ViewState["NoSections"] = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                        ViewState["MsgAdd"] = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    }
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }         
        }
        private void GetOptionalSectionList(int pIntCurrentPage)
        {
            DataTable ldtblOptionalSections = null;            
            string lstrAdditionalWhere = string.Empty;
            try
            {
                
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                lstrAdditionalWhere = ViewState["AdditionalWhereCondition"].ToString();

                CoreLibrary.Site objSite = new CoreLibrary.Site();
                ldtblOptionalSections = objSite.GetOptionalSectionList(strTrialName, lstrAdditionalWhere,intStartNum,intEndNum, ref intTotalRecords);             
                lblTitle.Text = lblSelectedSections.Text + " : " + intTotalRecords;                
                dbgOptionalSectionList.EmptyDataText = ViewState["NoSections"].ToString();                 
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgOptionalSectionList.DataSource = ldtblOptionalSections;
                dbgOptionalSectionList.DataBind();
                CheckBox chkHeader = (CheckBox)dbgOptionalSectionList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (dbgOptionalSectionList.Rows.Count == 0)
                {                    
                    chkHeader.Checked = false;
                }
                else if (dbgOptionalSectionList.Rows.Count == intChecked)
                {
                    chkHeader.Checked = true;
                }
            }
            catch (Exception ExSiteList)
            {
                AccLogHandler.LogPageException(strTrialName, ExSiteList);
            }
            finally
            {
                if(ldtblOptionalSections!=null)
                    ldtblOptionalSections.Dispose();               
            }
        }

        protected void dbgOptionalSectionList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrSectionIDs = hinhSecIds.Value.TrimEnd(',');
            string[] lstrarrSectionIDs = lstrSectionIDs.Split(',');
            int i = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderSecName = (Label)e.Row.Cells[1].FindControl("lblHeaderSecName");
                    Label lblHeaderSecLabel = (Label)e.Row.Cells[2].FindControl("lblHeaderSecLabel");

                    lblHeaderSecName.Text = ViewState["SectionName"].ToString();
                    lblHeaderSecLabel.Text = ViewState["SectionLabel"].ToString();

                    TextBox txtsectionname = (TextBox)e.Row.Cells[1].FindControl("txtsectionname");

                    txtsectionname.Text = Convert.ToString(ViewState["SectionNameText"]);

                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgOptionalSectionList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhSectionID = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionID");
                    hinhSectionID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    HiddenField hinhSectionName = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionName");
                    hinhSectionName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    chkSelect.Attributes.Add("onclick", "javascript:return AddOptSections('" + hinhSectionID.Value + "','" + hinhSectionName.Value + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgOptionalSectionList.ClientID + "')");

                    Label lblSecName = (Label)e.Row.Cells[1].FindControl("lblSecName");
                    Label lblSecLabel = (Label)e.Row.Cells[2].FindControl("lblSecLabel");

                    lblSecName.Text = DataBinder.Eval(e.Row.DataItem, "SECTIONNAME").ToString();
                    lblSecLabel.Text = DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL").ToString();

                    for (i = 0; i < lstrarrSectionIDs.Length; i++)
                    {
                        if (lstrarrSectionIDs[i] == hinhSectionID.Value)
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
                AccLogHandler.LogPageException(strTrialName, ExdbgSiteListRowDataBound);
            }           
        }

   

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void Reset()
        {
            ViewState["SectionNameText"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GetOptionalSectionList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        protected void Filter()
        {
            string lstrAdditionalWhereCondition = string.Empty;
            string lstrSectionName = string.Empty;

            GridViewRow gvRow = dbgOptionalSectionList.HeaderRow;
            TextBox txtsectionname = (TextBox)gvRow.Cells[1].FindControl("txtsectionname");

            if (txtsectionname.Text.Trim() != string.Empty)
            {
                lstrSectionName = txtsectionname.Text.Replace('*','%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + "and lower(sectionname) like lower('" + lstrSectionName + "')";
                ViewState["SectionNameText"] = txtsectionname.Text;
            }
            ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
            GetOptionalSectionList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
    }
}