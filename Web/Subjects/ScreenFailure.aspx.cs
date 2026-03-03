/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : ScreenFailure.aspx.cs
Type : Forum Interface 
Description : This page is used to disqualify and Reintstate the subjects.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 01-Mar-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Subjects
{
    public partial class ScreenFailure : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";        
        string strInitials = string.Empty;
        string strSiteType = string.Empty;
        string strFromPage = string.Empty;            
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();     
                strTimeZone = Session["USERTIMEZONE"].ToString();
                cmdFail.Attributes.Add("onclick","javascript:return ClientValidation();");
                cmdReinstate.Attributes.Add("onclick","javascript:return ClientValidation();");
                imgAlert.ImageUrl = "../Images/Alert.png";
                imgAlert.Attributes.Add("style", "display:none");
                if (Request.QueryString["SiteType"] != null)
                    strSiteType = Request.QueryString["SiteType"].ToString();

                if (Request.QueryString["FromPage"] != null)
                {
                    strFromPage = Request.QueryString["FromPage"].ToString();
                    hinhFromPage.Value = strFromPage;
                }
                if (!IsPostBack)
                {
                    if (Request.QueryString["CRFObjectID"] != null)
                        hinhCRFObjectID.Value = Request.QueryString["CRFObjectID"].ToString();

                    if (Request.QueryString["ScreeningID"] != null)
                    lblScreeningIDVal.Text = Request.QueryString["ScreeningID"].ToString();

                    if (Request.QueryString["ScreeningID"] != null)
                    lblInitialVal.Text = Request.QueryString["Initials"].ToString();
                        strInitials = lblInitialVal.Text;

                    if (Request.QueryString["VersionID"] != null)
                        hinhVersionID.Value = Request.QueryString["VersionID"].ToString();

                    if (Request.QueryString["Status"] != null)
                        hinhStatus.Value = Request.QueryString["Status"].ToString();
                
                    if (hinhStatus.Value == "S")
                    {
                        cmdReinstate.Visible = false;
                    }
                    else
                    {
                        cmdFail.Visible = false;
                    }                               
                    Localization();
                    CheckOpenQueries();
                    GetAuditList();
                    if (strFromPage == "SubjectList" && hinhStatus.Value == "T")
                    {

                        cmdReinstate.Visible = true;
                        cmdFail.Visible = false;
                    }
                    else if (strFromPage == "SubjectList" && hinhStatus.Value != "T")
                    {
                        cmdReinstate.Visible = false;
                        cmdFail.Visible = true;
                    }
                }           
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;                     
            try
            {
                string[] strarrResourceId = new string[23];
                strarrResourceId[0] = "RES_SCREENFAIL_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_SCREENINGID";
                strarrResourceId[2] = "RES_LBL_INITIALS";
                strarrResourceId[3] = "RES_LBL_AUDIT";
                strarrResourceId[4] = "RES_LBL_USER";
                strarrResourceId[5] = "RES_LBL_ACTION";
                strarrResourceId[6] = "RES_LBL_DATEANDTIME";
                strarrResourceId[7] = "RES_LBL_RPTREASON";
                strarrResourceId[8] = "RES_SCREENFAIL_FAIL";
                strarrResourceId[9] = "RES_LBL_REINSTATE";
                strarrResourceId[10] = "RES_LBL_CANCEL";
                strarrResourceId[11] = "RES_MSG_VISRENAME_ALERT_INPREASON";
                strarrResourceId[12] = "RES_SCREENFAIL_ALRT_RSNVLDTION";
                strarrResourceId[13] = "RES_SCREENFAIL_ALRT_CLSACT_I";
                strarrResourceId[14] = "RES_SCREENFAIL_ALRT_CLSACT_II";
                strarrResourceId[15] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[16] = "RES_LBL_SUBJECT";
                strarrResourceId[17] = "RES_LBL_REINSTATED";
                strarrResourceId[18] = "RES_MSG_RESTOREDQUERY";
                strarrResourceId[19] = "RES_LBL_QUERYCLOSED";
                strarrResourceId[20] = "RES_AUDIT_QUERYCLOSESCREENINGFAIL";
                strarrResourceId[21] = "RES_AUDIT_QUERYRESTOREDSUBJECTREINSTATE";
                strarrResourceId[22] = "RES_LBL_SCREENFAILURE";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();  
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblScreening.Text = "- "+ dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " :";
                lblInitial.Text = " |"+dtblResources.Rows[2]["RESOURCEVALUE"].ToString()+" :";
                dbgAuditList.Columns[0].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgAuditList.Columns[1].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                dbgAuditList.Columns[2].HeaderText = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + "( " + strTimeZone + " )";
                dbgAuditList.Columns[3].HeaderText = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblResonHeading.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdFail.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdReinstate.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[11]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                hinhAlertMsg.Value = dtblResources.Rows[13]["RESOURCEVALUE"].ToString() + dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_REINSTATED"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_RESTOREDQUERY"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_QUERYCLOSED"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["RES_AUDIT_QUERYCLOSESCREENINGFAIL"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_AUDIT_QUERYRESTOREDSUBJECTREINSTATE"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                //vsumMessage.HeaderText = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                dbgAuditList.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                dbgAuditList.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                dbgAuditList.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                dbgAuditList.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["RES_LBL_SCREENFAILURE"] = Convert.ToString(dtblResources.Rows[22]["RESOURCEVALUE"]);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();               
            }
        }
        private void CheckOpenQueries()
        {
            DataTable dtblOpenQueries = null;         
            try
            {
                Query objQuery = new Query();
                dtblOpenQueries = new DataTable();   
                objQuery.GetOpenQueriesForSubject(strTrialName, hinhCRFObjectID.Value, strSiteType, ref dtblOpenQueries);
                int intResult = dtblOpenQueries.Rows.Count;                
                if (intResult > 0)
                {
                    hinhHasQueries.Value = "1";
                }
                else
                {
                    hinhHasQueries.Value = "0";
                }
            }
            catch (Exception ExCheckOpenQueries)
            {
                AccLogHandler.LogException(strTrialName, ExCheckOpenQueries);
            }
            finally
            {
               if(dtblOpenQueries!=null)
                    dtblOpenQueries.Dispose();
            }
        }
        private void GetAuditList()
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblAuditList = null;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT A.FIRSTNAME,A.LASTNAME, B.LOGINID,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {                    
                    strQuery.Append("TO_CHAR(B.TIMESTAMP, 'DD-MON-YYYY hh24:mi:ss') AS DATEANDTIME, ");                
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("CONVERT(VARCHAR,B.TIMESTAMP, 108) + ' ' + CONVERT(VARCHAR,B.TIMESTAMP, 108) AS DATEANDTIME, ");
                }
                strQuery.Append("B.DESCRIPTION, B.COMMENTS FROM CTUSER A, CRFAUDITTRAILS B WHERE A.LOGINID = B.LOGINID AND B.CRFOBJECTID = ");
                strQuery.Append("'" + hinhCRFObjectID.Value + "'");
                strQuery.Append("AND B.VISITID IS NULL AND B.SECTIONID IS NULL AND B.FIELDID IS NULL AND B.ACTIONTYPE IN ('F','R') ORDER BY B.TIMESTAMP DESC");

                DBHelper objDBHelper = new DBHelper(strTrialName);
                dtblAuditList = new DataTable();
                dtblAuditList = objDBHelper.FillDataTable(strQuery.ToString());
                dbgAuditList.DataSource = dtblAuditList;
                dbgAuditList.DataBind(); 
            }
            catch(Exception ExAuditList)
            {
                AccLogHandler.LogException(strTrialName, ExAuditList);
            }
            finally
            {
                if (dtblAuditList != null)
                    dtblAuditList.Dispose();                
            }
        }
        protected void dbgAuditList_RowDataBound(object sender, GridViewRowEventArgs e)
        {            
            try
            {                
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblUser = (Label)e.Row.Cells[0].FindControl("lblUser");
                    Label lblAction = (Label)e.Row.Cells[1].FindControl("lblAction");
                    Label lblTimeStamp = (Label)e.Row.Cells[2].FindControl("lblTimeStamp");
                    Label lblComments = (Label)e.Row.Cells[3].FindControl("lblComments");                    

                    lblUser.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME")) + " ( " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID")) + " )";
                    lblAction.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                    lblTimeStamp.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DATEANDTIME")) + " " + strTimeZone;
                    lblComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch (Exception ExdbgAuditListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgAuditListRowDataBound);
            }
            finally
            {               
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        protected void cmdFail_Click(object sender, EventArgs e)
        {
            bool blnFail= InsertStatus();
            if (blnFail == true)
            {
               NavigateToList();
            }
        }
        protected void cmdReinstate_Click(object sender, EventArgs e)
        {
            bool blnReinstate = InsertStatus();
            if (blnReinstate == true)
            {               
               NavigateToList();                
            }
        }
        private bool InsertStatus()
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            string strActionType = string.Empty;
            string strDescription = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            DataTable dtblQuery = new DataTable();            
            string strFinalStatus = string.Empty;
            bool blnReturn=false;
            string strSubjectStatus = string.Empty;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                AuditTrails objAuditTrials = new AuditTrails();
                Query objQuery = new Query();
                if (hinhStatus.Value == "S")
                {
                    strFinalStatus = objQuery.GetFinalQueryStatus(strTrialName, strSiteType, objDBHelper);
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS,STATUS='F' WHERE QUERYMASTER.QUERYID IN ");
                    strQuery.Append("(SELECT QD.QUERYID FROM QUERYDETAILS QD, QUERYMASTER QM WHERE QD.CRFOBJECTID ='" + hinhCRFObjectID.Value + "'");
                    strQuery.Append("AND QM.STATUS NOT IN ('" + strFinalStatus + "') AND QM.QUERYID = QD.QUERYID)");
                    int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                    strQuery.Length = 0;
                    strQuery.Append("SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID ='" + hinhCRFObjectID.Value + "'");
                    dtblQuery = objDBHelper.FillDataTable(strQuery.ToString());

                    for (int intQry = 0; intQry < dtblQuery.Rows.Count; intQry++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES( ");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "'), ");
                        strQuery.Append("'" + dtblQuery.Rows[intQry]["QUERYID"].ToString() + "',");
                        strQuery.Append("'" + Convert.ToString(ViewState["RES_AUDIT_QUERYCLOSESCREENINGFAIL"]) + "','" + Convert.ToString(ViewState["RES_LBL_QUERYCLOSED"]) + "','" + strLoginID + "')");
                        int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }

                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CRFDATA SET STATUS='T',PREVSTATUS = STATUS,PREVSUBJECTSTATUS=SUBJECTSTATUS,SUBJECTSTATUS='Screen Failure' WHERE CRFOBJECTID = '" + hinhCRFObjectID.Value + "'");
                    int intResult2 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strActionType = "F";
                    strDescription = "RES_LBL_DISQUALIFIED";
                    strSubjectStatus = "Screen Failure";
                }
                else if (hinhStatus.Value == "T")
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE QUERYMASTER SET STATUS = PREVSTATUS, PREVSTATUS = 'F'  WHERE QUERYID IN ");
                    strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + hinhCRFObjectID.Value);
                    strQuery.Append(")");
                    int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);


                    // Insert into Query Auditrail table - QUERYTRAILS
                    strQuery.Length = 0;
                    strQuery.Append("(SELECT DISTINCT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID = " + hinhCRFObjectID.Value);
                    strQuery.Append(")");
                    dtblQuery = objDBHelper.FillDataTable(strQuery.ToString());
                    foreach (DataRow dRow in dtblQuery.Rows)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES(");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS')");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "')");

                        strQuery.Append(",'" + dRow["QUERYID"].ToString() + "',");
                        strQuery.Append("'" + Convert.ToString(ViewState["RES_AUDIT_QUERYRESTOREDSUBJECTREINSTATE"]) + "',");
                        strQuery.Append("'" + Convert.ToString(ViewState["RES_MSG_RESTOREDQUERY"]) + "',");
                        strQuery.Append("'" + strLoginID + "')");
                        objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                    }
                    if (strFromPage == "SubjectList")
                    {
                        strQuery.Length = 0;
                        strQuery.Append("UPDATE CRFDATA SET STATUS='Q',SUBJECTSTATUS=PREVSUBJECTSTATUS,PREVSUBJECTSTATUS = 'Screen Failure' WHERE CRFOBJECTID = '" + hinhCRFObjectID.Value + "'");
                    }
                    else
                    {
                        strQuery.Length = 0;
                        strQuery.Append("UPDATE CRFDATA SET STATUS='S',SUBJECTSTATUS=PREVSUBJECTSTATUS,PREVSUBJECTSTATUS = 'Screen Failure' WHERE CRFOBJECTID = '" + hinhCRFObjectID.Value + "'");
                    }
                    int intResult3 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strActionType = "R";
                    strDescription = "RES_LBL_REINSTATED";
                    strSubjectStatus = "Screening";
                }
                if (strFromPage == "SubjectList" && hinhStatus.Value != "T")
                {
                    strFinalStatus = objQuery.GetFinalQueryStatus(strTrialName, strSiteType, objDBHelper);
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE QUERYMASTER SET PREVSTATUS = STATUS,STATUS='F' WHERE QUERYMASTER.QUERYID IN ");
                    strQuery.Append("(SELECT QD.QUERYID FROM QUERYDETAILS QD, QUERYMASTER QM WHERE QD.CRFOBJECTID ='" + hinhCRFObjectID.Value + "'");
                    strQuery.Append("AND QM.STATUS NOT IN ('" + strFinalStatus + "') AND QM.QUERYID = QD.QUERYID)");
                    objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                    strQuery.Length = 0;
                    strQuery.Append("SELECT QUERYID FROM QUERYDETAILS WHERE CRFOBJECTID ='" + hinhCRFObjectID.Value + "'");
                    dtblQuery = objDBHelper.FillDataTable(strQuery.ToString());

                    for (int intQry = 0; intQry < dtblQuery.Rows.Count; intQry++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO QUERYTRAILS (TIMESTAMP, QUERYID, DESCRIPTION, COMMENTS, LOGINID) VALUES( ");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append("convert(datetime,'" + strUTCDateTime + "'), ");
                        strQuery.Append("'" + dtblQuery.Rows[intQry]["QUERYID"].ToString() + "',");
                        strQuery.Append("'" + Convert.ToString(ViewState["RES_AUDIT_QUERYCLOSESCREENINGFAIL"]) + "','" + Convert.ToString(ViewState["RES_LBL_QUERYCLOSED"]) + "','" + strLoginID + "')");
                        int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    }

                    strQuery.Length = 0;
                    strQuery.Append("UPDATE CRFDATA SET STATUS='T',PREVSTATUS = STATUS,PREVSUBJECTSTATUS=SUBJECTSTATUS,SUBJECTSTATUS='Screen Failure' WHERE CRFOBJECTID = '" + hinhCRFObjectID.Value + "'");
                    int intResult2 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                    strActionType = "F";
                    strDescription = "RES_LBL_DISQUALIFIED";
                    strSubjectStatus = "Screen Failure";
                }

                objAuditTrials.LogCRFAuditTrails(strTrialName, strLanguage, hinhCRFObjectID.Value, "", "", "", "", hinhVersionID.Value, strLoginID, strActionType, "Desktop", "", "", strDescription, txtResonValue.Text, objDBHelper, dtrUpdate);
                dtrUpdate.Commit();
                blnReturn = true;
            }
            catch (Exception ExInsertStatus)
            {
                blnReturn = false;
                if (dtrUpdate != null)
                    dtrUpdate.Rollback();
                AccLogHandler.LogException(strTrialName, ExInsertStatus);
            }
            return blnReturn;
        }        
        private void NavigateToList()
        {
            Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
        }
    }
}