/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : WeeklyEvents.aspx.cs
Type : User Interface 
Description : This class is used to list Calendar Weekly Events
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Jan-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
 * 
 * 
*/
using System;
using System.Collections.Generic;
using System.Collections;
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
    public partial class WeeklyEvents : System.Web.UI.Page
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
        public string strSiteAccessRemoved = string.Empty;

        string strevntid = string.Empty;
        string meetPrivacyType = string.Empty;

        string tzdiff = string.Empty;
        public string SessionId = string.Empty;
        public string SubjectId = string.Empty;
        public string CRFObjectId = string.Empty;
        public string SiteId = string.Empty;

        protected System.Web.UI.WebControls.PlaceHolder Placeholder4;
        protected System.Web.UI.WebControls.PlaceHolder Placeholder6;
        protected System.Web.UI.WebControls.PlaceHolder Placeholder7;
        protected System.Web.UI.WebControls.LinkButton TestLink;

        string currentDate = "";
        protected System.Web.UI.WebControls.PlaceHolder PlaceHolder2;
        protected System.Web.UI.WebControls.PlaceHolder PlaceHolder3;
        protected System.Web.UI.WebControls.PlaceHolder PlaceHolder5;
        protected System.Web.UI.WebControls.PlaceHolder PlaceHolder4;
        protected System.Web.UI.WebControls.PlaceHolder PlaceHolder6;
        protected System.Web.UI.WebControls.PlaceHolder PlaceHolder7;

        int a = 0, b = 0, c = 0, d = 0, y = 0, f = 0, g = 0, h = 0, i = 0, j = 0, k = 0, l = 0, m = 0, n = 0, o = 0, p = 0, q = 0, r = 0, s = 0, t = 0, u = 0, v = 0, w = 0, x = 0;
        int a1 = 0, b1 = 0, c1 = 0, d1 = 0, e1 = 0, f1 = 0, g1 = 0, h1 = 0, i1 = 0, j1 = 0, k1 = 0, l1 = 0, m1 = 0, n1 = 0, o1 = 0, p1 = 0, q1 = 0, r1 = 0, s1 = 0, t1 = 0, u1 = 0, v1 = 0, w1 = 0, x1 = 0;

        public string sender = "";
        public string date = "";
        public string eventdesc = "";

        string[] eventDetails = new string[20];

        string htValue;
        string dateValue = "";
        int eventid;

        static DateTime dt;

        Hashtable ht = new Hashtable();
        Hashtable ht1 = new Hashtable();

        ArrayList eventArray = new ArrayList();
        public string Trialname = string.Empty;
        public string LoginId = string.Empty;
        string date1 = string.Empty;

        DataSet ds = new DataSet();

        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            if (Convert.ToString(ViewState["strCreateAppointmentPermission"]) == string.Empty)
                GetPermissions();
            else
            {
                strCreateAppointmentPermission = ViewState["strCreateAppointmentPermission"].ToString();
            }
            lblDate.Text = DateTime.Today.Year.ToString();
            strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);
            tzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            Localization();
            if (Request.QueryString["CURRENTDATE"] != null)
            {
                hinhDate.Value = Request.QueryString["CURRENTDATE"].ToString();
            }
            hinhVisitReminder.Value = "0";

            currentDate = hinhDate.Value;
            if (!Page.IsPostBack)
            {
                displayWeek();
            }
            showWeek();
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
            DataTable ldtblRole = new DataTable();
            int intRoleId = 0;
            try
            {
                Role objRole = new Role();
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
            string lstrResourceDesc = string.Empty;
            string lstrNothingscheduled = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lblWeekOf.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_WEEKOF", ref lstrResourceDesc);
                cmdCreateAppointment.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENT", ref lstrResourceDesc);
                cmdCreateAppointment.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENT", ref lstrResourceDesc);
                lblOverlappedMeeting.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_OVERLAPPEDMEETINGSINRED", ref lstrResourceDesc);
                lstrNothingscheduled = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOTHINGSCHEDULED", ref lstrResourceDesc);
                lblNothingscheduled11.Text = lstrNothingscheduled;
                lblNothingscheduled12.Text = lstrNothingscheduled;
                lblNothingscheduled13.Text = lstrNothingscheduled;
                lblNothingscheduled14.Text = lstrNothingscheduled;
                lblNothingscheduled15.Text = lstrNothingscheduled;
                lblNothingscheduled16.Text = lstrNothingscheduled;
                lblNothingscheduled17.Text = lstrNothingscheduled;
                strDeleteAppointment = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_DELETESELECTEDAPPOINTMENT", ref lstrResourceDesc);
                strSiteAccessRemoved = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SITEACCESSREMOVED", ref lstrResourceDesc);
            }
            catch (Exception Exlocalization)
            {
                AccLogHandler.LogException(strTrialName, Exlocalization);
            }
            finally
            {
            }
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



        private void getMeeting(string dateValue, int RepeaterId)
        {
            string[] App;
            App = new string[24];
            string strtime = "";
            string strevent = "";
            string strevntid = "";
            int duration = 0;
            int addtime = 0;
            int addmins = 0;
            float durationf = 0;
            float addtimef = 0;
            string addtimefs = "";
            string meetdetails = "";
            string meetPrivacyType = string.Empty;
            string repeatFrequency = string.Empty;
            string repeatFrequencyTimeUnits = string.Empty;
            string RepFreq = string.Empty;
            int StatusRepeat = 1;
            string[] MultipleApps = null;
            string[] event1 = null;
            string[] evntid = null;
            string[] onlyevnt = null;
            Usercollection users = new Usercollection();
            int az = 0;
            int a = 0, b = 0, c = 0, d = 0, y = 0, f = 0, g = 0, h = 0, i = 0, j = 0, k = 0, l = 0, m = 0, n = 0, o = 0, p = 0, q = 0, r = 0, s = 0, t = 0, u = 0, v = 0, w = 0, x = 0;
            Hashtable ht = new Hashtable();
            ArrayList alappointment = new ArrayList();
            Regex re = new Regex(@"!~`!");
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconCalendar = objDBHelper.GetConnObject();
                IDataReader drdrDetails = null;
                string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
                date = dateValue;
                DateTime StartEventDate;
                string lstrSqlQuery = string.Empty;
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
				    lstrSqlQuery="SELECT to_char(STARTEVENTDATE+("+ftzdiff+"/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'hh:mm'),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+"+ftzdiff+"/24) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
				    lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='"+strLoginID+"' AND ";
				    lstrSqlQuery += "(((((REPEATUNTILDATE+"+ftzdiff+"/24)-TO_DATE('"+date+"','MM/DD/YYYY'))>=0 OR ";
				    lstrSqlQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+"+ftzdiff+"/24)-TO_DATE('"+date+"','MM/DD/YYYY'))>=0) AND ";
				    lstrSqlQuery += "(TO_DATE('"+date+"','MM/DD/YYYY')-(STARTEVENTDATE+"+ftzdiff+"/24))>=0 ) OR ";
				    //sqlQuery += "(TO_CHAR((STARTEVENTDATE+"+ftzdiff+"/24),'MM/DD/YYYY')='"+date+"'  OR ";
				    //sqlQuery += "TO_CHAR((STARTEVENTDATE+((DURATION-30)/1440)+"+ftzdiff+"/24),'MM/DD/YYYY')='"+date+"')) ";
                    lstrSqlQuery += "(TO_CHAR((STARTEVENTDATE+" + ftzdiff + "/24),'MM/DD/YYYY')='" + date + "' )) ";
				    lstrSqlQuery += "ORDER BY (STARTEVENTDATE+"+ftzdiff+"/24)";
                }
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSqlQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,LEFT(right(CONVERT(datetime,STARTEVENTDATE, 109),8),6),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
                    lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='" + strLoginID + "' ";
                    lstrSqlQuery += "AND ";
                    lstrSqlQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(" + ftzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                    lstrSqlQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                    lstrSqlQuery += "DATEDIFF(dd,DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + date + "',110))>=0) OR ";
                    lstrSqlQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                    lstrSqlQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE),101)='" + date + "')) ";
                    lstrSqlQuery += "ORDER BY (DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE))";
                }

                drdrDetails = objDBHelper.ExecuteDataReader(lstrSqlQuery, dconCalendar);
                Acceliant.Calendar.RepeatFrequency RepeatFreq = new Acceliant.Calendar.RepeatFrequency();
                while (drdrDetails.Read())
                {
                    strtime = Convert.ToString(drdrDetails[0]);
                    duration = Convert.ToInt32(drdrDetails[1]);
                    strevent = Convert.ToString(drdrDetails[2]);
                    strevntid = Convert.ToString(drdrDetails[4]);
                    durationf = duration;
                    meetPrivacyType = drdrDetails["TYPE"].ToString();
                    repeatFrequency = Convert.ToString(drdrDetails["REPEATFREQUENCY"]);
                    RepFreq = "N";
                    if (repeatFrequency != "")
                        RepFreq = "Y";
                    repeatFrequencyTimeUnits = Convert.ToString(drdrDetails["REPEATFREQUENCYTIMEUNITS"]);
                    StartEventDate = Convert.ToDateTime(drdrDetails["STARTEVENTDATE"]);
                    StatusRepeat = RepeatFreq.getRepeatFrequencyTimeUnitsBP(repeatFrequency, repeatFrequencyTimeUnits, Convert.ToDateTime(date), StartEventDate);
                    if (repeatFrequency == "" || StatusRepeat == 0)
                    {
                        #region"Switch"
                        switch (strtime)
                        {
                            case "00:00":
                                {
                                    if (a == 0)//First appointment for the given start time
                                    {
                                        a = 1;

                                        addtime = duration / 60;
                                        addmins = duration % 60;
                                        if (addmins != 30)//If mod of duration has no remainder mins
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                        }
                                        else//If mod of duration has remainder mins
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                        }
                                    }
                                    else//more than one appointment schedule with the same starttime	
                                    {
                                        addtime = duration / 60;
                                        addmins = duration % 60;
                                        if (addmins != 30.0)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                        }
                                        //ht.Add("0000_"+ a++.ToString(),read1.GetInt32(1).ToString() ); 						
                                    }
                                    break;
                                }
                            case "00:30":
                                {
                                    if (a == 0)//use same variable as oooo and while displaying set and check for variable 
                                    {
                                        a = 1;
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
                                                meetdetails = "00:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "00:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "00:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "00:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] = meetdetails;
                                            }
                                        }
                                        //ht.Add("0030",read1.GetInt32(1).ToString()); 						

                                    }
                                    else
                                    {
                                        addtimef = durationf / 60;
                                        addtimef += 0.5f;
                                        addtimefs = addtimef.ToString().Replace(".5", "");
                                        addmins = duration % 60;
                                        if (addmins != 30.0)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "00:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "00:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "00:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "00:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[0] += "!~`!" + meetdetails;
                                            }
                                        }
                                        //ht.Add("0030_"+ a1++.ToString(),read1.GetInt32(1).ToString()); 						
                                    }
                                    break;
                                }
                            case "01:00":
                                {
                                    if (b == 0)
                                    {
                                        //ht.Add("0100",read1.GetInt32(1).ToString()); 						
                                        b = 1;
                                        addtime = duration / 60;
                                        addtime += 1;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        addtime = duration / 60;
                                        addtime += 1;
                                        addmins = duration % 60;
                                        if (addmins != 30.0)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                        }
                                        //ht.Add("0100_"+ b++.ToString(),read1.GetInt32(1).ToString()); 						
                                    }
                                    break;
                                }
                            case "01:30":
                                {
                                    if (b == 0)
                                    {
                                        //ht.Add("0130",read1.GetInt32(1).ToString()); 						
                                        b = 1;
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
                                                meetdetails = "00:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "01:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "00:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "01:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "01:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "01:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "01:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "01:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                        }
                                        //ht.Add("0130_"+ b1++.ToString(),read1.GetInt32(1).ToString()); 						
                                    }
                                    break;
                                }
                            case "02:00":
                                {
                                    if (c == 0)
                                    {
                                        //ht.Add("0200",read1.GetInt32(1).ToString()); 						
                                        c = 1;
                                        addtime = duration / 60;
                                        addtime += 2;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "2:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "2:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0200_"+ c++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 2;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "2:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "2:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "02:30":
                                {
                                    if (c == 0)
                                    {
                                        //ht.Add("0230",read1.GetInt32(1).ToString()); 						
                                        c = 1;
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
                                                meetdetails = "00:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "02:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "00:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "02:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0230_"+ c1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "02:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "02:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "02:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "02:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "03:00":
                                {
                                    if (d == 0)
                                    {
                                        //ht.Add("0300",read1.GetInt32(1).ToString()); 						
                                        d = 1;
                                        addtime = duration / 60;
                                        addtime += 3;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "3:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "3:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0300_"+ d++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 3;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "3:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "3:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "03:30":
                                {
                                    if (d == 0)
                                    {
                                        //ht.Add("0330",read1.GetInt32(1).ToString()); 						
                                        d = 1;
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
                                                meetdetails = "03:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "03:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "03:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "03:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0330_"+ d1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "03:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "03:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "03:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "03:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "04:00":
                                {
                                    if (y == 0)
                                    {
                                        //ht.Add("0400",read1.GetInt32(1).ToString()); 						
                                        y = 1;
                                        addtime = duration / 60;
                                        addtime += 4;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "4:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "4:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0400_"+ e++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 4;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "4:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "4:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "," + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "04:30":
                                {
                                    if (y == 0)
                                    {
                                        //ht.Add("0430",read1.GetInt32(1).ToString()); 						
                                        y = 1;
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
                                                meetdetails = "04:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "04:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "04:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "04:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0430_"+ e1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "04:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "04:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "04:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "04:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "05:00":
                                {
                                    if (f == 0)
                                    {
                                        //ht.Add("0500",read1.GetInt32(1).ToString()); 						
                                        f = 1;
                                        addtime = duration / 60;
                                        addtime += 5;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "5:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "5:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                        }

                                    }
                                    else
                                    {
                                        //ht.Add("0500_"+ f++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 5;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "5:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "5:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                        }

                                    }
                                    break;
                                }
                            case "05:30":
                                {
                                    if (f == 0)
                                    {
                                        //ht.Add("0530",read1.GetInt32(1).ToString()); 						
                                        f = 1;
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
                                                meetdetails = "05:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "05:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "05:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;

                                            }
                                            else
                                            {
                                                meetdetails = "05:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //ht.Add("0530_"+ f1++.ToString(),read1.GetInt32(1).ToString()); 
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
                                                meetdetails = "05:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "05:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "05:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "05:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                        }

                                    }
                                    break;
                                }
                            case "06:00":
                                {
                                    if (g == 0)
                                    {
                                        //ht.Add("0600",read1.GetInt32(1).ToString()); 						
                                        g = 1;
                                        addtime = duration / 60;
                                        addtime += 6;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "6:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "6:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0600_"+ g++.ToString(),read1.GetInt32(1).ToString());
                                        addtime = duration / 60;
                                        addtime += 6;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "6:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "6:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "06:30":
                                {
                                    if (g == 0)
                                    {
                                        //ht.Add("0630",read1.GetInt32(1).ToString()); 						
                                        g = 1;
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
                                                meetdetails = "06:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "06:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "06:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "06:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0630_"+ g1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "06:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "06:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "06:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "05:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "07:00":
                                {
                                    if (h == 0)
                                    {
                                        //ht.Add("0700",read1.GetInt32(1).ToString()); 						
                                        h = 1;
                                        addtime = duration / 60;
                                        addtime += 7;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "7:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "7:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0700_"+ h++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 7;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "7:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "7:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "07:30":
                                {
                                    if (h == 0)
                                    {
                                        //ht.Add("0730",read1.GetInt32(1).ToString()); 						
                                        h = 1;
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
                                                meetdetails = "07:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "07:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0730_"+ h1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "07:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "07:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "08:00":
                                {
                                    if (i == 0)
                                    {
                                        //ht.Add("0800",read1.GetInt32(1).ToString()); 						
                                        i = 1;
                                        addtime = duration / 60;
                                        addtime += 8;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "8:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "8:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0800_"+ i++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 8;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "8:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "8:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "08:30":
                                {
                                    if (i == 0)
                                    {
                                        //ht.Add("0830",read1.GetInt32(1).ToString()); 						
                                        i = 1;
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
                                                meetdetails = "08:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "08:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0830_"+ i1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "08:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "08:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "09:00":
                                {
                                    if (j == 0)
                                    {
                                        //ht.Add("0900",read1.GetInt32(1).ToString()); 						
                                        j = 1;
                                        addtime = duration / 60;
                                        addtime += 9;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "9:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "9:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0900_"+ j++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 9;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);

                                                meetdetails = "9:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "9:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "09:30":
                                {
                                    if (j == 0)
                                    {
                                        //ht.Add("0930",read1.GetInt32(1).ToString()); 						
                                        j = 1;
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
                                                meetdetails = "09:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "09:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("0930_"+ j1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "09:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "09:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "10:00":
                                {
                                    if (k == 0)
                                    {
                                        //ht.Add("1000",read1.GetInt32(1).ToString()); 						
                                        k = 1;
                                        addtime = duration / 60;
                                        addtime += 10;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1000_"+ k++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 10;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "10:30":
                                {
                                    if (k == 0)
                                    {
                                        //ht.Add("1030",read1.GetInt32(1).ToString()); 						
                                        k = 1;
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
                                                meetdetails = "10:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "10:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1030_"+ k1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "10:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "10:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[10] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "11:00":
                                {
                                    if (l == 0)
                                    {
                                        //ht.Add("1100",read1.GetInt32(1).ToString()); 						
                                        l = 1;
                                        addtime = duration / 60;
                                        addtime += 11;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1100_"+ l++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 11;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime = SetPMValue(addtime);
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00AM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "11:30":
                                {
                                    if (l == 0)
                                    {
                                        //ht.Add("1130",read1.GetInt32(1).ToString()); 						
                                        l = 1;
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
                                                meetdetails = "11:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "11:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1130_"+ l1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "11:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                addtimefs = SetHalfAnHourPMValue(addtimefs);
                                                meetdetails = "11:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[11] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "12:00":
                                {
                                    if (m == 0)
                                    {
                                        //ht.Add("1200",read1.GetInt32(1).ToString()); 						
                                        m = 1;
                                        addtime = duration / 60;
                                        //addtime += 12;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1200_"+ m++.ToString(),read1.GetInt32(1).ToString()); 						

                                        addtime = duration / 60;
                                        //addtime += 12;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "12:30":
                                {
                                    if (m == 0)
                                    {
                                        //ht.Add("1230",read1.GetInt32(1).ToString()); 						
                                        m = 1;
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
                                                meetdetails = "12:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "12:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1230_"+ m1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "12:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "12:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "12:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[12] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "13:00":
                                {
                                    if (n == 0)
                                    {
                                        //ht.Add("1300",read1.GetInt32(1).ToString()); 						
                                        n = 1;
                                        addtime = duration / 60;
                                        addtime += 1;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1300_"+ n++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 1;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "13:30":
                                {
                                    if (n == 0)
                                    {
                                        //ht.Add("1330",read1.GetInt32(1).ToString()); 						
                                        n = 1;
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
                                                meetdetails = "01:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "01:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "01:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "01:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1330_"+ n1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "01:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "01:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "01:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "14:00":
                                {
                                    if (o == 0)
                                    {
                                        //ht.Add("1400",read1.GetInt32(1).ToString()); 						
                                        o = 1;
                                        addtime = duration / 60;
                                        addtime += 2;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1400_"+ o++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 2;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "14:30":
                                {
                                    if (o == 0)
                                    {
                                        //ht.Add("1430",read1.GetInt32(1).ToString()); 						
                                        o = 1;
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
                                                meetdetails = "02:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "02:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "02:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "02:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1430_"+ o1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "02:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "02:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "02:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "15:00":
                                {
                                    if (p == 0)
                                    {
                                        //ht.Add("1500",read1.GetInt32(1).ToString()); 						
                                        p = 1;
                                        addtime = duration / 60;
                                        addtime += 3;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1500_"+ p++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 3;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "15:30":
                                {
                                    if (p == 0)
                                    {
                                        //ht.Add("1530",read1.GetInt32(1).ToString()); 						
                                        p = 1;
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
                                                meetdetails = "03:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "03:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1530_"+ p1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "03:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "03:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "03:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "03:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "16:00":
                                {
                                    if (q == 0)
                                    {
                                        //ht.Add("1600",read1.GetInt32(1).ToString()); 						
                                        q = 1;
                                        addtime = duration / 60;
                                        addtime += 4;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1600_"+ q++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 4;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "16:30":
                                {
                                    if (q == 0)
                                    {
                                        //ht.Add("1630",read1.GetInt32(1).ToString()); 						
                                        q = 1;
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
                                                meetdetails = "04:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "04:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1630_"+ q1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                                meetdetails = "04:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "04:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[16] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "17:00":
                                {
                                    if (r == 0)
                                    {
                                        //ht.Add("1700",read1.GetInt32(1).ToString()); 						
                                        r = 1;
                                        addtime = duration / 60;
                                        addtime += 5;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        //	ht.Add("1700_"+ r++.ToString(),read1.GetInt32(1).ToString()); 						
                                        addtime = duration / 60;
                                        addtime += 5;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "17:30":
                                {
                                    if (r == 0)
                                    {
                                        r = 1;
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
                                                meetdetails = "05:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "05:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "05:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "05:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "05:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "05:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "05:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "18:00":
                                {
                                    if (s == 0)
                                    {
                                        s = 1;
                                        addtime = duration / 60;
                                        addtime += 6;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        addtime = duration / 60;
                                        addtime += 6;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "18:30":
                                {
                                    if (s == 0)
                                    {
                                        s = 1;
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
                                                meetdetails = "06:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "06:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "06:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "06:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "06:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "06:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "06:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "06:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "19:00":
                                {
                                    if (t == 0)
                                    {
                                        t = 1;
                                        addtime = duration / 60;
                                        addtime += 7;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        addtime = duration / 60;
                                        addtime += 7;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "19:30":
                                {
                                    if (t == 0)
                                    {
                                        t = 1;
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
                                                meetdetails = "07:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "07:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "07:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "07:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "07:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "20:00":
                                {
                                    if (u == 0)
                                    {
                                        u = 1;
                                        addtime = duration / 60;
                                        addtime += 8;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        addtime = duration / 60;
                                        addtime += 8;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "20:30":
                                {
                                    if (u == 0)
                                    {
                                        u = 1;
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
                                                meetdetails = "08:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "08:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "08:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "08:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "08:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "21:00":
                                {
                                    if (v == 0)
                                    {
                                        v = 1;
                                        addtime = duration / 60;
                                        addtime += 9;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        addtime = duration / 60;
                                        addtime += 9;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "21:30":
                                {
                                    if (v == 0)
                                    {
                                        v = 1;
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
                                                meetdetails = "09:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "09:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "09:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "09:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "09:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "22:00":
                                {
                                    if (w == 0)
                                    {
                                        w = 1;
                                        addtime = duration / 60;
                                        addtime += 10;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        addtime = duration / 60;
                                        addtime += 10;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "22:30":
                                {
                                    if (w == 0)
                                    {
                                        w = 1;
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
                                                meetdetails = "10:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "10:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "10:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "10:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "10:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[22] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "23:00":
                                {
                                    if (x == 0)
                                    {
                                        x = 1;
                                        addtime = duration / 60;
                                        addtime += 11;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        addtime = duration / 60;
                                        addtime += 11;
                                        addmins = duration % 60;
                                        if (addmins != 30)
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtime >= 12)
                                            {
                                                addtime -= 12;
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:00PM to " + addtime.ToString() + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                            case "23:30":
                                {
                                    if (x == 0)
                                    {
                                        x = 1;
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
                                                meetdetails = "11:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "11:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] = meetdetails;
                                            }
                                        }
                                    }
                                    else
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
                                                meetdetails = "11:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "11:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "11:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[23] += "!~`!" + meetdetails;
                                            }
                                        }
                                    }
                                    break;
                                }
                        }
                        #endregion"Switch"
                    }
                }
                drdrDetails.Close();

                #region"Block1"
                //adding the values to ArrayList
                //evntid
                if (App[0] != null)
                {
                    MultipleApps = re.Split(App[0].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("00:00", "00:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[0].Split('\'');
                        evntid = App[0].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[0] = event1[0];
                        users.Add(new UserInfo("00:00", "00:00", App[0], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("00:00","","","","","",""));
                if (App[1] != null)
                {
                    MultipleApps = re.Split(App[1].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("01:00", "01:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[1].Split('\'');
                        evntid = App[1].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[1] = event1[0];
                        users.Add(new UserInfo("01:00", "01:00", App[1], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("01:00","","","","","",""));

                if (App[2] != null)
                {
                    MultipleApps = re.Split(App[2].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("02:00", "02:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[2].Split('\'');
                        evntid = App[2].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[2] = event1[0];
                        users.Add(new UserInfo("02:00", "02:00", App[2], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("02:00","","","","","",""));
                if (App[3] != null)
                {
                    MultipleApps = re.Split(App[3].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("03:00", "03:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[3].Split('\'');
                        evntid = App[3].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[3] = event1[0];
                        users.Add(new UserInfo("03:00", "03:00", App[3], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("03:00","","","","","",""));
                if (App[4] != null)
                {
                    MultipleApps = re.Split(App[4].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("04:00", "04:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[4].Split('\'');
                        evntid = App[4].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[4] = event1[0];
                        users.Add(new UserInfo("04:00", "04:00", App[4], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("04:00","","","","","",""));
                if (App[5] != null)
                {
                    MultipleApps = re.Split(App[5].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("05:00", "05:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[5].Split('\'');
                        evntid = App[5].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[5] = event1[0];
                        users.Add(new UserInfo("05:00", "05:00", App[5], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("05:00","","","","","",""));
                if (App[6] != null)
                {
                    MultipleApps = re.Split(App[6].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("06:00", "06:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[6].Split('\'');
                        evntid = App[6].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[6] = event1[0];
                        users.Add(new UserInfo("06:00", "06:00", App[6], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("06:00","","","","","",""));
                if (App[7] != null)
                {
                    MultipleApps = re.Split(App[7].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("07:00", "07:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[7].Split('\'');
                        evntid = App[7].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[7] = event1[0];
                        users.Add(new UserInfo("07:00", "07:00", App[7], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("07:00","","","","","",""));
                if (App[8] != null)
                {
                    MultipleApps = re.Split(App[8].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("08:00", "08:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[8].Split('\'');
                        evntid = App[8].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[8] = event1[0];
                        users.Add(new UserInfo("08:00", "08:00", App[8], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("08:00","","","","","",""));
                if (App[9] != null)
                {
                    MultipleApps = re.Split(App[9].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("09:00", "09:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[9].Split('\'');
                        evntid = App[9].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[9] = event1[0];
                        users.Add(new UserInfo("09:00", "09:00", App[9], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("09:00","","","","","",""));
                if (App[10] != null)
                {
                    MultipleApps = re.Split(App[10].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("10:00", "10:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[10].Split('\'');
                        evntid = App[10].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[10] = event1[0];
                        users.Add(new UserInfo("10:00", "10:00", App[10], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("10:00","","","","","",""));
                if (App[11] != null)
                {
                    MultipleApps = re.Split(App[11].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("11:00", "11:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[11].Split('\'');
                        evntid = App[11].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[11] = event1[0];
                        users.Add(new UserInfo("11:00", "11:00", App[11], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("11:00","","","","","",""));
                if (App[12] != null)
                {
                    MultipleApps = re.Split(App[12].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("12:00", "12:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[12].Split('\'');
                        evntid = App[12].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[12] = event1[0];
                        users.Add(new UserInfo("12:00", "12:00", App[12], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("12:00","","","","","",""));
                if (App[13] != null)
                {
                    MultipleApps = re.Split(App[13].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("01:00", "01:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[13].Split('\'');
                        evntid = App[13].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[13] = event1[0];
                        users.Add(new UserInfo("01:00", "01:00", App[13], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("01:00","","","","","",""));
                if (App[14] != null)
                {
                    MultipleApps = re.Split(App[14].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("02:00", "02:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[14].Split('\'');
                        evntid = App[14].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[14] = event1[0];
                        users.Add(new UserInfo("02:00", "02:00", App[14], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("02:00","","","","","",""));
                if (App[15] != null)
                {
                    MultipleApps = re.Split(App[15].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("03:00", "03:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[15].Split('\'');
                        evntid = App[15].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[15] = event1[0];
                        users.Add(new UserInfo("03:00", "03:00", App[15], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("03:00","","","","","",""));
                if (App[16] != null)
                {
                    MultipleApps = re.Split(App[16].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("04:00", "04:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[16].Split('\'');
                        evntid = App[16].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[16] = event1[0];
                        users.Add(new UserInfo("04:00", "04:00", App[16], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("04:00","","","","","",""));
                if (App[17] != null)
                {
                    MultipleApps = re.Split(App[17].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("05:00", "05:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[17].Split('\'');
                        evntid = App[17].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[17] = event1[0];
                        users.Add(new UserInfo("05:00", "05:00", App[17], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("05:00","","","","","",""));
                if (App[18] != null)
                {
                    MultipleApps = re.Split(App[18].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("06:00", "06:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[18].Split('\'');
                        evntid = App[18].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[18] = event1[0];
                        users.Add(new UserInfo("06:00", "06:00", App[18], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("06:00","","","","","",""));
                if (App[19] != null)
                {
                    MultipleApps = re.Split(App[19].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("07:00", "07:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[19].Split('\'');
                        evntid = App[19].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[19] = event1[0];
                        users.Add(new UserInfo("07:00", "07:00", App[19], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("07:00","","","","","",""));
                if (App[20] != null)
                {
                    MultipleApps = re.Split(App[20].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("", "08:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[20].Split('\'');
                        evntid = App[20].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[20] = event1[0];
                        users.Add(new UserInfo("", "08:00", App[20], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("08:00","","","","","",""));
                if (App[21] != null)
                {
                    MultipleApps = re.Split(App[21].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("", "09:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[21].Split('\'');
                        evntid = App[21].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[21] = event1[0];
                        users.Add(new UserInfo("", "09:00", App[21], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("09:00","","","","","",""));
                if (App[22] != null)
                {
                    MultipleApps = re.Split(App[22].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("", "10:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[22].Split('\'');
                        evntid = App[22].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[22] = event1[0];
                        users.Add(new UserInfo("", "10:00", App[22], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("10:00","","","","","",""));
                if (App[23] != null)
                {
                    MultipleApps = re.Split(App[23].ToString());
                    if (MultipleApps.Length > 1)
                    {
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("", "11:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                        }
                        MultipleApps = null;
                    }
                    else
                    {
                        event1 = App[23].Split('\'');
                        evntid = App[23].Split(';');
                        onlyevnt = event1[1].Split(';');
                        event1[1] = onlyevnt[0];
                        App[23] = event1[0];
                        users.Add(new UserInfo("", "11:00", App[23], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                //else
                //users.Add(new UserInfo("11:00","","","","","",""));			

                #endregion"Block1"

                switch (RepeaterId)
                {
                    case 1:
                        {
                            MyRepeater11.DataSource = users;
                            MyRepeater11.DataBind();
                            if (MyRepeater11.Items.Count == 0)
                                lblNothingscheduled11.Visible = true;
                            else
                                lblNothingscheduled11.Visible = false;
                            break;
                        }
                    case 2:
                        {
                            MyRepeater12.DataSource = users;
                            MyRepeater12.DataBind();
                            if (MyRepeater12.Items.Count == 0)
                                lblNothingscheduled12.Visible = true;
                            else
                                lblNothingscheduled12.Visible = false;
                            break;
                        }
                    case 3:
                        {
                            MyRepeater13.DataSource = users;
                            MyRepeater13.DataBind();
                            if (MyRepeater13.Items.Count == 0)
                                lblNothingscheduled13.Visible = true;
                            else
                                lblNothingscheduled13.Visible = false;
                            break;
                        }
                    case 4:
                        {
                            MyRepeater14.DataSource = users;
                            MyRepeater14.DataBind();
                            if (MyRepeater14.Items.Count == 0)
                                lblNothingscheduled14.Visible = true;
                            else
                                lblNothingscheduled14.Visible = false;
                            break;
                        }
                    case 5:
                        {
                            MyRepeater15.DataSource = users;
                            MyRepeater15.DataBind();
                            if (MyRepeater15.Items.Count == 0)
                                lblNothingscheduled15.Visible = true;
                            else
                                lblNothingscheduled15.Visible = false;
                            break;
                        }
                    case 6:
                        {
                            MyRepeater16.DataSource = users;
                            MyRepeater16.DataBind();
                            if (MyRepeater16.Items.Count == 0)
                                lblNothingscheduled16.Visible = true;
                            else
                                lblNothingscheduled16.Visible = false;
                            break;
                        }
                    case 7:
                        {
                            MyRepeater17.DataSource = users;
                            MyRepeater17.DataBind();
                            if (MyRepeater17.Items.Count == 0)
                                lblNothingscheduled17.Visible = true;
                            else
                                lblNothingscheduled17.Visible = false;
                            break;
                        }

                }
            }
            catch (Exception ExGetMeeting)
            {
                AccLogHandler.LogException(strTrialName, ExGetMeeting);
            }
            finally
            {
            }
        }


        private void displayWeek()
        {
            try
            {
                //DateTime ReceivedDate = Convert.ToDateTime(currentDate);
                DateTime ReceivedDate = Convert.ToDateTime(currentDate);
                string dayOfWeek = ReceivedDate.DayOfWeek.ToString();
                if (dayOfWeek == "Monday")
                {
                    //lblDate.Text=ReceivedDate.AddDays(-1).ToLongDateString();
                    lblDate.Text = String.Format("{0:MMMM d, yyyy}", ReceivedDate.AddDays(-1));

                    dt = ReceivedDate.AddDays(-1);

                    LinkButton1.Text = ReceivedDate.AddDays(-1).ToLongDateString();
                    hinhOne.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-1));

                    LinkButton2.Text = ReceivedDate.ToLongDateString();
                    hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate);

                    LinkButton3.Text = ReceivedDate.AddDays(1).ToLongDateString();
                    hinhThree.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(1));

                    LinkButton4.Text = ReceivedDate.AddDays(2).ToLongDateString();
                    hinhFour.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(2));

                    LinkButton5.Text = ReceivedDate.AddDays(3).ToLongDateString();
                    hinhFive.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(3));

                    LinkButton6.Text = ReceivedDate.AddDays(4).ToLongDateString();
                    hinhSix.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(4));

                    LinkButton7.Text = ReceivedDate.AddDays(5).ToLongDateString();
                    hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(5));
                    return;
                }
                if (dayOfWeek == "Tuesday")
                {
                    //lblDate.Text=ReceivedDate.AddDays(-2).ToLongDateString();
                    lblDate.Text = String.Format("{0:MMMM d, yyyy}", ReceivedDate.AddDays(-2));
                    dt = ReceivedDate.AddDays(-2);

                    LinkButton1.Text = ReceivedDate.AddDays(-2).ToLongDateString();
                    hinhOne.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-2));

                    LinkButton2.Text = ReceivedDate.AddDays(-1).ToLongDateString();
                    hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-1));

                    LinkButton3.Text = ReceivedDate.ToLongDateString();
                    hinhThree.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate);

                    LinkButton4.Text = ReceivedDate.AddDays(1).ToLongDateString();
                    hinhFour.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(1));

                    LinkButton5.Text = ReceivedDate.AddDays(2).ToLongDateString();
                    hinhFive.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(2));

                    LinkButton6.Text = ReceivedDate.AddDays(3).ToLongDateString();
                    hinhSix.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(3));

                    LinkButton7.Text = ReceivedDate.AddDays(4).ToLongDateString();
                    hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(4));
                    return;
                }
                if (dayOfWeek == "Wednesday")
                {
                    //lblDate.Text=ReceivedDate.AddDays(-3).ToLongDateString();
                    lblDate.Text = String.Format("{0:MMMM d, yyyy}", ReceivedDate.AddDays(-3));
                    dt = ReceivedDate.AddDays(-3);

                    LinkButton1.Text = ReceivedDate.AddDays(-3).ToLongDateString();
                    hinhOne.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-3));

                    LinkButton2.Text = ReceivedDate.AddDays(-2).ToLongDateString();
                    hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-2));

                    LinkButton3.Text = ReceivedDate.AddDays(-1).ToLongDateString();
                    hinhThree.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-1));

                    LinkButton4.Text = ReceivedDate.ToLongDateString();
                    hinhFour.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate);

                    LinkButton5.Text = ReceivedDate.AddDays(1).ToLongDateString();
                    hinhFive.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(1));

                    LinkButton6.Text = ReceivedDate.AddDays(2).ToLongDateString();
                    hinhSix.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(2));

                    LinkButton7.Text = ReceivedDate.AddDays(3).ToLongDateString();
                    hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(3));

                    return;
                }
                if (dayOfWeek == "Thursday")
                {
                    //lblDate.Text=ReceivedDate.AddDays(-4).ToLongDateString();
                    lblDate.Text = String.Format("{0:MMMM d, yyyy}", ReceivedDate.AddDays(-4));
                    dt = ReceivedDate.AddDays(-4);

                    LinkButton1.Text = ReceivedDate.AddDays(-4).ToLongDateString();
                    hinhOne.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-4));

                    LinkButton2.Text = ReceivedDate.AddDays(-3).ToLongDateString();
                    hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-3));

                    LinkButton3.Text = ReceivedDate.AddDays(-2).ToLongDateString();
                    hinhThree.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-2));

                    LinkButton4.Text = ReceivedDate.AddDays(-1).ToLongDateString();
                    hinhFour.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-1));

                    LinkButton5.Text = ReceivedDate.ToLongDateString();
                    hinhFive.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate);

                    LinkButton6.Text = ReceivedDate.AddDays(1).ToLongDateString();
                    hinhSix.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(1));

                    LinkButton7.Text = ReceivedDate.AddDays(2).ToLongDateString();
                    hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(2));
                    return;
                }
                if (dayOfWeek == "Friday")
                {
                    //lblDate.Text=ReceivedDate.AddDays(-5).ToLongDateString();
                    lblDate.Text = String.Format("{0:MMMM d, yyyy}", ReceivedDate.AddDays(-5));
                    dt = ReceivedDate.AddDays(-5);

                    LinkButton1.Text = ReceivedDate.AddDays(-5).ToLongDateString();
                    hinhOne.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-5));

                    LinkButton2.Text = ReceivedDate.AddDays(-4).ToLongDateString();
                    hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-4));

                    LinkButton3.Text = ReceivedDate.AddDays(-3).ToLongDateString();
                    hinhThree.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-3));

                    LinkButton4.Text = ReceivedDate.AddDays(-2).ToLongDateString();
                    hinhFour.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-2));

                    LinkButton5.Text = ReceivedDate.AddDays(-1).ToLongDateString();
                    hinhFive.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-1));

                    LinkButton6.Text = ReceivedDate.ToLongDateString();
                    hinhSix.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate);

                    LinkButton7.Text = ReceivedDate.AddDays(1).ToLongDateString();
                    hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(1));

                    return;
                }
                if (dayOfWeek == "Saturday")
                {
                    //lblDate.Text=ReceivedDate.AddDays(-6).ToLongDateString();
                    lblDate.Text = String.Format("{0:MMMM d, yyyy}", ReceivedDate.AddDays(-6));
                    dt = ReceivedDate.AddDays(-6);

                    LinkButton1.Text = ReceivedDate.AddDays(-6).ToLongDateString();
                    hinhOne.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-6));

                    LinkButton2.Text = ReceivedDate.AddDays(-5).ToLongDateString();
                    hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-5));

                    LinkButton3.Text = ReceivedDate.AddDays(-4).ToLongDateString();
                    hinhThree.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-4));

                    LinkButton4.Text = ReceivedDate.AddDays(-3).ToLongDateString();
                    hinhFour.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-3));

                    LinkButton5.Text = ReceivedDate.AddDays(-2).ToLongDateString();
                    hinhFive.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-2));

                    LinkButton6.Text = ReceivedDate.AddDays(-1).ToLongDateString();
                    hinhSix.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(-1));

                    LinkButton7.Text = ReceivedDate.ToLongDateString();
                    hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate);
                    return;
                }
                if (dayOfWeek == "Sunday")
                {
                    //lblDate.Text=ReceivedDate.ToLongDateString();
                    lblDate.Text = String.Format("{0:MMMM d, yyyy}", ReceivedDate);
                    dt = ReceivedDate;

                    LinkButton1.Text = ReceivedDate.ToLongDateString();
                    hinhOne.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate);

                    LinkButton2.Text = ReceivedDate.AddDays(1).ToLongDateString();
                    hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(1));

                    LinkButton3.Text = ReceivedDate.AddDays(2).ToLongDateString();
                    hinhThree.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(2));

                    LinkButton4.Text = ReceivedDate.AddDays(3).ToLongDateString();
                    hinhFour.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(3));

                    LinkButton5.Text = ReceivedDate.AddDays(4).ToLongDateString();
                    hinhFive.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(4));

                    LinkButton6.Text = ReceivedDate.AddDays(5).ToLongDateString();
                    hinhSix.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(5));

                    LinkButton7.Text = ReceivedDate.AddDays(6).ToLongDateString();
                    hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", ReceivedDate.AddDays(6));
                    return;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        private Hashtable getMeetingDetails(string dateValue)
        {
            string[] appHolder = new string[20];
            string strtime = "";
            int duration = 0;
            int addtime = 0;
            int addmins = 0;
            float durationf = 0;
            float addtimef = 0;
            string addtimefs = "";
            string meetdetails = "";
            string eventName = "";
            string[] aa = null;
            string dateValue1 = dateValue;

            ArrayList arrList = new ArrayList();
            Usercollection user = new Usercollection();

            string lstrSqlQuery = string.Empty;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconCalendar = objDBHelper.GetConnObject();
                IDataReader drdrDetails = null;

                lstrSqlQuery = "select count(*) from calendarschedule where loginid='" + LoginId + "' and IsDeleted= '0'";
                string strCount = Convert.ToString(objDBHelper.ExecuteScalar(lstrSqlQuery));
                n = int.Parse(strCount);
                date = dateValue;
                string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
                
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSqlQuery="SELECT to_char(STARTEVENTDATE+("+ftzdiff+"/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,SENDERLOGINID,to_char(STARTEVENTDATE+("+ftzdiff+"/24),'hh:mm'),EVENTID,EVENTDESCRIPTION,LOGINID,EVENTID FROM CALENDARSCHEDULE ";
				    lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='"+strLoginID+"' AND ";
				    lstrSqlQuery += "(((((REPEATUNTILDATE+"+ftzdiff+"/24)-TO_DATE('"+date+"','MM/DD/YYYY'))>=0 OR ";
				    lstrSqlQuery += " ((REPEATUNTILDATE+(DURATION-30)/1440+"+ftzdiff+"/24)-TO_DATE('"+date+"','MM/DD/YYYY'))>=0) AND ";
				    lstrSqlQuery += "(TO_DATE('"+date+"','MM/DD/YYYY')-(STARTEVENTDATE+"+ftzdiff+"/24))>=0 ) OR ";
				    lstrSqlQuery += "(TO_CHAR((STARTEVENTDATE+"+ftzdiff+"/24),'MM/DD/YYYY')='"+date+"'  OR ";
				    lstrSqlQuery += "TO_CHAR((STARTEVENTDATE+((DURATION-30)/1440)+"+ftzdiff+"/24),'MM/DD/YYYY')='"+date+"')) ";
				    lstrSqlQuery += "ORDER BY (STARTEVENTDATE+"+ftzdiff+"/24)";
                }
                else if (DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    lstrSqlQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,SENDERLOGINID,LEFT(right(CONVERT(datetime,STARTEVENTDATE, 109),8),6),EVENTID,EVENTDESCRIPTION,LOGINID,EVENTID FROM CALENDARSCHEDULE ";
                    lstrSqlQuery += "WHERE ISDELETED = 0 AND LOGINID='" + strLoginID + "' ";
                    lstrSqlQuery += "AND ";
                    lstrSqlQuery += "(((DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(" + ftzdiff + "*60),REPEATUNTILDATE)) >=0 OR ";
                    lstrSqlQuery += "DATEDIFF(dd,CONVERT(DATETIME,'" + date + "',110),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE))>=0) AND ";
                    lstrSqlQuery += "DATEDIFF(dd,DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),CONVERT(DATETIME,'" + date + "',110))>=0) OR ";
                    lstrSqlQuery += "(ISNULL(STARTEVENTDATE,' ')=' ' OR ";
                    lstrSqlQuery += "CONVERT(Varchar(10),DATEADD(mi,(DURATION-30)+(" + ftzdiff + "*60),REPEATUNTILDATE),101)='" + date + "')) ";
                    lstrSqlQuery += "ORDER BY (DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE))";
                }
                drdrDetails = objDBHelper.ExecuteDataReader(lstrSqlQuery, dconCalendar);
                while (drdrDetails.Read())
                {
                    strtime = drdrDetails.GetString(0);
                    duration = drdrDetails.GetInt32(1);
                    eventName = drdrDetails.GetString(2);
                    sender = drdrDetails.GetString(3);
                    date = drdrDetails.GetString(4);
                    eventdesc = drdrDetails.GetString(6);

                    Session["LoginID"] = drdrDetails.GetString(7);
                    eventid = drdrDetails.GetInt32(8);
                    Session["eventName1"] = eventName + "," + eventid;




                    //compareDate = read1.GetString(8);
                    //Response.Write("<br> Compare Date : "+compareDate);

                    durationf = duration;
                    aa = new string[ht.Count];
                    ht.Keys.CopyTo(aa, 0);

                    switch (strtime)
                    {
                        case "00:00":
                            {
                                if (a == 0)//First appointment for the given start time
                                {
                                    a = 1;

                                    addtime = duration / 60;
                                    addmins = duration % 60;
                                    if (addmins != 30)//If mod of duration has no remainder mins
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                            //ht.Add("01",eventName);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                        }
                                    }
                                    else//If mod of duration has remainder mins
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                        }
                                    }
                                }
                                else//more than one appointment schedule with the same starttime	
                                {
                                    addtime = duration / 60;
                                    addmins = duration % 60;
                                    if (addmins != 30.0)
                                    {
                                        if (addtime > 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime > 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                    }
                                    //ht.Add("0000_"+ a++.ToString(),read1.GetInt32(1).ToString() ); 						
                                }
                                break;
                            }
                        case "00:30":
                            {
                                if (a == 0)//use same variable as oooo and while displaying set and check for variable 
                                {
                                    a = 1;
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
                                            meetdetails = "00:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "00:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime > 12)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "00:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "00:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0000", meetdetails);
                                        }
                                    }
                                    //ht.Add("0030",read1.GetInt32(1).ToString()); 						

                                }
                                else
                                {
                                    addtimef = durationf / 60;
                                    addtimef += 0.5f;
                                    addtimefs = addtimef.ToString().Replace(".5", "");
                                    addmins = duration % 60;
                                    if (addmins != 30.0)
                                    {
                                        if (addtime > 12)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "00:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "00:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime > 12)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "00:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "00:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0000_" + a++.ToString(), meetdetails);
                                        }
                                    }
                                    //ht.Add("0030_"+ a1++.ToString(),read1.GetInt32(1).ToString()); 						
                                }
                                break;
                            }
                        case "01:00":
                            {
                                if (b == 0)
                                {
                                    //ht.Add("0100",read1.GetInt32(1).ToString()); 						
                                    b = 1;
                                    addtime = duration / 60;
                                    addtime += 1;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime > 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime > 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    addtime = duration / 60;
                                    addtime += 1;
                                    addmins = duration % 60;
                                    if (addmins != 30.0)
                                    {
                                        if (addtime > 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime > 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                    }
                                    //ht.Add("0100_"+ b++.ToString(),read1.GetInt32(1).ToString()); 						
                                }
                                break;
                            }
                        case "01:30":
                            {
                                if (b == 0)
                                {
                                    //ht.Add("0130",read1.GetInt32(1).ToString()); 						
                                    b = 1;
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
                                            meetdetails = "00:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "01:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "00:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "01:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0100", meetdetails);
                                        }
                                    }
                                }
                                else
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
                                            meetdetails = "01:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "01:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "01:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "01:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0100_" + b++.ToString(), meetdetails);
                                        }
                                    }
                                    //ht.Add("0130_"+ b1++.ToString(),read1.GetInt32(1).ToString()); 						
                                }
                                break;
                            }
                        case "02:00":
                            {
                                if (c == 0)
                                {
                                    //ht.Add("0200",read1.GetInt32(1).ToString()); 						
                                    c = 1;
                                    addtime = duration / 60;
                                    addtime += 2;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0200_"+ c++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 2;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "02:30":
                            {
                                if (c == 0)
                                {
                                    //ht.Add("0230",read1.GetInt32(1).ToString()); 						
                                    c = 1;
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
                                            meetdetails = "00:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "02:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "00:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "02:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0200", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0230_"+ c1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "02:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "02:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "02:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "02:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0200_" + c++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "03:00":
                            {
                                if (d == 0)
                                {
                                    //ht.Add("0300",read1.GetInt32(1).ToString()); 						
                                    d = 1;
                                    addtime = duration / 60;
                                    addtime += 3;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0300_"+ d++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 3;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "03:30":
                            {
                                if (d == 0)
                                {
                                    //ht.Add("0330",read1.GetInt32(1).ToString()); 						
                                    d = 1;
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
                                            meetdetails = "03:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "03:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "03:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "03:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0300", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0330_"+ d1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "03:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "03:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "03:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "03:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0300_" + d++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "04:00":
                            {
                                if (y == 0)
                                {
                                    //ht.Add("0400",read1.GetInt32(1).ToString()); 						
                                    y = 1;
                                    addtime = duration / 60;
                                    addtime += 4;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);

                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0400_"+ e++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 4;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "04:30":
                            {
                                if (y == 0)
                                {
                                    //ht.Add("0430",read1.GetInt32(1).ToString()); 						
                                    y = 1;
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
                                            meetdetails = "04:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "04:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "04:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "04:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0400", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0430_"+ e1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "04:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "04:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "04:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "04:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0400_" + y++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "05:00":
                            {
                                if (f == 0)
                                {
                                    //ht.Add("0500",read1.GetInt32(1).ToString()); 						
                                    f = 1;
                                    addtime = duration / 60;
                                    addtime += 5;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                    }

                                }
                                else
                                {
                                    //ht.Add("0500_"+ f++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 5;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                    }

                                }
                                break;
                            }
                        case "05:30":
                            {
                                if (f == 0)
                                {
                                    //ht.Add("0530",read1.GetInt32(1).ToString()); 						
                                    f = 1;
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
                                            meetdetails = "05:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "05:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0500", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //ht.Add("0530_"+ f1++.ToString(),read1.GetInt32(1).ToString()); 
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
                                            meetdetails = "05:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "05:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0500_" + f++.ToString(), meetdetails);
                                        }
                                    }

                                }
                                break;
                            }
                        case "06:00":
                            {
                                if (g == 0)
                                {
                                    //ht.Add("0600",read1.GetInt32(1).ToString()); 						
                                    g = 1;
                                    addtime = duration / 60;
                                    addtime += 6;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":30 AM;," + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0600_"+ g++.ToString(),read1.GetInt32(1).ToString());
                                    addtime = duration / 60;
                                    addtime += 6;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "06:30":
                            {
                                if (g == 0)
                                {
                                    //ht.Add("0630",read1.GetInt32(1).ToString()); 						
                                    g = 1;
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
                                            meetdetails = "06:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "06:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "06:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "06:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0600", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0630_"+ g1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "06:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "06:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "06:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0600_" + g++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "07:00":
                            {
                                if (h == 0)
                                {
                                    //ht.Add("0700",read1.GetInt32(1).ToString()); 						
                                    h = 1;
                                    addtime = duration / 60;
                                    addtime += 7;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0700_"+ h++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 7;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "07:30":
                            {
                                if (h == 0)
                                {
                                    //ht.Add("0730",read1.GetInt32(1).ToString()); 						
                                    h = 1;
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
                                            meetdetails = "07:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "07:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0700", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0730_"+ h1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "07:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "07:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0700_" + h++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "08:00":
                            {
                                if (i == 0)
                                {
                                    //ht.Add("0800",read1.GetInt32(1).ToString()); 						
                                    i = 1;
                                    addtime = duration / 60;
                                    addtime += 8;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0800_"+ i++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 8;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "08:30":
                            {
                                if (i == 0)
                                {
                                    //ht.Add("0830",read1.GetInt32(1).ToString()); 						
                                    i = 1;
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
                                            meetdetails = "08:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "08:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0800", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0830_"+ i1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "08:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "08:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0800_" + i++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "09:00":
                            {
                                if (j == 0)
                                {
                                    //ht.Add("0900",read1.GetInt32(1).ToString()); 						
                                    j = 1;
                                    addtime = duration / 60;
                                    addtime += 9;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0900_"+ j++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 9;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "09:30":
                            {
                                if (j == 0)
                                {
                                    //ht.Add("0930",read1.GetInt32(1).ToString()); 						
                                    j = 1;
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
                                            meetdetails = "09:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "09:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0900", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("0930_"+ j1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "09:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "09:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("0900_" + j++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "10:00":
                            {
                                if (k == 0)
                                {
                                    //ht.Add("1000",read1.GetInt32(1).ToString()); 						
                                    k = 1;
                                    addtime = duration / 60;
                                    addtime += 10;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1000_"+ k++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 10;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "10:30":
                            {
                                if (k == 0)
                                {
                                    //ht.Add("1030",read1.GetInt32(1).ToString()); 						
                                    k = 1;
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
                                            meetdetails = "10:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "10:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1000", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1030_"+ k1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "10:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "10:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1000_" + k++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "11:00":
                            {
                                if (l == 0)
                                {
                                    //ht.Add("1100",read1.GetInt32(1).ToString()); 						
                                    l = 1;
                                    addtime = duration / 60;
                                    addtime += 11;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1100_"+ l++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 11;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00AM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "11:30":
                            {
                                if (l == 0)
                                {
                                    //ht.Add("1130",read1.GetInt32(1).ToString()); 						
                                    l = 1;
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
                                            meetdetails = "11:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "11:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1100", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1130_"+ l1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "11:30AM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30AM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "11:30AM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30AM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1100_" + l++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "12:00":
                            {
                                if (m == 0)
                                {
                                    //ht.Add("1200",read1.GetInt32(1).ToString()); 						
                                    m = 1;
                                    addtime = duration / 60;
                                    //addtime += 12;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1200_"+ m++.ToString(),read1.GetInt32(1).ToString()); 						

                                    addtime = duration / 60;
                                    //addtime += 12;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "12:30":
                            {
                                if (m == 0)
                                {
                                    //ht.Add("1230",read1.GetInt32(1).ToString()); 						
                                    m = 1;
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
                                            meetdetails = "12:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "12:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1200", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1230_"+ m1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "12:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "12:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "12:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1200_" + m++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "13:00":
                            {
                                if (n == 0)
                                {
                                    //ht.Add("1300",read1.GetInt32(1).ToString()); 						
                                    n = 1;
                                    addtime = duration / 60;
                                    addtime += 1;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1300_"+ n++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 1;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "13:30":
                            {
                                if (n == 0)
                                {
                                    //ht.Add("1330",read1.GetInt32(1).ToString()); 						
                                    n = 1;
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
                                            meetdetails = "01:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "01:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "01:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "01:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1300", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1330_"+ n1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "01:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "1:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "01:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "01:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1300_" + n++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "14:00":
                            {
                                if (o == 0)
                                {
                                    //ht.Add("1400",read1.GetInt32(1).ToString()); 						
                                    o = 1;
                                    addtime = duration / 60;
                                    addtime += 2;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1400_"+ o++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 2;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "14:30":
                            {
                                if (o == 0)
                                {
                                    //ht.Add("1430",read1.GetInt32(1).ToString()); 						
                                    o = 1;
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
                                            meetdetails = "02:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "02:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "02:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "02:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1400", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1430_"+ o1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "02:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "2:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "02:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "02:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1400_" + o++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "15:00":
                            {
                                if (p == 0)
                                {
                                    //ht.Add("1500",read1.GetInt32(1).ToString()); 						
                                    p = 1;
                                    addtime = duration / 60;
                                    addtime += 3;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1500_"+ p++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 3;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "15:30":
                            {
                                if (p == 0)
                                {
                                    //ht.Add("1530",read1.GetInt32(1).ToString()); 						
                                    p = 1;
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
                                            meetdetails = "03:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "03:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "3:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1500", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1530_"+ p1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "03:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "03:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "03:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "03:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1500_" + p++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "16:00":
                            {
                                if (q == 0)
                                {
                                    //ht.Add("1600",read1.GetInt32(1).ToString()); 						
                                    q = 1;
                                    addtime = duration / 60;
                                    addtime += 4;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1600_"+ q++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 4;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "16:30":
                            {
                                if (q == 0)
                                {
                                    //ht.Add("1630",read1.GetInt32(1).ToString()); 						
                                    q = 1;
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
                                            meetdetails = "04:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "04:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1600", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //ht.Add("1630_"+ q1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "04:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "04:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "4:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1600_" + q++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "17:00":
                            {
                                if (r == 0)
                                {
                                    //ht.Add("1700",read1.GetInt32(1).ToString()); 						
                                    r = 1;
                                    addtime = duration / 60;
                                    addtime += 5;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1700_"+ r++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 5;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "17:30":
                            {
                                if (r == 0)
                                {
                                    //ht.Add("1730",read1.GetInt32(1).ToString()); 						
                                    r = 1;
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
                                            meetdetails = "05:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "5:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "05:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1700", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1730_"+ r1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "05:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "05:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "05:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1700_" + r++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "18:00":
                            {
                                if (s == 0)
                                {
                                    //ht.Add("1800",read1.GetInt32(1).ToString()); 						
                                    s = 1;
                                    addtime = duration / 60;
                                    addtime += 6;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1800_"+ s++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 6;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "6:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "18:30":
                            {
                                if (s == 0)
                                {
                                    //ht.Add("1830",read1.GetInt32(1).ToString()); 						
                                    s = 1;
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
                                            meetdetails = "06:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "06:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "06:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "06:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1800", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1830_"+ s1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "06:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "06:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "06:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "06:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1800_" + s++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "19:00":
                            {
                                if (t == 0)
                                {
                                    //ht.Add("1900",read1.GetInt32(1).ToString()); 						
                                    t = 1;
                                    addtime = duration / 60;
                                    addtime += 7;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);

                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1900_"+ t++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 7;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "7:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "19:30":
                            {
                                if (t == 0)
                                {
                                    //ht.Add("1930",read1.GetInt32(1).ToString()); 						
                                    t = 1;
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
                                            meetdetails = "07:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "07:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1900", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("1930_"+ t1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "07:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "07:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "07:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("1900_" + t++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "20:00":
                            {
                                if (u == 0)
                                {
                                    //ht.Add("2000",read1.GetInt32(1).ToString()); 						
                                    u = 1;
                                    addtime = duration / 60;
                                    addtime += 8;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2000_"+ u++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 8;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "8:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "20:30":
                            {
                                if (u == 0)
                                {
                                    //ht.Add("2030",read1.GetInt32(1).ToString()); 						
                                    u = 1;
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
                                            meetdetails = "08:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "08:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2000", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2030_"+ u1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "08:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "08:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "08:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2000_" + u++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "21:00":
                            {
                                if (v == 0)
                                {
                                    //ht.Add("2100",read1.GetInt32(1).ToString()); 						
                                    v = 1;
                                    addtime = duration / 60;
                                    addtime += 9;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2100_"+ v++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 9;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "9:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "21:30":
                            {
                                if (v == 0)
                                {
                                    //ht.Add("2130",read1.GetInt32(1).ToString()); 						
                                    v = 1;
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
                                            meetdetails = "09:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "09:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2100", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2130_"+ v1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "09:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "09:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "09:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2100_" + v++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "22:00":
                            {
                                if (w == 0)
                                {
                                    //ht.Add("2200",read1.GetInt32(1).ToString()); 						
                                    w = 1;
                                    addtime = duration / 60;
                                    addtime += 10;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2200_"+ w++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 10;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "22:30":
                            {
                                if (w == 0)
                                {
                                    //ht.Add("2230",read1.GetInt32(1).ToString()); 						
                                    w = 1;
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
                                            meetdetails = "10:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "10:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2200", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2230_"+ w1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "10:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "10:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "10:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2200_" + w++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "23:00":
                            {
                                if (x == 0)
                                {
                                    //ht.Add("2300",read1.GetInt32(1).ToString()); 						
                                    x = 1;
                                    addtime = duration / 60;
                                    addtime += 11;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2300_"+ x++.ToString(),read1.GetInt32(1).ToString()); 						
                                    addtime = duration / 60;
                                    addtime += 11;
                                    addmins = duration % 60;
                                    if (addmins != 30)
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtime >= 12)
                                        {
                                            addtime -= 12;
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:00PM to " + addtime.ToString() + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                        case "23:30":
                            {
                                if (x == 0)
                                {
                                    //ht.Add("2330",read1.GetInt32(1).ToString()); 						
                                    x = 1;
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
                                            meetdetails = "11:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "11:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2300", meetdetails);
                                        }
                                    }
                                }
                                else
                                {
                                    //	ht.Add("2330_"+ x1++.ToString(),read1.GetInt32(1).ToString()); 						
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
                                            meetdetails = "11:30PM to " + addtimefs + ":30 AM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30PM to " + addtimefs + ":30 PM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                    }
                                    else
                                    {
                                        if (addtimef >= 12.0)
                                        {
                                            addtimef -= 12.0f;
                                            addtimefs = addtimef.ToString().Replace(".5", "");
                                            meetdetails = "11:30PM to " + addtimefs + ":00 AM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                        else
                                        {
                                            meetdetails = "11:30PM to " + addtimefs + ":00 PM;" + eventName + "," + eventid;
                                            ht.Add("2300_" + x++.ToString(), meetdetails);
                                        }
                                    }
                                }
                                break;
                            }
                    }
                }
                drdrDetails.Close();
                aa = new string[ht.Count];
                ht.Keys.CopyTo(aa, 0);
                a1 = a; b1 = b; c1 = c; d1 = d; e1 = y; f1 = f; g1 = g; h1 = h; i1 = i; j1 = j; k1 = k; l1 = l; m1 = m; n1 = n; o1 = o; p1 = p; q1 = q; r1 = r; s1 = s; t1 = t; u1 = u; v1 = v; w1 = w; x1 = x;

                IDictionaryEnumerator en = ht.GetEnumerator();
                while (en.MoveNext())
                {
                    htValue = en.Value.ToString();
                    eventDetails = htValue.Split(',');
                    /*displayValue = eventDetails[0];
                    string displayValue1 = eventDetails[1];
                    Response.Write("<br> Sudha : "+displayValue);
                    Response.Write("<br> Deepu : "+displayValue1);*/
                    for (int arrCount = 0; arrCount < eventDetails.Length; arrCount++)
                    {
                    }
                    //ht1.Add("key",displayValue);
                    eventArray.Add(eventDetails[0]);
                    eventArray.Add(eventDetails[1]);
                }

                return ht;

                /*if(en.Value.ToString() == LinkButton1.Text)
                {
                   repeater11.DataSource=ht;
                   repeater11.DataBind();
                }*/
            }
            catch (Exception Ex)
            {
                Hashtable h = new Hashtable();
                return h;
            }
            finally
            {
            }
        }




        private void showWeek()
        {
            try
            {
                if (LinkButton1.Text != "")
                {
                    dateValue = hinhOne.Value;
                    getMeeting(dateValue, 1);
                }
                if (LinkButton2.Text != "")
                {
                    dateValue = hinhTwo.Value;
                    getMeeting(dateValue, 2);
                }
                if (LinkButton3.Text != "")
                {
                    dateValue = hinhThree.Value;
                    getMeeting(dateValue, 3);
                }
                if (LinkButton4.Text != "")
                {
                    dateValue = hinhFour.Value;
                    getMeeting(dateValue, 4);
                }
                if (LinkButton5.Text != "")
                {
                    dateValue = hinhFive.Value;
                    getMeeting(dateValue, 5);
                }
                if (LinkButton6.Text != "")
                {
                    dateValue = hinhSix.Value;
                    getMeeting(dateValue, 6);
                }
                if (LinkButton7.Text != "")
                {
                    dateValue = hinhSeven.Value;
                    getMeeting(dateValue, 7);
                }
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        protected void cmdCreateAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("NewMeeting.aspx?PageSelected=Calendar&Mode=N");
        }

        private void NavigateToDayEvent(string datevalue)
        {
            string lstrPath = "DayEvents.aspx?PageSelected=Calendar&format=d&TRANID=GW101&date=" + datevalue;
            Response.Redirect(lstrPath);
        }
        protected void LinkButton1_Click(object sender, System.EventArgs e)
        {
            //Response.Redirect("dayevents.aspx");
            NavigateToDayEvent(hinhOne.Value.Trim());
        }

        protected void imgPrev_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            dt = Convert.ToDateTime(hinhOne.Value);
            //lblDate.Text = dt.AddDays(-7).ToLongDateString();
            lblDate.Text = String.Format("{0:MMMM d, yyyy}", dt.AddDays(-7));
            DateTime dt1 = new DateTime();
            dt1 = dt.AddDays(-7);

            LinkButton1.Text = dt1.ToLongDateString();
            hinhOne.Value = string.Format("{0:MM/dd/yyyy}", dt1);

            LinkButton2.Text = dt1.AddDays(1).ToLongDateString();
            hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(1));

            LinkButton3.Text = dt1.AddDays(2).ToLongDateString();
            hinhThree.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(2));

            LinkButton4.Text = dt1.AddDays(3).ToLongDateString();
            hinhFour.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(3));

            LinkButton5.Text = dt1.AddDays(4).ToLongDateString();
            hinhFive.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(4));

            LinkButton6.Text = dt1.AddDays(5).ToLongDateString();
            hinhSix.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(5));

            LinkButton7.Text = dt1.AddDays(6).ToLongDateString();
            hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(6));

            dt = dt1;
            showWeek();
        }

        protected void imgNext_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            dt = Convert.ToDateTime(hinhOne.Value);
            //lblDate.Text = dt.AddDays(7).ToLongDateString();
            lblDate.Text = String.Format("{0:MMMM d, yyyy}", dt.AddDays(7));
            DateTime dt2 = new DateTime();
            dt2 = dt.AddDays(7);

            LinkButton1.Text = dt2.ToLongDateString();
            hinhOne.Value = string.Format("{0:MM/dd/yyyy}", dt2);

            LinkButton2.Text = dt2.AddDays(1).ToLongDateString();
            hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(1));

            LinkButton3.Text = dt2.AddDays(2).ToLongDateString();
            hinhThree.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(2));

            LinkButton4.Text = dt2.AddDays(3).ToLongDateString();
            hinhFour.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(3));

            LinkButton5.Text = dt2.AddDays(4).ToLongDateString();
            hinhFive.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(4));

            LinkButton6.Text = dt2.AddDays(5).ToLongDateString();
            hinhSix.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(5));

            LinkButton7.Text = dt2.AddDays(6).ToLongDateString();
            hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(6));

            dt = dt2;
            showWeek();
        }

        protected void MyRepeater11_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            try
            {
                switch (e.CommandName)
                {
                    case "details":
                        {
                            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                            {
                                string eventid = ((Label)e.Item.FindControl("lbleid11")).Text;
                                string MeetType = ((Label)e.Item.FindControl("lblType11")).Text;
                                if (MeetType == "v")
                                {
                                    hinhVisitReminder.Value = "1";
                                    int SiteCount = GetSubjectInfo(eventid);
                                    if (SiteCount == 0)
                                    {
                                        MessageBox.Show(strSiteAccessRemoved);
                                        hinhVisitReminder.Value = "0";
                                    }
                                }
                                else
                                    ViewEventDetail(eventid);
                            }
                            break;
                        }
                    case "delAppointment":
                        {
                            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                            {
                                string eventid = ((Label)e.Item.FindControl("lbleid11")).Text;
                                DeleteMeetingStatus(eventid);
                            }
                            break;
                        }
                }
            }
            catch (Exception ExMyRepeater11_ItemCommand)
            {
                AccLogHandler.LogException(strTrialName, ExMyRepeater11_ItemCommand);
            }
            finally
            {
            }
        }

        protected void MyRepeater11_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                if (e.Item.ItemType == ListItemType.Item)
                    ((Panel)e.Item.FindControl("pnl11")).CssClass = "GridViewRowStyle";
                else
                    ((Panel)e.Item.FindControl("pnl11")).CssClass = "GridViewAlternatingRowStyle";

                string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm11")).Text;
                //((ImageButton)e.Item.FindControl("imgDelete11")).Attributes.Add("onclick","return confirm('" + strDeleteAppointment + "')");
                ((LinkButton)e.Item.FindControl("lbtDelete11")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                if (strvalue1 == null || strvalue1 == "")
                {
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgmeeting11")).Visible = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete11")).Visible = false;

                }
                //else
                //{
                //    ((Panel)e.Item.FindControl("pnl11")).BackColor = Color.MistyRose;
                //    ((Label)e.Item.FindControl("lblmeet11")).BackColor = Color.MistyRose;  

                //}
                string strvalue2 = ((Label)e.Item.FindControl("lblf11")).Text;
                if (strvalue2 == "g")
                    ((Label)e.Item.FindControl("lblmeet11")).ForeColor = Color.Red;
                string MeetType = ((Label)e.Item.FindControl("lblType11")).Text;
                if (MeetType == "v")
                {
                    ((LinkButton)e.Item.FindControl("lbtDelete11")).Enabled = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete11")).Visible = false;
                    ((LinkButton)e.Item.FindControl("lbtnevntnm11")).Enabled = false;
                }
                string repfreq = ((Label)e.Item.FindControl("lblRepeat11")).Text;
                if (repfreq.ToUpper() == "Y")
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat11")).Visible = true;
                else
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat11")).Visible = false;
            }

        }

        protected void MyRepeater17_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                if (e.Item.ItemType == ListItemType.Item)
                    ((Panel)e.Item.FindControl("pnl17")).CssClass = "GridViewRowStyle";
                else
                    ((Panel)e.Item.FindControl("pnl17")).CssClass = "GridViewAlternatingRowStyle";
                string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm17")).Text;
                ((LinkButton)e.Item.FindControl("lbtDelete17")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                //((ImageButton)e.Item.FindControl("imgDelete17")).Attributes.Add("onclick","return confirm('" + strDeleteAppointment + "')");
                if (strvalue1 == null || strvalue1 == "")
                {
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgmeeting17")).Visible = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete17")).Visible = false;

                }
                //else
                //{
                //    ((Panel)e.Item.FindControl("pnl17")).BackColor = Color.MistyRose;
                //    ((Label)e.Item.FindControl("lblmeet17")).BackColor = Color.MistyRose;  

                //}
                string strvalue2 = ((Label)e.Item.FindControl("lblf17")).Text;
                if (strvalue2 == "g")
                    ((Label)e.Item.FindControl("lblmeet17")).ForeColor = Color.Red;
                string MeetType = ((Label)e.Item.FindControl("lblType17")).Text;
                if (MeetType == "v")
                {
                    ((LinkButton)e.Item.FindControl("lbtDelete17")).Enabled = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete17")).Visible = false;
                    ((LinkButton)e.Item.FindControl("lbtnevntnm17")).Enabled = false;
                }
                string repfreq = ((Label)e.Item.FindControl("lblRepeat17")).Text;
                if (repfreq.ToUpper() == "Y")
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat17")).Visible = true;
                else
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat17")).Visible = false;

            }

        }

        protected void MyRepeater17_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            try
            {
            switch (e.CommandName)
            {
                case "details":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid17")).Text;
                            string MeetType = ((Label)e.Item.FindControl("lblType")).Text;
                            if (MeetType == "v")
                            {
                                hinhVisitReminder.Value = "1";
                                int SiteCount = GetSubjectInfo(eventid);
                                if (SiteCount == 0)
                                {
                                    MessageBox.Show(strSiteAccessRemoved);
                                    hinhVisitReminder.Value = "0";
                                }
                            }
                            else
                                ViewEventDetail(eventid);
                        }
                        break;
                    }
                case "delAppointment":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid17")).Text;
                            DeleteMeetingStatus(eventid);
                        }
                        break;
                    }
            }
            }
            catch (Exception ExMyRepeater17_ItemCommand)
            {
                AccLogHandler.LogException(strTrialName, ExMyRepeater17_ItemCommand);
            }
            finally
            {
            }
        }

        protected void MyRepeater16_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "details":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid16")).Text;
                            string MeetType = ((Label)e.Item.FindControl("lblType16")).Text;
                            if (MeetType == "v")
                            {
                                hinhVisitReminder.Value = "1";
                                int SiteCount = GetSubjectInfo(eventid);
                                if (SiteCount == 0)
                                {
                                    MessageBox.Show(strSiteAccessRemoved);
                                    hinhVisitReminder.Value = "0";
                                }
                            }
                            else
                                ViewEventDetail(eventid);

                        }
                        break;
                    }
                case "delAppointment":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid16")).Text;
                            DeleteMeetingStatus(eventid);
                        }
                        break;
                    }
            }
        }

        protected void MyRepeater16_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                if (e.Item.ItemType == ListItemType.Item)
                    ((Panel)e.Item.FindControl("pnl16")).CssClass = "GridViewRowStyle";
                else
                    ((Panel)e.Item.FindControl("pnl16")).CssClass = "GridViewAlternatingRowStyle";
                string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm16")).Text;
                ((LinkButton)e.Item.FindControl("lbtDelete16")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                //((ImageButton)e.Item.FindControl("imgDelete16")).Attributes.Add("onclick","return confirm('" + strDeleteAppointment + "')");
                if (strvalue1 == null || strvalue1 == "")
                {
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgmeeting16")).Visible = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete16")).Visible = false;

                }
                //else
                //{
                //    ((Panel)e.Item.FindControl("pnl16")).BackColor = Color.MistyRose;
                //    ((Label)e.Item.FindControl("lblmeet16")).BackColor = Color.MistyRose;  

                //}
                string strvalue2 = ((Label)e.Item.FindControl("lblf16")).Text;
                if (strvalue2 == "g")
                    ((Label)e.Item.FindControl("lblmeet16")).ForeColor = Color.Red;
                string MeetType = ((Label)e.Item.FindControl("lblType16")).Text;
                if (MeetType == "v")
                {
                    ((LinkButton)e.Item.FindControl("lbtDelete16")).Enabled = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete16")).Visible = false;
                    ((LinkButton)e.Item.FindControl("lbtnevntnm16")).Enabled = false;
                }
                string repfreq = ((Label)e.Item.FindControl("lblRepeat16")).Text;
                if (repfreq.ToUpper() == "Y")
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat16")).Visible = true;
                else
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat16")).Visible = false;

            }

        }

        protected void MyRepeater15_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "details":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid15")).Text;
                            string MeetType = ((Label)e.Item.FindControl("lblType15")).Text;
                            if (MeetType == "v")
                            {
                                hinhVisitReminder.Value = "1";
                                int SiteCount = GetSubjectInfo(eventid);
                                if (SiteCount == 0)
                                {
                                    MessageBox.Show(strSiteAccessRemoved);
                                    hinhVisitReminder.Value = "0";
                                }
                            }
                            else
                                ViewEventDetail(eventid);

                        }
                        break;
                    }
                case "delAppointment":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid15")).Text;
                            DeleteMeetingStatus(eventid);
                        }
                        break;
                    }
            }
        }

        protected void MyRepeater15_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                if (e.Item.ItemType == ListItemType.Item)
                    ((Panel)e.Item.FindControl("pnl15")).CssClass = "GridViewRowStyle";
                else
                    ((Panel)e.Item.FindControl("pnl15")).CssClass = "GridViewAlternatingRowStyle";
                string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm15")).Text;
                ((LinkButton)e.Item.FindControl("lbtDelete15")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                //((ImageButton)e.Item.FindControl("imgDelete15")).Attributes.Add("onclick","return confirm('" + strDeleteAppointment + "')");
                if (strvalue1 == null || strvalue1 == "")
                {
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgmeeting15")).Visible = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete15")).Visible = false;

                }
                //else
                //{
                //    ((Panel)e.Item.FindControl("pnl15")).BackColor = Color.MistyRose;
                //    ((Label)e.Item.FindControl("lblmeet15")).BackColor = Color.MistyRose;  

                //}
                string strvalue2 = ((Label)e.Item.FindControl("lblf15")).Text;
                if (strvalue2 == "g")
                    ((Label)e.Item.FindControl("lblmeet15")).ForeColor = Color.Red;
                string MeetType = ((Label)e.Item.FindControl("lblType15")).Text;
                if (MeetType == "v")
                {
                    ((LinkButton)e.Item.FindControl("lbtDelete15")).Enabled = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete15")).Visible = false;
                    ((LinkButton)e.Item.FindControl("lbtnevntnm15")).Enabled = false;
                }
                string repfreq = ((Label)e.Item.FindControl("lblRepeat15")).Text;
                if (repfreq.ToUpper() == "Y")
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat15")).Visible = true;
                else
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat15")).Visible = false;

            }

        }

        protected void MyRepeater14_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                if (e.Item.ItemType == ListItemType.Item)
                    ((Panel)e.Item.FindControl("pnl14")).CssClass = "GridViewRowStyle";
                else
                    ((Panel)e.Item.FindControl("pnl14")).CssClass = "GridViewAlternatingRowStyle";
                string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm14")).Text;
                ((LinkButton)e.Item.FindControl("lbtDelete14")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                //((ImageButton)e.Item.FindControl("imgDelete14")).Attributes.Add("onclick","return confirm('" + strDeleteAppointment + "')");
                if (strvalue1 == null || strvalue1 == "")
                {
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgmeeting14")).Visible = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete14")).Visible = false;

                }
                //else
                //{
                //    ((Panel)e.Item.FindControl("pnl14")).BackColor = Color.MistyRose;
                //    ((Label)e.Item.FindControl("lblmeet14")).BackColor = Color.MistyRose;  

                //}
                string strvalue2 = ((Label)e.Item.FindControl("lblf14")).Text;
                if (strvalue2 == "g")
                    ((Label)e.Item.FindControl("lblmeet14")).ForeColor = Color.Red;
                string MeetType = ((Label)e.Item.FindControl("lblType14")).Text;
                if (MeetType == "v")
                {
                    ((LinkButton)e.Item.FindControl("lbtDelete14")).Enabled = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete14")).Visible = false;
                    ((LinkButton)e.Item.FindControl("lbtnevntnm14")).Enabled = false;
                }
                string repfreq = ((Label)e.Item.FindControl("lblRepeat14")).Text;
                if (repfreq.ToUpper() == "Y")
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat14")).Visible = true;
                else
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat14")).Visible = false;

            }

        }

        protected void MyRepeater14_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "details":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid14")).Text;
                            string MeetType = ((Label)e.Item.FindControl("lblType14")).Text;
                            if (MeetType == "v")
                            {
                                hinhVisitReminder.Value = "1";
                                int SiteCount = GetSubjectInfo(eventid);
                                if (SiteCount == 0)
                                {
                                    MessageBox.Show(strSiteAccessRemoved);
                                    hinhVisitReminder.Value = "0";
                                }
                            }
                            else
                                ViewEventDetail(eventid);

                        }
                        break;
                    }
                case "delAppointment":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid14")).Text;
                            DeleteMeetingStatus(eventid);
                        }
                        break;
                    }
            }
        }

        protected void MyRepeater12_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "details":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid12")).Text;
                            string MeetType = ((Label)e.Item.FindControl("lblType12")).Text;
                            if (MeetType == "v")
                            {
                                hinhVisitReminder.Value = "1";
                                int SiteCount = GetSubjectInfo(eventid);
                                if (SiteCount == 0)
                                {
                                    MessageBox.Show(strSiteAccessRemoved);
                                    hinhVisitReminder.Value = "0";
                                }
                            }
                            else
                                ViewEventDetail(eventid);

                        }
                        break;
                    }
                case "delAppointment":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid12")).Text;
                            DeleteMeetingStatus(eventid);
                        }
                        break;
                    }
            }
        }

        protected void MyRepeater12_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {
                if (e.Item.ItemType == ListItemType.Item)
                    ((Panel)e.Item.FindControl("pnl12")).CssClass = "GridViewRowStyle";
                else
                    ((Panel)e.Item.FindControl("pnl12")).CssClass = "GridViewAlternatingRowStyle";

                string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm12")).Text;
                ((LinkButton)e.Item.FindControl("lbtDelete12")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                //((ImageButton)e.Item.FindControl("imgDelete12")).Attributes.Add("onclick","return confirm('" + strDeleteAppointment + "')");
                if (strvalue1 == null || strvalue1 == "")
                {
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgmeeting12")).Visible = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete12")).Visible = false;

                }
                //else
                //{
                //    ((Panel)e.Item.FindControl("pnl12")).BackColor = Color.MistyRose;
                //    ((Label)e.Item.FindControl("lblmeet12")).BackColor = Color.MistyRose;  

                //}
                string strvalue2 = ((Label)e.Item.FindControl("lblf12")).Text;
                if (strvalue2 == "g")
                    ((Label)e.Item.FindControl("lblmeet12")).ForeColor = Color.Red;
                string MeetType = ((Label)e.Item.FindControl("lblType12")).Text;
                if (MeetType == "v")
                {
                    ((LinkButton)e.Item.FindControl("lbtDelete12")).Enabled = false;
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete12")).Visible = false;
                    ((LinkButton)e.Item.FindControl("lbtnevntnm12")).Enabled = false;
                }
                string repfreq = ((Label)e.Item.FindControl("lblRepeat12")).Text;
                if (repfreq.ToUpper() == "Y")
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat12")).Visible = true;
                else
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat12")).Visible = false;

            }

        }

        protected void MyRepeater13_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {
            try
            {
                if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                {
                    if (e.Item.ItemType == ListItemType.Item)
                        ((Panel)e.Item.FindControl("pnl13")).CssClass = "GridViewRowStyle";
                    else
                        ((Panel)e.Item.FindControl("pnl13")).CssClass = "GridViewAlternatingRowStyle";

                    string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm13")).Text;
                    ((LinkButton)e.Item.FindControl("lbtDelete13")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                    //((ImageButton)e.Item.FindControl("imgDelete3")).Attributes.Add("onclick","return confirm('" + strDeleteAppointment + "')");
                    if (strvalue1 == null || strvalue1 == "")
                    {
                        ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgmeeting13")).Visible = false;
                        ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete13")).Visible = false;

                    }
                    //else
                    //{
                    //    ((Panel)e.Item.FindControl("pnl13")).BackColor = Color.MistyRose;
                    //    ((Label)e.Item.FindControl("lblmeet13")).BackColor = Color.MistyRose;  

                    //}
                    string strvalue2 = ((Label)e.Item.FindControl("lblf13")).Text;
                    if (strvalue2 == "g")
                        ((Label)e.Item.FindControl("lblmeet13")).ForeColor = Color.Red;
                    string MeetType = ((Label)e.Item.FindControl("lblType13")).Text;

                    if (MeetType == "v")
                    {
                        //((LinkButton)e.Item.FindControl("lbtDelete13")).Enabled=false;
                        //((ImageButton)e.Item.FindControl("imgDelete13")).Visible = false;
                        ((LinkButton)e.Item.FindControl("lbtDelete13")).Visible = false;
                        ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgDelete13")).Visible = false;
                        ((LinkButton)e.Item.FindControl("lbtnevntnm13")).Enabled = false;
                    }
                    string repfreq = ((Label)e.Item.FindControl("lblRepeat13")).Text;
                    if (repfreq.ToUpper() == "Y")
                        ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat13")).Visible = true;
                    else
                        ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat13")).Visible = false;

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        protected void MyRepeater13_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "details":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid13")).Text;
                            string MeetType = ((Label)e.Item.FindControl("lblType13")).Text;
                            if (MeetType == "v")
                            {
                                hinhVisitReminder.Value = "1";
                                int SiteCount = GetSubjectInfo(eventid);
                                if (SiteCount == 0)
                                {
                                    MessageBox.Show(strSiteAccessRemoved);
                                    hinhVisitReminder.Value = "0";
                                }
                            }
                            else
                                ViewEventDetail(eventid);

                        }
                        break;
                    }
                case "delAppointment":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            string eventid = ((Label)e.Item.FindControl("lbleid13")).Text;
                            DeleteMeetingStatus(eventid);
                            //Response.Redirect("calendarmain.aspx?LOGINID="+ strLoginID +"&TRIALNAME=" + strTrialName+"&tzdiff="+ txttzdiff.Value.Trim()); 
                        }
                        break;
                    }
            }
        }

        private void DeleteMeetingStatus(string pstrEventId)
        {
            try
            {
                CoreLibrary.Calendar objCalendar = new CoreLibrary.Calendar();
                objCalendar.DeleteMeetingStatus(strTrialName, strLoginID, pstrEventId);
            }
            catch (Exception ExDeleteMeetingStatus)
            {
                AccLogHandler.LogException(strTrialName, ExDeleteMeetingStatus);
            }
            displayWeek();
            showWeek();
        }

        private void ViewEventDetail(string eventid)
        {
            string lstrDate = hinhDate.Value.Trim();
            string lstrPath = "Newevent.aspx?PageSelected=Calendar&EVENTID=" + eventid + "&date=" + lstrDate + "&PageFrom=w";
            Server.Transfer(lstrPath);
        }

        protected void LinkButton2_Click(object sender, EventArgs e)
        {
            NavigateToDayEvent(hinhTwo.Value.Trim());
        }

        protected void LinkButton3_Click(object sender, EventArgs e)
        {
            NavigateToDayEvent(hinhThree.Value.Trim());
        }

        protected void LinkButton4_Click(object sender, EventArgs e)
        {
            NavigateToDayEvent(hinhFour.Value.Trim());
        }

        protected void LinkButton5_Click(object sender, EventArgs e)
        {
            NavigateToDayEvent(hinhFive.Value.Trim());
        }

        protected void LinkButton6_Click(object sender, EventArgs e)
        {
            NavigateToDayEvent(hinhSix.Value.Trim());
        }

        protected void LinkButton7_Click(object sender, EventArgs e)
        {
            NavigateToDayEvent(hinhSeven.Value.Trim());
        }

        private int GetSubjectInfo(string pstrEventId)
        {
            int SiteCount = 0;
            try
            {
                CoreLibrary.Calendar objCalendar = new CoreLibrary.Calendar();
                SiteCount = objCalendar.GetSubjectInfo(strTrialName, strLoginID, pstrEventId, ref CRFObjectId, ref SubjectId, ref SiteId);
            }
            catch (Exception ExGetSubjectInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetSubjectInfo);
            }
            return SiteCount;
        }

        protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string lstrResourceDesc = string.Empty;
            try
            {
                MessageBox.Show(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PREVCLICKED", ref lstrResourceDesc));
            }
            catch (Exception ExImageButton1_Click)
            {
                AccLogHandler.LogException(strTrialName, ExImageButton1_Click);
            }
            finally
            {
                objGlobalization = null;
            }
        }

        protected void imbPrev_Click(object sender, ImageClickEventArgs e)
        {
            dt = Convert.ToDateTime(hinhOne.Value);
            //lblDate.Text = dt.AddDays(-7).ToLongDateString();
            lblDate.Text = String.Format("{0:MMMM d, yyyy}", dt.AddDays(-7));
            DateTime dt1 = new DateTime();
            dt1 = dt.AddDays(-7);

            LinkButton1.Text = dt1.ToLongDateString();
            hinhOne.Value = string.Format("{0:MM/dd/yyyy}", dt1);

            LinkButton2.Text = dt1.AddDays(1).ToLongDateString();
            hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(1));

            LinkButton3.Text = dt1.AddDays(2).ToLongDateString();
            hinhThree.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(2));

            LinkButton4.Text = dt1.AddDays(3).ToLongDateString();
            hinhFour.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(3));

            LinkButton5.Text = dt1.AddDays(4).ToLongDateString();
            hinhFive.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(4));

            LinkButton6.Text = dt1.AddDays(5).ToLongDateString();
            hinhSix.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(5));

            LinkButton7.Text = dt1.AddDays(6).ToLongDateString();
            hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", dt1.AddDays(6));

            dt = dt1;
            showWeek();
        }

        protected void imbNext_Click(object sender, ImageClickEventArgs e)
        {
            dt = Convert.ToDateTime(hinhOne.Value);
            //lblDate.Text = dt.AddDays(7).ToLongDateString();
            lblDate.Text = String.Format("{0:MMMM d, yyyy}", dt.AddDays(7));
            DateTime dt2 = new DateTime();
            dt2 = dt.AddDays(7);

            LinkButton1.Text = dt2.ToLongDateString();
            hinhOne.Value = string.Format("{0:MM/dd/yyyy}", dt2);

            LinkButton2.Text = dt2.AddDays(1).ToLongDateString();
            hinhTwo.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(1));

            LinkButton3.Text = dt2.AddDays(2).ToLongDateString();
            hinhThree.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(2));

            LinkButton4.Text = dt2.AddDays(3).ToLongDateString();
            hinhFour.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(3));

            LinkButton5.Text = dt2.AddDays(4).ToLongDateString();
            hinhFive.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(4));

            LinkButton6.Text = dt2.AddDays(5).ToLongDateString();
            hinhSix.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(5));

            LinkButton7.Text = dt2.AddDays(6).ToLongDateString();
            hinhSeven.Value = string.Format("{0:MM/dd/yyyy}", dt2.AddDays(6));

            dt = dt2;
            showWeek();
        }
    }
}