/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : ImportReportDefinitions.aspx.cs
Type : User Interface 
Description : This class is used to Import Report Definitions
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Nov-2012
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
using System.IO;

namespace Acceliant.Reports
{
    public partial class ImportReportDefinitions : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        string strReportID = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strAlertRPTName = string.Empty;
        public string strAlertRPTFile = string.Empty;
        public string strImportDefPermission = string.Empty;
        public string strUploadCRFTempPermission = string.Empty;
       
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Default";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLoginID = Session["LoginID"].ToString();
               
                Localization();
                radReportTemplate.Checked = true;
                this.txtDefinitionName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtDescription.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.fuReportFile.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                GetPermissions();
                //filters-active
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
        }


        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {
                string[] arrstrResourceLabel = {"RES_LBL_IMPORTDEFINITION",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_LBL_DEFINITIONNAME",
                                                "RES_LBL_FILETOIMPORT",
                                                "RES_LBL_RPTDESCRIPTION",
                                                "RES_LBL_DEFINITIONDETAILS",
                                                "RES_LBL_ONLYRPTFILES",
                                                "RES_LBL_FILTERS",
                                                "RES_LBL_CANCEL",
                                                "RES_LBL_BROWSE",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_EXTABLENAMEFIELDNAME",
                                                "RES_MSG_BROWSEYOURTEMPLATE",

                                                "RES_MSG_REPORTDEFCANNOTBEEMPTY",
                                                "RES_MSG_ENTERVALIDDEFNAME",
                                                "RES_MSG_RESPORTDEFINVALIDSTARTINGCHAR",
                                                "RES_MSG_RESPORTDEFNOSPECIALCHARATSTART",
                                                "RES_MSG_REPORTDEFEXCEEDLENGTH",
                                                "RES_MSG_ENTERVALIDDESCRIPTION",
                                                "RES_MSG_REPORTDESCCANNOTBEEMPTY",
                                                "RES_MSG_REPORTDESCEXCEEDLENGTH",
                                                "RES_MSG_FILTERINVALIDCHAR",
                                                "RES_MSG_FILTEREXCEEDLENGTH",
                                                "RES_MSG_ENTERFILTERINFILTERNAMEFORMAT",
                                                "RES_AUDIT_REPORTDEF_1",
                                                "RES_AUDIT_REPORTDEF_2",
                                                "RES_AUDIT_REPORTDEF_3",
                                                "RES_AUDIT_FAILEDTOIMPORTREPORTDEF",
                                                "RES_MSG_REPORTDEFNAMEALREADYEXISTS",
                                                "RES_MSG_FILTERSSPECIFIEDNOTVALID",
                                                "RES_LBL_TEMPLATES",
                                                "RES_LBL_IMPORTREPORTTEMPLATE",
                                                "RES_LBL_IMPORTCRFTEMPLATE",
                                                "RES_MSG_FILEALREADYEXISTS",
                                                "RES_MSG_VAL_JSCRIPT_VALSPECCHAR"
                                               };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);
                lblImportDefinition.Text = dtblReourceList.Rows[0][1].ToString();
                this.Page.Title = dtblReourceList.Rows[1][1].ToString() + " : " + dtblReourceList.Rows[2][1].ToString();
                lblDefinitionName.Text = dtblReourceList.Rows[3][1].ToString();
                lblFileToImport.Text = dtblReourceList.Rows[4][1].ToString();
                lblDescription.Text = dtblReourceList.Rows[5][1].ToString();
                lblDefinitionDetails.Text = dtblReourceList.Rows[6][1].ToString();
                lblOnlyRpt.Text = dtblReourceList.Rows[7][1].ToString();
                lblFilters.Text = dtblReourceList.Rows[8][1].ToString();
                cmdCancel.Text = dtblReourceList.Rows[9][1].ToString();
                cmdSubmit.Text = dtblReourceList.Rows[11][1].ToString();
                lblExample.Text = dtblReourceList.Rows[12][1].ToString();
                strAlertRPTName = dtblReourceList.Rows[13][1].ToString();
                strAlertRPTFile = dtblReourceList.Rows[7][1].ToString();
                hinhDefnMsg.Value = dtblReourceList.Rows[14][1].ToString() + "|" + dtblReourceList.Rows[15][1].ToString() + "|" + dtblReourceList.Rows[16][1].ToString() + "|" + dtblReourceList.Rows[35][1].ToString() + "|" + dtblReourceList.Rows[18][1].ToString();
                hinhDescMsg.Value = dtblReourceList.Rows[19][1].ToString() + "|" + dtblReourceList.Rows[20][1].ToString() + "|" + dtblReourceList.Rows[21][1].ToString();
                hinhFilterMsg.Value = dtblReourceList.Rows[22][1].ToString() + "|" + dtblReourceList.Rows[23][1].ToString() + "|" + dtblReourceList.Rows[24][1].ToString();
                ViewState["AUDITREPORTDEF1"] = dtblReourceList.Rows[25][1].ToString();
                ViewState["AUDITREPORTDEF2"] = dtblReourceList.Rows[26][1].ToString();
                ViewState["AUDITREPORTDEF3"] = dtblReourceList.Rows[27][1].ToString();
                ViewState["FAILEDTOIMPORTREPORTDEF"] = dtblReourceList.Rows[28][1].ToString();
                ViewState["REPORTDEFNAMEALREADYEXISTS"] = dtblReourceList.Rows[29][1].ToString();
                ViewState["INVALIDFILTER"] = dtblReourceList.Rows[30][1].ToString();
                lblReportTemplate.Text = dtblReourceList.Rows[31][1].ToString();
                radReportTemplate.Text = dtblReourceList.Rows[32][1].ToString();
                radCRFTemplate.Text = dtblReourceList.Rows[33][1].ToString();
                ViewState["FILEALREADYEXIST"] = dtblReourceList.Rows[34][1].ToString();
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogException(strTrialName, exReource);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblReourceList != null)
                {
                    dtblReourceList.Dispose();
                }
            }
        }
        #endregion

        #region GetPermissions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description   : This Method is used to get permission for the Report to view and create reports
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {

            DataTable dtblRole = null;
            int intRoleId = -1;
            Role objRole = null;
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                {
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                }
                dtblRole = new DataTable();
                objRole = new Role();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2404,2407");
                if (dtblRole.Rows.Count > 0)
                {
                    strImportDefPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strUploadCRFTempPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                }
                if (strImportDefPermission == "1" && strUploadCRFTempPermission == "1")
                {
                     radCRFTemplate.Visible = true;
                     radReportTemplate.Visible = true;
                }
                else if (strImportDefPermission == "0")
                {
                    radCRFTemplate.Visible = true;
                    radReportTemplate.Visible = false;
                   // Response.Redirect("UploadCRFReport.aspx");
                   // Server.Transfer("UploadCRFReport.aspx");
                }
                else if (strUploadCRFTempPermission == "0")
                {
                    radCRFTemplate.Visible = false;
                    radReportTemplate.Visible = true;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (objRole != null)
                {
                    objRole = null;
                }
                dtblRole.Dispose();
            }

        }
        #endregion
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportDefinitions.aspx?PageSelected=ReportDefinitions");
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            if(CreateReportDefinition())
                Server.Transfer("ReportDefinitions.aspx?PageSelected=ReportDefinitions");
        }

        #region CreateReportDefinition

        /*
       ---------------------------------------------------------------------------------------------
       Function Name : CreateReportDefinition
       Description   : Method is used to get validate the report definition and filter and create the report definition
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : bool
       ----------------------------------------------------------------------------------------------
       */

        private bool CreateReportDefinition()
        {
            string strFilterValues = string.Empty;
            string strQuery = string.Empty;
            string strQuerySeq = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconReport = null;
            IDbTransaction dtrReport = null;
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            EventNotifier objEventNotifier = null;
            int intQueryStatus = 0;
            int intReportDefid = 0;
            int intCount = 0;
            bool blnStatus = false;
            string strSCDateTime = null;
            DataTable dtblReportTable = null;
           
            try
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                dconReport = objDBHelper.GetConnObject();
                dtrReport = dconReport.BeginTransaction();
                objEventNotifier = new EventNotifier();
                strQuery = "SELECT COUNT(*) REPORTCOUNT FROM REPORTDEFINITIONS WHERE UPPER(REPORTDEFNNAME) = UPPER('" + txtDefinitionName.Text.ToString() + "') AND ISDELETED = 0";
                intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                if (intCount > 0)
                {
                    lblErrorMessage.Visible = true;
                    lblErrorMessage.Text = ViewState["REPORTDEFNAMEALREADYEXISTS"].ToString().Replace("%%1%%", txtDefinitionName.Text.ToString());                    
                    return false;
                }
                dtblReportTable = new DataTable();
                if (txtFilter1.Text != string.Empty)
                {
                    string[] strarrFilterValue = txtFilter1.Text.Split('.');
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery = "SELECT * FROM " + strarrFilterValue[0].ToString() + " WHERE ROWNUM = 1";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery = "SELECT TOP 1 * FROM " + strarrFilterValue[0].ToString();

                    dtblReportTable = objDBHelper.FillDataTable(strQuery);
                    if (dtblReportTable.Columns.Contains(strarrFilterValue[1].ToString()))
                        blnStatus = false;
                    else
                        blnStatus = true;

                    if (blnStatus)
                    {
                        string[] strarrFilter = new string[] { txtFilter2.Text, txtFilter3.Text, txtFilter4.Text, txtFilter5.Text, txtFilter6.Text, txtFilter7.Text, txtFilter8.Text };
                        for (int intVal = 0; intVal < strarrFilter.Length; intVal++)
                        {
                            if (strarrFilter[intVal].ToString() != string.Empty)
                            {
                                string[] strarrFilterSplit = strarrFilter[intVal].ToString().Split('.');
                                if (dtblReportTable.Columns.Contains(strarrFilterSplit[1].ToString()))
                                    blnStatus = false;
                                else
                                {
                                    blnStatus = true;
                                    break;
                                }
                            }
                        }
                    }
                    
                }
                if (blnStatus)
                {
                    lblErrorMessage.Visible = true;
                    lblErrorMessage.Text = ViewState["INVALIDFILTER"].ToString();
                    return false;
                }
                
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuerySeq = "SELECT REPORTDEFNID_SEQ.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuerySeq = "SELECT NEXT VALUE FOR REPORTDEFNID_SEQ";

                intReportDefid = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuerySeq));
                    
                strQuery = "INSERT INTO REPORTDEFINITIONS(REPORTDEFNID,REPORTDEFNNAME,RPTFILENAME,FILEDESC,TIMESTAMP,ISDELETED)";
                strQuery += " VALUES(" + intReportDefid + ",'" + txtDefinitionName.Text.ToString() + "','" + fuReportFile.FileName + "','" + txtDescription.Text.ToString() + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery += " TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),0)";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer) 
                    strQuery += " CONVERT(DATETIME,'" + strSCDateTime + "'),0)";
                    
                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                if (txtFilter1.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','1','" + txtFilter1.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                if (txtFilter2.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','2','" + txtFilter2.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                if (txtFilter3.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','3','" + txtFilter3.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                if (txtFilter4.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','4','" + txtFilter4.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                if (txtFilter5.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','5','" + txtFilter5.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                if (txtFilter6.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','6','" + txtFilter6.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                if (txtFilter7.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','7','" + txtFilter7.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                if (txtFilter8.Text != string.Empty)
                {
                    strQuery = "INSERT INTO REPORTDEFINITIONSDTLS(REPORTDEFNID,REPORTPARAMETERID,FIELDNAME) VALUES ('" + intReportDefid + "','8','" + txtFilter8.Text.ToString() + "')";
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery, dtrReport);
                }
                blnStatus = UploadFileToDisk();
                if (!blnStatus)
                {
                    dtrReport.Rollback();
                    return false;
                }
                else
                {
                    dtrReport.Commit();
                }
                string[] strarrRepErrorResourceId = { "RES_AUDIT_REPORTDEF_1", "RES_AUDIT_REPORTDEF_2", "RES_AUDIT_REPORTDEF_3"};
                string strLogMessage1 = string.Empty;
                string strLogMessage2 = string.Empty;
                strLogMessage = ViewState["AUDITREPORTDEF1"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", txtDefinitionName.Text);
                strLogMessage = strLogMessage.Replace("%%2%%", txtDescription.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "1");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter1.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "2");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter2.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "3");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter3.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "4");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter4.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "5");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter5.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "6");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter6.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "7");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter7.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF2"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", "8");
                strLogMessage = strLogMessage.Replace("%%2%%", txtFilter8.Text);
                strLogMessage = strLogMessage+ViewState["AUDITREPORTDEF3"].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", fuReportFile.FileName);
                objEventNotifier.LogNonCRFMessage(strTrialName, "Administration", "S", strLoginID, strSCDateTime, "Add", "", strLogMessage, QueueName.AuditLogQueue);
                return true;
            }
            catch (Exception exUpdate)
            {
                strSCDateTime = TimeZoneUtility.GetUTC();
                dtrReport.Rollback();
                objEventNotifier.LogNonCRFMessage(strTrialName, "Administration", "F", strLoginID, strSCDateTime, "Add", "", ViewState["FAILEDTOIMPORTREPORTDEF"].ToString(), QueueName.AuditLogQueue);
                AccLogHandler.LogException(strTrialName, exUpdate);
                return false;
      
            }
            finally
            {
                objEventNotifier = null;
                objDBHelper = null;
            }
        }
        #endregion

        #region UploadFileToDisk

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UploadFileToDisk
        Description   : Method is used to upload the rpt file to disk
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private bool UploadFileToDisk()
        {
            string strBasePath = string.Empty;
            string strReportFile = string.Empty;
            string strUploadPath = string.Empty;
            CTAdmin objCTAdmin = null;
            try
            {
                objCTAdmin = new CTAdmin();
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                if (strBasePath != null)
                {
                    if (fuReportFile.PostedFile.ContentLength > 0)
                    {
                        strReportFile = fuReportFile.FileName;
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strUploadPath = strBasePath + strTrialName + "/" + "DeployedRepDefns/Oracle/" + strReportFile;
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strUploadPath = strBasePath + strTrialName + "/" + "DeployedRepDefns/SqlServer/" + strReportFile;

                        if (File.Exists(strUploadPath))
                        {
                            lblErrorMessage.Text = ViewState["FILEALREADYEXIST"].ToString().Replace("[%%1%%]", fuReportFile.FileName.ToString());
                            lblErrorMessage.Visible = true;
                            return false;
                        }

                        fuReportFile.SaveAs(strUploadPath);
                        return true;
                    }
                }
                return false;
            }
            catch (Exception exUploadFileToDisk)
            {
                AccLogHandler.LogException(strTrialName, exUploadFileToDisk);
                return false;
            }
            finally
            {
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }

        }
        #endregion

        protected void radReportTemplate_CheckedChanged(object sender, EventArgs e)
        {
            if (radReportTemplate.Checked)
                Response.Redirect("ImportReportDefinitions.aspx");
        }

        protected void radCRFTemplate_CheckedChanged(object sender, EventArgs e)
        {
            if (radCRFTemplate.Checked)
                Response.Redirect("UploadCRFReport.aspx");
        }
    }
}