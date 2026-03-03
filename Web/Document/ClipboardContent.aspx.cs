/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : ClipboardContent.aspx.cs
Type : User Interface 
Description : This class is used to display the clipboard content
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Feb-2013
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

namespace Acceliant.Documents
{
    public partial class ClipboardContent : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strGlobal = string.Empty;
        string strFromFolder = string.Empty;
        string strSiteID = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strFolderID = string.Empty;
       
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                if (strFromFolder == "Global" | strFromFolder == "GlobalFolder")
                    strFolderID = "0";
                Localization();
                ClippboardInfo(strTrialName, strLoginID);
                           
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
       }

        #region ClippboardInfo

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ClippboardInfo
        Description   : This Method is used to get the Clippboard information
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ClippboardInfo(string strTrialName, string strLoginId)
        {
            string lstrSQL = string.Empty;
            string lstrTempTableTask = string.Empty;
            string lstrQuery = string.Empty;
            string lstOuterDoc = string.Empty;
            string lstrOuterFolder = string.Empty;
            bool lblnDoc = false;
            bool lblnFolder = false;

            DataTable dtblCopyList = null;
            DataTable dtblDocList = null;
            DataTable dtblFolderList = null;
            DBHelper objDBHelper = null;
            try
            {
                dtblCopyList = new DataTable();
                dtblDocList = new DataTable();
                dtblFolderList = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                lstrSQL = "SELECT DOCID,SITEID,FOLDERID FROM CLIPPBOARD WHERE SESSIONID = '"+ Session["SESSIONID"].ToString() + "'";             
                dtblCopyList = objDBHelper.FillDataTable(lstrSQL);
                if (dtblCopyList.Rows.Count > 0)
                {
                    foreach (DataRow dRow in dtblCopyList.Rows)
                    {
                        if (dRow["DOCID"].ToString() != string.Empty)
                        {
                            lstOuterDoc += "D.DOCID = " + dRow["DOCID"].ToString() +" or " ;
                            lblnDoc = true;
                        }
                        else
                        {
                            lstrOuterFolder += "FOLDERID =" + dRow["FOLDERID"].ToString()+ " or " ;
                            lblnFolder = true;
                        }

                    }
                    lstrOuterFolder += "FOLDERID = -1";
                    lstOuterDoc += "DOCID = -1";
                }
                if (lblnDoc)
                {
                    for (int i = 0; i < dtblCopyList.Rows.Count; i++)
                    {
                        if (dtblCopyList.Rows[i]["FOLDERID"].ToString() == "0" || dtblCopyList.Rows[i]["FOLDERID"].ToString() == "")
                        {
                            lstrQuery = "SELECT F.NAME, D.FILENAME,VERSION FROM FOLDER F, DOCUMENTVERSION D WHERE F.FOLDERID = D.FOLDERID AND (" + lstOuterDoc + ")";

                        }
                        else
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                lstrQuery = "SELECT F.NAME, D.FILENAME, VERSION,D.UPLOADEDBY,TO_CHAR(D.DATEDELETED,'MM/DD/YYYY HH24:MI:SS'), ";
                                lstrQuery += "S.SITENAME FROM FOLDER F, DOCUMENTVERSION D, SITE S  WHERE S.SITEID = F.SITEID AND F.FOLDERID = D.FOLDERID AND (" + lstOuterDoc + ")";
                            }
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            {
                                lstrQuery = "SELECT F.NAME, D.FILENAME, VERSION,D.UPLOADEDBY, CONVERT(VARCHAR,D.DATEDELETED,110)+' '+CONVERT(VARCHAR,D.DATEDELETED,108),";
                                lstrQuery += " S.SITENAME FROM FOLDER F, DOCUMENTVERSION D, SITE S  WHERE S.SITEID = F.SITEID AND F.FOLDERID = D.FOLDERID AND (" + lstOuterDoc + ")";
                            }
                        }
                    }
                    dtblDocList = objDBHelper.FillDataTable(lstrQuery);
                }
                if (lblnFolder)
                {
                    lstrQuery = "SELECT FOLDERID, NAME, CREATORNAME, CREATEDTIME FROM FOLDER WHERE  DELETED ='N' AND " + lstrOuterFolder + "  Order by name";
                    dtblFolderList = objDBHelper.FillDataTable(lstrQuery);
                }
                if (dtblFolderList.Rows.Count > 0)
                {
                    dbgClippboardContent.DataSource = dtblFolderList;
                    dbgClippboardContent.DataBind();
                }
                if (dtblDocList.Rows.Count > 0)
                {
                    dbgFileContent.DataSource = dtblDocList;
                    dbgFileContent.DataBind();
                }
            }
            catch (Exception ex)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblCopyList != null)
                {
                    dtblCopyList.Dispose();
                }
                if (dtblDocList != null)
                {
                    dtblDocList.Dispose();
                }
                if (dtblFolderList != null)
                {
                    dtblFolderList.Dispose();
                }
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
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[7];
                strarrResourceId[0] = "RES_LBL_CLIPBOARD";
                strarrResourceId[1] = "RES_LBL_CLEARCONTENT";
                strarrResourceId[2] = "RES_BTN_BACKUPPERCASE";
                strarrResourceId[3] =  "RES_LBL_GLOBAL";
                strarrResourceId[4] = "RES_LBL_NAME";
                strarrResourceId[5] = "RES_LBL_VER";
                strarrResourceId[6] = "RES_LBL_LOCATION";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblClippboard.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdBack.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdBack.ToolTip = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdClearContent.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdClearContent.ToolTip = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                strGlobal = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["FOLDERNAME"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgClippboardContent.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["FOLDERVER"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dbgClippboardContent.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["FOLDERLOCATION"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                dbgClippboardContent.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["FILENAME"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgFileContent.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["FILEVER"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dbgFileContent.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["FILELOCATION"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                dbgFileContent.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                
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

        #region GetFolderPath

        private string GetFolderPath(int intFolderID)
        {
            DBHelper objDBHelper = null;
            DataTable dtblFolderPath = null;
            int lintPreviousFolderID = 0;
            int lintCurrentFolderID = Convert.ToInt32(intFolderID);
            string lstrQuery = string.Empty;
            string lstrFolderIds = string.Empty;
            string strFolderPath = string.Empty;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dtblFolderPath = new DataTable();
                lstrFolderIds = strFolderID;
                while (lintCurrentFolderID != lintPreviousFolderID)
                {
                    lstrQuery = "SELECT PARENTFOLDERID FROM FOLDER WHERE FOLDERID = " + lintCurrentFolderID;
                    lintPreviousFolderID = lintCurrentFolderID;
                    lintCurrentFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                    lstrFolderIds = lintCurrentFolderID.ToString() + "," + lstrFolderIds;
                }

                lstrFolderIds = lstrFolderIds.ToString().Trim().TrimEnd(',');
                if (strSiteID == null || strSiteID == "")
                    lstrQuery = "select name, folderid from folder where siteid is null and folderId in (" + lstrFolderIds + ")";
                else
                    lstrQuery = "select name, folderid from folder where siteid = " + strSiteID + " and folderId in (" + lstrFolderIds + ")";
                dtblFolderPath = objDBHelper.FillDataTable(lstrQuery);

                int lintPathLoop = 0;
                for (lintPathLoop = 0; lintPathLoop < dtblFolderPath.Rows.Count; lintPathLoop++)
                {
                    strFolderPath = strFolderPath + Convert.ToString(dtblFolderPath.Rows[lintPathLoop]["name"]) + " : ";
                }

                return strFolderPath;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblFolderPath != null)
                {
                    dtblFolderPath.Dispose();
                }
            }
        }
        #endregion

        protected void dbgClippboardContent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderName = (Label)e.Row.Cells[0].FindControl("lblHeaderName");
                    Label lblHeaderVersion = (Label)e.Row.Cells[1].FindControl("lblHeaderVersion");
                    Label lblHeaderLocation = (Label)e.Row.Cells[2].FindControl("lblHeaderLocation");

                    lblHeaderName.Text = ViewState["FOLDERNAME"].ToString();
                    lblHeaderVersion.Text = ViewState["FOLDERVER"].ToString();
                    lblHeaderLocation.Text = ViewState["FOLDERLOCATION"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblName = (Label)e.Row.Cells[0].FindControl("lblName");
                    Label lblVersion = (Label)e.Row.Cells[1].FindControl("lblVersion");
                    Label lblLocation = (Label)e.Row.Cells[2].FindControl("lblLocation");
                    Image imgImageType = (Image)e.Row.Cells[0].FindControl("imgImageType");
                    HiddenField hinhFolderId = (HiddenField)e.Row.Cells[0].FindControl("hinhFolderId");

                    lblName.Text =  Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NAME"));
                    hinhFolderId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FOLDERID"));
                    imgImageType.ImageUrl = "../Images/icon_folder.png";

                    if (Convert.ToInt32(hinhFolderId.Value) == 0)
                    {
                        lblLocation.Text = strGlobal + ":";
                        lblVersion.Text = "---";
                    }
                    else
                        lblLocation.Text = GetFolderPath(Convert.ToInt32(hinhFolderId.Value));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx");
        }

        protected void cmdClearContent_Click(object sender, EventArgs e)
        {

            if (FreeClipboard())
                Server.Transfer("MasterContent.aspx");
        }

        #region FreeClipboard

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FreeClipboard
        Description   : This Method is used to Free the clipboard information
        Author        : R.SaravanaPerumal
        Arguments     : strTrialName
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool FreeClipboard()
        {
            string lstrSQL = string.Empty;
            int lintStatus = 0;
            bool lblnStatus = false;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                lstrSQL = "DELETE FROM CLIPPBOARD WHERE SESSIONID = '" + Session["SESSIONID"].ToString() + "'";
                lintStatus = objDBHelper.ExecuteNonQuery(lstrSQL);
                if (lintStatus != -1)
                    lblnStatus = true;

                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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

        protected void dbgFileContent_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblDocHeaderName = (Label)e.Row.Cells[0].FindControl("lblDocHeaderName");
                    Label lblDocHeaderVersion = (Label)e.Row.Cells[1].FindControl("lblDocHeaderVersion");
                    Label lblDocHeaderLocation = (Label)e.Row.Cells[2].FindControl("lblDocHeaderLocation");

                    lblDocHeaderName.Text = ViewState["FILENAME"].ToString();
                    lblDocHeaderVersion.Text = ViewState["FILEVER"].ToString();
                    lblDocHeaderLocation.Text = ViewState["FILELOCATION"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblDocName = (Label)e.Row.Cells[0].FindControl("lblDocName");
                    Label lblDocVersion = (Label)e.Row.Cells[1].FindControl("lblDocVersion");
                    Label lblDocLocation = (Label)e.Row.Cells[2].FindControl("lblDocLocation");
                    Image imgImage = (Image)e.Row.Cells[0].FindControl("imgImage");
                    HiddenField hinhDocId = (HiddenField)e.Row.Cells[0].FindControl("hinhDocId");

                    lblDocName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FILENAME"));
                    lblDocLocation.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NAME"));
                    lblDocVersion.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSION"));
                    imgImage.ImageUrl = "../Images/documentIcon.png";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
 
    }
}