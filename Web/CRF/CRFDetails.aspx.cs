/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : CRF
File Name : CRFDetails.aspx.cs
Type : Business Object 
Description : This class acts detail page for CRF.
Author : GOWRISHANKAR S
Copyright : Trianz
Current Version : 0.00
Created on : 27-Jan-2014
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
    public partial class CRFDetails : System.Web.UI.Page
    {
        public int intSpanId = 0;
        DataView dviwVisit = null;
        DataTable dtblQueryTable = new DataTable();
        DataTable dtblVisitsWInOrder = new DataTable();
        DataTable dtblVisitSectionList = new DataTable();
        int intFormFlowApplicable = 0;
        public string strColor = string.Empty;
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
                    Initialize();
                    Localization();
                    GetSubjectInfo(ref strVersionID, ref strSiteID);
                    ViewState["VERSIONID"] = strVersionID;
                    ViewState["SITEID"] = strSiteID;

                    GetPrivileges(ref dtblPrivilege);
                    ViewState["SITETYPE"] = GetSiteType();
                    ViewState["TRIALPAPER"] = GetTrialTerms();

                    
                    if (ViewState["SITETYPE"].ToString() == "E")
                        intFormFlowApplicable = objVisitMgmt.GetFormFlowInfo(ViewState["TRIALNAME"].ToString(), ViewState["VERSIONID"].ToString());
                    ViewState["FORMFLOWAPPLICABLE"] = intFormFlowApplicable;
                    if (ViewState["SELVISITID"] != null)
                        ViewState["VISITID"] = ViewState["SELVISITID"];
                    else
                        GetLastVisitAndSection();
                    GetOpenQueries(ViewState["SITETYPE"].ToString(), ref dtblQueryTable);
                    LoadVisits(intFormFlowApplicable, ViewState["VISITID"].ToString());
                    VisitManagement objVisits = new VisitManagement();
                    int intShowHide = 1;
                    objVisits.UpdateVisitHideFlag(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"]), intShowHide, ViewState["LOGINID"].ToString());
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
                if (Session["CRFOBJECTID"] == null)
                {
                    if (Request.QueryString["SUBCRFID"] != null)
                    {
                        Session["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                    }
                }
                if (Request.QueryString["SUBCRFID"] != null)
                {
                    Session["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                }
                if (Request.QueryString["SELVISITID"] != null)
                {
                    ViewState["SELVISITID"] = Request.QueryString["SELVISITID"];
                }
                strColor = Convert.ToString(Session["COLOR"]);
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
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exInitialize);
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
                if (Convert.ToString(ViewState["FORMFLOWAPPLICABLE"]) == "1")
                {
                    string lstrNextVisitID = string.Empty;
                    string lstrNextSectionID = string.Empty;
                    objVisitMgmt.GetCurrentVisitandSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ref lstrNextVisitID, ref lstrNextSectionID);
                    if (lstrNextVisitID == string.Empty && lstrNextSectionID == string.Empty)
                    {
                        objVisitMgmt.GetLastVisitAndSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ref lstrNextVisitID, ref lstrNextSectionID);
                    }
                    ViewState["VISITID"] = lstrNextVisitID;
                    ViewState["SECTIONID"] = lstrNextSectionID;
                }
                else
                {
                    string strLastVisitID = string.Empty;
                    string strLastSectionID = string.Empty;
                    objVisitMgmt.GetLastVisitAndSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ref strLastVisitID, ref strLastSectionID);
                    ViewState["VISITID"] = strLastVisitID;
                    ViewState["SECTIONID"] = strLastSectionID;
                }
            }
            catch
            {
                throw;
            }
        }

        private void Localization()
        {
            try
            {
                string strResourceDesc = string.Empty;
                string[] strResourceIDs = { "RES_LBL_SUBJECTID", "RES_LBL_INITIALS", "RES_LBL_ENROLLMENTDATE", "RES_LBL_RPTSITE", 
                                            "RES_LBL_RPTSTATUS", "RES_IMG_FORMPANEBOTTOM_CRFDET" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                DataTable dtLabels = objGlobalization.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), strResourceIDs);
                ViewState["lblSubjectID"] = dtLabels.Select("RESOURCEID = 'RES_LBL_SUBJECTID'")[0][1].ToString();
                ViewState["lblInitials"] = dtLabels.Select("RESOURCEID = 'RES_LBL_INITIALS'")[0][1].ToString();
                ViewState["lblSiteInfo"] = dtLabels.Select("RESOURCEID = 'RES_LBL_RPTSITE'")[0][1].ToString();
                ViewState["lblStatus"] = dtLabels.Select("RESOURCEID = 'RES_LBL_RPTSTATUS'")[0][1].ToString();
                ViewState["lblEnrollment"] = dtLabels.Select("RESOURCEID = 'RES_LBL_ENROLLMENTDATE'")[0][1].ToString();
                lblHeading.Text = dtLabels.Select("RESOURCEID = 'RES_IMG_FORMPANEBOTTOM_CRFDET'")[0][1].ToString();
                ViewState["RES_PAPER_SECNOTRCVD"] = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_PAPER_SECNOTRCVD", ref strResourceDesc);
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
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string strResourceDesc = string.Empty;
                string strLanguage = Convert.ToString(ViewState["LANGUAGE"]);
                Subject objSubject = new Subject();
                DataTable dtSubject = objSubject.GetSubjectinfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
                pstrSiteID = dtSubject.Rows[0]["SITEID"].ToString();
                pstrVersionID = dtSubject.Rows[0]["CURRVERSIONID"].ToString();
                ViewState["SUBJECTSTATUS"] = dtSubject.Rows[0]["DISPSUBJECTSTATUS"].ToString();
                ViewState["SUBJECTID"] = dtSubject.Rows[0]["DISPSUBJECTID"].ToString();
                ViewState["SUBJECTINITIALS"] = dtSubject.Rows[0]["SUBJECTINITIALS"].ToString();
                ViewState["ENROLLMENTDATE"] = dtSubject.Rows[0]["ENROLLMENTDATE"].ToString();
                ViewState["SUBJECTLOCKSTATUS"] = dtSubject.Rows[0]["LOCKSTATUS"].ToString();
                ViewState["SITEIDENTIFIER"] = dtSubject.Rows[0]["SITEIDENTIFIER"].ToString();
                switch (Convert.ToString(ViewState["SUBJECTSTATUS"]).ToUpper())
                {
                    case "COMPLETED":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTCOMPLETED", ref strResourceDesc);
                        break;
                    case "SIGNED":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTSIGNED", ref strResourceDesc);
                        break;
                    case "SIGNATURE REQUIRED":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUBJECTLEFTTOP_MSG_SIGNREQ", ref strResourceDesc);
                        break;
                    case "ENROLLED":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTENROLLED", ref strResourceDesc);
                        break;
                    case "SCREENING":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RPTSCREENING", ref strResourceDesc);
                        break;
                    case "SCREEN FAILURE":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SUBJECTLEFTTOP_MSG_SCREENFAIL", ref strResourceDesc);
                        break;
                    case "LOCKED":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOCKED", ref strResourceDesc);
                        break;
                    case "FREEZE":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FROZE", ref strResourceDesc);
                        break;
                    case "DELETED":
                        lblStatus.Text = Convert.ToString(ViewState["lblStatus"]) + " : " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DELETED", ref strResourceDesc);
                        break;
                }
                lblStatus.Text = lblStatus.Text.ToUpper();
                lblSubjectID.Text = Convert.ToString(ViewState["lblSubjectID"]) + " : " + Convert.ToString(ViewState["SUBJECTID"]);
                lblInitials.Text = Convert.ToString(ViewState["lblInitials"]) + " : " + Convert.ToString(ViewState["SUBJECTINITIALS"]);
                lblSiteInfo.Text = Convert.ToString(ViewState["lblSiteInfo"]) + " : " + Convert.ToString(ViewState["SITEIDENTIFIER"]);
                lblEnrollment.Text = Convert.ToString(ViewState["lblEnrollment"]) + " : " + Convert.ToString(ViewState["ENROLLMENTDATE"]);

                if (dtSubject.Rows[0]["ESIGSTATUS"].ToString().Trim() == string.Empty)
                    ViewState["SUBJECTESIGSTATUS"] = "NA";
                else
                    ViewState["SUBJECTESIGSTATUS"] = dtSubject.Rows[0]["ESIGSTATUS"].ToString();

            }
            catch (Exception exGetSubjectInfo)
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

        private string GetSiteType()
        {
            try
            {
                Site objSite = new Site();
                DataTable dtblSite = objSite.GetSiteInfo(ViewState["TRIALNAME"].ToString(), ViewState["SITEID"].ToString());
                return dtblSite.Rows[0]["SITETYPE"].ToString().Trim();
                //objDTPriv = objRole.GetGroupPrivilege(ViewState["LANGUAGE"].ToString(), Convert.ToInt32(Session["RoleID"]), 1);
            }
            catch
            {
                throw;
            }
        }

        private string GetTrialTerms()
        {
            try
            {
                CTAdmin objCTAdmin = new CTAdmin();
                string strTrialTerm = objCTAdmin.GetAttribDetails(ViewState["TRIALNAME"].ToString(), "CTTRIALTERMS", "TRIALPAPER");
                return strTrialTerm;
            }
            catch
            {
                throw;
            }
        }

        private void LoadVisits(int pintFormFlowApplicable, string pstrVisitID)
        {
            try
            {

                VisitManagement objVisits = new VisitManagement();
                //DataTable objDTVisits = objVisits.GetVisitSectionList(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                //                                                      ViewState["SITETYPE"].ToString(), ViewState["DELETEDVIEW"].ToString(), Convert.ToInt16(Session["RoleID"]));
                DataTable objDTAllVisit = objVisits.GetAllVisitForCRFObject(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["CRFOBJECTID"]));
                DataTable objDTVisits = objVisits.GetVisitSectionListForSpeVisit(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                                      ViewState["SITETYPE"].ToString(), ViewState["DELETEDVIEW"].ToString(), Convert.ToInt16(Session["RoleID"]), Convert.ToString(pstrVisitID));
                dtblVisitSectionList = objDTVisits;
                DataView dv = objDTVisits.DefaultView;
                dviwVisit = objDTVisits.DefaultView;
                string[] arrstrVisits = { "VISITID", "VISITTYPE", "VISITNAME", "VISITORDER" };
                //DataTable objDTTemp = dv.ToTable(true, arrstrVisits);
                DataTable objDTTemp = objDTAllVisit;
                DataRow[] drowArr = objDTTemp.Select(" VISITTYPE = 0", "VISITORDER ASC");
                dtblVisitsWInOrder.Columns.Add("VISITID");
                dtblVisitsWInOrder.Columns.Add("VISITTYPE");
                dtblVisitsWInOrder.Columns.Add("VISITNAME");
                dtblVisitsWInOrder.Columns.Add("VISITORDER");
                foreach (DataRow drow in drowArr)
                {
                    dtblVisitsWInOrder.ImportRow(drow);
                }
                drowArr = objDTTemp.Select(" VISITTYPE IN (1,4) ", "VISITORDER ASC");
                foreach (DataRow drow in drowArr)
                {
                    dtblVisitsWInOrder.ImportRow(drow);
                }
                drowArr = objDTTemp.Select(" VISITTYPE = 3 ", "VISITORDER ASC");
                foreach (DataRow drow in drowArr)
                {
                    dtblVisitsWInOrder.ImportRow(drow);
                }
                drowArr = objDTTemp.Select(" VISITTYPE = 2 ", "VISITORDER ASC");
                foreach (DataRow drow in drowArr)
                {
                    dtblVisitsWInOrder.ImportRow(drow);
                }
                dtlVisits.DataSource = dtblVisitsWInOrder;
                dtlVisits.DataBind();
            }
            catch
            {
                throw;
            }
        }

        private void LoadSections(string pstrSectionID, string pstrVisitType, string pstrVisitName, string pstrVisitID, string pstrVisitStatus, string pstrVisitLockStatus, string pstrVisitFreezeStatus, Image imgSectionStatus, PlaceHolder pplhImages, HyperLink lnkSection)
        {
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
                    //else
                    //{
                    //    return;
                    //}
                }


                DataRow[] drowQry = dtblQueryTable.Select(" VISITID = '" + pstrVisitID + "'");
                int intCount = 0;
                if (drowQry.Length > 0)
                    intCount = Convert.ToInt32(drowQry[0]["QRYCOUNT"]);

                // Sections Condition
                string strSectionFilter = "VISITID = " + pstrVisitID + " AND SECTIONID = " + pstrSectionID;
                if (ViewState["SITETYPE"].ToString() == "P")
                    strSectionFilter += " AND CRFTRACKPAGESTATUS IS NOT NULL AND CRFTRACKPAGESTATUS IN('1','5','6','8','9')"; //Receive (or) Entry (or) '8' added to receive deleted section
                DataRow[] drowColl = dtblVisitSectionList.Select(strSectionFilter + " AND STATUS NOT IN('I','C') ");

                //Loading Sections 
                drowColl = dtblVisitSectionList.Select(strSectionFilter, " TABORDER ASC ");

                if (drowColl.Count() == 0)
                {
                    lnkSection.NavigateUrl = "";
                    string alertMessage = ViewState["RES_PAPER_SECNOTRCVD"].ToString();
                    lnkSection.Attributes.Add("onclick", "javascript:alert('" + alertMessage + "');return false;");
                }

                foreach (DataRow drow in drowColl)
                {
                    Literal litAnchor = new Literal();
                    if (drow["SECSTATUS"].ToString() == "Incomplete" || drow["SECSTATUS"].ToString() == "Deleted")
                    {
                        imgSectionStatus.ImageUrl = "~/images/incompleteSection.png";
                    }
                    else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["QUERYSTATUS"].ToString() == "True")
                    {
                        imgSectionStatus.ImageUrl = "~/images/incompleteSection.png";
                    }
                    else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["QUERYSTATUS"].ToString() == "True")
                    {
                        imgSectionStatus.ImageUrl = "~/images/incompleteSection.png";
                    }
                    else if (drow["SECSTATUS"].ToString() == "Monitored" && drow["QUERYSTATUS"].ToString() == "True")
                    {
                        imgSectionStatus.ImageUrl = "~/images/incompleteSection.png";
                    }
                    else if (drow["SECSTATUS"].ToString() == "SignatureRequired")
                    {
                        imgSectionStatus.ImageUrl = "~/images/incompleteSection.png";
                    }
                    else if (drow["SECSTATUS"].ToString() == "Monitored" && drow["QUERYSTATUS"].ToString() == "False")
                    {
                        imgSectionStatus.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                    }
                    else if (drow["SECSTATUS"].ToString() == "Locked" && drow["QUERYSTATUS"].ToString() == "False")
                    {
                        imgSectionStatus.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                    }
                    else if (drow["SECSTATUS"].ToString() == "Submitted" && drow["ESIGSTATUS"].ToString() == "NA" && drow["QUERYSTATUS"].ToString() == "False")
                    {
                        imgSectionStatus.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                    }
                    else if (drow["SECSTATUS"].ToString() == "Signed")
                    {
                        imgSectionStatus.ImageUrl = "~/images/SubmittedSection.png"; ViewState["SHOWNEXTVISIT"] = true;
                    }

                    //Setting right side and lock icons
                    if (drow["STATUS"].ToString() == "I" || drow["STATUS"].ToString() == "C" || drow["FORCECOMPLETE"].ToString() == "Y")
                    {
                        if (drow["MONITORSTATUS"].ToString() == "M")
                            imgSectionStatus.ImageUrl = "~/images/monitor.png";

                        if (drow["FREEZESTATUS"].ToString() == "Z") // Freezed
                            imgSectionStatus.ImageUrl = "~/images/freeze.png";

                        if (drow["LOCKSTATUS"].ToString() == "L") // Locked
                            imgSectionStatus.ImageUrl = "~/images/lock.png";

                        if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                        {
                            if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                            {
                                litAnchor.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                            }
                            else if (drow["ESIGSTATUS"].ToString() == "SD")
                            {
                                litAnchor.Text += DrawTreeNodeWithImage("signed.png", string.Empty);
                            }
                        }
                    }
                    else
                    {
                        if (drow["SECSTATUS"].ToString() != "Incomplete" || drow["FORCECOMPLETE"].ToString() == "Y")
                        {
                            if (drow["ESIGSTATUS"].ToString() == "RQ" || drow["ESIGSTATUS"].ToString() == "IV")
                            {
                                litAnchor.Text += DrawTreeNodeWithImage("signreq.png", string.Empty);
                                // intSignCountForVisit = 1;
                            }
                        }

                        if ((Convert.ToString(drow["VISITSTATUS"]) == "A" && Convert.ToString(drow["STATUS"]) == "M") || (Convert.ToString(drow["VISITSTATUS"]) == "E" && Convert.ToString(drow["STATUS"]) == "M"))
                        {
                            if (drow["FREEZESTATUS"].ToString() == "Z") // Freezed
                                imgSectionStatus.ImageUrl = "~/images/freeze.png";

                            if (drow["LOCKSTATUS"].ToString() == "L") // Locked
                                imgSectionStatus.ImageUrl = "~/images/lock.png";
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
                                    litAnchor.Text += DrawTreeNodeWithImage("outstandingqry.png", string.Empty);
                                }
                            }
                        }
                    }

                    if (ViewState["SITETYPE"].ToString() == "P")
                    {
                        if (drow["PASSSTATUS"].ToString() == "O")
                        {
                            litAnchor.Text += DrawTreeNodeWithImage("Pass1.png", string.Empty);
                        }
                        else if (drow["PASSSTATUS"].ToString() == "T")
                        {
                            litAnchor.Text += DrawTreeNodeWithImage("Pass2.png", string.Empty);
                        }
                    }

                    if (intFormFlowApplicable == 1)
                    {
                        if (Convert.ToInt32(drow["ISCURRENT"]) == 0)
                            imgSectionStatus.ImageUrl = "~/images/formflow.png";
                    }

                    //tnChildNode.NavigateUrl = "SectionCRF.aspx?NavFlag=TREE&VisitID=" + pstrVisitID + "&SectionID=" + drow["SECTIONID"].ToString();
                    //tnNode.ChildNodes.Add(tnChildNode);

                    //if (pstrVisitID == ViewState["VISITID"].ToString() && drow["SECTIONID"].ToString() == ViewState["SECTIONID"].ToString())
                    //{
                    //    tnChildNode.Selected = true;
                    //}
                    pplhImages.Controls.Add(litAnchor);
                }

                //if (pstrVisitStatus == "A") // Cancelled visit
                //{
                //    tnNode.ImageUrl = "~/images/cancelled.png";
                //}

                //if (pstrVisitLockStatus == "L") // Locked visit
                //{
                //    tnNode.ImageUrl = "~/images/lock.png";
                //}

                //if (pintNodePos != -1)
                //{
                //    tvVisits.Nodes[pintNodePos].ChildNodes.Add(tnNode);
                //}
                //else
                //{
                //    tvVisits.Nodes.Add(tnNode);
                //}
                //if (pstrVisitID == ViewState["VISITID"].ToString())
                //    tnNode.Expand();

                //if (ViewState["DELETEDVIEW"].ToString() != "Y")
                //{
                //    tnNode.Text += DrawTreeNodeWithImage("summary.png", "VisitSummary.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                //                     "&VISITID=" + pstrVisitID +
                //                     "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&FORMFLOWAPPLICABLE=" + ViewState["FORMFLOWAPPLICABLE"].ToString());
                //}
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

        protected void dtlVisits_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {
                    string lstrVisitId = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITID"));
                    string lstrVisitName = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITNAME"));
                    intSpanId++;
                    ImageButton imgShowHide = (ImageButton)e.Item.FindControl("imgShowHide");
                    Label lblVisitName = (Label)e.Item.FindControl("lblVisitName");
                    Repeater rptSections = (Repeater)e.Item.FindControl("rptSections");
                    Panel pnlSections = (Panel)e.Item.FindControl("pnlSections");
                    if (Convert.ToInt32(ViewState["VISITID"]) != Convert.ToInt32(lstrVisitId))
                    {
                        pnlSections.Attributes.Add("style", "display:none");
                        imgShowHide.ImageUrl = "../Images/OpenDiv.png";
                    }
                    else
                    {
                        imgShowHide.ImageUrl = "../Images/CloseDiv.png";
                    }
                    lblVisitName.Text = lstrVisitName;
                    //imgShowHide.Attributes.Add("onclick", "javascript:return showHideSpan('" + pnlSections.ClientID + "','" + imgShowHide.ClientID + "')");

                    if (rptSections != null && Convert.ToInt32(lstrVisitId) == Convert.ToInt32(ViewState["VISITID"]))
                    {
                        dviwVisit.RowFilter = " VISITID = " + lstrVisitId;
                        DataTable ldtblSections = dviwVisit.ToTable();
                        rptSections.DataSource = ldtblSections;
                        rptSections.DataBind();
                    }
                }
            }
            catch (Exception ExdtlVisitsItemDataBound)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExdtlVisitsItemDataBound);
            }
        }

        protected void rptSections_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {
                    string pstrSectionID = string.Empty;
                    string pstrVisitID = string.Empty;
                    string pstrVisitType = string.Empty;
                    string pstrVisitName = string.Empty;
                    string pstrVisitStatus = string.Empty;
                    string pstrVisitLockStatus = string.Empty;
                    string pstrVisitFreezeStatus = string.Empty;
                    Image imgSectionStatus = (Image)e.Item.FindControl("imgSectionStatus");
                    HyperLink lnkSection = (HyperLink)e.Item.FindControl("lnkSection");
                    PlaceHolder plhImages = (PlaceHolder)e.Item.FindControl("plhImages");
                    lnkSection.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SECTIONLABEL"));
                    pstrSectionID = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "SECTIONID"));
                    pstrVisitID = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITID"));
                    pstrVisitType = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITTYPE"));
                    pstrVisitName = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITNAME"));
                    pstrVisitStatus = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITSTATUS"));
                    pstrVisitLockStatus = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITLOCKSTATUS"));
                    pstrVisitFreezeStatus = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VISITFREEZESTATUS"));
                    lnkSection.NavigateUrl = "SectionCRF.aspx?TRANID=CT101&NavFlag=TREE&VisitID=" + pstrVisitID + "&SectionID=" + pstrSectionID;
                    LoadSections(pstrSectionID, pstrVisitType, pstrVisitName, pstrVisitID, pstrVisitStatus, pstrVisitLockStatus, pstrVisitFreezeStatus, imgSectionStatus, plhImages, lnkSection);
                }
            }
            catch (Exception ExrptSectionsItemDataBound)
            {
                AccLogHandler.LogException(Convert.ToString(ViewState["TRIALNAME"]), ExrptSectionsItemDataBound);
            }
            finally
            {
            }
        }

        protected void dtlVisits_ItemCommand(object source, DataListCommandEventArgs e)
        {
            if (e.CommandName == "ShowHide")
            {
                Server.Transfer("CRFDetails.aspx?SELVISITID=" + e.CommandArgument.ToString());
            }
        }
    }
}