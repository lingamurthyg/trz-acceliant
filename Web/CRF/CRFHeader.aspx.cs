/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AcceliantCoreLibrary
File Name : Visits.cs
Type : Business Object 
Description : This class is used to do operations related to  PAPER header.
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.IO;
using System.Data;

namespace Acceliant.CRF
{
    public partial class CRFHeader : System.Web.UI.Page
    {

        string strTableNamePrefix = "CRF_";
        string strDeviceType = string.Empty;
        string strResourceDesc = string.Empty;
        string strReourceValue = string.Empty;
        GlobalizationManager objGlobalization = new GlobalizationManager();
        public string strColor = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                if (!IsPostBack)
                {

                    ViewState["LOGINID"] = Session["LoginID"];
                    ViewState["TRIALNAME"] = Session["TrialName"];
                    ViewState["LANGUAGE"] = Session["Language"];
                    ViewState["ROLEID"] = Session["RoleID"];
                    strColor = Session["COLOR"].ToString();

                    //Validate Session
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + ViewState["TRIALNAME"].ToString() + "');", true);
                        return;
                    }

                    if (Request.QueryString["TRANID"] != null)
                    {
                        CheckTranID(Request.QueryString["TRANID"].ToString());
                    }

                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                    if (Request.QueryString["FROMPAGE"] != null)
                    {
                        if (Request.QueryString["FROMPAGE"] == "TRACK")
                        {
                            ViewState["SECTIONID"] = "0";
                            ViewState["HEADERSECTIONID"] = "0";
                            ViewState["VISITID"] = "99";
                            Session["SectionIDforGU"] = Convert.ToString(ViewState["SECTIONID"]);
                            Session["VisitIDforGU"] = Convert.ToString(ViewState["VISITID"]);
                        }
                        else
                        {
                            ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                            ViewState["HEADERSECTIONID"] = "0";
                            ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                            Session["SectionIDforGU"] = Convert.ToString(ViewState["SECTIONID"]);
                            Session["VisitIDforGU"] = Convert.ToString(ViewState["VISITID"]);
                        }
                    }
                    else
                    {

                        ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                        ViewState["HEADERSECTIONID"] = "0";
                        ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                        Session["SectionIDforGU"] = Convert.ToString(ViewState["SECTIONID"]);
                        Session["VisitIDforGU"] = Convert.ToString(ViewState["VISITID"]);
                    }

                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();

                    LoadSubjectInfo();

