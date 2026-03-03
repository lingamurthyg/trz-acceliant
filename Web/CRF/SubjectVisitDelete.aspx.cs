/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subject
File Name : SubjectVisitDelete.aspx.cs
Type : Subject Interface 
Description : This page is used to delete the visit for a subject
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 0.00
Created on : 18-Jun-2013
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
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Subjects
{
    public partial class SubjectVisitDelete : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {

                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                hinhClose.Value = "0";
                Initialize();
                Localization();
                cmdCancel.Attributes.Add("onclick", "javascript:return fnCancel();");

            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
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
            VisitManagement objVisit = null;
            string strVersionID = string.Empty;
            string strVisitName = string.Empty;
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

                //ViewState["CRFOBJECTID"] = "57";
                //ViewState["VISITID"] = "0";
                //ViewState["VERSIONID"] = "1";


                hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
                hinhVisitID.Value = ViewState["VISITID"].ToString();                

                objVisit = new VisitManagement();
                objVisit.GetVisitNameForVisitID(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), ref strVisitName);
                ViewState["VISITNAME"] = strVisitName;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objVisit != null)
                {
                    objVisit = null;
                }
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
                string[] strarrResourceId = new string[11];
                strarrResourceId[0] = "RES_SUBVIS_DELETE_VISIT";
                strarrResourceId[1] = "RES_LBL_DELETE";
                strarrResourceId[2] = "RES_SUBVIS_DELETE_QRY_I";
                strarrResourceId[3] = "RES_SUBVIS_DELETE_QRY_II";
                strarrResourceId[4] = "RES_BTN_DELETE";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_LBL_COMMENT";
                strarrResourceId[7] = "RES_MSG_VISITDELETED";
                strarrResourceId[8] = "RES_MSG_QUERYCLOSEDDURINGDELETE";
                strarrResourceId[9] = "RES_LBL_VISIT";
                strarrResourceId[10] = "RES_SUBSECDEL_ALRT_INPUTCOM";


                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblDeleteVisit.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblStatusMsg.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdDelete.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblVisitName.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " : " + Convert.ToString(ViewState["VISITNAME"]);
                lblComments.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["VISITDELETED"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["QUERYCLOSEDMSG"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = Convert.ToString(dtblResources.Rows[10]["RESOURCEVALUE"]);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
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
            DBHelper objDBHelper = null;
            VisitManagement objVisit = null;
            SectionManagement objSection = null;
            Query objQuery = null;
            AuditTrails objAuditTrail = null;
            Subject objSubject = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            DataTable dtblSection = null;
            string strSiteType = string.Empty;
            string strSectionType = string.Empty;
            string strSecType = string.Empty;
            bool blnStatus = false;
            NotifyGroup objNotifyGroup = null;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                objVisit = new VisitManagement();
                objSection = new SectionManagement();
                objQuery = new Query();
                objAuditTrail = new AuditTrails();
                objSubject = new Subject();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                dtblSection = new DataTable();
                objNotifyGroup = new NotifyGroup();

                objSubject.GetSubjectSiteType(strTrialName, ViewState["CRFOBJECTID"].ToString(), ref strSiteType);
                dtblSection = objVisit.GetSectionsForVisit(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), strSiteType);
                objQuery.DeleteQuery(strTrialName, strLanguage, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), "", txtResonValue.Text, "RES_MSG_QUERYCLOSEDDURINGDELETE", ViewState["QUERYCLOSEDMSG"].ToString(), strSiteType, "Visit", objDBHelper, dtrUpdate, ref blnStatus);

                foreach (DataRow dRow in dtblSection.Rows)
                {

                    objSection.GetSectionType(strTrialName, dRow["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strSectionType);
                    if (strSectionType == Convert.ToString(SectionType.SRE))
                        strSecType = "SRE";
                    else if (strSectionType == Convert.ToString(SectionType.MRE))
                        strSecType = "MRE";
                    else if (strSectionType == Convert.ToString(SectionType.PUREMRE))
                        strSecType = "PUREMRE";

                    objSection.DeleteUndeleteSection(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), dRow["SECTIONID"].ToString(), dRow["SECTIONNAME"].ToString(), ViewState["VERSIONID"].ToString(), strSiteType, strSecType, "Visit", "Delete", objDBHelper, dtrUpdate, ref blnStatus);
                }
                objSection.UpdateVisitStatusForDelete(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), "", "H", "Visit", "Delete", objDBHelper, dtrUpdate, ref blnStatus);
                
                //objSection.UpdateVisitSectionStatus(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), "", "H", "Visit","Delete",objDBHelper, dtrUpdate, ref blnStatus);                
                objAuditTrail.LogCRFAuditTrails(strTrialName, strLanguage, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), "", string.Empty, string.Empty, ViewState["VERSIONID"].ToString(),
                                                  strLoginID, "U", Session["DEVICETYPE"].ToString(), string.Empty, string.Empty, "RES_AUDIT_VISITDELETE", string.Empty, objDBHelper, dtrUpdate);

                objNotifyGroup.NotifyGroupVisit(ViewState["VISITID"].ToString(), ViewState["CRFOBJECTID"].ToString(), string.Empty, "D", strTrialName);

                objSection.UpdateSubjectStatusBasedOnSection(strTrialName, ViewState["CRFOBJECTID"].ToString(), objDBHelper, dtrUpdate);

                // Getting Subject Delete Status
                string strSubjectDeleteStatus = string.Empty;
                string strSQL = string.Empty;
                string strOracle = "ORACLE";
                string strSqlServer = "SQLSERVER";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strSQL = "Select  Getsubjectdeletedstatus(" + ViewState["CRFOBJECTID"].ToString() + ") from dual";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strSQL = "Select  dbo.Getsubjectdeletedstatus(" + ViewState["CRFOBJECTID"].ToString() + ") ";
                }
                strSubjectDeleteStatus = Convert.ToString(objDBHelper.ExecuteScalar(strSQL, dtrUpdate));

                if (strSubjectDeleteStatus.Trim() == string.Empty)
                {
                    objSubject = new Subject();
                    int CRFVisitId = Convert.ToInt32(ViewState["VISITID"]);
                    objSubject.UpdateSubjectStatus(strTrialName, ViewState["CRFOBJECTID"].ToString(), CRFVisitId, objDBHelper, dtrUpdate);
                }

                if (blnStatus)
                    dtrUpdate.Commit();
                else
                    dtrUpdate.Rollback();

            }
            catch (Exception ex)
            {
                dtrUpdate.Rollback();
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objSection != null)
                {
                    objSection = null;
                }
                if (objVisit != null)
                {
                    objVisit = null;
                }
                if (objQuery != null)
                {
                    objQuery = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
                if (objSubject != null)
                {
                    objSubject = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (dtblSection != null)
                {
                    dtblSection.Dispose();
                }
                if (objNotifyGroup != null)
                {
                    objNotifyGroup = null;
                }
                hinhClose.Value = "1";
                hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
                hinhVisitID.Value = ViewState["VISITID"].ToString();
               
            }
        }

    }
}