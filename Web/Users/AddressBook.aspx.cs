/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : AddressBook.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the users list as Addressbook
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Sep-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Users
{
    public partial class AddressBook : System.Web.UI.Page
    {

        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strClientCode = string.Empty;
        string strClientID = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        DBHelper objDBHelperSites = null;
        string strJScript = string.Empty;
        public int intChecked = 0;
        public string strHeaderCheckBoxName = string.Empty;
        public string strColor = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            strColor = Session["COLOR"].ToString();
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strClientID = Convert.ToString(Session["ClientID"]);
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
            Initialize();
            hinhValueLoadType.Value = "Inside";
            if (!IsPostBack)
            {
                hinhValueLoadType.Value = "OnLoad";
                ViewState["intCurrentPage"] = intCurrentPage;
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Localization();
                GetUserList(1);
            }
            cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd('" + Convert.ToString(ViewState["RES_MSG_PLZSELETATLEASTONEUSER"]) + "');");
            cmdClose.Attributes.Add("onclick", "javascript:return fnClose('" + ViewState["MsgCancel"].ToString() + "');");
            lblSelectedUsers.Text = Convert.ToString(ViewState["SELECTEDUSERS"]);
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                DelMethodWithParam delParam = new DelMethodWithParam(GetUserList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (!IsPostBack)
                {
                    if (Request.QueryString["FromPage"] != null)
                        ViewState["FromPage"] = Convert.ToString(Request.QueryString["FromPage"]);
                    hinhFromPage.Value = Convert.ToString(Request.QueryString["FromPage"]);
                    ViewState["PageType"] = string.Empty;
                    if (Request.QueryString["PageType"] != null)
                        ViewState["PageType"] =  Convert.ToString(Request.QueryString["PageType"]);                              
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Convert.ToString(Request.QueryString["ctlId"]);
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Convert.ToString(Request.QueryString["ctlTxt"]);
                    if (Request.QueryString["UserIds"] != null)
                        hinhUserIds.Value = Convert.ToString(Request.QueryString["UserIds"]);
                       hinhUserIdsExist.Value = Convert.ToString(Request.QueryString["UserIds"]);
                    if (hinhUserIds.Value != string.Empty)
                        hinhUserIds.Value = hinhUserIds.Value + ",";
                    if (hinhUserIdsExist.Value != string.Empty)
                        hinhUserIdsExist.Value = hinhUserIdsExist.Value + ",";
                    if (Request.QueryString["UserNames"] != null)
                        hinhUserNames.Value = Convert.ToString(Request.QueryString["UserNames"]);
                    if (hinhUserNames.Value != string.Empty)
                        hinhUserNames.Value = hinhUserNames.Value + ",";
                    hinhUserIds.Value = hinhUserNames.Value;
                    if (Request.QueryString["SelectionMode"] != null)
                        ViewState["SelectionMode"] = Convert.ToString(Request.QueryString["SelectionMode"]);
                    hinhSelectionMode.Value = Convert.ToString(ViewState["SelectionMode"]);

                    if (Request.QueryString["imgBtn"] != null)
                        hinhSaveButton.Value = Convert.ToString(Request.QueryString["imgBtn"]);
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
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[17];
                strarrResourceId[0] = "RES_LBL_ADDRESSBOOKPAGETITLE";
                strarrResourceId[1] = "RES_LBL_ADDRESBOOK";
                strarrResourceId[2] = "RES_LBL_MEMBERSFOUND";
                strarrResourceId[3] = "RES_LBL_TEXT1";
                strarrResourceId[4] = "RES_LBL_TEXT2";
                strarrResourceId[5] = "RES_LBL_FILTER";
                strarrResourceId[6] = "RES_BTN_CLOSE";
                strarrResourceId[7] = "RES_LBL_USERNAME";
                strarrResourceId[8] = "RES_LBL_WILDCARDSEARCH";
                strarrResourceId[9] = "RES_LBL_EUSERS";
                strarrResourceId[10] = "RES_RRUN_SELIDNOTFOUND_I";
                strarrResourceId[11] = "RES_LBL_USERID";
                strarrResourceId[12] = "RES_BTN_ADD";
                strarrResourceId[13] = "RES_MSG_DOYOUWANTTOCANCEL";
                strarrResourceId[14] = "RES_LBL_RESET";
                strarrResourceId[15] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[16] = "RES_MSG_PLZSELETATLEASTONEUSER";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();;
                ViewState["AddressBookTitle"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdShow.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdAdd.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_USERNAME"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MsgCancel"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["SELECTEDUSERS"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                //dbgAddressBook.Columns[2].HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_USERID"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                //dbgAddressBook.Columns[1].HeaderText = Convert.ToString(ViewState["RES_LBL_USERNAME"]);

                dbgAddressBook.EmptyDataText = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELETATLEASTONEUSER"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, exLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserList
        Description : This Method is used to get group list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetUserList(int pIntCurrentPage)
        {
            DataTable dtblUsers = new DataTable();
            string strResourceDesc = string.Empty;
            string strUserIds = hinhUserNames.Value.TrimEnd(',');
            string[] strarrUserIds = strUserIds.Split(',');
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                User objUser = new User();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                if (Convert.ToString(ViewState["PageType"]) == "EPRO")
                    dtblUsers = objUser.GetEPROAddressBookUsers(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(ViewState["FromPage"]), strLoginID, strClientID);
                else
                    dtblUsers = objUser.GetAddressBookUsers(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(ViewState["FromPage"]), strLoginID, strClientID);
                lblAddressBookHeading.Text = Convert.ToString(ViewState["AddressBookTitle"]) + " (" + intTotalRecords.ToString() + ")";
                //lblUsersFound.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USERSFOUND", ref strResourceDesc) + " : " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                objDBHelperSites = new DBHelper(strTrialName);
                dbgAddressBook.DataSource = dtblUsers;
                dbgAddressBook.DataBind();
                if (dtblUsers.Rows.Count == intChecked && dtblUsers.Rows.Count != 0)
                {
                    CheckBox chkHeader = (CheckBox)dbgAddressBook.HeaderRow.Cells[0].FindControl("chkHeader");
                    chkHeader.Checked = true;
                }
                if (dtblUsers.Rows.Count == 0)
                    cmdAdd.Visible = false;
                else
                    cmdAdd.Visible = true;
            }
            catch (Exception exGetUserList)
            {
                AccLogHandler.LogPageException(strTrialName, exGetUserList);
            }
            finally
            {
                dtblUsers.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterUsers
        Description : This Method is used to filter the user list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterUsers()
        {
            strAdditionalWhereCondition = string.Empty;
            string strUserSearchText = string.Empty;
            string strStatus = string.Empty;
            GridViewRow gvRow = dbgAddressBook.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtSearchUser = (TextBox)gvRow.Cells[1].FindControl("txtSearchUser");
                if (txtSearchUser.Text.Trim() != string.Empty)
                {
                    strUserSearchText = txtSearchUser.Text.Replace('*', '%');
                    if (Convert.ToString(ViewState["FromPage"]) == "TEAMSITE")
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and (upper(LastName) like upper('" + strUserSearchText + "') OR upper(NAME) like upper('" + strUserSearchText + "') ) ";
                    else
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(LastName) like upper('" + strUserSearchText + "') ";
                }
                ViewState["txtSearchUser"] = txtSearchUser.Text.Trim();
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetUserList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void dbgAddressBook_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strUserIds = hinhUserIds.Value.TrimEnd(',');
            string[] strarrUserIds = strUserIds.Split(',');
            int i = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    Label lblUserNameHeader = (Label)e.Row.Cells[1].FindControl("lblUserNameHeader");
                    TextBox txtSearchUser = (TextBox)e.Row.Cells[1].FindControl("txtSearchUser");
                    Label lblUserIdHeader = (Label)e.Row.Cells[2].FindControl("lblUserIdHeader");
                    txtSearchUser.Text = Convert.ToString(ViewState["txtSearchUser"]);
                    lblUserNameHeader.Text = Convert.ToString(ViewState["RES_LBL_USERNAME"]);
                    lblUserIdHeader.Text = Convert.ToString(ViewState["RES_LBL_USERID"]);
                    strHeaderCheckBoxName = chkHeader.ClientID;
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgAddressBook.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    if (hinhSelectionMode.Value == "S")
                        chkHeader.Visible = false;
                    else
                        chkHeader.Visible = true;
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    RadioButton radSelect = (RadioButton)e.Row.Cells[0].FindControl("radSelect"); 
                    HiddenField hinhUserId = (HiddenField)e.Row.Cells[0].FindControl("hinhUserId");
                    Label lblUserId = (Label)e.Row.Cells[1].FindControl("lblUserId");
                    Label lblUserName = (Label)e.Row.Cells[1].FindControl("lblUserName");
                    lblUserId.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NAME"));
                    hinhUserId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    if (hinhSelectionMode.Value == "S")
                    {
                        chkSelect.Visible = false;
                        radSelect.Visible = true;
                        radSelect.Attributes.Add("onclick", "javascript:return SelectSingleUser('" + radSelect.ClientID + "','" + hinhUserId.Value + "','" + lblUserName.Text + "');");
                        for (i = 0; i < strarrUserIds.Length; i++)
                        {
                            if (strarrUserIds[i] == hinhUserId.Value)
                            {
                                radSelect.Checked = true;
                                intChecked = intChecked + 1;
                            }
                        }                           
                    }
                    else
                    {
                        chkSelect.Visible = true;
                        radSelect.Visible = false;
                    
                        chkSelect.Attributes.Add("onclick", "javascript:return AddUser('" + hinhUserId.Value + "','" + lblUserName.Text + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgAddressBook.ClientID + "')");
                        for (i = 0; i < strarrUserIds.Length; i++)
                        {
                            if (strarrUserIds[i].Trim() == hinhUserId.Value)
                            {
                                chkSelect.Checked = true;
                                intChecked = intChecked + 1;
                            }
                        }
                    }
                }
             }
            catch (Exception exdbgUserListRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, exdbgUserListRowDataBound);
            }
            finally
            {
            }
        }

        protected void cmdShow_Click(object sender, EventArgs e)
        {
            FilterUsers();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description : This Method is used to reset the selection
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["txtSearchUser"] = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            GetUserList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

    }
}