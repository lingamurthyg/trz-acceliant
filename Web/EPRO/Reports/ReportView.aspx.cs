//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ReportView.aspx.cs
//   CLASS NAME(S)	    : ReportView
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
using CrystalDecisions.CrystalReports.Engine;
using EProCommonLib;
using System.Data;
using System.Configuration;
using Acceliant.Domain.Epro.Entities;
using Acceliant.Epro.Presenters;
using System.IO;
using CrystalDecisions.Shared;
using System.Globalization;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
/// <summary>
/// This class is used to view the patient summary report in pdf format.
/// </summary>
namespace Acceliant.EPRO.Reports
{
    public partial class ReportView : System.Web.UI.Page
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
       protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;
                EProCommon eProCommon = new EProCommon();
                ReportDocument report = new ReportDocument();
                string crfObjectIdForUser = string.Empty;
                string errorMsg = string.Empty;
                string trialName = string.Empty;
                string userName = string.Empty;
                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }
                if (Session["UserName"] != null)
                {
                    userName = Session["UserName"].ToString();
                }
                bool res = eProCommon.GetCRFObjectIdForUser(trialName, userName, ref crfObjectIdForUser, ref errorMsg);
                DataTable dtVisitInfo = new DataTable();
                res = eProCommon.GetAllePROVisitInfo(trialName, Convert.ToInt32(crfObjectIdForUser), ref dtVisitInfo, ref errorMsg);
                EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(Session["TrialName"].ToString());
                string reportFile = string.Empty;
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    reportFile = eproConfigItems.DataFilePath + "\\DeployedRepDefns\\Oracle\\PatientSummaryReport.rpt";
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    reportFile = eproConfigItems.DataFilePath + "\\DeployedRepDefns\\SqlServer\\PatientSummaryReport.rpt";
                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                lblHeader.Text = resources["RES_REPHEADER_SUBJSUMMERYREPORT"];
                if (File.Exists(reportFile))
                {
                    report.Load(reportFile);

                    dtVisitInfo.DefaultView.Sort = "VISITID ASC";

                    DataTable dtVisits = dtVisitInfo.DefaultView.ToTable();

                    ListOfVisitsInfo listOfVisitsInfo = new ListOfVisitsInfo();
                    for (int i = 0; i < dtVisits.Rows.Count; i++)
                    {
                        VisitInfo visitInfo = new VisitInfo();
                        visitInfo.PatientStatus = resources["RES_REP_SUBJSTATUSACTIVE"];
                        if (dtVisits.Rows[i]["ENROLLMENTDATE"].ToString() == "")
                        {
                            visitInfo.VisitDate = (Convert.ToDateTime(dtVisits.Rows[i]["SCREENINGDATE"].ToString()).AddDays(Convert.ToInt32(dtVisits.Rows[i]["NUMDAYSFROMENROLLMENT"].ToString()))).ToShortDateString();
                        }
                        else
                        {
                            visitInfo.VisitDate = (Convert.ToDateTime(dtVisits.Rows[i]["ENROLLMENTDATE"].ToString()).AddDays(Convert.ToInt32(dtVisits.Rows[i]["NUMDAYSFROMENROLLMENT"].ToString()))).ToShortDateString();
                        }

                        visitInfo.VisitName = dtVisits.Rows[i]["VISITNAME"].ToString();
                        visitInfo.CRFFormName = dtVisits.Rows[i]["SECTIONNAME"].ToString();
                        string sectionStatus = dtVisits.Rows[i]["SECTIONSTATUS"].ToString();

                        if (string.Compare(sectionStatus, "C", true) == 0 || string.Compare(sectionStatus, "I", true) == 0)
                        {
                            visitInfo.CRFFormStatus = resources["RES_REP_COMPLETE"];
                        }
                        else
                        {
                            visitInfo.CRFFormStatus = resources["RES_REP_INCOMPLETE"];
                        }

                        listOfVisitsInfo.ListOfVisits.Add(visitInfo);
                    }

                    report.SetDataSource(listOfVisitsInfo.ListOfVisits);
                    ExportOptions exportOpts = new ExportOptions();
                    DiskFileDestinationOptions diskOpts = new DiskFileDestinationOptions();
                    string date = DateTime.Now.ToString("ddMMyyyy hhmmss");
                    string fileName = eproConfigItems.DataFilePath + "\\Repviews\\PatientSummaryReport_" + userName + "_" + date + ".pdf";

                    exportOpts = report.ExportOptions;
                    exportOpts.ExportDestinationType = ExportDestinationType.DiskFile;
                    diskOpts.DiskFileName = fileName;
                    exportOpts.DestinationOptions = diskOpts;
                    report.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat, fileName);
                    report.Close();

                    System.Net.WebClient client = new System.Net.WebClient();
                    Byte[] buffer = client.DownloadData(fileName);

                    if (buffer != null)
                    {
                        HttpContext context = HttpContext.Current;

                        context.Response.ContentType = "application/pdf";
                        context.Response.AddHeader("content-disposition", buffer.Length.ToString());
                        context.Response.BinaryWrite(buffer);
                        context.Response.End();
                    }
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                    lblMessage.Text = resources["RES_ERRMSG_REPORTNOTFOUND"];
                }
            }
            catch (System.Threading.ThreadAbortException exThread)
            {
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }
    }
}