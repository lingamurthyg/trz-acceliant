using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Xml;
namespace Acceliant.Queries
{
    public partial class QueryListPopup : System.Web.UI.Page
    {
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        public int intChecked = 0;
        int intTotalRecords = 0;
        int intCurrentPage = 1;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strClientCode = string.Empty;
        string strSearchValue = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        public string strColor = string.Empty;
        public string strHeaderCheckBoxName = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                //if (Request.QueryString["FROMPAGE"] == "QueryBulkClose")
                //{
                //    ViewState["FROMPAGE"] = "QueryBulkClose";
                //}
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                //set records per page value
                Common objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                if (xmlConfigFile.SelectSingleNode("configuration/userinterface/QueryListrecordsperpage") != null)
                    intRecPerPage = Convert.ToInt32(xmlConfigFile.SelectSingleNode("configuration/userinterface/QueryListrecordsperpage").InnerText);
                else
                    intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                string lstrSelMode = string.Empty;
                Initialize();
                hinhValueLoadType.Value = "Inside";
                if (!IsPostBack)
                {
                    hinhValueLoadType.Value = "OnLoad";
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "QUERYID ASC";


                    //Validate User Session
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    if (strTrialName == string.Empty)
                        strClientCode = Convert.ToString(Session["ClientCode"]);
                    else
                        strClientCode = strTrialName;
                    blnStatus = objLogin.ValidateSession(strClientCode, strLoginID, Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                        return;
                    }
                    //Validate User Session

                    lstrSelMode = Convert.ToString(ViewState["SelectionMode"]);
                    hinhSelectionMode.Value = lstrSelMode;
                    Localization();
                    GetQueryList(1);
                }
                cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd('" + ViewState["MsgAdd"].ToString() + "');");
                cmdClose.Attributes.Add("onclick", "javascript:return fnClose('" + ViewState["MsgCancel"].ToString() + "');");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetQueryList);
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (!IsPostBack)
                {
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["QueryIds"] != null)
                        hinhQueryIds.Value = Request.QueryString["QueryIds"].ToString();
                    if (hinhQueryIds.Value != string.Empty)
                        hinhQueryIds.Value = hinhQueryIds.Value + ",";
                    if (Request.QueryString["QueriesIds"] != null)
                        hinhQueryIdentifiers.Value = Request.QueryString["QueriesIds"].ToString();
                    if (hinhQueryIdentifiers.Value != string.Empty)
                        hinhQueryIdentifiers.Value = hinhQueryIdentifiers.Value + ",";
                    if (Request.QueryString["SelectionMode"] != null)
                        ViewState["SelectionMode"] = Request.QueryString["SelectionMode"].ToString();
                    if (Request.QueryString["CRFObjectID"] != null)
                        hinhCRFObjectID.Value = Request.QueryString["CRFObjectID"].ToString();
                    if (Request.QueryString["imgBtn"] != null)
                        hinhSaveButton.Value = Request.QueryString["imgBtn"].ToString();
                    if (Request.QueryString["QueryIds"] != null)
                        hinhQueryIdsExist.Value = Request.QueryString["QueryIds"].ToString();
                    if (hinhQueryIdsExist.Value != string.Empty)
                        hinhQueryIdsExist.Value = hinhQueryIdsExist.Value + ",";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion Initialize

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This method is used to assign the localized values for the field text.
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            try
            {
                string[] lstrarrGridHeaderResourceId = { "RES_MSG_QUERYID", "RES_LBL_RULENAME" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        ViewState["QueryID"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["RuleName"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_BTN_ADD", "RES_BTN_CLOSE", "RES_LBL_WILDCHARSEARCHFORQUERYIDS", "RES_LBL_FAXSELECTEDQUERIES", "RES_LBL_PLZSELETATLEASTONEQUERY", "RES_MSG_DOYOUWANTTOCANCEL" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrButtonResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        cmdFilter.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        cmdReset.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        cmdAdd.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        cmdClose.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        lblWildcardSearch.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        lblSelectedQueries.Text = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        ViewState["MsgAdd"] = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                        ViewState["MsgCancel"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrMessages = { "RES_LBL_QUERYLISTFOUND", "RES_LBL_SEARCHCRITERIANOTFOUND" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrMessages))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        ViewState["QueryListFound"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["SearchCriteriaNotFound"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion Localization

        #region GetQueryList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryList
        Description : This method is used to get the pending query list
        Author : Prakash Natarajan
        Arguments : int pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetQueryList(int pIntCurrentPage)
        {
            DataTable ldtblQueries = null;
            try
            {
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                ldtblQueries = new DataTable();
                DBQuery objDBQuery = new DBQuery();

                //if (Convert.ToString(ViewState["FROMPAGE"]) == "QueryBulkClose")
              //  {
               //     ldtblQueries = objDBQuery.GetAllQueriesforBulkClose(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
               // }
               // else
              //  {
                    ldtblQueries = objDBQuery.GetQueryList(strTrialName, Session["LoginID"].ToString(), ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
             //   }
                lblTitle.Text = Convert.ToString(ViewState["QueryListFound"]) + " " + intTotalRecords;
                dbgQueryList.EmptyDataText = Convert.ToString(ViewState["SearchCriteriaNotFound"]);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgQueryList.DataSource = ldtblQueries;
                dbgQueryList.DataBind();
                CheckBox chkHeader = (CheckBox)dbgQueryList.HeaderRow.Cells[0].FindControl("chkHeader");
                if (ldtblQueries.Rows.Count == 0)
                {
                    chkHeader.Checked = false;
                }
                else if (ldtblQueries.Rows.Count == intChecked)
                {
                    chkHeader.Checked = true;
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (ldtblQueries != null)
                    ldtblQueries.Dispose();
            }
        }
        #endregion GetQueryList

        protected void dbgQueryList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string lstrQueryIDs = hinhQueryIds.Value.TrimEnd(',');
            string[] lstrarrQueryIDs = lstrQueryIDs.Split(',');
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    strHeaderCheckBoxName = chkHeader.ClientID;
                    Label lblHeaderQueryID = (Label)e.Row.Cells[1].FindControl("lblHeaderQueryID");
                    Label lblHeaderRuleName = (Label)e.Row.Cells[2].FindControl("lblHeaderRuleName");

                    lblHeaderQueryID.Text = ViewState["QueryID"].ToString();
                    lblHeaderRuleName.Text = ViewState["RuleName"].ToString();

                    TextBox txtQueryID = (TextBox)e.Row.Cells[1].FindControl("txtQueryID");
                    TextBox txtRuleName = (TextBox)e.Row.Cells[2].FindControl("txtRuleName");

                    txtQueryID.Text = Convert.ToString(ViewState["QueryIDText"]);
                    txtRuleName.Text = Convert.ToString(ViewState["RuleNameText"]);

                    chkHeader.Visible = false;
                    if (hinhSelectionMode.Value == "M")
                    {
                        chkHeader.Visible = true;
                    }
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgQueryList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkQueryID = (CheckBox)e.Row.Cells[0].FindControl("chkQueryID");
                    RadioButton rbQueryID = (RadioButton)e.Row.Cells[0].FindControl("rbQueryID");
                    HiddenField hinhQueryID = (HiddenField)e.Row.Cells[0].FindControl("hinhQueryID");
                    hinhQueryID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID"));
                    HiddenField hinhRuleName = (HiddenField)e.Row.Cells[0].FindControl("hinhRuleName");

                    Label lblQueryID = (Label)e.Row.Cells[1].FindControl("lblQueryID");
                    Label lblRuleName = (Label)e.Row.Cells[2].FindControl("lblRuleName");
                    HiddenField hinhQueryIDentifier = (HiddenField)e.Row.Cells[1].FindControl("hinhQueryIDentifier");
                    hinhQueryIDentifier.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID"));
                    lblQueryID.Text = DataBinder.Eval(e.Row.DataItem, "QUERYID").ToString();
                    lblRuleName.Text = DataBinder.Eval(e.Row.DataItem, "RULENAME").ToString();

                    if (hinhSelectionMode.Value == "M")
                    {
                        chkQueryID.Visible = true;
                        chkQueryID.InputAttributes.Add("Value", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID")));
                        chkQueryID.Attributes.Add("onclick", "javascript:return AddQueryID('" + hinhQueryID.Value + "','" + hinhQueryIDentifier.Value + "', '" + chkQueryID.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgQueryList.ClientID + "')");
                        rbQueryID.Visible = false;
                        for (int i = 0; i < lstrarrQueryIDs.Length; i++)
                        {
                            if (lstrarrQueryIDs[i] == hinhQueryID.Value)
                            {
                                chkQueryID.Checked = true;
                                intChecked = intChecked + 1;
                            }
                        }
                    }
                    else
                    {
                        chkQueryID.Visible = false;
                        rbQueryID.Attributes.Add("value", Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID")));
                        rbQueryID.Visible = true;
                        rbQueryID.Attributes.Add("onclick", "javascript:return SelectSingleQuery('" + rbQueryID.ClientID + "','" + hinhQueryID.Value + "','" + hinhQueryIDentifier.Value + "','" + hinhRuleName.Value + "');");
                        for (int i = 0; i < lstrarrQueryIDs.Length; i++)
                        {
                            if (lstrarrQueryIDs[i] == hinhQueryID.Value)
                            {
                                rbQueryID.Checked = true;
                                intChecked = intChecked + 1;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        private void Filter()
        {
            string lstrAdditionalWhereCondition = string.Empty;
            string lstrSiteIDSearchText = string.Empty;
            string lstrSiteTypeSearchText = string.Empty;
            GridViewRow gvRow = dbgQueryList.HeaderRow;
            TextBox txtQueryID = (TextBox)gvRow.Cells[1].FindControl("txtQueryID");
            TextBox txtRuleName = (TextBox)gvRow.Cells[2].FindControl("txtRuleName");
            ViewState["QueryIDText"] = "";
            ViewState["RuleNameText"] = "";


            if (txtQueryID.Text.Trim() != string.Empty)
            {
                lstrSiteIDSearchText = txtQueryID.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " WHERE LOWER(QUERYID) LIKE LOWER('" + lstrSiteIDSearchText + "') ";
                ViewState["QueryIDText"] = txtQueryID.Text;
            }

            if (txtRuleName.Text.Trim() != string.Empty)
            {
                lstrSiteTypeSearchText = txtRuleName.Text.Replace('*', '%');
                lstrAdditionalWhereCondition = lstrAdditionalWhereCondition + " WHERE LOWER(RULENAME) LIKE LOWER('" + lstrSiteTypeSearchText + "') ";
                ViewState["RuleNameText"] = txtRuleName.Text;
            }

            ViewState["AdditionalWhereCondition"] = lstrAdditionalWhereCondition;
            GetQueryList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        private void Reset()
        {
            ViewState["QueryIDText"] = string.Empty;
            ViewState["RuleNameText"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GetQueryList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
    }
}