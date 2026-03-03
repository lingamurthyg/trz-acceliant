/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : SubjectDetails.aspx.cs
Type : Forum Interface 
Description : This page is used to display the subject details.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Feb-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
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
using System.Text.RegularExpressions;

namespace Acceliant.CRF
{
    public partial class SubjectDetails : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        int intRecPerPage = 0;
        int intTotalRecords = 0;
        delegate void DelMethodWithParam(int strParam);
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strViewDeleted = string.Empty;
        string strUpdatePriv = string.Empty;
        string strSiteID = string.Empty;
        string strSiteIdentifier = string.Empty;
        int intFormFlow = 0;
       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();            
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Session["USERTIMEZONE"].ToString();           

                DelMethodWithParam delParam = new DelMethodWithParam(GetSubjectInfo);
                GetPermissions();            
                if (Request.QueryString["CRFOBJECTID"] != null)
                    hinhCRFObjectID.Value = Request.QueryString["CRFOBJECTID"].ToString();

                if (Request.QueryString["SelectedVal"] != null)
                    hinhSelectedVal.Value = Request.QueryString["SelectedVal"].ToString();

                if (Request.QueryString["SITETYPE"] != null)
                    hinhSiteType.Value = Request.QueryString["SITETYPE"].ToString();

                if (Request.QueryString["FORMFLOWAPPLICABLE"] != null)
                    intFormFlow = Convert.ToInt16(Request.QueryString["FORMFLOWAPPLICABLE"].ToString());

                if (Request.QueryString["ViewDeleted"] != null)
                    strViewDeleted = Request.QueryString["ViewDeleted"].ToString();                

