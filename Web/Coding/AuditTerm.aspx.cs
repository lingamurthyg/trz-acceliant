/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : AuditTerm.aspx.cs
Type : Coding Interface 
Description : This page is used to display the Audit Terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Nov-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version   Date          Author         Change Description
0.01    12-Aug-2013   SaranyaDevi.G    Code Review comments fixed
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
using System.Drawing;

namespace Acceliant.Coding
{
    public partial class AuditTerm : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (!IsPostBack)
                {
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                        return;
                    }

                    Localization();
                    GetAuditList();
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);                
            }
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceID = { "RES_LBL_AUDTERM_PAGE_HEADER", "RES_LBL_JOBAUDLOG_TBLCOL_STATUS_HEADER", "RES_LBL_JOBAUDLOG_TBLCOL_DATE_HEADER", "RES_LBL_JOBAUDLOG_PAGE_MSG", "RES_BTN_CLOSE" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();               
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if(objGlobalization != null)
                    objGlobalization = null;
            }
        }
        private void GetAuditList()
        {
            string strXMLPaceResponse = string.Empty;
            string filecontent = string.Empty;
            DBCoding objDBCoding = null;
            DataTable dtblAuditTerm = null;
            DateTime ldtUserDateTime;
            double pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
            int lintMinutes = Convert.ToInt32(pdbltzdiff * 60);
            try
            {
                objDBCoding = new DBCoding();
                objDBCoding.GetAuditTerm(strTrialName, strLoginID, Request.QueryString["JobID"].ToString(), Request.QueryString["PaceJobID"].ToString(), Request.QueryString["VTermID"].ToString(), ref strXMLPaceResponse);
                
                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(strXMLPaceResponse);
                XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/audit-trail-list");
                dtblAuditTerm = new DataTable();
                dtblAuditTerm.Columns.Add("JobID");
                dtblAuditTerm.Columns.Add("VerbatimTerm");
                dtblAuditTerm.Columns.Add("MatchedTerm");
                dtblAuditTerm.Columns.Add("Action");
                dtblAuditTerm.Columns.Add("UserID");
                dtblAuditTerm.Columns.Add("TimeStamp");                           
                    foreach (XmlNode objXMLCTerm in objXMLTerms.ChildNodes)
                    {
                        DataRow drAuditTerms = dtblAuditTerm.NewRow();                       
                        drAuditTerms[0] = Request.QueryString["JobID"].ToString();
                        drAuditTerms[1] = Request.QueryString["VTerm"].ToString();
                        string lstrCTerm = objXMLCTerm.SelectSingleNode("c-term-text").InnerText;
                        lstrCTerm = lstrCTerm.Replace("&#35;", "#");
                        lstrCTerm = lstrCTerm.Replace("&#36;", "$");
                        lstrCTerm = lstrCTerm.Replace("&#37;", "%");
                        lstrCTerm = lstrCTerm.Replace("&#38;", "&");
                        drAuditTerms[2] = lstrCTerm;
                        drAuditTerms[3] = objXMLCTerm.SelectSingleNode("type").InnerText;
                        drAuditTerms[4] = objXMLCTerm.SelectSingleNode("uesr-id").InnerText;
                        ldtUserDateTime = Convert.ToDateTime(objXMLCTerm.SelectSingleNode("time-stamp").InnerText).AddMinutes(lintMinutes);
                        drAuditTerms[5] = Convert.ToString(ldtUserDateTime);
                        
                        dtblAuditTerm.Rows.Add(drAuditTerms);
                        dtblAuditTerm.AcceptChanges();
                    }
                    dbgAuditList.DataSource = dtblAuditTerm;
                    dbgAuditList.DataBind();
            }
            catch (Exception ExGetDictionarySearchTerms)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetDictionarySearchTerms);
            }
            finally
            {
                if(dtblAuditTerm!=null)
                    dtblAuditTerm.Dispose();
                if(objDBCoding!=null)
                    objDBCoding = null;
            }
        }
    }
}