/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : PrintUserList.aspx.cs
Type : User Interface 
Description : Thsi page is used to print queries (Converting the selected queries into PDF/WORd format files in the selected report format)
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 24-jun-2013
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

namespace Acceliant.Queries
{
    public partial class BulkFax : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    ShowReportTemplates();
                }
                cmdSelectSite.Attributes.Add("onclick", "javascript:return openSiteWindow('" + txtSiteID.ClientID + "','" + hinhSiteIDs.ClientID + "')");
                txtSiteID.Attributes.Add("onkeydown", "AllowOnlyArrowKey();");
                txtSubjectID.Attributes.Add("readonly", "readonly");
                radFaxAll.Attributes.Add("onchange", "javascript:return TextEnable();");
                radFaxOneSubject.Attributes.Add("onchange", "javascript:return TextEnable();");
                radFaxSites.Attributes.Add("onchange", "javascript:return TextEnable();");
                cmdClear.Attributes.Add("onclick", "javascript:return ClearSite('" + Convert.ToString(ViewState["ClearMessage"]) + "','" + Convert.ToString(ViewState["ClearConfirmation"]) + "');");
                cmdSubmit.Attributes.Add("onclick", "javascript:return Validate('" + Convert.ToString(ViewState["strMsgEnterSubjectID"]) + "','" + Convert.ToString(ViewState["strMsgSpecialCharacterInSubjectID"]) + "','" + Convert.ToString(ViewState["RES_MSG_BFAX_SELSITE"]) + "','" + Convert.ToString(ViewState["RES_MSG_BFAX_FXQRIES"]) + "');");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowReportTemplates
        Description : To show avaialble report template
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ShowReportTemplates()
        {
            try
            {
                DBQuery objDBQuery = new DBQuery();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                cboReportTemplate.DataSource = objDBQuery.ShowReportTemplates(strTrialName);
                cboReportTemplate.DataTextField = "RPTFILENAME";
                cboReportTemplate.DataValueField = "RPTFILENAME";
                cboReportTemplate.DataBind();
            }
            catch (Exception ExShowReportTemplates)
            {
                AccLogHandler.LogPageException(strTrialName, ExShowReportTemplates);
            }
            finally
            {
            }
        }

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
                hinhCloseWindow.Value = "0";
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogPageException(strTrialName, exInitialize);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            string lstrSelectQuery = string.Empty;
            try
            {
                DBQuery objDBQuery = new DBQuery();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[27];
                strarrResourceId[0] = "RES_LBL_BFAX_PAGE_HEADER";
                strarrResourceId[1] = "RES_SELTEMPLATE_PAGE_MSG";
                strarrResourceId[2] = "RES_LBL_BFAX_BUFAX";
                strarrResourceId[3] = "RES_LBL_BFAX_CHOSE";
                strarrResourceId[4] = "RES_RAD_BFAX_FXALLQR";
                strarrResourceId[5] = "RES_RAD_BFAX_FXONEQR";
                strarrResourceId[6] = "RES_LBL_SUBJECTID";
                strarrResourceId[7] = "RES_RRUN_ENTER";
                strarrResourceId[8] = "RES_RAD_BFAX_FXQRALL";
                strarrResourceId[9] = "RES_LBL_RPTSUBJECTS";
                strarrResourceId[10] = "RES_RAD_BFAX_FXONEQR_II";
                strarrResourceId[11] = "RES_LBL_BFAX_SELSITEID";
                strarrResourceId[12] = "RES_TRMLIST_SITID";
                strarrResourceId[13] = "RES_BTN_SELECTSITEORSITES";
                strarrResourceId[14] = "RES_LBL_CLEAR";
                strarrResourceId[15] = "RES_BTN_SUBMIT";
                strarrResourceId[16] = "RES_LBL_CANCEL";
                strarrResourceId[17] = "RES_MSG_BFAX_NOSTCLERNCE";
                strarrResourceId[18] = "RES_MSG_BFAX_INTCLRSITE";
                strarrResourceId[19] = "RES_MSG_NOSPECIALCHARINSUBJECTID";
                strarrResourceId[20] = "RES_MSG_BFAX_SELOPT";
                strarrResourceId[21] = "RES_RRUN_ALRT_SELOPT_II";
                strarrResourceId[22] = "RES_RRUN_SELIDNOTFOUND_I";
                strarrResourceId[23] = "RES_RRUN_SELIDNOTFOUND_II";
                strarrResourceId[24] = "RES_LBL_RPTSUBJECT";
                strarrResourceId[25] = "RES_MSG_BFAX_SELSITE";
                strarrResourceId[26] = "RES_MSG_BFAX_FXQRIES";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblSelectReportTemplate.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblChoose.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();

                radFaxAll.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                radFaxOneSubject.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[24]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[6]["RESOURCEVALUE"].ToString()+":";
                radFaxSites.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[9]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[10]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblSite.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdSelectSite.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdClear.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["ClearMessage"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["ClearConfirmation"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_NOSPECIALCHARINSUBJECTID"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_BFAX_SELOPT"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_RRUN_ALRT_SELOPT_II"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["SubjectNotAssociated"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[24]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_BFAX_SELSITE"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_BFAX_FXQRIES"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["strMsgEnterSubjectID"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["strMsgSpecialCharacterInSubjectID"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, exLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SubmitBulkFax
        Description : This Method is used to submit bulk fax based on the selection
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool SubmitBulkFax()
        {
            int lintFaxType = 2;
            string lstrSelecteReport = string.Empty;
            string lstrSiteorSubjectorQueryIDs = string.Empty;
            bool lblnReturn = true;
            try
            {
                DBQuery objDBQuery = new DBQuery();
                if (radFaxAll.Checked)
                {
                    lintFaxType = 2;
                }
                else if (radFaxSites.Checked)
                {
                    lintFaxType = 3;
                    lstrSiteorSubjectorQueryIDs = hinhSiteIDs.Value.Trim();
                }
                else if (radFaxOneSubject.Checked)
                {
                    lintFaxType = 4;
                    lstrSiteorSubjectorQueryIDs = txtSubjectID.Text.Trim();
                    string lstrSubjectCount = objDBQuery.IsAssociatedSubject(strTrialName, strLoginID, txtSubjectID.Text.Trim());
                    if (Convert.ToInt32(lstrSubjectCount) == 0)
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = Convert.ToString(ViewState["SubjectNotAssociated"]);
                        lblnReturn = false;
                    }
                }
                lstrSelecteReport = cboReportTemplate.SelectedValue;
                if (lblnReturn)
                {
                    objDBQuery.SendFaxInfoToQueue(strTrialName, strLoginID, strLanguage, lintFaxType, lstrSelecteReport, lstrSiteorSubjectorQueryIDs);
                    lblnReturn = true;
                }
            }
            catch (Exception ExSubmitBulkFax)
            {
                lblnReturn = false;
                AccLogHandler.LogPageException(strTrialName, ExSubmitBulkFax);
            }
            return lblnReturn;
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool lblnReturn = SubmitBulkFax();
            if (lblnReturn)
            {
                lblMessage.Visible = true;
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_BFAX_FXQRIES"]);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Queries/QueryList.aspx?PageSelected=Sites&SearchValue=ALL");
        }
    }
}