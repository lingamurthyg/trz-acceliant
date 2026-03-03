/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : PrintUserList.aspx.cs
Type : User Interface 
Description : Thsi page is used to print all the selected users
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 27-Aug-2012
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
namespace Users
{
    public partial class PrintUserList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string intRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strUserFilter = string.Empty;
        string strSelectedRole = string.Empty;
        string strStatus = string.Empty;
        string strSelectedRoleId = string.Empty;
        string strStatusIds = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        public bool blnShowSearch = false;
        string strSearchValue = string.Empty;
        string strSearchDisp = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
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
                strUserFilter = Convert.ToString(Request.QueryString["UserFilter"]);
                strSelectedRoleId = Convert.ToString(Request.QueryString["RoleId"]);
                strStatusIds = Convert.ToString(Session["Selected"]);
                strSelectedRole = Convert.ToString(Request.QueryString["Role"]);
                Localization();
                FilterUsers();
                cmdPrint.Attributes.Add("onclick", "javascript:return fnPrint();");
                cmdClose.Attributes.Add("onclick", "javascript:return fnClose();");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSelectedStatus
        Description : This Method is used to get selected status from users.master page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetSelectedStatus()
        {
            try
            {
                #region "Selected Role"
                if (Convert.ToString(Session["Selected"]) == string.Empty)
                    Session["Selected"] = "ALL";
                strSearchValue = Convert.ToString(Session["Selected"]);
                if (strSearchValue.ToUpper().Contains("ALL"))
                    strSearchDisp = strSearchDisp + ViewState["ALL"].ToString() + ",";
                else
                {
                    if (strSearchValue.Contains("1"))
                        strSearchDisp = strSearchDisp + ViewState["ACTIVE"].ToString() + ",";
                    if (strSearchValue.Contains("0"))
                        strSearchDisp = strSearchDisp + ViewState["SUSPENDED"].ToString() + ",";
                    if (strSearchValue.Contains("2"))
                        strSearchDisp = strSearchDisp + ViewState["DELETED"].ToString() + ",";
                }
                strSearchDisp = strSearchDisp.TrimEnd(',');
                #endregion "Selected Role"
            }
            catch (Exception ExGetSelectedStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetSelectedStatus);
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
            int i = 0;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrStausResourceId = { "RES_LBL_ALL", "RES_LBL_ACTIVE", "RES_LBL_SUSPENDED", "RES_LBL_DELETED" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrStausResourceId);
                ViewState["ALL"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["ACTIVE"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["SUSPENDED"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["DELETED"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                GetSelectedStatus();
                string[] strarrResourceId = { "RES_LBL_USERLIST", "RES_LBL_ROLECOLON", "RES_LBL_STATUS", "RES_BTN_SENDDATATOPRINTER", "RES_BTN_CLOSE", "RES_LBL_SEARCHCRITERIANOTFOUND" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if (strUserFilter.Trim() != string.Empty)
                    lblSearchInfo.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + ": " + strUserFilter + ", ";
                if (strSelectedRoleId.ToUpper() !="ALL")
                    lblSearchInfo.Text = lblSearchInfo.Text + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + ": " + strSelectedRole + ", ";
                if (strStatusIds != "ALL")
                    lblSearchInfo.Text = lblSearchInfo.Text + dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + ": " + strSearchDisp;
                lblSearchInfo.Text = lblSearchInfo.Text.Trim().TrimEnd(',');
                if (lblSearchInfo.Text.Trim() != string.Empty)
                    blnShowSearch = true;
                cmdPrint.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdClose.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgUserList.EmptyDataText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_USERNAME", "RES_LBL_ROLENAMETITLE", "RES_LBL_SITE", "RES_LBL_STATUS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                for (i = 0; i < dtblResources.Rows.Count; i++)
                {
                    dbgUserList.Columns[i].HeaderText = dtblResources.Rows[i]["RESOURCEVALUE"].ToString();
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
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterUsers
        Description : This Method is used to filter the user list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterUsers()
        {
            strAdditionalWhereCondition = string.Empty;
            string strStatus = string.Empty;
            if (strUserFilter.Trim() != string.Empty)
            {
                strUserFilter = strUserFilter.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(LastName) like upper('" + strUserFilter + "') ";
            }
            if (strSelectedRoleId.ToUpper() != "ALL")
            {
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and RoleID = " + strSelectedRoleId + " ";
            }
            if (strStatusIds != "ALL")
            {
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and IsActive in (" + strStatusIds + ") ";
            }
            GetUserList();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetUserList
        Description : This Method is used to get group list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetUserList()
        {
            DataTable dtblUsers = new DataTable();
            string strResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                User objUser = new User();
                dtblUsers = objUser.GetAllUserInfo(strTrialName, strAdditionalWhereCondition);
                lblUserListHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USERLIST", ref strResourceDesc) + " - ";
                lblUsersFound.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_USERSFOUND", ref strResourceDesc) + " : " + dtblUsers.Rows.Count.ToString();
                dbgUserList.DataSource = dtblUsers;
                dbgUserList.DataBind();
            }
            catch (Exception ExGetUserList)
            {
                AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblUsers.Dispose();
            }
        }
        protected void dbgUserList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            int intStatus = 1;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                    Label lblRole = (Label)e.Row.Cells[1].FindControl("lblRole");
                    Label lblSites = (Label)e.Row.Cells[2].FindControl("lblSites");
                    Label lblStatus = (Label)e.Row.Cells[3].FindControl("lblStatus");
                    lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME"));
                    lblRole.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ROLENAME"));
                    intStatus = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "ISACTIVE"));
                    switch (intStatus)
                    {
                        case 1:
                            {
                                lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACTIVE", ref strResourceDesc);
                                break;
                            }
                        case 0:
                            {
                                lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUSPENDED", ref strResourceDesc);
                                break;
                            }
                        default:
                            {
                                lblStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DELETED", ref strResourceDesc);
                                break;
                            }
                    }
                    strSites = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITELIST"));
                    if (strSites.Equals("-10000"))
                        lblSites.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ALL", ref strResourceDesc);
                    else
                        lblSites.Text = strSites.Trim();
                }
            }
            catch (Exception ExdbgUserListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgUserListRowDataBound);
            }
            finally
            {
            }
        }
    }
}