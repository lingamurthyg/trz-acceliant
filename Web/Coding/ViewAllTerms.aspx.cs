/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : ViewAllTerms.aspx.cs
Type : Coding Interface 
Description : This page is used to display the list of Terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 30-Nov-2012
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
    public partial class ViewAllTerms : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        int intCurrentPage = 1;
        string strSearchValue = string.Empty;
        delegate void DelMethodWithParam(int strParam);
        string strNotCodedList = string.Empty;
        string strForReviewList = string.Empty;
        string strProvisionalList = string.Empty;
        string strCompletedList = string.Empty;
        int intPageNum = 0;
        string strDictCode = string.Empty;
        string strDictClass = string.Empty;
        string strPageNum = string.Empty;
        string strPageSize = string.Empty;
        string strSortField = string.Empty;
        string strJobIDFilter = string.Empty;
        string strSubjectIDs = string.Empty;
        string strVerbatimTerm = string.Empty;
        string strLLTTerms = string.Empty;
        string strCodedByFilter = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strDictionaryId = string.Empty;
        string strDictionaryCode = string.Empty;
        string strDictionaryClass = string.Empty;
        string strPath = string.Empty;
        string strSectionName = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Session["USERTIMEZONE"].ToString();

                DelMethodWithParam delParam = new DelMethodWithParam(GetTermsList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (Request.QueryString["FromPage"] != null)
                    hinhUpdateStatus.Value = Request.QueryString["FromPage"].ToString();

                if (Request.QueryString["DictCode"] != null)
                    ViewState["DictCode"] = Request.QueryString["DictCode"].ToString();

                if (Request.QueryString["DictClass"] != null)
                    ViewState["DictClass"] = Request.QueryString["DictClass"].ToString();

                strDictionaryId = hinhDictID.Value;
                strDictionaryCode = hinhDictCode.Value;
                strDictionaryClass = hinhDictClass.Value;

                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    Localization();
                    cmdHideSubject.Visible = false;
                    dbgJobList.Columns[2].Visible = false;
                    dbgJobList.Columns[3].Visible = false;
                    //   strSortField = "coding-date DESC";
                    ViewState["SortExpression"] = "coding-date DESC";
                    if (Request.QueryString["DictID"] != null)
                        hinhDictID.Value = Request.QueryString["DictID"].ToString();

                    if (Request.QueryString["SUBJECTID"] != null)
                        strSubjectIDs = Request.QueryString["SUBJECTID"].ToString();

                    if (Request.QueryString["LLTTERM"] != null)
                        strLLTTerms = Request.QueryString["LLTTERM"].ToString();

                    if (Request.QueryString["VTERM"] != null)
                        strVerbatimTerm = Request.QueryString["VTERM"].ToString();

                    if (Request.QueryString["JobID"] != null)
                        hinhJobID.Value = Request.QueryString["JobID"].ToString();

                    if (Request.QueryString["PaceJobID"] != null)
                        hinhPaceJobID.Value = Request.QueryString["PaceJobID"].ToString();

                    if (hinhUpdateStatus.Value == "UpdateStatus")
                    {

                        if (Request.QueryString["VTermID"] != null)
                            hinhVTermsID.Value = Request.QueryString["VTermID"].ToString();

                        if (Request.QueryString["Status"] != null)
                            hinhStatus.Value = Request.QueryString["Status"].ToString();

                        if (Request.QueryString["UID"] != null)
                            hinhUIDs.Value = Request.QueryString["UID"].ToString();

                        if (Request.QueryString["SubjectIDs"] != null)
                            hinhSubjectID.Value = Request.QueryString["SubjectIDs"].ToString();

                        if (Request.QueryString["Term"] != null)
                            hinhTerm.Value = Request.QueryString["Term"].ToString();

                        if (Request.QueryString["VisitName"] != null)
                            hinhVisitName.Value = Request.QueryString["VisitName"].ToString();

                        if (Request.QueryString["SectionName"] != null)
                            hinhSectionName.Value = Request.QueryString["SectionName"].ToString();

                        if (Request.QueryString["FieldName"] != null)
                            hinhFieldNames.Value = Request.QueryString["FieldName"].ToString();

                        ChangeTermCodingStatus();
                    }
                    GetTermsList(1);
                    dbgJobList.Attributes["SortExpression"] = "coding-date DESC,";
                }
                //GetTermsList(1);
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
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                string[] strarrResourceID = { "RES_TRMLIST_PAGE_TITLE", "RES_LBL_SCHJOBS_UPDCRF", "RES_TRMLIST_SHWSUBJECT_TT", "RES_TRMLIST_HDESUBJECT_TT", "RES_TRMLIST_CDINGJBLST_TT", "RES_LBL_FILTER", "RES_LBL_RESET", "RES_LBL_SEARCHCRITERIANOTFOUND", "RES_MSG_DELETECODEJOB", "RES_TRMLIST_SHWSUBJECT_TT", "RES_TRMLIST_HDESUBJECT_TT" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                ViewState["Heading"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblCodingHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdUpdateCRF.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdFilter.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdReset.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdShowSubject.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdHideSubject.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();

                string[] strarrGridHeaderResourceId = { "RES_LBL_AUDTERM_JOBID", "RES_LBL_SUBJECTID", "RES_LBL_VISITNAME", "RES_LBL_TRCKDLG_SECNAME", "RES_TRMLIST_TERM", "RES_LBL_VIEWALTRMS_LNAME", "RES_TRMLIST_SCOR", "RES_TRMLIST_CDBY", "RES_LBL_VIEWALTRMS_LMDT", "RES_MSG_AUDITTRAIL", "RES_LBL_STATUS", "RES_LBL_DRUGNAME", "RES_LBL_MRROW" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                ViewState["HeadingJobID"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["HeadingSubjectID"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["HeadingVisitName"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["HeadingSectionName"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["HeadingTerm"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["HeadingLLTTerm"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["HeadingScore"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["HeadingCodedBy"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["HeadingDate"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["HeadingAuditTrial"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["HeadingStatus"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["HeadingDrugName"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["HeadingMrRow"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();

                string[] strarrGridHeaderResourceIds = { "RES_SUBCODESTAT_CHK_NOCODE", "RES_SUBCODESTAT_CHK_REV", "RES_SUBCODESTAT_CHK_PROV", "RES_LBL_COMPLETED",
                                                           "RES_TRMLIST_TLTRMS", "RES_SUBCODESTAT_SHOW" ,"RES_LBL_VIEWALTRMS_SUBFLTR","RES_LBL_VIEWALTRMS_VERFLTR",
                                                           "RES_LBL_VIEWALTRMS_PREFLTR","RES_LBL_CODINGDELETED"};
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceIds);
                dbgTermCount.Columns[2].HeaderText = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                dbgTermCount.Columns[1].HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgTermCount.Columns[3].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                dbgTermCount.Columns[4].HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgTermCount.Columns[0].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgTermCount.Columns[5].HeaderText = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();

                chkNotCoded.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                chkReview.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                chkProvisional.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                chkCompleted.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblShowHide.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                //cmdSubject.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                //cmdVerbatim.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                //cmdPreffered.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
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
        private void GetTermsList(int pIntCurrentPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DBCoding objDBCoding = null;
            DataTable dtblTermslist = null;
            DataTable dtblcount = null;
            DataTable dtblDicts = null;
            lblStatusMsg.Text = "";
            string strXMLPaceResponse = string.Empty;
            string strVisitID = string.Empty;
            string strSecID = string.Empty;
            string strVistName = string.Empty;
            string strSecName = string.Empty;
            string strTerm = string.Empty;
            string strsubid = string.Empty;
            string strCTerm = string.Empty;
            DataTable dtblDictionary = null;
            DateTime ldtUserDateTime;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int lintMinutes = Convert.ToInt32(pdbltzdiff * 60);
            try
            {
                objDBCoding = new DBCoding();
                dtblDictionary = new DataTable();
                if (hinhDictID.Value == "")
                {
                    string lstrDictCode = Convert.ToString(ViewState["DictCode"]);
                    if (lstrDictCode != string.Empty)
                        hinhDictID.Value = objDBCoding.GetDictdetails(strTrialName,lstrDictCode, ref dtblDictionary);
                    else
                    hinhDictID.Value = objDBCoding.GetDictTerms(strTrialName, ref dtblDictionary);
                }

                strQuery.Length = 0;
                strQuery.Append("SELECT DICT_CLASS, DICT_CODE FROM CODEDTERMS WHERE DICTID='" + hinhDictID.Value + "'");
                objDBHelper = new DBHelper(strTrialName);
                dtblDicts = new DataTable();
                dtblDicts = objDBHelper.FillDataTable(strQuery.ToString());
                strDictClass = dtblDicts.Rows[0]["DICT_CLASS"].ToString();
                strDictCode = dtblDicts.Rows[0]["DICT_CODE"].ToString();
                lblCodingHeading.Text = ViewState["Heading"] + " ( " + strDictCode + " ) ";

                hinhDictClass.Value = dtblDicts.Rows[0]["DICT_CLASS"].ToString();
                hinhDictCode.Value = dtblDicts.Rows[0]["DICT_CODE"].ToString();

                strNotCodedList = strProvisionalList = strForReviewList = strCompletedList = "N";
                if (chkNotCoded.Checked == false && chkReview.Checked == false && chkProvisional.Checked == false && chkCompleted.Checked == false)
                {
                    chkNotCoded.Checked = true;
                    chkReview.Checked = true;
                    chkProvisional.Checked = true;
                    chkCompleted.Checked = true;
                }

                if (chkNotCoded.Checked == true)
                {
                    strNotCodedList = "Y";
                }

                if (chkReview.Checked == true)
                {
                    strForReviewList = "Y";
                }

                if (chkProvisional.Checked == true)
                {
                    strProvisionalList = "Y";
                }

                if (chkCompleted.Checked == true)
                {
                    strCompletedList = "Y";
                }

                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intPageNum = (intCurrentPage - 1) + 1;

                if (hinhPaceJobID.Value != "")
                {
                    strJobIDFilter = hinhPaceJobID.Value;
                }
                strSortField = Convert.ToString(ViewState["SortExpression"]);
                strVerbatimTerm = strVerbatimTerm.Replace("'", "''");
                objDBCoding.GetProtocolTermsList(strTrialName, strLoginID, strDictCode, strDictClass, intPageNum, intRecPerPage, strSortField,
                    strSubjectIDs, strVerbatimTerm, strLLTTerms, strCodedByFilter, strJobIDFilter, strNotCodedList, strForReviewList,
                    strProvisionalList, strCompletedList,strSectionName, ref strXMLPaceResponse);

                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(strXMLPaceResponse);
                XmlNode objXMLTermsStatus = objXMLResponse.SelectSingleNode("//pace-res/pace-rsh/status");
                string status = objXMLTermsStatus.Attributes["code"].Value;

                if (status != "100")
                {
                    //venkat strt
                    dbgJobList.DataSource = null;
                    dbgJobList.DataBind();
                    //end
                    XmlNode objXMLCTerm = objXMLTermsStatus.SelectSingleNode("//errors");
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = objXMLCTerm.InnerText;
                }
                else
                {
                    XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/protocol-terms-list/terms-list");
                    XmlNode objXMLTermsHeader = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/protocol-terms-list/list-header");

                    int intCount = objXMLTerms.ChildNodes.Count;
                    if (intCount > 0)
                    {
                        dtblTermslist = new DataTable();
                        dtblTermslist.Columns.Add("JobID");
                        dtblTermslist.Columns.Add("PaceJobID");
                        dtblTermslist.Columns.Add("SubjectID");
                        dtblTermslist.Columns.Add("VisitName");
                        dtblTermslist.Columns.Add("SectionName");
                        dtblTermslist.Columns.Add("Term");
                        dtblTermslist.Columns.Add("LLTName");
                        dtblTermslist.Columns.Add("Score");
                        dtblTermslist.Columns.Add("CodedBy");
                        dtblTermslist.Columns.Add("Date");
                        dtblTermslist.Columns.Add("UID");
                        dtblTermslist.Columns.Add("Status");
                        dtblTermslist.Columns.Add("VTermID");
                        dtblTermslist.Columns.Add("FieldName");
                        dtblTermslist.Columns.Add("DictCode");
                        dtblTermslist.Columns.Add("DictClass");
                        dtblTermslist.Columns.Add("VistID");
                        dtblTermslist.Columns.Add("SectionID");
                        dtblTermslist.Columns.Add("MrrowID");


                        foreach (XmlNode objXMLViewTerm in objXMLTerms.ChildNodes)
                        {
                            DataRow drTermsList = dtblTermslist.NewRow();
                            strTerm = objXMLViewTerm.SelectSingleNode("v-term").InnerText;
                            strCTerm=objXMLViewTerm.SelectSingleNode("c-term").InnerText;
                            strTerm = strTerm.Replace("&#35;", "#");
                            strTerm = strTerm.Replace("&#36;", "$");
                            strTerm = strTerm.Replace("&#37;", "%");
                            strTerm = strTerm.Replace("&#38;", "&");
                            strCTerm = strCTerm.Replace("&#35;", "#");
                            strCTerm = strCTerm.Replace("&#36;", "$");
                            strCTerm = strCTerm.Replace("&#37;", "%");
                            strCTerm = strCTerm.Replace("&#38;", "&");
                            drTermsList[0] = objXMLViewTerm.SelectSingleNode("acceliant-job-id").InnerText;
                            drTermsList[1] = objXMLViewTerm.SelectSingleNode("pace-job-id").InnerText;
                            drTermsList[2] = objXMLViewTerm.SelectSingleNode("subject-id").InnerText;
                            drTermsList[3] = objXMLViewTerm.SelectSingleNode("visit-id").InnerText;
                            drTermsList[4] = objXMLViewTerm.SelectSingleNode("section-id").InnerText;
                            drTermsList[5] = strTerm;
                            drTermsList[6] = strCTerm;
                            drTermsList[7] = objXMLViewTerm.SelectSingleNode("confidence").InnerText;
                            drTermsList[8] = objXMLViewTerm.SelectSingleNode("coded-by").InnerText;
                            if (Convert.ToString(objXMLViewTerm.SelectSingleNode("coding-date").InnerText) != string.Empty)
                            {
                                ldtUserDateTime = Convert.ToDateTime(objXMLViewTerm.SelectSingleNode("coding-date").InnerText).AddMinutes(lintMinutes);
                                drTermsList[9] = Convert.ToString(ldtUserDateTime);
                            }
                            else
                                drTermsList[9] = Convert.ToString(objXMLViewTerm.SelectSingleNode("coding-date").InnerText);
                            drTermsList[10] = objXMLViewTerm.SelectSingleNode("c-term-code").InnerText;
                            drTermsList[11] = objXMLViewTerm.SelectSingleNode("coding-status").InnerText;
                            drTermsList[12] = objXMLViewTerm.SelectSingleNode("v-term-id").InnerText;
                            drTermsList[13] = objXMLViewTerm.SelectSingleNode("field-name").InnerText;
                            drTermsList[14] = strDictCode;
                            drTermsList[15] = strDictClass;
                            strVistName = objXMLViewTerm.SelectSingleNode("visit-id").InnerText;
                            strSecName = objXMLViewTerm.SelectSingleNode("section-id").InnerText;
                            strsubid = objXMLViewTerm.SelectSingleNode("subject-id").InnerText;

                            GetVisitSecID(strVistName,strSecName,strTerm,strsubid,ref strVisitID, ref strSecID);
                            drTermsList[16] = strVisitID;
                            drTermsList[17] = strSecID;
                            drTermsList[18] = objXMLViewTerm.SelectSingleNode("mr-row-id").InnerText;                            
                            dtblTermslist.Rows.Add(drTermsList);
                            dtblTermslist.AcceptChanges();
                        }
                    }
                    else
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = "No Terms Found";
                    }
                    dbgJobList.DataSource = dtblTermslist;
                    dbgJobList.DataBind();

                    int intTotalTermCount = Convert.ToInt32(objXMLTermsHeader.Attributes["term-count"].InnerText);
                    string strNotCoded = objXMLTermsHeader.Attributes["notcoded-term-count"].InnerText;
                    string strForReview = objXMLTermsHeader.Attributes["for-review-term-count"].InnerText;
                    string strProvisional = objXMLTermsHeader.Attributes["provisional-term-count"].InnerText;
                    string strCompleted = objXMLTermsHeader.Attributes["completed-term-count"].InnerText;
                    string strIsCodingService = objDBCoding.GetCodingServiceActive();
                    string strDeleted = string.Empty;
                    if (strIsCodingService == "YES")
                        strDeleted = objXMLTermsHeader.Attributes["deleted-term-count"].InnerText;
                    if ((Convert.ToInt32(strProvisional) + Convert.ToInt32(strCompleted)) > 0)
                    {
                        cmdUpdateCRF.Enabled = true;
                    }
                    else
                    {
                        cmdUpdateCRF.Enabled = false;
                    }

                    ctlCustomPaging.intTotalRecords = intTotalTermCount;
                    if (intTotalTermCount > 0)
                    {
                        dtblcount = new DataTable();
                        dtblcount.Columns.Add("TotalTerms");
                        dtblcount.Columns.Add("ForReview");
                        dtblcount.Columns.Add("NotCoded");
                        dtblcount.Columns.Add("Provisional");
                        dtblcount.Columns.Add("Completed");
                        if (strIsCodingService == "YES")
                            dtblcount.Columns.Add("Deleted");

                        DataRow drCount = dtblcount.NewRow();
                        drCount[0] = intTotalTermCount;
                        drCount[1] = strNotCoded;
                        drCount[2] = strForReview;
                        drCount[3] = strProvisional;
                        drCount[4] = strCompleted;
                        if (strIsCodingService == "YES")
                            drCount[5] = strDeleted;

                        dtblcount.Rows.Add(drCount);
                        dtblcount.AcceptChanges();
                        //System.Data.DataColumn newColumn = new System.Data.DataColumn("CodeStatus", typeof(System.String));
                        //newColumn.DefaultValue = Codestatus.Tables[0].Rows[0][0];
                        //dsCodeStatus.Tables[0].Columns.Add(newColumn);

                        dbgTermCount.DataSource = dtblcount;
                        dbgTermCount.DataBind();
                    }
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ExGetTermsList)
            {
                AccLogHandler.LogException(strTrialName, ExGetTermsList);
            }
            finally
            {
                if (dtblTermslist != null)
                    dtblTermslist.Dispose();
                if (dtblcount != null)
                    dtblcount.Dispose();
                if (dtblDicts != null)
                    dtblDicts.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
        protected void dbgJobList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            string[] strarrResourceID = { "RES_SUBCODESTAT_CHK_REV", "RES_SUBCODESTAT_CHK_PROV", "RES_LBL_COMPLETED", "RES_LBL_DELETED", "RES_LBL_CDCHANGEDATA", "RES_LBL_CDDATADELETED" };
            DataTable dtblResource = null;
            GlobalizationManager objGlobalization = null;
            string strTermsStatus = string.Empty;
            string strChangeDataStatus = string.Empty;
            try
            {
                dtblResource = new DataTable();
                objGlobalization = new GlobalizationManager();
                dtblResource = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    LinkButton lnkHeaderjobID = (LinkButton)e.Row.Cells[0].FindControl("lnkHeaderjobID");
                    LinkButton lnkHeaderSubjectid = (LinkButton)e.Row.Cells[1].FindControl("lnkHeaderSubjectid");
                    LinkButton lnkHeaderVisitName = (LinkButton)e.Row.Cells[2].FindControl("lnkHeaderVisitName");
                    LinkButton lnkHeaderSectionName = (LinkButton)e.Row.Cells[3].FindControl("lnkHeaderSectionName");
                    LinkButton lnkHeaderMrRowID = (LinkButton)e.Row.Cells[4].FindControl("lnkHeaderMrRowID");
                    LinkButton lnkHeaderTerm = (LinkButton)e.Row.Cells[5].FindControl("lnkHeaderTerm");
                    LinkButton lnkHeaderLLTTerm = (LinkButton)e.Row.Cells[6].FindControl("lnkHeaderLLTTerm");
                    LinkButton lnkHeaderScore = (LinkButton)e.Row.Cells[7].FindControl("lnkHeaderScore");
                    LinkButton lnkHeaderCodedBy = (LinkButton)e.Row.Cells[8].FindControl("lnkHeaderCodedBy");
                    LinkButton lnkHeaderDate = (LinkButton)e.Row.Cells[9].FindControl("lnkHeaderDate");
                    LinkButton lnkHeaderAuditTrial = (LinkButton)e.Row.Cells[10].FindControl("lnkHeaderAuditTrial");
                    LinkButton lnkHeaderStatus = (LinkButton)e.Row.Cells[11].FindControl("lnkHeaderStatus");

                    lnkHeaderjobID.Text = Convert.ToString(ViewState["HeadingJobID"]);
                    lnkHeaderSubjectid.Text = Convert.ToString(ViewState["HeadingSubjectID"]);
                    lnkHeaderVisitName.Text = Convert.ToString(ViewState["HeadingVisitName"]);
                    lnkHeaderSectionName.Text = Convert.ToString(ViewState["HeadingSectionName"]);
                    lnkHeaderTerm.Text = Convert.ToString(ViewState["HeadingTerm"]);
                    lnkHeaderMrRowID.Text = Convert.ToString(ViewState["HeadingMrRow"]);
                    if (hinhDictClass.Value != "" && hinhDictClass.Value == "MedDRA")
                    {
                        lnkHeaderLLTTerm.Text = Convert.ToString(ViewState["HeadingLLTTerm"]);

                    }
                    else
                        lnkHeaderLLTTerm.Text = Convert.ToString(ViewState["HeadingDrugName"]);                   
                    lnkHeaderScore.Text = Convert.ToString(ViewState["HeadingScore"]);
                    lnkHeaderCodedBy.Text = Convert.ToString(ViewState["HeadingCodedBy"]);
                    lnkHeaderDate.Text = Convert.ToString(ViewState["HeadingDate"]);
                    lnkHeaderAuditTrial.Text = Convert.ToString(ViewState["HeadingAuditTrial"]);
                    lnkHeaderStatus.Text = Convert.ToString(ViewState["HeadingStatus"]);

                    TextBox txtsubjectid = (TextBox)e.Row.Cells[1].FindControl("txtsubjectid");
                    TextBox txtSectionName = (TextBox)e.Row.Cells[3].FindControl("txtSectionName");
                    TextBox txtterm = (TextBox)e.Row.Cells[4].FindControl("txtterm");
                    TextBox txtlltname = (TextBox)e.Row.Cells[5].FindControl("txtlltname");
                    TextBox txtcodedby = (TextBox)e.Row.Cells[7].FindControl("txtcodedby");

                    txtsubjectid.Text = strSubjectIDs;
                    txtterm.Text = strVerbatimTerm;
                    txtlltname.Text = strLLTTerms;
                    txtcodedby.Text = strCodedByFilter;
                    txtSectionName.Text = strSectionName;
                    DisplaySortOrderImages(ViewState["SortExpression"].ToString(), e.Row);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblJobID = (Label)e.Row.Cells[0].FindControl("lblJobID");
                    HiddenField hinhPaceID = (HiddenField)e.Row.Cells[0].FindControl("hinhPaceID");
                    HiddenField hinhDictCode = (HiddenField)e.Row.Cells[0].FindControl("hinhDictCode");
                    HiddenField hinhDictClass = (HiddenField)e.Row.Cells[0].FindControl("hinhDictClass");
                    HiddenField hinhUID = (HiddenField)e.Row.Cells[0].FindControl("hinhUID");
                    HiddenField hinhVTermID = (HiddenField)e.Row.Cells[0].FindControl("hinhVTermID");
                    HiddenField hinhFieldName = (HiddenField)e.Row.Cells[0].FindControl("hinhFieldName");
                    HiddenField hinhCTermID = (HiddenField)e.Row.Cells[0].FindControl("hinhCTermID");
                    HiddenField hinhVisitID = (HiddenField)e.Row.Cells[0].FindControl("HinhVisitID");
                    HiddenField hinhSecID = (HiddenField)e.Row.Cells[0].FindControl("HinhSectionID");
                    LinkButton lnkSubjectID = (LinkButton)e.Row.Cells[0].FindControl("lnkSubjectID");                
                    Label lblVisitName = (Label)e.Row.Cells[2].FindControl("lblVisitName");
                    
                    Label lblSectionName = (Label)e.Row.Cells[3].FindControl("lblSectionName");
                    Label lblMrRowId = (Label)e.Row.Cells[4].FindControl("lblMrRowId");
                    Label lblTerm = (Label)e.Row.Cells[5].FindControl("lblTerm");
                    LinkButton lnkLLTName = (LinkButton)e.Row.Cells[6].FindControl("lnkLLTName");
                    Label lblScore = (Label)e.Row.Cells[7].FindControl("lblScore");
                    Label lblCodedBy = (Label)e.Row.Cells[8].FindControl("lblCodedBy");
                    Label lblDate = (Label)e.Row.Cells[9].FindControl("lblDate");
                    LinkButton lnkAuditTrial = (LinkButton)e.Row.Cells[10].FindControl("lnkAuditTrial");
                    HiddenField hinhStatus = (HiddenField)e.Row.Cells[11].FindControl("hinhStatus");
                    DropDownList ddlStatus = (DropDownList)e.Row.Cells[11].FindControl("ddlStatus");
                    ImageButton imgSuggestion = (ImageButton)e.Row.Cells[12].FindControl("imgSuggestion");

                    ddlStatus.DataSource = dtblResource;
                    ddlStatus.DataTextField = "RESOURCEVALUE";
                    ddlStatus.DataBind();

                    lblJobID.Text = (string)DataBinder.Eval(e.Row.DataItem, "JobID");
                    hinhPaceID.Value = (string)DataBinder.Eval(e.Row.DataItem, "PaceJobID");
                    hinhDictCode.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictCode");
                    hinhDictClass.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictClass");
                    hinhUID.Value = (string)DataBinder.Eval(e.Row.DataItem, "UID");
                    hinhVTermID.Value = (string)DataBinder.Eval(e.Row.DataItem, "VTermID");
                    hinhFieldName.Value = (string)DataBinder.Eval(e.Row.DataItem, "FieldName");
                    lnkSubjectID.Text = (string)DataBinder.Eval(e.Row.DataItem, "SubjectID");
                    lblVisitName.Text = (string)DataBinder.Eval(e.Row.DataItem, "VisitName");
                    hinhVisitID.Value = (string)DataBinder.Eval(e.Row.DataItem, "VistID");
                    lblSectionName.Text = (string)DataBinder.Eval(e.Row.DataItem, "SectionName");
                    hinhSecID.Value = (string)DataBinder.Eval(e.Row.DataItem, "SectionID");
                    lblTerm.Text = (string)DataBinder.Eval(e.Row.DataItem, "Term");
                    lnkLLTName.Text = (string)DataBinder.Eval(e.Row.DataItem, "LLTName");
                    if (lnkLLTName.Text == "DO NOT CODE" || lnkLLTName.Text == "QUERY")
                        lnkLLTName.Enabled = false;
                    else
                        lnkLLTName.Attributes.Add("onclick", "javascript:return OpenLLTName('" + lblJobID.Text + "','" + hinhPaceID.Value + "', '" + hinhVTermID.Value + "','" + hinhUID.Value + "','" + hinhFieldName.Value + "')");
                    lblScore.Text = (string)DataBinder.Eval(e.Row.DataItem, "Score");
                    lblCodedBy.Text = (string)DataBinder.Eval(e.Row.DataItem, "CodedBy");
                    lblDate.Text = (string)DataBinder.Eval(e.Row.DataItem, "Date");
                    lnkAuditTrial.Text = "Audit Trial";
                    lblMrRowId.Text = (string)DataBinder.Eval(e.Row.DataItem, "MrrowID");
                    hinhVTermID.Value = hinhVTermID.Value.Replace(" ", "&nbsp;");
                    hinhVTermID.Value = hinhVTermID.Value.Replace("%", "&#37;");
                    hinhVTermID.Value = hinhVTermID.Value.Replace("&", "&amp;");
                    hinhVTermID.Value = hinhVTermID.Value.Replace("'", "&apos;");

                    string strTerm = lblTerm.Text;
                    strTerm = Server.UrlEncode(strTerm);

                    lnkAuditTrial.Attributes.Add("onclick", "javascript:return OpenAuditTrial('" + lblJobID.Text + "','" + hinhPaceID.Value + "', '" + hinhVTermID.Value + "', '" + strTerm + "' )");
                    GetTermStatus(lblJobID.Text, lnkSubjectID.Text, lblVisitName.Text, lblSectionName.Text, hinhFieldName.Value, Server.UrlDecode(strTerm), ref strTermsStatus, ref strChangeDataStatus);
                    if (strTermsStatus == "D")
                    {
                        ddlStatus.SelectedIndex = 3;
                        ddlStatus.Enabled = false;
                        imgSuggestion.Enabled = false;
                        hinhStatus.Value = "Deleted";
                    }
                    else if (strChangeDataStatus == "Y")
                    {
                        ddlStatus.SelectedIndex = 4;
                        ddlStatus.Enabled = false;
                        imgSuggestion.Enabled = false;
                        hinhStatus.Value = "Data Changed";
                    }
                    else if (strChangeDataStatus == "D"||strChangeDataStatus == "R")
                    {
                        ddlStatus.SelectedIndex = 5;
                        ddlStatus.Enabled = false;
                        imgSuggestion.Enabled = false;
                        hinhStatus.Value = "Data Deleted";
                    }
                    else
                    {
                        hinhStatus.Value = (string)DataBinder.Eval(e.Row.DataItem, "Status");
                        if (hinhStatus.Value == "FOR REVIEW")
                        {
                            ddlStatus.SelectedIndex = 0;
                        }
                        else if (hinhStatus.Value == "PROVISIONAL")
                        {
                            ddlStatus.SelectedIndex = 1;
                        }
                        else if (hinhStatus.Value == "COMPLETED")
                        {
                            ddlStatus.SelectedIndex = 2;
                        }
                            ddlStatus.Items.RemoveAt(5);
                            ddlStatus.Items.RemoveAt(4);
                    }
                    ddlStatus.Attributes.Add("OnChange", "javascript:return SelectStatus('" + lblJobID.Text + "', '" + hinhPaceID.Value + "', '" + hinhVTermID.Value + "','" + hinhUID.Value + "','" + ddlStatus.ClientID + "', '" + lnkSubjectID.Text + "', '" + lblVisitName.Text + "','" + lblSectionName.Text + "','" + strTerm + "','" + hinhFieldName.Value + "','" + hinhDictCode.Value + "','" + hinhDictClass.Value + "','" + hinhDictID.Value + "')");
                    imgSuggestion.ImageUrl = "../Images/Suggestion.png";

                    string strCrfObjectID = string.Empty;
                    GetCrfObjectID(strTrialName, lnkSubjectID.Text, ref strCrfObjectID);
                    Session["CRFOBJECTID"] = strCrfObjectID;
                }
            }
            catch (Exception ExdbgPrefferedTermListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgPrefferedTermListRowDataBound);
            }
        }
        private void GetTermStatus(string pstrJobID, string pstrSubID, string pstrVisitName, string pstrSectionName, string pstrFieldName, string pstrTerm, ref string pstrTerms, ref string pstrChangeStatus)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblTermlist = new DataTable();
            try
            {
                strSQL = "SELECT TERMSTATUS,CHANGESTATUS FROM TERMVALUE WHERE SUBID = '" + pstrSubID + "'" +
                                            " AND VISITNAME = '" + pstrVisitName + "' AND SECTIONNAME = '" + pstrSectionName + "'" +
                                            " AND FIELDNAME = '" + pstrFieldName + "' AND TERM = '" + pstrTerm.Replace("'", "''") + "'" +
                                            " AND JOBID = '" + pstrJobID + "'";
                objDBHelper = new DBHelper(strTrialName);
                //pstrTerms = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                dtblTermlist = objDBHelper.FillDataTable(strSQL.ToString());
                if (dtblTermlist.Rows.Count >= 0)
                {
                    pstrTerms = Convert.ToString(dtblTermlist.Rows[0][0]);
                    pstrChangeStatus = Convert.ToString(dtblTermlist.Rows[0][1]);
                }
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
        private void GetVisitSecID(string pstrVistName, string pstrSecName, string pstrTerm,string pstrSubID, ref string  pstrVisitID, ref string pstrSecID)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            objDBHelper = new DBHelper(strTrialName);
            DataTable  dtblVisitSecID = new DataTable();
            try
            {
                strSQL = "SELECT VISITID , SECTIONID  FROM TERMVALUE WHERE VISITNAME = '" + pstrVistName + "' AND SECTIONNAME = '" + pstrSecName + "'" +
                           " AND SUBID = '" + pstrSubID + "' AND TERM = '" + pstrTerm.Replace("'", "''") +"'";
                dtblVisitSecID = objDBHelper.FillDataTable(strSQL.ToString());
                if (dtblVisitSecID.Rows.Count >= 0)
                {
                    pstrVisitID = Convert.ToString(dtblVisitSecID.Rows[0][0]);
                    pstrSecID = Convert.ToString(dtblVisitSecID.Rows[0][1]);
                }
            }
            catch (Exception ExGetVisitSecID)
            {
                AccLogHandler.LogException(strTrialName, ExGetVisitSecID);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
        }
        protected void dbgTermCount_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            DBCoding objDBCoding = new DBCoding();
            string strDeleted = string.Empty;
            strDeleted = objDBCoding.GetCodingServiceActive();
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {

                    Label lblTotal = (Label)e.Row.Cells[0].FindControl("lblTotal");
                    Label lblReview = (Label)e.Row.Cells[2].FindControl("lblReview");
                    Label lblNotCoded = (Label)e.Row.Cells[1].FindControl("lblNotCoded");
                    Label lblProvisional = (Label)e.Row.Cells[3].FindControl("lblProvisional");
                    Label lblCompleted = (Label)e.Row.Cells[4].FindControl("lblCompleted");
                  

                    lblTotal.Text = (string)DataBinder.Eval(e.Row.DataItem, "TotalTerms");
                    lblReview.Text = (string)DataBinder.Eval(e.Row.DataItem, "ForReview");
                    lblNotCoded.Text = (string)DataBinder.Eval(e.Row.DataItem, "NotCoded");
                    lblProvisional.Text = (string)DataBinder.Eval(e.Row.DataItem, "Provisional");
                    lblCompleted.Text = (string)DataBinder.Eval(e.Row.DataItem, "Completed");
                    if (strDeleted == "YES")
                    {
                        Label lblDeleted = (Label)e.Row.Cells[5].FindControl("lblDeleted");
                        string deleted = (string)DataBinder.Eval(e.Row.DataItem, "Deleted");
                        lblDeleted.Text = (string)DataBinder.Eval(e.Row.DataItem, "Deleted");
                    }
                    else
                        dbgTermCount.Columns[5].Visible = false;
                }
            }
            catch (Exception ExdbgPrefferedTermListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgPrefferedTermListRowDataBound);
            }
        }
        protected void dbgJobList_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Suggestion")
            {
                Server.Transfer("Suggestion.aspx?PageSelected=Suggestion&SelectedValue=" + Server.UrlEncode(e.CommandArgument.ToString()));
            }
            if (e.CommandName == "CRF")
            {              
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                LinkButton lnkSubjectID = (LinkButton)row.FindControl("lnkSubjectID");
                string strCrfObjectID = lnkSubjectID.Text;
                GetCrfObjectID(strTrialName, lnkSubjectID.Text, ref strCrfObjectID);
                Session["CRFOBJECTID"] = strCrfObjectID;
                HiddenField hinhVisitID = (HiddenField)row.FindControl("HinhVisitID");
                HiddenField hinhSecID = (HiddenField)row.FindControl("HinhSectionID");
                string lstrPath = "~/CRF/SectionCRF.aspx?TRANID=CT101&VISITID=" + hinhVisitID.Value + "&SECTIONID=" + hinhSecID.Value;
                Server.Transfer(lstrPath);            
            }
            
        }
        protected void ddlStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeTermCodingStatus();
        }
        protected void cmdUpdateCRF_Click(object sender, EventArgs e)
        {
            UpdateCRF();
        }
        private string UpdateCRF()
        {
            string strXMLPaceJobListResponse = string.Empty;
            string strXMLPaceTermsResponse = string.Empty;
            string strXMLPaceExportResponse = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblUpdateCRF = null;
            DBHelper objDBHelper = null;
            DataTable dtblDicts = null;
            string strPacePath = string.Empty;
            DBCoding objDBCoding = null;
            string strReponseStatus = string.Empty;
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
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                    return lblStatusMsg.Text;
                }

                strQuery.Length = 0;
                strQuery.Append("select count(*) from TERMVALUE inner join tbljoblist on tbljoblist.JOBID = TERMVALUE.JOBID where PACEJOBID='" + hinhPaceJobID.Value + "'");
                objDBHelper = new DBHelper(strTrialName);
                int intCRFRecPerPage = Convert.ToInt16(objDBHelper.ExecuteScalar(strQuery.ToString()));
                int pIntCurrentPage = 1;
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                intPageNum = (intCurrentPage - 1) + 1;
                objDBCoding.UpdateCRF(strTrialName, strLoginID, hinhPaceJobID.Value, strDictCode, strDictClass, intPageNum, intCRFRecPerPage, strSortField, strSubjectIDs, strVerbatimTerm, strLLTTerms, strCodedByFilter, strJobIDFilter, ref strXMLPaceJobListResponse, ref strXMLPaceTermsResponse, ref strXMLPaceExportResponse);
                #region "GET-CODING-JOB-STATUS"
                strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceJobListResponse, "GET-CODING-JOB-STATUS");
                if (strReponseStatus != "Success")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = strReponseStatus;
                    return lblStatusMsg.Text;
                }
                #endregion "GET-CODING-JOB-STATUS"

                #region "GET-PROTOCOL-TERMS-LIST"
                strReponseStatus = "";
                strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceTermsResponse, "GET-PROTOCOL-TERMS-LIST");
                if (strReponseStatus != "Success")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = strReponseStatus;
                    return lblStatusMsg.Text;
                }
                #endregion "GET-PROTOCOL-TERMS-LIST"

                #region "GET-EXPORT-STRUCTURE"
                strReponseStatus = "";
                strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceExportResponse, "GET-EXPORT-STRUCTURE");
                if (strReponseStatus != "Success")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = strReponseStatus;
                    return lblStatusMsg.Text;
                }
                #endregion "GET-EXPORT-STRUCTURE"

                //Parse the Export structure and get the field names and titles
                XmlDocument objXMLExportStruct = new XmlDocument();
                objXMLExportStruct.LoadXml(strXMLPaceExportResponse);
                XmlNode objFieldNode = objXMLExportStruct.SelectSingleNode("//pace-res/pace-rsb");
                System.Collections.Hashtable htDictCols = new System.Collections.Hashtable();
                System.Collections.Hashtable htAltCols = new System.Collections.Hashtable();

                foreach (XmlNode objTableNode in objFieldNode.ChildNodes)
                {
                    string strAltDict = objTableNode.Attributes["name"].InnerText;
                    if (strAltDict.ToUpper().Trim() == "DICT_HIERARCHY")
                    {
                        foreach (XmlNode objFields in objTableNode.ChildNodes)
                        {
                            htDictCols.Add(objFields.Attributes["title"].InnerText.ToUpper(), objFields.Attributes["field-name"].InnerText.ToUpper());
                        }
                    }
                    if (strAltDict.ToUpper().Trim() == "ALT_HIERARCHY")
                    {
                        foreach (XmlNode objFields in objTableNode.ChildNodes)
                        {
                            htAltCols.Add(objFields.Attributes["title"].InnerText.ToUpper(), objFields.Attributes["field-name"].InnerText.ToUpper());
                        }
                    }
                }

                //Load the JOB List XML
                XmlDocument objXMLJobDetails = new XmlDocument();
                objXMLJobDetails.LoadXml(strXMLPaceJobListResponse);
                XmlNode objJobs = objXMLJobDetails.SelectSingleNode("//pace-res/pace-rsb/coding-job-list");

                //Load the Terms List XML
                XmlDocument objXMLTermsList = new XmlDocument();
                objXMLTermsList.LoadXml(strXMLPaceTermsResponse);
                XmlNode objTerms = objXMLTermsList.SelectSingleNode("//pace-res/pace-rsb/protocol-terms-list/terms-list");

                string strPaceJobIdTerm = "";
                string strAccJobIdTerm = "";
                string strVTerm = "";
                string strCTerm = "";
                string strCTermCode = "";
                string strCodingStatusTerm = "";
                string strCodingDate = "";
                string strVTermId = "";
                string strSiteId = "";
                string strSubjectId = "";
                string strVisitId = "";
                string strSectionId = "";
                string strFieldName = "";
                string strDictHierarchy = "";

                //Get the DICT and ALT hierarchy Tables Names based on DICT CODE
                string strDictHierarchyTableName = strDictCode.Replace(".", "");
                strDictHierarchyTableName = strDictHierarchyTableName.ToUpper() + "_DICT";

                string strAltHierarchyTableName = strDictCode.Replace(".", "");
                strAltHierarchyTableName = strAltHierarchyTableName.ToUpper() + "_ALT";

                //Get the Join By Code from CODED TERMS For The Dictionary
                string strJoinByCode = "";
                strQuery.Length = 0;
                strQuery.Append("SELECT DISTINCT(DICT_JOINCODE) FROM CODEDTERMS WHERE DICT_CLASS = '" + strDictClass + "' AND DICT_CODE = '" + strDictCode + "'");
                strJoinByCode = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (strJoinByCode == "")
                {
                    return "No Join By Code found for Dictionary";
                }
                strJoinByCode = strJoinByCode.Replace("_", " ").ToUpper();

                string strAccJobid = "";
                string strPaceJobId = "";
                string strjobStatus = "";
                string strCodingStatus = "";
                string strLastActivityDate = "";
                string strDeletedStatus = "";
                string strCount = "";
                string strJobID = "";
                bool blnUpdateProvisional = false;

                foreach (XmlNode objJob in objJobs.ChildNodes)
                {
                    strAccJobid = objJob.Attributes["acceliant-job-id"].InnerText;
                    strPaceJobId = objJob.Attributes["pace-job-id"].InnerText;
                    strjobStatus = objJob.Attributes["job-status"].InnerText;
                    strCodingStatus = objJob.Attributes["coding-status"].InnerText;
                    strLastActivityDate = objJob.Attributes["last-activity-date"].InnerText;
                    strDeletedStatus = objJob.Attributes["deleted-yn"].InnerText;
                    if (strJobID != "")
                    {
                        if (strJobID != strAccJobid)
                        {
                            continue;
                        }
                    }
                    if (strDeletedStatus == "N" && strLastActivityDate.Trim() != "")
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT UPDATECRF FROM TBLJOBLIST WHERE JOBID = '" + strAccJobid + "' AND (LAST_ACTIVITY_DATE IS NULL OR LAST_ACTIVITY_DATE <= ");
                        if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            strQuery.Append("TO_DATE('" + strLastActivityDate + "', 'YYYY-MM-DD HH24:MI:SS'))");
                        }
                        else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            strQuery.Append("CONVERT(DATETIME, '" + strLastActivityDate + "', 110))");
                        }

                        dtblUpdateCRF = new DataTable();
                        dtblUpdateCRF = objDBHelper.FillDataTable(strQuery.ToString());
                        strCount = "";
                        for (int i = 0; i < dtblUpdateCRF.Rows.Count; i++)
                        {
                            strCount = strCount + dtblUpdateCRF.Rows[i]["UPDATECRF"].ToString() + ',';
                        }
                        dtblUpdateCRF.Dispose();

                        if (strCount != "")
                        {
                            int intTermsCountInsert = 0;
                            string[] arrUpdateType = strCount.Split(',');
                            foreach (string strUpdType in arrUpdateType)
                            {
                                if (strUpdType.Trim().ToUpper() == "P")
                                {
                                    blnUpdateProvisional = true;
                                }
                            }

                            foreach (XmlNode objTermDetails in objTerms.ChildNodes)
                            {
                                strPaceJobIdTerm = objTermDetails.SelectSingleNode("pace-job-id").InnerText.ToString();
                                strAccJobIdTerm = objTermDetails.SelectSingleNode("acceliant-job-id").InnerText.ToString();
                                if (strAccJobid != strAccJobIdTerm)
                                {
                                    continue;
                                }
                                intTermsCountInsert = intTermsCountInsert + 1;
                                strVTerm = objTermDetails.SelectSingleNode("v-term").InnerText.ToString().Replace("'", "''");
                                strCTerm = objTermDetails.SelectSingleNode("c-term").InnerText.ToString().Replace("'", "''");
                                strCTermCode = objTermDetails.SelectSingleNode("c-term-code").InnerText.ToString();
                                strCodingStatusTerm = objTermDetails.SelectSingleNode("coding-status").InnerText.ToString().Replace("'", "''");
                                //if (strCodingStatusTerm.ToUpper().Trim() == "FOR REVIEW")
                                //{
                                //    continue;
                                //}
                                if (strCodingStatusTerm.ToUpper().Trim() == "PROVISIONAL" && blnUpdateProvisional == false)
                                {
                                    continue;
                                }
                                strCodingDate = objTermDetails.SelectSingleNode("coding-date").InnerText.ToString();
                                strVTermId = objTermDetails.SelectSingleNode("v-term-id").InnerText.ToString();
                                strSiteId = objTermDetails.SelectSingleNode("site-id").InnerText.ToString();
                                strSubjectId = objTermDetails.SelectSingleNode("subject-id").InnerText.ToString();
                                strVisitId = objTermDetails.SelectSingleNode("visit-id").InnerText.ToString();
                                strSectionId = objTermDetails.SelectSingleNode("section-id").InnerText.ToString();
                                strFieldName = objTermDetails.SelectSingleNode("field-name").InnerText.ToString();
                                strDictHierarchy = objTermDetails.SelectSingleNode("dict-hierarchy").InnerText.ToString().Replace("'", "''");
                                strVTerm = strVTerm.Replace("&#35;", "#");
                                strVTerm = strVTerm.Replace("&#36;", "$");
                                strVTerm = strVTerm.Replace("&#37;", "%");
                                strVTerm = strVTerm.Replace("&#38;", "&");
                                strCTerm = strCTerm.Replace("&#35;", "#");
                                strCTerm = strCTerm.Replace("&#36;", "$");
                                strCTerm = strCTerm.Replace("&#37;", "%");
                                strCTerm = strCTerm.Replace("&#38;", "&");
                                strDictHierarchy = strDictHierarchy.Replace("&#35;", "#");
                                strDictHierarchy = strDictHierarchy.Replace("&#36;", "$");
                                strDictHierarchy = strDictHierarchy.Replace("&#37;", "%");
                                strDictHierarchy = strDictHierarchy.Replace("&#38;", "&");
                                if (strCodingStatusTerm.ToUpper().Trim() == "FOR REVIEW")
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append("UPDATE TERMVALUE SET AUTOTERMTEXT = '',AUTOTERMCODE = '',TERMCODE = '' WHERE JOBID = '" + strAccJobid + "' AND SUBID = '" + strSubjectId + "' AND FIELDNAME = '" + strFieldName + "' AND VISITNAME = '" + strVisitId + "' AND TERM = '" + strVTerm + "' AND SECTIONNAME = '" + strSectionId + "'");
                                    int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                                    continue;
                                }

                                XmlNode objAltHierarchy = objTermDetails.SelectSingleNode("alt-hierarchy-list");
                                string strTermJoinCode = "";
                                strDictHierarchy = strDictHierarchy.Replace("||", "^");
                                string[] arrDictHierarchy = strDictHierarchy.Split('^');
                                for (int intTermDet = 0; intTermDet < arrDictHierarchy.Length; ++intTermDet)
                                {
                                    if (arrDictHierarchy[intTermDet].ToString().Trim().ToUpper().IndexOf(strJoinByCode) > 0)
                                    {
                                        strTermJoinCode = arrDictHierarchy[intTermDet].ToString().ToUpper().Trim().Replace("(" + strJoinByCode + ")", "");
                                        break;
                                    }
                                }
                                strDictHierarchy = strDictHierarchy.Replace("^", "||");

                                strQuery.Length = 0;
                                strQuery.Append("SELECT AUTOTERMTEXT, AUTOTERMCODE, TERMCODE FROM TERMVALUE WHERE JOBID = '" + strAccJobid + "' AND SUBID = '" + strSubjectId + "'");
                                strQuery.Append(" AND FIELDNAME = '" + strFieldName + "' AND VISITNAME = '" + strVisitId + "' AND TERM = '" + strVTerm + "' AND SECTIONNAME = '" + strSectionId + "'");
                                dtblUpdateCRF = objDBHelper.FillDataTable(strQuery.ToString());

                                string strAutoTermCodeDB = "";
                                string strTermJoinCodeDB = "";
                                string strAutoTermTextDB = "";

                                for (int j = 0; j < dtblUpdateCRF.Rows.Count; j++)
                                {
                                    if (dtblUpdateCRF.Rows[j]["AUTOTERMCODE"].ToString().Trim() != "")
                                    {
                                        strAutoTermCodeDB = dtblUpdateCRF.Rows[j]["AUTOTERMCODE"].ToString();
                                        strTermJoinCodeDB = dtblUpdateCRF.Rows[j]["TERMCODE"].ToString();
                                        strAutoTermTextDB = dtblUpdateCRF.Rows[j]["AUTOTERMTEXT"].ToString();
                                        break;
                                    }
                                }

                                if (strAutoTermCodeDB == strCTermCode && strTermJoinCodeDB == strTermJoinCode)
                                {
                                    string[] strarrAutoTermText = null;
                                    string[] strarrDictHierarchy = null;
                                    String[] strSeparator = { "||" };

                                    if (strDictHierarchyTableName.Trim().ToUpper().StartsWith("MEDDRA"))
                                    {
                                        strarrAutoTermText = strAutoTermTextDB.Split(strSeparator, StringSplitOptions.None);
                                        strarrDictHierarchy = strDictHierarchy.Split(strSeparator, StringSplitOptions.None);
                                        //if (strarrAutoTermText[7].Trim().ToUpper().Equals(strarrDictHierarchy[7].Trim().ToUpper()))
                                        //{
                                        //    continue;
                                        //}
                                    }
                                    else if (strDictHierarchyTableName.Trim().ToUpper().StartsWith("WHODRUG"))
                                    {
                                        strarrAutoTermText = strAutoTermTextDB.Split(strSeparator, StringSplitOptions.None);
                                        strarrDictHierarchy = strDictHierarchy.Split(strSeparator, StringSplitOptions.None);
                                        if (strarrAutoTermText[8].Trim().ToUpper().Equals(strarrDictHierarchy[8].Trim().ToUpper()))
                                        {
                                            continue;
                                        }
                                    }
                                    
                                }
                                
                                try
                                {
                                    strQuery.Length = 0;
                                    strQuery.Append("UPDATE TERMVALUE SET");
                                    strQuery.Append(" AUTOTERMTEXT = '" + strDictHierarchy + "', ");
                                    strQuery.Append(" AUTOTERMCODE = '" + strCTermCode + "', ");
                                    strQuery.Append(" TERMCODE = '" + strTermJoinCode + "' ");
                                    strQuery.Append("WHERE ");
                                    strQuery.Append("JOBID = '" + strAccJobid + "' AND ");
                                    strQuery.Append("SUBID = '" + strSubjectId + "' AND ");
                                    strQuery.Append("FIELDNAME = '" + strFieldName + "' AND ");
                                    strQuery.Append("VISITNAME = '" + strVisitId + "' AND ");
                                    strQuery.Append("TERM = '" + strVTerm + "' AND ");
                                    strQuery.Append("SECTIONNAME = '" + strSectionId + "'");

                                    int intNoOfRowsAff = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                                    if (intNoOfRowsAff < 1)
                                    {
                                        lblStatusMsg.Text = "";
                                        lblStatusMsg.Text = "No Records found for the query to update";
                                        continue;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    return "Error Updating Term Value";
                                }
                            }
                            //Last Activity Date has changed. Update TBL Job List
                            if (intTermsCountInsert > 0)
                            {
                                strQuery.Length = 0;
                                strQuery.Append("UPDATE TBLJOBLIST SET LAST_ACTIVITY_DATE = ");
                                //TO_DATE('" + strLastActivityDate + "', 'MM-DD-YYYY HH24:MI:SS') WHERE JOBID = '" + strAccJobid + "'");
                                if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    strQuery.Append("TO_DATE('" + strLastActivityDate + "', 'YYYY-MM-DD HH24:MI:SS')");
                                }
                                else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    strQuery.Append("CONVERT(DATETIME, '" + strLastActivityDate + "', 110)");
                                }
                                strQuery.Append(" WHERE JOBID = '" + strAccJobid + "'");
                                strCount = "";
                                strCount = Convert.ToString(objDBHelper.ExecuteNonQuery(strQuery.ToString()));
                                if (strCount == "1")
                                {
                                    return "TBL JOBLIST Updated Successfully";
                                }
                            }

                        }
                    }
                    objDBCoding.UpdateJobStatus(strTrialName, strAccJobid, hinhPaceJobID.Value);
                }
                return "Success";
            }
            catch (Exception ExUpdateCRF)
            {
                AccLogHandler.LogException(strTrialName, ExUpdateCRF);
                return "Error";
            }
            finally
            {
                if (dtblDicts != null)
                    dtblDicts.Dispose();
                if (dtblUpdateCRF != null)
                    dtblUpdateCRF.Dispose();
                if (objDBHelper != null)
                    objDBHelper = null;
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
        private int InsertDictHierarchyData(string strDictHierarchyTableName, string strTermJoinCode, string strDictHierarchyData, System.Collections.Hashtable htDictCols)
        {
            string strAltExists = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            int intDictInsRows = 0;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM " + strDictHierarchyTableName + " WHERE JOIN_CODE = '" + strTermJoinCode + "'");
                objDBHelper = new DBHelper(strTrialName);
                strAltExists = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (strAltExists == "0")
                {
                    strDictHierarchyData = strDictHierarchyData.ToString().Replace("||", "^");
                    strDictHierarchyData = strDictHierarchyData.Trim('^');
                    strDictHierarchyData = strDictHierarchyData.Replace("'", "''");
                    string[] arrDictHierarchyData = strDictHierarchyData.Split('^');
                    string strDictInsertSQLColsPart = "";
                    string strDictInsertSQLDataPart = "";
                    string strFieldTitle = "";
                    string strColName = "";
                    string strColData = "";
                    foreach (string strDictData in arrDictHierarchyData)
                    {
                        if (strDictData.Trim() == "")
                        {
                            continue;
                        }
                        strFieldTitle = strDictData.Substring(strDictData.LastIndexOf("(") + 1, strDictData.LastIndexOf(")") - strDictData.LastIndexOf("(") - 1);
                        strColName = htDictCols[strFieldTitle.ToUpper().Trim()].ToString();
                        strColData = strDictData.Substring(0, strDictData.LastIndexOf("("));

                        if (strDictInsertSQLColsPart == "")
                        {
                            strDictInsertSQLColsPart = strColName;
                        }
                        else
                        {
                            strDictInsertSQLColsPart = strDictInsertSQLColsPart + ", " + strColName;
                        }

                        if (strDictInsertSQLDataPart == "")
                        {
                            strDictInsertSQLDataPart = "'" + strColData + "'";
                        }
                        else
                        {
                            strDictInsertSQLDataPart = strDictInsertSQLDataPart + ", " + "'" + strColData + "'";
                        }
                    }
                    if (strDictInsertSQLColsPart != string.Empty && strDictInsertSQLDataPart != string.Empty)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO " + strDictHierarchyTableName + " ");
                        strQuery.Append(" (JOIN_CODE, " + strDictInsertSQLColsPart + ") VALUES (");
                        strQuery.Append("'" + strTermJoinCode + "', " + strDictInsertSQLDataPart + ")");
                        intDictInsRows = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                    }
                }
            }
            catch (Exception ExInsertDictHierarchyData)
            {
                intDictInsRows = -1;
                AccLogHandler.LogException(strTrialName, ExInsertDictHierarchyData);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return intDictInsRows;
        }
        private int InsertAltHierarchyData(string strAltHierarchyTableName, string strTermJoinCode, XmlNode objAltHierarchy, System.Collections.Hashtable htAltCols)
        {
            string strAltHierarchy = string.Empty;
            string strAltExists = string.Empty;
            int intAltInsRows = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM " + strAltHierarchyTableName + " WHERE JOIN_CODE = '" + strTermJoinCode + "'");
                objDBHelper = new DBHelper(strTrialName);
                strAltExists = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (strAltExists == "0")
                {
                    foreach (XmlNode objAltHierarchyDet in objAltHierarchy.ChildNodes)
                    {
                        strAltHierarchy = objAltHierarchyDet.InnerText.ToString().Replace("||", "^");
                        strAltHierarchy = strAltHierarchy.Trim('^');
                        strAltHierarchy = strAltHierarchy.Replace("'", "''");
                        string[] arrAltHierarchy = strAltHierarchy.Split('^');
                        string strAltInsertSQLColsPart = "";
                        string strAltInsertSQLDataPart = "";
                        string strFieldTitle = "";
                        string strColName = "";
                        string strColData = "";
                        foreach (string strAltData in arrAltHierarchy)
                        {
                            if (strAltData.Trim() == "")
                            {
                                continue;
                            }
                            strFieldTitle = strAltData.Substring(strAltData.LastIndexOf("(") + 1, strAltData.LastIndexOf(")") - strAltData.LastIndexOf("(") - 1);
                            strColName = htAltCols[strFieldTitle.ToUpper().Trim()].ToString();
                            strColData = strAltData.Substring(0, strAltData.LastIndexOf("("));

                            if (strAltInsertSQLColsPart == "")
                            {
                                strAltInsertSQLColsPart = strColName;
                            }
                            else
                            {
                                strAltInsertSQLColsPart = strAltInsertSQLColsPart + ", " + strColName;
                            }

                            if (strAltInsertSQLDataPart == "")
                            {
                                strAltInsertSQLDataPart = "'" + strColData + "'";
                            }
                            else
                            {
                                strAltInsertSQLDataPart = strAltInsertSQLDataPart + ", " + "'" + strColData + "'";
                            }
                        }
                        if (strAltInsertSQLColsPart != string.Empty && strAltInsertSQLDataPart != string.Empty)
                        {
                            strQuery.Length = 0;
                            strQuery.Append("INSERT INTO " + strAltHierarchyTableName + " ");
                            strQuery.Append(" (JOIN_CODE, " + strAltInsertSQLColsPart + ") VALUES (");
                            strQuery.Append("'" + strTermJoinCode + "', " + strAltInsertSQLDataPart + ")");
                            intAltInsRows = objDBHelper.ExecuteNonQuery(strQuery.ToString());
                        }
                    }
                }
            }
            catch (Exception ExInsertAltHierarchyData)
            {
                intAltInsRows = -1;
                AccLogHandler.LogException(strTrialName, ExInsertAltHierarchyData);
            }
            finally
            {
                if (objDBHelper != null)
                    objDBHelper = null;
            }
            return intAltInsRows;
        }
        //Call below method for drop down in coding status(review, provisional, completed)
        private string ChangeTermCodingStatus()
        {
            int intNoOfRowsAff = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DBCoding objDBCoding = null;
            IDbConnection dconChangeCodingStatus = null;
            IDbTransaction dtrChangeCodingStatus = null;
            string strResult = string.Empty;
            string strPacePath = string.Empty;
            string strReponseStatus = string.Empty;
            string strXMLPaceResponse = string.Empty;
            try
            {
                strResult = "Success";
                objDBCoding = new DBCoding();
                objDBHelper = new DBHelper(strTrialName);
                dconChangeCodingStatus = objDBHelper.GetConnObject();
                dtrChangeCodingStatus = dconChangeCodingStatus.BeginTransaction();
                objDBCoding.GetPacePath(strTrialName, ref strPacePath);
                if (strPacePath == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                    strResult = lblStatusMsg.Text;
                }

                hinhStatus.Value = hinhStatus.Value.ToUpper();
                if (hinhStatus.Value != "DELETED" && hinhStatus.Value != "DATA CHANGED" && hinhStatus.Value != "DATA DELETED")
                {
                    #region "UPDATE-CODING-STATUS"
                    objDBCoding.UpdateCodingStatus(strTrialName, strLoginID, ViewState["DictCode"].ToString(), ViewState["DictClass"].ToString(), hinhPaceJobID.Value, hinhVTermsID.Value, hinhUIDs.Value, hinhStatus.Value, ref strXMLPaceResponse);
                    strReponseStatus = "";
                    strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceResponse, "UPDATE-CODING-STATUS");
                    if (strReponseStatus != "Success")
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = strReponseStatus;
                        strResult = lblStatusMsg.Text;
                    }
                }
                else if (hinhStatus.Value != "DATA CHANGED" && hinhStatus.Value != "DATA DELETED")
                {
                    objDBCoding.UpdateCodingStatus(strTrialName, strLoginID, ViewState["DictCode"].ToString(), ViewState["DictClass"].ToString(), hinhPaceJobID.Value, hinhVTermsID.Value, hinhUIDs.Value, hinhStatus.Value, ref strXMLPaceResponse);
                    strReponseStatus = "";
                    strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceResponse, "UPDATE-CODING-STATUS");
                    if (strReponseStatus != "Success")
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = strReponseStatus;
                        strResult = lblStatusMsg.Text;
                    }
                    strQuery.Length = 0;
                    strQuery.Append("UPDATE TERMVALUE SET TERMSTATUS = 'D' WHERE ");
                    strQuery.Append("JOBID = '" + hinhJobID.Value + "' AND  SUBID = '" + hinhSubjectID.Value + "' AND VISITNAME = '" + hinhVisitName.Value + "' AND ");
                    strQuery.Append("SECTIONNAME = '" + hinhSectionName.Value + "' AND FIELDNAME = '" + hinhFieldNames.Value + "' AND ");
                    strQuery.Append("TERM = '" + hinhTerm.Value.Replace("'", "''") + "'");
                    intNoOfRowsAff = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrChangeCodingStatus);
                    if (intNoOfRowsAff < 1)
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = "No Records found for the query to update";
                        return lblStatusMsg.Text;
                    }
                }
                objDBCoding.UpdateJobStatus(strTrialName, hinhJobID.Value, hinhPaceJobID.Value);
                    #endregion "UPDATE-CODING-STATUS"
                dtrChangeCodingStatus.Commit();
            }
            catch (Exception ExChangeCodingStatus)
            {
                dtrChangeCodingStatus.Rollback();
                strResult = "Error";
                AccLogHandler.LogException(strTrialName, ExChangeCodingStatus);
            }
            finally
            {
                dtrChangeCodingStatus = null;
                if (objDBHelper != null)
                    objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                if (objDBCoding != null)
                    objDBCoding = null;
            }
            return strResult;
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
            GetTermsList(1);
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
                LinkButton lnkSite = (LinkButton)dbgRow.Cells[i].FindControl("lnkHeaderjobID");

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
            GridViewRow gvRow = dbgJobList.HeaderRow;
            TextBox txtsubjectid = (TextBox)gvRow.Cells[1].FindControl("txtsubjectid");
            TextBox txtSectionName = (TextBox)gvRow.Cells[3].FindControl("txtSectionName");
            TextBox txtterm = (TextBox)gvRow.Cells[5].FindControl("txtterm");
            TextBox txtlltname = (TextBox)gvRow.Cells[6].FindControl("txtlltname");
            TextBox txtcodedby = (TextBox)gvRow.Cells[8].FindControl("txtcodedby");

            if (txtlltname.Text.Trim() != string.Empty)
            {
                strLLTTerms = txtlltname.Text;
            }
            if (txtcodedby.Text.Trim() != string.Empty)
            {
                strCodedByFilter = txtcodedby.Text;
            }
            if (txtsubjectid.Text.Trim() != string.Empty)
            {
                strSubjectIDs = txtsubjectid.Text;
            }
            if (txtterm.Text.Trim() != string.Empty)
            {
                strVerbatimTerm = txtterm.Text;
            }
            if (txtSectionName.Text.Trim() != string.Empty)
            {
                strSectionName = txtSectionName.Text;
            }

            GetTermsList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        private void Reset()
        {
            GridViewRow gvRow = dbgJobList.HeaderRow;
            TextBox txtsubjectid = (TextBox)gvRow.Cells[1].FindControl("txtsubjectid");
            TextBox txtSectionName = (TextBox)gvRow.Cells[3].FindControl("txtSectionName");
            TextBox txtterm = (TextBox)gvRow.Cells[5].FindControl("txtterm");
            TextBox txtlltname = (TextBox)gvRow.Cells[6].FindControl("txtlltname");
            TextBox txtcodedby = (TextBox)gvRow.Cells[8].FindControl("txtcodedby");

            txtsubjectid.Text = "";
            txtterm.Text = "";
            txtlltname.Text = "";
            txtcodedby.Text = "";
            txtSectionName.Text = "";
            strSubjectIDs = "";
            strLLTTerms = "";
            strVerbatimTerm = "";
            strCodedByFilter = "";
            //hinhJobID.Value = "";
            //hinhPaceJobID.Value = "";
            strJobIDFilter = "";
            strSectionName = "";
            GetTermsList(1);
            ctlCustomPaging.intCurrentPage = 1;
            ctlCustomPaging.FillPagination();
        }
        protected void cmdShowSubject_Click(object sender, EventArgs e)
        {
            dbgJobList.Columns[2].Visible = true;
            dbgJobList.Columns[3].Visible = true;
            cmdShowSubject.Visible = false;
            cmdHideSubject.Visible = true;
        }
        protected void cmdHideSubject_Click(object sender, EventArgs e)
        {
            dbgJobList.Columns[2].Visible = false;
            dbgJobList.Columns[3].Visible = false;
            cmdShowSubject.Visible = true;
            cmdHideSubject.Visible = false;
        }
        protected void chkNotCoded_CheckedChanged(object sender, EventArgs e)
        {
            GetTermsList(1);
        }
        protected void chkReview_CheckedChanged(object sender, EventArgs e)
        {
            GetTermsList(1);
        }
        protected void chkProvisional_CheckedChanged(object sender, EventArgs e)
        {
            GetTermsList(1);
        }
        protected void chkCompleted_CheckedChanged(object sender, EventArgs e)
        {
            GetTermsList(1);
        }
        protected void cmdSubject_Click(object sender, EventArgs e)
        {
            int pIntCurrentPage = 1;
            intCurrentPage = pIntCurrentPage;
            ViewState["intCurrentPage"] = intCurrentPage;
            intPageNum = (intCurrentPage - 1) + 1;
            strPath = string.Empty;
            strPath = "SubjectCodingStatus.aspx?PageSelected=ViewTerms&SelectedValue=2&DictID=" + strDictionaryId + "&DictCode=" + strDictionaryCode + "&DictClass=" + strDictionaryClass + "&PageNum=" + intPageNum + "&PageSize=" + intRecPerPage;
            Server.Transfer(strPath);
        }
        protected void cmdPreffered_Click(object sender, EventArgs e)
        {
            int pIntCurrentPage = 1;
            intCurrentPage = pIntCurrentPage;
            ViewState["intCurrentPage"] = intCurrentPage;
            intPageNum = (intCurrentPage - 1) + 1;
            strPath = string.Empty;
            strPath = "PrefferedTermList.aspx?PageSelected=ViewTerms&SelectedValue=4&DictID=" + strDictionaryId + "&DictCode=" + strDictionaryCode + "&DictClass=" + strDictionaryClass + "&PageNum=" + intPageNum + "&PageSize=" + intRecPerPage;
            Server.Transfer(strPath);
        }
        protected void cmdVerbatim_Click(object sender, EventArgs e)
        {
            int pIntCurrentPage = 1;
            intCurrentPage = pIntCurrentPage;
            ViewState["intCurrentPage"] = intCurrentPage;
            intPageNum = (intCurrentPage - 1) + 1;
            strPath = string.Empty;
            strPath = "VerbatimTermList.aspx?PageSelected=ViewTerms&SelectedValue=3&DictID=" + strDictionaryId + "&DictCode=" + strDictionaryCode + "&DictClass=" + strDictionaryClass + "&PageNum=" + intPageNum + "&PageSize=" + intRecPerPage;
            Server.Transfer(strPath);
        }
        protected void GetCrfObjectID(string pstrTrialName, string pstrSubjectID, ref string pstrCrfObjectID)
        {
            string strSQL = string.Empty;
            DataTable dtblCRFObjectID = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                strSQL = "SELECT CRFOBJECTID FROM CRFDATA WHERE SUBJECTID='" + pstrSubjectID + "'";
                dtblCRFObjectID = new DataTable();
                dtblCRFObjectID = objDBHelper.FillDataTable(strSQL.ToString());
                if (dtblCRFObjectID.Rows.Count > 0)
                {
                    pstrCrfObjectID = dtblCRFObjectID.Rows[0]["CRFOBJECTID"].ToString();
                }
            }
            catch (Exception ExGetCrfObjectID)
            {
                AccLogHandler.LogException(pstrTrialName, ExGetCrfObjectID);
            }
            finally
            {
                if (dtblCRFObjectID != null)
                    dtblCRFObjectID.Dispose();
            }
        }
    }
}
