/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : FolderAuditLog.aspx.cs
Type : User Interface 
Description : This class is used to display the Folder and Document Audit Log
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Feb-2013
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using System.Collections;

namespace Acceliant.Documents
{
    public partial class FolderAuditLog : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFolderName = string.Empty;
        public string strMsgEnterFilterValue = string.Empty;
        string strValues = string.Empty;
        string strFromPage = string.Empty;
        int gintFolderID = 0;
        int gintSiteID = 0;
        string strFolderID = string.Empty;
        string strFromDoc = string.Empty;
        string strDocName = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER"; 

              
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                LoadPage();
                if (!IsPostBack)
                {
                    Localization();
                    GetFolderAuditInfo(1);
                }
            }
            catch (Exception ex)
            {
              AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #region LoadPage
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : LoadPage
        Description   : This Method is used to load the page details
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LoadPage()
        {
            try
            {
                strValues = Convert.ToString(Request.QueryString["Values"]);
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strFromPage = Convert.ToString(Request.QueryString["FromPage"]);
                strFolderName = Convert.ToString(Request.QueryString["FolderName"]);
                strFolderID = Convert.ToString(Request.QueryString["FolderID"]);
                strFromDoc = Convert.ToString(Request.QueryString["FromDoc"]);
                strDocName = Convert.ToString(Request.QueryString["DocName"]);
                string[] lstrarrValues = new string[5];
                lstrarrValues = strValues.Split('*');

                if (lstrarrValues[2].ToString() != string.Empty)
                    gintFolderID = Convert.ToInt32(lstrarrValues[2].ToString());

                if (lstrarrValues[3].ToString() != string.Empty)
                {
                    if(strFromDoc == "1")
                        gintFolderID = Convert.ToInt32(lstrarrValues[3].ToString());
                    else
                        gintSiteID = Convert.ToInt32(lstrarrValues[3].ToString());
                }

                if (gintFolderID == 0)
                    gintFolderID = gintSiteID;
              
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : This Method is used to assign localized text for controls and alerts
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            DBHelper objDBHelper = null;
            string strResourceDesc = string.Empty;
            int intCounter = 0;
            try
            {

                string[] strarrResourceId = { "RES_LBL_AUDITLOGFORFOLDERNAME",
                                              "RES_BTN_DELETE",
                                               "RES_LBL_TRIAL",
                                               "RES_LBL_SITE",
                                               "RES_LBL_INVESTIGATOR",
                                               "RES_LBL_GLOBAL",
                                               "RES_LBL_LOCATION",
                                               "RES_LBL_USER",
                                               "RES_LBL_ACTION",
                                               "RES_LBL_DATETIME",
                                               "RES_LBL_COMMENT",
                                               "RES_BTN_BACKUPPERCASE"
                                               };

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if (dtblResources.Rows.Count > 0)
                {
                    ViewState["MasterAuditList"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString().Replace("%%1%%",strFolderName);
                    ViewState["FolderName"] = strFolderName;
                    ViewState["DocName"] = strDocName;
                }
                if (dtblResources.Rows.Count > 0)
                {
                    lblTrial.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " : " + strTrialName + " | ";
                    if (gintSiteID == 0)
                    {
                        lblSite.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + " | ";
                        lblInvestigator.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " : " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    }
                    else
                    {
                        lblSite.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : " + gintSiteID.ToString() + " | ";
                        lblInvestigator.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " : " + Convert.ToString(objDBHelper.ExecuteScalar("SELECT INVNAME FROM SITE WHERE SITEID = " + gintSiteID));
                    }
                }
                ViewState["LOCATION"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                dbgFolderAuditLog.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["USER"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                dbgFolderAuditLog.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["ACTION"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                dbgFolderAuditLog.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["DATETIME"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                dbgFolderAuditLog.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";
                ViewState["COMMENTS"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                dbgFolderAuditLog.Columns[4].HeaderStyle.CssClass = "GridHeaderLink";

                cmdBack.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                cmdBack.ToolTip = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
     
            }
            catch(Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
        #endregion

        #region GetFolderAuditInfo

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetFolderAuditInfo
        Description   : This Method is used to get Master Audit Log information
        Author        : R.SaravanaPerumal
        Arguments     : pIntCurrentPage
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetFolderAuditInfo(int pIntCurrentPage)
        {
            DataTable dtblFolderAuditLog = null;
            DBHelper objDBHelper = null;
            string strAuditQuery = string.Empty;
            string strAuditCount = string.Empty;
            string strTimeDiff = string.Empty;
            try
            {
                strTimeDiff = Session["TimeDiffGMT"].ToString();
                dtblFolderAuditLog = new DataTable();
                objDBHelper = new DBHelper(strTrialName);
                if (strFromDoc == "1")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strAuditQuery = " SELECT  SUBSTR(GETDOCPATH(D.FOLDERID),2) LOCATION,D.VERSION, A.LOGINID, A.ACTION, A.REMARK, ";
                        strAuditQuery += "TO_CHAR(A.TIMESTAMP,'mm/dd/yyyy hh24:mi:ss') AS TIMESTAMP FROM DOCUMENTVERSION D, DOCAUDITTRIALS A WHERE ";
                        strAuditQuery += "D.DOCID = A.DOCID AND A.AUDITFLAG = 'd' AND  D.FOLDERID = " + Convert.ToInt32(strFolderID) + " AND D.PARENTDOCID IN (SELECT PARENTDOCID FROM DOCUMENTVERSION WHERE";
                        strAuditQuery += " DELETED ='N' AND NAME IN (SELECT NAME FROM DOCUMENTVERSION WHERE  DOCID=" + Convert.ToInt32(gintFolderID) + " )) ORDER BY A.TIMESTAMP";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strAuditQuery = "SELECT   F.NAME AS LOCATION,D.VERSION, ";
                         strAuditQuery += "A.LOGINID, A.ACTION, A.REMARK, Replace(CONVERT(varchar, DATEADD(mi,(" + strTimeDiff + "*60),TIMESTAMP),106),' ','-') + ' ' ";
                         strAuditQuery += " + CONVERT(varchar, DATEADD(mi,(" + strTimeDiff + "*60),TIMESTAMP),108) AS TIMESTAMP FROM ";
                         strAuditQuery += " DOCUMENTVERSION D, DOCAUDITTRIALS A, FOLDER F WHERE F.FOLDERID=D.FOLDERID AND D.DOCID = A.DOCID AND A.AUDITFLAG = 'd' AND ";
                         strAuditQuery += " D.FOLDERID =  " + Convert.ToInt32(strFolderID) + " AND D.PARENTDOCID IN (SELECT PARENTDOCID FROM DOCUMENTVERSION WHERE DELETED ='N' ";
                         strAuditQuery += " AND NAME IN (SELECT NAME FROM DOCUMENTVERSION WHERE  DOCID=" + Convert.ToInt32(gintFolderID) + ")) ORDER BY A.TIMESTAMP";
                    }
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    {
                        strAuditQuery = "(SELECT  GETFOLDERNAME(FOLDERID) FOLDERNAME,GETDOCFILENAME(DOCID) FILENAME, DECODE(AUDITFLAG,'d',SUBSTR(GETDOCPATH(FOLDERID),2), ";
                        strAuditQuery += "'f',SUBSTR(GETFOLDERPATH(FOLDERID),2)) LOCATION ,LOGINID, ACTION, TIMESTAMP, REMARK,AUDITFLAG FROM DOCAUDITTRIALS WHERE FOLDERID ";
                        strAuditQuery += " IN (SELECT FOLDERID FROM FOLDER WHERE PARENTFOLDERID= " + Convert.ToInt32(strFolderID) + ")) UNION (SELECT  GETFOLDERNAME(FOLDERID) FOLDERNAME,  ";
                        strAuditQuery += " GETDOCFILENAME(DOCID) FILENAME,DECODE(AUDITFLAG,'d',SUBSTR(GETDOCPATH(FOLDERID),2),'f',SUBSTR(GETFOLDERPATH(FOLDERID),2)) LOCATION, ";
                        strAuditQuery += " LOGINID, ACTION, TIMESTAMP, REMARK,	AUDITFLAG FROM DOCAUDITTRIALS WHERE FOLDERID = " + Convert.ToInt32(strFolderID) + ")";
                    }
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    {
                        strAuditQuery = "(SELECT  dbo.GETFOLDERNAME(FOLDERID) FOLDERNAME,dbo.GETDOCFILENAME(DOCID) FILENAME, CASE AUDITFLAG WHEN  'd' THEN SUBSTRING(dbo.GETDOCPATH(FOLDERID), 2, LEN(dbo.GETDOCPATH(FOLDERID))) WHEN ";
                        strAuditQuery +=" 'f' THEN  SUBSTRING(dbo.GETFOLDERPATH(FOLDERID), 2, LEN(dbo.GETFOLDERPATH(FOLDERID))) ";
                        strAuditQuery +=" END AS LOCATION ,LOGINID, ACTION, TIMESTAMP, REMARK,AUDITFLAG FROM DOCAUDITTRIALS WHERE FOLDERID ";
                        strAuditQuery +=" IN (SELECT FOLDERID FROM FOLDER WHERE PARENTFOLDERID= 1002)) UNION (SELECT  dbo.GETFOLDERNAME(FOLDERID) FOLDERNAME,";
                        strAuditQuery +=" dbo.GETDOCFILENAME(DOCID) FILENAME,CASE AUDITFLAG WHEN  'd' THEN SUBSTRING(dbo.GETDOCPATH(FOLDERID), 2, LEN(dbo.GETDOCPATH(FOLDERID))) WHEN ";
                        strAuditQuery +=" 'f' THEN  SUBSTRING(dbo.GETFOLDERPATH(FOLDERID), 2, LEN(dbo.GETFOLDERPATH(FOLDERID)))";
                        strAuditQuery += " END AS LOCATION,  LOGINID, ACTION, TIMESTAMP, REMARK,	AUDITFLAG FROM DOCAUDITTRIALS WHERE FOLDERID =" + Convert.ToInt32(strFolderID) + ")";
                    }
                }

                dtblFolderAuditLog = objDBHelper.FillDataTable(strAuditQuery);
                lblMasterauditLog.Text = ViewState["MasterAuditList"].ToString() + " - ";
                if(strFromDoc == "1")
                    lblFolder.Text = ViewState["DocName"].ToString() + " : " + dtblFolderAuditLog.Rows.Count;
                else
                     lblFolder.Text = ViewState["FolderName"].ToString() + " : " + dtblFolderAuditLog.Rows.Count;
                dbgFolderAuditLog.DataSource = dtblFolderAuditLog;
                dbgFolderAuditLog.DataBind();
            }
            catch (Exception ExGetReportList)
            {
                LogHandler.AccLogHandler.LogException(strTrialName, ExGetReportList);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblFolderAuditLog != null)
                {
                    dtblFolderAuditLog.Dispose();
                }
            }
        }
        #endregion

        protected void dbgFolderAuditLog_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            Document objDocument = new Document();
            DateTime dteLocalTimeZone;
                    
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label lblHeaderLocation = (Label)e.Row.Cells[0].FindControl("lblHeaderLocation");
                    Label lblHederUser = (Label)e.Row.Cells[1].FindControl("lblHederUser");
                    Label lblHeaderAction = (Label)e.Row.Cells[2].FindControl("lblHeaderAction");
                    Label lblHeaderDateTime = (Label)e.Row.Cells[3].FindControl("lblHeaderDateTime");
                    Label lblHeaderComment = (Label)e.Row.Cells[4].FindControl("lblHeaderComment");
                    lblHeaderLocation.Text = ViewState["LOCATION"].ToString();
                    lblHederUser.Text = ViewState["USER"].ToString();
                    lblHeaderAction.Text = ViewState["ACTION"].ToString();
                    lblHeaderDateTime.Text = ViewState["DATETIME"].ToString();
                    lblHeaderComment.Text = ViewState["COMMENTS"].ToString();
                }

                if (e.Row.RowType == DataControlRowType.DataRow)
                {
            
                    Label lblLocation = (Label)e.Row.Cells[0].FindControl("lblLocation");
                    Label lblUser = (Label)e.Row.Cells[1].FindControl("lblUser");
                    Label lblAction = (Label)e.Row.Cells[2].FindControl("lblAction");
                    Label lblDateTime = (Label)e.Row.Cells[3].FindControl("lblDateTime");
                    Label lblComment = (Label)e.Row.Cells[4].FindControl("lblComment");
                  
                    lblLocation.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCATION"));
                    lblUser.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                    lblAction.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ACTION"));
                    dteLocalTimeZone = Convert.ToDateTime(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"));
                    lblComment.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "REMARK"));
                    lblDateTime.Text = objDocument.GetLocalTimeZone(dteLocalTimeZone, Session["TimeDiffGMT"].ToString());
                 }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDocument != null)
                {
                    objDocument = null;
                }
            }
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            Server.Transfer("MasterContent.aspx");
        }
    }
}