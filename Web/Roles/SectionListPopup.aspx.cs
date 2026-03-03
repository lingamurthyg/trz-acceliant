using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Roles
{
    public partial class SectionListPopup : AcceliantMaster.AccSortingPage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        string strJScript = string.Empty;
        public int intChecked = 0;
        public string strHeaderCheckBoxName = string.Empty;
        public string strColor = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            strColor = Convert.ToString(Session["COLOR"]);
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            strLoginID = Convert.ToString(Session["LoginID"]);
            strTrialName = Convert.ToString(Session["TrialName"]);
            strLanguage = Convert.ToString(Session["Language"]);
            CoreLibrary.Login objLogin = new CoreLibrary.Login();
            bool lblnStatus = false;
            lblnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
            if (!lblnStatus)
            {
                Session["TranID"] = "CTP004";
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                return;
            }
            Initialize();
            if (!IsPostBack)
            {
                Localization();
                ViewState["intCurrentPage"] = intCurrentPage;
                ViewState["AdditionalWhereCondition"] = string.Empty;
                ViewState["SortExpression"] = "SECTIONNAME ASC";
                dbgSectionList.Attributes["SortExpression"] = "SECTIONNAME ASC,";
                GetGridDataList(1);
            }
            cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd('" + Convert.ToString(ViewState["RES_LBL_ADDSECTIONS"]) + "');");
            cmdClose.Attributes.Add("onclick", "javascript:return fnClose('" + ViewState["MsgCancel"].ToString() + "');");
            lblSelectedSections.Text = Convert.ToString(ViewState["SELECTEDSECTIONS"]);
        }

        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (Request.QueryString["FromPage"] != null)
                    ViewState["FromPage"] = Convert.ToString(Request.QueryString["FromPage"]);
                hinhFromPage.Value = Convert.ToString(Request.QueryString["FromPage"]);
                ViewState["PageType"] = string.Empty;
                if (Request.QueryString["PageType"] != null)
                    ViewState["PageType"] = Convert.ToString(Request.QueryString["PageType"]);
                if (Request.QueryString["ctlId"] != null)
                    hinhValue.Value = Convert.ToString(Request.QueryString["ctlId"]);
                if (Request.QueryString["ctlTxt"] != null)
                    hinhText.Value = Convert.ToString(Request.QueryString["ctlTxt"]);
                if (Request.QueryString["SectionIds"] != null)
                    hinhSectionIds.Value = Convert.ToString(Request.QueryString["SectionIds"]);
                hinhSectionIdsExist.Value = Convert.ToString(Request.QueryString["SectionIds"]);
                if (hinhSectionIds.Value != string.Empty)
                    hinhSectionIds.Value = hinhSectionIds.Value + ",";
                if (hinhSectionIdsExist.Value != string.Empty)
                    hinhSectionIdsExist.Value = hinhSectionIdsExist.Value + ",";
                if (Request.QueryString["SectionNames"] != null)
                    hinhSectionNames.Value = Convert.ToString(Request.QueryString["SectionNames"]);
                if (hinhSectionNames.Value != string.Empty)
                    hinhSectionNames.Value = hinhSectionNames.Value + ",";
                if (Request.QueryString["SelectionMode"] != null)
                    ViewState["SelectionMode"] = Convert.ToString(Request.QueryString["SelectionMode"]);
                hinhSelectionMode.Value = Convert.ToString(ViewState["SelectionMode"]);
                if (Request.QueryString["imgBtn"] != null)
                    hinhSaveButton.Value = Convert.ToString(Request.QueryString["imgBtn"]);
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strTrialName, exInitialize);
            }           
        }
        #endregion Initialize

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable ldtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] lstrarrResourceId = new string[17];
                lstrarrResourceId[0] = "RES_LBL_ADDRESSBOOKPAGETITLE";
                lstrarrResourceId[1] = "RES_MSG_SECTIONLIST";
                lstrarrResourceId[2] = "RES_LBL_MEMBERSFOUND";
                lstrarrResourceId[3] = "RES_LBL_TEXT1";
                lstrarrResourceId[4] = "RES_LBL_TEXT2";
                lstrarrResourceId[5] = "RES_LBL_FILTER";
                lstrarrResourceId[6] = "RES_BTN_CLOSE";
                lstrarrResourceId[7] = "RES_LBL_SSMSectionName";
                lstrarrResourceId[8] = "RES_LBL_WILDCARDSEARCH";
                lstrarrResourceId[9] = "RES_LBL_SECTIONS";
                lstrarrResourceId[10] = "RES_RRUN_SELIDNOTFOUND_I";
                lstrarrResourceId[11] = "RES_LBL_SECTIONID";
                lstrarrResourceId[12] = "RES_BTN_ADD";
                lstrarrResourceId[13] = "RES_MSG_DOYOUWANTTOCANCEL";
                lstrarrResourceId[14] = "RES_LBL_RESET";
                lstrarrResourceId[15] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                lstrarrResourceId[16] = "RES_LBL_ADDSECTIONS";
                ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId);
                Page.Title = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString(); ;
                ViewState["RES_MSG_SECTIONLIST"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdReset.Text = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdAdd.Text = ldtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdClose.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SSMSectionName"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MsgCancel"] = ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Text = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["SELECTEDSECTIONS"] = ldtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SECTIONID"] = ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                dbgSectionList.EmptyDataText = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ADDSECTIONS"] = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, exLocalization);
            }           
        }
        #endregion Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSectionList
        Description : This Method is used to get Section list
        Author : Prakash Natarajan
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataTable ldtblSections = new DataTable();
            SectionManagement objSection = new SectionManagement();           
            int lintTotalRecords = 0;          
            try
            {
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                ldtblSections = objSection.GetSectionList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref lintTotalRecords);
                lblSectionListHeading.Text = Convert.ToString(ViewState["RES_MSG_SECTIONLIST"]) + " (" + Convert.ToString(lintTotalRecords) + ")";
                ctlCustomPaging.intTotalRecords = lintTotalRecords;
                dbgSectionList.DataSource = ldtblSections;
                dbgSectionList.DataBind();
                if (ldtblSections.Rows.Count == intChecked && ldtblSections.Rows.Count != 0)
                {
                    CheckBox chkHeader = (CheckBox)dbgSectionList.HeaderRow.Cells[0].FindControl("chkHeader");
                    chkHeader.Checked = true;
                }
                if (ldtblSections.Rows.Count == 0)
                    cmdAdd.Visible = false;
                else
                    cmdAdd.Visible = true;
            }
            catch (Exception exGetSectionList)
            {
                AccLogHandler.LogPageException(strTrialName, exGetSectionList);
            }          
        }

        protected void dbgSectionList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrSectionIds = hinhSectionIds.Value.TrimEnd(',');
            string[] lstrarrSectionIds = lstrSectionIds.Split(',');           
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    LinkButton lnkSectionNameHeader = (LinkButton)e.Row.Cells[1].FindControl("lnkSectionNameHeader");
                    TextBox txtSearchSection = (TextBox)e.Row.Cells[1].FindControl("txtSearchSection");
                    txtSearchSection.Text = Convert.ToString(ViewState["txtSearchSection"]);
                    lnkSectionNameHeader.Text = Convert.ToString(ViewState["RES_LBL_SSMSectionName"]);
                    strHeaderCheckBoxName = chkHeader.ClientID;
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgSectionList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;

                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhSectionId = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionId");
                    HiddenField hinhSectionName = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionName");
                    Label lblSectionName = (Label)e.Row.Cells[1].FindControl("lblSectionName");
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTION_NAME"));
                    hinhSectionId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    hinhSectionName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTION_NAME"));
                    chkSelect.Attributes.Add("onclick", "javascript:return AddSections('" + hinhSectionId.Value + "','" + hinhSectionName.Value + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgSectionList.ClientID + "')");
                    for (int i = 0; i < lstrarrSectionIds.Length; i++)
                    {
                        if (lstrarrSectionIds[i] == hinhSectionId.Value)
                        {
                            chkSelect.Checked = true;
                            intChecked = intChecked + 1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        #region FilterSections
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterSections
        Description : This Method is used to filter the section list
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterSections()
        {
            try
            {
                string lstrAdditionalWhereCondition = string.Empty;
                string lstrSectionName = string.Empty;
                GridViewRow gvRow = dbgSectionList.HeaderRow;
                TextBox txtSearchSection = (TextBox)gvRow.Cells[1].FindControl("txtSearchSection");
                if (txtSearchSection.Text.Trim() != string.Empty)
                {
                    lstrSectionName = txtSearchSection.Text.Replace('*', '%');
                    lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + "and lower(SectionName) like lower('" + lstrSectionName + "')";
                    ViewState["txtSearchSection"] = txtSearchSection.Text;
                }
                ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
                GetGridDataList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }
        #endregion FilterSections

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterSections();
        }

        #region Reset
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description : This Method is used to reset the selection
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["txtSearchSection"] = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            GetGridDataList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        #endregion Reset
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the list
        Author : PRAKASH NATARAJAN
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            try
            {
                DisplaySortedData(GetSortExpression(dbgSectionList, e));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #endregion "Sorting Methods"
    }
}