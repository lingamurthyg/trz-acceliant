/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : AddDocument.aspx.cs
Type : User Interface 
Description : This class is used to import a Document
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
using System.IO;

namespace Acceliant.Documents
{
    public partial class AddDocument : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromPage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strVersionID = string.Empty;
        string strVersionNumber = string.Empty;
        string strBasePath = string.Empty;
        string strDocName = string.Empty;
        string strFileName = string.Empty;
        string strDocumentName = string.Empty;
        string strFName = string.Empty;
        string strAttach = "N";
        int intFolderID = 0;
        int intSiteID = 0;
        string strValues = string.Empty;
        string strFolderLevel = string.Empty;
        string strFolderName = string.Empty;
      
      

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                ViewState["FolderID"] = "0";
                strFName = "FOLDER" + ViewState["FolderID"].ToString();
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strValues = Convert.ToString(Request.QueryString["Values"]);
                ViewState["SelectedSite"] = Convert.ToString(Request.QueryString["SelectedSite"]);
                ViewState["FNametoPass"] = Convert.ToString(Request.QueryString["FNametoPass"]);
                LoadPage();
                if (!IsPostBack)
                {
                    Localization();
                 
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            this.txtDescription.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.fuGlobalFile.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
        }

        #region LoadPage
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LoadPage
        Description   : This Method is used to Load the Page details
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
                lstrarrValues = strValues.Split('*');

                if (lstrarrValues[2].ToString() != string.Empty)
                    intFolderID = Convert.ToInt32(lstrarrValues[2].ToString());

                if (lstrarrValues[3].ToString() != string.Empty)
                    intSiteID = Convert.ToInt32(lstrarrValues[3].ToString());

                if (intFolderID == 0)
                    intFolderID = intSiteID;

                if (Convert.ToInt32(lstrarrValues[0]) == 1)
                    strFolderLevel = "1";
                else
                    strFolderLevel = Convert.ToString(lstrarrValues[0]);
              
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
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[14];
                strarrResourceId[0] = "RES_LBL_GLOBAL";
                strarrResourceId[1] = "RES_LBL_IMPORTDOCUMENT";
                strarrResourceId[2] = "RES_LBL_IMPORTDOCTO";
                strarrResourceId[3] = "RES_LBL_NAME";
                strarrResourceId[4] = "RES_BTN_IMPORT";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_LBL_DESCRIPTION";
                strarrResourceId[7] = "RES_MSG_UNABLETOUPLOADANEWGLOBALDOC";
                strarrResourceId[8] = "RES_MSG_PROVIDEDIFFNAMETOIMPORT";
                strarrResourceId[9] = "RES_MSG_SELECTORENTERAFILE";
                strarrResourceId[10] = "RES_MSG_ENTERDESCRIPTION";
                strarrResourceId[11] = "RES_MSG_DESCRIPTIONEXCEEDS150CHARS";
                strarrResourceId[12] = "RES_MSG_IMPORTFILENAMEEXCEED50CHARS";
                strarrResourceId[13] = "RES_MSG_NOTALLOWTOUPLOAD";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                hinhErrorMesgForFile.Value = dtblResources.Rows[9]["RESOURCEVALUE"].ToString()+"|"+dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                hinhErrorMesgForDesc.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[11]["RESOURCEVALUE"].ToString(); ;
                lblHeader.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                if(strFromPage == "Global")
                    lblImportDocument.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                else
                    lblImportDocument.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + strFolderName;

                lblName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdImport.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdImport.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["UploadError"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["NotAllowToUpload"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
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

        protected void cmdImport_Click(object sender, EventArgs e)
        {
            bool lblnStatus = false;
            string lstrType = string.Empty;
            try
            {
                if (intSiteID == 0)
                    lstrType = "G";
                else
                    lstrType = "S";

                lblnStatus = ImportDocument(strTrialName, lstrType, fuGlobalFile.FileName.ToString(), Convert.ToInt32(strFolderLevel), intSiteID, intFolderID);
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
            finally
            {
                if (lblnStatus)
                {
                    string lstrSiteID = Convert.ToString(ViewState["SelectedSite"]);
                    string lstrFolderNametoPass = Convert.ToString(ViewState["FNametoPass"]);
                    if (lstrSiteID == "0")
                    {
                        Server.Transfer("MasterContent.aspx?Module=Docs");
                    }
                    else
                    {
                        Server.Transfer("MasterContent.aspx?FromPage=Site&FromFolder=Site&FolderName=" + lstrFolderNametoPass + "&SiteID=" + lstrSiteID);
                    }
                }
            }
           
        }

        #region ImportDocument
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ImportDocument
        Description   : This Method is used to create a folder in global / site level
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool ImportDocument(string pstrTrialName, string pstrFromPage, string pstrFolderName, int pintHeight, int pintSiteID, int pintParentFolderID)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            bool lblnStatus = false;
            int lintQueryStatus = 0;
            StringBuilder lstrInstQuery = null;
            DBHelper objDBHelper = null;
            Document objDocument = null;
            string strSCDateTime = null;
            CTAdmin objCTAdmin = null;
            string lstrComments = string.Empty;
            int lintmintRevNo = 1;
            string mstrVersionNumber = "1.0";
            strVersionID = "";
            string lstrTempFolderID = "0";
            int lintCount = 0;
            string lstrFileName = System.IO.Path.GetFileNameWithoutExtension(fuGlobalFile.PostedFile.FileName);
            string lstrFileExtension = System.IO.Path.GetExtension(fuGlobalFile.PostedFile.FileName);
            string[] lstrarrRestrictFile = { ".EXE",".PIF",".APPLICATION",".GADGET",".MSI",".MSP",".COM",".SCR",".HTA",".CPL",".MSC",".JAR" };
            try
            {
                for (int i = 0; i < lstrarrRestrictFile.Length;i++ )
                {
                    if (lstrFileExtension.ToUpper() == lstrarrRestrictFile[i])
                    {
                        lblErrorMessage.Text = Convert.ToString(ViewState["NotAllowToUpload"]);
                        return lblnStatus;
                    }
                }
                strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                objDocument = new Document();
                objCTAdmin = new CTAdmin();
                strFileName = System.IO.Path.GetFileName(fuGlobalFile.PostedFile.FileName);
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + strTrialName + @"\StudyBinder";

                
                if (intSiteID == 0 && pintParentFolderID == 0)
                    lstrTempFolderID = "0";
                else
                    lstrTempFolderID = pintParentFolderID.ToString();

                lstrSQL = "SELECT COUNT(*) FROM DOCUMENTVERSION WHERE FOLDERID = " + lstrTempFolderID + " AND NAME = '" + lstrFileName.Trim() + "' AND DELETED ='N' ";
                lintCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
                if (lintCount > 0)
                {
                    lblErrorMessage.Text = ViewState["UploadError"].ToString();
                    lblErrorMessage.Visible = true;
                    return lblnStatus;
                }
                #region "getNextVerID"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT NEXT VALUE FOR DOCID_SEQ";

                strVersionNumber = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));

                #endregion "getNextVerID"
                lstrSQL = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT NVL(MAX(REVNO),0)+1 NEWREVNO FROM DOCUMENTVERSION WHERE PARENTDOCID='" + strVersionNumber + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT COALESCE(MAX(REVNO),0)+1 NEWREVNO FROM DOCUMENTVERSION WHERE PARENTDOCID='" + strVersionNumber + "'";

                lintmintRevNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));

