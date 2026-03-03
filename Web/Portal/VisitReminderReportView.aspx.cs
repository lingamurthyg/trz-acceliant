/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : VisitReminderReportView.aspx.cs
Type : User Interface 
Description : This class is used to Generate the Weekly Visit Reminder Report 
Author : Gowrishankar S 
Copyright : Trianz
Current Version : 0.00
Created on : 09-May-2013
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

namespace Acceliant.Portal
{
    public partial class VisitReminderReportView : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strSiteIds = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string lstrResourceDesc = string.Empty;
            try
            {
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLoginID = Session["LoginID"].ToString();
                if (!IsPostBack)
                {
                    GetSiteIds();
                    PrintVisitReminderList();
                }
                lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PRINT", ref lstrResourceDesc);
            }
            catch (Exception ExPageLoad)
            {
                objGlobalization = null;
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
            finally
            {
                objGlobalization = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSiteIds
        Description : This Method is used to get assigned site
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetSiteIds()
        {
            try
            {
                User objUser = new User();
                strSiteIds = objUser.GetUserSiteIds(strTrialName, strLoginID);
                objUser = null;
            }
            catch (Exception ExPrintVisitReminderList)
            {
                AccLogHandler.LogException(strTrialName, ExPrintVisitReminderList);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : PrintVisitReminderList
        Description : This Method is used to Print Visit Reminder List
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void PrintVisitReminderList()
        {
            string strFilter = string.Empty;
            string strFileLoadPath = string.Empty;
            string strFileGenName = string.Empty;
            try
            {
                Report objReport = new Report();
                if(strSiteIds!=string.Empty && strSiteIds != "-10000")
                    strFilter = "{WEEKLYREMINDERVIEW.SITEID} IN ["+strSiteIds+"]";
                objReport.GenerateReportFile(strTrialName, strLoginID, "0", "", strFilter, "0", "WeeklyReminderList", "WeeklyReminderList.rpt", strLanguage, "0", "APP", ref strFileLoadPath, ref strFileGenName);
                plcHolder.Controls.Add(new LiteralControl("<iframe width='1000' height='450' src=../ViewFile.aspx?FromPage=Reports&FilePath=" + Server.UrlEncode(strFileLoadPath) + "></iframe>"));
            }
            catch (Exception ExPrintVisitReminderList)
            {
                AccLogHandler.LogException(strTrialName, ExPrintVisitReminderList);
            }
        }
    }
}