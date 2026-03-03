/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : QueriesList.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the users
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Queries
{
    public partial class QueryList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        string strAdditionalWhereCondition = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strViewPermission = string.Empty;
        public string strSelectatLeastOneQuery = string.Empty;
        int intCheckBoxDisplayCount = 0;
        public int intCRFCurrentpage = 0;
        public int intChecked = 0;
        public string strRefreshURL = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Request.QueryString["FROMPAGE"] == "CRF")
            {
                ViewState["FROMPAGE"] = "CRF";
                Page.MasterPageFile = "~\\CRF\\CRF.Master"; 
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    strRefreshURL = "../Queries/QueryList.aspx" + Request.Url.Query;
                    ViewState["strRefreshURL"] = strRefreshURL;
                    ViewState["intCurrentPage"] = "1";
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    //GetSelectedStatus();
                    if (Convert.ToString(ViewState["FROMPAGE"]) == "CRF")
                    {
                        ViewState["SortExpression"] = "QUERYID DESC ";
                        FilterQueries();
                        dbgQueryList.Attributes["SortExpression"] = "QUERYID DESC,";
                        if (Convert.ToString(ViewState["REMEMBERPAGE"]).Equals("YES"))
                        {
                            if (intCRFCurrentpage != 0)
                            {
                                if (Session["QRYACTIONDONE"] != null)
                                {
                                    if (Convert.ToString(Session["QRYACTIONDONE"]).Equals("YES"))
                                    {
                                        if (intCRFCurrentpage != 0)
                                            UpdateCurrentPageForMRE(intCRFCurrentpage);
                                    }
                                    Session.Remove("QRYACTIONDONE");
                                }
                            }
                        }
                    }
                    else
                    {
                        ViewState["SortExpression"] = "SITEIDENTIFIER ASC ";
                        FilterQueries();
                        dbgQueryList.Attributes["SortExpression"] = "SITEIDENTIFIER ASC,";
                    }
                }
                strSelectatLeastOneQuery = Convert.ToString(ViewState["RES_LBL_PLZSELETATLEASTONEQUERY"]);
                //GetSelectedStatus();
                cboAction.Attributes.Add("onchange", "javascript:ChangeStatus();");
                if (Convert.ToString(ViewState["FROMPAGE"]) == "CRF")
                {
                    cboAction.Visible = false;
                    dbgQueryList.Columns[0].Visible = false;
                }
                if (Convert.ToString(ViewState["strRefreshURL"]) != string.Empty)
                {
                    strRefreshURL = Convert.ToString(ViewState["strRefreshURL"]);
                }
                if (Convert.ToString(ViewState["SECTIONID"]) == "0")
                {
                    cmdBackToSection.Visible = false;
                }
            }
            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            //2000	1	View queries.
            //2001	2	Raise queries.  
            //2002	3	Review automatic queries
            //2003	4	Print queries.
            //2004	5	Close queries.  
            //2005	6	Answer queries.  
            //2006	7	Approve queries.  
            //2007	8	Commit queries.  
            //2008	9	Add Comments to Queries.  
            //2009	10	Query Requires QC .  
            //2010	11	Final QC.  
            //2011	12	Change Printed Status 
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2000,2001,2002,2003,2004,2005,2006,2007,2008,2009,2011");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
            }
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
                DelMethodWithParam delParam = new DelMethodWithParam(GetQueryList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Request["PageSelected"] != null)
                    ViewState["PageSelected"] = Convert.ToString(Request["PageSelected"]);

                if (Convert.ToString(Request["SearchValue"]) != null)
                    ViewState["SearchValue"] = Convert.ToString(Request["SearchValue"]);
                if (Convert.ToString(Request["SITENAMEDISP"]) != null)
                    ViewState["SITENAMEDISP"] = Convert.ToString(Request["SITENAMEDISP"]);
                if (Convert.ToString(Request["STATUS"]) != null)
                    ViewState["STATUS"] = Convert.ToString(Request["STATUS"]);
                if (Convert.ToString(Request["SearchType"]) != null)
                    ViewState["SearchType"] = Convert.ToString(Request["SearchType"]);
                if (Convert.ToString(Request["VISITID"]) != null)
                    ViewState["VISITID"] = Convert.ToString(Request["VISITID"]);
                if (Convert.ToString(Request["SECTIONID"]) != null)
                    ViewState["SECTIONID"] = Convert.ToString(Request["SECTIONID"]);
                if (Convert.ToString(Request["FIELDID"]) != null)
                    ViewState["FIELDID"] = Convert.ToString(Request["FIELDID"]);

                if (Convert.ToString(Request["CRFOBJECTID"]) != null)
                    ViewState["CRFOBJECTID"] = Convert.ToString(Request["CRFOBJECTID"]);

                if (Convert.ToString(Request["MRROWID"]) != null)
                    ViewState["MRROWID"] = Convert.ToString(Request["MRROWID"]);

                if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strViewPermission = ViewState["ViewPermission"].ToString();
                }

                if (Session["REMEMBERPAGE"] != null)
                {
                    if (Convert.ToString(Session["REMEMBERPAGE"]).Equals("YES"))
                    {
                        ViewState["REMEMBERPAGE"] = "YES";
                        if (Request["TABLEPGNO"] != null)
                        {
                            if (!Int32.TryParse(Convert.ToString(Request.QueryString["TABLEPGNO"]), out intCRFCurrentpage))
                                intCRFCurrentpage = 1;
                        }
                        else if (Session["CRFCURRPAGE_PB"] != null)
                        {
                            Session.Remove("CRFCURRENTPAGE");
                            if (!Int32.TryParse(Convert.ToString(Session["CRFCURRPAGE_PB"]), out intCRFCurrentpage))
                                intCRFCurrentpage = 1;
                        }
                    }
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
            DataTable dtblResources = new DataTable();
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources.Rows.Clear();
                string[] strarrResourceId = new string[8];
                strarrResourceId[0] = "RES_LBL_ACTION";
                strarrResourceId[1] = "RES_LBL_PRINTDRAFT";
                strarrResourceId[2] = "RES_LBL_PRINTFINAL";
                strarrResourceId[3] = "RES_LBL_FAXQUERIES";
                strarrResourceId[4] = "RES_LBL_MARKRAISEDSENT";
                strarrResourceId[5] = "RES_LBL_MARKRECEIVEDANS";
                strarrResourceId[6] = "RES_LBL_MARKCLOSED";
                strarrResourceId[7] = "RES_LBL_CHANGEPRINTEDSTATUS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cboAction.Items.Clear();
                ListItem liSelect = new ListItem(dtblResources.Rows[0]["RESOURCEVALUE"].ToString(), "Select");
                ListItem liPrintDraft = new ListItem(dtblResources.Rows[1]["RESOURCEVALUE"].ToString(), "PrintDraft");
                ListItem liPrintFinal = new ListItem(dtblResources.Rows[2]["RESOURCEVALUE"].ToString(), "PrintFinal");
                //ListItem liFax = new ListItem(dtblResources.Rows[3]["RESOURCEVALUE"].ToString(), "Fax");
                ListItem liMarkSent = new ListItem(dtblResources.Rows[4]["RESOURCEVALUE"].ToString(), "MarkSent");
                ListItem liMarkAnswered = new ListItem(dtblResources.Rows[5]["RESOURCEVALUE"].ToString(), "MarkAnswered");
                ListItem liCloseQuery = new ListItem(dtblResources.Rows[6]["RESOURCEVALUE"].ToString(), "CloseQuery");
                ListItem liChangePrintStatus = new ListItem(dtblResources.Rows[7]["RESOURCEVALUE"].ToString(), "ChangePrintStatus");
                cboAction.Items.Add(liSelect);
                cboAction.Items.Add(liPrintDraft);
                cboAction.Items.Add(liPrintFinal);
                //cboAction.Items.Add(liFax);
                cboAction.Items.Add(liMarkSent);
                cboAction.Items.Add(liMarkAnswered);
                cboAction.Items.Add(liCloseQuery);
                cboAction.Items.Add(liChangePrintStatus);
                dtblResources.Rows.Clear();
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_QUERYLISTCAPS", "RES_LBL_ENTRIESFOUND", "RES_LBL_ALL", "RES_LBL_INDICATESSCREENING", "RES_LBL_PLZSELETATLEASTONEQUERY", "RES_BTN_QRYVW_BCKTOSEC", "RES_LBL_DELETED", "RES_LBL_CLOSED", "RES_LBL_GLOBALUPDATES", "RES_MSG_FILTERNOSPECIALCHARS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgQueryList.EmptyDataText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["QueryList"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["QueriesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["All"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                //lblScreening.Text = "(S) " + dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_PLZSELETATLEASTONEQUERY"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdBackToSection.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DELETED"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_CLOSED"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_GLOBALUPDATES"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                if (Convert.ToString(ViewState["FROMPAGE"]) == "CRF")
                    cmdBackToSection.Visible = true;
                else
                    cmdBackToSection.Visible = false;
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_SITE", "RES_MSG_QUERYID", "RES_LBL_ID", "RES_LBL_INITIALS", "RES_LBL_STATUS", "RES_LBL_RULENAME", "RES_LBL_DAYSOPEN", "RES_LBL_DESCRIPTION" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_SITE"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_QUERYID"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_ID"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_INITIALS"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STATUS"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_RULENAME"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DAYSOPEN"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DESCRIPTION"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["InvestigatorVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Investigator");
                #endregion "Grid Header Localization"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetQueryList
        Description : This Method is used to get query list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetQueryList(int pIntCurrentPage)
        {
            DataTable dtblUsers = new DataTable();
            string strResourceDesc = string.Empty;
            int intStartNum = 0;
            int intEndNum = 0;
            string strSearchDisp = string.Empty;
            int intTotalRecords = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                DBQuery objDBQuery = new DBQuery();
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                if (Convert.ToString(ViewState["SearchType"]) == "S")
                    strSearchDisp = Convert.ToString(ViewState["RES_LBL_SITE"]) + " - ";
                else
                    strSearchDisp = Convert.ToString(ViewState["RES_LBL_SITE"]) + " - ";
                if (Convert.ToString(ViewState["SearchValue"]).ToUpper() == "ALL")
                    strSearchDisp = strSearchDisp + Convert.ToString(ViewState["All"]);
                else
                {
                    //strSearchDisp = strSearchDisp + Convert.ToString(ViewState["SearchValue"]);
                    strSearchDisp = strSearchDisp + Convert.ToString(ViewState["SITENAMEDISP"]);
                }
                if (Convert.ToString(ViewState["FROMPAGE"]) == "CRF")
                {
                    Subject objSubject = new Subject();
                    DataTable dtSubject = objSubject.GetSubjectinfo(strTrialName, ViewState["CRFOBJECTID"].ToString());
                    strSearchDisp = strSearchDisp + dtSubject.Rows[0]["SITEIDENTIFIER"].ToString();
                }
                dtblUsers = objDBQuery.GetAllQueryList(strTrialName, Session["LoginID"].ToString(), ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                //lblQueryListHeading.Text = Convert.ToString(ViewState["QueryList"]) + " (" + strSearchDisp + ") - ";
                //lblQueryListHeading.Text = Convert.ToString(ViewState["QueryList"]) + " (" + strSearchDisp + ") - " + " (" + intTotalRecords.ToString() + ")";
                lblQueryListHeading.Text = Convert.ToString(ViewState["QueryList"]) + " (" + intTotalRecords.ToString() + ")";
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgQueryList.DataSource = dtblUsers;
                dbgQueryList.DataBind();
                GridViewRow gvRow = dbgQueryList.HeaderRow;
                CheckBox chkHeader = (CheckBox)gvRow.Cells[3].FindControl("chkHeader");
                if (intCheckBoxDisplayCount > 0)
                    chkHeader.Visible = true;
                else
                    chkHeader.Visible = false;
                if (Convert.ToString(ViewState["PageSelected"]) == "Sites")
                    dbgQueryList.Columns[2].Visible = false;
                else
                    dbgQueryList.Columns[1].Visible = false;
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
            string strSearchText = string.Empty;
            string lstrSearchValue = Convert.ToString(ViewState["SearchValue"]);
            try
            {
                ViewState["STATUS"] = string.Empty;
                if (lstrSearchValue != "" && lstrSearchValue.ToUpper() != "ALL")
                    strAdditionalWhereCondition = " WHERE upper(SITEIDENTIFIER) like upper('" + lstrSearchValue + "') ";
                GridViewRow gvRow = dbgQueryList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtSite = (TextBox)gvRow.Cells[1].FindControl("txtSite");
                    TextBox txtInvestigator = (TextBox)gvRow.Cells[2].FindControl("txtInvestigator");
                    TextBox txtQueryID = (TextBox)gvRow.Cells[3].FindControl("txtQueryID");
                    TextBox txtPatientID = (TextBox)gvRow.Cells[4].FindControl("txtPatientID");
                    TextBox txtInitials = (TextBox)gvRow.Cells[5].FindControl("txtInitials");
                    DropDownList cboStatus = (DropDownList)gvRow.Cells[6].FindControl("cboStatus");
                    TextBox txtRuleName = (TextBox)gvRow.Cells[7].FindControl("txtRuleName");
                    txtQueryID.Text = string.Empty;
                    txtPatientID.Text = string.Empty;
                    txtInitials.Text = string.Empty;
                    cboStatus.SelectedIndex = -1;
                    txtRuleName.Text = string.Empty;
                    ViewState["txtSite"] = string.Empty;
                    ViewState["txtInvestigator"] = string.Empty;
                    ViewState["txtQueryID"] = string.Empty;
                    ViewState["txtPatientID"] = string.Empty;
                    ViewState["txtInitials"] = string.Empty;
                    ViewState["SelectedStatus"] = "ALL";
                    ViewState["txtRuleName"] = string.Empty;
                }
                if (Convert.ToString(ViewState["VISITID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["VISITID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND VISITID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE VISITID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["SECTIONID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["SECTIONID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND SECTIONID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE SECTIONID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["FIELDID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["FIELDID"]);
                    FieldManagement objFieldMgmt = new FieldManagement();
                    Subject objSubject = new Subject();
                    string lstrControlType = string.Empty;
                    string lstrVersionID = objSubject.GetSubjectVersion(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]));
                    lstrControlType = objFieldMgmt.GetControlTypeForFieldID(strTrialName, Convert.ToInt32(ViewState["SECTIONID"]), strSearchText, Convert.ToInt32(lstrVersionID));
                    if (lstrControlType.ToUpper() == "IMAGEMAP")
                    {
                        DataTable ldtblField = new DataTable();
                        objFieldMgmt.GetImageFieldInfo(strTrialName, Convert.ToString(ViewState["SECTIONID"]), lstrVersionID, ref ldtblField);
                        strSearchText = string.Empty;
                        for (int lintLoop = 0; lintLoop < ldtblField.Rows.Count; lintLoop++)
                        {
                            strSearchText = strSearchText + Convert.ToString(ldtblField.Rows[lintLoop]["FIELDID"]) + ",";
                        }
                        strSearchText = strSearchText.TrimEnd(',');
                    }
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND FIELDID IN(" + strSearchText + ")";
                    else
                        strAdditionalWhereCondition = " WHERE FIELDID IN(" + strSearchText + ")";
                }
                if (Convert.ToString(ViewState["CRFOBJECTID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["CRFOBJECTID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND CRFOBJECTID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE CRFOBJECTID = " + strSearchText;
                }

                if (Convert.ToString(ViewState["MRROWID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["MRROWID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND MR_ROWID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE MR_ROWID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["STATUS"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["STATUS"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS = '" + strSearchText + "' ";
                    else
                        strAdditionalWhereCondition = " WHERE STATUS = '" + strSearchText + "' ";
                }

                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetQueryList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExReset)
            {
                AccLogHandler.LogException(strTrialName, ExReset);
            }
        }

        private void UpdateCurrentPageForMRE(int intCRF_Currentpage)
        {
            IDbTransaction objTrans = null;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                objSecMgmt.UpdateCurrentPage(strTrialName, Convert.ToString(intCRF_Currentpage), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), objDBHelper, objTrans);
            }
            catch (Exception ex)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ex);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterQueries
        Description : This Method is used to filter query list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterQueries()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;
            string strStatus = string.Empty;
            string lstrSearchValue = Convert.ToString(ViewState["SearchValue"]);
            bool lblnFilterCheck = false;
            try
            {
                if (lstrSearchValue != "" && lstrSearchValue.ToUpper() != "ALL")
                    strAdditionalWhereCondition = " WHERE upper(SITEIDENTIFIER) like upper('" + lstrSearchValue + "') ";
                GridViewRow gvRow = dbgQueryList.HeaderRow;
                if (gvRow != null)
                {
                    TextBox txtSite = (TextBox)gvRow.Cells[1].FindControl("txtSite");
                    TextBox txtInvestigator = (TextBox)gvRow.Cells[2].FindControl("txtInvestigator");
                    TextBox txtQueryID = (TextBox)gvRow.Cells[3].FindControl("txtQueryID");
                    TextBox txtPatientID = (TextBox)gvRow.Cells[4].FindControl("txtPatientID");
                    TextBox txtInitials = (TextBox)gvRow.Cells[5].FindControl("txtInitials");
                    DropDownList cboStatus = (DropDownList)gvRow.Cells[6].FindControl("cboStatus");
                    TextBox txtRuleName = (TextBox)gvRow.Cells[7].FindControl("txtRuleName");

                    if (txtSite.Text.Trim() != string.Empty)
                    {
                        strSearchText = txtSite.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(SITEIDENTIFIER) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(SITEIDENTIFIER) like upper('" + strSearchText + "') ";
                    }
                    ViewState["txtSite"] = txtSite.Text.Trim();
                    if (txtInvestigator.Text.Trim() != string.Empty)
                    {
                        strSearchText = txtInvestigator.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(INVNAME) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(INVNAME) like upper('" + strSearchText + "') ";
                    }
                    ViewState["txtInvestigator"] = txtInvestigator.Text.Trim();
                    if (txtQueryID.Text.Trim() != string.Empty)
                    {
                        strSearchText = txtQueryID.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND QUERYID IN (" + strSearchText + ")";
                        else
                            strAdditionalWhereCondition = " WHERE QUERYID IN ( " + strSearchText + ")";
                    }
                    ViewState["txtQueryID"] = txtQueryID.Text.Trim();
                    if (txtPatientID.Text.Trim() != string.Empty)
                    {
                        strSearchText = txtPatientID.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(PATIENTID) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(PATIENTID) like upper('" + strSearchText + "') ";
                    }
                    ViewState["txtPatientID"] = txtPatientID.Text.Trim();
                    if (txtInitials.Text.Trim() != string.Empty)
                    {
                        strSearchText = txtInitials.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(SUBJECTINITIALS) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(SUBJECTINITIALS) like upper('" + strSearchText + "') ";
                    }
                    ViewState["txtInitials"] = txtInitials.Text.Trim();
                    ViewState["SelectedStatus"] = cboStatus.SelectedValue;
                    if (cboStatus.SelectedIndex > 0)
                    {
                        if (cboStatus.SelectedValue.Trim().ToUpper() != "X")
                        {
                            if (strAdditionalWhereCondition.Length > 0)
                                strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS = '" + cboStatus.SelectedValue + "' ";
                            else
                                strAdditionalWhereCondition = " WHERE STATUS = '" + cboStatus.SelectedValue + "' ";
                            lblnFilterCheck = true;
                            ViewState["STATUS"] = cboStatus.SelectedValue;

                        }
                        else
                        {
                            string lstrGlobalUpdate = string.Empty;
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrGlobalUpdate = " NVL(GLOBALUPDATEID, 0) != 0  ";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrGlobalUpdate = " ISNULL(GLOBALUPDATEID, 0) != 0  ";
                            if (strAdditionalWhereCondition.Length > 0)
                                strAdditionalWhereCondition = strAdditionalWhereCondition + " AND " + lstrGlobalUpdate;
                            else
                                strAdditionalWhereCondition = " WHERE " + lstrGlobalUpdate;
                        }
                    }

                    if (txtRuleName.Text.Trim() != string.Empty)
                    {
                        strSearchText = txtRuleName.Text.Replace('*', '%');
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND upper(RULENAME) like upper('" + strSearchText + "') ";
                        else
                            strAdditionalWhereCondition = " WHERE upper(RULENAME) like upper('" + strSearchText + "') ";
                    }
                    ViewState["txtRuleName"] = txtRuleName.Text.Trim();
                }
                if (Convert.ToString(ViewState["VISITID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["VISITID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND VISITID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE VISITID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["SECTIONID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["SECTIONID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND SECTIONID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE SECTIONID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["FIELDID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["FIELDID"]);
                    FieldManagement objFieldMgmt = new FieldManagement();
                    Subject objSubject = new Subject();
                    string lstrControlType = string.Empty;
                    string lstrVersionID = objSubject.GetSubjectVersion(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]));
                    lstrControlType = objFieldMgmt.GetControlTypeForFieldID(strTrialName, Convert.ToInt32(ViewState["SECTIONID"]), strSearchText, Convert.ToInt32(lstrVersionID));
                    if (lstrControlType.ToUpper() == "IMAGEMAP")
                    {
                        DataTable ldtblField = new DataTable();
                        objFieldMgmt.GetImageFieldInfo(strTrialName, Convert.ToString(ViewState["SECTIONID"]), lstrVersionID, ref ldtblField);
                        strSearchText = string.Empty;
                        for (int lintLoop = 0; lintLoop < ldtblField.Rows.Count; lintLoop++)
                        {
                            strSearchText = strSearchText + Convert.ToString(ldtblField.Rows[lintLoop]["FIELDID"]) + ",";
                        }
                        strSearchText = strSearchText.TrimEnd(',');
                    }
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND FIELDID IN (" + strSearchText + ")";
                    else
                        strAdditionalWhereCondition = " WHERE FIELDID = IN (" + strSearchText + ")";
                }
                if (Convert.ToString(ViewState["CRFOBJECTID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["CRFOBJECTID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND CRFOBJECTID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE CRFOBJECTID = " + strSearchText;
                }

                if (Convert.ToString(ViewState["MRROWID"]) != string.Empty)
                {
                    strSearchText = Convert.ToString(ViewState["MRROWID"]);
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " AND MR_ROWID = " + strSearchText;
                    else
                        strAdditionalWhereCondition = " WHERE MR_ROWID = " + strSearchText;
                }
                if (Convert.ToString(ViewState["STATUS"]) != string.Empty && lblnFilterCheck == false)
                {
                    strSearchText = Convert.ToString(ViewState["STATUS"]);

                    if (strSearchText.Trim().ToUpper() != "X")
                    {
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND STATUS = '" + strSearchText + "' ";
                        else
                            strAdditionalWhereCondition = " WHERE STATUS = '" + strSearchText + "' ";
                    }
                    else
                    {
                        string lstrGlobalUpdate = string.Empty;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrGlobalUpdate = " NVL(GLOBALUPDATEID, 0) != 0  ";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrGlobalUpdate = " ISNULL(GLOBALUPDATEID, 0) != 0  ";
                        if (strAdditionalWhereCondition.Length > 0)
                            strAdditionalWhereCondition = strAdditionalWhereCondition + " AND " + lstrGlobalUpdate;
                        else
                            strAdditionalWhereCondition = " WHERE " + lstrGlobalUpdate;
                    }
                }

                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                GetQueryList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ExFilterQueries)
            {
                AccLogHandler.LogException(strTrialName, ExFilterQueries);
            }
        }

        protected void dbgQueryList_RowDataBound(object sender, GridViewRowEventArgs e)
        {

            string lstrResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            string strSiteType = string.Empty;
            bool lblShowCheckBox = false;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkSite = (LinkButton)e.Row.Cells[1].FindControl("lnkSite");
                    LinkButton lnkInvestigator = (LinkButton)e.Row.Cells[2].FindControl("lnkInvestigator");
                    LinkButton lnkQueryID = (LinkButton)e.Row.Cells[3].FindControl("lnkQueryID");
                    TextBox txtSite = (TextBox)e.Row.Cells[1].FindControl("txtSite");
                    TextBox txtInvestigator = (TextBox)e.Row.Cells[2].FindControl("txtInvestigator");
                    TextBox txtQueryID = (TextBox)e.Row.Cells[3].FindControl("txtQueryID");
                    TextBox txtPatientID = (TextBox)e.Row.Cells[4].FindControl("txtPatientID");
                    TextBox txtInitials = (TextBox)e.Row.Cells[5].FindControl("txtInitials");
                    TextBox txtRuleName = (TextBox)e.Row.Cells[7].FindControl("txtRuleName");
                    LinkButton lnkPatientID = (LinkButton)e.Row.Cells[4].FindControl("lnkPatientID");
                    LinkButton lnkInitials = (LinkButton)e.Row.Cells[5].FindControl("lnkInitials");
                    DropDownList cboStatus = (DropDownList)e.Row.Cells[6].FindControl("cboStatus");
                    LinkButton lnkStatus = (LinkButton)e.Row.Cells[6].FindControl("lnkStatus");
                    LinkButton lnkRuleName = (LinkButton)e.Row.Cells[7].FindControl("lnkRuleName");
                    LinkButton lnkDaysOpen = (LinkButton)e.Row.Cells[8].FindControl("lnkDaysOpen");
                    LinkButton lnkDescription = (LinkButton)e.Row.Cells[9].FindControl("lnkDescription");
                    lnkSite.Text = Convert.ToString(ViewState["RES_LBL_SITE"]);
                    lnkSite.CommandArgument = "SITEIDENTIFIER";
                    lnkInvestigator.Text = Convert.ToString(ViewState["InvestigatorVal"]);
                    lnkInvestigator.CommandArgument = "INVNAME";
                    lnkQueryID.Text = Convert.ToString(ViewState["RES_MSG_QUERYID"]);
                    lnkQueryID.CommandArgument = "QUERYID";
                    lnkPatientID.Text = Convert.ToString(ViewState["RES_LBL_ID"]);
                    lnkPatientID.CommandArgument = "PATIENTID";
                    lnkInitials.Text = Convert.ToString(ViewState["RES_LBL_INITIALS"]);
                    lnkInitials.CommandArgument = "SUBJECTINITIALS";
                    lnkStatus.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);
                    lnkStatus.CommandArgument = "STATUS";
                    lnkRuleName.Text = Convert.ToString(ViewState["RES_LBL_RULENAME"]);
                    lnkRuleName.CommandArgument = "RULENAME";
                    lnkDaysOpen.Text = Convert.ToString(ViewState["RES_LBL_DAYSOPEN"]);
                    lnkDaysOpen.CommandArgument = "DAYSOPENDATAORDER";
                    lnkDescription.Text = Convert.ToString(ViewState["RES_LBL_DESCRIPTION"]);
                    lnkDescription.CommandArgument = "QUERYDESCRIPTION";
                    ViewState["RES_LBL_ALL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALL", ref lstrResourceDesc);
                    ListItem liAll = new ListItem(Convert.ToString(ViewState["RES_LBL_ALL"]), "ALL");

                    ViewState["RES_LBL_PENDING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PENDING", ref lstrResourceDesc);
                    ListItem liPending = new ListItem(Convert.ToString(ViewState["RES_LBL_PENDING"]), "A");

                    ViewState["RES_LBL_PRINTQUEUE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRINTQUEUE", ref lstrResourceDesc);
                    ListItem liPrintQueue = new ListItem(Convert.ToString(ViewState["RES_LBL_PRINTQUEUE"]), "Q");

                    ViewState["RES_LBL_PRINTED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRINTED", ref lstrResourceDesc);
                    ListItem liPrinted = new ListItem(Convert.ToString(ViewState["RES_LBL_PRINTED"]), "D");

                    ViewState["RES_LBL_RAISED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RAISED", ref lstrResourceDesc);
                    ListItem liRaised = new ListItem(Convert.ToString(ViewState["RES_LBL_RAISED"]), "P");

                    ViewState["RES_LBL_RECEIVED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RECEIVED", ref lstrResourceDesc);
                    ListItem liReceived = new ListItem(Convert.ToString(ViewState["RES_LBL_RECEIVED"]), "M");

                    ViewState["RES_LBL_ANSWERED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ANSWERED", ref lstrResourceDesc);
                    ListItem liAnswered = new ListItem(Convert.ToString(ViewState["RES_LBL_ANSWERED"]), "U");

                    ViewState["RES_LBL_APPROVED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_APPROVED", ref lstrResourceDesc);
                    ListItem liApproved = new ListItem(Convert.ToString(ViewState["RES_LBL_APPROVED"]), "R");

                    ViewState["RES_LBL_RESOLVED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESOLVED", ref lstrResourceDesc);
                    ListItem liResolved = new ListItem(Convert.ToString(ViewState["RES_LBL_RESOLVED"]), "S");

                    ViewState["RES_LBL_CLOSED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CLOSED", ref lstrResourceDesc);
                    ListItem liClosed = new ListItem(Convert.ToString(ViewState["RES_LBL_CLOSED"]), "F");

                    ViewState["RES_LBL_DELETED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DELETED", ref lstrResourceDesc);
                    ListItem liDeleted = new ListItem(Convert.ToString(ViewState["RES_LBL_DELETED"]), "J");

                    ListItem liBreak = new ListItem("----------", "0");
                    ListItem liBreak1 = new ListItem("----------", "1");
                    ViewState["RES_LBL_QCPENDING"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_QCPENDING", ref lstrResourceDesc);
                    ListItem liQCPending = new ListItem(Convert.ToString(ViewState["RES_LBL_QCPENDING"]), "B");

                    ViewState["RES_LBL_QCFINAL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_QCFINAL", ref lstrResourceDesc);
                    ListItem liQCFinal = new ListItem(Convert.ToString(ViewState["RES_LBL_QCFINAL"]), "E");

                    ViewState["RES_LBL_GLOBALUPDATES"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_GLOBALUPDATES", ref lstrResourceDesc);
                    ListItem liGlobalUpdates = new ListItem(Convert.ToString(ViewState["RES_LBL_GLOBALUPDATES"]), "X");

                    cboStatus.ClearSelection();
                    cboStatus.Items.Add(liAll);
                    cboStatus.Items.Add(liPending);
                    cboStatus.Items.Add(liPrintQueue);
                    cboStatus.Items.Add(liPrinted);
                    cboStatus.Items.Add(liRaised);
                    cboStatus.Items.Add(liReceived);
                    cboStatus.Items.Add(liAnswered);
                    cboStatus.Items.Add(liApproved);
                    cboStatus.Items.Add(liResolved);
                    cboStatus.Items.Add(liClosed);
                    cboStatus.Items.Add(liDeleted);
                    cboStatus.Items.Add(liBreak);
                    cboStatus.Items.Add(liQCPending);
                    cboStatus.Items.Add(liQCFinal);
                    cboStatus.Items.Add(liBreak1);
                    cboStatus.Items.Add(liGlobalUpdates);
                    cboStatus.SelectedValue = Convert.ToString(ViewState["SelectedStatus"]);
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgQueryList.ClientID + "');");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                    txtSite.Text = Convert.ToString(ViewState["txtSite"]);
                    txtInvestigator.Text = Convert.ToString(ViewState["txtInvestigator"]);
                    txtQueryID.Attributes.Add("onblur", "javascript:return IsNumericandComma(this);");
                    txtQueryID.Text = Convert.ToString(ViewState["txtQueryID"]);
                    txtPatientID.Text = Convert.ToString(ViewState["txtPatientID"]);
                    txtInitials.Text = Convert.ToString(ViewState["txtInitials"]);

                    if (Convert.ToString(ViewState["STATUS"]) != string.Empty)
                    {
                        ViewState["SelectedStatus"] = Convert.ToString(ViewState["STATUS"]);
                    }
                    cboStatus.SelectedValue = Convert.ToString(ViewState["SelectedStatus"]);
                    txtRuleName.Text = Convert.ToString(ViewState["txtRuleName"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhQueryId = (HiddenField)e.Row.Cells[0].FindControl("hinhQueryId");

                    Label lblSite = (Label)e.Row.Cells[1].FindControl("lblSite");
                    Label lblInvestogator = (Label)e.Row.Cells[2].FindControl("lblInvestogator");
                    LinkButton lkbQueryID = (LinkButton)e.Row.Cells[3].FindControl("lkbQueryID");
                    HiddenField hinhGlobalUpdate = (HiddenField)e.Row.Cells[3].FindControl("hinhGlobalUpdate");
                    Image imgGlobalUpdate = (Image)e.Row.Cells[3].FindControl("imgGlobalUpdate");
                    Label lblPatientID = (Label)e.Row.Cells[4].FindControl("lblPatientID");
                    Label lblInitials = (Label)e.Row.Cells[5].FindControl("lblInitials");
                    HiddenField hinhStatusValue = (HiddenField)e.Row.Cells[0].FindControl("hinhStatusValue");
                    Label lblStatus = (Label)e.Row.Cells[6].FindControl("lblStatus");
                    Label lblRuleName = (Label)e.Row.Cells[7].FindControl("lblRuleName");
                    Label lblDaysOpen = (Label)e.Row.Cells[8].FindControl("lblDaysOpen");
                    Label lblDescription = (Label)e.Row.Cells[9].FindControl("lblDescription");


                    hinhQueryId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYID"));
                    lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblInvestogator.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "INVNAME"));
                    lkbQueryID.Text = hinhQueryId.Value;
                    lblPatientID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PATIENTID"));
                    lblInitials.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTINITIALS"));
                    hinhStatusValue.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));

                    //if(hinhStatusValue.Value=="F")
                    //    lblStatus.Text = Convert.ToString(ViewState["RES_LBL_CLOSED"]);
                    //else if(hinhStatusValue.Value=="X")
                    //    lblStatus.Text = Convert.ToString(ViewState["RES_LBL_GLOBALUPDATES"]);
                    //else if (hinhStatusValue.Value == "J")
                    //    lblStatus.Text = Convert.ToString(ViewState["RES_LBL_DELETED"]);
                    //else
                    //    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUSNAME"));

                    switch (hinhStatusValue.Value.Trim())
                    {
                        case "A":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_PENDING"]);
                            break;
                        case "Q":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_PRINTQUEUE"]);
                            break;
                        case "D":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_PRINTED"]);
                            break;
                        case "P":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_RAISED"]);
                            break;
                        case "M":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_RECEIVED"]);
                            break;
                        case "U":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_ANSWERED"]);
                            break;
                        case "R":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_APPROVED"]);
                            break;
                        case "S":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_RESOLVED"]);
                            break;
                        case "F":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_CLOSED"]);
                            break;
                        case "J":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_DELETED"]);
                            break;
                        case "B":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_QCPENDING"]);
                            break;
                        case "E":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_QCFINAL"]);
                            break;
                        case "X":
                            lblStatus.Text = Convert.ToString(ViewState["RES_LBL_GLOBALUPDATES"]);
                            break;
                    }

                    imgGlobalUpdate.Visible = false;
                    hinhGlobalUpdate.Value = "0";
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GLOBALUPDATEID")) != "")
                    {
                        hinhGlobalUpdate.Value = "1";
                        imgGlobalUpdate.Visible = true;
                        if (hinhStatusValue.Value == "S")
                            imgGlobalUpdate.ImageUrl = "~/images/globalgrey.png";
                        else
                            imgGlobalUpdate.ImageUrl = "~/images/globalupdate.png";
                    }
                    lblRuleName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULENAME"));
                    lblDaysOpen.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DAYSOPEN"));
                    lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYDESCRIPTION"));
                    if (strViewPermission == "1")
                        lkbQueryID.Attributes.Add("onclick", "javascript:return QueryWorkFlow('" + hinhQueryId.Value.Trim() + "', '" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "GLOBALUPDATEID")) + "')");
                    strSiteType = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"));
                    if (strSiteType == "P" && (hinhStatusValue.Value != "F" || hinhStatusValue.Value != "R" || hinhStatusValue.Value != "S" || hinhStatusValue.Value != "E"))
                        lblShowCheckBox = true;

                    if (strSiteType == "E" && hinhStatusValue.Value == "P")
                        lblShowCheckBox = true;
                    if (lblShowCheckBox == true)
                    {
                        chkSelect.Visible = true;
                        intCheckBoxDisplayCount = intCheckBoxDisplayCount + 1;
                        chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgQueryList.ClientID + "')");
                    }
                    else
                        chkSelect.Visible = false;
                }
            }
            catch (Exception ExdbgQueryListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgQueryListRowDataBound);
            }
            finally
            {
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterQueries();
        }
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgQueryList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetQueryList(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (ascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            try
            {
                CoreLibrary.Common objCommon = new Common();
                objCommon.DisplaySortOrderImages(pstrSortExpression, dbgRow);
            }
            catch (Exception ExDisplaySortOrderImages)
            {
                AccLogHandler.LogMessage(strTrialName, ExDisplaySortOrderImages.ToString());
            }
        }
        #endregion "Sorting Methods"

        protected void cmdBackToSection_Click(object sender, EventArgs e)
        {
            string strPath = "~/CRF/SectionCRF.aspx?VISITID=" + Convert.ToString(ViewState["VISITID"]) + "&SECTIONID=" + Convert.ToString(ViewState["SECTIONID"]);
            Response.Redirect(strPath);
        }
    }
}