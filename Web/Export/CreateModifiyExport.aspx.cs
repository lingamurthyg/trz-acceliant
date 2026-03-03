/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Roles
File Name : CreateModifiyExport.aspx.cs
Type : User Interface 
Description : This class is used to create and modify export
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 8-Aug-2013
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
using System.Data;
using System.Data.Odbc;
using System.IO;
using System.Collections;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
namespace Acceliant.Export
{
    public partial class CreateModifiyExport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strCreateUpdatePermission = string.Empty;
        public string strSectionCount = "0";
        public string strVisitCount = "0";
        public string strPageType = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            Initialize();
            if (!IsPostBack)           
                Localization();
            GetAllSections();
            GetAllVisits();
            if (Convert.ToString(ViewState["JOBID"]) != string.Empty)
                GetScheduleLog();
            radExportBySite.Attributes.Add("onclick", "javascript:return SiteSelected();");
            radExportBySubject.Attributes.Add("onclick", "javascript:return SubjectSelected();");
            radOnDemand.Attributes.Add("onclick", "javascript:return OnDemand('" + radOnDemand.ClientID + "')");
            radRecurring.Attributes.Add("onclick", "javascript:return Recurring('" + radRecurring.ClientID + "')");
            radDaily.Attributes.Add("onclick", "javascript:return Daily('" + radDaily.ClientID + "')");
            radWeekly.Attributes.Add("onclick", "javascript:return Weekly('" + radWeekly.ClientID + "')");
            radMonthly.Attributes.Add("onclick", "javascript:return Monthly('" + radMonthly.ClientID + "')");
            cmdSelectSite.Attributes.Add("onclick", "javascript:return openSiteWindow('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "')");
            cmdSave.Attributes.Add("onclick", "javascript: ValidateCodelist()");
            chkHeader.Attributes.Add("onclick", "javascript:HeaderClick();");
            chkHeadrVisits.Attributes.Add("onclick", "javascript:HeaderVisitClick();");
            strPageType = Convert.ToString(ViewState["Type"]);
            txtSubjectIDs.Attributes.Add("readonly", "readonly");
            txtSiteIDs.Attributes.Add("readonly", "readonly");
            txtStartDate.Attributes.Add("readonly", "readonly");  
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
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                if (Request.QueryString["JOBID"] != null)
                    ViewState["JOBID"] = Request.QueryString["JOBID"].ToString();
                if (Request.QueryString["Type"] != null)
                    ViewState["Type"] = Request.QueryString["Type"].ToString();
                if (Convert.ToString(ViewState["CreatePermission"]) == string.Empty)
                    GetPermissions();
                else
                    strCreateUpdatePermission = ViewState["CreatePermission"].ToString();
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
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[56];
                strarrResourceId[0] = "RES_LBL_EXPORTFILEOPTIONS";
                strarrResourceId[1] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[2] = "RES_LBL_CREATE";
                strarrResourceId[3] = "RES_LBL_CANCEL";
                strarrResourceId[4] = "RES_LBL_EXPORT";
                strarrResourceId[5] = "RES_LBL_RESET";
                strarrResourceId[6] = "RES_LBL_FORMAT";
                strarrResourceId[7] = "RES_LBL_LABELCOLUMNSLABELEDNATURALLANG";
                strarrResourceId[8] = "RES_LBL_FIELDCOLUMNSLABELEDDBFIELDNAMES";
                strarrResourceId[9] = "RES_LBL_EXPORTCODELISTOPTION";
                strarrResourceId[10] = "RES_LBL_EXPORTCODELISTOPTIONCODENAME";
                strarrResourceId[11] = "RES_LBL_EXPORTCODELISTOPTIONCODEVAL";
                strarrResourceId[12] = "RES_LBL_EXPORTTYPE";
                strarrResourceId[13] = "RES_BTN_DEFAULTSREMREEXPORTED";
                strarrResourceId[14] = "RES_BTN_SREMRESEPERATELY";
                strarrResourceId[15] = "RES_LBL_FILETYPE";
                strarrResourceId[16] = "RES_LBL_SELECTFILETYPETOEXPORT";
                strarrResourceId[17] = "RES_LBL_SAS";
                strarrResourceId[18] = "RES_LBL_EXCELLOWERCASE";
                strarrResourceId[19] = "RES_LBL_CDISC";
                strarrResourceId[20] = "RES_LBL_CSVLOWERCASE";
                strarrResourceId[21] = "RES_LBL_TXT";
                strarrResourceId[22] = "RES_BTN_COMPRESSEXPORTFILES";
                strarrResourceId[23] = "RES_LBL_FILTERTABLETOEXPORT";
                strarrResourceId[24] = "RES_LBL_SITE";
                strarrResourceId[25] = "RES_BTN_SELECTSITE";
                strarrResourceId[26] = "RES_BTN_SUBJECTID";
                strarrResourceId[27] = "RES_LBL_NOWILDCARDORRANGEFILTERING";
                strarrResourceId[28] = "RES_BTN_SAVECHANGES";

                strarrResourceId[29] = "RES_LBL_RENEWALFREQ";
                strarrResourceId[30] = "RES_BTN_ONDEMAND";
                strarrResourceId[31] = "RES_BTN_RECURRING";
                strarrResourceId[32] = "RES_LBL_IFRECURRINGSTARTDATE_1";
                strarrResourceId[33] = "RES_LBL_IFRECURRINGSTARTDATE_2";
                strarrResourceId[34] = "RES_LBL_MODJOBS_TIME";
                strarrResourceId[35] = "RES_LBL_MODJOBS_DAILY";
                strarrResourceId[36] = "RES_LBL_MODJOBS_WKLY";
                strarrResourceId[37] = "RES_LBL_SCHJOBS_MNTLY";
                strarrResourceId[38] = "RES_LBLDAYOFEVERYMONTH_1";
                strarrResourceId[39] = "RES_LBLDAYOFEVERYMONTH_2";
                strarrResourceId[40] = "RES_TRMLIST_JBNM";
                strarrResourceId[41] = "RES_LBL_DESCRIPTION";
                strarrResourceId[42] = "RES_MSG_SELECTTABLETOEXPORT";
                strarrResourceId[43] = "RES_MSG_YOUWILLRECEIVEMSGCHKINBOX";
                strarrResourceId[44] = "RES_LBL_SECTIONS";
                strarrResourceId[45] = "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS";
                strarrResourceId[46] = "RES_MSG_SITEIDREPEATEDENTERDIFFID";
                strarrResourceId[47] = "RES_MSG_SUBIDREPEATEDENTERDIFFID";
                strarrResourceId[48] = "RES_MSG_SUBJIDNOSPECIALCHARS";
                strarrResourceId[49] = "RES_MSG_SITENOTALLOWEDFORLOGGEDINUSER";
                strarrResourceId[50] = "RES_MSG_INVALIDSUBJECTIDSITENOTASSIGNEDTOUSER";
                strarrResourceId[51] = "RES_BTN_CODELISTS";
                strarrResourceId[52] = "RES_LBL_ECRFDBTABLESNOTDEFINED";
                strarrResourceId[53] = "RES_LBL_VISIT";
                strarrResourceId[54] = "RES_LBL_UNSCHEDULEDVISITS";
                strarrResourceId[55] = "RES_IMG_SUBJECTLEFTTOP_TTIP_SUBJECTLIST";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                vsumExport.HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                if (Convert.ToString(ViewState["JOBID"]) != string.Empty)
                {
                    cmdSave.Text = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    cmdSave.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                }
                lblFormat.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                radFormatLabel.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                radFormatField.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblCodelistFormat.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                radCodeName.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                radCodeValue.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblExportType.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                radExportTypeDefault.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                radExportTypeSREMRE.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                lblFileType.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                lblSelectFileType.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();

                string[] strarrFileTypeId = { "XPT", "XLS", "XML", "CSV", "TXT" };
                int lintarrLoop=0;
                for(int lintcboLoop=17;lintcboLoop<=21;lintcboLoop++)
                {
                    ListItem liFileType = new ListItem(dtblResources.Rows[lintcboLoop]["RESOURCEVALUE"].ToString(), strarrFileTypeId[lintarrLoop].ToString());
                    cboFileType.Items.Add(liFileType);
                    lintarrLoop++;
                }

                chkCompress.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                lblExportBy.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                radExportBySite.Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                cmdSelectSite.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                radExportBySubject.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                lblExportFilterMessage.Text = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();

                lblRenewalFrequency.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                radOnDemand.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                radOnDemand.Checked = true;
                radRecurring.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                lblIfRecurringStart.Text = dtblResources.Rows[32]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                lblTime.Text = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                radDaily.Text = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                radWeekly.Text = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                radMonthly.Text = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                lblDay.Text = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                lblDayOfeveryMonth.Text = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                lblSchedlueName.Text = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                lblScheduleDesc.Text = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTTABLETOEXPORT"] = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_YOUWILLRECEIVEMSGCHKINBOX"] = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                lblSectionList.Text = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                lblVisitList.Text = dtblResources.Rows[53]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_STARTDATEMUSTBELATERTHANTODAYS"] = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();

