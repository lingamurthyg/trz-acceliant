/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : News
File Name : DisplayPubNews.aspx.cs
Type : User Interface 
Description : This class is used to update LMS Pass status
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 03-Sep-2012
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

namespace Acceliant.News
{
    public partial class DisplayPubNews : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        int intNewsItemId = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            Localization();
            GetPublishedNewsDetail();
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request.QueryString["NEWSITEMID"] != null)
                {
                    intNewsItemId = Convert.ToInt32(Request.QueryString["NEWSITEMID"]);
                }
            }
            catch (Exception ExInitialize)
            {
                AccLogHandler.LogException(strTrialName, ExInitialize);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[5];
                strarrResourceId[0] = "RES_LBL_DISPLAYPUBNEWS";
                strarrResourceId[1] = "RES_LBL_READNEWS";
                strarrResourceId[2] = "RES_LBL_PUBLISHEDDATETIME";
                strarrResourceId[3] = "RES_LBL_SUBMITTEDBY";
                strarrResourceId[4] = "RES_MSG_NEWSITEMNOTFOUND";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblPublishedDateTime.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblSubmittedBy.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["NewsNotFound"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPublishedNewsDetail
        Description : This Method is used to Get Published News Detail
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPublishedNewsDetail()
        {
            IDataReader drdrGroup = null;
            string strSelectQuery = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconGroup = objDBHelper.GetConnObject();
                strSelectQuery = "SELECT NEWSITEMID, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSelectQuery = strSelectQuery + " TO_CHAR(PUBLISHDATE+(" + pdbltzdiff + "/24),'dd-Mon-yyyy hh24:mi:ss') as PUBLISHDATE, ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSelectQuery = strSelectQuery + " Replace(CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff + "*60),PUBLISHDATE),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + pdbltzdiff + "*60),PUBLISHDATE),108) as PUBLISHDATE, ";
                strSelectQuery = strSelectQuery + " NEWSTITLE, NEWSDESCRIPTION,LOGINID FROM NEWSPAGEPUBLISHED WHERE NEWSITEMID = '" + intNewsItemId.ToString() + "'";
                drdrGroup = objDBHelper.ExecuteDataReader(strSelectQuery, dconGroup);
                if (drdrGroup.FieldCount > 0)
                {
                    pnlNews.Visible = true;
                    lblMessage.Visible = false;
                    while (drdrGroup.Read())
                    {
                        lblPublishedDateTime.Text = lblPublishedDateTime.Text + ": " + Convert.ToString(drdrGroup["PUBLISHDATE"]);
                        lblSubmittedBy.Text = lblSubmittedBy.Text + ": " + Convert.ToString(drdrGroup["LOGINID"]);
                        lblNewsTitle.Text = Convert.ToString(drdrGroup["NEWSTITLE"]);
                        lblNewsDesc.Text = Convert.ToString(drdrGroup["NEWSDESCRIPTION"]);
                    }
                }
                else
                {
                    pnlNews.Visible = false;
                    lblMessage.Visible = true;
                    lblMessage.Text = ViewState["NewsNotFound"].ToString();
                }
            }
            catch (Exception ExGetPublishedNewsDetail)
            {
                AccLogHandler.LogException(strTrialName, ExGetPublishedNewsDetail);
            }
            finally
            {
                if (drdrGroup != null)
                {
                    drdrGroup.Dispose();
                    drdrGroup = null;
                }
            }
        }
    }
}