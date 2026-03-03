/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Calendar
File Name : InvitedMeetings.aspx.cs
Type : User Interface 
Description : This class is used to list the invited meetings
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jan-2013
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
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
namespace Acceliant.Calendar
{
    public partial class InvitedMeetings : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        string strSearchValue = string.Empty;
        string strSearchDisp = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strAllLocalized = string.Empty;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                Initialize();
                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    if (strSearchValue != "" && strSearchValue.ToUpper() != "ALL")
                    {
                        strAdditionalWhereCondition = " where IsActive in (" + strSearchValue + ") ";
                        ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
                    }
                    ViewState["SortExpression"] = "meetingdate ASC";
                    GetMeetingList(1);
                    dbgMeetingList.Attributes["SortExpression"] = "meetingdate- ASC,";
                }
                GridViewRow gvRow = dbgMeetingList.HeaderRow;
                TextBox txtUserName = null;
                if (gvRow != null)
                {
                    txtUserName = (TextBox)gvRow.Cells[2].FindControl("txtUserName");
                    cmdFilter.Attributes.Add("onclick", "javascript:return ValidateSearch('" + txtUserName.ClientID + "','" + ViewState["MsgUserSearchNoSpecialChars"].ToString() + "')");
                }
                cmdAccept.Attributes.Add("onclick", "javascript:return ValidateAccept('" + Convert.ToString(ViewState["RES_MSG_NOMEETINGSTOACCEPT"]) + "','" + ViewState["RES_MSG_SELECTANYMEETINGTOACCEPT"].ToString() + "','" + ViewState["RES_MSG_WANTTOACCEPTSELECTEDMEETING"].ToString() + "')");
                cmdDecline.Attributes.Add("onclick", "javascript:return ValidateReject('" + Convert.ToString(ViewState["RES_MSG_NOMEETINGTOREJECT"]) + "','" + ViewState["RES_MSG_SELECTANYMEETINGTOREJECT"].ToString() + "','" + ViewState["RES_MSG_WANTTOREJECTSELECTEDMEETING"].ToString() + "')");
            }

            catch (Exception ExPageLoadUserList)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoadUserList);
            }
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
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                DelMethodWithParam delParam = new DelMethodWithParam(GetMeetingList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                if (Convert.ToString(Request["SearchValue"]) != null)
                    strSearchValue = Convert.ToString(Request["SearchValue"]);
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
            int i = 0;
            try
            {
                string[] strarrResourceId = new string[6];
                strarrResourceId[0] = "RES_MSG_NOMEETINGSTOACCEPT";
                strarrResourceId[1] = "RES_MSG_SELECTANYMEETINGTOACCEPT";
                strarrResourceId[2] = "RES_MSG_WANTTOACCEPTSELECTEDMEETING";
                strarrResourceId[3] = "RES_MSG_NOMEETINGTOREJECT";
                strarrResourceId[4] = "RES_MSG_SELECTANYMEETINGTOREJECT";
                strarrResourceId[5] = "RES_MSG_WANTTOREJECTSELECTEDMEETING";
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["RES_MSG_NOMEETINGSTOACCEPT"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTANYMEETINGTOACCEPT"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_WANTTOACCEPTSELECTEDMEETING"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_NOMEETINGTOREJECT"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SELECTANYMEETINGTOREJECT"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_WANTTOREJECTSELECTEDMEETING"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();

                string[] strarrWildCardmsgResourceId = { "RES_LBL_USERNAMESEARCHRESULT", "RES_LBL_WILDCARDSEARCHEX", "RES_LBL_ANASTERIK", "RES_LBL_ALLUSERNAMESSTRNGWITHAN" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrWildCardmsgResourceId);
                for (i = 0; i < dtblResources.Rows.Count; i++)
                {
                    lblUserNameSearchResult.Text = lblUserNameSearchResult.Text + " " + dtblResources.Rows[i]["RESOURCEVALUE"].ToString();
                }
                lblUserNameSearchResult.Text.Trim();
                dtblResources.Rows.Clear();
                string[] strarrButtonResourceId = { "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_ACCEPT", "RES_LBL_DECLINE", "RES_MSG_USERSEARCHNOSPECIALCHARS", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_LBL_NEWINVITATIONS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrButtonResourceId);
                cmdFilter.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdAccept.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdDecline.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["MsgUserSearchNoSpecialChars"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgMeetingList.EmptyDataText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["MeetingList"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_TITLE", "RES_LBL_SENDER", "RES_LBL_STARTDATE", "RES_LBL_STARTTIME", "RES_LBL_DURATION", "RES_LBL_HRS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["RES_LBL_TITLE"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SENDER"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STARTDATE"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_STARTTIME"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DURATION"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString()+"("+dtblResources.Rows[5]["RESOURCEVALUE"].ToString()+")";
                #endregion "Grid Header Localization"
            }
            catch(Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if(dtblResources!=null)
                    dtblResources.Dispose();
                if(objGlobalization!=null)
                    objGlobalization = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetMeetingList
        Description : This Method is used to get group list
        Author : GOWRISHANKAR S
        Arguments : pIntCurrentPage
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetMeetingList(int pIntCurrentPage)
        {
            DataTable dtblMeetings = new DataTable();
            string strResourceDesc = string.Empty;
            GlobalizationManager objGlobalization = null;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            CoreLibrary.Calendar objCalendar = null;
            try
            {
                objGlobalization = new GlobalizationManager();
                objCalendar = new CoreLibrary.Calendar();
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                intEndNum = intStartNum + intRecPerPage - 1;
                dtblMeetings = objCalendar.GetMeetingList(strTrialName, ViewState["AdditionalWhereCondition"].ToString(), ViewState["SortExpression"].ToString(), intStartNum, intEndNum, ref intTotalRecords, strLoginID, pdbltzdiff.ToString());
                lblListHeading.Text = Convert.ToString(ViewState["MeetingList"]) +" (" + intTotalRecords.ToString() + ")";
                //lblUsersFound.Text = Convert.ToString(ViewState["UsersFound"]) + " : " + intTotalRecords.ToString();
                ctlCustomPaging.intTotalRecords = intTotalRecords;
                if (intTotalRecords == 0)
                {
                    cmdAccept.Visible = false;
                    cmdDecline.Visible = false;
                }
                else
                {
                    cmdAccept.Visible = true;
                    cmdDecline.Visible = true;
                }
                dbgMeetingList.DataSource = dtblMeetings;
                dbgMeetingList.DataBind();
            }
            catch (Exception ExGetUserList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetUserList);
            }
            finally
            {
                dtblMeetings.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Reset
        Description : This Method is used to reset the selection
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Reset()
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            ViewState["txtTitle"] = string.Empty;
            ViewState["txtUserName"] = string.Empty;
            GetMeetingList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : FilterMeetings
        Description : This Method is used to filter the user list
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void FilterMeetings()
        {
            strAdditionalWhereCondition = string.Empty;
            string strSearchText = string.Empty;
            string strStatus = string.Empty;
            GridViewRow gvRow = dbgMeetingList.HeaderRow;
            if (gvRow != null)
            {
                TextBox txtTitle = (TextBox)gvRow.Cells[1].FindControl("txtTitle");
                TextBox txtUserName = (TextBox)gvRow.Cells[2].FindControl("txtUserName");
                if (txtUserName.Text.Trim() != string.Empty)
                {
                    strSearchText = txtUserName.Text.Replace('*', '%');
                    strAdditionalWhereCondition = " and upper(senderloginid) like upper('" + strSearchText + "') ";
                }
                if (txtTitle.Text.Trim() != string.Empty)
                {
                    strSearchText = txtTitle.Text.Replace('*', '%');
                    strAdditionalWhereCondition = strAdditionalWhereCondition + " and upper(meetingtitle) like upper('" + strSearchText + "') ";
                }
            }
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetMeetingList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void dbgMeetingList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            GlobalizationManager objGlobalization = null;
            int intDuration = 0;
            DBHelper objDBHelper = null;
            User objUser = new User();
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                objGlobalization = new GlobalizationManager();
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    CheckBox chkHeader = (CheckBox)e.Row.Cells[0].FindControl("chkHeader");
                    ViewState["chkHeader"] = chkHeader.ClientID;
                    chkHeader.Attributes.Add("onclick", "javascript:HeaderClick('" + chkHeader.ClientID + "','" + dbgMeetingList.ClientID + "');");

                    LinkButton lkbMeetingTitle = (LinkButton)e.Row.Cells[1].FindControl("lkbMeetingTitle");
                    LinkButton lkbSenderLoginId = (LinkButton)e.Row.Cells[2].FindControl("lkbSenderLoginId");
                    LinkButton lkbMeetingDate = (LinkButton)e.Row.Cells[3].FindControl("lkbMeetingDate");
                    LinkButton lkbStartTime = (LinkButton)e.Row.Cells[4].FindControl("lkbStartTime");
                    LinkButton lkbDuration = (LinkButton)e.Row.Cells[5].FindControl("lkbDuration");

                    lkbMeetingTitle.Text = ViewState["RES_LBL_TITLE"].ToString();
                    lkbSenderLoginId.Text = ViewState["RES_LBL_SENDER"].ToString();
                    lkbMeetingDate.Text = ViewState["RES_LBL_STARTDATE"].ToString();
                    lkbStartTime.Text = ViewState["RES_LBL_STARTTIME"].ToString();
                    lkbDuration.Text = ViewState["RES_LBL_DURATION"].ToString();

                    TextBox txtTitle = (TextBox)e.Row.Cells[1].FindControl("txtTitle");
                    TextBox txtUserName = (TextBox)e.Row.Cells[2].FindControl("txtUserName");

                    txtTitle.Text = Convert.ToString(ViewState["txtTitle"]);
                    txtUserName.Text = Convert.ToString(ViewState["txtUserName"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    chkSelect.Attributes.Add("onclick", "javascript:return ChildClick('" + chkSelect.ClientID + "','" + Convert.ToString(ViewState["chkHeader"]) + "','" + dbgMeetingList.ClientID + "')");
                    HyperLink lnkMeetingTitle = (HyperLink)e.Row.Cells[0].FindControl("lnkMeetingTitle");
                    HiddenField hinhMeetingId = (HiddenField)e.Row.Cells[1].FindControl("hinhMeetingId");
                    HiddenField hinhSenderLoginId = (HiddenField)e.Row.Cells[1].FindControl("hinhSenderLoginId");
                    Label lblSenderLoginId = (Label)e.Row.Cells[2].FindControl("lblSenderLoginId");
                    Label lblMeetingDate = (Label)e.Row.Cells[3].FindControl("lblMeetingDate");
                    Label lblStartTime = (Label)e.Row.Cells[4].FindControl("lblStartTime");
                    Label lblDuration = (Label)e.Row.Cells[5].FindControl("lblDuration");

                    lnkMeetingTitle.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "meetingtitle"));
                    hinhMeetingId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "meetingid"));
                    hinhSenderLoginId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "senderloginid"));
                    lblSenderLoginId.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "senderloginid"));
                    lblMeetingDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "meetingdate"));
                    lblStartTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "starttime"));
                    intDuration = Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "duration"));
                    lblDuration.Text = String.Format("{0:00}", intDuration / 60) + ":" + String.Format("{0:00}", intDuration % 60);
                    //lblDuration.Text = (string)DataBinder.Eval(e.Row.DataItem, "duration");
                    lnkMeetingTitle.NavigateUrl = "NewmeetingDetail.aspx?LOGINID="+ strLoginID + "&TRIALNAME=" + strTrialName + "&MEETINGID=" + hinhMeetingId.Value;
                }
            }
            catch (Exception ExdbgMeetingListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgMeetingListRowDataBound);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }

        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            FilterMeetings();
        }

        protected void cmdAccept_Click(object sender, EventArgs e)
        {
            AcceptDeclineMeeting(2);
            FilterMeetings();          
        }

        protected void cmdDecline_Click(object sender, EventArgs e)
        {
            AcceptDeclineMeeting(3);
            FilterMeetings();
        }

        private void AcceptDeclineMeeting(int pintType)
        {
            string strMeetingId = string.Empty;
            bool blnSend = false;
            string strQuery = string.Empty;
            int intExeucteResult = 0;
            DBHelper objDBHelper = null;
            IDbConnection dconMail = null;
            IDataReader drdrMail = null;
            int lintEventId = 0;
            int lintNewMsgId = 0;
            string lstrUTCDateTime = string.Empty;
            GlobalizationManager objGlobalization = null;
            string lstrResourceDesc = string.Empty;
            string lstrSendLoginId = "SYSTEM";
            string lstrMsgSubject = string.Empty;
            string lstrMailBodyAccept = string.Empty;
            string lstrMailBodyDeclined = string.Empty;
            StringBuilder lstrMsgBody = new StringBuilder();
            try
            {
                objGlobalization = new GlobalizationManager();
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                dconMail = objDBHelper.GetConnObject();
                foreach (GridViewRow dbgRow in dbgMeetingList.Rows)
                {
                    strMeetingId = ((HiddenField)dbgRow.FindControl("hinhMeetingId")).Value;
                    blnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;
                    if (blnSend)
                    {
                        if (pintType == 2)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery = "SELECT EVENTID.NEXTVAL FROM DUAL";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery = "SELECT NEXT VALUE FOR EVENTID";
                            lintEventId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                            strQuery = "INSERT INTO CALENDARSCHEDULE(EVENTID,LOGINID,EVENTNAME,SENDERLOGINID,TYPE,STARTEVENTDATE,STARTTIME,DURATION,EVENTDESCRIPTION, ";
                            strQuery = strQuery + "REPEATFREQUENCY,REPEATFREQUENCYTIMEUNITS,REPEATUNTILDATE,REMINDTIME,MEETINGID,ISDELETED) ";
                            strQuery = strQuery + "SELECT " + lintEventId.ToString() + ",'" + strLoginID + "',CALENDARSCHEDULE.EVENTNAME,CALENDARSCHEDULE.SENDERLOGINID,CALENDARSCHEDULE.TYPE,CALENDARSCHEDULE.STARTEVENTDATE, ";
                            strQuery = strQuery + "CALENDARSCHEDULE.STARTTIME,CALENDARSCHEDULE.DURATION,CALENDARSCHEDULE.EVENTDESCRIPTION,CALENDARSCHEDULE.REPEATFREQUENCY, ";
                            strQuery = strQuery + "CALENDARSCHEDULE.REPEATFREQUENCYTIMEUNITS, CALENDARSCHEDULE.REPEATUNTILDATE,CALENDARSCHEDULE.REMINDTIME,CALENDARSCHEDULE.MEETINGID, ";
                            strQuery = strQuery + "CALENDARSCHEDULE.ISDELETED FROM CALENDARSCHEDULE ";
                            strQuery = strQuery + "INNER JOIN MEETINGMASTER ON MEETINGMASTER.MEETINGID =  CALENDARSCHEDULE.MEETINGID ";
                            strQuery = strQuery + "AND MEETINGMASTER.SENDERLOGINID = CALENDARSCHEDULE.LOGINID ";
                            strQuery = strQuery + "WHERE CALENDARSCHEDULE.MEETINGID = " + strMeetingId + " ";
                            intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                        }

                        strQuery = "UPDATE MEETINGDETAILS SET ACCEPTANCESTATUS = " + pintType.ToString() + " WHERE MEETINGID IN(" + strMeetingId + ") AND INVITEELOGINID = '" + strLoginID + "'";
                        intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                        strQuery = "SELECT SENDERLOGINID, MEETINGTITLE, ";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery = strQuery + "TO_CHAR(MEETINGDATE,'MM/DD/YYYY HH24:MI:SS') || '(GMT)' as MEETINGDATE ";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery = strQuery + "CONVERT(varchar,meetingdate,101) + ' ' +  CONVERT(varchar,meetingdate,108) + '(GMT)' as MEETINGDATE ";
                        strQuery = strQuery + " FROM MEETINGMASTER WHERE MEETINGID = '" + strMeetingId + "'";
                        drdrMail = objDBHelper.ExecuteDataReader(strQuery, dconMail);
                        while (drdrMail.Read())
                        {
                            if (pintType == 2)
                            {
                                lstrMsgSubject = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MEETINGISACCEPTED", ref lstrResourceDesc); //"Meeting is accepted";

                                lstrMailBodyAccept = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FOLLOWINGMEETINGISACCEPTED", ref lstrResourceDesc) + "\n";
                                lstrMsgBody.Append(lstrMailBodyAccept);
                            }
                            else
                            {
                                lstrMsgSubject = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MEETINGISDECLINED", ref lstrResourceDesc); //"Meeting is declined";
                                lstrMailBodyDeclined = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FOLLOWINGMEETINGDECLINED", ref lstrResourceDesc) + "\n";
                                lstrMsgBody.Append(lstrMailBodyDeclined);
                            }
                            lstrMsgBody.Append(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_BY", ref lstrResourceDesc) + ": " + drdrMail[0] + "\n");
                            lstrMsgBody.Append(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MEETING", ref lstrResourceDesc) + ": " + drdrMail[1] + "\n");
                            lstrMsgBody.Append(objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_STARTDATETIME", ref lstrResourceDesc) + ": " + lstrUTCDateTime + "\n");

                            #region "Mail entry"
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery = "SELECT MESSAGEIDSEQ.NEXTVAL FROM DUAL";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery = "SELECT NEXT VALUE FOR MESSAGEIDSEQ";
                            lintNewMsgId = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                            strQuery = "INSERT  INTO MESSAGES (MESSAGEID,DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,ISSMTPMESSAGE,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO) VALUES('" + lintNewMsgId + "',";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery = strQuery + " TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS') ";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery = strQuery + " Convert(Datetime,'" + lstrUTCDateTime + "',110) ";
                            strQuery = strQuery + ",'" + lstrMsgSubject + "','" + lstrMsgBody.ToString() + "','n','n','" + lstrSendLoginId + "','null','0','null','0','0')";
                            intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                            strQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED) VALUES('" + drdrMail[0] + "','1','1','" + lintNewMsgId + "','" + drdrMail[0] + "','" + lstrSendLoginId + "','" + lstrMsgSubject + "',";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery = strQuery + " TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS') ";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery = strQuery + " Convert(Datetime,'" + lstrUTCDateTime + "',110),Convert(Datetime,'" + lstrUTCDateTime + "',110) ";
                            strQuery  = strQuery  +",'n','n','n','0')";
                            intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                            strQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMsgId + "','1','" + drdrMail[0] + "','nil','t')";
                            intExeucteResult = Convert.ToInt32(objDBHelper.ExecuteNonQuery(strQuery));
                            #endregion "Mail entry"
                        }
                        drdrMail.Close();
                    }
                }
            }
            catch (Exception ExDeclineMeeting)
            {
                AccLogHandler.LogException(strTrialName, ExDeclineMeeting);
            }
            finally
            {
                if (dconMail!=null)
                    dconMail.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }

        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgMeetingList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : GOWRISHANKAR S
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string GetSortExpression(GridView dbgView, GridViewSortEventArgs e)
        {
            string[] sortColumns = null;
            string sortAttribute = dbgView.Attributes["SortExpression"];
            //Check to See if we have an existing Sort Order already in the Grid.	
            //If so get the Sort Columns into an array
            if (sortAttribute != String.Empty)
            {
                sortColumns = sortAttribute.Split(",".ToCharArray());
            }
            //if User clicked on the columns in the existing sort sequence.
            //Toggle the sort order or remove the column from sort appropriately
            if (sortAttribute.IndexOf(e.SortExpression) > 0 || sortAttribute.StartsWith(e.SortExpression))
                sortAttribute = ModifySortExpression(sortColumns, e.SortExpression);
            else
                sortAttribute = e.SortExpression + " ASC,";
            dbgView.Attributes["SortExpression"] = sortAttribute;
            return sortAttribute;
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortedData
        Description : This Method is used to display sorted data for the user list
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetMeetingList(1);
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortExpressions
        Returns : string
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private string ModifySortExpression(string[] sortColumns, string pstrSortExpressions)
        {
            string ascSortExpression = String.Concat(pstrSortExpressions, " ASC");
            string descSortExpression = String.Concat(pstrSortExpressions, " DESC");
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (ascSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = descSortExpression;
                else if (descSortExpression.Equals(sortColumns[i]))
                    sortColumns[i] = ascSortExpression;
            }
            return String.Join(",", sortColumns).Replace(",,", ",").TrimStart(",".ToCharArray());
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SearchSortExpression
        Description : This Method is used to Search in the sort expression
        Author : GOWRISHANKAR S
        Arguments : string array sortColumns, pstrSortColumn, pstrSortOrder, pintSortOrderNo
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SearchSortExpression(string[] sortColumns, string pstrSortColumn, out string pstrSortOrder, out int pintSortOrderNo)
        {
            pstrSortOrder = "";
            pintSortOrderNo = -1;
            for (int i = 0; i < sortColumns.Length; i++)
            {
                if (sortColumns[i].StartsWith(pstrSortColumn))
                {
                    pintSortOrderNo = i + 1;
                    pstrSortOrder = sortColumns[i].Substring(pstrSortColumn.Length).Trim();
                }
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : DisplaySortOrderImages
        Description : This Method is used to show sorted order image
        Author : GOWRISHANKAR S
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            try
            {
                CoreLibrary.Common objCommon = new Common();
                objCommon.DisplaySortOrderImages(pstrSortExpression, dbgRow);
            }
            catch (Exception ExDisplaySortOrderImages)
            {
                AccLogHandler.LogMessage(strTrialName, ExDisplaySortOrderImages.ToString());
            }
        }
        #endregion "Sorting Methods"
    }
}