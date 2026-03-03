/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subject
File Name : SubjectSectionDelete.aspx.cs
Type : Subject Interface 
Description : This page is used to delete the section data
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 0.00
Created on : 03-Jul-2013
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
    public partial class SubjectSectionDelete : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        public enum SectionType
        {
            SRE = 1,
            MRE = 2,
            PUREMRE = 3,
        };

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strColor = Session["COLOR"].ToString();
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
                if (Request.QueryString["SITETYPE"] != null)
                    ViewState["SITETYPE"] = Request.QueryString["SITETYPE"].ToString();
                if (Request.QueryString["TYPE"] != null)
                    ViewState["TYPE"] = Request.QueryString["TYPE"].ToString();                

                hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
                hinhVisitID.Value = ViewState["VISITID"].ToString();
                hinhSectionId.Value = ViewState["SECTIONID"].ToString();
                lblVisitAndSectionName.Text = ViewState["SECTIONNAME"].ToString();

            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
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
            Query objQuery = null;
            try
            {
                string[] strarrResourceId = new string[15];
                strarrResourceId[0] = "RES_SUBSECDEL_DELSEC";
                strarrResourceId[1] = "RES_SUBSECDEL_DELETE";
                strarrResourceId[2] = "RES_SUBSECDEL_COMMENT";
                strarrResourceId[3] = "RES_SUBSECDEL_DISPMSG_I";
                strarrResourceId[4] = "RES_SUBSECDEL_DISPMSG_II";
                strarrResourceId[5] = "RES_BTN_DELETE";
                strarrResourceId[6] = "RES_LBL_CANCEL";
                strarrResourceId[7] = "RES_SUBSECDEL_ALRT_INPUTCOM";
                strarrResourceId[8] = "RES_SUBSECDEL_ALRT_COMVALD";
                strarrResourceId[9] = "RES_LBL_SECTIONDELETED";
                strarrResourceId[10] = "RES_MSG_QUERYCLOSEDDURINGDELETE";
                strarrResourceId[11] = "RES_LBL_SECTIONUNDELETED";
                strarrResourceId[12] = "RES_LBL_SUBUNDELPOPUP_PAGE_HEADER";
                strarrResourceId[13] = "RES_BTN_UNDELETE";
                strarrResourceId[14] = "RES_SUBSECUNDEL_DISPMSG_II";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                objQuery = new Query();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                if(ViewState["TYPE"].ToString() == "Delete")
                {
                    lblDeleteSection.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                    cmdDelete.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                    lblDelete.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    lblDeleteSection.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    lblDelete.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                    cmdDelete.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                }
               
                lblComments.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                if (Convert.ToString(ViewState["TYPE"]) == "Delete")
                    lblWarningMsg.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();             
                else
                    lblWarningMsg.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["QUERYEXISTMSG"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                bool blnOpenQry = objQuery.IsOpenQueryExist(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["SITETYPE"].ToString());
                if (blnOpenQry)
                    lblWarningMsg.Text = ViewState["QUERYEXISTMSG"].ToString();

                ViewState["SECTIONDELETED"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["QUERYCLOSEDMSG"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["SECTIONUNDELETED"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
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
                if (objQuery != null)
                {
                    objQuery = null;
                }
            }
        }

        protected void cmdDelete_Click(object sender, EventArgs e)
        {
            DBHelper objDBHelper = null;
            SectionManagement objSection = null;
            Subject objSubject = null;
            Query objQuery = null;
            AuditTrails objAuditTrail = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            string strSectionType = string.Empty;
            string strSecType = string.Empty;
            bool blnStatus = false;
            string strComment = string.Empty;
            string strFlag = string.Empty;
            NotifyGroup objNotifyGroup = null;
            try
            {                
                if (Convert.ToString(ViewState["TYPE"]) == "Delete")
                {
                    strComment = "RES_LBL_SECTIONDELETED";
                    strFlag = "Delete";

                }
                else
                {
                    strComment = "RES_LBL_SECTIONUNDELETED";
                    strFlag = "UnDelete";
                }
                objDBHelper = new DBHelper(strTrialName);
                objSection = new SectionManagement();
                objQuery = new Query();
                objAuditTrail = new AuditTrails();
                objNotifyGroup = new NotifyGroup();
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();

                objSection.GetSectionType(strTrialName, ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strSectionType);
                if (strSectionType == Convert.ToString(SectionType.SRE))
                    strSecType = "SRE";
                else if (strSectionType == Convert.ToString(SectionType.MRE))
                    strSecType = "MRE";
                else if (strSectionType == Convert.ToString(SectionType.PUREMRE))
                    strSecType = "PUREMRE";

                if (Convert.ToString(ViewState["TYPE"]) == "Delete")
                {
                    objQuery.DeleteQuery(strTrialName, strLanguage, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), txtReason.Text, strComment, ViewState["QUERYCLOSEDMSG"].ToString(), ViewState["SITETYPE"].ToString(), "Section", objDBHelper, dtrUpdate, ref blnStatus);
                }
                else
                {
                    objQuery.UnDeleteQuery(strTrialName, strLanguage, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), txtReason.Text, strComment, ViewState["QUERYCLOSEDMSG"].ToString(), ViewState["SITETYPE"].ToString(), "Section", objDBHelper, dtrUpdate, ref blnStatus);
                }
                objSection.DeleteUndeleteSection(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["SECTIONNAME"].ToString(), ViewState["VERSIONID"].ToString(), ViewState["SITETYPE"].ToString(), strSecType, "Section", Convert.ToString(ViewState["TYPE"]), objDBHelper, dtrUpdate, ref blnStatus);
                objSection.UpdateVisitStatusForDelete(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), "H", "Section", strFlag, objDBHelper, dtrUpdate, ref blnStatus);
                //objSection.UpdateVisitSectionStatus(strTrialName, strLoginID, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), "H", "Section", strFlag, objDBHelper, dtrUpdate, ref blnStatus);
                objAuditTrail.LogCRFAuditTrails(strTrialName, strLanguage, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), string.Empty, string.Empty, ViewState["VERSIONID"].ToString(),
                                                  strLoginID, "U", Session["DEVICETYPE"].ToString(), string.Empty, string.Empty, strComment, txtReason.Text, objDBHelper, dtrUpdate);

                if (Convert.ToString(ViewState["TYPE"]) == "Delete")
                {
                    objNotifyGroup.NotifyGroupSection(ViewState["SECTIONID"].ToString(), ViewState["VISITID"].ToString(), ViewState["CRFOBJECTID"].ToString(), string.Empty, "H", strTrialName);
                }
                else
                {
                    objNotifyGroup.NotifyGroupSection(ViewState["SECTIONID"].ToString(), ViewState["VISITID"].ToString(), ViewState["CRFOBJECTID"].ToString(), string.Empty, "S", strTrialName);
                }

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
                if (objQuery != null)
                {
                    objQuery = null;
                }
                if (objAuditTrail != null)
                {
                    objAuditTrail = null;
                }
                if (dconUpdate != null)
                {
                    dconUpdate = null;
                }
                if (dtrUpdate != null)
                {
                    dtrUpdate = null;
                }
                if (objNotifyGroup != null)
                {
                    objNotifyGroup = null;
                }
                hinhClose.Value = "1";
                hinhType.Value = ViewState["TYPE"].ToString();
                hinhCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
                hinhVisitID.Value = ViewState["VISITID"].ToString();
                hinhSectionId.Value = ViewState["SECTIONID"].ToString();
            }
        }

      
    }
}