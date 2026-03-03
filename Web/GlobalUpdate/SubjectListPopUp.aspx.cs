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

namespace Acceliant.GlobalUpdate
{
    public partial class SubjectListPopUp : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        private int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        DBHelper objDBHelperSites = null;
        string strJScript=string.Empty;
        public int intChecked = 0;
        public string strHeaderCheckBoxName = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["RecordsPerPage"] == null)
                Session["RecordsPerPage"] = "20";
            intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
            Initialize();
            hinhValueLoadType.Value = "Inside";
            if (!IsPostBack)
            {
                hinhValueLoadType.Value = "OnLoad";
                ViewState["intCurrentPage"] = "1";
                ViewState["AdditionalWhereCondition"] = string.Empty;
                Localization();
                //GetSubjectList(1);
                FilterSubjects();
            }
            cmdAdd.Attributes.Add("onclick", "javascript:return fnAdd('" + Convert.ToString(ViewState["RES_LBL_SELECTSUBJECT"]) + "');");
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetSubjectList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
                if (!IsPostBack)
                {
                    if (Request.QueryString["FromPage"] != null)
                        ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                    ViewState["PageType"] = string.Empty;
                    if (Request.QueryString["PageType"] != null)
                        ViewState["PageType"] = Request.QueryString["PageType"].ToString();
                    if (Request.QueryString["SITEID"] != null)
                        ViewState["SITEID"] = Request.QueryString["SITEID"].ToString();

                    
                    if (Request.QueryString["ctlId"] != null)
                        hinhValue.Value = Request.QueryString["ctlId"].ToString();
                    if (Request.QueryString["ctlTxt"] != null)
                        hinhText.Value = Request.QueryString["ctlTxt"].ToString();
                    if (Request.QueryString["CrfObjectIds"] != null)
                        hinhCrfobjectIds.Value = Request.QueryString["CrfObjectIds"].ToString();
                    if (hinhCrfobjectIds.Value != string.Empty)
                        hinhCrfobjectIds.Value = hinhCrfobjectIds.Value + ",";
                    if (Request.QueryString["SubjectIDs"] != null)
                        hinhUserSubjects.Value = Request.QueryString["SubjectIDs"].ToString();
                    if (hinhUserSubjects.Value != string.Empty)
                        hinhUserSubjects.Value = hinhUserSubjects.Value + ",";
                    if (Request.QueryString["SelectionMode"] != null)
                        ViewState["SelectionMode"] = Request.QueryString["SelectionMode"].ToString();
                    hinhSelectionMode.Value = Convert.ToString(ViewState["SelectionMode"]);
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
                CTAdmin objAdmin = new CTAdmin();  
                string[] strarrResourceId = new string[17];
                strarrResourceId[0] = "RES_IMG_SUBJECTLEFTTOP_TTIP_SUBJECTLIST";
                strarrResourceId[1] = "RES_IMG_SUBJECTLEFTTOP_TTIP_SUBJECTLIST";
                strarrResourceId[2] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[3] = "RES_LBL_TEXT1";
                strarrResourceId[4] = "RES_LBL_TEXT2";
                strarrResourceId[5] = "RES_LBL_FILTER";
                strarrResourceId[6] = "RES_BTN_CLOSE";
                strarrResourceId[7] = "RES_LNK_SUBJECT";
                strarrResourceId[8] = "RES_LBL_WILDCARDSEARCH";
                strarrResourceId[9] = "RES_LNK_SUBJECT";
                strarrResourceId[10] = "RES_RRUN_SELIDNOTFOUND_I";
                strarrResourceId[11] = "RES_LBL_SITE";
                strarrResourceId[12] = "RES_BTN_ADD";
                strarrResourceId[13] = "RES_MSG_DOYOUWANTTOCANCEL";
                strarrResourceId[14] = "RES_LBL_RESET";
                strarrResourceId[15] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[16] = "RES_LBL_SELECTSUBJECT";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();;
                ViewState["AddressBookTitle"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " - ";
                //lblMsgCopy.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                //lblMsgRemove.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdShow.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdAdd.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_USERNAME"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MsgCancel"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblWildcardSearch.Visible = false;
                ViewState["SELECTEDUSERS"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                dbgSubjectList.Columns[2].HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
                dbgSubjectList.Columns[1].HeaderText = Convert.ToString(ViewState["SubjectVal"]);
                dbgSubjectList.EmptyDataText = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SELECTSUBJECT"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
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
        private void GetSubjectList(int pIntCurrentPage)
        {
            DataTable dtblSubjects = new DataTable();
            string strResourceDesc = string.Empty;
            string strUserIds = hinhUserSubjects.Value.TrimEnd(',');
            string[] strarrUserIds = strUserIds.Split(',');
            int intStartNum = 0;
            int intEndNum = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                Subject objSubject = new Subject();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblSubjects = objSubject.GetPopUpSubjectList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), intStartNum, intEndNum, ref intTotalRecords, Convert.ToString(ViewState["FromPage"]), strLoginID);
                lblAddressBookHeading.Text = Convert.ToString(ViewState["AddressBookTitle"]);
                lblUsersFound.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USERSFOUND", ref strResourceDesc) + " : " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                objDBHelperSites = new DBHelper(strTrialName);
                dbgSubjectList.DataSource = dtblSubjects;
                dbgSubjectList.DataBind();
                if (dtblSubjects.Rows.Count == intChecked && dtblSubjects.Rows.Count!=0)
                {
                    CheckBox chkHeader = (CheckBox)dbgSubjectList.HeaderRow.Cells[0].FindControl("chkHeader");
                    chkHeader.Checked = true;
                }
                if (dtblSubjects.Rows.Count == 0)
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
                dtblSubjects.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterSubjects
        Description : This Method is used to filter the subject list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterSubjects()
        {
            strAdditionalWhereCondition = string.Empty;
            string strUserSearchText = string.Empty;
            string strStatus = string.Empty;
            if (txtSearchUser.Text.Trim() != string.Empty)
            {
                strUserSearchText = txtSearchUser.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(SUBJECTID) like upper('" + strUserSearchText + "') ";
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            }
            if (Convert.ToString(ViewState["FromPage"]).ToUpper() == "GLOBAPUPDATE")
            {
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and SITE.SITEID = " + Convert.ToString(ViewState["SITEID"]);
                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            }
            GetSubjectList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void dbgSubjectList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strUserIds = hinhUserSubjects.Value.TrimEnd(',');
            string[] strarrUserIds = strUserIds.Split(',');
            int i = 0;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    strHeaderCheckBoxName = chkHeader.ClientID;
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgSubjectList.ClientID + "');");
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
                    HiddenField hinhCrfobjectId = (HiddenField)e.Row.Cells[0].FindControl("hinhCrfobjectId");
                    Label lblSubject = (Label)e.Row.Cells[1].FindControl("lblSubject");
                    Label lblSite = (Label)e.Row.Cells[2].FindControl("lblSite");
                    lblSubject.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    hinhCrfobjectId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                    if (hinhSelectionMode.Value == "S")
                    {
                        chkSelect.Visible = false;
                        radSelect.Visible = true;
                        radSelect.Attributes.Add("onclick", "javascript:return SelectSingleUser('" + radSelect.ClientID + "','" + hinhCrfobjectId.Value + "','" + lblSubject.Text + "');");
                        for (i = 0; i < strarrUserIds.Length; i++)
                        {
                            if (strarrUserIds[i] == hinhCrfobjectId.Value)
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
                        chkSelect.Attributes.Add("onclick", "javascript:return AddUser('" + hinhCrfobjectId.Value + "','" + lblSubject.Text + "','" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgSubjectList.ClientID + "')");
                        for (i = 0; i < strarrUserIds.Length; i++)
                        {
                            if (strarrUserIds[i].Trim() == hinhCrfobjectId.Value)
                            {
                                chkSelect.Checked = true;
                                intChecked = intChecked + 1;
                            }
                        }
                    }
                }
             }
            catch (Exception exdbgSubjectListRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, exdbgSubjectListRowDataBound);
            }
            finally
            {
            }
        }

        protected void cmdShow_Click(object sender, EventArgs e)
        {
            FilterSubjects();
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
            txtSearchUser.Text = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            GetSubjectList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

    }
}