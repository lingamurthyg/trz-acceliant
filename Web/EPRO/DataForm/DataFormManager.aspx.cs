//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : DataFormManager.aspx.cs
//   CLASS NAME(S)	    : DataFormManager
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 20-Sep-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.Epro.Presenters;
using System.Xml;
using System.Data;
using System.Collections;
using EProCommonLib;
using System.Globalization;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
/// <summary>
/// This class is used to display teh list of current and completed epro sections.
/// </summary>
namespace Acceliant.EPRO.DataForm
{
    public partial class DataFormManager : EPROBasePage
    {
        /// <summary>
        /// Initializing browser and mobile capabilities
        /// </summary>
        protected override void OnPreInit(EventArgs e)
        {
            base.OnPreInit(e);
            System.Web.HttpBrowserCapabilities browser = Request.Browser;
            if (browser.IsMobileDevice)
            {
                this.MasterPageFile = "~/Mobile/MobilePage.master";
            }
        }

        /// <summary>
        /// Depending on TrialName and VisitID all Sections will be displayed
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["pageInfo"] = "pnlVisits";
            if (!Page.IsPostBack)
            {
                try
                {
                    EProCommon EProList = new EProCommon();
                    Acceliant.CoreLibrary.SectionManagement objSection = new CoreLibrary.SectionManagement();
                    string strTrial = string.Empty;
                    if (Session["TrialName"] != null)
                    {
                        strTrial = Session["TrialName"].ToString();
                    }
                    string userName = string.Empty;

                    if (Session["UserName"] != null)
                    {
                        userName = Session["UserName"].ToString();
                    }
                    string errorMsg = string.Empty;
                    EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                    Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);
                    lblVisits.Text = resources["RES_LBL_HEADERVISITS"];
                    lblCurrentAndCompletedVisits.Text = resources["RES_LBL_CURRENTANDCOMPLETEVISITS"];
                    string crfObjectId = string.Empty;
                    string strError = string.Empty;
                    bool res = EProList.GetCRFObjectIdForUser(strTrial, userName, ref crfObjectId, ref strError); //crfObjectID
                    Session["CRFOBJECTID"] = crfObjectId;
                    DataTable dtTable = new DataTable();
                    bool IsEproSection = EProList.GetAllePROVisitInfo(strTrial, Convert.ToInt32(crfObjectId), ref dtTable, ref strError); //Section Data
                    string lstrVersionID = string.Empty;
                    objSection.GetDeployedVersionID(Session["TrialName"].ToString(), ref lstrVersionID);
                    ViewState["FORMFLOW"] = EProList.GetFormFlowInfo(Session["TrialName"].ToString(),lstrVersionID);
                    bool lblnShowTree = true;
                    string lstrSectionType = string.Empty;
                    string lstrVisitType = string.Empty;
                    int lintCurrentSection = 0;
                    if (dtTable.Rows.Count > 0)
                    {
                        dtTable.DefaultView.Sort = "VISITID, SECTIONID ASC";
                        DataTable dtVisits = dtTable.DefaultView.ToTable();
                        string visitID = string.Empty;
                        int k = 0;
                        bool currentVisit = false;
                        DataTable dtEproSections = new DataTable();
                        res = EProList.GetEProSectionList(Session["TrialName"].ToString(), ref dtEproSections, ref strError);
                        for (int i = 0; i < dtVisits.Rows.Count; i++)
                        {
                            //Check whethere the section is epro section or not.
                            if (IsEproSectionExist(Convert.ToInt32(dtVisits.Rows[i]["SECTIONID"]), dtEproSections))
                            {
                                if (visitID != dtVisits.Rows[i]["VISITID"].ToString())
                                {
                                    if (currentVisit)
                                    {
                                        break;
                                    }
                                    TreeNode nodeName = new TreeNode();
                                    nodeName.Text = dtVisits.Rows[i]["VISITNAME"].ToString();
                                    nodeName.Expanded = true; // CR#2125
                                    TreeView1.Nodes.Add(nodeName);
                                    visitID = dtVisits.Rows[i]["VISITID"].ToString();
                                    k = k + 1;
                                }
                                TreeNode childNode = new TreeNode();

                                childNode.Value = dtVisits.Rows[i]["SECTIONID"].ToString();
                                string sectionStatus = Convert.ToString(dtVisits.Rows[i]["SECTIONSTATUS"]);
                                if (sectionStatus == "I" || sectionStatus == "C" || sectionStatus == "E" || sectionStatus == "M" || sectionStatus == "N")
                                {
                                    if (sectionStatus == "I" || sectionStatus == "C")
                                    {
                                        childNode.Text = dtVisits.Rows[i]["SECTIONLABEL"].ToString() + " <b style='color:Black'>( " + resources["RES_LBL_DATAFORMSTATUS"] + " )</b>";
                                    }
                                    else
                                    {
                                        childNode.Text = dtVisits.Rows[i]["SECTIONLABEL"].ToString();
                                        currentVisit = true;
                                    }
           
                                    lstrSectionType = EProList.GetSectionType(Session["TrialName"].ToString(), childNode.Value, lstrVersionID);

                                    objSection.GetSectionStatus(Session["TrialName"].ToString(), Session["CRFOBJECTID"].ToString(), visitID, childNode.Value.ToString(), ref sectionStatus, ref lintCurrentSection);

                                    lstrVisitType = EProList.GetVisitType(Session["TrialName"].ToString(), visitID, lstrVersionID, sectionStatus);

                                    if (ViewState["FORMFLOW"].ToString() == "1" && lintCurrentSection == 1 && (lstrVisitType == VisitType.Screening.ToString() || lstrVisitType == VisitType.Scheduled.ToString()))
                                    {
                                        childNode.NavigateUrl = "#";
                                        childNode.Text = dtVisits.Rows[i]["SECTIONLABEL"].ToString() + " <b style='color:Black'>( " + resources["RES_MSG_NOTOPENED"] + " )</b>";
                                    }
                                    else
                                    {
                                        string strRedirectPath="~/CRF/SectionCRF.aspx?FormName=" + dtVisits.Rows[i]["SECTIONNAME"].ToString() + "&FormLabel=" + dtVisits.Rows[i]["SECTIONLABEL"].ToString() + "&SECTIONID=" + childNode.Value + "&VISITID=" + visitID + "&SecStatus=" + sectionStatus;
                                        childNode.NavigateUrl = strRedirectPath;
                                    }
                                    TreeView1.Nodes[k - 1].ChildNodes.Add(childNode);
                                }
                            }
                        }
                        if (k > 0)
                        {
                            TreeView1.Nodes[k - 1].ToggleExpandState();
                        }
                        else
                        {
                            lblerrormsg.Visible = true;
                            lblerrormsg.Text = resources["RES_ERRMSG_VISITNOTEXIST"];
                        }

                    }
                    else if (!IsEproSection)
                    {
                        lblerrormsg.Visible = true;
                        lblerrormsg.Text = strError;
                    }
                    else
                    {
                        lblerrormsg.Visible = true;
                        lblerrormsg.Text = resources["RES_ERRMSG_VISITINFO"];
                    }
                }
                catch (Exception ExPageLoad)
                {
                    AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
                }

            }

        }

        private bool IsEproSectionExist(Int32 sectionId, DataTable eproSectionList)
        {
            try
            {
                bool isExist = false;
                for (int i = 0; i < eproSectionList.Rows.Count; i++)
                {
                    if (Convert.ToInt32(eproSectionList.Rows[i]["SECTION_ID"]) == sectionId)
                    {
                        isExist = true;
                        break;
                    }
                }
                return isExist;
            }
            catch
            {
                throw;
            }
        }
    }
}


    
