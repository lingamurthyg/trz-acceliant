/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : RenameCheckList.aspx.cs
Type : User Interface 
Description : This class is used to display the Rename the CheckList
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Feb-2013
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
    public partial class RenameCheckList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromPage = string.Empty;
        string strFolderName = string.Empty;
        string strCheckListNameExist = string.Empty;
        string strCheckListId = string.Empty;
        string strCheckListName = string.Empty;
        string strFromFolder = string.Empty;
        string strSiteID = string.Empty;
     
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strCheckListId = Convert.ToString(Request.QueryString["CheckListId"]);
                strCheckListName = Convert.ToString(Request.QueryString["CheckListName"]);
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                if (!IsPostBack)
                {
                    txtCheckListName.Text = strCheckListName;
                }
                Localization();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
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
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                string[] strarrResourceId = new string[7];
                strarrResourceId[0] = "RES_LBL_RENAMECHKLIST";
                strarrResourceId[1] = "RES_LBL_RENAMECHKLISTATGLOBAL";
                strarrResourceId[2] = "RES_LBL_RENAMECHKLISTAT";
                strarrResourceId[3] = "RES_BTN_RENAME";
                strarrResourceId[4] = "RES_LBL_CANCEL";
                strarrResourceId[5] = "RES_LBL_NAME";
                strarrResourceId[6] = "RES_MSG_PROVIDEDIFFCHKLISTNAME";
        
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();

                if (strFromFolder == "GlobalCheckList")
                    lblRenameCheckList.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString().Replace("%%1%%", strCheckListName);
                else
                {
                    lblRenameCheckList.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString().Replace("%%1%%", strCheckListName);
                    lblRenameCheckList.Text = lblRenameCheckList.Text.Replace("%%2%%", strFolderName);
                }

                lblName.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                strCheckListNameExist = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdRename.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdRename.ToolTip = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
           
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

        #region RenameCheckList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : RenameChkList
        Description   : This Method is used to rename a checklist
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool RenameChkList(string pstrTrialName, string pstrLoginID, string pstrFromPage, string pstrCheckListName,string pstrSiteID)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            int lintCount = 0;
            int lintQueryStatus = 0;
            bool lblnStatus = false;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                if (pstrFromPage == "G")
                    lstrQuery = "SELECT COUNT(NAME) CHKCOUNT FROM GLOBALCHECKLIST WHERE DELETED='N' AND LOWER(NAME)=LOWER('"+txtCheckListName.Text+"')";
                else
                    lstrQuery = "SELECT COUNT(NAME) CHKCOUNT FROM SITECHECKLIST WHERE DELETED='N' AND LOWER(NAME)=LOWER('" + txtCheckListName.Text + "') AND SITEID =" + pstrSiteID;
                
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                if (lintCount > 0)
                {
                    lblErrorMessage.Text = strCheckListNameExist;
                    return lblnStatus;
                }

                if (pstrFromPage == "G")
                    lstrSQL = "UPDATE GLOBALCHECKLIST SET NAME = '"+pstrCheckListName+"' WHERE CHECKLISTID=" + strCheckListId;
                else
                    lstrSQL = "UPDATE SITECHECKLIST SET NAME = '" + pstrCheckListName + "' WHERE CHECKLISTID=" + strCheckListId +" AND SITEID = "+ strSiteID;

                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrSQL);

                if (lintQueryStatus != -1)
                    lblnStatus = true;

                return lblnStatus;

            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
                return lblnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
        #endregion
        
        protected void cmdRename_Click(object sender, EventArgs e)
        {

            bool lblnStatus = false;
            try
            {
                if (strFromFolder == "GlobalCheckList")
                    lblnStatus = RenameChkList(strTrialName, strLoginID, "G", txtCheckListName.Text.ToString(), "");
                else
                    lblnStatus = RenameChkList(strTrialName, strLoginID, "S", txtCheckListName.Text.ToString(), strSiteID);

            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
            finally
            {
                if (lblnStatus)
                    Server.Transfer("FolderCheckListContent.aspx?FromFolder=GlobalCheckList");
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("FolderCheckListContent.aspx?FromFolder=GlobalCheckList");
        }
   
    }
}