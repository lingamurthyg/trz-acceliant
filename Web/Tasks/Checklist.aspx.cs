/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Folder
File Name : Folder.aspx.cs
Type : User Interface 
Description : This class is used to add/update Folder
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 05-Nov-2012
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

namespace Acceliant.Tasks
{
    public partial class Checklist : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        char chrMode = 'N';
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intFolderId = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)
            {
                Localization();
                UpdateControls();
            }
            //this.txtCreateFolderName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            //this.txtFolderReName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            cmdAdd.Attributes.Add("onclick", "javascript:return ClientValidationCreateFolder()");
            cmdReName.Attributes.Add("onclick", "javascript:return ClientValidationReNameFolder()");
            cmdDelete.Attributes.Add("onclick", "javascript:return ClientValidationDeleteFolder()");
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
                if (ViewState["Mode"] != null)
                    chrMode = Convert.ToChar(ViewState["Mode"]);
                if (Request.QueryString["GroupId"] != null)
                    ViewState["GroupId"] = Request.QueryString["GroupId"].ToString();
                if (ViewState["GroupId"] != null)
                    intFolderId = Convert.ToInt32(ViewState["GroupId"]);
                imgCreateAlert.ImageUrl = "~/Images/Alert.png";
                imgCreateAlert.Attributes.Add("style", "Visibility:hidden");
                imgReNameAlert.ImageUrl = "~/Images/Alert.png";
                imgReNameAlert.Attributes.Add("style", "Visibility:hidden");
                imgDeleteAlert.ImageUrl = "~/Images/Alert.png";
                imgDeleteAlert.Attributes.Add("style", "Visibility:hidden");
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
                string[] strarrResourceId = new string[30];
                strarrResourceId[0] = "RES_LBL_FOLDER";
                strarrResourceId[1] = "RES_MSG_FOLDERNAMECHARLENGTH";
                strarrResourceId[2] = "RES_MSG_ALPHANUMERICFOLDERNAME";
                strarrResourceId[3] = "RES_MSG_ENTERFOLDERNAME";
                strarrResourceId[4] = "RES_MSG_NOFOLDEREXISTS";
                strarrResourceId[5] = "RES_MSG_FOLDERNAMECANNOTBEEMPTY";
                strarrResourceId[6] = "RES_MSG_NOSPECCHARFOLDERNAME";
                strarrResourceId[7] = "RES_MSG_FOLDERNAMEEXISTS";
                strarrResourceId[8] = "RES_LBL_MANAGEPERSONALFOLDERS";
                strarrResourceId[9] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[10] = "RES_LBL_CREATEPERSONALFOLDER";
                strarrResourceId[11] = "RES_LBL_ENTERANAME";
                strarrResourceId[12] = "RES_LBL_CREATE";
                strarrResourceId[13] = "RES_LBL_CREATEPERSONALTASKFOLDER";
                strarrResourceId[14] = "RES_LBL_RENAMETASKFOLDER";
                strarrResourceId[15] = "RES_LBL_CHOOSEFOLDER";
                strarrResourceId[16] = "RES_LBL_ENTERANEWNAME";
                strarrResourceId[17] = "RES_BTN_RENAME";
                strarrResourceId[18] = "RES_LBL_CHANGESTHENAMEOFSELECTEDFOLDER";
                strarrResourceId[19] = "RES_LBL_DELETETASKFOLDER";
                strarrResourceId[20] = "RES_BTN_DELETE";
                strarrResourceId[21] = "RES_LBL_DELETETHESELECTEDFOLDER";
                strarrResourceId[22] = "RES_MSG_WANTTODELETEFOLDER";
                strarrResourceId[23] = "RES_MSG_PLZENTERFOLDERNAME";
                strarrResourceId[24] = "RES_MSG_THISFOLDERNAMEEXISTS";
                strarrResourceId[25] = "RES_MSG_PLZENTERNEWFOLDERNAME";
                strarrResourceId[26] = "RES_MSG_MOVEORDELETEFOLDERMESSAGE";
                strarrResourceId[27] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[28] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[29] = "RES_LBL_MANAGEPERSONALFOLDERSFORTASKS";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                hinhCreateFolderErrMsg.Value = dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                hinhReNameFolderErrMsg.Value = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                hinhDeleteFolderErrMsg.Value = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                lblMsgMandatory.Text = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                //vsumFolder.HeaderText = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                //vsumRenameFolder.HeaderText = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                //vsumDeleteFolder.HeaderText = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                this.Page.Title = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                cmdAdd.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdReName.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                lblFolderHeading.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                lblCreateFolder.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblReNameFolder.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                lblDeleteFolder.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                lblCreateFolderName.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblEditFolder.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                lblReNameFolderName.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                lblDelete.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["DeleteConfirmation"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["ThisFolderNameExists"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["MoveMessage"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["NoFolderExists"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SaveFolderInfo
        Description : This Method is used to Save new folder
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SaveFolderInfo()
        {
            string strQuery = string.Empty;
            int intFolderID = 0;
            int intExeucteResult = 0;
            string strUTCDateTime = string.Empty;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery = "SELECT count(*) from CHECKLISTMASTER WHERE LOGINID = '" + strLoginID + "' AND CHECKLISTNAME = '" + txtCreateFolderName.Text.Trim() + "' AND ISDELETED='0'";
                if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) != 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["ThisFolderNameExists"]);
                    return;
                }
                strQuery = "SELECT ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = strQuery + " NVL(MAX(CHECKLISTID),2)+1 ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = strQuery + " ISNULL(MAX(CHECKLISTID),2)+1 ";
                strQuery = strQuery + " FROM CHECKLISTMASTER WHERE LOGINID = '" + strLoginID + "'";
                intFolderID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                strQuery = "INSERT INTO CHECKLISTMASTER (LOGINID,CHECKLISTID,CHECKLISTNAME,DATECREATED,ISDELETED) VALUES('" + strLoginID + "', '" + intFolderID + "', '" + txtCreateFolderName.Text.Trim() + "', ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = strQuery + " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = strQuery + "convert(datetime,'" + strUTCDateTime + "') ";
                strQuery = strQuery + ", '0')";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblMessage.Visible = false;
                UpdateControls();
            }
            catch (Exception ExSaveFolderInfo)
            {
                AccLogHandler.LogException(strTrialName, ExSaveFolderInfo);
            }
            finally
            {
            }
            Server.Transfer("~/Tasks/Checklist.aspx?PageSelected=Tasks");

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ReNameFolderInfo
        Description : This Method is used to rename the selected folder
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ReNameFolderInfo()
        {
            string strQuery = string.Empty;
            int intExeucteResult = 0;
            string strUTCDateTime = string.Empty;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery = "SELECT count(*) from CHECKLISTMASTER WHERE LOGINID = '" + strLoginID + "' AND CHECKLISTNAME = '" + txtFolderReName.Text.Trim() + "' AND ISDELETED='0'";
                if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) != 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["ThisFolderNameExists"]);
                    return;
                }
                strQuery = "UPDATE CHECKLISTMASTER SET CHECKLISTNAME= '" + txtFolderReName.Text.Trim() + "', DATECREATED = ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = strQuery + " to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS') ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = strQuery + "convert(datetime,'" + strUTCDateTime + "') ";
                strQuery = strQuery + " WHERE LOGINID='" + strLoginID + "' AND CHECKLISTID='" + cboEditMailFolder.SelectedValue + "' ";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblMessage.Visible = false;
                UpdateControls();
            }
            catch (Exception ExReNameFolderInfo)
            {
                AccLogHandler.LogException(strTrialName, ExReNameFolderInfo);
            }
            finally
            {
            }
            Server.Transfer("~/Tasks/Checklist.aspx?PageSelected=Tasks");
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DeleteFolderInfo
        Description : This Method is used to delete the selected folder
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DeleteFolderInfo()
        {
            string strQuery = string.Empty;
            int intExeucteResult = 0;
            string strUTCDateTime = string.Empty;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery = "SELECT count(*) FROM CHECKLISTDETAILS WHERE ISDELETED = 0 AND LOGINID='" + strLoginID + "' AND CHECKLISTID='" + cboDeleteMailFoder.SelectedValue + "'";
                if (Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery)) != 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = txtCreateFolderName.Text.Trim() + " " + ViewState["MoveMessage"].ToString();
                    return;
                }
                strQuery = "UPDATE CHECKLISTMASTER SET ISDELETED = 1 WHERE LOGINID='" + strLoginID + "' AND CHECKLISTID='" + cboDeleteMailFoder.SelectedValue + "'";
                intExeucteResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                lblMessage.Visible = false;
                UpdateControls();
            }
            catch (Exception ExDeleteFolderInfo)
            {
                AccLogHandler.LogException(strTrialName, ExDeleteFolderInfo);
            }
            finally
            {
            }
            Server.Transfer("~/Tasks/Checklist.aspx?PageSelected=Tasks");
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UpdateControls
        Description : This Method is used to referesh the page controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void UpdateControls()
        {
            string strSelectQuery = string.Empty;
            DataTable dtblFolder = new DataTable();
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strSelectQuery = "SELECT ChecklistID, CHECKLISTNAME FROM CHECKLISTMASTER WHERE LOGINID = '"+strLoginID+"' AND ISDELETED = '0' AND CHECKLISTID > '2'";
                dtblFolder = objDBHelper.FillDataTable(strSelectQuery);
                cboEditMailFolder.DataSource = dtblFolder;
                cboEditMailFolder.DataValueField = "ChecklistID";
                cboEditMailFolder.DataTextField = "CHECKLISTNAME";
                cboEditMailFolder.DataBind();
                cboDeleteMailFoder.DataSource = dtblFolder;
                cboDeleteMailFoder.DataValueField = "ChecklistID";
                cboDeleteMailFoder.DataTextField = "CHECKLISTNAME";
                cboDeleteMailFoder.DataBind();
                txtCreateFolderName.Text = string.Empty;
                txtFolderReName.Text = string.Empty;
            }
            catch (Exception ExUpdateControls)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateControls);
            }
            finally
            {
                dtblFolder.Dispose();
            }
        }
        #endregion "User Defined Functions"

        protected void cmdAdd_Click(object sender, EventArgs e)
        {
            SaveFolderInfo();
        }

        protected void cmdReName_Click(object sender, EventArgs e)
        {
            ReNameFolderInfo();
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            DeleteFolderInfo();
        }
    }
}