/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : GenerateReport.aspx.cs
Type : User Interface 
Description : This class is used to Generate the Report 
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 22-Nov-2012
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
using System.Net;
using CrystalDecisions.Shared;
using CrystalDecisions.ReportSource;
using CrystalDecisions.Reporting;
using CrystalDecisions.CrystalReports.Engine;


namespace Acceliant.Reports
{
    public partial class GenerateReport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intReportID = 0;
        int intReportDefnID = 0;


        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intReportDefnID = Convert.ToInt32(Request.QueryString["ReportDefID"]);
                intReportID = Convert.ToInt32(Request.QueryString["ReportID"]);
                if (!IsPostBack)
                {
                    Localization();
                    GenerateFilterValues();
                }
                cmdExport.Attributes.Add("onclick", "javascript:return ClientValidation('" + ViewState["ERRORMSG"].ToString() + "','" + cboFormat.ClientID + "')");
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

                string[] arrstrResourceLabel = {"RES_LBL_REPORTSCHEDULE",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_LBL_FILTERSOPTIONAL",
                                                "RES_LBL_FIELD",
                                                "RES_LBL_VALUE",
                                                "RES_LBL_ENTERDATEFORMAT",
                                                "RES_LBL_DOWNLOADFORMAT",
                                                "RES_LBL_DOWNLOAD",
                                                "RES_BTN_REFRESHREPORTDATA",
                                                "RES_BTN_CLOSE",
                                                "RES_CBO_SUBCHANGEDATA_SELECT",
                                                "RES_LBL_PDF",
                                                "RES_LBL_EXCEL",
                                                "RES_LBL_WORD",
                                                "RES_LBL_CSV",
                                                "RES_LBL_NUMERIC",
                                                "RES_LBL_TEXT",
                                                "RES_LBL_RPTDATE",
                                                "RES_LBL_NOFILTERSAVAILABLE",
                                                "RES_LBL_FIELD",
                                                "RES_LBL_VALUE",
                                                "RES_LBL_SELECTSITES",
                                                "RES_BTN_BFAX_CLR",
                                                "RES_MSG_SELECTEXPORTFORMAT",
                                                "RES_MSG_FILTERVALWRONGREPORTNOTGENERATED",
                                                "RES_BTN_BACKUPPERCASE"
                                                };
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblReportSchedule.Text = dtblReourceList.Rows[0][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[1][1].ToString() + " : " + dtblReourceList.Rows[2][1].ToString();
                    lblFilterOptional.Text = dtblReourceList.Rows[3][1].ToString();
                    lblDateFormat.Text = dtblReourceList.Rows[6][1].ToString();
                    lblFormat.Text = dtblReourceList.Rows[7][1].ToString();
                    cmdExport.Text = dtblReourceList.Rows[8][1].ToString();
                    cmdGenerateReport.Text = dtblReourceList.Rows[9][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[10][1].ToString();
                    string[] strarrFileTypeId = { "Select", "pdf", "excel", "word", "csv" };
                    int lintarrLoop = 0;
                    for (int lintcboLoop = 11; lintcboLoop <= 15; lintcboLoop++)
                    {
                        ListItem liFileType = new ListItem(dtblReourceList.Rows[lintcboLoop]["RESOURCEVALUE"].ToString(), strarrFileTypeId[lintarrLoop].ToString());
                        cboFormat.Items.Add(liFileType);
                        lintarrLoop++;
                    }
                    ViewState["LBLNUMERIC"] = dtblReourceList.Rows[16][1].ToString();
                    ViewState["LBLTEXT"] = dtblReourceList.Rows[17][1].ToString();
                    ViewState["LBLDATE"] = dtblReourceList.Rows[18][1].ToString();
                    ViewState["NOFILTERS"] = dtblReourceList.Rows[19][1].ToString();
                    ViewState["LBLFIELD"] = dtblReourceList.Rows[20][1].ToString();
                    ViewState["LBLVALUE"] = dtblReourceList.Rows[21][1].ToString();
                    ViewState["SELECTSITES"] = dtblReourceList.Rows[22][1].ToString();
                    ViewState["CLEAR"] = dtblReourceList.Rows[23][1].ToString();
                    ViewState["ERRORMSG"] = dtblReourceList.Rows[24][1].ToString();
                    ViewState["ERRORINFILTER"] = dtblReourceList.Rows[25][1].ToString();


                }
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

        #region GenerateFilterValues

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GenerateFilterValues
        Description   : This Method is used to dynamically add filters
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GenerateFilterValues()
        {
            DataTable dtblReportDef = null;
            DataTable dtblReportDetails = null;
            ReportManagement objReports = null;
            try
            {
                dtblReportDef = new DataTable();
                objReports = new ReportManagement();
                objReports.GetReportParameters(strTrialName, Convert.ToString(intReportID), ref dtblReportDef, ref dtblReportDetails);
                if (dtblReportDef.Rows.Count > 0)
                {
                    dbgReportFilter.DataSource = dtblReportDef;
                    dbgReportFilter.DataBind();
                    pnlFilter.Visible = true;
                }
                else
                {
                    lblFilterOptional.Text = ViewState["NOFILTERS"].ToString();
                    pnlFilter.Visible = false;
                }
            }
            catch (Exception exGridView)
            {
                AccLogHandler.LogException(strTrialName, exGridView);
            }
            finally
            {
                if (objReports != null)
                {
                    objReports = null;
                }
                if (dtblReportDetails != null)
                {
                    dtblReportDetails.Dispose();
                }
                if (dtblReportDef != null)
                {
                    dtblReportDef.Dispose();
                }
            }
        }

        #endregion

        protected void dbgReportFilter_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Report objReport = null;
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            try
            {
                objReport = new Report();
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblField = (Label)e.Row.Cells[0].FindControl("lblField");
                    TextBox txtFilter = (TextBox)e.Row.Cells[1].FindControl("txtFilter");
                    DropDownList cboDataType = (DropDownList)e.Row.Cells[2].FindControl("cboDataType");
                    DropDownList cboOperator = (DropDownList)e.Row.Cells[3].FindControl("cboOperator");
                    Label lblValue = (Label)e.Row.Cells[4].FindControl("lblValue");
                    TextBox txtValue = (TextBox)e.Row.Cells[5].FindControl("txtValue");
                    Button cmdSelectSites = (Button)e.Row.Cells[6].FindControl("cmdSelectSites");
                    Button cmdClear = (Button)e.Row.Cells[6].FindControl("cmdClear"); //
                    HiddenField hinhParameterID = (HiddenField)e.Row.Cells[1].FindControl("hinhParameterID");

                    objReport.FillOperatorAndDataType(cboDataType, cboOperator, ViewState["LBLNUMERIC"].ToString(), ViewState["LBLTEXT"].ToString(), ViewState["LBLDATE"].ToString());
                    lblField.Text = ViewState["LBLFIELD"].ToString() + " : " + (e.Row.RowIndex + 1);
                    lblValue.Text = ViewState["LBLVALUE"].ToString();

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME")).Contains("SITEIDENTIFIER"))
                    {
                        cmdSelectSites.Text = ViewState["SELECTSITES"].ToString();
                        cmdClear.Text = ViewState["CLEAR"].ToString();
                        cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtValue.ClientID + "','" + hinhSiteIDs.ClientID + "');");
                        cmdClear.Attributes.Add("onclick", "javascript:return ClearSites('" + txtValue.ClientID + "','" + hinhSiteIDs.ClientID + "');");
                        cmdSelectSites.Visible = true;
                        cmdClear.Visible = true;
                    }
                    else
                    {
                        cmdSelectSites.Visible = false;
                        cmdClear.Visible = false;
                    }

                    txtFilter.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));
                    cboDataType.SelectedValue = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DATATYPE"));
                    cboOperator.SelectedValue = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OPERATORVALUE"));
                    txtValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDVALUE"));
                    hinhParameterID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REPORTPARAMETERID"));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objReport != null)
                {
                    objReport = null;
                }
            }
        }

        #region UpdateReportFilter

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateReportFilter
       Description   : This Method is used to update the report filter values
       Author        : R.SaravanaPerumal
       Arguments     : pstrTrialName,strReportDefName,strGenReportFileName
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */

        private void UpdateReportFilter(string pstrTrialName, string strReportDefName, string strGenReportFileName)
        {
            string strSQL = string.Empty;
            string strDataType = string.Empty;
            string strParameterId = string.Empty;
            string strOperator = string.Empty;
            string strValue = string.Empty;
            int intQueryStatus = 0;
            StringBuilder strReportQuery = null;
            DBHelper objDBHelper = null;
            IDbConnection dconReport = null;
            IDbTransaction dtrReport = null;

            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                strReportQuery = new StringBuilder();
                objDBHelper = new DBHelper(pstrTrialName);
                dconReport = objDBHelper.GetConnObject();
                dtrReport = dconReport.BeginTransaction();

                strSQL = "UPDATE REPORTSCHEDULEINFODTLS SET FIELDVALUE = NULL,FIELDTYPE = '0',OPERATORVALUE = 0 WHERE REPORTID = " + intReportID;
                intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);

                foreach (GridViewRow dbgGridRow in dbgReportFilter.Rows)
                {
                    DropDownList cboDataType = (DropDownList)dbgGridRow.FindControl("cboDataType");
                    strDataType = cboDataType.SelectedValue;

                    DropDownList cboOperator = (DropDownList)dbgGridRow.FindControl("cboOperator");
                    strOperator = cboOperator.SelectedValue;

                    HiddenField hinhParameterID = (HiddenField)dbgGridRow.FindControl("hinhParameterID");
                    strParameterId = hinhParameterID.Value;

                    TextBox txtValue = (TextBox)dbgGridRow.FindControl("txtValue");
                    strValue = txtValue.Text;

                    strSQL = "UPDATE REPORTSCHEDULEINFODTLS SET OPERATORVALUE = '" + cboOperator.SelectedValue.ToString() + "' , FIELDVALUE = '" + txtValue.Text.ToString() + "',FIELDTYPE = '" + cboDataType.SelectedValue + "' WHERE REPORTID = " + intReportID + " AND REPORTPARAMETERID = " + strParameterId;
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                }

                // Inserting into Repview

                strReportQuery.Append("INSERT INTO REPORTVIEWS(GENREPORTID,REPORTID,REPORTNAME,FILENAME,TIMESTAMP,ISDELETED) VALUES ");

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strReportQuery.Append("(GENREPORTID_SEQ.NEXTVAL,");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    string strSQLNextVal = "SELECT NEXT VALUE FOR GENREPORTID_SEQ";
                    int intNextVal = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQLNextVal));
                    strReportQuery.Append("(" + intNextVal + ",");
                }

                strReportQuery.Append(intReportID + ",");
                strReportQuery.Append("'" + strReportDefName + "',");
                strReportQuery.Append("'" + strGenReportFileName + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strReportQuery.Append("TO_DATE('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),0)");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strReportQuery.Append("CONVERT(DATETIME,'" + strUTCDateTime + "'),0)");

                intQueryStatus = objDBHelper.ExecuteNonQuery(strReportQuery.ToString(), dtrReport);

                dtrReport.Commit();

            }
            catch (Exception ex)
            {
                dtrReport.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (strReportQuery != null)
                {
                    strReportQuery = null;
                }
                if (dconReport != null)
                {
                    dconReport = null;
                }
                if (dtrReport != null)
                {
                    dtrReport = null;
                }
            }
        }
        #endregion

        #region GetFilterValues
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetFilterValues
       Description   : This Method is used to get the filter values
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : string
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public string GetFilterValues()
        {
            StringBuilder strAppendFilterValue = null;
            try
            {
                strAppendFilterValue = new StringBuilder();
                foreach (GridViewRow dbgGridRow in dbgReportFilter.Rows)
                {
                    TextBox txtValue = (TextBox)dbgGridRow.FindControl("txtValue");
                    TextBox txtFilter = (TextBox)dbgGridRow.FindControl("txtFilter");
                    DropDownList cboDataType = (DropDownList)dbgGridRow.FindControl("cboDataType");
                    DropDownList cboOperator = (DropDownList)dbgGridRow.FindControl("cboOperator");
                    string[] strarrSites;
                    if (txtValue.Text != string.Empty)
                    {

                        if (txtValue.Text.IndexOf(',') > 0)
                        {
                            strarrSites = txtValue.Text.Split(',');
                            strAppendFilterValue.Append("(");
                            for (int i = 0; i < strarrSites.Length; i++)
                            {
                                strAppendFilterValue.Append("{" + txtFilter.Text.ToString() + "} = '" + strarrSites[i].ToString() + "'");
                                if (i + 1 != strarrSites.Length)
                                    strAppendFilterValue.Append(" OR ");
                            }
                            strAppendFilterValue.Append(")");
                            strAppendFilterValue.Append(" and ");

                        }
                        else
                        {
                            strAppendFilterValue.Append("{" + txtFilter.Text.ToString() + "}");
                            if (cboDataType.SelectedValue == "3")
                            {
                                strAppendFilterValue.Append(cboOperator.SelectedValue.ToString());
                                if (txtValue.Text.IndexOf('/') > 0)
                                {
                                    string[] strarrDate = null;
                                    strarrDate = txtValue.Text.Split('/');
                                    strAppendFilterValue.Append("Date(" + strarrDate[2].ToString() + "," + strarrDate[0].ToString() + "," + strarrDate[1].ToString() + ") ");
                                }                             
                            }
                            else
                            {
                                strAppendFilterValue.Append(cboOperator.SelectedValue.ToString());
                                if (cboDataType.SelectedValue == "1")
                                {
                                    strAppendFilterValue.Append(txtValue.Text.ToString());
                                }
                                else
                                {
                                    strAppendFilterValue.Append("'" + txtValue.Text.ToString() + "'");
                                }
                            }
                            strAppendFilterValue.Append(" and ");

                        }
                    }
                }
                strAppendFilterValue.Append("{REPORTSCHEDULEVIEW.REPORTID}=" + Convert.ToInt32(intReportID));
                return strAppendFilterValue.ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return "";
            }
            finally
            {

            }
        }
        #endregion




        protected void cmdGenerateReport_Click(object sender, EventArgs e)
        {
            RefreshReport();
        }


        private void RefreshReport()
        {
            DataTable dtblReportDetails = null;
            DBHelper objDBHelper = null;
            string strFileLoadPath = string.Empty;
            string strFileGenName = string.Empty;
            string strSQL = string.Empty;
            Report objReport = null;
            try
            {
                lblErrorMessage.Visible = false;
                dtblReportDetails = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                objReport = new Report();
                cboFormat.SelectedValue = "Select";
                strSQL = "SELECT REPORTDEFNNAME,RPTFILENAME FROM REPORTDEFINITIONS WHERE REPORTDEFNID = " + intReportDefnID;
                dtblReportDetails = objDBHelper.FillDataTable(strSQL);
                objReport.GenerateReportFile(strTrialName, strLoginID, "0", "", GetFilterValues(), Convert.ToString(intReportDefnID), dtblReportDetails.Rows[0]["REPORTDEFNNAME"].ToString(), dtblReportDetails.Rows[0]["RPTFILENAME"].ToString(), Session["Language"].ToString(), Convert.ToString(intReportID), "APP", ref strFileLoadPath, ref strFileGenName);
                UpdateReportFilter(strTrialName, dtblReportDetails.Rows[0]["REPORTDEFNNAME"].ToString(), strFileGenName);
                ViewState["FilePath"] = strFileLoadPath;
                plcHolder.Controls.Add(new LiteralControl("<iframe width='1250' height='350' src=../ViewFile.aspx?FromPage=Reports&FilePath=" + Server.UrlEncode(strFileLoadPath) + "></iframe>"));
            }
            catch (Exception ex)
            {

                if (ex.ToString().IndexOf("formula") > 0)
                {
                    lblErrorMessage.Text = ViewState["ERRORINFILTER"].ToString();

                    lblErrorMessage.Visible = true;
                }
                else
                {
                    AccLogHandler.LogException(strTrialName, ex);
                }
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objReport != null)
                {
                    objReport = null;
                }
                if (dtblReportDetails != null)
                {
                    dtblReportDetails.Dispose();
                }
            }
        }


        protected void cmdExport_Click(object sender, EventArgs e)
        {
            string strFileLoadPath = string.Empty;
            string strFileGenName = string.Empty;
            string strSQL = string.Empty;
            bool blnStatus = false;
            DataTable dtblReportDetails = null;
            DBHelper objDBHelper = null;
            Report objReport = null;
            try
            {
                dtblReportDetails = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                objReport = new Report();
                strSQL = "SELECT REPORTDEFNNAME,RPTFILENAME FROM REPORTDEFINITIONS WHERE REPORTDEFNID = " + intReportDefnID;
                dtblReportDetails = objDBHelper.FillDataTable(strSQL);
                objReport.GenerateReportFile(strTrialName, strLoginID, "1", cboFormat.SelectedValue.ToString(), GetFilterValues(), Convert.ToString(intReportDefnID), dtblReportDetails.Rows[0]["REPORTDEFNNAME"].ToString(), dtblReportDetails.Rows[0]["RPTFILENAME"].ToString(), Session["Language"].ToString(), Convert.ToString(intReportID), "APP", ref strFileLoadPath, ref strFileGenName);
                UpdateReportFilter(strTrialName, dtblReportDetails.Rows[0]["REPORTDEFNNAME"].ToString(), strFileGenName);
                blnStatus = true;
            }
            catch (Exception ex)
            {
                blnStatus = false;

                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (dtblReportDetails != null)
                {
                    dtblReportDetails.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objReport != null)
                {
                    objReport = null;
                }
                if (blnStatus)
                {
                    hinhFilePath.Value = Server.UrlEncode(strFileLoadPath);
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:DownloadFile();", true);
                    RefreshReport();
                }
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportList.aspx");
        }

    }
}