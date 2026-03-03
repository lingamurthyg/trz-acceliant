/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : CreateFolder.aspx.cs
Type : User Interface 
Description : This class is used to create a folder
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 14-Feb-2013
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
    public partial class CreateFolder : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromPage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strValues = string.Empty;
        string strFolderName = string.Empty;
  

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strValues = Convert.ToString(Request.QueryString["Values"]);
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                if (!IsPostBack)
                {
                    Localization();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            this.txtFolderName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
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
                strarrResourceId[1] = "RES_LBL_CREATEFOLDER";
                strarrResourceId[2] = "RES_LBL_CREATEFOLDERIN";
                strarrResourceId[3] = "RES_LBL_NAME";
                strarrResourceId[4] = "RES_LBL_CREATE";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_MSG_PROVIDEDIGGFOLDERNAME";
                strarrResourceId[7] = "RES_MSG_ENTERTEXTFORFOLDERNAME";
                strarrResourceId[8] = "RES_MSG_FOLDERNAMECHARLENGTH";
                strarrResourceId[9] = "RES_MSG_SPECIALCHARINFOLDERNAME";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeader.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                if(strFromPage == "GlobalFolder")
                    lblCreateFolderIn.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                else
                    lblCreateFolderIn.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + strFolderName;

                lblName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCreate.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["Create"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["FOLDEREXISTMSG"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                hinhErrorMesg.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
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

                if (Convert.ToString(lstrarrValues[1]) == "GlobalFolder" || Convert.ToString(lstrarrValues[1]) == "Global" || Convert.ToString(lstrarrValues[1]) == string.Empty)
                    lblnStatus = CreateNewFolder(strTrialName, "G", txtFolderName.Text.ToString(), Convert.ToInt32(lstrarrValues[0]), "", lintFolderID);
                else
                    lblnStatus = CreateNewFolder(strTrialName, "S", txtFolderName.Text.ToString(), Convert.ToInt32(lstrarrValues[0]), Convert.ToString(lintSiteID), lintFolderID);

                if (lblnStatus == false)
                {
                    lblErrorMessage.Text = ViewState["FOLDEREXISTMSG"].ToString();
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
                    Server.Transfer("MasterContent.aspx");
            }
        }

        #region CreateNewFolder
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateNewFolder
        Description   : This Method is used to create a folder in global / site level
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool CreateNewFolder(string pstrTrialName, string pstrFromPage, string pstrFolderName, int pintHeight, string pstrSiteID, int pintParentFolderID)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            int lintCount = 0;
            bool lblnStatus = false;
            int lintFolderID = 0;
            int lintQueryStatus = 0;
            StringBuilder lstrInstQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            string lstrSCDateTime = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            Document objDocument = null;
            try
            {
                lstrSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();
                objDocument = new Document();

                if (pstrFromPage == "G")
                {
                    lstrQuery = "SELECT COUNT(*) FOLDERCOUNT FROM FOLDER WHERE LOWER(NAME) = LOWER('" + pstrFolderName + "') AND HEIGHT = " + pintHeight;
                    lstrQuery += " AND PARENTFOLDERID = "+ pintParentFolderID+"  AND SITEID IS NULL AND DELETED = 'N'";
                }
                else
                {
                    lstrQuery = "SELECT COUNT(*) FOLDERCOUNT FROM FOLDER WHERE LOWER(NAME) = LOWER('" + pstrFolderName + "') ";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery += "AND SITEID = ";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery += "AND STR(SITEID) = ";

                    lstrQuery += pstrSiteID;

                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
			             lstrQuery += " AND HEIGHT = ";
		            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery += " AND STR(HEIGHT) = ";

                    lstrQuery += pintHeight;

                    lstrQuery += " AND PARENTFOLDERID = "+pintParentFolderID+"  AND DELETED = 'N'";
                }
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));

                if (lintCount > 0)
                {
                    return lblnStatus;
                }

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT NEXT VALUE FOR DOCID_SEQ";

                lintFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));

                lstrInstQuery.Append("INSERT INTO FOLDER(FOLDERID,NAME,SITEID,CREATEDTIME,LASTMODIFIED,PARENTFOLDERID,HEIGHT,DELETED,CREATORNAME) VALUES('");

                lstrInstQuery.Append(lintFolderID);
                lstrInstQuery.Append("','");
                lstrInstQuery.Append(pstrFolderName);
                lstrInstQuery.Append("',");
                if (pstrFromPage != "G")
                    lstrInstQuery.Append(pstrSiteID + ",");
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrInstQuery.Append("'',");
                     else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrInstQuery.Append("null,");
                }
                                
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInstQuery.Append("to_date('" + lstrSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),to_date('" + lstrSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInstQuery.Append("convert(datetime,'" + lstrSCDateTime + "'),convert(datetime,'" + lstrSCDateTime + "'),");


                lstrInstQuery.Append(pintParentFolderID);
                lstrInstQuery.Append(",");
                lstrInstQuery.Append(pintHeight);
                lstrInstQuery.Append(",'N',");
                lstrInstQuery.Append("'"+ strLoginID +"')");

                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);
               
                if (lintQueryStatus != -1)
                    lblnStatus = objDocument.UpdateAuditLog(pstrTrialName, strLoginID, pstrFromPage, strFolderName, pintHeight, pstrSiteID, 0, lintFolderID, ViewState["Create"].ToString(), "", "f", dtrDocument);

                if (lblnStatus)
                    dtrDocument.Commit();

                return lblnStatus;

            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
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
                if (dconDocument != null)
                {
                    dconDocument = null;
                }
                if (dtrDocument != null)
                {
                    dtrDocument = null;
                }
            }
        }
        #endregion

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx");
        }
    }
}