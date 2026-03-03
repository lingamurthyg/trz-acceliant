/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : ADUserList.aspx.cs
Type : User Interface 
Description : This page is used to display the AD userlist
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Apr-2013
Last Modified on : 20-Dec-2013
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
1.0 Modified for new UI Implementation
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Configuration;
using System.DirectoryServices;

namespace Acceliant.Users
{
    public partial class ADUserList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        string strClientCode = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        int intRecPerPage = 25;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                strColor = Session["COLOR"].ToString();
                Initialize();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                if (!IsPostBack)
                {
                    
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "USERNAME ASC";
                    Localization();
                    GetUserList(1);
                }
                cmdClose.Attributes.Add("onclick", "javascript:ClosePopup();");
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strTrialName, exInitialize);
            }
        }

        
       #region Initialize
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Initialize
       Description : This method is used to Initialize all the entry level variables and controls
       Author : R.SaravanaPerumal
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
                strClientCode = Session["ClientCode"].ToString();
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strClientCode, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }

                string strSelMode = string.Empty;
                string strSearchValue = string.Empty;
                DelMethodWithParam delParam = new DelMethodWithParam(GetUserList);
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (!IsPostBack)
                {
                    if (Request.QueryString["FromPage"] != null)
                        ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                    if (Request.QueryString["FirstName"] != null)
                        hinhFirstName.Value = Request.QueryString["FirstName"].ToString();
                    if (Request.QueryString["LastName"] != null)
                        hinhLastName.Value = Request.QueryString["LastName"].ToString();
                    if (Request.QueryString["ADLoginID"] != null)
                        hinhLoginId.Value = Request.QueryString["ADLoginID"].ToString();
                    if (Request.QueryString["EmailID"] != null)
                        hinhEmailId.Value = Request.QueryString["EmailID"].ToString();
                    if (Request.QueryString["Phone"] != null)
                        hinhPhone.Value = Request.QueryString["Phone"].ToString();
                    if (Request.QueryString["Fax"] != null)
                        hinhFax.Value = Request.QueryString["Fax"].ToString();
                    if (Request.QueryString["Password"] != null)
                        hinhPassword.Value = Request.QueryString["Password"].ToString();
                    if (Request.QueryString["ConfPwd"] != null)
                        hinhConfPwd.Value = Request.QueryString["ConfPwd"].ToString();
                    if (Request.QueryString["UserType"] != null)
                        hinhUserType.Value = Request.QueryString["UserType"].ToString();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        #endregion

       #region Localization
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : Localization
       Description   : Method is used to get the localized string for globalization
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                string[] strarrGridHeaderResourceId = { "RES_LBL_SELECT",
                                                        "RES_LBL_ADUSER",
                                                        "RES_LBL_FIRSTNAME",
                                                        "RES_LBL_LASTNAME",
                                                        "RES_LBL_EMAIL",
                                                        "RES_LBL_PHONENOS",
                                                        "RES_LBL_FAX",
                                                        "RES_LBL_ADUSERLIST",
                                                        "RES_LBL_SEARCHCRITERIANOTFOUND",
                                                        "RES_LBL_SEARCHUSER",
                                                        "RES_LBL_RESET",
                                                        "RES_BTN_ADD",
                                                        "RES_BTN_CLOSE",
                                                        "RES_LBL_WILDCHARSEARCHFORUSERIDS",
                                                        "RES_LBL_SELECT"
                                                        };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                                
                dbgADUserList.Columns[0].HeaderText = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                dbgADUserList.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["ADUSERHEADER"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgADUserList.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                dbgADUserList.Columns[3].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgADUserList.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
                dbgADUserList.Columns[4].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgADUserList.Columns[4].HeaderStyle.CssClass = "GridHeaderLink";
                dbgADUserList.Columns[5].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgADUserList.Columns[5].HeaderStyle.CssClass = "GridHeaderLink";
                dbgADUserList.Columns[6].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dbgADUserList.Columns[6].HeaderStyle.CssClass = "GridHeaderLink";
                dbgADUserList.Columns[7].HeaderText = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                dbgADUserList.Columns[7].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["ADUSERLIST"] =  dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["SEARCHUSERLIST"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
        #endregion

       #region GetUserList
       /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetUserList
       Description   : Method is used to set the pagination after getting the User List
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        private void GetUserList(int pIntCurrentPage)
        {
           DataTable dtblUsers = null;
           try
            {
                dtblUsers = new DataTable();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblUsers = GetAllADUserList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(),intStartNum,intEndNum, ref intTotalRecords);
                lblTitle.Text = ViewState["ADUSERLIST"].ToString()+ " (" + intTotalRecords+")";
                dbgADUserList.EmptyDataText = ViewState["SEARCHUSERLIST"].ToString();
                //if (intTotalRecords <= 1000)
                //{
                    ctlCustomPaging.intTotalRecords = intTotalRecords;
                    dbgADUserList.DataSource = dtblUsers;
                    dbgADUserList.DataBind();
                //}
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (dtblUsers != null)
                {
                    dtblUsers.Dispose();
                }
            }
        }
        #endregion

       #region GetAllADUserList
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : GetAllADUserList
       Description   : Method is used to get the List of all Active Directory Users
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : DataTable
       ----------------------------------------------------------------------------------------------
       */
        private DataTable GetAllADUserList(string pstrTrialName, string pstrSearch,int intStartNum, int intEndNum, ref int intCount)
        {
            DataTable dtblADUserList = null;
            try
            {
                dtblADUserList = new DataTable();
                string connection = ConfigurationManager.ConnectionStrings["ADConnection"].ToString();
                DirectorySearcher directorySearcher = new DirectorySearcher(connection);
                directorySearcher.Filter = "(&(objectCategory=person)(objectClass=user)(givenname=" + pstrSearch + "*))";
                string text = "sAMAccountName";
                directorySearcher.PropertiesToLoad.Add(text);
                int i = 0;
                SearchResultCollection searchResultCollection = directorySearcher.FindAll();
                dtblADUserList.Columns.Add("USERNAME", typeof(string));
                dtblADUserList.Columns.Add("ROWID", typeof(string));
                dtblADUserList.Columns.Add("FIRSTNAME", typeof(string));
                dtblADUserList.Columns.Add("LASTNAME", typeof(string));
                dtblADUserList.Columns.Add("MAILID", typeof(string));
                dtblADUserList.Columns.Add("PHONE", typeof(string));
                dtblADUserList.Columns.Add("FAX", typeof(string));

                if (intEndNum > searchResultCollection.Count)
                    intEndNum = searchResultCollection.Count;
                for (int searchIter = intStartNum-1; searchIter < intEndNum; searchIter++)
                {
                    if (searchResultCollection[searchIter].Properties[text].Count > 0)
                    {
                        i+=1;
                        DataRow dRow = dtblADUserList.NewRow();
                        dRow["USERNAME"] = searchResultCollection[searchIter].Properties[text][0].ToString();
                        dRow["ROWID"] = i.ToString();
                        DirectorySearcher dssearch = new DirectorySearcher(connection);
                        string lstrName = dRow["USERNAME"].ToString();
                        string lstrFilterQuery="(sAMAccountName=" + lstrName + ")";
                        dssearch.Filter = lstrFilterQuery;
                        SearchResult sresult = dssearch.FindOne();
                        DirectoryEntry dsresult = sresult.GetDirectoryEntry();
                        if (dsresult.Properties["givenName"] != null && dsresult.Properties["sn"].Capacity > 0)
                            dRow["FIRSTNAME"] = Convert.ToString(dsresult.Properties["givenName"][0]);
                        else
                            dRow["FIRSTNAME"] = " ";

                        if (dsresult.Properties["sn"] != null && dsresult.Properties["sn"].Capacity > 0)
                            dRow["LASTNAME"] = Convert.ToString(dsresult.Properties["sn"][0]);
                        else
                            dRow["LASTNAME"] = " ";

                        if (dsresult.Properties["mail"] != null && dsresult.Properties["mail"].Capacity > 0)
                            dRow["MAILID"] = Convert.ToString(dsresult.Properties["mail"][0]);
                        else
                            dRow["MAILID"] = " ";

                        if (dsresult.Properties["telephoneNumber"] != null && dsresult.Properties["telephoneNumber"].Capacity > 0)
                            dRow["PHONE"] = Convert.ToString(dsresult.Properties["telephoneNumber"][0]);
                        else
                            dRow["PHONE"] = " ";

                        if (dsresult.Properties["facsimileTelephoneNumber"] != null && dsresult.Properties["facsimileTelephoneNumber"].Capacity > 0)
                            dRow["FAX"] = Convert.ToString(dsresult.Properties["facsimileTelephoneNumber"][0]);
                        else
                            dRow["FAX"] = " ";

                        dtblADUserList.Rows.Add(dRow);
                        dtblADUserList.DefaultView.Sort = "USERNAME"+ " " + "ASC";
                        dtblADUserList = dtblADUserList.DefaultView.ToTable();
                    }
                }
                intCount = searchResultCollection.Count;
                return dtblADUserList;
            }
            catch (Exception ex)
            {
                if (dtblADUserList != null)
                {
                    dtblADUserList = null;
                }
                AccLogHandler.LogPageException(strTrialName, ex);
                return dtblADUserList;
            }
        }

        #endregion

        protected void dbgADUserList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblADUserNameHeader = (Label)e.Row.Cells[1].FindControl("lblADUserNameHeader");
                    lblADUserNameHeader.Text = ViewState["ADUSERHEADER"].ToString();
                    TextBox txtUserName = (TextBox)e.Row.Cells[1].FindControl("txtUserName");
                    txtUserName.Text = ViewState["AdditionalWhereCondition"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    RadioButton rbUserId = (RadioButton)e.Row.Cells[0].FindControl("rbUserId");
                    Label lblADUserName = (Label)e.Row.Cells[1].FindControl("lblADUserName");
                   
                    lblADUserName.Text = DataBinder.Eval(e.Row.DataItem, "USERNAME").ToString();
                    string strUserDetails = lblADUserName.Text.Trim() + "|" +
                                           e.Row.Cells[3].Text.Trim() + "|" +
                                           e.Row.Cells[4].Text.Trim() + "|" +
                                           e.Row.Cells[5].Text.Trim() + "|" +
                                           e.Row.Cells[6].Text.Trim() + "|" +
                                           e.Row.Cells[7].Text.Trim();
                    rbUserId.Attributes.Add("onclick", "return fnAddUser('" + strUserDetails + "')");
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
            string strAdditionalWhereCondition = string.Empty;
            GridViewRow gvRow = dbgADUserList.HeaderRow;
            TextBox txtUserName = (TextBox)gvRow.Cells[1].FindControl("txtUserName");
            if (txtUserName.Text.Trim() != string.Empty)
                strAdditionalWhereCondition = txtUserName.Text.ToString().Trim();
           
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetUserList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        private void Reset()
        {
            GridViewRow gvRow = dbgADUserList.HeaderRow;
            TextBox txtUserName = (TextBox)gvRow.Cells[1].FindControl("txtUserName");
            txtUserName.Text = "";
            ViewState["AdditionalWhereCondition"] = string.Empty;
            GetUserList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
     
    }
}