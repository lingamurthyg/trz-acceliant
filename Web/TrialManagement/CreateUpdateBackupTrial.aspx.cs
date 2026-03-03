
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : TrialManagement
File Name : CreateUpdateBackupTrial.aspx.cs
Type : Trial Interface 
Description : This page is used to create the trail db backup
Author : Prakash Natarajan   
Copyright : Trianz
Current Version : 0.00
Created on : 07-June-2016
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              ChangeDescription
0.01     10-April-2016    Prakash Natarajan   CodeReview comments Fixed
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using System.Text;
using Acceliant.CoreLibrary;
using System.IO;

namespace Acceliant.TrialManagement
{
    public partial class CreateUpdateBackupTrial : System.Web.UI.Page
    {

        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;
        string strMode = string.Empty;       
        string strPacePath = string.Empty;
        string strXMLRequest = string.Empty;
        string strXMLPaceResponse = string.Empty;
        string filecontent = string.Empty;
        string strReponseStatus = string.Empty;
        public string strAlertDay = string.Empty;
        string lstrCodingEngine = string.Empty;
        string strErrorMsg = string.Empty;
        int intTrialID = 0;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            Localization();
        }
        #region Initialize
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Initialize
       Description : This method is used to Initialize all the entry level variables and controls
       Author : PRAKASH NATARAJAN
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
                intTrialID = Convert.ToInt32(Session["strTrialID"]);                
                if (Request.QueryString["Mode"] != null)
                    ViewState["Mode"] = Request.QueryString["Mode"].ToString();
                strMode = Convert.ToString(ViewState["Mode"]);
                if (Request.QueryString["JobID"] != null)
                    ViewState["JobID"] = Request.QueryString["JobID"].ToString();
                hinhJobID.Value = Convert.ToString(ViewState["JobID"]);

                rbOnDemand.Attributes.Add("onclick", "javascript:return OnDemand('" + rbOnDemand.ClientID + "')");
                rbRecurring.Attributes.Add("onclick", "javascript:return Recurring('" + rbRecurring.ClientID + "')");
                radDaily.Attributes.Add("onclick", "javascript:return Daily('" + radDaily.ClientID + "')");
                radWeekly.Attributes.Add("onclick", "javascript:return Weekly('" + radWeekly.ClientID + "')");
                radMonthly.Attributes.Add("onclick", "javascript:return Monthly('" + radMonthly.ClientID + "')");
                this.txtStartDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtDay.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");

                //E=Edit Mode
                if (strMode == "E")
                {
                    cmdCreate.Visible = false;
                    cmdSave.Visible = true;
                    if (!IsPostBack)
                    {
                        GetJobInfo();
                    }
                }
                else
                {
                    cmdCreate.Visible = true;
                    cmdSave.Visible = false;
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
        #endregion
        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : PRAKASH NATARAJAN
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;            
            try
            {
                #region "Labels"
                string[] lstrarrResourceIDs= new string[29];
                lstrarrResourceIDs[0] = "RES_LBL_CREATEBACKUPTRIAL";
                lstrarrResourceIDs[1] = "RES_LBL_UPDATEBACKUPTRIAL";
                lstrarrResourceIDs[2] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                lstrarrResourceIDs[3] = "RES_LBL_CREATE";
                lstrarrResourceIDs[4] = "RES_LBL_SAVE";
                lstrarrResourceIDs[5] = "RES_LBL_CANCEL";
                lstrarrResourceIDs[6] = "RES_TBL_COLHDR_NAME";
                lstrarrResourceIDs[7] = "RES_LBL_QUERYHIST_DESC";
                lstrarrResourceIDs[8] = "RES_LBL_STATUS";
                lstrarrResourceIDs[9] = "RES_LBL_MODJOBS_FREQ";
                lstrarrResourceIDs[10] = "RES_LBL_MODJOBS_ONDMND";
                lstrarrResourceIDs[11] = "RES_LBL_MODJOBS_RECUR";
                lstrarrResourceIDs[12] = "RES_BTN_RECURRING";
                lstrarrResourceIDs[13] = "RES_LBL_STARTDATE";
                lstrarrResourceIDs[14] = "RES_LBL_MODJOBS_TIME";
                lstrarrResourceIDs[15] = "RES_LBL_MODJOBS_DAILY";
                lstrarrResourceIDs[16] = "RES_LBL_MODJOBS_WKLY";
                lstrarrResourceIDs[17] = "RES_LBL_SCHJOBS_MNTLY";
                lstrarrResourceIDs[18] = "RES_LBL_SCHJOBS_DAY";
                lstrarrResourceIDs[19] = "RES_LBL_MODJOBS_EVTYMON";
                lstrarrResourceIDs[20] = "RES_LBL_WEEKDAYS_SUNDAY";
                lstrarrResourceIDs[21] = "RES_LBL_WEEKDAYS_MONDAY";
                lstrarrResourceIDs[22] = "RES_LBL_WEEKDAYS_TUESDAY";
                lstrarrResourceIDs[23] = "RES_LBL_WEEKDAYS_WEDNESDAY";
                lstrarrResourceIDs[24] = "RES_LBL_WEEKDAYS_THURSDAY";
                lstrarrResourceIDs[25] = "RES_LBL_WEEKDAYS_FRIDAY";
                lstrarrResourceIDs[26] = "RES_LBL_WEEKDAYS_SATURDAY";
                lstrarrResourceIDs[27] = "RES_LBL_JOBDETAILS";
                lstrarrResourceIDs[28] = "RES_LBL_BACKUPPATH";

                objGlobalization = new GlobalizationManager();
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrResourceIDs))
                {
                    if (strMode == "")                 
                        lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();                    
                    else                 
                        lblHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();                   
                    lblMandatory.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    cmdCreate.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    cmdSave.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblName.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    lblDescription.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    lblStatus.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblRenewalFrequency.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    rbOnDemand.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    rbRecurring.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    lblIfRecurringStart.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    lblTime.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    radDaily.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    radWeekly.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    radMonthly.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    lblDay.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    lblDayOfeveryMonth.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    chkSunday.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                    chkMonday.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                    chkTuesday.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    chkWednesday.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                    chkThursday.Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    chkFriday.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                    chkSaturday.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    lblSiteDetails.Text = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    lblBackupPath.Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                }
                #endregion "Labels"
                #region "Error message"

