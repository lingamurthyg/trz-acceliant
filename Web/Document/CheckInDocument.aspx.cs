/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : CheckInDocument.aspx.cs
Type : User Interface 
Description : This class is used to check in a document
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
    public partial class CheckInDocument : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strFromPage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strVersionNumber = string.Empty;
        string strBasePath = string.Empty;
        string strDocName = string.Empty;
        string strFileName = string.Empty;
        string strDocumentName = string.Empty;
        string strFName = string.Empty;
        string strAttach = "N";
        string strUploadError = string.Empty;
        int intGLFolderID = 0;
        int intGLSiteID = 0;
        string strGLValues = string.Empty;
        public string strFolderLevel = string.Empty;
        public string strSelectVersion = string.Empty;
        string strFolderName = string.Empty;
        string strFolderID = string.Empty;
        string strFromFolder = string.Empty;
        string strSiteID = string.Empty;
        string strCurDocName = string.Empty;
        string strValues = string.Empty;
        string strVersionMesg = string.Empty;
        int intParentDocID = 0;
        string strDocParam = string.Empty;
      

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
                    Localization();
                    GetDocProperties(strDocParam);
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

            this.txtDescription.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            this.fuGlobalFile.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            radFirstVersion.Attributes.Add("onclick", "javascript:return Notification('" + strVersionMesg + "','" + radFirstVersion.Text + "','" + strCurDocName + "')");
            radSecondVersion.Attributes.Add("onclick", "javascript:return Notification('" + strVersionMesg + "','" + radSecondVersion.Text + "','" + strCurDocName + "')");
            lkbClickCancel.Attributes.Add("onclick", "javascript:return CancelCheckOut('" + Convert.ToString(ViewState["strConfirmMessage"]) + "')");
            cmdSelectUsers.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtNotification.ClientID + "','" + hinhSendToID.ClientID + "');");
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
                string[] larrstrValues;
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strFolderID = Convert.ToString(Request.QueryString["FolderID"]);
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strSiteID = Convert.ToString(Request.QueryString["SiteID"]);
                strCurDocName = Convert.ToString(Request.QueryString["DocName"]);
                strGLValues = Convert.ToString(Request.QueryString["FolderValues"]);

                lblDBFileName.Text = strCurDocName;

                strValues = Request.QueryString["Values"];
                larrstrValues = strValues.Split('*');
                intParentDocID = Convert.ToInt32(larrstrValues[2].ToString());

                string[] lstrarrValues = new string[5];
                lstrarrValues = strGLValues.Split('*');

                if (lstrarrValues[2].ToString() != string.Empty)
                {
                    intGLFolderID = Convert.ToInt32(lstrarrValues[2].ToString());
                    strDocParam = lstrarrValues[2].ToString();
                }

                if (lstrarrValues[3].ToString() != string.Empty)
                    intGLSiteID = Convert.ToInt32(lstrarrValues[3].ToString());

                if (intGLFolderID == 0)
                    intGLFolderID = intGLSiteID;

                if (Convert.ToInt32(lstrarrValues[0]) == 1)
                    strFolderLevel = "1";
                else
                    strFolderLevel = Convert.ToString(lstrarrValues[0]);
                strFName = "FOLDER" + intGLFolderID;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #endregion

        #region GetDocProperties
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetDocProperties
        Description   : This Method is used to get document properties
        Author        : R.SaravanaPerumal
        Arguments     : pstrParentFolderID
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetDocProperties(string pstrParentFolderID)
        {
            DataTable dtblFolder = null;
            decimal ldblVersion = 0.0M;
            string strResourceDesc = string.Empty;
            string strWhereCondition = string.Empty;
            string strRoleId = string.Empty;
            Document objDocument = null;
            try
            {
                dtblFolder = new DataTable();
                objDocument = new Document();
                dtblFolder = objDocument.GetDocProperties(strTrialName, pstrParentFolderID,lblDBFileName.Text.ToString());
                if (dtblFolder.Rows.Count > 0)
                {
                    lblDBVersion.Text = dtblFolder.Rows[0]["VERSION"].ToString();
                    lblModifiedDate.Text = objDocument.GetLocalTimeZone(Convert.ToDateTime(dtblFolder.Rows[0]["UPLOADED"]), Session["TimeDiffGMT"].ToString());
                    ldblVersion = Convert.ToDecimal(dtblFolder.Rows[0]["VERSION"]);
                    radFirstVersion.Text = Convert.ToString(ldblVersion + 0.1M);
                    string[] strarrVer = lblDBVersion.Text.Split('.');
                    radSecondVersion.Text = Convert.ToString(Convert.ToDecimal(strarrVer[0]) + 1.0M);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDocument != null)
                {
                    objDocument = null;
                }

                if (dtblFolder != null)
                {
                    dtblFolder.Dispose();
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
                string[] strarrResourceId = new string[25];
                strarrResourceId[0] = "RES_LBL_GLOBAL";
                strarrResourceId[1] = "RES_LBL_CHECKINDOC";
                strarrResourceId[2] = "RES_LBL_CHECKINTHEDOCTO";
                strarrResourceId[3] = "RES_LBL_NAME";
                strarrResourceId[4] = "RES_LBL_SELECTUSERSORSITES";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_LBL_DESCRIPTION";
                strarrResourceId[7] = "RES_MSG_UNABLETOUPLOADANEWGLOBALDOC";
                strarrResourceId[8] = "RES_MSG_PROVIDEDIFFNAMETOIMPORT";
                strarrResourceId[9] = "RES_MSG_SELECTORENTERAFILE";
                strarrResourceId[10] = "RES_MSG_ENTERDESCRIPTION";
                strarrResourceId[11] = "RES_MSG_DESCRIPTIONEXCEEDS150CHARS";
                strarrResourceId[12] = "RES_MSG_IMPORTFILENAMEEXCEED50CHARS";

                strarrResourceId[13] = "RES_LBL_VERSION";
                strarrResourceId[14] = "RES_LBL_CLICKTOCANCELCHKOUT";
                strarrResourceId[15] = "RES_LBL_CHECKINASVERSION";
                strarrResourceId[16] = "RES_LBL_SENDNOTIFICATIONTOOPTONAL";
                strarrResourceId[17] = "RES_LBL_NOTIFICATIONTEXT";
                strarrResourceId[18] = "RES_LBL_MODIFIED";
                strarrResourceId[19] = "RES_MSG_DOCCHECKEDINVERSION";
                strarrResourceId[20] = "RES_LBL_CHECKIN";
                strarrResourceId[21] = "RES_MSG_CANCELCHKOUTSTATUSCONFIRMATION";
                strarrResourceId[22] = "RES_LBL_CANCELCHECKOUT";
                strarrResourceId[23] = "RES_MSG_BEFORECHECKINGINDOC";
                strarrResourceId[24] = "RES_LBL_DOCUMENTCHECKEDIN";

                dtblResources = new DataTable();
                objGlobalization = new GlobalizationManager();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                hinhErrorMesgForFile.Value = dtblResources.Rows[9]["RESOURCEVALUE"].ToString()+"|"+dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                hinhErrorMesgForDesc.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[11]["RESOURCEVALUE"].ToString(); ;
                strVersionMesg = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                strSelectVersion = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                lblFileName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblVersion.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblModified.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                lblFileName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblCheckInAsVersion.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                lblSendNotification.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                lblNotification.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();

                lblFileName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();

                cmdSelectUsers.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdSelectUsers.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lkbClickCancel.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                hinhCheckIn.Value = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["strConfirmMessage"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["CancelCheckOut"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["DocumentCheckedIn"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                lblHeader.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                if(strFromPage == "Global")
                    lblCheckInDocumentTo.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                else
                    lblCheckInDocumentTo.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " " + strFolderName;

                lblName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCheckIndocument.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCheckIndocument.ToolTip = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["Error"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                strUploadError = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                            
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

        protected void cmdCheckIndocument_Click(object sender, EventArgs e)
        {
            bool lblnStatus = false;
            string lstrType = string.Empty;
            try
            {
                if (radFirstVersion.Checked == false && radSecondVersion.Checked == false)
                {
                    lblErrorMessage.Text = strSelectVersion;
                    lblErrorMessage.Visible = true;
                    return;
                }
                else
                    lblErrorMessage.Visible = false;


                if (intGLSiteID == 0 || intGLSiteID == intGLFolderID)
                    lstrType = "G";
                else
                    lstrType = "S";

                lblnStatus = CheckInCurrentDocument(strTrialName, lstrType, fuGlobalFile.FileName.ToString(), Convert.ToInt32(strFolderLevel), intGLSiteID, intGLFolderID, intParentDocID);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (lblnStatus)
                    Server.Transfer("MasterContent.aspx?SiteID=0");
            }
        }

        #region ImportDocument
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CheckInCurrentDocument
        Description   : This Method is used to check in a document
        Author        : R.SaravanaPerumal
        Arguments     : 
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool CheckInCurrentDocument(string pstrTrialName, string pstrFromPage, string pstrFolderName, int pintHeight, int pintSiteID, int pintParentFolderID, int pintParentDocID)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            bool lblnStatus = false;
            int lintQueryStatus = 0;
            StringBuilder lstrInstQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            Document objDocument = null;
            string strSCDateTime = null;
            Mail objMail = null;
            CTAdmin objCTAdmin = null;
            string mstrComments = string.Empty;
            int intRevNo = 0;
            string strVersionMNumber = string.Empty;
            
            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();
                objDocument = new Document();
                objMail = new Mail();
                objCTAdmin = new CTAdmin();
                strFileName = System.IO.Path.GetFileName(fuGlobalFile.PostedFile.FileName);
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strBasePath = strBasePath + strTrialName + @"\StudyBinder";
                #region "getNextVerID"
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT DOCID_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT NEXT VALUE FOR DOCID_SEQ";
                strVersionNumber = Convert.ToString(objDBHelper.ExecuteScalar(lstrSQL));

                #endregion "getNextVerID"
                lstrSQL = "";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSQL = "SELECT NVL(MAX(REVNO),0)+1 NEWREVNO FROM DOCUMENTVERSION WHERE PARENTDOCID='" + pintParentDocID + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSQL = "SELECT ISNULL(MAX(REVNO),0)+1 NEWREVNO FROM DOCUMENTVERSION WHERE PARENTDOCID='" + pintParentDocID + "'";


                intRevNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));

                if (radFirstVersion.Checked == true)
                    strVersionMNumber = radFirstVersion.Text;
                else if(radSecondVersion.Checked == true)
                    strVersionMNumber = radSecondVersion.Text;

                if (!UploadDocToDisk())
                {
                    lblErrorMessage.Text = ViewState["Error"].ToString();
                    lblErrorMessage.Visible = true;
                    return lblnStatus;
                }
                else
                {
                    #region "Insert into Document Table"
                    lstrInstQuery.Length = 0;
                    lstrInstQuery.Append("INSERT INTO DOCUMENTVERSION(DOCID,NAME,UPLOADEDBY,VERSION,VERSIONCOMMENTS,FILENAME,FOLDERID,DELETED,DATEUPLOADED,DATEDELETED,PARENTDOCID,REVNO) VALUES (");
                    lstrInstQuery.Append(strVersionNumber);
                    lstrInstQuery.Append(",'");
                    lstrInstQuery.Append(System.IO.Path.GetFileNameWithoutExtension(fuGlobalFile.PostedFile.FileName));
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(strLoginID);
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(strVersionMNumber);
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(txtDescription.Text.Trim());
                    lstrInstQuery.Append("','");
                    lstrInstQuery.Append(fuGlobalFile.FileName);
                    lstrInstQuery.Append("',");
                    if(intGLSiteID == 0)
                        lstrInstQuery.Append("0");
                    else
                        lstrInstQuery.Append(pintParentFolderID);

                    lstrInstQuery.Append(",'N',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrInstQuery.Append("TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),to_date('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrInstQuery.Append("CONVERT(datetime,'" + strSCDateTime + "'),convert(datetime,'" + strSCDateTime + "'),");

                    lstrInstQuery.Append(pintParentDocID);
                    lstrInstQuery.Append(",");
                    lstrInstQuery.Append(intRevNo);
                    lstrInstQuery.Append(")");

                    lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);
                    if (lintQueryStatus != -1)
                    {
                        lstrSQL = "DELETE FROM DOCCHECKOUT WHERE DOCID = " + pintParentDocID;
                        objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);
                        objDocument.UpdateAuditLog(strTrialName, strLoginID, pstrFromPage, "", 0, strSiteID, Convert.ToInt32(strVersionNumber), Convert.ToInt32(strFolderID), hinhCheckIn.Value, lblVersion.Text + " " + strVersionMNumber, "d", dtrDocument);
                       // objMail.SendMailFromCTForms("", strTrialName, strLoginID, txtNotification.Text, ViewState["DocumentCheckedIn"].ToString(), txtNotificationText.Text.ToString(), strSCDateTime);
                        dtrDocument.Commit();
                        lblnStatus = true;
                    }

                    #endregion "Insert into Document Table"

                    return lblnStatus;
                }
            }
            catch (Exception ex)
            {
                objDocument.DeleteDocFromDisk(strTrialName, intGLSiteID, intGLFolderID, strBasePath, strFileName, strDocName, "", strVersionNumber, strFileName);
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objMail != null)
                {
                    objMail = null;
                }
                if (objDocument != null)
                {
                    objDocument = null;
                }
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }
        }
    
        #endregion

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
                lblnStatus = objDocument.WriteFileToDisk(strTrialName, intGLSiteID, intGLFolderID, strBasePath, strFName, strDocName, strAttach, "", strVersionNumber, strFileName, fuGlobalFile, "C", ref lstrError);
                if (!lblnStatus)
                {
                    lblErrorMessage.Text = ViewState["Error"].ToString();
                    lblErrorMessage.Visible = true;
                }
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

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx?SiteID=0");
        }

        protected void lkbClickCancel_Click(object sender, EventArgs e)
        {
            string lstrSQL = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            Document objDocument = null;
            bool lblnStatus = false;
            try
            {
                objDocument = new Document();
                objDBHelper = new DBHelper(strTrialName);
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();

                if (intGLSiteID == 0)
                    strFromPage = "G";
                else
                    strFromPage = "S";

                lstrSQL = "DELETE FROM DOCCHECKOUT WHERE DOCID = " + intParentDocID;
                objDBHelper.ExecuteNonQuery(lstrSQL, dtrDocument);

                lblnStatus = objDocument.UpdateAuditLog(strTrialName, strLoginID, strFromPage, "", 0, strSiteID, Convert.ToInt32(intParentDocID), Convert.ToInt32(strFolderID), ViewState["CancelCheckOut"].ToString(), lblVersion.Text + " " + lblDBVersion.Text, "d", dtrDocument);
                if (lblnStatus)
                    dtrDocument.Commit();
                
            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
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
                if (lblnStatus)
                {
                    Server.Transfer("MasterContent.aspx?SiteID=0");
                }
            }
        }
   }
}