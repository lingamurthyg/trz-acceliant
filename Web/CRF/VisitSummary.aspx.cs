/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Subjects
File Name : VisitSummary.aspx.cs
Type : User Interface 
Description : This class is used to display the Visit Summary
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Jun-2013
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
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Data;
using Acceliant.EventHandler;

namespace Acceliant.CRF
{
    public partial class VisitSummary : System.Web.UI.Page
    {

        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strVisitAttachment = string.Empty;
        string strVisitNotes = string.Empty;
        string strClientID = string.Empty;
        public string strLockUnLockPermission = string.Empty;
        public string strFreezeUnFreezePermission = string.Empty;
        public string strDeleteVisitPermission = string.Empty;
        public string strCancelUnCancelPermission = string.Empty;
        public string strCRFLockStatus = string.Empty;
        public string strVisitLockStatus = string.Empty;
        public string strCRFFreezeStatus = string.Empty;
        public string strVisitFreezeStatus = string.Empty;
        public string strSiteType = string.Empty;
        public string strGlobalUpdateStatus = string.Empty;
        string strSectionIdList = string.Empty;
        public string strCodingStatus = string.Empty;
        public string strVisitStatus = string.Empty;
        public string strMsgCancelVisit = string.Empty;
        public string strMsgAlert = string.Empty;
        public string strPassStatus = string.Empty;
        public DataTable dtblEsignRevoke = null;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                Localization();
                if (!IsPostBack)
                {
                    GetVisitSummaryDetails(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString());
                    GetVisitNotesAttachments(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString());
                    GetSectionDetails(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), Convert.ToString(Session["TrialType"]));
                }
                strClientID = Convert.ToString(Session["ClientID"]);
                GetGlobalUpdateAndLockStatus();
                SetOperations();
                GetPermissions();
                if (ViewState["EsignRevoke"].ToString() == "1")
                {
                    VisitLevelEsignRevoke();
                }
                Subject objSubject = new Subject();
                DataTable dtSubject = objSubject.GetSubjectinfo(strTrialName, ViewState["CRFOBJECTID"].ToString());
                string pstrSiteID = dtSubject.Rows[0]["SITEID"].ToString();
                Site objSite = new Site();
                DataTable dtblSite = objSite.GetSiteInfo(strTrialName, pstrSiteID);
                ViewState["SITETYPE"] = dtblSite.Rows[0]["SITETYPE"].ToString().Trim();
                ViewState["SITESTATUS"] = dtblSite.Rows[0]["STATUS"].ToString().Trim();
                lkbVisitNotes.Attributes.Add("onclick", "javascript:return OpenNotes('Visit','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','" + ViewState["VISITLOCKSTATUS"].ToString() + "','" + ViewState["VISITFREEZESTATUS"].ToString() + "','" + ViewState["SUBJECTINITIAL"].ToString() + "','','" + ViewState["VISITID"].ToString() + "','" + ViewState["CURRENTVISITSTATUS"].ToString() + "','" + ViewState["CANNOTADDNOTES"].ToString() + "','','" + ViewState["FORMFLOW"].ToString() + "','')");
                lkbVisitAttachment.Attributes.Add("onclick", "javascript:return OpenAttachments('Visit','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','" + ViewState["VISITLOCKSTATUS"].ToString() + "','" + ViewState["VISITFREEZESTATUS"].ToString() + "','" + ViewState["SUBJECTINITIAL"].ToString() + "','','" + ViewState["VISITID"].ToString() + "','" + ViewState["CURRENTVISITSTATUS"].ToString() + "','" + ViewState["CANNOTATTACH"].ToString() + "','','" + ViewState["FORMFLOW"].ToString() + "','')");
                cmdLock.Attributes.Add("onclick", "javascript:return OpenLockUnLock('Visit','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','L','" + ViewState["SUBJECTINITIAL"].ToString() + "','','" + ViewState["SITETYPE"].ToString() + "','','" + ViewState["VISITID"].ToString() + "','','','','','')");
                cmdUnLock.Attributes.Add("onclick", "javascript:return OpenLockUnLock('Visit','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','U','" + ViewState["SUBJECTINITIAL"].ToString() + "','','" + ViewState["SITETYPE"].ToString() + "','','" + ViewState["VISITID"].ToString() + "','','','','','')");
                cmdFreeze.Attributes.Add("onclick", "javascript:return OpenFreezeUnFreeze('Visit','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','Z','" + ViewState["SUBJECTINITIAL"].ToString() + "','','" + ViewState["SITETYPE"].ToString() + "','','" + ViewState["VISITID"].ToString() + "','','','','','')");
                cmdUnFreeze.Attributes.Add("onclick", "javascript:return OpenFreezeUnFreeze('Visit','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','X','" + ViewState["SUBJECTINITIAL"].ToString() + "','','" + ViewState["SITETYPE"].ToString() + "','','" + ViewState["VISITID"].ToString() + "','','','','','')");
                cmdDelete.Attributes.Add("onclick", "javascript:return DeleteVisit('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','" + strCRFLockStatus + "','" + strCRFFreezeStatus + "','" + ViewState["SUBJECTINITIAL"].ToString() + "','" + strSiteType + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["DELETEERRMSG"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "')");
                cmdCancel.Attributes.Add("onclick", "javascript:return CancelVisit('" + ViewState["CURRENTVISITSTATUS"].ToString() + "')");
                cmdUncancel.Attributes.Add("onclick", "javascript:return CancelVisit('" + ViewState["CURRENTVISITSTATUS"].ToString() + "')");
                imbAuditTrail.ImageUrl = "~/Images/Audit.png";
                string strURL = @"VisitSecAuditTrail.aspx?FROMPAGE=VisitSummary&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VISITID=" + ViewState["VISITID"].ToString();
                imbAuditTrail.Attributes.Add("onclick", "return OpenSectionAuditTrialPage('" + strURL + "')");             
                if (dtSubject.Rows.Count > 0)
                {
                    if (Convert.ToString(dtSubject.Rows[0]["SUBJECTSTATUS"]) == "C")
                    {
                        cmdCancel.Visible = false;
                        cmdUncancel.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        private void SetOperations()
        {
            try
            {
                cmdCancel.Visible = false;
                cmdDelete.Visible = false;
                cmdLock.Visible = false;
                cmdUnLock.Visible = false;
                cmdFreeze.Visible = false;
                cmdUnFreeze.Visible = false;
                cmdUncancel.Visible = false;

                switch (Convert.ToString(ViewState["CURRENTVISITSTATUS"]))
                {
                    case "Incomplete":
                        if (Convert.ToString(ViewState["ONESECSUBMITTED"]) != "Yes")
                        {
                            cmdCancel.Visible = true;
                        }
                        else
                        {
                            if (Convert.ToString(ViewState["ALLSECSUBMITTED"]) != "No")
                            {
                                cmdLock.Visible = true;
                                cmdFreeze.Visible = true;
                                cmdDelete.Visible = true;
                                imbAuditTrail.Visible = true; 
                            }
                        }
                        break;
                    case "Cancelled":
                        if (Convert.ToString(ViewState["VISITLOCKSTATUS"]) == "L" || Convert.ToString(ViewState["VISITFREEZESTATUS"]) == "Z")
                        {
                            cmdUncancel.Visible = false;
                        }
                        else
                        {
                            cmdUncancel.Visible = true;
                        }
                        break;                    
                    case "Submitted":
                        cmdFreeze.Visible = true;
                        cmdLock.Visible = true;
                        cmdDelete.Visible = true;
                        imbAuditTrail.Visible = true;
                        break;
                }
                if (Convert.ToString(ViewState["FREEZESTATUS"]).Trim().ToUpper() == "FROZEN")
                {
                    cmdUnFreeze.Visible = true;
                    cmdFreeze.Visible = false;
                    cmdDelete.Visible = false;
                    imbAuditTrail.Visible = true;
                }
                if (ViewState["LOCKSTATUS"].ToString().ToUpper() == "LOCKED")
                {
                    cmdUnLock.Visible = true;
                    cmdLock.Visible = false;
                    cmdFreeze.Visible = false;
                    cmdUnFreeze.Visible = false;
                    cmdDelete.Visible = false;
                    imbAuditTrail.Visible = true;
                    ViewState["VISITLOCKSTATUS"] = "L";
                }
                else
                {
                    ViewState["VISITLOCKSTATUS"] = "U";
                    imbAuditTrail.Visible = false;
                }

                if (Convert.ToString(ViewState["ONESECSUBMITTED"]) == "Yes")
                {
                    imbAuditTrail.Visible = true;
                }

                string strSQL = "";
                DBHelper objDBHelper = new DBHelper(strTrialName);
                strSQL = " SELECT COUNT(ESIGSTATUS) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + ViewState["CRFOBJECTID"].ToString() + "' AND VISITID='" + ViewState["VISITID"].ToString() + "' AND (ESIGSTATUS='RQ' OR ESIGSTATUS='IV')";
                int intESignCount = Convert.ToInt16(objDBHelper.ExecuteScalar(strSQL));
                if (intESignCount > 0)
                {
                    cmdLock.Visible = false;
                    cmdUnLock.Visible = false;
                    cmdFreeze.Visible = false;
                    cmdUnFreeze.Visible = false;
                }
                if(Convert.ToString(ViewState["DisableDeleteforSigned"])=="1")
                {
                    cmdDelete.Visible = false;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }


        #region GetPermissions
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description   : This Method is used to get permission for the users to view reports
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = null;
            Role objRole = null;
            int intRoleId = -1;
            try
            {
                dtblRole = new DataTable();
                objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);

                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2107,2109,2112,2104,2105,2122,2201,2114");
                if (dtblRole.Rows.Count > 0)
                {
                    strCancelUnCancelPermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strDeleteVisitPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strLockUnLockPermission = dtblRole.Rows[2]["PERMISSION"].ToString();

                    ViewState["CancelUnCancel"] = strCancelUnCancelPermission;
                    ViewState["Delete"] = strDeleteVisitPermission;
                    ViewState["LockUnLock"] = strLockUnLockPermission;
                    ViewState["ViewNotes"] = dtblRole.Rows[3]["PERMISSION"].ToString();
                    ViewState["ViewAttachments"] = dtblRole.Rows[4]["PERMISSION"].ToString();
                    strFreezeUnFreezePermission = dtblRole.Rows[5]["PERMISSION"].ToString();
                    ViewState["FreezeUnFreeze"] = strFreezeUnFreezePermission;
                    ViewState["ImgAuditTrial"] = dtblRole.Rows[6]["PERMISSION"].ToString();
                    ViewState["EsignRevoke"] = dtblRole.Rows[7]["PERMISSION"].ToString();


                    if (ViewState["CancelUnCancel"].ToString() != "1")
                    {
                        cmdCancel.Visible = false;
                        cmdUncancel.Visible = false;
                    }

                    if (ViewState["FreezeUnFreeze"].ToString() != "1")
                    {
                        cmdFreeze.Visible = false;
                        cmdUnFreeze.Visible = false;
                    }
                    if (ViewState["LockUnLock"].ToString() != "1")
                    {
                        cmdLock.Visible = false;
                        cmdUnLock.Visible = false;                 
                    }
                    
                    if (ViewState["ViewNotes"].ToString() != "1")
                    {
                        lkbVisitNotes.Visible = false;
                    }
                    if (ViewState["ViewAttachments"].ToString() != "1")
                    {
                        lkbVisitAttachment.Visible = false;
                    }

                    if (ViewState["Delete"].ToString() != "1")
                    {
                        cmdDelete.Visible = false;
                    }
                    if (ViewState["ImgAuditTrial"].ToString() != "1")
                    {
                        imbAuditTrail.Visible = false;
                    }
                    if (ViewState["EsignRevoke"].ToString() == "1")
                    {
                        pnlSignRevoke.Visible = true;
                    }
                }
            }
            catch (Exception exGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, exGetPermissions);
            }
            finally
            {
                if (objRole != null)
                {
                    objRole = null;
                }
                if (dtblRole != null)
                {
                    dtblRole.Dispose();
                }

            }
        }
        #endregion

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
            try
            {
                pnlSignRevoke.Visible = false;
                btnEsign.Visible = false;
                btnRevoke.Visible = false;
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request.QueryString["CRFOBJECTID"] != null)
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VISITID"] != null)
                   ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                if (Request.QueryString["SECTIONID"] != null)
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                if (Request.QueryString["SECTIONNAME"] != null)
                    ViewState["SECTIONNAME"] = Request.QueryString["SECTIONNAME"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();
                if (Request.QueryString["SITETYPE"] != null)
                    ViewState["SITETYPE"] = Request.QueryString["SITETYPE"].ToString();
                if (Request.QueryString["FORMFLOWAPPLICABLE"] != null)
                    ViewState["FORMFLOW"] = Convert.ToInt16(Request.QueryString["FORMFLOWAPPLICABLE"].ToString());
                
                strSiteType = ViewState["SITETYPE"].ToString();
                if (Convert.ToString(ViewState["CancelUnCancel"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strCancelUnCancelPermission = ViewState["CancelUnCancel"].ToString();
                    strDeleteVisitPermission = ViewState["Delete"].ToString();
                    strLockUnLockPermission = ViewState["LockUnLock"].ToString();
                    strFreezeUnFreezePermission = ViewState["FreezeUnFreeze"].ToString();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }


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
                string[] strarrResourceId = new string[81];
                strarrResourceId[0] = "RES_LBL_VISSUM_PAGE_HEADER";
                strarrResourceId[1] = "RES_BTN_SUBJECTID";
                strarrResourceId[2] = "RES_LBL_INITIALS";
                strarrResourceId[3] = "RES_LBL_STATUS";
                strarrResourceId[4] = "RES_LBL_RADIOYES";
                strarrResourceId[5] = "RES_LBL_RADIONO";
                strarrResourceId[6] = "RES_LNK_VISSUM_CANVIST";
                strarrResourceId[7] = "RES_LNK_VISSUM_UNCANVIST";
                strarrResourceId[8] = "RES_LBL_ATTACHMENTS";
                strarrResourceId[9] = "RES_LBL_NOTES";
                strarrResourceId[10] = "RES_LNK_VISSUM_LCKVIST";
                strarrResourceId[11] = "RES_LBL_UNLOCKVISIT";
                strarrResourceId[12] = "RES_BTN_DELETE";
                strarrResourceId[13] = "RES_MSG_VISSUM_VISUNLOCK";
                strarrResourceId[14] = "RES_MSG_VISSUM_VISNOLOCK";
                strarrResourceId[15] = "RES_MSG_VISSUM_NPPRFRM";
                strarrResourceId[16] = "RES_MSG_VISSUM_SECSUB";
                strarrResourceId[17] = "RES_MSG_VISSUM_ELESGND";
                strarrResourceId[18] = "RES_MSG_VISSUM_GLBUPDT";
                strarrResourceId[19] = "RES_MSG_VISSUM_ADJD";
                strarrResourceId[20] = "RES_MSG_NOREQUIREDPRIVILEGE";
                strarrResourceId[21] = "RES_MSG_CANCELVISIT";
                strarrResourceId[22] = "RES_MSG_VISSUM_SECUNLOCK";
                strarrResourceId[23] = "RES_MSG_VISSUM_SECELESGND";
                strarrResourceId[24] = "RES_MSG_VISSUM_VSIDEL";
                strarrResourceId[25] = "RES_BTN_UNDELETE";
                strarrResourceId[26] = "RES_MSG_VISSUM_VSIDEL";
                strarrResourceId[27] = "RES_MSG_VISSUM_CDPROCS";
                strarrResourceId[28] = "RES_MSG_VISSUM_VISLCKD";
                strarrResourceId[29] = "RES_MSG_VISSUM_VISSECLCKD";
                strarrResourceId[30] = "RES_SUBUNDEL_ALRT_FLDLOCKED";
                strarrResourceId[31] = "RES_MSG_VISSUM_GLBUPDTUNDEL";
                strarrResourceId[32] = "RES_MSG_VISSUM_VSIDELADJ";
                strarrResourceId[33] = "RES_MSG_VISSUM_VSINOUNDEL";
                strarrResourceId[34] = "RES_MSG_VISSUM_VSINOUNDELSECLCKD";
                strarrResourceId[35] = "RES_SUBUNDEL_ALRT_FLDLOCKED";
                strarrResourceId[36] = "RES_MSG_VISSUM_VISINCMPLTE";
                strarrResourceId[37] = "RES_LBL_UNCANCELLEDVISIT";
                strarrResourceId[38] = "RES_LBL_CANCELLEDVISIT1";
                strarrResourceId[39] = "RES_MSG_VISSUM_VISNOADDATT";
                strarrResourceId[40] = "RES_MSG_VISSUM_VISNOADD";
                strarrResourceId[41] = "RES_LBL_SECTIONS";
                strarrResourceId[42] = "RES_LBL_STATUS";
                strarrResourceId[43] = "RES_LBL_OUTSTANDINGQUERIES";
                strarrResourceId[44] = "RES_MSG_VISSUM_VISNOADDSEC";
                strarrResourceId[45] = "RES_MSG_VISSUM_VISNOATTSEC";
                strarrResourceId[46] = "RES_MSG_CANNOTLOCKSECTIONSECTIONSUBMITTED";
                strarrResourceId[47] = "RES_MSG_UNCANCELVISIT";

                strarrResourceId[48] = "RES_MSG_CANNOTLOCKSECTIONCODINGPROGRESS";
                strarrResourceId[49] = "RES_MSG_CANNOTLOCKSECTIONSECTIONDELETED";
                strarrResourceId[50] = "RES_MSG_CANNOTLOCKSECTIONVISITCANCELLED";
                strarrResourceId[51] = "RES_MSG_CANNOTLOCKSECTIONSECTIONSUBMITTED";
                strarrResourceId[52] = "RES_MSG_CANNOTLOCKSECTIONESIGNED";
                strarrResourceId[53] = "RES_MSG_CANNOTLOCKSECTIONPARTOFGLOBALUPDATE";
                strarrResourceId[54] = "RES_MSG_VISSUM_VISFROZE";
                strarrResourceId[55] = "RES_MSG_VISSUM_VISSECFROZE";
                strarrResourceId[56] = "RES_SUBUNDEL_ALRT_FLDFROZE";
                strarrResourceId[57] = "RES_MSG_CANNOTFRZSECTIONCODINGPROGRESS";
                strarrResourceId[58] = "RES_MSG_CANNOTFRZSECTIONSECTIONDELETED";
                strarrResourceId[59] = "RES_MSG_CANNOTFRZSECTIONVISITCANCELLED";
                strarrResourceId[60] = "RES_MSG_CANNOTFRZSECTIONSECTIONSUBMITTED";
                strarrResourceId[61] = "RES_MSG_CANNOTFRZSECTIONESIGNED";
                strarrResourceId[62] = "RES_MSG_CANNOTFRZSECTIONPARTOFGLOBALUPDATE";
                strarrResourceId[63] = "RES_FRZUNFREEZE_FREEZE";
                strarrResourceId[64] = "RES_LBL_UNFREEZE";
                strarrResourceId[65] = "RES_MSG_VISSUM_FRZELESGND";
                strarrResourceId[66] = "RES_MSG_CLOSEDSITE";
                strarrResourceId[67] = "RES_MSG_ESIGN_INVALIDLOGIN";
                strarrResourceId[68] = "RES_MSG_ESIGN_INVLDENTRY";
                strarrResourceId[69] = "RES_MSG_LOGINISSUSPENDED";
                strarrResourceId[70] = "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS";
                strarrResourceId[71] = "RES_MSG_ACCOUNTNOTVALID";
                strarrResourceId[72] = "RES_LBL_SECTIONSIGNED";
                strarrResourceId[73] = "RES_MSG_LOGINIDEMPTY";
                strarrResourceId[74] = "RES_MSG_PASSWORDCANNOTBEEMPTY";
                strarrResourceId[75] = "RES_LBL_LOGINIDWITHSPACE";
                strarrResourceId[76] = "RES_LBL_PASSWORDSMALL";
                strarrResourceId[77] = "RES_LBL_ESIGNREVOKE";
                strarrResourceId[78] = "RES_LBL_ESIGN";
                strarrResourceId[79] = "RES_LBL_REVOKE";
                strarrResourceId[80] = "RES_MSG_AUDITLOGMSGSECTIONREVOKE";
                
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                strMsgCancelVisit = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                strMsgAlert = dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[47]["RESOURCEVALUE"].ToString();
                lblVisitSummaryHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString()+" : ";
                lblSubjectId.Text = "| " + dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " : ";
                lblInitials.Text = "| " + dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " : ";
                lblStatus.Text = "| " + dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : ";
                strVisitAttachment = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                strVisitNotes = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["Yes"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["No"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdUncancel.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdLock.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                cmdUnLock.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                btnEsign.Text = dtblResources.Rows[78]["RESOURCEVALUE"].ToString();
                btnRevoke.Text = dtblResources.Rows[79]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[13]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[17]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[13]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[65]["RESOURCEVALUE"].ToString();
                ViewState["SECTIONLOCKERRMSG"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[48]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[49]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[50]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[51]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[52]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[53]["RESOURCEVALUE"].ToString();
                ViewState["SECTIONFRZERRMSG"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[57]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[58]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[59]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[60]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[61]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[62]["RESOURCEVALUE"].ToString();
                ViewState["DELETEERRMSG"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[27]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[28]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[29]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[30]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[31]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[32]["RESOURCEVALUE"].ToString()+ "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["DELETEERRMSG"] = Convert.ToString(ViewState["DELETEERRMSG"]) + "|" + dtblResources.Rows[54]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[55]["RESOURCEVALUE"].ToString();
                ViewState["UNDELETEERRMSG"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[34]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[35]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[36]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["UNDELETEERRMSG"] = Convert.ToString(ViewState["UNDELETEERRMSG"]) + "|" + dtblResources.Rows[56]["RESOURCEVALUE"].ToString();
                ViewState["UNCANCELLEDVISIT"] = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["CANCELLEDVISIT"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                dbgVisitSummary.Columns[0].HeaderText = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                dbgVisitSummary.Columns[1].HeaderText = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                dbgVisitSummary.Columns[2].HeaderText = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                ViewState["CANNOTATTACH"] = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                ViewState["CANNOTADDNOTES"] = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();

                ViewState["VISNOADDSEC"] = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();
                ViewState["VISNOATTSEC"] = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                ViewState["ANNOTLOCKSECTIONSECTIONSUBMITTED"] = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
                cmdFreeze.Text = dtblResources.Rows[63]["RESOURCEVALUE"].ToString();
                cmdUnFreeze.Text = dtblResources.Rows[64]["RESOURCEVALUE"].ToString();
                ViewState["SITECLOSEDMSG"] = dtblResources.Rows[66]["RESOURCEVALUE"].ToString();

                ViewState["VALIDUSERLOGIN"] = dtblResources.Rows[67]["RESOURCEVALUE"].ToString();
                ViewState["INVALIDUSER"] = dtblResources.Rows[68]["RESOURCEVALUE"].ToString();
                ViewState["LOGINISSUSPENDED"] = dtblResources.Rows[69]["RESOURCEVALUE"].ToString();
                ViewState["USERLOGINSUSPENDED"] = dtblResources.Rows[70]["RESOURCEVALUE"].ToString();
                ViewState["ACCOUNTNOTVALID"] = dtblResources.Rows[71]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGSECTION"] = dtblResources.Rows[72]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGSECTIONREVOKE"] = dtblResources.Rows[80]["RESOURCEVALUE"].ToString();
                ViewState["ESIGNLOGINIDMSG"] = dtblResources.Rows[73]["RESOURCEVALUE"].ToString();
                ViewState["ESIGNPASSWORDMSG"] = dtblResources.Rows[74]["RESOURCEVALUE"].ToString();
                lblLoginId.Text = dtblResources.Rows[75]["RESOURCEVALUE"].ToString();
                lblPassword.Text = dtblResources.Rows[76]["RESOURCEVALUE"].ToString();
                lblEsignHeading.Text = dtblResources.Rows[77]["RESOURCEVALUE"].ToString();

                txtUsername.Attributes.Add("placeholder", lblLoginId.Text.ToString());
                txtPassword.Attributes.Add("placeholder", lblPassword.Text.ToString());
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


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitNotesAttachments
        Description   : This method is used to get the Visit Notes and Attachment
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pstrCRFObjectID,pstrVisitID
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetVisitNotesAttachments(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID)
        {
            string strSQL = string.Empty;
            int intNotesCount = 0;
            int intAttachCount = 0;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strSQL = "SELECT COUNT(*) FROM VISITNOTES WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID;
                intNotesCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                strSQL = "SELECT COUNT(*) FROM VISITATTACHMENTS WHERE CRFOBJECTID = " + pstrCRFObjectID + " AND VISITID = " + pstrVisitID;
                intAttachCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                lkbVisitNotes.Text = ViewState["DBVISITNAME"].ToString() + " " + strVisitNotes + "(" + intNotesCount + ")";
                lkbVisitAttachment.Text = ViewState["DBVISITNAME"].ToString() + " " + strVisitAttachment + "(" + intAttachCount + ")";

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }


        /*
      --------------------------------------------------------------------------------------------------------------------------------
      Function Name : GetGlobalUpdateAndLockStatus
      Description   : This method is used to get the global update status and lock status of subject and visit
      Author        : R.SaravanaPerumal
      Arguments     : N/A
      Returns       : N/A
      --------------------------------------------------------------------------------------------------------------------------------
      */
        private void GetGlobalUpdateAndLockStatus()
        {
            string strSQL = string.Empty;
            int intCodingCount = 0;
            DBHelper objDBHelper = null;
            DataTable dtblVisit = null;
            CoreLibrary.GlobalUpdate objGlobalUpdate = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dtblVisit = new DataTable();
                objGlobalUpdate = new CoreLibrary.GlobalUpdate();
                strSQL = "SELECT LOCKSTATUS FROM CRFDATA WHERE CRFOBJECTID = " + ViewState["CRFOBJECTID"].ToString();
                strCRFLockStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                ViewState["CRFLOCKSTATUS"] = strCRFLockStatus;
                strSQL = "SELECT FREEZESTATUS FROM CRFDATA WHERE CRFOBJECTID = " + ViewState["CRFOBJECTID"].ToString();
                strCRFFreezeStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                ViewState["CRFFREEZESTATUS"] = strCRFFreezeStatus;

                strSQL = "SELECT LOCKSTATUS,FREEZESTATUS,STATUS FROM CRFVISITS WHERE CRFOBJECTID = " + ViewState["CRFOBJECTID"].ToString() + " AND VISITID = " + ViewState["VISITID"].ToString();
                dtblVisit = objDBHelper.FillDataTable(strSQL);
                if (dtblVisit.Rows.Count > 0)
                {
                    strVisitLockStatus = dtblVisit.Rows[0]["LOCKSTATUS"].ToString();
                    ViewState["VISITLOCKSTATUS"] = strVisitLockStatus;
                    strVisitFreezeStatus = dtblVisit.Rows[0]["FREEZESTATUS"].ToString();
                    ViewState["VISITFREEZESTATUS"] = strVisitFreezeStatus;
                    strVisitStatus = dtblVisit.Rows[0]["STATUS"].ToString();
                    ViewState["VISITSTATUS"] = strVisitStatus;
                }
                
                if (strVisitLockStatus == "L" || strVisitLockStatus == "O")
                {
                    cmdUnLock.Visible = false;
                    cmdLock.Visible = true;
                }
                else
                {
                    cmdFreeze.Visible = false;
                    cmdUnFreeze.Visible = false;
                    cmdLock.Visible = false;
                    cmdUnLock.Visible = true;
                }
                
                if (ViewState["CancelUnCancel"].ToString() == "1")
                {
                    if (strVisitFreezeStatus == "X")
                    {
                        cmdUncancel.Visible = true;
                        cmdCancel.Visible = false;
                    }
                    else
                    {
                        cmdCancel.Visible = true;
                        cmdUncancel.Visible = false;
                    }
                    if (strVisitLockStatus == "A")
                    {
                        cmdUncancel.Visible = true;
                        cmdCancel.Visible = false;
                    }
                    else
                    {
                        cmdCancel.Visible = true;
                        cmdUncancel.Visible = false;
                    }
                }
                else
                {
                    cmdCancel.Visible = false;
                    cmdUncancel.Visible = false;
                }
                objGlobalUpdate.CheckGlobalUpdate(strTrialName, ViewState["CRFOBJECTID"].ToString(),ViewState["VISITID"].ToString(), "", "", "1", ref strGlobalUpdateStatus);
                strSQL = "SELECT COUNT(*) FROM TERMVALUE A, TBLJOBLIST B WHERE CRFOBJECTID='" + ViewState["CRFOBJECTID"].ToString() + "' AND VISITID = '" +ViewState["VISITID"].ToString() + "' AND SECTIONID IN(" + ViewState["SECTIONIDLIST"].ToString() + ") AND A.JOBID=B.JOBID AND B.JOBSTATUS<>'COMPLETED'";
                intCodingCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intCodingCount > 0)
                    strCodingStatus = "True";
                else
                    strCodingStatus = "False";

                strSQL = "";
                strSQL = "SELECT COUNT(*) FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + ViewState["CRFOBJECTID"].ToString() + "' AND VISITID = '" + ViewState["VISITID"].ToString() + "' AND PASSSTATUS='T'";
                strPassStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                ViewState["GLOBALUPDATE"] = strGlobalUpdateStatus;
                ViewState["CODINGSTATUS"] = strCodingStatus;               

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblVisit != null)
                {
                    dtblVisit.Dispose();
                }
                if (objGlobalUpdate != null)
                {
                    objGlobalUpdate = null;
                }
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetVisitSummaryDetails
        Description   : This method is used to load Visit summary details
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pintCRFObjectID,pintVisitID
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetVisitSummaryDetails(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID)
        {
            DataTable dtblVisit = null;
            VisitManagement objVisit = null;
            
            try
            {
                dtblVisit = new DataTable();
                objVisit = new VisitManagement();
                dtblVisit = objVisit.GetVisitInfo(strTrialName, pstrCRFObjectID, pstrVisitID);
                if (dtblVisit.Rows.Count > 0)
                {
                    lblVisitName.Text = dtblVisit.Rows[0]["VISITNAME"].ToString();
                    ViewState["DBVISITNAME"] = dtblVisit.Rows[0]["VISITNAME"].ToString();
                    lblDBSubjectID.Text = dtblVisit.Rows[0]["SUBJECTID"].ToString();
                    lblDBInitials.Text = dtblVisit.Rows[0]["SUBJECTINITIALS"].ToString();
                    lblDBStatus.Text = dtblVisit.Rows[0]["STATUS"].ToString();
                    ViewState["SCREENINGID"] = dtblVisit.Rows[0]["SCREENINGID"].ToString();
                    ViewState["SUBJECTID"] = dtblVisit.Rows[0]["SUBJECTID"].ToString();
                    ViewState["SUBJECTINITIAL"] = dtblVisit.Rows[0]["SUBJECTINITIALS"].ToString();
                    ViewState["LOCKSTATUS"] = dtblVisit.Rows[0]["LOCKSTATUS"].ToString();
                    ViewState["FREEZESTATUS"] = dtblVisit.Rows[0]["FREEZESTATUS"].ToString();
                    ViewState["CURRENTVISITSTATUS"] = dtblVisit.Rows[0]["STATUS"].ToString();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objVisit != null)
                {
                    objVisit = null;
                }
                if (dtblVisit != null)
                {
                    dtblVisit.Dispose();
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetSectionDetails
        Description   : This method is used to get the section details
        Author        : R.SaravanaPerumal
        Arguments     : pstrTrialName,pintCRFObjectID,pintVisitID
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetSectionDetails(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrTrialType)
        {
            DataTable dtblVisitSectionInfo = null;
            VisitManagement objVisit = null;
            try
            {
                dtblVisitSectionInfo = new DataTable();
                objVisit = new VisitManagement();
                ViewState["ALLSECSUBMITTED"] = "Yes";
                dtblVisitSectionInfo = objVisit.GetSectionsForVisit(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrTrialType);
                dbgVisitSummary.DataSource = dtblVisitSectionInfo;
                dbgVisitSummary.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (dtblVisitSectionInfo != null)
                {
                    dtblVisitSectionInfo.Dispose();
                }
                if (objVisit != null)
                {
                    objVisit = null;
                }
            }
        }

        protected void dbgVisitSummary_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblSectionName = (Label)e.Row.Cells[0].FindControl("lblSectionName");
                Label lblSectionStatus = (Label)e.Row.Cells[1].FindControl("lblSectionStatus");
                Label lblOutStandQueries = (Label)e.Row.Cells[2].FindControl("lblOutStandQueries");
                ImageButton imbAddNotes = (ImageButton)e.Row.Cells[3].FindControl("imbAddNotes");
                ImageButton imbAddAttachments = (ImageButton)e.Row.Cells[3].FindControl("imbAddAttachments");
                ImageButton imbFreezeUnFreeze = (ImageButton)e.Row.Cells[3].FindControl("imbFreezeUnFreeze");
                ImageButton imbLockUnLock = (ImageButton)e.Row.Cells[3].FindControl("imbLockUnLock");
                HiddenField hinhNotes = (HiddenField)e.Row.Cells[3].FindControl("hinhNotes");
                HiddenField hinhAttach = (HiddenField)e.Row.Cells[3].FindControl("hinhAttach");
                HiddenField hinhLockUnLock = (HiddenField)e.Row.Cells[3].FindControl("hinhLockUnLock");
                HiddenField hinhFreezeUnFreeze = (HiddenField)e.Row.Cells[3].FindControl("hinhFreezeUnFreeze");
                HiddenField hinhQueryStatus = (HiddenField)e.Row.Cells[3].FindControl("hinhQueryStatus");
                HiddenField hinhSectionID = (HiddenField)e.Row.Cells[3].FindControl("hinhSectionID");
                HiddenField hinhCoding = (HiddenField)e.Row.Cells[3].FindControl("hinhCoding");
                HiddenField hinhSectionStatus = (HiddenField)e.Row.Cells[3].FindControl("hinhSectionStatus");
                HiddenField hinhEsigSecStatus = (HiddenField)e.Row.Cells[3].FindControl("hinhEsigSecStatus");
                HiddenField hinhSectionLabel = (HiddenField)e.Row.Cells[3].FindControl("hinhSectionLabel");

                hinhSectionLabel.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL"));
                lblSectionName.Text = hinhSectionLabel.Value + " (" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME")) + ")";
                lblSectionStatus.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECSTATUS"));
                hinhNotes.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTES"));
                hinhAttach.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ATTACHMENTS"));
                hinhLockUnLock.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS"));
                hinhFreezeUnFreeze.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS"));
                hinhQueryStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "QUERYSTATUS"));
                hinhSectionID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                hinhCoding.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "CODINGSTATUS"));
                hinhSectionStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "STATUS"));
                hinhEsigSecStatus.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ESIGSTATUS"));

                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECSTATUS")) != "Incomplete")
                {
                    ViewState["ONESECSUBMITTED"] = "Yes";
                }
                else
                {
                    ViewState["ALLSECSUBMITTED"] = "No";
                }

                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ESIGSTATUS")) == "RQ" || Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ESIGSTATUS")) == "IV")
                    hinhEsigStatus.Value = "True";
                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ESIGSTATUS")) == "SD")
                {
                    ViewState["DisableDeleteforSigned"] = "1";
                }
                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "MONITORSTATUS")) == "M")
                    hinhMoitorStatus.Value = "True";
                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) == "L")
                    hinhSecLock.Value = "True";
   
                if (strSectionIdList == "")
                    strSectionIdList = hinhSectionID.Value;
                else
                    strSectionIdList = strSectionIdList+","+ hinhSectionID.Value;

                ViewState["SECTIONIDLIST"] = strSectionIdList;
                if (Convert.ToInt32(DataBinder.Eval(e.Row.DataItem, "QUERIES")) > 0)
                  lblOutStandQueries.Text = Convert.ToString(ViewState["Yes"]);
                else
                  lblOutStandQueries.Text = Convert.ToString(ViewState["No"]);


                if(Convert.ToInt32(hinhNotes.Value) > 0)
                    imbAddNotes.ImageUrl = "../Images/notes.png";
                else
                    imbAddNotes.ImageUrl = "../Images/nonotes.png";

                if (Convert.ToInt32(hinhAttach.Value) > 0)
                    imbAddAttachments.ImageUrl = "../Images/attach.png";
                else
                    imbAddAttachments.ImageUrl = "../Images/noattach.png";

                if (hinhFreezeUnFreeze.Value == "X")
                    imbFreezeUnFreeze.ImageUrl = "../Images/icon_unfreeze.png";
                else
                    imbFreezeUnFreeze.ImageUrl = "../Images/icon_freeze.png";

                if (hinhLockUnLock.Value == "O" || hinhLockUnLock.Value == "U")
                {
                    imbLockUnLock.ImageUrl = "../Images/icon_unlock.png";
                }
                else
                {
                    imbLockUnLock.ImageUrl = "../Images/icon_lock.png";
                    imbFreezeUnFreeze.Visible = false;
                }


                if (ViewState["FreezeUnFreeze"].ToString() != "1")
                {
                    imbFreezeUnFreeze.Visible = false;
                }

                if (ViewState["LockUnLock"].ToString() != "1")
                {
                    imbLockUnLock.Visible = false;                    
                }

                if (Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ESIGSTATUS")) == "RQ" || Convert.ToString(DataBinder.Eval(e.Row.DataItem, "ESIGSTATUS")) == "IV")
                {
                    imbLockUnLock.Visible = false;
                    imbFreezeUnFreeze.Visible = false;
                }    

                if (ViewState["ViewNotes"].ToString() != "1")
                {
                    imbAddNotes.Visible = false;
                }
                if (ViewState["ViewAttachments"].ToString() != "1")
                {
                    imbAddAttachments.Visible = false;
                }
                imbAddNotes.Attributes.Add("onclick", "javascript:return OpenNotes('Section','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + ViewState["SUBJECTINITIAL"].ToString() + "','" + hinhSectionID.Value + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["CURRENTVISITSTATUS"].ToString() + "','" + ViewState["VISNOADDSEC"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECSTATUS")) + "','','" + hinhNotes.Value + "')");
                imbAddAttachments.Attributes.Add("onclick", "javascript:return OpenAttachments('Section','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + ViewState["SUBJECTINITIAL"].ToString() + "','" + hinhSectionID.Value + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["CURRENTVISITSTATUS"].ToString() + "','" + ViewState["VISNOATTSEC"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECSTATUS")) + "','','" + hinhAttach.Value + "')");
                imbLockUnLock.Attributes.Add("onclick", "javascript:return OpenLockUnLock('Section','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOCKSTATUS")) + "','" + ViewState["SUBJECTINITIAL"].ToString() + "','" + hinhQueryStatus.Value + "','" + Convert.ToString(Session["TrialType"]) + "','" + hinhSectionID.Value + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONLOCKERRMSG"].ToString() + "','" + hinhSectionStatus.Value + "','" + ViewState["CURRENTVISITSTATUS"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECSTATUS")) + "','" + hinhEsigSecStatus.Value + "')");
                imbFreezeUnFreeze.Attributes.Add("onclick", "javascript:return OpenFreezeUnFreeze('Section','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SCREENINGID"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FREEZESTATUS")) + "','" + ViewState["SUBJECTINITIAL"].ToString() + "','" + hinhQueryStatus.Value + "','" + Convert.ToString(Session["TrialType"]) + "','" + hinhSectionID.Value + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONFRZERRMSG"].ToString() + "','" + hinhSectionStatus.Value + "','" + ViewState["CURRENTVISITSTATUS"].ToString() + "','" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECSTATUS")) + "','" + hinhEsigSecStatus.Value + "')");
             }
        }
      

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            bool blnResult = Cancel();
            if (blnResult == true)
            {
                Session["CRFOBJECTID"] = ViewState["CRFOBJECTID"].ToString();
                Response.Redirect("~/CRF/SectionCRF.aspx");
            }
        }
        private bool Cancel()
        {
            bool blnStatus = false;
            VisitManagement objVisit = null;          
            try
            {
                objVisit = new VisitManagement();
                blnStatus = objVisit.CancelUnCancelVisit(strTrialName, strLanguage, strLoginID, Session["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), "CV", string.Empty, ViewState["VERSIONID"].ToString());            
                blnStatus = true;
            }
            catch (Exception ExCancel)
            {
                AccLogHandler.LogException(strTrialName, ExCancel);
                blnStatus = false;
            }
            finally
            {
                if (objVisit != null)
                {
                    objVisit = null;
                }
            }
            return blnStatus;
        }

        protected void cmdUncancel_Click(object sender, EventArgs e)
        {
            bool blnResult = UnCancel();
            if (blnResult == true)
            {
                Session["CRFOBJECTID"] = ViewState["CRFOBJECTID"].ToString();
                Response.Redirect("~/CRF/SectionCRF.aspx");
            }
        }
        private bool UnCancel()
        {
            bool blnStatus = false;
            VisitManagement objVisit = null;
            try
            {
                objVisit = new VisitManagement();
                blnStatus = objVisit.CancelUnCancelVisit(strTrialName, strLanguage, strLoginID, Session["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), "UCV", string.Empty, ViewState["VERSIONID"].ToString());
                blnStatus = true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                blnStatus = false;
            }
            finally
            {
                if (objVisit != null)
                {
                    objVisit = null;
                }
            }
            return blnStatus;
        }

        #region GetValidateUserName
        private bool GetValidateUserName()
        {
            string strFlag = string.Empty;
            int pintLoginAttempts = 0;
            int intPwdWarningDays = 0;
            int pintSession = 0;
            string strRedirectUrl = string.Empty;
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            string strIsLocked = string.Empty;
            string lstrLMSPassStatus = string.Empty;
            string strAlert = string.Empty;
            bool blnValUsrPwd = false;
            CoreLibrary.Login objLogin = null;
            bool blResult = false;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                objLogin = new CoreLibrary.Login();
                if (txtUsername.Text.ToString() == string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "alert('" + ViewState["ESIGNLOGINIDMSG"].ToString() + "');", true);
                    return blResult;
                }
                if (txtPassword.Text.ToString() == string.Empty)
                {
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "alert('" + ViewState["ESIGNPASSWORDMSG"].ToString() + "');", true);
                    return blResult;
                }
                if (txtUsername.Text.ToUpper() != strLoginID.ToUpper())
                {
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "alert('" + ViewState["VALIDUSERLOGIN"].ToString() + "');", true);
                    return blResult;
                }
                string lstrLMSStatus = Convert.ToString(Session["LMSActive"]);
                blnValUsrPwd = objLogin.ValidateUserNameAndPassword(strTrialName, txtUsername.Text, strClientID, txtPassword.Text, "ESIG", lstrLMSStatus, ref strFlag, ref pintLoginAttempts, ref intPwdWarningDays, ref pintSession, ref strRedirectUrl, ref lstrLMSPassStatus);

                switch (strFlag)
                {
                    case "0":
                        blResult = true;
                        break;
                    case "1":
                        ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "alert('" + ViewState["INVALIDUSER"].ToString() + "');", true);
                        break;
                    case "2":
                        CheckLoginAttempts(pintLoginAttempts, ref strIsLocked);
                        if (strIsLocked == "1")
                        {
                            ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "alert('" + ViewState["ACCOUNTNOTVALID"].ToString() + "');", true);
                            LogoutSession();
                        }
                        else
                        {
                            ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "alert('" + ViewState["INVALIDUSER"].ToString() + "');", true);
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objLogin != null)
                {
                    objLogin = null;
                }
            }
            return blResult;
        }
        #endregion

        #region EsignAndRevokeSection
        private void EsignAndRevokeSection(string pstrName)
        {
            string strSectionName = string.Empty;
            string strHashedString = string.Empty;
            string strDescription = string.Empty;
            string strEsigStatus = string.Empty;
            CoreLibrary.Esignature objEsignature = null;
            bool blnStatus = false;
            DBHelper objDBHelper = null;
            Subject objSubject = null;
            IDbTransaction objTrans = null;
            IDbConnection objConn = null;
            int lintLoop = 0;
            try
            {
                string strSCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);


                objEsignature = new CoreLibrary.Esignature();
                strSCDateTime = TimeZoneUtility.GetUTC();
                objSubject = new Subject();
                if (pstrName == "RQ")
                {
                    objConn = objDBHelper.GetConnObject();
                    objTrans = objConn.BeginTransaction();
                    strEsigStatus = "SD";
                    for (lintLoop = 0; lintLoop < dtblEsignRevoke.Rows.Count; lintLoop++)
                    {
                        strSectionName = dtblEsignRevoke.Rows[lintLoop]["SECTIONNAME"].ToString();
                        objEsignature.GenerateHashValueForSectionData(strTrialName, dtblEsignRevoke.Rows[lintLoop]["CRFOBJECTID"].ToString(), dtblEsignRevoke.Rows[lintLoop]["SECTIONID"].ToString(), dtblEsignRevoke.Rows[lintLoop]["VISITID"].ToString(), strSectionName, dtblEsignRevoke.Rows[lintLoop]["VERSIONID"].ToString(), ref strHashedString);
                        strDescription = ViewState["AUDITLOGMSGSECTION"].ToString();
                        blnStatus = objEsignature.SignUnsignSection(strTrialName, strLanguage, strLoginID, "Sign", strEsigStatus, strHashedString, Convert.ToInt32(dtblEsignRevoke.Rows[lintLoop]["CRFOBJECTID"]), Convert.ToInt32(dtblEsignRevoke.Rows[lintLoop]["VISITID"]), Convert.ToInt32(dtblEsignRevoke.Rows[lintLoop]["SECTIONID"]), strDescription, Convert.ToString(Session["DEVICETYPE"]), dtblEsignRevoke.Rows[lintLoop]["VERSIONID"].ToString(), dtblEsignRevoke.Rows[lintLoop]["CONTEXT"].ToString());
                        objSubject.UpdateSubjectStatus(strTrialName, ViewState["CRFOBJECTID"].ToString(), Convert.ToInt32(ViewState["VISITID"]), objDBHelper, objTrans);
                    }
                    objTrans.Commit();
                }
                else
                {
                    objConn = objDBHelper.GetConnObject();
                    objTrans = objConn.BeginTransaction();
                    strEsigStatus = "RQ";
                    for (lintLoop = 0; lintLoop < dtblEsignRevoke.Rows.Count; lintLoop++)
                    {
                        strSectionName = dtblEsignRevoke.Rows[lintLoop]["SECTIONNAME"].ToString();
                        objEsignature.GenerateHashValueForSectionData(strTrialName, dtblEsignRevoke.Rows[lintLoop]["CRFOBJECTID"].ToString(), dtblEsignRevoke.Rows[lintLoop]["SECTIONID"].ToString(), dtblEsignRevoke.Rows[lintLoop]["VISITID"].ToString(), strSectionName, dtblEsignRevoke.Rows[lintLoop]["VERSIONID"].ToString(), ref strHashedString);
                        strDescription = ViewState["AUDITLOGMSGSECTIONREVOKE"].ToString();
                        blnStatus = objEsignature.SignUnsignSection(strTrialName, strLanguage, strLoginID, "Revoke", strEsigStatus, strHashedString, Convert.ToInt32(dtblEsignRevoke.Rows[lintLoop]["CRFOBJECTID"]), Convert.ToInt32(dtblEsignRevoke.Rows[lintLoop]["VISITID"]), Convert.ToInt32(dtblEsignRevoke.Rows[lintLoop]["SECTIONID"]), strDescription, Convert.ToString(Session["DEVICETYPE"]), dtblEsignRevoke.Rows[lintLoop]["VERSIONID"].ToString(), dtblEsignRevoke.Rows[lintLoop]["CONTEXT"].ToString());
                        objSubject.UpdateSubjectStatus(strTrialName, ViewState["CRFOBJECTID"].ToString(), Convert.ToInt32(ViewState["VISITID"]), objDBHelper, objTrans);
                    }
                    objTrans.Commit();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        #region CheckLoginAttempts
        private bool CheckLoginAttempts(int intAllowedAttempts, ref string strAttemptFailed)
        {
            int intLoginAttempted = 0;
            string strSQL = string.Empty;
            string strMsgSubject = string.Empty;
            string strMessageBody = string.Empty;
            string strResourceDesc = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconLogin = null;
            IDbTransaction dtrLogin = null;
            string strUTCDateTime = null;
            CoreLibrary.Login objCommonLogin = null;
            CoreLibrary.Mail objMail = null;
            strAttemptFailed = "0";

            try
            {
                DateTime strGMTDateTime = Convert.ToDateTime(CoreLibrary.TimeZoneUtility.GetUTC());
                objDBHelper = new DBHelper(strTrialName);
                dconLogin = objDBHelper.GetConnObject();
                dtrLogin = dconLogin.BeginTransaction();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objCommonLogin = new CoreLibrary.Login();
                objMail = new CoreLibrary.Mail();

                strSQL = "SELECT ATTEMPTS FROM USERLOGINATTEMPTS WHERE LOGINID = '" + txtUsername.Text.ToString().Trim() + "'";
                intLoginAttempted = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intLoginAttempted >= intAllowedAttempts)
                {
                    strSQL = "UPDATE CTUSER SET ISACTIVE = 0, LOCKED = 1 WHERE LOGINID = '" + txtUsername.Text.ToString().Trim() + "'";
                    objDBHelper.ExecuteNonQuery(strSQL, dtrLogin);
                    strSQL = "DELETE FROM USERLOGINATTEMPTS WHERE LOGINID = '" + txtUsername.Text.ToString().Trim() + "'";
                    objDBHelper.ExecuteNonQuery(strSQL, dtrLogin);
                    dtrLogin.Commit();
                    strAttemptFailed = "1";
                    strMsgSubject = ViewState["LOGINISSUSPENDED"].ToString().Replace("%%1%%", txtUsername.Text.ToString());
                    strMessageBody = ViewState["USERLOGINSUSPENDED"].ToString().Replace("%%1%%", txtUsername.Text.ToString());
                    objMail.SendMailFromCTForms("", strTrialName, txtUsername.Text, "Admin", strMsgSubject, strMessageBody, Convert.ToString(strGMTDateTime));
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                dtrLogin.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconLogin != null)
                {
                    dconLogin = null;
                }
                if (dtrLogin != null)
                {
                    dtrLogin = null;
                }
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
                if (objMail != null)
                {
                    objMail = null;
                }
            }
        }
        #endregion

        #region VisitLevelEsignRevoke
        private void VisitLevelEsignRevoke()
        {
            string strSQL = string.Empty;
            VisitManagement objVisit = null;
            try
            {
                dtblEsignRevoke = new DataTable();
                objVisit = new VisitManagement();
                dtblEsignRevoke = objVisit.GetEsignRevokeListForVisit(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]));
                if (dtblEsignRevoke != null && dtblEsignRevoke.Rows.Count > 0)
                {
                    pnlSignRevoke.Visible = true;
                    int intRQCount = dtblEsignRevoke.AsEnumerable().Where(r => r.Field<string>("ESIGSTATUS").Trim().ToUpper() == "RQ").Select(a => a.Field<string>("ESIGSTATUS").ToString()).ToList().Count();
                    int intSDCount = dtblEsignRevoke.AsEnumerable().Where(r => r.Field<string>("ESIGSTATUS").Trim().ToUpper() == "SD").Select(a => a.Field<string>("ESIGSTATUS").ToString()).ToList().Count();

                    if (intRQCount > 0)
                    {
                        btnEsign.Visible = true;
                    }
                    if (intSDCount > 0)
                    {
                        btnRevoke.Visible = true;
                    }

                }
                else
                {
                    pnlSignRevoke.Visible = false;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #endregion

        #region LogoutSession
        private void LogoutSession()
        {
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            GlobalizationManager objGlobalization = null;
            EventNotifier objEventNotifier = null;
            CoreLibrary.Login objCommonLogin = null;
            string strIdentityID = Common.CheckDeviceType();
            string strComponentName = Convert.ToString(Session["Module"]) != "" ? Convert.ToString(Session["Module"]) : "ESignature";
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                objGlobalization = new GlobalizationManager();
                objEventNotifier = new EventNotifier();
                objCommonLogin = new CoreLibrary.Login();
                strLogMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_USERLOGGEDOUT", ref strResourceDesc);
                objCommonLogin.DeleteSession(Session["TrialName"].ToString(), Session["LoginID"].ToString(), Session["SESSIONID"].ToString());
                objEventNotifier.LogNonCRFMessage(strTrialName, "Login", "S", strLoginID, strUTCDateTime, "Logout", "", strLogMessage, QueueName.AuditLogQueue);
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message.ToString());
                Server.Transfer("PortalError.aspx", false);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
            }
        }
        #endregion

        #region btnEsign_Click
        protected void btnEsign_Click(object sender, EventArgs e)
        {
            try
            {
                bool blResult = GetValidateUserName();
                if (blResult == true)
                {
                    EsignAndRevokeSection("RQ");
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "getRefresh('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "','" + ViewState["SITETYPE"].ToString() + "','" + ViewState["FORMFLOW"].ToString() + "');", true);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }
        #endregion

        #region btnRevoke_Click
        protected void btnRevoke_Click(object sender, EventArgs e)
        {
            try
            {
                bool blResult = GetValidateUserName();
                if (blResult == true)
                {
                    EsignAndRevokeSection("SD");
                    ScriptManager.RegisterStartupScript(this.Page, GetType(), "showalert", "getRefresh('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "','" + ViewState["SITETYPE"].ToString() + "','" + ViewState["FORMFLOW"].ToString() + "');", true);
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }
        #endregion

    }
}