/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : JobList.aspx.cs
Type : Forum Interface 
Description : This page is used to display the jobs
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 06-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version  Date           Author          Change Description
0.01    12-Aug-2013     SaranyaDevi     Code Review comments fixed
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
using System.Net;
using System.Xml;

namespace Acceliant.Coding
{
    public partial class JobList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intStartNum = 0;
        int intEndNum = 0;
        int intRecPerPage = 0;
        int intCurrentPage = 1;
        string strSearchValue = string.Empty;
        string strCodingSearchValue = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strAdditionalWhereCondition = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";

        string strPacePath = string.Empty;
        string strXMLRequest = string.Empty;
        string strXMLPaceResponse = string.Empty;
        string filecontent = string.Empty;
        string strReponseStatus = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Session["USERTIMEZONE"].ToString();

                DelMethodWithParam delParam = new DelMethodWithParam(GetJobList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    ViewState["AdditionalWhereCondition"] = string.Empty;
                    Localization();
                    ViewState["SortExpression"] = "JOBID ASC";

                    if (strSearchValue == "ALL" || strSearchValue.Trim() == string.Empty)
                        chkAll.Checked = true;

                    if (strCodingSearchValue == "ALL" || strCodingSearchValue.Trim() == string.Empty)
                        ChkCodingAll.Checked = true;
                    if (Request.QueryString["DictID"] != null)
                        hinhDictID.Value = Request.QueryString["DictID"].ToString();

                    dbgJobList.Attributes["SortExpression"] = "JOBID ASC,";

                    bool blnUpdateStatus = UpdateJobStatus();
                    if (blnUpdateStatus == true)
                    {
                        GetJobList(1);
                    }
                }                
            }
            catch (Exception ExCodingMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExCodingMasterPageLoad);
            }
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceID = { "RES_LBL_JOBLIST", "RES_LBL_ENTRIESFOUND", "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_MSG_DELETECODEJOB", "RES_MSG_SUMMARYHEADING", "RES_LBL_DELETEJOB", "RES_SUBCODESTAT_CHK_REV", "RES_SUBCODESTAT_CHK_PROV", "RES_LBL_COMPLETED" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                ViewState["Heading"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblCodingHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["SearchCriteria"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                vsumMessages.HeaderText = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["DeleteMsg"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                chkReview.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                chkProvisional.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                chkCompleted.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();

                string[] strarrGridHeaderResourceId = { "RES_LBL_AUDTERM_JOBID", "RES_TRMLIST_JBNM", "RES_LNK_JOBLST_JBTYPE", "RES_LNK_UPDJBLIST_DTCRTD", "RES_LNK_JOBLST_JBSTAT", "RES_LBL_UPDJBLIST_TRMS", "RES_LBL_JOBLST_CODSTAT", "RES_LBL_JOBLST_DELSTAT" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["HeadingJobID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["HeadingJobName"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["HeadingJobType"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["HeadingDate"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["HeadingJobStatus"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["HeadingTermsCount"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["HeadingCodingStatus"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblCodingStatus.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + ": ";
                ViewState["HeadingDeleteStatus"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();

                string[] strarrResourceIDs = { "RES_LBL_UPDATED", "RES_LBL_DELETED", "RES_BTN_DELETE", "RES_MSG_JOBLST_NOCODETRM", "RES_MSG_CODINGNOTASSOCIATED" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);
                ViewState["Updated"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["Deleted"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["Delete"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["CodingNotAssociated"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + "." + dtblResources.Rows[4]["RESOURCEVALUE"].ToString(); ;

                string[] strarrResourceId = new string[11];
                strarrResourceId[0] = "RES_LBL_STATUS";
                strarrResourceId[1] = "RES_LBL_ALL";
                strarrResourceId[2] = "RES_LBL_CODINGPENDING";
                strarrResourceId[3] = "RES_LBL_CODINGQUEUED";
                strarrResourceId[4] = "RES_LBL_CODINGSCHEDULED";
                strarrResourceId[5] = "RES_LBL_CODINGRUNNING";
                strarrResourceId[6] = "RES_LBL_CODINGERRORED";
                strarrResourceId[7] = "RES_LBL_CODINGCOMPLETED";
                strarrResourceId[8] = "RES_LBL_MODJOBS_DICTNRY";
                strarrResourceId[9] = "RES_BTN_JOBLST_VWALLTRMS";
                strarrResourceId[10] = "RES_MSG_FILTERNOSPECIALCHARS";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblStatus.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + ": ";
                chkAll.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ChkCodingAll.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                chkPending.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                chkQueued.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                chkScheduled.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                chkRunning.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                chkErrored.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                chkCompleted1.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblDictionary.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString() + " :  ";
                cmdViewAllTerms.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["MsgFilterNoSpecialChars"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }
        }
        private bool UpdateJobStatus()
        {
            StringBuilder strQuery = new StringBuilder();
            string strDictClass = string.Empty;
            string strDictCode = string.Empty;
            int intResult = 0;
            DataTable dtblDicts = null;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdateJob = null;
            IDbTransaction dtrUpdateJob = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            string strStatus = string.Empty;
            DBCoding objDBCoding = new DBCoding();
            bool blnResult = true;
            DataTable dtblDictionary = null;
            try
            {
                lblStatusMsg.Text = "";
                objDBCoding = new DBCoding();
                dtblDictionary = new DataTable();

                if (hinhDictID.Value == "")
                {
                    objDBCoding.GetDictTerms(strTrialName, ref dtblDictionary);
                    if (dtblDictionary.Rows.Count > 0)
                    {
                        hinhDictID.Value = dtblDictionary.Rows[0]["DICTID"].ToString();
                        ddlDictionary.DataSource = dtblDictionary;
                        ddlDictionary.DataTextField = "DICTNAME";
                        ddlDictionary.DataValueField = "DICTID";
                        ddlDictionary.DataBind();
                    }
                }

                if (hinhDictID.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["CodingNotAssociated"].ToString();
                    pnlCodingStatus.Visible = false;
                    pnlCodingFilter.Visible = false;
                    blnResult = false;
                }
                objDBHelper = new DBHelper(strTrialName);
                dconUpdateJob = objDBHelper.GetConnObject();
                dtrUpdateJob = dconUpdateJob.BeginTransaction();

                string strPacePath = string.Empty;
                objDBCoding.GetPacePath(strTrialName, ref strPacePath);
                if (strPacePath.ToLower().Contains("servername"))
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["CodingNotAssociated"].ToString();
                    pnlCodingStatus.Visible = false;
                    pnlCodingFilter.Visible = false;
                    blnResult = false;
                }
                if (blnResult == true)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT DICT_CLASS, DICT_CODE FROM CODEDTERMS WHERE DICTID='" + hinhDictID.Value + "'");
                    dtblDicts = new DataTable();

                    dtblDicts = objDBHelper.FillDataTable(strQuery.ToString());
                    strDictClass = dtblDicts.Rows[0]["DICT_CLASS"].ToString();
                    strDictCode = dtblDicts.Rows[0]["DICT_CODE"].ToString();
                    //ViewState["Heading"] = ViewState["Heading"] + " ( " + ddlDictionary.SelectedItem + " ) ";

                    objDBCoding.GetJobStatus(strTrialName, hinhDictID.Value, ref strStatus);

                    if (strStatus == "true")
                    {
                        objDBCoding.GetCodingJobStatus(strTrialName, strLoginID, strDictCode, strDictClass, ref strXMLPaceResponse);
                        if (strXMLPaceResponse.ToUpper() == "SERVERNAME")
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["CodingNotAssociated"].ToString();
                            pnlCodingStatus.Visible = false;
                            pnlCodingFilter.Visible = false;
                            blnResult = false;
                        }
                        else
                        {
                            XmlDocument objXMLResponse = new XmlDocument();
                            objXMLResponse.LoadXml(strXMLPaceResponse);

                            XmlNode objXMLTermsStatus = objXMLResponse.SelectSingleNode("//pace-res/pace-rsh/status");
                            string status = objXMLTermsStatus.Attributes["code"].Value;

                            if (status != "100")
                            {
                                XmlNode objXMLCTerm = objXMLTermsStatus.SelectSingleNode("//errors");
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = objXMLCTerm.InnerText;
                                blnResult = false;
                            }
                            else
                            {
                                XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/coding-job-list");
                                int intCount = objXMLTerms.ChildNodes.Count;
                                if (intCount > 0)
                                {
                                    foreach (XmlNode objXMLTerm in objXMLTerms.ChildNodes)
                                    {
                                        string jobid = objXMLTerm.Attributes["acceliant-job-id"].Value;

                                        #region "INSERT INTO TERMJOBLOG"
                                        strQuery.Length = 0;
                                        strQuery.Append("SELECT COUNT(*) FROM TERMJOBLOG WHERE JOBID ='" + jobid + "' AND JOBSTATUS='" + objXMLTerm.Attributes["job-status"].Value + "'");
                                        int intCounts = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateJob));

                                        if (intCounts == 0)
                                        {
                                            strQuery.Length = 0;
                                            strQuery.Append("INSERT INTO TERMJOBLOG (JOBID, JOBSTATUS ,LOGDATE,LOGINID) VALUES(");
                                            strQuery.Append(" '" + jobid + "', ");
                                            strQuery.Append(" '" + objXMLTerm.Attributes["job-status"].Value + "', ");
                                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                                strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                                strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                                            strQuery.Append(" '" + strLoginID + "') ");
                                            intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateJob);
                                        }

                                        #endregion "INSERT INTO TERMJOBLOG"
                                        #region "INSERT INTO TBLJOBLIST"
                                        strQuery.Length = 0;
                                        strQuery.Append("SELECT LAST_ACTIVITY_DATE FROM TBLJOBLIST WHERE JOBID ='" + jobid + "'");
                                        string strTime = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdateJob));
                                        string strLastActivityDate=string.Empty;                                      
                                        if (objXMLTerm.Attributes["last-activity-date"].Value != string.Empty)
                                        {
                                            DateTime dtActivityDate = Convert.ToDateTime(objXMLTerm.Attributes["last-activity-date"].Value);
                                            strLastActivityDate = Convert.ToString(dtActivityDate);
                                        }
                                        else
                                            strLastActivityDate = Convert.ToString(objXMLTerm.Attributes["last-activity-date"].Value);
                                        strQuery.Length = 0;
                                        strQuery.Append("UPDATE TBLJOBLIST SET");
                                        strQuery.Append(" JOBSTATUS = '" + objXMLTerm.Attributes["job-status"].Value + "', ");
                                        strQuery.Append(" CODING_STATUS = '" + objXMLTerm.Attributes["coding-status"].Value + "', ");
                                        strQuery.Append(" DELETE_STATUS = '" + objXMLTerm.Attributes["deleted-yn"].Value + "', ");
                                        if (strTime == strLastActivityDate)
                                        {
                                            strQuery.Append(" UPDATESTATUS = 'Y'");
                                        }
                                        else
                                        {
                                            strQuery.Append(" UPDATESTATUS = 'N'");
                                        }
                                        if (objXMLTerm.Attributes["coding-status"].Value == "COMPLETED" || objXMLTerm.Attributes["coding-status"].Value == "FOR REVIEW" || objXMLTerm.Attributes["coding-status"].Value == "PROVISIONAL" || objXMLTerm.Attributes["job-status"].Value == "ERRORED")
                                        {
                                            strQuery.Append(", UPDATEJOBSTATUS = 'Y'");
                                        }
                                        strQuery.Append(" WHERE JOBID = '" + jobid + "'");
                                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdateJob);
                                        #endregion "INSERT INTO TBLJOBLIST"
                                    }
                                }
                            }

                            blnResult = true;
                        }
                    }
                }
                dtrUpdateJob.Commit();
            }
            catch (Exception ExUpdateJobStatus)
            {
                dtrUpdateJob.Rollback();
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExUpdateJobStatus);
            }
            finally
            {
                if (dtblDicts != null)
                    dtblDicts.Dispose();
                if (objDBHelper != null)
                    dtrUpdateJob = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                if (objDBCoding != null)
                    objDBCoding = null;
            }
            return blnResult;
        }
        private void GetJobList(int pIntCurrentPage)
        {
            int intTotalCount = 0;
            DataTable dtblJobList = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DBCoding objDBCoding = new DBCoding();
            DataTable dtblDictionary = null;
            try
            {
                objDBCoding = new DBCoding();
                dtblDictionary = new DataTable();

                if (hinhDictID.Value == "")
                {
                    hinhDictID.Value = objDBCoding.GetDictTerms(strTrialName, ref dtblDictionary);
                }
                if (hinhDictID.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["CodingNotAssociated"].ToString();
                    pnlCodingStatus.Visible = false;
                    pnlCodingFilter.Visible = false;
                }
                else
                {
                    intCurrentPage = pIntCurrentPage;
                    ViewState["intCurrentPage"] = intCurrentPage;
                    intStartNum = (intCurrentPage - 1) * intRecPerPage + 1;
                    intEndNum = intStartNum + intRecPerPage - 1;

                    ViewState["AdditionalWhereCondition"] = ViewState["AdditionalWhereCondition"].ToString();

                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(*) FROM CODINGJOBLIST WHERE DICTID = '" + hinhDictID.Value + "'");
                    if (Convert.ToString(ViewState["AdditionalWhereCondition"]) != "")
                    {
                        strQuery.Append(" " + ViewState["AdditionalWhereCondition"].ToString() + " ");
                    }
                    if (hinhCodingStatus.Value != "")
                    {
                        if (Convert.ToString(ViewState["AdditionalWhereCondition"]) != "")
                        {
                            strQuery.Append(" AND" + hinhCodingStatus.Value);
                        }
                        else
                        {
                            strQuery.Append(" AND" + hinhCodingStatus.Value);
                        }
                    }
                    objDBHelper = new DBHelper(strTrialName);
                    intTotalCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    ctlCustomPaging.intTotalRecords = intTotalCount;
                    lblCodingHeading.Text = ViewState["Heading"].ToString() + " (" + ddlDictionary.SelectedItem + ") (" + intTotalCount + ")";

                    strQuery.Length = 0;
                    strQuery.Append("SELECT JOBID, JOBNAME, JOBTYPE, DATEOFCREATION, JOBSTATUS, PACEJOBID, CODING_STATUS,DELETE_STATUS, ");
                    strQuery.Append("DICTNAME, DICTID,UPDATESTATUS, FREQWEEK, RANK FROM (SELECT JOBID, JOBNAME, JOBTYPE, ");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strQuery.Append(" DATEOFCREATION, ");
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strQuery.Append(" Replace(CONVERT(varchar, DATEOFCREATION,106),' ','-') DATEOFCREATION, ");
                    }
                    strQuery.Append("JOBSTATUS, PACEJOBID, CODING_STATUS,DELETE_STATUS,DICTNAME, DICTID,UPDATESTATUS, ");
                    strQuery.Append(" (SELECT FREQWEEK FROM TBLJOBLIST WHERE TBLJOBLIST.JOBID = CODINGJOBLIST.JOBID) AS FREQWEEK, ");
                    strQuery.Append(" ROW_NUMBER() OVER(ORDER BY " + ViewState["SortExpression"].ToString() + " ) AS RANK FROM CODINGJOBLIST ");
                    strQuery.Append(" WHERE DICTID = '" + hinhDictID.Value + "' ");
                    if (Convert.ToString(ViewState["AdditionalWhereCondition"]) != "")
                    {
                        strQuery.Append(" " + ViewState["AdditionalWhereCondition"].ToString() + " ");
                    }
                    if (hinhCodingStatus.Value != "")
                    {
                        if (Convert.ToString(ViewState["AdditionalWhereCondition"]) != "")
                        {
                            strQuery.Append(" AND" + hinhCodingStatus.Value);
                        }
                        else
                        {
                            strQuery.Append(" AND" + hinhCodingStatus.Value);
                        }
                    }
                    strQuery.Append(" )CODINGTABLE WHERE RANK BETWEEN " + intStartNum + " AND " + intEndNum + " ORDER BY Rank ASC");
                    dtblJobList = new DataTable();
                    dtblJobList = objDBHelper.FillDataTable(strQuery.ToString());

                    dbgJobList.EmptyDataText = ViewState["SearchCriteria"].ToString();

                    dbgJobList.DataSource = dtblJobList;
                    dbgJobList.DataBind();
                }
            }
            catch (Exception ExGetJobList)
            {
                AccLogHandler.LogException(strTrialName, ExGetJobList);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
                if (objDBCoding != null)
                    objDBCoding = null;
                if (dtblJobList != null)
                    dtblJobList.Dispose();
            }
        }

        protected void dbgJobList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string strResourceDesc = string.Empty;
            string strTerms = string.Empty;
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkHeaderjobID = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderjobID");
                    LinkButton lnkHeaderjobName = (LinkButton)e.Row.Cells[1].FindControl("lnkHeaderjobName");
                    LinkButton lnkHeaderjobType = (LinkButton)e.Row.Cells[2].FindControl("lnkHeaderjobType");
                    LinkButton lnkHeaderCreatedDate = (LinkButton)e.Row.Cells[3].FindControl("lnkHeaderCreatedDate");
                    LinkButton lnkHeaderJobStatus = (LinkButton)e.Row.Cells[4].FindControl("lnkHeaderJobStatus");
                    LinkButton lnkHeaderTermsCount = (LinkButton)e.Row.Cells[5].FindControl("lnkHeaderTermsCount");
                    LinkButton lnkHeaderCodingStatus = (LinkButton)e.Row.Cells[6].FindControl("lnkHeaderCodingStatus");
                    LinkButton lnkHeaderDeleteStatus = (LinkButton)e.Row.Cells[7].FindControl("lnkHeaderDeleteStatus");

                    lnkHeaderjobID.Text = Convert.ToString(ViewState["HeadingJobID"]);
                    lnkHeaderjobName.Text = Convert.ToString(ViewState["HeadingJobName"]);
                    lnkHeaderjobType.Text = Convert.ToString(ViewState["HeadingJobType"]);
                    lnkHeaderCreatedDate.Text = Convert.ToString(ViewState["HeadingDate"]);
                    lnkHeaderJobStatus.Text = Convert.ToString(ViewState["HeadingJobStatus"]);
                    lnkHeaderTermsCount.Text = Convert.ToString(ViewState["HeadingTermsCount"]);
                    lnkHeaderCodingStatus.Text = Convert.ToString(ViewState["HeadingCodingStatus"]);
                    lnkHeaderDeleteStatus.Text = Convert.ToString(ViewState["HeadingDeleteStatus"]);

                    TextBox txtjobid = (TextBox)e.Row.Cells[0].FindControl("txtjobid");
                    TextBox txtjobname = (TextBox)e.Row.Cells[1].FindControl("txtjobname");
                    TextBox txtjobtype = (TextBox)e.Row.Cells[2].FindControl("txtjobtype");

                    txtjobid.Text = Convert.ToString(ViewState["JobIDText"]);
                    txtjobname.Text = Convert.ToString(ViewState["JobNameText"]);
                    txtjobtype.Text = Convert.ToString(ViewState["JobTypeText"]);

                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkJobID = (HyperLink)e.Row.Cells[0].FindControl("lnkJobID");
                    HiddenField hinhJobID = (HiddenField)e.Row.Cells[0].FindControl("hinhJobID");
                    HiddenField hinhPaceID = (HiddenField)e.Row.Cells[0].FindControl("hinhPaceID");
                    HiddenField hinhDictIDs = (HiddenField)e.Row.Cells[0].FindControl("hinhDictIDs");
                    HyperLink lnkJobName = (HyperLink)e.Row.Cells[1].FindControl("lnkJobName");
                    Label lblJobType = (Label)e.Row.Cells[2].FindControl("lblJobType");
                    Label lblCreatedDate = (Label)e.Row.Cells[3].FindControl("lblCreatedDate");
                    LinkButton lnkJobStatus = (LinkButton)e.Row.Cells[4].FindControl("lnkJobStatus");
                    Label lblTermsCount = (Label)e.Row.Cells[5].FindControl("lblTermsCount");
                    Label lblCodingStatus = (Label)e.Row.Cells[6].FindControl("lblCodingStatus");
                    HiddenField hinhUpdateStatus = (HiddenField)e.Row.Cells[6].FindControl("hinhUpdateStatus");
                    Label lblUpdateStatus = (Label)e.Row.Cells[6].FindControl("lblUpdateStatus");
                    HiddenField hinhFreqWeek = (HiddenField)e.Row.Cells[6].FindControl("hinhFreqWeek");
                    HiddenField hinhDeleteStatus = (HiddenField)e.Row.Cells[7].FindControl("hinhDeleteStatus");
                    Label lblDeleteStatus = (Label)e.Row.Cells[7].FindControl("lblDeleteStatus");
                    LinkButton lnkDeleteStatus = (LinkButton)e.Row.Cells[7].FindControl("lnkDeleteStatus");

                    lnkJobID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBID"));
                    hinhJobID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBID"));
                    hinhPaceID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PACEJOBID"));
                    hinhDictIDs.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DICTID"));

                    lnkJobID.NavigateUrl = "ViewAllTerms.aspx?JobID=" + hinhJobID.Value + "&DictID=" + hinhDictID.Value + "&PaceJobID=" + hinhPaceID.Value;
                    lnkJobName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBNAME"));
                    lnkJobName.NavigateUrl = "CreateUpdateJob.aspx?Mode=E&JobID=" + hinhJobID.Value + "&DictID=" + hinhDictID.Value;

                    lblJobType.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBTYPE"));
                    lblCreatedDate.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DATEOFCREATION"));
                    lnkJobStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "JOBSTATUS"));
                    lnkJobStatus.Attributes.Add("onclick", "javascript:return OpenJobStatus('" + hinhJobID.Value + "')");
                    GetTotalTerms(Convert.ToInt32(hinhJobID.Value), ref strTerms);
                    lblTermsCount.Text = strTerms;
                    lblCodingStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODING_STATUS"));
                    hinhUpdateStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "UPDATESTATUS"));
                    if (hinhUpdateStatus.Value == "Y")
                    {
                        lblUpdateStatus.Text = "(" + ViewState["Updated"].ToString() + ")";
                    }
                    hinhFreqWeek.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREQWEEK"));
                    hinhDeleteStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DELETE_STATUS"));

                    if (hinhDeleteStatus.Value == "Y")
                    {
                        lblDeleteStatus.Text = ViewState["Deleted"].ToString();
                    }
                    else if (hinhFreqWeek.Value == "" && lnkJobStatus.Text != "JOB SUSPENDED")
                    {
                        lnkDeleteStatus.Text = ViewState["Delete"].ToString();
                    }
                    lnkDeleteStatus.Attributes.Add("onclick", "javascript:return DeleteStatus('" + hinhJobID.Value + "','" + hinhPaceID.Value + "','" + ViewState["DeleteMsg"].ToString() + "')");
                }
            }
            catch (Exception ExdbgJobListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgJobListRowDataBound);
            }
            finally
            {
            }
        }
        private void GetTotalTerms(int pintJobID, ref string pstrTerms)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                strSQL = "SELECT COUNT(*) FROM TERMVALUE WHERE JOBID = '" + pintJobID + "'";
                objDBHelper = new DBHelper(strTrialName);
                pstrTerms = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
            }
            catch (Exception ExGetTotalTerms)
            {
                AccLogHandler.LogException(strTrialName, ExGetTotalTerms);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        protected void lnkDeleteStatus_Click(object sender, EventArgs e)
        {
            DeleteJob();
            GetJobList(1);
        }
        private void DeleteJob()
        {
            StringBuilder strQuery = new StringBuilder();
            string strReponseStatus = string.Empty;
            string strPacePath = string.Empty;
            string strDictCode = string.Empty;
            string strDictClass = string.Empty;
            DBCoding objDBCoding = new DBCoding();
            DBHelper objDBHelper = null;
            IDbConnection dconDelete = null;
            IDbTransaction dtrDelete = null;
            DataTable dtblDicts = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            int intResult = 0;
            int intCount = 0;

            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT DICT_CLASS, DICT_CODE FROM CODEDTERMS WHERE DICTID='" + hinhDictID.Value + "'");
                objDBHelper = new DBHelper(strTrialName);
                dtblDicts = new DataTable();
                dtblDicts = objDBHelper.FillDataTable(strQuery.ToString());
                strDictClass = dtblDicts.Rows[0]["DICT_CLASS"].ToString();
                strDictCode = dtblDicts.Rows[0]["DICT_CODE"].ToString();

                objDBCoding = new DBCoding();
                objDBCoding.GetPacePath(strTrialName, ref strPacePath);
                if (strPacePath == "")
                {
                    lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                }

                objDBCoding.DeleteCodingJob(strTrialName, strLoginID, strDictCode, strDictClass, hinhPaceJobID.Value, ref strXMLPaceResponse);
                strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceResponse, "DELETE-CODING-JOB");
                if (strReponseStatus == "Success")
                {
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE TBLJOBLIST SET DELETE_STATUS = 'Y' WHERE JOBID = '" + hinhJobID.Value + "'");
                    dconDelete = objDBHelper.GetConnObject();
                    dtrDelete = dconDelete.BeginTransaction();
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDelete);

                    if (intResult > 0)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("DELETE FROM TERMVALUE WHERE JOBID = '" + hinhJobID.Value + "'");
                        intCount = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDelete);

                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO TERMJOBLOG(JOBID, JOBSTATUS, LOGDATE, LOGINID) VALUES(");
                        strQuery.Append("'" + hinhJobID.Value + "' , 'DELETED'");
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            strQuery.Append(",to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            strQuery.Append(",convert(datetime,'" + strUTCDateTime + "'),");
                        strQuery.Append("'" + strLoginID + "')");
                        intCount = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDelete);
                    }
                    dtrDelete.Commit();
                }
                else
                {
                    lblStatusMsg.Text = strReponseStatus;
                }
            }
            catch (Exception ExDelete)
            {
                dtrDelete.Rollback();
                AccLogHandler.LogException(strTrialName, ExDelete);
            }
            finally
            {
                if (objDBCoding != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                if (objDBCoding != null)
                    objDBCoding = null;
                if (dtblDicts != null)
                    dtblDicts.Dispose();
                dtrDelete = null;
            }
        }
        #region "Sorting Methods"
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SortGrid
        Description : This Method is used to sort the user list
        Author : SARANYADEVI G
        Arguments : gridview, gridvieweventargs
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void SortGrid(object sender, GridViewSortEventArgs e)
        {
            DisplaySortedData(GetSortExpression(dbgJobList, e));
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSortExpression
        Description : This Method is used to get sort expression for the user list
        Author : SARANYADEVI G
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
        Author : SARANYADEVI G
        Arguments : pstrSortExpressions
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortedData(string pstrSortExpression)
        {
            ViewState["SortExpression"] = pstrSortExpression.TrimEnd(',');
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
            GetJobList(1);
            //dviwUserList.Sort = sortExpression;
            //dbgUserList.DataSource = dviwUserList;
            //dbgUserList.DataBind();
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ModifySortExpression
        Description : This Method is used to modify sorted expression for the user list
        Author : SARANYADEVI G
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
        Author : SARANYADEVI G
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
        Author : SARANYADEVI G
        Arguments : pstrSortExpression, gridviewrow
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void DisplaySortOrderImages(string pstrSortExpression, GridViewRow dbgRow)
        {
            ViewState["AdditionalWhereCondition"] = string.Empty;
            string[] sortColumns = pstrSortExpression.Split(',');
            for (int i = 0; i < dbgRow.Cells.Count; i++)
            {
                LinkButton lnkSite = (LinkButton)dbgRow.Cells[i].FindControl("lnkSite");

                int indx = 0;
                foreach (Control ctrl in dbgRow.Cells[i].Controls)
                {
                    if (ctrl is LinkButton)
                        break;
                    indx++;
                }
                if (dbgRow.Cells[i].Controls.Count > 0 && dbgRow.Cells[i].Controls[indx] is LinkButton)
                {
                    string sortOrder;
                    int sortOrderNo;
                    string column = ((LinkButton)dbgRow.Cells[i].Controls[indx]).CommandArgument;
                    ((LinkButton)dbgRow.Cells[i].Controls[indx]).CssClass = "GridHeaderLink";
                    SearchSortExpression(sortColumns, column, out sortOrder, out sortOrderNo);
                    if (sortOrderNo > 0)
                    {
                        if (sortOrder.Equals("ASC"))
                        {
                            System.Web.UI.WebControls.Image imgUp = new System.Web.UI.WebControls.Image();
                            imgUp.ImageUrl = "~/images/SortUp.png";
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgUp);
                        }
                        else if (sortOrder.Equals("DESC"))
                        {
                            System.Web.UI.WebControls.Image imgDown = new System.Web.UI.WebControls.Image();
                            imgDown.ImageUrl = "~/images/SortDown.png";
                            dbgRow.Cells[i].Controls.AddAt(indx + 1, imgDown);
                        }
                    }
                }
            }
        }
        #endregion "Sorting Methods"
        protected void cmdFilter_Click(object sender, EventArgs e)
        {
            Filter();
        }
        protected void cmdReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        private void Filter()
        {
            string strAdditionalWhereCondition = string.Empty;
            string strStatus = string.Empty;
            string strCodingStatus = string.Empty;
            string strJobIDSearchText = string.Empty;
            string strJobNameSearchText = string.Empty;
            string strJobTypeSearchText = string.Empty;
            string strCodingAdditionalCondition = string.Empty;

            GridViewRow gvRow = dbgJobList.HeaderRow;
            TextBox txtjobid = (TextBox)gvRow.Cells[0].FindControl("txtjobid");
            TextBox txtjobname = (TextBox)gvRow.Cells[1].FindControl("txtjobname");
            TextBox txtjobtype = (TextBox)gvRow.Cells[2].FindControl("txtjobtype");

            if (txtjobid.Text.Trim() != string.Empty)
            {
                strJobIDSearchText = txtjobid.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(jobid) like lower('" + strJobIDSearchText + "') ";
                ViewState["JobIDText"] = txtjobid.Text;
            }
            if (txtjobname.Text.Trim() != string.Empty)
            {
                strJobNameSearchText = txtjobname.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(jobname) like lower('" + strJobNameSearchText + "') ";
                ViewState["JobNameText"] = txtjobname.Text;
            }
            if (txtjobtype.Text.Trim() != string.Empty)
            {
                strJobTypeSearchText = txtjobtype.Text.Replace('*', '%');
                strAdditionalWhereCondition = strAdditionalWhereCondition + " and lower(jobtype) like lower('" + strJobTypeSearchText + "') ";
                ViewState["JobTypeText"] = txtjobtype.Text;
            }

            strStatus = Convert.ToString(ViewState["Selected"]);
            if (strStatus.ToUpper() != "")
            {
                if (strStatus.ToUpper() != "ALL")
                {
                    if (strAdditionalWhereCondition.Length > 0)
                        strAdditionalWhereCondition = strAdditionalWhereCondition + " and UPPER(JOBSTATUS) IN (" + strStatus + ") ";
                    else
                        strAdditionalWhereCondition = "and UPPER(JOBSTATUS) IN (" + strStatus + ")";
                }
            }

            strCodingStatus = Convert.ToString(ViewState["CodingSelected"]);
            if (strCodingStatus.ToUpper() != "")
            {
                if (strCodingStatus.ToUpper() != "ALL")
                {
                    strCodingAdditionalCondition = strCodingAdditionalCondition + " UPPER(CODING_STATUS) IN (" + strCodingStatus + ") ";
                    if (chkReview.Checked == true)
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strCodingAdditionalCondition = "(" + strCodingAdditionalCondition + " OR NVL(CODING_STATUS,' ') = ' ')";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strCodingAdditionalCondition = "(" + strCodingAdditionalCondition + " OR ISNULL(CODING_STATUS,' ') = ' ')";
                        }
                    }
                }
            }

            hinhCodingStatus.Value = strCodingAdditionalCondition;
            ViewState["AdditionalWhereCondition"] = strAdditionalWhereCondition;
            GetSelectedStatus();
            GetJobList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();

        }
        private void Reset()
        {
            ViewState["JobIDText"] = string.Empty;
            ViewState["JobNameText"] = string.Empty;
            ViewState["JobTypeText"] = string.Empty;
            ViewState["AdditionalWhereCondition"] = string.Empty;
            hinhCodingStatus.Value = "";
            chkAll.Checked = true;
            SetFilterStatus();
            ChkCodingAll.Checked = true;
            SetCodingFilterStatus();
            GetSelectedStatus();
            GetJobList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void ChkCodingAll_CheckedChanged(object sender, EventArgs e)
        {
            SetCodingFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkReview_CheckedChanged(object sender, EventArgs e)
        {
            ChkCodingAll.Checked = false;
            SetCodingFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkProvisional_CheckedChanged(object sender, EventArgs e)
        {
            ChkCodingAll.Checked = false;
            SetCodingFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkCompleted_CheckedChanged(object sender, EventArgs e)
        {
            ChkCodingAll.Checked = false;
            SetCodingFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        private void SetCodingFilterStatus()
        {
            string strStatus = string.Empty;
            string strPreviousStatus = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            try
            {
                strPreviousStatus = Convert.ToString(ViewState["CodingSelected"]).ToUpper();

                if (chkReview.Checked == false && chkProvisional.Checked == false && chkCompleted.Checked == false)
                {
                    ChkCodingAll.Checked = true;
                }
                if (chkReview.Checked)
                    strStatus = "'FOR REVIEW','N/A',";
                if (chkProvisional.Checked)
                    strStatus = strStatus + "'PROVISIONAL',";
                if (chkCompleted.Checked)
                    strStatus = strStatus + "'COMPLETED',";


                strStatus = strStatus.TrimEnd(',');
                if (strStatus == "'FOR REVIEW','N/A','PROVISIONAL','COMPLETED'" || strStatus == string.Empty)
                {
                    strStatus = "ALL";
                    ChkCodingAll.Checked = true;
                    chkReview.Checked = false;
                    chkProvisional.Checked = false;
                    chkCompleted.Checked = false;
                }
                else
                {
                    if (strPreviousStatus != "ALL" && ChkCodingAll.Checked == true)
                    {
                        ChkCodingAll.Checked = true;
                        chkReview.Checked = false;
                        chkProvisional.Checked = false;
                        chkCompleted.Checked = false;
                        strStatus = "ALL";
                    }
                    else
                        ChkCodingAll.Checked = false;
                }
                ViewState["CodingSelected"] = strStatus;
            }
            catch (Exception ExSetFilterStatus)
            {
                AccLogHandler.LogException(strTrialName, ExSetFilterStatus);
            }
        }
        protected void chkAll_CheckedChanged(object sender, EventArgs e)
        {
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkPending_CheckedChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkQueued_CheckedChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkScheduled_CheckedChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }

        protected void chkRunning_CheckedChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkErrored_CheckedChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        protected void chkCompleted1_CheckedChanged(object sender, EventArgs e)
        {
            chkAll.Checked = false;
            SetFilterStatus();
            GetSelectedStatus();
            Filter();
        }
        private void SetFilterStatus()
        {
            string strStatus = string.Empty;
            string strPreviousStatus = string.Empty;
            strAdditionalWhereCondition = string.Empty;
            try
            {
                strPreviousStatus = Convert.ToString(ViewState["Selected"]).ToUpper();
                if (chkPending.Checked)
                    strStatus = "'PENDING',";
                if (chkQueued.Checked)
                    strStatus = strStatus + "'QUEUED',";
                if (chkScheduled.Checked)
                    strStatus = strStatus + "'SCHEDULED',";
                if (chkRunning.Checked)
                    strStatus = strStatus + "'RUNNING',";
                if (chkErrored.Checked)
                    strStatus = strStatus + "'ERRORED',";
                if (chkCompleted1.Checked)
                    strStatus = strStatus + "'COMPLETED',";
                strStatus = strStatus.TrimEnd(',');

                if (strStatus == "'PENDING','QUEUED','SCHEDULED','RUNNING','ERRORED','COMPLETED'" || strStatus == string.Empty)
                {
                    strStatus = "ALL";
                    chkAll.Checked = true;
                    chkPending.Checked = false;
                    chkQueued.Checked = false;
                    chkScheduled.Checked = false;
                    chkRunning.Checked = false;
                    chkErrored.Checked = false;
                    chkCompleted1.Checked = false;
                }
                else
                {
                    if (strPreviousStatus != "ALL" && chkAll.Checked == true)
                    {
                        chkAll.Checked = true;
                        chkPending.Checked = false;
                        chkQueued.Checked = false;
                        chkScheduled.Checked = false;
                        chkRunning.Checked = false;
                        chkErrored.Checked = false;
                        chkCompleted1.Checked = false;
                        strStatus = "ALL";
                    }
                    else
                        chkAll.Checked = false;
                }
                ViewState["Selected"] = strStatus;
            }
            catch (Exception ExSetFilterStatus)
            {
                AccLogHandler.LogException(strTrialName, ExSetFilterStatus);
            }
        }

        private void GetSelectedStatus()
        {
            string strSessionStatus = string.Empty;
            try
            {
                strSearchValue = string.Empty;
                strCodingSearchValue = string.Empty;
                if (Convert.ToString(ViewState["Selected"]) == string.Empty)
                    ViewState["Selected"] = "ALL";
                strSearchValue = Convert.ToString(ViewState["Selected"]);

                if (Convert.ToString(ViewState["CodingSelected"]) == string.Empty)

                    ViewState["CodingSelected"] = "ALL";

                strCodingSearchValue = Convert.ToString(ViewState["CodingSelected"]);
            }
            catch (Exception ExGetSelectedStatus)
            {
                AccLogHandler.LogException(strTrialName, ExGetSelectedStatus);
            }
        }

        protected void ddlDictionary_SelectedIndexChanged(object sender, EventArgs e)
        {
            hinhDictID.Value = ddlDictionary.SelectedValue;
            bool blnUpdateStatus = UpdateJobStatus();
            if (blnUpdateStatus == true)
            {
                GetJobList(1);
                ctlCustomPaging.intCurrentPage = 1;
                ctlCustomPaging.FillPagination();
            }
            //UpdateJobStatus();
        }

        protected void cmdViewAllTerms_Click(object sender, EventArgs e)
        {
            string lstrPath = "ViewAllTerms.aspx?PageSelected=ViewTerms&DictID=" + hinhDictID.Value;
            Server.Transfer(lstrPath);
        }
    }
}