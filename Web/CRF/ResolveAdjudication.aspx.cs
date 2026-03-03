/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is used to resolve adjudication entries.
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 1-Aug-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author              Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.IO;
using System.Data;

namespace Acceliant.CRF
{
    public partial class ResolveAdjudication : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        public string strColor = string.Empty;

         protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {

                    //Initialize viewstate variables
                    Initialize();

                    //Validate Session
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + ViewState["TRIALNAME"].ToString() + "');", true);
                        return;
                    }

                    if (Request.QueryString["TRANID"] != null)
                    {
                        CheckTranID(Request.QueryString["TRANID"].ToString());
                    }
                    else
                    {
                        //Read resource values
                        Localization();

                        //Get Subject, visit, section information
                        GetSubjectVisitSecInfo();

                        //Get Adjudication list 
                        GetAdjudicationList();
                    }
                }

                strColor = Session["COLOR"].ToString();
            }
            catch(Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exPageLoad);
            }
        }

        private void CheckTranID(string pstrTranID)
        {
            try
            {
                string strAlertMessage = string.Empty;
                switch (pstrTranID)
                {
                    case "CT001":
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ClosePage('" + ViewState["CRFOBJECTID"].ToString() + "'," +
                                                            "'" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','R')", true);
                        break;
                    case "CT002":
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ClosePage('" + ViewState["CRFOBJECTID"].ToString() + "'," +
                                                            "'" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','C')", true);
                        break;
                }
            }
            catch (Exception ExCheckTranID)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExCheckTranID);
            }
        }

        private void GetSubjectVisitSecInfo()
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strSubjectID = string.Empty;
                string strVisitName = string.Empty;
                string strSectionLabel = string.Empty;

                objSecMgmt.GetSubjectVisitSecInfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                  ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strSubjectID, ref strVisitName,
                                                  ref strSectionLabel);

                lblSubjectVal.Text = strSubjectID;
                lblVisitVal.Text = strVisitName;
                lblSectionVal.Text = strSectionLabel;
            }
            catch (Exception exGetSubjectInfo)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), exGetSubjectInfo);
            }
        }

        private void Initialize()
        {
            try
            {
                if (ViewState["RESOLVE"] == null)
                {

                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];

                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"];
                    ViewState["VISITID"] = Request.QueryString["VISITID"];
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"];
                    ViewState["DEVICETYPE"] = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";

                    cmdResolve.Visible = true;
                    pnlResolve.Visible = false;

                    if (Request.QueryString["FROMPAGE"] != null)
                    {
                        if (Request.QueryString["FROMPAGE"] != "BLINDED")
                        {
                            cmdClose.Visible = true;
                        }
                    }

                    cboReason.Attributes.Add("onchange", "return AutoFillReason('" + cboReason.ClientID + "','" + txtReason.ClientID + "')");
                }
            }
            catch (Exception ExInitialize)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExInitialize);
            }
        }

        private void Localization()
        {
            string[] arrResourcelabels = { "RES_LBL_ADJSEC_ARBLOG", "RES_LBL_ADJSEC_RSLV", "RES_LBL_PRINT", "RES_BTN_CLOSE",
                                           "RES_LBL_SITEID", "RES_LBL_SUBJECTID","RES_LBL_INITIALS",
                                           "RES_MSG_ADJSUB_SEC","RES_LBL_RPTFIELDNAME","RES_LBL_ADJSEC_ISTENT","RES_LBL_ADJSEC_SNDENT",
                                           "RES_LBL_ADJSEC_RSNREQD","RES_CBO_SUBCHANGEDATA_SELECT","RES_CBO_SUBCHANGEDATA_DENTRYERR","RES_CBO_SUBCHANGEDATA_REVCOMM",
                                           "RES_CBO_SUBCHANGEDATA_VALVALD","RES_CBO_SUBCHANGEDATA_UNKWNERR", "RES_LBL_ADJSEC_RSLV",
                                           "RES_LBL_PRINT","RES_BTN_CLOSE","RES_LBL_NEXT","RES_LBL_ADJSEC_INPVAL",
                                           "RES_LBL_ADJSEC_ISTFLDENTRY","RES_LBL_ADJSEC_SNDFLDENTRY","RES_LBL_ADJSEC_SELAPRVAL",
                                           "RES_LBL_SUBJECTID","RES_LBL_VISIT","RES_LBL_SECTION","RES_MSG_ADJSEC_STPRSLV"
                                         };
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_ARBLOG'")[0][1].ToString(); 
                lblReason.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_RSNREQD'")[0][1].ToString();
                cmdResolve.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_RSLV'")[0][1].ToString();
                cmdPrint.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_PRINT'")[0][1].ToString();
                cmdClose.Text = dtblResources.Select("RESOURCEID = 'RES_BTN_CLOSE'")[0][1].ToString();
                cmdNext1.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_NEXT'")[0][1].ToString();
                cmdNext2.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_NEXT'")[0][1].ToString();
                lblResolve.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_RSLV'")[0][1].ToString();
                lblValues.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_INPVAL'")[0][1].ToString();
                lblFirst.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_ISTFLDENTRY'")[0][1].ToString();
                lblSecond.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_SNDFLDENTRY'")[0][1].ToString();
                lblSelect.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_SELAPRVAL'")[0][1].ToString();
                lblSubjectText.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SUBJECTID'")[0][1].ToString();
                lblVisitText.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_VISIT'")[0][1].ToString();
                lblSectionText.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SECTION'")[0][1].ToString();

                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_SELECT'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_DENTRYERR'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_REVCOMM'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_VALVALD'")[0][1].ToString());
                cboReason.Items.Add(dtblResources.Select("RESOURCEID = 'RES_CBO_SUBCHANGEDATA_UNKWNERR'")[0][1].ToString()); 

                cboReason.Attributes.Add("onchange", "return AutoFillReason('" + cboReason.ClientID + "','" + txtReason.ClientID + "')");
                cmdClose.Attributes.Add("onclick","return confirm('"+dtblResources.Select("RESOURCEID = 'RES_MSG_ADJSEC_STPRSLV'")[0][1].ToString()+"');");
                cboReason.SelectedIndex = -1;            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        private void GetAdjudicationList()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                DataTable dtblAdjSRE = new DataTable();
                DataTable dtblAdjMRE = new DataTable();

                if (ViewState["SRELIST"] == null && ViewState["MRELIST"] == null)
                    objCRFHandler.GetAdjudicationLog(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                               ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref dtblAdjSRE, ref dtblAdjMRE);
                else
                {
                    if (ViewState["SRELIST"] != null) 
                        dtblAdjSRE = (DataTable)ViewState["SRELIST"];
                    if (ViewState["MRELIST"] != null) 
                        dtblAdjMRE = (DataTable)ViewState["MRELIST"];
                }
                if (dtblAdjSRE.Rows.Count > 0)
                {
                    FieldManagement objFieldMgmt = new FieldManagement();
                    string lstrControlType = string.Empty;
                    int lintFieldID = 0;

                    for (int lintSRELoop = 0; lintSRELoop < dtblAdjSRE.Rows.Count; lintSRELoop++)
                    {
                        lintFieldID = Convert.ToInt32(dtblAdjSRE.Rows[lintSRELoop]["FIELDID"]);
                        lstrControlType = objFieldMgmt.GetControlTypeForFieldID(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["SECTIONID"]), Convert.ToString(lintFieldID), Convert.ToInt32(ViewState["VERSIONID"]));
                        if (lstrControlType.ToUpper() == "IMAGEMAP")
                        {
                            DataTable dtblAdjImageSRE = new DataTable();
                            string lstrFirstEntry = string.Empty;
                            string lstrSecondEntry = string.Empty;
                            string lstrFinalEntry = string.Empty;
                            objCRFHandler.GetAdjImageFieldValue(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                               ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref dtblAdjImageSRE);
                            if (dtblAdjImageSRE.Rows.Count > 0)
                            {
                                for(int lintImageLoop=0;lintImageLoop<dtblAdjImageSRE.Rows.Count;lintImageLoop++)
                                {
                                    if(Convert.ToString(dtblAdjImageSRE.Rows[lintImageLoop]["FIRSTENTRY"])!=string.Empty)
                                    {
                                        lstrFirstEntry = lstrFirstEntry + Convert.ToString(dtblAdjImageSRE.Rows[lintImageLoop]["FIRSTENTRY"]) + ",";
                                    }
                                    if (Convert.ToString(dtblAdjImageSRE.Rows[lintImageLoop]["SECONDENTRY"]) != string.Empty)
                                    {
                                        lstrSecondEntry = lstrSecondEntry + Convert.ToString(dtblAdjImageSRE.Rows[lintImageLoop]["SECONDENTRY"]) + ",";
                                    }
                                    if (Convert.ToString(dtblAdjImageSRE.Rows[lintImageLoop]["FINAL"]) != string.Empty)
                                    {
                                        lstrFinalEntry = lstrFinalEntry + Convert.ToString(dtblAdjImageSRE.Rows[lintImageLoop]["FINAL"]) + ",";
                                    }
                                }
                                lstrFirstEntry = lstrFirstEntry.TrimEnd(',');
                                lstrSecondEntry = lstrSecondEntry.TrimEnd(',');
                                lstrFinalEntry = lstrFinalEntry.TrimEnd(',');
                            }
                            dtblAdjSRE.Rows[lintSRELoop]["FIRSTENTRY"] = lstrFirstEntry;
                            dtblAdjSRE.Rows[lintSRELoop]["SECONDENTRY"] = lstrSecondEntry;
                            dtblAdjSRE.Rows[lintSRELoop]["FINAL"] = lstrFinalEntry;
                        }
                    }
                    pnlSRE.Visible = true;
                    dbgADJSREList.DataSource = dtblAdjSRE;
                    dbgADJSREList.DataBind();

                    if (ViewState["SRELIST"] == null)
                    {
                        dtblAdjSRE.Columns.Add("RESOLVED");
                        ViewState["SRELIST"] = dtblAdjSRE;
                    }
                }

                if (dtblAdjMRE.Rows.Count > 0)
                {
                    pnlMRE.Visible = true;
                    dbgADJMREList.DataSource = dtblAdjMRE;
                    dbgADJMREList.DataBind();

                    if (ViewState["MRELIST"] == null)
                    {
                        dtblAdjMRE.Columns.Add("RESOLVED");
                        ViewState["MRELIST"] = dtblAdjMRE;
                    }
                }
            }
            catch (Exception ExGetAdjudicationList)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExGetAdjudicationList);
            }
        }

        protected void cmdResolve_Click(object sender, EventArgs e)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                if (ViewState["END"] == null)
                {
                    ViewState["RESOLVE"] = "YES";
                    cmdResolve.Visible = false;
                    pnlResolve.Visible = true;

                    SetCurrentRecord();
                }
                else
                {
                    //Submit the section with adjudicated value 
                    objCRFHandler.SubmitAdjudicatedData(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                        ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(),
                                                        ViewState["DEVICETYPE"].ToString(), ViewState["LOGINID"].ToString());
                    Session["CRFOBJECTID"] = Convert.ToString(ViewState["CRFOBJECTID"]);
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ClosePage('" + ViewState["CRFOBJECTID"].ToString() + "'," + "'" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','C')", true);                   
                }
            }
            catch (Exception ExcmdResolveClick)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExcmdResolveClick);
            }
        }

        private void SetCurrentRecord()
        {
            try
            {
                string strSectionID = string.Empty;
                bool blnSREEndFlag = true;
                bool blnMREEndFlag = true;

                if (ViewState["SRELIST"] != null)
                {
                    if (ViewState["CURRENTFIELDID"] != null)
                    {
                        for (int iter = 0; iter < dbgADJSREList.Rows.Count; iter++)
                        {
                            Label lblField = (Label)dbgADJSREList.Rows[iter].Cells[4].FindControl("lblFieldID");

                            if (ViewState["CURRENTFIELDID"].ToString() == lblField.Text.Trim())
                            {
                                TableRow tr = dbgADJSREList.Rows[iter];
                                tr.CssClass = "FieldText";
                                break;
                            }
                        }
                    }

                    DataTable dtblSRETemp = (DataTable)ViewState["SRELIST"];
                    DataRow[] drowcoll = dtblSRETemp.Select(" RESOLVED IS NULL ");
                    if (drowcoll.Length > 0)
                    {
                        blnSREEndFlag = false;
                        FillEntries(drowcoll,"SRE");
                        ViewState["CURRENTPAGE"] = "SRE";
                    }
                    else
                    {
                        blnSREEndFlag = true;
                    }

                }
 
                //MRE Part
                if (ViewState["MRELIST"] != null && blnSREEndFlag)
                {
                    if (ViewState["CURRENTFIELDID"] != null && ViewState["CURRENTROWID"] != null)
                    {
                        for (int iter = 0; iter < dbgADJMREList.Rows.Count; iter++)
                        {
                            Label lblField = (Label)dbgADJMREList.Rows[iter].Cells[5].FindControl("lblFieldID");
                            string strRowID = dbgADJMREList.Rows[iter].Cells[0].Text.Trim();

                            if (ViewState["CURRENTFIELDID"].ToString() == lblField.Text.Trim() && ViewState["CURRENTROWID"].ToString() == strRowID)
                            {
                                TableRow tr = dbgADJMREList.Rows[iter];
                                tr.CssClass = "FieldText";
                                break;
                            }
                        }
                    }

                    DataTable dtblMRETemp = (DataTable)ViewState["MRELIST"];
                    DataRow[] drowcoll = dtblMRETemp.Select(" RESOLVED IS NULL ");
                    if (drowcoll.Length > 0)
                    {
                        blnMREEndFlag = false;
                        FillEntries(drowcoll, "MRE");
                        ViewState["CURRENTPAGE"] = "MRE"; 
                    }
                    else
                    {
                        blnMREEndFlag = true;
                    }
                }

                if(blnSREEndFlag && blnMREEndFlag)
                {
                    pnlResolve.Visible = false;
                    cmdResolve.Text = objGlobal.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_BTN_OK", ref strResourceDesc);
                    cmdResolve.Visible = true;
                    ViewState["END"] = true;
                }
                radFirst.Checked = true;
            }
            catch (Exception ExGetCurrentRecord)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExGetCurrentRecord);
            }
        }

        private void FillEntries(DataRow[] drowcoll, string pstrSource)
        {
            string strThirdFieldHTML = string.Empty;
            string strFieldID = string.Empty;
            string strFieldName = string.Empty;
            string strMRRowID = string.Empty;
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();

                strFieldID = drowcoll[0]["FIELDID"].ToString();
                strFieldName = drowcoll[0]["FIELDNAME"].ToString();
                strMRRowID = drowcoll[0]["ROW_ID"].ToString();
                lblFirstField.Text = drowcoll[0]["FIELDLABEL"].ToString();
                lblSecondField.Text = drowcoll[0]["FIELDLABEL"].ToString();

                lblFirstVal.Text = drowcoll[0]["FIRSTENTRY"].ToString();
                lblSecondVal.Text = drowcoll[0]["SECONDENTRY"].ToString();

                radFirst.Text = drowcoll[0]["FIRSTENTRY"].ToString();
                radSecond.Text = drowcoll[0]["SECONDENTRY"].ToString();

                if (pstrSource == "SRE")
                {
                    for (int iter = 0; iter < dbgADJSREList.Rows.Count; iter++)
                    {
                        Label lblField = (Label)dbgADJSREList.Rows[iter].Cells[4].FindControl("lblFieldID");
                        if (lblField.Text == strFieldID)
                        {
                            TableRow tr = dbgADJSREList.Rows[iter];
                            tr.CssClass = "resolveColor";
                            strMRRowID = "0";
                            ViewState["THIRDFIELID"] = strFieldName + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString();
                            break;
                        }
                    }
                }
                else if (pstrSource == "MRE")
                {
                    for (int iter = 0; iter < dbgADJMREList.Rows.Count; iter++)
                    {
                        Label lblField = (Label)dbgADJMREList.Rows[iter].Cells[4].FindControl("lblFieldID");
                        string strRowID = dbgADJMREList.Rows[iter].Cells[0].Text.Trim();
                        if (lblField.Text == strFieldID && strMRRowID == strRowID)
                        {
                            TableRow tr = dbgADJMREList.Rows[iter];
                            tr.CssClass = "resolveColor";
                            ViewState["THIRDFIELID"] = "MRSR" + "_" + strFieldName + "_" + strFieldID + "_" + ViewState["VISITID"].ToString() + "_" + ViewState["SECTIONID"].ToString() + "_" + strRowID;
                            break;
                        }
                    }
                }
                

                objCRFHandler.GetField(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"].ToString()),
                                       Convert.ToInt32(ViewState["VISITID"].ToString()), Convert.ToInt32(ViewState["SECTIONID"].ToString()),
                                       Convert.ToInt32(strFieldID), Convert.ToInt32(ViewState["VERSIONID"].ToString()),
                                        Convert.ToInt32(strMRRowID), strFieldName, ResolvePage.Adjudication, ref strThirdFieldHTML);

                divThirdField.InnerHtml = strThirdFieldHTML;

                //Add attributes to the radio and command buttons
                string[] strarrResources = { "RES_MSG_ADJSEC_SELTHRD", "RES_SUBMONTR_ALRT_ENTERREASON" };
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), strarrResources);
                radFirst.Attributes.Add("onclick", "return ResetThirdOption('" + strFieldName + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString() + "')");
                radSecond.Attributes.Add("onclick", "return ResetThirdOption('" + strFieldName + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString() + "')");
                cmdNext1.Attributes.Add("onclick", "return ResolveData('" + radFinal.ClientID + "', '" + txtReason.ClientID + "'," +
                                                   "'" + strFieldName + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString() + "'," +
                                                   "'" + dtblResources.Select("RESOURCEID = 'RES_MSG_ADJSEC_SELTHRD'")[0][1].ToString() + "'," +
                                                   "'" + dtblResources.Select("RESOURCEID = 'RES_SUBMONTR_ALRT_ENTERREASON'")[0][1].ToString() + "')");

                cmdNext2.Attributes.Add("onclick", "return ResolveData('" + radFinal.ClientID + "', '" + txtReason.ClientID + "'," +
                           "'" + strFieldName + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString() + "'," +
                           "'" + dtblResources.Select("RESOURCEID = 'RES_MSG_ADJSEC_SELTHRD'")[0][1].ToString() + "'," +
                           "'" + dtblResources.Select("RESOURCEID = 'RES_SUBMONTR_ALRT_ENTERREASON'")[0][1].ToString() + "')");

                ViewState["CURRENTFIELDID"] = strFieldID;
                ViewState["CURRENTROWID"] = strMRRowID;
              
            }
            catch (Exception ExGetCurrentRecord)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExGetCurrentRecord);
            }
        }
        protected void dbgADJSREList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
             try
             {
                 if (e.Row.RowType == DataControlRowType.Header)
                 {
                     string[] arrResourcelabels = { "RES_LBL_RPTFIELDNAME","RES_LBL_ADJSEC_ISTENT","RES_LBL_ADJSEC_SNDENT",
                                                    "RES_LBL_ADJSEC_FNL"
                                                  };

                     DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                     e.Row.Cells[0].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RPTFIELDNAME'")[0][1].ToString();
                     e.Row.Cells[1].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_ISTENT'")[0][1].ToString();
                     e.Row.Cells[2].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_SNDENT'")[0][1].ToString();
                     e.Row.Cells[3].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_FNL'")[0][1].ToString(); 
                 }
             }
             catch (Exception ExdbgADJSREListBound)
             {
                 AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExdbgADJSREListBound);
             }
        }

        protected void cmdNext_Click(object sender, EventArgs e)
        {
            string strSelectedText = string.Empty;
            string strSelectedValue = string.Empty;
            string strFieldID = string.Empty;
            string strMRRowID = string.Empty;
            string lstrControlType = string.Empty;
            int lintSelection = 0;
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                DataTable dtblSREList = new DataTable();
                DataTable dtblMREList = new DataTable();
                FieldManagement objFieldMgmt = new FieldManagement();
                string lstrGroupingSliderValue = string.Empty;
                DataTable ldtblField = new DataTable();
                if (ViewState["CURRENTPAGE"] != null)
                {
                    if (ViewState["CURRENTPAGE"].ToString() == "SRE")
                    {
                        dtblSREList = (DataTable)ViewState["SRELIST"];
                        strFieldID = ViewState["CURRENTFIELDID"].ToString();
                        if (radFirst.Checked)
                        {
                            lintSelection = 1;
                            strSelectedText = radFirst.Text;
                            strSelectedValue = dtblSREList.Select(" FIELDID = " + strFieldID)[0]["FIRSTENTRYVAL"].ToString();
                        }
                        else if (radSecond.Checked)
                        {
                            lintSelection = 2;
                            strSelectedText = radSecond.Text;
                            strSelectedValue = dtblSREList.Select(" FIELDID = " + strFieldID)[0]["SECONDENTRYVAL"].ToString();
                        }
                    }
                    else
                    {
                        dtblMREList = (DataTable)ViewState["MRELIST"];
                        strFieldID = ViewState["CURRENTFIELDID"].ToString();
                        strMRRowID = ViewState["CURRENTROWID"].ToString();
                        if (radFirst.Checked)
                        {
                            lintSelection=1;
                            strSelectedText = radFirst.Text;
                            strSelectedValue = dtblMREList.Select(" ROW_ID = " + strMRRowID + " AND FIELDID = " + strFieldID)[0]["FIRSTENTRYVAL"].ToString();
                        }
                        else if (radSecond.Checked)
                        {
                            lintSelection=2;
                            strSelectedText = radSecond.Text;
                            strSelectedValue = dtblMREList.Select(" ROW_ID = " + strMRRowID + " AND FIELDID = " + strFieldID)[0]["SECONDENTRYVAL"].ToString();
                        }
                    }
                }
                lstrControlType = objFieldMgmt.GetControlTypeForFieldID(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["SECTIONID"]), ViewState["CURRENTFIELDID"].ToString(), Convert.ToInt32(ViewState["VERSIONID"]));
                if (lstrControlType.ToUpper() == "IMAGEMAP")
                {
                    ViewState["IMAGEMAPLIST"] = null;
                    objFieldMgmt.GetImageFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref ldtblField);
                    ViewState["IMAGEFIELDLIST"] = ldtblField;
                }
                if(radFinal.Checked)
                {
                    lintSelection=3;
                    if (ViewState["THIRDFIELID"] != null)
                    {
                        ViewState["IMAGEMAPLIST"] = null;
                        if (lstrControlType.ToUpper() == "IMAGEMAP")
                        {

                            DataTable ldtblImageFieldVal = new DataTable();
                            ldtblImageFieldVal.Columns.Add("FIELDID");
                            ldtblImageFieldVal.Columns.Add("FIELDNAME");
                            ldtblImageFieldVal.Columns.Add("FIELDLABEL");
                            ldtblImageFieldVal.Columns.Add("FINALVAL");
                            //ldtblImageFieldVal.Columns.Add("FINALTEXT");
                            int lintFieldID = 0;
                            string lstrFieldName = string.Empty;
                            string lstrFieldIDTogetValue = string.Empty;
                            string lstrNewValue = string.Empty;
                            string lstrNewValueText = string.Empty;

                            for (int lintFieldLoop = 0; lintFieldLoop < ldtblField.Rows.Count; lintFieldLoop++)
                            {
                                lintFieldID = Convert.ToInt32(ldtblField.Rows[lintFieldLoop]["FIELDID"]);
                                lstrFieldName = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDNAME"]);
                                lstrFieldIDTogetValue = lstrFieldName + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString();
                                lstrNewValue = Request[lstrFieldIDTogetValue];
                                if(string.IsNullOrEmpty(lstrNewValue))
                                    lstrNewValue = Request["MissingData_" + lstrFieldName];
                                //lstrNewValueText = lstrNewValue;
                                //objCRFHandler.GetDecodeValue(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                //                            ViewState["SECTIONID"].ToString(), lintFieldID.ToString(), ref strSelectedText);
                                DataRow drow = ldtblImageFieldVal.NewRow();
                                drow[0] = lintFieldID.ToString();

                                drow[1] = lstrFieldName.ToString();
                                drow[2] = Convert.ToString(ldtblField.Rows[lintFieldLoop]["FIELDLABEL"]);
                                drow[3] = lstrNewValue;
                                //drow[4] = lstrNewValueText;
                                ldtblImageFieldVal.Rows.Add(drow);
                            }
                            ldtblImageFieldVal.AcceptChanges();
                            ViewState["IMAGEMAPLIST"] = ldtblImageFieldVal;
                        }
                        else
                        {
                            string strFieldName = ViewState["THIRDFIELID"].ToString();

                            if (string.IsNullOrEmpty(Request[strFieldName]))
                            {
                                strSelectedText = Request["MissingData_" + strFieldName];
                                strSelectedValue = Request["MissingData_" + strFieldName];
                            }
                            if (Request[strFieldName] != null)
                            {
                                if (Request[strFieldName] != "")
                                {
                                    strSelectedText = Request[strFieldName];
                                    strSelectedValue = Request[strFieldName];                                    
                                    lstrGroupingSliderValue = strSelectedValue;
                                    if (lstrControlType.ToUpper() == "GROUPING SLIDER")
                                    {
                                        objFieldMgmt.GetGroupingSliderCodeValue(ViewState["TRIALNAME"].ToString(), ViewState["CURRENTFIELDID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strSelectedValue, null, null);
                                        strSelectedText = strSelectedValue;
                                    }
                                    objCRFHandler.GetDecodeValue(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                                ViewState["SECTIONID"].ToString(), ViewState["CURRENTFIELDID"].ToString(), ref strSelectedText);
                                }
                            }
                        }
                    }
                }
                string lstrReason = txtReason.Text.Trim();
                if (ViewState["CURRENTPAGE"] != null)
                {
                    if (ViewState["CURRENTPAGE"].ToString() == "SRE")
                    {
                        // Update Grouping Slider Value

                        if (lstrControlType.ToUpper() == "GROUPING SLIDER")
                        {
                            objFieldMgmt.UpdateAdjudicationSliderValue(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                            ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ViewState["CURRENTFIELDID"].ToString(), lintSelection, strSelectedValue, lstrGroupingSliderValue);
                        }
                        objCRFHandler.UpdateAdjResolveValue(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                            ViewState["SECTIONID"].ToString(), ViewState["CURRENTFIELDID"].ToString(), "0", strSelectedValue, lstrReason);
                        if (lstrControlType.ToUpper() == "IMAGEMAP")
                        {
                            objCRFHandler.UpdateImageAdjResolveValue(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                                ViewState["SECTIONID"].ToString(), lintSelection, lstrReason, (DataTable)ViewState["IMAGEMAPLIST"], ldtblField);
                        }

                        if (ViewState["SRELIST"] != null)
                        {
                            DataTable dtblTemp = (DataTable) ViewState["SRELIST"];
                            dtblTemp.Select(" FIELDID = '" + ViewState["CURRENTFIELDID"].ToString() + "' AND ROW_ID = '" + ViewState["CURRENTROWID"].ToString() + "' ")[0]["RESOLVED"] = "1";
                            dtblTemp.Select(" FIELDID = '" + ViewState["CURRENTFIELDID"].ToString() + "' AND ROW_ID = '" + ViewState["CURRENTROWID"].ToString() + "' ")[0]["FINAL"] = strSelectedText;
                            dtblTemp.AcceptChanges();
                            ViewState["SRELIST"] = dtblTemp;
                        }
                    }

                    if (ViewState["CURRENTPAGE"].ToString() == "MRE")
                    {
                        objCRFHandler.UpdateAdjResolveValue(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                            ViewState["SECTIONID"].ToString(), ViewState["CURRENTFIELDID"].ToString(), ViewState["CURRENTROWID"].ToString(), strSelectedValue, lstrReason);

                        if (ViewState["MRELIST"] != null)
                        {
                            DataTable dtblTemp = (DataTable)ViewState["MRELIST"];
                            dtblTemp.Select(" FIELDID = '" + ViewState["CURRENTFIELDID"].ToString() + "' AND ROW_ID = '" + ViewState["CURRENTROWID"].ToString() + "' ")[0]["RESOLVED"] = "1";
                            dtblTemp.Select(" FIELDID = '" + ViewState["CURRENTFIELDID"].ToString() + "' AND ROW_ID = '" + ViewState["CURRENTROWID"].ToString() + "' ")[0]["FINAL"] = strSelectedText;
                            dtblTemp.AcceptChanges();
                            ViewState["MRELIST"] = dtblTemp;
                        }
                    }

                    GetAdjudicationList();
                    SetCurrentRecord();
                    txtReason.Text = string.Empty;
                    cboReason.SelectedIndex = -1;
                }
            }
            catch (Exception ExcmdNextClick)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExcmdNextClick);
            }
        }

        protected void cmdClose_Click(object sender, EventArgs e)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                objCRFHandler.CloseAdjudication(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(),
                                                ViewState["LOGINID"].ToString(), ViewState["DEVICETYPE"].ToString(),
                                                ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString());
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ClosePage('" + ViewState["CRFOBJECTID"].ToString() + "'," + "'" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','C')", true);                   
            }
            catch (Exception ExcmdCloseClick)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExcmdCloseClick);
            }
        }

        protected void dbgADJMREList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    string[] arrResourcelabels = { "RES_LBL_ROW","RES_LBL_RPTFIELDNAME","RES_LBL_ADJSEC_ISTENT","RES_LBL_ADJSEC_SNDENT",
                                                    "RES_LBL_ADJSEC_FNL"
                                                  };

                    DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                    e.Row.Cells[0].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ROW'")[0][1].ToString();
                    e.Row.Cells[1].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_RPTFIELDNAME'")[0][1].ToString();
                    e.Row.Cells[2].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_ISTENT'")[0][1].ToString();
                    e.Row.Cells[3].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_SNDENT'")[0][1].ToString();
                    e.Row.Cells[5].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_ADJSEC_FNL'")[0][1].ToString();
                }
            }
            catch (Exception ExdbgADJSREListBound)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(), ExdbgADJSREListBound);
            }
        }
    }
}
