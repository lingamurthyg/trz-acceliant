/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : CreateUpdateReport.aspx.cs
Type : User Interface 
Description : This class is used to create report schedule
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
using Acceliant.EventHandler;


namespace Acceliant.Reports
{
    public partial class CreateUpdateReport : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strClientID = string.Empty;
        int intReportID = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
              
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                ViewState["FROMPAGE"] = Request.QueryString["FromPage"].ToString();
                intReportID = Convert.ToInt32(Request.QueryString["ReportID"].ToString());
                lblDefinitionName.Text = Request.QueryString["ReportName"].ToString();
                           
                if (!IsPostBack)
                {
                    Localization();
                    radOnDemand.Checked = true;
                    LoadRoleList();
                    GenerateReportFilters();
                    radStopReportGeneration.Visible = false;
                    if (ViewState["FROMPAGE"].ToString() == "Create")
                    {
                        hinhModify.Value = "0";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:HideRecurring('Hide');", true);
                    }
                    ViewState["REPORTDEFID"] = intReportID;
                    if (ViewState["FROMPAGE"].ToString() == "Modify")
                    {
                        hinhModify.Value = "1";
                        GetReportDefinitionID(intReportID);
                        radStopReportGeneration.Visible = true;
                        GetScheduleDetails();
                        SetRoleValue();
                    }
                }
                this.txtReportName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                radOnDemand.Attributes.Add("onclick", "javascript:return OnDemand('" + radOnDemand.ClientID + "')");
                radRecurring.Attributes.Add("onclick", "javascript:return Recurring('" + radRecurring.ClientID + "')");
                radDaily.Attributes.Add("onclick", "javascript:return Daily('" + radDaily.ClientID + "')");
                radWeekly.Attributes.Add("onclick", "javascript:return Weekly('" + radWeekly.ClientID + "')");
                radMonthly.Attributes.Add("onclick", "javascript:return Monthly('" + radMonthly.ClientID + "')");
                radStopReportGeneration.Attributes.Add("onclick", "javascript:return StopReportGenration('" + radStopReportGeneration.ClientID + "')");
                txtStartDate.Attributes.Add("readonly", "readonly");
                this.txtStartDate.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtDay.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                if (ViewState["FROMPAGE"].ToString() != "Create")
                {
                    cmdCreate.Attributes.Add("onclick", "javascript:return Validate('" + radStopReportGeneration.ClientID + "','" + ViewState["STOPREPORTMSG"].ToString() + "')");
                }                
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
                string[] arrstrResourceLabel = new string[60];
                arrstrResourceLabel[0] = "RES_LBL_CREATEREPORTDEFSCHPAGETITLE";
                arrstrResourceLabel[1] = "RES_SUBMONTR_PAGE_TITLE_III";
                arrstrResourceLabel[2] = "RES_LBL_RPTCLINICALTRIAL";
                arrstrResourceLabel[3] ="RES_LBL_CANCEL";
                arrstrResourceLabel[4] ="RES_LBL_CREATE";
                arrstrResourceLabel[5] ="RES_LBL_DEFINITION";
                arrstrResourceLabel[6] ="RES_LBL_REPORTNAME";
                arrstrResourceLabel[7] ="RES_LBL_VIEWINGPRIVILEGES";
                arrstrResourceLabel[8] ="RES_LBL_SELECTMULTIPLEROLES";
                arrstrResourceLabel[9] ="RES_LBL_RENEWALFREQ";
                arrstrResourceLabel[10] ="RES_BTN_ONDEMAND";
                arrstrResourceLabel[11] ="RES_BTN_RECURRING";
                arrstrResourceLabel[12] ="RES_LBL_IFRECURRINGSTARTDATE_1";
                arrstrResourceLabel[13] ="RES_LBL_IFRECURRINGSTARTDATE_2";
                arrstrResourceLabel[14] ="RES_LBL_MODJOBS_TIME";
                arrstrResourceLabel[15] ="RES_LBL_MODJOBS_DAILY";
                arrstrResourceLabel[16] ="RES_LBL_MODJOBS_WKLY";
                arrstrResourceLabel[17] ="RES_LBL_SCHJOBS_MNTLY";
                arrstrResourceLabel[18] ="RES_LBL_WEEKDAYS_SUNDAY";
                arrstrResourceLabel[19] ="RES_LBL_WEEKDAYS_MONDAY";
                arrstrResourceLabel[20] ="RES_LBL_WEEKDAYS_TUESDAY";
                arrstrResourceLabel[21] ="RES_LBL_WEEKDAYS_WEDNESDAY";
                arrstrResourceLabel[22] ="RES_LBL_WEEKDAYS_THURSDAY";
                arrstrResourceLabel[23] ="RES_LBL_WEEKDAYS_FRIDAY";
                arrstrResourceLabel[24] ="RES_LBL_WEEKDAYS_SATURDAY";
                arrstrResourceLabel[25] ="RES_LBLDAYOFEVERYMONTH_1";
                arrstrResourceLabel[26] ="RES_LBLDAYOFEVERYMONTH_2";
                arrstrResourceLabel[27] ="RES_LBL_FILTERSOPTIONAL";
                arrstrResourceLabel[28] ="RES_LBL_FIELD";
                arrstrResourceLabel[29] ="RES_LBL_VALUE";
                arrstrResourceLabel[30] ="RES_LBL_NUMERIC";
                arrstrResourceLabel[31] ="RES_LBL_TEXT";
                arrstrResourceLabel[32] ="RES_LBL_RPTDATE";
                arrstrResourceLabel[33] ="RES_MSG_REPORTWITHNAMEALREADYEXISTS";
                arrstrResourceLabel[34] ="RES_MSG_STARTDATEMUSTBELATERTHANTODAYS";
                arrstrResourceLabel[35] ="RES_AUDIT_REPORTDEFINTION_1";
                arrstrResourceLabel[36] ="RES_AUDIT_REPORTDEFINTION_2";
                arrstrResourceLabel[37] ="RES_AUDIT_REPORTDEFINTION_3";
                arrstrResourceLabel[38] ="RES_AUDIT_REPORTDEFINTION_4";
                arrstrResourceLabel[39] ="RES_AUDIT_REPORTDEFINTION_5";
                arrstrResourceLabel[40] ="RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_1";
                arrstrResourceLabel[41] ="RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_2";
                arrstrResourceLabel[42] ="RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_3";
                arrstrResourceLabel[43] ="RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_4";
                arrstrResourceLabel[44] ="RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_5";
                arrstrResourceLabel[45] = "RES_MSG_REPORTDEFCANNOTBEEMPTY";
                arrstrResourceLabel[46] = "RES_MSG_ENTERVALIDDEFNAME";
                arrstrResourceLabel[47] = "RES_MSG_RESPORTDEFINVALIDSTARTINGCHAR";
                arrstrResourceLabel[48] = "RES_MSG_RESPORTDEFNOSPECIALCHARATSTART";
                arrstrResourceLabel[49] = "RES_MSG_REPORTDEFEXCEEDLENGTH";
                arrstrResourceLabel[50] = "RES_MSG_SELECTATLEASTONEROLE";
                arrstrResourceLabel[51] = "RES_MSG_PROVIDEREPORTSTARTDATE";
                arrstrResourceLabel[52] = "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS";
                arrstrResourceLabel[53] = "RES_MSG_SELECTATLEASTONEDAY";
                arrstrResourceLabel[54] = "RES_MSG_SELECTTHEDAY";
                arrstrResourceLabel[55] = "RES_BTN_STOPREPORTGENERATION";
                arrstrResourceLabel[56] = "RES_BTN_SAVECHANGES";
                arrstrResourceLabel[57] = "RES_LBL_DEFINEASCHEDULE";
                arrstrResourceLabel[58] = "RES_MSG_STOPREPORTCONFIRMATION";
                arrstrResourceLabel[59] = "RES_MSG_DAY";
                                            
                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);
               
                lblCreateReport.Text = dtblReourceList.Rows[0]["RESOURCEVALUE"].ToString();
                this.Page.Title = dtblReourceList.Rows[1]["RESOURCEVALUE"].ToString() + " : " + dtblReourceList.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblReourceList.Rows[3]["RESOURCEVALUE"].ToString();
                if (ViewState["FROMPAGE"].ToString() == "Create")
                {
                    cmdCreate.Text = dtblReourceList.Rows[4]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    cmdCreate.Text = dtblReourceList.Rows[56]["RESOURCEVALUE"].ToString();
                }
                lblDefinition.Text = dtblReourceList.Rows[5]["RESOURCEVALUE"].ToString();
                lblReportName.Text = dtblReourceList.Rows[6]["RESOURCEVALUE"].ToString();
                lblViewPrivileges.Text = dtblReourceList.Rows[7]["RESOURCEVALUE"].ToString();
                lblUserNote.Text = dtblReourceList.Rows[8]["RESOURCEVALUE"].ToString();
                lblRenewalFrequency.Text = dtblReourceList.Rows[9]["RESOURCEVALUE"].ToString();
                radOnDemand.Text = dtblReourceList.Rows[10]["RESOURCEVALUE"].ToString();
                radRecurring.Text = dtblReourceList.Rows[11]["RESOURCEVALUE"].ToString();
                lblIfRecurringStart.Text = dtblReourceList.Rows[12]["RESOURCEVALUE"].ToString() + " " + dtblReourceList.Rows[13]["RESOURCEVALUE"].ToString();
                lblTime.Text = dtblReourceList.Rows[14]["RESOURCEVALUE"].ToString()+":";
                if (Session["USERTIMEZONE"].ToString().Length > 3)
                {
                    lblTimeZone.Text = Session["USERTIMEZONE"].ToString().Substring(0, 3);
                }
                else
                {
                    lblTimeZone.Text = Session["USERTIMEZONE"].ToString();
                }
                radDaily.Text = dtblReourceList.Rows[15]["RESOURCEVALUE"].ToString();
                radWeekly.Text = dtblReourceList.Rows[16]["RESOURCEVALUE"].ToString();
                radMonthly.Text = dtblReourceList.Rows[17]["RESOURCEVALUE"].ToString();
                chkSunday.Text = dtblReourceList.Rows[18]["RESOURCEVALUE"].ToString();
                chkMonday.Text = dtblReourceList.Rows[19]["RESOURCEVALUE"].ToString();
                chkTuesday.Text = dtblReourceList.Rows[20]["RESOURCEVALUE"].ToString();
                chkWednesday.Text = dtblReourceList.Rows[21]["RESOURCEVALUE"].ToString();
                chkThursday.Text = dtblReourceList.Rows[22]["RESOURCEVALUE"].ToString();
                chkFriday.Text = dtblReourceList.Rows[23]["RESOURCEVALUE"].ToString();
                chkSaturday.Text = dtblReourceList.Rows[24]["RESOURCEVALUE"].ToString();
                lblDay.Text = dtblReourceList.Rows[25]["RESOURCEVALUE"].ToString();
                lblDayOfeveryMonth.Text = dtblReourceList.Rows[26]["RESOURCEVALUE"].ToString();
                lblFilterOptional.Text = dtblReourceList.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["LBLFILTER"] = dtblReourceList.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["LBLVALUE"] = dtblReourceList.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["LBLNUMERIC"] = dtblReourceList.Rows[30]["RESOURCEVALUE"].ToString();
                ViewState["LBLTEXT"] = dtblReourceList.Rows[31]["RESOURCEVALUE"].ToString();
                ViewState["LBLDATE"] = dtblReourceList.Rows[32]["RESOURCEVALUE"].ToString();
                ViewState["REPORTWITHNAMEALREADYEXISTS"] = dtblReourceList.Rows[33]["RESOURCEVALUE"].ToString();
                ViewState["STARTDATEMUSTBELATERTHANTODAYS"] = dtblReourceList.Rows[34]["RESOURCEVALUE"].ToString();
                // LogNonCRF Message strings
                ViewState["REPORTDEFINTION1"] = dtblReourceList.Rows[35]["RESOURCEVALUE"].ToString();
                ViewState["REPORTDEFINTION2"] = dtblReourceList.Rows[36]["RESOURCEVALUE"].ToString();
                ViewState["REPORTDEFINTION3"] = dtblReourceList.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["REPORTDEFINTION4"] = dtblReourceList.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["REPORTDEFINTION5"] = dtblReourceList.Rows[39]["RESOURCEVALUE"].ToString();
                ViewState["FAILEDTOMODIFYREPORTSCHWITHID1"] = dtblReourceList.Rows[40]["RESOURCEVALUE"].ToString();
                ViewState["FAILEDTOMODIFYREPORTSCHWITHID2"] = dtblReourceList.Rows[41]["RESOURCEVALUE"].ToString();
                ViewState["FAILEDTOMODIFYREPORTSCHWITHID3"] = dtblReourceList.Rows[42]["RESOURCEVALUE"].ToString();
                ViewState["FAILEDTOMODIFYREPORTSCHWITHID4"] = dtblReourceList.Rows[43]["RESOURCEVALUE"].ToString();
                ViewState["FAILEDTOMODIFYREPORTSCHWITHID5"] = dtblReourceList.Rows[44]["RESOURCEVALUE"].ToString();
                hinhDefnMsg.Value = dtblReourceList.Rows[45]["RESOURCEVALUE"].ToString() + "|" + dtblReourceList.Rows[46]["RESOURCEVALUE"].ToString() + "|" + dtblReourceList.Rows[47]["RESOURCEVALUE"].ToString() + "|" + dtblReourceList.Rows[48]["RESOURCEVALUE"].ToString() + "|" + dtblReourceList.Rows[49]["RESOURCEVALUE"].ToString();
                hinhSchErrorMsg.Value = dtblReourceList.Rows[50]["RESOURCEVALUE"].ToString() + "|" + dtblReourceList.Rows[51]["RESOURCEVALUE"].ToString() 
                    + "|" + dtblReourceList.Rows[52]["RESOURCEVALUE"].ToString() + "|" + dtblReourceList.Rows[53]["RESOURCEVALUE"].ToString()
                    + "|" + dtblReourceList.Rows[54]["RESOURCEVALUE"].ToString() + "|" + dtblReourceList.Rows[59]["RESOURCEVALUE"].ToString();
                radStopReportGeneration.Text = dtblReourceList.Rows[55][1].ToString();
                lblDefineSchedule.Text = dtblReourceList.Rows[57][1].ToString();
                ViewState["STOPREPORTMSG"] = dtblReourceList.Rows[58]["RESOURCEVALUE"].ToString();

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

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportDefinitions.aspx");
        }

        private void GetReportDefinitionID(int intReportID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSQL = "SELECT REPORTDEFNID FROM REPORTSCHEDULESINFO WHERE REPORTID = " + intReportID;
                ViewState["REPORTDEFID"] = objDBHelper.ExecuteScalar(strSQL);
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
        
        #region LoadRoleList

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LoadRoleList
        Description   : This Method is used to load the list of roles
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LoadRoleList()
        {
            DataTable dtblRole = new DataTable();
            Role objRole = new Role();
            try
            {
                dtblRole = objRole.GetAllRoles(strClientID);
                if (dtblRole.Rows.Count > 0)
                {
                    lstPrivileges.DataSource = dtblRole;
                    lstPrivileges.DataTextField = "ROLENAME";
                    lstPrivileges.DataValueField = "ROLEID";
                    lstPrivileges.DataBind();
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
                objRole = null;
            }
        }

        #endregion

        #region GenerateReportFilters

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GenerateReportFilters()
        Description   : This Method is used to dynamically add filters
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GenerateReportFilters()
        {
            DataTable dtblReportDefn = null;
            DataTable dtblReportDetails = null;
            ReportManagement objReport = null;
            try
            {
                dtblReportDefn = new DataTable();
                objReport = new ReportManagement();
                if (ViewState["FROMPAGE"].ToString() == "Modify")
                {
                    if (radStopReportGeneration.Checked == false)
                        radDaily.Checked = true;
                    else
                        radDaily.Checked = false;

                    objReport.GetReportParameters(strTrialName, Convert.ToString(intReportID), ref dtblReportDefn, ref dtblReportDetails);
                }
                else
                {
                    objReport.GetReportDefnDetailsForADefn(strTrialName, intReportID, ref dtblReportDefn);
                }
                if (dtblReportDefn.Rows.Count > 0)
                {
                    dbgReportFilter.DataSource = dtblReportDefn;
                    dbgReportFilter.DataBind();
                }
                else
                    lblFilterOptional.Visible = false;
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblReportDefn != null)
                {
                    dtblReportDefn.Dispose();
                }
            }

        }

        #endregion

        #region GetScheduleDetails
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetScheduleDetails
        Description   : This Method is used to get the schedule details
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetScheduleDetails()
        {
            DataTable dtblReports = new DataTable();
            ReportManagement objReport = null;
            try
            {
                objReport = new ReportManagement();
                objReport.GetReportScheduleInfo(strTrialName, Convert.ToString(intReportID), ref dtblReports);
                
                if (dtblReports.Rows.Count > 0)
                {
                    txtReportName.Text = dtblReports.Rows[0]["REPORTNAME"].ToString();
                    txtReportName.ReadOnly = true;
                    if (dtblReports.Rows[0]["REPORTMODE"].ToString() == "0")
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:HideRecurring('Hide');", true);
                        radOnDemand.Checked = true;
                        radDaily.Checked = false;
                        radWeekly.Checked = false;
                        radMonthly.Checked = false;
                        ClearCheckBox();
                    }
                    else
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:HideRecurring('Show');", true);
                        radRecurring.Checked = true;
                        GenerateReportFilters();
                        
                    }

                    if (dtblReports.Rows[0]["REPORTFREQ"].ToString() == "0")
                    {
                        radDaily.Checked = true;
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript1", "javascript:ShowDaily('Show');", true);
                    
                    }
                    else if (dtblReports.Rows[0]["REPORTFREQ"].ToString() == "1")
                    {
                        radWeekly.Checked = true;
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript1", "javascript:ShowWeekDays('Show');", true);
                       
                    }
                    else if (dtblReports.Rows[0]["REPORTFREQ"].ToString() == "2")
                    {
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript1", "javascript:ShowMonth('Show');", true);
                       
                        radMonthly.Checked = true;
                    }

                    string strDays = string.Empty;
                    strDays = dtblReports.Rows[0]["REPORTDAYS"].ToString();

                    if (dtblReports.Rows[0]["REPORTDAYS"].ToString() != "")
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

                    if (dtblReports.Rows[0]["REPORTDATECOUNT"].ToString() != "")
                    {
                        txtDay.Text = dtblReports.Rows[0]["REPORTDATECOUNT"].ToString();
                    }

                    if (dtblReports.Rows[0]["REPTIME"].ToString() != "")
                    {
                        string strActualTime = dtblReports.Rows[0]["REPTIME"].ToString();
                        string[] strarrTime = null;
                        string strFinalHours = string.Empty;
                        double dblTimeDiff = 0.0;

                        if (strActualTime.IndexOf(':') > 0)
                            strarrTime = strActualTime.Split(':');
                        dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"].ToString());
                        DateTime dtNewTime = new DateTime(2012, 02, 20, Convert.ToInt32(strarrTime[0]), Convert.ToInt32(strarrTime[1]), 0);
                        dtNewTime = Convert.ToDateTime(dtNewTime.ToString("dd-MMM-yyyy HH:mm:ss"));
                        DateTime dtNewDate = dtNewTime.AddMinutes((dblTimeDiff) * 60);

                        strFinalHours = dtNewDate.ToString("HH:mm");
                        if (strFinalHours.IndexOf(':') > 0)
                            strarrTime = strFinalHours.Split(':');
                        cboHours.SelectedValue = Convert.ToString(strarrTime[0]);
                        cboMinutes.SelectedValue = Convert.ToString(strarrTime[1]);

                    }

                    if (dtblReports.Rows[0]["REPDATE"].ToString() != "")
                    {
                        if (radRecurring.Checked == true)
                            txtStartDate.Text = dtblReports.Rows[0]["REPDATE"].ToString();
                    }
                }
            }
            catch (Exception exGridView)
            {
                AccLogHandler.LogException(strTrialName, exGridView);
            }
            finally
            {
                dtblReports.Dispose();
                objReport = null;
            }
        }
        #endregion

        #region SetRoleValue

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SetRoleValue
        Description   : This Method is used to set the selected Role Values
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SetRoleValue()
        {
            DataTable dtblReports = new DataTable();
            DataTable dtblDefDet = new DataTable();
            ReportManagement objReport = null;
            try
            {
                objReport = new ReportManagement();
                objReport.GetReportParameters(strTrialName, Convert.ToString(intReportID), ref dtblDefDet, ref dtblReports);
                if (dtblReports.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtblReports.Rows)
                    {
                        for (int i = 0; i < lstPrivileges.Items.Count; i++)
                        {
                            if (drow["ROLENAME"].ToString() == lstPrivileges.Items[i].ToString() && drow["ISPRESENT"].ToString() == "1")
                            {
                                lstPrivileges.Items[i].Selected = true;
                                break;
                            }
                        }

                    }
                }
            }
            catch (Exception exGridView)
            {
                AccLogHandler.LogException(strTrialName, exGridView);
            }
            finally
            {
                if (dtblReports != null)
                {
                    dtblReports.Dispose();
                }
                if (dtblDefDet != null)
                {
                    dtblDefDet.Dispose();
                }
            }
        }
        #endregion

        public void ClearCheckBox()
        {
            chkSunday.Checked = false;
            chkSaturday.Checked = false;
            chkMonday.Checked = false;
            chkTuesday.Checked = false;
            chkWednesday.Checked = false;
            chkThursday.Checked = false;
            chkFriday.Checked = false;
            txtStartDate.Text = "";
        }

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
          if (CreateUpdateReportSchedule())
              Server.Transfer("ReportList.aspx?PageSelected=ReportList");
        }

        #region CreateReportSchedule

       /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : CreateUpdateReportSchedule
       Description   : This Method is used to create and update the report schedule
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */

        private bool CreateUpdateReportSchedule()
        {
            string strSQL = string.Empty;
            int intQueryStatus = 0;
            int intCount = 0;
            int intNewReportID = -1;
            int intReportMode = -1;
            int intReportFreq = -1;
            string strFieldName = string.Empty;
            string strOperatorType = string.Empty;
            string strFieldValue = string.Empty;
            string strSelectedRole = string.Empty;
            string strLogMessage = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            EventNotifier objEventNotifier = null;
            DataTable dtblReportDefn = null;
            DBHelper objDBHelper = null;
            IDbConnection dconReport = null;
            IDbTransaction dtrReport = null;
            ReportManagement objReport = null;
            string strWeekDays = string.Empty;
            string strSCDateTime = null;
            string strFinalHours = string.Empty;
            try
            {

                objReport = new ReportManagement();
                dtblReportDefn = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                strSCDateTime = TimeZoneUtility.GetUTC();
                dconReport = objDBHelper.GetConnObject();
                dtrReport = dconReport.BeginTransaction();
                objReport.GetReportDefnDetailsForADefn(strTrialName, Convert.ToInt32(ViewState["REPORTDEFID"].ToString()), ref dtblReportDefn);
                txtReportName.Enabled = false;
                if (ViewState["FROMPAGE"].ToString() == "Create")
                {
                    txtReportName.Enabled = true;
                    strSQL = "SELECT COUNT(*) REPORTCOUNT FROM REPORTSCHEDULESINFO WHERE UPPER(REPORTNAME) = UPPER('"+ txtReportName.Text.ToString() +"') ";
                    intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                    if (intCount > 0)
                    {

                        if (ViewState["FROMPAGE"].ToString() == "Create" & radRecurring.Checked == false)
                        {
                            hinhModify.Value = "0";
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:HideRecurring('Hide');", true);
                        }
                        else if (ViewState["FROMPAGE"].ToString() == "Create" & radRecurring.Checked == true & radDaily.Checked == true)
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript1", "javascript:ShowDaily('Show');", true);
                        }
                        else if (ViewState["FROMPAGE"].ToString() == "Create" & radRecurring.Checked == true & radWeekly.Checked == true)
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript1", "javascript:ShowWeekDays('Show');", true);
                        }
                        else if (ViewState["FROMPAGE"].ToString() == "Create" & radRecurring.Checked == true & radMonthly.Checked == true)
                        {
                            Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript1", "javascript:ShowMonth('Show');", true);
                        }
                        lblErrorMessage.Text = ViewState["REPORTWITHNAMEALREADYEXISTS"].ToString();
                        lblErrorMessage.Text = lblErrorMessage.Text.Replace("%%1%%", txtReportName.Text.ToString());
                        lblErrorMessage.Visible = true;
                        return false;
                    }
                
                       lblErrorMessage.Visible = false;

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strSQL = "SELECT REPORTID_SEQ.NEXTVAL FROM DUAL";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strSQL = "SELECT NEXT VALUE FOR REPORTID_SEQ";

                        intNewReportID = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));

                        if (radOnDemand.Checked == true)
                            intReportMode = 0;
                        else
                            intReportMode = 1;

                        if (radWeekly.Checked == true)
                            intReportFreq = 1;
                        else if (radMonthly.Checked == true)
                            intReportFreq = 2;

                        if (radOnDemand.Checked == true)
                        {
                            strQuery.Append("INSERT INTO REPORTSCHEDULESINFO(REPORTID,REPORTDEFNID,REPORTNAME,REPORTMODE,REPORTFREQ,STARTDATE,REPORTRUNTIME,REPORTDAYS,REPORTDATECOUNT,TIMESTAMP,ISDELETED,LANGUAGE) VALUES('");
                            strQuery.Append(intNewReportID);
                            strQuery.Append("','");
                            strQuery.Append(ViewState["REPORTDEFID"].ToString());
                            strQuery.Append("','");
                            strQuery.Append(txtReportName.Text);
                            strQuery.Append("',");
                            strQuery.Append("0,");
                            strQuery.Append("null");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append(",TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),'");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append(",CONVERT(datetime,'" + strSCDateTime + "'),'");
                            strQuery.Append("','','',");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery.Append("TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),0,'" + Session["Language"].ToString() + "')");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery.Append("CONVERT(datetime,'" + strSCDateTime + "'),0,'" + Session["Language"].ToString() + "')");

                            intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrReport);

                            // Insert into Role
                            int intFlagRoles = 0;
                            foreach (ListItem listitem in lstPrivileges.Items)
                            {
                                if (listitem.Selected)
                                {
                                    if (Convert.ToInt32(listitem.Value) == Convert.ToInt32(Session["RoleID"]))
                                        intFlagRoles = 1;
                                    strSQL = "INSERT INTO REPORTSCHEDULEINFOROLES(REPORTID,ROLEID) VALUES (" + intNewReportID + "," + listitem.Value + ")";
                                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                }

                            }
                            if (intFlagRoles == 0)
                            {
                                strSQL = "INSERT INTO REPORTSCHEDULEINFOROLES(REPORTID,ROLEID) VALUES (" + intNewReportID + "," + Convert.ToInt32(Session["RoleID"]) + ")";
                                intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                            }
                            // Insert Filter Values
                            if (dtblReportDefn.Rows.Count > 0)
                            {
                                int intCnt = 0;
                                foreach (DataRow drow in dtblReportDefn.Rows)
                                {
                                    intCnt = intCnt + 1;
                                    strSQL = "INSERT INTO REPORTSCHEDULEINFODTLS(REPORTID,REPORTPARAMETERID,OPERATORVALUE,FIELDVALUE,FIELDTYPE) VALUES (" + intNewReportID + "," + intCnt + ",0,'','0')";
                                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                }
                            }
                        }
                        else if (radRecurring.Checked == true)
                        {
                            DateTime ldteFreqDate = Convert.ToDateTime(txtStartDate.Text.Trim() + " " + cboHours.SelectedValue + ":" + cboMinutes.SelectedValue);
                            double dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"].ToString());
                            ldteFreqDate = ldteFreqDate.AddMinutes(-(dblTimeDiff) * 60);
                            if (ldteFreqDate < DateTime.UtcNow)
                            {
                                lblErrorMessage.Text = ViewState["STARTDATEMUSTBELATERTHANTODAYS"].ToString();
                                lblErrorMessage.Visible = true;
                                return false;
                            }

                            string[] strSplitDate;
                            strSplitDate = txtStartDate.Text.Split('/');
                            DateTime dt = new DateTime(Convert.ToInt32(strSplitDate[2]), Convert.ToInt32(strSplitDate[0]), Convert.ToInt32(strSplitDate[1]), Convert.ToInt32(cboHours.SelectedValue), Convert.ToInt32(cboMinutes.SelectedValue), 0);
                            DateTime dtNewDate = dt.AddMinutes(-(dblTimeDiff) * 60);
                            strFinalHours = dtNewDate.ToString("HH:mm");
                            if (radDaily.Checked == true)
                            {
                                strQuery.Append("INSERT INTO REPORTSCHEDULESINFO(REPORTID,REPORTDEFNID,REPORTNAME,REPORTMODE,REPORTFREQ,STARTDATE,REPORTRUNTIME,REPORTDAYS,REPORTDATECOUNT,TIMESTAMP,ISDELETED,LANGUAGE) VALUES('");
                                strQuery.Append(intNewReportID);
                                strQuery.Append("','");
                                strQuery.Append(ViewState["REPORTDEFID"].ToString());
                                strQuery.Append("','");
                                strQuery.Append(txtReportName.Text);
                                strQuery.Append("',");
                                strQuery.Append("1,");
                                strQuery.Append("0");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    strQuery.Append(",TO_DATE('" + txtStartDate.Text + "','mm-dd-yyyy HH24:MI:SS'),");
                                    strQuery.Append("TO_DATE('" + strFinalHours + "','HH24:MI')");
                                }
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    strQuery.Append(",CONVERT(datetime,'" + txtStartDate.Text + "'),");
                                    strQuery.Append("CONVERT(VarChar(10), '" + strFinalHours + "', 114 )");
                                }
                                strQuery.Append(",'','',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),0,'" + Session["Language"].ToString() + "')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("CONVERT(datetime,'" + strSCDateTime + "'),0,'" + Session["Language"].ToString() + "')");

                                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrReport);

                            }
                            else if (radWeekly.Checked == true)
                            {
                                if (chkSunday.Checked == true)
                                    strWeekDays = "0,";
                                if (chkMonday.Checked == true)
                                    strWeekDays = strWeekDays + "1,";
                                if (chkTuesday.Checked == true)
                                    strWeekDays = strWeekDays + "2,";
                                if (chkWednesday.Checked == true)
                                    strWeekDays = strWeekDays + "3,";
                                if (chkThursday.Checked == true)
                                    strWeekDays = strWeekDays + "4,";
                                if (chkFriday.Checked == true)
                                    strWeekDays = strWeekDays + "5,";
                                if (chkSaturday.Checked == true)
                                    strWeekDays = strWeekDays + "6,";

                                strWeekDays = strWeekDays.Substring(0, strWeekDays.Length - 1);
                                strQuery.Append("INSERT INTO REPORTSCHEDULESINFO(REPORTID,REPORTDEFNID,REPORTNAME,REPORTMODE,REPORTFREQ,STARTDATE,REPORTRUNTIME,REPORTDAYS,REPORTDATECOUNT,TIMESTAMP,ISDELETED,LANGUAGE) VALUES('");
                                strQuery.Append(intNewReportID);
                                strQuery.Append("','");
                                strQuery.Append(ViewState["REPORTDEFID"].ToString());
                                strQuery.Append("','");
                                strQuery.Append(txtReportName.Text);
                                strQuery.Append("',");
                                strQuery.Append("1,");
                                strQuery.Append("'1");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    strQuery.Append("',TO_DATE('" + txtStartDate.Text + "','mm-dd-yyyy HH24:MI:SS'),");
                                    strQuery.Append("TO_DATE('" + strFinalHours + "','HH24:MI')");
                                }
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    strQuery.Append("',CONVERT(datetime,'" + txtStartDate.Text + "'),");
                                    strQuery.Append("CONVERT(VarChar(10), '" + strFinalHours + "', 114 )");
                                }
                                strQuery.Append(",'" + strWeekDays + "','',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),0,'" + Session["Language"].ToString() + "')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("CONVERT(datetime,'" + strSCDateTime + "'),0,'" + Session["Language"].ToString() + "')");

                                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrReport);

                            }
                            else if (radMonthly.Checked == true)
                            {
                                strQuery.Append("INSERT INTO REPORTSCHEDULESINFO(REPORTID,REPORTDEFNID,REPORTNAME,REPORTMODE,REPORTFREQ,STARTDATE,REPORTRUNTIME,REPORTDAYS,REPORTDATECOUNT,TIMESTAMP,ISDELETED,LANGUAGE) VALUES('");
                                strQuery.Append(intNewReportID);
                                strQuery.Append("','");
                                strQuery.Append(ViewState["REPORTDEFID"].ToString());
                                strQuery.Append("','");
                                strQuery.Append(txtReportName.Text);
                                strQuery.Append("',");
                                strQuery.Append("1,");
                                strQuery.Append("'2");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    strQuery.Append("',TO_DATE('" + txtStartDate.Text + "','mm-dd-yyyy HH24:MI:SS'),");
                                    strQuery.Append("TO_DATE('" + strFinalHours + "','HH24:MI')");
                                }
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    strQuery.Append("',CONVERT(datetime,'" + txtStartDate.Text + "'),");
                                    strQuery.Append("CONVERT(VarChar(10), '" + strFinalHours + "', 114 )");
                                }
                                strQuery.Append(",'','" + txtDay.Text.ToString() + "',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    strQuery.Append("TO_DATE('" + strSCDateTime + "','mm-dd-yyyy HH24:MI:SS'),0,'" + Session["Language"].ToString() + "')");
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    strQuery.Append("CONVERT(datetime,'" + strSCDateTime + "'),0,'" + Session["Language"].ToString() + "')");

                                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrReport);

                            }

                            // Insert into Role
                            int intRoleFlag = 0;
                            foreach (ListItem listitem in lstPrivileges.Items)
                            {
                                if (listitem.Selected)
                                {
                                    if (Convert.ToInt32(listitem.Value) == Convert.ToInt32(Session["RoleID"]))
                                        intRoleFlag = 1;

                                    strSQL = "INSERT INTO REPORTSCHEDULEINFOROLES(REPORTID,ROLEID) VALUES (" + intNewReportID + "," + listitem.Value + ")";
                                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                }

                            }
                            if (intRoleFlag == 0)
                            {
                                strSQL = "INSERT INTO REPORTSCHEDULEINFOROLES(REPORTID,ROLEID) VALUES (" + intNewReportID + "," + Convert.ToInt32(Session["RoleID"]) + ")";
                                intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                            }
                            // Insert Filter Values
                            if (dtblReportDefn.Rows.Count > 0)
                            {
                                int intCnt = 0;
                                string strDataType = string.Empty;
                                string strOperator = string.Empty;
                                string strValue = string.Empty;
                                strFieldName = "";
                                strOperatorType = "";
                                strFieldValue = "";
                                foreach (GridViewRow dbgGridRow in dbgReportFilter.Rows)
                                {
                                    intCnt = intCnt + 1;

                                    DropDownList cboDataType = (DropDownList)dbgGridRow.FindControl("cboDataType");
                                    strDataType = cboDataType.SelectedValue;

                                    DropDownList cboOperator = (DropDownList)dbgGridRow.FindControl("cboOperator");
                                    strOperator = cboOperator.SelectedValue;

                                    TextBox txtValue = (TextBox)dbgGridRow.FindControl("txtValue");
                                    strValue = txtValue.Text;

                                    TextBox txtFilter = (TextBox)dbgGridRow.FindControl("txtFilter");

                                    strSQL = "INSERT INTO REPORTSCHEDULEINFODTLS(REPORTID,REPORTPARAMETERID,OPERATORVALUE,FIELDVALUE,FIELDTYPE) VALUES (" + intNewReportID + "," + intCnt + ",'" + strOperator + "','" + strValue + "','" + strDataType + "')";
                                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                    strFieldName = strFieldName + txtFilter.Text.ToString();
                                    strOperatorType = strOperatorType + strOperator;
                                    strFieldValue = strFieldValue + strValue;
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (radStopReportGeneration.Checked == true)
                            {
                                strSQL = "UPDATE REPORTSCHEDULESINFO SET ISDELETED = 1 WHERE REPORTID IN (" + intReportID + ")	";
                                intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL);
                            }
                            else
                            {
                                if (radRecurring.Checked == true)
                                {

                                    string[] strSplitDate;
                                    strSplitDate = txtStartDate.Text.Split('/');
                                    double dblTimeDiff = 0.0;
                                    dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"].ToString());
                                    DateTime dt = new DateTime(Convert.ToInt32(strSplitDate[2]), Convert.ToInt32(strSplitDate[0]), Convert.ToInt32(strSplitDate[1]), Convert.ToInt32(cboHours.SelectedValue), Convert.ToInt32(cboMinutes.SelectedValue), 0);
                                    DateTime dtNewDate = dt.AddMinutes(-(dblTimeDiff) * 60);
                                    strFinalHours = dtNewDate.ToString("HH:mm");
                                }

                                strQuery.Append("UPDATE REPORTSCHEDULESINFO SET ");
                                strQuery.Append(" REPORTMODE = ");
                                if (radOnDemand.Checked == true)
                                    intReportMode = 0;
                                else
                                    intReportMode = 1;
                                strQuery.Append(intReportMode + ",");

                                if (intReportMode == 1)
                                {
                                    strQuery.Append(" REPORTFREQ = ");
                                    if (radDaily.Checked == true)
                                        intReportFreq = 0;
                                    else if (radWeekly.Checked == true)
                                        intReportFreq = 1;
                                    else if (radMonthly.Checked == true)
                                        intReportFreq = 2;

                                    strQuery.Append(intReportFreq + ",");

                                    strQuery.Append(" STARTDATE = ");

                                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                        strQuery.Append("to_date('" + txtStartDate.Text + "','mm-dd-yyyy'),");
                                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                        strQuery.Append("convert(datetime,'" + txtStartDate.Text + "'),");

                                    strQuery.Append(" REPORTRUNTIME = ");
                                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                        strQuery.Append("to_date('" + strFinalHours + "','HH24:MI'),");
                                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                        strQuery.Append("convert(VarChar(10), '" + strFinalHours + "', 114 ),");
                                    if (radWeekly.Checked == true)
                                    {

                                        strQuery.Append("REPORTDAYS = ");
                                        if (chkSunday.Checked == true)
                                            strWeekDays = "0,";
                                        if (chkMonday.Checked == true)
                                            strWeekDays = strWeekDays + "1,";
                                        if (chkTuesday.Checked == true)
                                            strWeekDays = strWeekDays + "2,";
                                        if (chkWednesday.Checked == true)
                                            strWeekDays = strWeekDays + "3,";
                                        if (chkThursday.Checked == true)
                                            strWeekDays = strWeekDays + "4,";
                                        if (chkFriday.Checked == true)
                                            strWeekDays = strWeekDays + "5,";
                                        if (chkSaturday.Checked == true)
                                            strWeekDays = strWeekDays + "6,";

                                        strWeekDays = strWeekDays.Substring(0, strWeekDays.Length - 1);
                                        strQuery.Append("'" + strWeekDays + "', ");
                                    }
                                    else
                                    {
                                        strQuery.Append("REPORTDAYS = '', ");
                                    }
                                    if (radMonthly.Checked == true)
                                    {
                                        strQuery.Append(" REPORTDATECOUNT = ");
                                        strQuery.Append("'" + txtDay.Text + "',");
                                    }
                                    else
                                    {
                                        strQuery.Append("REPORTDATECOUNT = '',");
                                    }
                                }
                                else
                                {                                    
                                    strQuery.Append(" STARTDATE = ");

                                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                        strQuery.Append("to_date('" + DateTime.Now.ToShortDateString() + "','mm-dd-yyyy'), ");
                                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                        strQuery.Append("convert(datetime,'" + DateTime.Now + "'), ");

                                    strQuery.Append("REPORTRUNTIME = '', REPORTDAYS = '', REPORTDATECOUNT = '', ");

                                }
                                strQuery.Append("ISDELETED = 0  WHERE  ReportID =");
                                strQuery.Append(intReportID);
                                intQueryStatus = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrReport);
                                // Delete all roles and Insert into Role
                                strSelectedRole = "";
                                strSQL = "DELETE FROM REPORTSCHEDULEINFOROLES WHERE REPORTID = " + intReportID;
                                intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                int intFlagRoles = 0;
                                foreach (ListItem listitem in lstPrivileges.Items)
                                {
                                    if (listitem.Selected)
                                    {
                                        if (Convert.ToInt32(listitem.Value) == Convert.ToInt32(Session["RoleID"]))
                                            intFlagRoles = 1;
                                        strSQL = "INSERT INTO REPORTSCHEDULEINFOROLES(REPORTID,ROLEID) VALUES (" + intReportID + "," + listitem.Value + ")";
                                        intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                        strSelectedRole = strSelectedRole + Convert.ToString(listitem.Value);
                                    }

                                }
                                if (intFlagRoles == 0)
                                {
                                    strSQL = "INSERT INTO REPORTSCHEDULEINFOROLES(REPORTID,ROLEID) VALUES (" + intReportID + "," + Convert.ToInt32(Session["RoleID"]) + ")";
                                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                }
                                strSQL = "DELETE REPORTSCHEDULEINFODTLS WHERE REPORTID = " + intReportID;
                                intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                // Insert Filter Values
                                if (radOnDemand.Checked == true)
                                {
                                    if (dtblReportDefn.Rows.Count > 0)
                                    {
                                        int intCnt = 0;
                                        foreach (DataRow drow in dtblReportDefn.Rows)
                                        {
                                            intCnt = intCnt + 1;
                                            strSQL = "INSERT INTO REPORTSCHEDULEINFODTLS(REPORTID,REPORTPARAMETERID,OPERATORVALUE,FIELDVALUE,FIELDTYPE) VALUES (" + intReportID + "," + intCnt + ",0,'','0')";
                                            intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                        }
                                    }
                                }
                                else
                                {
                                    if (dtblReportDefn.Rows.Count > 0)
                                    {
                                        int intCnt = 0;
                                        string strDataType = string.Empty;
                                        string strOperator = string.Empty;
                                        string strValue = string.Empty;
                                        strFieldName = "";
                                        strOperatorType = "";
                                        strFieldValue = "";
                                        foreach (GridViewRow dbgGridRow in dbgReportFilter.Rows)
                                        {
                                            intCnt = intCnt + 1;

                                            DropDownList cboDataType = (DropDownList)dbgGridRow.FindControl("cboDataType");
                                            strDataType = cboDataType.SelectedValue;

                                            DropDownList cboOperator = (DropDownList)dbgGridRow.FindControl("cboOperator");
                                            strOperator = cboOperator.SelectedValue;

                                            TextBox txtValue = (TextBox)dbgGridRow.FindControl("txtValue");
                                            strValue = txtValue.Text;

                                            TextBox txtFilter = (TextBox)dbgGridRow.FindControl("txtFilter");

                                            strSQL = "INSERT INTO REPORTSCHEDULEINFODTLS(REPORTID,REPORTPARAMETERID,OPERATORVALUE,FIELDVALUE,FIELDTYPE) VALUES (" + intReportID + "," + intCnt + ",'" + strOperator + "','" + strValue + "','" + strDataType + "')";
                                            intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                                            strFieldName = strFieldName + txtFilter.Text.ToString();
                                            strOperatorType = strOperatorType + strOperator;
                                            strFieldValue = strFieldValue + strValue;

                                        }
                                    }
                                }
                            }
                    }
                    dtrReport.Commit();
                    objEventNotifier = new EventNotifier();
                    strLogMessage = ViewState["REPORTDEFINTION1"].ToString().Replace("%%1%%", txtReportName.Text).Replace("%%2%%", Convert.ToString(intNewReportID)).Replace("%%3%%", Convert.ToString(ViewState["REPORTDEFID"].ToString())).Replace("%%4%%", strSelectedRole).Replace("%%5%%", Convert.ToString(intReportMode));
                    strLogMessage = strLogMessage + ViewState["REPORTDEFINTION2"].ToString().Replace("%%1%%", Convert.ToString(intReportFreq)).Replace("%%2%%", txtStartDate.Text.ToString()).Replace("%%3%%", cboHours.SelectedValue.ToString() + ":" + cboMinutes.SelectedValue.ToString());
                    strLogMessage = strLogMessage + ViewState["REPORTDEFINTION3"].ToString().Replace("%%1%%", strWeekDays);
                    strLogMessage = strLogMessage + ViewState["REPORTDEFINTION4"].ToString().Replace("%%1%%", txtDay.Text.ToString());
                    strLogMessage = strLogMessage + ViewState["REPORTDEFINTION5"].ToString().Replace("%%1%%", strFieldName).Replace("%%2%%", strOperatorType).Replace("%%3%%", strFieldValue);
                    objEventNotifier.LogNonCRFMessage(strTrialName, "Reports", "S", strLoginID, strSCDateTime, ViewState["FROMPAGE"].ToString(), "", strLogMessage, QueueName.AuditLogQueue);
                    return true;
                  
                }
                catch (Exception exCreateSchedule)
                {
                    dtrReport.Rollback();
                    objEventNotifier = new EventNotifier();
                    strLogMessage = ViewState["FAILEDTOMODIFYREPORTSCHWITHID1"].ToString().Replace("%%1%%", Convert.ToString(intNewReportID)).Replace("%%2%%", strSelectedRole).Replace("%%3%%", Convert.ToString(intReportMode));
                    strLogMessage = strLogMessage + ViewState["FAILEDTOMODIFYREPORTSCHWITHID2"].ToString().Replace("%%1%%", Convert.ToString(intReportFreq)).Replace("%%2%%", txtStartDate.Text.ToString()).Replace("%%3%%", cboHours.SelectedValue.ToString() + ":" + cboMinutes.SelectedValue.ToString());
                    strLogMessage = strLogMessage + ViewState["FAILEDTOMODIFYREPORTSCHWITHID3"].ToString().Replace("%%1%%", strWeekDays);
                    strLogMessage = strLogMessage + ViewState["FAILEDTOMODIFYREPORTSCHWITHID4"].ToString().Replace("%%1%%", txtDay.Text.ToString());
                    strLogMessage = strLogMessage + ViewState["FAILEDTOMODIFYREPORTSCHWITHID5"].ToString().Replace("%%1%%", exCreateSchedule.Message.ToString());
                    objEventNotifier.LogNonCRFMessage(strTrialName, "Reports", "F", strLoginID, strSCDateTime, ViewState["FROMPAGE"].ToString(), "", strLogMessage, QueueName.AuditLogQueue);
                    AccLogHandler.LogException(strTrialName, exCreateSchedule);
                    return false;
                }
                finally
                {
                    if (objEventNotifier != null)
                    {
                        objEventNotifier = null;
                    }
                    if (dtblReportDefn != null)
                    {
                        dtblReportDefn = null;
                    }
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

        #endregion

        protected void dbgReportFilter_RowDataBound(object sender, GridViewRowEventArgs e)
        {
           CoreLibrary.Report objReport = null;
           try
            {
                objReport = new CoreLibrary.Report();
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblField = (Label)e.Row.Cells[0].FindControl("lblField");
                    TextBox txtFilter = (TextBox)e.Row.Cells[1].FindControl("txtFilter");
                    DropDownList cboDataType = (DropDownList)e.Row.Cells[2].FindControl("cboDataType");
                    DropDownList cboOperator = (DropDownList)e.Row.Cells[3].FindControl("cboOperator");
                    Label lblValue = (Label)e.Row.Cells[4].FindControl("lblValue");
                    TextBox txtValue = (TextBox)e.Row.Cells[5].FindControl("txtValue");
                    objReport.FillOperatorAndDataType(cboDataType,cboOperator, ViewState["LBLNUMERIC"].ToString(), ViewState["LBLTEXT"].ToString(), ViewState["LBLDATE"].ToString());
                    lblField.Text = ViewState["LBLFILTER"].ToString() + " : " + (e.Row.RowIndex + 1);
                    lblValue.Text = ViewState["LBLVALUE"].ToString();
                    txtFilter.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));

                    if (ViewState["FROMPAGE"].ToString() == "Modify")
                    {
                        cboDataType.SelectedValue = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DATATYPE"));
                        cboOperator.SelectedValue = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OPERATORVALUE"));
                        txtValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDVALUE"));
                    }
                }
            }
            catch (Exception ExdbgUserListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgUserListRowDataBound);
            }
            finally
            {
                if (objReport != null)
                {
                    objReport = null;
                }
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportList.aspx?PageSelected=ReportList");


        }
     
    }
}