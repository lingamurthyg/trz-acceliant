/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : ReportDetails.aspx.cs
Type : User Interface 
Description : This class is used to show the  Report Details
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Nov-2012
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

namespace Acceliant.Reports
{
    public partial class ReportDetails : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
                    
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Default";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    strTrialName = Session["TrialName"].ToString();
                    strLanguage = Session["Language"].ToString();
                    strLoginID = Session["LoginID"].ToString();
                    ViewState["REPORTID"] = Request.QueryString["ReportID"].ToString();
                    Localization();
                    GetReportScheduleInfo(strTrialName, ViewState["REPORTID"].ToString());
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
        }

    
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
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {
                string[] arrstrResourceLabel = {"RES_LBL_REPORTDETAILS",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_LBL_REPRTNAME",
                                                "RES_LBL_DEFINITIONNAME",
                                                "RES_LBL_RENEWALFREQUENCY",
                                                "RES_BTN_EDITSCHEDULE",
                                                "RES_LBL_MODJOBS_ONDMND",
                                                "RES_LBL_FILTERS",
                                                "RES_BTN_BACKUPPERCASE"
                                                };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblReportListHeading.Text = dtblReourceList.Rows[0][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[1][1].ToString() + " : " + dtblReourceList.Rows[2][1].ToString();
                    lblFieldReportName.Text = dtblReourceList.Rows[3][1].ToString();
                    lblReportDefinition.Text = dtblReourceList.Rows[4][1].ToString();
                    lblRenewalFrequency.Text = dtblReourceList.Rows[5][1].ToString();
                    lblEditSchedule.Text = dtblReourceList.Rows[6][1].ToString();
                    cmdEditSchedule.Text = dtblReourceList.Rows[6][1].ToString();
                    ViewState["ONDEMAND"] = dtblReourceList.Rows[7][1].ToString();
                    lblFilters.Text = dtblReourceList.Rows[8][1].ToString();
                    cmdBack.Text = dtblReourceList.Rows[9][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogException(strTrialName, exReource);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblReourceList != null)
                {
                    dtblReourceList.Dispose();
                }
            }
        }
        #endregion

        #region GetReportScheduleInfo

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetReportScheduleInfo
        Description   : This Method is used to get report information
        Author        : R.SaravanaPerumal
        Arguments     : TrialName,Report Id
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetReportScheduleInfo(string pstrTrialName, string pstrReportId)
        {
            DataTable dtblReportInfo = null;
            DataTable dtblReportParamVal = null;
            DataTable dtblReportDetails = null;
            ReportManagement objReport = null;
            Report objReports = null;
            try
            {
                objReports = new Report();
                dtblReportInfo = new DataTable();
                dtblReportDetails = new DataTable();
                objReport = new ReportManagement();
                objReport.GetReportScheduleDetail(strTrialName, ViewState["REPORTID"].ToString(), ref dtblReportDetails);
                objReport.GetReportScheduleInfo(pstrTrialName, pstrReportId, ref dtblReportInfo);
                lblReportName.Text = "- " + dtblReportInfo.Rows[0]["REPORTNAME"].ToString();
                lblDBReportName.Text = dtblReportInfo.Rows[0]["REPORTNAME"].ToString();
                lblDBReportDefinition.Text = dtblReportInfo.Rows[0]["REPORTDEFNNAME"].ToString();
                if (dtblReportInfo.Rows[0]["REPORTMODE"].ToString() == "0")
                    lblDBRenewalFrequency.Text = ViewState["ONDEMAND"].ToString();
                else
                    lblDBRenewalFrequency.Text = objReports.FindNextDateTime(dtblReportDetails.Rows[0]["REPORTFREQ"].ToString(), dtblReportDetails.Rows[0]["STARTDATE"].ToString(), dtblReportDetails.Rows[0]["REPORTRUNTIME"].ToString(), dtblReportDetails.Rows[0]["REPORTDATECOUNT"].ToString(), dtblReportDetails.Rows[0]["REPORTDAYS"].ToString(), Session["TimeDiffGMT"].ToString());

                dtblReportParamVal = new DataTable();
                dtblReportParamVal = objReports.GetReportScheduleParamVals(pstrTrialName, pstrReportId);
                if (dtblReportParamVal.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtblReportParamVal.Rows)
                        bltFilterValues.Items.Add(drow["FIELDNAME"].ToString());
                }
                
            }
            catch (Exception exReportInfo)
            {
                LogHandler.AccLogHandler.LogException(pstrTrialName, exReportInfo);
            }
            finally
            {
                if (dtblReportInfo != null)
                {
                    dtblReportInfo.Dispose();
                }
                if (dtblReportParamVal != null)
                {
                    dtblReportParamVal.Dispose();
                }
                if (dtblReportDetails != null)
                {
                    dtblReportDetails.Dispose();
                }
                if (objReports != null)
                {
                    objReports = null;
                }
             
            }
        }
        #endregion

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportList.aspx");
        }

        protected void cmdEditSchedule_Click(object sender, EventArgs e)
        {
            Server.Transfer("CreateUpdateReport.aspx?ReportName=" + lblReportDefinition.Text.ToString() + "&ReportID=" + ViewState["REPORTID"].ToString() + "&FromPage=Modify");
        }
         
    }
}