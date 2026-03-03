/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : CalendarMonth.aspx.cs
Type : User Interface 
Description : This class is used to list Calendar Month wise
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Jan-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
 * 
 * calSelect_DayRender code blocked by Gowrishankar need to be opened after subject development
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Calendar
{
    public partial class CalendarMonth : System.Web.UI.Page
    {
        string strCreateAppointmentPermission = string.Empty;
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strDeleteAppointment = string.Empty;
        int month;
        int year;
        string stryear = "";
        string strmonth = "";
        string[][] Appointments;
        string eventdate = "";
        string strtime = "";
        int duration = 0;
        float durationf = 0;
        string strEventName = "";
        string strEvntId = string.Empty;
        string strMeetPrivacyType = string.Empty;
        int a = 0, b = 0, c = 0, d = 0, e = 0, f = 0, g = 0, h = 0, i = 0, j = 0, k = 0, l = 0, m = 0, n = 0, o = 0, p = 0, q = 0, r = 0, s = 0, t = 0, u = 0, v = 0, w = 0, x = 0, y = 0, z = 0, a1 = 0, b1 = 0, c1 = 0, d1 = 0, e1 = 0;
        int intMonthLoop;
        string tzdiff = string.Empty;
        public string strSubjectId = string.Empty;
        public string strCRFObjectId = string.Empty;
        public string strSiteId = string.Empty;


        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strTimeZone = Session["USERTIMEZONE"].ToString();
            tzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            if (Convert.ToString(ViewState["strCreateAppointmentPermission"]) == string.Empty)
                GetPermissions();
            else
            {
                strCreateAppointmentPermission = ViewState["strCreateAppointmentPermission"].ToString();
            }
            Localization();
            Appointments = new String[13][];
            for (int n1 = 0; n1 < 12; n1++)
                Appointments[n1 + 1] = new String[32];
            if (hinhEventId.Value.Trim() != "")
            {
                DeleteMeetingStatus(hinhEventId.Value.Trim());
                hinhEventId.Value = "";
            }

            year = calSelect.TodaysDate.Year;
            month = calSelect.TodaysDate.Month;
            showcalmonth();
            
            if (strCreateAppointmentPermission == "1")
                cmdCreateAppointment.Visible = true;
            else
                cmdCreateAppointment.Visible = false;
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
            DataTable ldtblRole = null;
            int intRoleId = 0;
            Role objRole = new Role();
            try
            {
                ldtblRole = new DataTable();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                ldtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "1400");
                if (ldtblRole.Rows.Count > 0)
                {
                    strCreateAppointmentPermission = ldtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["strCreateAppointmentPermission"] = strCreateAppointmentPermission;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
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
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CALENDARMONTHPAGETITLE", ref lstrResourceDesc);
                strDeleteAppointment = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_DELETESELECTEDAPPOINTMENT", ref lstrResourceDesc);
                lblMonthlyView.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MONTHLYVIEW", ref lstrResourceDesc);
                cmdCreateAppointment.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENT", ref lstrResourceDesc);
                lblOverlappedMeeting.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_OVERLAPPEDMEETINGSINRED", ref lstrResourceDesc);
                calSelect.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CALENDARTITLE", ref lstrResourceDesc);
                calSelect.NextMonthText = "<span title='" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_GOTONEXTMONTH", ref lstrResourceDesc) + "'>>></span>";
                calSelect.PrevMonthText = "<span title='" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_GOTOPREVMONTH", ref lstrResourceDesc) + "'><<</span>";
                calSelect.SelectWeekText = "<span title='" + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SELECTWEEK", ref lstrResourceDesc) + "'> " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_WEEKVIEW", ref lstrResourceDesc) + "</span>"; //Calendar1.SelectWeekText;
            }
            catch (Exception Exlocalization)
            {
                AccLogHandler.LogException(strTrialName, Exlocalization);
            }
            finally
            {
                objGlobalization = null;
            }
        }

        protected void cmdCreateAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("NewMeeting.aspx?PageSelected=Calendar&Mode=N");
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

        private string GetMonth(string strmonth)
        {
            string monthtext = string.Empty;
            switch (strmonth)
            {
                case "01":
                    {
                        monthtext = "January";
                        break;
                    }
                case "02":
                    {
                        monthtext = "February";
                        break;
                    }
                case "03":
                    {
                        monthtext = "March";
                        break;
                    }
                case "04":
                    {
                        monthtext = "April";
                        break;
                    }
                case "05":
                    {
                        monthtext = "May";
                        break;
                    }
                case "06":
                    {
                        monthtext = "June";
                        break;
                    }
                case "07":
                    {
                        monthtext = "July";
                        break;
                    }
                case "08":
                    {
                        monthtext = "August";
                        break;
                    }
                case "09":
                    {
                        monthtext = "September";
                        break;
                    }
                case "10":
                    {
                        monthtext = "October";
                        break;
                    }
                case "11":
                    {
                        monthtext = "November";
                        break;
                    }
                case "12":
                    {
                        monthtext = "December";
                        break;
                    }
            }
            return monthtext;
        }

        private int SetPMValue(int addtime)
        {
            if (addtime > 12)
                addtime -= 12;
            return addtime;
        }

        private string SetHalfAnHourPMValue(string addtimefs)
        {
            if (addtimefs.Trim() == "0")
                addtimefs = "12";
            return addtimefs.Trim();
        }

        private void showcalmonth()
        {
            int n1;
            string finalappointment = "";
            string date = string.Empty;
            string repeatFrequency = string.Empty;
            string repeatFrequencyTimeUnits = string.Empty;
            int StatusRepeat = 1;
            DateTime StartEventDate;

            //			Appointments = new string[32];
            //			txtmonth.Value = month.ToString();
            //			txtyear.Value = year.ToString();	



            //for (n1 = 0; n1 < 12; n1++)
            //    Appointments[n1 + 1] = new String[32];
            n1 = month;
            if (month <= 9)
                strmonth = "0" + month.ToString();
            else
                strmonth = month.ToString();
            stryear = year.ToString();
            DateTime start = new DateTime(year, month, 1);
            DateTime end = start.AddMonths(1).AddDays(-1);
            string FirstDayofMonth = start.ToShortDateString();
            string LastDayofMonth = end.ToShortDateString();
            //string FirstDayofMonth = GetFirstDayOfMonth(Convert.ToInt32(strmonth)).ToShortDateString();
            //string LastDayofMonth = GetLastDayOfMonth(Convert.ToInt32(strmonth)).ToShortDateString();
            string[] datePartsFrom = FirstDayofMonth.Split('/');
            string[] datePartsTo = LastDayofMonth.Split('/');
            int StartDay = Convert.ToInt32(datePartsFrom[1]);
            int LastDay = Convert.ToInt32(datePartsTo[1]);
            int i = 0;
            string RepFreq = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconCalendar = null;
            IDataReader drdrDetails = null;
            string lstrSqlQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconCalendar = objDBHelper.GetConnObject();
                lblMonthlyView.Text = GetMonth(strmonth) + ", " + stryear;

                string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
                for (i = StartDay; i <= LastDay; i++)
                {
                    if (i <= 9)
                        date = strmonth + "/0" + i.ToString() + "/" + stryear;
                    else
                        date = strmonth + "/" + i.ToString() + "/" + stryear;

                    //objCommand.CommandText = "SELECT to_char(STARTEVENTDATE+(" + ftzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'dd'),EVENTID, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + ftzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE WHERE  loginid='" + LoginId + "' AND ISDELETED='0' AND TO_CHAR(STARTEVENTDATE,'mm')= '" + strmonth + "' AND TO_CHAR(STARTEVENTDATE,'yyyy')='" + stryear + "'";
                    
                    if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        lstrSqlQuery = "SELECT to_char(STARTEVENTDATE+(" + ftzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'dd'),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + ftzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                        lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='" + strLoginID + "' AND ";
                        lstrSqlQuery += "(((((REPEATUNTILDATE+" + ftzdiff + "/24)-TO_DATE('" + date + "','MM/DD/YYYY'))>=0 OR ";
                        lstrSqlQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+" + ftzdiff + "/24)-TO_DATE('" + date + "','MM/DD/YYYY'))>=0) AND ";
                        lstrSqlQuery += "(TO_DATE('" + date + "','MM/DD/YYYY')-(STARTEVENTDATE+" + ftzdiff + "/24))=0 ) OR ";
                        lstrSqlQuery += "(TO_CHAR((STARTEVENTDATE+" + ftzdiff + "/24),'MM/DD/YYYY')='" + date + "' )) ";
                        lstrSqlQuery += "ORDER BY (STARTEVENTDATE+" + ftzdiff + "/24)";
                    }
                    else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        lstrSqlQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,DATEPART(dd,STARTEVENTDATE),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                        lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='" + strLoginID + "' ";
                        lstrSqlQuery += "AND ";
                        lstrSqlQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(" + ftzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                        lstrSqlQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                        lstrSqlQuery += "DATEDIFF(dd,DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + date + "',110))>=0) OR ";
                        lstrSqlQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                        lstrSqlQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE),101)='" + date + "')) ";
                        lstrSqlQuery += "ORDER BY (DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE))";
                    }
                    try
                    {
                        drdrDetails = objDBHelper.ExecuteDataReader(lstrSqlQuery, dconCalendar);
                        Acceliant.Calendar.RepeatFrequency RepeatFreq = new Acceliant.Calendar.RepeatFrequency();
                        a = 0;
                        while (drdrDetails.Read())
                        {
                            eventdate = Convert.ToString(drdrDetails[3]);
                            strtime = Convert.ToString(drdrDetails[0]);
                            strEvntId = Convert.ToString(drdrDetails[4]);
                            duration = Convert.ToInt32(drdrDetails[1]);
                            durationf = duration;
                            strEventName = Convert.ToString(drdrDetails[2]);
                            repeatFrequency = Convert.ToString(drdrDetails["REPEATFREQUENCY"]);
                            RepFreq = "N";
                            if (repeatFrequency != "")
                                RepFreq = "Y";
                            repeatFrequencyTimeUnits = Convert.ToString(drdrDetails["REPEATFREQUENCYTIMEUNITS"]);
                            StartEventDate = Convert.ToDateTime(drdrDetails["STARTEVENTDATE"]);
                            strMeetPrivacyType = drdrDetails["TYPE"].ToString();
                            StatusRepeat = RepeatFreq.getRepeatFrequencyTimeUnitsBP(repeatFrequency, repeatFrequencyTimeUnits, Convert.ToDateTime(strmonth + "/" + eventdate + "/" + stryear), StartEventDate);
                            if (repeatFrequency == "" || StatusRepeat == 0)
                            {
                                if (a == 0)
                                {
                                    a = 1;
                                    finalappointment = DateFormat(strtime) + "'" + strEventName + ";" + strEvntId + ";" + strMeetPrivacyType + ";" + RepFreq;
                                    Appointments[n1][i] = finalappointment;
                                }
                                else
                                {
                                    finalappointment = DateFormat(strtime) + "'" + strEventName + ";" + strEvntId + ";" + strMeetPrivacyType + ";" + RepFreq;
                                    Appointments[n1][i] += "!~`!" + finalappointment;
                                }
                            }
                        }
                        drdrDetails.Close();
                    }
                    catch (Exception ex)
                    {
                    }
                }
                //lblTitle.Text = Calendar1.VisibleDate.ToLongDateString(); 
            }
            catch (Exception Exshowcalmonth)
            {
                AccLogHandler.LogException(strTrialName, Exshowcalmonth);
            }
            finally
            {
                if (dconCalendar!=null)
                    dconCalendar.Dispose();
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                meetdetails = "00:30AM to " + addtimefs + ":30 PM";
                            }
                            else
                            {
                                meetdetails = "00:30AM to " + addtimefs + ":30 AM";
                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                meetdetails = "00:30AM to " + addtimefs + ":00 PM";
                            }
                            else
                            {
                                meetdetails = "01:30AM to " + addtimefs + ":00 AM";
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
                            if (addtime >= 12)
                            {
                                addtime = SetPMValue(addtime);
                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM";
                            }
                            else
                            {
                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 AM";
                            }
                        }
                        else
                        {
                            if (addtime >= 12)
                            {
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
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
                                addtime = SetPMValue(addtime);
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
                                addtime = SetPMValue(addtime);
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
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                meetdetails = "11:30AM to " + addtimefs + ":30 PM";

                            }
                            else
                            {
                                meetdetails = "11:30AM to " + addtimefs + ":30 AM";

                            }
                        }
                        else
                        {
                            if (addtimef >= 12.0)
                            {
                                addtimef -= 12.0f;
                                addtimefs = addtimef.ToString().Replace(".5", "");
                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                meetdetails = "11:30AM to " + addtimefs + ":00 PM";

                            }
                            else
                            {
                                meetdetails = "11:30AM to " + addtimefs + ":00 AM";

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
        private void Onmonthchange(object sender, System.Web.UI.WebControls.MonthChangedEventArgs e)
        {
            month = calSelect.VisibleDate.Month;
            year = calSelect.VisibleDate.Year;
            showcalmonth();
        }

        protected void calSelect_SelectionChanged(object sender, System.EventArgs e)
        {
            string date = "";
            date = calSelect.SelectedDate.ToShortDateString();
            if (calSelect.SelectedDates.Count == 1)
                Response.Redirect("DayEvents.aspx?PageSelected=Calendar&date=" + date);
            else
                Response.Redirect("WeeklyEvents.aspx?PageSelected=Calendar&CURRENTDATE=" + date);
        }

        protected void calSelect_DayRender(object sender, System.Web.UI.WebControls.DayRenderEventArgs e)
        {
            GlobalizationManager objGlobalization = null;
            string lstrResourceDesc = string.Empty;
            CalendarDay d = ((DayRenderEventArgs)e).Day;
            TableCell c = ((DayRenderEventArgs)e).Cell;
            System.Web.UI.WebControls.Image Imgmeet;
            System.Web.UI.WebControls.ImageButton ImgDel;
            System.Web.UI.WebControls.Image ImgRepeat;
            Label lblEventTime;
            LinkButton lblEventTitle;
            int az = 0;
            string[] eachevent = null;
            string[] eventcontent = null;
            Regex re = new Regex(@"!~`!");
            string[] MultipleApps = null;
            string eventtime = string.Empty;
            string eventtitle = string.Empty;
            string lstrEventId = string.Empty;
            string privacytype = string.Empty;
            string repFrequency = string.Empty;
            string IndMeetdetail = string.Empty;


            if (d.IsOtherMonth)
            {
                c.BackColor = Color.LightGray;
                //c.CssClass = "scheduleTimeFreeMonth";
            }
            else
            {
                try
                {
                    objGlobalization = new GlobalizationManager();
                    string strHol = string.Empty;
                    object objHol = null;
                    objHol = Appointments[d.Date.Month][d.Date.Day];
                    //myLabel.Text = "<BR>"+Hol;
                    //c.Controls.Add(myLabel);

                    if (objHol != null)
                    {
                        strHol = Convert.ToString(objHol);
                        MultipleApps = re.Split(strHol.ToString());
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            //eachevent = MultipleApps[az].Split(';');
                            eachevent = MultipleApps[az].Split('\'');
                            eventcontent = eachevent[1].Split(';');
                            eventtime = eachevent[0].ToString();
                            eventtitle = eventcontent[0].ToString();
                            lstrEventId = eventcontent[1].ToString();
                            privacytype = eventcontent[2].ToString();
                            repFrequency = eventcontent[3].ToString();
                            c.Controls.Add(new LiteralControl("<BR>"));
                            lblEventTime = new Label();
                            if (MultipleApps.Length > 1)
                                lblEventTime.ForeColor = System.Drawing.Color.Red;
                            lblEventTime.Text = eventtime;
                            c.Controls.Add(lblEventTime);
                            Imgmeet = new System.Web.UI.WebControls.Image();
                            Imgmeet.ImageUrl = "../Images/meeting.png";
                            c.Controls.Add(Imgmeet);
                            if (repFrequency.ToUpper() == "Y")
                            {
                                ImgRepeat = new System.Web.UI.WebControls.Image();
                                ImgRepeat.ImageUrl = "../images/repeat.png";
                                c.Controls.Add(ImgRepeat);
                            }
                            lblEventTitle = new LinkButton();
                            lblEventTitle.Text = eventtitle;
                            if (privacytype != "v")
                                IndMeetdetail = "<A id='tableHeaderLink' href='Newevent.aspx?PageSelected=Calendar&EVENTID=" + lstrEventId + "&date=" + hinhDate.Value.Trim() + "&PageFrom=m'>" + eventtitle + "</A>";
                            else
                            {
                                int SiteCount = GetSubjectInfo(lstrEventId);
                                string MsgAlertSiteMoved = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SITEACCESSREMOVED", ref lstrResourceDesc);
                                //Blocked by Gowrishankar S on 20-Jan-2013 This line need to be reopend after Subject module development
                                //if (SiteCount == 0)
                                //    IndMeetdetail = "<A id='tableHeaderLink' href='#' onclick='alert(\''" + MsgAlertSiteMoved + "\'')' target='middle'>" + eventtitle + "</A>";
                                //else
                                //    IndMeetdetail = "<A id='tableHeaderLink' href='../CTForms/mainframe.asp?LoginID=" + txtLoginid.Value + "&TrialName=" + strTrialName + "&CRFObjectID=" + CRFObjectId + "&TranID=CTW100&SiteID=" + SiteId + "&SessionID=" + SessionId + "' target='middle'>" + eventtitle + "</A>";
                            }
                            //c.Controls.Add(lblEventTitle);
                            c.Controls.Add(new LiteralControl(IndMeetdetail));
                            if (privacytype != "v")
                            {
                                ImgDel = new System.Web.UI.WebControls.ImageButton();
                                ImgDel.ImageUrl = "../Images/delete.png";
                                ImgDel.Attributes.Add("onclick", "return VerifyDel(" + lstrEventId + ")");
                                ImgDel.Click += new ImageClickEventHandler(ImgDel_Click);
                                c.Controls.Add(ImgDel);
                            }
                        }
                    }

                }
                catch (Exception ExcalSelectDayRender)
                {
                    AccLogHandler.LogException(strTrialName, ExcalSelectDayRender);
                }
                finally
                {
                    if(objGlobalization != null)
                        objGlobalization = null;
                }
            }
        }

        private int GetSubjectInfo(string pstrEventId)
        {
            int SiteCount = 0;
            CoreLibrary.Calendar objCalendar = null;
            try
            {
                objCalendar = new CoreLibrary.Calendar();
                SiteCount = objCalendar.GetSubjectInfo(strTrialName, strLoginID, pstrEventId, ref strCRFObjectId, ref strSubjectId, ref strSiteId);
            }
            catch (Exception ExGetSubjectInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetSubjectInfo);
            }
            finally
            {
                if (objCalendar != null)
                    objCalendar = null;
            }
            return SiteCount;
        }

        void ImgDel_Click(object sender, ImageClickEventArgs e)
        {
            string eventid = hinhEventId.Value.Trim();
            MessageBox.Show(eventid);
            //DeleteMeetingStatus(eventid);
        }

        private void DeleteMeetingStatus(string pstrEventId)
        {
            CoreLibrary.Calendar objCalendar = null;
            try
            {
                objCalendar = new CoreLibrary.Calendar();
                objCalendar.DeleteMeetingStatus(strTrialName, strLoginID, pstrEventId);
            }
            catch (Exception ExDeleteMeetingStatus)
            {
                AccLogHandler.LogException(strTrialName, ExDeleteMeetingStatus);
            }
            finally
            {
                if (objCalendar != null)
                    objCalendar = null;
            }
        }

        protected void calSelect_VisibleMonthChanged(object sender, MonthChangedEventArgs e)
        {
            year = e.NewDate.Year;
            month = e.NewDate.Month;
            showcalmonth();
        }
    }
}