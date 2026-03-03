/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : GlobalUpdate
File Name : ConfirmGlobalUpdate.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the message about Global Update confirmation
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Aug-2013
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
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Collections;

namespace Acceliant.GlobalUpdate
{
    public partial class ProcessGlobalUpdate : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strAllowGlobalUpdate = string.Empty;
        CRFHandler objCRFHandler = null;
        DataTable dtblSubject = null;
        string strHeaderFlag = "0";
        string strGivenSectionName = string.Empty;
        string lstrFieldIDTogetValue = string.Empty;
        string lstrFieldName = string.Empty;
        string lstrFieldNewValue = string.Empty;
        string lstrMissingFieldValue = string.Empty;
        string lstrMissingFieldReason = string.Empty;
        Hashtable htblFieldID = new Hashtable();
        Hashtable htblFieldName = new Hashtable();
        Hashtable htblFieldValue = new Hashtable();
        Hashtable htblMissingFieldValue = new Hashtable();
        Hashtable htblMissingFieldReason = new Hashtable();
        public string strColor = string.Empty;
        public string strFrameName = string.Empty;
        public string strChangeMissingFieldId = string.Empty;
        public string strISMRASSRE = string.Empty;
        public string strMRASSREFieldID = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["LoginID"]) == string.Empty && Convert.ToString(Session["TrialName"]) == string.Empty)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "window.parent.location.href='../Portal/SessionExpiry.aspx';", true);
                return;
            }
            strColor = Session["COLOR"].ToString();
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            if (!IsPostBack)
            {
                ViewState["HEADERFLAG"] = "0";
                Initialize();
                Localization();
                if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                {
                    pnlHeaderDetail.Visible = true;
                    pnlGlobalUpdate.Visible = false;
                    pnlConfirm.Visible = false;
                    ViewState["RECEIVEDVISITID"] = Convert.ToString(ViewState["VISITID"]);
                    ViewState["RECEIVEDSECTIONID"] = Convert.ToString(ViewState["SECTIONID"]);
                    ViewState["VISITID"] = Convert.ToString(ViewState["HDRVISITID"]);
                    ViewState["SECTIONID"] = Convert.ToString(ViewState["HDRSECTIONID"]);
                }
                else
                {
                    pnlHeaderDetail.Visible = false;
                    pnlGlobalUpdate.Visible = true;
                    pnlConfirm.Visible = false;
                    GetGlobalUpdateFieldInfo();
                    GetAllSites();
                }
            }

          

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                ViewState["MRROWID"] = "0";
                ViewState["DISPROWID"] = string.Empty;
                ViewState["PAGENUM"] = "1";
                ViewState["FROMPAGE"] = string.Empty;
                ViewState["SUBJECTID"] = string.Empty;
                ViewState["HDRVISITID"] = "99";
                ViewState["HDRSECTIONID"] = "0";
                if (Convert.ToString(Request["FROMPAGE"]) != null)
                {
                    ViewState["FROMPAGE"] = Convert.ToString(Request["FROMPAGE"]);
                    hinhSectionType.Value = Convert.ToString(ViewState["FROMPAGE"]);
                }

                if (Convert.ToString(Request["CRFOBJECTID"]) != null)
                    ViewState["CRFOBJECTID"] = Convert.ToString(Request["CRFOBJECTID"]);
                hinhCrfObjectID.Value = Convert.ToString(ViewState["CRFOBJECTID"]);
                //ViewState["CRFOBJECTID"] = "133";
                if (Convert.ToString(ViewState["SUBJECTID"]) == string.Empty)
                {
                    Subject objSubject = new Subject();
                    DataTable ldtblSubject = objSubject.GetSubjectinfo(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]));
                    ViewState["SUBJECTID"] = ldtblSubject.Rows[0]["DISPSUBJECTID"].ToString();
                }

                if (Convert.ToString(Request["VISITID"]) != null)
                    ViewState["VISITID"] = Convert.ToString(Request["VISITID"]);
                hinhVisitID.Value = Convert.ToString(ViewState["VISITID"]);
                //ViewState["VISITID"] = "0";
                if (Convert.ToString(Request["SECTIONID"]) != null)
                    ViewState["SECTIONID"] = Convert.ToString(Request["SECTIONID"]);
                hinhSectionID.Value = Convert.ToString(ViewState["SECTIONID"]);
                if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                {
                    if (Convert.ToString(Session["SectionIDforGU"]) != string.Empty)
                    {
                        hinhSectionID.Value = Convert.ToString(Session["SectionIDforGU"]);
                        string lstrSectionIdforGU = Convert.ToString(Session["SectionIDforGU"]);
                        ViewState["SectionIdforGU"] = Convert.ToString(Session["SectionIDforGU"]);
                        //Session["SectionIDforGU"] = string.Empty;
                        string lstrVisitIDforGU = Convert.ToString(Session["VisitIDforGU"]);
                        ViewState["VisitIDforGU"] = Convert.ToString(Session["VisitIDforGU"]);
                        //Session["VisitIDforGU"] = string.Empty;
                        ViewState["HDRVISITID"] = lstrVisitIDforGU;
                        ViewState["HDRSECTIONID"] = lstrSectionIdforGU;
                    }
                }
                //ViewState["SECTIONID"] = "3";
                if (Convert.ToString(Request["FIELDID"]) != null)
                    ViewState["FIELDIDS"] = Convert.ToString(Request["FIELDID"]);
                //ViewState["FIELDIDS"] = "11,12";
                if (Convert.ToString(Request["ROWID"]) != null)
                    ViewState["MRROWID"] = Convert.ToString(Request["ROWID"]);
                //ViewState["MRROWID"] = "1";
                if (Convert.ToString(Request["DISPROWID"]) != null)
                    ViewState["DISPROWID"] = Convert.ToString(Request["DISPROWID"]);
                //ViewState["DISPROWID"] = "";
                if (Convert.ToString(Request["VERSIONID"]) != null)
                    ViewState["VERSIONID"] = Convert.ToString(Request["VERSIONID"]);
                else
                {
                    string lstrVersionID = string.Empty;
                    SectionManagement objSection = new SectionManagement();
                    objSection.GetDeployedVersionID(strTrialName, ref lstrVersionID);
                    ViewState["VERSIONID"] = lstrVersionID;
                }
                hinhVersionID.Value = Convert.ToString(ViewState["VERSIONID"]);

                if (Convert.ToString(Request["PAGENUM"]) != null)
                    ViewState["PAGENUM"] = Convert.ToString(Request["PAGENUM"]);
                //ViewState["PAGENUM"] = "1";
                if (Convert.ToString(ViewState["AllowGlobalUpdate"]) == string.Empty)
                    GetPermissions();
                else
                {
                    strAllowGlobalUpdate = ViewState["AllowGlobalUpdate"].ToString();
                }
                //cmdCancel.Attributes.Add("onclick", "javascript:return fnClose();");
                if (Convert.ToString(Request["PAGETYPE"]) != null)
                    ViewState["PAGETYPE"] = Convert.ToString(Request["PAGETYPE"]);
                if (Convert.ToString(ViewState["PAGETYPE"]) == "SRE")
                    strFrameName = "IFRM" + Convert.ToString(ViewState["FIELDIDS"]);
                else if (Convert.ToString(ViewState["PAGETYPE"]) == "MRE")
                    strFrameName = "IFRM" + "_" + Convert.ToString(ViewState["MRROWID"]);
                else if (Convert.ToString(ViewState["PAGETYPE"]) == "MRESRE")
                    strFrameName = "IFRM" + Convert.ToString(ViewState["FIELDIDS"]) + "_" + Convert.ToString(ViewState["MRROWID"]);
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetPermissions
        Description : This Method is used to get permission for the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetPermissions()
        {
            DataTable dtblRole = new DataTable();
            int intRoleId = 0;
            //2200	1	Allow Global Update of fields.
            try
            {
                Role objRole = new Role();
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    intRoleId = Convert.ToInt32(Session["RoleID"]);
                dtblRole = objRole.GetPrivilege(strTrialName, intRoleId, "2200");
                if (dtblRole.Rows.Count > 0)
                {
                    strAllowGlobalUpdate = dtblRole.Rows[0]["PERMISSION"].ToString();
                    ViewState["AllowGlobalUpdate"] = strAllowGlobalUpdate;
                }
            }
            catch (Exception ExGetPermissions)
            {
                AccLogHandler.LogException(strTrialName, ExGetPermissions);
            }
            finally
            {
                dtblRole.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources.Rows.Clear();
                string[] strarrResourceId = new string[27];
                strarrResourceId[0] = "RES_BTN_GLOBALUPDATE";
                strarrResourceId[1] = "RES_LBL_CNFRMGLBLUPD_PAGE_HEADER";
                strarrResourceId[2] = "RES_LBL_CNFRMGLBLUPD_DATACHNGE";
                strarrResourceId[3] = "RES_LBL_CNFRMGLBLUPD_SITECHNGE";
                strarrResourceId[4] = "RES_LBL_CNFRMGLBLUPD_SITEAPPROV";
                strarrResourceId[5] = "RES_LBL_CNFRMGLBLUPD_EDC";
                strarrResourceId[6] = "RES_LBL_CNFRMGLBLUPD_PAPER";
                strarrResourceId[7] = "RES_BTN_CNFRMGLBLUPD_CONT";
                strarrResourceId[8] = "RES_LBL_RESET";
                strarrResourceId[9] = "RES_LBL_EDTQRY_NEWVAL";
                strarrResourceId[10] = "RES_LBL_RADIOYES";
                strarrResourceId[11] = "RES_LBL_RADIONO";
                strarrResourceId[12] = "RES_LBL_ALL";
                strarrResourceId[13] = "RES_LBL_SELECT";
                strarrResourceId[14] = "RES_LBL_SELECTEDSUBJECTS";
                strarrResourceId[15] = "RES_LBL_CLOSEQUERY_COMREQ";
                strarrResourceId[16] = "RES_LBL_ACCEPT";
                strarrResourceId[17] = "RES_LBL_ROWNO";
                strarrResourceId[18] = "RES_MSG_PLZSELECTSITEFORGLOBALUPDATE";
                strarrResourceId[19] = "RES_MSG_PLZSELECTSUBJETFORSITE";
                strarrResourceId[20] = "RES_MSG_COMMENTSAREMANDATORY";
                strarrResourceId[21] = "RES_MSG_CNFRMGLBLUPD_NOUPD";
                strarrResourceId[22] = "RES_LBL_GLBLUPDATE_SELOPTS";
                strarrResourceId[23] = "RES_RAD_GLBLUPDATE_CURSUB";
                strarrResourceId[24] = "RES_RAD_GLBLUPDATE_SELSECT";
                strarrResourceId[25] = "RES_RAD_GLBLUPDATE_BOTH";
                strarrResourceId[26] = "RES_LBL_CANCEL";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                this.Page.Title = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblGlobalUpdate.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblConfirmDetail.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                blstMessage.Items.Add(dtblResources.Rows[2]["RESOURCEVALUE"].ToString());
                blstMessage.Items.Add(dtblResources.Rows[3]["RESOURCEVALUE"].ToString());
                string lstrItem = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + ": " + dtblResources.Rows[5]["RESOURCEVALUE"].ToString() + ";" + dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                blstMessage.Items.Add(lstrItem);
                cmdContinue.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                if (Convert.ToInt32(ViewState["MRROWID"]) == 0)
                    lblNewValues.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                else
                    lblNewValues.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString() + ViewState["DISPROWID"].ToString();
                ViewState["Yes"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["No"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["All"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["Select"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["SelectSubjects"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                lblCommentsHeading.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                cmdAccept.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                CmdCancelGlobalUpdate.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELECTSITEFORGLOBALUPDATE"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_PLZSELECTSUBJETFORSITE"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                hinhCommentsErrMsg.Value = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_CNFRMGLBLUPD_NOUPD"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                lblHeaderDetail.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                rdlHeaderFlag.Items[0].Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                rdlHeaderFlag.Items[1].Text = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                rdlHeaderFlag.Items[2].Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                #region "Grid Header Localization"
                dtblResources.Rows.Clear();
                string[] strarrGridHeaderResourceId = { "RES_LBL_SITES", "RES_GLBL_UPDTUNDO_APPRVL_REQ", "RES_LNK_SUBJECTS" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrGridHeaderResourceId);
                dbgSiteList.Columns[0].HeaderText = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                dbgSiteList.Columns[1].HeaderText = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                dbgSiteList.Columns[2].HeaderText = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                #endregion "Grid Header Localization"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGlobalUpdateFieldInfo
        Description : This Method is used to get fields info
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetGlobalUpdateFieldInfo()
        {
            try
            {
                DBGlobalUpdate objDBGlobalUpdate = new DBGlobalUpdate();
                objCRFHandler = new CRFHandler();
                if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                    dtlFields.DataSource = objDBGlobalUpdate.GetGlobalUpdateFieldInfo(strTrialName, "0", ViewState["FIELDIDS"].ToString(), ViewState["VERSIONID"].ToString());
                else
                    dtlFields.DataSource = objDBGlobalUpdate.GetGlobalUpdateFieldInfo(strTrialName, ViewState["SECTIONID"].ToString(), ViewState["FIELDIDS"].ToString(), ViewState["VERSIONID"].ToString());

                dtlFields.DataBind();
                objCRFHandler = null;
            }
            catch (Exception ExGetFieldInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetFieldInfo);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllSites
        Description : This Method is used to get all sites
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void GetAllSites()
        {
            DataTable ldtblSites = new DataTable();
            DataView ldviwGUSites = new DataView();
            string lstrRowFilter = "SITETYPE = 'P'";
            int lintSiteID = 0;
            try
            {
                DBGlobalUpdate objDBGlobalUpdate = new DBGlobalUpdate();
                CoreLibrary.Site objSite = new Site();
                ldviwGUSites = objSite.GetAllSites(strTrialName, strLoginID).DefaultView;
                if (ViewState["HEADERFLAG"].ToString() != "0")
                {
                    if (ViewState["HEADERFLAG"].ToString() == "1")
                    {
                        lintSiteID = objDBGlobalUpdate.GetSubjectSiteID(strTrialName, ViewState["CRFOBJECTID"].ToString());
                        lstrRowFilter = lstrRowFilter + " AND SITEID = " + lintSiteID.ToString();
                    }
                    ldviwGUSites.RowFilter = lstrRowFilter;
                }
                ldtblSites = ldviwGUSites.ToTable();
                dbgSiteList.DataSource = ldtblSites;
                dbgSiteList.DataBind();
            }
            catch (Exception ExGetAllSites)
            {
                AccLogHandler.LogException(strTrialName, ExGetAllSites);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : AcceptGlobalUpdate
        Description : This Method is used to accept global update
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void AcceptGlobalUpdate()
        {
            bool lblnSiteSelected = false;
            bool lblnSiteSubjectSelected = true;
            string lstrSiteNames = string.Empty;
            int lintFieldLoop = 0;
            string lstrFieldID = string.Empty;
            string lstrFieldName = string.Empty;
            string strFieldValue = string.Empty;
            string lstrMissingFieldValue = string.Empty;
            string lstrMissingFieldReason = string.Empty;
            FieldManagement objFieldMgmt = new FieldManagement();
            string lstrControlType = string.Empty;
            try
            {
                lblMessage.Visible = false;
                lblMessage.Text = string.Empty;
                User objUser = new User();
               //if (!objUser.GetOtherUserLoggedInStatus(strTrialName, strLoginID))
               // {
                    foreach (GridViewRow dbgRow in dbgSiteList.Rows)
                    {

                        if (((CheckBox)dbgRow.FindControl("chkSelect")).Checked)
                        {
                            lblnSiteSelected = true;
                            lstrSiteNames = lstrSiteNames + " - " + ((Label)dbgRow.FindControl("lblSiteName")).Text + ",";
                            if (((RadioButton)dbgRow.FindControl("radSelected")).Checked && ((TextBox)dbgRow.FindControl("txtSubjects")).Text == string.Empty)
                            {
                                lblnSiteSubjectSelected = false;
                            }
                            lstrSiteNames = lstrSiteNames.TrimEnd(',');
                        }
                    }
                    if (lblnSiteSelected)
                    {
                        if (!lblnSiteSubjectSelected)
                        {
                            lblMessage.Visible = true;
                            lblMessage.Text = ViewState["RES_MSG_PLZSELECTSUBJETFORSITE"].ToString();
                        }
                        else
                        {
                            blstMessage.Items[0].Text = blstMessage.Items[0].Text + " " + lstrSiteNames;
                            pnlGlobalUpdate.Visible = false;
                            pnlConfirm.Visible = true;
                            lintFieldLoop = 0;
                            lstrControlType = objFieldMgmt.GetControlTypeForFieldID(strTrialName, Convert.ToInt32(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDIDS"]), Convert.ToInt32(ViewState["VERSIONID"]));
                            ViewState["CONTROLTYPE"] = lstrControlType.ToUpper();
                            if (lstrControlType.ToUpper() == "IMAGEMAP")
                            {
                                DataTable ldtblField = new DataTable();
                                objFieldMgmt.GetImageFieldInfo(strTrialName, Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["VERSIONID"]), ref ldtblField);
                                for (int lintImageLoop = 0; lintImageLoop < ldtblField.Rows.Count; lintImageLoop++)
                                {
                                    lstrFieldID = Convert.ToString(ldtblField.Rows[lintImageLoop]["FIELDID"]);
                                    lstrFieldName = Convert.ToString(ldtblField.Rows[lintImageLoop]["FIELDNAME"]);
                                    lstrFieldIDTogetValue = lstrFieldName + hinhSectionID.Value + hinhVisitID.Value;
                                    lstrMissingFieldValue = Convert.ToString(Request["MissingData_" + lstrFieldIDTogetValue]);
                                    lstrMissingFieldReason = Convert.ToString(Request["MissingReason_" + lstrFieldIDTogetValue]);
                                    htblFieldID.Add(lintImageLoop, lstrFieldID);
                                    htblFieldName.Add(lintImageLoop, lstrFieldName);
                                    if (Request[lstrFieldIDTogetValue] != null)
                                        strFieldValue = Request[lstrFieldIDTogetValue].ToString();
                                    else
                                        strFieldValue = string.Empty;
                                    if (Convert.ToString(Session["INSERTDATACASE"]) == string.Empty)
                                        Session["INSERTDATACASE"] = "LOWER";
                                    switch (Session["INSERTDATACASE"].ToString().ToUpper())
                                    {
                                        case "UPPER":
                                            strFieldValue = strFieldValue.ToUpper();
                                            break;
                                        case "LOWER":
                                            strFieldValue = strFieldValue.ToLower();
                                            break;
                                    }
                                    htblFieldValue.Add(lintImageLoop, strFieldValue);
                                    htblMissingFieldValue.Add(lintImageLoop, lstrMissingFieldValue);
                                    htblMissingFieldReason.Add(lintImageLoop, lstrMissingFieldReason);
                                }
                            }
                            else
                            {
                                foreach (DataListItem dtlItem in dtlFields.Items)
                                {
                                    HiddenField hinhFieldName = (HiddenField)dtlItem.FindControl("hinhFieldName");
                                    HiddenField hinhFieldID = (HiddenField)dtlItem.FindControl("hinhFieldID");
                                    if (Convert.ToInt32(ViewState["MRROWID"]) == 0)
                                    {
                                        lstrFieldIDTogetValue = hinhFieldName.Value + hinhSectionID.Value + hinhVisitID.Value;
                                        lstrMissingFieldValue = Convert.ToString(Request["MissingData_" + lstrFieldIDTogetValue]);
                                        lstrMissingFieldReason = Convert.ToString(Request["MissingReason_" + lstrFieldIDTogetValue]);
                                    }
                                    else
                                    {
                                        lstrFieldIDTogetValue = "MRSR_" + hinhFieldName.Value + "_" + hinhFieldID.Value + "_" + hinhVisitID.Value + "_" + hinhSectionID.Value + "_" + Convert.ToInt32(ViewState["MRROWID"]);
                                        string lstrMRFieldID = string.Empty;
                                        lstrMRFieldID = hinhFieldID.Value + "_" + hinhVisitID.Value + "_" + hinhSectionID.Value + "_" + Convert.ToInt32(ViewState["MRROWID"]);
                                        lstrMissingFieldValue = Convert.ToString(Request["MRSRMissingData_Col_" + lstrMRFieldID]);
                                        lstrMissingFieldReason = Convert.ToString(Request["MRSRMissingReason_Col_" + lstrMRFieldID]);
                                    }
                                    htblFieldID.Add(lintFieldLoop, hinhFieldID.Value);
                                    htblFieldName.Add(lintFieldLoop, hinhFieldName.Value);
                                    strFieldValue = Convert.ToString(Request[lstrFieldIDTogetValue]);
                                    if (Convert.ToString(Session["INSERTDATACASE"]) == string.Empty)
                                        Session["INSERTDATACASE"] = "LOWER";
                                    switch (Session["INSERTDATACASE"].ToString().ToUpper())
                                    {
                                        case "UPPER":
                                            strFieldValue = strFieldValue.ToUpper();
                                            break;
                                        case "LOWER":
                                            strFieldValue = strFieldValue.ToLower();
                                            break;
                                    }
                                    htblFieldValue.Add(lintFieldLoop, strFieldValue);
                                    htblMissingFieldValue.Add(lintFieldLoop, lstrMissingFieldValue);
                                    htblMissingFieldReason.Add(lintFieldLoop, lstrMissingFieldReason);
                                    lintFieldLoop++;
                                }
                            }
                            Session["htblFieldID"] = htblFieldID;
                            Session["htblFieldName"] = htblFieldName;
                            Session["htblFieldValue"] = htblFieldValue;
                            Session["htblMissingFieldValue"] = htblMissingFieldValue;
                            Session["htblMissingFieldReason"] = htblMissingFieldReason;
                        }
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = ViewState["RES_MSG_PLZSELECTSITEFORGLOBALUPDATE"].ToString();
                    }
                //}
                //else
                //{
                //    lblMessage.Visible = true;
                //    lblMessage.Text = ViewState["RES_MSG_CNFRMGLBLUPD_NOUPD"].ToString();
                //}
            }
            catch (Exception ExGetAllSites)
            {
                AccLogHandler.LogException(strTrialName, ExGetAllSites);
            }
        }


        private DataTable GetSubjectInfo(string pstrSubjectIDS, int pintSiteID)
        {
            DataTable dtblSubjectInfo = new DataTable();
            try
            {

            }
            catch (Exception ExGetSubjectInfo)
            {
                AccLogHandler.LogException(strTrialName, ExGetSubjectInfo);
            }
            return dtblSubjectInfo;
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ConfirmImageMapGlobalUpdateInfo
        Description : This Method is used to confirm header global update
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ConfirmImageMapGlobalUpdateInfo()
        {
            int lintSubjectLoop = 0;
            int lintFieldLoop = 0;
            DataTable ldtblSubject = null;
            DataTable ldtblSite = null;
            bool lblnSend = false;
            string lstrApprovalRequried = string.Empty;
            string lstrCRFObjectIDs = null;
            string[] lstrarrCRFObjectIDs = null;
            int lintarrLoop = 0;
            string lstrCurrentVersionID = "1";
            int lintSiteID = 0;
            string lstrSiteType = string.Empty;
            DataTable ldtblSubjectListforaSite = null;
            //string[] lstrarrFieldID = null;
            //string[] lstrarrFieldName = null;
            //string[] lstrarrFieldValue = null;
            string lstrFieldIDs = string.Empty;
            string lstrFieldNames = string.Empty;
            string lstrFieldValues = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            Query objQuery = null;
            SectionManagement objSection = null;
            FieldManagement objField = null;
            int lintGlobalUpdateID = 0;
            string lstrUTCDateTime = string.Empty;
            string lstrAllorSomeSites = string.Empty;
            int lintSelectedSiteCount = 0;
            Hashtable htblGlobalUpdate = new Hashtable();
            Hashtable htblGlobalUpdateList = new Hashtable();
            Hashtable htblGlobalUpdateSite = new Hashtable();
            Hashtable htblGlobalUpdateQueryDetail = new Hashtable();
            Hashtable htblGlobalUpdateSiteSubjects = new Hashtable();
            Hashtable htblHeaderGlobalUpdateDetail = new Hashtable();
            string lstrDescription = txtComments.Text.Trim().Replace("'", "''");
            DataTable ldtblQuery = new DataTable();
            DataTable ldtblSiteSubject = new DataTable();
            string lstrCRFObjectID = string.Empty;
            string lstrVisitID = string.Empty;
            string lstrSectionID = string.Empty;
            string lstrMRROWID = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrPageNum = string.Empty;
            int lintNewQueryID = 0;
            object objOriginalFieldValue = null;
            object objNewFieldValue = null;
            string lstrQueryStatus = "S";
            string lstrSectionIDToGetTableName = string.Empty;
            string lstrQueryTrialDescription = string.Empty;
            string lstrResourceDesc = string.Empty;
            try
            {
                strHeaderFlag = ViewState["HEADERFLAG"].ToString();
                lstrCRFObjectID = ViewState["CRFOBJECTID"].ToString();
                lstrSectionID = Convert.ToString(ViewState["SECTIONID"]);
                lstrVisitID = Convert.ToString(ViewState["VISITID"]);
                lstrMRROWID = ViewState["MRROWID"].ToString();
                lstrVersionID = ViewState["VERSIONID"].ToString();
                lstrPageNum = ViewState["PAGENUM"].ToString();
                objSection = new SectionManagement();
                objField = new FieldManagement();
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                strGivenSectionName = objSection.GetSectionNameForSectionID(strTrialName, Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["VERSIONID"]));

                DBGlobalUpdate objDBGlobalUpdate = new DBGlobalUpdate();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                objQuery = new Query();
                ldtblSubject = new DataTable();
                ldtblSubject.Columns.Add("SITEID");
                ldtblSubject.Columns.Add("CRFOBJECTID");
                ldtblSubject.Columns.Add("CURRVERSIONID");
                ldtblSubject.Columns.Add("APPROVALREQUIRED");

                ldtblSite = new DataTable();
                ldtblSite.Columns.Add("SITEID");
                ldtblSite.Columns.Add("APPROVALREQUIRED");
                ldtblSite.Columns.Add("ALLORSOME");
                ldtblSite.Columns.Add("HEADERFLAG");
                ldtblSite.Columns.Add("SITETYPE");

                #region "Site Grid View Process"
                foreach (GridViewRow dbgRow in dbgSiteList.Rows)
                {
                    lblnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;
                    if (lblnSend)
                    {
                        lintSelectedSiteCount++;
                        lintSiteID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhSiteID")).Value);
                        lstrSiteType = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhSiteType")).Value);
                        lstrApprovalRequried = ((RadioButtonList)dbgRow.FindControl("rdlApprovalRequired")).SelectedValue;
                        DataRow drowSite = ldtblSite.NewRow();
                        drowSite["SITEID"] = lintSiteID.ToString();
                        drowSite["APPROVALREQUIRED"] = lstrApprovalRequried;
                        drowSite["HEADERFLAG"] = strHeaderFlag;
                        drowSite["SITETYPE"] = lstrSiteType;
                        if (((RadioButton)dbgRow.FindControl("radAll")).Checked)
                        {
                            drowSite["ALLORSOME"] = "A";
                            //ldtblSubjectListforaSite = objDBGlobalUpdate.GetSubjectListforaSite(strTrialName, lintSiteID, lstrSectionID, lstrVisitID);
                            ldtblSubjectListforaSite = objDBGlobalUpdate.GetSubjectListforaSite(strTrialName, lintSiteID, hinhSectionID.Value, hinhVisitID.Value);
                            if (ldtblSubjectListforaSite.Rows.Count > 0)
                            {
                                for (lintSubjectLoop = 0; lintSubjectLoop < ldtblSubjectListforaSite.Rows.Count; lintSubjectLoop++)
                                {
                                    DataRow drowSubject = ldtblSubject.NewRow();
                                    drowSubject["SITEID"] = lintSiteID.ToString();
                                    drowSubject["CRFOBJECTID"] = ldtblSubjectListforaSite.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString();
                                    drowSubject["CURRVERSIONID"] = ldtblSubjectListforaSite.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString();
                                    drowSubject["APPROVALREQUIRED"] = lstrApprovalRequried;
                                    ldtblSubject.Rows.Add(drowSubject);
                                }
                            }
                        }
                        else
                        {
                            drowSite["ALLORSOME"] = "S";
                            lstrCRFObjectIDs = ((HiddenField)dbgRow.FindControl("hinhCRFObjectIDs")).Value.TrimEnd(',');
                            lstrarrCRFObjectIDs = lstrCRFObjectIDs.Split(',');
                            for (lintarrLoop = 0; lintarrLoop < lstrarrCRFObjectIDs.Length; lintarrLoop++)
                            {
                                objDBGlobalUpdate.GetGlobalUpdateSubjectInfo(strTrialName, lintSiteID, lstrarrCRFObjectIDs[lintarrLoop].ToString(), ref lstrCurrentVersionID);
                                DataRow drowSubject = ldtblSubject.NewRow();
                                drowSubject["SITEID"] = lintSiteID.ToString();
                                drowSubject["CRFOBJECTID"] = lstrarrCRFObjectIDs[lintarrLoop].ToString();
                                drowSubject["CURRVERSIONID"] = lstrCurrentVersionID;
                                drowSubject["APPROVALREQUIRED"] = lstrApprovalRequried;
                                ldtblSubject.Rows.Add(drowSubject);
                            }
                        }
                        ldtblSite.Rows.Add(drowSite);
                    }
                }
                if (lintSelectedSiteCount == dbgSiteList.Rows.Count)
                    lstrAllorSomeSites = "A"; // All Sites Selected
                else
                    lstrAllorSomeSites = "S"; // All Sites Selected
                #endregion "Site Grid View Process"

                objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();

                #region "Field List Value Collection"
                //lstrarrFieldID = new string[dtlFields.Items.Count];
                //lstrarrFieldName = new string[dtlFields.Items.Count];
                //lstrarrFieldValue = new string[dtlFields.Items.Count];
                lintFieldLoop = 0;

                htblGlobalUpdate.Add("VISITID", ViewState["VISITID"].ToString());
                htblGlobalUpdate.Add("SECTIONID", ViewState["SECTIONID"].ToString());
                htblGlobalUpdate.Add("COMMENTS", lstrDescription);
                htblGlobalUpdate.Add("ALLORSOMESITES", lstrAllorSomeSites);
                htblGlobalUpdate.Add("UTCDATETIME", lstrUTCDateTime);
                htblGlobalUpdate.Add("MRROWID", ViewState["MRROWID"].ToString());
                htblGlobalUpdate.Add("PAGENUM", ViewState["PAGENUM"].ToString());

                htblFieldID = (Hashtable)Session["htblFieldID"];
                htblFieldName = (Hashtable)Session["htblFieldName"];
                htblFieldValue = (Hashtable)Session["htblFieldValue"];
                htblMissingFieldValue = (Hashtable)Session["htblMissingFieldValue"];
                htblMissingFieldReason = (Hashtable)Session["htblMissingFieldReason"];
                Session["htblFieldID"] = null;
                Session["htblFieldName"] = null;
                Session["htblFieldValue"] = null;
                Session["htblMissingFieldValue"] = null;
                Session["htblMissingFieldReason"] = null;
                lintFieldLoop = 0;
                string lstrTempFieldID = string.Empty;
                string lstrTempFieldName = string.Empty;
                string lstrTempFieldValue = string.Empty;
                string lstrTempSiteID = string.Empty;
                lintGlobalUpdateID = objDBGlobalUpdate.GetGlobalUpdateID(strTrialName, strLoginID, lstrDescription, objDBHelper, objTrans);
                //lintNewQueryID = objDBGlobalUpdate.GetNextQueryID(objDBHelper, objTrans);
                //objDBGlobalUpdate.SaveQueryMaster(strTrialName, strLoginID, strLanguage, lintNewQueryID.ToString(), lstrQueryStatus, lstrQueryTrialDescription, lstrDescription, lstrUTCDateTime, objDBHelper, objTrans);
                htblGlobalUpdateList.Clear();
                htblGlobalUpdateList.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                htblGlobalUpdateList.Add("FIELDID", Convert.ToString(htblFieldID[lintFieldLoop]));
                htblGlobalUpdateList.Add("NEWVALUE", "");
                objDBGlobalUpdate.SaveGlobalUpdateList(strTrialName, strLoginID, strLanguage, htblGlobalUpdate, htblGlobalUpdateList, objDBHelper, objTrans);

                for (int lintSiteTableLoop = 0; lintSiteTableLoop < ldtblSite.Rows.Count; lintSiteTableLoop++)
                {
                    string lstrRowFilter = "SITEID = " + ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString() + " AND APPROVALREQUIRED = 'Y'";
                    DataView ldviwGUSubjects = new DataView();
                    ldviwGUSubjects = ldtblSubject.DefaultView;
                    ldviwGUSubjects.RowFilter = lstrRowFilter;
                    ldtblSiteSubject = ldviwGUSubjects.ToTable();
                    for (int lintSiteSubjectLoop = 0; lintSiteSubjectLoop < ldtblSiteSubject.Rows.Count; lintSiteSubjectLoop++)
                    {
                        for (lintFieldLoop = 0; lintFieldLoop < htblFieldID.Count; lintFieldLoop++)
                        {
                            lstrTempFieldID = Convert.ToString(htblFieldID[lintFieldLoop]);
                            lstrTempFieldName = Convert.ToString(htblFieldName[lintFieldLoop]);
                            lstrTempFieldValue = Convert.ToString(htblFieldValue[lintFieldLoop]);
                            lstrFieldNewValue = Convert.ToString(htblFieldValue[lintFieldLoop]);
                            lstrMissingFieldValue = Convert.ToString(htblMissingFieldValue[lintFieldLoop]);
                            lstrMissingFieldReason = Convert.ToString(htblMissingFieldReason[lintFieldLoop]);
                            ldtblQuery = objDBGlobalUpdate.GetExistingQueryforSiteSubject(strTrialName, lstrVisitID, ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString(), lstrSectionID, lstrTempFieldID, lstrMRROWID, lstrPageNum, objDBHelper, objTrans);
                            for (int lintQueryLoop = 0; lintQueryLoop < ldtblQuery.Rows.Count; lintQueryLoop++)
                            {
                                htblGlobalUpdateQueryDetail.Clear();
                                htblGlobalUpdateQueryDetail.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                                htblGlobalUpdateQueryDetail.Add("SITEID", ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString());
                                htblGlobalUpdateQueryDetail.Add("CRFOBJECTID", ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString());
                                htblGlobalUpdateQueryDetail.Add("QUERYID", ldtblQuery.Rows[lintQueryLoop]["QUERYID"].ToString());
                                htblGlobalUpdateQueryDetail.Add("QUERYSTATUS", ldtblQuery.Rows[lintQueryLoop]["QUERYSTATUS"].ToString());
                                htblGlobalUpdateQueryDetail.Add("PREVSGLOBALUPDATEID", ldtblQuery.Rows[lintQueryLoop]["PREVSGLOBALUPDATEID"].ToString());
                                objDBGlobalUpdate.SaveGlobalUpdateQueryDetail(strTrialName, strLoginID, strLanguage, htblGlobalUpdateQueryDetail, objDBHelper, objTrans);
                                if (lintNewQueryID != Convert.ToInt32(ldtblQuery.Rows[lintQueryLoop]["QUERYID"]))
                                    objDBGlobalUpdate.UpdateQueryStatus(strTrialName, strLoginID, strLanguage, ldtblQuery.Rows[lintQueryLoop]["QUERYID"].ToString(), "F", objDBHelper, objTrans);
                            }
                        }
                    }
                    ldviwGUSubjects = ldtblSubject.DefaultView;
                    ldviwGUSubjects.RowFilter = "SITEID = " + ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString();
                    //ldviwGUSubjects.RowFilter = lstrRowFilter;
                    ldtblSiteSubject = ldviwGUSubjects.ToTable();
                    if (ldtblSiteSubject.Rows.Count > 0)
                    {
                        //if (lstrTempSiteID != ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString())
                        lintNewQueryID = objDBGlobalUpdate.GetNextQueryID(objDBHelper, objTrans);
                        if (ldtblSite.Rows[lintSiteTableLoop]["APPROVALREQUIRED"].ToString() == "N")
                        {
                            lstrQueryStatus = "S";
                            if (ldtblSite.Rows[lintSiteTableLoop]["SITETYPE"].ToString() == "E")
                            {
                                lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESOLVEDQUERY", ref lstrResourceDesc);
                            }
                            else
                            {
                                lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RAISEDQUERYNOAPPROVALREQUIRED", ref lstrResourceDesc);
                                lstrQueryTrialDescription = lstrQueryTrialDescription + " " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MANUALQUERYMOVEDTOPRINTQUEUE", ref lstrResourceDesc);
                            }
                        }
                        else
                        {
                            if (ldtblSite.Rows[lintSiteTableLoop]["SITETYPE"].ToString() == "E")
                            {
                                lstrQueryStatus = "U";
                                lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ANSWEREDQUERY", ref lstrResourceDesc);
                            }
                            else
                            {
                                lstrQueryStatus = "Q";
                                lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RAISEDQUERY", ref lstrResourceDesc);
                                lstrQueryTrialDescription = lstrQueryTrialDescription + " " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MANUALQUERYMOVEDTOPRINTQUEUE", ref lstrResourceDesc);
                            }
                        }
                        htblGlobalUpdateSite.Clear();
                        htblGlobalUpdateSite.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                        htblGlobalUpdateSite.Add("SITEID", ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString());
                        htblGlobalUpdateSite.Add("APPROVALREQUIRED", ldtblSite.Rows[lintSiteTableLoop]["APPROVALREQUIRED"].ToString());
                        htblGlobalUpdateSite.Add("ALLORSOME", ldtblSite.Rows[lintSiteTableLoop]["ALLORSOME"].ToString());
                        htblGlobalUpdateSite.Add("QUERYID", lintNewQueryID.ToString());
                        htblGlobalUpdateSite.Add("HEADERFLAG", strHeaderFlag);
                        htblGlobalUpdateSite.Add("SECTIONID", lstrSectionID);
                        objDBGlobalUpdate.SaveGlobalUpdateSites(strTrialName, strLoginID, strLanguage, htblGlobalUpdateSite, objDBHelper, objTrans);
                        objDBGlobalUpdate.SaveQueryMaster(strTrialName, strLoginID, strLanguage, lintNewQueryID.ToString(), lstrQueryStatus, lstrQueryTrialDescription, lstrDescription, lstrUTCDateTime, objDBHelper, objTrans);
                        for (int lintSiteSubjectLoop = 0; lintSiteSubjectLoop < ldtblSiteSubject.Rows.Count; lintSiteSubjectLoop++)
                        {
                            for (lintFieldLoop = 0; lintFieldLoop < htblFieldID.Count; lintFieldLoop++)
                            {
                                lstrTempFieldID = Convert.ToString(htblFieldID[lintFieldLoop]);
                                lstrTempFieldName = Convert.ToString(htblFieldName[lintFieldLoop]);
                                lstrTempFieldValue = Convert.ToString(htblFieldValue[lintFieldLoop]);
                                lstrFieldNewValue = Convert.ToString(htblFieldValue[lintFieldLoop]);
                                lstrMissingFieldValue = Convert.ToString(htblMissingFieldValue[lintFieldLoop]);
                                lstrMissingFieldReason = Convert.ToString(htblMissingFieldReason[lintFieldLoop]);
                                htblGlobalUpdateSiteSubjects.Clear();
                                htblGlobalUpdateSiteSubjects.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                                htblGlobalUpdateSiteSubjects.Add("SITEID", ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString());
                                htblGlobalUpdateSiteSubjects.Add("CRFOBJECTID", ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString());
                                //htblGlobalUpdateSiteSubjects.Add("VISITID", lstrVisitID);
                                //htblGlobalUpdateSiteSubjects.Add("SECTIONID", lstrSectionID);
                                htblGlobalUpdateSiteSubjects.Add("VISITID", hinhVisitID.Value);
                                htblGlobalUpdateSiteSubjects.Add("SECTIONID", hinhSectionID.Value);
                                htblGlobalUpdateSiteSubjects.Add("FIELDID", lstrTempFieldID);
                                htblGlobalUpdateSiteSubjects.Add("FIELDNAME", lstrTempFieldName);
                                htblGlobalUpdateSiteSubjects.Add("MRROWID", lstrMRROWID);
                                htblGlobalUpdateSiteSubjects.Add("VERSIONID", ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CURRVERSIONID"].ToString());
                                objNewFieldValue = lstrFieldNewValue;
                                objDBGlobalUpdate.SaveGlobalUpdateSiteSubjects(strTrialName, strLoginID, strLanguage, htblGlobalUpdateSiteSubjects, objDBHelper, objTrans, ref objOriginalFieldValue, Convert.ToString(ViewState["FROMPAGE"]));
                                objDBGlobalUpdate.SaveQueryDetails(strTrialName, strLoginID, lintNewQueryID.ToString(), ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString(), lstrVisitID,
                                    lstrSectionID, lstrVersionID, lstrTempFieldID, lstrMRROWID, lstrPageNum, objOriginalFieldValue, objNewFieldValue, objDBHelper, objTrans, Convert.ToString(ViewState["FROMPAGE"]));
                            }
                        }
                    }
                    lstrTempSiteID = ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString();
                }





                #endregion "Field List Value Collection"

                #region "Update Subject Field Value"
                lstrFieldIDs = string.Empty;
                lstrFieldNames = string.Empty;
                lstrFieldValues = string.Empty;
                lstrMissingFieldValue = string.Empty;
                lstrMissingFieldReason = string.Empty;
                for (int lintarr = 0; lintarr < htblFieldID.Count; lintarr++)
                {
                    lstrFieldIDs = lstrFieldIDs + htblFieldID[lintarr].ToString() + ",";
                    lstrFieldNames = lstrFieldNames + htblFieldName[lintarr].ToString() + ",";
                    lstrFieldValues = lstrFieldValues + htblFieldValue[lintarr].ToString() + "|";
                    lstrMissingFieldValue = lstrMissingFieldValue + Convert.ToString(htblMissingFieldValue[lintarr]) + ",";
                    lstrMissingFieldReason = lstrMissingFieldReason + Convert.ToString(htblMissingFieldReason[lintarr]) + ",";
                }
                lstrFieldIDs = lstrFieldIDs.TrimEnd(',');
                lstrFieldNames = lstrFieldNames.TrimEnd(',');
                lstrFieldValues = lstrFieldValues.TrimEnd('|');
                lstrMissingFieldValue = lstrMissingFieldValue.TrimEnd(',');
                lstrMissingFieldReason = lstrMissingFieldReason.TrimEnd(',');

                for (lintSubjectLoop = 0; lintSubjectLoop < ldtblSubject.Rows.Count; lintSubjectLoop++)
                {
                    if (ldtblSubject.Rows[lintSubjectLoop]["APPROVALREQUIRED"].ToString() != "Y")  //Y - Approval required, N - No Approval Required
                    {
                        objField.UpdateFieldValue(strTrialName, strLanguage, strLoginID, Convert.ToString(Session["DEVICETYPE"]), ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]),
                            lstrFieldIDs, lstrFieldNames, ViewState["MRROWID"].ToString(), ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString(), lstrFieldValues, lstrDescription, "U", "RES_MSG_GLOBALUPDATE", lstrMissingFieldValue, lstrMissingFieldReason, objDBHelper, objTrans);
                    }
                }
                #endregion "Update Subject Field Value"
                objTrans.Commit();
            }
            catch (Exception ExGetAllSites)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(strTrialName, ExGetAllSites);
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ConfirmGlobalUpdateInfo
        Description : This Method is used to confirm header global update
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void ConfirmGlobalUpdateInfo()
        {
            int lintSubjectLoop = 0;
            int lintFieldLoop = 0;
            DataTable ldtblSubject = null;
            DataTable ldtblSite = null;
            bool lblnSend = false;
            string lstrApprovalRequried = string.Empty;
            string lstrCRFObjectIDs = null;
            string[] lstrarrCRFObjectIDs = null;
            int lintarrLoop = 0;
            string lstrCurrentVersionID = "1";
            int lintSiteID = 0;
            string lstrSiteType = string.Empty;
            DataTable ldtblSubjectListforaSite = null;
            string[] lstrarrFieldID = null;
            string[] lstrarrFieldName = null;
            string[] lstrarrFieldValue = null;
            string lstrFieldIDs = string.Empty;
            string lstrFieldNames = string.Empty;
            string lstrFieldValues = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            Query objQuery = null;
            SectionManagement objSection = null;
            FieldManagement objField = null;
            int lintGlobalUpdateID = 0;
            string lstrUTCDateTime = string.Empty;
            string lstrAllorSomeSites = string.Empty;
            int lintSelectedSiteCount = 0;
            Hashtable htblGlobalUpdate = new Hashtable();
            Hashtable htblGlobalUpdateList = new Hashtable();
            Hashtable htblGlobalUpdateSite = new Hashtable();
            Hashtable htblGlobalUpdateQueryDetail = new Hashtable();
            Hashtable htblGlobalUpdateSiteSubjects = new Hashtable();
            Hashtable htblHeaderGlobalUpdateDetail = new Hashtable();
            string lstrDescription = txtComments.Text.Trim().Replace("'", "''");
            DataTable ldtblQuery = new DataTable();
            DataTable ldtblSiteSubject = new DataTable();
            string lstrCRFObjectID = string.Empty;
            string lstrVisitID = string.Empty;
            string lstrSectionID = string.Empty;
            string lstrMRROWID = string.Empty;
            string lstrVersionID = string.Empty;
            string lstrPageNum = string.Empty;
            int lintNewQueryID = 0;
            DataTable ldtblSREMissingData = null;
            DataTable ldtblMREMissingData = null;
            DataTable ldtblSREFieldList = null;
            CRFHandler objCRFHandler = null;
            DataTable ldtblHeaderSectionInfoforSubject = null;
            object objOriginalFieldValue = null;
            object objNewFieldValue = null;
            string lstrQueryStatus = "S";
            string lstrSectionIDToGetTableName = string.Empty;
            string lstrQueryTrialDescription = string.Empty;
            string lstrResourceDesc = string.Empty;
            string lstrControlType = string.Empty;
            try
            {
                strHeaderFlag = ViewState["HEADERFLAG"].ToString();
                lstrCRFObjectID = ViewState["CRFOBJECTID"].ToString();
                //lstrVisitID = Convert.ToString(Session["VisitIDforGU"]);
                //lstrSectionID = Convert.ToString(Session["SectionIDforGU"]);             
                lstrSectionID = Convert.ToString(ViewState["SECTIONID"]);
                lstrVisitID = Convert.ToString(ViewState["VISITID"]);
                lstrMRROWID = ViewState["MRROWID"].ToString();
                lstrVersionID = ViewState["VERSIONID"].ToString();
                lstrPageNum = ViewState["PAGENUM"].ToString();
                objSection = new SectionManagement();
                objField = new FieldManagement();
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                {
                    strGivenSectionName = objSection.GetSectionNameForSectionID(strTrialName, "0", Convert.ToString(ViewState["VERSIONID"]));
                }
                else
                {
                    strGivenSectionName = objSection.GetSectionNameForSectionID(strTrialName, Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["VERSIONID"]));
                }

                DBGlobalUpdate objDBGlobalUpdate = new DBGlobalUpdate();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                objQuery = new Query();
                ldtblSubject = new DataTable();
                ldtblSubject.Columns.Add("SITEID");
                ldtblSubject.Columns.Add("CRFOBJECTID");
                ldtblSubject.Columns.Add("CURRVERSIONID");
                ldtblSubject.Columns.Add("APPROVALREQUIRED");

                ldtblSite = new DataTable();
                ldtblSite.Columns.Add("SITEID");
                ldtblSite.Columns.Add("APPROVALREQUIRED");
                ldtblSite.Columns.Add("ALLORSOME");
                ldtblSite.Columns.Add("HEADERFLAG");
                ldtblSite.Columns.Add("SITETYPE");

                #region "Site Grid View Process"
                foreach (GridViewRow dbgRow in dbgSiteList.Rows)
                {
                    lblnSend = ((CheckBox)dbgRow.FindControl("chkSelect")).Checked;
                    if (lblnSend)
                    {
                        lintSelectedSiteCount++;
                        lintSiteID = Convert.ToInt32(((HiddenField)dbgRow.FindControl("hinhSiteID")).Value);
                        lstrSiteType = Convert.ToString(((HiddenField)dbgRow.FindControl("hinhSiteType")).Value);
                        lstrApprovalRequried = ((RadioButtonList)dbgRow.FindControl("rdlApprovalRequired")).SelectedValue;
                        DataRow drowSite = ldtblSite.NewRow();
                        drowSite["SITEID"] = lintSiteID.ToString();
                        drowSite["APPROVALREQUIRED"] = lstrApprovalRequried;
                        drowSite["HEADERFLAG"] = strHeaderFlag;
                        drowSite["SITETYPE"] = lstrSiteType;
                        if (((RadioButton)dbgRow.FindControl("radAll")).Checked)
                        {
                            drowSite["ALLORSOME"] = "A";
                            //ldtblSubjectListforaSite = objDBGlobalUpdate.GetSubjectListforaSite(strTrialName, lintSiteID, lstrSectionID, lstrVisitID);
                            ldtblSubjectListforaSite = objDBGlobalUpdate.GetSubjectListforaSite(strTrialName, lintSiteID, hinhSectionID.Value, hinhVisitID.Value);
                            if (ldtblSubjectListforaSite.Rows.Count > 0)
                            {
                                for (lintSubjectLoop = 0; lintSubjectLoop < ldtblSubjectListforaSite.Rows.Count; lintSubjectLoop++)
                                {
                                    DataRow drowSubject = ldtblSubject.NewRow();
                                    drowSubject["SITEID"] = lintSiteID.ToString();
                                    drowSubject["CRFOBJECTID"] = ldtblSubjectListforaSite.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString();
                                    drowSubject["CURRVERSIONID"] = ldtblSubjectListforaSite.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString();
                                    drowSubject["APPROVALREQUIRED"] = lstrApprovalRequried;
                                    ldtblSubject.Rows.Add(drowSubject);
                                }
                            }
                        }
                        else
                        {
                            drowSite["ALLORSOME"] = "S";
                            lstrCRFObjectIDs = ((HiddenField)dbgRow.FindControl("hinhCRFObjectIDs")).Value.TrimEnd(',');
                            lstrarrCRFObjectIDs = lstrCRFObjectIDs.Split(',');
                            for (lintarrLoop = 0; lintarrLoop < lstrarrCRFObjectIDs.Length; lintarrLoop++)
                            {
                                objDBGlobalUpdate.GetGlobalUpdateSubjectInfo(strTrialName, lintSiteID, lstrarrCRFObjectIDs[lintarrLoop].ToString(), ref lstrCurrentVersionID);
                                DataRow drowSubject = ldtblSubject.NewRow();
                                drowSubject["SITEID"] = lintSiteID.ToString();
                                drowSubject["CRFOBJECTID"] = lstrarrCRFObjectIDs[lintarrLoop].ToString();
                                drowSubject["CURRVERSIONID"] = lstrCurrentVersionID;
                                drowSubject["APPROVALREQUIRED"] = lstrApprovalRequried;
                                ldtblSubject.Rows.Add(drowSubject);
                            }
                        }
                        ldtblSite.Rows.Add(drowSite);
                    }
                }
                if (lintSelectedSiteCount == dbgSiteList.Rows.Count)
                    lstrAllorSomeSites = "A"; // All Sites Selected
                else
                    lstrAllorSomeSites = "S"; // All Sites Selected
                #endregion "Site Grid View Process"

                objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();

                #region "Field List Value Collection"
                lstrarrFieldID = new string[dtlFields.Items.Count];
                lstrarrFieldName = new string[dtlFields.Items.Count];
                lstrarrFieldValue = new string[dtlFields.Items.Count];
                lintFieldLoop = 0;

                htblGlobalUpdate.Add("VISITID", ViewState["VISITID"].ToString());
                htblGlobalUpdate.Add("SECTIONID", ViewState["SECTIONID"].ToString());
                htblGlobalUpdate.Add("COMMENTS", lstrDescription);
                htblGlobalUpdate.Add("ALLORSOMESITES", lstrAllorSomeSites);
                htblGlobalUpdate.Add("UTCDATETIME", lstrUTCDateTime);
                htblGlobalUpdate.Add("MRROWID", ViewState["MRROWID"].ToString());
                htblGlobalUpdate.Add("PAGENUM", ViewState["PAGENUM"].ToString());

                htblFieldID = (Hashtable)Session["htblFieldID"];
                htblFieldName = (Hashtable)Session["htblFieldName"];
                htblFieldValue = (Hashtable)Session["htblFieldValue"];
                htblMissingFieldValue = (Hashtable)Session["htblMissingFieldValue"];
                htblMissingFieldReason = (Hashtable)Session["htblMissingFieldReason"];
                Session["htblFieldID"] = null;
                Session["htblFieldName"] = null;
                Session["htblFieldValue"] = null;
                Session["htblMissingFieldValue"] = null;
                Session["htblMissingFieldReason"] = null;
                lintFieldLoop = 0;
                foreach (DataListItem dtlItem in dtlFields.Items)
                {
                    HiddenField hinhFieldName = (HiddenField)dtlItem.FindControl("hinhFieldName");
                    HiddenField hinhFieldID = (HiddenField)dtlItem.FindControl("hinhFieldID");
                    //if (Convert.ToInt32(ViewState["MRROWID"]) == 0)
                    //    lstrFieldIDTogetValue = hinhFieldName.Value + Convert.ToString(ViewState["SECTIONID"]) + Convert.ToString(ViewState["VISITID"]);
                    //else
                    //    lstrFieldIDTogetValue = "MRSR_" + lstrFieldName + hinhFieldID.Value + Convert.ToString(ViewState["VISITID"]) + Convert.ToString(ViewState["SECTIONID"]) + Convert.ToInt32(ViewState["MRROWID"]);
                    lstrarrFieldID[lintFieldLoop] = Convert.ToString(htblFieldID[lintFieldLoop]);
                    lstrarrFieldName[lintFieldLoop] = Convert.ToString(htblFieldName[lintFieldLoop]);
                    lstrarrFieldValue[lintFieldLoop] = Convert.ToString(htblFieldValue[lintFieldLoop]);
                    lstrFieldNewValue = Convert.ToString(htblFieldValue[lintFieldLoop]);
                    lstrMissingFieldValue = Convert.ToString(htblMissingFieldValue[lintFieldLoop]);
                    lstrMissingFieldReason = Convert.ToString(htblMissingFieldReason[lintFieldLoop]);
                    lintFieldLoop++;
                    lintGlobalUpdateID = objDBGlobalUpdate.GetGlobalUpdateID(strTrialName, strLoginID, lstrDescription, objDBHelper, objTrans);
                    htblGlobalUpdateList.Clear();
                    htblGlobalUpdateList.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                    htblGlobalUpdateList.Add("FIELDID", hinhFieldID.Value);                  
                    htblGlobalUpdateList.Add("NEWVALUE", lstrFieldNewValue);
                    lstrControlType = objField.GetControlTypeForFieldID(strTrialName, Convert.ToInt32(hinhSectionID.Value), Convert.ToString(hinhFieldID.Value), Convert.ToInt32(ViewState["VERSIONID"]));
                    objDBGlobalUpdate.SaveGlobalUpdateList(strTrialName, strLoginID, strLanguage, htblGlobalUpdate, htblGlobalUpdateList, objDBHelper, objTrans);
                    for (int lintSiteTableLoop = 0; lintSiteTableLoop < ldtblSite.Rows.Count; lintSiteTableLoop++)
                    {
                        string lstrRowFilter = "SITEID = " + ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString() + " AND APPROVALREQUIRED = 'Y'";
                        DataView ldviwGUSubjects = new DataView();
                        ldviwGUSubjects = ldtblSubject.DefaultView;
                        ldviwGUSubjects.RowFilter = lstrRowFilter;
                        ldtblSiteSubject = ldviwGUSubjects.ToTable();
                        for (int lintSiteSubjectLoop = 0; lintSiteSubjectLoop < ldtblSiteSubject.Rows.Count; lintSiteSubjectLoop++)
                        {
                            ldtblQuery = objDBGlobalUpdate.GetExistingQueryforSiteSubject(strTrialName, lstrVisitID, ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString(), lstrSectionID, hinhFieldID.Value, lstrMRROWID, lstrPageNum, objDBHelper, objTrans);
                            for (int lintQueryLoop = 0; lintQueryLoop < ldtblQuery.Rows.Count; lintQueryLoop++)
                            {
                                htblGlobalUpdateQueryDetail.Clear();
                                htblGlobalUpdateQueryDetail.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                                htblGlobalUpdateQueryDetail.Add("SITEID", ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString());
                                htblGlobalUpdateQueryDetail.Add("CRFOBJECTID", ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString());
                                htblGlobalUpdateQueryDetail.Add("QUERYID", ldtblQuery.Rows[lintQueryLoop]["QUERYID"].ToString());
                                htblGlobalUpdateQueryDetail.Add("QUERYSTATUS", ldtblQuery.Rows[lintQueryLoop]["QUERYSTATUS"].ToString());
                                htblGlobalUpdateQueryDetail.Add("PREVSGLOBALUPDATEID", ldtblQuery.Rows[lintQueryLoop]["PREVSGLOBALUPDATEID"].ToString());
                                objDBGlobalUpdate.SaveGlobalUpdateQueryDetail(strTrialName, strLoginID, strLanguage, htblGlobalUpdateQueryDetail, objDBHelper, objTrans);
                                objDBGlobalUpdate.UpdateQueryStatus(strTrialName, strLoginID, strLanguage, ldtblQuery.Rows[lintQueryLoop]["QUERYID"].ToString(), "F", objDBHelper, objTrans);
                            }
                        }
                        ldviwGUSubjects = ldtblSubject.DefaultView;
                        ldviwGUSubjects.RowFilter = "SITEID = " + ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString();
                        //ldviwGUSubjects.RowFilter = lstrRowFilter;
                        ldtblSiteSubject = ldviwGUSubjects.ToTable();
                        if (ldtblSiteSubject.Rows.Count > 0)
                        {
                            lintNewQueryID = objDBGlobalUpdate.GetNextQueryID(objDBHelper, objTrans);
                            if (ldtblSite.Rows[lintSiteTableLoop]["APPROVALREQUIRED"].ToString() == "N")
                            {
                                lstrQueryStatus = "S";
                                if (ldtblSite.Rows[lintSiteTableLoop]["SITETYPE"].ToString() == "E")
                                {
                                    lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESOLVEDQUERY", ref lstrResourceDesc);
                                }
                                else
                                {
                                    lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RAISEDQUERYNOAPPROVALREQUIRED", ref lstrResourceDesc);
                                    lstrQueryTrialDescription = lstrQueryTrialDescription + " " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MANUALQUERYMOVEDTOPRINTQUEUE", ref lstrResourceDesc);
                                }
                            }
                            else
                            {
                                if (ldtblSite.Rows[lintSiteTableLoop]["SITETYPE"].ToString() == "E")
                                {
                                    lstrQueryStatus = "U";
                                    lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ANSWEREDQUERY", ref lstrResourceDesc);
                                }
                                else
                                {
                                    lstrQueryStatus = "Q";
                                    lstrQueryTrialDescription = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RAISEDQUERY", ref lstrResourceDesc);
                                    lstrQueryTrialDescription = lstrQueryTrialDescription + " " + objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MANUALQUERYMOVEDTOPRINTQUEUE", ref lstrResourceDesc);
                                }
                            }
                            htblGlobalUpdateSite.Clear();
                            htblGlobalUpdateSite.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                            htblGlobalUpdateSite.Add("SITEID", ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString());
                            htblGlobalUpdateSite.Add("APPROVALREQUIRED", ldtblSite.Rows[lintSiteTableLoop]["APPROVALREQUIRED"].ToString());
                            htblGlobalUpdateSite.Add("ALLORSOME", ldtblSite.Rows[lintSiteTableLoop]["ALLORSOME"].ToString());
                            htblGlobalUpdateSite.Add("QUERYID", lintNewQueryID.ToString());
                            htblGlobalUpdateSite.Add("HEADERFLAG", strHeaderFlag);
                            htblGlobalUpdateSite.Add("SECTIONID", lstrSectionID);
                            objDBGlobalUpdate.SaveGlobalUpdateSites(strTrialName, strLoginID, strLanguage, htblGlobalUpdateSite, objDBHelper, objTrans);

                            objDBGlobalUpdate.SaveQueryMaster(strTrialName, strLoginID, strLanguage, lintNewQueryID.ToString(), lstrQueryStatus, lstrQueryTrialDescription, lstrDescription, lstrUTCDateTime, objDBHelper, objTrans);
                            string lstrTempFieldValue = lstrFieldNewValue;
                            for (int lintSiteSubjectLoop = 0; lintSiteSubjectLoop < ldtblSiteSubject.Rows.Count; lintSiteSubjectLoop++)
                            {
                                lstrFieldNewValue = lstrTempFieldValue;
                                htblGlobalUpdateSiteSubjects.Clear();
                                htblGlobalUpdateSiteSubjects.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                                htblGlobalUpdateSiteSubjects.Add("SITEID", ldtblSite.Rows[lintSiteTableLoop]["SITEID"].ToString());
                                htblGlobalUpdateSiteSubjects.Add("CRFOBJECTID", ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString());
                                //htblGlobalUpdateSiteSubjects.Add("VISITID", lstrVisitID);
                                //htblGlobalUpdateSiteSubjects.Add("SECTIONID", lstrSectionID);
                                htblGlobalUpdateSiteSubjects.Add("VISITID", hinhVisitID.Value);
                                htblGlobalUpdateSiteSubjects.Add("SECTIONID", hinhSectionID.Value);
                                htblGlobalUpdateSiteSubjects.Add("FIELDID", hinhFieldID.Value);
                                htblGlobalUpdateSiteSubjects.Add("FIELDNAME", hinhFieldName.Value);
                                htblGlobalUpdateSiteSubjects.Add("MRROWID", lstrMRROWID);
                                htblGlobalUpdateSiteSubjects.Add("VERSIONID", ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CURRVERSIONID"].ToString());
                                if (lstrControlType.ToUpper() == "GROUPING SLIDER")
                                    objField.UpdateGroupingSliderFieldValue(ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString(), hinhVisitID.Value, hinhSectionID.Value, ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CURRVERSIONID"].ToString(), hinhFieldName.Value.Trim(), ref lstrFieldNewValue, objDBHelper, objTrans);
                                objNewFieldValue = lstrFieldNewValue;
                                objDBGlobalUpdate.SaveGlobalUpdateSiteSubjects(strTrialName, strLoginID, strLanguage, htblGlobalUpdateSiteSubjects, objDBHelper, objTrans, ref objOriginalFieldValue, Convert.ToString(ViewState["FROMPAGE"]));                             
                                objDBGlobalUpdate.SaveQueryDetails(strTrialName, strLoginID, lintNewQueryID.ToString(), ldtblSiteSubject.Rows[lintSiteSubjectLoop]["CRFOBJECTID"].ToString(), lstrVisitID,
                                    lstrSectionID, lstrVersionID, hinhFieldID.Value, lstrMRROWID, lstrPageNum, objOriginalFieldValue, objNewFieldValue, objDBHelper, objTrans, Convert.ToString(ViewState["FROMPAGE"]));
                            }
                        }
                    }
                }

                #endregion "Field List Value Collection"

                #region "Update Subject Field Value"
                lstrFieldIDs = string.Empty;
                lstrFieldNames = string.Empty;
                lstrFieldValues = string.Empty;
                lstrMissingFieldValue = string.Empty;
                lstrMissingFieldReason = string.Empty;
                for (int lintarr = 0; lintarr < lstrarrFieldID.Length; lintarr++)
                {
                    lstrFieldIDs = lstrFieldIDs + lstrarrFieldID[lintarr].ToString() + ",";
                    lstrFieldNames = lstrFieldNames + lstrarrFieldName[lintarr].ToString() + ",";
                    lstrFieldValues = lstrFieldValues + lstrarrFieldValue[lintarr].ToString() + "|";
                    lstrMissingFieldValue = lstrMissingFieldValue + Convert.ToString(htblMissingFieldValue[lintarr]) + ",";
                    lstrMissingFieldReason = lstrMissingFieldReason + Convert.ToString(htblMissingFieldReason[lintarr]) + ",";
                }
                lstrFieldIDs = lstrFieldIDs.TrimEnd(',');
                lstrFieldNames = lstrFieldNames.TrimEnd(',');
                lstrFieldValues = lstrFieldValues.TrimEnd('|');
                lstrMissingFieldValue = lstrMissingFieldValue.TrimEnd(',');
                lstrMissingFieldReason = lstrMissingFieldReason.TrimEnd(',');

                for (lintSubjectLoop = 0; lintSubjectLoop < ldtblSubject.Rows.Count; lintSubjectLoop++)
                {
                    if (ldtblSubject.Rows[lintSubjectLoop]["APPROVALREQUIRED"].ToString() != "Y")  //Y - Approval required, N - No Approval Required
                    {
                        if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                        {
                            //ldtblHeaderSectionInfoforSubject = objDBGlobalUpdate.GetHeaderSectionInfoforSubject(strTrialName, Convert.ToString(ViewState["RECEIVEDSECTIONID"]), ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), "CRF_" + strGivenSectionName, strHeaderFlag, ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString());
                            ldtblHeaderSectionInfoforSubject = objDBGlobalUpdate.GetHeaderSectionInfoforSubject(strTrialName, lstrSectionID, ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), "CRF_" + strGivenSectionName, strHeaderFlag, ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString());

                            for (int lintHeaderSectionLoop = 0; lintHeaderSectionLoop < ldtblHeaderSectionInfoforSubject.Rows.Count; lintHeaderSectionLoop++)
                            {
                                htblHeaderGlobalUpdateDetail.Clear();
                                htblHeaderGlobalUpdateDetail.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                                htblHeaderGlobalUpdateDetail.Add("SITEID", ldtblSubject.Rows[lintSubjectLoop]["SITEID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("CRFOBJECTID", ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("HEADERFLAG", strHeaderFlag);
                                htblHeaderGlobalUpdateDetail.Add("VISITID", ldtblHeaderSectionInfoforSubject.Rows[lintHeaderSectionLoop]["VISITID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("SECTIONID", ldtblHeaderSectionInfoforSubject.Rows[lintHeaderSectionLoop]["SECTIONID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("FIELDNAME", lstrarrFieldName[0].ToString());
                                htblHeaderGlobalUpdateDetail.Add("FIELDID", lstrarrFieldID[0].ToString());
                                htblHeaderGlobalUpdateDetail.Add("VERSIONID", ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString());
                                objDBGlobalUpdate.SaveHeaderGlobalUpdateDetail(strTrialName, strLoginID, strLanguage, htblHeaderGlobalUpdateDetail, objDBHelper, objTrans);
                                objField.UpdateFieldValue(strTrialName, strLanguage, strLoginID, Convert.ToString(Session["DEVICETYPE"]), ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), ldtblHeaderSectionInfoforSubject.Rows[lintHeaderSectionLoop]["VISITID"].ToString(), ldtblHeaderSectionInfoforSubject.Rows[lintHeaderSectionLoop]["SECTIONID"].ToString(),
                                    lstrFieldIDs, lstrFieldNames, ViewState["MRROWID"].ToString(), ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString(), lstrFieldValues, lstrDescription, "U", "RES_MSG_GLOBALUPDATE", lstrMissingFieldValue, lstrMissingFieldReason, objDBHelper, objTrans);
                            }
                        }
                        else
                        {
                            objField.UpdateFieldValue(strTrialName, strLanguage, strLoginID, Convert.ToString(Session["DEVICETYPE"]), ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]),
                                lstrFieldIDs, lstrFieldNames, ViewState["MRROWID"].ToString(), ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString(), lstrFieldValues, lstrDescription, "U", "RES_MSG_GLOBALUPDATE", lstrMissingFieldValue, lstrMissingFieldReason, objDBHelper, objTrans);
                        }
                    }
                    else
                    {
                        if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
                        {
                            //ldtblHeaderSectionInfoforSubject = objDBGlobalUpdate.GetHeaderSectionInfoforSubject(strTrialName, Convert.ToString(ViewState["RECEIVEDSECTIONID"]), ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), "CRF_" + strGivenSectionName, strHeaderFlag, ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString());
                            ldtblHeaderSectionInfoforSubject = objDBGlobalUpdate.GetHeaderSectionInfoforSubject(strTrialName, lstrSectionID, ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString(), "CRF_" + strGivenSectionName, strHeaderFlag, ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString());

                            for (int lintHeaderSectionLoop = 0; lintHeaderSectionLoop < ldtblHeaderSectionInfoforSubject.Rows.Count; lintHeaderSectionLoop++)
                            {
                                htblHeaderGlobalUpdateDetail.Clear();
                                htblHeaderGlobalUpdateDetail.Add("GLOBALUPDATEID", lintGlobalUpdateID.ToString());
                                htblHeaderGlobalUpdateDetail.Add("SITEID", ldtblSubject.Rows[lintSubjectLoop]["SITEID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("CRFOBJECTID", ldtblSubject.Rows[lintSubjectLoop]["CRFOBJECTID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("HEADERFLAG", strHeaderFlag);
                                htblHeaderGlobalUpdateDetail.Add("VISITID", ldtblHeaderSectionInfoforSubject.Rows[lintHeaderSectionLoop]["VISITID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("SECTIONID", ldtblHeaderSectionInfoforSubject.Rows[lintHeaderSectionLoop]["SECTIONID"].ToString());
                                htblHeaderGlobalUpdateDetail.Add("FIELDNAME", lstrarrFieldName[0].ToString());
                                htblHeaderGlobalUpdateDetail.Add("FIELDID", lstrarrFieldID[0].ToString());
                                htblHeaderGlobalUpdateDetail.Add("VERSIONID", ldtblSubject.Rows[lintSubjectLoop]["CURRVERSIONID"].ToString());
                                objDBGlobalUpdate.SaveHeaderGlobalUpdateDetail(strTrialName, strLoginID, strLanguage, htblHeaderGlobalUpdateDetail, objDBHelper, objTrans);
                            }
                        }
                    }

                }
                #endregion "Update Subject Field Value"
                objTrans.Commit();
            }
            catch (Exception ExGetAllSites)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(strTrialName, ExGetAllSites);
            }
        }

        private void ValidateHeader()
        {
            try
            {
                strHeaderFlag = rdlHeaderFlag.SelectedValue;
                ViewState["HEADERFLAG"] = strHeaderFlag;
                pnlHeaderDetail.Visible = false;
                pnlGlobalUpdate.Visible = true;
                pnlConfirm.Visible = false;
                GetGlobalUpdateFieldInfo();
                GetAllSites();
            }
            catch (Exception ExValidateHeader)
            {
                AccLogHandler.LogException(strTrialName, ExValidateHeader);
            }
        }

        protected void dtlFields_ItemDataBound(object sender, DataListItemEventArgs e)
        {
            string strField = string.Empty;
            string lstrSectionIdforGU = Convert.ToString(ViewState["SectionIdforGU"]);
            string lstrVisitIDforGU = Convert.ToString(ViewState["VisitIDforGU"]);
            try
            {
                if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
                {
                    Label lblFieldLabel = (Label)e.Item.FindControl("lblFieldLabel");
                    HiddenField hinhFieldID = (HiddenField)e.Item.FindControl("hinhFieldID");
                    HiddenField hinhSourceFielD = (HiddenField)e.Item.FindControl("hinhSourceFielD");
                    HiddenField hinhFieldName = (HiddenField)e.Item.FindControl("hinhFieldName");
                    HiddenField hinhFieldLabel = (HiddenField)e.Item.FindControl("hinhFieldLabel");
                    HiddenField hinhFieldCodeList = (HiddenField)e.Item.FindControl("hinhFieldCodeList");
                    Label lblNewValue = (Label)e.Item.FindControl("lblNewValue");
                    hinhFieldID.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "FIELDID"));
                    hinhFieldName.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "FIELDNAME"));
                    hinhFieldLabel.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "FIELDLABEL"));
                    lblFieldLabel.Text = hinhFieldLabel.Value;
                    hinhFieldCodeList.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "CODELIST"));

                    //objCRFHandler.GetField(strTrialName, Convert.ToInt32(ViewState["CRFOBJECTID"]), Convert.ToInt32(ViewState["VISITID"]), Convert.ToInt32(ViewState["SECTIONID"]), Convert.ToInt32(hinhFieldID.Value), Convert.ToInt32(ViewState["VERSIONID"]), Convert.ToInt32(ViewState["MRROWID"]), hinhFieldName.Value.Trim(), ResolvePage.QueryResolve, ref strField);
                    objCRFHandler.GetField(strTrialName, Convert.ToInt32(ViewState["CRFOBJECTID"]), Convert.ToInt32(hinhVisitID.Value), Convert.ToInt32(hinhSectionID.Value), Convert.ToInt32(hinhFieldID.Value), Convert.ToInt32(ViewState["VERSIONID"]), Convert.ToInt32(ViewState["MRROWID"]), hinhFieldName.Value.Trim(), ResolvePage.GlobalUpdate, ref strField);
                    if (strField != string.Empty)
                        lblNewValue.Text = strField;

                    if (Convert.ToInt32(ViewState["MRROWID"]) == 0)
                    {
                        strISMRASSRE = "0";
                        strChangeMissingFieldId = hinhFieldName.Value.Trim() + Convert.ToString(ViewState["SECTIONID"]) + Convert.ToString(ViewState["VISITID"]);
                    }
                    else
                    {
                        strISMRASSRE = "1";
                        strChangeMissingFieldId = "MRSR_" + hinhFieldName.Value + "_" + hinhFieldID.Value + "_" + hinhVisitID.Value + "_" + hinhSectionID.Value + "_" + Convert.ToInt32(ViewState["MRROWID"]);
                        strMRASSREFieldID = hinhFieldID.Value + "_" + hinhVisitID.Value + "_" + hinhSectionID.Value + "_" + Convert.ToInt32(ViewState["MRROWID"]);
                    }
                }
            }
            catch (Exception ExdbgFieldListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgFieldListRowDataBound);
            }
        }

        protected void dbgSiteList_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            try
            {
                if (e.Row.RowType == DataControlRowType.DataRow)
                {
                    Label lblSiteName = (Label)e.Row.Cells[0].FindControl("lblSiteName");
                    CheckBox chkSelect = (CheckBox)e.Row.Cells[0].FindControl("chkSelect");
                    HiddenField hinhSiteID = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteID");
                    HiddenField hinhSiteType = (HiddenField)e.Row.Cells[0].FindControl("hinhSiteType");
                    RadioButtonList rdlApprovalRequired = (RadioButtonList)e.Row.Cells[1].FindControl("rdlApprovalRequired");
                    RadioButton radAll = (RadioButton)e.Row.Cells[2].FindControl("radAll");
                    RadioButton radSelected = (RadioButton)e.Row.Cells[2].FindControl("radSelected");
                    Label lblSelectedSubjects = (Label)e.Row.Cells[2].FindControl("lblSelectedSubjects");
                    TextBox txtSubjects = (TextBox)e.Row.Cells[2].FindControl("txtSubjects");
                    HiddenField hinhCRFObjectIDs = (HiddenField)e.Row.Cells[2].FindControl("hinhCRFObjectIDs");
                    hinhSiteID.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEID"));
                    hinhSiteType.Value = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITETYPE"));
                    lblSiteName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SITEIDENTIFIER"));
                    rdlApprovalRequired.Items[0].Text = Convert.ToString(ViewState["Yes"]);
                    rdlApprovalRequired.Items[1].Text = Convert.ToString(ViewState["No"]);
                    radAll.Text = ViewState["All"].ToString();
                    radSelected.Text = ViewState["Select"].ToString();
                    lblSelectedSubjects.Text = ViewState["SelectSubjects"].ToString();
                    txtSubjects.Attributes.Add("readonly", "readonly");
                    radAll.Attributes.Add("onchange", "javascript:return AssignSubjects('" + txtSubjects.ClientID + "','" + hinhCRFObjectIDs.ClientID + "', '" + hinhSiteID.Value + "','" + Convert.ToString(ViewState["SECTIONID"]) + "','" + Convert.ToString(ViewState["VISITID"]) + "','A','" + radAll.ClientID + "','" + radSelected.ClientID + "');");
                    radSelected.Attributes.Add("onchange", "javascript:return AssignSubjects('" + txtSubjects.ClientID + "','" + hinhCRFObjectIDs.ClientID + "', '" + hinhSiteID.Value + "','" + Convert.ToString(ViewState["SECTIONID"]) + "','" + Convert.ToString(ViewState["VISITID"]) + "','S','" + radAll.ClientID + "','" + radSelected.ClientID + "');");
                    if (ViewState["HEADERFLAG"].ToString() != "0")
                    {
                        chkSelect.Checked = true;
                        radSelected.Enabled = false;
                        radAll.Enabled = false;
                    }
                    if (ViewState["HEADERFLAG"].ToString() == "1")
                    {
                        txtSubjects.Text = Convert.ToString(ViewState["SUBJECTID"]);
                        hinhCRFObjectIDs.Value = Convert.ToString(ViewState["CRFOBJECTID"]);
                        radAll.Checked = false;
                        radSelected.Checked = true;
                    }
                    if (ViewState["HEADERFLAG"].ToString() == "2")
                    {
                        radAll.Checked = true;
                        radSelected.Checked = false;
                        txtSubjects.Text = string.Empty;
                        hinhCRFObjectIDs.Value = string.Empty;
                    }
                    if (ViewState["HEADERFLAG"].ToString() == "3")
                    {
                        radSelected.Enabled = true;
                        radAll.Enabled = true;
                        radAll.Checked = true;
                        radSelected.Checked = false;
                        txtSubjects.Text = string.Empty;
                        hinhCRFObjectIDs.Value = string.Empty;
                    }
                }
            }
            catch (Exception ExdbgSiteListRowDataBound)
            {
                AccLogHandler.LogException(strTrialName, ExdbgSiteListRowDataBound);
            }
            finally
            {
            }

        }

        protected void cmdAccept_Click(object sender, EventArgs e)
        {
            pnlHeaderDetail.Visible = false;
            AcceptGlobalUpdate();
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
            {
                hinhCloseWindow.Value = "1";
            }
            else
            {
                pnlHeaderDetail.Visible = false;
                pnlConfirm.Visible = false;
                pnlGlobalUpdate.Visible = true;
            }

        }

        protected void cmdContinue_Click(object sender, EventArgs e)
        {
            pnlHeaderDetail.Visible = false;
            if (Convert.ToString(ViewState["CONTROLTYPE"]) == "IMAGEMAP")
            {
                ConfirmImageMapGlobalUpdateInfo();
            }
            else
            {
                ConfirmGlobalUpdateInfo();
            }
            hinhCloseWindow.Value = "1";
            Session["CRFOBJECTID"] = Convert.ToString(ViewState["CRFOBJECTID"]);
            //hinhVisitID.Value = Convert.ToString(ViewState["VISITID"]);
            //hinhSectionID.Value = Convert.ToString(ViewState["SECTIONID"]);
        }

        protected void CmdCancelGlobalUpdate_Click(object sender, EventArgs e)
        {
            if (Convert.ToString(ViewState["FROMPAGE"]).ToUpper() == "HEADER")
            {
                hinhCloseWindow.Value = "1";
            }
            else
            {
                pnlHeaderDetail.Visible = false;
                GetGlobalUpdateFieldInfo();
                GetAllSites();
            }
        }

        protected void rdlHeaderFlag_SelectedIndexChanged(object sender, EventArgs e)
        {
            ValidateHeader();
        }
    }
}

