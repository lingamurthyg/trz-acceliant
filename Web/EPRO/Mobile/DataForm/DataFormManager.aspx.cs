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
using EProCommonLib;
using System.Globalization;
using Acceliant.LogHandler;
/// <summary>
/// This class is used to display teh list of current and completed epro sections.
/// </summary>
namespace Acceliant.EPRO.Mobile.DataForm
{
    public partial class DataFormManager : EPROBasePage
    {
        /// <summary>
        /// Depending on TrialName and VisitID all Sections will be displayed
        /// </summary>
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["mobilePage"] = "pnlDataForm";
            Session["NoOfQuestions"] = "1";
            if (!Page.IsPostBack)
            {
                try
                {
                    EProCommon EProList = new EProCommon();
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
                    lblCurrentVisits.Text = resources["RES_LBL_CURRENTVISITS"];
                    string crfObjectId = string.Empty;
                    string strError = string.Empty;
                    bool res = EProList.GetCRFObjectIdForUser(strTrial, userName, ref crfObjectId, ref strError);
                    Session["CRFOBJECTID"] = crfObjectId;

                    DataTable dtTable = new DataTable();
                    bool IsEproSection = EProList.GetAllePROVisitInfo(strTrial, Convert.ToInt32(crfObjectId), ref dtTable, ref strError); //Section Data

                    DataTable dtVisits = new DataTable();
                    DataTable dtvsts = new DataTable();
                    dtvsts.Columns.Add("SECTIONLABEL", typeof(string));
                    dtvsts.Columns.Add("SECTIONID", typeof(string));
                    if (dtTable.Rows.Count > 0)
                    {
                        dtTable.DefaultView.Sort = "VISITID, SECTIONID ASC";
                        dtVisits = dtTable.DefaultView.ToTable();
                        string secStatus = string.Empty;
                        string visitID = string.Empty;
                        DataTable dtEproSections = new DataTable();
                        res = EProList.GetEProSectionList(Session["TrialName"].ToString(), ref dtEproSections, ref strError);
                        for (int i = 0; i < dtVisits.Rows.Count; i++)
                        {
                            secStatus = dtVisits.Rows[i]["SECTIONSTATUS"].ToString();
                            if ((secStatus == "E" || secStatus == "M" || secStatus == "N") && IsEproSectionExist(Convert.ToInt32(dtVisits.Rows[i]["SECTIONID"]), dtEproSections))
                            {
                                visitID = dtVisits.Rows[i]["VISITID"].ToString();
                                Session["VisitID"] = visitID;
                                lblVisitName.Text = dtVisits.Rows[i]["VISITNAME"].ToString();
                                break;
                            }
                        }
                        string secSts = string.Empty;
                        foreach (DataRow row in dtVisits.Rows)
                        {
                            if (row["VISITID"].ToString() == visitID && IsEproSectionExist(Convert.ToInt32(row["SECTIONID"]), dtEproSections))
                            {
                                secSts = string.Empty;
                                string sectionLbl = row["SECTIONLABEL"].ToString();
                                secSts = row["SECTIONSTATUS"].ToString();
                                if (secSts == "I" || secSts == "C" || secSts == "E" || secSts == "M" || secSts == "N")
                                {
                                    if (secSts == "I" || secSts == "C")
                                    {
                                        row["SECTIONLABEL"] = sectionLbl + "(" + resources["RES_LBL_DATAFORMSTATUS"] + ")";
                                    }
                                    dtvsts.Rows.Add(row["SECTIONLABEL"].ToString(), row["SECTIONID"].ToString());
                                }
                            }
                        }
                    }

                    if (IsEproSection)//Sections related to EPro
                    {
                        BulletedList1.DataTextField = "SECTIONLABEL";
                        BulletedList1.DataValueField = "SECTIONID";
                        BulletedList1.DataSource = dtvsts;
                        BulletedList1.DataBind();
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = strError;
                    }
                }
                catch (Exception ExPageLoad)
                {
                    AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExPageLoad.Message);
                    lblMessage.Visible = true;
                    lblMessage.Text = ExPageLoad.Message;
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

        /// <summary>
        /// All Sections are displayed with bullets
        /// </summary>
        protected void BulletedList1_Click(object sender, BulletedListEventArgs e)
        {
            string strError = string.Empty;
            string sectionStatus = string.Empty;
            string fromName = string.Empty;
            string sectionLabel = string.Empty;
            string formID = string.Empty;
            try
            {

                EProCommon eproCommon = new EProCommon();
                DataTable dtSections = new DataTable();
                bool result = eproCommon.GetAllePROVisitInfo(Session["TrialName"].ToString(), Convert.ToInt32(Session["CRFOBJECTID"].ToString()), ref dtSections, ref strError); //Section Data
                sectionLabel = BulletedList1.Items[e.Index].Text.Split('(')[0].ToString();
                formID = BulletedList1.Items[e.Index].Value;
                for (int i = 0; i < dtSections.Rows.Count; i++)
                {
                    if (dtSections.Rows[i]["SECTIONID"].ToString() == formID && dtSections.Rows[i]["VISITID"].ToString() == Session["VisitID"].ToString())
                    {
                        sectionStatus = dtSections.Rows[i]["SECTIONSTATUS"].ToString();
                        fromName = dtSections.Rows[i]["SECTIONNAME"].ToString();
                        break;
                    }
                }
            }
            catch (Exception ExBulletedList)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExBulletedList.Message);
                lblMessage.Visible = true;
                lblMessage.Text = ExBulletedList.StackTrace;
            }
            Response.Redirect("~/CRF/SectionCRF.aspx?FormName=" + fromName + "&FormLabel=" + sectionLabel + "&SECTIONID=" + formID + "&VisitID=" + Session["VisitID"] + "&SecStatus=" + sectionStatus);
        }
    }
}


    
