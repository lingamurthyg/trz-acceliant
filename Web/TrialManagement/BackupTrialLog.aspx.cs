/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : BackupTrialLog.aspx.cs
Type : Trial Interface 
Description : This page is used to list the backup trial Log
Author : Prakash Natarajan   
Copyright : Trianz
Current Version : 0.00
Created on : 07-June-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              ChangeDescription
0.01     10-April-2016    Prakash Natarajan   CodeReview comments Fixed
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

namespace Acceliant.TrialManagement
{
    public partial class BackupTrialLog : AcceliantMaster.AccSortingPage
    {
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        int intCurrentPage = 1;
        int intTotalRecords = 0;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;              
        string strClientID = string.Empty;
        delegate void DelMethodWithParam(int strParam);      

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "TIMESTAMP ASC";
                    dbgGridDataList.Attributes["SortExpression"] = "TIMESTAMP ASC,";
                    GetGridDataList(1);
                }
            }
            catch (Exception ExCodingMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExCodingMasterPageLoad);
            }
        }

        #region Initialize
        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : Initialize
    Description : This method is used to Initialize all the entry level variables and controls
    Author : PRAKASH NATARAJAN
    Arguments : N/A
    Returns : N/A
    --------------------------------------------------------------------------------------------------------------------------------
    */
        private void Initialize()
        {
            try
            {
                strClientID = Convert.ToString(Session["ClientID"]);
                strLoginID = Session["LoginID"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Session["USERTIMEZONE"].ToString();
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
        #endregion Initialize

        #region Initialize
        /*
    --------------------------------------------------------------------------------------------------------------------------------
    Function Name : Localization
    Description : This method is used to get the resource list
    Author : PRAKASH NATARAJAN
    Arguments : N/A
    Returns : N/A
    --------------------------------------------------------------------------------------------------------------------------------
    */
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();                
            try
            {
                string[] lstrarrResourceId = new string[19];
                lstrarrResourceId[0] = "RES_LBL_FILTER";
                lstrarrResourceId[1] = "RES_LBL_RESET";
                lstrarrResourceId[3] = "RES_LBL_SEARCHCRITERIANOTFOUND";
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    cmdFilter.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdReset.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    dbgGridDataList.EmptyDataText = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                }
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_CRFPRNTPREVW_TRLNAME", "RES_TRMLIST_JBNM", "RES_LNK_JOBLST_JBTYPE", "RES_LBL_BACKUPDATE", "RES_LBL_STATUS", "RES_LBL_BACKUPFILENAME", "RES_LBL_BACKUPREMARKS" };          
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                ViewState["HeadingTrialName"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["HeadingJobName"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["HeadingJobType"] = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["HeadingBackupDate"] = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["HeadingStatus"] = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["HeadingFilePath"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();             
                ViewState["HeadingBackupRemarks"] = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                }
                string[] lstrarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_TRMLIST_JBNM" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrWildCardmsgResourceId))
                {
                    for (int intLoop = 0; intLoop < ldtblResources.Rows.Count; intLoop++)
                    {
                        lblJobNameSearchResult.Text = lblJobNameSearchResult.Text + " " + ldtblResources.Rows[intLoop]["RESOURCEVALUE"].ToString();
                    }
                    lblJobNameSearchResult.Text.Trim();
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {               
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        #endregion Localization

        #region GetBackupLog
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetBackupLog
      Description : To List the trials BackupLog List 
      Author : PRAKASH NATARAJAN
      Arguments : pIntCurrentPage
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        protected override void GetGridDataList(int pIntCurrentPage)
        {    
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                CoreLibrary.TrialManagement objBackupLog = new CoreLibrary.TrialManagement();
                using (DataTable ldtblBackupLog = objBackupLog.GetTrialsBackupLog(strClientID,ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords))
                {
                    ctlCustomPaging.intTotalRecords = intTotalRecords;
                    lblBackupLogHeading.Text = "Backup Jobs Log" + " (" + intTotalRecords + ")";
                    dbgGridDataList.DataSource = ldtblBackupLog;
                    dbgGridDataList.DataBind();
                }
            }
            catch (Exception ExGetTrialsBackupLog)
            {
                AccLogHandler.LogException(strClientID, ExGetTrialsBackupLog);
            }
        }
        #endregion GetBackupLog

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            try
            {
                Reset();

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            } 
        }
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterGrid(new string[,] { { "txtTrialName", "TRIALNAME" }, { "txtJobName", "JOBNAME" }, { "txtJobType", "FREQUENCYTYPE" }, { "txtJobStatus", "LOGSTATUS" } });
                if (Convert.ToString(ViewState["FilterErrorMessage"]) != string.Empty)
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["FilterErrorMessage"]) + "');</script>", false);                   
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            } 
        }

        #region Reset
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : Reset
      Description : This Method is used to reset the selection
      Author : PRAKASH NATARAJAN
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void Reset()
        {
            try
            {
                Reset(new string[] { "txtTrialName", "txtJobName", "txtJobType","txtJobStatus" });
            }
            catch (Exception ExReset)
            {
                AccLogHandler.LogException(strClientID, ExReset);
            }
        }
        #endregion Reset   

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
            DisplaySortedData(GetSortExpression(dbgGridDataList, e));
        }
        #endregion "Sorting Methods"

        protected void dbgBackupLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkTrialNameHeader = (LinkButton)e.Row.Cells[0].FindControl("lnkTrialNameHeader");
                    LinkButton lnkJobNameHeader = (LinkButton)e.Row.Cells[1].FindControl("lnkJobNameHeader");
                    LinkButton lnkjobTypeHeader = (LinkButton)e.Row.Cells[2].FindControl("lnkjobTypeHeader");
                    LinkButton lnkBackupDateHeader = (LinkButton)e.Row.Cells[3].FindControl("lnkBackupDateHeader");
                    LinkButton lnkJobStatusHeader = (LinkButton)e.Row.Cells[4].FindControl("lnkJobStatusHeader");
                    Label lblFilePathHeader = (Label)e.Row.Cells[5].FindControl("lblFilePathHeader");                   
                    Label lblRemarksHeader = (Label)e.Row.Cells[6].FindControl("lblRemarksHeader");
                    

                    lnkTrialNameHeader.Text = Convert.ToString(ViewState["HeadingTrialName"]);
                    lnkJobNameHeader.Text = Convert.ToString(ViewState["HeadingJobName"]);
                    lnkjobTypeHeader.Text = Convert.ToString(ViewState["HeadingJobType"]);
                    lnkBackupDateHeader.Text = Convert.ToString(ViewState["HeadingBackupDate"]);
                    lnkJobStatusHeader.Text = Convert.ToString(ViewState["HeadingStatus"]);
                    lblFilePathHeader.Text = Convert.ToString(ViewState["HeadingFilePath"]);                   
                    lblRemarksHeader.Text = Convert.ToString(ViewState["HeadingBackupRemarks"]);


                    TextBox txtTrialName = (TextBox)e.Row.Cells[0].FindControl("txtTrialName");
                    TextBox txtJobName = (TextBox)e.Row.Cells[1].FindControl("txtJobName");
                    TextBox txtJobType = (TextBox)e.Row.Cells[2].FindControl("txtJobType");
                    TextBox txtJobStatus = (TextBox)e.Row.Cells[4].FindControl("txtJobStatus");

                    txtTrialName.Text = Convert.ToString(ViewState["txtTrialName"]);
                    txtJobName.Text = Convert.ToString(ViewState["txtJobName"]);
                    txtJobType.Text = Convert.ToString(ViewState["txtJobType"]);
                    txtJobStatus.Text = Convert.ToString(ViewState["txtJobStatus"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);                  

                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    
                    Label lblTrialName = (Label)e.Row.Cells[0].FindControl("lblTrialName");
                    Label lblJobName = (Label)e.Row.Cells[1].FindControl("lblJobName");
                    Label lblJobType = (Label)e.Row.Cells[2].FindControl("lblJobType");
                    Label lblBackupDate = (Label)e.Row.Cells[3].FindControl("lblBackupDate");
                    Label lblJobStatus = (Label)e.Row.Cells[4].FindControl("lblJobStatus");
                    Label lblFilePath = (Label)e.Row.Cells[5].FindControl("lblFilePath");                    
                    Label lblRemarks = (Label)e.Row.Cells[6].FindControl("lblRemarks");


                    lblTrialName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALNAME"));
                    lblJobName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBNAME"));
                    lblJobType.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREQUENCYTYPE"));
                    lblBackupDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"));
                    lblFilePath.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "BACKUPPATH"));
                    lblJobStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGSTATUS"));
                    lblRemarks.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REMARKS"));                    

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
    }
}