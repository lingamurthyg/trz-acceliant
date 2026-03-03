/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : GlobalUpdateDetail.aspx.cs
Type : User Interface 
Description : Thsi page is used to show and undo the global update detail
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
    public partial class GlobalUpdateDetail : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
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
                    GetGlobalUpdateInfo();
                    if (Convert.ToString(ViewState["PageType"]) != "U")
                        GetAuditTrialLogInfo();
                }
                cmdUndo.Attributes.Add("onclick", "javascript:return ClientValidationComments('" + imgCommentsAlert.ClientID + "','" + lblMessage.ClientID + "');");
                cmdCancel.Attributes.Add("onclick", "javascript:return fnClose();");
            }
            catch (Exception ExPageGlobalUdpateDetail)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageGlobalUdpateDetail);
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
        private void GetGlobalUpdateInfo()
        {
            string lstrVisitName = string.Empty;
            string lstrSectionName = string.Empty;
            string lstrFieldName = string.Empty;
            string lstrNewValue = string.Empty;
            string lstrDescription = string.Empty;
            string lstrVersionID = string.Empty;
            ViewState["VERSIONID"] = 1;
            try
            {
                DBQuery objDBQuery = new DBQuery();
                dbgSiteList.DataSource = objDBQuery.GetGlobalUpdateInfo(strTrialName, Convert.ToInt32(ViewState["GLOBALUPDATEID"]), ref lstrVisitName, ref lstrSectionName, ref lstrFieldName, ref lstrNewValue, ref lstrDescription, ref lstrVersionID);
                dbgSiteList.DataBind();
                ViewState["SECTIONNAME"] = lstrSectionName;
                ViewState["VERSIONID"] = lstrVersionID;
                lblNewValues.Text = lstrVisitName + " >> " + lstrSectionName + " >> " + lstrFieldName + " :" + lstrNewValue;
                lblComments.Text = lstrDescription;
            }
            catch (Exception ExGetGlobalUpdateInfo)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetGlobalUpdateInfo);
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
                dbgAuditTrial.DataSource = objDBQuery.GetQueryAuditTrial(strTrialName, Convert.ToInt32(ViewState["GLOBALUPDATEID"]),  Convert.ToString(Session["TimeDiffGMT"]), 'G',0);
                dbgAuditTrial.DataBind();
            }
            catch (Exception ExGetAuditTrialLogInfo)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetAuditTrialLogInfo);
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
        private void UndoGlobalUpdate()
        {

            bool lblnUndo = false;
            int lintVersionID = Convert.ToInt32(ViewState["VERSIONID"]);
            try
            {
                DBQuery objDBQuery = new DBQuery();
                lblnUndo = objDBQuery.UndoGlobalUpdate(strTrialName, strLoginID, strLanguage, Convert.ToInt32(ViewState["GLOBALUPDATEID"]), Convert.ToString(ViewState["SECTIONNAME"]), Convert.ToString(Session["DEVICETYPE"]), txtComments.Text.Trim().Replace("'", "''"), lintVersionID);
            }
            catch (Exception ExGetAuditTrialLogInfo)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetAuditTrialLogInfo);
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
                AccLogHandler.LogPageException(strTrialName, ExGetPermissions);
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
                if (Convert.ToString(Request["GLOBALUPDATEID"]) != null)
                    ViewState["GLOBALUPDATEID"] = Convert.ToString(Request["GLOBALUPDATEID"]);
                if (Convert.ToString(Request["PageType"]) != null)
                    ViewState["PageType"] = Convert.ToString(Request["PageType"]);
                
                if (Convert.ToString(ViewState["ViewPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strViewPermission = ViewState["ViewPermission"].ToString();
                }
                lblComments.Visible = false;
                txtComments.Visible = false;
                cmdUndo.Visible = false;
                cmdCancel.Visible = false;
                lblAuditTrial.Visible = false;
                dbgAuditTrial.Visible = false;
                if (Convert.ToString(ViewState["PageType"]) == "D")
                {
                    lblComments.Visible = true;
                    lblAuditTrial.Visible = true;
                    dbgAuditTrial.Visible = true;
                }
                else
                {
                    cmdUndo.Visible = true;
                    cmdCancel.Visible = true;
                    txtComments.Visible = true;
                }
                imgCommentsAlert.ImageUrl = "~/Images/Alert.png";
                imgCommentsAlert.Attributes.Add("style", "Visibility:hidden");
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strTrialName, exInitialize);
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
                string[] strarrResourceId = new string[14];
                strarrResourceId[0] = "RES_GLBLUPD_FORM_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_QUERYHIST_NEWVAL";
                strarrResourceId[2] = "RES_LBL_SITE";
                strarrResourceId[3] = "RES_GLBL_UPDTUNDO_APPRVL_REQ";
                strarrResourceId[4] = "RES_GLBL_UPDTUNDO_SUBS";
                strarrResourceId[5] = "RES_GLBLUPD_AUDTRL";
                strarrResourceId[6] = "RES_LBL_RADIOYES";
                strarrResourceId[7] = "RES_LBL_RADIONO";
                strarrResourceId[8] = "RES_GLBL_UPDTUNDO_BTN_TXT";
                strarrResourceId[9] = "RES_LBL_CANCEL";
                strarrResourceId[10] = "RES_MSG_CLOSEQUERY_ALERT";
                if (Convert.ToString(ViewState["PageType"]) == "D")
                    strarrResourceId[11] = "RES_GLBLUPD_COMMENTS";
                else
                    strarrResourceId[11] = "RES_LBL_CLOSEQUERY_COMREQ";
                strarrResourceId[12] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[13] = "RES_MSG_COFIRMUNDO";
                
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblNewValuesHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgSiteList.Columns[0].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgSiteList.Columns[1].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgSiteList.Columns[2].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgSiteList.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                dbgSiteList.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                dbgSiteList.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                lblAuditTrial.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["YES"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["NO"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdUndo.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                hinhCommentsErrMsg.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblCommentsHeading.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                //vsumGlobalUpdate.HeaderText = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_COFIRMUNDO"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                hinhConfirmMsg.Value = Convert.ToString(ViewState["RES_MSG_COFIRMUNDO"]);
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
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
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
                    lblAction.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                    lblDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"));
                    lblComment.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch(Exception ExdbgAuditTrialRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, ExdbgAuditTrialRowDataBound);
            }
        }

        protected void dbgSiteList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSite = (Label)e.Row.Cells[0].FindControl("lblSite");
                    Label lblApproval = (Label)e.Row.Cells[1].FindControl("lblApproval");
                    Label lblSubjectID = (Label)e.Row.Cells[2].FindControl("lblSubjectID");
                    lblSite.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    if(Convert.ToString(DataBinder.Eval(e.Row.DataItem, "APPROVALREQUIRED"))=="Y")
                        lblApproval.Text = Convert.ToString(ViewState["YES"]);
                    else
                        lblApproval.Text = Convert.ToString(ViewState["NO"]);
                    lblSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID")).TrimEnd(',');
                }
            }
            catch(Exception ExddbgSiteListRowDataBound)
            {
                AccLogHandler.LogPageException(strTrialName, ExddbgSiteListRowDataBound);
            }
        }

        protected void cmdUndo_Click(object sender, EventArgs e)
        {
            UndoGlobalUpdate();
            hinhCloseWindow.Value = "1";
            //Response.Redirect("GlobalUpdateList.aspx?PageSelected=GlobalUpdateList");
        }
    }
}