using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using System.Web.UI.HtmlControls;
using System.Configuration;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Calendar
{
    public partial class Availability : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        double dblTimeDiff = 0;
        int intMeetingId = 0;
        string date = string.Empty;
        string currentDate = string.Empty;
        string addrlist = string.Empty;
        StringBuilder AvailabilityList = new StringBuilder();
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intCurrentYear = 0;
        public string strColor = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strTimeZone = Session["USERTIMEZONE"].ToString();
                dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                Localization();
                if (Request.QueryString["addrlist"] != null)
                {
                    hinhaddrlist.Value = Request.QueryString["addrlist"].ToString();
                }
                addrlist = hinhaddrlist.Value.Trim();
                if (!IsPostBack)
                {
                    if (Request.QueryString["date"] != null)
                    {
                        hinhDate.Value = Request.QueryString["date"].ToString();
                    }
                    else
                        hinhDate.Value = String.Format("{0:MM/dd/yyyy}", DateTime.Now.Date);
                    SetDateinDropDown();
                    ShowAvailability();
                    intCurrentYear = DateTime.Now.Year;
                    for (int intYearLoop = intCurrentYear; intYearLoop <= intCurrentYear + 20; intYearLoop++)
                    {
                        ddlAvailYear.Items.Add(intYearLoop.ToString());
                    }
                }
            }
            catch (Exception ExAvailabilityPage_Load)
            {
                AccLogHandler.LogException(strTrialName, ExAvailabilityPage_Load);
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
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            string lstrResourceDesc = string.Empty;
            try
            {
                objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_AVAILABILITY", ref lstrResourceDesc);
                lblViewUserCalendar.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_VIEWUSERCALENDAR", ref lstrResourceDesc);
                lblShowCalendar.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SHOWCALENDARFOR", ref lstrResourceDesc);
                cmdShow.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LNK_SHOW", ref lstrResourceDesc);
                cmdShow.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ACCEPT", ref lstrResourceDesc);
                lblShowingTime.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SHOWINGTIME", ref lstrResourceDesc);
                lblMouseOver.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MOUSEOVERTOVIEWMEETINGDETAILS", ref lstrResourceDesc);
                lblName.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NAME", ref lstrResourceDesc);
                lblBusy.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_BUSY", ref lstrResourceDesc);
                lblFree.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FREE", ref lstrResourceDesc);
            }
            catch (Exception Exlocalization)
            {
                AccLogHandler.LogException(strTrialName, Exlocalization);
            }
            finally
            {
                if (objGlobalization!=null)
                    objGlobalization = null;
            }
        }

        private void SetDateinDropDown()
        {
            try
            {
                date = String.Format("{0:MM/dd/yyyy}", Convert.ToDateTime(hinhDate.Value.Trim()));
                string[] SplitDate = date.Split('/');
                ddlAvailMon.SelectedValue = SplitDate[0].ToString();
                ddlAvailDay.SelectedValue = SplitDate[1].ToString();
                ddlAvailYear.SelectedValue = SplitDate[2].ToString();
            }
            catch (Exception ExSetDateinDropDown)
            {
                AccLogHandler.LogException(strTrialName, ExSetDateinDropDown);
            }
        }
        private void getMeeting(string UserId, string timezonediff)
        {
            string[] App;
            App = new string[24];
            string meetPrivacyType = string.Empty;

            Hashtable ht = new Hashtable();
            ArrayList alappointment = new ArrayList();

            DataSet dsetAvail = null; ;
            //string strSelectQuery = string.Empty;
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;

            try
            {
                string ftzdiff = timezonediff;
                date = hinhDate.Value;
                objDBHelper = new DBHelper(strTrialName);
                dsetAvail = new DataSet();
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSelectQuery = "SELECT to_char(STARTEVENTDATE+(" + ftzdiff + "/24),'hh24:mi') as STARTTIME, to_char(STARTEVENTDATE+((" + ftzdiff + "+(duration/60))/24),'hh24:mi') as ENDTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'hh:mm'),EVENTID,TYPE FROM CALENDARSCHEDULE ";
                    strSelectQuery += "WHERE ISDELETED = 0 AND LOGINID='" + UserId + "' AND ";
                    strSelectQuery += "(((((REPEATUNTILDATE+" + ftzdiff + "/24)-TO_DATE('" + date + "','MM/DD/YYYY'))>=0 OR ";
                    strSelectQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+" + ftzdiff + "/24)-TO_DATE('" + date + "','MM/DD/YYYY'))>=0) AND ";
                    strSelectQuery += "(TO_DATE('" + date + "','MM/DD/YYYY')-(STARTEVENTDATE+" + ftzdiff + "/24))>=0 ) OR ";
                    strSelectQuery += "(TO_CHAR((STARTEVENTDATE+" + ftzdiff + "/24),'MM/DD/YYYY')='" + date + "'  OR ";
                    strSelectQuery += "TO_CHAR((STARTEVENTDATE+((DURATION-30)/1440)+" + ftzdiff + "/24),'MM/DD/YYYY')='" + date + "')) ";
                    strSelectQuery += "ORDER BY to_char(STARTEVENTDATE+(" + ftzdiff + "/24),'hh24:mi')";
                }
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSelectQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60)+duration,STARTEVENTDATE),108) AS ENDTIME,DURATION,EVENTNAME,LEFT(right(CONVERT(datetime,STARTEVENTDATE, 109),8),6),EVENTID,TYPE FROM CALENDARSCHEDULE ";
                    strSelectQuery += "WHERE ISDELETED = 0 AND LOGINID='" + UserId + "' ";
                    strSelectQuery += "AND ";
                    strSelectQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(" + ftzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                    strSelectQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                    strSelectQuery += "DATEDIFF(dd,DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + date + "',110))>=0) OR ";
                    strSelectQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                    strSelectQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE),101)='" + date + "')) ";
                    strSelectQuery += "ORDER BY (DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE))";
                }
                dsetAvail = objDBHelper.FillDataSet(strSelectQuery);
                AvailabilityList.Append("<tr>");
                AvailabilityList.Append("<td width='10%' class='trBgcolorFontBlue'>" + UserId + "</td>");
                int i = 0;
                int RowCount = 0;
                string AppointmentDetails = string.Empty;
                for (i = 0; i < 24; i++)
                {
                    AppointmentDetails = "";
                    for (RowCount = 0; RowCount < dsetAvail.Tables[0].Rows.Count; RowCount++)
                    {
                        string[] StartDet = dsetAvail.Tables[0].Rows[RowCount]["STARTTIME"].ToString().Split(':');
                        string[] EndDet = dsetAvail.Tables[0].Rows[RowCount]["ENDTIME"].ToString().Split(':');
                        if ((i >= Convert.ToInt32(StartDet[0]) && StartDet[1].ToString() == "00") && i <= Convert.ToInt32(EndDet[0]))
                        {
                            AppointmentDetails = AppointmentDetails + "," + dsetAvail.Tables[0].Rows[RowCount]["STARTTIME"].ToString() + ":" + dsetAvail.Tables[0].Rows[RowCount]["ENDTIME"].ToString() + "-" + dsetAvail.Tables[0].Rows[RowCount]["EVENTNAME"].ToString();
                        }
                        if (i >= Convert.ToInt32(StartDet[0]) && i <= Convert.ToInt32(EndDet[0]))
                        {
                            //Response.Write("<BR>Len :"+Convert.ToInt32(StartDet[0]).ToString().Length.ToString()+"S: "+Convert.ToInt32(StartDet[0]).ToString()+" i: "+i.ToString()+" E: "+Convert.ToInt32(EndDet[0]).ToString());
                            if (i != Convert.ToInt32(StartDet[0]) && StartDet[1].ToString() == "30")
                            {
                                AppointmentDetails = AppointmentDetails + "," + dsetAvail.Tables[0].Rows[RowCount]["STARTTIME"].ToString() + ":" + dsetAvail.Tables[0].Rows[RowCount]["ENDTIME"].ToString() + "-" + dsetAvail.Tables[0].Rows[RowCount]["EVENTNAME"].ToString();
                            }
                        }

                    }

                    if (AppointmentDetails != "")
                    {
                        AppointmentDetails = AppointmentDetails.Substring(1, AppointmentDetails.Length - 1);
                        AvailabilityList.Append("<td width='2%' class='scheduleTimeBusy'>");
                        AvailabilityList.Append("<a href='#' title='" + AppointmentDetails + "'><img src='../images/spacer.gif' width='13' height='12' vspace='0' name='meet' border='0' alt='" + AppointmentDetails + "'></a>");
                        AvailabilityList.Append("</td>");
                    }
                    else
                    {
                        AvailabilityList.Append("<td width='2%' class='trBgcolorFontBlue'>");
                        AvailabilityList.Append("</td>");
                    }

                    AppointmentDetails = "";
                    for (RowCount = 0; RowCount < dsetAvail.Tables[0].Rows.Count; RowCount++)
                    {
                        string[] StartDet = dsetAvail.Tables[0].Rows[RowCount]["STARTTIME"].ToString().Split(':');
                        string[] EndDet = dsetAvail.Tables[0].Rows[RowCount]["ENDTIME"].ToString().Split(':');
                        //if(String.Format("{0:00}",i)==StartDet[0].ToString() && StartDet[1].ToString()=="30")
                        //	AppointmentDetails = AppointmentDetails + "," + dsValues.Tables[0].Rows[RowCount]["STARTTIME"].ToString()+":"+dsValues.Tables[0].Rows[RowCount]["ENDTIME"].ToString()+"-"+dsValues.Tables[0].Rows[RowCount]["EVENTNAME"].ToString();
                        if (StartDet[1].ToString() == "30" || EndDet[1].ToString() == "30")
                        {
                            if (i >= Convert.ToInt32(StartDet[0]) && i <= Convert.ToInt32(EndDet[0]))
                            {
                                //Response.Write("<BR>Len :"+Convert.ToInt32(StartDet[0]).ToString().Length.ToString()+"S: "+Convert.ToInt32(StartDet[0]).ToString()+" i: "+i.ToString()+" E: "+Convert.ToInt32(EndDet[0]).ToString());
                                AppointmentDetails = AppointmentDetails + "," + dsetAvail.Tables[0].Rows[RowCount]["STARTTIME"].ToString() + ":" + dsetAvail.Tables[0].Rows[RowCount]["ENDTIME"].ToString() + "-" + dsetAvail.Tables[0].Rows[RowCount]["EVENTNAME"].ToString();
                            }
                        }
                    }

                    if (AppointmentDetails != "")
                    {
                        AppointmentDetails = AppointmentDetails.Substring(1, AppointmentDetails.Length - 1);
                        AvailabilityList.Append("<td width='2%' class='scheduleTimeBusy'>");
                        AvailabilityList.Append("<a href='#' title='" + AppointmentDetails + "'><img src='../images/spacer.gif' width='13' height='12' vspace='0' name='meet' border='0' alt='" + AppointmentDetails + "'></a>");
                        AvailabilityList.Append("</td>");
                    }
                    else
                    {
                        AvailabilityList.Append("<td width='2%' class='trBgcolorFontBlue'>");
                        AvailabilityList.Append("</td>");
                    }
                }
                AvailabilityList.Append("</tr>");
            }
            catch (Exception ExGetmeeting)
            {
                AccLogHandler.LogException(strTrialName, ExGetmeeting);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }

        private string GetUserTimeZone(string UserId)
        {
            string strSelectQuery = string.Empty;
            DBHelper objDBHelper = null;
            string strTimeZone = string.Empty;
            string strUserTimeZone = String.Empty;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSelectQuery = "SELECT TIMEZONE FROM CTUSER WHERE LOGINID = '" + UserId + "'";
                strTimeZone = Convert.ToString(objDBHelper.ExecuteScalar(strSelectQuery));
                #region "Switch Block"
                switch (strTimeZone)
                {
                    case "MIT":
                        {
                            strUserTimeZone = "Samoa Standard Time";
                            break;
                        }

                    case "HST":
                        {
                            strUserTimeZone = "Hawaiian Standard Time";
                            break;
                        }
                    case "AST":
                        {
                            strUserTimeZone = "Alaskan Standard Time";
                            break;
                        }
                    case "PST":
                        {
                            strUserTimeZone = "Pacific Standard Time";
                            break;
                        }
                    case "MST":
                        {
                            strUserTimeZone = "Mountain Standard Time";
                            break;
                        }
                    case "PNT":
                        {
                            strUserTimeZone = "US Mountain Standard Time";
                            break;
                        }
                    case "CST":
                        {
                            strUserTimeZone = "Central Standard Time";
                            break;
                        }
                    case "IET1":
                        {
                            strUserTimeZone = "SA Pacific Standard Time";
                            break;
                        }
                    case "IET2":
                        {
                            strUserTimeZone = "US Eastern Standard Time";
                            break;
                        }
                    case "EST":
                        {
                            strUserTimeZone = "Eastern Standard Time";
                            break;
                        }
                    case "PRT":
                        {
                            strUserTimeZone = "SA Western Standard Time";
                            break;
                        }
                    case "CNT":
                        {
                            strUserTimeZone = "Newfoundland Standard Time";
                            break;
                        }
                    case "AGT":
                        {
                            strUserTimeZone = "SA Eastern Standard Time";
                            break;
                        }
                    case "GMT":
                        {
                            strUserTimeZone = "GMT Standard Time";
                            break;
                        }
                    case "GMT1":
                        {
                            strUserTimeZone = "Greenwich Standard Time";
                            break;
                        }
                    case "ECT1":
                        {
                            strUserTimeZone = "W. Europe Standard Time";
                            break;
                        }
                    case "ECT2":
                        {
                            strUserTimeZone = "Romance Standard Time";
                            break;
                        }
                    case "ECT3":
                        {
                            strUserTimeZone = "Central Europe Standard Time";
                            break;
                        }
                    case "ECT4":
                        {
                            strUserTimeZone = "Central European Standard Time";
                            break;
                        }
                    case "EET1":
                        {
                            strUserTimeZone = "FLE Standard Time";
                            break;
                        }
                    case "EET2":
                        {
                            strUserTimeZone = "GTB Standard Time";
                            break;
                        }
                    case "EAT1":
                        {
                            strUserTimeZone = "Arab Standard Time";
                            break;
                        }
                    case "EAT2":
                        {
                            strUserTimeZone = "E. Africa Standard Time";
                            break;
                        }
                    case "NET1":
                        {
                            strUserTimeZone = "Arabian Standard Time";
                            break;
                        }
                    case "NET2":
                        {
                            strUserTimeZone = "Caucasus Standard Time";
                            break;
                        }
                    case "PLT":
                        {
                            strUserTimeZone = "West Asia Standard Time";
                            break;
                        }
                    case "IST":
                        {
                            strUserTimeZone = "India Standard Time";
                            break;
                        }
                    case "BST1":
                        {
                            strUserTimeZone = "Sri Lanka Standard Time";
                            break;
                        }
                    case "BST2":
                        {
                            strUserTimeZone = "Central Asia Standard Time";
                            break;
                        }
                    case "VST":
                        {
                            strUserTimeZone = "SE Asia Standard Time";
                            break;
                        }
                    case "CTT1":
                        {
                            strUserTimeZone = "W. Australia Standard Time";
                            break;
                        }
                    case "CTT2":
                        {
                            strUserTimeZone = "Taipei Standard Time";
                            break;
                        }
                    case "CTT3":
                        {
                            strUserTimeZone = "Malay Peninsula Standard Time";
                            break;
                        }
                    case "CTT4":
                        {
                            strUserTimeZone = "China Standard Time";
                            break;
                        }
                    case "JST1":
                        {
                            strUserTimeZone = "Tokyo Standard Time";
                            break;
                        }
                    case "JST2":
                        {
                            strUserTimeZone = "Korea Standard Time";
                            break;
                        }
                    case "ACT":
                        {
                            strUserTimeZone = "Cen. Australia Standard Time";
                            break;
                        }
                    case "AET":
                        {
                            strUserTimeZone = "AUS Eastern Standard Time";
                            break;
                        }
                    case "SST":
                        {
                            strUserTimeZone = "Central Pacific Standard Time";
                            break;
                        }
                    case "NST":
                        {
                            strUserTimeZone = "New Zealand Standard Time";
                            break;
                        }
                }
                #endregion "Switch Block"
                return strUserTimeZone;
            }
            catch (Exception ExGetUserTimeZone)
            {
                AccLogHandler.LogException(strTrialName, ExGetUserTimeZone);
                return "";
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }

        private void ShowAvailability()
        {
            int i = 0;
            bool LoggedInUserExist = false;
            string[] addr = addrlist.Split(',');
            string[] usertzdiff;
            string strUserTime = string.Empty;
            string strUserTimeZone = string.Empty;
            for (i = 0; i < addr.Length; i++)
            {
                if (addr[i].ToString() == strLoginID)
                    LoggedInUserExist = true;
                strUserTimeZone = GetUserTimeZone(addr[i].ToString());
                strUserTime = CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strUserTimeZone);
                if (strUserTime != "")
                {
                    usertzdiff = strUserTime.Split('|');
                    getMeeting(addr[i].ToString(), usertzdiff[1].ToString());
                }
            }
            if (LoggedInUserExist == false)
                getMeeting(strLoginID, dblTimeDiff.ToString());
            lblAvailDetail.Text = AvailabilityList.ToString();
        }

        protected void cmdShow_Click(object sender, EventArgs e)
        {
            try
            {
                string TempDate = ddlAvailMon.SelectedValue + "/" + ddlAvailDay.SelectedValue + "/" + ddlAvailYear.SelectedValue;
                hinhDate.Value = TempDate;
                date = hinhDate.Value.Trim();
                ShowAvailability();
            }
            catch (Exception ExcmdShow)
            {
                AccLogHandler.LogException(strTrialName, ExcmdShow);
            }
        }

        protected void imbPrev_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DateTime CurDate = Convert.ToDateTime(hinhDate.Value.Trim());
                date = String.Format("{0:MM/dd/yyyy}", CurDate.AddDays(-1));
                string[] SplitDate = date.Split('/');
                ddlAvailMon.SelectedValue = SplitDate[0].ToString();
                ddlAvailDay.SelectedValue = SplitDate[1].ToString();
                ddlAvailYear.SelectedValue = SplitDate[2].ToString();
                hinhDate.Value = date;
                SetDateinDropDown();
                ShowAvailability();
            }
            catch (Exception EximbPrev)
            {
                AccLogHandler.LogException(strTrialName, EximbPrev);
            }

        }

        protected void imbNext_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                DateTime CurDate = Convert.ToDateTime(hinhDate.Value.Trim());
                date = String.Format("{0:MM/dd/yyyy}", CurDate.AddDays(1));
                string[] SplitDate = date.Split('/');
                ddlAvailMon.SelectedValue = SplitDate[0].ToString();
                ddlAvailDay.SelectedValue = SplitDate[1].ToString();
                ddlAvailYear.SelectedValue = SplitDate[2].ToString();
                hinhDate.Value = date;
                SetDateinDropDown();
                ShowAvailability();
            }
            catch (Exception EximbNext)
            {
                AccLogHandler.LogException(strTrialName, EximbNext);
            }
        }

    }
}