                ViewState["RES_LBL_UNSCHEDULEDVISITS"] = dtblResources.Rows[54]["RESOURCEVALUE"].ToString();
                hinhSiteIDsErrMsg.Value = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                hinhSubjectIDsErrMsg.Value = dtblResources.Rows[47]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[48]["RESOURCEVALUE"].ToString();

                ViewState["RES_MSG_SITENOTALLOWEDFORLOGGEDINUSER"] = dtblResources.Rows[49]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_INVALIDSUBJECTIDSITENOTASSIGNEDTOUSER"] = dtblResources.Rows[50]["RESOURCEVALUE"].ToString();
                ViewState["RES_BTN_CODELISTS"] = dtblResources.Rows[51]["RESOURCEVALUE"].ToString();
                ViewState["ECRFNOTDEFINED"] = dtblResources.Rows[52]["RESOURCEVALUE"].ToString();
                ViewState["SubjectList"] = dtblResources.Rows[55]["RESOURCEVALUE"].ToString();
                lblDeployedMsg.Text = Convert.ToString(ViewState["ECRFNOTDEFINED"]);
                string[] strarrRepErrorResourceId = { "RES_MSG_EMPTY_NAME_VALIDATE", "RES_MSG_ENTERAVALIDNAME", "RES_MSG_EXPORDEFINVALIDSTARTINGCHAR", "RES_MSG_EXPORTDEFNOSPECIALCHARATSTART", "RES_MSG_EXPORTDEFEXCEEDLENGTH" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrRepErrorResourceId);
                hinhScheduleNameMsg.Value = dtblResources.Rows[0][1].ToString() + "|" + dtblResources.Rows[1][1].ToString() + "|" + dtblResources.Rows[2][1].ToString() + "|" + dtblResources.Rows[3][1].ToString() + "|" + dtblResources.Rows[4][1].ToString();

