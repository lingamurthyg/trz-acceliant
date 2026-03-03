/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : CalendarYear.aspx.cs
Type : User Interface 
Description : This class is used to list Calendar Year wise
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Jan-2013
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
using System.Drawing;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Calendar
{
    public partial class CalendarYear : System.Web.UI.Page
    {
        string strAppointmentPermission = string.Empty;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        double dblTimeDiff = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int ny;
        string strYearValue;
        static DateTime dtYear;

        int month;
        int year;
        string stryear = "";
        string strmonth = "";
        string[][] Appointments;
        string eventdate = "";
        string strtime = "";
        int duration = 0;
        float durationf = 0;
        string streventname = "";
        int a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0, h = 0, i = 0, j = 0, k = 0, l = 0, m = 0, n = 0, o = 0, p = 0, q = 0, r = 0, s = 0, t = 0, u = 0, v = 0, w = 0, x = 0, y = 0, z = 0, a1 = 0, b1 = 0, c1 = 0, d1 = 0, e1 = 0;
        string tzdiff = string.Empty;
        string strDate = string.Empty;
        string strCurrentDate = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Convert.ToString(ViewState["strAppointmentPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strAppointmentPermission = ViewState["strAppointmentPermission"].ToString();
                }
                Appointments = new String[13][];
                lblDate.Text = DateTime.Today.Year.ToString();
                strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);
                dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                tzdiff = dblTimeDiff.ToString();

                if (Request.QueryString["date"] != null)
                {
                    strCurrentDate = Request.QueryString["date"].ToString();
                    strDate = strCurrentDate;
                }
                if (!(Page.IsPostBack))
                {
                    dtYear = DateTime.Today;
                }
                strYearValue = lblDate.Text;
                showYear(strYearValue);
              
                Localization();
                if (strAppointmentPermission == "1")
                    cmdCreateAppointment.Visible = true;
                else
                    cmdCreateAppointment.Visible = false;
            }
            catch (Exception ExCalendarYearPage_Load)
            {
                AccLogHandler.LogException(strTrialName, ExCalendarYearPage_Load);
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
            int intRoleId = 0;
            Role objRole = null;
            try
            {
                objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                strAppointmentPermission = objRole.GetPrivilege(strTrialName, intRoleId, 1400);
                ViewState["strAppointmentPermission"] = strAppointmentPermission;
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (objRole != null)
                    objRole = null;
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
            string lblCalendarToolTip = string.Empty;
            string lblSelectWeek = string.Empty;
            string lblWeekView = string.Empty;
            try
            {
                objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CALENDARYEARPAGETITLE", ref lstrResourceDesc);
                lblYourCalendar.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_YOURCALENDAR", ref lstrResourceDesc);
                cmdCreateAppointment.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENT", ref lstrResourceDesc);
                cmdCreateAppointment.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENT", ref lstrResourceDesc);
                lblHighlightedDay.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_HIGHLIGHTEDDAYSFORAPPOINTSMENT", ref lstrResourceDesc);
                lblSelectWeek = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SELECTWEEK", ref lstrResourceDesc);
                lblWeekView = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_WEEKVIEW", ref lstrResourceDesc);
                calJan.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calFeb.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calMar.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calApr.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calMay.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calJun.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calJul.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calAug.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calSep.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calOct.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calNov.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                calDec.SelectWeekText = "<span title='" + lblSelectWeek + "'> " + lblWeekView + "</span>"; ;
                lblCalendarToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CALENDARTITLE", ref lstrResourceDesc); 
                calJan.ToolTip = lblCalendarToolTip;
                calFeb.ToolTip = lblCalendarToolTip;
                calMar.ToolTip = lblCalendarToolTip;
                calApr.ToolTip = lblCalendarToolTip;
                calMay.ToolTip = lblCalendarToolTip;
                calJun.ToolTip = lblCalendarToolTip;
                calJul.ToolTip = lblCalendarToolTip;
                calAug.ToolTip = lblCalendarToolTip;
                calSep.ToolTip = lblCalendarToolTip;
                calOct.ToolTip = lblCalendarToolTip;
                calNov.ToolTip = lblCalendarToolTip;
                calDec.ToolTip = lblCalendarToolTip;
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

        private void NavigatetoDayEvent(string selectedDate, int Count)
        {
            string lstrPath = string.Empty;
            if (Count == 1)
            {
                lstrPath = "DayEvents.aspx?PageSelected=Calendar&CalMenuItem=Day&date=" + selectedDate;
                Response.Redirect(lstrPath);
            }
            else
            {
                lstrPath = "WeeklyEvents.aspx?PageSelected=Calendar&CalMenuItem=Week&CURRENTDATE=" + selectedDate;
                Response.Redirect(lstrPath);
            }
        }

        private DateTime GetFirstDayOfMonth(int iMonth)
        {
            // set return value to the last day of the month 
            // for any date passed in to the method 
            // create a datetime variable set to the passed in date 
            DateTime dtFrom = new DateTime(DateTime.Now.Year, iMonth, 1);
            // remove all of the days in the month 
            // except the first day and set the 
            // variable to hold that date 
            dtFrom = dtFrom.AddDays(-(dtFrom.Day - 1));
            // return the first day of the month 
            return dtFrom;
        }

        private DateTime GetLastDayOfMonth(int iMonth)
        {
            // set return value to the last day of the month 
            // for any date passed in to the method 
            // create a datetime variable set to the passed in date 
            DateTime dtTo = new DateTime(DateTime.Now.Year, iMonth, 1);
            // overshoot the date by a month 
            dtTo = dtTo.AddMonths(1);
            // remove all of the days in the next month 
            // to get bumped down to the last day of the 
            // previous month 
            dtTo = dtTo.AddDays(-(dtTo.Day));
            // return the last day of the month 
            return dtTo;
        }

        #region"Show Calendar values"
        private void showcalmonth()
        {
            int n1;
            string finalappointment = "";
            string repeatFrequency = string.Empty;
            string repeatFrequencyTimeUnits = string.Empty;
            int StatusRepeat = 1;
            DateTime StartEventDate;
            string lstrSqlQuery = string.Empty;
            string ftzdiff = tzdiff;
            //			Appointments = new string[32];
            //			txtmonth.Value = month.ToString();
            //			txtyear.Value = year.ToString();	
            DBHelper objDBHelper = null;
            IDbConnection dconMail = null;
            IDataReader drdrDetails = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconMail = objDBHelper.GetConnObject();
                for (n1 = 0; n1 < 12; n1++)
                {
                    DateTime start = new DateTime(year, n1 + 1, 1);
                    DateTime end = start.AddMonths(1).AddDays(-1);
                    string FirstDayofMonth = start.ToShortDateString();
                    string LastDayofMonth = end.ToShortDateString();
                    //string FirstDayofMonth = GetFirstDayOfMonth(n1+1).ToShortDateString();
                    //string LastDayofMonth = GetLastDayOfMonth(n1+1).ToShortDateString();
                    string[] datePartsFrom = FirstDayofMonth.Split('/');
                    string[] datePartsTo = LastDayofMonth.Split('/');
                    int StartDay = Convert.ToInt32(datePartsFrom[1]);
                    int LastDay = Convert.ToInt32(datePartsTo[1]);
                    int i = 0;

                    Appointments[n1 + 1] = new String[32];
                    //n1 = month;
                    //month=n1;
                    month = n1 + 1;
                    //month=n1; ctadmin
                    if (month <= 9)
                        strmonth = "0" + month.ToString();
                    else
                        strmonth = month.ToString();
                    stryear = year.ToString();
                    try
                    {

                        for (i = StartDay; i <= LastDay; i++)
                        {
                            if (i <= 9)
                                strDate = strmonth + "/0" + i.ToString() + "/" + stryear;
                            else
                                strDate = strmonth + "/" + i.ToString() + "/" + stryear;

                            //string strQuery = "SELECT to_char(STARTEVENTDATE+(" + ftzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'dd'),EVENTID, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + ftzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE WHERE  loginid='" + LoginId + "' AND ISDELETED='0' AND TO_CHAR(STARTEVENTDATE,'mm')= '" + strmonth + "' AND TO_CHAR(STARTEVENTDATE,'yyyy')='" + stryear + "'";
                            if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                lstrSqlQuery = "SELECT to_char(STARTEVENTDATE+(" + ftzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'dd'),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + ftzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                                lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='" + strLoginID + "' AND ";
                                lstrSqlQuery += "(((((REPEATUNTILDATE+" + ftzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0 OR ";
                                lstrSqlQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+" + ftzdiff + "/24)-TO_DATE('" + strDate + "','MM/DD/YYYY'))>=0) AND ";
                                lstrSqlQuery += "(TO_DATE('" + strDate + "','MM/DD/YYYY')-(STARTEVENTDATE+" + ftzdiff + "/24))>=0 ) OR ";
                                lstrSqlQuery += "(TO_CHAR((STARTEVENTDATE+" + ftzdiff + "/24),'MM/DD/YYYY')='" + strDate + "' )) ";
                                lstrSqlQuery += "ORDER BY (STARTEVENTDATE+" + ftzdiff + "/24)";
                            }
                            else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            {
                                lstrSqlQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,DATEPART(dd,STARTEVENTDATE),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                                lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='" + strLoginID + "' ";
                                lstrSqlQuery += "AND ";
                                lstrSqlQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(" + ftzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                                lstrSqlQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + strDate + "',110),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                                lstrSqlQuery += "DATEDIFF(dd,DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + strDate + "',110))>=0) OR ";
                                lstrSqlQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                                lstrSqlQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE),101)='" + strDate + "')) ";
                                lstrSqlQuery += "ORDER BY (DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE))";
                            }
                            try
                            {
                                drdrDetails = objDBHelper.ExecuteDataReader(lstrSqlQuery, dconMail);
                                Acceliant.Calendar.RepeatFrequency RepeatFreq = new Acceliant.Calendar.RepeatFrequency();
                                a = 0;
                                while (drdrDetails.Read())
                                {
                                    eventdate = Convert.ToString(drdrDetails[3]);
                                    strtime = Convert.ToString(drdrDetails[0]);
                                    duration = Convert.ToInt32(drdrDetails[1]);
                                    durationf = duration;
                                    streventname = Convert.ToString(drdrDetails[2]);
                                    repeatFrequency = Convert.ToString(drdrDetails["REPEATFREQUENCY"]);
                                    repeatFrequencyTimeUnits = Convert.ToString(drdrDetails["REPEATFREQUENCYTIMEUNITS"]);
                                    StartEventDate = Convert.ToDateTime(drdrDetails["STARTEVENTDATE"]);
                                    StatusRepeat = RepeatFreq.getRepeatFrequencyTimeUnitsBP(repeatFrequency, repeatFrequencyTimeUnits, Convert.ToDateTime(strmonth + "/" + eventdate + "/" + stryear), StartEventDate);
                                    if (repeatFrequency == "" || StatusRepeat == 0)
                                    {
                                        if (a == 0)
                                        {
                                            a = 1;
                                            finalappointment = DateFormat(strtime);
                                            Appointments[n1 + 1][i] = finalappointment;
                                        }
                                        else
                                        {
                                            finalappointment = DateFormat(strtime);
                                            Appointments[n1 + 1][i] += "\n" + "," + finalappointment;
                                        }
                                    }
                                }
                                drdrDetails.Close();
                            }
                            catch//WhileLoop
                            {
                            }
                        }  // End of For i loop
                        //lblTitle.Text = Calendar1.VisibleDate.ToLongDateString(); 
                    }
                    catch //ForLoop
                    {
                    }
                    finally
                    {

                    }
                }//end of for loop for 12 months
            }
            catch (Exception Exshowcalmonth)
            {
                AccLogHandler.LogException(strTrialName, Exshowcalmonth);
            }
            finally
            {
                if (dconMail!=null)
                    dconMail.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        private string DateFormat(string strtime)
        {
            int addtime = 0;
            int addmins = 0;
            float addtimef = 0;
            string addtimefs = "";

            string meetdetails = "";
            switch (strtime)
            {
                case "00:00":
                    {
                        addtime = duration / 60;
                        addmins = duration % 60;
                        if (addmins != 30)//If mod of duration has no remainder mins
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "12:00AM to " + addtime.ToString() + ":00 PM";
                            }
                            else
                            {
                                meetdetails = "12:00AM to " + addtime.ToString() + ":00 AM";
                            }
                        }
                        else//If mod of duration has remainder mins
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "12:00AM to " + addtime.ToString() + ":30 PM";
                            }
                            else
                            {
                                meetdetails = "12:00AM to " + addtime.ToString() + ":30 AM";
                            }
                        }
                        break;
                    }
                case "00:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 0.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "00:30AM to " + addtimefs + ":30 PM";
                            }
                            else
                            {
                                meetdetails = "00:30AM to " + addtimefs + ":30 AM";
                            }
                        }
                        else
                        {
                            if (addtime > 12)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "00:30AM to " + addtimefs + ":00 PM";
                            }
                            else
                            {
                                meetdetails = "00:30AM to " + addtimefs + ":00 AM";
                            }
                        }
                        break;
                    }
                case "01:00":
                    {
                        addtime = duration / 60;
                        addtime += 1;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime > 12)
                            {
                                addtime -= 12;
                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM";
                            }
                            else
                            {
                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 AM";
                            }
                        }
                        else
                        {
                            if (addtime > 12)
                            {
                                addtime -= 12;
                                meetdetails = "1:00AM to " + addtime.ToString() + ":30 PM";
                            }
                            else
                            {
                                meetdetails = "1:00AM to " + addtime.ToString() + ":30 AM";
                            }
                        }
                        break;
                    }
                case "01:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 1.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "00:30AM to " + addtimefs + ":30 PM";
                            }
                            else
                            {
                                meetdetails = "01:30AM to " + addtimefs + ":30 AM";
                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "00:30AM to " + addtimefs + ":00 PM";
                            }
                            else
                            {
                                meetdetails = "01:30AM to " + addtimefs + ":00 AM";
                            }
                        }
                        break;
                    }
                case "02:00":
                    {
                        addtime = duration / 60;
                        addtime += 2;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "2:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "2:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "2:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "2:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "02:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 2.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "02:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "02:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "02:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "02:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "03:00":
                    {
                        addtime = duration / 60;
                        addtime += 3;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "3:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "3:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "3:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "3:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "03:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 3.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "03:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "03:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "03:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "03:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "04:00":
                    {
                        addtime = duration / 60;
                        addtime += 4;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "4:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "4:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "4:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "4:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "04:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 4.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "04:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "04:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "04:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "04:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "05:00":
                    {
                        addtime = duration / 60;
                        addtime += 5;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "5:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "5:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "5:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "5:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }

                        break;
                    }
                case "05:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 5.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "05:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "05:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "05:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "05:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "06:00":
                    {
                        addtime = duration / 60;
                        addtime += 6;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "6:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "6:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "6:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "6:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "06:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 6.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "06:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "06:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "06:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "06:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "07:00":
                    {
                        addtime = duration / 60;
                        addtime += 7;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "7:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "7:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "7:00AM to " + addtime.ToString() + ":30 PM";
                            }
                            else
                            {
                                meetdetails = "7:00AM to " + addtime.ToString() + ":30 AM";
                            }
                        }
                        break;
                    }
                case "07:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 7.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "07:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "07:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "07:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "07:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "08:00":
                    {
                        addtime = duration / 60;
                        addtime += 8;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "8:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "8:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "8:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "8:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "08:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 8.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "08:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "08:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "08:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "08:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "09:00":
                    {
                        addtime = duration / 60;
                        addtime += 9;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "9:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "9:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "9:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "9:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "09:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 9.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "09:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "09:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "09:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "09:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "10:00":
                    {
                        addtime = duration / 60;
                        addtime += 10;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "10:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "10:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "10:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "10:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "10:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 10.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "10:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "10:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "10:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "10:30AM to " + addtimefs + ":00 AM";

                            }
                        }
                        break;
                    }
                case "11:00":
                    {
                        addtime = duration / 60;
                        addtime += 11;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "11:00AM to " + addtime.ToString() + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "11:00AM to " + addtime.ToString() + ":00 AM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "11:00AM to " + addtime.ToString() + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "11:00AM to " + addtime.ToString() + ":30 AM";

                            }
                        }
                        break;
                    }
                case "11:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 11.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "11:30AM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "11:30AM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "11:30AM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "11:30AM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "12:00":
                    {
                        addtime = duration / 60;
                        //addtime += 12;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "12:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "12:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "12:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "12:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "12:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 0.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "12:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "12:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "12:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "12:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "13:00":
                    {
                        addtime = duration / 60;
                        addtime += 1;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "1:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "1:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "1:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "1:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "13:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 1.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "01:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "01:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "01:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "01:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "14:00":
                    {
                        addtime = duration / 60;
                        addtime += 2;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "2:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "2:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "2:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "2:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "14:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 2.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "02:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "02:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "02:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "02:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "15:00":
                    {
                        addtime = duration / 60;
                        addtime += 3;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "3:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "3:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "3:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "3:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "15:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 3.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "03:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "3:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "03:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "3:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "16:00":
                    {
                        addtime = duration / 60;
                        addtime += 4;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "4:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "4:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "4:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "4:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "16:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 4.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "04:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "4:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "04:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "4:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "17:00":
                    {
                        addtime = duration / 60;
                        addtime += 5;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "5:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "5:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "5:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "5:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "17:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 5.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "05:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "5:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "05:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "05:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "18:00":
                    {
                        addtime = duration / 60;
                        addtime += 6;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "6:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "6:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "6:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "6:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "18:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 6.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "06:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "06:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "06:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "06:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "19:00":
                    {
                        addtime = duration / 60;
                        addtime += 7;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "7:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "7:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "7:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "7:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "19:30":
                    {

                        addtimef = durationf / 60;
                        addtimef += 7.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "07:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "07:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "07:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "07:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "20:00":
                    {
                        addtime = duration / 60;
                        addtime += 8;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "8:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "8:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "8:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "8:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "20:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 8.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "08:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "08:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "08:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "08:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "21:00":
                    {
                        addtime = duration / 60;
                        addtime += 9;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "9:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "9:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "9:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "9:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "21:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 9.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "09:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "09:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "09:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "09:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "22:00":
                    {
                        addtime = duration / 60;
                        addtime += 10;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "10:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "10:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "10:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "10:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "22:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 10.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "10:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "10:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "10:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "10:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
                case "23:00":
                    {
                        addtime = duration / 60;
                        addtime += 11;
                        addmins = duration % 60;
                        if (addmins != 30)
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "11:00PM to " + addtime.ToString() + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "11:00PM to " + addtime.ToString() + ":00 PM";

                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime -= 12;
                                meetdetails = "11:00PM to " + addtime.ToString() + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "11:00PM to " + addtime.ToString() + ":30 PM";

                            }
                        }
                        break;
                    }
                case "23:30":
                    {
                        addtimef = durationf / 60;
                        addtimef += 11.5f;
                        addtimefs = addtimef.ToString().Replace(".5", "");
                        addmins = duration % 60;
                        if (addmins != 30.0)
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "11:30PM to " + addtimefs + ":30 AM";

                            }
                            else
                            {
                                meetdetails = "11:30PM to " + addtimefs + ":30 PM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                meetdetails = "11:30PM to " + addtimefs + ":00 AM";

                            }
                            else
                            {
                                meetdetails = "11:30PM to " + addtimefs + ":00 PM";

                            }
                        }
                        break;
                    }
            }
            return meetdetails;
        }
        #endregion"Show Calendar values"

        private void showYear(string strYearValue)
        {
            string yearValue = strYearValue;
            ny = Convert.ToInt32(yearValue);
            year = ny;
            showcalmonth();
            calJan.VisibleDate = new DateTime(ny, 1, 1);
            calFeb.VisibleDate = new DateTime(ny, 2, 1);
            calMar.VisibleDate = new DateTime(ny, 3, 1);
            calApr.VisibleDate = new DateTime(ny, 4, 1);
            calMay.VisibleDate = new DateTime(ny, 5, 1);
            calJun.VisibleDate = new DateTime(ny, 6, 1);
            calJul.VisibleDate = new DateTime(ny, 7, 1);
            calAug.VisibleDate = new DateTime(ny, 8, 1);
            calSep.VisibleDate = new DateTime(ny, 9, 1);
            calOct.VisibleDate = new DateTime(ny, 10, 1);
            calNov.VisibleDate = new DateTime(ny, 11, 1);
            calDec.VisibleDate = new DateTime(ny, 12, 1);
        }

        protected void calJan_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calJan.SelectedDate.ToShortDateString(), calJan.SelectedDates.Count);
        }

        protected void calJan_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[1][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalJanDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalJanDayRender);
                }
            }
        }

        protected void calFeb_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calFeb.SelectedDate.ToShortDateString(), calFeb.SelectedDates.Count);
        }

        protected void calFeb_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[2][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalFebDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalFebDayRender);
                }
            }
        }

        protected void calMar_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calMar.SelectedDate.ToShortDateString(), calMar.SelectedDates.Count);
        }

        protected void calMar_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[3][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalMarDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalMarDayRender);
                }
            }
        }

        protected void calApr_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calApr.SelectedDate.ToShortDateString(), calApr.SelectedDates.Count);
        }

        protected void calApr_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[4][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalAprDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalAprDayRender);
                }
            }
        }

        protected void calMay_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calMay.SelectedDate.ToShortDateString(), calMay.SelectedDates.Count);
        }

        protected void calMay_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[5][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalMayDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalMayDayRender);
                }
            }
        }

        protected void calDec_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calDec.SelectedDate.ToShortDateString(), calDec.SelectedDates.Count);
        }

        protected void calDec_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[12][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalDecDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalDecDayRender);
                }
            }
        }

        protected void calJun_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calJun.SelectedDate.ToShortDateString(), calJun.SelectedDates.Count);
        }

        protected void calJun_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[6][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalJunDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalJunDayRender);
                }
            }
        }

        protected void calJul_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calJul.SelectedDate.ToShortDateString(), calJul.SelectedDates.Count);
        }

        protected void calJul_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[7][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalJulDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalJulDayRender);
                }
            }
        }

        protected void calAug_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calAug.SelectedDate.ToShortDateString(), calAug.SelectedDates.Count);
        }

        protected void calAug_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[8][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalAugDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalAugDayRender);
                }
            }
        }

        protected void calSep_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calSep.SelectedDate.ToShortDateString(), calSep.SelectedDates.Count);
        }

        protected void calSep_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[9][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalSepDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalSepDayRender);
                }
            }
        }

        protected void calOct_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calOct.SelectedDate.ToShortDateString(), calOct.SelectedDates.Count);
        }

        protected void calOct_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[10][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalOctDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalOctDayRender);
                }
            }
        }

        protected void calNov_SelectionChanged(object sender, System.EventArgs e)
        {
            NavigatetoDayEvent(calNov.SelectedDate.ToShortDateString(), calNov.SelectedDates.Count);
        }

        protected void calNov_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            Label myLabel = new Label();
            if (d.IsOtherMonth)
            {
                c.Controls.Clear();
            }
            else
            {
                try
                {
                    string Hol = Appointments[11][d.Date.Day];
                    if (Hol != null)
                    {
                        c.BackColor = Color.Pink;
                    }
                }
                catch (Exception ExcalNovDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalNovDayRender);
                }
            }
        }

        protected void imbPrev_Click(object sender, ImageClickEventArgs e)
        {
            lblDate.Text = dtYear.AddYears(-1).Year.ToString();

            DateTime dtPrevYear = new DateTime();
            dtPrevYear = dtYear.AddYears(-1);

            string strYearValue = lblDate.Text;
            showYear(strYearValue);

            dtYear = dtPrevYear;
        }

        protected void imbNext_Click(object sender, ImageClickEventArgs e)
        {
            lblDate.Text = dtYear.AddYears(1).Year.ToString();

            DateTime dtNextYear = new DateTime();
            dtNextYear = dtYear.AddYears(1);
            string strYearValue = lblDate.Text;
            showYear(strYearValue);
            dtYear = dtNextYear;
        }

        protected void cmdCreateAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("NewMeeting.aspx?PageSelected=Calendar&Mode=N");
        }

    }
}