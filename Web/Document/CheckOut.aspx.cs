/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : CheckOut.aspx.cs
Type : User Interface 
Description : This class is used to check out a file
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
    public partial class CheckOut : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromPage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strDocName = string.Empty;
        string strFolderID = string.Empty;
        string strFromFolder = string.Empty;
        string strSiteID = string.Empty;
        string strCheckOut = string.Empty;
        string strDocVersion = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strDocName = Convert.ToString(Request.QueryString["DocName"]);
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderID = Convert.ToString(Request.QueryString["FolderID"]);
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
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
                string[] strarrResourceId = new string[11];
                strarrResourceId[0] = "RES_LBL_CHKOUTADOC";
                strarrResourceId[1] = "RES_LBL_DOUWISHTOCHKOUTDOC";
                strarrResourceId[2] = "RES_LBL_CLICKCONFIRMTODOWNLOADDOC_1";
                strarrResourceId[3] = "RES_LBL_CLICKCONFIRMTODOWNLOADDOC_2";
                strarrResourceId[4] = "RES_LBL_CLICKCONFIRMTODOWNLOADDOC_3";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_LBL_CLICKCANCELTONOTCHKOUT_1";
                strarrResourceId[7] = "RES_LBL_CLICKCANCELTONOTCHKOUT_3";
                strarrResourceId[8] = "RES_LBL_CLICKCONFIRMTODOWNLOADDOC_2";
                strarrResourceId[9] = "RES_LBL_CHECKOUT";
                strarrResourceId[10] =  "RES_LBL_VERSION";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblCheckOutDocumentName.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " " + strDocName;
                lblClick.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblConfirmCheckOut.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblConfirm.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblClickC.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblClickCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblCancelCont.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdConfirmCheckOut.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdConfirmCheckOut.ToolTip = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                strCheckOut = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                strDocVersion = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + Request.QueryString["DocVersion"].ToString();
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

        
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx?SiteID=0");
        }

        protected void cmdConfirmCheckOut_Click(object sender, EventArgs e)
        {
            DataTable dtblFileDetails = null;
            DBHelper objDBHelper = null;
            StringBuilder lstrInstQuery = new StringBuilder();
            Document objDocument = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            CTAdmin objCTAdmin = null;
            string lstrBasePath = string.Empty;
            string strSQL = string.Empty;
            string lstrValues = string.Empty;
            string lstrFileLoadPath = string.Empty;
            bool lblnStatus = false;
            string lstrFilePath = string.Empty;
            int lintQueryStatus = 0;
            string[] larrstrValues;
            lstrValues = Request.QueryString["Values"];
            larrstrValues = lstrValues.Split('*');
           
            try
            {
                string lstrSCDateTime = TimeZoneUtility.GetUTC();
                dtblFileDetails = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                objDocument = new Document();
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();
                objCTAdmin = new CTAdmin();
                lstrInstQuery.Append("INSERT INTO DOCCHECKOUT(DOCID,FOLDERID,UPLOADEDBY,DATEOUT,CHECKSTATE,FILENAME) VALUES ('");
                lstrInstQuery.Append(larrstrValues[2].ToString());
                lstrInstQuery.Append("','"+strFolderID+"',");
                lstrInstQuery.Append("'" + strLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrInstQuery.Append("to_date('" + lstrSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),'o',");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrInstQuery.Append("convert(datetime,'" + lstrSCDateTime + "'),'o',");

                lstrInstQuery.Append("'"+ larrstrValues[1].ToString()+"')");

                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);
                if (lintQueryStatus != -1)
                    lblnStatus = true;

                if (lblnStatus)
                {
                    lstrBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                    lstrBasePath = lstrBasePath + strTrialName + @"\StudyBinder\";
                    if (strFromFolder == "Global" || strFromFolder == "GlobalFolder")
                    {
                        lstrFilePath = @"GlobalFolders\";
                        strFromPage = "G";
                    }
                    else
                        lstrFilePath = @"site" + strSiteID + "\\";

                    lstrFileLoadPath = lstrBasePath + lstrFilePath + @"Folder" + strFolderID + "\\Doc"+ larrstrValues[4].ToString() +"\\Version" + larrstrValues[2].ToString() + "\\" + larrstrValues[1].ToString();

                    objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, "", 0, strSiteID, Convert.ToInt32(larrstrValues[2]), Convert.ToInt32(strFolderID), strCheckOut, strDocVersion, "d", dtrDocument);
                    dtrDocument.Commit();
                 }
                
            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                cmdConfirmCheckOut.Enabled = false;
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblFileDetails != null)
                {
                    dtblFileDetails.Dispose();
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
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
                
                if (lblnStatus)
                {
                    hinhFilePath.Value = Server.UrlEncode(lstrFileLoadPath);
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:DownloadFile();", true);
                }
            }
        }
    }
}