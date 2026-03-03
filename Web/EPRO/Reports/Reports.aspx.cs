//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Reports.aspx.cs
//   CLASS NAME(S)	    : Reports
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Sep-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EProCommonLib;
using System.Data;
using System.Globalization;
using Acceliant.LogHandler;
/// <summary>
/// This class is used to provide the patient summary report.
/// </summary>
namespace Acceliant.EPRO.Reports
{
    public partial class Reports : System.Web.UI.Page
    {

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;
                Session["pageInfo"] = "pnlReports";
                if (!IsPostBack)
                {
                    string errMsg = string.Empty;
                    EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                    Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                    lblReports.Text = resources["RES_LBL_REPORTS"];
                    string errorMessage = string.Empty;
                    DataTable dtReports = new DataTable();
                    DataRow newRow;
                    DataColumn dcReportName = new DataColumn("REPORTNAME");
                    DataColumn dcReportFileName = new DataColumn("RPTFILENAME");
                    dtReports.Columns.Add(dcReportName);
                    dtReports.Columns.Add(dcReportFileName);
                    newRow = dtReports.NewRow();
                    newRow["REPORTNAME"] = resources["RES_REP_NAME"];//"Patient Summary Report";
                    newRow["RPTFILENAME"] = "PatientSummaryReport.rpt";
                    dtReports.Rows.Add(newRow);
                    dtReports.AcceptChanges();
                    if (dtReports.Rows.Count > 0)
                    {
                        bltlstReports.DataTextField = "REPORTNAME";
                        bltlstReports.DataValueField = "RPTFILENAME";
                        bltlstReports.DataSource = dtReports;
                        bltlstReports.DataBind();
                    }
                    else
                    {
                        bltlstReports.Visible = false;
                    }
                }

            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }

    }
}