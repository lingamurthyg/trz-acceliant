/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Addgroup
File Name : Addgroup.aspx.cs
Type : User Interface 
Description : This class is used to add/update group
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 05-Nov-2012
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
namespace Acceliant.Mail
{
    public partial class Addgroup : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        char chrMode = 'N';
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intGroupId = 0;
        public string strMsgUserSearchNoSpecialChars = string.Empty;
        string strMsgNameCannotBeEnpty = string.Empty;
        string strMsgSelectUsers = string.Empty;
        string strMsgNoSpecialCharInGroupName = string.Empty;
        string strMsgNoSpecialCharInUserList = string.Empty;
        string strMsgGroupNameAlreadyExist = string.Empty;
        string strMsgInvalidUserName = string.Empty;
        string strMsgGroupSuccess = string.Empty;
        string strMsgGroupFailed = string.Empty;
        string strRuleSelected = string.Empty;
        public string strCreateUpdatePermission = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            Localization();
            if (!IsPostBack)
            {
                if (chrMode == 'E')
                    GetGroupInfo();
            }
            cmdSelectUsers.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtUsers.ClientID + "','" + hinhAddressID.ClientID + "');");
            this.txtGroupName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtUsers.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            if (strCreateUpdatePermission == "1")
                cmdAdd.Visible = true; 
            else
                cmdAdd.Visible = false;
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
                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                if (ViewState["Mode"] != null)
                    chrMode = Convert.ToChar(ViewState["Mode"]);
                if (Request.QueryString["GroupId"] != null)
                    ViewState["GroupId"] = Request.QueryString["GroupId"].ToString();
                if (ViewState["GroupId"] != null)
                    intGroupId = Convert.ToInt32(ViewState["GroupId"]);
                lblMessage.Visible = false;
                if (Convert.ToString(ViewState["CreateUpdatePermission"]) == string.Empty)
                    GetPermissions();
                else
                    strCreateUpdatePermission = ViewState["CreateUpdatePermission"].ToString();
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
        Description : This Method used to assign localized text for controls and alerts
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
                string[] strarrResourceId = new string[31];
                strarrResourceId[0] = "RES_LBL_ADDNOTIFICATIONGRPPAGETITLE";
                strarrResourceId[1] = "RES_LBL_EDITNOTIFICATIONGRPPAGETITLE";
                strarrResourceId[2] = "RES_LBL_NOTIFICATIONADDGROUP";
                strarrResourceId[3] = "RES_LBL_NOTIFICATIONEDITGROUP";
                strarrResourceId[4] = "RES_LBL_ADDGROUP";
                strarrResourceId[5] = "RES_LBL_EDITGROUP";
                strarrResourceId[6] = "RES_LBL_NAME";
                strarrResourceId[7] = "RES_LNK_USERIDS";
                strarrResourceId[8] = "RES_BTN_SELUSRS";
                strarrResourceId[9] = "RES_LBL_PATIENTNOTIFICATION";
                strarrResourceId[10] = "RES_LBL_VISITNOTIFICATION";
                strarrResourceId[11] = "RES_LBL_SECTIONNOTIFICATION";
                strarrResourceId[12] = "RES_LBL_RULENOTIFICATION";
                strarrResourceId[13] = "RES_LBL_AVAILABLERULES";
                strarrResourceId[14] = "RES_BTN_ADD";
                strarrResourceId[15] = "RES_BTN_SAVE";
                strarrResourceId[16] = "RES_LBL_CANCEL";
                strarrResourceId[17] = "RES_LBL_RULENAME";
                strarrResourceId[18] = "RES_MSG_GROUPINSERTIONSUCCESS";
                strarrResourceId[19] = "RES_MSG_GROUPINSERTIONFAILED";
                strarrResourceId[20] = "RES_MSG_NAMECANNOTBEEMPTY";
                strarrResourceId[21] = "RES_MSG_PLEASEENTERSELECTUSERS";
                strarrResourceId[22] = "RES_MSG_GROUPNAMENOSPECIALCHARS";
                strarrResourceId[23] = "RES_MSG_USERLISTSHOULDNOTCONTAINSPECIALCHARS";
                strarrResourceId[24] = "RES_MSG_GROUPNAMEALREADYEXISTS";
                strarrResourceId[25] = "RES_MSG_INVALIDUSERNAME";
                strarrResourceId[26] = "RES_MSG_GROUPUPDATIONSUCCESS";
                strarrResourceId[27] = "RES_MSG_GROUPUPDATIONFAILED";
                strarrResourceId[28] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[29] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[30] = "RES_MSG_NOCHANGETOUPDATE";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                hinhGroupNameErrMsg.Value = dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                hinhUsersErrMsg.Value = dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                lblMsgMandatory.Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                vsumNotifyGroup.HeaderText = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                if (chrMode == 'N')
                {
                    this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblNotifyGroupHeading.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblTableHeading.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    strMsgGroupSuccess = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    strMsgGroupFailed = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    cmdAdd.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    this.Page.Title = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblNotifyGroupHeading.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblTableHeading.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    strMsgGroupSuccess = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    strMsgGroupFailed = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    cmdAdd.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                }
                cmdCancel.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                lblGroupName.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblUserIds.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdSelectUsers.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                strMsgGroupNameAlreadyExist = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                strMsgInvalidUserName = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["msgAlertNoChange"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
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
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1100");
                if (dtblRole.Rows.Count > 0)
                {
                    strCreateUpdatePermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["CreateUpdatePermission"] = strCreateUpdatePermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroupInfo
        Description : This Method is used to get the details of a selected group
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetGroupInfo()
        {
            IDataReader drdrGroup = null;
            string strSelectQuery = string.Empty;
            string strUsers = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconGroup = objDBHelper.GetConnObject();
                strSelectQuery = "SELECT ADDRESSID, NAME, SMTPADDRESS FROM ADDRESSBOOK WHERE ADDRESSID = '" + intGroupId.ToString() + "'";
                drdrGroup = objDBHelper.ExecuteDataReader(strSelectQuery, dconGroup);
                while (drdrGroup.Read())
                {
                    txtGroupName.Text = Convert.ToString(drdrGroup["NAME"]);
                    ViewState["ExistingGroupName"] = txtGroupName.Text.Trim();
                    hinhAddressID.Value = Convert.ToString(drdrGroup["SMTPADDRESS"]);
                    ViewState["ExistingGroupUsers"] = hinhAddressID.Value.Trim();
                    txtUsers.Text = hinhAddressID.Value.Trim();
                }
                drdrGroup.Dispose();
                drdrGroup = null;
                dconGroup.Close();
                objDBHelper = null;
            }
            catch (Exception ExGetGroupInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetGroupInfo);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveGroupInfo
        Description : This Method is used to Save new Group info
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SaveGroupInfo()
        {
            string strGroupValid = string.Empty;
            string strQuery = string.Empty;
            string[] strSelectedUsers = txtUsers.Text.Split(',');
            string strInvalidUsers = string.Empty;
            string strSelectedUsersList = string.Empty;
            int intExeucteResult = 0;
            int intIndex = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery = "SELECT COUNT(ADDRESSID) AS COUNT FROM ADDRESSBOOK WHERE ISDELETED = 0 AND NAME = '" + txtGroupName.Text + "'";
                if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) != 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = txtGroupName.Text + " " + strMsgGroupNameAlreadyExist;
                    return;
                }
                for (intIndex = 0; intIndex < strSelectedUsers.Length; intIndex++)
                {
                    strQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + strSelectedUsers[intIndex].Trim() + "'";
                    if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) == 0)
                        strInvalidUsers = strInvalidUsers + strSelectedUsers[intIndex] + ",";
                }
                strInvalidUsers = strInvalidUsers.TrimEnd(',');
                if (strInvalidUsers.Length > 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = strMsgInvalidUserName + "(" + strInvalidUsers + ")";
                    return;
                }
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT NOTIFYGROUP_SEQ.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT NEXT VALUE FOR DBO.NOTIFYGROUP_SEQ";
                intGroupId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                strQuery = "INSERT INTO ADDRESSBOOK (LOGINID, ADDRESSID, NAME, SMTPADDRESS, ISDELETED) VALUES('" + strLoginID + "', '" + intGroupId + "', '" + txtGroupName.Text.Trim() + "', '" + txtUsers.Text.Trim() + "', '0')";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblMessage.Visible = true;
                lblMessage.Text = strMsgGroupSuccess;
                txtGroupName.Text = string.Empty;
                txtUsers.Text = string.Empty;
            }
            catch (Exception ExSaveGroupInfo)
            {
                AccLogHandler.LogException(strTrialName, ExSaveGroupInfo);
                if (intExeucteResult == 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = strMsgGroupFailed;
                }
            }
            finally
            {
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateGroupInfo
        Description : This Method is used to Nupdate the selected group info
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void UpdateGroupInfo()
        {
            string strGroupValid = string.Empty;
            string strQuery = string.Empty;
            string[] strSelectedUsers = txtUsers.Text.Split(',');
            string strInvalidUsers = string.Empty;
            int intExeucteResult = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery = "SELECT COUNT(ADDRESSID) AS COUNT FROM ADDRESSBOOK WHERE NAME = '" + txtGroupName.Text + "' AND ADDRESSID <> " + intGroupId.ToString();
                if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) != 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = txtGroupName.Text + " " + strMsgGroupNameAlreadyExist;
                    return;
                }
                for (int intIndex = 0; intIndex < strSelectedUsers.Length; intIndex++)
                {
                    strQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + strSelectedUsers[intIndex] + "'";
                    if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) == 0)
                        strInvalidUsers = strInvalidUsers + strSelectedUsers[intIndex] + ",";
                }
                strInvalidUsers = strInvalidUsers.TrimEnd(',');
                if (strInvalidUsers.Length > 0)
                {
                    //MessageBox.Show(strMsgInvalidUserName + "(" + strInvalidUsers + ")");
                    lblMessage.Visible = true;
                    lblMessage.Text = strMsgInvalidUserName + "(" + strInvalidUsers + ")";
                    return;
                }
                strQuery = "UPDATE ADDRESSBOOK SET SMTPADDRESS = '" + txtUsers.Text.Trim() + "', NAME='" + txtGroupName.Text.Trim() + "' WHERE ADDRESSID = '" + intGroupId + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                //MessageBox.Show(strMsgGroupSuccess);
                lblMessage.Visible = true;
                lblMessage.Text = strMsgGroupSuccess;
                //NavigateAway();
            }
            catch (Exception ExUpdateGroupInfo)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateGroupInfo);
                if (intExeucteResult == 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = strMsgGroupFailed;
                }
            }
            finally
            {
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateAway
        Description : This Method is used to Navigate away from the current page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateAway()
        {
            Server.Transfer("Addressbookfolder.aspx");
        }
        #endregion "User Defined Functions"
        protected void cmdAdd_Click(object sender, EventArgs e)
        {
            if (chrMode == 'N')
            {
                SaveGroupInfo();
            }
            else
            {
                if ((Convert.ToString(ViewState["ExistingGroupName"]) == txtGroupName.Text.Trim()) && (Convert.ToString(ViewState["ExistingGroupUsers"]) == txtUsers.Text.Trim()))
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["msgAlertNoChange"]);
                }
                else
                {
                    UpdateGroupInfo();
                }
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }
    }
}