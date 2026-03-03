/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Rules
File Name : ShowRules.aspx.cs
Type : User Interface 
Description : This class is used to display the rule details
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 04-Jun-2013
Last Modified on : 21-Dec-2013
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
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Data;
using Acceliant.EventHandler;

namespace Acceliant.Subjects
{
    public partial class ShowRules : System.Web.UI.Page
    {

        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
            

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "RULEID ASC";
                    dbgRuleDetailList.Attributes["SortExpression"] = "RULEID ASC,";      
                    ShowRuleDetails(1);
                   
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
        Description   : This method is used to Initialize all the entry level variables and controls
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                DelMethodWithParam delParam = new DelMethodWithParam(ShowRuleDetails);
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
              
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
            }
        }
        #endregion


        #region Localization
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Localization
       Description   : This Method is used to assign localized text for controls and alerts
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                string[] strarrResourceId = new string[15];
                strarrResourceId[0] = "RES_LBL_RULEDETAILPAGETITLE";
                strarrResourceId[1] = "RES_LBL_RULELIST";
                strarrResourceId[2] = "RES_LBL_ENTRIESFOUND";
                strarrResourceId[3] = "RES_BTN_BACKUPPERCASE";
                strarrResourceId[4] = "RES_LBL_FILTER";
                strarrResourceId[5] = "RES_LBL_RADIOYES";
                strarrResourceId[6] = "RES_LBL_RADIONO";
                strarrResourceId[7] = "RES_LBL_RESET";

                strarrResourceId[8] = "RES_LBL_RULEID";
                strarrResourceId[9] = "RES_LBL_RULENAMECAPS";
                strarrResourceId[10] = "RES_LBL_RULETEXT";
                strarrResourceId[11] = "RES_LBL_RULEDESCRIPTION";
                strarrResourceId[12] = "RES_LBL_APPROVALREQUIREDCAPS";
                strarrResourceId[13] = "RES_LBL_ISRULERETIRED";
                strarrResourceId[14] = "RES_LBL_WILDCARDSEARCH";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblRuleListHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RuleList"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RuleFound"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["Yes"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["No"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdBack.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();

                ViewState["RULEID"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RULENAMECAPS"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RULETEXT"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RULEDESCRIPTION"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["APPROVALREQUIREDCAPS"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["ISRULERETIRED"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblRuleSearchResult.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
        
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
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



        #region ShowRuleDetails

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowRuleDetails
        Description   : This Method is used to get Rule list
        Author        : R.SaravanaPerumal
        Arguments     : pIntCurrentPage
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ShowRuleDetails(int pIntCurrentPage)
        {
            DataTable dtblRuleList = null;
            string strResourceDesc = string.Empty;
            string strWhereCondition = string.Empty;
            int intTotalRecords = 0;
            string strRoleId = string.Empty;
            try
            {
                dtblRuleList = new DataTable();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblRuleList = GetRuleDetails(strTrialName, strLoginID, ViewState["SortExpression"].ToString(), ViewState["AdditionalWhereCondition"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                lblRuleListHeading.Text = ViewState["RuleList"].ToString() + " (" + intTotalRecords.ToString()+")"; 
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                dbgRuleDetailList.DataSource = dtblRuleList;
                dbgRuleDetailList.DataBind();
            }
            catch (Exception ExShowRuleDetails)
            {
                AccLogHandler.LogException(strTrialName, ExShowRuleDetails);
            }
            finally
            {
                if (dtblRuleList != null)
                {
                    dtblRuleList.Dispose();
                }

            }
        }
        #endregion

        #region GetRuleDetails
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetRuleDetails
        Description   : This Method is used to get the rule details
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private DataTable GetRuleDetails(string pstrTrialName, string pstrLoginID, string pstrSortExpression, string pstrWhereCondition, int intStartNum, int intEndNum, ref int intTotalRecords)
        {
            string strQuery = string.Empty;
            string strQuery1 = string.Empty;
            DataTable dtblRuleDetails = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblRuleDetails = new DataTable();
                objDBHelper = new DBHelper(pstrTrialName);
                strQuery = "SELECT RULEID,RULENAME,RULETEXT,RULEDESC,APPROVALREQ,ISRULERETIRED,";
                strQuery += "RANK FROM (SELECT DISTINCT RULEID,RULENAME,RULETEXT,RULEDESC,APPROVALREQ,ISRULERETIRED,ROW_NUMBER()";
                strQuery += "OVER(ORDER BY " + pstrSortExpression + " ) AS RANK FROM RULEDETAILS ";
                if (pstrWhereCondition.Length > 0)
                    strQuery += " WHERE 1 = 1 " + pstrWhereCondition;

                strQuery += " ) A";
                dtblRuleDetails = objDBHelper.FillDataTable(strQuery);
                intTotalRecords = dtblRuleDetails.Rows.Count;

                dtblRuleDetails = null;
                strQuery1 += strQuery + " WHERE RANK BETWEEN " + intStartNum + " AND " + intEndNum + " ORDER BY RANK ASC";
                dtblRuleDetails = objDBHelper.FillDataTable(strQuery1);                
                return dtblRuleDetails;

            }
            catch (Exception ex)
            {
                dtblRuleDetails = null;
                AccLogHandler.LogException(strTrialName, ex);
                return dtblRuleDetails;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            
        }
        #endregion


        #region Reset
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description   : This Method is used to reset the selection
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["RuleID"] = string.Empty;
            ViewState["RuleName"] = string.Empty;
            ViewState["RuleText"] = string.Empty;
            ViewState["RuleDesc"] = string.Empty;
            ViewState["AppReq"] = string.Empty;
            ViewState["RuleRetired"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            lblErrorMessage.Text = "";
            ShowRuleDetails(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        #endregion

        #region Filter
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Filter
        Description   : This Method is used to filter the Rule List
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Filter()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;

            try
            {
                GridViewRow gvRow = dbgRuleDetailList.HeaderRow;
                TextBox txtRuleID = (TextBox)gvRow.Cells[0].FindControl("txtRuleID");
                TextBox txtRuleName = (TextBox)gvRow.Cells[1].FindControl("txtRuleName");
                TextBox txtRuleText = (TextBox)gvRow.Cells[2].FindControl("txtRuleText");
                TextBox txtRuleDesc = (TextBox)gvRow.Cells[3].FindControl("txtRuleDesc");
                TextBox txtAppReq = (TextBox)gvRow.Cells[3].FindControl("txtAppReq");
                TextBox txtRuleRetired = (TextBox)gvRow.Cells[3].FindControl("txtRuleRetired");

                if (txtRuleID.Text.Trim() != string.Empty)
                {
                    strSearchText = txtRuleID.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "AND RULEID LIKE '" + strSearchText + "' ";
                    ViewState["RuleID"] = txtRuleID.Text;
                }
                if (txtRuleName.Text.Trim() != string.Empty)
                {
                    strSearchText = txtRuleName.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "AND UPPER(RULENAME) LIKE UPPER('" + strSearchText + "') ";
                    ViewState["RuleName"] = txtRuleName.Text;
                }
                if (txtRuleText.Text.Trim() != string.Empty)
                {
                    strSearchText = txtRuleText.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "AND UPPER(RULETEXT) LIKE UPPER('" + strSearchText + "') ";
                    ViewState["RuleText"] = txtRuleText.Text;
                }
                if (txtRuleDesc.Text.Trim() != string.Empty)
                {
                    strSearchText = txtRuleDesc.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "AND UPPER(RULEDESC) LIKE UPPER('" + strSearchText + "') ";
                    ViewState["RuleDesc"] = txtRuleDesc.Text;
                }
                if (txtAppReq.Text.Trim() != string.Empty)
                {
                    strSearchText = txtAppReq.Text.Replace('*',' ').ToUpper();
                    if (strSearchText.Trim () == "Y" || strSearchText.Trim () == "YE" || strSearchText.Trim () == "YES")
                    {
                        strSearchText = "1";
                    }
                    else if (strSearchText.Trim() == "N" || strSearchText.Trim() == "NO")
                    {
                        strSearchText = "0";
                    }
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "AND UPPER(APPROVALREQ) LIKE UPPER('" + strSearchText + "')";
                    ViewState["AppReq"] = txtAppReq.Text;
                }
                if (txtRuleRetired.Text.Trim() != string.Empty)
                {
                    strSearchText = txtRuleRetired.Text.Replace('*', ' ').ToUpper();
                    if (strSearchText.Trim() == "Y" || strSearchText.Trim() == "YE" || strSearchText.Trim() == "YES")
                    {
                        strSearchText = "Y";
                    }
                    else if (strSearchText.Trim() == "N" || strSearchText.Trim() == "NO")
                    {
                        strSearchText = "N";
                    }
                    strAdditionalWhereCondition = strAdditionalWhereCondition + "AND UPPER(ISRULERETIRED) LIKE UPPER('" + strSearchText + "') ";
                    ViewState["RuleRetired"] = txtRuleRetired.Text;
                }


                ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                ShowRuleDetails(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description   : This Method is used to sort the Rule list
        Author        : R.SaravanaPerumal
        Arguments     : gridview, gridvieweventargs
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgRuleDetailList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description   : This Method is used to get sort expression for the Rule list
        Author        : R.SaravanaPerumal
        Arguments     : gridview, gridvieweventargs
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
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
        Description   : This Method is used to display sorted data for the Rule list
        Author        : R.SaravanaPerumal
        Arguments     : pstrSortExpressions
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            ShowRuleDetails(1);
      
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description   : This Method is used to modify sorted expression for the Rule list
        Author        : R.SaravanaPerumal
        Arguments     : string array sortColumns, pstrSortExpressions
        Returns       : string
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
        Description   : This Method is used to Search in the sort expression
        Author        : R.SaravanaPerumal
        Arguments     : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns       : N/A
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
        Description   : This Method is used to show sorted order image
        Author        : R.SaravanaPerumal
        Arguments     : pstrSortExpression, gridviewrow
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                LinkButton lnkRuleID = (LinkButton)dbgRow.Cells[i].FindControl("lnkRuleID");

                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }

                if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                {
                    string sortOrder;
                    int sortOrderNo;
                    string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                    ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                    SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                    if (sortOrderNo > 0)
                    {
                        if (sortOrder.Equals("ASC"))
                        {
                            System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                            imgUp.ImageUrl = "~/images/SortUp.png";
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                        }
                        else if (sortOrder.Equals("DESC"))
                        {
                            System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                            imgDown.ImageUrl = "~/images/SortDown.png";
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                        }
                    }
                }
            }
        }
        #endregion "Sorting Methods"

        protected void dbgRuleDetailList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strAppReq = string.Empty;
            string strActiveRequired = string.Empty;

            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkRuleID = (LinkButton)e.Row.Cells[0].FindControl("lnkRuleID");
                    LinkButton lnkRuleName = (LinkButton)e.Row.Cells[1].FindControl("lnkRuleName");
                    LinkButton lnkRuleText = (LinkButton)e.Row.Cells[2].FindControl("lnkRuleText");
                    LinkButton lnkRuleDesc = (LinkButton)e.Row.Cells[3].FindControl("lnkRuleDesc");
                    LinkButton lnkAppReq = (LinkButton)e.Row.Cells[4].FindControl("lnkAppReq");
                    LinkButton lnkRuleRetired = (LinkButton)e.Row.Cells[5].FindControl("lnkRuleRetired");

                    lnkRuleID.Text = ViewState["RULEID"].ToString();
                    lnkRuleID.ControlStyle.CssClass = "GridHeaderLink";
                    lnkRuleName.Text = ViewState["RULENAMECAPS"].ToString();
                    lnkRuleName.ControlStyle.CssClass = "GridHeaderLink";
                    lnkRuleText.Text = ViewState["RULETEXT"].ToString();
                    lnkRuleText.ControlStyle.CssClass = "GridHeaderLink";
                    lnkRuleDesc.Text = ViewState["RULEDESCRIPTION"].ToString();
                    lnkRuleDesc.ControlStyle.CssClass = "GridHeaderLink";
                    lnkAppReq.Text = ViewState["APPROVALREQUIREDCAPS"].ToString();
                    lnkAppReq.ControlStyle.CssClass = "GridHeaderLink";
                    lnkRuleRetired.Text = ViewState["ISRULERETIRED"].ToString();
                    lnkRuleRetired.ControlStyle.CssClass = "GridHeaderLink";

                    TextBox txtRuleID = (TextBox)e.Row.Cells[0].FindControl("txtRuleID");
                    TextBox txtRuleName = (TextBox)e.Row.Cells[1].FindControl("txtRuleName");
                    TextBox txtRuleText = (TextBox)e.Row.Cells[2].FindControl("txtRuleText");
                    TextBox txtRuleDesc = (TextBox)e.Row.Cells[3].FindControl("txtRuleDesc");
                    TextBox txtAppReq = (TextBox)e.Row.Cells[3].FindControl("txtAppReq");
                    TextBox txtRuleRetired = (TextBox)e.Row.Cells[3].FindControl("txtRuleRetired");

                    txtRuleID.Text = Convert.ToString(ViewState["RuleID"]);
                    txtRuleName.Text = Convert.ToString(ViewState["RuleName"]);
                    txtRuleText.Text = Convert.ToString(ViewState["RuleText"]);
                    txtRuleDesc.Text = Convert.ToString(ViewState["RuleDesc"]);
                    txtAppReq.Text = Convert.ToString(ViewState["AppReq"]);
                    txtRuleRetired.Text = Convert.ToString(ViewState["RuleRetired"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);

                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblRuleID = (Label)e.Row.Cells[0].FindControl("lblRuleID");
                    Label lblRuleName = (Label)e.Row.Cells[1].FindControl("lblRuleName");
                    Label lblRuleText = (Label)e.Row.Cells[2].FindControl("lblRuleText");
                    Label lblRuleDescription = (Label)e.Row.Cells[3].FindControl("lblRuleDescription");
                    Label lblApprovalRequired = (Label)e.Row.Cells[4].FindControl("lblApprovalRequired");
                    Label lblIsRuleRetired = (Label)e.Row.Cells[5].FindControl("lblIsRuleRetired");

                    lblRuleID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULEID"));
                    lblRuleName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULENAME"));
                    lblRuleText.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULETEXT"));
                    lblRuleDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULEDESC"));
                    strAppReq = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "APPROVALREQ"));
                    if (strAppReq == "0")
                        strAppReq = ViewState["No"].ToString();
                    else
                        strAppReq = ViewState["Yes"].ToString();

                    lblApprovalRequired.Text = strAppReq;
                    strActiveRequired = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ISRULERETIRED"));

                    if (strActiveRequired == "N")
                        strActiveRequired = ViewState["No"].ToString();
                    else
                        strActiveRequired = ViewState["Yes"].ToString();

                    lblIsRuleRetired.Text = strActiveRequired;

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
            }
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("RulesRerun.aspx");
        }
    }
}