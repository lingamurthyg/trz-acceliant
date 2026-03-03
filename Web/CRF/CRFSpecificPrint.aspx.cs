/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : CRFPrint.aspx.cs
Type : User Interface 
Description : This class is used to Print CRF Specific Print Report
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 24-Jul-2013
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
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Data;
using Acceliant.EventHandler;

namespace Acceliant.CRF
{
    public partial class CRFSpecificPrint : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
   
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                Initialize();
                Localization();
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }

                if (!IsPostBack)
                {
                    GetCRFSpecificTemplate();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description   : This method is used to Initialize all the entry level variables and controls
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                if (Request.QueryString["CRFOBJECTID"] != null)
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();
                if (Request.QueryString["SUBJECTINITIAL"] != null)
                    ViewState["SUBJECTINITIAL"] = Request.QueryString["SUBJECTINITIAL"].ToString();
                if (Request.QueryString["SUBJECTID"] != null)
                    ViewState["SUBJECTID"] = Request.QueryString["SUBJECTID"].ToString();
                if (Request.QueryString["SITETYPE"] != null)
                    ViewState["SITETYPE"] = Request.QueryString["SITETYPE"].ToString();
                if (Request.QueryString["SECTIONID"] != null)
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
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
                string[] strarrResourceId = new string[17];
                strarrResourceId[0] = "RES_LBL_CRFPRINT_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_PRINT";
                strarrResourceId[2] = "RES_LBL_CANCEL";
                strarrResourceId[3] = "RES_BTN_SUBJECTID";
                strarrResourceId[4] = "RES_LBL_CRFPRNTPREVW_TRLNAME";
                strarrResourceId[5] = "RES_LBL_INITIALS";
                strarrResourceId[6] = "RES_LBL_CRFPRINT_SECNOTDEFND";
                strarrResourceId[7] = "RES_LBL_CRFPRINT_AVAILTMPLTS";
                strarrResourceId[8] = "RES_LBL_FIELD";
                strarrResourceId[9] = "RES_LBL_VALUE";
                strarrResourceId[10] = "RES_LBL_NUMERIC";
                strarrResourceId[11] = "RES_LBL_TEXT";
                strarrResourceId[12] = "RES_LBL_RPTDATE";
                strarrResourceId[13] = "RES_LBL_SELECT";
                strarrResourceId[14] = "RES_LBL_FILTERSOPTIONAL";
                strarrResourceId[15] = "RES_LBL_FIELD";
                strarrResourceId[16] = "RES_LBL_VALUE";
                
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblPrintCRFOption.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdPrint.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblSubjectID.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : " + ViewState["SUBJECTID"].ToString();
                lblClinicalName.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblInitials.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblAvailableTemplates.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblDBClinicalName.Text = strTrialName;
                lblDBInitial.Text = ViewState["SUBJECTINITIAL"].ToString();
                lblNoDefinitionFound.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["SELECT"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["NUMERIC"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["TEXT"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["DATE"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblFilterOptional.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["LBLFIELD"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["LBLVALUE"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblFilterOptional.Visible = false;
                dbgReportFilter.Visible = false;

  
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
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

        #region GetReportTemplatesForSection

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCRFSpecificTemplate
        Description   : This Method is used to get the available report template for the section
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetCRFSpecificTemplate()
        {
            DataTable dtblReportTemplates = null;
            try
            {
                dtblReportTemplates = new DataTable();
                GetCRFSpecificTemplate(strTrialName, ViewState["SECTIONID"].ToString(), ref dtblReportTemplates);
                if (dtblReportTemplates.Rows.Count > 0)
                {
                    DataRow drow = dtblReportTemplates.NewRow();
                    dtblReportTemplates.Rows.InsertAt(drow, 0);
                    dtblReportTemplates.Rows[0]["RPTFILENAME"] = ViewState["SELECT"].ToString();
                    dtblReportTemplates.Rows[0]["CRFRPTDEFNID"] = "0";
                    dtblReportTemplates.AcceptChanges();
                    cboTemplates.DataSource = dtblReportTemplates;
                    cboTemplates.DataTextField = "RPTFILENAME";
                    cboTemplates.DataValueField = "CRFRPTDEFNID";
                    cboTemplates.DataBind();
                    pnlNoDefinition.Visible = false;
                }
                else
                {
                    pnlTemplates.Visible = false;
                    pnlNoDefinition.Visible = true;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (dtblReportTemplates != null)
                {
                    dtblReportTemplates.Dispose();
                }
            }
        }

        #endregion

        #region GetCRFSpecificFilter
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCRFSpecificFilter
        Description   : This Method is used to get the filter values for the report template of the section
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetCRFSpecificFilter(string pstrReportDefId)
        {
            DataTable dtblReportFilter = null;
            try
            {
                dtblReportFilter = new DataTable();
                GetCRFSpecificFilter(strTrialName, pstrReportDefId, ref dtblReportFilter);
                if (dtblReportFilter.Rows.Count > 0)
                {
                    dbgReportFilter.DataSource = dtblReportFilter;
                    dbgReportFilter.DataBind();
                    dbgReportFilter.Visible = true;
                    lblFilterOptional.Visible = true;
                }
               
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (dtblReportFilter != null)
                {
                    dtblReportFilter.Dispose();
                }
            }
        }

        #endregion


        protected void dbgReportFilter_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            DBHelper objDBHelper = null;
            Report objReport = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                objReport = new CoreLibrary.Report();
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblField = (Label)e.Row.Cells[0].FindControl("lblField");
                    TextBox txtFilter = (TextBox)e.Row.Cells[1].FindControl("txtFilter");
                    DropDownList cboDataType = (DropDownList)e.Row.Cells[2].FindControl("cboDataType");
                    DropDownList cboOperator = (DropDownList)e.Row.Cells[3].FindControl("cboOperator");
                    Label lblValue = (Label)e.Row.Cells[4].FindControl("lblValue");
                    TextBox txtValue = (TextBox)e.Row.Cells[5].FindControl("txtValue");
                    HiddenField hinhParameterID = (HiddenField)e.Row.Cells[1].FindControl("hinhParameterID");
                    objReport.FillOperatorAndDataType(cboDataType,cboOperator, ViewState["NUMERIC"].ToString(), ViewState["TEXT"].ToString(), ViewState["DATE"].ToString());
                    lblField.Text = ViewState["LBLFIELD"].ToString() + " : " + (e.Row.RowIndex + 1);
                    lblValue.Text = ViewState["LBLVALUE"].ToString();
                    txtFilter.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));
                    hinhParameterID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFRPTPARAMETERID"));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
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
            }
        }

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
            string strValue = string.Empty;
            try
            {
                strAppendFilterValue = new StringBuilder();
                foreach (GridViewRow dbgGridRow in dbgReportFilter.Rows)
                {
                    TextBox txtValue = (TextBox)dbgGridRow.FindControl("txtValue");
                    TextBox txtFilter = (TextBox)dbgGridRow.FindControl("txtFilter");
                    DropDownList cboDataType = (DropDownList)dbgGridRow.FindControl("cboDataType");
                    DropDownList cboOperator = (DropDownList)dbgGridRow.FindControl("cboOperator");
                    if (txtValue.Text != string.Empty)
                    {
                        strAppendFilterValue.Append("{" + txtFilter.Text.ToString() + "}");
                        if (cboDataType.SelectedValue == "3")
                        {
                            string[] strarrDate = null;
                            strarrDate = txtValue.Text.Split('/');
                            strAppendFilterValue.Append("=Date(" + strarrDate[2].ToString() + "," + strarrDate[0].ToString() + "," + strarrDate[1].ToString() + ") ");
                        }
                        else
                        {
                            strAppendFilterValue.Append(cboOperator.SelectedValue.ToString());
                            strAppendFilterValue.Append("'" + txtValue.Text.ToString() + "'");
                            strAppendFilterValue.Append(" AND ");

                        }
                    }
                }
                if (strAppendFilterValue.ToString().IndexOf("AND") > 0)
                    return strAppendFilterValue.ToString().Remove(strAppendFilterValue.ToString().Length - 4);
                else
                    return strAppendFilterValue.ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
                return "";
            }
            finally
            {
                
            }
        }
        #endregion

        protected void cmdPrint_Click(object sender, EventArgs e)
        {
            dbgReportFilter.Visible = true;
            string strFileLoadPath = string.Empty;
            string strFileGenName = string.Empty;
            Report objReport = null;
            try
            {
                objReport = new Report();
                objReport.GenerateReportFile(strTrialName,strLoginID, "0", "CRFSpecific", GetFilterValues(), ViewState["REPORTDEFID"].ToString(), "", ViewState["REPORTFILENAME"].ToString(), Session["Language"].ToString(), "", "APP", ref strFileLoadPath, ref strFileGenName);
                plcHolder.Controls.Add(new LiteralControl("<iframe width='750' height='450' src=../ViewFile.aspx?FromPage=Reports&FilePath=" + Server.UrlEncode(strFileLoadPath) + "></iframe>"));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objReport != null)
                {
                    objReport = null;
                }
            }
        }

        protected void cboTemplates_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                GetCRFSpecificFilter(cboTemplates.SelectedValue);
                ViewState["REPORTFILENAME"] = cboTemplates.SelectedItem.Text;
                ViewState["REPORTDEFID"] = cboTemplates.SelectedValue;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCRFSpecificFilter
        Description   : This Method is used to get the filter values
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void GetCRFSpecificFilter(string pstrTrialName, string pstrReportDefId, ref DataTable dtblFilter)
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT CRFRPTPARAMETERID,FIELDNAME,FIELDTYPE FROM CRFREPORTDEFINITIONSDTLS WHERE CRFRPTDEFNID = " + pstrReportDefId;
                dtblFilter = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }

            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCRFSpecificTemplate
        Description   : This Method is used to get the available report template for the section
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */

        private void GetCRFSpecificTemplate(string pstrTrialName, string pstrSecionId, ref DataTable dtblTemplates)
        {
            DBHelper objDBHelper = null;
            string strSQL = string.Empty;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT CRFRPTDEFNID,CRFRPTDEFNNAME,RPTFILENAME,FILEDESC,ISMRETEMPLATE,VIEWNAME FROM CRFREPORTDEFINITIONS WHERE SECTIONID = " + pstrSecionId;
                dtblTemplates = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }
      
    }
}