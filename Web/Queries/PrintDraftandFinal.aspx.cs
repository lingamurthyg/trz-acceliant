/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : PrintUserList.aspx.cs
Type : User Interface 
Description : Thsi page is used to print queries (Converting the selected queries into PDF/WORd format files in the selected report format)
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 24-jun-2013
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

namespace Acceliant.Queries
{
    public partial class PrintDraftandFinal : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    ShowReportTemplates();
                }
                if (Convert.ToString(ViewState["AlertMsg"]) != string.Empty)
                {
                    cmdPrint.Attributes.Add("onclick", "javascript:alert('" + Convert.ToString(ViewState["AlertMsg"]) + "');");
                }
                cmdCancel.Attributes.Add("onclick", "javascript:return fnClose();");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowReportTemplates
        Description : To show avaialble report template
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ShowReportTemplates()
        {
            try
            {
                DBQuery objDBQuery = new DBQuery();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                cboReportTemplate.DataSource = objDBQuery.ShowReportTemplates(strTrialName);
                cboReportTemplate.DataTextField = "RPTFILENAME";
                cboReportTemplate.DataValueField = "RPTFILENAME";
                cboReportTemplate.DataBind();
            }
            catch (Exception ExShowReportTemplates)
            {
                AccLogHandler.LogPageException(strTrialName, ExShowReportTemplates);
            }
            finally
            {
            }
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
                hinhCloseWindow.Value = "0";
                if (!IsPostBack)
                {
                    ViewState["SELETEDQUERYIDLIST"] = string.Empty;
                    if (Request.QueryString["SELETEDQUERYIDLIST"] != null)
                        ViewState["SELETEDQUERYIDLIST"] = Request.QueryString["SELETEDQUERYIDLIST"].ToString();
                    if (Convert.ToString(Request["PageType"]) != null)
                        ViewState["PageType"] = Convert.ToString(Request["PageType"]);
                    if (Convert.ToString(ViewState["PageType"]) == "PrintDraft")
                    {
                        ViewState["PrintMode"] = "A";
                        cmdPrintAndMarkReceived.Enabled = false;
                    }
                    else if (Convert.ToString(ViewState["PageType"]) == "PrintFinal")
                    {
                        ViewState["PrintMode"] = "X";
                        cmdPrintAndMarkReceived.Enabled = true;
                    }
                    else if (Convert.ToString(ViewState["PageType"]) == "Fax")
                    {
                        ViewState["PrintMode"] = "FAX";
                        cmdPrintAndMarkReceived.Enabled = false;
                        radPDF.Enabled = false;
                        radWord.Checked = true;
                    }
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strTrialName, exInitialize);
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
            int lintQueriesCount = 0;
            string[] lstrQueries = ViewState["SELETEDQUERYIDLIST"].ToString().Split(',');
            DataTable dtblResources = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBQuery objDBQuery = new DBQuery();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[13];
                strarrResourceId[0] = "RES_CRFPRNTOPT_PRNTOPT";
                strarrResourceId[1] = "RES_SELTEMPLATE_PAGE_MSG";
                strarrResourceId[2] = "RES_LBL_DOYOUWANTTO";
                strarrResourceId[3] = "RES_BTN_CONVERTQUERYSTOPDF";
                strarrResourceId[4] = "RES_BTN_CONVERTQUERYSTOWORDFORMAT";
                strarrResourceId[5] = "RES_LBL_PRINT";
                strarrResourceId[6] = "RES_BTN_PRINTANDMARKRAISEDSENT";
                strarrResourceId[7] = "RES_LBL_CANCEL";
                strarrResourceId[8] = "RES_MSG_PRINTQUERY_ALERT";
                strarrResourceId[9] = "RES_MSG_CHECKPRINTDRAFTLOG";
                strarrResourceId[10] = "RES_MSG_CHECKPRINTLOG";
                strarrResourceId[11] = "RES_LBL_SENDFAX";
                strarrResourceId[12] = "RES_MSG_BFAX_FXQRIES";
                
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblSelectReportTemplate.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblDoYouWantTo.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                radPDF.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                radWord.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                if (Convert.ToString(ViewState["PrintMode"])=="FAX")
                    cmdPrint.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                else
                    cmdPrint.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdPrintAndMarkReceived.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PRINTQUERY_ALERT"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblMessage.Text = string.Empty;
                lblMessage.Visible = false;
                if (Convert.ToString(ViewState["PrintMode"]) != "FAX")
                {
                    lintQueriesCount = objDBQuery.GetQueriesCount(strTrialName, ViewState["SELETEDQUERYIDLIST"].ToString(), "'Q'");
                    lblMessage.Text = string.Empty;
                    lblMessage.Visible = false;
                    if (Convert.ToString(ViewState["PrintMode"]) == "A")
                        ViewState["AlertMsg"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    else if (Convert.ToString(ViewState["PrintMode"]) == "X")
                        ViewState["AlertMsg"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    if ((lstrQueries.Length - lintQueriesCount) > 0)
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_PRINTQUERY_ALERT"]);
                        lblMessage.Visible = true;
                        lblSelectReportTemplate.Visible = false;
                        lblTemplateColon.Visible = false;
                        cboReportTemplate.Visible = false;
                        lblDoYouWantTo.Visible = false;
                        radPDF.Visible = false;
                        radWord.Visible = false;
                        cmdPrint.Visible = false;
                        cmdPrintAndMarkReceived.Visible = false;
                    }
                }
                else
                {
                    ViewState["AlertMsg"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, exLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }
        private void Print()
        {
            IDbTransaction objTrans = null;
            string strFilter = string.Empty;
            string strFileLoadPath = string.Empty;
            string strFileGenName = string.Empty;
            
            string lstrDescription = string.Empty;
            string[] lstrQueries = ViewState["SELETEDQUERYIDLIST"].ToString().Split(',');
            string lstrReportFileName = cboReportTemplate.SelectedValue;
            int lintLoop = 0;
            string lstrFileFormat = string.Empty;
            try
            {
                Report objReport = new Report();
                DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                DBQuery objDBQuery = new DBQuery();
                if(radPDF.Checked)
                    lstrFileFormat = "pdf";
                else
                    lstrFileFormat = "word";
                strFilter = "{QUERYVIEW.QUERYID} IN [" + ViewState["SELETEDQUERYIDLIST"].ToString() + "]";
                objReport.GenerateReportFile(strTrialName, strLoginID, "1", lstrFileFormat, strFilter, "0", "PrintQueue", lstrReportFileName, strLanguage, "0", "APP", ref strFileLoadPath, ref strFileGenName);
                if (Convert.ToString(ViewState["PrintMode"]) == "X")
                {
                    PrintandMarkRaised(objDBHelper, objTrans);
                    lstrDescription = "Print Final";
                }
                else if(Convert.ToString(ViewState["PrintMode"]) == "A")
                    lstrDescription = "Print Draft";
                Query objQuery = new Query();
                for(lintLoop=0;lintLoop<lstrQueries.Count();lintLoop++)
                {
                    objQuery.LogQueryTrails(strTrialName, Convert.ToInt32(lstrQueries[lintLoop]), lstrDescription, "----", strLoginID, objDBHelper, objTrans);
                }
                objDBQuery.MakePrintLog(strTrialName, strLoginID, lstrQueries.Count(), "----", Convert.ToString(ViewState["PrintMode"]), ViewState["SELETEDQUERYIDLIST"].ToString(), strFileGenName, objDBHelper, objTrans);
                hinhCloseWindow.Value = "1";
                objTrans.Commit();
            }
            catch (Exception ExPrint)
            {
                if (objTrans!=null)
                    objTrans.Rollback();
                AccLogHandler.LogPageException(strTrialName, ExPrint);
            }
            finally
            {
            }
        }

        private void PrintandMarkRaised(DBHelper pobjDBHelper, IDbTransaction pobjTrans)
        {
            bool lblnUpdateStatus = false;
            try
            {
                DBQuery objDBQuery = new DBQuery();
                lblnUpdateStatus = objDBQuery.UpdateQueryStatus(strTrialName, ViewState["SELETEDQUERYIDLIST"].ToString(), "D", "Q", pobjDBHelper, pobjTrans);
            }
            catch (Exception ExPrintandMarkRaised)
            {
                AccLogHandler.LogPageException(strTrialName, ExPrintandMarkRaised);
            }
            finally
            {
            }
        }

        protected void cmdPrint_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(ViewState["PrintMode"]) == "FAX")
            {
                DBQuery objDBQuery = new DBQuery();
                objDBQuery.SendFaxInfoToQueue(strTrialName,strTrialName,strLanguage,1,cboReportTemplate.SelectedValue.Trim(),Convert.ToString(ViewState["SELETEDQUERYIDLIST"]));
                hinhCloseWindow.Value = "1";
            }
            else
            {
                Print();
            }
        }

        protected void cmdPrintAndMarkReceived_Click(object sender, EventArgs e)
        {
            Print();
        }
    }
}