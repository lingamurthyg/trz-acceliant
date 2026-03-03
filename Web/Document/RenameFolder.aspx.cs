/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : RenameFolder.aspx.cs
Type : User Interface 
Description : This class is used to display the Folder Properties and Rename the folder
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
    public partial class RenameFolder : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strFolderLevel = string.Empty;
        string strFromPage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strValues = string.Empty;
        string strFolderName = string.Empty;
        string strModifyProperty = string.Empty;
        string strOriginalName = string.Empty;
        string strFolderExist = string.Empty;
        int lintFolderID = 0;
        int lintSiteID = 0;
       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                LoadPage();
                if (!IsPostBack)
                {
                    txtFolderName.Text = strFolderName;
                }
                Localization();
                GetFolderProperties(strTrialName, lintFolderID, strFromPage);
               
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #region LoadPage
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LoadPage
        Description   : This Method is used to load the page details
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LoadPage()
        {
            try
            {
                string[] lstrarrValues = new string[5];
                strValues = Convert.ToString(Request.QueryString["Values"]);
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                string strType = Convert.ToString(Request.QueryString["Type"]);
                lstrarrValues = strValues.Split('*');

                if (lstrarrValues[2].ToString() != string.Empty)
                    lintFolderID = Convert.ToInt32(lstrarrValues[2].ToString());

                if (lstrarrValues[3].ToString() != string.Empty)
                    lintSiteID = Convert.ToInt32(lstrarrValues[3].ToString());

                if (lintFolderID == 0)
                    lintFolderID = lintSiteID;

                if (Convert.ToInt32(lstrarrValues[0]) == 1 && strType=="S" && lstrarrValues[1] != "SiteFolder")
                {
                    strFolderLevel = "1";
                    txtFolderName.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #endregion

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
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                string[] strarrResourceId = new string[12];
                strarrResourceId[0] = "RES_LBL_PROPERTIES";
                strarrResourceId[1] = "RES_BTN_SAVECHANGES";
                strarrResourceId[2] = "RES_LBL_CREATEDON";
                strarrResourceId[3] = "RES_LBL_LASTMODIFIED";
                strarrResourceId[4] = "RES_LBL_CANCEL";
                strarrResourceId[5] = "RES_LBL_NAME";
                strarrResourceId[6] = "RES_BTN_BACKUPPERCASE";
                strarrResourceId[7] = "RES_LBL_MODIFYPROP";
                strarrResourceId[8] = "RES_LBL_ORIGINALNAME";
                strarrResourceId[9] = "RES_LBL_CREATE";
                strarrResourceId[10] = "RES_LBL_DELETE";
                strarrResourceId[11] = "RES_MSG_THISFOLDERNAMEEXISTS";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblProperties.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblName.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblCreatedOn.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblLastModified.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdSaveChanges.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdSaveChanges.ToolTip = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdBack.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdBack.ToolTip = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                strModifyProperty = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                strOriginalName = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                strFolderExist = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
               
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

        protected void cmdSaveChanges_Click(object sender, EventArgs e)
        {
            bool lblnStatus = false;
            try
            {
                string[] lstrarrValues = new string[5];
                int lintFolderID = 0;
                int lintSiteID = 0;
      
                lstrarrValues = strValues.Split('*');

                if (lstrarrValues[2].ToString() != string.Empty)
                    lintFolderID = Convert.ToInt32(lstrarrValues[2].ToString());

                if (lstrarrValues[3].ToString() != string.Empty)
                    lintSiteID = Convert.ToInt32(lstrarrValues[3].ToString());

                if (lintFolderID == 0)
                    lintFolderID = lintSiteID;

                if (lstrarrValues[1].ToString() == "GlobalFolder")
                    lblnStatus = RenameFolders(strTrialName, strLoginID, "G", txtFolderName.Text.ToString(), Convert.ToInt32(lstrarrValues[0]), "", lintFolderID);
                else
                    lblnStatus = RenameFolders(strTrialName, strLoginID, "S", txtFolderName.Text.ToString(), Convert.ToInt32(lstrarrValues[0]), Convert.ToString(lintSiteID), lintFolderID);
     
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
            finally
            {
                if (lblnStatus == true)
                    Server.Transfer("MasterContent.aspx");
            }
        }

        #region CreateFolder
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : RenameFolder
        Description   : This Method is used to rename a folder in global / site level
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool RenameFolders(string pstrTrialName, string pstrLoginID, string pstrFromPage, string pstrFolderName, int pintHeight, string pstrSiteID, int pintParentFolderID)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            int lintCount = 0;
            bool lblnStatus = false;
            int lintQueryStatus = 0;
            StringBuilder lstrInstQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            string strSCDateTime = null;
            Document objDocument = null;
            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                objDocument = new Document();
                objDBHelper = new DBHelper(pstrTrialName);
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();

                lstrQuery = "SELECT COUNT(*) FOLDERCOUNT FROM FOLDER WHERE LOWER(NAME) = LOWER('" + txtFolderName.Text + "') AND SITEID IS NULL AND DELETED = 'N' ";
                lstrQuery += " AND PARENTFOLDERID IN (SELECT PARENTFOLDERID FROM FOLDER WHERE FOLDERID = "+pintParentFolderID+")";
                
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                if (lintCount > 0)
                {
                    lblErrorMessage.Text = strFolderExist;
                    return lblnStatus;
                }

                lstrInstQuery.Append(" UPDATE FOLDER SET");
                lstrInstQuery.Append(" NAME = '");
                lstrInstQuery.Append(txtFolderName.Text.ToString()+"',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInstQuery.Append("lastmodified = to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInstQuery.Append("lastmodified = convert(datetime,'" + strSCDateTime + "')");
                
                lstrInstQuery.Append(" where FolderID=");
                lstrInstQuery.Append(pintParentFolderID);
                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);

                if (lintQueryStatus != -1)
                  lblnStatus = objDocument.UpdateAuditLog(pstrTrialName, pstrLoginID, pstrFromPage, strFolderName, pintHeight, pstrSiteID,0, pintParentFolderID, strModifyProperty, strOriginalName,"f", dtrDocument);

                if(lblnStatus)
                    dtrDocument.Commit();

                return lblnStatus;

            }
            catch (Exception exLocalization)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, exLocalization);
                return lblnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconDocument != null)
                {
                    dconDocument = null;
                }
                if (dtrDocument != null)
                {
                    dtrDocument = null;
                }
                if (objDocument != null)
                {
                    objDocument = null;
                }
            }
        }
        #endregion

        #region GetFolderProperties
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFolderProperties
        Description   : This Method is used to get the folder properties
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetFolderProperties(string pstrTrialName, int pintFolderID, string pstrFromFolder)
        {
            DataTable dtblProperties = null;
            DBHelper objDBHelper = null;
            Document objDocument = null;
            string lstrQuery = string.Empty;
            string strTimeDiff = string.Empty;
            try
            {
                strTimeDiff = Session["TimeDiffGMT"].ToString();
                dtblProperties = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                objDocument = new Document();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = "SELECT TO_CHAR(CREATEDTIME,'mm/dd/yyyy hh24:mi:ss'),TO_CHAR(LASTMODIFIED,'mm/dd/yyyy hh24:mi:ss') FROM FOLDER WHERE FOLDERID = " + pintFolderID;
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + strTimeDiff + "*60),CREATEDTIME),106),' ','-') + ' ' ";
                    lstrQuery += " + CONVERT(varchar, DATEADD(mi,(" + strTimeDiff + "*60),CREATEDTIME),108) AS CREATEDTIME, ";
                    lstrQuery += " Replace(CONVERT(varchar, DATEADD(mi,(" + strTimeDiff + "*60),LASTMODIFIED),106),' ','-') + ' ' ";
                    lstrQuery += " + CONVERT(varchar, DATEADD(mi,(" + strTimeDiff + "*60),LASTMODIFIED),108) AS LASTMODIFIED FROM FOLDER WHERE FOLDERID = 0";
                }

                dtblProperties = objDBHelper.FillDataTable(lstrQuery);
                if (dtblProperties.Rows.Count > 0)
                {
                    lblCreatedOnDetails.Text = objDocument.GetLocalTimeZone(Convert.ToDateTime(dtblProperties.Rows[0][0]), Session["TimeDiffGMT"].ToString()) + " (" + Session["USERTIMEZONE"].ToString() + ")";
                    lblLastModifiedDetails.Text = objDocument.GetLocalTimeZone(Convert.ToDateTime(dtblProperties.Rows[0][1]), Session["TimeDiffGMT"].ToString()) + " (" + Session["USERTIMEZONE"].ToString() + ")";
                }
            }
            catch (Exception exProperties)
            {
                AccLogHandler.LogException(strTrialName, exProperties);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objDocument != null)
                {
                    objDocument = null;
                }
                if (dtblProperties != null)
                {
                    dtblProperties.Dispose();
                }
            }
        }
        #endregion
        
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx");
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx");
        }
   
    }
}