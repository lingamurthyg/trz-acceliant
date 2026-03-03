/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : JobAuditLog.aspx.cs
Type : Coding Interface 
Description : This page is used to display the AuditLogs.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 09-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version  Date           Author          Change Description
2034    12-Aug-2013     SaranyaDevi     Code Review comments fixed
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

namespace Acceliant.Coding
{
    public partial class JobAuditLog : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            strColor = Session["COLOR"].ToString();
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString(); 

            if (!IsPostBack)
            {
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }

                Localization();
                GetAuditList();
            }            
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = new DataTable();
            try
            {
                string[] strarrResourceID = { "RES_LBL_JOBAUDLOG_PAGE_HEADER", "RES_LBL_JOBAUDLOG_TBLCOL_STATUS_HEADER", "RES_LBL_JOBAUDLOG_TBLCOL_DATE_HEADER", "RES_LBL_JOBAUDLOG_PAGE_MSG", "RES_BTN_CLOSE" };
                objGlobalization = new GlobalizationManager();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                dbgAuditList.Columns[0].HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgAuditList.Columns[1].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();                          
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
                if(objGlobalization != null)
                objGlobalization = null;
            }
        }
        private void GetAuditList()
        {
            DataTable dtblAuditList = new DataTable();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT JOBSTATUS,LOGDATE from TERMJOBLOG WHERE JOBID = '" + Request.QueryString["JobID"].ToString() + "' ORDER BY LOGDATE");

                objDBHelper = new DBHelper(strTrialName);
                dtblAuditList = objDBHelper.FillDataTable(strQuery.ToString());
                dbgAuditList.DataSource = dtblAuditList;
                dbgAuditList.DataBind();
            }
            catch (Exception ExGetAuditList)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetAuditList);
            }
            finally
            {
                dtblAuditList.Dispose();
                if(objDBHelper != null)
                    objDBHelper = null;
            }
        }
        protected void dbgAuditList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblStatus = (Label)e.Row.Cells[0].FindControl("lblStatus");
                    Label lblDate = (Label)e.Row.Cells[1].FindControl("lblDate");

                    lblStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBSTATUS"));
                    lblDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGDATE"));                    
                }
            }
            catch (Exception ExdbgAuditList)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgAuditList);
            }
        }

    }
}