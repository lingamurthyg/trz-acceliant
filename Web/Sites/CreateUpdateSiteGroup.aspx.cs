/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : CreateUpdateSiteGroup.aspx.cs
Type : Site Interface 
Description : This page is used to create and modify the site groups.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 05-Sep-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription
0.01        12-Aug-2013     SaranyaDevi.G   CodeReview comments Fixed
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.DataHandler;
using System.Data;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;


namespace Acceliant.Sites
{
    public partial class CreateUpdateSiteGroup : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;        
        string strMode = string.Empty;
        string strSiteID = string.Empty;
        string strGroupID = string.Empty;
        string strSavePermission = string.Empty;
        string strDeletePermission = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strMsgGroupNameAlreadyExist = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            this.txtGrpName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.txtSiteIDs.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            Initialize();
            if (!IsPostBack)
            {
                Localization();
                cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "');");
                GetAllSites();
                if (strMode == "E") //"E" - EditMode  
                {
                    GetSiteGroupInfo();
                }
                cmdDelete.Attributes.Add("onclick", "javascript:return DeleteGroup('" + strGroupID + "','" + Convert.ToString(ViewState["DeleteMsg"]) + "');");                
            }            
        }
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
               
                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                strMode = Convert.ToString(ViewState["Mode"]);
                if (Request.QueryString["SiteID"] != null)
                    ViewState["SiteID"] = Request.QueryString["SiteID"].ToString();
                strSiteID = Convert.ToString(ViewState["SiteID"]);
                if (Request.QueryString["GroupID"] != null)
                    ViewState["GroupID"] = Request.QueryString["GroupID"].ToString();
                strGroupID = Convert.ToString(ViewState["GroupID"]);

                if (Convert.ToString(ViewState["SavePermission"]) == string.Empty || Convert.ToString(ViewState["DeletePermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strSavePermission = ViewState["SavePermission"].ToString();
                    strDeletePermission = ViewState["DeletePermission"].ToString();
                }                
                if (strMode == "E")
                {
                    cmdAddGrp.Visible = false;
                    txtGrpName.Enabled = false;
                    if (strSavePermission == "1")
                    {
                        cmdSave.Visible = true;                        
                    }
                    else
                    {
                        cmdSave.Visible = false;
                    }
                }
                else
                {
                    cmdSave.Visible = false;
                    cmdDelete.Visible = false;
                    cmdAddGrp.Visible = true;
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
    Function Name : GetPermissions
    Description : This Method is used to get permission for the users
    Author : SARANYADEVi.G
    Arguments : N/A
    Returns : N/A
    --------------------------------------------------------------------------------------------------------------------------------
    */
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;            
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                Role objRole = new Role();
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "3005,3006");
                if (dtblRole.Rows.Count > 0)
                {
                    strSavePermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strDeletePermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    ViewState["SavePermission"] = strSavePermission;
                    ViewState["DeletePermission"] = strDeletePermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Localization
       Description : This method is used to load the data from resource files.
       Author : SARANYADEVI G
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Localization()
        {
            DataTable dtblResources = null;
            string[] strarrResourceID = { "RES_LBL_CREATESITEGROUP", "RES_LBL_GROUPS", "RES_LNK_GROUPNAME", "RES_LBL_SITEIDSCOLON", "RES_LBL_SELECTSITES", "RES_LBL_CREATE", "RES_LBL_CANCEL", "RES_LBL_SAVE", "RES_BTN_DELETE", "RES_MSG_GROUPNAMECANNOTBEEMPTY", "RES_MSG_GROUPNAMEINVALIDCHARS", "RES_MSG_SITEIDCANNOTBEEMPTY", "RES_MSG_SITEIDINVALIDCHARS", "RES_MSG_GRPNAMEMINONESPACE", "RES_MSG_GRPNAMESHLDNOTBESAMEASSITEID", "RES_MSG_ONEORMORESITESNOTVALID", "RES_MSG_SITENAMEDUPLICATE", "RES_MSG_SUMMARYHEADING", "RES_LBL_SITEGROUPCOLON", "RES_MSG_GROUPMSG" };
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                if (strMode == "")
                {
                    lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                }
                lbllegend.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblGrpName.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblSiteIDs.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdAddGrp.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdSave.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                hinhGroupNameErrMsg.Value = dtblResources.Rows[9]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[13]["RESOURCEVALUE"].ToString() +"|" + dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                hinhSiteIdsErrMsg.Value = dtblResources.Rows[11]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["GroupNameExist"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["GroupColon"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["DeleteMsg"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString(); 
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();               
            }
        }
        private void GetAllSites()
        {
            DataTable dtblAllSites = null;
            string strAllSites = string.Empty;            
            try
            {
                Site objSite = new Site();
                dtblAllSites = new DataTable();
                dtblAllSites = objSite.GetAllSites(strTrialName, strLoginID);               
                for (int i = 0; i < dtblAllSites.Rows.Count; i++)
                {
                    strAllSites = strAllSites + dtblAllSites.Rows[i]["SITEIDENTIFIER"].ToString() + ',';
                }
                hinhAllSites.Value = strAllSites;
            }
            catch (Exception ExGetAllSites)
            {
                AccLogHandler.LogException(strTrialName, ExGetAllSites);
            }
            finally
            {
                if (dtblAllSites != null)
                    dtblAllSites = null;
            }
        }
        protected void cmdAddGrp_Click(object sender, EventArgs e)
        {
            bool blnCreate = CreateSiteGroups();
            if (blnCreate == true)
            {
                NavigateToListPage();
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : CreateSiteGroups
       Description : This method is used to create the groups.
       Author : SARANYADEVI G
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool CreateSiteGroups()
        {
            string[] strarrSites = null;
            int intValue = 0;
            int intResult = 0;
            int intCount = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconCreateSiteGroups = null; 
            IDbTransaction dtrCreateSiteGroups = null;
            bool blnResult = true;
            try
            {
                #region "Verify GroupName"
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(GROUPNAME) FROM GROUPS WHERE UPPER(GROUPNAME)=UPPER('" + txtGrpName.Text + "')");
                objDBHelper = new DBHelper(strTrialName);
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intCount > 0)
                {
                    lblStatusMsg.Text = ViewState["GroupNameExist"].ToString();
                    blnResult = false;
                }                
                #endregion "Verify GroupName"
                if (blnResult == true)
                {
                    #region "Sequence from Dual"
                    strQuery.Length = 0;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strQuery.Append("SELECT GROUPID_SEQ.NEXTVAL FROM DUAL");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strQuery.Append("SELECT NEXT VALUE FOR GROUPID_SEQ");
                    }
                    intValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    #endregion "Sequence from Dual"
                    #region "Insert into Groups and GroupSites"
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO GROUPS(GROUPID,GROUPNAME)VALUES('" + intValue + "','" + txtGrpName.Text + "')");
                    dconCreateSiteGroups = objDBHelper.GetConnObject();
                    dtrCreateSiteGroups = dconCreateSiteGroups.BeginTransaction();
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateSiteGroups);

                    strarrSites = hinhSiteIDs.Value.Split(',');
                    for (int i = 0; i < strarrSites.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO GROUPSITES(GROUPID,SITEID)VALUES('" + intValue + "','" + strarrSites[i] + "')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateSiteGroups);
                    }
                    #endregion "Insert into Groups and GroupSites"
                    dtrCreateSiteGroups.Commit();
                    blnResult = true;
                }
            }
            catch (Exception ExCreateSiteGrp)
            {
                blnResult = false;
                if(dtrCreateSiteGroups!=null)
                    dtrCreateSiteGroups.Rollback();
                AccLogHandler.LogException(strTrialName,ExCreateSiteGrp);                
            }
            finally
            {
                if(objDBHelper!=null)
                {
                    if (dtrCreateSiteGroups!=null)
                    dtrCreateSiteGroups.Dispose();
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
            return blnResult;
        }
        private void GetSiteGroupInfo()
        {
            DataTable dtblGroups = null;
            DataTable dtblSiteIDs = null;
            DataTable dtblSiteIdentifiers = null;
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            int intCount = 0;
            try
            {
                hinhMode.Value = strMode;
                strQuery.Length = 0;
                objDBHelper = new DBHelper(strTrialName);
                dtblGroups = new DataTable();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "SELECT B.GROUPID, B.GROUPNAME, RTRIM(XMLAGG(XMLELEMENT(E, SUBQRY1.SITEIDENTIFIER || ',')).EXTRACT('//text()'),',') LISTOFSITES, RTRIM(XMLAGG(XMLELEMENT(E, A.SITEID || ',')).EXTRACT('//text()'),',') SITEID FROM GROUPSITES A, GROUPS B, (SELECT SITEIDENTIFIER, SITEID FROM SITE) SUBQRY1 WHERE SUBQRY1.SITEID = A.SITEID AND A.GROUPID = B.GROUPID AND B.GROUPID = '" + strGroupID + "' GROUP BY B.GROUPID, B.GROUPNAME";                    
                    dtblGroups = objDBHelper.FillDataTable(strSQL.ToString());
                    lblTitle.Text = ViewState["GroupColon"].ToString() + " " + dtblGroups.Rows[0]["GROUPNAME"].ToString();
                    txtGrpName.Text = dtblGroups.Rows[0]["GROUPNAME"].ToString();
                    txtSiteIDs.Text = dtblGroups.Rows[0]["LISTOFSITES"].ToString();
                    hinhSiteIDs.Value = dtblGroups.Rows[0]["SITEID"].ToString();
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT GROUPID,RTRIM(GROUPNAME) AS GROUPNAME FROM GROUPS WHERE GROUPID='" + strGroupID + "'");
                    dtblGroups = objDBHelper.FillDataTable(strQuery.ToString());
                    lblTitle.Text = ViewState["GroupColon"].ToString() + " " + dtblGroups.Rows[0]["GROUPNAME"].ToString();
                    txtGrpName.Text = dtblGroups.Rows[0]["GROUPNAME"].ToString();

                    strQuery.Length = 0;
                    strQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEID] AS nvarchar)  FROM GROUPSITES T WHERE GROUPID ='" + strGroupID + "' FOR XML PATH('')),2,200000) AS SITEID");
                    dtblSiteIDs = new DataTable();
                    dtblSiteIDs = objDBHelper.FillDataTable(strQuery.ToString());
                    hinhSiteIDs.Value = dtblSiteIDs.Rows[0]["SITEID"].ToString();

                    strQuery.Length = 0;
                    strQuery.Append("SELECT SUBSTRING((SELECT ',' + CAST(T.[SITEIDENTIFIER] AS nvarchar)  FROM SITE T WHERE SITEID IN(" + hinhSiteIDs.Value + ") FOR XML PATH('')),2,200000) AS LISTOFSITES");
                    dtblSiteIdentifiers = new DataTable();
                    dtblSiteIdentifiers = objDBHelper.FillDataTable(strQuery.ToString());
                    txtSiteIDs.Text = dtblSiteIdentifiers.Rows[0]["LISTOFSITES"].ToString();                    
                }
                strSQL = "";
                strSQL = "SELECT COUNT(SITEGROUPID) from CTUSERSITEGROUP where SITEGROUPID='" + strGroupID + "'";
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL.ToString()));
                if (strDeletePermission == "1")
                {
                    if (intCount > 0)
                    {
                        cmdDelete.Visible = false;
                    }
                    else
                    {
                        cmdDelete.Visible = true;
                    }
                }
                else
                {
                    cmdDelete.Visible = false;
                }                
            }
            catch (Exception ExGetSiteGroupInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetSiteGroupInfo);
            }
            finally
            {
                if(dtblGroups!=null)
                    dtblGroups.Dispose();
                if (dtblSiteIDs != null)
                    dtblSiteIDs.Dispose();
                if (dtblSiteIdentifiers != null)
                    dtblSiteIdentifiers.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }        
        protected void cmdSave_Click(object sender, EventArgs e)
        {            
            bool blnUpdate = UpdateSiteGroup();
            if (blnUpdate == true)
            {
                NavigateToListPage();
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateSiteGroup
       Description : This method is used to update the group.
       Author : SARANYADEVI G
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool UpdateSiteGroup()
        {            
            string[] strarrSites = null;
            int intResult = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdateSiteGroups = null;
            IDbTransaction dtrUpdateSiteGroups = null;
            bool blnResult = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM GROUPSITES WHERE GROUPID='" + strGroupID + "'");
                objDBHelper = new DBHelper(strTrialName);
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateSiteGroups);
                dconUpdateSiteGroups = objDBHelper.GetConnObject();
                dtrUpdateSiteGroups = dconUpdateSiteGroups.BeginTransaction();
                strarrSites = hinhSiteIDs.Value.Split(',');
                for (int i = 0; i < strarrSites.Length; i++)
                {  
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO GROUPSITES(GROUPID,SITEID)VALUES('" + strGroupID + "','" + strarrSites[i] + "')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateSiteGroups);
                }
                dtrUpdateSiteGroups.Commit();
                blnResult= true;
            }
            catch (Exception ExUpdateSiteGroup)
            {
                blnResult = false;
                if(dtrUpdateSiteGroups!=null)
                    dtrUpdateSiteGroups.Rollback();
                AccLogHandler.LogException(strTrialName, ExUpdateSiteGroup);                
            }
            finally
            {
                if(objDBHelper!=null)
                    dtrUpdateSiteGroups.Dispose();
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;               
            }
            return blnResult;
        }
        protected void cmdDelete_Click(object sender, EventArgs e)
        {            
            bool blnDelete = DeleteSiteGroup();
            if (blnDelete == true)
            {
                NavigateToListPage();
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : DeleteSiteGroup
       Description : This method is used to delete the group.
       Author : SARANYADEVI G
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool DeleteSiteGroup()
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDeleteSiteGroups = null;
            IDbTransaction dtrDeleteSiteGroups = null;
            int intResult = 0;
            bool blnResult = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM GROUPS WHERE GROUPID = '" + strGroupID + "'");
                objDBHelper = new DBHelper(strTrialName);
                dconDeleteSiteGroups = objDBHelper.GetConnObject();
                dtrDeleteSiteGroups = dconDeleteSiteGroups.BeginTransaction();
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteSiteGroups);

                strQuery.Length = 0;
                strQuery.Append("DELETE FROM GROUPSITES WHERE GROUPID = '" + strGroupID + "'");
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteSiteGroups);
                dtrDeleteSiteGroups.Commit();
                blnResult = true;                
            }
            catch (Exception ExDeleteSiteGrp)
            {
                blnResult = false;
                if(dtrDeleteSiteGroups!=null)
                    dtrDeleteSiteGroups.Rollback();
                AccLogHandler.LogException(strTrialName, ExDeleteSiteGrp);                
            }
            finally
            {
                if(objDBHelper!=null)
                    dtrDeleteSiteGroups.Dispose();
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();            
        }
        protected void NavigateToListPage()
        {
            Server.Transfer("SiteGroupList.aspx?PageSelected=SiteGroup");
        }
    }
}