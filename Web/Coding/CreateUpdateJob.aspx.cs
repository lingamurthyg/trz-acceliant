/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : CreateUpdateJob.aspx.cs
Type : Coding Interface 
Description : This page is used to Create/Update the job.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 16-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version  Date           Author          Change Description
0.01    12-Aug-2013     SaranyaDevi     Code Review comments fixed
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;
using System.IO;
namespace Acceliant.Coding
{
    public partial class CreateUpdateJob : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;
        string strMode = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strPacePath = string.Empty;
        string strXMLRequest = string.Empty;
        string strXMLPaceResponse = string.Empty;
        string filecontent = string.Empty;
        string strReponseStatus = string.Empty;
        public string strAlertDay = string.Empty;
        string lstrCodingEngine = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            Localization();
        }
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                strMode = Convert.ToString(ViewState["Mode"]);
                if (Request.QueryString["JobID"] != null)
                    ViewState["JobID"] = Request.QueryString["JobID"].ToString();
                hinhJobID.Value = Convert.ToString(ViewState["JobID"]);
                if (Request.QueryString["DictID"] != null)
                    ViewState["DictID"] = Request.QueryString["DictID"].ToString();
                hinhDictID.Value = Convert.ToString(ViewState["DictID"]);


                rbOnDemand.Attributes.Add("onclick", "javascript:return OnDemand('" + rbOnDemand.ClientID + "')");
                rbRecurring.Attributes.Add("onclick", "javascript:return Recurring('" + rbRecurring.ClientID + "')");
                radDaily.Attributes.Add("onclick", "javascript:return Daily('" + radDaily.ClientID + "')");
                radWeekly.Attributes.Add("onclick", "javascript:return Weekly('" + radWeekly.ClientID + "')");
                radMonthly.Attributes.Add("onclick", "javascript:return Monthly('" + radMonthly.ClientID + "')");
                cmdSelectSite.Attributes.Add("onclick", "javascript:return SelectSite('" + txtSiteID.ClientID + "','" + hinhSiteID.ClientID + "')");
                txtSiteID.Attributes.Add("readonly", "readonly");
                this.txtStartDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtDay.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                //E=Edit Mode
                if (strMode == "E")
                {
                    cmdCreate.Visible = false;
                    cmdSave.Visible = true;
                    lblSite.Visible = true;
                    txtSiteID.Visible = false;
                    cmdSelectSite.Visible = false;
                    cmdResetSite.Visible = false;
                    pnlDeleteTerms.Visible = false;
                    //pnlDate.Visible = false;
                    //if (rbRecurring.Checked == true)
                    //    pnlDate.Visible = true;         
                    if (!IsPostBack)
                    {
                        GetJobInfo();
                    }
                }
                else
                {
                    cmdCreate.Visible = true;
                    cmdSave.Visible = false;
                    lblSite.Visible = false;
                    txtSiteID.Visible = true;
                    pnlDeleteTerms.Visible = true;
                    cboStatus.Enabled = false;
                    //pnlDate.Visible = false;
                    //if (rbRecurring.Checked == true)
                    //    pnlDate.Visible = true;                  
                    if (!IsPostBack)
                    {
                        GetCodedSections();
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:HideRecurring('Hide');", true);
                    }
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
            }
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                #region "Labels"
                string[] strarrResourceIDs = new string[43];
                strarrResourceIDs[0] = "RES_BTN_JOBLST_SCHMODJOBS";
                strarrResourceIDs[1] = "RES_LBL_MODJOBS_PAGE_HEADER";
                strarrResourceIDs[2] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceIDs[3] = "RES_LBL_CREATE";
                strarrResourceIDs[4] = "RES_LBL_SAVE";
                strarrResourceIDs[5] = "RES_LBL_CANCEL";
                strarrResourceIDs[6] = "RES_TBL_COLHDR_NAME";
                strarrResourceIDs[7] = "RES_LBL_QUERYHIST_DESC";
                strarrResourceIDs[8] = "RES_LBL_STATUS";
                strarrResourceIDs[9] = "RES_LBL_SCHJOBS_DELITEM";
                strarrResourceIDs[10] = "RES_TRMLIST_SITID";
                strarrResourceIDs[11] = "RES_LBL_SUBJECTID";
                strarrResourceIDs[12] = "RES_LBL_MODJOBS_CONFLEVEL";
                strarrResourceIDs[13] = "RES_LBL_MODJOBS_FREQ";
                strarrResourceIDs[14] = "RES_LBL_MODJOBS_ONDMND";
                strarrResourceIDs[15] = "RES_LBL_MODJOBS_RECUR";
                strarrResourceIDs[16] = "RES_BTN_RECURRING";
                strarrResourceIDs[17] = "RES_LBL_STARTDATE";
                strarrResourceIDs[18] = "RES_LBL_MODJOBS_TIME";
                strarrResourceIDs[19] = "RES_LBL_MODJOBS_DAILY";
                strarrResourceIDs[20] = "RES_LBL_MODJOBS_WKLY";
                strarrResourceIDs[21] = "RES_LBL_SCHJOBS_MNTLY";
                strarrResourceIDs[22] = "RES_LBL_SCHJOBS_DAY";
                strarrResourceIDs[23] = "RES_LBL_MODJOBS_EVTYMON";
                strarrResourceIDs[24] = "RES_LBL_SCHJOBS_UPDCRF";
                strarrResourceIDs[25] = "RES_LBL_MODJOBS_PRVSNLCODE";
                strarrResourceIDs[26] = "RES_LBL_MODJOBS_CMPLTCODE";
                strarrResourceIDs[27] = "RES_LBL_MODJOBS_DICTNRY";
                strarrResourceIDs[28] = "RES_LBL_MODJOBS_SUGGST";
                strarrResourceIDs[29] = "RES_LBL_MODJOBS_MANCODE";
                strarrResourceIDs[30] = "RES_LBL_MODJOBS_AUTOENCODE";
                strarrResourceIDs[31] = "RES_LBL_MODJOBS_SECCODE";
                strarrResourceIDs[32] = "RES_LBL_SCHJOBS_APPROXJB";
                strarrResourceIDs[33] = "RES_LBL_WEEKDAYS_SUNDAY";
                strarrResourceIDs[34] = "RES_LBL_WEEKDAYS_MONDAY";
                strarrResourceIDs[35] = "RES_LBL_WEEKDAYS_TUESDAY";
                strarrResourceIDs[36] = "RES_LBL_WEEKDAYS_WEDNESDAY";
                strarrResourceIDs[37] = "RES_LBL_WEEKDAYS_THURSDAY";
                strarrResourceIDs[38] = "RES_LBL_WEEKDAYS_FRIDAY";
                strarrResourceIDs[39] = "RES_LBL_WEEKDAYS_SATURDAY";
                strarrResourceIDs[40] = "RES_LBL_SELECTSITES";
                strarrResourceIDs[41] = "RES_LBL_JOBDETAILS";
                strarrResourceIDs[42] = "RES_LBL_RESET";
                //strarrResourceIDs[0] = "RES_LBL_ACTIVE";
                //strarrResourceIDs[0] = "RES_LBL_SUSPENDED";
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);
                if (strMode == "")
                {
                    lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    lblHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                }
                lblMandatory.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdSave.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblName.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblStatus.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblDeleteTerms.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblSiteID.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblSubjectID.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblConfidenceLevel.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblRenewalFrequency.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                rbOnDemand.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                rbRecurring.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                lblIfRecurringStart.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                lblTime.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                radDaily.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                radWeekly.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                radMonthly.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                lblDay.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                lblDayOfeveryMonth.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                lblUpdateCRF.Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                chkCodingProvisional.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                chkCodingComplete.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                lblDictionary.Text = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                lblSuggestion.Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                lblManualCoding.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                lblEncoder.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                lblSectionTerms.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                lblApproximateTerms.Text = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                chkSunday.Text = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                chkMonday.Text = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                chkTuesday.Text = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                chkWednesday.Text = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                chkThursday.Text = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                chkFriday.Text = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                chkSaturday.Text = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                cmdSelectSite.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                lblSiteDetails.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                cmdResetSite.Text = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                #endregion "Labels"
                #region "Error message"

                string[] strarrErrResourceIDs = new string[14];
                strarrErrResourceIDs[0] = "RES_MSG_SCHJOBS_NOEMPTY";
                strarrErrResourceIDs[1] = "RES_MSG_SCHJOBS_INVJOB";
                strarrErrResourceIDs[2] = "RES_MSG_SCHJOBS_VALDESC";
                strarrErrResourceIDs[3] = "RES_MSG_SCHJOBS_MAXVAL";
                strarrErrResourceIDs[4] = "RES_MSG_SCHJOBS_NUMRIC";
                strarrErrResourceIDs[5] = "RES_MSG_MODJOBS_CRFNOEMPTY";
                strarrErrResourceIDs[6] = "RES_MSG_MODJOBS_INPSTARTDT";
                strarrErrResourceIDs[7] = "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS";
                strarrErrResourceIDs[8] = "RES_MSG_SELECTATLEASTONEDAY";
                strarrErrResourceIDs[9] = "RES_MSG_SELECTTHEDAY";
                strarrErrResourceIDs[10] = "RES_MSG_INVALIDSUBJECTIDENTERED";
                strarrErrResourceIDs[11] = "RES_MSG_DICTIONARYSELECTION";
                strarrErrResourceIDs[12] = "RES_MSG_SAMEDICTIONARYSELECTION";
                strarrErrResourceIDs[13] = "RES_MSG_DAY";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrErrResourceIDs);
                hinhErrorMsg.Value = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                hinhErrorDescription.Value = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                hinhApproximateTerms.Value = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["StartDateErrorMsg"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                hinhDayErrmsg.Value = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_INVALIDSUBJECTIDENTERED"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_DICTIONARYSELECTION"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                hinhStartDateErrmsg.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SAMEDICTIONARYSELECTION"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                strAlertDay = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                #endregion "Error message"

                DateTime dt = DateTime.Today;
                hinhDate.Value = dt.ToString("MM/dd/yyyy");
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        private void GetCodedSections()
        {
            DataTable dtblCodedSections = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            string strContentFormat = string.Empty;
            string strContentFormat1 = string.Empty;
            string strSQL = string.Empty;
            DataTable dtblSuggestionStatus = null;
            DataTable dtblManualStatua = null;
            DataTable dtblDictionary = null;
            string strDictName = string.Empty;
            string strStatus = string.Empty;
            string strManualStatus = string.Empty;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT DISTINCT(DICTID),DICTNAME,DICT_CLASS,DICT_CODE FROM CODEDTERMS ORDER BY DICTID");
                objDBHelper = new DBHelper(strTrialName);
                dtblDictionary = new DataTable();
                dtblDictionary = objDBHelper.FillDataTable(strQuery.ToString());
                hinhDefaultDictID.Value = dtblDictionary.Rows[0]["DICTID"].ToString();

                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT DISTINCT SECTIONID, SECTIONID ||'^'||DICTID || '^' ||DICTNAME AS VALUE,SECTIONNAME || '.' || DICTNAME AS LISTS FROM CODEDTERMS ORDER BY SECTIONID");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("SELECT DISTINCT SECTIONID,CAST(SECTIONID AS NVARCHAR) + '^' + CAST(DICTID AS NVARCHAR) + '^' + CAST(DICTNAME AS NVARCHAR) AS VALUE,CAST(SECTIONNAME AS NVARCHAR) + '.' + CAST(DICTNAME AS NVARCHAR) AS LISTS FROM CODEDTERMS ORDER BY SECTIONID");
                }
                dtblCodedSections = new DataTable();
                dtblCodedSections = objDBHelper.FillDataTable(strQuery.ToString());
                chkSectionsList.DataSource = dtblCodedSections;
                chkSectionsList.DataTextField = "LISTS";
                chkSectionsList.DataValueField = "VALUE";
                chkSectionsList.DataBind();

                dtblCodedSections.Dispose();
                if (strMode != "E")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT DISTINCT(DICTID),DICTNAME,DICT_CLASS,DICT_CODE FROM CODEDTERMS ORDER BY DICTID");
                    dtblCodedSections = new DataTable();
                    dtblCodedSections = objDBHelper.FillDataTable(strQuery.ToString());
                    string SuggestionName = string.Empty;

                    for (int dict = 0; dict < dtblCodedSections.Rows.Count; dict++)
                    {

                        strContentFormat = "<tr><td width='20%' align='left' class='field-text'>";
                        strContentFormat = strContentFormat + dtblCodedSections.Rows[dict]["DICTNAME"].ToString() + "</td>";

                        //for Suggestion Strength 
                        string strReplace = "cbo" + dtblCodedSections.Rows[dict]["DICTNAME"].ToString().Trim(' ');
                        string strSelect = "<td width='20%' align='left'><select name = '" + strReplace + "'>";
                        strSQL = "";
                        strSQL = "SELECT DICT_STATUS FROM DICT_STATUS WHERE DICTID='" + dtblCodedSections.Rows[dict]["DICTID"].ToString() + "' AND SUGG_CODING_STATUS='1'";
                        dtblSuggestionStatus = new DataTable();
                        dtblSuggestionStatus = objDBHelper.FillDataTable(strSQL);

                        for (int dictstatus = 0; dictstatus < dtblSuggestionStatus.Rows.Count; dictstatus++)
                        {
                            strStatus = strStatus + "<option>" + dtblSuggestionStatus.Rows[dictstatus]["DICT_STATUS"].ToString() + "</option>";
                        }
                        strStatus = strStatus + "</select></td>";
                        SuggestionName = SuggestionName + dtblCodedSections.Rows[dict]["DICTNAME"].ToString() + ",";
                        //Ends here

                        //for Manual Coding
                        string strReplace2 = "'" + strReplace + "'";
                        string strManualCoding = "<td width='20%' align='left'><select name = '" + strReplace + "Sts'>";
                        strSQL = "";
                        strSQL = "SELECT DICT_STATUS FROM DICT_STATUS WHERE DICTID='" + dtblCodedSections.Rows[dict]["DICTID"].ToString() + "' AND SUGG_CODING_STATUS='2'";
                        dtblManualStatua = new DataTable();
                        dtblManualStatua = objDBHelper.FillDataTable(strSQL);

                        for (int manualstatus = 0; manualstatus < dtblManualStatua.Rows.Count; manualstatus++)
                        {
                            strManualStatus = strManualStatus + "<option>" + dtblManualStatua.Rows[manualstatus]["DICT_STATUS"].ToString() + "</option>";
                        }
                        strManualStatus = strManualStatus + "</select></td>";
                        //Manual coding ends here

                        string chkBox = "<td width='20%' class='checkbox' align='left'><input  name='chk" + dtblCodedSections.Rows[dict]["DICTNAME"].ToString() + "' type='checkbox'  value='Y' checked></td>";


                        strDictName = strDictName + strContentFormat + strSelect + strStatus + strManualCoding + strManualStatus + chkBox + "</tr>";
                        strStatus = "";
                        strManualStatus = "";
                    }
                    lblDict3.Text = strDictName;
                    hinhValues.Value = SuggestionName.TrimEnd(',');

                }
            }
            catch (Exception ExGetCodedSections)
            {
                AccLogHandler.LogException(strTrialName, ExGetCodedSections);
            }
            finally
            {
                if (dtblCodedSections != null)
                    dtblCodedSections.Dispose();
                if (dtblManualStatua != null)
                    dtblManualStatua.Dispose();
                if (dtblSuggestionStatus != null)
                    dtblSuggestionStatus.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        protected void cmdResetSite_Click(object sender, EventArgs e)
        {
            txtSiteID.Text = "ALL";
            hinhSiteID.Value = string.Empty;
        }
        private void NavigateToList()
        {
            string strPath="JobList.aspx?PageSelected=JobList&FromPage=Create&Val=" + hinhDefaultDictID.Value;
            Server.Transfer(strPath);
        }
        private void GetJobInfo()
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblJobs = null;
            DataTable dtblCodedSections = null;
            DBHelper objDBHelper = null;
            string strContentFormat = string.Empty;
            string strContentFormat1 = string.Empty;
            string strSQL = string.Empty;
            string strDictName = string.Empty;
            string strStatus = string.Empty;
            string strManualStatus = string.Empty;
            string SectionIDs = string.Empty;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT TBLJOBLIST.JOBID, JOBNAME, JOBDESCRIPTION, TBLJOBLIST.STATUS, REVIEWS, CONFIDENCELEVEL, FREQUENCY,");

                strQuery.Append(" FREQUENCYDATE,FREQWEEK, FREQMONTH,UPDATECRF, DATEOFCREATION, JOBSTATUS, LOGINID, JOBTYPE, PACEJOBID, ");
                strQuery.Append("CODING_STATUS, LAST_ACTIVITY_DATE, DELETE_STATUS, SUGGESTIONS, SUGGESTION_STRENGTH, MANUAL_CODING, ");
                strQuery.Append("DICT_STRATEGY, UPDATESTATUS, CASE WHEN TBLJOBLIST.SITEIDENTIFIER='ALL' THEN  ");

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append(" TO_CHAR(TBLJOBLIST.SITEIDENTIFIER) ELSE TO_CHAR((SELECT XMLAGG(XMLELEMENT(e,S.SITEIDENTIFIER || ',')).EXTRACT('//text()').GetClobVal() ");
                    strQuery.Append(" FROM JOBLISTSITESUBJECTS JLS INNER JOIN SITE S ON JLS.SITEID = S.SITEID   WHERE JLS.JOBID = 1)) END AS SITEIDENTIFIER,");
                    strQuery.Append(" (SELECT XMLAGG(XMLELEMENT(e,CRF.SUBJECTID || ',')).EXTRACT('//text()').GetClobVal()  ");
                    strQuery.Append(" FROM JOBLISTSITESUBJECTS JLS INNER JOIN CRFDATA CRF ON JLS.CRFOBJECTID = CRF.CRFOBJECTID  ");
                    strQuery.Append(" WHERE  JLS.JOBID= 1) AS SUBJECTID, TERMSFORJOB ");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append(" TBLJOBLIST.SITEIDENTIFIER ELSE SUBSTRING((SELECT DISTINCT ',' + S.[SITEIDENTIFIER]   ");
                    strQuery.Append(" FROM JOBLISTSITESUBJECTS JLS INNER JOIN SITE S ON JLS.SITEID = S.SITEID  ");
                    strQuery.Append(" WHERE JLS.JOBID = " + hinhJobID.Value + " FOR XML PATH('')),2,200000) ");
                    strQuery.Append(" END AS SITEIDENTIFIER, SUBSTRING((SELECT DISTINCT ',' + CRF.[SUBJECTID] ");
                    strQuery.Append(" FROM JOBLISTSITESUBJECTS JLS INNER JOIN CRFDATA CRF ON JLS.CRFOBJECTID = CRF.CRFOBJECTID ");
                    strQuery.Append(" WHERE  JLS.JOBID= " + hinhJobID.Value + " FOR XML PATH('')),2,200000) SUBJECTID, TERMSFORJOB  ");
                }
                strQuery.Append("  FROM TBLJOBLIST WHERE TBLJOBLIST.JOBID='" + hinhJobID.Value + "'");
                dtblJobs = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                dtblJobs = objDBHelper.FillDataTable(strQuery.ToString());
                Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:HideRecurring('Show');", true);

                lblHeading.Text = lblHeading.Text + " : " + dtblJobs.Rows[0]["JOBNAME"].ToString();
                if (dtblJobs.Rows.Count > 0)
                {
                    txtName.Text = dtblJobs.Rows[0]["JOBNAME"].ToString();
                    txtDescription.Text = dtblJobs.Rows[0]["JOBDESCRIPTION"].ToString();
                    cboStatus.SelectedValue = dtblJobs.Rows[0]["STATUS"].ToString();
                    hinhStatus.Value = dtblJobs.Rows[0]["STATUS"].ToString();
                    hinhFrequency.Value = dtblJobs.Rows[0]["FREQUENCY"].ToString();
                    cboConfidencelevel.SelectedValue = dtblJobs.Rows[0]["CONFIDENCELEVEL"].ToString();

                    lblSite.Text = Convert.ToString(dtblJobs.Rows[0]["SITEIDENTIFIER"]).TrimEnd(',');
                    txtSubjectID.Text = Convert.ToString(dtblJobs.Rows[0]["SUBJECTID"]);
                    txtApproximateTerms.Text = dtblJobs.Rows[0]["TERMSFORJOB"].ToString();


                    if (dtblJobs.Rows[0]["UPDATECRF"].ToString().TrimEnd(',') == "P")
                    {
                        chkCodingProvisional.Checked = true;
                        chkCodingComplete.Checked = false;
                    }
                    else if (dtblJobs.Rows[0]["UPDATECRF"].ToString().TrimEnd(',') == "C")
                    {
                        chkCodingProvisional.Checked = false;
                        chkCodingComplete.Checked = true;
                    }
                    else if (dtblJobs.Rows[0]["UPDATECRF"].ToString().TrimEnd(',') == "P,C")
                    {
                        chkCodingProvisional.Checked = true;
                        chkCodingComplete.Checked = true;
                    }

                    txtName.Enabled = false;
                    txtDescription.Enabled = false;
                    //rbOnDemand.Enabled = false;
                    //rbRecurring.Enabled = false;
                    txtApproximateTerms.Enabled = false;
                    txtSubjectID.Enabled = false;

                    if (dtblJobs.Rows[0]["FREQUENCY"].ToString() == "D")
                    {
                        rbOnDemand.Checked = true;
                        rbOnDemand.Enabled = false;
                        rbRecurring.Enabled = false;
                        rbRecurring.Checked = false;
                        cboConfidencelevel.Enabled = false;
                        chkCodingComplete.Enabled = false;
                        chkCodingProvisional.Enabled = false;
                        txtStartDate.Enabled = false;
                        cboMinutes.Enabled = false;
                        cboHours.Enabled = false;
                        if (hinhStatus.Value == "Active")
                        {
                            cboStatus.Enabled = false;
                            cmdSave.Visible = false;
                        }
                        else if (hinhStatus.Value == "Suspended")
                        {
                            cboStatus.Enabled = true;
                            cmdSave.Visible = true;
                        }
                    }
                    else
                    {
                        rbOnDemand.Checked = false;
                        rbRecurring.Checked = true;
                        rbOnDemand.Enabled = false;
                        rbRecurring.Enabled = true;
                        cboStatus.Enabled = true;
                        cboConfidencelevel.Enabled = true;
                        chkCodingComplete.Enabled = true;
                        chkCodingProvisional.Enabled = true;
                        txtStartDate.Enabled = true;
                        cboMinutes.Enabled = true;
                        cboHours.Enabled = true;
                        pnlDate.Visible = true;
                        pnlDate.Style["display"] = "block";
                        if (dtblJobs.Rows[0]["FREQWEEK"].ToString() == "0")
                        {
                            radDaily.Checked = true;
                        }
                        else if (dtblJobs.Rows[0]["FREQWEEK"].ToString() == "1")
                        {
                            radWeekly.Checked = true;
                            pnlWeekDays.Style["display"] = "block";
                        }
                        else if (dtblJobs.Rows[0]["FREQWEEK"].ToString() == "2")
                        {
                            radMonthly.Checked = true;
                            pnlMonth.Style["display"] = "block";
                        }

                        string strDays = string.Empty;
                        strDays = dtblJobs.Rows[0]["FREQMONTH"].ToString();

                        if (dtblJobs.Rows[0]["FREQMONTH"].ToString() != "")
                        {
                            if (dtblJobs.Rows[0]["FREQWEEK"].ToString() == "1")
                            {
                                if (strDays.IndexOf(",") > 0)
                                {
                                    string[] strarrDays = strDays.Split(',');
                                    for (int i = 0; i < strarrDays.Length; i++)
                                    {
                                        switch (strarrDays[i])
                                        {
                                            case "0":
                                                chkSunday.Checked = true; break;
                                            case "1":
                                                chkMonday.Checked = true; break;
                                            case "2":
                                                chkTuesday.Checked = true; break;
                                            case "3":
                                                chkWednesday.Checked = true; break;
                                            case "4":
                                                chkThursday.Checked = true; break;
                                            case "5":
                                                chkFriday.Checked = true; break;
                                            case "6":
                                                chkSaturday.Checked = true; break;
                                        }
                                    }
                                }
                                else
                                {
                                    switch (strDays)
                                    {
                                        case "0":
                                            chkSunday.Checked = true; break;
                                        case "1":
                                            chkMonday.Checked = true; break;
                                        case "2":
                                            chkTuesday.Checked = true; break;
                                        case "3":
                                            chkWednesday.Checked = true; break;
                                        case "4":
                                            chkThursday.Checked = true; break;
                                        case "5":
                                            chkFriday.Checked = true; break;
                                        case "6":
                                            chkSaturday.Checked = true; break;
                                    }
                                }
                            }
                            else
                            {
                                txtDay.Text = dtblJobs.Rows[0]["FREQMONTH"].ToString();
                            }
                        }

                        string[] strarrTime = null;
                        strarrTime = dtblJobs.Rows[0]["FREQUENCYDATE"].ToString().Split(' ');

                        txtStartDate.Text = strarrTime[0];
                        cboHours.SelectedValue = strarrTime[1];
                        cboMinutes.SelectedValue = strarrTime[2];
                    }

                    #region "For Getting Strength"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT DISTINCT(joblst.dictname),tbl.jobid, tbl.SUGGESTION_STRENGTH, ");
                    strQuery.Append("tbl.MANUAL_CODING, tbl.SUGGESTIONS, ");
                    strQuery.Append("(SELECT COUNT(*)FROM TERMVALUE WHERE jobid=" + hinhJobID.Value + ") AS reccount ");
                    strQuery.Append(" FROM TBLJOBLIST tbl, JOBLISTTRAN joblst ");
                    strQuery.Append(" WHERE tbl.jobid = joblst.jobid AND tbl.jobid=" + hinhJobID.Value);
                    dtblCodedSections = new DataTable();
                    dtblCodedSections = objDBHelper.FillDataTable(strQuery.ToString());
                    hinhSuggestion.Value = dtblCodedSections.Rows[0]["SUGGESTIONS"].ToString();
                    hinhSuggestionStrength.Value = dtblCodedSections.Rows[0]["SUGGESTION_STRENGTH"].ToString();
                    hinhManualCoding.Value = dtblCodedSections.Rows[0]["MANUAL_CODING"].ToString();

                    for (int dict = 0; dict < dtblCodedSections.Rows.Count; dict++)
                    {
                        strContentFormat = "<tr><td width='20%' align='left'>";
                        strContentFormat = strContentFormat + dtblCodedSections.Rows[dict]["jobid"].ToString() + "</td>";

                        //for Suggestion Strength 
                        string strSelect = "<td width='20%' align='left'><select name = cbo" + dtblCodedSections.Rows[dict]["DICTNAME"].ToString() + " disabled>";
                        strStatus = strStatus + "<option>" + dtblCodedSections.Rows[dict]["SUGGESTION_STRENGTH"].ToString() + "</option>";
                        strStatus = strStatus + "</select></td>";
                        //Ends here

                        //for Manual Coding
                        string strManualCoding = "<td width='20%' align='left'><select name = cbo" + dtblCodedSections.Rows[dict]["MANUAL_CODING"].ToString() + "Sts disabled>";
                        strManualStatus = strManualStatus + "<option>" + dtblCodedSections.Rows[dict]["MANUAL_CODING"].ToString() + "</option>";
                        strManualStatus = strManualStatus + "</select></td>";
                        //Manual coding ends here
                        string chkBox = string.Empty;

                        if (dtblCodedSections.Rows[dict]["SUGGESTIONS"].ToString() != string.Empty)
                            chkBox = "<td width='20%' align='left'><input  name='chk" + dtblCodedSections.Rows[dict]["SUGGESTIONS"].ToString() + "' type='checkbox'  value='Y' checked disabled></td>";
                        else
                            chkBox = "<td width='20%' align='left'><input  name='chk" + dtblCodedSections.Rows[dict]["SUGGESTIONS"].ToString() + "' type='checkbox'  value='Y' disabled></td>";



                        strDictName = strDictName + "</br>" + strContentFormat + strSelect + strStatus + strManualCoding + strManualStatus + chkBox + "</tr>";
                        strStatus = "";
                        strManualStatus = "";
                    }
                    lblDict3.Text = strDictName;


                    #endregion "For Getting Strength"

                    dtblCodedSections.Dispose();

                    strQuery.Length = 0;
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strQuery.Append("SELECT DISTINCT SECTIONID,DICTID || '~' || SECTIONID AS DICTID,THESSID, SECTIONID AS VALUE,SECTIONNAME || '.' || DICTNAME AS LISTS FROM CODEDTERMS ORDER BY SECTIONID");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strQuery.Append("SELECT DISTINCT SECTIONID,CAST(DICTID AS NVARCHAR) + '~' + CAST(SECTIONID AS NVARCHAR) AS DICTID,THESSID,SECTIONID AS VALUE,CAST(SECTIONNAME AS NVARCHAR) + '.' + CAST(DICTNAME AS NVARCHAR) AS LISTS FROM CODEDTERMS ORDER BY SECTIONID ");
                    }
                    dtblCodedSections = new DataTable();
                    dtblCodedSections = objDBHelper.FillDataTable(strQuery.ToString());
                    hinhThressid.Value = dtblCodedSections.Rows[0]["THESSID"].ToString();
                    chkSectionsList.DataSource = dtblCodedSections;
                    chkSectionsList.DataTextField = "LISTS";
                    chkSectionsList.DataValueField = "DICTID";
                    chkSectionsList.DataBind();

                    dtblCodedSections.Dispose();
                    strQuery.Length = 0;
                    strQuery.Append("SELECT JOBID,SECTIONID,DICTID,DICTNAME FROM JOBLISTTRAN WHERE JOBID='" + hinhJobID.Value + "'");
                    dtblCodedSections = new DataTable();
                    dtblCodedSections = objDBHelper.FillDataTable(strQuery.ToString());
                    char[] lchrarrDelimiter = { '~' };
                    foreach (ListItem lstItem in chkSectionsList.Items)
                    {
                        for (int secid = 0; secid < dtblCodedSections.Rows.Count; secid++)
                        {
                            string[] lstrarrTableValues = lstItem.Value.Split(lchrarrDelimiter);
                            if (Convert.ToString(lstrarrTableValues[0]) == dtblCodedSections.Rows[secid]["DICTID"].ToString()
                                && Convert.ToString(lstrarrTableValues[1]) == dtblCodedSections.Rows[secid]["SECTIONID"].ToString())
                            {
                                lstItem.Selected = true;
                            }
                            lstItem.Enabled = false;
                        }
                    }
                }
            }
            catch (Exception ExGetJobInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetJobInfo);
            }
            finally
            {
                if (dtblCodedSections != null)
                    dtblCodedSections.Dispose();
                if (dtblJobs != null)
                    dtblJobs.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            if (Validation())
            {
                bool blnCreateJob = CreateJob();
                if (blnCreateJob == true)
                {
                    NavigateToList();
                }
            }
        }

        private bool Validation()
        {
            bool lblnReturn = true;
            int lintSubjectLoop = 0;
            int lintSubjectCount = 0;
            string lstrQuery = string.Empty;
            string lstrSubjectIDs = string.Empty;
            if (txtSubjectID.Text.Trim() != string.Empty)
            {
                string[] lstrarrSubjectIDs = txtSubjectID.Text.Trim().Split(',');
                DBHelper objDBHelper = null;

                for (lintSubjectLoop = 0; lintSubjectLoop < lstrarrSubjectIDs.Length; lintSubjectLoop++)
                {
                    lstrSubjectIDs = lstrSubjectIDs + "'" + lstrarrSubjectIDs[lintSubjectLoop].ToString().Trim() + "',";
                }
                lstrSubjectIDs = lstrSubjectIDs.Trim().TrimEnd(',');
                if (txtSiteID.Text.Trim() == "ALL")
                {
                    lstrQuery = "SELECT COUNT(*) FROM CRFDATA WHERE SUBJECTID IN (" + lstrSubjectIDs + ")";
                }
                else
                {
                    lstrQuery = "SELECT COUNT(*) FROM CRFDATA WHERE SUBJECTID IN (" + lstrSubjectIDs + ") AND SITEID IN (" + hinhSiteID.Value.Trim() + ")";
                }
                objDBHelper = new DBHelper(strTrialName);
                lintSubjectCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                if (lintSubjectCount == lstrarrSubjectIDs.Length)
                {
                    lblStatusMsg.Text = string.Empty;
                    lblStatusMsg.Visible = false;
                    lblnReturn = true;
                }
                else
                {
                    lblnReturn = false;
                    lblStatusMsg.Text = Convert.ToString(ViewState["RES_MSG_INVALIDSUBJECTIDENTERED"]);
                    lblStatusMsg.Visible = true;
                }

            }

            return lblnReturn;
        }
        private bool CreateJob()
        {
            int intResult = 0;
            int intJobID = 0;
            string strjobStatus = string.Empty;
            string strFreq = string.Empty;
            string strUpdateCRF = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconCreateJob = null;
            IDbTransaction dtrCreateJob = null;
            CoreLibrary.Coding objCoding = null;
            string strFreqDate = txtStartDate.Text + " " + cboHours.SelectedValue.ToString() + " " + cboMinutes.SelectedValue.ToString();
            string strFreqWeek = string.Empty;
            string strFreqDays = string.Empty;
            string strSuggestion = string.Empty;
            string strSuggestionStrength = string.Empty;
            string strManualCoding = string.Empty;
            DataTable dtblSection = null;
            string strThessId = string.Empty;
            string strDictID = string.Empty;
            string[] strarrSelectedVal = null;
            string[] strarrVal = null;
            string strDictIDs = string.Empty;
            string strDictNames = string.Empty;
            string strAllSection = string.Empty;
            string Val = string.Empty;
            bool blnResult = false;
            lblStatusMsg.Text = string.Empty;
            lblStatusMsg.Visible = false;
            string[] lstrarrSubjectIDs = null;
            string[] lstrarrSiteIDs = null;
            int lintSubjectLoop = 0;
            int lintSiteLoop = 0;
            string lstrQuery = string.Empty;
            string lstrSubjectIDs = string.Empty;
            string lstrCrfObjectIDs = string.Empty;
            string lstrSites = string.Empty;
            DataTable ldtblSubjects = null;
            try
            {
                foreach (ListItem lstItem in chkSectionsList.Items)
                {
                    if (lstItem.Selected == true)
                    {
                        Val = Val + lstItem.Value + "~";
                    }
                }
                if (Val == string.Empty)
                {
                    lblStatusMsg.Text = Convert.ToString(ViewState["RES_MSG_DICTIONARYSELECTION"]);
                    lblStatusMsg.Visible = true;
                    return false;
                }
                string SelectedVal = Val.TrimEnd('~');

                strarrSelectedVal = SelectedVal.Split('~');

                for (int val = 0; val < strarrSelectedVal.Length; val++)
                {
                    strarrVal = strarrSelectedVal[val].Split('^');
                    for (int count = 0; count < strarrVal.Length; count++)
                    {
                        if (count == 0)
                        {
                            if (strAllSection == "")
                                strAllSection = strarrVal[count].ToString();
                            else
                                strAllSection = strAllSection + "," + strarrVal[count].ToString();
                        }
                        if (count == 1)
                        {
                            if (strDictIDs == "")
                                strDictIDs = strarrVal[count].ToString();
                            else if (strDictIDs == strarrVal[count].ToString())
                            {
                                strDictIDs = strarrVal[count].ToString();
                            }
                            else
                            {
                                lblStatusMsg.Text = Convert.ToString(ViewState["RES_MSG_SAMEDICTIONARYSELECTION"]);
                                lblStatusMsg.Visible = true;
                                return false;
                            }
                        }
                        if (count == 2)
                        {
                            strDictNames = strarrVal[count].ToString();
                        }
                    }

                }
                hinhSectID.Value = strAllSection;

                strSuggestion = "chk" + strDictNames;
                strSuggestion = Convert.ToString(Request.Form[strSuggestion]);

                strDictNames = "cbo" + strDictNames.Trim();
                strSuggestionStrength = Convert.ToString(Request.Form[strDictNames]);

                strManualCoding = strDictNames + "Sts";
                strManualCoding = Convert.ToString(Request.Form[strManualCoding]);

                if (rbOnDemand.Checked == true)
                {
                    strFreq = "D";
                }
                else if (rbRecurring.Checked == true)
                {
                    strFreq = "R";
                    strFreqDate = txtStartDate.Text.ToString() + " " + cboHours.SelectedValue.ToString() + " " + cboMinutes.SelectedValue.ToString();

                    if (radDaily.Checked == true)
                    {
                        strFreqWeek = "0";
                    }
                    else if (radWeekly.Checked == true)
                    {
                        strFreqWeek = "1";
                        if (chkSunday.Checked == true)
                            strFreqDays = "0,";
                        if (chkMonday.Checked == true)
                            strFreqDays = strFreqDays + "1,";
                        if (chkTuesday.Checked == true)
                            strFreqDays = strFreqDays + "2,";
                        if (chkWednesday.Checked == true)
                            strFreqDays = strFreqDays + "3,";
                        if (chkThursday.Checked == true)
                            strFreqDays = strFreqDays + "4,";
                        if (chkFriday.Checked == true)
                            strFreqDays = strFreqDays + "5,";
                        if (chkSaturday.Checked == true)
                            strFreqDays = strFreqDays + "6,";
                        strFreqDays = strFreqDays.Substring(0, strFreqDays.Length - 1);
                    }
                    else if (radMonthly.Checked == true)
                    {
                        strFreqWeek = "2";
                        strFreqDays = txtDay.Text;
                    }
                }

                if (chkCodingComplete.Checked == true)
                {
                    strUpdateCRF = "C";
                }
                if (chkCodingProvisional.Checked == true)
                {
                    strUpdateCRF = "P";
                }
                if (chkCodingProvisional.Checked == true && chkCodingComplete.Checked == true)
                {
                    strUpdateCRF = "P,C";
                }

                if (cboStatus.SelectedValue == "Active")
                {
                    strjobStatus = "Pending Auto Coding";
                }
                else
                {
                    strjobStatus = "JOB SUSPENDED";
                }


                #region "Sequence from Dual"
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM TBLJOBLIST");
                objDBHelper = new DBHelper(strTrialName);
                string strJobID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (Convert.ToInt32(strJobID) > 0)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT MAX(JOBID) FROM TBLJOBLIST");
                    intJobID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    intJobID = intJobID + 1;
                }
                else
                {
                    intJobID = 1;
                }

                #endregion "Sequence from Dual"
                #region "Get SITEID"
                string strSiteID = string.Empty;
                if (txtSiteID.Text == "ALL")
                    strSiteID = "ALL";
                else
                    strSiteID = string.Empty;
                #endregion "Get SITEID"
                #region "INSERT INTO TBLJOBLIST"
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO TBLJOBLIST(JOBID, JOBNAME , JOBDESCRIPTION,STATUS,REVIEWS,CONFIDENCELEVEL ,FREQUENCY,FREQUENCYDATE ,FREQWEEK,FREQMONTH ,");
                strQuery.Append("UPDATECRF,DATEOFCREATION,JOBSTATUS,LOGINID,JOBTYPE,PACEJOBID, SUGGESTIONS, SUGGESTION_STRENGTH, MANUAL_CODING, ");
                strQuery.Append("DICT_STRATEGY, TERMSFORJOB, SITEIDENTIFIER) VALUES (");
                strQuery.Append(" '" + intJobID + "', ");
                strQuery.Append(" '" + txtName.Text + "', ");
                strQuery.Append(" '" + txtDescription.Text + "', ");
                strQuery.Append(" '" + cboStatus.SelectedValue.ToString() + "',',', ");
                strQuery.Append(" '" + cboConfidencelevel.SelectedValue.ToString() + "', ");
                strQuery.Append(" '" + strFreq + "', ");
                strQuery.Append(" '" + strFreqDate + "', ");
                strQuery.Append(" '" + strFreqWeek + "', ");
                strQuery.Append(" '" + strFreqDays + "', ");
                strQuery.Append(" '" + strUpdateCRF + "', ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                strQuery.Append(" '" + strjobStatus + "', ");
                strQuery.Append(" '" + strLoginID + "', 'AC','0', ");
                strQuery.Append(" '" + strSuggestion + "', ");
                strQuery.Append(" '" + strSuggestionStrength + "', ");
                strQuery.Append(" '" + strManualCoding + "', 'FIXED', ");
                strQuery.Append(" '" + txtApproximateTerms.Text + "', ");
                strQuery.Append(" '" + strSiteID + "') ");
                dconCreateJob = objDBHelper.GetConnObject();
                dtrCreateJob = dconCreateJob.BeginTransaction();
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateJob);
                #endregion "INSERT INTO TBLJOBLIST"
                if (txtSubjectID.Text.Trim() != string.Empty)
                {
                    lstrarrSubjectIDs = txtSubjectID.Text.Trim().Split(',');
                    for (lintSubjectLoop = 0; lintSubjectLoop < lstrarrSubjectIDs.Length; lintSubjectLoop++)
                    {
                        lstrSubjectIDs = lstrSubjectIDs + "'" + lstrarrSubjectIDs[lintSubjectLoop].Trim().ToString() + "',";
                    }
                    lstrSubjectIDs = lstrSubjectIDs.Trim().TrimEnd(',');
                    if (txtSiteID.Text != "ALL" && txtSiteID.Text != string.Empty)
                    {
                        lstrarrSiteIDs = hinhSiteID.Value.Trim().Split(',');
                        for (lintSiteLoop = 0; lintSiteLoop < lstrarrSiteIDs.Length; lintSiteLoop++)
                        {
                            lstrQuery = "SELECT SITEID, CRFOBJECTID FROM CRFDATA WHERE SUBJECTID IN (" + lstrSubjectIDs + ") AND SITEID = "
                                + lstrarrSiteIDs[lintSiteLoop].ToString();
                            ldtblSubjects = objDBHelper.FillDataTable(lstrQuery);
                            if (ldtblSubjects.Rows.Count > 0)
                            {
                                lstrCrfObjectIDs = string.Empty;
                                for (lintSubjectLoop = 0; lintSubjectLoop < ldtblSubjects.Rows.Count; lintSubjectLoop++)
                                {
                                    lstrCrfObjectIDs = lstrCrfObjectIDs + Convert.ToString(ldtblSubjects.Rows[lintSubjectLoop]["CRFOBJECTID"]) + ",";
                                    lstrQuery = "INSERT INTO JOBLISTSITESUBJECTS(JOBID, SITEID, CRFOBJECTID) VALUES (" + intJobID + ","
                                        + Convert.ToString(ldtblSubjects.Rows[lintSubjectLoop]["SITEID"]) + ","
                                        + Convert.ToString(ldtblSubjects.Rows[lintSubjectLoop]["CRFOBJECTID"]) + ")";
                                    intResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrCreateJob);
                                }
                                lstrCrfObjectIDs = lstrCrfObjectIDs.Trim().TrimEnd(',');
                            }
                            else
                            {
                                lstrQuery = "INSERT INTO JOBLISTSITESUBJECTS(JOBID, SITEID) VALUES (" + intJobID + "," + lstrarrSiteIDs[lintSiteLoop].ToString() + ")";
                                intResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrCreateJob);
                            }

                        }
                    }
                    else
                    {
                        lstrQuery = "SELECT SITEID, CRFOBJECTID FROM CRFDATA WHERE SUBJECTID IN (" + lstrSubjectIDs + ")";
                        ldtblSubjects = objDBHelper.FillDataTable(lstrQuery);
                        if (ldtblSubjects.Rows.Count > 0)
                        {
                            lstrCrfObjectIDs = string.Empty;
                            for (lintSubjectLoop = 0; lintSubjectLoop < ldtblSubjects.Rows.Count; lintSubjectLoop++)
                            {
                                lstrCrfObjectIDs = lstrCrfObjectIDs + Convert.ToString(ldtblSubjects.Rows[lintSubjectLoop]["CRFOBJECTID"]) + ",";
                                lstrQuery = "INSERT INTO JOBLISTSITESUBJECTS(JOBID, SITEID, CRFOBJECTID) VALUES (" + intJobID + "," + Convert.ToString(ldtblSubjects.Rows[lintSubjectLoop]["SITEID"]) + "," + Convert.ToString(ldtblSubjects.Rows[lintSubjectLoop]["CRFOBJECTID"]) + ")";
                                intResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrCreateJob);
                            }
                            lstrCrfObjectIDs = lstrCrfObjectIDs.Trim().TrimEnd(',');
                        }
                    }
                }
                else
                {
                    if (txtSiteID.Text != "ALL" && txtSiteID.Text != string.Empty)
                    {
                        lstrarrSiteIDs = hinhSiteID.Value.Trim().Split(',');
                        for (lintSiteLoop = 0; lintSiteLoop < lstrarrSiteIDs.Length; lintSiteLoop++)
                        {
                            lstrQuery = "INSERT INTO JOBLISTSITESUBJECTS(JOBID, SITEID) VALUES (" + intJobID + "," + lstrarrSiteIDs[lintSiteLoop].ToString() + ")";
                            intResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrCreateJob);
                        }
                    }
                }

                #region "INSERT INTO TERMJOBLOG"
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO TERMJOBLOG (JOBID, JOBSTATUS ,LOGDATE,LOGINID) VALUES(");
                strQuery.Append(" '" + intJobID + "', ");
                strQuery.Append(" '" + strjobStatus + "', ");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                strQuery.Append(" '" + strLoginID + "') ");
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateJob);
                #endregion "INSERT INTO TERMJOBLOG"
                #region "SELECT FROM CODEDTERMS "
                string[] strarrsectionids = strAllSection.Split(',');
                for (int sectionid = 0; sectionid < strarrsectionids.Length; sectionid++)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT FLDID,DICTNAME,THESSID FROM CODEDTERMS where SECTIONID  = '" + strarrsectionids[sectionid] + "' AND DICTID='" + strDictIDs + "'");
                    dtblSection = new DataTable();
                    dtblSection = objDBHelper.FillDataTable(strQuery.ToString());

                    for (int k = 0; k < dtblSection.Rows.Count; k++)
                    {
                        #region "INSERT INTO JOBLISTTRAN"
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO JOBLISTTRAN (JOBID, SECTIONID ,DICTID,DICTNAME,FIELDID) VALUES(");
                        strQuery.Append("'" + intJobID + "', ");
                        strQuery.Append("'" + strarrsectionids[sectionid] + "', ");
                        strQuery.Append("'" + strDictIDs + "', ");
                        strQuery.Append("'" + dtblSection.Rows[k]["DICTNAME"].ToString() + "', ");
                        strQuery.Append("'" + dtblSection.Rows[k]["FLDID"].ToString() + "') ");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateJob);
                        #endregion "INSERT INTO JOBLISTTRAN"

                        strThessId = dtblSection.Rows[k]["THESSID"].ToString();
                    }
                }
                dtrCreateJob.Commit();
                #endregion "SELECT FROM CODEDTERMS"

                string strSelectedDictSections = string.Empty;
                if (cboStatus.SelectedValue == "Active" && strFreq == "D")
                {
                    if (txtSiteID.Text != "ALL" && txtSiteID.Text != string.Empty)
                        lstrSites = hinhSiteID.Value;
                    else
                        lstrSites = "ALL";
                    if (chkDeleteTerms.Checked == true)
                    {
                        InsertDeleteTerms(intJobID, strAllSection, lstrSites, lstrCrfObjectIDs);
                    }
                    objCoding = new CoreLibrary.Coding();
                    objCoding.InsertCodingTerms(strTrialName, intJobID, lstrSites, lstrCrfObjectIDs, txtApproximateTerms.Text);

                    dtblSection.Dispose();

                    #region "GETS PACEJOBID"
                    strQuery.Length = 0;
                    strQuery.Append("SELECT DICTNAME,DICT_CLASS,DICT_CODE FROM CODEDTERMS WHERE DICTID='" + strDictIDs + "'");
                    dtblSection = new DataTable();
                    dtblSection = objDBHelper.FillDataTable(strQuery.ToString());


                    string lstrdefaultConfigFile = string.Empty;
                    XmlDocument lxmlConfigFile = new XmlDocument();
                    lstrdefaultConfigFile = @"~\\TrialConfigFiles\\";

                    if (File.Exists(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile + strTrialName + ".Config")))
                        lstrdefaultConfigFile = lstrdefaultConfigFile + strTrialName + ".Config";
                    else
                        lstrdefaultConfigFile = lstrdefaultConfigFile + "Default.Config";

                    lxmlConfigFile.Load(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile));
                    XmlNode lobjXmlNode = lxmlConfigFile.SelectSingleNode("configuration/CodingRequestPath");

                    if (lobjXmlNode != null)
                    {
                        lstrCodingEngine = Convert.ToString(lobjXmlNode.InnerText).ToUpper();
                    }

                    string strServerID = "http://" + lstrCodingEngine + Request.ServerVariables["PATH_INFO"];
                    strServerID = strServerID.Replace("CreateUpdateJob.aspx", "~");
                    strServerID = strServerID.TrimEnd('~');
                    objCoding.PaceCall(strTrialName, strLoginID, intJobID, strDictIDs, dtblSection.Rows[0]["DICT_CODE"].ToString(), dtblSection.Rows[0]["DICT_CLASS"].ToString(), strThessId, strServerID, cboConfidencelevel.SelectedValue.ToString(), strSuggestion, strSuggestionStrength, strManualCoding);
                    #endregion "GETS PACEJOBID"
                }
                blnResult = true;
            }
            catch (Exception ExCreateJob)
            {
                dtrCreateJob.Rollback();
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExCreateJob);
            }
            finally
            {
                if (dtblSection != null)
                    dtblSection.Dispose();
                if (objDBHelper != null)
                {
                    dtrCreateJob = null;
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
                if (objCoding != null)
                    objCoding = null;
            }
            return blnResult;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CheckStartDate
        Description   : This Method is used to validate the report start date
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrReportDate,pstrReportTime
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool CheckStartDate(string pstrTrialName, string pstrReportDate, string pstrReportTime)
        {
            string strNextDateTime = string.Empty;
            bool blnReturn = false;
            try
            {
                string strActualDate = string.Empty;
                string strTimeDiff = string.Empty;
                string strToday = string.Empty;
                string[] strarrTime;
                int intAddHour = 0;
                int intAddMin = 0;
                int intDate = 0;
                DateTime dteCurrentTimeStamp = Convert.ToDateTime(DateTime.UtcNow.ToString("dd-MMM-yyyy HH:mm:ss"));
                DateTime dteStartDate = Convert.ToDateTime(pstrReportDate + " " + pstrReportTime);
                strActualDate = dteStartDate.ToString("dd-MMM-yyyy HH:mm:ss");
                strTimeDiff = Session["TimeDiffGMT"].ToString();

                strToday = Convert.ToDateTime(dteCurrentTimeStamp).DayOfWeek.ToString();
                intDate = Convert.ToInt32(Convert.ToDateTime(dteCurrentTimeStamp).Day);
                if (strTimeDiff.IndexOf('.') > 0)
                {
                    strarrTime = strTimeDiff.Split('.');
                    intAddHour = Convert.ToInt32(strarrTime[0]);
                    intAddMin = Convert.ToInt32(strarrTime[1]);
                    if (intAddMin == 5)
                        intAddMin = 30;
                    else
                        intAddMin = 0;
                }
                else
                {
                    intAddHour = Convert.ToInt32(strTimeDiff);
                    intAddMin = 0;
                }

                DateTime dteUserTime = Convert.ToDateTime(strActualDate).Add(new TimeSpan(intAddHour, intAddMin, 0));
                dteUserTime = Convert.ToDateTime(dteUserTime.ToString("dd-MMM-yyyy HH:mm:ss"));
                if (Convert.ToDateTime(dteCurrentTimeStamp) > Convert.ToDateTime(dteUserTime))
                    blnReturn = true;
                else
                    blnReturn = false;

            }
            catch (Exception ExGetPermissions)
            {
                blnReturn = false;
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {

            }
            return blnReturn;

        }
        private bool InsertDeleteTerms(int pintJobID, string pstrSelectedDictSections, string pstrSiteIDs, string pstrCrfObjectIDs)
        {
            string strSQL = string.Empty;
            string strSectionId = string.Empty;
            string strSectionName = string.Empty;
            string strDictId = string.Empty;
            string strDictName = string.Empty;
            int intResult = 0;
            DataTable dtblDelList = null;
            DBHelper objDBHelper = null;
            bool blnResult = false;
            try
            {
                string[] arrSections = pstrSelectedDictSections.Split(',');
                for (int intIndex = 0; intIndex < arrSections.Length; ++intIndex)
                {
                    if (strSectionId == "")
                    {
                        strSectionId = arrSections[intIndex];
                    }
                    else
                    {
                        strSectionId = strSectionId + ", " + arrSections[intIndex];
                    }
                }

                strSQL = "SELECT DISTINCT A.JOBID FROM JOBLISTTRAN A, TERMVALUE B WHERE A.JOBID = B.JOBID AND A.FIELDID = B.FIELDID AND B.TERMSTATUS = 'D'" +
                                "AND A.SECTIONID IN (" + strSectionId + ")";
                if (pstrSiteIDs != string.Empty && pstrSiteIDs != "ALL")
                {
                    strSQL = strSQL + " AND A.JOBID IN (SELECT JOBID FROM JOBLISTSITESUBJECTS WHERE SITEID IN (" + pstrSiteIDs + "))";
                }
                if (pstrCrfObjectIDs != string.Empty)
                {
                    strSQL = strSQL + " AND B.CRFOBJECTID IN (SELECT CRFOBJECTID FROM CRFDATA WHERE CRFOBJECTID IN (" + pstrCrfObjectIDs + "))";
                }

                dtblDelList = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                dtblDelList = objDBHelper.FillDataTable(strSQL.ToString());

                string strExistJobID = "";

                for (int i = 0; i < dtblDelList.Rows.Count; i++)
                {
                    if (strExistJobID == "")
                    {
                        strExistJobID = dtblDelList.Rows[i]["JOBID"].ToString();
                    }
                    else
                    {
                        strExistJobID = strExistJobID + "," + dtblDelList.Rows[i]["JOBID"].ToString();
                    }
                }

                if (strExistJobID != string.Empty)
                {
                    strSQL = "";
                    strSQL = "INSERT INTO TERMVALUE (JOBID, CRFOBJECTID, SUBID, FIELDID, VISITID, TERM, SECTIONID, SUBNAME, FIELDNAME, VISITNAME, SECTIONNAME, MRROWID) " +
                        "SELECT DISTINCT '" + pintJobID + "', B.CRFOBJECTID, B.SUBID, B.FIELDID, B.VISITID, B.TERM, B.SECTIONID, B.SUBNAME, B.FIELDNAME, B.VISITNAME, B.SECTIONNAME, B.MRROWID  " +
                        "FROM JOBLISTTRAN A, TERMVALUE B " +
                        "WHERE A.JOBID = B.JOBID AND A.FIELDID = B.FIELDID AND B.TERMSTATUS = 'D' " +
                        "AND A.SECTIONID IN (" + strSectionId + ")";

                    if (pstrSiteIDs != string.Empty && pstrSiteIDs != "ALL")
                    {
                        strSQL = strSQL + " AND A.JOBID IN (SELECT JOBID FROM JOBLISTSITESUBJECTS WHERE SITEID IN ('" + pstrSiteIDs + "')";
                    }
                    if (pstrCrfObjectIDs != "")
                    {
                        strSQL = strSQL + " AND B.CRFOBJECTID IN (SELECT CRFOBJECTID FROM CRFDATA WHERE CRFOBJECTID = '" + pstrCrfObjectIDs + "')";
                    }
                    intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());

                    strSQL = "";
                    strSQL = "UPDATE TERMVALUE SET TERMSTATUS = 'M' WHERE TERMSTATUS = 'D' AND JOBID IN (" + strExistJobID + ")";
                    intResult = objDBHelper.ExecuteNonQuery(strSQL.ToString());
                }
                blnResult = true;
            }
            catch (Exception ExCreateJob)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExCreateJob);
            }
            finally
            {
                if (dtblDelList != null)
                    dtblDelList.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return blnResult;
        }
        protected void cmdSave_Click(object sender, EventArgs e)
        {
            bool blnUpdateJob = UpdateJob();
            if (blnUpdateJob == true)
            {
                NavigateToList();
            }
        }
        private bool UpdateJob()
        {
            int intResult = 0;
            string strJobID = string.Empty;
            string strjobStatus = string.Empty;
            string strFreq = string.Empty;
            string strUpdateCRF = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdateJob = null;
            IDbTransaction dtrUpdateJob = null;
            CoreLibrary.Coding objCoding = null;
            string strFreqDate = txtStartDate.Text + " " + cboHours.SelectedValue.ToString() + " " + cboMinutes.SelectedValue.ToString();
            string strFreqWeek = string.Empty;
            string strFreqDays = string.Empty;
            DataTable dtblSection = null;
            string strThessId = string.Empty;
            string strSectionID = string.Empty;
            string strDictID = string.Empty;
            int intPaceJobId = 0;
            bool blnResult = false;
            try
            {
                strJobID = hinhJobID.Value;
                if (rbOnDemand.Checked == true)
                {
                    strFreq = "D";
                }
                else
                {
                    strFreq = "R";
                    strFreq = "R";
                    strFreqDate = txtStartDate.Text.ToString() + " " + cboHours.SelectedValue.ToString() + " " + cboMinutes.SelectedValue.ToString();

                    if (radDaily.Checked == true)
                    {
                        strFreqWeek = "0";
                    }
                    else if (radWeekly.Checked == true)
                    {
                        strFreqWeek = "1";
                        if (chkSunday.Checked == true)
                            strFreqDays = "0,";
                        if (chkMonday.Checked == true)
                            strFreqDays = strFreqDays + "1,";
                        if (chkTuesday.Checked == true)
                            strFreqDays = strFreqDays + "2,";
                        if (chkWednesday.Checked == true)
                            strFreqDays = strFreqDays + "3,";
                        if (chkThursday.Checked == true)
                            strFreqDays = strFreqDays + "4,";
                        if (chkFriday.Checked == true)
                            strFreqDays = strFreqDays + "5,";
                        if (chkSaturday.Checked == true)
                            strFreqDays = strFreqDays + "6,";
                        strFreqDays = strFreqDays.Substring(0, strFreqDays.Length - 1);
                    }
                    else if (radMonthly.Checked == true)
                    {
                        strFreqWeek = "2";
                        strFreqDays = txtDay.Text;
                    }
                }

                if (chkCodingComplete.Checked == true)
                {
                    strUpdateCRF = "C";
                }
                if (chkCodingProvisional.Checked == true)
                {
                    strUpdateCRF = "P";
                }
                if (chkCodingProvisional.Checked == true && chkCodingComplete.Checked == true)
                {
                    strUpdateCRF = "P,C";
                }

                if (cboStatus.SelectedValue == "Active")
                {
                    strjobStatus = "Pending Auto Coding";
                }
                else
                {
                    strjobStatus = "JOB SUSPENDED";
                }

                #region "UPDATE INTO TBLJOBLIST"
                strQuery.Length = 0;
                strQuery.Append("UPDATE TBLJOBLIST SET ");
                strQuery.Append("STATUS = '" + cboStatus.SelectedValue.ToString() + "',");
                strQuery.Append("CONFIDENCELEVEL = '" + cboConfidencelevel.SelectedValue.ToString() + "',");
                strQuery.Append("FREQUENCYDATE = '" + strFreqDate + "',");
                strQuery.Append("FREQWEEK = '" + strFreqWeek + "',");
                strQuery.Append("FREQMONTH = '" + strFreqDays + "',");
                strQuery.Append("UPDATECRF = '" + strUpdateCRF + "',");
                strQuery.Append("JOBSTATUS = '" + strjobStatus + "'");
                strQuery.Append("WHERE JOBID = '" + strJobID + "'");
                objDBHelper = new DBHelper(strTrialName);
                dconUpdateJob = objDBHelper.GetConnObject();
                dtrUpdateJob = dconUpdateJob.BeginTransaction();
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateJob);
                #endregion "UPDATE INTO TBLJOBLIST"

                if (cboStatus.SelectedValue == "Active" && strFreq == "D")
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT DICTNAME,DICT_CLASS,DICT_CODE FROM CODEDTERMS WHERE DICTID='" + hinhDictID.Value + "'");
                    dtblSection = new DataTable();
                    dtblSection = objDBHelper.FillDataTable(strQuery.ToString());

                    lstrCodingEngine = "";
                    string lstrdefaultConfigFile = string.Empty;
                    XmlDocument lxmlConfigFile = new XmlDocument();
                    lstrdefaultConfigFile = @"~\\TrialConfigFiles\\";

                    if (File.Exists(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile + strTrialName + ".Config")))
                        lstrdefaultConfigFile = lstrdefaultConfigFile + strTrialName + ".Config";
                    else
                        lstrdefaultConfigFile = lstrdefaultConfigFile + "Default.Config";

                    lxmlConfigFile.Load(HttpContext.Current.Server.MapPath(lstrdefaultConfigFile));
                    XmlNode lobjXmlNode = lxmlConfigFile.SelectSingleNode("configuration/CodingRequestPath");

                    if (lobjXmlNode != null)
                    {
                        lstrCodingEngine = Convert.ToString(lobjXmlNode.InnerText).ToUpper();
                    }


                    string strServerID = "http://" + lstrCodingEngine + Request.ServerVariables["PATH_INFO"];
                    strServerID = strServerID.Replace("CreateUpdateJob.aspx", "~");
                    strServerID = strServerID.TrimEnd('~');
                    objCoding = new CoreLibrary.Coding();
                    objCoding.PaceCall(strTrialName, strLoginID, Convert.ToInt32(hinhJobID.Value), hinhDictID.Value, dtblSection.Rows[0]["DICT_CODE"].ToString(), dtblSection.Rows[0]["DICT_CLASS"].ToString(), hinhThressid.Value, strServerID, cboConfidencelevel.SelectedValue.ToString(), hinhSuggestion.Value, hinhSuggestionStrength.Value, hinhManualCoding.Value);
                }
                dtrUpdateJob.Commit();
                blnResult = true;
            }
            catch (Exception ExCreateJob)
            {
                dtrUpdateJob.Rollback();
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExCreateJob);
            }
            finally
            {
                if (dtblSection != null)
                    dtblSection.Dispose();
                if (objDBHelper != null)
                    dtrUpdateJob = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                if (objCoding != null)
                    objCoding = null;
            }
            return blnResult;
        }
    }
}

