/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : BulkPrintLog.aspx.cs
Type : Forum Interface 
Description : This page is used to display the print audit log.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Feb-2013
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

namespace Acceliant.Subjects
{
    public partial class BulkPrintLog : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        double intTimeZoneDiff = 0;
        int intRecPerPage = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER"; 
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();     
                strTimeZone = Session["USERTIMEZONE"].ToString(); 
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);            
                intTimeZoneDiff = Convert.ToDouble(Session["TimeDiffGMT"]);

                if (!IsPostBack)
                {
                    Localization();
                    GetPrintLog();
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
                string[] strarrResourceId = new string[8];
                strarrResourceId[0] = "RES_LBL_PRINTLOG";
                strarrResourceId[1] = "RES_LBL_CANCEL";
                strarrResourceId[2] = "RES_LBL_LOGINID";
                strarrResourceId[3] = "RES_LBL_BULKPRINTREQTIME";
                strarrResourceId[4] = "RES_LBL_BULKPRINTENDTIME";
                strarrResourceId[5] = "RES_LBL_STATUS";
                strarrResourceId[6] = "RES_LBL_BULKPRINTSTATUSPROCESSING";
                strarrResourceId[7] = "RES_LBL_COMPLETED";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();                
                cmdCancel.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgPrintLog.Columns[0].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgPrintLog.Columns[1].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " (" + strTimeZone + ")";
                dbgPrintLog.Columns[2].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " (" + strTimeZone + ")";
                dbgPrintLog.Columns[3].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();                
                ViewState["Processing"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["Completed"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                dbgPrintLog.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                dbgPrintLog.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                dbgPrintLog.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                dbgPrintLog.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();                  
            }
        }
        private void GetPrintLog()
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblPrintLog = new DataTable();            
            try
            {
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT REQUESTEDBY, TO_CHAR(PRINTREQUESTEDTIME+(" + intTimeZoneDiff + "/24),'dd-Mon-yyyy hh24:mi:ss')PRINTREQUESTEDTIME,");
                    strQuery.Append("TO_CHAR(PRINTENDTIME+(" + intTimeZoneDiff + "/24),'dd-Mon-yyyy hh24:mi:ss')PRINTENDTIME, STATUS FROM BULKPRINTLOG");
                }
                else if(Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {                    
                    strQuery.Append("SELECT  REQUESTEDBY,");
                    strQuery.Append("replace(CONVERT(varchar, DATEADD(mi,(" + intTimeZoneDiff + "*60),PRINTREQUESTEDTIME), 106),' ','-') + ' ' + CONVERT(varchar(8), DATEADD(mi,(" + intTimeZoneDiff + "*60),PRINTREQUESTEDTIME), 108) AS PRINTREQUESTEDTIME, ");
                    strQuery.Append("replace(CONVERT(varchar, DATEADD(mi,(" + intTimeZoneDiff + "*60),PRINTENDTIME), 106),' ','-') + ' ' + CONVERT(varchar(8), DATEADD(mi,(" + intTimeZoneDiff + "*60),PRINTENDTIME), 108) AS PRINTENDTIME,");
                    strQuery.Append("STATUS FROM BULKPRINTLOG");                    
                }
                DBHelper objDBHelper = new DBHelper(strTrialName);
                dtblPrintLog = new DataTable();
                dtblPrintLog = objDBHelper.FillDataTable(strQuery.ToString());
                dbgPrintLog.DataSource = dtblPrintLog;
                dbgPrintLog.DataBind();
            }
            catch (Exception ExGetPrintLog)
            {
                AccLogHandler.LogException(strTrialName, ExGetPrintLog);
            }
            finally
            {
                if(dtblPrintLog != null)
                    dtblPrintLog.Dispose();
            }
        }
        protected void dbgPrintLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblLoginID = (Label)e.Row.Cells[0].FindControl("lblLoginID");
                    Label lblRequestTime = (Label)e.Row.Cells[1].FindControl("lblRequestTime");
                    Label lblEndTime = (Label)e.Row.Cells[2].FindControl("lblEndTime");
                    Label lblStatus = (Label)e.Row.Cells[3].FindControl("lblStatus");

                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REQUESTEDBY"));
                    lblRequestTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRINTREQUESTEDTIME"));
                    lblEndTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PRINTENDTIME"));
                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));

                    if (lblStatus.Text == "1")
                    {
                        lblStatus.Text = ViewState["Completed"].ToString();
                    }
                    else
                    {
                        lblStatus.Text = ViewState["Processing"].ToString();
                    }                
                }
            }
            catch (Exception ExPrintLog)
            {
                AccLogHandler.LogException(strTrialName, ExPrintLog);
            }
            finally
            {
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("CRFBulkPrint.aspx?PageSelected=SubjectList");
        }
    }
}