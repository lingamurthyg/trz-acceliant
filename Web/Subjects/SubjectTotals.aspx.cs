/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : SubjectTotals.aspx.cs
Type : Forum Interface 
Description : This page is used to display the totals subjects status
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Feb-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;

namespace Acceliant.Subjects
{
    public partial class SubjectTotals : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        int intCurrentPage = 1;
        string strSearchValue = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strAdditionalWhereCondition = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";   
        int intScreeningTotals=0;
        int intScreenFailureTotals = 0;  
        int intEnrolledTotals = 0;
        int intCompletedTotals = 0;
        int intSignRequiredTotals = 0;
        int intSignedTotals = 0;
        int intQueriesTotals = 0;
       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {               
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);

                DelMethodWithParam delParam = new DelMethodWithParam(GetSubjectTotals);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();

                    if (strSearchValue != "" && strSearchValue.ToUpper() != "ALL")
                    {
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and JOBSTATUS in (" + strSearchValue + ")";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    }
                    GetSubjectTotals(1);
                }               
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[15];                
                strarrResourceId[0] = "RES_LBL_FILTER";
                strarrResourceId[1] = "RES_LBL_RESET";
                strarrResourceId[2] = "RES_LBL_SELECTSITES";
                strarrResourceId[3] = "RES_IMG_SUBJECTLEFTTOP_TTIP_TOTALS";
                strarrResourceId[4] = "RES_LBL_SITESFOUND";
                strarrResourceId[5] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                strarrResourceId[6] = "RES_LBL_SITE";
                strarrResourceId[7] = "RES_LBL_SCREENING";
                strarrResourceId[8] = "RES_LBL_SCREENFAILURE";
                strarrResourceId[9] = "RES_LBL_ENROLLED";
                strarrResourceId[10] = "RES_LBL_COMPLETED";
                strarrResourceId[11] = "RES_LBL_SIGNATUREREQUIRED";
                strarrResourceId[12] = "RES_LBL_SIGNED";
                strarrResourceId[13] = "RES_LBL_SUBJECTWITHOUTSTANDINGQUERIES";
                strarrResourceId[14] = "RES_MSG_FILTERNOSPECIALCHARS";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["Heading"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString(); 
                ViewState["SitesFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["SearchCriteria"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["Site"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["Screening"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["ScreenFailure"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["Enrolled"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["Completed"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["SignatureRequired"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["Signed"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["OutstandingQueries"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if(dtblResources!=null)
                    dtblResources.Dispose();               
            }
        }        
        private void GetSubjectTotals(int pIntCurrentPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblSubjectTotals = null;
            int intRecords;
            string strFinalStatusEDC = string.Empty;
            string strFinalStatusPAPER = string.Empty;
            try
            {
                CTAdmin objAdmin = new CTAdmin();
                Site objSite = new Site();
                Query objQuery = new Query();
                ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
                

                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;

                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM SITE ");
                if (ViewState["AdditionalWhereCondition"].ToString() != "")
                {
                    strQuery.Append("WHERE LOWER(SITEIDENTIFIER) LIKE LOWER('" + ViewState["AdditionalWhereCondition"].ToString() + "')");
                }
                DBHelper objDBHelper = new DBHelper(strTrialName);

                intRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                lblHeading.Text = ViewState["SubjectVal"].ToString() + " " + ViewState["Heading"].ToString() + " (" + intRecords+")";                

                strFinalStatusEDC = objQuery.GetFinalQueryStatus(strTrialName, "E", objDBHelper);
                strFinalStatusPAPER = objQuery.GetFinalQueryStatus(strTrialName, "P", objDBHelper);

                strQuery.Length = 0;
                strQuery.Append("SELECT SITEID, SITEIDENTIFIER,SCREENING,SCREENFAILURE,ENROLLED,COMPLETED,SIGNATUREREQUIRED,SIGNED,QUERIES,RANK FROM( ");
                strQuery.Append(" SELECT SITE.SITEID,SITE.SITEIDENTIFIER,");
                strQuery.Append(" (SELECT COUNT(*) FROM CRFDATA WHERE CRFDATA.SITEID = SITE.SITEID AND CRFDATA.SUBJECTSTATUS = 'Screening') AS SCREENING, ");
                strQuery.Append(" (SELECT COUNT(*) FROM CRFDATA WHERE CRFDATA.SITEID = SITE.SITEID AND CRFDATA.SUBJECTSTATUS = 'Screen Failure') AS SCREENFAILURE, ");
                strQuery.Append(" (SELECT COUNT(*) FROM CRFDATA WHERE CRFDATA.SITEID = SITE.SITEID AND CRFDATA.SUBJECTSTATUS = 'Enrolled') AS ENROLLED, ");
                strQuery.Append(" (SELECT COUNT(*) FROM CRFDATA WHERE CRFDATA.SITEID = SITE.SITEID AND CRFDATA.SUBJECTSTATUS = 'Completed') AS COMPLETED, ");
                strQuery.Append(" (SELECT COUNT(*) FROM CRFDATA WHERE CRFDATA.SITEID = SITE.SITEID AND CRFDATA.SUBJECTSTATUS = 'Signature Required') AS SIGNATUREREQUIRED, ");
                strQuery.Append(" (SELECT COUNT(*) FROM CRFDATA WHERE CRFDATA.SITEID = SITE.SITEID AND CRFDATA.SUBJECTSTATUS = 'Signed') AS SIGNED, ");
                strQuery.Append(" (SELECT COUNT(*) FROM QUERYMASTER A, QUERYDETAILS B, CRFDATA C, SITE D WHERE A.STATUS NOT IN('F','" + strFinalStatusEDC + "','"+strFinalStatusPAPER+"') AND ");
                strQuery.Append(" A.QUERYID=B.QUERYID AND C.CRFOBJECTID=B.CRFOBJECTID AND D.SITEID = C.SITEID AND D.SITEID = SITE.SITEID) AS QUERIES, ");
                strQuery.Append(" ROW_NUMBER() OVER(ORDER BY SITE.SITEIDENTIFIER ASC ) AS RANK FROM SITE ");
                if (ViewState["AdditionalWhereCondition"].ToString() != "")
                {
                    strQuery.Append("WHERE LOWER(SITE.SITEIDENTIFIER) LIKE LOWER('" + ViewState["AdditionalWhereCondition"].ToString() + "')");
                }
                strQuery.Append(" GROUP BY SITE.SITEID, SITE.SITEIDENTIFIER) ");
                strQuery.Append(" SUBJECTTOTAL WHERE RANK BETWEEN " + intStartNum + " AND " + intEndNum + "");
                dtblSubjectTotals = objDBHelper.FillDataTable(strQuery.ToString());
                dbgSubjectTotals.EmptyDataText = ViewState["SearchCriteria"].ToString();
                ctlCustomPaging.intTotalRecords = intRecords;
                dbgSubjectTotals.DataSource = dtblSubjectTotals;
                dbgSubjectTotals.DataBind();                
            }
            catch (Exception ExGetSubjectTotals)
            {
                AccLogHandler.LogException(strTrialName, ExGetSubjectTotals);
            }
            finally
            {
                if(dtblSubjectTotals!=null)
                    dtblSubjectTotals.Dispose();                
            }
        }
        protected void dbgSubjectTotals_RowDataBound(object sender, GridViewRowEventArgs e)
        {          
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderSite = (Label)e.Row.Cells[0].FindControl("lblHeaderSite");
                    Label lblHeaderScreening = (Label)e.Row.Cells[1].FindControl("lblHeaderScreening");
                    Label lblHeaderScreenFailure = (Label)e.Row.Cells[2].FindControl("lblHeaderScreenFailure");
                    Label lblHeaderEnrolled = (Label)e.Row.Cells[3].FindControl("lblHeaderEnrolled");
                    Label lblHeaderCompleted = (Label)e.Row.Cells[4].FindControl("lblHeaderCompleted");
                    Label lblHeaderSignRequired = (Label)e.Row.Cells[5].FindControl("lblHeaderSignRequired");
                    Label lblHeaderSigned = (Label)e.Row.Cells[6].FindControl("lblHeaderSigned");
                    Label lblHeaderQueries = (Label)e.Row.Cells[7].FindControl("lblHeaderQueries");

                    lblHeaderSite.Text = ViewState["Site"].ToString();
                    lblHeaderScreening.Text = ViewState["Screening"].ToString();
                    lblHeaderScreenFailure.Text = ViewState["ScreenFailure"].ToString();
                    lblHeaderEnrolled.Text = ViewState["Enrolled"].ToString();
                    lblHeaderCompleted.Text = ViewState["Completed"].ToString();
                    lblHeaderSignRequired.Text = ViewState["SignatureRequired"].ToString();
                    lblHeaderSigned.Text =  ViewState["Signed"].ToString();
                    lblHeaderQueries.Text = ViewState["OutstandingQueries"].ToString();

                    TextBox txtSiteIDs = (TextBox)e.Row.Cells[0].FindControl("txtSiteIDs");
                    txtSiteIDs.Text = Convert.ToString(ViewState["SiteText"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSiteName = (Label)e.Row.Cells[0].FindControl("lblSiteName");
                    Label lblScreening = (Label)e.Row.Cells[1].FindControl("lblScreening");
                    Label lblScreenFailure = (Label)e.Row.Cells[2].FindControl("lblScreenFailure");
                    Label lblEnrolled = (Label)e.Row.Cells[3].FindControl("lblEnrolled");
                    Label lblCompleted = (Label)e.Row.Cells[4].FindControl("lblCompleted");
                    Label lblSignRequired = (Label)e.Row.Cells[5].FindControl("lblSignRequired");
                    Label lblSigned = (Label)e.Row.Cells[6].FindControl("lblSigned");
                    Label lblOutStandingQueries = (Label)e.Row.Cells[7].FindControl("lblOutStandingQueries");

                    lblSiteName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblScreening.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENING"));
                    lblScreenFailure.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SCREENFAILURE"));
                    lblEnrolled.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ENROLLED"));
                    lblCompleted.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMPLETED"));
                    lblSignRequired.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SIGNATUREREQUIRED"));
                    lblSigned.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SIGNED"));
                    lblOutStandingQueries.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERIES"));

                    intScreeningTotals = intScreeningTotals + Convert.ToInt32(lblScreening.Text);
                    intScreenFailureTotals = intScreenFailureTotals + Convert.ToInt32(lblScreenFailure.Text);    
                    intEnrolledTotals = intEnrolledTotals + Convert.ToInt32(lblEnrolled.Text);
                    intCompletedTotals = intCompletedTotals + Convert.ToInt32(lblCompleted.Text);
                    intSignRequiredTotals = intSignRequiredTotals + Convert.ToInt32(lblSignRequired.Text);
                    intSignedTotals = intSignedTotals + Convert.ToInt32(lblSigned.Text);
                    intQueriesTotals = intQueriesTotals + Convert.ToInt32(lblOutStandingQueries.Text);    
                }
                if (e.Row.RowType == DataControlRowType.Footer)
                {                    
                    Label lblTotals = (Label)e.Row.Cells[0].FindControl("lblTotals");
                    Label lblScreeningTotal = (Label)e.Row.Cells[1].FindControl("lblScreeningTotal");
                    Label lblScreenFailureTotal = (Label)e.Row.Cells[2].FindControl("lblScreenFailureTotal");
                    Label lblEnrolledTotal = (Label)e.Row.Cells[3].FindControl("lblEnrolledTotal");
                    Label lblCompletedTotal = (Label)e.Row.Cells[4].FindControl("lblCompletedTotal");
                    Label lblSignRequiredTotal = (Label)e.Row.Cells[5].FindControl("lblSignRequiredTotal");
                    Label lblSignedTotal = (Label)e.Row.Cells[6].FindControl("lblSignedTotal");
                    Label lblOutStandingQueriesTotal = (Label)e.Row.Cells[7].FindControl("lblOutStandingQueriesTotal");

                    lblTotals.Text = "Totals";
                    lblScreeningTotal.Text= intScreeningTotals.ToString();
                    lblScreenFailureTotal.Text = intScreenFailureTotals.ToString(); 
                    lblEnrolledTotal.Text = intEnrolledTotals.ToString();
                    lblCompletedTotal.Text = intCompletedTotals.ToString();
                    lblSignRequiredTotal.Text = intSignRequiredTotals.ToString();
                    lblSignedTotal.Text = intSignedTotals.ToString();
                    lblOutStandingQueriesTotal.Text = intQueriesTotals.ToString();
                }
            }
            catch (Exception ExdbgSubjectTotalsRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgSubjectTotalsRowDataBound);
            }
            finally
            { 
            }
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        private void Filter()
        {
            string strAdditionalWhereCondition = string.Empty;
            string strSiteSearchText = string.Empty;
            string strInvNameSearchText = string.Empty;
            string strSubjectIDSearchText = string.Empty;
            string strInitialsSearchText = string.Empty;

            GridViewRow gvRow = dbgSubjectTotals.HeaderRow;
            TextBox txtSiteIDs = (TextBox)gvRow.Cells[0].FindControl("txtSiteIDs");

            if (txtSiteIDs.Text.Trim() != string.Empty)
            {
                strSiteSearchText = txtSiteIDs.Text.Replace('*', '%');
                strAdditionalWhereCondition = strSiteSearchText;
                ViewState["SiteText"] = txtSiteIDs.Text;
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetSubjectTotals(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["SiteText"] = string.Empty;
            hinhSiteIDs.Value = "";
            GetSubjectTotals(1);
        }
    }
}