                if (!IsPostBack)
                {                
                    pnlReason.Visible = false;
                    txtFirstInitial.Visible = false;
                    txtMiddleInitial.Visible = false;
                    txtLastInitial.Visible = false;

                    CheckPaperExist();
                    GetSubjectInfo(1);
                    Localization();
                    cmdEditSiteID.Attributes.Add("onclick", "javascript:return ShowSelectedVal('"+hinhCRFObjectID.Value+"','"+hinhSiteType.Value+"','SITEID')");
                    cmdScreeningID.Attributes.Add("onclick", "javascript:return ShowSelectedVal('" + hinhCRFObjectID.Value + "','" + hinhSiteType.Value + "','SCREENINGID')");
                    cmdSubjectID.Attributes.Add("onclick", "javascript:return ShowSelectedVal('" + hinhCRFObjectID.Value + "','" + hinhSiteType.Value + "','SUBJECTID')");
                    cmdInitials.Attributes.Add("onclick", "javascript:return ShowSelectedVal('" + hinhCRFObjectID.Value + "','" + hinhSiteType.Value + "','INITIALS')");
                    cmdScreeningDate.Attributes.Add("onclick", "javascript:return ShowSelectedVal('" + hinhCRFObjectID.Value + "','" + hinhSiteType.Value + "','SCREENINGDATE')");
                    cmdEnrollmentdate.Attributes.Add("onclick", "javascript:return ShowSelectedVal('" + hinhCRFObjectID.Value + "','" + hinhSiteType.Value + "','ENROLLMENTDATE')");
                    cmdSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtEnterNewValue.ClientID + "','" + hinhSiteIDs.ClientID + "','"+hinhSiteType.Value+"')");
                    lnkNotes.Attributes.Add("onclick", "javascript:return OpenNotes('" + hinhCRFObjectID.Value + "','" + ViewState["SubjectID"].ToString() + "','" + ViewState["ScreeningID"].ToString() + "','" + ViewState["LockStatus"].ToString() + "','" + ViewState["Initials"].ToString() + "')");
                    lnkAttachment.Attributes.Add("onclick", "javascript:return OpenAttachments('" + hinhCRFObjectID.Value + "','" + ViewState["SubjectID"].ToString() + "','" + ViewState["ScreeningID"].ToString() + "','" + ViewState["LockStatus"].ToString() + "','" + ViewState["Initials"].ToString() + "')");                    
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            int intRoleId = 0;            
            try
            {
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                Role objRole = new Role();
                dtblRole = new DataTable();
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2111");

                if (dtblRole.Rows.Count > 0)
                {
                    ViewState["UpdatePriv"] = dtblRole.Rows[0]["PERMISSION"].ToString();
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if(dtblRole!=null)
                    dtblRole.Dispose();
            }
        }       
        private void CheckPaperExist()
        {
            CTAdmin objAdmin = new CTAdmin();
            ViewState["TrialPaperVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "TRIALPAPER");
            ViewState["SubjectVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "Subject");
            objAdmin = null;
        }
        private void GetSubjectInfo(int pIntCurrentPage)
        {
            DataTable dtblSubjects = null;
            DataTable dtblSites = null;
            string strScreeningDate = string.Empty;
            string[] strarrScreeningDate = null;
            string strEDate = string.Empty;
            string[] strarrEDate = null;
            string strDate = string.Empty;
            string strVal = string.Empty;
            string strAllowUserToChangeSubjectId = string.Empty;
            string strSubjectInitialCapture = string.Empty;
            try
            {
                lblStatusMsg.Text = "";
                Common objCommon = new Common();
                objCommon.GetInfoFromConfigFile(strTrialName, ref strVal);
                string[] strarrVal = strVal.Split('&');
                strAllowUserToChangeSubjectId = strarrVal[0];
                strSubjectInitialCapture = strarrVal[7];


                DateTime dt = DateTime.Today;
                hinhDate.Value = dt.ToString("MM/dd/yyyy");

                Subject objSubjects = new Subject();
                Site objSite = new Site();
                dtblSubjects = new DataTable();  
                dtblSubjects = objSubjects.GetSubjectinfo(strTrialName, hinhCRFObjectID.Value);
                
                ViewState["SubjectID"] = Convert.ToString(dtblSubjects.Rows[0]["SUBJECTID"]);
                ViewState["ScreeningID"] = Convert.ToString(dtblSubjects.Rows[0]["SCREENINGID"]);
                ViewState["Initials"] = Convert.ToString(dtblSubjects.Rows[0]["SUBJECTINITIALS"]);
                ViewState["LockStatus"] = dtblSubjects.Rows[0]["LOCKSTATUS"].ToString();
                cmdSites.Visible = false;
                ddlSiteList.Visible = false;

                if (ViewState["UpdatePriv"].ToString() == "1" && dtblSubjects.Rows[0]["LOCKSTATUS"].ToString() != "L" && dtblSubjects.Rows[0]["STATUS"].ToString() != "T" && strViewDeleted != "YES" && intFormFlow!= 1)
                {
                    cmdEditSiteID.Visible = true;
                    if (hinhSiteType.Value == "E")
                    {
                        if (strAllowUserToChangeSubjectId.ToUpper() == "NO")
                        {
                            cmdScreeningID.Visible = false;
                            cmdSubjectID.Visible = false;
                        }                        
                    }
                    else
                    {
                        cmdScreeningID.Visible = true;
                        cmdSubjectID.Visible = true;
                    }
                    cmdInitials.Visible = strSubjectInitialCapture.ToUpper() == "YES"?true:false;                    
                    cmdEnrollmentdate.Visible = true;
                    cmdScreeningDate.Visible = true;
                }
                else
                {
                    cmdEditSiteID.Visible = false;
                    cmdScreeningID.Visible = false;
                    cmdSubjectID.Visible = false;
                    cmdInitials.Visible = false;
                    cmdEnrollmentdate.Visible = false;
                    cmdScreeningDate.Visible = false;
                }
                
                if (hinhSelectedVal.Value == "SITEID")
                {
                    lblEditedOldValue.Text = dtblSubjects.Rows[0]["SITEIDENTIFIER"].ToString();
                    hinhOldSiteID.Value = dtblSubjects.Rows[0]["SITEID"].ToString();
                    pnlReason.Visible = true;
                    pnlCal.Visible = false;
                    dtblSites = new DataTable();
                    dtblSites = objSite.GetSitesForSiteType(strTrialName, strLoginID, hinhSiteType.Value, ref intTotalRecords); 
                    
                    if (intTotalRecords <= 8)
                    {
                        ddlSiteList.Visible = true;
                        cmdSites.Visible = false;
                        txtEnterNewValue.Visible = false;
                        ddlSiteList.DataSource = dtblSites;                        
                        ddlSiteList.DataTextField = "SITEIDENTIFIER";
                        ddlSiteList.DataValueField = "SITEID";
                        ddlSiteList.DataBind();
                    }
                    else
                    {
                        ddlSiteList.Visible = false;
                        txtEnterNewValue.Visible = true;                     
                        txtEnterNewValue.Attributes.Add("readonly", "readonly");
                        cmdSites.Visible = true;
                    }
                }
                else if (hinhSelectedVal.Value == "SCREENINGID")
                {
                    lblEditedOldValue.Text = dtblSubjects.Rows[0]["SCREENINGID"].ToString();
                    pnlReason.Visible = true;
                    pnlCal.Visible = false;
                }
                else if (hinhSelectedVal.Value == "SUBJECTID")
                {
                    pnlReason.Visible = true;
                    pnlCal.Visible = false;
                    lblEditedOldValue.Text = dtblSubjects.Rows[0]["SUBJECTID"].ToString();
                }
                else if (hinhSelectedVal.Value == "INITIALS")
                {                    
                    pnlReason.Visible = true;
                    pnlCal.Visible = false;
                    txtFirstInitial.Visible = true;
                    txtMiddleInitial.Visible = true;
                    txtLastInitial.Visible = true;
                    txtEnterNewValue.Visible = false;                   
                    lblEditedOldValue.Text = dtblSubjects.Rows[0]["SUBJECTINITIALS"].ToString(); 
                }
                else if (hinhSelectedVal.Value == "SCREENINGDATE")
                {
                    pnlReason.Visible = true;
                    pnlCal.Visible = true;
                    strScreeningDate = dtblSubjects.Rows[0]["SCREENINGDATE"].ToString();
                    strDate = objSubjects.ChangeDateFormat(strTrialName, strScreeningDate);
                    strarrScreeningDate = strDate.Split('&');
                    lblEditedOldValue.Text = strarrScreeningDate[0];                   
                }
                else if (hinhSelectedVal.Value == "ENROLLMENTDATE")
                {
                    pnlReason.Visible = true;
                    pnlCal.Visible = true;
                    strEDate = dtblSubjects.Rows[0]["ENROLLMENTDATE"].ToString();
                    strDate = objSubjects.ChangeDateFormat(strTrialName, strEDate);
                    strarrEDate = strDate.Split('&');
                    lblEditedOldValue.Text = strarrEDate[0];
                }
                
                lblSiteIDVal.Text = dtblSubjects.Rows[0]["SITEIDENTIFIER"].ToString();
                lblScreeningIDVal.Text = ViewState["ScreeningID"].ToString();
                lblSubjectIDVal.Text = ViewState["SubjectID"].ToString();
                lblInitialsVal.Text = ViewState["Initials"].ToString();

                strScreeningDate = dtblSubjects.Rows[0]["SCREENINGDATE"].ToString();
                strDate = objSubjects.ChangeDateFormat(strTrialName, strScreeningDate);
                strarrScreeningDate = strDate.Split('&');
                lblScreeningDateVal.Text = strarrScreeningDate[0] + " (" + strarrScreeningDate[1] + ") ";
                
                strEDate = dtblSubjects.Rows[0]["ENROLLMENTDATE"].ToString();
                if (intFormFlow != 1 && strEDate != "")
                {
                    strDate = objSubjects.ChangeDateFormat(strTrialName, strEDate);
                    strarrEDate = strDate.Split('&');
                    lblEnrollmentDateVal.Text = strarrEDate[0] + " (" + strarrEDate[1] + ") ";
                    hinhEnrollmentDate.Value = strarrEDate[0];
                }
                else
                {
                    cmdEnrollmentdate.Visible = false;
                }
                hinhScreeningDate.Value = strarrScreeningDate[0];
            }
            catch (Exception ExGetSubjectInfo)
            {                
                AccLogHandler.LogException(strTrialName, ExGetSubjectInfo);
            }
            finally
            {
                if(dtblSites!=null)
                    dtblSites.Dispose();
                if(dtblSubjects!=null)
                    dtblSubjects.Dispose();                          
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[41];
                strarrResourceId[0] = "RES_LBL_SUBJECT";
                strarrResourceId[1] = "RES_LBL_UPDSUBDTLS_DTLS";
                strarrResourceId[2] = "RES_LBL_SCREENINGID";
                strarrResourceId[3] = "RES_LBL_ID";
                strarrResourceId[4] = "RES_LBL_INITIALS";
                strarrResourceId[5] = "RES_LBL_UPDSUBDTLS_PRPTY";
                strarrResourceId[6] = "RES_LBL_UPDSUBDTLS_VAL";
                strarrResourceId[7] = "RES_LBL_SITEID";
                strarrResourceId[8] = "RES_LBL_UPDSUBDTLS_SCREENDATE";
                strarrResourceId[9] = "RES_LBL_UPDSUBDTLS_ENROLMNTDATE";
                strarrResourceId[10] = "RES_BTN_UPDSUBDTLS_EDIT";
                strarrResourceId[11] = "RES_LBL_RPTOLDVALUE";
                strarrResourceId[12] = "RES_LBL_RPTNEWVALUE";
                strarrResourceId[13] = "RES_LBL_RPTREASON";
                strarrResourceId[14] = "RES_BTN_SUBMIT";
                strarrResourceId[15] = "RES_LBL_CANCEL";
                strarrResourceId[16] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[17] = "RES_LBL_SELECTSITES";
                strarrResourceId[18] = "RES_MSG_ENRLSUB_NOINVALIDCHAR";
                strarrResourceId[19] = "RES_MSG_CRTSUBFRMTRCK_INPSRID";
                strarrResourceId[20] = "RES_MSG_SUBIDCHNG_INPSUB";
                strarrResourceId[21] = "RES_MSG_ENRLSUB_VALIDDTFRMT";
                strarrResourceId[22] = "RES_MSG_SUBIDCHNG_NOLTRDT";
                strarrResourceId[23] = "RES_MSG_SUBIDCHNG_SCRDNOEQAL";
                strarrResourceId[24] = "RES_MSG_ENRLSUB_NOBEFORDT";
                strarrResourceId[25] = "RES_MSG_SUBIDCHNG_ENRLNOEQL";
                strarrResourceId[26] = "RES_MSG_DIRENRLSUB_SUBMAND";
                strarrResourceId[27] = "RES_MSG_CRTSUBFRMTRCK_INVSUB";
                strarrResourceId[28] = "RES_MSG_SUBIDCHNG_SUBINIEQAL";
                strarrResourceId[29] = "RES_MSG_SUBIDCHNG_VALSITE";
                strarrResourceId[30] = "RES_MSG_SUBIDCHNG_NOTEQAL";
                strarrResourceId[31] = "RES_MSG_SUBIDCHNG_SCRIDNOEQAL";
                strarrResourceId[32] = "RES_MSG_SUBIDCHNG_SUBJNOEQL";
                strarrResourceId[33] = "RES_MSG_SUBIDCHNG_VRSNNOEQAL";
                strarrResourceId[34] = "RES_MSG_VISRENAME_ALERT_INPREASON";
                strarrResourceId[35] = "RES_LBL_SCREENINGDATENOTLATERTHANCURRENTDATE";
                strarrResourceId[36] = "RES_LBL_ENRLSUB_NOLATERDT";
                strarrResourceId[37] = "RES_LNK_UPDSUBDTLS_ADDVWNOTES";
                strarrResourceId[38] = "RES_LNK_UPDSUBDTLS_ADDVWATTCHMNT";
                strarrResourceId[39] = "RES_MSG_MAINFRM_ALRT_CRFNOTCONF_I";
                strarrResourceId[40] = "RES_MSG_MAINFRM_ALRT_CRFNOTCONF_II";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["Subject"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();                
                lblHeading.Text = ViewState["Subject"].ToString() + " " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " - ";

                if (ViewState["SubjectID"].ToString() == "")
                {
                    lblSubject.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " : " + ViewState["ScreeningID"].ToString() + " | ";
                    lblInitials.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() +  " " + dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    lblSubject.Text = ViewState["Subject"].ToString() + " " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : " + ViewState["SubjectID"].ToString() + " | ";
                    lblInitials.Text = ViewState["Subject"].ToString() + " " + dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                }
                lblSubjectID.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblInitial.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " : " + ViewState["Initials"].ToString();                
                lblProperty.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblValue.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblSiteID.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblScreeningID.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();                    
                lblScreeningDate.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblEnrollmentDate.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdEditSiteID.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdScreeningID.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdSubjectID.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdInitials.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdScreeningDate.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdEnrollmentdate.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();

                lblEditedOld.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblEnterNew.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblReson.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();

                if (hinhSelectedVal.Value == "SITEID")
                {
                    lblResonHeading.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                }
                else if (hinhSelectedVal.Value == "SCREENINGID")
                {
                    lblResonHeading.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                }
                else if (hinhSelectedVal.Value == "SUBJECTID")
                {
                    lblResonHeading.Text = lblSubjectID.Text;
                }
                else if (hinhSelectedVal.Value == "INITIALS")
                {
                    lblResonHeading.Text = lblInitials.Text;
                }
                else if (hinhSelectedVal.Value == "SCREENINGDATE")
                {
                    lblResonHeading.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                }
                else if (hinhSelectedVal.Value == "ENROLLMENTDATE")
                {
                    lblResonHeading.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                }

                vsumMessage.HeaderText = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                cmdSites.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                hinhErrReason.Value = dtblResources.Rows[34]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[26]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString().Replace("1", ViewState["Subject"].ToString()) + "|" + dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[22]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[24]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[25]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[34]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[35]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                ViewState["ScreeningDateSameValue"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["EnrollmentDateSameValue"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["InitialsMandatory"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["InitialsSpecialCharacter"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["InitialsSameValue"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["Site"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["SiteSameValue"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                ViewState["ScreeningSameValue"] = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                ViewState["SubjectSameValue"] = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                ViewState["SiteNotConfigured"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                //ViewState["ReasonMandatory"] = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();    
                lnkNotes.Text = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                lnkAttachment.Text = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["SiteNotConfigured1"] = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                ViewState["SiteNotConfigured2"] = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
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
        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool blnUpdate = UpdateSubjectDetails();
            if (blnUpdate == true)
            {
                GetSubjectInfo(1);
                pnlReason.Visible = false;
            }
        }
        private bool UpdateSubjectDetails()
        {           
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;            
            
            string strDescription = string.Empty;
            string strInitials = string.Empty;
            
            string strNewVal = string.Empty;
            bool blnResult = false;
            bool blnReadConfig = false;
            try
            {
                lblStatusMsg.Text = "";
                objDBHelper = new DBHelper(strTrialName);
                bool blnValidate = ValidateSubjectDetails(objDBHelper, ref strSiteID, ref strInitials, ref strSiteIdentifier, ref strDescription);
                if (blnValidate == true)
                {
                    dconUpdate = objDBHelper.GetConnObject();
                    dtrUpdate = dconUpdate.BeginTransaction();
                    if (hinhSiteType.Value == "E")
                    {
                        blnReadConfig = GetConfigValues(objDBHelper, dtrUpdate);
                    }
                    else
                    {
                        blnReadConfig = true;
                    }
                    if (blnReadConfig == true)
                    {
                        #region "UPDATE CRFDATA"
                        if (hinhSelectedVal.Value != "SITEID")
                        {
                            if (hinhSelectedVal.Value == "SUBJECTINITIALS")
                            {
                                strQuery.Length = 0;
                                strQuery.Append("UPDATE CRFDATA SET " + hinhSelectedVal.Value + " = '" + strInitials + "' WHERE CRFOBJECTID='" + hinhCRFObjectID.Value + "'");
                            }
                            else
                            {
                                 strQuery.Length = 0;
                                 strQuery.Append("UPDATE CRFDATA SET " + hinhSelectedVal.Value + " = '" + txtEnterNewValue.Text + "' WHERE CRFOBJECTID='" + hinhCRFObjectID.Value + "'");                               
                            }
                        }
                        else
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CRFDATA SET " + hinhSelectedVal.Value + " = '" + strSiteID + "' WHERE CRFOBJECTID='" + hinhCRFObjectID.Value + "'");
                        }
                        int intCRFDATA = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        #endregion "UPDATE CRFDATA"

                        #region "UPDATE CRFDATAFORDEL"
                        if (hinhSelectedVal.Value != "SITEID")
                        {
                            if (hinhSelectedVal.Value == "SUBJECTINITIALS")
                            {
                                strQuery.Length = 0;
                                strQuery.Append("UPDATE CRFDATAFORDEL SET " + hinhSelectedVal.Value + " = '" + strInitials + "' WHERE CRFOBJECTID='" + hinhCRFObjectID.Value + "'");
                            }
                            else
                            {
                                strQuery.Length = 0;
                                strQuery.Append("UPDATE CRFDATAFORDEL SET " + hinhSelectedVal.Value + " = '" + txtEnterNewValue.Text + "' WHERE CRFOBJECTID='" + hinhCRFObjectID.Value + "'");
                            }
                        }
                        else
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CRFDATAFORDEL SET " + hinhSelectedVal.Value + " = '" + strSiteID + "' WHERE CRFOBJECTID='" + hinhCRFObjectID.Value + "'");
                        }
                        int intCRFDATAFORDEL = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        #endregion "UPDATE CRFDATA"

                        #region "INSERT INTO CRFAUDITTRIALS"
                        strQuery.Length = 0;
                        strQuery.Append("SELECT VERSIONID FROM CRFDATA WHERE CRFOBJECTID = '" + hinhCRFObjectID.Value + "' ");
                        string strVersionID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrUpdate));
                        if (hinhSelectedVal.Value != "SUBJECTINITIALS")
                        {

                            if (txtEnterNewValue.Text == "")
                            {
                                strNewVal = strSiteIdentifier;
                            }
                            else
                            {
                                strNewVal = txtEnterNewValue.Text;
                            }
                        }
                        else if (strInitials != "")
                        {
                            strNewVal = strInitials;
                        }

                        if (hinhSelectedVal.Value == "SCREENINGDATE")
                        {
                            lblEditedOldValue.Text = hinhScreeningDate.Value;
                        }
                        else if (hinhSelectedVal.Value == "ENROLLMENTDATE")
                        {
                            lblEditedOldValue.Text = hinhEnrollmentDate.Value;
                        }
                        AuditTrails objAuditTrails = new AuditTrails();
                        objAuditTrails.LogCRFAuditTrails(strTrialName, strLanguage, hinhCRFObjectID.Value, "", "", "", "", strVersionID, strLoginID, "M", "DeskTop", strNewVal, lblEditedOldValue.Text, strDescription, txtResonValue.Text, objDBHelper, dtrUpdate);
                        #endregion "INSERT INTO CRFAUDITTRIALS"
                        blnResult = true;
                        dtrUpdate.Commit(); 
                    }
                    else
                    {
                        blnResult = false;
                    }
                }
                else
                {
                    blnResult = false;
                }          
            }
            catch (Exception ExUpdateSubjectDetails)
            {
                if(dtrUpdate!=null)
                    dtrUpdate.Rollback();
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExUpdateSubjectDetails);                
            }
            finally
            {
                dtrUpdate = null;
                objDBHelper.GetConnObject().Close();
                if(objDBHelper!=null)
                    objDBHelper = null;               
            }
            return blnResult;
        }
        private bool ValidateSubjectDetails(DBHelper pobjDBHelper, ref string pstrSiteID, ref string pstrInitials,ref string pstrSiteIdentifier, ref string pstrDescription)
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblSites = null;
            bool blnReturn = true;
            try
            {
                lblStatusMsg.Text = "";               

                #region "SITEID"
                if (hinhSelectedVal.Value == "SITEID")
                {
                    pstrDescription = "RES_LBL_SITEASSIGNMENTMODIFIED";
                    if (hinhSiteIDs.Value == "")
                    {
                        if (ddlSiteList.Visible == true)
                        {
                            foreach (ListItem lstItem in ddlSiteList.Items)
                            {
                                if (lstItem.Selected == true)
                                {
                                    pstrSiteIdentifier = lstItem.Text;
                                    pstrSiteID = lstItem.Value;
                                }
                            }
                        }
                        else
                        {
                            strQuery.Length = 0;
                            strQuery.Append("SELECT COUNT(*) FROM SITE WHERE lower(SITEIDENTIFIER)=lower('" + txtEnterNewValue.Text + "')");
                            int intCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                            if (intCount == 0)
                            {
                                lblStatusMsg.Text = "";
                                lblStatusMsg.Text = ViewState["Site"].ToString();
                                blnReturn= false;
                            }
                            else
                            {
                                strQuery.Length = 0;
                                strQuery.Append("SELECT SITEID FROM SITE WHERE lower(SITEIDENTIFIER)=lower('" + txtEnterNewValue.Text + "')");
                                pstrSiteID = Convert.ToString(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                            }
                        }
                    }
                    else
                    {
                        pstrSiteID = hinhSiteIDs.Value;
                    }

                    if (lblEditedOldValue.Text.ToUpper() == txtEnterNewValue.Text.ToUpper() || lblEditedOldValue.Text.ToUpper() == pstrSiteIdentifier.ToUpper())
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["SiteSameValue"].ToString();
                        blnReturn = false;
                    }
                    strQuery.Length = 0;
                    strQuery.Append("SELECT CASE WHEN SITECRFVERSION IS NULL THEN 0 ELSE SITECRFVERSION END FROM SITE WHERE SITEID=" + pstrSiteID);
                    int intVersionID = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intVersionID == 0)
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["SiteNotConfigured1"].ToString() + " " + pstrSiteIdentifier + ViewState["SiteNotConfigured2"].ToString();
                        blnReturn = false;
                    }

                    strQuery.Length = 0;
                    strQuery.Append("SELECT SITECRFVERSION FROM SITE WHERE  SITEID IN('" + pstrSiteID + "','" + hinhOldSiteID.Value + "') GROUP BY SITECRFVERSION ");
                    dtblSites = new DataTable();
                    dtblSites = pobjDBHelper.FillDataTable(strQuery.ToString());

                    if (dtblSites.Rows.Count == 0)
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["SiteNotConfigured"].ToString();
                        blnReturn = false;
                    }

                }
                #endregion "SITEID"

                #region "SCREENINGID"
                if (hinhSelectedVal.Value == "SCREENINGID")
                {
                    pstrDescription = "RES_LBL_SCREENINGIDMODIFIED";
                    if (lblEditedOldValue.Text.ToUpper() == txtEnterNewValue.Text.ToUpper())
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["ScreeningSameValue"].ToString();
                        blnReturn = false;
                    }
                    else
                    {
                        strQuery.Length = 0;
                        strQuery.Append("Select Count(*) from CRFDATA WHERE " + hinhSelectedVal.Value + " = '" + txtEnterNewValue.Text + "'");
                        Int32 intScreenIdCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                        if (intScreenIdCount > 0)
                        {
                            blnReturn = false;
                            lblStatusMsg.Text = hinhSelectedVal.Value + " already exist";                         
                        }
                    }
                }
                #endregion "SCREENINGID"
                #region "SUBJECTID"
                if (hinhSelectedVal.Value == "SUBJECTID")
                {
                    pstrDescription = "RES_LBL_SUBJECTIDMODIFIED";
                    if (lblEditedOldValue.Text.ToUpper() == txtEnterNewValue.Text.ToUpper())
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["SubjectSameValue"].ToString().Replace("%%1%%", ViewState["Subject"].ToString());
                        blnReturn = false;
                    }
                    else
                    {
                        strQuery.Length = 0;
                        strQuery.Append("Select Count(*) from CRFDATA WHERE " + hinhSelectedVal.Value + " = '" + txtEnterNewValue.Text + "'");
                        Int32 intSubjectIdCount = Convert.ToInt32(pobjDBHelper.ExecuteScalar(strQuery.ToString()));
                        if (intSubjectIdCount > 0)
                        {
                            blnReturn = false;
                            lblStatusMsg.Text = hinhSelectedVal.Value + " already exist";
                        }
                    }
                }
                #endregion "SUBJECTID"

                var regexItem = new Regex("^[a-zA-Z0-9-]*$");

                #region "INITIALS"
                if (hinhSelectedVal.Value == "INITIALS")
                {
                    pstrDescription = "RES_LBL_SUBJECTINITIALSMODIFIED";
                    hinhSelectedVal.Value = "SUBJECTINITIALS";
                    pstrInitials = txtFirstInitial.Text + txtMiddleInitial.Text + txtLastInitial.Text;                    
                    if (txtFirstInitial.Text == "" || txtLastInitial.Text == "")
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["InitialsMandatory"].ToString();
                        blnReturn = false;
                    }
                    else if (!(regexItem.IsMatch(txtFirstInitial.Text)))   
                    {                          
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["InitialsSpecialCharacter"].ToString();
                        blnReturn = false;
                    }
                    else if (!(regexItem.IsMatch(txtMiddleInitial.Text)))
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["InitialsSpecialCharacter"].ToString();
                        blnReturn = false;
                    }
                    else if (!(regexItem.IsMatch(txtLastInitial.Text)))
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["InitialsSpecialCharacter"].ToString();
                        blnReturn = false;
                    }
                    else if (lblEditedOldValue.Text.ToUpper() == pstrInitials.ToUpper())
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["InitialsSameValue"].ToString();
                        blnReturn = false;
                    }
                }
                #endregion "INITIALS"

                #region "SCREENINGDATE"
                if (hinhSelectedVal.Value == "SCREENINGDATE")
                {
                    pstrDescription = "RES_LBL_SCREENINGDATEMODIFIED";
                    if (lblEditedOldValue.Text.ToUpper() == txtEnterNewValue.Text.ToUpper())
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["ScreeningDateSameValue"].ToString();
                        blnReturn = false;
                    }
                }
                #endregion "SCREENINGDATE"

                #region "ENROLLMENTDATE"
                if (hinhSelectedVal.Value == "ENROLLMENTDATE")
                {
                    pstrDescription = "RES_LBL_ENROLLMENTDATEMODIFIED";
                    if (lblEditedOldValue.Text.ToUpper() == txtEnterNewValue.Text.ToUpper())
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["EnrollmentDateSameValue"].ToString();
                        blnReturn = false;
                    }                    
                }
                #endregion "ENROLLMENTDATE"
            }
            catch (Exception ExValidateSubjectDetails)
            {
                AccLogHandler.LogException(strTrialName, ExValidateSubjectDetails);
            }
            finally
            {
                if(dtblSites!=null)
                    dtblSites.Dispose();
            }
            return blnReturn;
        }
        private bool GetConfigValues(DBHelper pobjDBHelper,IDbTransaction dtrUpdate)
        {            
            string strVal = string.Empty;
            string strAllowUserToChangeSubjectId = string.Empty;
            string strGenerateUniqueSeqForSite = string.Empty;
            string strAppendSiteId = string.Empty;
            string strFixedSubjectIdLength = string.Empty;
            string strAppendText = string.Empty;
            string strAppendTextDelimiter = string.Empty;
            string strScreeningDateFormat = string.Empty;
            string strNewSiteId = string.Empty;
            string strNewSiteIdentifier = string.Empty;
            string strNewSiteSubCount = string.Empty;
            string strOldSiteId = string.Empty;
            string strOldSiteIdentifier = string.Empty;
            string strOldSiteSubCount = string.Empty;
            string strNewSubjectId = string.Empty;
            string strNewScreeningID = string.Empty;
            string strOldSubjectId = string.Empty;
            string strOldScreeningID = string.Empty;
            string strSubIdTemp = string.Empty;            
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblSites = null;         
            bool blnreturn = false;            
            try
            {
                #region "Reads Value from Config File"
                Common objCommon = new Common();
                objCommon.GetInfoFromConfigFile(strTrialName, ref strVal);
                string[] strarrVal = strVal.Split('&');
                strAllowUserToChangeSubjectId = strarrVal[0];
                strGenerateUniqueSeqForSite = strarrVal[1];
                strAppendSiteId = strarrVal[2];
                strFixedSubjectIdLength = strarrVal[3];
                strAppendText = strarrVal[4];
                strAppendTextDelimiter = strarrVal[5];
                strScreeningDateFormat = strarrVal[6];
                bool blnFlag = false;
                
                if (strGenerateUniqueSeqForSite.ToUpper() == "NO" && strAppendSiteId.ToUpper() == "NO")
                {
                    blnFlag = false;
                }
                if (strGenerateUniqueSeqForSite.ToUpper() == "YES")
                {
                    blnFlag = true;
                }
                if (strGenerateUniqueSeqForSite.ToUpper() == "NO" && strAppendSiteId.ToUpper() == "YES")
                {
                    blnFlag = true;
                }
                string strSites = string.Empty;
                string strSitesVal = string.Empty;

                Site objSite = new Site();
                Subject objSubject = new Subject();
                if (blnFlag && hinhSelectedVal.Value == "SITEID")
                {
                    dtblSites = new DataTable();  
                    dtblSites = objSite.GetSitesForSiteType(strTrialName, strLoginID, hinhSiteType.Value, ref intTotalRecords);
                    for (int i = 0; i < dtblSites.Rows.Count; i++)
                    {
                        strSites = strSites + dtblSites.Rows[i]["SITEID"].ToString() + ",";
                    }
                    strSites = strSites.TrimEnd(',');

                    if (blnFlag == true)
                    {
                        objSubject.GetMaxSubjectIdSeqForSites(strTrialName, strSites, strAppendTextDelimiter, ref strSitesVal);
                    }
                    else
                    {
                        objSubject.GetSubjectsCountForSites(strTrialName, strSites, ref strSitesVal);
                    }

                    string[] arrSites;
                    arrSites = strSitesVal.Split('~');

                    for (int iter = 0; iter < arrSites.Length; iter++)
                    {
                        string[] arrSiteDetails = arrSites[iter].Split(':');
                        if (txtEnterNewValue.Text != "")
                        {
                            if (arrSiteDetails[1] == txtEnterNewValue.Text)
                            {
                                strNewSiteId = arrSiteDetails[0];
                                strNewSiteIdentifier = arrSiteDetails[1];
                                strNewSiteSubCount = arrSiteDetails[2];
                            }
                        }
                        else
                        {
                            if (arrSiteDetails[0] == strSiteID)
                            {
                                strNewSiteId = arrSiteDetails[0];
                                strNewSiteIdentifier = arrSiteDetails[1];
                                strNewSiteSubCount = arrSiteDetails[2];
                            }
                        }

                        if (arrSiteDetails[1] == lblEditedOldValue.Text)
                        {
                            strOldSiteId = arrSiteDetails[0];
                            strOldSiteIdentifier = arrSiteDetails[1];
                            strOldSiteSubCount = arrSiteDetails[2];
                        }
                    }

                    if (strNewSiteId == "")
                    {
                        strNewSiteId = txtEnterNewValue.Text;
                        strNewSiteIdentifier = txtEnterNewValue.Text;
                        strNewSiteSubCount = "1";
                    }
                    if (strGenerateUniqueSeqForSite.ToUpper() == "YES")
                    {
                        strAppendSiteId = "YES";
                    }

                    if (strAppendSiteId.ToUpper() == "YES")
                    {
                        strNewScreeningID = strNewSiteIdentifier;

                        //if (strAppendText != "")
                        //{
                            if (strAppendTextDelimiter != "")
                            {
                                strNewScreeningID = strNewScreeningID + strAppendTextDelimiter;
                            }
                        //}

                        if (strFixedSubjectIdLength != "-1" && strFixedSubjectIdLength != "" && strFixedSubjectIdLength != "0")
                        {
                            int intCount;
                            int intSubLength = strNewSiteSubCount.Length;
                            intCount = Convert.ToInt32(strFixedSubjectIdLength) - intSubLength;
                            for (int intIndex = 0; intIndex < intCount; intIndex++)
                            {
                                strSubIdTemp = strSubIdTemp + "0";
                            }
                        }
                        strNewScreeningID = strNewScreeningID + strSubIdTemp + strNewSiteSubCount;
                        if (lblEditedOldValue.Text == "")
                        {
                            strNewSubjectId = "";
                        }
                        else
                        {
                            strNewSubjectId = strNewScreeningID;
                        }
                    }
                    if (hinhSiteType.Value == "E")
                    {
                        if (strNewSubjectId == "")
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CRFDATA SET SCREENINGID ='" + strNewScreeningID + "' WHERE CRFOBJECTID= '" + hinhCRFObjectID.Value + "'");
                            int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CRFDATAFORDEL SET SCREENINGID ='" + strNewScreeningID + "' WHERE CRFOBJECTID= '" + hinhCRFObjectID.Value + "'");
                            int intResult1 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                        else
                        {
                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CRFDATA SET SUBJECTID ='" + strNewSubjectId + "', SCREENINGID = '" + strNewScreeningID + "' WHERE CRFOBJECTID= '" + hinhCRFObjectID.Value + "'");
                            int intResult = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                            strQuery.Length = 0;
                            strQuery.Append("UPDATE CRFDATAFORDEL SET SUBJECTID ='" + strNewSubjectId + "', SCREENINGID = '" + strNewScreeningID + "' WHERE CRFOBJECTID= '" + hinhCRFObjectID.Value + "'");
                            int intResult2 = pobjDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                        }
                    }
                }
                #endregion "Reads Value from Config File"
                blnreturn = true;
            }
            catch (Exception ExGetConfigValues)
            {
                blnreturn = false;
                AccLogHandler.LogException(strTrialName, ExGetConfigValues);
            }
            finally
            {
                if(dtblSites!=null)
                    dtblSites.Dispose();                
            }
            return blnreturn;
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            pnlReason.Visible = false;
        }
    }
}