/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Roles
File Name : CreateUpdateRole.aspx.cs
Type : User Interface 
Description : This class is used to add/update Role Privilege
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 17-Sep-2012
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
using System.Text;
using System.Data;
using System.Data.Odbc;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
namespace Acceliant.Roles
{
    public partial class CreateUpdateRole : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        char chrMode = 'N';
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strPreviousGroupName = string.Empty;
        string strPreviousSubGroupName = string.Empty;
        int intRoleId = 0;
        string strRoleName = string.Empty;
        string strSpanId = string.Empty;
        public int intSpanId = 0;
        string strCreateUpdatePermission = string.Empty;
        string strDeletePermission = string.Empty;
        public string strClientID = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {
                Localization();
                GetGroups();
                GetPermissions();
            }
            cmdPrint.Attributes.Add("onclick", "javascript:return fnPrint();");
            cmdDelete.Attributes.Add("onclick", "javascript:return DeleteRole('" + Convert.ToString(ViewState["MsgDeleteConfirmation"])+ "');");
            cmdCopy.Attributes.Add("onclick", "javascript:return SaveAsRole('" + txtRoleName.ClientID + "','" + Convert.ToString(ViewState["MsgSaveCopy"]) + "','" + Convert.ToString(ViewState["MsgSpecifyRoleName"]) + "','" + Convert.ToString(ViewState["MsgRoleNameNoSpace"]) + "');");
            this.txtRoleName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");

            #region "Page Permissions"
            if (strDeletePermission == "1")
                if (chrMode == 'N')
                    cmdDelete.Visible = false;
                else
                    cmdDelete.Visible = true;
            else
                cmdDelete.Visible = false;
            if (strCreateUpdatePermission == "1")
            {
                if (chrMode == 'N')
                    cmdCreate.Visible = true;
                else
                {
                    cmdUpdate.Visible = true;
                    cmdCopy.Visible = true;
                }
            }
            else
            {
                if (chrMode == 'N')
                    cmdCreate.Visible = false;
                else
                {
                    cmdUpdate.Visible = false;
                    cmdCopy.Visible = false;
                }
            }
            if (chrMode != 'N')
            {
                if (Convert.ToInt32(ViewState["RoleId"]) < 20)
                {
                    cmdDelete.Visible = false;
                    txtRoleName.Attributes.Add("readonly", "readonly");
                }
            }

            #endregion "Page Permissions"