                string[] lstrarrErrResourceIDs = new string[17];
                lstrarrErrResourceIDs[0] = "RES_MSG_SCHJOBS_NOEMPTY";
                lstrarrErrResourceIDs[1] = "RES_MSG_SCHJOBS_INVJOB";
                lstrarrErrResourceIDs[2] = "RES_MSG_SCHJOBS_VALDESC";
                lstrarrErrResourceIDs[3] = "RES_MSG_SCHJOBS_MAXVAL";
                lstrarrErrResourceIDs[4] = "RES_MSG_SCHJOBS_NUMRIC";
                lstrarrErrResourceIDs[5] = "RES_MSG_MODJOBS_CRFNOEMPTY";
                lstrarrErrResourceIDs[6] = "RES_MSG_MODJOBS_INPSTARTDT";
                lstrarrErrResourceIDs[7] = "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS";
                lstrarrErrResourceIDs[8] = "RES_MSG_SELECTATLEASTONEDAY";
                lstrarrErrResourceIDs[9] = "RES_MSG_SELECTTHEDAY";
                lstrarrErrResourceIDs[10] = "RES_MSG_INVALIDSUBJECTIDENTERED";
                lstrarrErrResourceIDs[11] = "RES_MSG_DICTIONARYSELECTION";
                lstrarrErrResourceIDs[12] = "RES_MSG_SAMEDICTIONARYSELECTION";
                lstrarrErrResourceIDs[13] = "RES_MSG_DAY";
                lstrarrErrResourceIDs[14] = "RES_MSG_BACKUPPATH_NOEMPTY";
                lstrarrErrResourceIDs[15] = "RES_LBL_INVALIDBACKUPPATH";
                lstrarrErrResourceIDs[16] = "RES_MSG_RECURRINGDATECANNOTBEEMPTY";
                using (DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, lstrarrErrResourceIDs))
                {
                    hinhErrorMsg.Value = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    hinhErrorDescription.Value = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    ViewState["StartDateErrorMsg"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    hinhDayErrmsg.Value = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_INVALIDSUBJECTIDENTERED"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                    ViewState["RES_MSG_DICTIONARYSELECTION"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    hinhStartDateErrmsg.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString(); ;
                    ViewState["RES_MSG_SAMEDICTIONARYSELECTION"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                    strAlertDay = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    hinhErrorBackupPath.Value = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    ViewState["RES_LBL_INVALIDBACKUPPATH"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                }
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
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        #endregion

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool lblnCreateJob = CreateUpdateJob();
            if (lblnCreateJob == true)
            {
                NavigateToList();
            }

        }
        protected void cmdSave_Click(object sender, EventArgs e)
        {
            bool lblnUpdateJob = CreateUpdateJob();
            if (lblnUpdateJob == true)
            {
                NavigateToList();
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        private void NavigateToList()
        {
            Server.Transfer("BackupTrial.aspx?PageSelected=BackupTrial&Module=BackupTrial");
        }
        #region CreateUpdateJob
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to create or update the backuptrial job
        Author        : PRAKASH NATARAJAN
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private bool CreateUpdateJob()
        {                                 
         
            DateTime ldteFreqDate = System.DateTime.Now;     
            bool lblnResult = false;                  
            double ldbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            string lstrUTCDateTime = TimeZoneUtility.GetUTC();           
            string lstrFreqWeek = string.Empty;
            string lstrFreqDays = string.Empty;      
            string lstrFreq = string.Empty;
            string lstrFreqDate = string.Empty;
            lblStatusMsg.Text = string.Empty;
            lblStatusMsg.Visible = false;    
            try
            {               
                CoreLibrary.TrialManagement objTrialMgmt = new CoreLibrary.TrialManagement();
                bool lblFileExists = Directory.Exists(txtBackupPath.Text);
                if (!lblFileExists)
                {                  
                    ScriptManager.RegisterStartupScript(this, typeof(Page), "Alert", "<script>alert('" + Convert.ToString(ViewState["RES_LBL_INVALIDBACKUPPATH"]) + "');</script>", false);
                    return false;
                }
                if (rbOnDemand.Checked == true)
                    lstrFreq = "D";
                else if (rbRecurring.Checked == true)
                {
                    lstrFreq = "R";
                    if (radDaily.Checked == true)
                    {
                        lstrFreqWeek = "0";
                    }
                    else if (radWeekly.Checked == true)
                    {
                        lstrFreqWeek = "1";
                        if (chkSunday.Checked == true)
                            lstrFreqDays = "0,";
                        if (chkMonday.Checked == true)
                            lstrFreqDays = lstrFreqDays + "1,";
                        if (chkTuesday.Checked == true)
                            lstrFreqDays = lstrFreqDays + "2,";
                        if (chkWednesday.Checked == true)
                            lstrFreqDays = lstrFreqDays + "3,";
                        if (chkThursday.Checked == true)
                            lstrFreqDays = lstrFreqDays + "4,";
                        if (chkFriday.Checked == true)
                            lstrFreqDays = lstrFreqDays + "5,";
                        if (chkSaturday.Checked == true)
                            lstrFreqDays = lstrFreqDays + "6,";
                        lstrFreqDays = lstrFreqDays.Substring(0, lstrFreqDays.Length - 1);
                    }
                    else if (radMonthly.Checked == true)
                    {
                        lstrFreqWeek = "2";
                        lstrFreqDays = txtDay.Text;
                    }
                    ldteFreqDate = Convert.ToDateTime(txtStartDate.Text.Trim() + " " + cboHours.SelectedValue + ":" + cboMinutes.SelectedValue);                   
                }                
                if (hinhJobID.Value != string.Empty)
                    lblnResult = objTrialMgmt.UpdateBackupTrialJob(Convert.ToString(ldteFreqDate), lstrFreqWeek, txtBackupPath.Text, lstrFreqDays, cboStatus.SelectedValue.ToString(), hinhJobID.Value, Convert.ToString(ldbltzdiff),ref strErrorMsg);           
                else
                    lblnResult = objTrialMgmt.CreateBackupTrialJob(txtName.Text, txtDescription.Text, Convert.ToString(intTrialID), lstrFreq, Convert.ToString(ldteFreqDate), lstrFreqWeek, lstrFreqDays, txtBackupPath.Text, strLoginID, cboStatus.SelectedValue.ToString(), Convert.ToString(ldbltzdiff),ref strErrorMsg);

            }
            catch (Exception ExCreateJob)
            {
                lblnResult = false;
                AccLogHandler.LogException(strTrialName, ExCreateJob);
            }      
            return lblnResult;
        }
        #endregion

        #region GetJobInfo
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get all the jobs
        Author        : PRAKASH NATARAJAN
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void GetJobInfo()
        {
            DBHelper objDBHelper = null;
            DataTable ldtblJobs = null;
            StringBuilder lstrQuery = new StringBuilder();
            double ldbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);                           
            try
            {
                CoreLibrary.TrialManagement objDBTrials = new CoreLibrary.TrialManagement();
                ldtblJobs = objDBTrials.GetJobInfo(Convert.ToString(intTrialID),hinhJobID.Value, Convert.ToString(ldbltzdiff));
                lblHeading.Text = lblHeading.Text + " : " + ldtblJobs.Rows[0]["JOBNAME"].ToString();

                if (ldtblJobs.Rows.Count > 0)
                {
                    txtName.Text = ldtblJobs.Rows[0]["JOBNAME"].ToString();
                    txtDescription.Text = ldtblJobs.Rows[0]["JOBDESCRIPTION"].ToString();
                    cboStatus.SelectedValue = ldtblJobs.Rows[0]["STATUS"].ToString();
                    hinhStatus.Value = ldtblJobs.Rows[0]["STATUS"].ToString();
                    hinhFrequency.Value = ldtblJobs.Rows[0]["FREQUENCY"].ToString();
                    txtBackupPath.Text = ldtblJobs.Rows[0]["BACKUPPATH"].ToString();
                    txtName.Enabled = false;
                    txtDescription.Enabled = false;
                    if (ldtblJobs.Rows[0]["FREQUENCY"].ToString() == "D")
                    {
                        rbOnDemand.Checked = true;
                        rbOnDemand.Enabled = false;
                        rbRecurring.Enabled = false;
                        rbRecurring.Checked = false;
                        txtStartDate.Enabled = false;
                        cboMinutes.Enabled = false;
                        cboHours.Enabled = false;
                        txtBackupPath.Enabled = false;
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
                        txtStartDate.Enabled = true;
                        cboMinutes.Enabled = true;
                        cboHours.Enabled = true;
                        pnlDate.Visible = true;
                        pnlDate.Style["display"] = "block";
                        if (ldtblJobs.Rows[0]["FREQUENCYTYPE"].ToString() == "0")
                        {
                            radDaily.Checked = true;
                        }
                        else if (ldtblJobs.Rows[0]["FREQUENCYTYPE"].ToString() == "1")
                        {
                            radWeekly.Checked = true;
                            pnlWeekDays.Style["display"] = "block";
                        }
                        else if (ldtblJobs.Rows[0]["FREQUENCYTYPE"].ToString() == "2")
                        {
                            radMonthly.Checked = true;
                            pnlMonth.Style["display"] = "block";
                        }

                        string strDays = string.Empty;
                        strDays = ldtblJobs.Rows[0]["FREQUENCYMONTH"].ToString();

                        if (ldtblJobs.Rows[0]["FREQUENCYMONTH"].ToString() != "")
                        {
                            if (ldtblJobs.Rows[0]["FREQUENCYTYPE"].ToString() == "1")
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
                                txtDay.Text = ldtblJobs.Rows[0]["FREQUENCYMONTH"].ToString();
                            }
                        }

                        string[] lstrarrStartTime = Convert.ToString(ldtblJobs.Rows[0]["STARTTIME"]).Split(':');
                        cboHours.SelectedValue = lstrarrStartTime[0].Trim();
                        cboMinutes.SelectedValue = lstrarrStartTime[1].Trim();
                        txtStartDate.Text = Convert.ToString(ldtblJobs.Rows[0]["STARTDATE"]);
                        if (hinhFrequency.Value == "D" && ldtblJobs.Rows[0]["JOBSTATUS"].ToString() == "Success")
                        {
                            ChangeControlStatus(false);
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
                if (ldtblJobs != null)
                    ldtblJobs.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        #endregion

        #region ChangeControlStatus
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to enable and disable the controls in this page
        Author        : PRAKASH NATARAJAN
        Arguments     : status
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private void ChangeControlStatus(bool status)
        {

            foreach (Control c in Page.Controls)
                foreach (Control ctrl in c.Controls)

                    if (ctrl is TextBox)

                        ((TextBox)ctrl).Enabled = status;

                    else if (ctrl is Button)

                        ((Button)ctrl).Enabled = status;

                    else if (ctrl is RadioButton)

                        ((RadioButton)ctrl).Enabled = status;

                    else if (ctrl is ImageButton)

                        ((ImageButton)ctrl).Enabled = status;

                    else if (ctrl is CheckBox)

                        ((CheckBox)ctrl).Enabled = status;

                    else if (ctrl is DropDownList)

                        ((DropDownList)ctrl).Enabled = status;

                    else if (ctrl is HyperLink)

                        ((HyperLink)ctrl).Enabled = status;

        }
        #endregion
    }
}