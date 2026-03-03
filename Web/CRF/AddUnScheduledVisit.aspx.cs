/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : AddUnScheduledVisit.aspx.cs
Type : User Interface 
Description : This class is used to create unscheduled visit
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 24-Jun-2013
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Data;
using Acceliant.EventHandler;

namespace Acceliant.CRF
{
    public partial class AddUnScheduledVisit : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    GetAllSections(strTrialName);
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
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request.QueryString["CRFOBJECTID"] != null)
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
 
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllSections
        Description   : This Method is used to get the section list
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name
        Returns       : DataTable
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetAllSections(string pstrTrialName)
        {
            DBHelper objDBHelper = null;
            DataTable dtblSectionList = null;
            DataTable dtblSiteIDs = null;
            SectionManagement objSection = null;
            string strQuery = string.Empty;
            string strSiteID = string.Empty;
            string strSectionIDs = string.Empty;
            string lstrTrialType = string.Empty;
            string lstrType = string.Empty;
            int lintRoleID = 0;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblSectionList = new DataTable();
                dtblSiteIDs = new DataTable();
                objSection = new SectionManagement();
                CTAdmin objCTAdmin = new CTAdmin();
                lstrTrialType = objCTAdmin.GetTrialType(pstrTrialName);
                if (lstrTrialType != "No")
                    lstrType = "P";
                lintRoleID = Convert.ToInt32(Session["RoleID"]);
                strQuery = "";
                strQuery = "SELECT SITEID FROM CRFDATA WHERE CRFOBJECTID='" + ViewState["CRFOBJECTID"].ToString() + "'";
                strSiteID = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));

                strQuery = "";
                strQuery = "SELECT SECTIONID FROM SITEOPTSECTIONS WHERE SITEID='" + strSiteID + "'";
                dtblSiteIDs = objDBHelper.FillDataTable(strQuery.ToString());

                if (dtblSiteIDs.Rows.Count > 0)
                {
                    if (dtblSiteIDs.Rows[0]["SECTIONID"].ToString() == "-10000")
                    {
                        strSectionIDs = "All";
                    }
                    else
                    {
                        for (int isectionid = 0; isectionid < dtblSiteIDs.Rows.Count; isectionid++)
                        {
                            strSectionIDs = strSectionIDs + dtblSiteIDs.Rows[isectionid]["SECTIONID"].ToString() + ",";
                        }
                    }
                }
                strSectionIDs = strSectionIDs.TrimEnd(',');                
                strQuery = "";
                strQuery = "SELECT ALLSECTIONLIST.SECTIONID,SECTIONNAME,SECTIONLABEL FROM ALLSECTIONLIST ";
                if (lstrType != "P")
                {
                    strQuery += " WHERE ALLSECTIONLIST.SECTIONID NOT IN (SELECT SECTIONID FROM FORMACCESS WHERE FORMACCESS.ACCESSTYPE=0 AND ";
                    strQuery += " FORMACCESS.ROLEID=" + lintRoleID + ") AND ALLSECTIONLIST.SECTIONID <> 0 AND OPTIONAL <> 1 AND ALLSECTIONLIST.VERSIONID = " + ViewState["VERSIONID"].ToString();
                }
                else
                    strQuery += " WHERE SECTIONID <> 0 AND OPTIONAL <> 1  AND VERSIONID = " + ViewState["VERSIONID"].ToString();
                if(strSectionIDs != "")
                {
                    strQuery += " UNION SELECT SECTIONID,SECTIONNAME,SECTIONLABEL FROM ALLSECTIONLIST WHERE SECTIONID <> 0";
                    if (strSectionIDs != "All")
                    {
                        strQuery += " AND SECTIONID IN (" + strSectionIDs + ") ";
                    }                   
                }
                dtblSectionList = objDBHelper.FillDataTable(strQuery.ToString());
                dbgSectionList.DataSource = dtblSectionList;
                dbgSectionList.DataBind();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblSectionList != null)
                {
                    dtblSectionList = null;
                }
                if (objSection != null)
                {
                    objSection = null;
                }
                if (dtblSiteIDs != null)
                {
                    dtblSiteIDs = null;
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
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                string[] strarrResourceId = new string[15];
                strarrResourceId[0] = "RES_SHWUNSCHCRTINFO_PAGE_HEADER";
                strarrResourceId[1] = "RES_SHWUNSCHCRTINFO_VISNAME";
                strarrResourceId[2] = "RES_SHWUNSCHCRTINFO_REASON";
                strarrResourceId[3] = "RES_SHWUNSCHCRTINFO_PAGE_MSG";
                strarrResourceId[4] = "RES_LBL_CREATE";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_SHWUNSCHCRTINFO_ALRT_VISNMNOEMPTY";
                strarrResourceId[7] = "RES_SHWUNSCHCRTINFO_ALRT_VSNSPECHR";
                strarrResourceId[8] = "RES_SHWUNSCHCRTINFO_ALRT_VSNVLDT";
                strarrResourceId[9] = "RES_MSG_UNSCHVISIT_ALERT";
                strarrResourceId[10] = "RES_LBL_VISITDETAILS";
                strarrResourceId[11] = "RES_SUBMONTR_ALRT_ENTERREASON";
                strarrResourceId[12] = "RES_SHWUNSCHCRTINFO_ALRT_RSNVLDT";
                strarrResourceId[13] = "RES_SHWUNSCHCRTINFO_ALRT_NOSECSEL";
                strarrResourceId[14] = "RES_LBL_ADDEDUNSCHEDULEDVISIT";
                

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblCreateUnScheduledVisit.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblVisitName.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblReason.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblSectionList.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[7]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                hinhErrMsgReason.Value = dtblResources.Rows[11]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSG"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["VISITNAMEDUPLICATE"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblHeader.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["ERRMSGSECTION"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CreateUnschVisit
        Description   : This Method is used to create the UnScheduled Visit
        Author        : R.SaravanaPerumal
        Arguments     : Trial Name
        Returns       : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool CreateUnschVisit()
        {
            DBHelper objDBHelper = null;
            DataTable dtblVisitID = null;
            VisitManagement objVisit = null;
            int intVisitNameCount = -1;
            string strQuery = string.Empty;
            string strSelectedSecID = string.Empty;
            string strSectionIDs = string.Empty;
            bool blnStatus = false;

            try
            {
                objDBHelper = new DBHelper(strTrialName);
                dtblVisitID = new DataTable();
                objVisit = new VisitManagement();
                string strAllReportID = string.Empty;
                for (int count = 0; count < dbgSectionList.Rows.Count; count++)
                {
                    if (((CheckBox)dbgSectionList.Rows[count].FindControl("chkSection")).Checked)
                    {
                        strSectionIDs = ((HiddenField)dbgSectionList.Rows[count].FindControl("hinhSectionID")).Value;
                        if (strSelectedSecID == "")
                            strSelectedSecID = strSectionIDs;
                        else
                            strSelectedSecID = strSelectedSecID + "," + strSectionIDs;
                    }
                }
                if (strSelectedSecID == "")
                {
                    lblErrorMessage.Visible = true;
                    lblErrorMessage.Text = ViewState["ERRMSGSECTION"].ToString();
                    return false;
                }
                else
                {
                    lblErrorMessage.Text = "";
                    lblErrorMessage.Visible = false;
                }

                strQuery = "SELECT COUNT(*) VISITNAME FROM CRFVISITS WHERE VISITNAME = '" + txtVisitName.Text + "' AND CRFOBJECTID = " + ViewState["CRFOBJECTID"].ToString();
                intVisitNameCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));

                if (intVisitNameCount > 0)
                {
                    lblErrorMessage.Text = ViewState["VISITNAMEDUPLICATE"].ToString();
                    lblErrorMessage.Visible = true;
                    return false;
                }
                else
                {
                    lblErrorMessage.Text = "";
                    lblErrorMessage.Visible = false;
                }
                string strDeviceType = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                objVisit.CreateUnschVisit(strTrialName,strLanguage, strLoginID, strDeviceType, ViewState["CRFOBJECTID"].ToString(), ViewState["VERSIONID"].ToString(), txtVisitName.Text, 
                                          txtReason.Text, strSelectedSecID, ViewState["AUDITLOGMSG"].ToString(), ref blnStatus);
                return blnStatus;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return blnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblVisitID != null)
                {
                    dtblVisitID = null;
                }
                if (objVisit != null)
                {
                    objVisit = null;
                }
            }
            
        }
 

        protected void dbgSectionList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    CheckBox chkSection = (CheckBox)e.Row.Cells[0].FindControl("chkSection");
                    HiddenField hinhSectionID = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionID");
                    HiddenField hinhSectionName = (HiddenField)e.Row.Cells[0].FindControl("hinhSectionName");
                    hinhSectionID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONID"));
                    hinhSectionName.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONNAME"));
                    chkSection.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL")) + " (" + hinhSectionName.Value + ")";
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }

        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool blnStatus = false;
            try
            {
                if (CreateUnschVisit())
                {
                    blnStatus = true;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (blnStatus)
                    Server.Transfer("SectionCRF.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString());
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("SectionCRF.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString());
        }
    }
}