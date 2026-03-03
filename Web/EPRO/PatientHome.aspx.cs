//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : PatientHome.aspx.cs
//   CLASS NAME(S)	    : PatientHome
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Oct-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.Epro.Presenters;
using Acceliant.Domain.Epro.Entities;
using EProCommonLib;
using System.Data;
using System.Globalization;
using Acceliant.LogHandler;

namespace Acceliant.EPRO
{
    /// <summary>
    /// This class is used to view the patient dashbord like upcomming visits and new messages.
    /// </summary>
    public partial class PatientHome : EPROBasePage
    {
        private PatientPreseter _patinetPresenter;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Session["pageInfo"] = "pnlPatientHome";
                bool res;
                string trialName = string.Empty;
                string result = string.Empty;
                string errorMsg = string.Empty;
                string loginID = string.Empty;
                string sectionStatus = string.Empty;
                string FolderId = "1";
                lblErrorMsg.Visible = false;
                DataTable dtMessages = new DataTable();
                DataTable dtNewmsg = new DataTable();

                EProCommon objCommon = new EProCommon();

                if (Session["UserName"] != null)
                {
                    loginID = Session["UserName"].ToString();
                }
                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }

                if (Request.QueryString["PwdChangeCancel"] == "true")
                {
                    Session["PwdExpWarning"] = false;
                    Session["PwdExpWarningDays"] = "";
                }

                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                lblDashboard.Text = resources["RES_MENU_DASHBOARD"];
                lblUpComingVisits.Text = resources["RES_LBL_UPCOMINGVISITS"];
                lblCurrentScheduledVisit.Text = resources["RES_LBL_CURRENTSCHEDULEDVISITS"];
                _patinetPresenter = new PatientPreseter();
                Patient patientView = _patinetPresenter.RetrieveProfile(trialName, Session["PatientID"].ToString());
                lbtName.Text = patientView.FirstName + ' ' + patientView.LastName + ' ' + patientView.SurName;
                lblAddress.Text = patientView.Address;
                // Get the messages for the specific user
                res = objCommon.GetEproUserMessages(trialName, loginID, FolderId, ref errorMsg, out dtMessages);
                DataTable dtNewMessages = new DataTable();
                dtNewMessages.Columns.Add("FROMLOGINID");
                dtNewMessages.Columns.Add("MESSAGESUBJECT");

                if (dtMessages.Rows.Count > 0)
                {
                    int msgcount = 0;
                    string msgId = string.Empty;
                    for (int i = 0; i < dtMessages.Rows.Count; i++)
                    {
                        String msgfromID = Convert.ToString(dtMessages.Rows[i]["FROMLOGINID"]);
                        String msgSub = Convert.ToString(dtMessages.Rows[i]["MESSAGESUBJECT"]);
                        String newMsg = Convert.ToString(dtMessages.Rows[i]["ISNEWMESSAGE"]);
                        if (newMsg == "n" && Convert.ToString(dtMessages.Rows[i]["MESSAGEID"]) != msgId)
                        {
                            msgId = Convert.ToString(dtMessages.Rows[i]["MESSAGEID"]);
                            dtNewMessages.Rows.Add(msgfromID, msgSub);
                            msgcount = msgcount + 1;
                        }
                    }
                    if (msgcount > 0)
                    {
                        lblnewMsg.Text = resources["RES_LBL_NEWMESSAGES"] + "(" + msgcount + ")";
                        InboxGrid.DataSource = dtNewMessages;
                        InboxGrid.DataBind();
                    }
                    else
                    {
                        lblInbox.Visible = true;
                        lblInbox.Text = resources["RES_LBL_NONEWMESSAGES"];
                    }
                }
                else
                {
                    lblInbox.Visible = true;
                    lblInbox.Text = resources["RES_LBL_NOMESSAGES"];
                }
                // Get the CRF object for the specific user
                res = objCommon.GetCRFObjectIdForUser(trialName, loginID, ref result, ref errorMsg);
                DataTable dtVisit = new DataTable();

                // Get the all patient visit information
                res = objCommon.GetAllePROVisitInfo(trialName, Convert.ToInt32(result), ref dtVisit, ref errorMsg);
                DataTable dtFutureVisits = new DataTable();
                dtFutureVisits.Columns.Add("VISITDATE", typeof(System.DateTime));
                dtFutureVisits.Columns.Add("VISITNAME", typeof(System.String));
                dtFutureVisits.Columns.Add("SECTIONNAME", typeof(System.String));
                dtFutureVisits.Columns.Add("SECTIONSTATUS", typeof(System.String));
                if (dtVisit.Rows.Count > 0)
                {
                    DataTable visitInfo = new DataTable();

                    int count = 0;
                    DataColumn visitDate = new DataColumn("VISITDATE", typeof(System.DateTime));
                    dtVisit.Columns.Add(visitDate);

                    DateTime currentDateTime = DateTime.Now.Date;

                    for (int i = 0; i < dtVisit.Rows.Count; i++)
                    {
                        DateTime enrolDate;
                        if (dtVisit.Rows[i]["ENROLLMENTDATE"].ToString() == "")
                        {
                            enrolDate = Convert.ToDateTime(dtVisit.Rows[i]["SCREENINGDATE"].ToString());
                        }
                        else
                        {
                            enrolDate = Convert.ToDateTime(dtVisit.Rows[i]["ENROLLMENTDATE"].ToString());
                        }
                        Double numofDays = 0;
                        if (dtVisit.Rows[i]["NUMDAYSFROMENROLLMENT"] != DBNull.Value)
                        {
                            numofDays = Convert.ToDouble(dtVisit.Rows[i]["NUMDAYSFROMENROLLMENT"]);
                        }

                        DateTime vstDate = Convert.ToDateTime(enrolDate.AddDays(numofDays));
                        sectionStatus = Convert.ToString(dtVisit.Rows[i]["SECTIONSTATUS"]);

                        // Comparing next visit date with current date
                        if (sectionStatus == "E" || sectionStatus == "M" || sectionStatus == "" || sectionStatus == "N")
                        {
                            enrolDate.GetDateTimeFormats();
                            dtVisit.Rows[i]["VISITDATE"] = vstDate;
                            dtVisit.Rows[i]["SECTIONSTATUS"] = "Incomplete";
                            count = count + 1;
                            dtFutureVisits.Rows.Add(enrolDate, dtVisit.Rows[i]["VISITNAME"], dtVisit.Rows[i]["SECTIONLABEL"], dtVisit.Rows[i]["SECTIONSTATUS"]);
                        }

                    }
                    if (count > 0)
                    {
                        GridView1.DataSource = dtFutureVisits;
                        GridView1.DataBind();
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = resources["RES_ERRMSG_VISITINFONOTAVAILABLE"];
                    }
                }
                else
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = resources["RES_ERRMSG_VISITINFONOTAVAILABLE"];
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }

    }
}

