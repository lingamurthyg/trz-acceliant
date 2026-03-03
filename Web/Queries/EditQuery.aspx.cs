/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : GlobalUpdateDetail.aspx.cs
Type : User Interface 
Description : This page is used to show and undo the global update detail
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jun-2013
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
namespace Acceliant.Queries
{
    public partial class EditQuery : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        int intQueryID = 0;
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
                    GetQueryDetail();
                    GetAuditTrialLogInfo();
                }
            }
            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
            }

        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateInfo()
        Description : This Method is used to get Global Update Detail
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetQueryDetail()
        {
            try
            {
                DBQuery objDBQuery = new DBQuery();
                dbgFieldList.DataSource = objDBQuery.GetQueryDetail(strTrialName, intQueryID);
                dbgFieldList.DataBind();
                txtDescription.Text = Convert.ToString(ViewState["QUERYDESCRIPTION"]);
                lblHeading.Text = ViewState["RES_LBL_PQRYLST_QRYID"].ToString() + " - " + intQueryID.ToString() + " | " + "Site" + " - " + ViewState["SITEIDENTIFIER"].ToString();
            }
            catch (Exception ExGetQueryDetail)
            {
                AccLogHandler.LogException(strTrialName, ExGetQueryDetail);
            }
            finally
            {
            }

        }
        
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAuditTrialLogInfo
        Description : This Method is used to get Globsal Update Audit Trial
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAuditTrialLogInfo()
        {
            try
            {
                DBQuery objDBQuery = new DBQuery();
                dbgAuditTrial.DataSource = objDBQuery.GetQueryAuditTrial(strTrialName, 0, Convert.ToString(Session["TimeDiffGMT"]), 'Q', Convert.ToInt32(ViewState["QUERYID"]));              
                dbgAuditTrial.DataBind();
            }
            catch (Exception ExGetAuditTrialLogInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetAuditTrialLogInfo);
            }
            finally
            {
            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UndoGlobalUpdate()
        Description : This Method is used to undo Global Update Detail
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SubmitRuleChanges()
        {
            try
            {
                DBQuery objDBQuery = new DBQuery();
                objDBQuery.SubmitRuleChanges(strTrialName,intQueryID,txtDescription.Text.Trim().Replace("'","''"));
            }
            catch (Exception ExSubmitRuleChanges)
            {
                AccLogHandler.LogException(strTrialName, ExSubmitRuleChanges);
            }
            finally
            {
            }
            Response.Redirect("QueryWorkFlow.aspx?QueryId=" + Convert.ToString(ViewState["QUERYID"]));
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
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2000");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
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
                ViewState["QUERYID"] = "0";
                if (Convert.ToString(Request["QUERYID"]) != null)
                    ViewState["QUERYID"] = Convert.ToString(Request["QUERYID"]);
                intQueryID = Convert.ToInt32(ViewState["QUERYID"]);
               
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
            int lintLoop = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources.Rows.Clear();
                string[] strarrResourceId = new string[12];
                strarrResourceId[0] = "RES_GLBLUPD_FORM_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_EDITDESCRIPTION";
                strarrResourceId[2] = "RES_LBL_QRYCLS_FLDS";
                strarrResourceId[3] = "RES_LBL_EDTQRY_ORVAL";
                strarrResourceId[4] = "RES_LBL_EDTQRY_NEWVAL";
                strarrResourceId[5] = "RES_GLBLUPD_AUDTRL";
                strarrResourceId[6] = "RES_LBL_PQRYLST_QRYID";
                strarrResourceId[7] = "RES_BTN_SUBMIT";
                strarrResourceId[8] = "RES_LBL_CANCEL";
                strarrResourceId[9] = "RES_MSG_EDTQRY_INPDESC";
                strarrResourceId[10] = "RES_LBL_EDTQRY_QRYDESC";
                strarrResourceId[11] = "RES_MSG_SUMMARYHEADING";
                
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblSubHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_EDITDESCRIPTION"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgFieldList.Columns[0].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgFieldList.Columns[1].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgFieldList.Columns[2].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblAuditTrial.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_PQRYLST_QRYID"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                hinhDescriptionErrMsg.Value = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                vsumGlobalUpdate.HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblSubHeading.Text = Convert.ToString(ViewState["RES_LBL_EDITDESCRIPTION"]);
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_USERNAME", "RES_LBL_QUERYHIST_ACTION", "RES_LBL_DATEANDTIME", "RES_LBL_QUERYHIST_COMMENT" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                for (lintLoop = 0; lintLoop < dtblResources.Rows.Count; lintLoop++)
                {
                    dbgAuditTrial.Columns[lintLoop].HeaderText = dtblResources.Rows[lintLoop]["RESOURCEVALUE"].ToString();
                }
                #endregion "Grid Header Localization"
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
        protected void dbgAuditTrial_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                    Label lblAction = (Label)e.Row.Cells[1].FindControl("lblAction");
                    Label lblDateTime = (Label)e.Row.Cells[2].FindControl("lblDateTime");
                    Label lblComment = (Label)e.Row.Cells[3].FindControl("lblComment");

                    lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    if (lblUserName.Text.Trim() == string.Empty)
                    {
                        lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    }
                    //lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    lblAction.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                    lblDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"));
                    lblComment.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch(Exception ExdbgAuditTrialRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgAuditTrialRowDataBound);
            }
        }

        protected void dbgFieldList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblFields = (Label)e.Row.Cells[0].FindControl("lblFields");
                    Label lblOriginalValue = (Label)e.Row.Cells[1].FindControl("lblOriginalValue");
                    Label lblNewValue = (Label)e.Row.Cells[2].FindControl("lblNewValue");
                    lblFields.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME")) + " >> " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME")) + " >> " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));
                    lblOriginalValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ORIGINALVALUE"));
                    lblNewValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NEWVALUE"));
                    ViewState["QUERYDESCRIPTION"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYDESCRIPTION"));
                    ViewState["SITEIDENTIFIER"] = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                }
            }
            catch (Exception ExdbgFieldListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgFieldListRowDataBound);
            }
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            SubmitRuleChanges();
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("QueryWorkFlow.aspx?QueryId=" + Convert.ToString(ViewState["QUERYID"]));
        }
    }
}