                    ViewState["DEVICETYPE"] = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                    Localization();
                    GetPaperInfo();
                    TransformSREXML();
                    cmdSubmit.Attributes.Add("onclick", "return SubmitHeaderData(" + ViewState["VISITID"].ToString() + ",0)");
                }
            }
            catch(Exception exPageLoad)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exPageLoad);
            }
        }

        private void CheckTranID(string pstrTranID)
        {
            try
            {
                string strAlertMessage = string.Empty;
                switch(pstrTranID)
                {
                    case "CT112":
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "CloseHeader()", true);
                        break;
                    case "CT002":
                        strAlertMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_EMPTYHEADER", ref strResourceDesc);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('"+strAlertMessage+"')", true);
                        break;
                }
            }
            catch
            {
                throw;
            }
        }

        private void LoadSubjectInfo()
        {
            try
            {
                Subject objSubject = new Subject();
                DataTable dtblSubjectInfo = objSubject.GetSubjectinfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
                foreach (DataRow drow in dtblSubjectInfo.Rows)
                {
                    lblSiteVal.Text = drow["SITEIDENTIFIER"].ToString();
                    lblScreeningIDVal.Text = drow["SCREENINGID"].ToString();
                    lblSubjectIDVal.Text = drow["SUBJECTID"].ToString();
                    lblInitialsVal.Text = drow["SUBJECTINITIALS"].ToString();
                    lblScreeningDateVal.Text = drow["SCREENINGDATE"].ToString();
                    lblEnrollmentDateVal.Text = drow["ENROLLMENTDATE"].ToString();
                }

            }
            catch (Exception exLoadSubjectInfo)
            {
                throw exLoadSubjectInfo;
            }
        }

        private void Localization()
        {
            try
            {
                GlobalizationManager objGlobal = new GlobalizationManager();
                string[] arrResourceIDs = { "RES_BTN_SUBMIT", "RES_BTN_EDITCRFHEADER", "RES_LBL_SITEASSIGNMENT", "RES_LBL_SCREENINGID", "RES_LBL_SUBJECTID", 
                                             "RES_LBL_SUBJECTINITIALS", "RES_LBL_SCREENINGDATE", "RES_LBL_ENROLLMENTDATE","RES_LBL_HEADER" };
                DataTable dtblResources = objGlobal.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResourceIDs);
                cmdSubmit.Text = dtblResources.Select(" RESOURCEID='RES_BTN_SUBMIT'")[0][1].ToString();
                lblHeader.Text = dtblResources.Select(" RESOURCEID='RES_LBL_HEADER'")[0][1].ToString();
                lblSite.Text = dtblResources.Select(" RESOURCEID='RES_LBL_SITEASSIGNMENT'")[0][1].ToString();
                lblScreeningID.Text = dtblResources.Select(" RESOURCEID='RES_LBL_SCREENINGID'")[0][1].ToString();
                lblSubjectID.Text = dtblResources.Select(" RESOURCEID='RES_LBL_SUBJECTID'")[0][1].ToString();
                lblInitials.Text = dtblResources.Select(" RESOURCEID='RES_LBL_SUBJECTINITIALS'")[0][1].ToString();
                lblScreeningDate.Text = dtblResources.Select(" RESOURCEID='RES_LBL_SCREENINGDATE'")[0][1].ToString();
                lblEnrollmentDate.Text = dtblResources.Select(" RESOURCEID='RES_LBL_ENROLLMENTDATE'")[0][1].ToString();
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        private void TransformSREXML()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                string strSectionName = string.Empty;
                string strSectionLabel = string.Empty;
                string strSectionJS = string.Empty;
                string strvisitid = string.Empty;
                string strsectionid = string.Empty;
                bool blnShowSecondPass = false;
                string pstrSectionStatus = string.Empty;
                int pintCurrentSec = 0;

                Role objRole = new Role();
                string strPrivilegeIDs = "2104,2105,2108,2112,2113";
                DataTable dtblPrivileges = objRole.GetPrivilege(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["ROLEID"]), strPrivilegeIDs);

                if (ViewState["PAPERTYPE"].ToString() != "SINGLE")
                {
                    if (ViewState["PASSENTERED"].ToString() == "O" && ViewState["PASSENTEREDLOGINID"].ToString() != ViewState["LOGINID"].ToString())
                    {
                        blnShowSecondPass = true;
                    }
                }              

                SectionManagement objSecMgmt = new SectionManagement();
                objSecMgmt.GetSectionStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref pstrSectionStatus, ref pintCurrentSec);
                ViewState["SECTIONSTATUS"] = pstrSectionStatus;
                objSecMgmt.GetSectionNameAndLabelForSectionID(ViewState["TRIALNAME"].ToString(), "0", ViewState["VERSIONID"].ToString(), ref strSectionName, ref strSectionLabel);
                objSecMgmt.GetlastSubmittedHeader(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), strSectionName, ref strvisitid, ref strsectionid);
                if (ViewState["PAPERTYPE"].ToString() == "SINGLE")
                {
                    if (Request.QueryString["FROMPAGE"] != null)
                    {
                        if (Request.QueryString["FROMPAGE"] == "TRACK")
                        {
                            ViewState["SECTIONID"] = "0";
                            ViewState["HEADERSECTIONID"] = "0";
                            ViewState["VISITID"] = "99";
                        }
                        else if (Request.QueryString["FROMPAGE"] == "EDIT" && pstrSectionStatus != "Incomplete")
                        {
                            blnShowSecondPass = false;
                            ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                            ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                        }
                        else
                        {
                            blnShowSecondPass = false;
                            if (strvisitid == "")
                                ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                            else
                                ViewState["VISITID"] = strvisitid;
                            if (strsectionid == "")
                                ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                            else
                                ViewState["SECTIONID"] = strsectionid;
                        }
                    }
                    else
                    {
                        blnShowSecondPass = false;
                        if (strvisitid == "")
                            ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                        else
                            ViewState["VISITID"] = strvisitid;
                        if (strsectionid == "")
                            ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                        else
                            ViewState["SECTIONID"] = strsectionid;
                    }
                }               

                objCRFHandler.TransformSREXMLPAPER(ViewState["TRIALNAME"].ToString(), xmlHeaderCRF, ViewState["VERSIONID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), true, blnShowSecondPass, true, "N", dtblPrivileges,
                                                ViewState["SECTIONSTATUS"].ToString(), ref strSectionName, ref strSectionLabel, ref strSectionJS,"CRFHEADER");
               
                ViewState["SECTIONNAME"] = strSectionName;
                lblSectionHeader.Text = strSectionLabel;
                lblScript.Text = strSectionJS;
            }
            catch (Exception exLocalization)
            {
                throw exLocalization;
            }
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            DataTable dtFieldList = new DataTable();
            DataTable dtSREData = new DataTable();
            DataTable dtSREMissingData = new DataTable();
            string strFieldName = string.Empty;
            string strFieldValue = string.Empty;
            string strMRETableName = string.Empty;
            DataTable dtblPaperInfo = new DataTable();
            string strMissingFldName = string.Empty;
            string strSRETableNameSuffix = string.Empty;
            string strFormFlow = "0";
            bool blnSubmitFlag = false;
            try
            {
                FieldManagement objFldMgmt = new FieldManagement();
                CRFHandler objCRFHandler = new CRFHandler();

                objFldMgmt.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["HEADERSECTIONID"].ToString(),ViewState["VERSIONID"].ToString(),  ref dtFieldList, null);
                DataRow objSREDRow = dtSREData.NewRow();

                dtSREMissingData.Columns.Add("FIELDNAME");
                dtSREMissingData.Columns.Add("MISSINGVALUE");
                dtSREMissingData.Columns.Add("MISSINGREASON");

                foreach (DataRow objDRow in dtFieldList.Rows)
                {
                    dtSREData.Columns.Add(objDRow["FIELDNAME"].ToString());
                    strFieldName = objDRow["FIELDNAME"].ToString() + ViewState["HEADERSECTIONID"].ToString() + ViewState["VISITID"].ToString();
                    strMissingFldName = "MissingData_" + strFieldName;

                    if (Request.Form[strFieldName] != null)
                        if (Request.Form[strFieldName].ToString().Trim().Equals(""))
                            strFieldValue = string.Empty;
                        else
                        {
                            blnSubmitFlag = true;
                            strFieldValue = Request[strFieldName].Trim().Replace("'", "''");
                        }
                    else
                        strFieldValue = string.Empty;

                    //MissingData part
                    if (strFieldValue == "")
                    {
                        if (Request.Form["MissingData_" + strFieldName] != null)
                        {
                            if (Request.Form["MissingData_" + strFieldName].Trim() != "")
                            {
                                blnSubmitFlag = true;
                                DataRow objSREMissingDRow = dtSREMissingData.NewRow();
                                objSREMissingDRow["FIELDNAME"] = objDRow["FIELDNAME"].ToString();
                                objSREMissingDRow["MISSINGVALUE"] = Request.Form["MissingData_" + strFieldName];
                                objSREMissingDRow["MISSINGREASON"] = Request.Form["MissingReason_" + strFieldName];
                                dtSREMissingData.Rows.Add(objSREMissingDRow);
                            }
                        }
                    }

                    objSREDRow[objDRow["FIELDNAME"].ToString()] = strFieldValue;
                }

                dtSREData.Rows.Add(objSREDRow);
                if (!blnSubmitFlag)
                {
                    return;
                }

                dtblPaperInfo.Columns.Add("PAPERTYPE");
                dtblPaperInfo.Columns.Add("PREVPASSENTERED");
                dtblPaperInfo.Columns.Add("CURRENTPASSLOGINID");
                DataRow drow = dtblPaperInfo.NewRow();
                drow["PAPERTYPE"] = ViewState["PAPERTYPE"]; 
                drow["PREVPASSENTERED"] = ViewState["PASSENTERED"];
                drow["CURRENTPASSLOGINID"] = ViewState["LOGINID"];
                dtblPaperInfo.Rows.Add(drow);

                if (!ViewState["PAPERTYPE"].ToString().Equals("SINGLE"))
                {
                    if (ViewState["PASSENTERED"].ToString().Equals("O"))
                    {
                        strSRETableNameSuffix = "_PASS";
                    }
                }
                if (Request.QueryString["FROMPAGE"] != null)
                {
                    if (Request.QueryString["FROMPAGE"] == "TRACK")
                    {
                        ViewState["SECTIONID"] = "0";
                        ViewState["VISITID"] = "99";
                    }
                    else
                    {
                        ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                        ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                    }
                }
                else
                {
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                    ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                }

                objCRFHandler.SubmitCRFData(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                          ViewState["SECTIONID"].ToString(), strTableNamePrefix + ViewState["SECTIONNAME"].ToString() + strSRETableNameSuffix, string.Empty, dtSREData, dtSREMissingData, 
                          null, null, SubmitFlag.Submit,"", ViewState["VERSIONID"].ToString(), true, dtblPaperInfo, ViewState["DEVICETYPE"].ToString(), ViewState["LOGINID"].ToString(), strFormFlow,null,
                          SectionStatus.Incomplete.ToString(),"P",string.Empty);
                
            }
            catch (Exception exSubmitData)
            {
                AccLogHandler.LogPageException(ViewState["TRIALNAME"].ToString(),exSubmitData);
            }
            finally
            {
                string strURL = "CRFHeader.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VISITID=" + ViewState["VISITID"].ToString() +
                               "&SECTIONID=" + ViewState["SECTIONID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString();
                if (!blnSubmitFlag)
                {
                    strURL += "&TRANID=CT002";
                }
                else
                    strURL += "&TRANID=CT112";

                Server.Transfer(strURL);
            }
        }

        private void GetPaperInfo()
        {
            SectionManagement objSecMgmt = new SectionManagement();

            string strPassEntered = string.Empty;
            string strPassEnteredLoginID = Convert.ToString(ViewState["LOGINID"]);
            int intCurrentSec = 0;
            string strSecStatus = string.Empty;
            try
            {
                objSecMgmt.GetSectionStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                          ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref strSecStatus, ref intCurrentSec);
                ViewState["PAPERTYPE"] = objSecMgmt.GetPaperType(ViewState["TRIALNAME"].ToString());
                if (ViewState["PAPERTYPE"].ToString() == "DUALINTERACTIVE" ||
                        ViewState["PAPERTYPE"].ToString() == "DUALBLINDED")
                {
                    objSecMgmt.GetPassDetails(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                            ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref strPassEntered, ref strPassEnteredLoginID);

                    ViewState["PASSENTERED"] = strPassEntered;
                    ViewState["PASSENTEREDLOGINID"] = strPassEnteredLoginID;
                    if (strSecStatus != SectionStatus.Incomplete.ToString() && strSecStatus != SectionStatus.Deleted.ToString())
                    {
                        strReourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_CANNOTMODIFYHEADERAFTERBOTHPASSESARECOMPLETED", ref strResourceDesc);
                        //cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strReourceValue + "')");
                        cmdSubmit.Visible = false;
                    }
                    else
                    {
                        if (strPassEnteredLoginID == ViewState["LOGINID"].ToString())
                        {
                            strReourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_SAMEUSERCANNOTSUBMITSECONDTIME", ref strResourceDesc);
                            //cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strReourceValue + "')");
                            //cmdSubmit.Enabled = false;
                        }
                    }
                }
                else
                {
                    if (strSecStatus != SectionStatus.Incomplete.ToString() && strSecStatus != SectionStatus.Deleted.ToString())
                    {
                        strReourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_CANNOTMODIFYHEADERAFTERBOTHPASSESARECOMPLETED", ref strResourceDesc);
                        //cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strReourceValue + "')");
                        cmdSubmit.Visible = false;
                    }
                }

            }
            catch (Exception exFetchPaperInfo)
            {
                throw exFetchPaperInfo;
            }

        }
    }
}
