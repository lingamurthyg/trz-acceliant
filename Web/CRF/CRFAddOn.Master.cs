/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class acts as a master page for CRF.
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
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.CoreLibrary;
using System.Data;

namespace Acceliant.CRF
{
    public partial class CRFAddOnMaster : System.Web.UI.MasterPage
    {
        GlobalizationManager objGlobalization = new GlobalizationManager();
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        public string strBackFillCRFDet = string.Empty;
        public string strBackFillSubDet = string.Empty;
        public string strBackFillUnsch = string.Empty;
        public string strBackFillFollow = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            string strVersionID = string.Empty;
            string strSiteID = string.Empty;
            try
            {
                if (!IsPostBack)
                {
                    DataTable dtblPrivilege = new DataTable();
                    VisitManagement objVisitMgmt = new VisitManagement();
                    DataTable dtblQueryTable = new DataTable();
                    int intFormFlowApplicable = 0;

                    Initialize();
                    pnlMsg.Visible = false;

                    GetSubjectInfo(ref strVersionID, ref strSiteID);
                    ViewState["VERSIONID"] = strVersionID;
                    ViewState["SITEID"] = strSiteID;

                    Localization();
                    GetPrivileges(ref dtblPrivilege);
                    //Getting site type and Status -- Changed by jhansi on 28/7/15 bug Id 1328
                    DataTable dtblSite = GetSiteType(ViewState["SITEID"].ToString());
                    ViewState["SITETYPE"] = dtblSite.Rows[0]["SITETYPE"].ToString().Trim();
                    ViewState["SITESTATUS"] = dtblSite.Rows[0]["STATUS"].ToString().Trim();
                    ViewState["TRIALPAPER"] = GetTrialTerms();

                    GetLastVisitAndSection();
                    if (ViewState["SITETYPE"].ToString() == "E")
                        intFormFlowApplicable = objVisitMgmt.GetFormFlowInfo(ViewState["TRIALNAME"].ToString(), ViewState["VERSIONID"].ToString());

                    ViewState["FORMFLOWAPPLICABLE"] = intFormFlowApplicable;
                    SetVisitHideFlag(intFormFlowApplicable);
                    GetOpenQueries(ViewState["SITETYPE"].ToString(), ref dtblQueryTable);
                    ShowHideControls(dtblPrivilege);
                }
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exPageLoad);
            }
        }

        private void Initialize()
        {
            try
            {                
                ViewState["LOGINID"] = Session["LoginID"];
                ViewState["TRIALNAME"] = Session["TrialName"];
                ViewState["LANGUAGE"] = Session["Language"];
                ViewState["ROLEID"] = Session["RoleID"];
                ViewState["CRFOBJECTID"] = Session["CRFOBJECTID"];

                if (Request.QueryString["DELETEDVIEW"] != null)
                {
                    if (Request.QueryString["DELETEDVIEW"].ToString() == "Y")
                    {
                        ViewState["DELETEDVIEW"] = "Y";
                    }
                    else
                    {
                        ViewState["DELETEDVIEW"] = "N";
                    }
                }
                else
                {
                    ViewState["DELETEDVIEW"] = "N";
                }

                //Set backfill color 
                SetBackFill();

            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exInitialize);
            }
        }

        private void SetBackFill()
        {
            try
            {
                string strPageSelected = string.Empty;
                //strBackFillCRFDet = strBackFillSubDet = strBackFillUnsch = strBackFillFollow = "../Images/BackFill_" + Session["Theme"].ToString() + ".png";
                if (Request.QueryString["PAGESELCRF"] != null)
                {
                    strPageSelected = Request.QueryString["PAGESELCRF"];
                }
                switch (strPageSelected)
                {
                    case "CRF":
                        strBackFillCRFDet = "selectedlist-bg";
                        break;
                    case "SUBJECT":
                        strBackFillSubDet = "selectedlist-bg";
                        break;
                    case "UNSCH":
                        strBackFillUnsch = "selectedlist-bg";
                        break;
                    case "FOLLOW":
                        strBackFillFollow = "selectedlist-bg";
                        break;
                    default:
                        strBackFillCRFDet = "selectedlist-bg";
                        break;
                }
            }
            catch (Exception exSetBackFill)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exSetBackFill);
            }
        }

        private void GetOpenQueries(string pstrSiteType, ref DataTable dtblQueryTable)
        {
            try
            {
                Query objQuery = new Query();
                objQuery.GetOpenQueriesForSubject(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), pstrSiteType, ref dtblQueryTable);
            }
            catch
            {
                throw;
            }
        }

        private void GetLastVisitAndSection()
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                string strLastVisitID = string.Empty;
                string strLastSectionID = string.Empty;
                objVisitMgmt.GetLastVisitAndSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ref strLastVisitID, ref strLastSectionID);
                ViewState["VISITID"] = strLastVisitID;
                ViewState["SECTIONID"] = strLastSectionID;
            }
            catch
            {
                throw;
            }
        }

        private void ShowHideControls(DataTable pdtblPrivilege)
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();

                if (ViewState["SUBJECTESIGSTATUS"].ToString() != "NA")
                {
                    bool blnEnableEsign = objVisitMgmt.EnableEsign(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["SITETYPE"].ToString());
                    if (blnEnableEsign)
                    {
                        //lnkSignForm.Visible = true;
                        string strEsigStatus = string.Empty;
                        if(ViewState["SUBJECTESIGSTATUS"].ToString() == "SD")
                            strEsigStatus = "Revoke";
                        else
                            strEsigStatus = "Sign";

                        //lnkSignForm.Attributes.Add("onclick", "return OpenEsignPage('" + ViewState["CRFOBJECTID"].ToString() + "','','','" + ViewState["VERSIONID"].ToString() + "'," +
                        //                     "'" + ViewState["SUBJECTID"].ToString() + "','','SUBJECT','" + strEsigStatus + "')");

                    }
                    
                }
                foreach (DataRow drow in pdtblPrivilege.Rows)
                {
                    if (drow["PRIVILEGEID"].ToString() == "2106")
                    {
                        if (Convert.ToInt32(drow["PERMISSION"]) == 0)
                        {
                            tblUnsch.Visible = false;
                            tblFollow.Visible = false;
                        }
                    }

                    if (drow["PRIVILEGEID"].ToString() == "2114")
                    {
                        if (Convert.ToInt32(drow["PERMISSION"]) == 0)
                        {
                            //lnkSignForm.Visible = false;
                        }
                    }
                }
                switch (ViewState["SITETYPE"].ToString())
                {
                    case "P" :
                        //tblFollow.Visible = false; - Commented for paper followup visit implementation
                        //lnkSignForm.Visible = false;
                        break;
                }
                bool blnFVisitPresent = objVisitMgmt.IsFollowupVisitPresent(ViewState["TRIALNAME"].ToString(), ViewState["VERSIONID"].ToString());
                if (!blnFVisitPresent)
                    tblFollow.Visible = false;


                if (ViewState["DELETEDVIEW"].ToString() == "Y")
                {
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_CANNOTPERFORMOPERATIONDELETEDVIEW", ref strResourceDesc);
                    lkbCRFDet.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    lkbAddFollow.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    lkbSubject.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    lkbAddUnsch.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    //pnlSubjectNav.Visible = false;
                    //imgUpDown.Visible = false;
                    //lnkSignForm.Visible = false;
                }
                else
                {
                    if (Convert.ToString(ViewState["SITESTATUS"]) == "C")
                    {
                        strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_CLOSEDSITE", ref strResourceDesc);
                        lkbCRFDet.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                        lkbAddFollow.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                        lkbSubject.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                        lkbAddUnsch.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    }
                }
            }
            catch(Exception exShowHideControls)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exShowHideControls);
            }
        }

        private void Localization()
        {
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string[] strarrResourceLabels = { "RES_IMG_FORMPANEBOTTOM_CRFDET","RES_IMG_FORMPANEBOTTOM_SUBDET", 
                                                  "RES_IMG_FORMPANEBOTTOM_UNSCHVISIT","RES_IMG_FORMPANEBOTM_ADDFOLLOWUP",
                                                  "RES_LBL_SIGNFORM","RES_BTN_REVOKESIGN", "RES_MSG_SECTIONNOTRECEIVED","RES_MSG_ALLSECTIONSVISITSUNDELETED"};
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), strarrResourceLabels);
                lkbCRFDet.Text = dtblResources.Rows[0][1].ToString();
                lkbSubject.Text = dtblResources.Rows[1][1].ToString();
                lkbAddUnsch.Text = dtblResources.Rows[2][1].ToString();
                lkbAddFollow.Text = dtblResources.Rows[3][1].ToString();
                //if(ViewState["SUBJECTESIGSTATUS"].ToString() == "SD")
                //    lnkSignForm.Text = dtblResources.Rows[5][1].ToString();
                //else
                //    lnkSignForm.Text = dtblResources.Rows[4][1].ToString();
                ViewState["RES_MSG_SECTIONNOTRECEIVED"] = dtblResources.Rows[6][1].ToString();
                ViewState["ALLSECTIONSVISITSUNDELETED"] = dtblResources.Rows[7][1].ToString();
            }
            catch
            {
                throw;
            }
        }

        private void GetSubjectInfo(ref string pstrVersionID, ref string pstrSiteID)
        {
            try
            {
                Subject objSubject = new Subject();
                DataTable dtSubject = objSubject.GetSubjectinfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
                pstrSiteID = dtSubject.Rows[0]["SITEID"].ToString();
                pstrVersionID = dtSubject.Rows[0]["CURRVERSIONID"].ToString();
                ViewState["SUBJECTSTATUS"] = dtSubject.Rows[0]["SUBJECTSTATUS"].ToString();
                ViewState["SUBJECTID"] = dtSubject.Rows[0]["DISPSUBJECTID"].ToString();
                ViewState["SUBJECTLOCKSTATUS"] = dtSubject.Rows[0]["LOCKSTATUS"].ToString();

                if (dtSubject.Rows[0]["ESIGSTATUS"].ToString().Trim() == string.Empty)
                    ViewState["SUBJECTESIGSTATUS"] = "NA";
                else
                    ViewState["SUBJECTESIGSTATUS"] = dtSubject.Rows[0]["ESIGSTATUS"].ToString();

                if (ViewState["SUBJECTSTATUS"].ToString() == "T" || ViewState["SUBJECTSTATUS"].ToString() == "S" || ViewState["SUBJECTLOCKSTATUS"].ToString() == "L")
                {
                    tblUnsch.Visible = false;
                    tblFollow.Visible = false;
                }
            }
            catch(Exception exGetSubjectInfo)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exGetSubjectInfo);
            }
        }

        private void GetPrivileges(ref DataTable pdtblPrivilege)
        {
            try
            {
                string strPrivilegeIDs = "2106,2114";
                Role objRole = new Role();
                pdtblPrivilege = objRole.GetPrivilege(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(Session["RoleID"]), strPrivilegeIDs);
            }
            catch
            {
                throw;
            }
        }

        private DataTable GetSiteType(string pstrSiteID)
        {
            try
            {
                Site objSite = new Site();
                DataTable dtblSite = objSite.GetSiteInfo(ViewState["TRIALNAME"].ToString(), pstrSiteID);
                return dtblSite;
            }
            catch (Exception exGetSiteType)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exGetSiteType);
                return null;
            }
        }

        private string GetTrialTerms()
        {
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                string strTrialTerm = objCTAdmin.GetAttribDetails(ViewState["TRIALNAME"].ToString(),"CTTRIALTERMS","TRIALPAPER");
                return strTrialTerm;
            }
            catch 
            {
                throw;
            }
        }

        private void SetVisitHideFlag(int pintFormFlowApplicable)
        {
            try
            {
                
                VisitManagement objVisits = new VisitManagement();
                ViewState["VISITFLOW"] = objVisits.GetVisitHideFlag(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"]), ViewState["LOGINID"].ToString());
                if (ViewState["VISITFLOW"].ToString() == "1")
                {
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_ALT_HIDEVISITS", ref strResourceDesc);
                    //imgUpDown.ImageUrl = "~/images/up.png";
                }
                else
                {
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_ALT_SHOWVISITS", ref strResourceDesc);
                    //imgUpDown.ImageUrl = "~/images/down.png";
                }

                //imgUpDown.ToolTip = strResourceValue;
            }
            catch
            {
                throw;
            }
        }

        protected void lkbCRFDet_Click(object sender, EventArgs e)
        {
            strBackFillCRFDet = "selectedlist-bg";
            Server.Transfer("SectionCRF.aspx?PAGESELCRF=CRF&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString());
        }

        protected void lkbSubject_Click(object sender, EventArgs e)
        {
            strBackFillSubDet = "selectedlist-bg";
            int intFormFlowValue = 0;
            if (ViewState["SUBJECTSTATUS"].ToString() == "T" || ViewState["SUBJECTSTATUS"].ToString() == "S" || ViewState["SUBJECTLOCKSTATUS"].ToString() == "L")
            {
                intFormFlowValue = 1;
            }
            Server.Transfer("SubjectDetails.aspx?PAGESELCRF=SUBJECT&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&FORMFLOWAPPLICABLE=" + intFormFlowValue);
        }

        protected void lkbAddUnsch_Click(object sender, EventArgs e)
        {
            strBackFillUnsch = "selectedlist-bg";
            Server.Transfer("AddUnScheduledVisit.aspx?PAGESELCRF=UNSCH&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString());
        }

        protected void lkbAddFollow_Click(object sender, EventArgs e)
        {
            strBackFillFollow = "selectedlist-bg";
            Server.Transfer("AddFollowupVisit.aspx?PAGESELCRF=FOLLOW&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString());
        }
    }
}
