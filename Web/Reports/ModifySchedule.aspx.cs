/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Reports
File Name : ModifySchedule.aspx.cs
Type : User Interface 
Description : This class is used to modify the scheduled report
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
    public partial class ModifySchedule : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        public string strLanguage = string.Empty;
        string strViewPermission = string.Empty;
        string strReportID = string.Empty;
        string strOnDemand = string.Empty;
        string strDefinitionName = string.Empty;
        string strFiltersOptional = string.Empty;
        string strLabelFilter = string.Empty;
        string strLabelValue = string.Empty;
        public string strTimeDiff = string.Empty;
        int intReportID = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        DataTable dtblReportDefn = new DataTable();
        private TextBox[] textBoxes;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Blue";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strLoginID = Session["LoginID"].ToString();
            strTimeDiff = Session["TimeDiffGMT"].ToString();
            strDefinitionName = Request.QueryString["ReportName"].ToString();
            intReportID = Convert.ToInt32(Request.QueryString["ReportID"].ToString());
            radOnDemand.Attributes.Add("onclick", "javascript:return OnDemand('" + radOnDemand.ClientID + "')");
            radRecurring.Attributes.Add("onclick", "javascript:return Recurring('" + radRecurring.ClientID + "')");
            radDaily.Attributes.Add("onclick", "javascript:return Daily('" + radDaily.ClientID + "')");
            radWeekly.Attributes.Add("onclick", "javascript:return Weekly('" + radWeekly.ClientID + "')");
            radMonthly.Attributes.Add("onclick", "javascript:return Monthly('" + radMonthly.ClientID + "')");
            radStopReportGeneration.Attributes.Add("onclick", "javascript:return StopReportGenration('" + radStopReportGeneration.ClientID + "')");
            if (strDefinitionName != string.Empty)
                lblDefinitionName.Text = strDefinitionName;
                     
            try
            {
                Localization();
                if (!IsPostBack)
                {
                    LoadRoleList();
                    GenerateTable();
                    GetScheduleDetails();
                    SetRoleValue();
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
        }


        #region GetAllReportViewPrivileges
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllReportViewPrivileges
        Description   : This Method is used to get permission for the users
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAllReportViewPrivileges()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0; 
            Role objRole = new Role();
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2401");
                if (dtblRole.Rows.Count > 0)
                {
                    strViewPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["ViewPermission"] = strViewPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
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
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblReourceList = new DataTable();
            try
            {

                string[] arrstrResourceLabel = {"RES_LBL_REPORTSCHEDULE",
                                                "RES_SUBMONTR_PAGE_TITLE_III",
                                                "RES_LBL_RPTCLINICALTRIAL",
                                                "RES_LBL_CANCEL",
                                                "RES_BTN_SAVECHANGES",
                                                "RES_LBL_DEFINITION",
                                                "RES_LBL_REPORTNAME",
                                                "RES_LBL_VIEWINGPRIVILEGES",
                                                "RES_LBL_SELECTMULTIPLEROLES",
                                                "RES_LBL_RENEWALFREQ",
                                                "RES_BTN_ONDEMAND",
                                                "RES_BTN_RECURRING",
                                                "RES_LBL_IFRECURRINGSTARTDATE_1",
                                                "RES_LBL_IFRECURRINGSTARTDATE_2",
                                                "RES_LBL_MODJOBS_TIME",
                                                "RES_LBL_MODJOBS_DAILY",
                                                "RES_LBL_MODJOBS_WKLY",
                                                "RES_LBL_SCHJOBS_MNTLY",
                                                "RES_LBL_WEEKDAYS_SUNDAY",
                                                "RES_LBL_WEEKDAYS_MONDAY",
                                                "RES_LBL_WEEKDAYS_TUESDAY",
                                                "RES_LBL_WEEKDAYS_WEDNESDAY",
                                                "RES_LBL_WEEKDAYS_THURSDAY",
                                                "RES_LBL_WEEKDAYS_FRIDAY",
                                                "RES_LBL_WEEKDAYS_SATURDAY",
                                                "RES_LBLDAYOFEVERYMONTH_1",
                                                "RES_LBLDAYOFEVERYMONTH_2",
                                                "RES_LBL_FILTERSOPTIONAL",
                                                "RES_LBL_FIELD",
                                                "RES_LBL_VALUE",
                                                "RES_BTN_STOPREPORTGENERATION"
                                                };

                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblReportSchedule.Text = dtblReourceList.Rows[0][1].ToString();
                    this.Page.Title = dtblReourceList.Rows[1][1].ToString() + " : " + dtblReourceList.Rows[2][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[3][1].ToString();
                    cmdSaveChanges.Text = dtblReourceList.Rows[4][1].ToString();
                    lblDefinition.Text = dtblReourceList.Rows[5][1].ToString();
                    lblReportName.Text = dtblReourceList.Rows[6][1].ToString();
                    lblViewPrivileges.Text = dtblReourceList.Rows[7][1].ToString();
                    lblUserNote.Text = dtblReourceList.Rows[8][1].ToString();
                    lblRenewalFrequency.Text = dtblReourceList.Rows[9][1].ToString();
                    radOnDemand.Text = dtblReourceList.Rows[10][1].ToString();
                    radRecurring.Text = dtblReourceList.Rows[11][1].ToString();
                    lblIfRecurringStart.Text = dtblReourceList.Rows[12][1].ToString() + " " + dtblReourceList.Rows[13][1].ToString();
                    lblTime.Text = dtblReourceList.Rows[14][1].ToString()+":";
                    if (Session["USERTIMEZONE"].ToString().Length > 3)
                        lblTimeZone.Text = Session["USERTIMEZONE"].ToString().Substring(0, 3);
                    else
                        lblTimeZone.Text = Session["USERTIMEZONE"].ToString();
                    radDaily.Text = dtblReourceList.Rows[15][1].ToString();
                    radWeekly.Text = dtblReourceList.Rows[16][1].ToString();
                    radMonthly.Text = dtblReourceList.Rows[17][1].ToString();
                    chkSunday.Text = dtblReourceList.Rows[18][1].ToString();
                    chkMonday.Text = dtblReourceList.Rows[19][1].ToString();
                    chkTuesday.Text = dtblReourceList.Rows[20][1].ToString();
                    chkWednesday.Text = dtblReourceList.Rows[21][1].ToString();
                    chkThursday.Text = dtblReourceList.Rows[22][1].ToString();
                    chkFriday.Text = dtblReourceList.Rows[23][1].ToString();
                    chkSaturday.Text = dtblReourceList.Rows[24][1].ToString();
                    lblDay.Text = dtblReourceList.Rows[25][1].ToString();
                    lblDayOfeveryMonth.Text = dtblReourceList.Rows[26][1].ToString();
                    lblFilterOptional.Text = dtblReourceList.Rows[27][1].ToString();
                    strLabelFilter = dtblReourceList.Rows[28][1].ToString();
                    strLabelValue = dtblReourceList.Rows[29][1].ToString();
                    radStopReportGeneration.Text = dtblReourceList.Rows[30][1].ToString();

                    string[] strarrRepErrorResourceId = { "RES_MSG_REPORTDEFCANNOTBEEMPTY", "RES_MSG_ENTERVALIDDEFNAME", "RES_MSG_RESPORTDEFINVALIDSTARTINGCHAR", "RES_MSG_RESPORTDEFNOSPECIALCHARATSTART", "RES_MSG_REPORTDEFEXCEEDLENGTH" };
                    dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrRepErrorResourceId);
                    hinhDefnMsg.Value = dtblReourceList.Rows[0][1].ToString() + "|" + dtblReourceList.Rows[1][1].ToString() + "|" + dtblReourceList.Rows[2][1].ToString() + "|" + dtblReourceList.Rows[3][1].ToString() + "|" + dtblReourceList.Rows[4][1].ToString();// ""

                    string[] strarrSchRepErrorResourceId = { "RES_MSG_SELECTATLEASTONEROLE", "RES_MSG_PROVIDEREPORTSTARTDATE", "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS", "RES_MSG_SELECTATLEASTONEDAY", "RES_MSG_SELECTTHEDAY" };
                    dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrSchRepErrorResourceId);
                    hinhSchErrorMsg.Value = dtblReourceList.Rows[0][1].ToString() + "|" + dtblReourceList.Rows[1][1].ToString() + "|" + dtblReourceList.Rows[2][1].ToString() + "|" + dtblReourceList.Rows[3][1].ToString() + "|" + dtblReourceList.Rows[4][1].ToString();
                
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogMessage(strTrialName, exReource.ToString());
                Response.Redirect("Error.aspx", false);
            }
            finally
            {
                objGlobalization = null;
                dtblReourceList = null;
            }
        }
        #endregion

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportDefinitions.aspx");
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
                dtblRole = objRole.GetAllRoles(strTrialName);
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

        

        #region GenerateTable
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GenerateTable
        Description   : This Method is used to dynamically add filters
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GenerateTable()
        {
            DataTable dtblReportDef = new DataTable();
            DataTable dtblReportDetails = new DataTable();
            CoreLibrary.Report objReports = new CoreLibrary.Report();
            try
            {
                if (radStopReportGeneration.Checked == false)
                    radDaily.Checked = true;
                else
                    radDaily.Checked = false;
                dtblReportDetails = objReports.GetScheduleInfoDetails(strTrialName,Convert.ToString(intReportID), ref dtblReportDef);
                dbgReportFilter.DataSource = dtblReportDef;
                dbgReportFilter.DataBind();
                dbgReportFilter.Visible = true;  
            }
            catch (Exception exGridView)
            {
                AccLogHandler.LogException(strTrialName, exGridView);
            }
            finally
            {
                dtblReportDetails.Dispose();
                objReports = null;
            }
        }
        #endregion

        


        #region CheckStartDate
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
            try
            {
                string strActualDate = string.Empty;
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
                dteCurrentTimeStamp = Convert.ToDateTime(dteCurrentTimeStamp).Add(new TimeSpan(intAddHour, intAddMin, 0));
                if (Convert.ToDateTime(dteCurrentTimeStamp) > Convert.ToDateTime(dteUserTime))
                    return true;
                else
                    return false;

            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
                return false;
            }
        }
        #endregion

        protected void cmdSaveChanges_Click(object sender, EventArgs e)
        {
            if(SaveScheduleChanges())
               Server.Transfer("ReportList.aspx");
        }

        #region SaveScheduleChanges
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : SaveScheduleChanges
       Description   : This Method is used to update the schedule
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */

        private bool SaveScheduleChanges()
        {
            string strSQL = string.Empty;
            int intQueryStatus = 0;
            StringBuilder strQuery = new StringBuilder();
            int intReportMode = 0;
            int intReportFreq = 0;
            int intReporDefID = 0;
            string strFieldName = string.Empty;
            string strOperatorType = string.Empty;
            string strFieldValue = string.Empty;
            string strSelectedRole = string.Empty;
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            DataTable dtblReourceList = new DataTable();
            string strLogMessage1 = string.Empty;
            string strLogMessage2 = string.Empty;
            string strLogMessage3 = string.Empty;
            string strLogMessage4 = string.Empty;
            EventNotifier objEventNotifier = new EventNotifier();
            DataTable dtblReport = new DataTable();
            DBHelper objDBHelper = new DBHelper(strTrialName);
            IDbConnection dconReport = objDBHelper.GetConnObject();
            IDbTransaction dtrReport = dconReport.BeginTransaction();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            CoreLibrary.Report objReports = new CoreLibrary.Report();
            string strSCDateTime = TimeZoneUtility.GetUTC();
            string strFinalHours = string.Empty;
            string strWeekDays = string.Empty;
            try
            {
                strSQL = "SELECT REPORTDEFNID FROM REPORTSCHEDULESINFO WHERE REPORTID = "+intReportID;
                intReporDefID = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                dtblReportDefn = objReports.GetReportDefnDetailsForADefn(strTrialName, intReporDefID);
                if (CheckStartDate(strTrialName, txtStartDate.Text.ToString(), cboHours.SelectedValue.ToString() + ":" + cboMinutes.SelectedValue.ToString()))
                {
                    lblErrorMessage.Text = objGlobalization.GetResourceLabel(Convert.ToString(Session["Language"].ToString()), "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS", ref strDefinitionName);
                    lblErrorMessage.Visible = true;
                    return false;
                }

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
                            strQuery.Append("convert(VarChar(10), '" + strFinalHours + "', 114 )");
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
                        strQuery.Append(" REPORTFREQ = '',");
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
                    foreach (ListItem listitem in lstPrivileges.Items)
                    {
                        if (listitem.Selected)
                        {
                            strSQL = "INSERT INTO REPORTSCHEDULEINFOROLES(REPORTID,ROLEID) VALUES (" + intReportID + "," + listitem.Value + ")";
                            intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrReport);
                            strSelectedRole = strSelectedRole + Convert.ToString(listitem.Value);
                        }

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
                dtrReport.Commit();
                string[] strarrRepErrorResourceId = { "RES_AUDIT_REPORTSCHIDWITHSELECTEDROLES_1", "RES_AUDIT_REPORTSCHIDWITHSELECTEDROLES_2", "RES_AUDIT_REPORTSCHIDWITHSELECTEDROLES_3", "RES_AUDIT_REPORTSCHIDWITHSELECTEDROLES_4", "RES_AUDIT_REPORTSCHIDWITHSELECTEDROLES_5" };
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrRepErrorResourceId);
                strLogMessage = dtblReourceList.Rows[0][1].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", Convert.ToString(intReportID));
                strLogMessage = strLogMessage.Replace("%%2%%", strSelectedRole);
                strLogMessage = strLogMessage.Replace("%%3%%", Convert.ToString(intReportMode));
                strLogMessage1 = dtblReourceList.Rows[1][1].ToString();
                strLogMessage1 = strLogMessage1.Replace("%%1%%", Convert.ToString(intReportFreq));
                strLogMessage1 = strLogMessage1.Replace("%%2%%", txtStartDate.Text.ToString());
                strLogMessage1 = strLogMessage1.Replace("%%3%%", cboHours.SelectedValue.ToString() + ":" + cboMinutes.SelectedValue.ToString());
                strLogMessage2 = dtblReourceList.Rows[2][1].ToString();
                strLogMessage2 = strLogMessage2.Replace("%%1%%", strWeekDays);
                strLogMessage3 = dtblReourceList.Rows[3][1].ToString();
                strLogMessage3 = strLogMessage3.Replace("%%1%%", txtDay.Text.ToString());
                strLogMessage4 = dtblReourceList.Rows[4][1].ToString();
                strLogMessage4 = strLogMessage4.Replace("%%1%%", strFieldName);
                strLogMessage4 = strLogMessage4.Replace("%%2%%", strOperatorType);
                strLogMessage4 = strLogMessage4.Replace("%%3%%", strFieldValue);
                strLogMessage = strLogMessage + strLogMessage1 + strLogMessage2 + strLogMessage3 + strLogMessage4;
                objEventNotifier.LogNonCRFMessage(strTrialName, "Reports", "S", strLoginID, strSCDateTime, "Modify", "", strLogMessage, QueueName.AuditLogQueue);
                return true;
               
            }
            catch (Exception exModifySchedule)
            {
                dtrReport.Rollback();
                string[] strarrRepErrorResourceId = { "RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_1", "RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_2", "RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_3", "RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_4", "RES_AUDIT_FAILEDTOMODIFYREPORTSCHWITHID_5" };
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrRepErrorResourceId);
                strLogMessage = dtblReourceList.Rows[0][1].ToString();
                strLogMessage = strLogMessage.Replace("%%1%%", Convert.ToString(intReportID));
                strLogMessage = strLogMessage.Replace("%%2%%", strSelectedRole);
                strLogMessage = strLogMessage.Replace("%%3%%", Convert.ToString(intReportMode));
                strLogMessage1 = dtblReourceList.Rows[1][1].ToString();
                strLogMessage1 = strLogMessage1.Replace("%%1%%", Convert.ToString(intReportFreq));
                strLogMessage1 = strLogMessage1.Replace("%%2%%", txtStartDate.Text.ToString());
                strLogMessage1 = strLogMessage1.Replace("%%3%%", cboHours.SelectedValue.ToString()+":"+cboMinutes.SelectedValue.ToString());
                strLogMessage2 = dtblReourceList.Rows[2][1].ToString();
                strLogMessage2 = strLogMessage2.Replace("%%1%%", strWeekDays);
                strLogMessage3 = dtblReourceList.Rows[3][1].ToString();
                strLogMessage3 = strLogMessage3.Replace("%%1%%", txtDay.Text.ToString());
                strLogMessage4 = dtblReourceList.Rows[4][1].ToString();
                strLogMessage4 = strLogMessage4.Replace("%%1%%", exModifySchedule.Message.ToString());
                strLogMessage = strLogMessage + strLogMessage1 + strLogMessage2 + strLogMessage3 + strLogMessage4;
                objEventNotifier.LogNonCRFMessage(strTrialName, "Reports", "F", strLoginID, strSCDateTime, "Modify", "", strLogMessage, QueueName.AuditLogQueue);
                AccLogHandler.LogException(strTrialName, exModifySchedule);
                return false;
            }
            finally
            {
                dtblReport.Dispose();
                objDBHelper = null;
                objGlobalization = null;
                objEventNotifier = null;
            }
        }
        #endregion

        protected void dbgReportFilter_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strSites = string.Empty;
            string strSelectQuery = string.Empty;
            string strExcludedSiteIds = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblField = (Label)e.Row.Cells[0].FindControl("lblField");
                    TextBox txtFilter = (TextBox)e.Row.Cells[1].FindControl("txtFilter");
                    DropDownList cboDataType = (DropDownList)e.Row.Cells[2].FindControl("cboDataType");
                    DropDownList cboOperator = (DropDownList)e.Row.Cells[3].FindControl("cboOperator");
                    Label lblValue = (Label)e.Row.Cells[4].FindControl("lblValue");
                    TextBox txtValue = (TextBox)e.Row.Cells[5].FindControl("txtValue");
                    FillDataType(cboDataType);
                    FillOperator(cboOperator);
                    lblField.Text = strLabelFilter + " : " + (e.Row.RowIndex + 1);
                    lblValue.Text = strLabelValue + " : ";

                    txtFilter.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));
                    cboDataType.SelectedValue = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DATATYPE"));
                    cboOperator.SelectedValue = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OPERATORVALUE"));
                    txtValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDVALUE"));
                 }
            }
            catch (Exception exRowData)
            {
                AccLogHandler.LogException(strTrialName, exRowData);
            }
       }

        #region FillDataType
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : FillDataType
       Description   : This Method is used to fill the DataType dynamically in the grid
       Author        : R.SaravanaPerumal
       Arguments     : cboObject
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DropDownList FillDataType(DropDownList cboObject)
        {
            ListItem lstDataType = new ListItem();
            lstDataType.Text = "";
            lstDataType.Value = "0";
            cboObject.Items.Add(lstDataType);
            ListItem lstNumericDataType = new ListItem();
            lstNumericDataType.Text = "Numeric";
            lstNumericDataType.Value = "1";
            cboObject.Items.Add(lstNumericDataType);
            ListItem lstTextDataType = new ListItem();
            lstTextDataType.Text = "Text";
            lstTextDataType.Value = "2";
            cboObject.Items.Add(lstTextDataType);
            ListItem lstDateDataType = new ListItem();
            lstDateDataType.Text = "Date";
            lstDateDataType.Value = "3";
            cboObject.Items.Add(lstDateDataType);
            return cboObject;
        }
        #endregion

        #region FillOperator
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : FillOperator
       Description   : This Method is used to fill the Operator dynamically in the grid
       Author        : R.SaravanaPerumal
       Arguments     : cboObject
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        public DropDownList FillOperator(DropDownList cboObject)
        {
            ListItem lstEqualOperator = new ListItem();
            lstEqualOperator.Text = "=";
            lstEqualOperator.Value = "0";
            cboObject.Items.Add(lstEqualOperator);
            ListItem lstLessOperator = new ListItem();
            lstLessOperator.Text = "<";
            lstLessOperator.Value = "5";
            cboObject.Items.Add(lstLessOperator);
            ListItem lstLessEqualOperator = new ListItem();
            lstLessEqualOperator.Text = "<=";
            lstLessEqualOperator.Value = "1";
            cboObject.Items.Add(lstLessEqualOperator);
            ListItem lstNotEqualOperator = new ListItem();
            lstNotEqualOperator.Text = "<>";
            lstNotEqualOperator.Value = "2";
            cboObject.Items.Add(lstNotEqualOperator);
            ListItem lstGreatEqualOperator = new ListItem();
            lstGreatEqualOperator.Text = ">=";
            lstGreatEqualOperator.Value = "3";
            cboObject.Items.Add(lstGreatEqualOperator);
            ListItem lstGreatOperator = new ListItem();
            lstGreatOperator.Text = ">";
            lstGreatOperator.Value = "4";
            cboObject.Items.Add(lstGreatOperator);
            return cboObject;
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
            CoreLibrary.Report objReports = new CoreLibrary.Report();
            try
            {
                dtblReports = objReports.GetReportScheduleInfo(strTrialName, Convert.ToString(intReportID));
               
                if (dtblReports.Rows.Count > 0)
                {
                    lblReport.Text = dtblReports.Rows[0]["REPORTNAME"].ToString();
                    if (dtblReports.Rows[0]["REPORTMODE"].ToString() == "0")
                    {
                        radOnDemand.Checked = true;
                        radDaily.Checked = false;
                        radWeekly.Checked = false;
                        radMonthly.Checked = false;
                        ClearCheckBox();
                    }
                    else
                    {
                        radRecurring.Checked = true;
                        GenerateTable();
                    }

                    if (dtblReports.Rows[0]["REPORTFREQ"].ToString() == "0")
                        radDaily.Checked = true;
                    else if (dtblReports.Rows[0]["REPORTFREQ"].ToString() == "1")
                        radWeekly.Checked = true;
                    else if (dtblReports.Rows[0]["REPORTFREQ"].ToString() == "2")
                        radMonthly.Checked = true;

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
                        string [] strarrTime = null;
                        string strFinalHours = string.Empty;
                        double dblTimeDiff = 0.0;

                        if(strActualTime.IndexOf(':')>0)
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
                        if(radOnDemand.Checked == false)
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
                objReports = null;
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
            CoreLibrary.Report objReports = new CoreLibrary.Report();
            try
            {
                dtblReports = objReports.GetScheduleInfoDetails(strTrialName, Convert.ToString(intReportID), ref dtblDefDet);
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
                dtblReports.Dispose();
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

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ReportList.aspx");
        }
    }
}