                string[] strarrSchRepErrorResourceId = { "RES_MSG_EMPTYSELECTEDDATE", "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS", "RES_MSG_SELECTATLEASTONEDAY", "RES_MSG_SELECTTHEDAY" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrSchRepErrorResourceId);
                hinhSchErrorMsg.Value = dtblResources.Rows[0][1].ToString() + "|" + dtblResources.Rows[1][1].ToString() + "|" + dtblResources.Rows[2][1].ToString() + "|" + dtblResources.Rows[3][1].ToString();

                string[] strarrWeekDayResourceId = { "RES_LBL_WEEKDAYS_SUNDAY", "RES_LBL_WEEKDAYS_MONDAY", "RES_LBL_WEEKDAYS_TUESDAY", "RES_LBL_WEEKDAYS_WEDNESDAY", "RES_LBL_WEEKDAYS_THURSDAY", "RES_LBL_WEEKDAYS_FRIDAY", "RES_LBL_WEEKDAYS_SATURDAY" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrWeekDayResourceId);
                for(int lintWeekLoop = 0;lintWeekLoop<=6;lintWeekLoop++)
                    chlWeek.Items[lintWeekLoop].Text = dtblResources.Rows[lintWeekLoop]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if(dtblResources!=null)
                    dtblResources.Dispose();
                if (objGlobalization!=null)
                    objGlobalization = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2600");
                if (dtblRole.Rows.Count > 0)
                {
                    strCreateUpdatePermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["CreatePermission"] = strCreateUpdatePermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
            }
        }
        #region GetAllVisits
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllVisits
        Description : This Method is used to get all Visits
        Author : Mohammed kabir Rebai S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAllVisits()
        {
            Acceliant.CoreLibrary.Export objDBExport = null;
            DataTable dtblVisits = new DataTable();           
            try
            {
                objDBExport = new CoreLibrary.Export();
                dtblVisits = objDBExport.GetAllVisits(strTrialName, false);
                if (dtblVisits.Rows.Count > 0)
                {                   
                    pnlMessage.Visible = false;
                    pnlPageDetail.Visible = true;
                }
                else
                {
                    pnlMessage.Visible = true;
                    pnlPageDetail.Visible = false;
                }
                dtlVisits.DataSource = dtblVisits;
                dtlVisits.DataBind();
                strVisitCount = dtblVisits.Rows.Count.ToString();
            }
            catch (Exception ExGetAllVisits)
            {
                AccLogHandler.LogException(strTrialName, ExGetAllVisits);
            }
            finally
            {
                if (objDBExport != null)
                {
                    objDBExport = null;
                }
            }
        }
        #endregion
        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetAllSections
      Description : This Method is used to get all sections
      Author : GOWRISHANKAR S
      Arguments : N/A
      Returns : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void GetAllSections()
        {
            Acceliant.CoreLibrary.Export objDBExport = null;
            DataTable dtblSections = new DataTable();
            DataRow drSec;
            try
            {
                objDBExport = new CoreLibrary.Export();
                dtblSections = objDBExport.GetAllSections(strTrialName, Convert.ToInt16(Session["RoleID"]));
                if (dtblSections.Rows.Count > 0)
                {
                    drSec = dtblSections.NewRow();
                    drSec["SECTIONID"] = "-100";
                    drSec["SECTIONNAME"] = Convert.ToString(ViewState["RES_BTN_CODELISTS"]);
                    drSec["SECTIONLABEL"] = Convert.ToString(ViewState["RES_BTN_CODELISTS"]);
                    dtblSections.Rows.Add(drSec);
                    drSec = dtblSections.NewRow();
                    drSec["SECTIONID"] = "-200";
                    drSec["SECTIONNAME"] = Convert.ToString(ViewState["SubjectList"]);
                    drSec["SECTIONLABEL"] = Convert.ToString(ViewState["SubjectList"]);
                    dtblSections.Rows.Add(drSec);
                    dtblSections.AcceptChanges();
                    pnlMessage.Visible = false;
                    pnlPageDetail.Visible = true;
                }
                else
                {
                    pnlMessage.Visible = true;
                    pnlPageDetail.Visible = false;
                }
                dtlSection.DataSource = dtblSections;
                dtlSection.DataBind();
                strSectionCount = dtblSections.Rows.Count.ToString();
            }
            catch (Exception ExGetAllSections)
            {
                AccLogHandler.LogException(strTrialName, ExGetAllSections);
            }
            finally
            {
                if (objDBExport != null)
                {
                    objDBExport = null;
                }
            }
        }           
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetScheduleLog
        Description : This Method is used to get selected job's information
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetScheduleLog()
        {
            DataTable dtblScheduleInfo = new DataTable();
            string strResourceDesc = string.Empty;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);           
            Acceliant.CoreLibrary.Export objExport = null;
            int intTotalRecords = 0;
           // string lstrWhereCondition = " AND JOBID = " + ViewState["JOBID"].ToString();
            string lstrWhereCondition = string.Empty;
            string lstrFrequencyType = string.Empty;
            string lstrFrequency = string.Empty;
            string lstrSections = string.Empty; 
            string lstrSiteorSubjectIDs =string.Empty;
            try
            {
                objExport = new CoreLibrary.Export();                
                dtblScheduleInfo = objExport.GetScheduleLog( ViewState["JOBID"].ToString(),strTrialName, strLoginID, lstrWhereCondition, "JOBID", pdbltzdiff.ToString(), 1, 1, ref intTotalRecords);
                if (dtblScheduleInfo.Rows.Count > 0)
                {
                    lstrSiteorSubjectIDs = objExport.GetJobSiteSubjects(strTrialName, Convert.ToInt32(ViewState["JOBID"]), Convert.ToInt32(dtblScheduleInfo.Rows[0]["EXPORTBY"]), null);
                    if (Convert.ToString(dtblScheduleInfo.Rows[0]["FORMATTYPE"])=="0")
                    {
                        radFormatLabel.Checked = true;
                        radFormatField.Checked = false;
                    }
                    else
                    {
                        radFormatLabel.Checked = false;
                        radFormatField.Checked = true;
                    }




                    if (Convert.ToString(dtblScheduleInfo.Rows[0]["CODELISTTYPE"]) == "0")
                    {
                        radCodeName.Checked = true;
                        radCodeValue.Checked = false;
                    }
                    else
                    {
                        radCodeName.Checked = false;
                        radCodeValue.Checked = true;
                    }

                    if (Convert.ToString(dtblScheduleInfo.Rows[0]["EXPORTTYPE"]) == "0")
                    {
                        radExportTypeDefault.Checked = true;
                        radExportTypeSREMRE.Checked = false;
                    }
                    else
                    {
                        radExportTypeDefault.Checked = false;
                        radExportTypeSREMRE.Checked = true;
                    }

                    cboFileType.SelectedValue = Convert.ToString(dtblScheduleInfo.Rows[0]["FILETYPE"]);
                    if (Convert.ToString(dtblScheduleInfo.Rows[0]["FILETYPE"]) == "1")
                    {
                        chkCompress.Checked = true;
                    }
                    else
                    {
                        chkCompress.Checked = false;
                    }

                    if (Convert.ToString(dtblScheduleInfo.Rows[0]["EXPORTBY"]) == "0")
                    {
                        radExportBySite.Checked = true;
                        radExportBySubject.Checked = false;
                        txtSubjectIDs.Attributes.Add("readonly", "readonly");
                        txtSubjectIDs.Text = string.Empty;
                        txtSiteIDs.Text = lstrSiteorSubjectIDs;
                    }
                    else
                    {
                        radExportBySite.Checked = false;
                        radExportBySubject.Checked = true;
                        txtSiteIDs.Text = string.Empty;
                        txtSiteIDs.Attributes.Add("readonly", "readonly");
                        txtSubjectIDs.Text = lstrSiteorSubjectIDs;
                    }

                    lstrSections = Convert.ToString(dtblScheduleInfo.Rows[0]["SELECTEDSECTIONS"]);

                    foreach (DataListItem dtlItem in dtlSection.Items)
                    {
                        CheckBox chkSelect = (CheckBox)dtlItem.FindControl("chkSelect");
                        Label lblSectionName = (Label)dtlItem.FindControl("lblSectionName");
                        HiddenField hinhSectionID = (HiddenField)dtlItem.FindControl("hinhSectionID");
                        if (lstrSections.Contains(hinhSectionID.Value.Trim()))
                        {
                            chkSelect.Checked = true;
                        }
                    }

                    radOnDemand.Enabled = false;
                    radOnDemand.Checked = false;
                    radRecurring.Checked = true;

                    txtScheduleName.Text = Convert.ToString(dtblScheduleInfo.Rows[0]["JOBNAME"]);
                    txtScheduleDesc.Text = Convert.ToString(dtblScheduleInfo.Rows[0]["JOBDESCRIPTION"]);

                    string[] lstrarrStartTime = Convert.ToString(dtblScheduleInfo.Rows[0]["STARTTIME"]).Split(':');
                    cboHours.SelectedValue = lstrarrStartTime[0].Trim();
                    cboMinutes.SelectedValue = lstrarrStartTime[1].Trim();
                    txtStartDate.Text = Convert.ToString(dtblScheduleInfo.Rows[0]["STARTDATE"]);
                    lstrFrequencyType = Convert.ToString(dtblScheduleInfo.Rows[0]["FREQUENCYTYPE"]).Trim();
                    lstrFrequency = Convert.ToString(dtblScheduleInfo.Rows[0]["FREQUENCY"]).Trim();
                    if (lstrFrequencyType == "D")
                    {
                        radDaily.Checked = true;
                    }
                    else if (lstrFrequencyType == "W")
                    {
                        radWeekly.Checked = true;
                        for (int lintWeekLoop = 0; lintWeekLoop <= 6; lintWeekLoop++)
                        {
                            if (lstrFrequency.Contains(lintWeekLoop.ToString()))
                                chlWeek.Items[lintWeekLoop].Selected = true;
                        }
                    }
                    else if (lstrFrequencyType == "M")
                    {
                        radMonthly.Checked = true;
                        txtDay.Text = lstrFrequency;
                    }
                }
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblScheduleInfo.Dispose();
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ExportData
        Description : This Method is used to place the export request in queue
        Author : GOWRISHANKAR S
        Arguments : lstrSectionIDs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool ExportData(string lstrSectionIDs, string lstrVisitIDs)
        {
            string lstrExportDetails = string.Empty;
            string lstrFreqType = string.Empty;
            string lstrFreqDate = string.Empty;
            string lstrFreq = string.Empty;
            int lintFormatType = 0;
            int lintCodeListType = 0;
            int lintExportType = 0;
            string lstrFileType = string.Empty;
            int lintCompressFile = 0;
            string lstrSiteSubjectID = string.Empty;
            string lstrSelectedSiteIDs = string.Empty;
            string lstrSelectedSubjectIDs = string.Empty;
            CoreLibrary.Export objExport = null; 
            Hashtable htblJobDetail = null;
            bool lblnReturn = false;
            try
            {
                if (radFormatLabel.Checked)
                    lintFormatType = 0;
                else
                    lintFormatType = 1;
                if (radCodeName.Checked)
                    lintCodeListType = 0;
                else
                    lintCodeListType = 1;
                if (radExportTypeDefault.Checked)
                    lintExportType = 0;
                else
                    lintExportType = 1;
                lstrFileType = cboFileType.SelectedValue;
                lstrSelectedSubjectIDs = "N/A";
                lstrSelectedSiteIDs = "N/A";
                if (radExportBySite.Checked)
                {
                    lstrSelectedSubjectIDs = "N/A";
                    //lintExportType = 0;
                    if (txtSiteIDs.Text.Trim() != string.Empty)
                    {
                        lstrSiteSubjectID = txtSiteIDs.Text.TrimEnd(',');
                        lstrSelectedSiteIDs = lstrSiteSubjectID;
                    }
                }
                else
                {
                    lstrSelectedSiteIDs = "N/A";
                    //lintExportType = 1;
                    if (txtSubjectIDs.Text.Trim() != string.Empty)
                    {
                        lstrSiteSubjectID = txtSubjectIDs.Text.TrimEnd(',');
                        lstrSelectedSubjectIDs = lstrSiteSubjectID;
                    }
                }
                if (radDaily.Checked)
                    lstrFreqType = "D";
                else if (radWeekly.Checked)
                {
                    lstrFreqType = "W";
                    for (int lintLoop = 0; lintLoop < 7; lintLoop++)
                    {
                        if (chlWeek.Items[lintLoop].Selected == true)
                            lstrFreq = lstrFreq + chlWeek.Items[lintLoop].Value + ",";
                    }
                }
                else if (radMonthly.Checked)
                {
                    lstrFreqType = "M";
                    lstrFreq = txtDay.Text.Trim();
                }
                lstrFreq = lstrFreq.TrimEnd(',');
                lstrFreqDate = txtStartDate.Text.Trim() + " " + cboHours.SelectedValue + ":" + cboMinutes.SelectedValue;
                if (chkCompress.Checked)
                    lintCompressFile = 1;
                htblJobDetail = new Hashtable();
                htblJobDetail.Add("SectionIDs", lstrSectionIDs);
                htblJobDetail.Add("FormatType", lintFormatType.ToString());
                htblJobDetail.Add("SiteIDs", lstrSelectedSiteIDs);
                htblJobDetail.Add("SubjectIDs", lstrSelectedSubjectIDs);
                htblJobDetail.Add("FileType", lstrFileType);
                htblJobDetail.Add("ExportType", lintExportType.ToString());
                htblJobDetail.Add("CompressFile", lintCompressFile.ToString());
                htblJobDetail.Add("CodeListType", lintCodeListType.ToString());
                htblJobDetail.Add("VisitIDs", lstrVisitIDs);
                objExport = new CoreLibrary.Export();
                lblnReturn= objExport.ExportData(strTrialName, strLoginID, htblJobDetail);
                lblMessage.Visible = true;
                lblMessage.Text = Convert.ToString(ViewState["RES_MSG_YOUWILLRECEIVEMSGCHKINBOX"]);
            }
            catch (Exception ExExportData)
            {
                throw ExExportData;
            }
            finally
            {
                if (objExport != null)
                    objExport = null;
            }
            return lblnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ScheduleExport
        Description : This Method is used to store the export schedule in Database
        Author : GOWRISHANKAR S
        Arguments : pstrSelectedSections
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool ScheduleExport(string pstrSelectedSections)
        {
            Hashtable htblJobDetail = null;
            int lintJobID = 0;
            string lstrFreqType = string.Empty;
            string lstrFreqDate = string.Empty;
            string lstrFreq = string.Empty;
            int lintFormatType = 0;
            int lintCodeListType = 0;
            int lintExportType = 0;
            string lstrFileType = string.Empty;
            int lintCompressFile = 0;
            int lintExportBy = 0;
            string lstrSiteSubjectID = string.Empty;
            CoreLibrary.Export objExport = null;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            DateTime ldteFreqDate = System.DateTime.Now;
            bool lblnReturn = false;
            string lstrSelectedSiteIDs = string.Empty;
            string lstrSelectedSubjectIDs = string.Empty;
            try
            {
                if (radFormatLabel.Checked)
                    lintFormatType = 0;
                else
                    lintFormatType = 1;
                if (radCodeName.Checked)
                    lintCodeListType = 0;
                else
                    lintCodeListType = 1;
                if (radExportTypeDefault.Checked)
                    lintExportType = 0;
                else
                    lintExportType = 1;
                lstrFileType = cboFileType.SelectedValue;
                lstrSelectedSubjectIDs = "N/A";
                lstrSelectedSiteIDs = "N/A";

                if (radExportBySite.Checked)
                {
                    lstrSelectedSubjectIDs = "N/A";
                    lintExportBy = 0;
                    if (txtSiteIDs.Text.Trim() != string.Empty)
                    {
                        lstrSiteSubjectID = txtSiteIDs.Text.TrimEnd(',');
                        lstrSelectedSiteIDs = lstrSiteSubjectID;
                    }
                }
                else
                {
                    lstrSelectedSiteIDs = "N/A";
                    lintExportBy = 1;
                    if (txtSubjectIDs.Text.Trim() != string.Empty)
                    {
                        lstrSiteSubjectID = txtSubjectIDs.Text.TrimEnd(',');
                        lstrSelectedSubjectIDs = lstrSiteSubjectID;
                    }
                }
                if (radDaily.Checked)
                    lstrFreqType = "D";
                else if (radWeekly.Checked)
                {
                    lstrFreqType = "W";
                    for (int lintLoop = 0; lintLoop < 7; lintLoop++)
                    {
                        if (chlWeek.Items[lintLoop].Selected == true)
                            lstrFreq = lstrFreq + chlWeek.Items[lintLoop].Value + ",";
                    }
                }
                else if (radMonthly.Checked)
                {
                    lstrFreqType = "M";
                    lstrFreq = txtDay.Text.Trim();
                }
                lstrFreq = lstrFreq.TrimEnd(',');
                ldteFreqDate = Convert.ToDateTime(txtStartDate.Text.Trim() + " " + cboHours.SelectedValue + ":" + cboMinutes.SelectedValue);
                ldteFreqDate = ldteFreqDate.AddMinutes(-(pdbltzdiff) * 60);
                lstrFreqDate = String.Format("{0:MM/dd/yyyy HH:mm:ss}", ldteFreqDate);
                if (chkCompress.Checked)
                    lintCompressFile = 1;

                htblJobDetail = new Hashtable();
                if (Convert.ToString(ViewState["JOBID"]) != string.Empty)
                    lintJobID = Convert.ToInt32(ViewState["JOBID"]);
                htblJobDetail.Add("JOBID", lintJobID.ToString());
                htblJobDetail.Add("JOBNAME", txtScheduleName.Text.Trim());
                htblJobDetail.Add("JOBDESCRIPTION", txtScheduleDesc.Text.Trim());
                htblJobDetail.Add("STATUS", "1");
                htblJobDetail.Add("FREQUENCYTYPE", lstrFreqType);
                htblJobDetail.Add("FREQUENCYDATE", lstrFreqDate);
                htblJobDetail.Add("FREQUENCY", lstrFreq);
                htblJobDetail.Add("FORMATTYPE", lintFormatType.ToString());
                htblJobDetail.Add("CODELISTTYPE", lintCodeListType.ToString());
                htblJobDetail.Add("EXPORTTYPE", lintExportType.ToString());
                htblJobDetail.Add("FILETYPE", lstrFileType);
                htblJobDetail.Add("COMPRESSFILE", lintCompressFile);
                htblJobDetail.Add("EXPORTBY", lintExportBy);
                htblJobDetail.Add("SELECTEDSECTIONS", pstrSelectedSections);
                htblJobDetail.Add("SITEORSUBJECTID", lstrSiteSubjectID);
                objExport = new CoreLibrary.Export();
                lblnReturn = objExport.ScheduleExport(strTrialName, strLoginID, htblJobDetail, pdbltzdiff.ToString());
            }
            catch (Exception ExScheduleExport)
            {
                throw ExScheduleExport;
            }
            finally
            {
            }
            return lblnReturn;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : VerifySelectedSubjects
        Description : This Method is used to verify the selected sites/subjects
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool VerifySelectedSubjects()
        {
            bool lblnReturn = false;
            CoreLibrary.Export objExport = null;
            string lstrSiteSubjectIDs = string.Empty;
            try
            {
                if (txtSiteIDs.Text == string.Empty && txtSubjectIDs.Text.Trim() == string.Empty)
                {
                    lblnReturn = true;
                }
                else
                {
                    if (radExportBySite.Checked)
                    {
                        lstrSiteSubjectIDs = txtSiteIDs.Text.TrimEnd(',');
                    }
                    else
                    {
                        lstrSiteSubjectIDs = txtSubjectIDs.Text.TrimEnd(',');
                    }
                    objExport = new CoreLibrary.Export();
                    lblnReturn = objExport.VerifySelectedSiteSubjects(strTrialName, radExportBySite.Checked, lstrSiteSubjectIDs);
                }
            }
            catch (Exception ExVerifySelectedSubjects)
            {
                throw ExVerifySelectedSubjects;
            }
            finally
            {
            }
            return lblnReturn;
        }
        protected void cmdSave_Click(object sender, EventArgs e)
        {
            string lstrSectionIDs = string.Empty;
            string lstrVisitIDs = string.Empty;
            DateTime ldteFreqDate = System.DateTime.Now;
            bool lblnRedirect = false;
            try
            {              
                lstrSectionIDs = Convert.ToString(hinhSelectedSectionIDs.Value);
                lstrSectionIDs = string.Join(",", lstrSectionIDs.Split(',').Distinct().ToArray());
                lstrSectionIDs = lstrSectionIDs.TrimEnd(',');

                //Visit
                foreach (DataListItem dtlItem in dtlVisits.Items)
                {
                    CheckBox chkVisitSelect = (CheckBox)dtlItem.FindControl("chkVisitSelect");
                    HiddenField hinhVisitID = (HiddenField)dtlItem.FindControl("hinhVisitID");
                    if (chkVisitSelect.Checked)
                    {
                        lstrVisitIDs = lstrVisitIDs + hinhVisitID.Value + ",";
                    }
                }
                lstrVisitIDs = lstrVisitIDs.TrimEnd(',');   

                if (lstrSectionIDs.Length == 0 )
                {
                    cmdSelectSite.Enabled = true;
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_SELECTTABLETOEXPORT"]);
                    GetAllSections();
                    if (radExportBySubject.Checked)
                        cmdSelectSite.Enabled = false;
                    return;
                }
               
                if (VerifySelectedSubjects())
                {
                    if (radOnDemand.Checked)
                    {
                        if (ExportData(lstrSectionIDs, lstrVisitIDs))
                        {
                            GetAllSections();
                            GetAllVisits();
                        }
                    }
                    else
                    {
                        ldteFreqDate = Convert.ToDateTime(txtStartDate.Text.Trim() + " " + cboHours.SelectedValue + ":" + cboMinutes.SelectedValue);
                        if (ldteFreqDate < Convert.ToDateTime(System.DateTime.Now.ToShortDateString()))
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = Convert.ToString(ViewState["RES_MSG_STARTDATEMUSTBELATERTHANTODAYS"]);
                            return;
                        }
                        else
                        {
                            if (ScheduleExport(lstrSectionIDs))
                            {
                                lblnRedirect = true;
                            }
                        }
                    }
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_INVALIDSUBJECTIDSITENOTASSIGNEDTOUSER"]);
                    return;
                }
            }
            catch (Exception ExSave)
            {
                AccLogHandler.LogException(strTrialName, ExSave);
            }
            finally
            {
            }
            if(lblnRedirect)
                Response.Redirect("~/Export/ExportJobList.aspx?PageSelected=ExportJobList");
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description : This Method is used to Reset page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            try
            {
                foreach (DataListItem dtlItem in dtlSection.Items)
                {
                    CheckBox chkSelect = (CheckBox)dtlItem.FindControl("chkSelect");
                    Label lblSectionName = (Label)dtlItem.FindControl("lblSectionName");
                    HiddenField hinhSectionID = (HiddenField)dtlItem.FindControl("hinhSectionID");
                    chkSelect.Checked = false;
                }

                foreach (DataListItem dtlItem in dtlVisits.Items)
                {
                    CheckBox chkVisitSelect = (CheckBox)dtlItem.FindControl("chkVisitSelect");
                    Label lblVisitLabel = (Label)dtlItem.FindControl("lblVisitLabel");
                    HiddenField hinhVisitID = (HiddenField)dtlItem.FindControl("hinhVisitID");
                    chkVisitSelect.Checked = false;
                }

                lblMessage.Text = string.Empty;
                chkHeader.Checked = false;
                radFormatLabel.Checked = true;
                radFormatField.Checked = false;
                radCodeName.Checked = true;
                radCodeValue.Checked = false;
                radExportTypeDefault.Checked = true;
                radExportTypeSREMRE.Checked = false;
                cboFileType.SelectedIndex = -1;
                chkCompress.Checked = false;
                radExportBySite.Checked = true;
                radExportBySubject.Checked = false;
                txtSubjectIDs.Attributes.Add("readonly", "readonly");
                txtSubjectIDs.Text = string.Empty;
                txtSiteIDs.Text = string.Empty;
                radOnDemand.Checked = true;
                radRecurring.Checked = false;
                txtScheduleName.Text = string.Empty;
                txtScheduleDesc.Text = string.Empty;
                cboHours.SelectedIndex = -1;
                cboMinutes.SelectedIndex = -1;
                txtStartDate.Text = string.Empty;
                radDaily.Checked = true;
                txtDay.Text = string.Empty;
                GetAllSections();
            }
            catch (Exception ExReset)
            {
                AccLogHandler.LogException(strTrialName, ExReset);
            }
            finally
            {
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(ViewState["JOBID"]) != string.Empty)
            {
                Response.Redirect("~/Export/ExportJobList.aspx?PageSelected=ExportJobList");
            }
            else
            {
                Reset();
            }
            
        }

        protected void dtlSection_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                CheckBox chkSelect = (CheckBox)e.Item.FindControl("chkSelect");
                chkSelect.Attributes.Add("onclick", "javascript:return ChildClick()");
            }
        }
        
        protected void dtlVisits_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            if (e.Item.ItemType  == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
            {
                CheckBox chkVisitSelect = (CheckBox)e.Item.FindControl("chkVisitSelect");
                HiddenField hinhSectionIDs = (HiddenField)e.Item.FindControl("hinhSectionIDs");
                string lstrSectionIds = hinhSectionIDs.ClientID;
                chkVisitSelect.Attributes.Add("onclick", "javascript:return ChildVisitClick(" + lstrSectionIds + ")");
             
            }
        }
    }
}

