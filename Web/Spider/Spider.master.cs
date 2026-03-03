/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : Users.master.cs
Type : User Interface 
Description : Thsi page is used to diaplay the users
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 23-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Spider
{
    public partial class SpiderMaster : System.Web.UI.MasterPage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        public string strLanguage = string.Empty;
        public string strDragDrop = string.Empty;
        protected DataLayer oPFD;
        public string strBackFillExecuteQuery = string.Empty;
        public string strBackFillAuditTrial = string.Empty;
        public string PageSelected = string.Empty;
        public string strAuditTrialPermission = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                //lblServerDBNames.Text = Session["TrialName"].ToString();
                Session["iRoleID"] = "1";
                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                Localization();
                GetPermissions();
                if (!(IsPostBack))
                {
                    try
                    {
                        oPFD = new DataLayer(strTrialName);
                        tvControlDataBind(oPFD.getTableObjects());
                    }
                    catch (Exception ex)
                    {
                        Response.Write("Error has occured : " + ex.Message);
                        Response.End();
                    }
                }
            }
            catch (Exception ExUserMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExUserMasterPageLoad);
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
            string strBackFill = "selectedlist-bg";
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                //lblModuleName.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SPIDER", ref lstrResourceDesc);
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SPIDER", ref lstrResourceDesc);
                strDragDrop = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_VERSIONOFIENOSUPPORTDRAGDROP", ref lstrResourceDesc);
                //lkbExecuteQuery.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_VIEWAUDITTRIAL", ref lstrResourceDesc);
                lkbExecuteQuery.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EXECUTEQUERY", ref lstrResourceDesc);
                //lkbAuditTrial.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_VIEWAUDITTRIAL", ref lstrResourceDesc);
                lkbAuditTrial.Text = " " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_AUDIT", ref lstrResourceDesc);
                strBackFillExecuteQuery = strBackFill;
                if (hinhDisplayFlag.Value.Trim() == "ExecuteQuery" || hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    PageSelected = "ExecuteQuery";
                    strBackFillExecuteQuery = strBackFill;
                }
                else if (hinhDisplayFlag.Value.Trim() == "AuditTrial")
                {
                    PageSelected = "AuditTrial";
                    strBackFillAuditTrial = strBackFill;
                    strBackFillExecuteQuery = string.Empty;
                }

            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogMessage(strTrialName, ExLocalization.ToString());
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description   : This Method is used to get permission for the Report to view and create reports
        Author        : Gowrishankar S
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = -1;
            Role objRole = null;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                {
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                }
                dtblRole = new DataTable();
                objRole = new Role();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "4001");
                if (dtblRole.Rows.Count > 0)
                {
                    strAuditTrialPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["strAuditTrialPermission"] = strAuditTrialPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (objRole != null)
                {
                    objRole = null;
                }
                dtblRole.Dispose();
            }
        }
        //Creates a Treeview with Data
        private void tvControlDataBind(DataSet oDSResult)
        {
            //lblServerDBNames.Text = Session["ServerName"] + " - " + Session["DataBaseName"];
            tvControl.DataSource = oDSResult.Tables[1];
            tvControl.DataBind();
        }

        protected void lkbAuditTrial_Click(object sender, EventArgs e)
        {
            Response.Redirect("Spider_AuditTrail.aspx?PageSelected=AuditTrial");
        }

        protected void lkbExecuteQuery_Click(object sender, EventArgs e)
        {
            Response.Redirect("Content.aspx?PageSelected=ExecuteQuery");
        }

        protected void lkbTable_Click(object sender, EventArgs e)
        {
            LinkButton lkbTable = (LinkButton)sender;
            setSession("add", lkbTable.Text.Trim());
            Response.Redirect("QueryBuilder.aspx?PageSelected=ExecuteQuery");
        }

        private void setSession(string pstrActionType, string pstrChosenTables)
        {
            string sExistingTables = "";
            string sTable = pstrChosenTables;
            if (Session["colums_sel"] != null)
            {
                sExistingTables = Convert.ToString(Session["colums_sel"]);
            }
            if (pstrActionType == "add")
            {
                Session["colums_sel"] = addTable(sExistingTables, sTable);
            }
            if (pstrActionType == "delete")
            {

                Session["colums_sel"] = removeTable(sExistingTables, sTable);
            }
            if (pstrActionType == "deleteAll")
            {
                Session["colums_sel"] = "";
            }

        }

        private bool TableExistsAlreadyInSession(string sExistingTables, string sTable)
        {
            string oCheckTables = "," + sExistingTables + ",";
            if (sExistingTables != "")
            {
                if (oCheckTables.IndexOf("," + sTable + ",") == -1)
                {
                    return false;
                    //Session["colums_sel"] = sExistingTables + "," + sTable ;
                }
                return true;
            }
            else
            {
                return false;
            }

        }
        private string addTable(string sExistingTables, string sTable)
        {
            if (!TableExistsAlreadyInSession(sExistingTables, sTable))
            {
                sExistingTables = sExistingTables + ((sExistingTables != "") ? "," : "") + sTable;
            }
            return sExistingTables;
        }
        public string removeTable(string sExistingTables, string sTable)
        {
            if (TableExistsAlreadyInSession(sExistingTables, sTable))
            {
                string oCheckTables = "," + sExistingTables + ",";
                oCheckTables = oCheckTables.Replace("," + sTable + ",", ",");
                if (oCheckTables.Length > 3)
                {
                    sExistingTables = oCheckTables.Substring(1, oCheckTables.Length - 2);
                }
                else
                {
                    sExistingTables = "";
                }
            }
            return sExistingTables;
        }
    }
}