                if (pintParentFolderID != 0)
                  strFName = "FOLDER" + pintParentFolderID;
                

                if (!UploadDocToDisk())
                {
                    lblErrorMessage.Text = ViewState["UploadError"].ToString();
                    lblErrorMessage.Visible = true;
                    return lblnStatus;
                }
                else
                {
                    #region "Insert into Document Table"
                    lstrInstQuery = new StringBuilder();
                    lstrInstQuery.Append("INSERT INTO DOCUMENTVERSION(DOCID,NAME,UPLOADEDBY,VERSION,VERSIONCOMMENTS,FILENAME,FOLDERID,DELETED,DATEUPLOADED,DATEDELETED,PARENTDOCID,REVNO) VALUES (");
                    lstrInstQuery.Append(strVersionNumber);
                    lstrInstQuery.Append(",'");
                    lstrInstQuery.Append(lstrFileName.Trim());
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(strLoginID);
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(mstrVersionNumber);
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(txtDescription.Text.Trim());
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(fuGlobalFile.FileName);
                    lstrInstQuery.Append("',");
                    if (intSiteID == 0 && pintParentFolderID == 0)
                        lstrInstQuery.Append("0");
                    else
                        lstrInstQuery.Append(pintParentFolderID);

                    lstrInstQuery.Append(",'N',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrInstQuery.Append("TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrInstQuery.Append("CONVERT(datetime,'" + strSCDateTime + "'),CONVERT(datetime,'" + strSCDateTime + "'),");

                    lstrInstQuery.Append(strVersionNumber);
                    lstrInstQuery.Append(",");
                    lstrInstQuery.Append(lintmintRevNo);
                    lstrInstQuery.Append(")");

                    lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString());
                    if (lintQueryStatus != -1)
                        lblnStatus = true;

                    #endregion "Insert into Document Table"
                    return lblnStatus;
                }
            }
            catch (Exception ex)
            {
                objDocument.DeleteDocFromDisk(strTrialName, intSiteID, intFolderID, strBasePath, strFName, strDocName, strVersionID, strVersionNumber, strFileName);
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
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
                if (strSCDateTime != null)
                {
                    strSCDateTime = null;
                }
            }
        }
    
        #endregion

        #region UploadDocToDisk
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UploadDocToDisk
        Description   : This Method is used to LUpload the document to Disk
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool UploadDocToDisk()
        {
            string lstrError = string.Empty;
            bool lblnStatus = true;
            Document objDocument = new Document();
            try
            {
                objDocument = new Document();
                strFileName = System.IO.Path.GetFileName(fuGlobalFile.PostedFile.FileName);
                strDocumentName = System.IO.Path.GetFileNameWithoutExtension(strFileName);
                strDocName = "Doc" + System.IO.Path.GetFileNameWithoutExtension(strFileName);
                lblnStatus = objDocument.WriteFileToDisk(strTrialName, intSiteID, intFolderID, strBasePath, strFName, strDocName, strAttach, strVersionID, strVersionNumber, strFileName, fuGlobalFile, "N", ref lstrError);
                //if (!lblnStatus)
                //{
                //    lblErrorMessage.Text = ViewState["Error"].ToString();
                //    lblErrorMessage.Visible = true;
                //}
                return lblnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return false;
            }
            finally
            {
                if (objDocument != null)
                {
                    objDocument = null;
                }

            }
        }
        #endregion

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            string lstrSiteID = Convert.ToString(ViewState["SelectedSite"]);
            string lstrFolderNametoPass = Convert.ToString(ViewState["FNametoPass"]);
            if (lstrSiteID == "0")
            {
                Server.Transfer("MasterContent.aspx?Module=Docs");
            }
            else
            {
                Server.Transfer("MasterContent.aspx?FromPage=Site&FromFolder=Site&FolderName=" + lstrFolderNametoPass + "&SiteID=" + lstrSiteID);
            }
        }
    }
}