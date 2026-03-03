using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Subjects
{
    public partial class SubjectsMaster : System.Web.UI.MasterPage
    {
        public string PageSelected = string.Empty;
        public string ImageSelected = string.Empty;
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        public int intRecPerPage = 0;
        public string strLanguage = string.Empty;
        string strSelectedItems = string.Empty;
        public string strCreatePermission = string.Empty;
        public string strRulesPermission = string.Empty;
        public string strTrackPermission = string.Empty;
        public string strAdjudicationPermission = string.Empty;
        public string strLockPermission = string.Empty;
        public string strFreezePermission = string.Empty;
        public string strMonitorPermission = string.Empty;
        public string strEsignRevokePermission = string.Empty;
        public string strRandomCreatePermission = string.Empty;
        public string strRandomListViewPermission = string.Empty;
        public string strCRFBulkPrint = string.Empty;
        public string strPaperDualBlinded = string.Empty;
        public string strDeployedTrial = string.Empty;
        public string strClassName = string.Empty;

        public string strBackFillSubjectList = string.Empty;
        public string strBackFillCreateSubject = string.Empty;
        public string strBackFillSubjectTotals = string.Empty;
        public string strBackFillRules = string.Empty;
        public string strBackFillTrack = string.Empty;
        public string strBackFillAdjudication = string.Empty;
        public string strBackFillCRFBulkPrint = string.Empty;
        public string strBackFillBulkLockUnLock = string.Empty;
        public string strBackFillBulkFreezeUnFreeze = string.Empty;
        public string strBackFillBulkMonitorUnMonitor = string.Empty;
        public string strBackFillBulkEsignRevoke = string.Empty;
        public string strBackSiteCRFVersion = string.Empty;
        public string strBackFillRandomization = string.Empty;
        public string strBackFillRandomizationList = string.Empty;

        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                if (Session["ALLOWSCROLL"].ToString() == "Y")
                    strClassName = "scroll";
                else
                    strClassName = "noscroll";

                //For checking whether crf deployed
                Subject objSubject = new Subject();
                int intCount = -1;
                objSubject.IsCRFDeployed(strTrialName, ref intCount);
                if (intCount > 0)
                {
                    strDeployedTrial = "1";
                }

                if (Request["PageSelected"] != null)
                    hinhDisplayFlag.Value = Convert.ToString(Request["PageSelected"]);
                hinhCurrMenu.Value = hinhDisplayFlag.Value;
                if (Convert.ToString(ViewState["CreatePermission"]) == string.Empty || Convert.ToString(ViewState["RulesPermission"]) == string.Empty || Convert.ToString(ViewState["TrackPermission"]) == string.Empty || Convert.ToString(ViewState["AdjudicationPermission"]) == string.Empty || Convert.ToString(ViewState["LockPermission"]) == string.Empty || Convert.ToString(ViewState["CRFBulkPermission"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strCreatePermission = ViewState["CreatePermission"].ToString();
                    strRandomCreatePermission = ViewState["CreateRandomPermission"].ToString();
                    strRandomListViewPermission = ViewState["ViewRanListPermission"].ToString();
                    strRulesPermission = ViewState["RulesPermission"].ToString();
                    strTrackPermission = ViewState["TrackPermission"].ToString();
                    strAdjudicationPermission = ViewState["AdjudicationPermission"].ToString();
                    strLockPermission = ViewState["LockPermission"].ToString();
                    strCRFBulkPrint = ViewState["CRFBulkPermission"].ToString();
                    strFreezePermission = ViewState["FreezePermission"].ToString();
                    strMonitorPermission = ViewState["MonitorPermission"].ToString();
                    strEsignRevokePermission = ViewState["EsignPermission"].ToString();
                }
                Localization();
                SiteCRFVerionConfiguration();
            }
            catch (Exception ExSubjectMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExSubjectMasterPageLoad);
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
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2103,2116,2302,2202,2112,2405,2124,21000,21003,2121,2114");
                if (dtblRole.Rows.Count > 0 && intRoleId != 12)
                {
                    strCreatePermission = dtblRole.Rows[0]["PERMISSION"].ToString();
                    strRulesPermission = dtblRole.Rows[1]["PERMISSION"].ToString();
                    strTrackPermission = dtblRole.Rows[2]["PERMISSION"].ToString();
                    strAdjudicationPermission = dtblRole.Rows[3]["PERMISSION"].ToString();
                    strLockPermission = dtblRole.Rows[4]["PERMISSION"].ToString();
                    strCRFBulkPrint = dtblRole.Rows[5]["PERMISSION"].ToString();
                    strFreezePermission = dtblRole.Rows[6]["PERMISSION"].ToString();
                    strRandomCreatePermission = dtblRole.Rows[7]["PERMISSION"].ToString();
                    strRandomListViewPermission = dtblRole.Rows[8]["PERMISSION"].ToString();
                    strMonitorPermission = dtblRole.Rows[9]["PERMISSION"].ToString();
                    strEsignRevokePermission = dtblRole.Rows[10]["PERMISSION"].ToString();
                    if (strEsignRevokePermission == "1")
                    {
                        string result = GetEsignPermission();
                        if (result.Trim() != "RQ")
                        {
                            strEsignRevokePermission = "0";
                        }
                    }

                    ViewState["CreatePermission"] = strCreatePermission;
                    ViewState["RulesPermission"] = strRulesPermission;
                    ViewState["TrackPermission"] = strTrackPermission;
                    ViewState["AdjudicationPermission"] = strAdjudicationPermission;
                    ViewState["LockPermission"] = strLockPermission;
                    ViewState["FreezePermission"] = strFreezePermission;
                    ViewState["MonitorPermission"] = strMonitorPermission;
                    ViewState["CRFBulkPermission"] = strAdjudicationPermission;
                    ViewState["CreateRandomPermission"] = strRandomCreatePermission;
                    ViewState["ViewRanListPermission"] = strRandomListViewPermission;
                    ViewState["EsignPermission"] = strEsignRevokePermission;
                    pnlTotals.Visible = true;
                }
               
                CTAdmin objAdmin = new CTAdmin();
                ViewState["TrialPaperVal"] = objAdmin.GetAttribDetails(strTrialName, "cttrialterms", "TRIALPAPER");
                if (ViewState["TrialPaperVal"].ToString() == "DUALBLINDED")
                {
                    strPaperDualBlinded = "1";
                }

                
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                if (dtblRole != null)
                    dtblRole.Dispose();
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[14];
                strarrResourceId[0] = "RES_LNK_SUBJECTS";
                strarrResourceId[1] = "RES_IMG_SUBJECTLEFTTOP_TTIP_SUBJECTLIST";
                strarrResourceId[2] = "RES_IMG_SUBJECTLEFTTOP_TTIP_CREATESUB";
                strarrResourceId[3] = "RES_IMG_SUBJECTLEFTTOP_TTIP_TOTALS";
                strarrResourceId[4] = "RES_IMG_SUBJECTLEFTTOP_TTIP_RULES";
                strarrResourceId[5] = "RES_IMG_SUBJECTLEFTTOP_TTIP_TRACK";
                strarrResourceId[6] = "RES_IMG_SUBJECTLEFTTOP_TTIP_ADJLOG";
                strarrResourceId[7] = "RES_LBL_BULKPRINTTITLE";
                strarrResourceId[8] = "RES_LBL_BULKPAGETITLE";
                strarrResourceId[9] = "RES_LBL_BULKFRZPAGETITLE";
                strarrResourceId[10] = "RES_LNK_RANLIST";
                strarrResourceId[11] = "RES_LNK_RANDOMIZATION";
                strarrResourceId[12] = "RES_LBL_BULKMONPAGETITLE";
                strarrResourceId[13] = "RES_LBL_BULKESIGNPAGETITLE";
                
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lnkSubjectList.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lnkCreateSubject.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lnkSubjectTotals.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lnkRules.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lnkTrack.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lnkAdjudication.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lnkCrfBulkPrint.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lnkBulkLockUnLock.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lnkBulkFreezeUnFreeze.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lnkBulkMonitorUnMonitor.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lnkRandomization.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lnkRandomizationlist.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lnkBulkEsignRevoke.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();


                if (hinhDisplayFlag.Value.Trim() == "SubjectList" || hinhDisplayFlag.Value.Trim() == string.Empty)
                {
                    PageSelected = "SubjectList";
                    strBackFillSubjectList = "selectedlist-bg";

                }
                else if (hinhDisplayFlag.Value.Trim() == "CreateSubject")
                {
                    PageSelected = "CreateSubject";
                    strBackFillCreateSubject = "selectedlist-bg";

                }
                else if (hinhDisplayFlag.Value.Trim() == "SubjectTotals")
                {
                    PageSelected = "SubjectTotals";
                    strBackFillSubjectTotals = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Rules")
                {
                    PageSelected = "Rules";
                    strBackFillRules = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Track")
                {
                    PageSelected = "Track";
                    strBackFillTrack = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Adjudication")
                {
                    PageSelected = "Adjudication";
                    strBackFillAdjudication = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "CRFBulkPrint")
                {
                    PageSelected = "CRFBulkPrint";
                    strBackFillCRFBulkPrint = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "BulkLockUnLock")
                {
                    PageSelected = "BulkLockUnLock";
                    strBackFillBulkLockUnLock = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "BulkFreezeUnFreeze")
                {
                    PageSelected = "BulkFreezeUnFreeze";
                    strBackFillBulkFreezeUnFreeze = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "BulkMonitorUnMonitor")
                {
                    PageSelected = "BulkMonitorUnMonitor";
                    strBackFillBulkMonitorUnMonitor = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "BulkEsignRevoke")
                {
                    PageSelected = "BulkEsignRevoke";
                    strBackFillBulkEsignRevoke = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Track")
                {
                    PageSelected = "Track";
                    strBackFillTrack = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "RandomizationList")
                {
                    PageSelected = "RandomizationList";
                    strBackFillRandomizationList = "selectedlist-bg";
                }
                else if (hinhDisplayFlag.Value.Trim() == "Randomization")
                {
                    PageSelected = "Randomization";
                    strBackFillRandomization = "selectedlist-bg";
                }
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

        /*
       -------------------------------------------------------------------------------------------------------------------------------------------------
       Function Name : SiteCRFVerionConfiguration
       Description : To Get Site CRF Version 
       Author : Mohammed Kabir Rebai S
       Arguments : N/A
       Returns : N/A
       -------------------------------------------------------------------------------------------------------------------------------------------------
       */

        private void SiteCRFVerionConfiguration()
        {
             DBHelper lobjDBHelper = null;
             string lstrQuery = string.Empty;
            try
            {
                lobjDBHelper = new DBHelper(strTrialName);
                lstrQuery = "select MAX(SITECRFVERSION) from site";
                strBackSiteCRFVersion = Convert.ToString(lobjDBHelper.ExecuteScalar(lstrQuery));
                strBackSiteCRFVersion = "../CRF/CRFPrintOptions.aspx?CRFOBJECTID=000&VERSIONID="+ strBackSiteCRFVersion + "&SUBJECTID=000&SUBJECTINITIAL=&SITETYPE=";
                alnkPrintBlankCRF.Attributes.Add("onclick", "ShowPopup(900, 600,'" + strBackSiteCRFVersion + "');");     
            }
            catch(Exception exSiteCRFVerionConfiguration)
            {
                 AccLogHandler.LogException(strTrialName, exSiteCRFVerionConfiguration);
            }           
        }

        /*
       -------------------------------------------------------------------------------------------------------------------------------------------------
       Function Name : SiteCRFVerionConfiguration
       Description : To Get Site CRF Version 
       Author : Mohammed Kabir Rebai S
       Arguments : N/A
       Returns : N/A
       -------------------------------------------------------------------------------------------------------------------------------------------------
       */

        private string GetEsignPermission()
        {
            DBHelper lobjDBHelper = null;
            string lstrQuery = string.Empty;
            string result = string.Empty;
            try
            {
                lobjDBHelper = new DBHelper(strTrialName);
                lstrQuery = "SELECT ESIGREQ FROM DeployedFormSecDtls";
                result = Convert.ToString(lobjDBHelper.ExecuteScalar(lstrQuery));
            }
            catch (Exception exGetEsignPermission)
            {
                result = string.Empty;
                AccLogHandler.LogException(strTrialName, exGetEsignPermission);
            }
            return result;
        }
    }
}