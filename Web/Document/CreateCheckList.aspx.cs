/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : CreateCheckList.aspx.cs
Type : User Interface 
Description : This class is used to create a checklist
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Feb-2013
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
using Acceliant.EventHandler;
using System.Collections;
using System.Text;

namespace Acceliant.Documents
{
    public partial class CreateCheckList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromFolder = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strSiteID = string.Empty;
        string strFolderName = string.Empty;
        string strCreate = string.Empty;
        string strError = string.Empty;
    
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                    
                Localization();
           
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            this.txtCheckListName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
        }

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : This Method is used to assign localized text for controls and alerts
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[10];
                strarrResourceId[0] = "RES_LBL_GLOBAL";
                strarrResourceId[1] = "RES_LBL_CREATECHKLIST";
                strarrResourceId[2] = "RES_LBL_CREATECHKLISTIN";
                strarrResourceId[3] = "RES_LBL_CHECKLISTPAGETITLE";
                strarrResourceId[4] = "RES_LBL_CREATE";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_MSG_PROVIDEDIFFCHKLISTNAME";
                strarrResourceId[7] = "RES_MSG_COMPLETEALLTHEDETAILS";
                strarrResourceId[8] = "RES_MSG_CHKLISTNAMEEXCEED20CHARS";
                strarrResourceId[9] = "RES_MSG_SPECIALCHARINFOLDERNAME";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeader.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                if (strFromFolder == "GlobalCheckList")
                    lblCreateCheckListIn.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString().Replace("%%1%%",dtblResources.Rows[0]["RESOURCEVALUE"].ToString());
                else
                    lblCreateCheckListIn.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString().Replace("%%1%%", strFolderName);

                lblName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCreate.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                strCreate = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                strError = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                hinhErrorMesg.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[8]["RESOURCEVALUE"].ToString()+ "|" + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
        #endregion

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool lblnStatus = false;
            try
            {
                if (strFromFolder == "GlobalCheckList")
                    lblnStatus = AddGlobalCheckList(strTrialName, "G", txtCheckListName.Text.ToString(), "");
                else
                    lblnStatus = AddGlobalCheckList(strTrialName, "S", txtCheckListName.Text.ToString(),strSiteID);

                if (lblnStatus == false)
                {
                    lblErrorMessage.Text = strError;
                    lblErrorMessage.Visible = true;
                }
                else
                    lblErrorMessage.Visible = false;

            }
            catch (Exception exCreate)
            {
                AccLogHandler.LogException(strTrialName, exCreate);
            }
            finally
            {
                if (lblnStatus)
                    Server.Transfer("FolderCheckListContent.aspx?FromFolder=" + strFromFolder + "&SiteID=" + strSiteID + "&FolderName=" + strFolderName);
            }
        }

        #region AddGlobalCheckList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AddGlobalCheckList
        Description   : This Method is used to create a checklist in global / site 
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool AddGlobalCheckList(string pstrTrialName, string pstrFromPage, string pstrCheckListName, string pstrSiteID)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            int lintCount = 0;
            bool lblnStatus = false;
            string lstrCheckList = string.Empty;
            int lintCheckListID = 0;
            int lintQueryStatus = 0;
            StringBuilder lstrInstQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (pstrFromPage == "G")
                    lstrCheckList = "GLOBALCHECKLIST";
                else
                    lstrCheckList = "SITECHECKLIST";

                lstrQuery = "SELECT COUNT(NAME) NAME FROM "+lstrCheckList+" WHERE DELETED='N' AND LOWER(NAME) = LOWER('" + pstrCheckListName + "') ";
              
                    
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                if (lintCount > 0)
                {
                    return lblnStatus;
                }

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    if (pstrFromPage == "G")
                        lstrSQL = "SELECT GLOBALCHECKLIST_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                    else
                        lstrSQL = "SELECT SITECHECKLIST_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    if (pstrFromPage == "G")
                        lstrSQL = "SELECT NEXT VALUE FOR GLOBALCHECKLIST_SEQ";
                    else
                        lstrSQL = "SELECT NEXT VALUE FOR SITECHECKLIST_SEQ";
                }

                lintCheckListID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));

                if (pstrFromPage == "G")
                    lstrInstQuery.Append("INSERT INTO GLOBALCHECKLIST(CHECKLISTID,NAME,DELETED) VALUES ('");
                else
                    lstrInstQuery.Append("INSERT INTO SITECHECKLIST(CHECKLISTID,SITEID,NAME,DELETED) VALUES ('");

                lstrInstQuery.Append(lintCheckListID);
                lstrInstQuery.Append("','");
                if (pstrFromPage == "S")
                {
                    lstrInstQuery.Append(pstrSiteID);
                    lstrInstQuery.Append("','");
                }

                lstrInstQuery.Append(pstrCheckListName+"','N')");
           
                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString());
                lblnStatus = true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
            return lblnStatus;
        }
        #endregion

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("FolderCheckListContent.aspx");
        }
    }
}