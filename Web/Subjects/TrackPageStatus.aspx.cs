/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Rules
File Name : TrackPageStatus.aspx.cs
Type : User Interface 
Description : This class is used to Track CRF Page
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Data;
using Acceliant.EventHandler;

namespace Acceliant.Subjects
{
    public partial class TrackPageStatus : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strCrfObjectID = string.Empty;
      public static  DataTable dtblDeleteSectionList = null;      
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {                   
                    Localization();
                    Hashtable hshtSection = (Hashtable)Session["TRACKSELECTEDPAGES"];
                    Session.Remove("TRACKSELECTEDPAGES"); 
                    GetSectionDetails(strTrialName, hshtSection, ViewState["STATUS"].ToString());
                    dbgTrackPageNotAllowed.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                    dbgTrackPageNotAllowed.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                    dbgTrackPageNotAllowed.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";

                    dbgTrackPage.Columns[0].HeaderStyle.CssClass = "GridHeaderLink";
                    dbgTrackPage.Columns[1].HeaderStyle.CssClass = "GridHeaderLink";
                    dbgTrackPage.Columns[2].HeaderStyle.CssClass = "GridHeaderLink";
                    dbgTrackPage.Columns[3].HeaderStyle.CssClass = "GridHeaderLink";

                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        #region Initialize
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description   : This method is used to Initialize all the entry level variables and controls
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            string strVisitName = string.Empty;
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                
                if (Request.QueryString["VISITNAME"] != null)
                    ViewState["VISITNAME"] = Request.QueryString["VISITNAME"].ToString();
                if (Request.QueryString["VISITID"] != null)
                    ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                if (Request.QueryString["SECTIONID"] != null)
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                if (Request.QueryString["STATUS"] != null)
                    ViewState["STATUS"] = Request.QueryString["STATUS"].ToString();
                if (Request.QueryString["ACTIONSTATUS"] != null)
                    ViewState["ACTIONSTATUS"] = Request.QueryString["ACTIONSTATUS"].ToString();
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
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
            try
            {
                string[] strarrResourceId = new string[25];
                strarrResourceId[0] = "RES_MSG_TRCKDLG_MRKREC";
                strarrResourceId[1] = "RES_MSG_TRCKDLG_MRKDUP";
                strarrResourceId[2] = "RES_MSG_TRCKDLG_MRKMIS";
                strarrResourceId[3] = "RES_MSG_TRCKDLG_MRKNOENTRY";
                strarrResourceId[4] = "RES_MSG_TRCKDLG_MRKACH";
                strarrResourceId[5] = "RES_MSG_TRCKDLG_MRKDEL";
                strarrResourceId[6] = "RES_MSG_TRCKDLG_SECNODELT";
                strarrResourceId[7] = "RES_MSG_TRCKDLG_STATNOMOD";
                strarrResourceId[8] = "RES_MSG_TRCKDLG_OTHMOD";
                strarrResourceId[9] = "RES_MSG_TRCKDLG_MRKDUPQRY";
                strarrResourceId[10] = "RES_MSG_TRCKDLG_MRKMISQRY";
                strarrResourceId[11] = "RES_MSG_TRCKDLG_INPPGNO";
                strarrResourceId[12] = "RES_MSG_TRCKDLG_NUMPGNO";
                strarrResourceId[13] = "RES_MSG_TRCKDLG_SECNODEL";
                strarrResourceId[14] = "RES_LBL_RADIOYES";
                strarrResourceId[15] = "RES_LBL_RADIONO";
                strarrResourceId[16] = "RES_LBL_CANCEL";
                strarrResourceId[17] = "RES_LBL_DOYOUWANTTODO";
                strarrResourceId[18] = "RES_LBL_FORFOLLOWINGPAGE";
                strarrResourceId[19] = "RES_LBL_SITEID";
                strarrResourceId[20] = "RES_LBL_SUBJECTID";
                strarrResourceId[21] = "RES_LBL_TRCKDLG_SECNAME";
                strarrResourceId[22] = "RES_LBL_TRCKDLG_PGNUM";
                strarrResourceId[23] = "RES_LBL_MARKRERECEIVE";
                strarrResourceId[24] = "RES_MSG_QUERYCLOSEDDURINGDELETE";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["MARKRECEIVE"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["MARKDUPLICATE"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["MARKMISSING"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["MARKNOENTRY"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["MARKARCHIEVE"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["MARKRDELETE"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["STATNOMOD"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["OTHMOD"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdYes.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdNo.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                cmdCancel.Visible = false;
                ViewState["DOYOUWANTTODO"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["FORFOLLOWINGPAGE"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                switch (ViewState["STATUS"].ToString())
                {
                    case "1":
                        lblRuleListHeading.Text = ViewState["MARKRECEIVE"].ToString();
                        break;
                    case "2":
                        lblRuleListHeading.Text = ViewState["MARKMISSING"].ToString();
                        break;
                    case "3":
                        lblRuleListHeading.Text = ViewState["MARKNOENTRY"].ToString();
                        break;
                    case "4":
                        lblRuleListHeading.Text = ViewState["MARKDUPLICATE"].ToString();
                        break;
                    case "7":
                        lblRuleListHeading.Text = ViewState["MARKARCHIEVE"].ToString();
                        break;
                    case "8":
                        lblRuleListHeading.Text = ViewState["MARKRDELETE"].ToString();
                        break;
                }
                cmdMarkDuplicate.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdMarkReReceive.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["CLOSEQUERY"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                int intCount = 19;
                for (int intLoop = 0; intLoop <= 3; intLoop++)
                {
                    dbgTrackPage.Columns[intLoop].HeaderText = dtblResources.Rows[intCount]["RESOURCEVALUE"].ToString();
                    if (intLoop != 3)
                    {
                        dbgTrackPageNotAllowed.Columns[intLoop].HeaderText = dtblResources.Rows[intCount]["RESOURCEVALUE"].ToString();
                    }
                    intCount++;
                }                
            }
            catch (Exception ExLocalization)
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

        #region GetSectionDetails

       /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : GetSectionDetails
       Description   : This Method is used to get the section details
       Author        : R.SaravanaPerumal
       Arguments     : pstrTrialName,pstrSectionID
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private void GetSectionDetails(string pstrTrialName, Hashtable phstbSectionList, string pstrOpType)
        {
            string strSQL = string.Empty;
            DBHelper objDBHelper = null;
            DataTable dtblTrackStatus = null;
            DataTable dtblSection = null;
            DataTable dtblDisplayList = null;
            DataTable dtblNotAllowedList = null;            
            try
            {
                dtblDeleteSectionList = new DataTable();
                dtblDeleteSectionList.Columns.Add("CRFOBJECTID");
                dtblDeleteSectionList.Columns.Add("SECTIONID");
                dtblDeleteSectionList.Columns.Add("SECTIONNAME");
                objDBHelper = new DBHelper(pstrTrialName);
                dtblTrackStatus = new DataTable();
                dtblSection = new DataTable();
                dtblDisplayList = new DataTable();
                dtblNotAllowedList = new DataTable();
                foreach (DictionaryEntry pair in phstbSectionList)
                {
                    if(strCrfObjectID == string.Empty)
                    {
                        strCrfObjectID = Convert.ToString(pair.Key);
                    }
                    else
                    {
                        strCrfObjectID = strCrfObjectID+","+Convert.ToString(pair.Key);
                    }
                    ViewState["CRFOBJECTIDCOL"] = strCrfObjectID;       
                }                

                strSQL = "SELECT S.SITEIDENTIFIER,C.SUBJECTID,C.CRFOBJECTID,A.SECTIONID,A.SECTIONNAME,A.SECTIONLABEL,A.PAGENO,C.CURRVERSIONID FROM ALLSECTIONLIST A,SITE S,CRFDATA C WHERE S.SITEID = C.SITEID AND C.CRFOBJECTID IN (" + strCrfObjectID + ") AND C.CURRVERSIONID = A.VERSIONID";
                dtblSection = objDBHelper.FillDataTable(strSQL);
                ViewState["CURRVERSIONID"] = dtblSection.Rows[0]["CURRVERSIONID"].ToString();
                dtblDisplayList = dtblSection.Clone();
                dtblNotAllowedList = dtblSection.Clone();
                foreach (DictionaryEntry pair in phstbSectionList)
                {
                    DataRow[] dRowList = dtblSection.Select("CRFOBJECTID = " + pair.Key + "AND SECTIONID IN(" + pair.Value + ")");
                    strSQL = "SELECT CRFOBJECTID,CRFTRACKPAGESTATUS,SECTIONID,SECTIONNAME,PAGENO FROM CRFVISITSECTIONS WHERE VISITID = '" + ViewState["VISITID"].ToString() + "' AND CRFOBJECTID = " + pair.Key + " AND SECTIONID IN(" + pair.Value + ")";
                    dtblTrackStatus = objDBHelper.FillDataTable(strSQL);

                    foreach (DataRow dRow in dRowList)
                    {
                        foreach (DataRow dRowTrack in dtblTrackStatus.Rows)
                        {
                            dRow["PAGENO"] = dRowTrack["PAGENO"];  
                            if (dRowTrack["SECTIONID"].ToString() == dRow["SECTIONID"].ToString())
                            {
                                switch (dRowTrack["CRFTRACKPAGESTATUS"].ToString())
                                {
                                    case "1": //Recieve
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdMarkDuplicate.Visible = true;
                                                cmdMarkReReceive.Visible = true;
                                                cmdNo.Visible = true;
                                                cmdCancel.Visible = true;                                                  
                                                dtblDisplayList.ImportRow(dRow);                                                                      
                                                break;
                                            case "2": //Missing
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                dtblDeleteSectionList.Rows.Add(dRowTrack["CRFOBJECTID"].ToString(), dRowTrack["SECTIONID"].ToString(), dRowTrack["SECTIONNAME"].ToString());
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                        }
                                        break;
                                    case "2": //Missing
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                        }
                                        break;
                                    case "3": //No Entry
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                        }
                                        break;
                                    case "4": //Duplicate
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                        }
                                        break;
                                    case "5": //Entry
                                        cmdCancel.Visible = true;
                                        dtblNotAllowedList.ImportRow(dRow);
                                        break;
                                    case "6": //Entered
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdNo.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                dtblDeleteSectionList.Rows.Add(dRowTrack["CRFOBJECTID"].ToString(), dRowTrack["SECTIONID"].ToString(), dRowTrack["SECTIONNAME"].ToString());
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                        }
                                        break;
                                    case "7": //Archived
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdNo.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                        }
                                        break;
                                    case "8": //Deleted
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdNo.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                        }
                                        break; 
                                    case "":
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;                                                
                                            case "7": //Archived
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                        }
                                        break; 
                                    case "9":
                                        switch (pstrOpType)
                                        {
                                            case "1": //Recieve
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "2": //Missing
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "3": //No Entry
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "4": //Duplicate
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                            case "7": //Archived
                                                cmdCancel.Visible = true;
                                                dtblNotAllowedList.ImportRow(dRow);
                                                break;
                                            case "8": //Deleted
                                                cmdYes.Visible = true;
                                                cmdNo.Visible = true;
                                                dtblDisplayList.ImportRow(dRow);
                                                break;
                                        }
                                        break;
                                }
                            }                            
                        }                        
                     }
                }
                if (dtblDisplayList.Rows.Count > 0)
                {
                    dbgTrackPage.DataSource = dtblDisplayList;
                    dbgTrackPage.DataBind();
                }
                if (dtblNotAllowedList.Rows.Count > 0)
                {
                    dbgTrackPageNotAllowed.DataSource = dtblNotAllowedList;
                    dbgTrackPageNotAllowed.DataBind();
                    lblReceiveMessage.Text = ViewState["STATNOMOD"].ToString();
                    if (dtblDisplayList.Rows.Count > 0)
                    {
                        lblReceiveMessage.Text = lblReceiveMessage.Text + " " + ViewState["OTHMOD"].ToString();
                    }                    
                }
                else
                {
                    switch (pstrOpType)
                    {
                        case "1":
                            lblReceiveMessage.Text = ViewState["DOYOUWANTTODO"].ToString() + " " + ViewState["MARKRECEIVE"].ToString() + " " + ViewState["FORFOLLOWINGPAGE"].ToString();
                            break;
                        case "2":
                            lblReceiveMessage.Text = ViewState["DOYOUWANTTODO"].ToString() + " " + ViewState["MARKMISSING"].ToString() + " " + ViewState["FORFOLLOWINGPAGE"].ToString();
                            break;
                        case "3":
                            lblReceiveMessage.Text = ViewState["DOYOUWANTTODO"].ToString() + " " + ViewState["MARKNOENTRY"].ToString() + " " + ViewState["FORFOLLOWINGPAGE"].ToString();
                            break;
                        case "4":
                            lblReceiveMessage.Text = ViewState["DOYOUWANTTODO"].ToString() + " " + ViewState["MARKDUPLICATE"].ToString() + " " + ViewState["FORFOLLOWINGPAGE"].ToString();
                            break;
                        case "7":
                            lblReceiveMessage.Text = ViewState["DOYOUWANTTODO"].ToString() + " " + ViewState["MARKARCHIEVE"].ToString() + " " + ViewState["FORFOLLOWINGPAGE"].ToString();
                            break;
                        case "8":
                            lblReceiveMessage.Text = ViewState["DOYOUWANTTODO"].ToString() + " " + ViewState["MARKRDELETE"].ToString() + " " + ViewState["FORFOLLOWINGPAGE"].ToString();
                            break;
                     }
                 }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(pstrTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblSection != null)
                {
                    dtblSection.Dispose();
                }
                if (dtblDisplayList != null)
                {
                    dtblDisplayList.Dispose();
                }
                if (dtblNotAllowedList != null)
                {
                    dtblNotAllowedList.Dispose();
                }
            }
        }
        #endregion

        protected void dbgTrackPage_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSiteID = (Label)e.Row.Cells[0].FindControl("lblSiteID");
                    Label lblSubjectID = (Label)e.Row.Cells[1].FindControl("lblSubjectID");
                    Label lblSectionName = (Label)e.Row.Cells[2].FindControl("lblSectionName");
                    TextBox txtPageNo = (TextBox)e.Row.Cells[3].FindControl("txtPageNo");
                    HiddenField hinhSectionId = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionId");
                    HiddenField hinhCrfObjectID = (HiddenField)e.Row.Cells[0].FindControl("hinhCrfObjectID");

                    lblSiteID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL"));
                    txtPageNo.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "PAGENO"));
                    hinhSectionId.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    hinhCrfObjectID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID"));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        protected void dbgTrackPageNotAllowed_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSiteID = (Label)e.Row.Cells[0].FindControl("lblSiteID");
                    Label lblSubjectID = (Label)e.Row.Cells[1].FindControl("lblSubjectID");
                    Label lblSectionName = (Label)e.Row.Cells[2].FindControl("lblSectionName");
                
                    lblSiteID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    lblSubjectID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SUBJECTID"));
                    lblSectionName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL"));
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Function Name : UpdateTrackPageStatus
       Description   : This Method is used to update the Track Page status
       Author        : R.SaravanaPerumal
       Arguments     : pstrTrialName,pstrSectionID
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */
        private bool UpdateTrackPageStatus(int intStatus)
        {
            string strSQL = string.Empty;
            DataTable dtblPageStatus = null;
            DataTable dtblTempTable = null;
            DBHelper objDBHelper = null;
            string strPrevStatus = string.Empty;
            IDbConnection dconTrack = null;
            IDbTransaction dtrTrack = null;
            int intQueryStatus = 0;
            AuditTrails objAuditTrail = null;
            bool blnStatus = false;
            string strStatus = string.Empty;
            int intActionType = 0;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dconTrack = objDBHelper.GetConnObject();
                dtrTrack = dconTrack.BeginTransaction();
                dtblPageStatus = new DataTable();
                dtblTempTable = new DataTable();
                strSQL = "SELECT CRFTRACKPAGESTATUS,CRFOBJECTID,VISITID,SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID IN (" + ViewState["CRFOBJECTIDCOL"].ToString() + ")";
                dtblPageStatus = objDBHelper.FillDataTable(strSQL);
                dtblTempTable = dtblPageStatus.Clone();
                if (ViewState["STATUS"].ToString() == "8")
                {
                    if (DeleteSectionDetails(objDBHelper, dtrTrack))
                    {
                        blnStatus = true;
                    }
                }
                foreach (GridViewRow dbgGridRow in dbgTrackPage.Rows)
                {
                    TextBox txtPageNo = (TextBox)dbgGridRow.FindControl("txtPageNo");
                    HiddenField hinhSectionId = (HiddenField)dbgGridRow.FindControl("hinhSectionId");
                    HiddenField hinhCrfObjectID = (HiddenField)dbgGridRow.FindControl("hinhCrfObjectID");
                    Label lblSectionName = (Label)dbgGridRow.FindControl("lblSectionName");
                    DataRow[] dRow = dtblPageStatus.Select("CRFOBJECTID=" + hinhCrfObjectID.Value + "AND VISITID=" + ViewState["VISITID"].ToString() + " AND SECTIONID =" + hinhSectionId.Value.ToString());
                    strPrevStatus = dRow[0]["CRFTRACKPAGESTATUS"].ToString();
                    strSQL = "UPDATE CRFVISITSECTIONS SET ";
                    if (intStatus == 1)
                    {
                        strSQL += "CRFTRACKPAGESTATUS = " + ViewState["STATUS"].ToString() + ",";
                        intActionType = Convert.ToInt32(ViewState["STATUS"]);
                    }
                    else
                    {
                        strSQL += "CRFTRACKPAGESTATUS = " + intStatus + ",";
                        intActionType = intStatus;
                    }                    
                    strSQL += "PAGENO = " + txtPageNo.Text + " WHERE CRFOBJECTID=" + hinhCrfObjectID.Value + " AND VISITID=" + ViewState["VISITID"].ToString() + " AND SECTIONID =" + hinhSectionId.Value.ToString();
                    intQueryStatus = objDBHelper.ExecuteNonQuery(strSQL, dtrTrack);
                    switch (Convert.ToString(intStatus))
                    {
                        case "1":
                            strStatus = ViewState["ACTIONSTATUS"].ToString();
                            break;
                        case "9":
                            strStatus = "ReReceive";
                            break;
                        case "4":
                            strStatus = "Duplicate";
                            break;
                    }  
                    objAuditTrail = new AuditTrails();
                    objAuditTrail.LogInCRFTrackAuditTrails(strTrialName, hinhCrfObjectID.Value,ViewState["VISITID"].ToString(), ViewState["VISITNAME"].ToString(),hinhSectionId.Value, lblSectionName.Text, strPrevStatus,intActionType, strStatus, strLoginID, "", txtPageNo.Text, objDBHelper, dtrTrack, ref blnStatus);
                }
                dtrTrack.Commit();
                return blnStatus;
            }
            catch (Exception ex)
            {
                dtrTrack.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
                return blnStatus;
            }
            finally
            {
                if (dtblPageStatus != null)
                {
                    dtblPageStatus.Dispose();
                }
                if (dtblTempTable != null)
                {
                    dtblTempTable.Dispose();
                }
                if (dtblPageStatus != null)
                {
                    dtblPageStatus.Dispose();
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtrTrack != null)
                {
                    dtrTrack = null;
                }
                if (dconTrack != null)
                {
                    dconTrack = null;
                }
            }
        }
        protected void cmdYes_Click(object sender, EventArgs e)
        {
            if (UpdateTrackPageStatus(1))
            {
                NavigateToList();
            }
        }
        protected void cmdNo_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        private void NavigateToList()
        {
            Server.Transfer("TrackList.aspx?PageSelected=SubjectList");
        }
        protected void cmdMarkReReceive_Click(object sender, EventArgs e)
        {
            if (UpdateTrackPageStatus(9))
            {
                NavigateToList();
            }
        }
        protected void cmdMarkDuplicate_Click(object sender, EventArgs e)
        {
            if (UpdateTrackPageStatus(4))
            {
                NavigateToList();
            }            
        }        
        private bool DeleteSectionDetails(DBHelper pobjDBHelper, IDbTransaction dtrDelete)
        {
            string strSectionType= string.Empty;
            bool blnResult = false;
            try
            {
                SectionManagement objSectionMgmt = new SectionManagement();
                Query objQuery = new Query();              
                foreach (DataRow dRow in dtblDeleteSectionList.Rows)
                {
                    objSectionMgmt.GetSectionType(strTrialName, dRow["SECTIONID"].ToString(), ViewState["CURRVERSIONID"].ToString(), ref strSectionType);
                    objQuery.DeleteQuery(strTrialName, strLanguage, strLoginID, dRow["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), dRow["SECTIONID"].ToString(), "RES_MSG_CRFTRACKDELETED", ViewState["CLOSEQUERY"].ToString(), "", "P", "", pobjDBHelper, dtrDelete, ref blnResult);
                    objSectionMgmt.DeleteUndeleteSection(strTrialName, strLoginID, dRow["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), dRow["SECTIONID"].ToString(), dRow["SECTIONNAME"].ToString(), ViewState["CURRVERSIONID"].ToString(), "P", strSectionType, "Section", "Delete", pobjDBHelper, dtrDelete, ref blnResult);
                }
            }
            catch (Exception ExDeleteSectionDetails)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExDeleteSectionDetails);
            }
            finally
            {
            }
            return blnResult;
        }
    }
}