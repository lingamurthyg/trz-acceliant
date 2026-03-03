/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : DashBoard.aspx.cs
Type : Trial Interface 
Description : This page is used to list the User Trials
Author : Prakash Natarajan   
Copyright : Trianz
Current Version : 0.00
Created on : 17-May-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              ChangeDescription
0.01     10-April-2016    Prakash Natarajan   CodeReview comments Fixed
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.DataVisualization.Charting;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using System.Text;
using System.Data;
using Acceliant.CoreLibrary;
using System.Web.Script.Serialization;
using Acceliant.EventHandler;
namespace Acceliant.TrialManagement
{
    public partial class DashBoard : AcceliantMaster.AccSortingPage
    {
        int intRoleId = 0;
        int intRecPerPage = 0;
        int intStartNum = 0;
        int intEndNum = 0;
        int intTotalRecords = 0;
        int intCount = 0;
        string strLanguage = string.Empty;
        string strLoginID = string.Empty;
        DataTable dtblTrialStatus = null;
        string strTrialName = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        public string strClientID = string.Empty;
        string strMessage = string.Empty;
        string strResourceDesc = string.Empty;
        string strTrialPieChartsData = string.Empty;
        string strComponentName = string.Empty;
        string strUTCDateTime = string.Empty;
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
                    if (Session["CurrentPage"] == null)
                        Session["CurrentPage"] = 1;
                    if (Session["REMEMBERPAGE"] != null)
                        Session.Remove("REMEMBERPAGE");
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    ViewState["SortExpression"] = "TRIALSTATUS,TRIALNAME ASC";
                    GetGridDataList(1);
                    dbgGridDataList.Attributes["SortExpression"] = "TRIALSTATUS,TRIALNAME ASC,";
                }
                LoadAllCharts();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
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
                string lstrColor = string.Empty;
                lstrColor = Convert.ToString(Session["COLOR"]);
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strLoginID = Session["LoginID"].ToString();
                Session["TrialName"] = string.Empty;
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                DelMethodWithParam delParam = new DelMethodWithParam(GetGridDataList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                GlobalizationManager objGlobalization = new GlobalizationManager();
                CoreLibrary.TrialManagement objTrialManagement = new CoreLibrary.TrialManagement();
                dtblTrialStatus = objTrialManagement.GetTrialStatus(strLoginID, strClientID, ref intCount);
                strMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_TOTALNOTRIALS", ref strResourceDesc);
                lblTotalTrials.Text = strMessage + " " + intCount;
                if (Convert.ToString(Session["USERTYPE"]) == "D")
                    lnkChangePassword.Visible = false;
                strComponentName = Common.CheckDeviceType();
                strUTCDateTime = TimeZoneUtility.GetUTC();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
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
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            try
            {
                string[] arrstrResourceLabel = {"RES_LNK_CHANGEPASSWORD",   
                                                "RES_LNK_PREFERENCES",    
                                                "RES_LBL_TRIALVIEW", 
                                                "RES_LBL_TRIALSTATUS", 
                                                "RES_LBL_TOTALNOTRIALS",
                                                "RES_LBL_ACTIVE",
                                                "RES_LBL_SUSPENDED",                                                
                                                "RES_LBL_DELETED",
                                                "RES_LBL_TERMINATED",
                                                "RES_LBL_NAME",
                                                "RES_LBL_TYPE",
                                                "RES_LBL_STATUS",
                                                "RES_LBL_FILTER",
                                                "RES_LBL_RESET",
                                                "RES_LBL_SEARCHCRITERIANOTFOUND",
                                                "RES_LBL_CLOSED",
                                                "RES_LBL_RESUMED",
                                                "RES_LBL_TRIALLIST",                                                    
                                                "RES_LBL_WILDCARDSEARCHEX",
                                                "RES_LBL_ANASTERIK",
                                                "RES_LBL_TRIALNAME",
                                                "RES_AUDIT_LOGINSUCCESS",
                                                "RES_MSG_SITEALLOCTEDTOTRIAL"
                                              };
                objGlobalization = new GlobalizationManager();
                using (DataTable ldtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel))
                {
                    if (ldtblReourceList != null && ldtblReourceList.Rows.Count > 0)
                    {
                        lnkChangePassword.Text = ldtblReourceList.Rows[0][1].ToString();
                        lnkPreferences.Text = ldtblReourceList.Rows[1][1].ToString();
                        lblPageHeading.Text = ldtblReourceList.Rows[2][1].ToString();
                        lblTrialStatus.Text = ldtblReourceList.Rows[3][1].ToString();
                        ViewState["TOTALTRIALCOUNT"] = ldtblReourceList.Rows[4][1].ToString();
                        ViewState["ACTIVE"] = ldtblReourceList.Rows[5][1].ToString();
                        ViewState["SUSPENDED"] = ldtblReourceList.Rows[6][1].ToString();
                        ViewState["DELETED"] = ldtblReourceList.Rows[7][1].ToString();
                        ViewState["TERMINATED"] = ldtblReourceList.Rows[8][1].ToString();
                        ViewState["RES_LBL_NAME"] = ldtblReourceList.Rows[9][1].ToString();
                        ViewState["RES_LBL_TYPE"] = ldtblReourceList.Rows[10][1].ToString();
                        ViewState["RES_LBL_STATUS"] = ldtblReourceList.Rows[11][1].ToString();
                        cmdFilter.Text = ldtblReourceList.Rows[12][1].ToString();
                        cmdReset.Text = ldtblReourceList.Rows[13][1].ToString();
                        dbgGridDataList.EmptyDataText = ldtblReourceList.Rows[14][1].ToString();
                        ViewState["CLOSED"] = ldtblReourceList.Rows[15][1].ToString();
                        ViewState["RESUMED"] = ldtblReourceList.Rows[16][1].ToString();
                        ViewState["TRIALLIST"] = ldtblReourceList.Rows[17][1].ToString();
                        lblTrialNameSearchResult.Text = ldtblReourceList.Rows[18][1].ToString() + " " + ldtblReourceList.Rows[19][1].ToString() + " " + ldtblReourceList.Rows[20][1].ToString();
                        ViewState["LOGINSUCESS"] = ldtblReourceList.Rows[21][1].ToString();
                        lblTrialNameSearchResult.Text.Trim();
                        ViewState["RES_MSG_SITEALLOCTEDTOTRIAL"] = ldtblReourceList.Rows[22][1].ToString();
                    }
                }

            }
            catch (Exception exReource)
            {
                AccLogHandler.LogException(strClientID, exReource);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
            }
        }
        #endregion
      
        #region Loading Charts
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : LoadAllCharts
        Description   : Method is used to load all the charts in Home page
        Author        : PRAKASH NATARAJAN
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void LoadAllCharts()
        {
            try
            {
                string lstrJsonHeader = string.Empty;
                string lstrJsonValues = string.Empty;
                string[] lstrarrChartHeader = { Convert.ToString(ViewState["ACTIVE"]), Convert.ToString(ViewState["SUSPENDED"]), Convert.ToString(ViewState["CLOSED"]), Convert.ToString(ViewState["TERMINATED"]) };
                string[] lstrarrChartValues = { Convert.ToString(dtblTrialStatus.Rows[0]["ACTIVE"]), Convert.ToString(dtblTrialStatus.Rows[0]["SUSPENDED"]), Convert.ToString(dtblTrialStatus.Rows[0]["CLOSED"]), Convert.ToString(dtblTrialStatus.Rows[0]["TERMINATED"]) };
                lstrJsonHeader = new JavaScriptSerializer().Serialize(lstrarrChartHeader);
                lstrJsonValues = new JavaScriptSerializer().Serialize(lstrarrChartValues);
                hdnFldHeader.Value = lstrJsonHeader + '|' + lstrJsonValues;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }

        }
        #endregion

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

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGridDataList
        Description : To List selected type trials
        Author : PRAKASH NATARAJAN
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected override void GetGridDataList(int pIntCurrentPage)
        {
            DataTable ldtblTrials = null;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            intStartNum = 0;
            intEndNum = 0;
            try
            {
                ViewState["intCurrentPage"] = pIntCurrentPage;
                intStartNum = (pIntCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                CoreLibrary.TrialManagement objDBTrials = new CoreLibrary.TrialManagement();
                ldtblTrials = objDBTrials.GetTrialList(strLoginID, strClientID, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords);
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                lblTrialListHeading.Text = Convert.ToString(ViewState["TRIALLIST"]) + " (" + intTotalRecords + ")";
                dbgGridDataList.DataSource = ldtblTrials;
                dbgGridDataList.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }

        protected void dbgTrialList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkTrialNameHeader = (LinkButton)e.Row.Cells[0].FindControl("lnkTrialNameHeader");
                    LinkButton lnkTrialTypeHeader = (LinkButton)e.Row.Cells[1].FindControl("lnkTrialTypeHeader");
                    LinkButton lnkTrialStatusHeader = (LinkButton)e.Row.Cells[2].FindControl("lnkTrialStatusHeader");

                    lnkTrialNameHeader.Text = Convert.ToString(ViewState["RES_LBL_NAME"]);
                    lnkTrialTypeHeader.Text = Convert.ToString(ViewState["RES_LBL_TYPE"]);
                    lnkTrialStatusHeader.Text = Convert.ToString(ViewState["RES_LBL_STATUS"]);


                    TextBox txtTrialName = (TextBox)e.Row.Cells[0].FindControl("txtTrialName");
                    TextBox txtTrialType = (TextBox)e.Row.Cells[1].FindControl("txtTrialType");
                    TextBox txtTrialStatus = (TextBox)e.Row.Cells[2].FindControl("txtTrialStatus");

                    txtTrialName.Text = Convert.ToString(ViewState["txtTrialName"]);
                    txtTrialType.Text = Convert.ToString(ViewState["txtTrialType"]);
                    txtTrialStatus.Text = Convert.ToString(ViewState["txtTrialStatus"]);
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);


                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    LinkButton lnkTrialName = (LinkButton)e.Row.Cells[0].FindControl("lnkTrialName");
                    Label lblTrialType = (Label)e.Row.Cells[1].FindControl("lblTrialType");
                    Label lblTrialStatus = (Label)e.Row.Cells[2].FindControl("lblTrialStatus");

                    lnkTrialName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALNAME"));
                    lblTrialType.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALTYPE")).TrimStart(',').TrimEnd(',');
                    lblTrialStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TRIALSTATUS"));

                    if (lblTrialStatus.Text != "ACTIVE")
                    {
                        lnkTrialName.Enabled = false;
                        e.Row.Cells[2].ForeColor = System.Drawing.Color.Red;
                    }
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strClientID, ex);
            }
        }
        protected void dbgTrialList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "LOGINTRIAL")
            {
                GridViewRow clickedRow = ((LinkButton)e.CommandSource).NamingContainer as GridViewRow;
                LinkButton lnkTrial = (LinkButton)clickedRow.FindControl("lnkTrialName");
                strTrialName = lnkTrial.Text.ToString().Trim();
                CoreLibrary.TrialManagement objCount = new CoreLibrary.TrialManagement();
                int lintCount = objCount.GetTrialSiteCount(strTrialName);
                if (lintCount > 0)
                {
                    Session["TrialName"] = strTrialName;
                    EventNotifier objEventNotifier = new EventNotifier();
                    objEventNotifier.LogNonCRFMessage(strTrialName, strComponentName, "F", Session["LoginID"].ToString(), strUTCDateTime, "Login", "CTMS_" + Convert.ToString(Session["ClientID"]), Convert.ToString(ViewState["LOGINSUCESS"]), QueueName.AuditLogQueue);
                    Server.Transfer("~/Portal/Home.aspx?Module=Dashboard");
                }
                else {
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_SITEALLOCTEDTOTRIAL"]) + "');</script>", false);
                    return;
                }
            }
        }
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            try
            {
                FilterGrid(new string[,] { { "txtTrialName", "TRIALNAME" }, { "txtTrialType", "TRIALTYPE" }, { "txtTrialStatus", "TRIALSTATUS" } });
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
            Reset(new string[] { "txtTrialName", "txtTrialType", "txtTrialStatus" });
        }
    }

}