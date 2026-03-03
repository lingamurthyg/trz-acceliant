/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : DeleteUnDelete.aspx.cs
Type : DeleteSubject Interface 
Description : This page is used to Delete and UnDelete the Subjects
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Jul-2013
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
using System.IO;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;

namespace Acceliant.CRF
{
    public partial class DeleteUnDelete : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strSiteType = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Blue";
            }
            Page.Theme = Convert.ToString(Session["Theme"]);
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    strLoginID = Session["LoginID"].ToString();
                    strTrialName = Session["TrialName"].ToString();
                    strLanguage = Session["Language"].ToString();
                    Initialize();
                    Localization();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }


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
                if (Request.QueryString["SITEID"] != null)
                    ViewState["SITEID"] = Request.QueryString["SITEID"].ToString();
                if (Request.QueryString["TYPE"] != null)
                    ViewState["TYPE"] = Request.QueryString["TYPE"].ToString();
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
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                string[] strarrResourceId = new string[17];
                strarrResourceId[0] = "RES_SUBDELPOPUP_PAGE_HEADER";
                strarrResourceId[1] = "RES_LBL_SUBUNDELPOPUP_PAGE_HEADER";
                strarrResourceId[2] = "RES_LBL_SUBJECTID";
                strarrResourceId[3] = "RES_LBL_RPTREASON";
                strarrResourceId[4] = "RES_BTN_DELETE";
                strarrResourceId[5] = "RES_BTN_UNDELETE";
                strarrResourceId[6] = "RES_LBL_CANCEL";
                strarrResourceId[7] = "RES_SUBDEL_ALRT_SECLOCKED";
                strarrResourceId[8] = "RES_SUBDELPOPUP_ALRT_INCMPLTE";
                strarrResourceId[9] = "RES_SUBDEL_ALRT_INPRSN";
                strarrResourceId[10] = "RES_SUBSECDEL_ALRT_COMVALD";
                strarrResourceId[11] = "RES_SUBUNDEL_ALRT_FLDLOCKED";
                strarrResourceId[12] = "RES_SUBDEL_ALRT_UNRSLVDSEC";
                strarrResourceId[13] = "RES_MSG_SUBJECTDELETED";
                strarrResourceId[14] = "RES_MSG_SUBJECTUNDELETED";
                strarrResourceId[15] = "RES_SUBSECDEL_ALRT_INPUTCOM";
                strarrResourceId[16] = "RES_SUBSECDEL_ALRT_COMVALD";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                if (ViewState["TYPE"].ToString() == "Delete")
                {
                    lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdUnDelete.Visible = false;
                }
                else
                {
                    lblHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                    cmdDelete.Visible = false;
                }
                               
                lblSubjectID.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString(); 
                lblResonHeading.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdUnDelete.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["SectionLocked"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["Incomplete"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["Comments"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["ValidComments"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["FieldLock"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["Adjudication"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["SUBJECTDELETED"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["SUBJECTUNDELETED"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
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
        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            bool blnDelete = DeleteUnDeleteCRFData("Delete");
            if (blnDelete == true)
            {
               NavigateToList();
            }
        }
   
        
        protected void cmdUnDelete_Click(object sender, EventArgs e)
        {
            bool blnDelete = UnDeleteSubject();
            if (blnDelete == true)
            {
                NavigateToList();
            }
        }

        private bool DeleteUnDeleteCRFData(string strDeleteUnDelete)
        {
            Subject objSubject = null;
            AuditTrails objAuditTrail = null;
            StringBuilder strQuery = null;
            Query objQuery = null;
            VisitManagement objVisit = null;
            SectionManagement objSection = null;
            NotifyGroup objNotifyGroup = null;
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            DataTable dtblVisits = null;
            DataTable dtblSection = null;
            bool blnStatus = false;
            string strSectionType = string.Empty;
            string strSecType = string.Empty;
            string strDescription = string.Empty;

            try
            {
                objSubject = new Subject();
                objAuditTrail = new AuditTrails();
                strQuery = new StringBuilder();
                objQuery = new Query();
                objVisit = new VisitManagement();
                objSection = new SectionManagement();
                objNotifyGroup = new NotifyGroup();
                objDBHelper = new DBHelper(strTrialName);
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                dtblVisits = new DataTable();
                dtblSection = new DataTable();

                objSubject.GetSubjectSiteType(strTrialName, ViewState["CRFOBJECTID"].ToString(), ref strSiteType);
                if (strDeleteUnDelete == "Delete") { }
                // objQuery.DeleteQuery(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), txtResonValue.Text, ViewState["SECTIONDELETED"].ToString(), ViewState["QUERYCLOSEDMSG"].ToString(), strSiteType, "Subject", dtrUpdate, ref blnStatus);
               // else
                    //objQuery.UnDeleteQuery(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), txtResonValue.Text, ViewState["SECTIONDELETED"].ToString(), ViewState["QUERYCLOSEDMSG"].ToString(), strSiteType, "Subject", dtrUpdate, ref blnStatus);
                dtblVisits = objVisit.GetAllVisits(strTrialName, ViewState["CRFOBJECTID"].ToString());
                foreach (DataRow dRow in dtblVisits.Rows)
                {
                    dtblSection.Clear();
                    dtblSection = objVisit.GetSectionsForVisit(strTrialName, ViewState["CRFOBJECTID"].ToString(), dRow["VISITID"].ToString(), strSiteType);
                    foreach (DataRow dRowSection in dtblSection.Rows)
                    {
                        objSection.GetSectionType(strTrialName, dRowSection["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strSectionType);
                        if (strSectionType == Convert.ToString(SectionType.SRE))
                            strSecType = "SRE";
                        else if (strSectionType == Convert.ToString(SectionType.MRE))
                            strSecType = "MRE";
                        else if (strSectionType == Convert.ToString(SectionType.PUREMRE))
                            strSecType = "PUREMRE";

                       //objSection.DeleteUndeleteSection(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), dRow["VISITID"].ToString(),
                         //  dRowSection["SECTIONID"].ToString(), dRowSection["SECTIONNAME"].ToString(), strDeleteUnDelete, ViewState["VERSIONID"].ToString(),
                          // strSiteType,"Visit", strSecType, 
                           //objDBHelper, dtrUpdate, ref blnStatus);
         
                    }
                }
                objSubject.UpdateSubjectStatus(strTrialName, ViewState["CRFOBJECTID"].ToString(),  "H", objDBHelper, dtrUpdate);
                if (strDeleteUnDelete == "Delete")
                    strDescription = ViewState["SUBJECTDELETED"].ToString();
                else
                    strDescription = ViewState["SUBJECTUNDELETED"].ToString();

                string strDeviceType = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                objAuditTrail.LogCRFAuditTrails(strTrialName, strLanguage, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), string.Empty, string.Empty, ViewState["VERSIONID"].ToString(),
                                                  strLoginID, "U", strDeviceType, string.Empty, string.Empty, "RES_LBL_SECTIONDELETED", string.Empty, objDBHelper, dtrUpdate);

                if (strDeleteUnDelete == "Delete")
                    objNotifyGroup.NotifyGroupSubject(ViewState["CRFOBJECTID"].ToString(), ViewState["SITEID"].ToString(), "D", strTrialName);

                if (blnStatus)
                    dtrUpdate.Commit();
                else
                    dtrUpdate.Rollback();

                return true;
            }
            catch (Exception exDeleteSubject)
            {
                AccLogHandler.LogException(strTrialName, exDeleteSubject);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objSubject != null)
                {
                    objSubject = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
                if (objQuery != null)
                {
                    objQuery = null;
                }
                if (objVisit != null)
                {
                    objVisit = null;
                }
                if (objSection != null)
                {
                    objSection = null;
                }
                if (objNotifyGroup != null)
                {
                    objNotifyGroup = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (dtblVisits != null)
                {
                    dtblVisits.Dispose();
                }
                if (dtblSection != null)
                {
                    dtblSection.Dispose();
                }


            }
        }

        private bool UnDeleteSubject()
        {
            Subject objSubject = null;
            StringBuilder strQuery = null;
            DBHelper objDBHelper = null;         
            try
            {
                objSubject = new Subject();
                strQuery = new StringBuilder();
                objDBHelper = new DBHelper(strTrialName);   
                strQuery.Length = 0;
                strQuery.Append("SELECT COUNT(*) FROM CRFVISITFIELDS WHERE LOCKSTATUS = 'L' AND CRFOBJECTID ='" + ViewState["CRFOBJECTID"].ToString() + "'");
                int intResult = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                if (intResult > 0)
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["FieldLock"].ToString();
                    return false;
                }

                bool blnUnDeleteCRF = DeleteUnDeleteCRFData("UnDelete");
                if (blnUnDeleteCRF == false)
                {
                    return false;
                }
                return true;
            }
            catch (Exception ExUnDeleteSubject)
            {
                AccLogHandler.LogException(strTrialName, ExUnDeleteSubject);
                return false;
            }
            finally
            {
                if (objSubject != null)
                {
                    objSubject = null;
                }
                if (strQuery != null)
                {
                    strQuery = null;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
        private void NavigateToList()
        {
            Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
        }
    }
}