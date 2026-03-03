/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : VerbatimTermList.aspx.cs
Type : Coding Interface 
Description : This page is used to display the verbatim terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 29-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version  Date           Author          Change Description
0.01   12-Aug-2013     SaranyaDevi     Code Review comments fixed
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
    public partial class VerbatimTermList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        private int intTotalRecords = 0;
        int intCurrentPage = 1;
        delegate void DelMethodWithParam(int strParam);
        int intPageNum = 0;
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

                DelMethodWithParam delParam = new DelMethodWithParam(GetVerbatimList);
                //Set method reference to a user control delegate
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;

                if (!IsPostBack)
                {
                    ViewState["intCurrentPage"] = intCurrentPage;
                    Localization();                    
                }
                GetVerbatimList(1);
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
                string[] strarrResourceID = { "RES_VERBTERMLST_PAGE_HEADER", "RES_LBL_ENTRIESFOUND", "RES_MSG_DELETECODEJOB", "RES_MSG_SUMMARYHEADING", "RES_LBL_AUDTERM_VERBTERM", "RES_LBL_STATUS", "RES_LBL_CANCEL", "RES_SUBCODESTAT_SHOW", "RES_SUBCODESTAT_CHK_NOCODE", "RES_SUBCODESTAT_CHK_REV", "RES_SUBCODESTAT_CHK_PROV", "RES_LBL_COMPLETED", "RES_LBL_VTERMSNOTFOUND" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                ViewState["Heading"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                vsumMessages.HeaderText = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                dbgVerbatimList.Columns[0].HeaderText = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                dbgVerbatimList.Columns[1].HeaderText = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblShowHide.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                chkNotCoded.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                chkReview.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                chkProvisional.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                chkCompleted.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["NoVTerm"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString(); 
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
        private void GetVerbatimList(int pIntCurrentPage)
        {
            string strPacePath = string.Empty;
            string strXMLPaceResponse = string.Empty;
            string strReponseStatus = string.Empty;
            string strVTermListHdr = string.Empty;
            string strNotCodedList = string.Empty;
            string strForReviewList = string.Empty;
            string strProvisionalList = string.Empty;
            string strCompletedList = string.Empty;
            DataTable dtblVerbatim = null;
            DBCoding objDBCoding = null;
            lblStatusMsg.Text = "";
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
                intPageNum = (intCurrentPage - 1) + 1;

                objDBCoding = new DBCoding();
                objDBCoding.GetPacePath(strTrialName, ref strPacePath);
                if (strPacePath == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                }

                objDBCoding.GetVTermStatusList(strTrialName, strLoginID, strDictCode, strDictClass, intPageNum, strPageSize, strNotCodedList, strForReviewList, strProvisionalList, strCompletedList, ref strXMLPaceResponse);

                strReponseStatus = objDBCoding.CheckCodingResponse(strTrialName, strXMLPaceResponse, "GET-V-TERM-STATUS-LIST");
                if (strReponseStatus == "Success")
                {

                    XmlDocument objXMLResponse = new XmlDocument();
                    objXMLResponse.LoadXml(strXMLPaceResponse);

                    XmlNode objXMLVTermsHeader = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/v-term-status-list/list-header");
                    int strVTermCount = Convert.ToInt32(objXMLVTermsHeader.Attributes["v-term-count"].InnerText);
                    string strTotalPages = objXMLVTermsHeader.Attributes["total-pages"].InnerText;
                    strPageNum = objXMLVTermsHeader.Attributes["page-num"].InnerText;

                    ctlCustomPaging.intTotalRecords = strVTermCount;

                    lblHeading.Text = ViewState["Heading"].ToString() + " (" + strVTermCount+")";
                    ViewState["TotalPages"] = strTotalPages;                    

                    XmlNode objXMLVTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/v-term-status-list/v-term-list");
                    int intVTermsCount = objXMLVTerms.ChildNodes.Count;

                    if (intVTermsCount > 0)
                    {
                        dtblVerbatim = new DataTable();
                        dtblVerbatim.Columns.Add("VerbatimTerm");
                        dtblVerbatim.Columns.Add("Status");
                        dtblVerbatim.Columns.Add("DictID");
                        dtblVerbatim.Columns.Add("DictCode");
                        dtblVerbatim.Columns.Add("DictClass");

                        foreach (XmlNode objXMLVTerm in objXMLVTerms.ChildNodes)
                        {
                            DataRow drVerbatim = dtblVerbatim.NewRow();
                            
                            drVerbatim[0] = objXMLVTerm.SelectSingleNode("v-term-text").InnerText;
                            drVerbatim[1] = objXMLVTerm.SelectSingleNode("coding-status").InnerText;
                            drVerbatim[2] = strDictID;
                            drVerbatim[3] = strDictCode;
                            drVerbatim[4] = strDictClass;

                            dtblVerbatim.Rows.Add(drVerbatim);
                            dtblVerbatim.AcceptChanges();
                        }
                    }
                    else
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["NoVTerm"].ToString();
                    }

                    dbgVerbatimList.DataSource = dtblVerbatim;
                    dbgVerbatimList.DataBind();                    
                }
                else
                {
                    lblStatusMsg.Text = "";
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
                if (dtblVerbatim != null)
                    dtblVerbatim.Dispose();                
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
        protected void dbgVerbatimList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    HyperLink lnkVTerm = (HyperLink)e.Row.Cells[0].FindControl("lnkVTerm");
                    Label lblStatus = (Label)e.Row.Cells[1].FindControl("lblStatus");
                    HiddenField hinhDictID = (HiddenField)e.Row.Cells[0].FindControl("hinhDictID");
                    HiddenField hinhDictCode = (HiddenField)e.Row.Cells[0].FindControl("hinhDictCode");
                    HiddenField hinhDictClass = (HiddenField)e.Row.Cells[0].FindControl("hinhDictClass");

                    lnkVTerm.Text = (string)DataBinder.Eval(e.Row.DataItem, "VerbatimTerm");
                    hinhDictID.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictID");
                    hinhDictCode.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictCode");
                    hinhDictClass.Value = (string)DataBinder.Eval(e.Row.DataItem, "DictClass");

                    string strVTerms = lnkVTerm.Text;
                    string VTerm = Server.UrlEncode(strVTerms);

                    lnkVTerm.NavigateUrl = "ViewAllTerms.aspx?PageSelected=ViewTerms&VTERM=" + VTerm + "&DictID=" + hinhDictID.Value + "&DictClass=" + hinhDictCode.Value + "&DictCode=" + hinhDictCode.Value;
                    lblStatus.Text = (string)DataBinder.Eval(e.Row.DataItem, "Status");
                }
            }
            catch (Exception ExdbgVerbatimList)
            {
                AccLogHandler.LogException(strTrialName, ExdbgVerbatimList);
            }            
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("ViewAllTerms.aspx?PageSelected=ViewTerms&DictID=" + strDictID + "&DictClass=" + strDictClass + "&DictCode=" + strDictCode);
        }
    }
}