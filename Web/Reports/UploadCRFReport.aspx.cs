/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : UploadCRFReport.aspx.cs
Type : User Interface 
Description : This class is used to Upload CRF Template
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
using System.Text;
using Acceliant.EventHandler;
using System.IO;


namespace Acceliant.Reports
{
    public partial class UploadCRFReport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        public string strAlertRPTName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strAlertRepDefName = string.Empty;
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
                radCRFTemplate.Checked = true;
                if (!IsPostBack)
                {
                    Localization();
                    GetAllSections();
                   
                }
                this.txtReportDefinitionName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtViewName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.fuReportFile.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                GetPermissions();
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
        }

        #region GetAllSections
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllSections
        Description   : This Method is used to All the sections
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetAllSections()
        {
            DataTable dtblSection = null;
            SectionManagement objSection = null;
            string strVersionID = string.Empty;
            try
            {
                dtblSection = new DataTable();
                objSection = new SectionManagement();
                objSection.GetDeployedVersionID(strTrialName, ref strVersionID);
                objSection.GetAllSectionNames(strTrialName, strVersionID, ref dtblSection);
                if (dtblSection.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtblSection.Rows)
                    {
                        ListItem lstSection = new ListItem();
                        lstSection.Text = drow["SECTIONLABEL"].ToString();
                        lstSection.Value = drow["SECTIONID"].ToString();
                        cboSectionList.Items.Add(lstSection);
                    }
                }
                else
                {
                    cmdSubmit.Enabled = false;
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
            finally
            {
                if (objSection != null)
                {
                    objSection = null;
                }
                if (dtblSection != null)
                {
                    dtblSection.Dispose();
                }
            }
        }
        #endregion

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

                string[] arrstrResourceLabel = {"RES_LBL_UPLOADCRFTEMPLATES",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_LBL_DEFINITIONDETAILS",
                                                "RES_LBL_CANCEL",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_EXVIEWNAMEFIELDNAME",
                                                "RES_LBL_REPORTDEFNAME",
                                                "RES_BTN_TEMPLATEFORMRESECTION",
                                                "RES_LBL_SECTION",
                                                "RES_LBL_FILELOCATION",
                                                "RES_LBL_BROWSE",
                                                "RES_LBL_ONLYRPTFILES",
                                                "RES_LBL_VIEWNAME",
                                                "RES_LBL_RPTDESCRIPTION",
                                                "RES_BTN_ADDFILTERS",
                                                "RES_LBL_FIELDNAMECOLON",
                                                "RES_MSG_CRFREPORTDEFCANNOTBEEMPTY",
                                                "RES_MSG_BROWSEYOURTEMPLATE",
                                                "RES_MSG_VIEWNAMECANNOTBEEMPTY",
                                                "RES_MSG_VIEWNAMEEXCEEDLENGTH",
                                                "RES_TRMLIST_FLDNM",
                                                "RES_MSG_FILTERSSPECIFIEDNOTVALID",//22

                                                "RES_MSG_REPORTDEFCANNOTBEEMPTY",
                                                "RES_MSG_ENTERVALIDDEFNAME",
                                                "RES_MSG_RESPORTDEFINVALIDSTARTINGCHAR",
                                                "RES_MSG_RESPORTDEFNOSPECIALCHARATSTART",
                                                "RES_AUDIT_FAILEDTOIMPORTREPORTDEF",
                                                "RES_MSG_REPORTDEFNAMEALREADYEXISTS",
                                                "RES_MSG_FILEALREADYEXISTS",
                                                "RES_MSG_FILTERSSPECIFIEDNOTVALID",
                                                "RES_MSG_REPORTDEFEXCEEDLENGTH",
                                                "RES_LBL_TEMPLATES",
                                                "RES_LBL_IMPORTREPORTTEMPLATE",
                                                "RES_LBL_IMPORTCRFTEMPLATE",
                                                "RES_MSG_FILEALREADYEXISTS",
                                                "RES_MSG_SELECTRPTFILETOIMPORT"
                                                };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblUploadCRF.Text = dtblReourceList.Rows[0][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[1][1].ToString() + " : " + dtblReourceList.Rows[2][1].ToString();
                    lblDefinitionDetails.Text = dtblReourceList.Rows[3][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[4][1].ToString();
                    cmdSubmit.Text = dtblReourceList.Rows[5][1].ToString();
                    lblExample.Text = dtblReourceList.Rows[6][1].ToString();
                    lblReportDefinitionName.Text = dtblReourceList.Rows[7][1].ToString();
                   
                    lblSection.Text = dtblReourceList.Rows[9][1].ToString();
                    lblFileLocation.Text = dtblReourceList.Rows[10][1].ToString();
                    lblOnlyRpt.Text = dtblReourceList.Rows[12][1].ToString();
                    lblViewName.Text = dtblReourceList.Rows[13][1].ToString();
                    lblDescription.Text = dtblReourceList.Rows[14][1].ToString();
                    cmdAddFilters.Text = dtblReourceList.Rows[15][1].ToString();
                    strAlertRepDefName = dtblReourceList.Rows[17][1].ToString();
                    strAlertRPTName = dtblReourceList.Rows[18][1].ToString();
                    hinhViewAlert.Value = dtblReourceList.Rows[19][1].ToString() + "|" + dtblReourceList.Rows[20][1].ToString();
                    hinhDefnMsg.Value = dtblReourceList.Rows[23][1].ToString() + "|" + dtblReourceList.Rows[24][1].ToString() + "|" + dtblReourceList.Rows[25][1].ToString() + "|" + dtblReourceList.Rows[26][1].ToString() + "|" + dtblReourceList.Rows[31][1].ToString();
                    hinhRPTAlert.Value = strAlertRPTName +"|"+ Convert.ToString(dtblReourceList.Rows[36][1]);
                    ViewState["FILEDNAME"] = dtblReourceList.Rows[21][1].ToString();
                    ViewState["FAILEDTOIMPORTREPORTDEF"] = dtblReourceList.Rows[27][1].ToString();
                    ViewState["REPORTDEFNAMEALREADYEXISTS"] = dtblReourceList.Rows[28][1].ToString();
                    ViewState["FILEALREADYEXISTS"] = dtblReourceList.Rows[29][1].ToString();
                    ViewState["INVALIDFILTER"] = dtblReourceList.Rows[30][1].ToString();
                    lblReportTemplate.Text = dtblReourceList.Rows[32][1].ToString();
                    radReportTemplate.Text = dtblReourceList.Rows[33][1].ToString();
                    radCRFTemplate.Text = dtblReourceList.Rows[34][1].ToString();
                    ViewState["FILEALREADYEXIST"] = dtblReourceList.Rows[34][1].ToString();
                   
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogMessage(strTrialName, exReource.ToString());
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
                            strUploadPath = strBasePath + strTrialName + "/" + "DeployedRepDefns/Oracle/CRFRpts/" + strReportFile;
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strUploadPath = strBasePath + strTrialName + "/" + "DeployedRepDefns/SqlServer/CRFRpts/" + strReportFile;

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

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportDefinitions.aspx?PageSelected=ReportDefinitions");
        }

        protected void dbgReportFilter_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblFieldName = (Label)e.Row.Cells[0].FindControl("lblFieldName");
                    TextBox txtFilter = (TextBox)e.Row.Cells[1].FindControl("txtFilter");
                    lblFieldName.Text = ViewState["FILEDNAME"].ToString() + " : ";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        // To create filters dynamically
        public DataTable DynamicColumns()
        {
            DataTable dt = new DataTable();
            DataColumn dc;
            dc = new DataColumn("FieldValue");
            dt.Columns.Add(dc);
            return dt;
        }

        // To create filters dynamically
        public DataTable DynamicRows(object dynamicDataTable, string strFilter)
        {
            DataTable dt = (DataTable)dynamicDataTable;
            DataRow row = dt.NewRow();
            row["FieldValue"] = strFilter;
            dt.Rows.Add(row);
            return dt;
        }

        protected void cmdAddFilters_Click(object sender, EventArgs e)
        {
            if (ViewState["DynamicDataTable"] == null)
            {
               ViewState["DynamicDataTable"] = DynamicColumns();
            }
            ViewState["DynamicDataTable"] = DynamicRows(ViewState["DynamicDataTable"], "");
            dbgReportFilter.DataSource = ViewState["DynamicDataTable"];
            dbgReportFilter.DataBind();
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            string strSelectQuery = string.Empty;
            string strQuery = string.Empty;
            int intQurStatus = 0;
            bool blnStatus = true;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            DataTable dtblReportTable = null;

            try
            {
                lblErrorMessage.Visible = false;
                strSelectQuery = "SELECT COUNT(*) REPORTCOUNT FROM CRFREPORTDEFINITIONS WHERE UPPER(CRFRPTDEFNNAME) = UPPER('" + txtReportDefinitionName.Text.ToString() + "') AND ISDELETED = 0	";
                intQurStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                if (intQurStatus > 0)
                {
                    lblErrorMessage.Text = ViewState["REPORTDEFNAMEALREADYEXISTS"].ToString().Replace("%%1%%",txtReportDefinitionName.Text.ToString());
                    lblErrorMessage.Visible = true;
                    blnStatus = false;
                    return;
                }
                strSelectQuery = "SELECT COUNT(*) REPORTCOUNT FROM CRFREPORTDEFINITIONS WHERE UPPER(RPTFILENAME) = UPPER('" + fuReportFile.FileName.ToString() + "') AND ISDELETED = 0	";
                intQurStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));
                if (intQurStatus > 0)
                {
                    lblErrorMessage.Text = ViewState["FILEALREADYEXISTS"].ToString().Replace("%%1%%", fuReportFile.FileName.ToString());
                    lblErrorMessage.Visible = true;
                    blnStatus = false;
                    return;
                }
                dtblReportTable = new DataTable();
                foreach (GridViewRow dbgGridRow in dbgReportFilter.Rows)
                {
                    TextBox txtFilterValue = (TextBox)dbgGridRow.FindControl("txtFilter");
                    if (txtFilterValue.Text != string.Empty)
                    {
                        string[] strarrFilterValue = txtFilterValue.Text.Split('.');

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery = "SELECT * FROM " + strarrFilterValue[0].ToString() + " WHERE ROWNUM = 1";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery = "SELECT TOP 1 * FROM " + strarrFilterValue[0].ToString();

                        dtblReportTable = objDBHelper.FillDataTable(strQuery);
                        if (dtblReportTable.Columns.Contains(strarrFilterValue[1].ToString()))
                            blnStatus = true;
                        else
                        {
                            blnStatus = false;
                            lblErrorMessage.Visible = true;
                            lblErrorMessage.Text = ViewState["INVALIDFILTER"].ToString();
                            break;
                        }
                    }
                    
                }
                if (blnStatus)
                {
                    blnStatus = CRFCreateReportDefinition();
                }
                
              
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (blnStatus)
                    Server.Transfer("ReportDefinitions.aspx");
            }
           

        }

        #region CRFCreateReportDefinition
        /*
       ----------------------------------------------------------------------------------------------
       Function Name : CRFCreateReportDefinition
       Description   : Method is used to create the CRF Report Definition
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : void
       ----------------------------------------------------------------------------------------------
       */
        private bool CRFCreateReportDefinition()
        {
            int intQueryStatus = 0;
            int intMaxCount = 0;
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconReport = null;
            IDbTransaction dtrReport = null;
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            bool blnStatus = false;
            try
            {
                StringBuilder strReportQuery = new StringBuilder();
                objDBHelper = new DBHelper(strTrialName);
                dconReport = objDBHelper.GetConnObject();
                dtrReport = dconReport.BeginTransaction();
                objEventNotifier = new EventNotifier();
                // Inserting into Repview          
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQL = "SELECT CRFREPORTDEFNID_SEQ.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQL = "SELECT NEXT VALUE FOR CRFREPORTDEFNID_SEQ";

                intMaxCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                strReportQuery.Append("INSERT INTO CRFREPORTDEFINITIONS(CRFRPTDEFNID,CRFRPTDEFNNAME,RPTFILENAME,FILEDESC,TIMESTAMP,ISDELETED,ISMRETEMPLATE,SECTIONID,VIEWNAME) VALUES(");
                strReportQuery.Append(intMaxCount+",");
                strReportQuery.Append("'"+ txtReportDefinitionName.Text.ToString()+"',");
                strReportQuery.Append("'"+ fuReportFile.FileName +"',");
                strReportQuery.Append("'" + txtDescription.Text.ToString() +"',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strReportQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strReportQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                strReportQuery.Append("0,");
               
                    strReportQuery.Append("0,");

                strReportQuery.Append(cboSectionList.SelectedValue.ToString());
                strReportQuery.Append(",'"+ txtViewName.Text.ToString() +"')");
                intQueryStatus = objDBHelper.ExecuteNonQuery(strReportQuery.ToString(), dtrReport);
                int intParam = 0;
                foreach (GridViewRow dbgGridRow in dbgReportFilter.Rows)
                {
                    TextBox txtFilterValue = (TextBox)dbgGridRow.FindControl("txtFilter");
                    if (txtFilterValue.Text != string.Empty)
                    {
                        intParam = intParam + 1;
                        strSQL = "INSERT INTO CRFREPORTDEFINITIONSDTLS(CRFRPTDEFNID,CRFRPTPARAMETERID,FIELDNAME) VALUES ("+intMaxCount+","+intParam+",'"+ txtFilterValue.Text.ToString() +"')";
                        intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                    }
                }
                blnStatus = UploadFileToDisk();
                if (!blnStatus)
                    dtrReport.Rollback();
                else
                    dtrReport.Commit();
                return blnStatus;
            }
            catch (Exception exUpload)
            {
                dtrReport.Rollback();
                strLogMessage = ViewState["FAILEDTOIMPORTREPORTDEF"].ToString().Replace("%%1%%", txtReportDefinitionName.Text);
                strLogMessage = strLogMessage.Replace("%%2%%", txtDescription.Text);
                objEventNotifier.LogNonCRFMessage(strTrialName, "Reports", "S", strLoginID, strUTCDateTime, "Add", "", strLogMessage, QueueName.AuditLogQueue);
                AccLogHandler.LogException(strTrialName, exUpload);
                return blnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconReport != null)
                {
                    dconReport = null;
                }
                if (dtrReport != null)
                {
                    dtrReport = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
             }
        }
        #endregion

        protected void radCRFTemplate_CheckedChanged(object sender, EventArgs e)
        {
            if(radCRFTemplate.Checked)
                Response.Redirect("UploadCRFReport.aspx");
        }

        protected void radReportTemplate_CheckedChanged(object sender, EventArgs e)
        {
            if(radReportTemplate.Checked)
                Response.Redirect("ImportReportDefinitions.aspx");
        }
    }
}