            lblMessage.Visible = false;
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
                strClientID = Convert.ToString(Session["ClientID"]);
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request.QueryString["FromPage"] != null)
                    ViewState["FromPage"] = Request.QueryString["FromPage"].ToString();
                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                if (ViewState["Mode"] != null)
                    chrMode = Convert.ToChar(ViewState["Mode"]);
                if (Request.QueryString["RoleId"] != null)
                    ViewState["RoleId"] = Request.QueryString["RoleId"].ToString();
                if (ViewState["RoleId"] != null)
                    intRoleId = Convert.ToInt32(ViewState["RoleId"]);
                if (Request.QueryString["RoleName"] != null)
                    ViewState["RoleName"] = Request.QueryString["RoleName"].ToString();
                if (ViewState["RoleName"] != null)
                    strRoleName = Convert.ToString(ViewState["RoleName"]);
                if (Convert.ToString(ViewState["CreatePermission"]) == string.Empty)
                    GetPermissions();
                else
                    strCreateUpdatePermission = ViewState["CreatePermission"].ToString();
                if (Convert.ToString(ViewState["DeletePermission"]) == string.Empty)
                    GetPermissions();
                else
                    strDeletePermission = ViewState["DeletePermission"].ToString();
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
            GlobalizationManager objGlobalization = null;           
            try
            {
                string[] lstrarrResourceId = new string[27];
                lstrarrResourceId[0] = "RES_LBL_CREATEROLEPAGETITLE";
                lstrarrResourceId[1] = "RES_LBL_CREATEROLEFWCAPS";
                lstrarrResourceId[2] = "RES_LBL_ROLENAME";
                lstrarrResourceId[3] = "RES_LBL_CREATE";
                lstrarrResourceId[4] = "RES_LBL_CANCEL";
                lstrarrResourceId[5] = "RES_MSG_ROLENAMECANNOTBEBLANK";
                lstrarrResourceId[6] = "RES_MSG_ROLENAMEINVALIDCHARS";
                lstrarrResourceId[7] = "RES_MSG_ROLENAMECHARLENGTH";
                lstrarrResourceId[8] = "RES_MSG_ROLEALREADYEXISTS";
                lstrarrResourceId[9] = "RES_MSG_UNABLETOCREATENEWROLE";
                lstrarrResourceId[10] = "RES_AUDIT_FAILEDTOCREATEROLE";
                lstrarrResourceId[11] = "RES_AUDIT_ROLENAMEWITHACTIVITIESPERM_1";
                lstrarrResourceId[12] = "RES_AUDIT_ROLENAMEWITHACTIVITIESPERM_2";
                lstrarrResourceId[13] = "RES_MSG_FORMPANEBOTM_CRTERR_I";
                lstrarrResourceId[14] = "RES_MSG_LMSUpdateROLEFAILED";
                lstrarrResourceId[15] = "RES_LBL_ROLECOLON";
                lstrarrResourceId[16] = "RES_BTN_SAVECHANGES";
                lstrarrResourceId[17] = "RES_BTN_SAVEACOPYAS";
                lstrarrResourceId[18] = "RES_LBL_PRINT";
                lstrarrResourceId[19] = "RES_BTN_DELETE";
                lstrarrResourceId[20] = "RES_MSG_DELSELECTEDROLECONFIRMATION";
                lstrarrResourceId[21] = "RES_MSG_CANNOTDELROLEWITHASSIGNEDUSERS";
                lstrarrResourceId[22] = "RES_MSG_CHANGESTOROLESAVED";
                lstrarrResourceId[23] = "RES_MSG_SAVEACOPYOFTHISROLEAS";
                lstrarrResourceId[24] = "RES_MSG_SPECIFYROLENAMETOCOPY";
                lstrarrResourceId[25] = "RES_MSG_ROLENAMESPACES";
                lstrarrResourceId[26] = "RES_MSG_SUMMARYHEADING";
                objGlobalization = new GlobalizationManager();
                using (DataTable ldtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceId))
                {
                    if (ldtblResources != null && ldtblResources.Rows.Count > 0)
                    {
                        this.Page.Title = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                        lblRoleHeading.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                        lblRoleName.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                        cmdCreate.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                        cmdCancel.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                        ViewState["MsgBlank"] = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                        ViewState["MsgInvalidChars"] = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                        ViewState["MsgInvalidLength"] = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        hinhRoleNameErrMsg.Value = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString() + "|" + ldtblResources.Rows[6]["RESOURCEVALUE"].ToString() + "|" + ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                        ViewState["RoleNameAlreadyExist"] = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                        ViewState["EditRoleTitle"] = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                        ViewState["MsgDeleteConfirmation"] = ldtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                        ViewState["MsgCannotDelete"] = ldtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                        ViewState["MsgRoleUpdated"] = ldtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                        ViewState["MsgSaveCopy"] = ldtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                        ViewState["MsgSpecifyRoleName"] = ldtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                        ViewState["MsgRoleNameNoSpace"] = ldtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                        vsumRole.HeaderText = ldtblResources.Rows[26]["RESOURCEVALUE"].ToString();

                        if (chrMode == 'N')
                        {
                            cmdCreate.Visible = true;
                            cmdUpdate.Visible = false;
                            cmdCopy.Visible = false;
                            cmdPrint.Visible = false;
                            cmdDelete.Visible = false;
                            lblSpacerUpdate.Visible = false;
                            lblSpacerCopy.Visible = false;
                            lblSpacerPrint.Visible = false;
                            lblSpacerDelete.Visible = false;
                        }
                        else
                        {
                            lblSpacerUpdate.Visible = true;
                            lblSpacerCopy.Visible = true;
                            lblSpacerPrint.Visible = true;
                            lblSpacerDelete.Visible = true;
                            cmdCreate.Visible = false;
                            cmdUpdate.Visible = true;
                            cmdCopy.Visible = true;
                            cmdPrint.Visible = true;
                            cmdDelete.Visible = true;
                            cmdUpdate.Text = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                            cmdCopy.Text = ldtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                            cmdPrint.Text = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                            cmdDelete.Text = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                        }
                    }
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if(objGlobalization!=null)
                    objGlobalization = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPrivileges
        Description : This method is used to Get all the privileges
        Author : GOWRISHANKAR S
        Arguments : pintGroupId
        Returns : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private DataTable GetPrivileges(int pintGroupId)
        {
            DBHelper objDBHelper = null;
            DataTable ldtblPriv = null;
            string lstrQuery = string.Empty;
            try
            {

                if (chrMode == 'E')
                {
                    lstrQuery = "Select GroupId, GroupName, SubGroupId, SubGroupName, ctresource.PrivilegeId, ";
                    lstrQuery = lstrQuery + "Description, ControlType, ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = lstrQuery + "NVL(ctroleresource.roleid,0) as roleid , NVL(ctroleresource.permission,0) as permission, ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = lstrQuery + "IsNull(ctroleresource.roleid,0) as roleid , IsNull(ctroleresource.permission,0) as permission, ";
                    lstrQuery = lstrQuery + "ctrole.rolename,CHILDIDS from ctresource ";
                    lstrQuery = lstrQuery + "inner join ctroleresource on ctroleresource.PrivilegeId = ctresource.PrivilegeId ";
                    lstrQuery = lstrQuery + "and ctroleresource.roleid = " + intRoleId.ToString() + " ";
                    lstrQuery = lstrQuery + "inner join ctrole on ctrole.roleid = ctroleresource.roleid and ctrole.CLIENTID = ctroleresource.CLIENTID ";
                    lstrQuery = lstrQuery + " Where ctrole.CLIENTID='"+strClientID+"' and ctresource.GroupId = " + pintGroupId.ToString();
                    lstrQuery = lstrQuery + " and ctresource.Deleted = 'N' ";
                    lstrQuery = lstrQuery + " Order By GroupId, SubGroupId, displayorder, PrivilegeId ";
                }
                else
                {
                    lstrQuery = "Select GroupId, GroupName, SubGroupId, SubGroupName, PrivilegeId, Description, ControlType, 0 as permission, '' as rolename,CHILDIDS from ctresource ";
                    lstrQuery = lstrQuery + " Where GroupId = " + pintGroupId.ToString();
                    lstrQuery = lstrQuery + " and ctresource.Deleted = 'N' ";
                    lstrQuery = lstrQuery + " Order By GroupId, SubGroupId, displayorder, PrivilegeId ";
                }
                objDBHelper = new DBHelper();
                ldtblPriv = objDBHelper.FillDataTable(lstrQuery);
                return ldtblPriv;
            }
            catch (Exception ExGetPrivileges)
            {
                AccLogHandler.LogException(strTrialName, ExGetPrivileges);
                return ldtblPriv;
            }
            finally
            {
                if(objDBHelper!=null)
                    objDBHelper = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroups
        Description : This method is used to Get all the privileges
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetGroups()
        {
            DBHelper objDBHelper = null;
            DataTable ldtblPriv = null;
            DataTable ldtblGroup = null;
            string lstrQuery = string.Empty;
            try
            {
                intRoleId = Convert.ToInt32(ViewState["RoleId"]);
                if (chrMode == 'E')
                {
                    lstrQuery = "Select GroupId, GroupName, SubGroupId, SubGroupName, ctresource.PrivilegeId, ";
                    lstrQuery = lstrQuery + "Description, ControlType, ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = lstrQuery + "NVL(ctroleresource.roleid,0) as roleid , NVL(ctroleresource.permission,0) as permission, ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = lstrQuery + "IsNull(ctroleresource.roleid,0) as roleid , IsNull(ctroleresource.permission,0) as permission, ";
                    lstrQuery = lstrQuery + "ctrole.rolename from ctresource ";
                    lstrQuery = lstrQuery + "inner join ctroleresource on ctroleresource.PrivilegeId = ctresource.PrivilegeId ";
                    lstrQuery = lstrQuery + "and ctroleresource.roleid = " + intRoleId.ToString() + " ";
                    lstrQuery = lstrQuery + "inner join ctrole on ctrole.roleid = ctroleresource.roleid ";
                    lstrQuery = lstrQuery + "Order By GroupId, SubGroupId, displayorder, PrivilegeId ";
                }
                else
                    lstrQuery = "Select GroupId, GroupName, SubGroupId, SubGroupName, PrivilegeId, Description, ControlType, 0 as permission, '' as rolename from ctresource  Order By GroupId, SubGroupId, displayorder, PrivilegeId ";
                objDBHelper = new DBHelper();
                ldtblPriv = objDBHelper.FillDataTable(lstrQuery);

                if (chrMode == 'E' && ldtblPriv.Rows.Count > 0)
                {
                    txtRoleName.Text = ldtblPriv.Rows[0]["rolename"].ToString();
                    lblRoleHeading.Text = ViewState["EditRoleTitle"].ToString() + " " + txtRoleName.Text;
                }
                DataView dviwGroup = new DataView(ldtblPriv);
                dviwGroup.Sort = "GroupId ASC";
                ldtblGroup = dviwGroup.ToTable(true, "GroupId", "GroupName");
                rptGroup.DataSource = ldtblGroup;
                rptGroup.DataBind();
            }
            catch (Exception ExGetPrivileges)
            {
                AccLogHandler.LogException(strTrialName, ExGetPrivileges);
            }
            finally
            {
                if (ldtblPriv!=null)
                    ldtblPriv.Dispose();
                if (ldtblGroup != null)
                    ldtblGroup.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AddRole()
        Description : This method is used to Add New Role
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool AddOrUpdateRole(string strInsertUpdateFlag)
        {
            bool lblnRetVal = true;
            int lintSelect = 0;      
            string lstrUTCDateTime = string.Empty;
            string lstrPrivilegeIds = string.Empty;
            string lstrPrivilegeValues = string.Empty;
            string[] lstrarrPrivilegeId;
            string[] lstrarrPrivilegeValue;          
            string lstrUpdateRoleResult = string.Empty;
            string lstrMessage = string.Empty;
            try
            {
                lstrUTCDateTime = TimeZoneUtility.GetUTC();       
                if (txtRoleName.Text.Trim() != string.Empty)
                {
                    foreach (RepeaterItem rptGroupItem in rptGroup.Items)
                    {
                        Repeater rptPrivilege = (Repeater)rptGroupItem.FindControl("rptPrivilege");
                        foreach (RepeaterItem rptItem in rptPrivilege.Items)
                        {
                            lintSelect = 0;
                            HiddenField hinhPrivilegeId = (HiddenField)rptItem.FindControl("hinhPrivilegeId");
                            HiddenField hinhControlType = (HiddenField)rptItem.FindControl("hinhControlType");
                            if (hinhControlType.Value.ToUpper() == "C")
                            {
                                CheckBox chkSelect = (CheckBox)rptItem.FindControl("chkSelect");
                                if (chkSelect.Checked)
                                    lintSelect = 1;
                            }
                            else
                            {
                                RadioButton radSelect = (RadioButton)rptItem.FindControl("radSelect");
                                if (radSelect.Checked)
                                    lintSelect = 1;
                            }
                            lstrPrivilegeIds = lstrPrivilegeIds + hinhPrivilegeId.Value.ToString() + ",";
                            lstrPrivilegeValues = lstrPrivilegeValues + lintSelect.ToString() + ",";
                        }
                    }
                    lstrPrivilegeIds = lstrPrivilegeIds.TrimEnd(',');
                    lstrPrivilegeValues = lstrPrivilegeValues.TrimEnd(',');
                    lstrarrPrivilegeId = lstrPrivilegeIds.Split(',');
                    lstrarrPrivilegeValue = lstrPrivilegeValues.Split(',');                  
                    Role objRole = new Role();
                    lblnRetVal = objRole.CreateRole(txtRoleName.Text, strLoginID, strClientID, strLanguage, lstrarrPrivilegeId, lstrarrPrivilegeValue, strInsertUpdateFlag, intRoleId,ref lstrMessage);
                    if (lblnRetVal == false)
                    {
                        lblMessage.Text = lstrMessage;
                        lblMessage.Visible = true;
                    }
                }
            }
            catch (Exception ExAddRole)
            {
                AccLogHandler.LogException(strClientID, ExAddRole);
                lblnRetVal = false;
            }         
            return lblnRetVal;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : Prakash Natarajan
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {             
            try
            {
                int lintRoleId = 0;        
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, strClientID, "3201,3202"))
                {
                    if (ldtblRole.Rows.Count > 0)
                    {
                        strCreateUpdatePermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                        strDeletePermission = ldtblRole.Rows[1]["PERMISSION"].ToString();
                        ViewState["CreatePermission"] = strCreateUpdatePermission;
                        ViewState["DeletePermission"] = strDeletePermission;
                    }
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strClientID, ExGetPermissions);
            }           
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteRole()
        Description : This method is used to Delete a Role which is not assigned to the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool DeleteRole()
        {                 
            bool lblnRetVal=true;
            string lstrMessage=string.Empty;
            try
            {               
                 Role objRole = new Role();
                 lblnRetVal = objRole.DeleteRole(strClientID,strLanguage, strLoginID, intRoleId, strRoleName, ref lstrMessage);
                 if (lblnRetVal == false)
                 {
                     lblMessage.Text = lstrMessage;
                     lblMessage.Visible = true;
                 }
            }
            catch (Exception ExDeleteRole)
            {
                AccLogHandler.LogException(strClientID, ExDeleteRole);
                return lblnRetVal;
            }
            return lblnRetVal;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CopyRole
        Description : This Method is used to copy the exisiting role into a new role name
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void CopyRole()
        {
            try
            {
                chrMode = 'N';
                cmdCreate.Visible = true;
                cmdUpdate.Visible = false;
                cmdCopy.Visible = false;
                cmdPrint.Visible = false;
                cmdDelete.Visible = false;
            }
            catch (Exception ExCopyRole)
            {
                AccLogHandler.LogException(strTrialName, ExCopyRole);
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
            if (Convert.ToString(ViewState["FromMasterPage"]) == "USERLIST")
            {
                Server.Transfer("~/Users/UserList.aspx?PageSelected=UserList&SearchStatus=-1000&SearchValue=ALL&FromPage=ADMIN");
            }
            else
            {
                Server.Transfer("~/Roles/RoleList.aspx?PageSelected=RoleList&FromPage=ADMIN");
            }
        }
        protected void rptPrivilege_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string lstrGroupName = string.Empty;
            string lstrSubGroupName = string.Empty;
            int lintPermission = 0;
            string lstrChildIDs = string.Empty;
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {
                    
                    Label lblSubGroup = (Label)e.Item.FindControl("lblSubGroup");
                    Label lblDescriotion = (Label)e.Item.FindControl("lblDescriotion");
                    Label lblGroupSpacer = (Label)e.Item.FindControl("lblGroupSpacer");
                    
                    Label lblSpacer = (Label)e.Item.FindControl("lblSpacer");
                    HiddenField hinhPrivilegeId = (HiddenField)e.Item.FindControl("hinhPrivilegeId");
                    HiddenField hinhControlType = (HiddenField)e.Item.FindControl("hinhControlType");
                    
                    CheckBox chkSelect = (CheckBox)e.Item.FindControl("chkSelect");
                    RadioButton radSelect = (RadioButton)e.Item.FindControl("radSelect");
                    lstrGroupName = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "GroupName"));
                    lintPermission = Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "permission"));    
                    lstrSubGroupName = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SubGroupName"));
                    hinhControlType.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "ControlType"));
                    hinhPrivilegeId.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "PrivilegeId"));
                    lstrChildIDs = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "CHILDIDS"));
                    if (hinhControlType.Value.ToUpper() == "C")
                    {
                        if (lstrChildIDs != string.Empty)
                        {
                            chkSelect.Attributes.Add("onclick", "javascript:return SelectChildItems('" + chkSelect.ClientID + "','" + lstrChildIDs + "')");
                        }
                        chkSelect.Visible = true;
                        if (lintPermission == 1)
                            chkSelect.Checked = true;
                        radSelect.Visible = false;
                    }
                    else
                    {
                        chkSelect.Visible = false;
                        radSelect.Visible = true;
                        if (lintPermission == 1)
                            radSelect.Checked = true;
                        radSelect.Attributes.Add("Value", lstrSubGroupName);
                        radSelect.Attributes.Add("onclick", "javascript:return SelectSingleRadiobutton('" + radSelect.ClientID + "')");
                    }
                    
                    if (hinhPrivilegeId.Value.Length == 5)
                    {
                        lblSpacer.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                        lblSpacer.Visible = true;
                    }
                    else
                        lblSpacer.Visible = false;
                    if (lstrSubGroupName != strPreviousSubGroupName)
                    {
                        lblGroupSpacer.Text = " ";
                        lblGroupSpacer.Visible = true;
                        lblSubGroup.Visible = true;
                        if (hinhPrivilegeId.Value.Length == 5)
                            lblSubGroup.Text = "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;" + lstrSubGroupName;
                        else
                            lblSubGroup.Text = lstrSubGroupName;
                        strPreviousSubGroupName = lstrSubGroupName;
                    }
                    else
                    {
                        lblGroupSpacer.Text = string.Empty;
                        lblGroupSpacer.Visible = false;
                        lblSubGroup.Visible = false;
                    }
                    lblDescriotion.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "Description"));
                }
            }
            catch (Exception ExrptPrivilegeItemDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExrptPrivilegeItemDataBound);
            }
            finally
            { 
            }
        }

        protected void rptGroup_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            string lstrGroupName = string.Empty;
            string lstrSubGroupName = string.Empty;
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {
                    Label lblGroup = (Label)e.Item.FindControl("lblGroup");
                    lstrGroupName = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "GroupName"));
                    lblGroup.Text = lstrGroupName;
                    strSpanId = lstrGroupName;
                    Repeater rptPrivilege = (Repeater)e.Item.FindControl("rptPrivilege");
                    if (rptPrivilege != null)
                    {
                        rptPrivilege.DataSource = GetPrivileges(Convert.ToInt32(DataBinder.Eval(e.Item.DataItem, "GroupId")));
                        rptPrivilege.DataBind();
                    }
                }
            }
            catch (Exception ExrptPrivilegeItemDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExrptPrivilegeItemDataBound);
            }
            finally
            {
            }
        }

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool lblnSaveStatus = false;
            lblnSaveStatus = AddOrUpdateRole("Insert");
            if (lblnSaveStatus)
            {
                NavigateAway();
            }
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            if (DeleteRole())
                NavigateAway();
        }

        protected void cmdUpdate_Click(object sender, EventArgs e)
        {
            if (AddOrUpdateRole("Update"))
                NavigateAway();
        }

        protected void cmdCopy_Click(object sender, EventArgs e)
        {
            CopyRole();
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateAway();
        }

    }
}