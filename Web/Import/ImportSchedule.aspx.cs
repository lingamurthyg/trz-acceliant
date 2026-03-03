using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.IO;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Import
{
    public partial class ImportSchedule : System.Web.UI.Page
    {
        private string mstrLanguage = string.Empty;
        private string mstrClientID = string.Empty;
        private string mstrTrailName = string.Empty;
        private ImportData mobjImport = null;
        DataTable mdtblsection = new DataTable();
        private int mintTotalRecords = 0;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
                Session["Theme"] = "Default";
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Initialize();
                    Localization();
                    GetImportMapList();
                    GetScheduleMapList();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(mstrTrailName, Ex);
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : Initialize
       Description : This method is used to Initialize all the entry level variables and controls
       Author : Raguvaran
       Arguments : N/A
       Returns : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void Initialize()
        {
            try
            {
                mstrClientID = Convert.ToString(Session["ClientID"]);
                mstrLanguage = Session["Language"].ToString();
                mstrTrailName = Session["TrialName"].ToString();
                radDaily.Checked = true;
                radDaily.Attributes.Add("onclick", "javascript:return Daily('" + radDaily.ClientID + "')");
                radWeekly.Attributes.Add("onclick", "javascript:return Weekly('" + radWeekly.ClientID + "')");
                radMonthly.Attributes.Add("onclick", "javascript:return Monthly('" + radMonthly.ClientID + "')");
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : Localization
Description : This Method is used to assign localized text for controls and alerts
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void Localization()
        {
            try
            {
                GlobalizationManager lobjGlobalization = new GlobalizationManager();
                string[] lstrarrResourceId = { "RES_LBL_CREATESCHEDULE", "RES_LBL_INDICATESMANDATORY", "RES_LBL_MAPNAME", "RES_LBL_MODJOBS_TIME", "RES_LBL_IFRECURRINGSTARTDATE_2", "RES_LBL_FILENAME", "RES_LBL_IMPORTSCHEDULE", "RES_LBL_CANCEL", "RES_LBL_CREATESCHEDULE", "RES_LBL_FLATFILE", "RES_MSG_ONLYTXTCSVALLOWED", "RES_MSG_FLATFILEEMPTY", "RES_MSG_MAPNAMENOSPECIALCHARS", "RES_MSG_MAPNAMEEMPTY", "RES_LBL_SCHEDULELIST", "RES_LBL_MODJOBS_DAILY", "RES_LBL_MODJOBS_WKLY", "RES_LBL_SCHJOBS_MNTLY", "RES_LBL_WEEKDAYS_SUNDAY", "RES_LBL_WEEKDAYS_MONDAY", "RES_LBL_WEEKDAYS_TUESDAY", "RES_LBL_WEEKDAYS_WEDNESDAY", "RES_LBL_WEEKDAYS_THURSDAY", "RES_LBL_WEEKDAYS_FRIDAY", "RES_LBL_WEEKDAYS_SATURDAY", "RES_LBLDAYOFEVERYMONTH_1", "RES_LBLDAYOFEVERYMONTH_2", "RES_LBL_BACKUPFILENAME", "RES_LBL_STARTDATE", "RES_LBL_AUDTERM_TIMESTAMP", "RES_LBL_LANGUAGE", "RES_LBL_EDIT", "RES_LBL_REMOVE" };
                using (DataTable ldtblResources = lobjGlobalization.GetMultipleResourceLabels(mstrLanguage, lstrarrResourceId))
                {
                    lblTitle.Text = ldtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    lblMsgMandatory.Text = ldtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    lblMapName.Text = ldtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                    lblTimeSpan.Text = ldtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                    lblStartDate.Text = ldtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                    lblFileName.Text = ldtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblMapschedule.Text = ldtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                    cmdCancle.Text = ldtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                    cmdSchedule.Text = ldtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                    lblFlatfile.Text = ldtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                    hinhflatfile.Value = ldtblResources.Rows[10]["RESOURCEVALUE"].ToString() + "|" + ldtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                    hinhmapname.Value = ldtblResources.Rows[12]["RESOURCEVALUE"].ToString() + "|" + ldtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    lblSchedulelist.Text = ldtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                    radDaily.Text = ldtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                    radWeekly.Text = ldtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                    radMonthly.Text = ldtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                    chkSunday.Text = ldtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                    chkMonday.Text = ldtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                    chkTuesday.Text = ldtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                    chkWednesday.Text = ldtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                    chkThursday.Text = ldtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                    chkFriday.Text = ldtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                    chkSaturday.Text = ldtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                    lblDay.Text = ldtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                    lblDayOfeveryMonth.Text = ldtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                    ViewState["FileName"] = ldtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                    ViewState["StartDate"] = ldtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                    ViewState["TimeStamp"] = ldtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                    ViewState["Language"] = ldtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                    ViewState["Edit"] = ldtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                    ViewState["Remove"] = ldtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetImportMapList
Description : This Method is used to Get Import MapList
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetImportMapList()
        {
            mobjImport = new ImportData();
            try
            {
                mobjImport.GetAllImportMaplist(Session["TrialName"].ToString(), 0, 0, ref mdtblsection, ref mintTotalRecords);
                cboMapname.DataSource = mdtblsection;
                cboMapname.DataTextField = "MAPNAME";
                cboMapname.DataValueField = "MAPID";
                cboMapname.DataBind();
                ListItem li = new ListItem("", "");
                cboMapname.Items.Insert(0, li);
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : GetImportMapDetails
Description : This Method is used to Get ImportMap Details
Author : Raguvaran
Arguments : N/A
Returns : N/A
--------------------------------------------------------------------------------------------------------------------------------
*/
        private void GetImportMapDetails(string MapID)
        {
            DataSet ldsMapList = null;
            try
            {
                mobjImport = new ImportData();
                mobjImport.GetMapList(Session["TrialName"].ToString(), MapID, ref ldsMapList);
                txtFileName.Text = ldsMapList.Tables[0].Rows[0]["FILENAME"].ToString();
                txtFileName.Enabled = false;
                ViewState["dsMapList"] = ldsMapList;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        /*
 --------------------------------------------------------------------------------------------------------------------------------
 Function Name : GetScheduleMapList
 Description : This Method is used to Get Schedule MapList
 Author : Raguvaran
 Arguments : N/A
 Returns : N/A
 --------------------------------------------------------------------------------------------------------------------------------
 */
        private void GetScheduleMapList()
        {
            DataSet ldsMapScheduleList = null;
            try
            {
                mobjImport = new ImportData();
                mobjImport.GetScheduleMapList(Session["TrialName"].ToString(), ref ldsMapScheduleList);
                dbgImportscheduleList.DataSource = ldsMapScheduleList;
                dbgImportscheduleList.DataBind();
                ViewState["MapScheduleList"] = ldsMapScheduleList;
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        protected void cboMapname_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboMapname.SelectedItem.Value != "")
                {
                    GetImportMapDetails(cboMapname.SelectedItem.Value.ToString());
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void cmdSchedule_Click(object sender, EventArgs e)
        {
            mobjImport = new ImportData();
            string lstrFinalHours = string.Empty;
            string lstrpath = string.Empty;
            string lstrFilename = string.Empty;
            string lstrWeekDays = string.Empty;
            string lstrSCDateTime = null;
            try
            {
                lstrSCDateTime = TimeZoneUtility.GetUTC();
                DateTime ldteFreqDate = Convert.ToDateTime(txtStartDate.Text.Trim() + " " + cboHours.SelectedValue + ":" + cboMinutes.SelectedValue);
                double ldblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"].ToString());
                ldteFreqDate = ldteFreqDate.AddMinutes(-(ldblTimeDiff) * 60);
                if (ldteFreqDate < DateTime.UtcNow)
                {
                    //lblErrorMessage.Text = ViewState["STARTDATEMUSTBELATERTHANTODAYS"].ToString();
                    //lblErrorMessage.Visible = true;
                    //return false;
                }
                string[] lstrSplitDate;
                lstrSplitDate = txtStartDate.Text.Split('/');
                DateTime ldtDate = new DateTime(Convert.ToInt32(lstrSplitDate[2]), Convert.ToInt32(lstrSplitDate[0]), Convert.ToInt32(lstrSplitDate[1]), Convert.ToInt32(cboHours.SelectedValue), Convert.ToInt32(cboMinutes.SelectedValue), 0);
                DateTime ldtNewDate = ldtDate.AddMinutes(-(ldblTimeDiff) * 60);
                lstrFinalHours = ldtNewDate.ToString("HH:mm");
                if (fuFlatfile.PostedFile.FileName.Length > 0)
                {
                    mobjImport.GetImportMapPath(Session["TrialName"].ToString(), ref lstrpath);
                    lstrFilename = Path.GetFileName(fuFlatfile.PostedFile.FileName);
                    fuFlatfile.SaveAs(lstrpath + "\\" + lstrFilename);
                }
                if (ViewState["ImportID"] == null)
                {
                    if (radDaily.Checked == true)
                    {
                        mobjImport.InsertImportSchedule(Session["TrialName"].ToString(), cboMapname.SelectedItem.Value.ToString(), lstrFilename, txtStartDate.Text, lstrFinalHours, "0", "1", "", "", Session["LoginID"].ToString(), Session["Language"].ToString());
                    }
                    else if (radWeekly.Checked == true)
                    {
                        if (chkSunday.Checked == true)
                            lstrWeekDays = "0,";
                        if (chkMonday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "1,";
                        if (chkTuesday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "2,";
                        if (chkWednesday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "3,";
                        if (chkThursday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "4,";
                        if (chkFriday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "5,";
                        if (chkSaturday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "6,";
                        lstrWeekDays = lstrWeekDays.Substring(0, lstrWeekDays.Length - 1);
                        mobjImport.InsertImportSchedule(Session["TrialName"].ToString(), cboMapname.SelectedItem.Value.ToString(), lstrFilename, txtStartDate.Text, lstrFinalHours, "1", "1", lstrWeekDays, "", Session["LoginID"].ToString(), Session["Language"].ToString());
                    }
                    else if (radMonthly.Checked == true)
                    {
                        mobjImport.InsertImportSchedule(Session["TrialName"].ToString(), cboMapname.SelectedItem.Value.ToString(), lstrFilename, txtStartDate.Text, lstrFinalHours, "2", "1", "", txtDay.Text, Session["LoginID"].ToString(), Session["Language"].ToString());
                    }

                }
                else
                {
                    if (radDaily.Checked == true)
                    {
                        mobjImport.UpdateImportSchedule(Session["TrialName"].ToString(), cboMapname.SelectedItem.Value.ToString(), lstrFilename, txtStartDate.Text, lstrFinalHours, "0", "1", "", "", Session["LoginID"].ToString(), Session["Language"].ToString(), ViewState["ImportID"].ToString());
                    }
                    else if (radWeekly.Checked == true)
                    {
                        if (chkSunday.Checked == true)
                            lstrWeekDays = "0,";
                        if (chkMonday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "1,";
                        if (chkTuesday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "2,";
                        if (chkWednesday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "3,";
                        if (chkThursday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "4,";
                        if (chkFriday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "5,";
                        if (chkSaturday.Checked == true)
                            lstrWeekDays = lstrWeekDays + "6,";
                        lstrWeekDays = lstrWeekDays.Substring(0, lstrWeekDays.Length - 1);
                        mobjImport.UpdateImportSchedule(Session["TrialName"].ToString(), cboMapname.SelectedItem.Value.ToString(), lstrFilename, txtStartDate.Text, lstrFinalHours, "1", "1", lstrWeekDays, "", Session["LoginID"].ToString(), Session["Language"].ToString(), ViewState["ImportID"].ToString());
                    }
                    else if (radMonthly.Checked == true)
                    {
                        mobjImport.UpdateImportSchedule(Session["TrialName"].ToString(), cboMapname.SelectedItem.Value.ToString(), lstrFilename, txtStartDate.Text, lstrFinalHours, "2", "1", "", txtDay.Text, Session["LoginID"].ToString(), Session["Language"].ToString(), ViewState["ImportID"].ToString());
                    }

                }
                // GetScheduleMapList();
                NavigateToList();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
            finally
            {
                ViewState["ImportID"] = null;
            }
        }

        protected void cmdCancle_Click(object sender, EventArgs e)
        {
            try
            {
                NavigateToList();
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void dbgImportscheduleList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHFileName = (Label)e.Row.FindControl("lblHFileName");
                    Label lblHStartDate = (Label)e.Row.FindControl("lblHStartDate");
                    Label lblHTimeStamp = (Label)e.Row.FindControl("lblHTimeStamp");
                    Label lblHLanguage = (Label)e.Row.FindControl("lblHLanguage");
                    Label lblHeaderEdit = (Label)e.Row.FindControl("lblHeaderEdit");
                    Label lblHeaderDelete = (Label)e.Row.FindControl("lblHeaderDelete");
                    lblHFileName.Text = ViewState["FileName"].ToString();
                    lblHStartDate.Text = ViewState["StartDate"].ToString();
                    lblHTimeStamp.Text = ViewState["TimeStamp"].ToString();
                    lblHLanguage.Text = ViewState["Language"].ToString();
                    lblHeaderEdit.Text = ViewState["Edit"].ToString();
                    lblHeaderDelete.Text = ViewState["Remove"].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblFileName = (Label)e.Row.FindControl("lblFileName");
                    Label lblStartDate = (Label)e.Row.FindControl("lblStartDate");
                    Label lblTimeStamp = (Label)e.Row.FindControl("lblTimeStamp");
                    Label lblLanguage = (Label)e.Row.FindControl("lblLanguage");
                    Label lblMapID = (Label)e.Row.FindControl("lblMapID");
                    Label lblImportID = (Label)e.Row.FindControl("lblImportID");
                    lblFileName.Text = (string)DataBinder.Eval(e.Row.DataItem, "FileName");
                    lblStartDate.Text = ((DateTime)DataBinder.Eval(e.Row.DataItem, "StartDate")).ToShortDateString();
                    lblTimeStamp.Text = (string)DataBinder.Eval(e.Row.DataItem, "IMPORTRUNTIME");
                    lblLanguage.Text = (string)DataBinder.Eval(e.Row.DataItem, "Language");
                    lblMapID.Text = ((Int32)DataBinder.Eval(e.Row.DataItem, "MAPID")).ToString();
                    lblImportID.Text = ((Int32)DataBinder.Eval(e.Row.DataItem, "ImportID")).ToString();
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }

        protected void dbgImportscheduleList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            mobjImport = new ImportData();
            DataTable ldtblSchedulelist = null;
            string[] lstrWeekDays;
            try
            {
                ldtblSchedulelist = new DataTable();
                if (e.CommandName.Equals("DELETESCHEDULELIST"))
                {
                    mobjImport.DeleteImportMapSchedule(Session["TrialName"].ToString(), e.CommandArgument.ToString());
                    GetScheduleMapList();
                }
                else if (e.CommandName.Equals("EDITSCHEDULELIST"))
                {
                    ImageButton imgbtn = (ImageButton)e.CommandSource;
                    GridViewRow grdrow = ((GridViewRow)imgbtn.NamingContainer);
                    cboMapname.SelectedIndex = cboMapname.Items.IndexOf(cboMapname.Items.FindByValue(((Label)grdrow.FindControl("lblMapID")).Text));
                    txtFileName.Text = ((Label)grdrow.FindControl("lblFileName")).Text;
                    txtStartDate.Text = ((Label)grdrow.FindControl("lblStartDate")).Text;
                    string[] lstrtime = (((Label)grdrow.FindControl("lblTimeStamp")).Text).Split(':');
                    //cboHours.SelectedItem.Text = strtime[0].ToString();
                    //cboMinutes.SelectedItem.Text = strtime[1].ToString();
                    cboHours.SelectedIndex = cboHours.Items.IndexOf(cboHours.Items.FindByText(lstrtime[0].ToString()));
                    cboMinutes.SelectedIndex = cboMinutes.Items.IndexOf(cboMinutes.Items.FindByText(lstrtime[1].ToString()));
                    cmdSchedule.Text = "Update Schedule";
                    ViewState["ImportID"] = ((Label)grdrow.FindControl("lblImportID")).Text;
                    var lresults = from Row in ((DataSet)ViewState["MapScheduleList"]).Tables[0].AsEnumerable()
                                   where Row.Field<Int32>("ImportID") == Convert.ToInt32(((Label)grdrow.FindControl("lblImportID")).Text)
                                   select Row;
                    ldtblSchedulelist = lresults.CopyToDataTable<DataRow>();
                    if (ldtblSchedulelist.Rows[0]["ScheduleFreq"].ToString() == "0")
                    {
                        radDaily.Checked = true;
                        UncheckWeekdays();
                        radMonthly.Checked = false;
                        pnlMonth.Style["display"] = "none";
                        txtDay.Text = "";
                    }
                    else if (ldtblSchedulelist.Rows[0]["ScheduleFreq"].ToString() == "1")
                    {
                        radWeekly.Checked = true;
                        radMonthly.Checked = false;
                        radDaily.Checked = false;
                        txtDay.Text = "";
                        pnlMonth.Style["display"] = "none";
                        pnlWeekDays.Style["display"] = "block";
                        lstrWeekDays = ldtblSchedulelist.Rows[0]["ScheduleDays"].ToString().Split(',');
                        for (int i = 0; i < lstrWeekDays.Length; i++)
                        {
                            if (lstrWeekDays[i] == "0")
                            {
                                chkSunday.Checked = true;
                            }
                            else if (lstrWeekDays[i] == "1")
                            {
                                chkMonday.Checked = true;
                            }
                            else if (lstrWeekDays[i] == "2")
                            {
                                chkTuesday.Checked = true;
                            }
                            else if (lstrWeekDays[i] == "3")
                            {
                                chkWednesday.Checked = true;
                            }
                            else if (lstrWeekDays[i] == "4")
                            {
                                chkThursday.Checked = true;
                            }
                            else if (lstrWeekDays[i] == "5")
                            {
                                chkFriday.Checked = true;
                            }
                            else if (lstrWeekDays[i] == "6")
                            {
                                chkSaturday.Checked = true;
                            }
                        }
                    }
                    else if (ldtblSchedulelist.Rows[0]["ScheduleFreq"].ToString() == "2")
                    {
                        radMonthly.Checked = true;
                        radDaily.Checked = false;
                        UncheckWeekdays();
                        pnlMonth.Style["display"] = "block";
                        txtDay.Text = ldtblSchedulelist.Rows[0]["ScheduleDateCount"].ToString();
                    }
                    else
                    {
                        UncheckWeekdays();
                        radMonthly.Checked = false;
                        radDaily.Checked = false;
                        pnlMonth.Style["display"] = "none";
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(Session["TrialName"].ToString(), Ex);
            }
        }
        private void NavigateToList()
        {
            Response.Redirect("ImportSchedule.aspx?PageSelected=ImportSchedule&Module=Import", false);
        }
        private void UncheckWeekdays()
        {
            chkSunday.Checked = false;
            chkMonday.Checked = false;
            chkTuesday.Checked = false;
            chkWednesday.Checked = false;
            chkThursday.Checked = false;
            chkFriday.Checked = false;
            chkSaturday.Checked = false;
            pnlWeekDays.Style["display"] = "none";
            radWeekly.Checked = false;
        }
    }
}