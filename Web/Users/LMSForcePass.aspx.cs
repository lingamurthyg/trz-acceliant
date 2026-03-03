/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : LMSForcePass.aspx.cs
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

namespace Acceliant.Users
{
    public partial class LMSForcePass : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strAllLocalized = string.Empty;
        string strIsEnglish = "true";
        string strWebServiceURL = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                }
                cmdSelectUsers.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtUsers.ClientID + "','" + hinhUserId.ClientID + "');");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
            finally
            {
            }
        }
        #region "User Defined Functions"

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
                string[] strarrResourceId = new string[13];
                strarrResourceId[0] = "RES_MSG_UNABLETOVIEWLMSFORCEPASS";
                strarrResourceId[1] = "RES_MSG_FORMPANEBOTM_CRTERR_I";
                strarrResourceId[2] = "RES_MSG_CHANGESTOUSERSAVED";
                strarrResourceId[3] = "RES_LMS_PAGE_TITLE";
                strarrResourceId[4] = "RES_MSG_SELECTUSERSTOSETPASS";
                strarrResourceId[5] = "RES_LBL_LMSFORCEDTOPASS";
                strarrResourceId[6] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[7] = "RES_LBL_USERS";
                strarrResourceId[8] = "RES_BTN_SELECTUSERS";
                strarrResourceId[9] = "RES_BTN_UPDATESTATUS";
                strarrResourceId[10] = "RES_LBL_CANCEL";
                strarrResourceId[11] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[12] = "RES_MSG_INVALIDUSERNAME";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["SaveConfirmation"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblLMSForcePassHeading.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["MsgSelectUser"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                hinhUsersErrMsg.Value = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblMsgMandatory.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblUserList.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdSelectUsers.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdSave.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                vsumUser.HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["InvalidUserName"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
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
        Function Name : UpdateLMSPassStatus
        Description : This Method is used to assign LMS Pass Status
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool UpdateLMSPassStatus()
        {
            string strSetPassStatusResult = string.Empty;
            DBHelper objDBHelper = null;
            string[] strarrUsers = null;
            string strUsers = string.Empty;
            string strSelectQuery = string.Empty;
            string strUpdateQuery = string.Empty;
            int i = 0;
            int intExeucteResult = 0;
            string strInvalidUsers = string.Empty;
            CoreLibrary.User objUser = null;
            gyaansolLMS.GyaanEduTRIANZServices objLMS = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                objUser = new CoreLibrary.User();
                strInvalidUsers = objUser.VerifyUsers(strTrialName, objDBHelper, txtUsers.Text.Trim());
                strInvalidUsers = strInvalidUsers.TrimEnd(',');
                if (strInvalidUsers.Length > 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["InvalidUserName"]) + "(" + strInvalidUsers + ")";
                    return false;
                }
                int lintSplit = 25;
                strarrUsers = txtUsers.Text.Trim().Split(',');
                for (i = 0; i < strarrUsers.Length; i++)
                {
                    strUsers = strUsers + "'" + strarrUsers[i].ToString().Trim() + "',";
                    if ((i % lintSplit == 0) || (i == strarrUsers.Length - 1))
                    {
                        strUsers = strUsers.TrimEnd(',');
                        strUpdateQuery = "UPDATE CTUSER SET LMSPassStatus = 1 WHERE LOGINID IN (" + strUsers + ")";
                        intExeucteResult = objDBHelper.ExecuteNonQuery(strUpdateQuery);
                        strUsers = string.Empty;
                    }
                }
                #region "LMS WebService Call"
                if (Convert.ToString(Session["LMSActive"]) == "YES")
                {
                    try
                    {
                        objLMS = new gyaansolLMS.GyaanEduTRIANZServices();
                        objLMS.Url = Convert.ToString(Session["LMSWEBSERVICEURL"]);
                        strSetPassStatusResult = objLMS.SetPassStatus(strTrialName, txtUsers.Text.Trim());
                    }
                    catch
                    {
                    }
                    objLMS = null;
                }
                #endregion "LMS WebService Call"
                return true;
            }
            catch (Exception ExUpdateLMSPassStatus)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateLMSPassStatus);
                return false;
            }
            finally
            {
                if(objDBHelper!=null)
                    objDBHelper = null;
                if (objLMS != null)
                    objLMS = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateToList
        Description : This Method is used to Navigate away from the current page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateToList()
        {
            Server.Transfer("UserList.aspx");
        }

        #endregion "User Defined Functions"

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            if (UpdateLMSPassStatus())
            {
                NavigateToList();
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
    }
}