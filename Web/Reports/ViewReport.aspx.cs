/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : ViewReport.aspx.cs
Type : User Interface 
Description : This class is used to View the recurring report 
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 22-Nov-2012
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
using System.Text;
using System.Net;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Reporting;
using CrystalDecisions.CrystalReports.Engine;


namespace Acceliant.Reports
{
    public partial class ViewReport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        int intReportDefnID = 0;
        int intReportID = 0;
        string strFilePath = string.Empty;
        string strFileLoadPath = string.Empty;
        string strFullPath = string.Empty;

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
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLoginID = Session["LoginID"].ToString();
                intReportDefnID = Convert.ToInt32(Request.QueryString["ReportDefID"]);
                intReportID = Convert.ToInt32(Request.QueryString["ReportID"]);
                if (!IsPostBack)
                {
                    Localization();
                    ViewReportFile("View");        
                }
                cmdExport.Attributes.Add("onclick", "javascript:return ClientValidation('" + ViewState["ERRORMSG"].ToString() + "','" + cboFormat.ClientID + "')");
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, exPageLoad);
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

                string[] arrstrResourceLabel = {"RES_LBL_REPORTSCHEDULE",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_LBL_FILTERSOPTIONAL",
                                                "RES_LBL_FIELD",
                                                "RES_LBL_VALUE",
                                                "RES_LBL_ENTERDATEFORMAT",
                                                "RES_LBL_FORMATCOLON",
                                                "RES_LBL_EXPORT",
                                                "RES_BTN_GENERATEREPORT",
                                                "RES_LBL_CANCEL",
                                                "RES_CBO_SUBCHANGEDATA_SELECT",
                                                "RES_LBL_PDF",
                                                "RES_LBL_EXCEL",
                                                "RES_LBL_WORD",
                                                "RES_LBL_CSV",
                                                "RES_LBL_NUMERIC",
                                                "RES_LBL_TEXT",
                                                "RES_LBL_RPTDATE",
                                                "RES_MSG_SELECTEXPORTFORMAT",
                                                "RES_BTN_BACKUPPERCASE"
                                                };

                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblReportSchedule.Text = dtblReourceList.Rows[0][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[1][1].ToString() + " : " + dtblReourceList.Rows[2][1].ToString();
                    lblFormat.Text = dtblReourceList.Rows[7][1].ToString();
                    cmdExport.Text = dtblReourceList.Rows[8][1].ToString();
                    string[] strarrFileTypeId = { "Select", "pdf", "xls", "doc", "csv" };
                    int lintarrLoop = 0;
                    for (int lintcboLoop = 11; lintcboLoop <= 15; lintcboLoop++)
                    {
                        ListItem liFileType = new ListItem(dtblReourceList.Rows[lintcboLoop]["RESOURCEVALUE"].ToString(), strarrFileTypeId[lintarrLoop].ToString());
                        cboFormat.Items.Add(liFileType);
                        lintarrLoop++;
                    }
                    ViewState["ERRORMSG"] = dtblReourceList.Rows[19][1].ToString();
                    cmdBack.Text = dtblReourceList.Rows[20][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogPageException(strTrialName, exReource);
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

        protected void cmdExport_Click(object sender, EventArgs e)
        {
            ViewReportFile("Export");
        }

        private void ViewReportFile(string pstrFrom)
        {
            DataTable dtblReportDetails = null;
            DBHelper objDBHelper = null;
            CTAdmin objCTAdmin = null;
            string strSQL = string.Empty;
            string strLatestFileName = string.Empty;
            try
            {
                dtblReportDetails = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                objCTAdmin = new CTAdmin();
                strSQL = "SELECT FILENAME FROM REPORTVIEWS WHERE REPORTID =" + intReportID + " AND TIMESTAMP=(SELECT MAX(TIMESTAMP)FROM REPORTVIEWS WHERE REPORTID= " + intReportID + ")";
                dtblReportDetails = objDBHelper.FillDataTable(strSQL);
                if (dtblReportDetails.Rows.Count > 0)
                {
                    strFilePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                    strFullPath = strFilePath + strTrialName;
                    if (pstrFrom == "View")
                    {
                        if (dtblReportDetails.Rows[0]["FILENAME"].ToString().IndexOf(".") > 0)
                        {
                            string[] strarrFile = dtblReportDetails.Rows[0]["FILENAME"].ToString().Split('.');
                            strLatestFileName = strarrFile[0].ToString() + ".pdf";
                        }
                        strFileLoadPath = strFullPath + "\\Repviews\\" + strLatestFileName;
                        plcHolder.Controls.Add(new LiteralControl("<iframe width='1100' height='350' src=../ViewFile.aspx?FromPage=Reports&FilePath=" + Server.UrlEncode(strFileLoadPath) + "></iframe>"));
                    }
                    else
                    {
                        string[] strarrGetFileType = null;
                        strarrGetFileType = dtblReportDetails.Rows[0]["FILENAME"].ToString().Split('.');
                        strFilePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                        strFullPath = strFilePath + strTrialName;
                        strFileLoadPath = strFullPath + "\\Repviews\\" + strarrGetFileType[0].ToString() + "." + cboFormat.SelectedValue;
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblReportDetails != null)
                {
                    dtblReportDetails.Dispose();
                }
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
                if (pstrFrom == "Export")
                {
                    Server.Transfer("~/DownloadFile.aspx?FilePath=" + Server.UrlEncode(strFileLoadPath));                
                }
            }
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportList.aspx");
        }

    }
}