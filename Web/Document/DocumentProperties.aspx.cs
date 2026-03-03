/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : DocumentProperties.aspx.cs
Type : User Interface 
Description : This class is used to display the Document Properties and Rename the document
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
using System.IO;

namespace Acceliant.Documents
{
    public partial class DocumentProperties : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromPage = string.Empty;
        string strValues = string.Empty;
        string strFolderName = string.Empty;
        string strDocName = string.Empty;
        int lintFolderID = 0;
        int lintDocId = 0;
        string strBasePath = string.Empty;
        string strFileName = string.Empty;
        string strSiteID = string.Empty;
        string strFolderId = string.Empty;
        string strDestinationDocName = string.Empty;
        string strDestinationFileName = string.Empty;
        string strSourceDocName = string.Empty;
        string strVersionNos = string.Empty;
        string strSourceFileName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
                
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
                    txtFileName.Text = strDocName;                    
                }
                strSourceDocName = "DOC" + strDocName;
                strSourceFileName = strDocName;
                Localization();
                GetDocProperties(strTrialName, lintDocId, strFromPage);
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
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                strFolderId = Convert.ToString(Request.QueryString["FolderId"]);
                lstrarrValues = strValues.Split('*');
                strDocName = lstrarrValues[1].ToString();
                if (lstrarrValues[2].ToString() != string.Empty)
                    lintFolderID = Convert.ToInt32(lstrarrValues[2].ToString());

                if (lstrarrValues[3].ToString() != string.Empty)
                    lintDocId = Convert.ToInt32(lstrarrValues[2].ToString());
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
                string[] strarrResourceId = new string[21];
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
                strarrResourceId[12] = "RES_LBL_CURRENTVERSION";
                strarrResourceId[13] = "RES_LBL_MODIFIEDBY";
                strarrResourceId[14] = "RES_LBL_VERSION1CREATEDON";
                strarrResourceId[15] = "RES_MSG_UNABLETOSAVETHECHANGES";
                strarrResourceId[16] = "RES_MSG_FILENAMEALREADYEXISTS";
                strarrResourceId[17] = "RES_MSG_CANNOTRENAMECHKEDOUTDOCS";
                strarrResourceId[18] = "RES_MSG_ERRORRENAMEDOC";
                strarrResourceId[19] = "RES_MSG_SRCFOLDERNOTEXIST";
                strarrResourceId[20] = "RES_MSG_UNABLETORENAMEDOC";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblProperties.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblName.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblLastModified.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdSaveChanges.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdSaveChanges.ToolTip = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblCurrentVersion.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblModifiedBy.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblVersion.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();

                ViewState["UNABLETOSAVETHECHANGES"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["FILENAMEALREADYEXISTS"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["CANNOTRENAMECHKEDOUTDOCS"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["ERRORRENAMEDOC"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["SRCFOLDERNOTEXIST"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["UNABLETORENAMEDOC"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
              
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
            bool lblnStatus = true;
            try
            {
                string[] lstrarrValues = new string[5];                
                lblnStatus = RenameDocument(strTrialName, strLoginID, strFromPage, txtFileName.Text.ToString(), Convert.ToInt32(lintDocId), Convert.ToString(strSiteID), Convert.ToInt32(strFolderId));                
            }
            catch (Exception ex)
            {
                lblnStatus = false;
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (lblnStatus == true)
                    Server.Transfer("MasterContent.aspx");
            }
        }

        #region RenameDocument
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : RenameDocument
        Description   : This Method is used to rename a document
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool RenameDocument(string pstrTrialName, string pstrLoginID, string pstrFrom, string pstrFolderName, int pintDocId, string pstrComment, int pintFolderId)
        {
            string mstrCheckoutStatus = string.Empty;
            string strDesc = string.Empty;
            int intDuplicateCount = 0;
            string lstrSQL = string.Empty;
            string lstrCheckOutstatus = string.Empty;
            string strTempDate = null;
            StringBuilder strSelect = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            IDataReader drdrVersionId;
            CTAdmin objCTAdmin = null;
            bool blnResult = true;
            try
            {
                strTempDate = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                dconDocument = objDBHelper.GetConnObject();
                objCTAdmin = new CTAdmin();

                strFileName = System.IO.Path.GetFileName(txtFileName.Text);
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + strTrialName + @"\StudyBinder";

                lstrSQL = "SELECT CHECKSTATE FROM DOCCHECKOUT WHERE DOCID = " + lintDocId;                
                mstrCheckoutStatus = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));
                
                if (mstrCheckoutStatus != "o")
                {
                    // To Check ISDuplicated()
                    lstrSQL = "SELECT COUNT(FILENAME) FROM DOCUMENTVERSION WHERE UPPER(FILENAME) = '" + txtFileName.Text.Trim().ToUpper() + "' AND FOLDERID = " + pintFolderId + " AND DELETED = 'N'";
                    intDuplicateCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
                    if (intDuplicateCount == 0)
                    {
                        strSelect.Length = 0;
                        strSelect.Append("SELECT D.DOCID,D.NAME,D.FILENAME,D.FOLDERID,D.VERSIONCOMMENTS,D.VERSION,");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {                            
                            strSelect.Append("TO_CHAR(D.DATEUPLOADED,'mm/dd/yyyy hh24:mi:ss'),");
                            strSelect.Append("D.UPLOADEDBY,D.DELETED,TO_CHAR(D.DATEDELETED,'mm/dd/yyyy hh24:mi:ss'),");
                            strSelect.Append("D.REVNO,C.CHECKSTATE FROM DOCUMENTVERSION D, DOCCHECKOUT C WHERE ");
                            strSelect.Append("D.DOCID=C.DOCID(+) AND D.FOLDERID = ");
                            strSelect.Append(pintFolderId);
                            strSelect.Append(" AND D.DELETED ='N' AND D.PARENTDOCID = ");
                            strSelect.Append(pintDocId);
                            strSelect.Append(" ORDER BY D.DOCID DESC");
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strSelect.Append("CONVERT(VARCHAR(23), D.DATEUPLOADED, 101) + ' ' + CONVERT(VARCHAR, D.DATEUPLOADED, 108),");
                            strSelect.Append("D.UPLOADEDBY,D.DELETED,CONVERT(VARCHAR(23), D.DATEDELETED, 101) + ' ' + CONVERT(VARCHAR, D.DATEDELETED, 108),");
                            strSelect.Append("D.REVNO,C.CHECKSTATE FROM DOCUMENTVERSION D LEFT OUTER JOIN DOCCHECKOUT C ON D.DOCID = C.DOCID WHERE ");
                            strSelect.Append("D.FOLDERID  = " + pintFolderId + " AND D.DELETED = 'N' AND D.PARENTDOCID  = " + pintDocId + "	ORDER BY D.DOCID DESC ");
                        }
                        
                        drdrVersionId = objDBHelper.ExecuteDataReader(strSelect.ToString(), dconDocument);
                        if (drdrVersionId.FieldCount > 0)
                        {
                            while (drdrVersionId.Read())
                            {
                                if (Convert.ToString(drdrVersionId["deleted"]).Trim() == "N")
                                    strVersionNos = strVersionNos + Convert.ToString(drdrVersionId["DOCID"]).Trim() + ",";
                            }
                            strVersionNos = strVersionNos.TrimEnd(',');
                        }
                        drdrVersionId.Close();
                        if (RenameFolders())
                        {
                            blnResult = true;
                        }
                        else
                        {
                            blnResult = false;
                        }
                    }
                    else
                    {
                        lblErrorMessage.Text = ViewState["FILENAMEALREADYEXISTS"].ToString();
                        blnResult = false;
                    }
                }
                else
                {
                    lblErrorMessage.Text = ViewState["CANNOTRENAMECHKEDOUTDOCS"].ToString();
                    blnResult = false;
                }
                
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                lblErrorMessage.Text = ViewState["ERRORRENAMEDOC"].ToString();
                blnResult = false;
                
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
                if (dconDocument != null)
                {
                    dconDocument = null;
                }
                if (strTempDate != null)
                {
                    strTempDate = null;
                }
                
           }
            return blnResult;
        }

        private bool RenameFolders()
        {
            bool blnRenameFolders = true;
            string strTempDate = null;
            string strDesc = string.Empty;
            string mstrTempDate = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string strSDocPath = string.Empty;
            string strMSDocPath = string.Empty;
            string strCurDate = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy");
            string strCurTime = System.DateTime.Now.ToUniversalTime().ToString("HH#mm#ss");
            string strDFold = string.Empty;
            string strDestinationFolderpath = string.Empty;
            string[] arrstrVersionNumber;
            string[] strSFold;
            string[] strMSFold;
            string[] strSourceFolderPath;
            string[] strSVersionPath;
            string[] strMSVersionPath;
            StringBuilder strSelect = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            
            string strSiteIdValue = string.Empty;
            if (strSiteID != "''")
                strSiteIdValue = "SITE" + strSiteID;
            else
                strSiteIdValue = "GlobalFolders";
            string strFolderValue = "FOLDER" + strFolderId;
            string strTempPath = string.Empty;
            strDestinationDocName = "DOC" + txtFileName.Text.Trim();
            strDestinationFileName = txtFileName.Text.Trim();
            strSourceDocName = System.IO.Path.GetFileNameWithoutExtension(strSourceDocName);
            strDocName = System.IO.Path.GetFileNameWithoutExtension(strDocName);
            strDestinationDocName = System.IO.Path.GetFileNameWithoutExtension(strDestinationDocName);
            try
            {
                strTempDate = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                dconDocument = objDBHelper.GetConnObject();

                if (strFromPage == "Global" || strFromPage == "GlobalFolder")
                {
                    strSDocPath = strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strSourceDocName;
                    strMSDocPath = strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strSourceDocName + "_REN_" + strCurDate + "," + strCurTime + "_" + strLoginID + "_" + strTrialName;
                }
                else
                {
                    strSDocPath = strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strSourceDocName;
                    strMSDocPath = strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strSourceDocName + "_REN_" + strCurDate + "," + strCurTime + "_" + strLoginID + "_" + strTrialName;
                }
                arrstrVersionNumber = strVersionNos.Split(',');
                strSFold = new string[arrstrVersionNumber.Length];
                strMSFold = new string[arrstrVersionNumber.Length];
                strSourceFolderPath = new string[arrstrVersionNumber.Length];
                strSVersionPath = new string[arrstrVersionNumber.Length];
                strMSVersionPath = new string[arrstrVersionNumber.Length];
                for (int j = 0; j < arrstrVersionNumber.Length; j++)
                {
                    if (strFromPage == "Global" || strFromPage == "GlobalFolder")
                    {
                        strSourceFolderPath[j] = strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strSourceDocName + "\\Version" + arrstrVersionNumber[j].ToString();
                        strSVersionPath[j] = strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strSourceDocName + "\\Version" + arrstrVersionNumber[j].ToString();
                        strMSVersionPath[j] = strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strSourceDocName + "\\Version" + arrstrVersionNumber[j].ToString() + "_REN_" + strCurDate + "," + strCurTime + "_" + strLoginID + "_" + strTrialName;
                    }
                    else
                    {
                        strSourceFolderPath[j] = strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strSourceDocName + "\\Version" + arrstrVersionNumber[j].ToString();
                        strSVersionPath[j] = strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strSourceDocName + "\\Version" + arrstrVersionNumber[j].ToString();
                        strMSVersionPath[j] = strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strSourceDocName + "\\Version" + arrstrVersionNumber[j].ToString() + "_REN_" + strCurDate + "," + strCurTime + "_" + strLoginID + "_" + strTrialName;
                    }

                    strSFold[j] = strSourceFolderPath[j] + "\\" + strSourceFileName;
                    strMSFold[j] = strMSVersionPath[j] + "\\" + strSourceFileName;
                }

                if (System.IO.Directory.Exists(strSDocPath) == false)
                {
                    lblErrorMessage.Text = ViewState["SRCFOLDERNOTEXIST"].ToString();
                    blnRenameFolders = false;
                    return false;
                }
                if (strFromPage == "Global" || strFromPage == "GlobalFolder")
                {
                    if (Directory.Exists(strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strDestinationDocName) == false)
                        Directory.CreateDirectory(strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strDestinationDocName);
                }
                else
                {
                    if (Directory.Exists(strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strDestinationDocName) == false)
                        Directory.CreateDirectory(strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strDestinationDocName);
                }

                for (int j = 0; j < arrstrVersionNumber.Length; j++)
                {
                    if (strFromPage == "Global" || strFromPage == "GlobalFolder")
                    {
                        strTempPath = strBasePath + "\\GlobalFolders\\" + strFolderValue + "\\" + strDestinationDocName + "\\Version" + arrstrVersionNumber[j].ToString();
                    }
                    else
                    {
                        strTempPath = strBasePath + "\\" + strSiteIdValue + "\\" + strFolderValue + "\\" + strDestinationDocName + "\\Version" + arrstrVersionNumber[j].ToString();
                        //if there is no directory with the version number
                    }
                    if (Directory.Exists(strTempPath) == false)
                        Directory.CreateDirectory(strTempPath);
                    strDestinationFolderpath = strTempPath;

                    strDFold = strDestinationFolderpath + "\\" + txtFileName.Text.Trim();

                    if (File.Exists(strSFold[j]) == false)
                    {
                        lblErrorMessage.Text = ViewState["SRCFOLDERNOTEXIST"].ToString();
                        blnRenameFolders = false;
                        return false;
                    }

                    if (File.Exists(strDFold) == false)
                    {
                        File.Copy(strSFold[j], strDFold);
                    }
                    else
                    {
                        lblErrorMessage.Text = ViewState["UNABLETORENAMEDOC"].ToString();
                        blnRenameFolders = false;
                        return false;
                    }
                    //Rename the old version folder with Trail, loginId and DateTime stamp
                    if (Directory.Exists(strMSFold[j]) == false)
                    {
                        Directory.Move(strSVersionPath[j], strMSVersionPath[j]);
                    }

                }
                
                if (blnRenameFolders == true)
                {
                    strSelect.Length = 0;
                    strSelect.Append("UPDATE DOCUMENTVERSION SET NAME = '");
                    strSelect.Append(System.IO.Path.GetFileNameWithoutExtension(txtFileName.Text.Trim()));
                    strSelect.Append("',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strSelect.Append("DATEDELETED = TO_DATE('");
                        strSelect.Append(strTempDate);
                        strSelect.Append("','mm/dd/yyyy hh24:mi:ss'),");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strSelect.Append("DATEDELETED = CONVERT(DATETIME,'");
                        strSelect.Append(strTempDate);
                        strSelect.Append("',101),");
                    }
                    strSelect.Append("FILENAME = '");
                    strSelect.Append(txtFileName.Text.Trim());
                    strSelect.Append("' WHERE PARENTDOCID=");
                    strSelect.Append(lintDocId);
                    strSelect.Append(" AND DELETED != 'Y'");
                    objDBHelper.ExecuteNonQuery(strSelect.ToString());
                    return blnRenameFolders;
                }
                else
                {
                    lblErrorMessage.Text = ViewState["UNABLETOSAVETHECHANGES"].ToString();
                    return false;
                }                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return false;
            }
            finally
            {
                
            }

        }
        #endregion

        #region GetDocProperties
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDocProperties
        Description   : This Method is used to get the Document properties
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetDocProperties(string pstrTrialName, int pintDocID, string pstrFromFolder)
        {
            DataTable dtblProperties = null;
            DBHelper objDBHelper = null;
            Document objDocument = null;
            string lstrQuery = string.Empty;

            try
            {
                dtblProperties = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                objDocument = new Document();
                dtblProperties = objDocument.GetDocProperties(pstrTrialName, Convert.ToString(pintDocID), strDocName);
                if (dtblProperties.Rows.Count > 0)
                {
                    lblDBCurrentVersion.Text = dtblProperties.Rows[0]["VERSION"].ToString();
                    lblDBModifiedBy.Text = dtblProperties.Rows[0]["UPLOADEDBY"].ToString();
                    lblCreatedOnDetails.Text = objDocument.GetLocalTimeZone(Convert.ToDateTime(dtblProperties.Rows[0]["DELETED"]), Session["TimeDiffGMT"].ToString()) + " (" + Session["USERTIMEZONE"].ToString() + ")";
                    lblDBLastModified.Text = objDocument.GetLocalTimeZone(Convert.ToDateTime(dtblProperties.Rows[0]["UPLOADED"]), Session["TimeDiffGMT"].ToString()) + " (" + Session["USERTIMEZONE"].ToString() + ")";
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