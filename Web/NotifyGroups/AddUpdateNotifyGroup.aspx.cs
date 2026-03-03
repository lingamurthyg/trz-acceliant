/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : NotifyGroups
File Name : AddUpdateNotifyGroup.aspx.cs
Type : User Interface 
Description : This class is used to add/update notify group
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Sep-2012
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

namespace Acceliant.NotifyGroups
{
    public partial class AddUpdateNotifyGroup : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        char chrMode = 'N';
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intGroupId = 0;
        string strMsgNameCannotBeEnpty = string.Empty;
        string strMsgSelectUsers = string.Empty;
        string strMsgNoSpecialCharInGroupName = string.Empty;
        string strMsgNoSpecialCharInUserList = string.Empty;
        string strMsgGroupNameAlreadyExist = string.Empty;
        string strMsgInvalidUserName = string.Empty;
        string strMsgGroupSuccess = string.Empty;
        string strMsgGroupFailed = string.Empty;
        string strRuleSelected = string.Empty;
        string strCreateUpdatePermission = string.Empty;
        public int intChecked = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            Localization();
            if (!IsPostBack)
            {
                if (chrMode == 'E')
                    GetGroupInfo();
                ViewState["SortExpression"] = "RULENAME ASC";
                dbgRule.Attributes["SortExpression"] = "RULENAME ASC,";
                GetRules();
            }
            cmdSelectUsers.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtUsers.ClientID + "','" + hinhAddressID.ClientID + "');");
            this.txtGroupName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtUsers.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            if(strCreateUpdatePermission=="1")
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
                if (ViewState["Mode"]!=null)
                    chrMode = Convert.ToChar(ViewState["Mode"]);
                if (Request.QueryString["GroupId"] != null)
                    ViewState["GroupId"] = Request.QueryString["GroupId"].ToString();
                if(ViewState["GroupId"]!=null)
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
                string[] strarrResourceId = new string[32];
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
                strarrResourceId[30] = "RES_LBL_MAIL";
                strarrResourceId[31] = "RES_LBL_SMS";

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
                chkPatient.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                chkVisit.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                chkSection.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblMsgRuleNotification.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + " (" + dtblResources.Rows[13]["RESOURCEVALUE"].ToString()+")";
                strMsgGroupNameAlreadyExist = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                strMsgInvalidUserName = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_RULENAME"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                chkMail.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                chkSMS.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();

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
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "3303");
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
            finally
            {
                dtblRole.Dispose();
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
                strSelectQuery = "SELECT ADDRESSID, NAME, SMTPADDRESS, SUBJECTNOT, VISITNOT, SECTIONNOT, RULENOT, MAIL, SMS FROM ADDRESSBOOK WHERE NOTGRP = 'Y' AND ISDELETED=0 AND ADDRESSID = '" + intGroupId.ToString() + "'";
                drdrGroup = objDBHelper.ExecuteDataReader(strSelectQuery, dconGroup);
                while (drdrGroup.Read())
                {
                    txtGroupName.Text = Convert.ToString(drdrGroup["NAME"]);
                    txtGroupName.ReadOnly = true;
                    hinhAddressID.Value = Convert.ToString(drdrGroup["SMTPADDRESS"]);
                    txtUsers.Text = hinhAddressID.Value.Trim();
                    if (Convert.ToString(drdrGroup["SUBJECTNOT"]) == "Y")
                        chkPatient.Checked = true;
                    else
                        chkPatient.Checked = false;
                    if (Convert.ToString(drdrGroup["VISITNOT"]) == "Y")
                        chkVisit.Checked = true;
                    else
                        chkVisit.Checked = false;
                    if (Convert.ToString(drdrGroup["SECTIONNOT"]) == "Y")
                        chkSection.Checked = true;
                    else
                        chkSection.Checked = false;
                    if (Convert.ToString(drdrGroup["MAIL"]) == "Y")
                        chkMail.Checked = true;
                    else
                        chkMail.Checked = false;
                    if (Convert.ToString(drdrGroup["SMS"]) == "Y")
                        chkSMS.Checked = true;
                    else
                        chkSMS.Checked = false;
                    strRuleSelected = Convert.ToString(drdrGroup["RULENOT"]);
                    if (txtGroupName.Text.Trim() == "STATUS")
                    {
                        chkPatient.Enabled = false;
                        chkVisit.Enabled = false;
                        chkSection.Enabled = false;
                    }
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
        Function Name : GetRules
        Description : This Method is used to Get Rules from Rule table
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetRules()
        {
            string strSelectQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strSelectQuery = "SELECT RULEID, RULENAME FROM RULEDETAILS WHERE ISNOTIFY = 0 ORDER BY " + ViewState["SortExpression"].ToString();
                dbgRule.DataSource = objDBHelper.FillDataTable(strSelectQuery);
                dbgRule.DataBind();
                if (dbgRule.Rows.Count == intChecked && dbgRule.Rows.Count != 0)
                {
                    CheckBox chkHeader = (CheckBox)dbgRule.HeaderRow.Cells[0].FindControl("chkHeader");
                    chkHeader.Checked = true;
                }
            }
            catch (Exception ExGetRules)
            {
                AccLogHandler.LogException(strTrialName, ExGetRules);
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
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SaveGroupInfo()
        {
            string strGroupValid = string.Empty;
            string strNotSubject = "N";
            string strNotVisit = "N";
            string strNotSection = "N";
            string strNotRules = "";
            string strMailOption = "N";
            string strSMSOption = "N";
            string strQuery = string.Empty;
            txtUsers.Text = txtUsers.Text.TrimEnd(',');
            string[] strSelectedUsers = txtUsers.Text.Split(',');
            string strInvalidUsers = string.Empty;
            string strSelectedUsersList = string.Empty;
            int intExeucteResult = 0;
            int intIndex = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery = "SELECT COUNT(ADDRESSID) AS COUNT FROM ADDRESSBOOK WHERE NAME = '" + txtGroupName.Text + "'";
                if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) != 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = txtGroupName.Text + " " + strMsgGroupNameAlreadyExist;
                    return;
                }
       			for(intIndex = 0 ; intIndex < strSelectedUsers.Length ; intIndex++)
    			{
                    strQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + strSelectedUsers[intIndex].Trim() + "'";
                    if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) == 0)
                        strInvalidUsers = strInvalidUsers + strSelectedUsers[intIndex] + ",";
                }
                strInvalidUsers = strInvalidUsers.TrimEnd(',');
                if(strInvalidUsers.Length>0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = strMsgInvalidUserName + "(" + strInvalidUsers + ")";
                    return;
                }
                if (chkPatient.Checked)
                    strNotSubject = "Y";
                if (chkVisit.Checked)
                    strNotVisit = "Y";
                if (chkSection.Checked)
                    strNotSection = "Y";
                foreach (GridViewRow dbgRow in dbgRule.Rows)
                {
                    CheckBox chkSelect = (CheckBox)dbgRow.FindControl("chkSelect");
                    HiddenField hinhRuleId = (HiddenField)dbgRow.FindControl("hinhRuleId");
                    if (chkSelect.Checked)
                        strNotRules = strNotRules +hinhRuleId.Value + ",";
                }
                if (strNotRules.Length > 0)
                    strNotRules = strNotRules.TrimEnd(',');
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT NOTIFYGROUP_SEQ.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT NEXT VALUE FOR DBO.NOTIFYGROUP_SEQ";
                intGroupId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));

                if (chkMail.Checked)
                {
                    strMailOption = "Y";
                }
                if (chkSMS.Checked)
                {
                    strSMSOption = "Y";
                }
                

                strQuery = "INSERT INTO ADDRESSBOOK (LOGINID, ADDRESSID, NAME, SMTPADDRESS, ISDELETED, NOTGRP, SUBJECTNOT, VISITNOT, SECTIONNOT, RULENOT, MAIL, SMS) VALUES('" + strLoginID + "', '" + intGroupId + "', '" + txtGroupName.Text.Trim() + "', '" + txtUsers.Text.Trim() + "', '0', 'Y', '" + strNotSubject + "', '" + strNotVisit + "', '" + strNotSection + "', '" + strNotRules + "','" + strMailOption + "','"+ strSMSOption +"')";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblMessage.Visible = true;
                lblMessage.Text = strMsgGroupSuccess;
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
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void UpdateGroupInfo()
        {
            string strGroupValid = string.Empty;
            string strNotSubject = "N";
            string strNotVisit = "N";
            string strNotSection = "N";
            string strMailOption = "N";
            string strSMSOption = "N";
            string strNotRules = "";
            string strQuery = string.Empty;
            txtUsers.Text = txtUsers.Text.TrimEnd(',');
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
                    lblMessage.Visible = true;
                    lblMessage.Text = strMsgInvalidUserName + "(" + strInvalidUsers + ")";
                    return;
                }
                if (chkPatient.Checked)
                    strNotSubject = "Y";
                if (chkVisit.Checked)
                    strNotVisit = "Y";
                if (chkSection.Checked)
                    strNotSection = "Y";
                if (chkMail.Checked)
                    strMailOption = "Y";
                if (chkSMS.Checked)
                    strSMSOption = "Y";

                foreach (GridViewRow dbgRow in dbgRule.Rows)
                {
                    CheckBox chkSelect = (CheckBox)dbgRow.FindControl("chkSelect");
                    HiddenField hinhRuleId = (HiddenField)dbgRow.FindControl("hinhRuleId");
                    if (chkSelect.Checked)
                        strNotRules = strNotRules + hinhRuleId.Value + ",";
                }
                if (strNotRules.Length > 0)
                    strNotRules = strNotRules.TrimEnd(',');
                strQuery = "UPDATE ADDRESSBOOK SET SMTPADDRESS = '" + txtUsers.Text.Trim() + "', SUBJECTNOT = '" + strNotSubject + "', VISITNOT = '" + strNotVisit + "', SECTIONNOT = '" + strNotSection + "', RULENOT = '" + strNotRules + "', MAIL = '" + strMailOption + "', SMS = '"+ strSMSOption +"' WHERE ADDRESSID = '" + intGroupId + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblMessage.Visible = true;
                lblMessage.Text = strMsgGroupSuccess;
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
            Server.Transfer("NotifyGroupList.aspx?PageSelected=NotifyGroupList");
        }
        #endregion "User Defined Functions"
        protected void dbgRule_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strNotifyStatus = string.Empty;
            string[] arrRuleList = strRuleSelected.Split(",".ToCharArray());
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgRule.ClientID + "');");
                    LinkButton lkbRuleName = (LinkButton)e.Row.Cells[1].FindControl("lkbRuleName");
                    lkbRuleName.Text = Convert.ToString(ViewState["RES_LBL_RULENAME"]);
                    if (txtGroupName.Text.Trim() == "STATUS")
                    {
                        chkHeader.Checked = false;
                        chkHeader.Enabled = false;
                    }
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType != DataControlRowType.Header && e.Row.RowType != DataControlRowType.Footer)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhRuleId = (HiddenField)e.Row.Cells[0].FindControl("hinhRuleId");
                    hinhRuleId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULEID"));
                    Label lblRuleName = (Label)e.Row.Cells[1].FindControl("lblRuleName");
                    lblRuleName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULENAME"));
                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "RULENAME")).ToUpper() == "STATUS")
                        chkSelect.Enabled = false;
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgRule.ClientID + "')");
                    for (int intIndex = 0; intIndex < arrRuleList.Length; ++intIndex)
                    {
                        if (hinhRuleId.Value == arrRuleList[intIndex].ToString().Trim())
                        {
                            if (txtGroupName.Text.Trim() != "STATUS")
                            {
                                chkSelect.Checked = true;
                                intChecked = intChecked + 1;
                            }
                        }
                        if (txtGroupName.Text.Trim() == "STATUS")
                        {
                            chkSelect.Checked = false;
                            chkSelect.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ExdbgSectionRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgSectionRowDataBound);
            }
            finally
            {
            }
        }

        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgRule, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            GetRules();
            //dviwUserList.Sort = sortExpression;
            //dbgUserList.DataSource = dviwUserList;
            //dbgUserList.DataBind();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (ascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }
                if (dbgRow.Cells[i].Controls.Count > indx)
                {
                    if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                    {
                        string sortOrder;
                        int sortOrderNo;
                        string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                        //((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "LinkStyleBold";
                        SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                        if (sortOrderNo > 0)
                        {
                            if (sortOrder.Equals("ASC"))
                            {
                                System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                                imgUp.ImageUrl = "~/images/SortUp.png";
                                Table tbl = new Table();
                                TableRow tblrow = new TableRow();
                                TableCell tblcell = new TableCell();
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                            }
                            else if (sortOrder.Equals("DESC"))
                            {
                                System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                                imgDown.ImageUrl = "~/images/SortDown.png";
                                dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                            }
                        }
                    }
                }
            }
        }
        #endregion "Sorting Methods"

        protected void cmdAdd_Click(object sender, EventArgs e)
        {
            if (chrMode=='N')
                SaveGroupInfo();
            else
                UpdateGroupInfo();
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }
    }
}