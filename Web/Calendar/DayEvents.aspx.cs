/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : DayEvents.aspx.cs
Type : User Interface 
Description : This class is used to list Calendar Daily Events
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Jan-2013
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
    public partial class DayEvents : System.Web.UI.Page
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

        int a = 0, b = 0, c = 0, d = 0, y = 0, f = 0, g = 0, h = 0, i = 0, j = 0, k = 0, l = 0, m = 0, n = 0, o = 0, p = 0, q = 0, r = 0, s = 0, t = 0, u = 0, v = 0, w = 0, x = 0;

        protected System.Web.UI.WebControls.Repeater rep1;

        string tzdiff = string.Empty;
        string date = string.Empty;
        string currentDate = string.Empty;
        public string SessionId = string.Empty;
        public string SubjectId = string.Empty;
        public string CRFObjectId = string.Empty;
        public string SiteId = string.Empty;
        public string strPath = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            strTimeZone = Session["USERTIMEZONE"].ToString();
            tzdiff = Convert.ToString(Session["TimeDiffGMT"]);
            hinhVisitReminder.Value = "0";
            if (Convert.ToString(ViewState["strCreateAppointmentPermission"]) == string.Empty)
                GetPermissions();
            else
            {
                strCreateAppointmentPermission = ViewState["strCreateAppointmentPermission"].ToString();
            }
            Localization();
            
            if (!(Page.IsPostBack))
            {
                if (Request.QueryString["date"] != null && Convert.ToString(Request.QueryString["date"])!=string.Empty)
                {
                    hinhDate.Value = Request.QueryString["date"].ToString();
                }
                else
                    hinhDate.Value = String.Format("{0:MM/dd/yyyy}", DateTime.Now.Date);
                currentDate = hinhDate.Value.Trim();
                date = currentDate;
                date = String.Format("{0:MM/dd/yyyy}", Convert.ToDateTime(hinhDate.Value.Trim()));
                lblTitle.Text = String.Format("{0:dddd MMMM d, yyyy}", Convert.ToDateTime(date));
                hinhDate.Value = date;
                getMeeting();
            }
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
            Role objRole = null;
            try
            {
                objRole = new Role();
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
            finally
            {
                if (objRole != null)
                    objRole = null;
                if (ldtblRole != null)
                    ldtblRole = null;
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
            string lstrNothingscheduled = string.Empty;
            try
            {
                objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DAYEVENTSPAGETITLE", ref lstrResourceDesc);
                cmdCreateAppointment.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENT", ref lstrResourceDesc);
                cmdCreateAppointment.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATEAPPOINTMENT", ref lstrResourceDesc);
                lblOverlappedMeeting.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_OVERLAPPEDMEETINGSINRED", ref lstrResourceDesc);
                lstrNothingscheduled = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_NOTHINGSCHEDULED", ref lstrResourceDesc);
                strDeleteAppointment = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_DELETESELECTEDAPPOINTMENT", ref lstrResourceDesc);
                strSiteAccessRemoved = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SITEACCESSREMOVED", ref lstrResourceDesc);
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

        private void getMeeting()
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

            Hashtable ht = new Hashtable();
            ArrayList alappointment = new ArrayList();

            DBHelper objDBHelper = new DBHelper(strTrialName);
            IDbConnection dconCalendar = objDBHelper.GetConnObject();
            IDataReader drdrDetails = null;
            string lstrSqlQuery = string.Empty;
            Regex re = new Regex(@"!~`!");
            try
            {
                string ftzdiff = Convert.ToString(Session["TimeDiffGMT"]);
                date = hinhDate.Value;
                DateTime StartEventDate;
                
                if (DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    lstrSqlQuery = "SELECT to_char(STARTEVENTDATE+(" + ftzdiff + "/24),'hh24:mi') as STARTTIME,DURATION,EVENTNAME,TO_CHAR(STARTEVENTDATE,'hh:mm'),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, (STARTEVENTDATE+" + ftzdiff + "/24) as STARTEVENTDATE FROM CALENDARSCHEDULE ";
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

                    lstrSqlQuery = "SELECT CONVERT(varchar(5),DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE),108) as STARTTIME,DURATION,EVENTNAME,LEFT(right(CONVERT(datetime,STARTEVENTDATE, 109),8),6),EVENTID,TYPE, REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS, DATEADD(mi,(" + ftzdiff + "*60),STARTEVENTDATE) as STARTEVENTDATE  FROM CALENDARSCHEDULE ";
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
                                            if (addtime > 12)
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
                                            if (addtime > 12)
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
                                            if (addtime > 12)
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
                                                meetdetails = "1:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "1:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "1:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "1:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[1] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "2:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "2:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "2:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "2:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[2] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "3:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "3:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "3:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "3:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[3] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[4] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "4:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "5:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "5:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] = meetdetails;

                                            }
                                            else
                                            {
                                                meetdetails = "5:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "5:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "5:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[5] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "6:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "6:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "6:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "6:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[6] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "7:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "7:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "7:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "7:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[7] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "8:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "8:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "8:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "8:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[8] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "9:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "9:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "9:30AM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30AM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "9:30AM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[9] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30AM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                if (addtimef > 12.0)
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
                                                meetdetails = "1:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "1:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "1:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "1:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[13] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "1:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "2:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "2:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "2:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "2:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[14] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "2:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "3:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "3:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "3:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "3:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[15] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "3:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "4:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "5:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "5:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "5:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "5:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[17] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "5:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "6:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "6:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "6:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "6:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[18] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "6:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "7:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "7:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "7:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "7:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[19] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "7:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "8:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "8:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "8:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "8:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[20] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "8:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "9:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "9:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] = meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                                meetdetails = "9:30PM to " + addtimefs + ":30 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30PM to " + addtimefs + ":30 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                        }
                                        else
                                        {
                                            if (addtimef >= 12.0)
                                            {
                                                addtimef -= 12.0f;
                                                addtimefs = addtimef.ToString().Replace(".5", "");
                                                meetdetails = "9:30PM to " + addtimefs + ":00 AM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
                                                App[21] += "!~`!" + meetdetails;
                                            }
                                            else
                                            {
                                                meetdetails = "9:30PM to " + addtimefs + ":00 PM" + "'" + strevent + ";" + strevntid + ";" + meetPrivacyType + ";" + RepFreq;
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
                                users.Add(new UserInfo("00:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("00:00", "00:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("01:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("01:00", "01:00", "", "", "", "", "", "", "", ""));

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
                                users.Add(new UserInfo("02:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("02:00", "02:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("03:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("03:00", "03:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("04:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("04:00", "04:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("05:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("05:00", "05:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("06:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("06:00", "06:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("07:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("07:00", "07:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("08:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("08:00", "08:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("09:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("09:00", "09:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("10:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("10:00", "10:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("11:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("11:00", "11:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("12:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                else
                    users.Add(new UserInfo("12:00", "12:00", "", "", "", "", "", "", "", ""));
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
                                users.Add(new UserInfo("13:00", "01:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("13:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("13:00", "01:00", App[13], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("13:00", "01:00", "", "", "", "", "", "", "", ""));
                if (App[14] != null)
                {
                    MultipleApps = re.Split(App[14].ToString());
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
                                users.Add(new UserInfo("14:00", "02:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("14:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("14:00", "02:00", App[14], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("14:00", "02:00", "", "", "", "", "", "", "", ""));
                if (App[15] != null)
                {
                    MultipleApps = re.Split(App[15].ToString());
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
                                users.Add(new UserInfo("15:00", "03:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("15:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("15:00", "03:00", App[15], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("15:00", "03:00", "", "", "", "", "", "", "", ""));
                if (App[16] != null)
                {
                    MultipleApps = re.Split(App[16].ToString());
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
                                users.Add(new UserInfo("16:00", "04:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("16:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("16:00", "04:00", App[16], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("16:00", "04:00", "", "", "", "", "", "", "", ""));
                if (App[17] != null)
                {
                    MultipleApps = re.Split(App[17].ToString());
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
                                users.Add(new UserInfo("17:00", "05:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("17:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("17:00", "05:00", App[17], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("17:00", "05:00", "", "", "", "", "", "", "", ""));
                if (App[18] != null)
                {
                    MultipleApps = re.Split(App[18].ToString());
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
                                users.Add(new UserInfo("18:00", "06:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("18:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("18:00", "06:00", App[18], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("18:00", "06:00", "", "", "", "", "", "", "", ""));
                if (App[19] != null)
                {
                    MultipleApps = re.Split(App[19].ToString());
                    //if(App[19].IndexOf(",") > 0)
                    if (MultipleApps.Length > 1)
                    {
                        //MultipleApps = App[19].Split(',') ;
                        for (az = 0; az < MultipleApps.Length; az++)
                        {
                            evntid = MultipleApps[az].Split(';');
                            event1 = MultipleApps[az].Split('\'');
                            onlyevnt = event1[1].Split(';');
                            event1[1] = onlyevnt[0];
                            MultipleApps[az] = event1[0];
                            if (az == 0)
                                users.Add(new UserInfo("19:00", "07:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("19:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("19:00", "07:00", App[19], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("19:00", "07:00", "", "", "", "", "", "", "", ""));
                if (App[20] != null)
                {
                    MultipleApps = re.Split(App[20].ToString());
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
                                users.Add(new UserInfo("20:00", "08:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("20:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("20:00", "08:00", App[20], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("20:00", "08:00", "", "", "", "", "", "", "", ""));
                if (App[21] != null)
                {
                    MultipleApps = re.Split(App[21].ToString());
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
                                users.Add(new UserInfo("21:00", "09:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("21:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("21:00", "09:00", App[21], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("21:00", "09:00", "", "", "", "", "", "", "", ""));
                if (App[22] != null)
                {
                    MultipleApps = re.Split(App[22].ToString());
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
                                users.Add(new UserInfo("22:00", "10:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("22:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("22:00", "10:00", App[22], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("22:00", "10:00", "", "", "", "", "", "", "", ""));
                if (App[23] != null)
                {
                    MultipleApps = re.Split(App[23].ToString());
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
                                users.Add(new UserInfo("23:00", "11:00", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                            else
                                users.Add(new UserInfo("23:00", "", MultipleApps[az], event1[1], "g", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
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
                        users.Add(new UserInfo("23:00", "11:00", App[23], event1[1], "", evntid[1], strLoginID, strTrialName, evntid[2], evntid[3]));
                    }
                    event1 = null;
                    evntid = null;
                }
                else
                    users.Add(new UserInfo("23:00", "11:00", "", "", "", "", "", "", "", ""));


                MyRepeater.DataSource = users;
                MyRepeater.DataBind();
            }
            catch (Exception ex)
            {
                //MessageBox.Show("getMeeting :" + ex.Message);
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                dconCalendar.Dispose();
            }
        }

        private void DataGrid1_SelectedIndexChanged(object sender, System.EventArgs e)
        {

        }


        protected void MyRepeater_ItemDataBound(object sender, System.Web.UI.WebControls.RepeaterItemEventArgs e)
        {


            if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
            {

                string strvalue1 = ((LinkButton)e.Item.FindControl("lbtnevntnm")).Text;
                ((ImageButton)e.Item.FindControl("imgDelete")).Attributes.Add("onclick", "return confirm('" + strDeleteAppointment + "')");
                if (strvalue1 == null || strvalue1 == "")
                {
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("Image1")).Visible = false;
                    ((ImageButton)e.Item.FindControl("imgDelete")).Visible = false;

                }
                else
                {
                    ((Panel)e.Item.FindControl("pnl")).CssClass = "CalendarEventBackColor";
                    ((Label)e.Item.FindControl("lblmeet")).CssClass = "CalendarEventBackColor";

                }
                string strvalue2 = ((Label)e.Item.FindControl("lblf")).Text;
                if (strvalue2 == "g")
                    ((Label)e.Item.FindControl("lblmeet")).ForeColor = Color.Red;

                string MeetType = ((Label)e.Item.FindControl("lblType")).Text;
                if (MeetType == "v")
                {
                    ((ImageButton)e.Item.FindControl("imgDelete")).Visible = false;
                    //((LinkButton)e.Item.FindControl("lbtnevntnm")).Enabled=false;
                }
                string repfreq = ((Label)e.Item.FindControl("lblRepeat")).Text;
                if (repfreq.ToUpper() == "Y")
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat")).Visible = true;
                else
                    ((System.Web.UI.WebControls.Image)e.Item.FindControl("imgRepeat")).Visible = false;
            }
        }
        
        protected void MyRepeater_ItemCommand(object source, System.Web.UI.WebControls.RepeaterCommandEventArgs e)
        {
            switch (e.CommandName)
            {
                case "details":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {

                            string eventid = ((Label)e.Item.FindControl("lbleid")).Text;
                            string loginid = ((Label)e.Item.FindControl("lblid")).Text;
                            string trialnm = ((Label)e.Item.FindControl("lbltid")).Text;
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
                                else
                                {
                                    Session["CRFOBJECTID"] = CRFObjectId;
                                    Response.Redirect("~/CRF/CRFDetails.aspx");
                                }
                            }
                            else
                            {
                                strPath = string.Empty;
                                strPath = "Newevent.aspx?PageSelected=Calendar&EVENTID=" + eventid + "&date=" + hinhDate.Value.Trim() + "&PageFrom=d";
                                Response.Redirect(strPath);
                            }
                        }
                        break;
                    }

                case "delApp":
                    {
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {

                            string eventid = ((Label)e.Item.FindControl("lbleid")).Text;
                            string loginid = ((Label)e.Item.FindControl("lblid")).Text;
                            string trialnm = ((Label)e.Item.FindControl("lbltid")).Text;
                            DeleteMeetingStatus(eventid);
                            getMeeting();
                            //Response.Redirect("Newevent.aspx?LOGINID="+ strLoginID +"&EVENTID=" + eventid +"&TRIALNAME=" + strTrialName+"&tzdiff="+ txttzdiff.Value.Trim()); 
                        }
                        break;
                    }
                case "NewApp":
                    {
                        string SelectedAppTime;
                        string lblapptime24;
                        if ((e.Item.ItemType == ListItemType.Item) || (e.Item.ItemType == ListItemType.AlternatingItem))
                        {
                            SelectedAppTime = ((LinkButton)e.Item.FindControl("lbtnAT")).Text.Trim();
                            lblapptime24 = ((Label)e.Item.FindControl("lblapptime24")).Text.Trim();
                            strPath = string.Empty;
                            strPath = "NewMeeting.aspx?PageSelected=Calendar&Mode=N&SelectedAppTime=" + lblapptime24 + "&SelectedAppDate=" + hinhDate.Value.Trim();
                            Response.Redirect(strPath);
                        }
                        break;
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
                SiteCount = objCalendar.GetSubjectInfo(strTrialName, strLoginID, pstrEventId, ref CRFObjectId, ref SubjectId, ref SiteId);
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

        protected void imbPrev_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            DateTime CurDate = Convert.ToDateTime(hinhDate.Value.Trim());
            lblTitle.Text = String.Format("{0:dddd MMMM d, yyyy}", CurDate.AddDays(-1));
            date = String.Format("{0:MM/dd/yyyy}", CurDate.AddDays(-1));
            hinhDate.Value = date;
            getMeeting();
        }

        protected void imbNext_Click(object sender, System.Web.UI.ImageClickEventArgs e)
        {
            DateTime CurDate = Convert.ToDateTime(hinhDate.Value.Trim());
            lblTitle.Text = String.Format("{0:dddd MMMM d, yyyy}", CurDate.AddDays(1));
            date = String.Format("{0:MM/dd/yyyy}", CurDate.AddDays(1));
            hinhDate.Value = date;
            getMeeting();
        }

        protected void cmdCreateAppointment_Click(object sender, EventArgs e)
        {
            Response.Redirect("NewMeeting.aspx?PageSelected=Calendar&Mode=N");
        }
    }
}