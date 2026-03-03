/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : SubjectCodingStatus.aspx.cs
Type : Coding Interface 
Description : This page is used to display the subject based coded terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 28-Nov-2012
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
    public partial class SubjectCodingStatus : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
       
        int intPageNum = 0;
        int intRecPerPage = 0;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);        
        string strDictCode = string.Empty;
        string strDictClass = string.Empty;
        string strPageNum = string.Empty;
        string strPageSize = string.Empty;
        string strDictID = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);            
                strTimeZone = Session["USERTIMEZONE"].ToString();            

                if (Request.QueryString["DictID"] != null)
                    strDictID = Request.QueryString["DictID"].ToString();

                if (Request.QueryString["DictCode"] != null)
                    strDictCode = Request.QueryString["DictCode"].ToString();

                if (Request.QueryString["DictClass"] != null)
                    strDictClass = Request.QueryString["DictClass"].ToString();

                if (Request.QueryString["PageNum"] != null)
                    strPageNum = Request.QueryString["PageNum"].ToString();

                if (Request.QueryString["PageSize"] != null)
                    strPageSize = Request.QueryString["PageSize"].ToString();
           
                DelMethodWithParam delParam = new DelMethodWithParam(GetSubjectCodedList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    Localization();                    
                }
                GetSubjectCodedList(1);
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }   
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;            
            try
            {
                string[] strarrResourceID = { "RES_SUBCODESTAT_PAGE_HEADER_I", "RES_LBL_ENTRIESFOUND", "RES_MSG_DELETECODEJOB", "RES_MSG_SUMMARYHEADING", "RES_CRFTRCKPGDTLS_SUBID", "RES_LBL_STATUS", "RES_LBL_CANCEL", "RES_SUBCODESTAT_SHOW", "RES_SUBCODESTAT_CHK_NOCODE", "RES_SUBCODESTAT_CHK_REV", "RES_SUBCODESTAT_CHK_PROV", "RES_LBL_COMPLETED", "RES_MSG_NOSUBJECTSAVAILABLE" };
                dtblResources = new DataTable();
                objGlobalization = new GlobalizationManager();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                ViewState["Heading"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                vsumMessages.HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgSubjectCodedList.Columns[0].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgSubjectCodedList.Columns[1].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblShowHide.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                chkNotCoded.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                chkReview.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                chkProvisional.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                chkCompleted.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["NoSubTerm"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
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
        private void GetSubjectCodedList(int pIntCurrentPage)
        {
            string strPacePath = string.Empty;
            string strXMLPaceResponse = string.Empty;
            string strReponseStatus = string.Empty;
            DataTable dtblSubjectCodedList = null;
            lblStatusMsg.Text = "";
            string strNotCodedList = string.Empty;
            string strForReviewList = string.Empty;
            string strProvisionalList = string.Empty;
            string strCompletedList = string.Empty;
            DBCoding objDBCoding = null;
            try
            {
                strNotCodedList = strProvisionalList = strForReviewList = strCompletedList = "N"; 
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
                intPageNum = (intCurrentPage - 1)  + 1;

                objDBCoding = new DBCoding();
                objDBCoding.GetPacePath(strTrialName, ref strPacePath);
                if (strPacePath == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                }

                objDBCoding.GetSubjectStatusList(strTrialName, strLoginID, strDictCode, strDictClass, intPageNum, strPageSize, strNotCodedList, strForReviewList, strProvisionalList, strCompletedList, ref strXMLPaceResponse);
                   
                strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceResponse, "GET-SUBJECT-STATUS-LIST");

                    if (strReponseStatus == "Success")
                    {
                        XmlDocument objXMLResponse = new XmlDocument();
                        objXMLResponse.LoadXml(strXMLPaceResponse);

                        XmlNode objXMLSubjectHeader = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/subject-status-list/list-header");
                        int strSubjectCount = Convert.ToInt32(objXMLSubjectHeader.Attributes["subject-count"].InnerText);     
                   
                        ctlCustomPaging.intTotalRecords = strSubjectCount;
                        lblHeading.Text = ViewState["Heading"].ToString() + " (" + strSubjectCount+")";

                        XmlNode objXMLSubjects = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/subject-status-list/subject-list");
                        int intSubCount = objXMLSubjects.ChildNodes.Count;

                        if (intSubCount > 0)
                        {
                            dtblSubjectCodedList = new DataTable();
                            dtblSubjectCodedList.Columns.Add("SubjectID");
                            dtblSubjectCodedList.Columns.Add("Status");
                            dtblSubjectCodedList.Columns.Add("DictID");
                            dtblSubjectCodedList.Columns.Add("DictCode");
                            dtblSubjectCodedList.Columns.Add("DictClass");
                            foreach (XmlNode objXMLSubjectNode in objXMLSubjects.ChildNodes)
                            {
                                DataRow drSubjectCodedList = dtblSubjectCodedList.NewRow();
                                drSubjectCodedList[0] = objXMLSubjectNode.SelectSingleNode("subject-id").InnerText;
                                drSubjectCodedList[1] = objXMLSubjectNode.SelectSingleNode("coding-status").InnerText;
                                drSubjectCodedList[2] = strDictID;
                                drSubjectCodedList[3] = strDictCode;
                                drSubjectCodedList[4] = strDictClass;

                                dtblSubjectCodedList.Rows.Add(drSubjectCodedList);
                                dtblSubjectCodedList.AcceptChanges();
                            }
                        }
                        else
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ViewState["NoSubTerm"].ToString();
                        }
                        dbgSubjectCodedList.DataSource = dtblSubjectCodedList;
                        dbgSubjectCodedList.DataBind();
                }
                else
                {
                    lblStatusMsg.Text = strReponseStatus;
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ExGetSubjectCodedList)
            {
                AccLogHandler.LogException(strTrialName, ExGetSubjectCodedList);
            }
            finally
            {
                if(dtblSubjectCodedList != null)
                    dtblSubjectCodedList.Dispose();
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
        protected void dbgSubjectCodedList_RowDataBound(object sender, GridViewRowEventArgs e)
        {            
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkSubjectID = (HyperLink)e.Row.Cells[0].FindControl("lnkSubjectID");
                    Label lblStatus = (Label)e.Row.Cells[1].FindControl("lblStatus");
                    HiddenField hinhDictID = (HiddenField)e.Row.Cells[0].FindControl("hinhDictID");
                    HiddenField hinhDictCode = (HiddenField)e.Row.Cells[0].FindControl("hinhDictCode");
                    HiddenField hinhDictClass = (HiddenField)e.Row.Cells[0].FindControl("hinhDictClass");

                    lnkSubjectID.Text = (string)DataBinder.Eval(e.Row.DataItem, "SubjectID");
                    hinhDictID.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictID");
                    hinhDictCode.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictCode");
                    hinhDictClass.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictClass");

                    lnkSubjectID.NavigateUrl = "ViewAllTerms.aspx?PageSelected=ViewTerms&SUBJECTID=" + lnkSubjectID.Text + "&DictID=" + hinhDictID.Value + "&DictClass=" + hinhDictCode.Value + "&DictCode=" + hinhDictCode.Value;
                    lblStatus.Text = (string)DataBinder.Eval(e.Row.DataItem, "Status");
                }
            }
            catch (Exception ExdbgSubjectCodedList)
            {
                AccLogHandler.LogException(strTrialName, ExdbgSubjectCodedList);
            }
            finally
            {
                
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ViewAllTerms.aspx?PageSelected=ViewTerms&DictID=" + strDictID + "&DictClass=" + strDictClass + "&DictCode=" + strDictCode);
        }
    }
}