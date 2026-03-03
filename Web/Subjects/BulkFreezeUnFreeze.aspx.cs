/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : BulkFreezeUnFreeze.aspx.cs
Type : Subject Interface 
Description : This page is used to Freeze/UnFreeze the subjects bulkly. 
Author : GOWRISHANKAR S
Copyright : Trianz
Current Version : 0.00
Created on : 19-Nov-2015
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription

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
    public partial class BulkFreezeUnFreeze : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;        
        string strLanguage = string.Empty;
        double intTimeZoneDiff = 0;
        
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
                if (rbFreezeSites.Checked == true)
                {
                    hinhMode.Value = "Z";
                    cmdFreeze.Visible = true;
                    cmdUnFreeze.Visible = false;
                }
                else if (rbUnFreezeSites.Checked == true)
                {
                    hinhMode.Value = "X";
                    cmdFreeze.Visible = false;
                    cmdUnFreeze.Visible = true;
                }

                if (!IsPostBack)
                {
                    Localization();

                    GetAuditList(1);
                    ViewState["SortExpression"] = "TIMESTAMP DESC";
                    dbgAuditList.Attributes["SortExpression"] = "TIMESTAMP DESC,";
                }
                GetOpenQueryCount();
                cmdAll.Attributes.Add("onclick", "javascript:return SelectAll('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhMode.ClientID + "');");
                cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhMode.ClientID+ "');");
                cmdFreeze.Attributes.Add("onclick","javascript:return Validate();");
                cmdUnFreeze.Attributes.Add("onclick", "javascript:return Validate();");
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
                strarrResourceId[0] = "RES_LBL_BULKFRZPAGETITLE";
                strarrResourceId[1] = "RES_LBL_CHOOSEFRZOPTION";
                strarrResourceId[2] = "RES_LBL_CHOOSESITES";
                strarrResourceId[3] = "RES_LBL_FREEZESITES";
                strarrResourceId[4] = "RES_LBL_UNFREEZESITES";
                strarrResourceId[5] = "RES_FRZUNFREEZE_FREEZE";
                strarrResourceId[6] = "RES_FRZUNFREEZE_PAGE_HEADER";
                strarrResourceId[7] = "RES_LBL_ALL";
                strarrResourceId[8] = "RES_LBL_SELECTSITES";
                strarrResourceId[9] = "RES_LBL_CANCEL";
                strarrResourceId[10] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[11] = "RES_SHWUNSCHCRTINFO_REASON";
                strarrResourceId[12] = "RES_MSG_NOSITESFREEZEUNFREEZE";
                strarrResourceId[13] = "RES_MSG_NOSUBFREEZE";
                strarrResourceId[14] = "RES_MSG_NOSUBUNFREEZE";
                strarrResourceId[15] = "RES_SUBMONTR_ALRT_ENTERREASON";
                strarrResourceId[16] = "RES_LBL_REASONEXCEEDS1000CHARS";
                strarrResourceId[17] = "RES_MSG_SITESFREEZE";
                strarrResourceId[18] = "RES_MSG_SITESUNFREEZE";
                strarrResourceId[19] = "RES_MSG_FREEZE";
                strarrResourceId[20] = "RES_MSG_QRYFREEZE";
                strarrResourceId[21] = "RES_MSG_UNFREEZE";
                strarrResourceId[22] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[23] = "RES_LBL_DATEANDTIME";
                strarrResourceId[24] = "RES_LBL_SITELIST";
                strarrResourceId[25] = "RES_LBL_RPTACTIONTYPE";
                strarrResourceId[26] = "RES_LBL_COMMENTS";
                strarrResourceId[27] = "RES_LBL_FROZE";
                strarrResourceId[28] = "RES_LBL_UNFREEZE";
                strarrResourceId[29] = "RES_RETFORMNOTES_PAGE_MSG";
                strarrResourceId[30] = "RES_MSG_FRZUNFZSITE_GLOBALUPDATE";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblChooseOption.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblChooseSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                rbFreezeSites.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                rbUnFreezeSites.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdFreeze.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdUnFreeze.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdAll.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblReasonHeading.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["NoSitesFreezeUnFreeze"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsToFreeze"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsToUnFreeze"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                hinhErrMsg1.Value = dtblResources.Rows[17]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[15]["RESOURCEVALUE"].ToString();

                ViewState["UserName"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["Date"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + " ( " + strTimeZone + " )";
                ViewState["SiteList"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["ActionType"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["Comments"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["Freezeed"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["UnFreezeed"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["EmptyDataText"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_FRZUNFZSITE_GLOBALUPDATE"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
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
            try
            {
                CoreLibrary.FreezeUnFreeze objFreeze = new CoreLibrary.FreezeUnFreeze();
                DataTable dtblAuditList = objFreeze.GetBulkFreezeAuditList(strTrialName, intTimeZoneDiff);
                dbgAuditList.EmptyDataText = Convert.ToString(ViewState["EmptyDataText"]);
                dbgAuditList.DataSource = dtblAuditList;
                dbgAuditList.DataBind();
            }
            catch (Exception ExGetNotesList)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetNotesList);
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

                    if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ACTIONTYPE")) == "Z")
                    {
                        lblActionType.Text = ViewState["Freezeed"].ToString();
                    }
                    else
                    {
                        lblActionType.Text = ViewState["UnFreezeed"].ToString();
                    }
                    lblComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
                }
            }
            catch (Exception ExNotesLog)
            {
                AccLogHandler.LogPageException(strTrialName, ExNotesLog);
            }
        }
        private void GetOpenQueryCount()
        {
            int querycount = 0;            
            try
            {
                CoreLibrary.Query objQuery = new Query();
                querycount = objQuery.GetOpenQueryCount(strTrialName, strLoginID);
                hdnOpenQueriesCnt.Value = querycount.ToString();
            }
            catch (Exception ExGetOpenQueryCount)
            {
                AccLogHandler.LogException(strTrialName, ExGetOpenQueryCount);
            }
        }
        protected void cmdFreeze_Click(object sender, EventArgs e)
        {
            bool blnUpdateFreeze = UpdateBulkFreezeUnFreeze("Z");
            if (blnUpdateFreeze == true)
            {
                NavigateToListPage();
            }
        }

        private int GetOpenSubjectsforFreeze(string pstrSiteIDs)
        {
            int lintCount = 0;
            try
            {
                CoreLibrary.FreezeUnFreeze objFreeze = new CoreLibrary.FreezeUnFreeze();
                lintCount = objFreeze.GetOpenSubjectCount(strTrialName, pstrSiteIDs);
            }
            catch (Exception ExGetSubjectsforFreeze)
            {
                AccLogHandler.LogException(strTrialName, ExGetSubjectsforFreeze);
            }
            return lintCount;
        }

        private bool UpdateBulkFreezeUnFreeze(string pstrStatus)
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
            string strResourceDesc = string.Empty;
            CoreLibrary.SectionManagement objSection = new CoreLibrary.SectionManagement();
            CoreLibrary.Site objSite = new CoreLibrary.Site();
            CoreLibrary.FreezeUnFreeze objFreeze = new CoreLibrary.FreezeUnFreeze();
            CoreLibrary.GlobalUpdate objGlobalUpdate = new CoreLibrary.GlobalUpdate();
            string strHasGlobalUpdate = string.Empty;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                lblStatusMsg.Text = string.Empty;
                txtResonValue.Text = txtResonValue.Text.Replace("'", "''");
                strComments = txtResonValue.Text;
                
                if (pstrStatus == "Z")
                {
                    strDescription = "RES_LBL_CRFFROZE";
                }
                else if (pstrStatus == "X")
                {
                    strDescription = "RES_LBL_CRFUNFROZE";
                }
                
                if (blnResult == true)
                {
                    objSection.GetDeployedVersionID(strTrialName, ref strVersionID);
                    dtblSites = new DataTable();
                    strSiteID = hinhSiteIDs.Value.Trim();
                    strSiteID = strSiteID.TrimEnd(',');
                    dtblSites = objSite.GetSitesForBulkFreeze(strTrialName,strLoginID,pstrStatus,ref strSiteID);
                    
                    if (strSiteID == string.Empty)
                    {
                        lblStatusMsg.Visible = true;
                        lblStatusMsg.Text = ViewState["NoSitesFreezeUnFreeze"].ToString();
                        blnResult = false;
                    }
                    if (blnResult == true)
                    {
                        if (objGlobalUpdate.CheckGlobalUpdate(strTrialName, strSiteID) > 0)
                        {
                            lblStatusMsg.Visible = true;
                            lblStatusMsg.Text = ViewState["RES_MSG_FRZUNFZSITE_GLOBALUPDATE"].ToString();
                            blnResult = false;
                        }
                    }
                    if (blnResult == true)
                    {
                        if (GetOpenSubjectsforFreeze(strSiteID) == 0)
                        {
                            Query objQuery = new Query();
                            dconUpdate = objDBHelper.GetConnObject();
                            dtrUpdate = dconUpdate.BeginTransaction();
                            bool blnQuery = objQuery.BulkSubjectQueryClose(strTrialName, strLoginID, strSiteID, dtrUpdate);
                            
                            if (blnQuery == false)
                            {
                                lblStatusMsg.Text = "Failed while closing query.";
                                blnResult = false;
                            }
                            
                            if (blnResult == true)
                            {    
                                dtblCRFObjectID = objFreeze.GetSubjectsforFreeze(strTrialName, pstrStatus, strSiteID);
                                AuditTrails objAuditTrial = new AuditTrails();
                                for (int lintSubjectLoop = 0; lintSubjectLoop < dtblCRFObjectID.Rows.Count; lintSubjectLoop++)
                                {
                                    objFreeze.FreezeSubject(strTrialName, dtblCRFObjectID.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), pstrStatus, objDBHelper, dtrUpdate);
                                    objAuditTrial.LogCRFAuditTrails(strTrialName, strLanguage, dtblCRFObjectID.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), "", "", "", "", strVersionID, strLoginID, pstrStatus, "DeskTop", strValue, "", strDescription, strComments, objDBHelper, dtrUpdate);
                                }

                                GlobalizationManager objGlobal = new GlobalizationManager();
                                string strCurrentTime = TimeZoneUtility.GetUTC();
                                strDescription = objGlobal.GetResourceLabel(strLanguage, strDescription, ref strResourceDesc);
                                objFreeze.LogCRFBulkFreezeAuditTrial(strTrialName, strLoginID, pstrStatus, txtSiteIDs.Text.Trim(), strComments, objDBHelper, dtrUpdate);
                            }
                            dtrUpdate.Commit();                            
                            blnResult = true;
                        }
                        else
                        {
                            if (pstrStatus == "Z")
                            {
                                lblStatusMsg.Visible = true;
                                lblStatusMsg.Text = ViewState["NoSubjectsToFreeze"].ToString();
                                txtResonValue.Text = string.Empty;
                                hinhSiteIDs.Value = string.Empty;
                                blnResult = false;
                            }
                            else
                            {
                                lblStatusMsg.Visible = true;
                                lblStatusMsg.Text = ViewState["NoSubjectsToUnFreeze"].ToString();
                                hinhSiteIDs.Value = string.Empty;
                                txtResonValue.Text = string.Empty;
                                blnResult = false;
                            }
                        }
                    }
                }
                
            }
            catch (Exception ExUpdateBulkFreezeUnFreeze)
            {                
                blnResult = false;
                if(dtrUpdate!=null)
                    dtrUpdate.Rollback();
                AccLogHandler.LogException(strTrialName, ExUpdateBulkFreezeUnFreeze);                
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
        protected void cmdUnFreeze_Click(object sender, EventArgs e)
        {
            bool blnUpdateUnFreeze = UpdateBulkFreezeUnFreeze("X");
            if (blnUpdateUnFreeze == true)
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
        protected void rbFreezeSites_CheckedChanged(object sender, EventArgs e)
        {
            lblStatusMsg.Text = string.Empty;
            rbUnFreezeSites.Checked = false;
            hinhMode.Value = "Z";
            txtResonValue.Text = string.Empty;
            txtSiteIDs.Text = string.Empty;            
        }
        protected void rbUnFreezeSites_CheckedChanged(object sender, EventArgs e)
        {
            lblStatusMsg.Text = string.Empty;
            rbFreezeSites.Checked = false;
            hinhMode.Value = "X";
            txtResonValue.Text = string.Empty;
            txtSiteIDs.Text = string.Empty;
        }
    }
}