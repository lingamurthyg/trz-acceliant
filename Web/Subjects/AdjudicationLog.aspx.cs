using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.CoreLibrary;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;

namespace Acceliant.Subjects
{
    public partial class AdjudicationLog : System.Web.UI.Page
    {
        GlobalizationManager objGlobal = new GlobalizationManager();
        string strResourceValue = string.Empty;
        string strResourceDesc = string.Empty;

        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Session["Theme"] == null)
                Session["Theme"] = "Blue";
            Page.Theme = Session["Theme"].ToString();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {
                    Initialize();
                    Localization();
                    GetAdjudicationSubjectList();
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
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exPageLoad);
            }
        }

        private void Localization()
        {
            string[] arrResourcelabels = { "RES_IMG_SUBJECTLEFTTOP_TTIP_ADJLOG",
                                           "RES_LBL_SELECTSUBJECT", "RES_LBL_SECTIONS","RES_CRFTRCKPGDTLS_SUBID",
                                           "RES_LBL_SITEID", "RES_LBL_INITIALS"};
            try
            {
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourcelabels);
                lblHeader.Text = dtblResources.Select("RESOURCEID = 'RES_IMG_SUBJECTLEFTTOP_TTIP_ADJLOG'")[0][1].ToString();
                lblSubject.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SELECTSUBJECT'")[0][1].ToString();
                lblSections.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SECTIONS'")[0][1].ToString();
                lblSubjectID.Text = dtblResources.Select("RESOURCEID = 'RES_CRFTRCKPGDTLS_SUBID'")[0][1].ToString();
                lblSiteID.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_SITEID'")[0][1].ToString();
                lblInitials.Text = dtblResources.Select("RESOURCEID = 'RES_LBL_INITIALS'")[0][1].ToString();
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        private void GetAdjudicationSubjectList()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                DataTable dtblAdjList = new DataTable();
                objCRFHandler.GetAdjudicationSubjectList(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), ref dtblAdjList);
                if (dtblAdjList.Rows.Count == 0)
                {
                    lblMessage.Visible = true;
                    lblMessage.Text = objGlobal.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_NOMOREDISCREPANCIESTORESOLVE",
                                      ref strResourceDesc);

                }
                else
                {
                    strResourceValue = objGlobal.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_CBO_SUBCHANGEDATA_SELECT",
                                      ref strResourceDesc);
                    cboSubjects.DataSource = dtblAdjList;
                    cboSubjects.DataValueField = "CRFOBJECTID";
                    cboSubjects.DataTextField = "SUBJECTID";
                    cboSubjects.DataBind();
                    cboSubjects.Items.Insert(0, strResourceValue);
                    pnlSubjects.Visible = true;
                }
            }
            catch (Exception ExGetAdjudicationSubjectList)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExGetAdjudicationSubjectList);
            }
        }

        protected void cboSubjects_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cboSubjects.SelectedIndex == 0)
                {
                    pnlSections.Visible = false;
                }
                else
                {
                    GetSubjectInfo(cboSubjects.SelectedValue);
                    GetAdjudicationSectionList(cboSubjects.SelectedValue);
                    pnlSections.Visible = true;
                    pnlSubjectInfo.Visible = true;
                }
            }
            catch (Exception ExSelectedIndexChanged)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExSelectedIndexChanged);
            }
        }


        private void GetSubjectInfo(string pstrCRFObjectID)
        {
            try
            {
                Subject objSubject = new Subject();
                DataTable dtblSubject = objSubject.GetSubjectinfo(ViewState["TRIALNAME"].ToString(), pstrCRFObjectID);
                if (dtblSubject.Rows.Count > 0)
                {
                    lblSubjectIDVal.Text = dtblSubject.Rows[0]["SUBJECTID"].ToString();
                    lblSiteIDVal.Text = dtblSubject.Rows[0]["SITEIDENTIFIER"].ToString();
                    lblInitialsVal.Text = dtblSubject.Rows[0]["SUBJECTINITIALS"].ToString();
                }
            }
            catch (Exception ExGetAdjudicationSectionList)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExGetAdjudicationSectionList);
            }
        }


        private void GetAdjudicationSectionList(string pstrCRFObjectID)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                DataTable dtblAdjList = new DataTable();
                objCRFHandler.GetAdjudicationSectionList(ViewState["TRIALNAME"].ToString(), pstrCRFObjectID, ref dtblAdjList);
                dbgSections.DataSource = dtblAdjList;
                dbgSections.DataBind();
            }
            catch (Exception ExGetAdjudicationSectionList)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExGetAdjudicationSectionList);
            }
        }

        protected void dbgSections_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.Header)
                {
                    string[] strarrResourcelabels = { "RES_LBL_TRCKDLG_PGNUM",
                                            "RES_LBL_TRCKDLG_SECNAME","RES_LBL_VISITNAME"};
                        DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), strarrResourcelabels);
                        e.Row.Cells[0].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_TRCKDLG_PGNUM'")[0][1].ToString();
                        e.Row.Cells[1].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_VISITNAME'")[0][1].ToString();
                        e.Row.Cells[2].Text = dtblResources.Select("RESOURCEID = 'RES_LBL_TRCKDLG_SECNAME'")[0][1].ToString();
                }
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    string strCRFObjectID = DataBinder.Eval(e.Row.DataItem, "CRFOBJECTID").ToString();
                    string strVisitID = DataBinder.Eval(e.Row.DataItem, "VISITID").ToString();
                    string strSectionID = DataBinder.Eval(e.Row.DataItem, "SECTIONID").ToString();
                    string strVersionID = DataBinder.Eval(e.Row.DataItem, "VERSIONID").ToString();

                    string strURL = "ShowPopup(800,500,'../CRF/ResolveAdjudication.aspx?FROMPAGE=BLINDED&CRFOBJECTID="+strCRFObjectID+
                                    "&VISITID=" + strVisitID + "&SECTIONID=" + strSectionID + "&VERSIONID=" + strVersionID + "')";

                    LinkButton lnkSectionLabel = (LinkButton)e.Row.Cells[2].FindControl("lnkSectionLabel");
                    lnkSectionLabel.Text= DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL").ToString();
                    lnkSectionLabel.Attributes.Add("onclick", strURL);
                }
            }
            catch (Exception ExRowDataBound)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExRowDataBound);
            }
        }
    }
}