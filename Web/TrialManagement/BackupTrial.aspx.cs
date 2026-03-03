
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : BackupTrial.aspx.cs
Type : Trial Interface 
Description : This page is used to list the backup trial jobs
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
    public partial class BackupTrial : AcceliantMaster.AccSortingPage
    {       

        int intTrialID = 0;
        int intRecPerPage = 0;
        int intCurrentPage = 1;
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
                GetPermissions();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;                 
                    Localization();
                    ViewState["SortExpression"] = "JOBID ASC";
                    ViewState["AdditionalWhereCondition"] = string.Empty;              
                    dbgGridDataList.Attributes["SortExpression"] = "JOBID ASC,";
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
                string lstrTimeZone = string.Empty;
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                lstrTimeZone = Session["USERTIMEZONE"].ToString();
                intTrialID = Convert.ToInt32(Session["strTrialID"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }          
        }
        #endregion
        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : PRAKASH NATARAJAN
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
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
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        cmdFilter.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        cmdReset.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        dbgGridDataList.EmptyDataText = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrGridHeaderResourceId = { "RES_LBL_AUDTERM_JOBID", "RES_TRMLIST_JBNM", "RES_LNK_JOBLST_JBTYPE", "RES_LBL_VIEWALTRMS_LMDT", 
                                                           "RES_LNK_JOBLST_JBSTAT", "RES_LBL_BACKUPLOG", "RES_LBL_JOBCREATIONDATE" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrGridHeaderResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        ViewState["HeadingJobID"] = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        ViewState["HeadingJobName"] = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        ViewState["HeadingJobType"] = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        ViewState["HeadinglastModifyDate"] = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        ViewState["HeadingJobStatus"] = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        ViewState["HeadingBackupLog"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        ViewState["HeadingBackupDate"] = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    }
                }
                string[] lstrarrWildCardmsgResourceId = { "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_TRMLIST_JBNM" };
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrWildCardmsgResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        for (int i = 0; i < ldtblResources.Rows.Count; i++)
                        {
                            lblJobNameSearchResult.Text = lblJobNameSearchResult.Text + " " + ldtblResources.Rows[i]["RESOURCEVALUE"].ToString();
                        }
                        lblJobNameSearchResult.Text.Trim();
                    }
                }
            }

            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }           
        }
        #endregion
        #region GetPermissions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the backupTrial
        Author : PRAKASH NATARAJAN
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            try
            {
                int lintRoleId = 0;
                string lstrModifyBackupSchedulePermission = string.Empty;
                strClientID = Convert.ToString(Session["ClientID"]);
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3710"))
                {
                    if (ldtblRole!=null && ldtblRole.Rows.Count > 0)
                    {
                        lstrModifyBackupSchedulePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        ViewState["ModifyBackupSchedulePermission"] = lstrModifyBackupSchedulePermission;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
            }
        }
        #endregion
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGridDataList
        Description : To List of Jobs based on trials
        Author : PRAKASH NATARAJAN
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            int lintStartNum = 0;
            int lintEndNum = 0;
            int lintTotalRecords = 0;              
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            CoreLibrary.TrialManagement objDBTrials = new CoreLibrary.TrialManagement();
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                lintStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                lintEndNum = lintStartNum + intRecPerPage - 1;
                DataTable ldtblTrials = objDBTrials.GetJobList(intTrialID, ViewState["AdditionalWhereCondition"].ToString(),ViewState["SortExpression"].ToString(), lintStartNum, lintEndNum, ref lintTotalRecords);
                {
                    ctlCustomPaging.intTotalRecords = lintTotalRecords;
                    lblJobListHeading.Text = Convert.ToString(Session["showTrialName"]) + " - Job List" + " (" + lintTotalRecords + ")";
                    dbgGridDataList.DataSource = ldtblTrials;
                    dbgGridDataList.DataBind();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
        #endregion

        protected void dbgJobList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkHeaderjobID = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderjobID");
                    LinkButton lnkHeaderjobName = (LinkButton)e.Row.Cells[1].FindControl("lnkHeaderjobName");
                    LinkButton lnkHeaderjobType = (LinkButton)e.Row.Cells[2].FindControl("lnkHeaderjobType");
                    LinkButton lnkHeaderJobStatus = (LinkButton)e.Row.Cells[3].FindControl("lnkHeaderJobStatus");
                    LinkButton lnkBackupDate = (LinkButton)e.Row.Cells[4].FindControl("lnkBackupDate");

                    lnkHeaderjobID.Text = Convert.ToString(ViewState["HeadingJobID"]);
                    lnkHeaderjobName.Text = Convert.ToString(ViewState["HeadingJobName"]);
                    lnkHeaderjobType.Text = Convert.ToString(ViewState["HeadingJobType"]);
                    lnkBackupDate.Text = Convert.ToString(ViewState["HeadingBackupDate"]);
                    lnkHeaderJobStatus.Text = Convert.ToString(ViewState["HeadingJobStatus"]);


                    TextBox txtjobid = (TextBox)e.Row.Cells[0].FindControl("txtjobid");
                    TextBox txtjobname = (TextBox)e.Row.Cells[1].FindControl("txtjobname");
                    TextBox txtjobtype = (TextBox)e.Row.Cells[2].FindControl("txtjobtype");
                    TextBox txtjobStatus = (TextBox)e.Row.Cells[3].FindControl("txtjobStatus");
                  //  txtjobid.Text = Convert.ToString(ViewState["JobID"]);
                    txtjobname.Text = Convert.ToString(ViewState["txtjobname"]);
                    txtjobtype.Text = Convert.ToString(ViewState["txtjobtype"]);
                    txtjobStatus.Text = Convert.ToString(ViewState["txtjobStatus"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblJobID = (Label)e.Row.Cells[0].FindControl("lblJobID");
                    HiddenField hinhJobID = (HiddenField)e.Row.Cells[0].FindControl("hinhJobID");
                    HyperLink lnkJobName = (HyperLink)e.Row.Cells[1].FindControl("lnkJobName");
                    Label lblJobName = (Label)e.Row.Cells[1].FindControl("lblJobName");
                    Label lblJobType = (Label)e.Row.Cells[2].FindControl("lblJobType");
                    Label lblJobStatus = (Label)e.Row.Cells[3].FindControl("lblJobStatus");
                    Label lblBackupDate = (Label)e.Row.Cells[4].FindControl("lblBackupDate");


                    lblJobID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBID"));
                    hinhJobID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBID"));
                    lnkJobName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBNAME"));

                    lblJobType.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBTYPE"));
                    lblBackupDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREQUENCYDATE"));
                    lblJobStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBSTATUS"));
                    if (Convert.ToString(ViewState["ModifyBackupSchedulePermission"]) != "1")
                        lnkJobName.Style.Add("display", "none");
                    else
                        lblJobName.Style.Add("display", "none");
                    lnkJobName.NavigateUrl = "CreateUpdateBackupTrial.aspx?Mode=E&JobID='" + hinhJobID.Value + "'&Module=BackupTrial&PageSelected=BackupTrial";

                }
            }
            catch (Exception ExdbgJobListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgJobListRowDataBound);
            }           
        }

        #region "Sorting Methods"     
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgGridDataList, e));
        }   

        #endregion "Sorting Methods"
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterGrid(new string[,] { { "txtjobname", "JOBNAME" }, { "txtjobtype", "JOBTYPE" }, { "txtjobStatus", "JOBSTATUS" } });
                if (Convert.ToString(ViewState["FilterErrorMessage"]) != string.Empty)
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["FilterErrorMessage"]) + "');</script>", false);                    
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset(new string[] { "txtjobname", "txtjobtype", "txtjobStatus" });
        }

    }
}