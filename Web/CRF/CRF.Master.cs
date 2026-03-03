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
    public partial class CRFMaster : System.Web.UI.MasterPage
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
                    SetTreeHideFlag();
                    GetOpenQueries(ViewState["SITETYPE"].ToString(), ref dtblQueryTable);
                    LoadVisits(intFormFlowApplicable, ViewState["VISITID"].ToString(), dtblQueryTable);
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
                ////hardcoded
                //Session["LoginID"] = "Admin";
                //Session["TrialName"] = "SQLTEST";
                //Session["Language"] = "english";
                //Session["RoleID"] = 1;
                //Session["CRFOBJECTID"] = 203;
                //Session["COLOR"] = "#2D4C6B";
                //Session["INSERTDATACASE"] = "NORMAL";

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
                        if (Convert.ToString(ViewState["SUBJECTSTATUS"]) != "S")
                        {
                            lnkSignForm.Visible = true;
                            string strEsigStatus = string.Empty;
                            if (ViewState["SUBJECTESIGSTATUS"].ToString() == "SD")
                                strEsigStatus = "Revoke";
                            else
                                strEsigStatus = "Sign";

                            lnkSignForm.Attributes.Add("onclick", "return OpenEsignPage('" + ViewState["CRFOBJECTID"].ToString() + "','','','" + ViewState["VERSIONID"].ToString() + "'," +
                                                 "'" + ViewState["SUBJECTID"].ToString() + "','','SUBJECT','" + strEsigStatus + "')");
                        }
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
                            lnkSignForm.Visible = false;
                        }
                    }
                }
                switch (ViewState["SITETYPE"].ToString())
                {
                    case "P" :
                        //tblFollow.Visible = false; - Commented for paper followup visit implementation
                        lnkSignForm.Visible = false;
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
                    pnlSubjectNav.Visible = false;
                    imgUpDown.Visible = false;
                    lnkSignForm.Visible = false;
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
                if(ViewState["SUBJECTESIGSTATUS"].ToString() == "SD")
                    lnkSignForm.Text = dtblResources.Rows[5][1].ToString();
                else
                    lnkSignForm.Text = dtblResources.Rows[4][1].ToString();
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
                    imgUpDown.ImageUrl = "~/images/up.png";
                }
                else
                {
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_ALT_SHOWVISITS", ref strResourceDesc);
                    imgUpDown.ImageUrl = "~/images/down.png";
                }

                imgUpDown.ToolTip = strResourceValue;
            }
            catch
            {
                throw;
            }
        }

        private void SetTreeHideFlag()
        {
            try
            {
                VisitManagement objVisits = new VisitManagement();
                ViewState["TREEHIDE"] = objVisits.GetTreeHideFlag(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString());
                if (ViewState["TREEHIDE"].ToString() == "1")
                {
                    spanTree.Style["Display"] = "none";
                    tdExpand.Style["Display"] = "none";
                    imgShowTree.ImageUrl = "~/images/hide.png";
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_ALT_SHOWVISITTREE", ref strResourceDesc);
                }
                else
                {
                    spanTree.Style["Display"] = "block";
                    tdExpand.Style["Display"] = "";
                    imgShowTree.ImageUrl = "~/images/show.png";
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_ALT_HIDEVISITTREE", ref strResourceDesc);
                }

                imgShowTree.ToolTip = strResourceValue;
            }
            catch
            {
                throw;
            }
        }

        private void LoadVisits(int pintFormFlowApplicable, string pstrVisitID, DataTable pdtblQueryTable)
        {
            try
            {
                VisitManagement objVisits = new VisitManagement();
                DataTable objDTAllVisit = objVisits.GetAllVisitForCRFObject(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["CRFOBJECTID"]));
                DataTable objDTVisits = objVisits.GetVisitSectionListForSpeVisit(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                                      ViewState["SITETYPE"].ToString(), ViewState["DELETEDVIEW"].ToString(), Convert.ToInt16(Session["RoleID"]), Convert.ToString(ViewState["VISITID"]));
                ////if (objDTVisits.Rows.Count > 0)
                if (objDTAllVisit.Rows.Count > 0)
                {
                    
                    DataView dv = objDTVisits.DefaultView;

                    string[] arrstrVisits = { "VISITID", "VISITNAME", "VISITTYPE", "VISITORDER", "VISITSTATUS", "VISITLOCKSTATUS", "VISITFREEZESTATUS" };
                    DataTable objDTTemp = dv.ToTable(true, arrstrVisits);

                    //Loading Visits
                    DataRow[] drowArrAllVisit = objDTAllVisit.Select(" VISITTYPE = 0", "VISITORDER ASC");
                    foreach (DataRow drowVisit in drowArrAllVisit)
                    {
                        if (Convert.ToInt32(drowVisit["VISITID"]) != Convert.ToInt32(ViewState["VISITID"]))
                        {
                            LoadEmptySections(Convert.ToString(drowVisit["VISITNAME"]), Convert.ToString(drowVisit["VISITID"]), -1);
                        }
                        else
                        {
                            DataRow[] drowArr = objDTTemp.Select(" VISITTYPE = 0 AND VISITID=" + Convert.ToString(drowVisit["VISITID"]), "VISITORDER ASC");
                            foreach (DataRow drow in drowArr)
                            {
                                LoadSections(drow["VISITTYPE"].ToString(), drow["VISITNAME"].ToString(), drow["VISITID"].ToString(),
                                            pintFormFlowApplicable, objDTVisits, drow["VISITSTATUS"].ToString(), drow["VISITLOCKSTATUS"].ToString(), drow["VISITFREEZESTATUS"].ToString(), pdtblQueryTable, -1);
                            }
                        }
                    }

                    drowArrAllVisit = objDTAllVisit.Select(" VISITTYPE IN (1,4) ", "VISITORDER ASC");
                    foreach (DataRow drowVisit in drowArrAllVisit)
                    {
                        if (Convert.ToInt32(drowVisit["VISITID"]) != Convert.ToInt32(ViewState["VISITID"]))
                        {
                            LoadEmptySections(Convert.ToString(drowVisit["VISITNAME"]), Convert.ToString(drowVisit["VISITID"]), -1);
                        }
                        else
                        {
                            DataRow[] drowArr = objDTTemp.Select(" VISITTYPE  IN (1,4) AND VISITID=" + Convert.ToString(drowVisit["VISITID"]), "VISITORDER ASC");
                            foreach (DataRow drow in drowArr)
                            {
                                LoadSections(drow["VISITTYPE"].ToString(), drow["VISITNAME"].ToString(), drow["VISITID"].ToString(),
                                             pintFormFlowApplicable, objDTVisits, drow["VISITSTATUS"].ToString(), drow["VISITLOCKSTATUS"].ToString(), drow["VISITFREEZESTATUS"].ToString(), pdtblQueryTable, -1);
                            }
                        }

                    }

                    drowArrAllVisit = objDTAllVisit.Select(" VISITTYPE = 3 ", "VISITORDER ASC");
                    foreach (DataRow drowVisit in drowArrAllVisit)
                    {
                        if (Convert.ToInt32(drowVisit["VISITID"]) != Convert.ToInt32(ViewState["VISITID"]))
                        {
                            LoadEmptySections(Convert.ToString(drowVisit["VISITNAME"]), Convert.ToString(drowVisit["VISITID"]), -1);
                        }
                        else
                        {
                            DataRow[] drowArr = objDTTemp.Select(" VISITTYPE  = 3 AND VISITID=" + Convert.ToString(drowVisit["VISITID"]), "VISITORDER ASC");
                            foreach (DataRow drow in drowArr)
                            {
                                LoadSections(drow["VISITTYPE"].ToString(), drow["VISITNAME"].ToString(), drow["VISITID"].ToString(),
                                             pintFormFlowApplicable, objDTVisits, drow["VISITSTATUS"].ToString(), drow["VISITLOCKSTATUS"].ToString(), drow["VISITFREEZESTATUS"].ToString(), pdtblQueryTable, -1);
                            }
                        }
                    }

                    drowArrAllVisit = objDTAllVisit.Select(" VISITTYPE = 2 ", "VISITORDER ASC");
                    if (drowArrAllVisit.Length > 0)
                    {
                        TreeNode tNode = new TreeNode();
                        tNode.ImageUrl = "~/images/visitfolder.png";
                        tNode.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_UNSCHEDULEDVISITS", ref strResourceDesc);
                        tvVisits.Nodes.Add(tNode);
                        if (Convert.ToInt32(ViewState["VISITID"]) < 6000 || Convert.ToInt32(ViewState["VISITID"]) >= 8000)
                        {
                            tNode.Collapse();
                        }
                        foreach (DataRow drowVisit in drowArrAllVisit)
                        {
                            if (Convert.ToInt32(drowVisit["VISITID"]) != Convert.ToInt32(ViewState["VISITID"]))
                            {
                                LoadEmptySections(Convert.ToString(drowVisit["VISITNAME"]), Convert.ToString(drowVisit["VISITID"]), tvVisits.Nodes.Count - 1);
                            }
                            else
                            {
                                DataRow[] drowArr = objDTTemp.Select(" VISITTYPE  = 2 AND VISITID=" + Convert.ToString(drowVisit["VISITID"]), "VISITORDER ASC");
                                foreach (DataRow drow in drowArr)
                                {
                                    LoadSections(drow["VISITTYPE"].ToString(), drow["VISITNAME"].ToString(), drow["VISITID"].ToString(),
                                                                    pintFormFlowApplicable, objDTVisits, drow["VISITSTATUS"].ToString(), drow["VISITLOCKSTATUS"].ToString(), drow["VISITFREEZESTATUS"].ToString(),
                                                                    pdtblQueryTable, tvVisits.Nodes.Count - 1);
                                }
                            }
                        }
                    }
                }
                else
                {
                    pnlSubjectNav.Visible = false;
                    pnlUpdate.Visible = false;
                    pnlLoadFullPage.Visible = false;
                    pnlMsg.Visible = true;
                    lblStatusMsg.Text = ViewState["ALLSECTIONSVISITSUNDELETED"].ToString();
                }
            }
            catch
            {
                throw;
            }
        }
        private void LoadEmptySections(string pstrVisitName, string pstrVisitID, int pintNodePos)
        {
            TreeNode tnNode = new TreeNode();
            tnNode.Text = pstrVisitName;
            tnNode.Value = pstrVisitID;
            tnNode.ImageUrl = "~/images/visitfolder.png";
            TreeNode tnChildNode = new TreeNode();
            tnChildNode.Text = "";
            tnNode.ChildNodes.Add(tnChildNode);
            if (pintNodePos != -1)
            {
                tvVisits.Nodes[pintNodePos].ChildNodes.Add(tnNode);
            }
            else
            {
                tvVisits.Nodes.Add(tnNode);
            }
        }
        private void LoadSections(string pstrVisitType, string pstrVisitName, string pstrVisitID, int pintFormFlowApplicable, DataTable pdtblVisits, string pstrVisitStatus,
                                  string  pstrVisitLockStatus, string pstrVisitFreezeStatus, DataTable pdtblQueryTable, int pintNodePos )
        {
            int intSignCountForVisit = 0;
            try
            {
                //To hide scheduled visits which are not submitted.
                if ((pstrVisitType == "1" || pstrVisitType == "4")
                    && ViewState["SHOWNEXTVISIT"] != null && Convert.ToInt32(ViewState["VISITFLOW"]) == 0
                    && ViewState["SITETYPE"].Equals("E"))
                {
                    if (Convert.ToBoolean(ViewState["SHOWNEXTVISIT"]) == true)
                    {
                        ViewState["SHOWNEXTVISIT"] = false;
                    }
                    else
                    {
                        return;
                    }
                }
                TreeNode tnNode = new TreeNode();
                tnNode.Text = pstrVisitName;
                tnNode.Value = pstrVisitID;

                if (pstrVisitID == ViewState["VISITID"].ToString())//Added
                {
                    DataRow[] drowQry = pdtblQueryTable.Select(" VISITID = '" + pstrVisitID + "'");
                    int intCount = 0;
                    if (drowQry.Length > 0)
                        intCount = Convert.ToInt32(drowQry[0]["QRYCOUNT"]);

                    // Sections Condition
                    string strSectionFilter = "VISITID = " + pstrVisitID;
                    if (ViewState["SITETYPE"].ToString() == "P")
                        strSectionFilter += " AND CRFTRACKPAGESTATUS IS NOT NULL AND CRFTRACKPAGESTATUS IN('1','5','6','8','9')"; //Receive (or) Entry (or) 
                    DataRow[] drowColl = pdtblVisits.Select(strSectionFilter + " AND STATUS NOT IN('I','C') ");

                    //For displaying icons for visits
                    if (pstrVisitType.Equals("0"))
                    {
                        if (drowColl.Length > 1)
                            tnNode.ImageUrl = "~/images/visitfolder.png";
                        else
                            tnNode.ImageUrl = "~/images/visitcomplete.png";
                    }
                    else
                    {
                        if (drowColl.Length > 1)
                            tnNode.ImageUrl = "~/images/visitfolder.png";
                        else
                            tnNode.ImageUrl = "~/images/visitcomplete.png";
                    }

                    ////tnNode.Text = pstrVisitName;

                    if (intCount > 0)
                    {
                        tnNode.Text += DrawTreeNodeWithImage("outstandingqry.png", string.Empty);
                    }
                    string strsignStatus = "VISITID = " + pstrVisitID + " AND (ESIGSTATUS = 'RQ' OR ESIGSTATUS ='IV') ";
                    DataRow[] drowStatus = pdtblVisits.Select(strsignStatus);
                    int lintStatuscnt = Convert.ToInt32(drowStatus.Length);
                    DataRow[] drowNAStatus = pdtblVisits.Select("VISITID = " + pstrVisitID + " AND ESIGSTATUS = 'NA'");
                    int lintNAStatuscnt = Convert.ToInt32(drowNAStatus.Length);
                    DataRow[] drowSections = pdtblVisits.Select("VISITID = " + pstrVisitID);
                    int lintSectioncnt = Convert.ToInt32(drowSections.Length);
                    //Loading Sections 

                    drowColl = pdtblVisits.Select(strSectionFilter, " TABORDER ASC ");
                    int intvisitsigncnt = 0;
                    int intvisitsignreq = 0;
                    foreach (DataRow drow in drowColl)
                    {
                        TreeNode tnChildNode = new TreeNode();
                        tnChildNode.Text = drow["SECTIONLABEL"].ToString();
                        if (drow["SECSTATUS"].ToString() == "Incomplete" || drow["SECSTATUS"].ToString() == "Deleted")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["QUERYSTATUS"].ToString() == "True")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["QUERYSTATUS"].ToString() == "True")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Monitored" && drow["QUERYSTATUS"].ToString() == "True")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "SignatureRequired")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Monitored" && drow["QUERYSTATUS"].ToString() == "False")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }
                        else if (drow["SECSTATUS"].ToString() == "Locked" && drow["QUERYSTATUS"].ToString() == "False")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }
                        else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["ESIGSTATUS"].ToString() == "NA" && drow["QUERYSTATUS"].ToString() == "False")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }
                        else if (drow["SECSTATUS"].ToString() == "Signed")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }


                        //Setting right side and lock icons
                        if (drow["STATUS"].ToString() == "I" || drow["STATUS"].ToString() == "C" || drow["FORCECOMPLETE"].ToString() == "Y")
                        {
                            if (drow["MONITORSTATUS"].ToString() == "M")
                                tnChildNode.ImageUrl = "~/images/monitor.png";

                            if (drow["FREEZESTATUS"].ToString() == "Z") // Freezed
                                tnChildNode.ImageUrl = "~/images/freeze.png";

                            if (drow["LOCKSTATUS"].ToString() == "L") // Locked
                                tnChildNode.ImageUrl = "~/images/lock.png";

                            if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                            {
                                if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                                {
                                    tnChildNode.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                                    // intSignCountForVisit = 1;
                                }
                                else if (drow["ESIGSTATUS"].ToString() == "SD")
                                {
                                    tnChildNode.Text += DrawTreeNodeWithImage("signed.png", string.Empty);
                                    //intSignCountForVisit++;
                                }
                            }
                        }
                        else
                        {
                            if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                            {
                                if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                                {
                                    tnChildNode.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                                    // intSignCountForVisit = 1;
                                }
                            }

                            if ((Convert.ToString(drow["VISITSTATUS"]) == "A" && Convert.ToString(drow["STATUS"]) == "M") || (Convert.ToString(drow["VISITSTATUS"]) == "E" && Convert.ToString(drow["STATUS"]) == "M"))
                            {
                                if (drow["FREEZESTATUS"].ToString() == "Z") // Freezed
                                    tnChildNode.ImageUrl = "~/images/freeze.png";

                                if (drow["LOCKSTATUS"].ToString() == "L") // Locked
                                    tnChildNode.ImageUrl = "~/images/lock.png";
                            }
                        }
                        // set query icon for section
                        if (intCount > 0)
                        {
                            for (int iter = 0; iter < drowQry.Length; iter++)
                            {
                                if (drow["SECTIONID"].ToString() == drowQry[iter]["SECTIONID"].ToString())
                                {
                                    if (Convert.ToInt32(drowQry[iter]["QRYCOUNT"]) > 0)
                                    {
                                        tnChildNode.Text += DrawTreeNodeWithImage("outstandingqry.png", string.Empty);
                                    }
                                }
                            }
                        }

                        if (ViewState["SITETYPE"].ToString() == "P")
                        {
                            if (drow["PASSSTATUS"].ToString() == "O")
                            {
                                tnChildNode.Text += DrawTreeNodeWithImage("Pass1.png", string.Empty);
                            }
                            else if (drow["PASSSTATUS"].ToString() == "T")
                            {
                                tnChildNode.Text += DrawTreeNodeWithImage("Pass2.png", string.Empty);
                            }
                        }

                        if (pintFormFlowApplicable == 1)
                        {
                            if (Convert.ToInt32(drow["ISCURRENT"]) == 0)
                                tnChildNode.ImageUrl = "~/images/formflow.png";
                        }
                        string strRedirectPath = "SectionCRF.aspx?NavFlag=TREE&VisitID=" + pstrVisitID + "&SectionID=" + drow["SECTIONID"].ToString() + "&DELETEDVIEW=" + Convert.ToString(ViewState["DELETEDVIEW"]);
                        tnChildNode.NavigateUrl = strRedirectPath;
                        tnNode.ChildNodes.Add(tnChildNode);
                        if (pstrVisitID == ViewState["VISITID"].ToString() && drow["SECTIONID"].ToString() == ViewState["SECTIONID"].ToString())
                        {
                            tnChildNode.Selected = true;
                        }

                        if (lintNAStatuscnt != lintSectioncnt & intvisitsigncnt == 0)
                        {
                            if (intvisitsignreq == 0)
                            {
                                if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                                {
                                    if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                                    {
                                        intvisitsignreq = 1;
                                        tnNode.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                                    }
                                }
                            }
                        }
                    }
                    if (lintNAStatuscnt != lintSectioncnt)
                    {
                        if (lintStatuscnt == 0)
                            tnNode.Text += DrawTreeNodeWithImage("signed.png", string.Empty);
                    }
                    tnNode.Collapse();
                    if (pstrVisitStatus == "A") // Cancelled visit
                    {
                        tnNode.ImageUrl = "~/images/cancelled.png";
                    }

                    if (pstrVisitFreezeStatus == "Z") // Locked visit
                    {
                        tnNode.ImageUrl = "~/images/freeze.png";
                    }
                    if (pstrVisitLockStatus == "L") // Locked visit
                    {
                        tnNode.ImageUrl = "~/images/lock.png";
                    }

                    ////if (pintNodePos != -1)
                    ////{
                    ////    tvVisits.Nodes[pintNodePos].ChildNodes.Add(tnNode);
                    ////}
                    ////else
                    ////{
                    ////    tvVisits.Nodes.Add(tnNode);
                    ////}
                    if (pstrVisitID == ViewState["VISITID"].ToString())
                        tnNode.Expand();

                    if (ViewState["DELETEDVIEW"].ToString() != "Y")
                    {
                        tnNode.Text += DrawTreeNodeWithImage("summary.png", "../CRF/VisitSummary.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                                         "&VISITID=" + pstrVisitID +
                                         "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&FORMFLOWAPPLICABLE=" + ViewState["FORMFLOWAPPLICABLE"].ToString());
                    }
                }
                else
                {
                    TreeNode tnChildNode = new TreeNode();
                    tnChildNode.Text = "";
                    tnNode.ChildNodes.Add(tnChildNode);
                }
                if (pintNodePos != -1)
                {
                    tvVisits.Nodes[pintNodePos].ChildNodes.Add(tnNode);
                }
                else
                {
                    tvVisits.Nodes.Add(tnNode);
                }
            }
            catch
            {
                throw;
            }
        }

        private string DrawTreeNodeWithImage(string pstrImageFileName, string pstrURL)
        {
            if (pstrURL != string.Empty)
                pstrURL = " href='" + pstrURL + "' ";
            return "<a " + pstrURL + " class='treeAnchorStyle'><img align='middle' src='../images/" + pstrImageFileName + "' border='0'/></a>";
        }
        protected void imgShowHide_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                VisitManagement objVisits = new VisitManagement();
                int intShowHide = 0;
                if (Convert.ToInt32(ViewState["VISITFLOW"]) == 0)
                    intShowHide = 1;

                objVisits.UpdateVisitHideFlag(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"]), intShowHide, ViewState["LOGINID"].ToString());
            }
            catch (Exception ExShowHide)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExShowHide);
            }
            finally
            {
                Server.Transfer("SectionCRF.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString());
            }
        }

        protected void imgBtnNext_Click(object sender, ImageClickEventArgs e)
        {
            CRFHandler objCRFHandler = new CRFHandler();
            try
            {
                string strNextCRFObjectID = string.Empty;
                objCRFHandler.GetPrevNextSubject(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), ViewState["CRFOBJECTID"].ToString(), "N", ref strNextCRFObjectID); // 1- Next CRFobjectID
                if (strNextCRFObjectID == string.Empty)
                    strNextCRFObjectID = ViewState["CRFOBJECTID"].ToString();
                try
                {
                    Session["CRFOBJECTID"] = strNextCRFObjectID;

                }
                catch { }
            }
            catch (Exception exImgBtnNextClick)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exImgBtnNextClick);
            }
            finally
            {
                Response.Redirect("~/CRF/SectionCRF.aspx?TRANID=CT101");
                ViewState["VISITID"] = null;
                ViewState["SECTIONID"] = null;
            }
        }

        protected void imgBtnPrev_Click(object sender, ImageClickEventArgs e)
        {
            CRFHandler objCRFHandler = new CRFHandler();
            try
            {
                string strNextCRFObjectID = string.Empty;
                objCRFHandler.GetPrevNextSubject(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), ViewState["CRFOBJECTID"].ToString(), "P", ref strNextCRFObjectID); // 0- Prev CRFobjectID
                if (strNextCRFObjectID == string.Empty)
                {
                    strNextCRFObjectID = ViewState["CRFOBJECTID"].ToString();
                }
                try
                {
                    Session["CRFOBJECTID"] = strNextCRFObjectID;

                }
                catch { }
            }
            catch (Exception ExImgBtnNextClick)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExImgBtnNextClick);
            }
            finally
            {
                Response.Redirect("~/CRF/SectionCRF.aspx?TRANID=CT101");
                ViewState["VISITID"] = null;
                ViewState["SECTIONID"] = null;
            }
        }

        protected void btnGo_Click(object sender, EventArgs e)
        {
            CRFHandler objCRFHandler = new CRFHandler();
            try
            {
                bool blnSubjectAccessible = false;
                string strNextCRFObjectID = string.Empty;
                objCRFHandler.IsSubjectAccessible(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), txtSubjectID.Text.Trim(), ref blnSubjectAccessible, ref strNextCRFObjectID);
                if (!blnSubjectAccessible)
                {
                    strNextCRFObjectID = ViewState["CRFOBJECTID"].ToString();
                }

                Session["CRFOBJECTID"] = strNextCRFObjectID;

            }
            catch (Exception exImgBtnNextClick)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exImgBtnNextClick);
            }
            finally
            {
                Response.Redirect("~/CRF/SectionCRF.aspx?TRANID=CT101");
                ViewState["VISITID"] = null;
                ViewState["SECTIONID"] = null;
            }
        }

        protected void tvVisits_Load(object sender, EventArgs e)
        {
            if (pnlUpdate.Visible == true)
            {
                if (tvVisits.SelectedNode != null)
                {
                    if (tvVisits.SelectedNode.ChildNodes.Count == 0 && tvVisits.SelectedNode.Depth == 0 && Convert.ToString(ViewState["SITETYPE"]) == "P")
                    {
                        ScriptManager.RegisterStartupScript(Page, GetType(), "", "<script>alert('" + Convert.ToString(ViewState["RES_MSG_SECTIONNOTRECEIVED"]) + "');</script>", false);
                    }
                    if (tvVisits.SelectedNode.Expanded == true)
                        tvVisits.SelectedNode.Collapse();
                    else
                        tvVisits.SelectedNode.Expand();
                }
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
            Server.Transfer("~/CRF/SubjectDetails.aspx?PAGESELCRF=SUBJECT&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&FORMFLOWAPPLICABLE=" + intFormFlowValue);
        }

        protected void lkbAddUnsch_Click(object sender, EventArgs e)
        {
            strBackFillUnsch = "selectedlist-bg";
            Server.Transfer("~/CRF/AddUnScheduledVisit.aspx?PAGESELCRF=UNSCH&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString());
        }

        protected void lkbAddFollow_Click(object sender, EventArgs e)
        {
            strBackFillFollow = "selectedlist-bg";
            Server.Transfer("~/CRF/AddFollowupVisit.aspx?PAGESELCRF=FOLLOW&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString());
        }

        protected void imgShowTree_Click(object sender, ImageClickEventArgs e)
        {
            try
            {
                VisitManagement objVisits = new VisitManagement();
                int intShowHide = 0;

                if (Convert.ToInt32(ViewState["TREEHIDE"]) == 0)
                    intShowHide = 1;

                objVisits.UpdateTreeHideFlag(ViewState["TRIALNAME"].ToString(), intShowHide, ViewState["LOGINID"].ToString());
            }
            catch (Exception ExShowHide)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExShowHide);
            }
            finally
            {
                Server.Transfer("SectionCRF.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString());
            }
        }

        protected void tvVisits_SelectedNodeChanged(object sender, EventArgs e)
        {
            string Visitname=tvVisits.SelectedNode.Text;
            Visitname = Visitname.Split(new string[] { "<a" }, StringSplitOptions.None)[0];
            string VisitId = tvVisits.SelectedNode.Value;            
            string strUnSchMsg= objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_UNSCHEDULEDVISITS", ref strResourceDesc);
            TreeNode tnNode = tvVisits.SelectedNode;
            tnNode.Text = Visitname;
            VisitManagement objVisits = new VisitManagement();

            DataTable objDTVisits = null;
            if (Visitname != strUnSchMsg)
            {
                tvVisits.SelectedNode.ChildNodes.Clear();
                objDTVisits=objVisits.GetVisitSectionListForSpeVisit(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                         ViewState["SITETYPE"].ToString(), ViewState["DELETEDVIEW"].ToString(), Convert.ToInt16(Session["RoleID"]), VisitId);
                DataView dv = objDTVisits.DefaultView;
            string[] arrstrVisits = { "VISITID", "VISITNAME", "VISITTYPE", "VISITORDER", "VISITSTATUS", "VISITLOCKSTATUS", "VISITFREEZESTATUS" };
            DataTable objDTTemp = dv.ToTable(true, arrstrVisits);
            DataRow[] drowArr = objDTTemp.Select(" VISITID=" + VisitId, "VISITORDER ASC");
            DataTable dtblQueryTable = new DataTable();
            GetOpenQueries(ViewState["SITETYPE"].ToString(), ref dtblQueryTable);
            int lintFormFlowApplicable = Convert.ToInt16(ViewState["FORMFLOWAPPLICABLE"]);
            foreach (DataRow drow in drowArr)
            {
                LoadSelctVisitSections(tnNode,drow["VISITTYPE"].ToString(), drow["VISITNAME"].ToString(), drow["VISITID"].ToString(),
                             lintFormFlowApplicable, objDTVisits, drow["VISITSTATUS"].ToString(), drow["VISITLOCKSTATUS"].ToString(), drow["VISITFREEZESTATUS"].ToString(), dtblQueryTable, -1);
            }
            }
            else
            {
                tnNode.Expand();
            }
            
        }
        private void LoadSelctVisitSections(TreeNode tnNode,string pstrVisitType, string pstrVisitName, string pstrVisitID, int pintFormFlowApplicable, DataTable pdtblVisits, string pstrVisitStatus,
                                  string pstrVisitLockStatus, string pstrVisitFreezeStatus, DataTable pdtblQueryTable, int pintNodePos)
        {
            int intSignCountForVisit = 0;
            try
            {
                //To hide scheduled visits which are not submitted.
                if ((pstrVisitType == "1" || pstrVisitType == "4")
                    && ViewState["SHOWNEXTVISIT"] != null && Convert.ToInt32(ViewState["VISITFLOW"]) == 0
                    && ViewState["SITETYPE"].Equals("E"))
                {
                    if (Convert.ToBoolean(ViewState["SHOWNEXTVISIT"]) == true)
                    {
                        ViewState["SHOWNEXTVISIT"] = false;
                    }
                    else
                    {
                        return;
                    }
                }

                    DataRow[] drowQry = pdtblQueryTable.Select(" VISITID = '" + pstrVisitID + "'");
                    int intCount = 0;
                    if (drowQry.Length > 0)
                        intCount = Convert.ToInt32(drowQry[0]["QRYCOUNT"]);

                    // Sections Condition
                    string strSectionFilter = "VISITID = " + pstrVisitID;
                    if (ViewState["SITETYPE"].ToString() == "P")
                        strSectionFilter += " AND CRFTRACKPAGESTATUS IS NOT NULL AND CRFTRACKPAGESTATUS IN('1','5','6','8','9')"; //Receive (or) Entry (or) 
                    DataRow[] drowColl = pdtblVisits.Select(strSectionFilter + " AND STATUS NOT IN('I','C') ");

                    //For displaying icons for visits
                    if (pstrVisitType.Equals("0"))
                    {
                        if (drowColl.Length > 1)
                            tnNode.ImageUrl = "~/images/visitfolder.png";
                        else
                            tnNode.ImageUrl = "~/images/visitcomplete.png";
                    }
                    else
                    {
                        if (drowColl.Length > 1)
                            tnNode.ImageUrl = "~/images/visitfolder.png";
                        else
                            tnNode.ImageUrl = "~/images/visitcomplete.png";
                    }

                    ////tnNode.Text = pstrVisitName;

                    if (intCount > 0)
                    {
                        tnNode.Text += DrawTreeNodeWithImage("outstandingqry.png", string.Empty);
                    }
                    string strsignStatus = "VISITID = " + pstrVisitID + " AND (ESIGSTATUS = 'RQ' OR ESIGSTATUS ='IV') ";
                    DataRow[] drowStatus = pdtblVisits.Select(strsignStatus);
                    int lintStatuscnt = Convert.ToInt32(drowStatus.Length);
                    DataRow[] drowNAStatus = pdtblVisits.Select("VISITID = " + pstrVisitID + " AND ESIGSTATUS = 'NA'");
                    int lintNAStatuscnt = Convert.ToInt32(drowNAStatus.Length);
                    DataRow[] drowSections = pdtblVisits.Select("VISITID = " + pstrVisitID);
                    int lintSectioncnt = Convert.ToInt32(drowSections.Length);
                    //Loading Sections 

                    drowColl = pdtblVisits.Select(strSectionFilter, " TABORDER ASC ");
                    int intvisitsigncnt = 0;
                    int intvisitsignreq = 0;
                    foreach (DataRow drow in drowColl)
                    {
                        TreeNode tnChildNode = new TreeNode();
                        tnChildNode.Text = drow["SECTIONLABEL"].ToString();
                        if (drow["SECSTATUS"].ToString() == "Incomplete" || drow["SECSTATUS"].ToString() == "Deleted")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["QUERYSTATUS"].ToString() == "True")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["QUERYSTATUS"].ToString() == "True")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Monitored" && drow["QUERYSTATUS"].ToString() == "True")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "SignatureRequired")
                        {
                            tnChildNode.ImageUrl = "~/images/incompleteSection.png";
                        }
                        else if (drow["SECSTATUS"].ToString() == "Monitored" && drow["QUERYSTATUS"].ToString() == "False")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }
                        else if (drow["SECSTATUS"].ToString() == "Locked" && drow["QUERYSTATUS"].ToString() == "False")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }
                        else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["ESIGSTATUS"].ToString() == "NA" && drow["QUERYSTATUS"].ToString() == "False")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }
                        else if (drow["SECSTATUS"].ToString() == "Signed")
                        {
                            tnChildNode.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                        }


                        //Setting right side and lock icons
                        if (drow["STATUS"].ToString() == "I" || drow["STATUS"].ToString() == "C" || drow["FORCECOMPLETE"].ToString() == "Y")
                        {
                            if (drow["MONITORSTATUS"].ToString() == "M")
                                tnChildNode.ImageUrl = "~/images/monitor.png";

                            if (drow["FREEZESTATUS"].ToString() == "Z") // Freezed
                                tnChildNode.ImageUrl = "~/images/freeze.png";

                            if (drow["LOCKSTATUS"].ToString() == "L") // Locked
                                tnChildNode.ImageUrl = "~/images/lock.png";

                            if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                            {
                                if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                                {
                                    tnChildNode.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                                    // intSignCountForVisit = 1;
                                }
                                else if (drow["ESIGSTATUS"].ToString() == "SD")
                                {
                                    tnChildNode.Text += DrawTreeNodeWithImage("signed.png", string.Empty);
                                    //intSignCountForVisit++;
                                }
                            }
                        }
                        else
                        {
                            if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                            {
                                if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                                {
                                    tnChildNode.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                                    // intSignCountForVisit = 1;
                                }
                            }

                            if ((Convert.ToString(drow["VISITSTATUS"]) == "A" && Convert.ToString(drow["STATUS"]) == "M") || (Convert.ToString(drow["VISITSTATUS"]) == "E" && Convert.ToString(drow["STATUS"]) == "M"))
                            {
                                if (drow["FREEZESTATUS"].ToString() == "Z") // Freezed
                                    tnChildNode.ImageUrl = "~/images/freeze.png";

                                if (drow["LOCKSTATUS"].ToString() == "L") // Locked
                                    tnChildNode.ImageUrl = "~/images/lock.png";
                            }
                        }
                        // set query icon for section
                        if (intCount > 0)
                        {
                            for (int iter = 0; iter < drowQry.Length; iter++)
                            {
                                if (drow["SECTIONID"].ToString() == drowQry[iter]["SECTIONID"].ToString())
                                {
                                    if (Convert.ToInt32(drowQry[iter]["QRYCOUNT"]) > 0)
                                    {
                                        tnChildNode.Text += DrawTreeNodeWithImage("outstandingqry.png", string.Empty);
                                    }
                                }
                            }
                        }

                        if (ViewState["SITETYPE"].ToString() == "P")
                        {
                            if (drow["PASSSTATUS"].ToString() == "O")
                            {
                                tnChildNode.Text += DrawTreeNodeWithImage("Pass1.png", string.Empty);
                            }
                            else if (drow["PASSSTATUS"].ToString() == "T")
                            {
                                tnChildNode.Text += DrawTreeNodeWithImage("Pass2.png", string.Empty);
                            }
                        }

                        if (pintFormFlowApplicable == 1)
                        {
                            if (Convert.ToInt32(drow["ISCURRENT"]) == 0)
                                tnChildNode.ImageUrl = "~/images/formflow.png";
                        }
                        string strRedirectPath = "SectionCRF.aspx?NavFlag=TREE&VisitID=" + pstrVisitID + "&SectionID=" + drow["SECTIONID"].ToString() + "&DELETEDVIEW=" + Convert.ToString(ViewState["DELETEDVIEW"]);
                        tnChildNode.NavigateUrl = strRedirectPath;
                        tnNode.ChildNodes.Add(tnChildNode);
                        if (pstrVisitID == ViewState["VISITID"].ToString() && drow["SECTIONID"].ToString() == ViewState["SECTIONID"].ToString())
                        {
                            tnChildNode.Selected = true;
                        }

                        if (lintNAStatuscnt != lintSectioncnt & intvisitsigncnt == 0)
                        {
                            if (intvisitsignreq == 0)
                            {
                                if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                                {
                                    if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                                    {
                                        intvisitsignreq = 1;
                                        tnNode.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                                    }
                                }
                            }
                        }
                    }
                    if (lintNAStatuscnt != lintSectioncnt)
                    {
                        if (lintStatuscnt == 0)
                            tnNode.Text += DrawTreeNodeWithImage("signed.png", string.Empty);
                    }
                    tnNode.Collapse();
                    if (pstrVisitStatus == "A") // Cancelled visit
                    {
                        tnNode.ImageUrl = "~/images/cancelled.png";
                    }

                    if (pstrVisitFreezeStatus == "Z") // Locked visit
                    {
                        tnNode.ImageUrl = "~/images/freeze.png";
                    }
                    if (pstrVisitLockStatus == "L") // Locked visit
                    {
                        tnNode.ImageUrl = "~/images/lock.png";
                    }

                    ////if (pintNodePos != -1)
                    ////{
                    ////    tvVisits.Nodes[pintNodePos].ChildNodes.Add(tnNode);
                    ////}
                    ////else
                    ////{
                    ////    tvVisits.Nodes.Add(tnNode);
                    ////}
                    //if (pstrVisitID == ViewState["VISITID"].ToString())
                        tnNode.Expand();

                    if (ViewState["DELETEDVIEW"].ToString() != "Y")
                    {
                        tnNode.Text += DrawTreeNodeWithImage("summary.png", "../CRF/VisitSummary.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                                         "&VISITID=" + pstrVisitID +
                                         "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&FORMFLOWAPPLICABLE=" + ViewState["FORMFLOWAPPLICABLE"].ToString());
                    }               
                //if (pintNodePos != -1)
                //{
                //    tvVisits.Nodes[pintNodePos].ChildNodes.Add(tnNode);
                //}
                //else
                //{
                //    tvVisits.Nodes.Add(tnNode);
                //}
            }
            catch
            {
                throw;
            }
        }


       
    }
}
