/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : BulkLockUnLock.aspx.cs
Type : Subject Interface 
Description : This page is used to Lock/UnLock the subjects bulkly. 
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 16-May-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription
0.01        12-Aug-2013     SaranyaDevi.G   CodeReview comments Fixed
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
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Subjects
{
    public partial class BulkLockUnLock : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;        
        string strLanguage = string.Empty;
        double intTimeZoneDiff = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString(); 
                strTimeZone = Session["USERTIMEZONE"].ToString();
                intTimeZoneDiff = Convert.ToDouble(Session["TimeDiffGMT"]);

                txtSiteIDs.Attributes.Add("readonly", "readonly");
                if (rbLockSites.Checked == true)
                {
                    hinhMode.Value = "L";
                    cmdLock.Visible = true;
                    cmdUnLock.Visible = false;
                }
                else if (rbUnLockSites.Checked == true)
                {
                    hinhMode.Value = "U";
                    cmdLock.Visible = false;
                    cmdUnLock.Visible = true;
                }

                if (!IsPostBack)
                {
                    Localization();

                    GetAuditList(1);
                    ViewState["SortExpression"] = "TIMESTAMP DESC";
                    dbgAuditList.Attributes["SortExpression"] = "TIMESTAMP DESC,";
                }
                GetOpenQueryCount();
                //rbAll.Attributes.Add("onclick", "javascript:return Enable('" + rbAll.ClientID + "','" + txtSiteIDs.ClientID + "','" + cmdSelectSites.ClientID + "');");
                //rbSites.Attributes.Add("onclick", "javascript:return Enable('" + rbSites.ClientID + "','" + txtSiteIDs.ClientID + "','" + cmdSelectSites.ClientID + "');");
                cmdAll.Attributes.Add("onclick", "javascript:return SelectAll('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhMode.ClientID + "');");
                cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhMode.ClientID+ "');");
                cmdLock.Attributes.Add("onclick","javascript:return Validate();");
                cmdUnLock.Attributes.Add("onclick", "javascript:return Validate();");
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
                string[] strarrResourceId = new string[31];
                strarrResourceId[0] = "RES_LBL_BULKPAGETITLE";
                strarrResourceId[1] = "RES_LBL_CHOOSEOPTION";
                strarrResourceId[2] = "RES_LBL_CHOOSESITES";
                strarrResourceId[3] = "RES_LBL_LOCkSITES";
                strarrResourceId[4] = "RES_LBL_UNLOCkSITES";
                strarrResourceId[5] = "RES_LCKUNLOCK_LOCK";
                strarrResourceId[6] = "RES_LCKUNLOCK_PAGE_HEADER";
                strarrResourceId[7] = "RES_LBL_ALL";
                strarrResourceId[8] = "RES_LBL_SELECTSITES";
                strarrResourceId[9] = "RES_LBL_CANCEL";
                strarrResourceId[10] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[11] = "RES_SHWUNSCHCRTINFO_REASON";
                strarrResourceId[12] = "RES_MSG_NOSITESLOCKUNLOCK";
                strarrResourceId[13] = "RES_MSG_NOSUBLOCK";
                strarrResourceId[14] = "RES_MSG_NOSUBUNLOCK";
                strarrResourceId[15] = "RES_SUBMONTR_ALRT_ENTERREASON";
                strarrResourceId[16] = "RES_LBL_REASONEXCEEDS1000CHARS";
                strarrResourceId[17] = "RES_MSG_SITESLOCK";
                strarrResourceId[18] = "RES_MSG_SITESUNLOCK";
                strarrResourceId[19] = "RES_MSG_LOCK";
                strarrResourceId[20] = "RES_MSG_QRYLOCk";
                strarrResourceId[21] = "RES_MSG_UNLOCK";
                strarrResourceId[22] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[23] = "RES_LBL_DATEANDTIME";
                strarrResourceId[24] = "RES_LBL_SITELIST";
                strarrResourceId[25] = "RES_LBL_RPTACTIONTYPE";
                strarrResourceId[26] = "RES_LBL_COMMENTS";
                strarrResourceId[27] = "RES_LBL_LOCKED";
                strarrResourceId[28] = "RES_LBL_UNLOCKED";
                strarrResourceId[29] = "RES_RETFORMNOTES_PAGE_MSG";
                strarrResourceId[30] = "RES_MSG_LOCKUNLOCKSITE_GLOBALUPDATE";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblChooseOption.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblChooseSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                rbLockSites.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                rbUnLockSites.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdLock.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdUnLock.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                //rbAll.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                //rbSites.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdAll.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblReasonHeading.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["NoSitesLockUnLock"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsToLock"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsToUnLock"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                hinhErrMsg1.Value = dtblResources.Rows[17]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[15]["RESOURCEVALUE"].ToString();

                ViewState["UserName"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["Date"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + " ( " + strTimeZone + " )";
                ViewState["SiteList"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["ActionType"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["Comments"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["Locked"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["UnLocked"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["EmptyDataText"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_LOCKUNLOCKSITE_GLOBALUPDATE"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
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
        private void GetAuditList(int pintCurrPage)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblAuditList = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT A.LOGINID,B.FIRSTNAME,B.LASTNAME,A.SITELIST,A.ACTIONTYPE,A.COMMENTS,");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("TO_CHAR((A.TIMESTAMP + " + intTimeZoneDiff + "/24), 'DD-MON-YYYY HH24:MI:SS') TSTAMP");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("REPLACE(CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),A.TIMESTAMP),106),' ','-') + ' ' + CONVERT(VARCHAR, DATEADD(mi,(" + intTimeZoneDiff + "*60),A.TIMESTAMP),108) AS TSTAMP");
                }
                strQuery.Append(" FROM CRFBULKLOCKUNLOCKAUDITTRAILS A, CTUSER B WHERE A.LOGINID=B.LOGINID ORDER BY TIMESTAMP DESC");
                dtblAuditList = new DataTable();
                dtblAuditList = objDBHelper.FillDataTable(strQuery.ToString());
                dbgAuditList.EmptyDataText = Convert.ToString(ViewState["EmptyDataText"]);
                dbgAuditList.DataSource = dtblAuditList;
                dbgAuditList.DataBind();
            }
            catch (Exception ExGetNotesList)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetNotesList);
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
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    Label HeaderUserName = (Label)e.Row.Cells[0].FindControl("HeaderUserName");
                    Label HeaderDateTime = (Label)e.Row.Cells[1].FindControl("HeaderDateTime");
                    Label HeaderSiteList = (Label)e.Row.Cells[2].FindControl("HeaderSiteList");
                    Label HeaderActionType = (Label)e.Row.Cells[3].FindControl("HeaderActionType");
                    Label HeaderComments = (Label)e.Row.Cells[4].FindControl("HeaderComments");

                    HeaderUserName.Text = Convert.ToString(ViewState["UserName"]);
                    HeaderDateTime.Text = Convert.ToString(ViewState["Date"]);
                    HeaderSiteList.Text = Convert.ToString(ViewState["SiteList"]);
                    HeaderActionType.Text = Convert.ToString(ViewState["ActionType"]);
                    HeaderComments.Text = Convert.ToString(ViewState["Comments"]);
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblLoginID = (Label)e.Row.Cells[0].FindControl("lblLoginID");
                    Label lblDateTime = (Label)e.Row.Cells[1].FindControl("lblDateTime");
                    Label lblSiteList = (Label)e.Row.Cells[2].FindControl("lblSiteList");
                    Label lblActionType = (Label)e.Row.Cells[3].FindControl("lblActionType");
                    Label lblComments = (Label)e.Row.Cells[4].FindControl("lblComments");

                    lblLoginID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME"));
                    lblDateTime.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TSTAMP"));
                    lblSiteList.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITELIST"));                     

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ACTIONTYPE")) == "L")
                    {
                        lblActionType.Text = ViewState["Locked"].ToString();
                    }
                    else
                    {
                        lblActionType.Text = ViewState["UnLocked"].ToString();
                    }
                    lblComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch (Exception ExNotesLog)
            {
                AccLogHandler.LogPageException(strTrialName, ExNotesLog);
            }
            finally
            {
            }
        }
        private void GetOpenQueryCount()
        {
            int querycount = 0;            
            string strSQL = string.Empty;            
            try
            {
                strSQL = "";
                strSQL = "SELECT COUNT(*) " +
                         " QRYCOUNT FROM QUERYDETAILS QUERYD_ALIAS ,QUERYMASTER QUERYM_ALIAS, CRFDATA C WHERE QUERYD_ALIAS.QUERYID = QUERYM_ALIAS.QUERYID AND " +
                         " QUERYM_ALIAS.STATUS NOT IN ('S','F')  AND C.CRFOBJECTID = QUERYD_ALIAS.CRFOBJECTID AND C.SITEID IN ( "+
                         " SELECT A.SITEID FROM SITE A, CTUSERSITE B,CTUSER C WHERE A.STATUS <> 'Y' AND B.LOGINID='"+strLoginID+"'"+
                         " AND B.LOGINID = C.LOGINID AND C.ISACTIVE = 1 AND((A.SITEID = B.SITEID AND B.SITEID != -10000) OR (B.SITEID = -10000))"+
                         " ) ";
                DBHelper objDBHelper = new DBHelper(strTrialName);
                querycount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                hdnOpenQueriesCnt.Value = querycount.ToString();
            }
            catch (Exception ExGetOpenQueryCount)
            {
                AccLogHandler.LogException(strTrialName, ExGetOpenQueryCount);
            }
            finally
            {                          
            }
        }
        protected void cmdLock_Click(object sender, EventArgs e)
        {
            bool blnUpdateLock = UpdateBulkLockUnLock("L");
            if (blnUpdateLock == true)
            {
                NavigateToListPage();
            }
        }
        private bool UpdateBulkLockUnLock(string pstrStatus)
        {
            string strSiteID = string.Empty;
            string strCRFObjectID = string.Empty;
            string strVersionID = string.Empty;
            string strDescription = string.Empty;
            string strValue = string.Empty;
            string strComments = string.Empty;
            DataTable dtblSites = null;
            DataTable dtblCRFObjectID = null;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            bool blnResult = true;
            int intCountCRF = 0;
            string strResourceDesc = string.Empty;
            CoreLibrary.GlobalUpdate objGlobalUpdate = new CoreLibrary.GlobalUpdate();
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                lblStatusMsg.Text = string.Empty;
                txtResonValue.Text = txtResonValue.Text.Replace("'", "''");
                strComments = txtResonValue.Text;
                
                if (pstrStatus == "L")
                {
                    strDescription = "RES_LBL_CRFLOCKED";
                }
                else if (pstrStatus == "U")
                {
                    strDescription = "RES_LBL_CRFUNLOCKED";
                }
                
                if (blnResult == true)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT VERSIONID FROM DEPLOYEDFORMDTLS");
                    strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    
                    dtblSites = new DataTable();
                    
                    if (hinhSiteIDs.Value == "")
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT SITEID FROM SITE WHERE SITECRFVERSION IS NOT NULL");
                        dtblSites = objDBHelper.FillDataTable(strQuery.ToString());
                        
                        for (int isite = 0; isite < dtblSites.Rows.Count; isite++)
                        {
                            strQuery.Length=0;
                            strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID = " + dtblSites.Rows[isite]["SITEID"].ToString() + " AND LOCKSTATUS = 'O' OR LOCKSTATUS != " + "'" + pstrStatus + "'");
                            intCountCRF = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                            if (intCountCRF > 0)
                            {
                                strSiteID = strSiteID + dtblSites.Rows[isite]["SITEID"].ToString() + ",";
                            }                            
                        }
                    }
                    else
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT SITEID FROM SITE WHERE SITEID IN(" + hinhSiteIDs.Value+")");
                        dtblSites = objDBHelper.FillDataTable(strQuery.ToString());
                        strSiteID = hinhSiteIDs.Value;
                    }
                    strSiteID = strSiteID.TrimEnd(',');
                    
                    if (strSiteID == string.Empty)
                    {
                        lblStatusMsg.Text = ViewState["NoSitesLockUnLock"].ToString();
                        blnResult = false;
                    }
                    if (objGlobalUpdate.CheckGlobalUpdate(strTrialName, strSiteID) > 0)
                    {
                        lblStatusMsg.Text = ViewState["RES_MSG_LOCKUNLOCKSITE_GLOBALUPDATE"].ToString();
                        blnResult = false;
                    }
                    if (blnResult == true)
                    {                        
                        strQuery.Length = 0;
                        strQuery.Append("SELECT COUNT(*) FROM CRFDATA WHERE SITEID IN (" + strSiteID + ") AND (UPPER(SUBJECTSTATUS) like UPPER('ENROLLED') OR UPPER(SUBJECTSTATUS) like UPPER('SIGNATURE REQUIRED') OR UPPER(SUBJECTSTATUS) like UPPER('SCREENING'))");
                        int intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                        dconUpdate = objDBHelper.GetConnObject();
                        dtrUpdate = dconUpdate.BeginTransaction();
                        
                        if (intCount == 0)
                        {
                            Query objQuery = new Query();
                            bool blnQuery = objQuery.BulkSubjectQueryClose(strTrialName, strLoginID, strSiteID, dtrUpdate);
                            
                            if (blnQuery == false)
                            {
                                lblStatusMsg.Text = "Failed while closing query.";
                                blnResult = false;
                            }
                            
                            if (blnResult == true)
                            {                                
                                strQuery.Length = 0;
                                strQuery.Append("SELECT CRFOBJECTID FROM CRFDATA WHERE LOCKSTATUS <> '" + pstrStatus + "' AND SITEID IN (" + strSiteID + ")");
                                dtblCRFObjectID = new DataTable();
                                dtblCRFObjectID = objDBHelper.FillDataTable(strQuery.ToString());

                                strQuery.Length = 0;
                                strQuery.Append("UPDATE CRFDATA SET LOCKSTATUS = '" + pstrStatus + "' WHERE SITEID IN (" + strSiteID + ") AND (SUBJECTSTATUS = 'Completed' or SUBJECTSTATUS = 'Signed')");
                                int intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                                AuditTrails objAuditTrial = new AuditTrails();
                                for (int icrfobjectid = 0; icrfobjectid < dtblCRFObjectID.Rows.Count; icrfobjectid++)
                                {                                    
                                    strQuery.Length = 0;
                                    strQuery.Append("UPDATE CRFVISITS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID ='" + dtblCRFObjectID.Rows[icrfobjectid]["CRFOBJECTID"].ToString() + "'");                                    
                                    int intResult1 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                                    strQuery.Length = 0;
                                    strQuery.Append("UPDATE CRFVISITSECTIONS SET LOCKSTATUS = '" + pstrStatus + "' WHERE CRFOBJECTID ='" + dtblCRFObjectID.Rows[icrfobjectid]["CRFOBJECTID"].ToString() + "' ");                                    
                                    int intResult2 = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                                    objAuditTrial.LogCRFAuditTrails(strTrialName, strLanguage, dtblCRFObjectID.Rows[icrfobjectid]["CRFOBJECTID"].ToString(), "", "", "", "", strVersionID, strLoginID, pstrStatus, "DeskTop", strValue, "", strDescription, strComments, objDBHelper, dtrUpdate);
                                }

                                GlobalizationManager objGlobal = new GlobalizationManager();
                                string strCurrentTime = TimeZoneUtility.GetUTC();
                                strDescription = objGlobal.GetResourceLabel(strLanguage, strDescription, ref strResourceDesc);

                                strQuery.Length = 0;
                                strQuery.Append("INSERT INTO CRFBULKLOCKUNLOCKAUDITTRAILS(LOGINID,TIMESTAMP,SITELIST,ACTIONTYPE,COMMENTS)VALUES(");
                                strQuery.Append("'"+strLoginID+"',");
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                {
                                    strQuery.Append("to_date('" + strCurrentTime + "','mm-dd-yyyy HH24:MI:SS'), ");                                    
                                }
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                {
                                    strQuery.Append("convert(datetime,'" + strCurrentTime + "'), ");                                    
                                }
                                strQuery.Append("'" + txtSiteIDs.Text + "',");
                                strQuery.Append("'" + pstrStatus + "',");
                                strQuery.Append("'" + strComments + "')");                                
                                int intResults = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                            }
                            dtrUpdate.Commit();                            
                            blnResult = true;
                        }
                        else
                        {
                            if (pstrStatus == "L")
                            {
                                lblStatusMsg.Text = ViewState["NoSubjectsToLock"].ToString();
                                txtResonValue.Text = string.Empty;
                                hinhSiteIDs.Value = string.Empty;
                                //rbAll.Checked = true;
                                blnResult = false;
                            }
                            else
                            {
                                lblStatusMsg.Text = ViewState["NoSubjectsToUnLock"].ToString();
                                hinhSiteIDs.Value = string.Empty;
                                txtResonValue.Text = string.Empty;
                                //rbAll.Checked = true;
                                blnResult = false;
                            }
                        }
                        
                    }

                }
                
            }
            catch (Exception ExUpdateBulkLockUnLock)
            {                
                blnResult = false;
                if(dtrUpdate!=null)
                    dtrUpdate.Rollback();
                AccLogHandler.LogException(strTrialName, ExUpdateBulkLockUnLock);                
            }
            finally
            {
                if (objDBHelper != null)
                    dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                if(dtblCRFObjectID!=null)
                    dtblCRFObjectID.Dispose();
                if(dtblSites!=null)
                    dtblSites.Dispose();
            }
            return blnResult;
        }        
        protected void cmdUnLock_Click(object sender, EventArgs e)
        {
            bool blnUpdateUnLock = UpdateBulkLockUnLock("U");
            if (blnUpdateUnLock == true)
            {
                NavigateToListPage();
            }            
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();
        }
        protected void NavigateToListPage()
        {
            Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
        }
        protected void rbLockSites_CheckedChanged(object sender, EventArgs e)
        {
            lblStatusMsg.Text = string.Empty;
            rbUnLockSites.Checked = false;
            hinhMode.Value = "L";
            txtResonValue.Text = string.Empty;
            txtSiteIDs.Text = string.Empty;            
            //cmdSelectSites.Enabled = false;
            //rbSites.Checked = false;
            //rbAll.Checked = true;
        }
        protected void rbUnLockSites_CheckedChanged(object sender, EventArgs e)
        {
            lblStatusMsg.Text = string.Empty;
            rbLockSites.Checked = false;
            hinhMode.Value = "U";
            txtResonValue.Text = string.Empty;
            txtSiteIDs.Text = string.Empty;
            //cmdSelectSites.Enabled = false;
            //rbSites.Checked = false;
            //rbAll.Checked = true;
        }
    }
}