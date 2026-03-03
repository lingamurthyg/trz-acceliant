/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : ChangeQueryStatus.aspx.cs
Type : User Interface 
Description : Thsi page is used to change query status
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 26-Jun-2013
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
using Acceliant.CoreLibrary;
using Acceliant.DataHandler;
namespace Acceliant.Queries
{
    public partial class ChangeQueryStatus : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        string strPageType = string.Empty;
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
                hinhCloseWindow.Value = "0";
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                }
                cmdCancel.Attributes.Add("onclick", "javascript:return fnClose();");
            }
            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateQueryStatus()
        Description : This Method is used to Update Query Status
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void UpdateQueryStatus()
        {
            IDbTransaction objTrans = null;
            bool lblnUpdateStatus = false;
            string lstrQueryStatus = string.Empty;
            string lstrStatustoUpdate = string.Empty;
            string lstrDescription = string.Empty;
            string lstrComments = txtComments.Text.Trim().Replace("'", "''");
            int lintLoop=0;
            strPageType = Convert.ToString(ViewState["PageType"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                IDbConnection objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                DBQuery objDBQuery = new DBQuery();
                if (strPageType == "CloseQuery")
                {
                    lstrQueryStatus = "'A','B','Q','D','P','M','U'";
                    lstrStatustoUpdate = "F";
                    lstrDescription = "Query Closed";
                }
                else if (strPageType == "MarkSent")
                {
                    lstrQueryStatus = "'D'";
                    lstrStatustoUpdate = "P";
                    lstrDescription = "Query Sent";
                }
                else if (strPageType == "MarkAnswered")
                {
                    lstrQueryStatus = "'P'";
                    lstrStatustoUpdate = "M";
                    lstrDescription = "Query Received";
                    lstrComments = "----";
                }
                else if (strPageType == "ChangePrintStatus")
                {
                    lstrQueryStatus = "'D'";
                    lstrStatustoUpdate = "Q";
                    lstrDescription = "Query Status Changed";
                }
                lblnUpdateStatus = objDBQuery.UpdateQueryStatus(strTrialName, Convert.ToString(ViewState["SELETEDQUERYIDLIST"]), lstrStatustoUpdate, lstrQueryStatus, objDBHelper, objTrans);
                if (lblnUpdateStatus)
                {
                    Query objQuery = new Query();
                    string[] lstrQueries = ViewState["SELETEDQUERYIDLIST"].ToString().Split(',');
                    for (lintLoop = 0; lintLoop < lstrQueries.Count(); lintLoop++)
                        objQuery.LogQueryTrails(strTrialName, Convert.ToInt32(lstrQueries[lintLoop]), lstrDescription, lstrComments, strLoginID, objDBHelper, objTrans);
                }
                objTrans.Commit();
                hinhCloseWindow.Value = "1";
            }
            catch (Exception ExGetAuditTrialLogInfo)
            {
                if (objTrans!=null)
                    objTrans.Rollback();
                AccLogHandler.LogException(strTrialName, ExGetAuditTrialLogInfo);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            //2000	1	View queries.
            //2001	2	Raise queries.
            //2004	5	Close queries.
            //2005	6	Answer queries.
            //2011	12	Change Printed Status 
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2000,2001,2004,2005,2011");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
                    ViewState["RaisePermission"]= dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["ClosePermission"] = dtblRole.Rows[2]["PERMISSION"].ToString();
                    ViewState["AnswerPermission"] = dtblRole.Rows[3]["PERMISSION"].ToString();
                    ViewState["ChangePrintStatusPermission"] = dtblRole.Rows[4]["PERMISSION"].ToString();
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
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
                ViewState["SELETEDQUERYIDLIST"] = string.Empty;
                if (Request.QueryString["SELETEDQUERYIDLIST"] != null)
                    ViewState["SELETEDQUERYIDLIST"] = Request.QueryString["SELETEDQUERYIDLIST"].ToString();
                if (Convert.ToString(Request["PageType"]) != null)
                    ViewState["PageType"] = Convert.ToString(Request["PageType"]);
                
                if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strViewPermission = ViewState["ViewPermission"].ToString();
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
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
            int lintQueriesCount = 0;
            string[] lstrQueries = ViewState["SELETEDQUERYIDLIST"].ToString().Split(',');
            string lstrQueryStatus = string.Empty;
            strPageType = Convert.ToString(ViewState["PageType"]);
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                DBQuery objDBQuery = new DBQuery(); 
                dtblResources.Rows.Clear();
                string[] strarrResourceId = new string[12];
                if (strPageType == "CloseQuery")
                {
                    lstrQueryStatus = "'A','B','Q','D','P','M','U'";
                    ViewState["StatustoUpdate"] = "F";
                    strarrResourceId[0] = "RES_LBL_MARKCLOSED";
                    strarrResourceId[1] = "RES_LBL_CLOSEQUERY_QUERY";
                    strarrResourceId[2] = "RES_MSG_CLOSEQUERY_QALERT";
                }
                else if (strPageType == "MarkSent")
                {
                    lstrQueryStatus = "'D'";
                    ViewState["StatustoUpdate"] = "P";
                    strarrResourceId[0] = "RES_LBL_MARKSENT_PAGE_HEADER";
                    strarrResourceId[1] = "RES_LBL_MARKSENT_PAGE_MSG";
                    strarrResourceId[2] = "RES_LBL_ONEORMOREQUERIESCANNOTBESENT";
                }
                else if (strPageType == "MarkAnswered")
                {
                    lstrQueryStatus = "'P'";
                    ViewState["StatustoUpdate"] = "M";
                    strarrResourceId[0] = "RES_LBL_MARKRECEIVEDANS";
                    strarrResourceId[1] = "RES_MRKANSWRD_PAGE_QRY";
                    strarrResourceId[2] = "RES_MRKANSWRD_ALRT_MSG_I";
                }
                else if (strPageType == "ChangePrintStatus")
                {
                    lstrQueryStatus = "'D'";
                    ViewState["StatustoUpdate"] = "Q";
                    strarrResourceId[0] = "RES_LBL_PRINTSTATUS_PAGE_HEADER";
                    strarrResourceId[1] = "RES_LBL_PRINTSTATUS_QUERY_MSG";
                    strarrResourceId[2] = "RES_MSG_CLOSEQUERY_QALERT";
                }
                ViewState["lstrQueryStatus"] = lstrQueryStatus;
                strarrResourceId[3] = "RES_LBL_CLOSEQUERY_COMREQ";
                strarrResourceId[4] = "RES_MRKANSWRD_BTN_TXT";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_MSG_CLOSEQUERY_ALERT";
                strarrResourceId[7] = "RES_MSG_USRENOTAUTHORIZEDTOPRINTQUERIES";
                strarrResourceId[8] = "RES_MSG_USRENOTAUTHORIZEDTORAISEQUERIES";
                strarrResourceId[9] = "RES_MSG_USRENOTAUTHORIZEDTORECEIVEQUERIES";
                strarrResourceId[10] = "RES_MSG_USRENOTAUTHORIZEDTOCLOSEQUERIES";
                strarrResourceId[11] = "RES_MSG_USRENOTAUTHORIZEDTOCHANGEPRINTSTATUS";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblSubHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblMessage.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblCommentsHeading.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdConfirm.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                hinhCommentsErrMsg.Value = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_USRENOTAUTHORIZEDTOPRINTQUERIES"]= dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_USRENOTAUTHORIZEDTORAISEQUERIES"]= dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_USRENOTAUTHORIZEDTORECEIVEQUERIES"]= dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_USRENOTAUTHORIZEDTOCLOSEQUERIES"]= dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_USRENOTAUTHORIZEDTOCHANGEPRINTSTATUS"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                if (strPageType == "CloseQuery")
                {
                    if (Convert.ToString(ViewState["RaisePermission"]) == "0")
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_USRENOTAUTHORIZEDTOCLOSEQUERIES"]);
                        return;
                    }
                }
                else if (strPageType == "MarkSent")
                {
                    if (Convert.ToString(ViewState["RaisePermission"]) == "0")
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_USRENOTAUTHORIZEDTORAISEQUERIES"]);
                        return;
                    }
                }
                else if (strPageType == "MarkAnswered")
                {
                    if (Convert.ToString(ViewState["AnswerPermission"]) == "0")
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_USRENOTAUTHORIZEDTORECEIVEQUERIES"]);
                        return;
                    }
                }
                else if (strPageType == "CloseQuery")
                {
                    if (Convert.ToString(ViewState["ClosePermission"]) == "0")
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_USRENOTAUTHORIZEDTOCLOSEQUERIES"]);
                        return;
                    }
                }
                else if (strPageType == "ChangePrintStatus")
                {
                    if (Convert.ToString(ViewState["ChangePrintStatusPermission"]) == "0")
                    {
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_USRENOTAUTHORIZEDTOCHANGEPRINTSTATUS"]);
                        return;
                    }
                }

                lintQueriesCount = objDBQuery.GetQueriesCount(strTrialName, ViewState["SELETEDQUERYIDLIST"].ToString(), lstrQueryStatus);
                lblMessage.Visible = false;
                if ((lstrQueries.Count() - lintQueriesCount) > 0)
                {
                    lblMessage.Visible = true;
                    lblSubHeading.Visible = false;
                    lblCommentsHeading.Visible = false;
                    txtComments.Visible = false;
                    cmdConfirm.Visible = false;
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }

        protected void cmdConfirm_Click(object sender, EventArgs e)
        {
            UpdateQueryStatus();
        }
    }
}