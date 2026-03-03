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
        public string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 25;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        public string strIsEnglish = "true";
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strMsgUserSearchNoSpecialChars = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        DBHelper objDBHelperSites = null;
        string strJScript=string.Empty;
        int intChecked = 0;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {

            Initialize();
            if (!IsPostBack)
            {
                ViewState["intCurrentPage"] = intCurrentPage;
                Localization();
                GetUserList(1);
            }
            cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd();");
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
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);

                strLoginID = "Admin";
                strTrialName = "Trial3";
                strLanguage = "english";

                if (!strLanguage.ToUpper().Equals("ENGLISH"))
                    strIsEnglish = "false";
                DelMethodWithParam delParam = new DelMethodWithParam(GetUserList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (!IsPostBack)
                {
                    if (Request.QueryString["FromPage"] != null)
                        ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["UserIds"] != null)
                        hinhUserIds.Value = Request.QueryString["UserIds"].ToString();
                    if (hinhUserIds.Value != string.Empty)
                        hinhUserIds.Value = hinhUserIds.Value + ",";
                    if (Request.QueryString["UserNames"] != null)
                        hinhUserNames.Value = Request.QueryString["UserNames"].ToString();
                    if (hinhUserNames.Value != string.Empty)
                        hinhUserNames.Value = hinhUserNames.Value + ",";
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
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
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                string[] strarrResourceId = new string[15];
                strarrResourceId[0] = "RES_LBL_ADDRESSBOOKPAGETITLE";
                strarrResourceId[1] = "RES_LBL_ADDRESBOOK";
                strarrResourceId[2] = "RES_LBL_MEMBERSFOUND";
                strarrResourceId[3] = "RES_LBL_TEXT1";
                strarrResourceId[4] = "RES_LBL_TEXT2";
                strarrResourceId[5] = "RES_LBL_FILTER";
                strarrResourceId[6] = "RES_BTN_CLOSEWINDOW";
                strarrResourceId[7] = "RES_LBL_USERNAME";
                strarrResourceId[8] = "RES_LBL_WILDCARDSEARCH";
                strarrResourceId[9] = "RES_LBL_EUSERS";
                strarrResourceId[10] = "RES_RRUN_SELIDNOTFOUND_I";
                strarrResourceId[11] = "RES_LBL_USERID";
                strarrResourceId[12] = "RES_BTN_ADD";
                strarrResourceId[13] = "RES_MSG_DOYOUWANTTOCANCEL";
                strarrResourceId[14] = "RES_LBL_RESET";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();;
                ViewState["AddressBookTitle"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " : " +  dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " : ";
                //lblMsgCopy.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                //lblMsgRemove.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdShow.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdAdd.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_USERNAME"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MsgCancel"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["SELECTEDUSERS"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                dbgAddressBook.Columns[1].HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                dbgAddressBook.Columns[2].HeaderText = Convert.ToString(ViewState["RES_LBL_USERNAME"]);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                objGlobalization = null;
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
            string strUserIds = hinhUserIds.Value.TrimEnd(',');
            string[] strarrUserIds = strUserIds.Split(',');
            try
            {
                User objUser = new User();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblUsers = objUser.GetAddressBookUsers(strTrialName, strAdditionalWhereCondition, intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(ViewState["FromPage"]));
                lblAddressBookHeading.Text = Convert.ToString(ViewState["AddressBookTitle"]) + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                objDBHelperSites = new DBHelper(strTrialName);
                dbgAddressBook.DataSource = dtblUsers;
                dbgAddressBook.DataBind();
                if (dtblUsers.Rows.Count == intChecked)
                {
                    CheckBox chkHeader = (CheckBox)dbgAddressBook.HeaderRow.Cells[0].FindControl("chkHeader");
                    chkHeader.Checked = true;
                }
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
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
            if (txtSearchUser.Text.Trim() != string.Empty)
            {
                strUserSearchText = txtSearchUser.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(LastName) like upper('" + strUserSearchText + "') ";
            }
            GetUserList(1);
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
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgAddressBook.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                }
                if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType != DataControlRowType.Footer)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhUserId = (HiddenField)e.Row.Cells[0].FindControl("hinhUserId");
                    Label lblUserId = (Label)e.Row.Cells[1].FindControl("lblUserId");
                    Label lblUserName = (Label)e.Row.Cells[1].FindControl("lblUserName");
                    lblUserId.Text = (string)DataBinder.Eval(e.Row.DataItem, "LOGINID");
                    lblUserName.Text = (string)DataBinder.Eval(e.Row.DataItem, "NAME");
                    hinhUserId.Value = (string)DataBinder.Eval(e.Row.DataItem, "LOGINID");
                    chkSelect.Attributes.Add("onclick", "javascript:return AddUser('" + hinhUserId.Value + "','" + lblUserName.Text + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgAddressBook.ClientID + "')");
                    for(i=0;i<strarrUserIds.Length;i++)
                    {
                        if (strarrUserIds[i] == hinhUserId.Value)
                        {
                            chkSelect.Checked = true;
                            intChecked = intChecked + 1;
                        }
                    }
                }
             }
            catch (Exception ExdbgUserListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgUserListRowDataBound);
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
            txtSearchUser.Text = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            GetUserList(1);
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

    }
}