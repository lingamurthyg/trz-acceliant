/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : CRF
File Name : SectionCRF.aspx.cs
Type : User Interface 
Description : Main page of CRF level operations
Author : Prabhakaran.K 
Copyright : Trianz
Current Version : 0.00
Created on : 10-Feb-2013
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
using System.IO;
using System.Diagnostics;
using System.Xml;
using System.Web.UI.HtmlControls;
using System.Threading;

namespace Acceliant.CRF
{
    public partial class SectionCRF : System.Web.UI.Page
    {
        string strTableNamePrefix = "CRF_";
        string strMRETableNamePrefix = "MR_";
        string strSRETableNameSuffix = string.Empty;
        string strMRETableNameSuffix = string.Empty;
        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        ShowMRE enumMRE = ShowMRE.OnlyMRE;
        delegate void DelMethodWithParam(int intParam);
        GlobalizationManager objGlobalization = new GlobalizationManager();
        string strSectionJS = string.Empty;
        public int intCurrentPage = 1;
        int intRecPerPage = 10;
        public int intMREasSRE = 0;
        public bool blnPaging = false;
        public string strSectionName = string.Empty;
        public string strHTMLMRSRTableName = string.Empty;
        public string strHTMLMRTableName = string.Empty;
        public string strGlobalUpdateMessage = string.Empty;
        public string lstrFieldInfo = string.Empty;
        public string lstrFieldValues = string.Empty;
        public string strHTMLSRTableName = string.Empty;
        public string strEnrollmentDate = string.Empty;
        public string strTrialName = string.Empty;
        public string strSectionID = string.Empty;
        public string strVisitID = string.Empty;
        public string strDateVisit = string.Empty;
        public string strhinMREID = string.Empty;
        public string strMRDefSeries = string.Empty;
        public string lchrForceCompleteStatus = "N";
        public string strEsign = string.Empty;
        public bool bChangeDataWhenMonitored = false;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            //Set Theme
            if (Session["Theme"] == null)
                Session["Theme"] = "Default";
            Page.Theme = Session["Theme"].ToString();
            Response.Buffer = true;
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            string strVersionID = string.Empty;
            string strSiteID = string.Empty;
            string strLastVisitID = string.Empty;
            string strLastSectionID = string.Empty;
            string strSubjectStatus = string.Empty;
            string strSectionStatus = string.Empty;
            string pstrMonitorStatus = string.Empty;
            string strSubjectInitials = string.Empty;
            string strSubjectID = string.Empty;
            string strVisitName = string.Empty;
            string strSubjectLockStatus = string.Empty;
            string strNoOfDaysFromEnroll = string.Empty;
            string strSubjectSignStatus = string.Empty;
            string strVisitWindow = string.Empty;
            int intCurrentSec = 1;
            string strShowMREasSRE = string.Empty;
            try
            {
                lblMessage.Text = string.Empty;
                lblMessage.Visible = false;
                ViewState["ChangeDataFlag"] = string.Empty;
                ViewState["MRFixed"] = "0";
                //Initialize viewstate information
                Initialize();
                //Read ShowMREAsSRE from config file.
                SetConfigData();

                //Setting pagination
                SetPagination();

                //Getting subject information
                GetSubjectInfo(ref strVersionID, ref strSiteID, ref strSubjectStatus, ref strSubjectInitials, ref strSubjectID, ref strSubjectLockStatus, ref strSubjectSignStatus);
                ViewState["VERSIONID"] = strVersionID;
                ViewState["SITEID"] = strSiteID;
                ViewState["SUBJECTSTATUS"] = strSubjectStatus;
                ViewState["SUBJECTESIGSTATUS"] = strSubjectSignStatus;
                ViewState["SUBJECTINITIALS"] = strSubjectInitials;
                ViewState["SUBJECTID"] = strSubjectID;
                ViewState["SUBJECTLOCKSTATUS"] = strSubjectLockStatus;

                //Getting site type and Status -- Changed by jhansi on 28/7/15 bug Id 1328
                DataTable dtblSite = GetSiteType(ViewState["SITEID"].ToString());
                ViewState["SITETYPE"] = dtblSite.Rows[0]["SITETYPE"].ToString().Trim();
                ViewState["SITESTATUS"] = dtblSite.Rows[0]["STATUS"].ToString().Trim();

                //Get and set last visited sectionid and visitid
                //SetLastVisitSection();
                bool blnResult = SetLastVisitSection();
                strTrialName = Convert.ToString(ViewState["TRIALNAME"]);
                strSectionID = Convert.ToString(ViewState["SECTIONID"]);
                strVisitID = Convert.ToString(ViewState["VISITID"]);
                lblInitialsVal.Text = Convert.ToString(ViewState["SUBJECTINITIALS"]);

                //Removing the Customization Changes and Generalizing them into Acceliant Product
                //bvelu, June 16th,2016.
                Common objCommon = new Common();
                XmlDocument objXMLDoc = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref objXMLDoc);
                XmlNodeList objXmlNodeLst = objXMLDoc.SelectNodes("configuration/DataFetching/Customization");
                if (objXMLDoc.SelectSingleNode("configuration/VisitDateVisible/active") != null)
                    if (Convert.ToString(objXMLDoc.SelectSingleNode("configuration/VisitDateVisible/active").InnerText).ToUpper() == "NO")
                        pnlVisitDate.Visible = false;

                if (objXMLDoc.SelectSingleNode("configuration/crf/changedata-monitor") != null)
                    if (Convert.ToString(objXMLDoc.SelectSingleNode("configuration/crf/changedata-monitor").InnerText).ToUpper() == "YES")
                        bChangeDataWhenMonitored = true;
                if (objXmlNodeLst != null)
                {
                    foreach (XmlNode xmlCustomization in objXmlNodeLst)
                    {
                        string SourceLst = xmlCustomization["Source"].InnerText;
                        string DestLst = xmlCustomization["Dest"].InnerText;
                        string[] DestArr = DestLst.Split(',');
                        string strDestVisitID = DestArr[0].Substring(8);
                        string strDestSectionID = DestArr[1].Substring(10);
                        if (strVisitID == strDestVisitID && strSectionID == strDestSectionID)
                        {
                            string[] SourceArr = SourceLst.Split(',');
                            string strSrcVisitID = SourceArr[0].Substring(8);
                            string strSrcSectionID = SourceArr[1].Substring(10);
                            string strSrcFieldID = SourceArr[2].Substring(8);
                            string strSrcFieldName = SourceArr[3].Substring(10);
                            string strSrcVersionID = SourceArr[4].Substring(10);
                            int iMRRowID = 0;
                            if (SourceArr.Length > 5)
                                iMRRowID = Convert.ToInt32(SourceArr[5].Substring(6));
                            strDateVisit = strDateVisit + "##" + GetDataFromOtherSection(strTrialName, ViewState["CRFOBJECTID"].ToString(), strSrcVisitID, strSrcSectionID, iMRRowID, strSrcFieldName, strSrcFieldID, strSrcVersionID);
                        }
                    }
                }
                else
                    strDateVisit = "";

                //Getting paper info
                if (ViewState["SITETYPE"].ToString().Equals("P"))
                {
                    if (!CheckTrackHeader())
                    {
                        pnlHeader.Visible = false;
                        strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_TRACKHEADERNOTDEFINED", ref strResourceDesc);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strResourceValue + "')", true);
                        return;
                    }
                    if (!CheckSectionReceived())
                    {
                        pnlHeader.Visible = false;
                        strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_PAPER_SECNOTRCVD", ref strResourceDesc);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strResourceValue + "')", true);
                        return;
                    }
                    if (blnResult == true)
                    {
                        SetPaperInfo();
                    }
                }

                //Getting Formflow info
                if (ViewState["SITETYPE"].ToString().Equals("E"))
                {
                    ViewState["FORMFLOW"] = GetFormFlowInfo();
                }
                else
                {
                    ViewState["FORMFLOW"] = 0; // if paper - formflow not applicable
                }

                if (blnResult == true)
                {
                    //Getting visitname
                    if (!IsPostBack)
                    {
                        GetVisitInfoForVisitID(ref strVisitName, ref strNoOfDaysFromEnroll, ref strVisitWindow);
                        ViewState["VISITNAME"] = strVisitName;
                        ViewState["NOOFDAYSFROMENROLL"] = strNoOfDaysFromEnroll;
                        ViewState["VISITWINDOW"] = strVisitWindow;
                    }

                    //Getting Section Status
                    SetSectionStatus(ref strSectionStatus, ref intCurrentSec);
                    ViewState["SECTIONSTATUS"] = strSectionStatus;
                    ViewState["ISCURRENT"] = intCurrentSec;

                    //Getting Monitor Status
                    SectionManagement objSecMgmt = new SectionManagement();
                    objSecMgmt.GetMonitorStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref pstrMonitorStatus);
                    if (pstrMonitorStatus == "M")
                        ViewState["MonitorStatus"] = "Monitored";
                    else
                        ViewState["MonitorStatus"] = "UnMonitored";

                    //Transform SRE XML and XSL for SRE and SREMRE
                    TransformSREXML();

                    //Getting Section type
                    ViewState["SECTIONTYPE"] = GetSectionType();

                    if (Convert.ToString(ViewState["SECTIONTYPE"]) != SectionType.PUREMRE.ToString())
                    {
                        ViewState["SRFixed"] = "1";
                        strHTMLSRTableName = "SRE";
                    }

                    //Getting Visit type
                    ViewState["VISITTYPE"] = GetVisitType(ViewState["SECTIONSTATUS"].ToString());

                    //Setting esignature information in the bottom of the screen
                    SetEsigInfo();

                    //Getting privileges to show hide controls
                    DataRow[] drowcoll = GetPrivileges().Select(" SUBGROUPID IN (201,204) ");

                    if (Session["REMEMBERPAGE"] != null)
                    {
                        if (Convert.ToString(Session["REMEMBERPAGE"]).Equals("YES"))
                            ViewState["REMEMBERPAGE"] = "YES";
                    }

                    if (IsTableMRE())
                    {
                        ViewState["ISTABLEMRE"] = "YES";
                    }
                    else
                    {
                        ViewState["ISTABLEMRE"] = "NO";
                    }

                    //Transform MRE XML and XSL
                    if (ViewState["SECTIONTYPE"].ToString() != SectionType.SRE.ToString())
                    {
                        //Load MRE table
                        if (Request.QueryString["CURRENTPAGE"] != null)
                            intCurrentPage = Convert.ToInt32(Request.QueryString["CURRENTPAGE"]);
                        //Setting Current Page for MRE
                        if (!IsPostBack)
                        {
                            if (Convert.ToString(ViewState["REMEMBERPAGE"]).Equals("YES"))
                            {
                                if (Convert.ToString(ViewState["ISTABLEMRE"]).Equals("YES") && enumMRE == ShowMRE.OnlyMRE)
                                {
                                    intCurrentPage = GetCurrentPageForMRE();
                                    Session["CRFCURRENTPAGE"] = intCurrentPage;
                                }
                            }
                        }
                        LoadMRE(intCurrentPage);
                        ViewState["CURRENTPAGE"] = intCurrentPage;
                    }

                    //Setting section level lock, attachment and notes icons
                    SetImages(ViewState["SECTIONSTATUS"].ToString(), drowcoll);

                    //Set globalization Resource values 
                    Localization();


                    if (Convert.ToString(ViewState["VISITID"]) != string.Empty && Convert.ToString(ViewState["SECTIONID"]) != string.Empty)
                    {
                        Subject objSubject = new Subject();                        
                        objSubject.GetSectionForceCompleteStatus(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"]), Convert.ToInt32(ViewState["VISITID"]), Convert.ToInt32(ViewState["SECTIONID"]), ref lchrForceCompleteStatus);
                        }

                    Esignature objESign = new Esignature();
                    strEsign = objESign.GetSectionEsignStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString());

                    //Show hide controls based on privileges and section status
                    ShowHideControls(drowcoll);

                    //Set button onclick attributes
                    SetButtonAttributes();

                    //Get Aggregate fields
                    ShowAggregateFormulas();


                    //Checking transaction id to show alert
                    CheckTranID(Request.QueryString["TRANID"]);

                    GetGlobalUpdateInfoForDelete();
                }
                ViewState["HeaderSubmitStatus"] = string.Empty;
                if (Convert.ToString(ViewState["DELETEDVIEW"]) == "N")
                {
                    if (ViewState["SITETYPE"].ToString().Equals("P"))
                    {
                        FieldManagement objField = new FieldManagement();
                        int lintHeaderSubmitStatus = objField.GetHeaderStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), Convert.ToString(ViewState["PASSENTERED"]), ViewState["VERSIONID"].ToString());
                        ViewState["HeaderSubmitStatus"] = lintHeaderSubmitStatus.ToString();
                    }
                }
                //if (Convert.ToString(ViewState["SECTIONSTATUS"]) == SectionStatus.Incomplete.ToString() || Convert.ToString(ViewState["SECTIONSTATUS"]) == SectionStatus.Deleted.ToString())
                //{
                if (Convert.ToString(ViewState["VISITID"]) != string.Empty && Convert.ToString(ViewState["SECTIONID"]) != string.Empty)
                {
                    //Subject objSubject = new Subject();
                    //string lchrForceCompleteStatus = "N";
                    //objSubject.GetSectionForceCompleteStatus(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"]), Convert.ToInt32(ViewState["VISITID"]), Convert.ToInt32(ViewState["SECTIONID"]), ref lchrForceCompleteStatus);
                    //PchrDeleteForceCompleteStatus = lchrForceCompleteStatus;
                    if (lchrForceCompleteStatus == "Y")
                    {
                        bool checkSubjectVisitSectionStatus = Subject.GetSubjectVisitSectionStatus(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]));
                       
                        if (checkSubjectVisitSectionStatus)
                        {
                            cmdRevoke.Visible = true;
                            cmdQueries.Visible = false;
                            cmdChangeData.Visible = false;
                            cmdDelete.Visible = false;
                            cmdSpecificPrint.Visible = true;
                            cmdMonitor.Visible = true;
                        }
                        //Merging from Acceliant 7.0.1.5 to Acceliant 7.0.2 - bvelu, Mar 23,2017.
                        
                        if ((strEsign.Equals("RQ") || strEsign.Equals("SD")) && (Convert.ToString(ViewState["SECTIONSTATUS"]).ToUpper() != "LOCKED" && Convert.ToString(ViewState["SECTIONSTATUS"]).ToUpper() != "FREEZE"))
                        {
                            cmdSign.Visible = true;
                        }
                        lblMessage.Visible = true;
                        lblMessage.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_AUDIT_SECTIONMARKCOMPLETE", ref strResourceDesc);
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        if (Convert.ToString(ViewState["SECTIONTYPE"]) != SectionType.SRE.ToString())
                        {
                            cmdAddRowMR.Visible = false;
                            cmdAddRowSR.Visible = false;
                        }
                    }
                }
                //}
                strhinMREID = hinMREDis.ClientID;
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exPageLoad);
            }
        }

        //Removing the Customization Changes and Generalizing them into Acceliant Product
        //bvelu, June 16th,2016.
        public string GetDataFromOtherSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, int pintMRRowID, string pstrFieldName, string pstrFieldID, string pstrVersionID)
        {
            SectionManagement objSecMgmt = new SectionManagement();
            string strData = string.Empty;
            string strMissingValue = string.Empty;
            string strMissingReason = string.Empty;
            objSecMgmt.GetDataForField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pintMRRowID,
                                                    pstrFieldName, pstrFieldID, pstrVersionID, ref strData, ref strMissingValue, ref strMissingReason);
            return strData;
        }

        public string GetDateValuefromVisit(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string strSectionIDDest)
        {
            SectionManagement objSecMgmt = new SectionManagement();
            string strData = string.Empty;
            string strMissingValue = string.Empty;
            string strMissingReason = string.Empty;
            try
            {
                if (strTrialName.Equals("SARONASH") || strTrialName.Equals("SARONASHVAL"))
                    objSecMgmt.GetDataForField(pstrTrialName, pstrCRFObjectID, "0", "1", 0,
                                                "VISITDT", "201", "1", ref strData, ref strMissingValue, ref strMissingReason);
                else if (strTrialName.Equals("CLOZAPINEVAL") || strTrialName.Equals("CLOZAPINE"))
                    objSecMgmt.GetDataForField(pstrTrialName, pstrCRFObjectID, "0", "1", 0,
                                                    "VISDAT", "201", "1", ref strData, ref strMissingValue, ref strMissingReason);
                else if (strTrialName.Equals("FELBAMATEVAL") || strTrialName.Equals("FELBAMATE_CRL111625"))
                {
                    //Fetching Data from Informed Consent signature Date in informed Consent
                    objSecMgmt.GetDataForField(pstrTrialName, pstrCRFObjectID, strVisitID, "2", 0,
                                                    "XICVDAT", "201", "1", ref strData, ref strMissingValue, ref strMissingReason);
                }
                else if (strTrialName.Equals("ZYAN1VAL") || strTrialName.Equals("ZYAN1"))
                {
                    if (strSectionIDDest.Equals("3") && strVisitID.Equals("0"))  // For Demographics only
                    {
                        //For Demographics DOB, Fetching Data from Informed Consent signature Date in informed Consent
                        objSecMgmt.GetDataForField(pstrTrialName, pstrCRFObjectID, strVisitID, "2", 0,
                                                    "XICVDAT", "201", "2", ref strData, ref strMissingValue, ref strMissingReason);
                    }
                    else if ((strSectionIDDest.Equals("23") || strSectionIDDest.Equals("25")) && strVisitID != "")  //For Efficacy Parameters and Blood Sampling for PK
                    {
                        //For ScheduledTime in Blood Sampling Record, Efficacy Parameters, Fetching Data from "Time of study drug administration" (EXTIME) in Study Drug Administration
                        objSecMgmt.GetDataForField(pstrTrialName, pstrCRFObjectID, strVisitID, "22", 0,
                                                    "EXTIME", "202", "2", ref strData, ref strMissingValue, ref strMissingReason);
                    }
                }
                return strData;
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        private void GetGlobalUpdateInfoForDelete()
        {
            string lstrHasGlobalUpdate = string.Empty;
            string lstrReturnStatus = string.Empty;
            try
            {
                CoreLibrary.GlobalUpdate objGlobalUpdate = new CoreLibrary.GlobalUpdate();
                lstrReturnStatus = objGlobalUpdate.CheckGlobalUpdate(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), "0", "2", ref lstrHasGlobalUpdate);
                if (lstrHasGlobalUpdate.ToUpper() == "TRUE")
                {
                    strGlobalUpdateMessage = Convert.ToString(ViewState["RES_MSG_CANNOTDELETESECTIONPARTOFGLOBALUPDATE"]);
                }
                else
                {
                    strGlobalUpdateMessage = string.Empty;
                }
            }
            catch (Exception ExGetGlobalUpdateInfoForDelete)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExGetGlobalUpdateInfoForDelete);
            }
        }

        private void SetConfigData()
        {
            try
            {
                Common objCommon = new Common();
                //Set default values
                enumMRE = ShowMRE.OnlyMRE;
                blnPaging = false;
                intRecPerPage = 10;

                XmlDocument objXMLDoc = new XmlDocument();
                objCommon.GetDataFromConfig(ViewState["TRIALNAME"].ToString(), ref objXMLDoc);
                XmlNode objXmlNode = objXMLDoc.SelectSingleNode("configuration/crf");
                if (objXmlNode != null)
                {
                    foreach (XmlNode objTempNode in objXmlNode.ChildNodes)
                    {
                        switch (objTempNode.Name.ToUpper())
                        {
                            case "SHOWMREASSRE":
                                if (objTempNode.InnerText.Trim().ToUpper() == "YES")
                                {
                                    enumMRE = ShowMRE.MREasSRE;
                                }
                                break;
                            case "PAGINATION":
                                if (objTempNode.InnerText.Trim().ToUpper() == "YES")
                                {
                                    blnPaging = true;
                                }
                                break;
                            case "NOOFROWSPERPAGE":
                                object objNoOfRows = objTempNode.InnerText.Trim();
                                if (!objNoOfRows.ToString().Equals(string.Empty))
                                {
                                    intRecPerPage = Convert.ToInt32(objNoOfRows);
                                }
                                break;
                            case "INSERTDATACASE":
                                Session["INSERTDATACASE"] = objTempNode.InnerText.Trim();
                                break;
                            case "REMEMBERPAGE":
                                Session["REMEMBERPAGE"] = objTempNode.InnerText.Trim().ToUpper();
                                break;
                        }
                    }
                }

                if (enumMRE == ShowMRE.MREasSRE)
                {
                    intMREasSRE = 1;
                }
            }
            catch (Exception exGetDataFromConfigFile)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exGetDataFromConfigFile);
            }
        }

        private void SetButtonAttributes()
        {
            string strMRHTMLTableName = string.Empty;
            string strEditRowID = string.Empty;
            string strDelMessage = string.Empty;
            string strSavePrefMessage = string.Empty;
            int intMREPresent = 0;
            int intMRFixed = 0;

            try
            {
                Query objQuery = new Query();
                FieldManagement objFldMgmt = new FieldManagement();

                //Frame MRE html table name
                if (ViewState["MRTABLENAME"] != null)
                {
                    strHTMLMRTableName = ViewState["MRTABLENAME"].ToString().Replace("CRF_", "");
                    if (enumMRE == ShowMRE.MREasSRE)
                        strHTMLMRSRTableName = ViewState["MRTABLENAME"].ToString().Replace("CRF_", "") + "SR";
                    intMREPresent = 1;
                }

                //Getting editrowid
                if (ViewState["EDITROWID"] != null)
                {
                    strEditRowID = ViewState["EDITROWID"].ToString().Split('|')[0];
                }

                //if Defined series
                if (ViewState["MRETYPE"] != null)
                {
                    if (ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString())
                    {
                        strMRDefSeries = "1";
                        intMRFixed = 1;
                    }
                }
                ViewState["MRFixed"] = Convert.ToString(intMRFixed);
                //Get messages from resource file
                strDelMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_MRDLTEROW_SELROW", ref strResourceDesc);
                strSavePrefMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_SAVE_USR_PREF_SUCCESS", ref strResourceDesc);
                //Default button attributes
                cmdSave.Attributes.Add("onclick", "return SubmitData('" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "', " + intMREPresent + ",'" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "','" + ViewState["SITETYPE"].ToString() + "','" + strEditRowID + "'," + intMRFixed + ")");
                cmdSubmit.Attributes.Add("onclick", "return SubmitData('" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "', " + intMREPresent + ",'" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "','" + ViewState["SITETYPE"].ToString() + "','" + strEditRowID + "'," + intMRFixed + ")");
                cmdChangeData.Attributes.Add("onclick", "return OpenChangeReasonPage('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + cmdChangeData.ClientID + "','" + strEditRowID + "','" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "'," + intMRFixed + ",'" + ViewState["SITETYPE"].ToString() + "')");
                cmdPrint.Attributes.Add("onclick", "return OpenPrintPage('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SUBJECTINITIALS"].ToString() + "','" + ViewState["SITETYPE"].ToString() + "')");
                cmdSpecificPrint.Attributes.Add("onclick", "return OpenSpecificPrintPage('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "','" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SUBJECTINITIALS"].ToString() + "','" + ViewState["SITETYPE"].ToString() + "')");
                cmdSREView.Attributes.Add("onclick", "return ShowHideMRE('" + pnlMRESRE.ClientID + "','" + pnlMRE.ClientID + "','" + ViewState["VISITID"].ToString() + "','" + hinhTableview.ClientID + "')");
                cmdAddRowSR.Attributes.Add("onclick", "return AddRowMRSR('" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "')");
                //Get messages from resource file
                strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_INVALIDSEARCHCRITERIA", ref strResourceDesc);
                cmdSearchMR.Attributes.Add("onclick", "return SearchData('" + strHTMLMRTableName + "','" + strResourceValue + "')");
                cmdTableView.Attributes.Add("onclick", "return ConfirmHideMRE('" + pnlMRE.ClientID + "','" + pnlMRESRE.ClientID + "','" + ViewState["VISITID"].ToString() + "','" + hinhTableview.ClientID + "')");
                cmdResetSR.Attributes.Add("onclick", "return ResetTableValues('" + strHTMLMRSRTableName + "')");
                cmdAddRowMR.Attributes.Add("onclick", "return AddRowMR('" + strHTMLMRTableName + "')");
                cmdDeleteRow.Attributes.Add("onclick", "return DeleteRow('" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "', '" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + cmdDeleteRow.ClientID + "', 0,'" + strDelMessage + "')");
                cmdSavePref.Attributes.Add("onclick", "return SavePreferences('" + strSavePrefMessage + "')");
                txtVisitDate.Attributes.Add("onblur", "return CheckFutureDate(this,'E')");
                //if deleted view 
                if (ViewState["DELETEDVIEW"].ToString() == "Y")
                {
                    cmdDelete.Attributes.Add("onclick", "return OpenDeletePage('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "','" + ViewState["SECTIONNAME"].ToString() + "','" + ViewState["SITEID"].ToString() + "','Undelete','" + ViewState["SITETYPE"].ToString() + "')");
                }
                else
                {
                    cmdDelete.Attributes.Add("onclick", "return OpenDeletePage('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "','" + ViewState["SECTIONNAME"].ToString() + "','" + ViewState["SITEID"].ToString() + "','Delete','" + ViewState["SITETYPE"].ToString() + "')");
                }

                //Esign
                if (ViewState["ESIGSTATUS"] != null)
                {
                    string strESigStatus = string.Empty;
                    if (ViewState["ESIGSTATUS"].ToString() == "SD")
                    {
                        strESigStatus = "Revoke";
                        cmdSign.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_BTN_REVOKESIGNATURE", ref strResourceDesc);
                    }
                    else
                        strESigStatus = "Sign";

                    cmdSign.Attributes.Add("onclick", "return OpenEsignPage('" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + ViewState["VERSIONID"].ToString() + "'," +
                                            "'" + ViewState["SUBJECTID"].ToString() + "','" + ViewState["SECTIONNAME"].ToString() + "','SECTION','" + strESigStatus + "')");
                }

                //if site type "P" and the same user is enter the same pass
                if (ViewState["SITETYPE"].ToString().Equals("P"))
                {
                    if (ViewState["PAPERTYPE"].ToString().ToUpper() != "SINGLE" && ViewState["PASSENTEREDLOGINID"].ToString() == ViewState["LOGINID"].ToString())
                    {
                        strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_SAMEUSERCANNOTSUBMITSECONDTIME", ref strResourceDesc);
                        cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    }
                }

                if (strEditRowID != string.Empty)
                {
                    //cmdTableView.Attributes.Add("onclick", "return true;");
                    cmdTableView.Attributes.Add("onclick", "return ConfirmHideMRE('" + pnlMRE.ClientID + "','" + pnlMRESRE.ClientID + "','" + ViewState["VISITID"].ToString() + "','" + hinhTableview.ClientID + "')");
                }
                //if the user tries to submit the section which is not reached the form flow yet
                if (ViewState["FORMFLOW"].ToString() == "1" && Convert.ToInt32(ViewState["ISCURRENT"]) == 1 &&
                       (ViewState["VISITTYPE"].ToString() == VisitType.Screening.ToString() || ViewState["VISITTYPE"].ToString() == VisitType.Scheduled.ToString()))
                {
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_UNABLETOSAVEASSECTIONNOTREACHEDASPERFORMFLOW", ref strResourceDesc);
                    cmdSave.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    cmdAddRowMR.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    cmdAddRowSR.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    cmdDeleteRow.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                }

                if ((ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Submitted.ToString() ||
                    ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Submitted.ToString()) &&
                    ViewState["VISITTYPE"].ToString() != VisitType.Ongoing.ToString())
                {
                    strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_MRDLTEROW_SELROW", ref strResourceDesc);
                    cmdAddRowMR.Attributes.Add("onclick", "return true;");
                }

                if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString() ||
                    ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Deleted.ToString())
                {
                    if (objFldMgmt.IsFieldLockedInSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString()))
                    {
                        strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_FIELDSLOCKEDPLZUNLOCK", ref strResourceDesc);
                        cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                        cmdChangeData.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    }
                    else if (objFldMgmt.IsFieldFreezeInSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString()))
                    {
                        strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_FIELDSFREEZEPLZUNLOCK", ref strResourceDesc);
                        cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                        cmdChangeData.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    }
                    cmdDeleteRow.Attributes.Add("onclick", "return DeleteRow('" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + cmdDeleteRow.ClientID + "',1,'" + strDelMessage + "')");
                }

                strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_EXISTINGQUERIESCLOSEEXISTINGQURIES", ref strResourceDesc);
                if (Convert.ToString(ViewState["VISITTYPE"]) != VisitType.Ongoing.ToString())
                {
                    if (Convert.ToBoolean(ViewState["QRYEXIST"]))
                    {
                        cmdSubmit.Attributes.Add("onclick", "return QueryConfirmationSubmitAlert('" + strResourceValue + "', '" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "', " + intMREPresent + ",'" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "','" + ViewState["SITETYPE"].ToString() + "','" + strEditRowID + "'," + intMRFixed + ")");
                        cmdChangeData.Attributes.Add("onclick", "return QueryConfirmationChangeAlert('" + strResourceValue + "', '" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + cmdChangeData.ClientID + "','" + strEditRowID + "','" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "'," + intMRFixed + ",'" + ViewState["SITETYPE"].ToString() + "')");
                    }
                    if (strEditRowID != string.Empty)
                    {
                        bool blnRowQueryExist = objQuery.IsOpenQueryExistForRow(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                        ViewState["SECTIONID"].ToString(), strEditRowID, ViewState["SITETYPE"].ToString());
                        if (blnRowQueryExist)
                        {
                            cmdSubmit.Attributes.Add("onclick", "return QueryConfirmationSubmitAlert('" + strResourceValue + "', '" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "', " + intMREPresent + ",'" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "','" + ViewState["SITETYPE"].ToString() + "','" + strEditRowID + "'," + intMRFixed + ")");
                            cmdChangeData.Attributes.Add("onclick", "return QueryConfirmationChangeAlert('" + strResourceValue + "', '" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + cmdChangeData.ClientID + "','" + strEditRowID + "','" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "'," + intMRFixed + ",'" + ViewState["SITETYPE"].ToString() + "')");
                        }
                    }
                }
                if (ViewState["MRTABLENAME"] != null)
                {
                    if ((strEditRowID == string.Empty || hinhTableview.Value == " 1") && enumMRE == ShowMRE.MREasSRE)
                    {
                        if (ViewState["SECTIONTYPE"].ToString() == "PUREMRE")
                        {
                            strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_CHANGEDATACANNOTDONEINTABLEVIEW", ref strResourceDesc);
                            cmdChangeData.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                        }
                    }
                }
                string strLockStatus = ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Locked.ToString() ? "L" : "U";
                string strVisitLockStatus = ViewState["VISITSTATUS"].ToString() == SectionStatus.Locked.ToString() ? "L" : "U";
                string strSubjectLockStatus = ViewState["SUBJECTLOCKSTATUS"].ToString() == SectionStatus.Locked.ToString() ? "L" : "U";
                string strSectionFreezeStatus = ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Freeze.ToString() ? "Z" : "X";
                string strVisitFreezeStatus = ViewState["VISITSTATUS"].ToString() == SectionStatus.Freeze.ToString() ? "Z" : "X";
                string strSubjectFreezekStatus = ViewState["SUBJECTLOCKSTATUS"].ToString() == SectionStatus.Freeze.ToString() ? "Z" : "X";

                string strURL = @"../NotesAttachments/Notes.aspx?FROMPAGE=Section&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                               "&VISITID=" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                               "&SECTIONLOCKSTATUS=" + strLockStatus + "&SECTIONFREEZESTATUS=" + strSectionFreezeStatus;

                imbNotes.Attributes.Add("onclick", "return OpenNotesPage('" + strURL + "')");

                strURL = @"../NotesAttachments/Attachments.aspx?FROMPAGE=Section&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                               "&VISITID=" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                               "&SECTIONLOCKSTATUS=" + strLockStatus + "&SECTIONFREEZESTATUS=" + strSectionFreezeStatus;

                imbAttachments.Attributes.Add("onclick", "return OpenAttachPage('" + strURL + "')");

                strURL = @"../FreezeUnFreeze/FreezeUnFreeze.aspx?FROMPAGE=Section&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                               "&VISITID=" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                               "&FORMFREEZESTATUS=" + strSubjectFreezekStatus + "&VISITFREEZESTATUS=" + strVisitFreezeStatus + "&SECTIONFREEZESTATUS=" + strSectionFreezeStatus;

                imbFreeze.Attributes.Add("onclick", "return OpenFreezePage('" + strURL + "')");

                strURL = @"../LockUnlock/LockUnlock.aspx?FROMPAGE=Section&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                               "&VISITID=" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                               "&FORMLOCKSTATUS=" + strSubjectLockStatus + "&VISITLOCKSTATUS=" + strVisitLockStatus + "&SECTIONLOCKSTATUS=" + strLockStatus;

                imbLock.Attributes.Add("onclick", "return OpenLockPage('" + strURL + "')");

                strURL = @"MonitorUnMonitor.aspx?FROMPAGE=Section&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                              "&VISITID=" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                              "&SECTIONLOCKSTATUS=" + strLockStatus;

                cmdMonitor.Attributes.Add("onclick", "return OpenMonitorPage('" + strURL + "')");

                strURL = @"VisitSecAuditTrail.aspx?FROMPAGE=Section&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                              "&VISITID=" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                              "&SECTIONLOCKSTATUS=" + strLockStatus;

                imbAuditTrail.Attributes.Add("onclick", "return OpenSectionAuditTrialPage('" + strURL + "')");

                #region DSM Changes
                if (cmdDrugAllocate.Visible)
                {
                    strURL = @"../DSM/DSMDrugAllocationPopup.aspx?FROMPAGE=Section&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                        "&VISITID=" + ViewState["VISITID"].ToString() + "&SITEID=" + ViewState["SITEID"].ToString();
                    cmdDrugAllocate.Attributes.Add("onclick", "return OpenDrugAllocationPage('" + strURL + "')");
                }
                #endregion

            }
            catch (Exception ExSetButtonAttributes)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExSetButtonAttributes);
            }
        }

        private bool SetLastVisitSection()
        {
            string strLastVisitID = string.Empty;
            string strLastSectionID = string.Empty;
            string strVisitStatus = string.Empty;
            bool blnFlag = true;
            try
            {
                VisitManagement objVisits = new VisitManagement();
                if (ViewState["DELETEDVIEW"].ToString() == "Y")
                {
                    if (ViewState["VISITID"] == null && ViewState["SECTIONID"] == null)
                    {
                        DataTable objDTVisits = objVisits.GetVisitSectionList(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                                                ViewState["SITETYPE"].ToString(), ViewState["DELETEDVIEW"].ToString(), Convert.ToInt16(Session["RoleID"]));
                        if (objDTVisits.Rows.Count > 0)
                        {
                            ViewState["VISITID"] = objDTVisits.Rows[0]["VISITID"].ToString();
                            ViewState["SECTIONID"] = objDTVisits.Rows[0]["SECTIONID"].ToString();
                            // ViewState["SECTIONNAME"] = objDTVisits.Rows[0]["SECTIONNAME"].ToString();
                        }
                        else
                        {
                            blnFlag = false;
                        }
                    }
                }
                else
                {
                    if (Request.QueryString["NavFlag"] != null)
                        UpdateLastVisitAndSection();
                    else
                    {
                        if (ViewState["VISITID"] == null && ViewState["SECTIONID"] == null)
                        {
                            GetLastVisitAndSection(ref strLastVisitID, ref strLastSectionID);
                            ViewState["VISITID"] = strLastVisitID;
                            ViewState["SECTIONID"] = strLastSectionID;
                        }
                    }
                }

                if (blnFlag == true)
                {
                    objVisits.GetVisitStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ref strVisitStatus);
                    ViewState["VISITSTATUS"] = strVisitStatus;
                }
            }
            catch (Exception ExSetLastVisitSection)
            {
                blnFlag = false;
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExSetLastVisitSection);
            }
            return blnFlag;
        }

        private void SetPagination()
        {
            DelMethodWithParam delParam = new DelMethodWithParam(LoadMRE);
            this.ctlCustomPaging.PageMethodWithParamRef = delParam;
            ctlCustomPaging.intRecPerPage = intRecPerPage;
            ViewState["OldCurrPage"] = Convert.ToInt32(ViewState["intCurrentPage"]);
            ViewState["intCurrentPage"] = intCurrentPage;
        }

        private void SetCurrentPage(int pIntCurrentPage)
        {
            intCurrentPage = pIntCurrentPage;
            ViewState["intCurrentPage"] = intCurrentPage;
            ctlCustomPaging.intCurrentPage = pIntCurrentPage;
            if (Session["REMEMBERPAGE"] != null)
            {
                if (Convert.ToString(Session["REMEMBERPAGE"]).Equals("YES") && IsTableMRE() && enumMRE == ShowMRE.OnlyMRE)
                    Session["CRFCURRPAGE_PB"] = intCurrentPage;
            }
        }

        private void LoadMRE(int pIntCurrentPage)
        {
            string strEditRowID = string.Empty;
            string strMRType = string.Empty;
            string strNoOfRows = string.Empty;
            string strMRTableName = string.Empty;

            try
            {
                if (ViewState["EDITROWID"] != null)
                {
                    strEditRowID = ViewState["EDITROWID"].ToString();
                }

                //Getting MR type and fixed rows
                GetMRTypeAndFixedRows(ref strMRType, ref strNoOfRows);
                ViewState["MRETYPE"] = strMRType;
                ViewState["NOOFROWS"] = strNoOfRows;

                //Set Current Page
                SetCurrentPage(pIntCurrentPage);


                //Setting MREasSRE for PUREMRE sections
                //if (ViewState["SECTIONTYPE"].ToString() == SectionType.PUREMRE.ToString())
                //    enumMRE = ShowMRE.MREasSRE;

                //If deleted view then show it in MRE format. 
                if (ViewState["DELETEDVIEW"].ToString() == "Y")
                {
                    enumMRE = ShowMRE.OnlyMRE;
                }

                //Removing pagination if mre type is defined series
                if (ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString())
                {
                    intRecPerPage = 1000;
                    SetPagination();
                }

                //Setting blank with defined in MRE format
                if (Convert.ToInt32(ViewState["NOOFROWS"]) > 1 && ViewState["MRETYPE"].ToString() != MREType.DefinedSeries.ToString())
                    enumMRE = ShowMRE.OnlyMRE;

                //Transform MRE xml
                TransformMREXML("MR", xmlMRECRF, enumMRE, strEditRowID, pIntCurrentPage, ref strMRTableName);
                ViewState["MRTABLENAME"] = strMRTableName;
                pnlMRE.Visible = true;
                lnkDeletedRows.NavigateUrl = "CRFDeletedRows.aspx?TRANID=CT101&VisitID=" + Convert.ToString(ViewState["VISITID"]) + "&SectionID=" + Convert.ToString(ViewState["SECTIONID"]) + "&VersionID=" + ViewState["VERSIONID"].ToString() + "&MRNAME=" + strMRTableName;


                //If Show MRE as SRE then Transform MRE as SRE XSL
                if (enumMRE == ShowMRE.MREasSRE)
                {
                    TransformMREXML("MRSR", xmlMRESRECRF, enumMRE, strEditRowID, pIntCurrentPage, ref strMRTableName);
                    pnlMRESRE.Visible = true;

                    //Hiding MRE Table
                    if ((ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Submitted.ToString() &&
                        ViewState["SECTIONSTATUS"].ToString() != SectionStatus.SignatureRequired.ToString()) ||
                        ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString() ||
                        ViewState["EDITROWID"] != null)
                    {
                        if (Convert.ToInt32(ViewState["OldCurrPage"]) != pIntCurrentPage && ViewState["EDITROWID"] == null)
                        {
                            if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString() && Convert.ToInt32(ViewState["OldCurrPage"]) != 0 && pIntCurrentPage != 1)
                            {
                                pnlMRESRE.Style.Add("display", "none");
                                pnlMRE.Style.Add("display", "block");
                            }
                            else
                            {
                                pnlMRESRE.Style.Add("display", "block");
                                pnlMRE.Style.Add("display", "none");
                            }
                        }
                        else
                        {
                            pnlMRE.Style.Add("display", "block");
                            pnlMRESRE.Style.Add("display", "none");
                        }


                        if (ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString() || ViewState["EDITROWID"] != null)
                        {
                            pnlMRESRE.Style.Add("display", "block");
                            pnlMRE.Style.Add("display", "none");
                        }
                        int IsDataSubmitted = 0;
                        if (Request.QueryString["IsSubmitted"] != null)
                        {
                            IsDataSubmitted = int.Parse(Request.QueryString["IsSubmitted"]);
                        }

                        if (ViewState["EDITROWID"] == null)
                        {
                            if ((ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString() && ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString() && ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Submitted.ToString())
                                 || (ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString() && ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString() && ViewState["SECTIONSTATUS"].ToString() == SectionStatus.SignatureRequired.ToString())
                                 || (ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString() && ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString() && IsDataSubmitted > 0))
                            {
                                pnlMRE.Style.Add("display", "block");
                                pnlMRESRE.Style.Add("display", "none");
                            }
                        }

                        if ((ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Signed.ToString() || ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Locked.ToString() || ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Freeze.ToString() || ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Monitored.ToString()) && ViewState["EDITROWID"] == null)
                        {
                            pnlMRE.Style.Add("display", "block");
                            pnlMRESRE.Style.Add("display", "none");
                        }
                    }
                    else
                    {
                        pnlMRESRE.Style.Add("display", "none");
                    }
                }
                CRFHandler objCRF = new CRFHandler();
                objCRF.GetDefaultMRValue(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONNAME"].ToString(), ViewState["VERSIONID"].ToString(), ref lstrFieldInfo, ref lstrFieldValues);
                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "GetDefaultTableValues('" + lstrFieldInfo + "','" + lstrFieldValues + "')", true);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), Guid.NewGuid().ToString(), "GetDefaultTableValues('" + lstrFieldInfo + "','" + lstrFieldValues + "');", true);
            }
            catch (Exception exLoadMRE)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exLoadMRE);
            }
        }

        private void CheckTranID(object pobjTranID)
        {
            string strMessage = string.Empty;
            if (pobjTranID != null)
            {
                switch (pobjTranID.ToString())
                {
                    case "CT001":
                        strMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_UNABLETOSUBMITEMPTYSECTION", ref strResourceDesc);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strMessage + "')", true);
                        break;
                    case "CT002":
                        strMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_SEARCHCRITERIANOTFOUND", ref strResourceDesc);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strMessage + "')", true);
                        break;
                    case "CT003":
                        strMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_VISITWINDOWNOTOPENED", ref strResourceDesc);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strMessage + "')", true);
                        break;
                    case "CT103":
                        string strOpenURL = "ShowPopup(750,500,'DeleteRow.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                                            "&VISITID=" + ViewState["VISITID"].ToString() +
                                            "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                                            "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "');";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", strOpenURL, true);
                        break;
                    case "CT004":
                        strMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_QURTOCOMMIT", ref strResourceDesc);
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strMessage + Convert.ToString(Session["CRFQRYIDSFORALRT"]) + "')", true);
                        Session.Remove("CRFQRYIDSFORALRT");
                        break;
                }
            }
        }

        private void SetEsigInfo()
        {
            SectionManagement objSecMgmt = new SectionManagement();
            Esignature objEsign = new Esignature();
            DataTable dtblEsigInfo = new DataTable();
            string strEsigStatus = string.Empty;
            bool blnValidate = true;
            string strSectionStatus = string.Empty;
            int intCurrentSec = -1;
            try
            {
                objSecMgmt.GetEsignInfoForSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                            ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), Convert.ToString(Session["TimeDiffGMT"]), ref dtblEsigInfo);
                if (dtblEsigInfo.Rows.Count > 0)
                {
                    pnlSign.Visible = true;
                    string[] arrResources = { "RES_LBL_ESIGNATURE", "RES_LBL_LASTSIGNEDBY", "RES_LBL_LASTSIGNEDAT", "RES_LBL_SECTIONTAMPERED" };
                    DataTable dtblResources = objGlobalization.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), arrResources);
                    lblEsigHeader.Text = dtblResources.Select(" RESOURCEID = 'RES_LBL_ESIGNATURE'")[0][1].ToString();
                    lblSignedBy.Text = dtblResources.Select(" RESOURCEID = 'RES_LBL_LASTSIGNEDBY'")[0][1].ToString();
                    lblSignedTimeStamp.Text = dtblResources.Select(" RESOURCEID = 'RES_LBL_LASTSIGNEDAT'")[0][1].ToString();
                    lblEsigText.Text = dtblEsigInfo.Rows[0]["CONTEXT"].ToString();
                    lblSignedByVal.Text = dtblEsigInfo.Rows[0]["SIGNERNAME"].ToString();
                    lblSignedTimeStampVal.Text = dtblEsigInfo.Rows[0]["TIMESTAMP"].ToString();
                    if (lblSignedTimeStampVal.Text.Trim() != string.Empty)
                        lblSignedTimeStampVal.Text = lblSignedTimeStampVal.Text + " (" + Convert.ToString(Session["USERTIMEZONE"]) + ")";
                    strEsigStatus = objEsign.GetSectionEsignStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                           ViewState["SECTIONID"].ToString());
                    //bvelu - Dec 20,2019, Tampering should be restricted to Data Submitted sections.
                    //DBHelper objDBHelper = new DBHelper(ViewState["TRIALNAME"].ToString(), SchemaName.TRIAL);
                    //string strSQL = string.Empty;
                    //strSQL = "SELECT STATUS FROM CRFVISITSECTIONS WHERE CRFOBJECTID='" + ViewState["CRFOBJECTID"].ToString() + "' AND VISITID='" + ViewState["VISITID"].ToString() + "' AND SECTIONID ='" + ViewState["SECTIONID"].ToString() + "'";
                    //string lstrSectionStatus = objDBHelper.ExecuteScalar(strSQL).ToString();

                    //if (ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Signed.ToString() && (lstrSectionStatus == "I" || lstrSectionStatus == "C"))
                    //{
                    //    blnValidate = objEsign.ValidateSign(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                    //                        ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                    //                        ViewState["SECTIONID"].ToString(), ViewState["SECTIONNAME"].ToString(), ViewState["VERSIONID"].ToString());

                    //    strEsigStatus = objEsign.GetSectionEsignStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                    //                        ViewState["SECTIONID"].ToString());
                    //}
                    if (strEsigStatus.Equals("IV")) // Tampered
                    {
                        lblEsigText.Text += " -- " + dtblResources.Select(" RESOURCEID = 'RES_LBL_SECTIONTAMPERED'")[0][1].ToString();
                        objSecMgmt.GetSectionStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref strSectionStatus, ref intCurrentSec);
                        lblStatusVal.Text = strSectionStatus;
                    }
                    ViewState["ESIGSTATUS"] = strEsigStatus;
                }
            }
            catch (Exception exGetEsigInfo)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exGetEsigInfo);
            }
        }

        private void SetPaperInfo()
        {
            SectionManagement objSecMgmt = new SectionManagement();
            string strPassEntered = string.Empty;
            string strPassEnteredLoginID = Convert.ToString(ViewState["LOGINID"]);
            try
            {
                ViewState["PAPERTYPE"] = objSecMgmt.GetPaperType(ViewState["TRIALNAME"].ToString());
                if (ViewState["PAPERTYPE"].ToString() == "DUALINTERACTIVE" ||
                        ViewState["PAPERTYPE"].ToString() == "DUALBLINDED")
                {
                    objSecMgmt.GetPassDetails(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                            ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref strPassEntered, ref strPassEnteredLoginID);
                    ViewState["PASSENTERED"] = strPassEntered;
                    ViewState["PASSENTEREDLOGINID"] = strPassEnteredLoginID;
                }

            }
            catch (Exception exFetchPaperInfo)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exFetchPaperInfo);
            }

        }

        private DataTable GetPrivileges()
        {
            try
            {
                Role objRole = new Role();
                return objRole.GetGroupPrivilege(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["ROLEID"]), 2);
            }
            catch (Exception exGetFormFlowInfo)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exGetFormFlowInfo);
                return null;
            }
        }
        private string GetViewDrugAllocatePermission()
        {
            string strViewDrugAllocate = "0";
            try
            {
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, Convert.ToString(Session["ClientID"]), "60107"))
                {
                    if (ldtblRole != null && ldtblRole.Rows.Count > 0)
                    {
                        strViewDrugAllocate = ldtblRole.Rows[0]["PERMISSION"].ToString();

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return strViewDrugAllocate;
        }
        private string GetRandomizePermission()
        {
            string strRandomize = "0";
            try
            {
                int lintRoleId = 0;
                if (Convert.ToString(Session["RoleID"]) != string.Empty)
                    lintRoleId = Convert.ToInt32(Session["RoleID"]);
                using (DataTable ldtblRole = Role.GetGlobalPrivilege(lintRoleId, Convert.ToString(Session["ClientID"]), "60109"))
                {
                    if (ldtblRole != null && ldtblRole.Rows.Count > 0)
                    {
                        strRandomize = ldtblRole.Rows[0]["PERMISSION"].ToString();

                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
            return strRandomize;
        }
        private int GetFormFlowInfo()
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                return objVisitMgmt.GetFormFlowInfo(ViewState["TRIALNAME"].ToString(), ViewState["VERSIONID"].ToString());
            }
            catch (Exception exGetFormFlowInfo)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exGetFormFlowInfo);
                return 0;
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

        private void SetImages(string pstrSectionStatus, DataRow[] pdrowcoll)
        {
            try
            {
                //set images
                imbAttachments.ImageUrl = "~/images/secnoattach.png";
                imbNotes.ImageUrl = "~/images/secnonotes.png";
                imbLock.ImageUrl = "~/images/secunlock.png";
                imbFreeze.ImageUrl = "~/images/secunfreeze.png";
                imbAuditTrail.ImageUrl = "~/Images/Audit.png";
                SectionManagement objSecMgmt = new SectionManagement();
                string strLockStatus = string.Empty;
                string strFreezeStatus = string.Empty;
                int intNotesCount = 0;
                int intAttachCount = 0;

                objSecMgmt.GetLockStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref strLockStatus);
                objSecMgmt.GetFreezeStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref strFreezeStatus);

                objSecMgmt.GetNotesAttachementInfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref intNotesCount, ref intAttachCount);

                if (strFreezeStatus == "FREEZE")
                    imbFreeze.ImageUrl = "~/images/secfreeze.png";

                if (strLockStatus == "LOCKED")
                    imbLock.ImageUrl = "~/images/seclock.png";

                if (intNotesCount > 0)
                    imbNotes.ImageUrl = "~/images/secnotes.png";

                if (intAttachCount > 0)
                    imbAttachments.ImageUrl = "~/images/secattach.png";

            }
            catch (Exception exSetImages)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exSetImages);
            }
        }

        private void ShowHideControls(DataRow[] pdrowcoll)
        {
            try
            {
                string strPrivilegeID = string.Empty;
                string strMRHTMLTableName = string.Empty;
                int intPermission = 0;
                bool blnAdjPresent = false;
                bool blnAllSectionSubmitted = false;
                bool blnShowFields = false;
                string strSiteType = ViewState["SITETYPE"].ToString();
                string strSecStatus = ViewState["SECTIONSTATUS"].ToString();
                string strSubEsigStatus = ViewState["SUBJECTESIGSTATUS"].ToString();
                int intNotesCount = 0;
                int intAttachCount = 0;
                Query objQuery = new Query();
                SectionManagement objSecMgmt = new SectionManagement();
                objSecMgmt.GetNotesAttachementInfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref intNotesCount, ref intAttachCount);


                if (ViewState["SUBJECTSTATUS"].ToString() == "T")
                    strSecStatus = "TERMINATED";
                if (ViewState["VISITSTATUS"].ToString() == VisitStatus.Cancelled.ToString())
                    strSecStatus = "CANCELLED";
                if (enumMRE == ShowMRE.MREasSRE)
                    blnShowFields = true;
                if (ViewState["SITETYPE"].ToString() == "P")
                {
                    if (strSecStatus == SectionStatus.Submitted.ToString())
                    {
                        blnAdjPresent = objSecMgmt.IsAdjPresentForSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                            ViewState["SECTIONID"].ToString(), null, null);
                        if (blnAdjPresent)
                            strSecStatus = "ADJUDICATE";
                    }
                }
                if (ViewState["DELETEDVIEW"].ToString() == "Y")
                {
                    strSecStatus = "DELETEDVIEW";
                }
                switch (strSecStatus.ToUpper())
                {
                    case "SUBMITTED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = true;
                        cmdMonitor.Visible = true;
                        cmdQueries.Visible = true;
                        cmdSpecificPrint.Visible = true;
                        cmdDelete.Visible = true;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = true;
                        imbAttachments.Visible = true;
                        imbFreeze.Visible = true;
                        imbLock.Visible = true;
                        imbNotes.Visible = true;
                        imbAuditTrail.Visible = true;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = true;
                        cmdDeleteRow.Visible = true;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        cmdAddRowMR.Visible = true;
                        pnlPaging.Visible = true;
                        cmdShowAll.Visible = blnShowFields;
                        cmdSavePref.Visible = blnShowFields;
                        if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            cmdSubmit.Visible = true;
                            cmdChangeData.Visible = false;
                            if (Convert.ToString(ViewState["MRETYPE"]) != MREType.DefinedSeries.ToString())
                                cmdSREView.Visible = true;
                            cmdTableView.Visible = true;
                            cmdResetSR.Visible = true;
                            cmdAddRowSR.Visible = true;
                        }
                        if (enumMRE == ShowMRE.MREasSRE && ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "MONITORED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = true;
                        if (Convert.ToString(ViewState["ESIGSTATUS"]) == "NA" || Convert.ToString(ViewState["ESIGSTATUS"]) == string.Empty)
                            cmdSign.Visible = false;
                        if(bChangeDataWhenMonitored)
                            cmdChangeData.Visible = true;
                        else
                            cmdChangeData.Visible = false;
                        cmdMonitor.Visible = true;
                        cmdQueries.Visible = true;
                        cmdSpecificPrint.Visible = true;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = true;
                        imbAttachments.Visible = true;
                        imbFreeze.Visible = true;
                        imbLock.Visible = true;
                        imbAuditTrail.Visible = true;
                        if (Convert.ToString(ViewState["ESIGSTATUS"]) == "RQ" || Convert.ToString(ViewState["ESIGSTATUS"]) == "IV")
                        {
                            imbFreeze.Visible = false;
                            imbLock.Visible = false;
                        }
                        imbNotes.Visible = true;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        pnlPaging.Visible = true;
                        cmdShowAll.Visible = blnShowFields;
                        cmdSavePref.Visible = blnShowFields;
                        break;

                    case "LOCKED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = false;
                        cmdQueries.Visible = true;
                        cmdSpecificPrint.Visible = true;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = true;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = false;
                        imbLock.Visible = true;
                        imbNotes.Visible = true;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        cmdShowAll.Visible = blnShowFields;
                        cmdSavePref.Visible = blnShowFields;
                        break;
                    case "FREEZE":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = false;
                        cmdQueries.Visible = true;
                        cmdSpecificPrint.Visible = true;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = true;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = true;
                        imbLock.Visible = true;
                        imbNotes.Visible = true;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        cmdShowAll.Visible = blnShowFields;
                        cmdSavePref.Visible = blnShowFields;
                        break;
                    case "CANCELLED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = false;
                        cmdQueries.Visible = false;
                        cmdSpecificPrint.Visible = false;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = false;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = false;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = false;
                        imbLock.Visible = false;
                        imbNotes.Visible = false;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = false;
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_CANCELLED", ref strResourceDesc);
                        break;
                    case "SIGNED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = true;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = true;
                        cmdQueries.Visible = true;
                        cmdSpecificPrint.Visible = true;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = true;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = true;
                        imbLock.Visible = true;
                        imbNotes.Visible = true;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        break;

                    case "SIGNATUREREQUIRED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = true;
                        if (ViewState["MonitorStatus"].ToString() == SectionStatus.Monitored.ToString())
                        {
                            cmdDelete.Visible = true;
                            if (bChangeDataWhenMonitored)
                                cmdChangeData.Visible = true;
                        }
                        else
                        {
                            cmdDelete.Visible = true;
                            cmdChangeData.Visible = true;
                        }
                        cmdMonitor.Visible = true;
                        cmdQueries.Visible = true;
                        cmdSpecificPrint.Visible = true;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = true;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = false;
                        imbLock.Visible = false;
                        imbNotes.Visible = true;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = true;
                        cmdDeleteRow.Visible = true;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        cmdShowAll.Visible = blnShowFields;
                        cmdSavePref.Visible = blnShowFields;
                        if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            if (ViewState["MonitorStatus"].ToString() == SectionStatus.Monitored.ToString())
                                cmdSubmit.Visible = false;
                            else
                                cmdSubmit.Visible = true;
                            cmdChangeData.Visible = false;
                            if (Convert.ToString(ViewState["MRETYPE"]) != MREType.DefinedSeries.ToString())
                                cmdSREView.Visible = true;
                            cmdTableView.Visible = true;
                            cmdResetSR.Visible = true;
                            cmdAddRowSR.Visible = true;
                        }

                        if (enumMRE == ShowMRE.MREasSRE && ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "INCOMPLETE":
                        cmdSave.Visible = true;
                        cmdSubmit.Visible = true;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = false;
                        cmdQueries.Visible = false;
                        cmdSpecificPrint.Visible = false;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = true;
                        imbAttachments.Visible = false;
                        imbAuditTrail.Visible = false;
                        imbFreeze.Visible = false;
                        imbLock.Visible = false;
                        imbNotes.Visible = false;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = true;
                        cmdDeleteRow.Visible = true;
                        cmdSREView.Visible = true;
                        cmdTableView.Visible = true;
                        cmdResetSR.Visible = true;
                        cmdAddRowSR.Visible = true;
                        pnlPaging.Visible = true;
                        if (enumMRE == ShowMRE.MREasSRE)
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "DELETED":
                        
                        if (lchrForceCompleteStatus == "Y" && strEsign.Equals("SD"))
                        {
                            cmdQueries.Visible = true;
                            cmdSpecificPrint.Visible = true;
                            cmdMonitor.Visible = true;
                        }
                        else
                        {
                            cmdQueries.Visible = false;
                            cmdSpecificPrint.Visible = false;
                            cmdMonitor.Visible = false;
                        }
                        cmdSave.Visible = true;
                        cmdSubmit.Visible = true;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = true;
                        imbAttachments.Visible = false;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = false;
                        imbLock.Visible = false;
                        imbNotes.Visible = false;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = true;
                        cmdDeleteRow.Visible = true;
                        cmdSREView.Visible = true;
                        cmdTableView.Visible = true;
                        cmdResetSR.Visible = true;
                        cmdAddRowSR.Visible = true;
                        pnlPaging.Visible = false;
                        if (intNotesCount > 0)
                            imbNotes.Visible = true;
                        if (intAttachCount > 0)
                            imbAttachments.Visible = true;

                        if (enumMRE == ShowMRE.MREasSRE)
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "TERMINATED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = false;
                        cmdQueries.Visible = false;
                        cmdSpecificPrint.Visible = false;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = false;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = false;
                        imbLock.Visible = false;
                        imbNotes.Visible = false;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        break;

                    case "ADJUDICATE":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = false;
                        cmdQueries.Visible = false;
                        cmdSpecificPrint.Visible = false;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = true;
                        imbAttachments.Visible = false;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = false;
                        imbLock.Visible = false;
                        imbNotes.Visible = false;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        cmdShowAll.Visible = blnShowFields;
                        cmdSavePref.Visible = blnShowFields;
                        break;

                    case "DELETEDVIEW":                       
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSign.Visible = false;
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = false;
                        cmdQueries.Visible = false;
                        cmdSpecificPrint.Visible = false;
                        cmdDelete.Visible = true;
                        cmdDelete.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_BTN_UNDELETE", ref strResourceDesc);
                        cmdPrint.Visible = false;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = false;
                        imbAuditTrail.Visible = true;
                        imbFreeze.Visible = false;
                        imbLock.Visible = false;
                        imbNotes.Visible = false;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        break;
                }
                switch (strSubEsigStatus.ToUpper())
                {
                    case "SD":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        if (ViewState["ESIGSTATUS"] != null)
                        {
                            cmdSign.Visible = true;
                            string strESigStatus = string.Empty;
                            if (ViewState["ESIGSTATUS"].ToString() == "SD")
                            {
                                cmdSign.Visible = true;
                                strESigStatus = "Revoke";
                                cmdSign.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_BTN_REVOKESIGNATURE", ref strResourceDesc);
                            }
                        }
                        else
                        {
                            cmdSign.Visible = false;
                        }
                        cmdChangeData.Visible = false;
                        cmdMonitor.Visible = true;
                        cmdQueries.Visible = true;
                        cmdSpecificPrint.Visible = true;
                        cmdDelete.Visible = false;
                        cmdPrint.Visible = true;
                        cmdEditHeader.Visible = false;
                        imbAttachments.Visible = true;
                        imbFreeze.Visible = true;
                        imbLock.Visible = true;
                        imbNotes.Visible = true;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        break;
                }

                bool blnOpenQryExist = objQuery.IsOpenQueryExist(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                           ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["SITETYPE"].ToString());

                ViewState["QRYEXIST"] = blnOpenQryExist;

                if (blnOpenQryExist)
                {
                    cmdSign.Visible = false;
                }

                if (ViewState["MRETYPE"] != null)
                {
                    if (ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString())
                    {
                        cmdAddRowSR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                    }
                }

                if (!blnPaging)
                    pnlPaging.Visible = false;

                if (ViewState["EDITROWID"] != null)
                {
                    cmdAddRowSR.Visible = false;
                    cmdTableView.Visible = true;
                }

                if (ViewState["MRETYPE"] != null)
                {
                    if (enumMRE == ShowMRE.MREasSRE && ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString())
                    {
                        cmdAddRowSR.Visible = false;
                    }

                    if (enumMRE == ShowMRE.OnlyMRE)
                    {
                        cmdSREView.Visible = false;
                    }
                }
                switch (strSiteType)
                {
                    case "E":
                        cmdEditHeader.Visible = false;
                        break;
                    case "P":
                        string strOpenURL = "ShowPopup(750,500,'CRFHeader.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                                            "&FROMPAGE=EDIT&VISITID=" + ViewState["VISITID"].ToString() +
                                            "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                                            "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "');";
                        cmdEditHeader.Attributes.Add("onclick", "return " + strOpenURL + "");

                        //To check the request is coming from visit click (or) section click
                        string strFromRequest = string.Empty;
                        if (Request.Form.Count > 0)
                            strFromRequest = Request.Form[0];
                        bool blnShowPage = true;
                        if (strFromRequest.ToUpper().IndexOf("TVVISITS") > -1)
                            blnShowPage = false;

                        if ((strSecStatus.ToUpper() == "INCOMPLETE" || strSecStatus.ToUpper() == "DELETED") && blnShowPage)
                        {
                            if (ViewState["PAPERTYPE"].ToString().ToUpper() == "SINGLE" ||
                               (ViewState["PAPERTYPE"].ToString().ToUpper() != "SINGLE" && (ViewState["PASSENTEREDLOGINID"].ToString() != ViewState["LOGINID"].ToString())))
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", strOpenURL, true);
                            }
                        }

                        if (strSecStatus.ToUpper() == "ADJUDICATE" && ViewState["PAPERTYPE"].ToString().ToUpper() == "DUALINTERACTIVE")
                        {
                            if (blnAdjPresent && blnShowPage)
                            {
                                string lstrFirstPassEnteredBy = string.Empty;
                                objSecMgmt.GetUserForPassEntered(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                            ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), "T", ref lstrFirstPassEnteredBy);
                                if (lstrFirstPassEnteredBy == ViewState["LOGINID"].ToString())
                                {
                                    strOpenURL = "ShowPopup(750,500,'ResolveAdjudication.aspx?FROMPAGE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                                                    "&VISITID=" + ViewState["VISITID"].ToString() +
                                                    "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                                                    "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "');";

                                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", strOpenURL, true);
                                }
                            }
                        }
                        cmdSign.Visible = false;
                        cmdSave.Visible = false;
                        break;
                }

                foreach (DataRow drow in pdrowcoll)
                {
                    strPrivilegeID = drow["PRIVILEGEID"].ToString();
                    intPermission = Convert.ToInt32(drow["PERMISSION"]);
                    if (strPrivilegeID == "2110" && ViewState["FORMFLOW"].ToString() == "1")
                    {
                        blnAllSectionSubmitted = objSecMgmt.IsAllSectionSubmitted(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString());
                        if (blnAllSectionSubmitted)
                        {
                            ShowEnrollPage();
                            break;
                        }
                    }

                    if (intPermission == 1)
                        continue;

                    switch (strPrivilegeID)
                    {
                        case "2000":
                            cmdQueries.Visible = false;
                            break;
                        case "2101":
                            cmdPrint.Visible = false;
                            break;
                        case "2405":
                            cmdSpecificPrint.Visible = false;
                            break;
                        case "2128":
                            cmdSave.Visible = false;
                            if (cmdSubmit.Text == Convert.ToString(ViewState["RES_BTN_SUBMIT"]))
                            {
                                cmdSubmit.Visible = false;
                            }
                            break;
                        case "2109":
                            cmdDelete.Visible = false;
                            break;
                        case "2112":
                            imbLock.Visible = false;
                            break;
                        case "2113":
                            cmdMonitor.Visible = false;
                            break;
                        case "2114":
                            cmdSign.Visible = false;
                            break;
                        case "2108":
                            cmdChangeData.Visible = false;
                            cmdAddRowSR.Visible = false;
                            cmdAddRowMR.Visible = false;
                            cmdDeleteRow.Visible = false;
                            if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                            {
                                if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString() &&
                                    ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Deleted.ToString())
                                    cmdSubmit.Visible = false;
                            }
                            break;
                        case "2104":
                            imbNotes.Visible = false;
                            break;
                        case "2105":
                            imbAttachments.Visible = false;
                            break;
                        case "2123":
                            imbFreeze.Visible = false;
                            break;
                        case "2201":
                            imbAuditTrail.Visible = false;
                            break;
                    }
                }
                #region DSM changes Starts
                //Show/Hide Drug Allocation Button
                cmdDrugAllocate.Visible = false;

                Common objCommon = new Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                if (ViewState["ShowDSMDrugAllocation"] == null || Convert.ToString(ViewState["ShowDSMDrugAllocation"]) == string.Empty)
                {
                    if (xmlConfigFile.SelectSingleNode("configuration/IPManagement/DSMDrugAllocation") != null)
                    {
                        ViewState["ShowDSMDrugAllocation"] = xmlConfigFile.SelectSingleNode("configuration/IPManagement/DSMDrugAllocation").InnerText;
                    }
                }
                if (ViewState["ShowDSMDrugAllocation"] != null && Convert.ToString(ViewState["ShowDSMDrugAllocation"]).ToUpper().Equals("YES"))//Product Level
                {
                    if (ViewState["VISITTYPE"].ToString() == VisitType.Scheduled.ToString())//Show only for Scheduled Visits
                    {
                        Randomization objRandom = new Randomization();
                        string strSubRandStatus = objRandom.GetSubjectRandamizationStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
                        if (strSubRandStatus.ToUpper().Equals("RANDOMIZED"))
                            cmdDrugAllocate.Visible = true;
                        if (cmdDrugAllocate.Visible)
                        {
                            string strDrugAllocSECTIONID = string.Empty;
                            if (xmlConfigFile.SelectSingleNode("configuration/IPManagement/DSMDrugAllocationSECTIONID") != null)
                            {
                                strDrugAllocSECTIONID = xmlConfigFile.SelectSingleNode("configuration/IPManagement/DSMDrugAllocationSECTIONID").InnerText;
                            }
                            if (!String.IsNullOrEmpty(strDrugAllocSECTIONID))
                            {
                                if (ViewState["SECTIONID"] != null && Convert.ToString(ViewState["SECTIONID"]).Equals(strDrugAllocSECTIONID))
                                    cmdDrugAllocate.Visible = true;

                                else
                                    cmdDrugAllocate.Visible = false;
                            }

                        }
                    }
                }
                if (cmdDrugAllocate.Visible)
                {
                    if ((GetViewDrugAllocatePermission()).Equals("1"))
                        cmdDrugAllocate.Visible = true;
                    else
                        cmdDrugAllocate.Visible = false;
                }
                #endregion

            }
            catch (Exception exShowHideControls)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exShowHideControls);
            }
        }
        private string GetRandamizationNumber()
        {
            string strRandamizationNumber = "";
            try
            {
                Acceliant.CoreLibrary.Randomization objRandom = new Acceliant.CoreLibrary.Randomization();
                if (ViewState["CRFOBJECTID"] != null && ViewState["CRFOBJECTID"].ToString() != "")
                    strRandamizationNumber = objRandom.GetRandomizationNum(strTrialName, ViewState["CRFOBJECTID"].ToString());
            }
            catch (Exception)
            {
            }
            return strRandamizationNumber;
        }


        private void GetVisitInfoForVisitID(ref string pstrVisitName, ref string pstrNoOfDaysFromEnroll, ref string pstrVisitWindow)
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                DataTable dtblVisitInfo = new DataTable();
                objVisitMgmt.GetVisitInfoForVisitID(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ref dtblVisitInfo);
                lblVisitName.Text = dtblVisitInfo.Rows[0]["VISITLABEL"].ToString();
                pstrVisitName = dtblVisitInfo.Rows[0]["VISITNAME"].ToString();
                pstrNoOfDaysFromEnroll = dtblVisitInfo.Rows[0]["NUMDAYSFROMENROLLMENT"].ToString();
                pstrVisitWindow = dtblVisitInfo.Rows[0]["VISITWINDOW"].ToString();
                string strVisitDate = dtblVisitInfo.Rows[0]["VISITDATE"].ToString();
                txtVisitDate.Text = dtblVisitInfo.Rows[0]["VISITDATE"].ToString();
                //imgNextArrow1.Visible = false;
            }
            catch (Exception exUpdateLastVisitAndSection)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exUpdateLastVisitAndSection);
            }
        }

        public void GetLastVisitAndSection(ref string pstrLastVisitID, ref string pstrLastSectionID)
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                objVisitMgmt.GetLastVisitAndSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ref pstrLastVisitID, ref pstrLastSectionID);
            }
            catch (Exception exUpdateLastVisitAndSection)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exUpdateLastVisitAndSection);
            }
        }

        private void UpdateLastVisitAndSection()
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                objVisitMgmt.UpdateLastVisitAndSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString());
            }
            catch (Exception exUpdateLastVisitAndSection)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exUpdateLastVisitAndSection);
            }
        }

        private void SetSectionStatus(ref string pstrSectionStatus, ref int pintCurrentSec)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                objSecMgmt.GetSectionStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref pstrSectionStatus, ref pintCurrentSec);
                switch (pstrSectionStatus.ToUpper())
                {
                    case "SUBMITTED":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_SUBMITTED", ref strResourceDesc);
                        break;

                    case "MONITORED":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_MONITORED", ref strResourceDesc);
                        break;

                    case "FREEZE":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_FROZE", ref strResourceDesc);
                        break;

                    case "LOCKED":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_LOCKED", ref strResourceDesc);
                        break;

                    case "SIGNED":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_SIGNED", ref strResourceDesc);
                        break;

                    case "SIGNATUREREQUIRED":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_SIGNATUREREQUIRED", ref strResourceDesc);
                        break;

                    case "DELETED":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_DELETED", ref strResourceDesc);
                        break;

                    case "INCOMPLETE":
                        lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_INCOMPLETE", ref strResourceDesc);
                        break;
                }

            }
            catch (Exception exSetSectionStatus)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exSetSectionStatus);
            }
        }

        private string GetSectionType()
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strSectionType = string.Empty;
                objSecMgmt.GetSectionType(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strSectionType);
                return strSectionType;
            }
            catch (Exception exSetSectionType)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exSetSectionType);
                return null;
            }
        }


        private string GetVisitType(string pstrSectionStatus)
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                string strVisitType = string.Empty;
                objVisitMgmt.GetVisitType(ViewState["TRIALNAME"].ToString(), ViewState["VISITID"].ToString(), ViewState["VERSIONID"].ToString(), ref strVisitType);
                return strVisitType;
            }
            catch (Exception exSetSectionType)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exSetSectionType);
                return null;
            }
        }


        private void GetSubjectInfo(ref string pstrVersionID, ref string pstrSiteID, ref string pstrSubjectStatus, ref string pstrSubjectInitials, ref string pstrSubjectID, ref string pstrSubjectLockStatus, ref string pstrSubjectSignStatus)
        {
            try
            {
                Subject objSubject = new Subject();
                DataTable dtSubject = objSubject.GetSubjectinfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
                if (dtSubject.Rows.Count == 1)
                {
                    if (dtSubject.Rows[0]["SUBJECTID"].ToString() != string.Empty)
                    {
                        lblSubjectIDVal.Text = dtSubject.Rows[0]["SUBJECTID"].ToString() + " v(" + dtSubject.Rows[0]["CURRVERSIONID"].ToString() + ".0)";
                        pstrSubjectID = dtSubject.Rows[0]["SUBJECTID"].ToString();
                    }
                    else
                    {
                        lblSubjectIDVal.Text = dtSubject.Rows[0]["SCREENINGID"].ToString() + "(S) v(" + dtSubject.Rows[0]["CURRVERSIONID"].ToString() + ".0)";
                        pstrSubjectID = dtSubject.Rows[0]["SCREENINGID"].ToString();
                    }
                    lblSiteVal.Text = dtSubject.Rows[0]["SITEIDENTIFIER"].ToString();
                    pstrVersionID = dtSubject.Rows[0]["CURRVERSIONID"].ToString();
                    pstrSiteID = dtSubject.Rows[0]["SITEID"].ToString();
                    pstrSubjectStatus = dtSubject.Rows[0]["SUBJECTSTATUS"].ToString();
                    pstrSubjectInitials = dtSubject.Rows[0]["SUBJECTINITIALS"].ToString();
                    pstrSubjectSignStatus = dtSubject.Rows[0]["ESIGSTATUS"].ToString();
                    if (dtSubject.Rows[0]["FREEZESTATUS"].ToString() == "Z")
                    {
                        pstrSubjectLockStatus = FreezeStatus.Freeze.ToString();
                    }

                    if (dtSubject.Rows[0]["LOCKSTATUS"].ToString() == "L")
                    {
                        pstrSubjectLockStatus = LockStatus.Locked.ToString();
                    }
                    ViewState["SUBJECTFREEZESTATUS"] = Convert.ToString(dtSubject.Rows[0]["FREEZESTATUS"]);
                    ViewState["ENROLLMENTDATE"] = dtSubject.Rows[0]["ENROLLMENTDATE"].ToString();
                }
            }
            catch (Exception exAssignSubjectInfo)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exAssignSubjectInfo);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : Prabhakaran K
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            SectionManagement objSecMgmt = new SectionManagement();
            try
            {
                if (Session["CRFOBJECTID"] == null)
                {
                    if (Request.QueryString["SUBCRFID"] != null)
                    {
                        Session["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                    }
                }


                Session["PAGESELECTEDCRF"] = "SectionCRF.aspx";

                ViewState["LOGINID"] = Session["LoginID"];
                ViewState["TRIALNAME"] = Session["TrialName"];
                ViewState["LANGUAGE"] = Session["Language"];
                ViewState["ROLEID"] = Session["RoleID"];
                ViewState["CRFOBJECTID"] = Session["CRFOBJECTID"];
                ViewState["DEVICETYPE"] = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                hdnCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();


                //Checking DELETEDVIEW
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
                //ViewState["DELETEDVIEW"] = "Y";
                //Storing visitid and sectionid 
                if (Request.QueryString["VISITID"] != null && Request.QueryString["SECTIONID"] != null)
                {
                    ViewState["VISITID"] = Request.QueryString["VISITID"].ToString();
                    ViewState["SECTIONID"] = Request.QueryString["SECTIONID"].ToString();
                }

                //Storing editrowid info in viewstate
                if (Request.QueryString["EDITROWID"] != null)
                {
                    ViewState["EDITROWID"] = Request.QueryString["EDITROWID"].ToString();
                    ViewState["ChangeDataFlag"] = "Y";
                }

                //Removing CRFOLDCURRENTPAGE on page load
                if (Session["CRFCURRENTPAGE"] != null)
                {
                    Session.Remove("CRFCURRENTPAGE");
                }

                //Removing CRFSEARCHCRITERIA on page load
                if (Session["CRFSEARCHCRITERIA"] != null)
                {
                    Session.Remove("CRFSEARCHCRITERIA");
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exInitialize);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method used to assign localized text for controls and alerts
        Author : Prabhakaran.K
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            try
            {
                string[] strResourceIDs = { "RES_LBL_SUBJECTID", "RES_LBL_INITIALS", "RES_LBL_ENROLLMENTDATE", "RES_LBL_RPTSITE", 
                                            "RES_LBL_RPTSTATUS", "RES_BTN_ADDROW","RES_BTN_DELETEROW", "RES_LBL_MREVRTCLY_TBLVIEW",
                                            "RES_BTN_SHOWSREFORMAT","RES_LBL_RESET", "RES_LBL_SAVE", "RES_BTN_SUBMIT",
                                            "RES_BTN_MONITOR","RES_BTN_UNMONITOR", "RES_BTN_CHANGEDATA", "RES_BTN_DELETE", "RES_LBL_PRINT",
                                            "RES_LNK_QUERIES","RES_LBL_CRFSPECIFICPRINT","RES_BTN_SIGNSECTION","RES_BTN_EDITCRFHEADER",
                                            "RES_SRCHFORM_BTN_TXT","RES_LBL_SEARCH","RES_LBL_TOTALRECORDS","RES_BTN_RESUBMIT",
                                            "RES_LBL_VISITDATE", "RES_BTN_SHOWALLCOLUMNS","RES_BTN_SAVEPREFERENCES","RES_MSG_CANNOTDELETESECTIONPARTOFGLOBALUPDATE",
                                            "RES_MSG_CLOSEDSITE","RES_BTN_REVOKEMARKCOMPLETE","RES_BTN_DRUGALLOCATE","RES_LBL_MREROWDELETESTATUS","RES_BTN_RANDOMGETECCODE","RES_LBL_DELETEDROWS"
                                          };

                DataTable dtLabels = objGlobalization.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), strResourceIDs);
                lblSubjectID.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_SUBJECTID'")[0][1].ToString();
                lblSite.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_RPTSITE'")[0][1].ToString();
                lblStatus.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_RPTSTATUS'")[0][1].ToString();
                lblVisitDate.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_VISITDATE'")[0][1].ToString();
                cmdAddRowMR.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_ADDROW'")[0][1].ToString();
                cmdDeleteRow.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_DELETEROW'")[0][1].ToString();
                cmdAddRowSR.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_ADDROW'")[0][1].ToString();
                cmdTableView.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_MREVRTCLY_TBLVIEW'")[0][1].ToString();
                cmdSREView.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_SHOWSREFORMAT'")[0][1].ToString();
                cmdResetSR.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_RESET'")[0][1].ToString();
                cmdSave.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_SAVE'")[0][1].ToString();
                cmdSubmit.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_SUBMIT'")[0][1].ToString();
                ViewState["RES_BTN_SUBMIT"] = dtLabels.Select("RESOURCEID = 'RES_BTN_SUBMIT'")[0][1].ToString();
                if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                {
                    if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString() &&
                        ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Deleted.ToString())
                        cmdSubmit.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_RESUBMIT'")[0][1].ToString();
                }

                if (ViewState["MonitorStatus"].ToString() == SectionStatus.Monitored.ToString())
                    cmdMonitor.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_UNMONITOR'")[0][1].ToString();
                else
                    cmdMonitor.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_MONITOR'")[0][1].ToString();

                cmdChangeData.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_CHANGEDATA'")[0][1].ToString();
                cmdDelete.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_DELETE'")[0][1].ToString();
                cmdPrint.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_PRINT'")[0][1].ToString();
                cmdQueries.Text = dtLabels.Select("RESOURCEID = 'RES_LNK_QUERIES'")[0][1].ToString();
                cmdSpecificPrint.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_CRFSPECIFICPRINT'")[0][1].ToString();
                cmdSign.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_SIGNSECTION'")[0][1].ToString();
                cmdEditHeader.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_EDITCRFHEADER'")[0][1].ToString();
                cmdSearchMR.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_SEARCH'")[0][1].ToString();
                cmdResetMR.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_RESET'")[0][1].ToString();
                lblPages.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_TOTALRECORDS'")[0][1].ToString();
                cmdShowAll.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_SHOWALLCOLUMNS'")[0][1].ToString();
                cmdSavePref.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_SAVEPREFERENCES'")[0][1].ToString();
                ViewState["RES_MSG_CANNOTDELETESECTIONPARTOFGLOBALUPDATE"] = dtLabels.Select("RESOURCEID = 'RES_MSG_CANNOTDELETESECTIONPARTOFGLOBALUPDATE'")[0][1].ToString();
                ViewState["SITECLOSEDMSG"] = dtLabels.Select("RESOURCEID = 'RES_MSG_CLOSEDSITE'")[0][1].ToString();
                lblInitials.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_INITIALS'")[0][1].ToString();
                cmdRevoke.Text = Convert.ToString(dtLabels.Select("RESOURCEID ='RES_BTN_REVOKEMARKCOMPLETE'")[0][1]);
                cmdDrugAllocate.Text = Convert.ToString(dtLabels.Select("RESOURCEID ='RES_BTN_DRUGALLOCATE'")[0][1]);
                lnkDeletedRows.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_DELETEDROWS'")[0][1].ToString();
                ViewState["MREROWDELETESTATUS"] = Convert.ToString(dtLabels.Select("RESOURCEID ='RES_LBL_MREROWDELETESTATUS'")[0][1]);
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exLocalization);
            }
        }

        private void TransformSREXML()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                string strSectionLabel = string.Empty;
                bool blnShowSecondPass = false;
                Role objRole = new Role();
                string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200,2123,2201";
                DataTable dtblPrivileges = objRole.GetPrivilege(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["ROLEID"]), strPrivilegeIDs);

                SectionManagement objSecMgmt = new SectionManagement();
                string lstrFirstPassEnteredBy = string.Empty;
                objSecMgmt.GetUserForPassEntered(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                            ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), "O", ref lstrFirstPassEnteredBy);
                //         if (ViewState["PASSENTERED"].ToString() == "O" && ViewState["PASSENTEREDLOGINID"].ToString() != ViewState["LOGINID"].ToString())
                if (ViewState["PASSENTEREDLOGINID"] != null && ViewState["PASSENTERED"] != null)
                {
                    if (ViewState["PASSENTERED"].ToString() == "O" && lstrFirstPassEnteredBy != ViewState["LOGINID"].ToString())
                        blnShowSecondPass = true;
                    if (ViewState["PASSENTERED"].ToString() == "T")
                        blnShowSecondPass = true;
                }
                if (ViewState["PASSENTEREDLOGINID"] != null)
                {
                    if (ViewState["PASSENTEREDLOGINID"].ToString() != ViewState["LOGINID"].ToString() &&
                        (ViewState["SECTIONSTATUS"] == SectionStatus.Incomplete.ToString() || ViewState["SECTIONSTATUS"] == SectionStatus.Deleted.ToString()))
                        blnShowSecondPass = true;
                    else
                        blnShowSecondPass = false;
                }

                if (ViewState["SITETYPE"].ToString() == "E")
                {
                    objCRFHandler.TransformSREXMLEDC(ViewState["TRIALNAME"].ToString(), xmlSRECRF, ViewState["VERSIONID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                 ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), true, ViewState["DELETEDVIEW"].ToString(),
                                                 dtblPrivileges, ViewState["SECTIONSTATUS"].ToString(), ref strSectionName, ref strSectionLabel, ref strSectionJS, "SECTIONCRF");
                }
                else
                {
                    objCRFHandler.TransformSREXMLPAPER(ViewState["TRIALNAME"].ToString(), xmlSRECRF, ViewState["VERSIONID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                 ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), false, blnShowSecondPass, true, ViewState["DELETEDVIEW"].ToString(),
                                                 dtblPrivileges, ViewState["SECTIONSTATUS"].ToString(), ref strSectionName, ref strSectionLabel, ref strSectionJS, "SECTIONCRF");
                }

                divScript.InnerHtml = strSectionJS;
                ViewState["SECTIONNAME"] = strSectionName;
                Session["SECTIONNAME"] = strSectionName;
                lblSectionLabel.Text = strSectionLabel;
                lblSectionLabel1.Text = strSectionLabel;
            }
            catch (Exception exLoadTransformedSREXML)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exLoadTransformedSREXML);
            }
        }

        private void GetMRTypeAndFixedRows(ref string pstrMRType, ref string pstrNoOfRows)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                objSecMgmt.GetMRTypeAndFixedRows(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref pstrMRType, ref pstrNoOfRows);
            }
            catch (Exception exSetSectionType)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exSetSectionType);
            }
        }


        private void TransformMREXML(string pstrXmlPrefix, Xml xmlMRE, ShowMRE penumMRE, string pstrEditRowID, int pIntCurrentPage, ref string pstrMRTableName)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                SectionManagement objSecMgmt = new SectionManagement();
                string strMRTableID = string.Empty;
                bool blnShowSecondPass = false;
                int intTotRows = 0;
                string strSearchString = string.Empty;
                Role objRole = new Role();
                string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200,2123,2201";
                DataTable dtblPrivileges = objRole.GetPrivilege(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["ROLEID"]), strPrivilegeIDs);

                if (Session["CRFSEARCHCRITERIA"] != null)
                {
                    strSearchString = Session["CRFSEARCHCRITERIA"].ToString();
                }

                if (ViewState["PASSENTEREDLOGINID"] != null)
                {
                    if (ViewState["PASSENTEREDLOGINID"].ToString() != ViewState["LOGINID"].ToString() &&
                        (ViewState["SECTIONSTATUS"] == SectionStatus.Incomplete.ToString() || ViewState["SECTIONSTATUS"] == SectionStatus.Deleted.ToString()))
                        blnShowSecondPass = true;
                }

                if (pstrMRTableName == string.Empty)
                {
                    objSecMgmt.GetMRTableNameAndID(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(),
                                                   ref pstrMRTableName, ref strMRTableID);
                }

                if (ViewState["SITETYPE"].ToString() == "E")
                {

                    objCRFHandler.TransformMREXMLEDC(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), xmlMRE, ViewState["VERSIONID"].ToString(),
                                                    ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), Convert.ToString(ViewState["SECTIONNAME"]),
                                                    pstrMRTableName, pstrXmlPrefix, penumMRE, Convert.ToInt32(ViewState["NOOFROWS"]), ViewState["SECTIONSTATUS"].ToString(), true, pstrEditRowID,
                                                    pIntCurrentPage, strSearchString, ViewState["DELETEDVIEW"].ToString(), dtblPrivileges, ViewState["MRETYPE"].ToString(), intRecPerPage, ref intTotRows, "SECTIONCRF");

                }
                else
                {
                    objCRFHandler.TransformMREXMLPAPER(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), xmlMRE, ViewState["VERSIONID"].ToString(),
                                ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), Convert.ToString(ViewState["SECTIONNAME"]),
                                pstrMRTableName, pstrXmlPrefix, penumMRE, Convert.ToInt32(ViewState["NOOFROWS"]), ViewState["SECTIONSTATUS"].ToString(), blnShowSecondPass, true,
                                pstrEditRowID, pIntCurrentPage, strSearchString, ViewState["DELETEDVIEW"].ToString(), dtblPrivileges, ViewState["MRETYPE"].ToString(), intRecPerPage, ref intTotRows, "SECTIONCRF");
                }

                if (pstrXmlPrefix == "MR")
                {
                    //Custom pagination
                    ctlCustomPaging.intTotalRecords = intTotRows;
                    ctlCustomPaging.intCurrentPage = Convert.ToInt32(pIntCurrentPage);
                    ViewState["TOTALROWS"] = intTotRows;
                    lblPagesVal.Text = intTotRows.ToString();
                }
            }
            catch (Exception ExTransformMREXML)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExTransformMREXML);
            }
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            if (Request.QueryString["EDITROWID"] != null)
            {
                SubmitData(SubmitFlag.ChangeData);
            }
            else
                SubmitData(SubmitFlag.Submit);
        }

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            SubmitData(SubmitFlag.Save);
        }

        private void SubmitData(SubmitFlag penumSubmitFlag)
        {
            SectionManagement objSecMgmt = new SectionManagement();
            FieldManagement objFldMgmt = new FieldManagement();
            VisitManagement objVisitMgmt = new VisitManagement();
            CRFHandler objCRFHandler = new CRFHandler();

            DataTable dtFieldList = new DataTable();
            DataTable dtSREData = new DataTable();
            DataTable dtSREMissingData = new DataTable();
            DataTable dtMREMissingData = null;
            DataTable dtMREData = null;
            string strFieldName = string.Empty;
            string strMissingFldName = string.Empty;
            string strFieldValue = string.Empty;
            string strMRETableName = string.Empty;
            int intSubmittedRows = 0;
            DataTable dtblPaperInfo = null;
            bool blnSubmitFlag = false;
            bool blnVisitWindow = true;
            string strEditRowID = string.Empty;
            string strMessageFldName = string.Empty;
            string lstrFieldID = string.Empty;
            DataTable dtSREMsgData = new DataTable();
            try
            {
                //Check visit window reached
                if (penumSubmitFlag != SubmitFlag.ChangeData && ViewState["SITETYPE"].Equals("E"))
                {
                    blnVisitWindow = CheckVisitWindowReached();
                    if (!blnVisitWindow)
                        return;
                }

                //SRE Part
                objFldMgmt.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref dtFieldList, null);
                DataRow objSREDRow = dtSREData.NewRow();
                dtSREMissingData.Columns.Add("FIELDNAME");
                dtSREMissingData.Columns.Add("MISSINGVALUE");
                dtSREMissingData.Columns.Add("MISSINGREASON");

                dtSREMsgData.Columns.Add("FIELDNAME");
                dtSREMsgData.Columns.Add("MESSAGE");

                foreach (DataRow objDRow in dtFieldList.Rows)
                {
                    dtSREData.Columns.Add(objDRow["COLUMNNAME"].ToString());
                    strFieldName = objDRow["FIELDNAME"].ToString() + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString();
                    strMissingFldName = "MissingData_" + strFieldName;

                    strMessageFldName = "Message_" + strFieldName;

                    if (Request.Form[strFieldName] != null)
                    {
                        if (Request.Form[strFieldName].ToString().Trim().Equals(""))
                        {
                            ////Assigning Randomization Number for Subject Randomization module in ENC20 study.
                            //if ((strTrialName == "ENC20VAL" || strTrialName == "ENC20") && strFieldName == "RANDNO371")
                            //{
                            //    if (Request["SUBJRAND371"] == "1")
                            //    {
                            //        //SELECT RANDNUMBER FROM RANDPLAN WHERE CRFOBJECTID = 1;
                            //        DBHelper objDBHelper = new DBHelper(ViewState["TRIALNAME"].ToString(), SchemaName.TRIAL);
                            //        string strSQL1 = string.Empty;
                            //        strSQL1 = "SELECT RANDNUMBER FROM RANDPLAN WHERE CRFOBJECTID='" + ViewState["CRFOBJECTID"].ToString() + "'";
                            //        string lstrRandID = objDBHelper.ExecuteScalar(strSQL1).ToString();

                            //        //Getting the Radomization Values from RANDPLAN Table
                            //        strFieldValue = lstrRandID;
                            //    }
                            //    else
                            //        strFieldValue = string.Empty;
                            //}
                            //else
                                strFieldValue = string.Empty;
                        }
                        else
                        {
                            blnSubmitFlag = true;
                            strFieldValue = Request[strFieldName].Trim().Replace("'", "''");
                            switch (Session["INSERTDATACASE"].ToString().ToUpper())
                            {
                                case "UPPER":
                                    strFieldValue = strFieldValue.ToUpper();
                                    break;
                                case "LOWER":
                                    strFieldValue = strFieldValue.ToLower();
                                    break;
                            }
                        }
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

                    //SRE Message 

                    if (Request.Form["Message_" + strFieldName] != null)
                    {
                        if (Request.Form["Message_" + strFieldName].Trim() != "")
                        {
                            DataRow objSREMessageDRow = dtSREMsgData.NewRow();
                            objSREMessageDRow["FIELDNAME"] = objDRow["FIELDNAME"].ToString();
                            objSREMessageDRow["MESSAGE"] = Request.Form["Message_" + strFieldName];
                            dtSREMsgData.Rows.Add(objSREMessageDRow);
                        }
                    }
                    objSREDRow[objDRow["COLUMNNAME"].ToString()] = strFieldValue;
                }

                dtSREData.Rows.Add(objSREDRow);
                if (ViewState["EDITROWID"] != null)
                    strEditRowID = ViewState["EDITROWID"].ToString();
                // MRE PART
                bool lblnTab = true;
                if (penumSubmitFlag != SubmitFlag.ChangeData)
                    lblnTab = true;
                if (penumSubmitFlag == SubmitFlag.ChangeData && ViewState["SECTIONTYPE"].ToString() == "MRE" && enumMRE == ShowMRE.OnlyMRE)
                    lblnTab = true;
                if (strEditRowID == string.Empty && penumSubmitFlag == SubmitFlag.ChangeData && ViewState["SECTIONTYPE"].ToString() == "MRE" && enumMRE == ShowMRE.MREasSRE)
                    lblnTab = false;
                if (penumSubmitFlag != SubmitFlag.ChangeData && hinMREDis.Value == "none")
                    lblnTab = false;

                bool lblOnGoingResubmit = false;
                if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                {
                    if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString() && ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Deleted.ToString())
                        lblOnGoingResubmit = true;
                }
                if ((penumSubmitFlag == SubmitFlag.ChangeData && hinMREDis.Value == "none") || (lblOnGoingResubmit && hinMREDis.Value == "none"))
                {
                    string strTempMRTableName = ViewState["MRTABLENAME"].ToString();
                    if (ViewState["PASSENTERED"] != null)
                        if (ViewState["PASSENTERED"].ToString().Equals("O"))
                            strTempMRTableName += "_PASS";
                    string strDelReason = Convert.ToString(ViewState["MREROWDELETESTATUS"]);
                    objCRFHandler.DeleteMRERows(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["VERSIONID"].ToString(), ViewState["LOGINID"].ToString(),
                         ViewState["DEVICETYPE"].ToString(), strDelReason, ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), strTempMRTableName);
                    lblnTab = false;
                }

                if (lblnTab)
                {
                    if (ViewState["MRTABLENAME"] != null)
                    {
                        if (ViewState["EDITROWID"] != null)
                        {
                            strEditRowID = ViewState["EDITROWID"].ToString();
                            string[] arrEditRowID = strEditRowID.Split('|');
                            strEditRowID = arrEditRowID[0];
                        }
                        string strTempMRTableName = ViewState["MRTABLENAME"].ToString();
                        dtMREData = new DataTable();
                        dtMREMissingData = new DataTable();
                        dtMREMissingData.Columns.Add("ROW_ID");
                        dtMREMissingData.Columns.Add("FIELDID");
                        dtMREMissingData.Columns.Add("MISSINGVALUE");
                        dtMREMissingData.Columns.Add("MISSINGREASON");
                        dtFieldList.Rows.Clear();
                        objFldMgmt.GetMREFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref dtFieldList);
                        int intDeletedRowCount = 0;
                        strMRETableName = ViewState["MRTABLENAME"].ToString();
                        if (ViewState["PASSENTERED"] != null)
                            if (ViewState["PASSENTERED"].ToString().Equals("O"))
                                strTempMRTableName = strMRETableName + "_PASS";

                        intSubmittedRows = Request["hdnMRRowCount"].ToString().Equals("") ? 0 : Convert.ToInt32(Request["hdnMRRowCount"]);
                        int intMaxRowCount = 0;
                        if (ViewState["EDITROWID"] == null)
                        {
                            intMaxRowCount = objSecMgmt.GetMaxRowCount(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                    ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), strTempMRTableName);
                        }
                        else
                            intSubmittedRows = 1; // For editing one row

                        strFieldName = string.Empty;
                        strFieldValue = string.Empty;
                        string strTempMRRowID = string.Empty;
                        int intNewRowCount = 1;
                        dtMREData.Columns.Add("ROW_ID");


                        List<string> listValues = new List<string>();
                        listValues.Add("0");
                        Request.Form.AllKeys
                            .Where(n => n.StartsWith("hdnRowNo_"))
                            .ToList()
                            .ForEach(x => listValues.Add(Convert.ToString(Request.Form[x])));

                        for (int iter = 1; iter <= intSubmittedRows; iter++)
                        {
                            if (strEditRowID.Equals(string.Empty))
                                strTempMRRowID = listValues[iter].ToString();
                            else
                                strTempMRRowID = strEditRowID;
                            DataRow objMREDRow = dtMREData.NewRow();
                            bool blnFieldValuePresent = false;
                            string strMRRowID = strTempMRRowID;
                            if (Request.Form["hdnRowNo_" + strTempMRRowID] != null && Request.Form["hdnRowNo_" + strTempMRRowID] != "")
                            {
                                if (intMaxRowCount != 0)
                                {
                                    strMRRowID = Request.Form["hdnRowNo_" + strTempMRRowID];
                                }
                                else
                                {
                                    intNewRowCount++;
                                }
                            }
                            else
                            {
                                strMRRowID = (intNewRowCount + intMaxRowCount - intDeletedRowCount).ToString();
                                intNewRowCount++;
                            }
                            foreach (DataRow objDRow in dtFieldList.Rows)
                            {
                                if (iter == 1)
                                {
                                    dtMREData.Columns.Add(objDRow["COLUMNNAME"].ToString());
                                }
                                strFieldName = strMRETableNamePrefix + objDRow["COLUMNNAME"].ToString() + "_" + objDRow["COLUMNID"].ToString() + "_" +
                                               ViewState["VISITID"].ToString() + "_" + ViewState["SECTIONID"].ToString() + "_" + strMRRowID;
                                lstrFieldID = objDRow["COLUMNID"].ToString() + "_" + ViewState["VISITID"].ToString() + "_" + ViewState["SECTIONID"].ToString() + "_" + strMRRowID;


                                if (Request.Form[strFieldName] != null)
                                {
                                    if (Request.Form[strFieldName].ToString().Trim().Equals(""))
                                    {
                                        strFieldValue = string.Empty;
                                    }
                                    else
                                    {
                                        blnFieldValuePresent = true;
                                        blnSubmitFlag = true;
                                        strFieldValue = Request[strFieldName].Trim().Replace("'", "''");
                                        switch (Session["INSERTDATACASE"].ToString().ToUpper())
                                        {
                                            case "UPPER":
                                                strFieldValue = strFieldValue.ToUpper();
                                                break;
                                            case "LOWER":
                                                strFieldValue = strFieldValue.ToLower();
                                                break;
                                        }
                                    }
                                }
                                else
                                    strFieldValue = string.Empty;

                                if (strFieldValue == string.Empty && intMREasSRE == 1)
                                {
                                    if (Request.Form["MRhdnblnMissing_" + lstrFieldID] != null)
                                        if (Convert.ToString(Request.Form["MRhdnblnMissing_" + lstrFieldID]).Trim() != "")
                                        {
                                            if (Convert.ToString(Request.Form["MRMissingData_Col_" + lstrFieldID]).Trim().Replace(",", "") != "")
                                            {
                                                string lstrMRRowID = strMRRowID;
                                                blnSubmitFlag = true;
                                                DataRow objMREMissingDRow = dtMREMissingData.NewRow();
                                                objMREMissingDRow["ROW_ID"] = lstrMRRowID;
                                                objMREMissingDRow["FIELDID"] = objDRow["COLUMNID"].ToString();
                                                string lstrMissingValue = string.Empty;
                                                lstrMissingValue = Request.Form["MRMissingData_Col_" + lstrFieldID].Trim().Replace(",", "").Substring(0, 2);
                                                if (lstrMissingValue != "NA" && lstrMissingValue != "ND")
                                                    lstrMissingValue = Request.Form["MRMissingData_Col_" + lstrFieldID].Trim().Replace(",", "").Substring(0, 3);
                                                objMREMissingDRow["MISSINGVALUE"] = lstrMissingValue;
                                                objMREMissingDRow["MISSINGREASON"] = Request.Form["MRMissingReason_Col_" + lstrFieldID].Trim().Replace(",", "").Replace("'", "''");
                                                dtMREMissingData.Rows.Add(objMREMissingDRow);
                                            }
                                        }
                                }
                                objMREDRow[objDRow["COLUMNNAME"].ToString()] = strFieldValue;
                            }
                            //MissingData part
                            if (!blnFieldValuePresent)
                            {
                                if (Request.Form["MRMissingData_Row_" + strMRRowID] != null)
                                {
                                    if (Request.Form["MRMissingData_Row_" + strMRRowID].Trim() != "" && Request.Form["MRMissingData_Row_" + strMRRowID].Trim() != ",") //Not Allowing Comma for Missing Data, Venkat,Aug 30th,2016.
                                    {
                                        blnSubmitFlag = true;
                                        DataRow objMREMissingDRow = dtMREMissingData.NewRow();
                                        objMREMissingDRow["ROW_ID"] = strMRRowID;
                                        objMREMissingDRow["MISSINGVALUE"] = Request.Form["MRMissingData_Row_" + strMRRowID];
                                        objMREMissingDRow["MISSINGREASON"] = Request.Form["MRMissingReason_Row_" + strMRRowID];
                                        dtMREMissingData.Rows.Add(objMREMissingDRow);
                                    }
                                }
                            }

                            objMREDRow["ROW_ID"] = strMRRowID;
                            dtMREData.Rows.Add(objMREDRow);
                        }
                    }
                }
                if (!blnSubmitFlag)
                {
                    return;
                }

                if (ViewState["PAPERTYPE"] != null)
                {
                    dtblPaperInfo = new DataTable();
                    dtblPaperInfo.Columns.Add("PAPERTYPE");
                    dtblPaperInfo.Columns.Add("PREVPASSENTERED");
                    dtblPaperInfo.Columns.Add("CURRENTPASSLOGINID");
                    DataRow drow = dtblPaperInfo.NewRow();
                    drow["PAPERTYPE"] = ViewState["PAPERTYPE"];
                    drow["PREVPASSENTERED"] = ViewState["PASSENTERED"];
                    drow["CURRENTPASSLOGINID"] = ViewState["LOGINID"];
                    dtblPaperInfo.Rows.Add(drow);
                    bool lblnOnGoingResubmit = false;
                    if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                    {
                        if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString() && ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Deleted.ToString())
                            lblnOnGoingResubmit = true;
                    }
                    if (!lblnOnGoingResubmit)
                    {
                        if (penumSubmitFlag != SubmitFlag.ChangeData)
                        {
                            if (!ViewState["PAPERTYPE"].ToString().Equals("SINGLE"))
                            {
                                if (ViewState["PASSENTERED"].ToString().Equals("O"))
                                {
                                    strSRETableNameSuffix = "_PASS";
                                    if (ViewState["MRTABLENAME"] != null)
                                        strMRETableNameSuffix = "_PASS";
                                }
                            }
                        }
                    }
                }
                objCRFHandler = new CRFHandler(dtSREMsgData);
                if (penumSubmitFlag != SubmitFlag.ChangeData)
                {
                    objCRFHandler.SubmitCRFData(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                ViewState["SECTIONID"].ToString(), strTableNamePrefix + ViewState["SECTIONNAME"].ToString() + strSRETableNameSuffix,
                                strMRETableName.Trim().Equals(string.Empty) ? strMRETableName : strMRETableName + strMRETableNameSuffix, dtSREData, dtSREMissingData, dtMREMissingData, dtMREData, penumSubmitFlag, ViewState["VISITTYPE"].ToString(),
                                ViewState["VERSIONID"].ToString(), false, dtblPaperInfo, ViewState["DEVICETYPE"].ToString(), ViewState["LOGINID"].ToString(), ViewState["FORMFLOW"].ToString(), txtVisitDate.Text, ViewState["SECTIONSTATUS"].ToString(), ViewState["SITETYPE"].ToString(), strEditRowID);

                }
                else
                {
                    string strChangeReason = Request["hdnChangeDataReason"].Replace("'", "''");
                    objCRFHandler.SubmitChangeData(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                ViewState["SECTIONID"].ToString(), strTableNamePrefix + ViewState["SECTIONNAME"].ToString() + strSRETableNameSuffix,
                                strMRETableName.Trim().Equals(string.Empty) ? strMRETableName : strMRETableName + strMRETableNameSuffix, dtSREData, dtMREData, dtSREMissingData, dtMREMissingData, ViewState["VERSIONID"].ToString(), strChangeReason, ViewState["DEVICETYPE"].ToString(),
                                 ViewState["LOGINID"].ToString(), ViewState["VISITTYPE"].ToString(), txtVisitDate.Text, ViewState["SITETYPE"].ToString(), strEditRowID);

                    //Updating the Section Status from Monitored to Unmonitored after changing the data. //bvelu, July 19th 2020.
                    IDbTransaction objTrans = null;
                    //, , , Convert.ToString(ViewState["FIELDID"]), ref strSectionMonitored, ref strFieldMonitored);
                    //objFldMgmt.UnMonitor(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["FIELDID"]), ViewState["LOGINID"].ToString(), ViewState["LANGUAGE"].ToString(), "SECTION", "Un-Monitored$#%$ Due To Change-Data", Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["RES_MSG_UNMONITORQUERYCOMMIT"]), objTrans);
                    //objCRFHandler.UnMonitorWhenChangeData(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), ViewState["LOGINID"].ToString(), ViewState["LANGUAGE"].ToString(), "Un-Monitored$#%$ Due To Change-Data", Convert.ToString(ViewState["VERSIONID"]), Convert.ToString(ViewState["RES_MSG_UNMONITORQUERYCOMMIT"]), objTrans);
                    objCRFHandler.UnMonitorWhenChangeData(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), ViewState["LOGINID"].ToString(), ViewState["LANGUAGE"].ToString(), "Un-Monitored$#%$ Due To Change-Data", Convert.ToString(ViewState["VERSIONID"]), "Unmonitored Due to Change-Data", objTrans);
                }

                #region Randamization changes Starts
                int lintRandomization = 0;
                string lstrSubjectStatus = string.Empty;
                if ((ViewState["SITETYPE"].ToString().Equals("E")))
                {
                    DBHelper objDBHelper = new DBHelper(strTrialName);
                    lintRandomization = Convert.ToInt32(objDBHelper.ExecuteScalar("SELECT COUNT(RNDMID) FROM RNDMPLAN"));
                    lstrSubjectStatus = Convert.ToString(objDBHelper.ExecuteScalar("SELECT SUBJECTSTATUS FROM CRFDATA WHERE CRFOBJECTID=" + Convert.ToString(ViewState["CRFOBJECTID"]))).ToUpper();
                    if (penumSubmitFlag == SubmitFlag.Submit)
                    {
                        //if the section is not in form flow then Randomize on planned section submit
                        if (ViewState["FORMFLOW"].ToString() == "0")
                        {
                            //Randomization Criteria
                            Randomization objRandom = new Randomization();
                            DataTable dtRandCriteria = objRandom.GetRandomCriteriaList(ViewState["TRIALNAME"].ToString());
                            string strRdnVisitID = string.Empty;
                            string strRdnSectionID = string.Empty;
                            string strRdnFieldID = string.Empty;
                            string strRdnFieldName = string.Empty;
                            string strRdnCodeValue = string.Empty;
                            string strRdnCodeName = string.Empty;
                            if (dtRandCriteria != null && dtRandCriteria.Rows.Count > 0)
                            {
                                strRdnVisitID = Convert.ToString(dtRandCriteria.Rows[0]["VISITID"]);
                                strRdnSectionID = Convert.ToString(dtRandCriteria.Rows[0]["SECTIONID"]);
                                strRdnFieldName = Convert.ToString(dtRandCriteria.Rows[0]["FIELDNAME"]);
                                strRdnCodeValue = Convert.ToString(dtRandCriteria.Rows[0]["CODEVALUE"]);
                                strRdnCodeName = Convert.ToString(dtRandCriteria.Rows[0]["CODELISTNAME"]);

                                strRdnFieldID = strRdnFieldName + strSectionID + strVisitID;
                                if ((ViewState["VISITID"] != null && Convert.ToString(ViewState["VISITID"]).Equals(strRdnVisitID)) && (ViewState["SECTIONID"] != null
                                    && Convert.ToString(ViewState["SECTIONID"]).Equals(strRdnSectionID)))
                                {
                                    if (strRdnCodeValue != "" && Request.Form[strRdnFieldID].Equals(strRdnCodeValue))
                                    {
                                        string strErrorMessage = string.Empty;
                                        if (true == objRandom.RandomizeSubject(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["CRFOBJECTID"].ToString()), ref strErrorMessage, ViewState["LANGUAGE"].ToString()))
                                        {
                                            AuditTrails objAudit = new AuditTrails();
                                            objAudit.LogCRFAuditTrails(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(), "", "", "", "", ViewState["VERSIONID"].ToString(), ViewState["LOGINID"].ToString(), "A", Session["DEVICETYPE"].ToString(), "", "", "RES_LBL_SUBRANDOM", "Subject Randomized", null, null);
                                        }
                                        else
                                        {
                                            if (!string.IsNullOrEmpty(strErrorMessage))
                                                MessageBox.Show(strErrorMessage);
                                            AuditTrails objAudit = new AuditTrails();
                                            objAudit.LogCRFAuditTrails(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(), "", "", "", "", ViewState["VERSIONID"].ToString(), ViewState["LOGINID"].ToString(), "A", Session["DEVICETYPE"].ToString(), "", "", "RES_LBL_SUBRANDOM", "Subject Randomized failed", null, null);
                                        }
                                    }

                                    Subject objSubject = new Subject();
                                    objSubject.EnrollRandomizedSubject(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["SITEID"]), Convert.ToString(ViewState["SUBJECTID"]), Convert.ToString(DateTime.Now), Convert.ToString(ViewState["VERSIONID"]));
                                }
                            }
                        }
                    }
                }
                #endregion
                if (ViewState["SITETYPE"].ToString().Equals("P") || lintRandomization == 0 || (lintRandomization > 0 && lstrSubjectStatus != "SCREENING"))
                    objSecMgmt.UpdateSubjectStatusBasedOnSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), null, null);
                Thread.Sleep(1000); // To fire queries
            }
            catch (Exception exSubmitData)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exSubmitData);
            }
            finally
            {
                //If delete row button pressed then save MRE and dont refresh the page here
                if (Request["hdnDelFlag"].Trim() == string.Empty)
                {
                    //string strURL = "SectionCRF.aspx?TRANID=CT100&VisitID=" + ViewState["VISITID"].ToString() + "&SectionID=" + ViewState["SECTIONID"].ToString();
                    string strURL = string.Empty;
                    if (penumSubmitFlag != SubmitFlag.ChangeData)
                    {
                        strURL = "SectionCRF.aspx?TRANID=CT100&IsSubmitted=1";
                    }
                    else
                    {
                        strURL = "SectionCRF.aspx?NavFlag=TREE&TRANID=CT100&IsSubmitted=1&VisitID=" + ViewState["VISITID"].ToString() + "&SectionID=" + ViewState["SECTIONID"].ToString();
                    }
                    if (!blnSubmitFlag)
                    {
                        strURL = "SectionCRF.aspx?TRANID=CT001";
                        //strURL = "SectionCRF.aspx?TRANID=CT001&VisitID=" + ViewState["VISITID"].ToString() + "&SectionID=" + ViewState["SECTIONID"].ToString();
                    }

                    if (!blnVisitWindow)
                    {
                        strURL = "SectionCRF.aspx?TRANID=CT003";
                        //strURL = "SectionCRF.aspx?TRANID=CT003&VisitID=" + ViewState["VISITID"].ToString() + "&SectionID=" + ViewState["SECTIONID"].ToString();
                    }

                    if (Convert.ToString(ViewState["REMEMBERPAGE"]).Equals("YES"))
                    {
                        if (Convert.ToString(ViewState["ISTABLEMRE"]).Equals("YES") && enumMRE == ShowMRE.OnlyMRE && blnSubmitFlag == true && blnVisitWindow == true)
                        {
                            UpdateCurrentPageForMRE();
                        }
                    }

                    Response.Redirect(strURL);
                }
            }
        }



        private bool CheckVisitWindowReached()
        {
            //changes related to taking out EnrollmentDate from CRF
            //bvelu, July 11th,2017.
            DataTable dtblVisitInfo = new DataTable();
            string strRemFieldID = string.Empty;
            string strRemVisitID = string.Empty;
            string strSQL = string.Empty;
            bool blnVisitWindow = false;
            try
            {
                if (ViewState["NOOFDAYSFROMENROLL"].ToString() == string.Empty)
                {
                    blnVisitWindow = true;
                }
                else
                {
                    VisitManagement objVisitMgmt = new VisitManagement();
                    objVisitMgmt.GetVisitInfoFromAllVisits(ViewState["TRIALNAME"].ToString(), ViewState["VISITID"].ToString(), ref dtblVisitInfo);
                    if (dtblVisitInfo.Rows.Count <= 0)
                    {
                        blnVisitWindow = true;
                        return blnVisitWindow;
                    }
                    strRemFieldID = Convert.ToString(dtblVisitInfo.Rows[0]["FIELDID"]);
                    strRemVisitID = Convert.ToString(dtblVisitInfo.Rows[0]["REMINDERVISITID"]);
                    double intNoOfDaysFromEnroll = Convert.ToDouble(ViewState["NOOFDAYSFROMENROLL"]);
                    double intVisitWindow = Convert.ToDouble(ViewState["VISITWINDOW"]);
                    if (intNoOfDaysFromEnroll > 0 && ViewState["ENROLLMENTDATE"].ToString() != null)
                    {
                        DateTime objDt = new DateTime();
                        if (strRemVisitID != "")
                        {
                            SectionManagement objSec = new SectionManagement();
                            FieldManagement objField = new FieldManagement();
                            DataTable dtblSREField = new DataTable();
                            string strSectionID = strRemFieldID.Substring(0, strRemFieldID.Length - 3);
                            string strFieldID = strRemFieldID.Substring(strRemFieldID.Length - 3);
                            string strVersionID = ViewState["VERSIONID"].ToString();
                            string strCRFObjectID = ViewState["CRFOBJECTID"].ToString();
                            objField.GetFieldInfoForFieldID(strTrialName, strSectionID, strVersionID, strFieldID, ref dtblSREField);
                            string strDBColumnName = dtblSREField.Rows[0]["COLUMNNAME"].ToString();
                            strEnrollmentDate = GetDataFromOtherSection(strTrialName, strCRFObjectID, strRemVisitID, strSectionID, 0, strDBColumnName, strFieldID, strVersionID);
                            if (strEnrollmentDate != "")
                            {
                                objDt = Convert.ToDateTime(strEnrollmentDate);
                                objDt = objDt.AddDays(intNoOfDaysFromEnroll);
                            }
                            else
                            {
                                objDt = Convert.ToDateTime(ViewState["ENROLLMENTDATE"]);
                                objDt = objDt.AddDays(intNoOfDaysFromEnroll);
                            }
                        }
                        else
                        {
                            objDt = Convert.ToDateTime(ViewState["ENROLLMENTDATE"]);
                            objDt = objDt.AddDays(intNoOfDaysFromEnroll);
                        }
                        if (intVisitWindow > 0)
                        {
                            if (objDt.AddDays(intVisitWindow).ToUniversalTime() <= DateTime.Now.ToUniversalTime() ||
                                objDt.AddDays(-intVisitWindow).ToUniversalTime() >= DateTime.Now.ToUniversalTime())
                            {
                                blnVisitWindow = false;
                            }
                            else
                                blnVisitWindow = true;
                        }
                        else
                        {
                            if (objDt.ToUniversalTime() > DateTime.Now.ToUniversalTime())
                            {
                                blnVisitWindow = false;
                            }
                            else
                                blnVisitWindow = true;
                        }
                    }
                    else
                        blnVisitWindow = true;
                }
                return blnVisitWindow;
            }
            catch (Exception ExCheckVisitWindowReached)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExCheckVisitWindowReached);
                return blnVisitWindow;
            }
        }

        private void ShowEnrollPage()
        {
            try
            {
                string strTranID = string.Empty;
                if (Request.QueryString["TRANID"] != null)
                    strTranID = Request.QueryString["TRANID"].ToString();

                if (ViewState["SUBJECTSTATUS"].ToString() == "S" && Request.QueryString["TRANID"] != null && (Request.QueryString["TRANID"] == "CT101" || Request.QueryString["TRANID"] == "CT100"))
                {
                    Response.Redirect("EnrollSubject.aspx?SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SITEID=" + ViewState["SITEID"].ToString(), false);
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            catch (Exception exShowEnrollPage)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exShowEnrollPage);
            }
        }

        private bool CheckTrackHeader()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                return objCRFHandler.IsTrackHeaderDefined(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VERSIONID"].ToString());
            }
            catch (Exception exCheckTrackHeader)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exCheckTrackHeader);
                return false;
            }
        }

        private bool CheckSectionReceived()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                return objCRFHandler.IsSectionsReceived(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
            }
            catch (Exception exCheckSectionReceived)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exCheckSectionReceived);
                return false;
            }
        }
        protected void cmdChangeData_Click(object sender, EventArgs e)
        {
            Query objQuery = new Query();
            string lstrQueryIDs = objQuery.GetAnsweredandApprovedQueriesForSubject(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), string.Empty, string.Empty);
            if (lstrQueryIDs != string.Empty)
            {
                strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_QURTOCOMMIT", ref strResourceDesc);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strResourceValue + lstrQueryIDs + "')", true);
                if (Convert.ToString(ViewState["ISTABLEMRE"]).Equals("YES") && enumMRE == ShowMRE.OnlyMRE && Convert.ToString(ViewState["REMEMBERPAGE"]).Equals("YES"))
                {
                    Session["CRFQRYIDSFORALRT"] = lstrQueryIDs;
                    Response.Redirect("SectionCRF.aspx?NavFlag=TREE&TRANID=CT004&VisitID=" + ViewState["VISITID"].ToString() + "&SectionID=" + ViewState["SECTIONID"].ToString());
                }
            }
            else
            {
                SubmitData(SubmitFlag.ChangeData);
            }
        }

        protected void cmdAddRow_Click(object sender, EventArgs e)
        {
            bool lblnNav = false;
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_ROWAFTERSUBMISSION", ref strResourceDesc);
                if (ViewState["VISITTYPE"].ToString() != VisitType.Ongoing.ToString() &&
                    (ViewState["SECTIONSTATUS"].ToString() == SectionStatus.SignatureRequired.ToString() ||
                    ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Submitted.ToString())
                   )
                {

                    if (Convert.ToString(ViewState["ISTABLEMRE"]).Equals("YES") && enumMRE == ShowMRE.OnlyMRE && Convert.ToString(ViewState["REMEMBERPAGE"]).Equals("YES"))
                    {
                        objCRFHandler.AddRowAfterSubmitWithUpdateCurrPage(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(),
                                                    ViewState["LOGINID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                    ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(),
                                                    ViewState["VERSIONID"].ToString(),
                                                    ViewState["DEVICETYPE"].ToString(), ViewState["MRTABLENAME"].ToString(), intRecPerPage, strResourceValue);
                    }
                    else
                    {
                        objCRFHandler.AddRowAfterSubmit(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(),
                                                    ViewState["LOGINID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                    ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(),
                                                    ViewState["VERSIONID"].ToString(),
                                                    ViewState["DEVICETYPE"].ToString(), ViewState["MRTABLENAME"].ToString(), strResourceValue);
                    }

                }
                lblnNav = true;
            }
            catch (Exception exAddRow)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exAddRow);
            }
            if (lblnNav)
                Response.Redirect("SectionCRF.aspx");
        }

        protected void cmdSearchMR_Click(object sender, EventArgs e)
        {
            try
            {
                FieldManagement objFldMgmt = new FieldManagement();
                DataTable dtblFieldList = new DataTable();
                string strSearchFieldName = string.Empty;
                string strSearchString = string.Empty;
                string strTempSearchValue = string.Empty;
                string strEnteredSearchValues = string.Empty;

                objFldMgmt.GetMREFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref dtblFieldList);
                for (int iter = 0; iter < dtblFieldList.Rows.Count; iter++)
                {
                    strSearchFieldName = "Search_" + dtblFieldList.Rows[iter]["COLUMNID"].ToString();
                    if (Request[strSearchFieldName] != null)
                    {
                        if (Request[strSearchFieldName].ToString().Trim() != string.Empty)
                        {
                            strEnteredSearchValues += Request[strSearchFieldName].ToString() + "|";
                            strTempSearchValue = Request[strSearchFieldName].ToString().Trim().Replace("'", "''");
                            strTempSearchValue = strTempSearchValue.Replace("*", "%");
                            if (dtblFieldList.Rows[iter]["COLUMNCODELISTNAME"].ToString().ToUpper() != "NONE")
                            {
                                objFldMgmt.GetDecodedValue(ViewState["TRIALNAME"].ToString(), dtblFieldList.Rows[iter]["COLUMNCODELISTNAME"].ToString(), ref strTempSearchValue);
                            }
                            if (dtblFieldList.Rows[iter]["COLUMNDATATYPE"].Equals("K"))
                            {
                                DataRow[] drowColl = dtblFieldList.Select("COLUMNDATATYPE = 'K' AND COLUMNCODELISTNAME ='" + dtblFieldList.Rows[iter]["COLUMNCODELISTNAME"].ToString() + "'");
                                foreach (DataRow drow in drowColl)
                                {
                                    strSearchString += " AND " + drow["COLUMNNAME"].ToString() + " LIKE '" + strTempSearchValue + "' ";
                                }
                            }
                            else
                                strSearchString += " AND " + dtblFieldList.Rows[iter]["COLUMNNAME"].ToString() + " LIKE '" + strTempSearchValue + "' ";


                        }
                    }
                }
                Session["CRFSEARCHCRITERIA"] = strSearchString + "~" + strEnteredSearchValues;
                if (ViewState["CURRENTPAGE"] != null)
                    LoadMRE(Convert.ToInt32(ViewState["CURRENTPAGE"]));

                if (ViewState["TOTALROWS"] != null)
                {
                    if (Convert.ToInt32(ViewState["TOTALROWS"]) == 0)
                    {
                        Session.Remove("CRFSEARCHCRITERIA");
                        Server.Transfer("SectionCRF.aspx?TRANID=CT002");
                    }
                }

            }
            catch (Exception ExSearchClick)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExSearchClick);
            }
        }

        protected void cmdResetMR_Click(object sender, EventArgs e)
        {
            bool lblnNav = false;
            try
            {
                if (Session["CRFSEARCHCRITERIA"] != null)
                {
                    Session.Remove("CRFSEARCHCRITERIA");
                }
                lblnNav = true;
            }
            catch (Exception ExResetClick)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExResetClick);
            }
            if (lblnNav)
                Server.Transfer("SectionCRF.aspx");
        }

        protected void cmdDeleteRow_Click(object sender, EventArgs e)
        {
            bool lblnNav = false;
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                string strTempMRTableName = string.Empty;

                if (Request["hdnRowsToDelete"] != null)
                {
                    string strRowsToDelete = Request["hdnRowsToDelete"].Trim().TrimEnd(',');

                    if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Deleted.ToString() && ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString())
                    {
                        if (Request["hdnRowsToDelete"].Trim() != "")
                        {
                            string strDelReason = Request["hdnDelReason"].Trim().Replace("'", "''");
                            if (Convert.ToString(ViewState["ISTABLEMRE"]).Equals("YES") && enumMRE == ShowMRE.OnlyMRE && Convert.ToString(ViewState["REMEMBERPAGE"]).Equals("YES"))
                            {
                                objCRFHandler.DeleteRowWithUpdateCurrPage(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                                                    ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                    ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ViewState["MRTABLENAME"].ToString(),
                                                    strRowsToDelete, strDelReason, intRecPerPage, Convert.ToInt32(ViewState["OldCurrPage"]), ViewState["SECTIONSTATUS"].ToString());
                            }
                            else
                            {
                                objCRFHandler.DeleteRow(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                                                    ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                    ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ViewState["MRTABLENAME"].ToString(),
                                                    strRowsToDelete, strDelReason, ViewState["SECTIONSTATUS"].ToString());
                            }
                        }
                    }
                    else
                    {
                        strTempMRTableName = ViewState["MRTABLENAME"].ToString();

                        if (ViewState["PASSENTERED"] != null)
                            if (ViewState["PASSENTERED"].ToString().Equals("O"))
                                strTempMRTableName += "_PASS";

                        ViewState["ROWSTODELETE"] = strRowsToDelete;
                        SubmitData(SubmitFlag.Save);
                        objCRFHandler.DeleteRowBeforeSubmit(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                ViewState["SECTIONID"].ToString(), strTempMRTableName, strRowsToDelete);
                    }
                }
                lblnNav = true;
            }
            catch (Exception ExResetClick)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ExResetClick);
            }
            if (lblnNav)
                Server.Transfer("SectionCRF.aspx?TRANID=CT100");
        }

        protected void cmdTableView_Click(object sender, EventArgs e)
        {
            Server.Transfer("SectionCRF.aspx?TRANID=CT100");
        }

        protected void cmdQueries_Click(object sender, EventArgs e)
        {
            try
            {
                if (Convert.ToString(ViewState["REMEMBERPAGE"]).Equals("YES") && Convert.ToString(ViewState["ISTABLEMRE"]).Equals("YES") && enumMRE == ShowMRE.OnlyMRE)
                {
                    Server.Transfer(@"~\Queries\\QueryList.aspx?FROMPAGE=CRF&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VISITID=" +
                                "" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString() + "&TABLEPGNO=" + ViewState["OldCurrPage"].ToString());
                }
                else
                {
                    Server.Transfer(@"~\Queries\\QueryList.aspx?FROMPAGE=CRF&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VISITID=" +
                                "" + ViewState["VISITID"].ToString() + "&SECTIONID=" + ViewState["SECTIONID"].ToString());
                }
            }
            catch (System.Threading.ThreadAbortException)
            { }
            catch (Exception ex)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ex);
            }


        }

        //Show aggregate fields
        private void ShowAggregateFormulas()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                DataTable dtblAggFormulas = new DataTable();
                objCRFHandler.GetAllAggregateFormulas(ViewState["TRIALNAME"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(),
                                                      ViewState["VERSIONID"].ToString(), ref dtblAggFormulas);

                if (dtblAggFormulas.Rows.Count > 0)
                {
                    pnlAggFormula.Visible = true;
                    DrawAggregateFields(dtblAggFormulas);
                }

            }
            catch (Exception exShowAggregateFormulas)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exShowAggregateFormulas);
            }
        }

        //Draw Aggregate Fields
        private void DrawAggregateFields(DataTable pdtblAggFormulas)
        {
            try
            {
                Table objTbl = new Table();
                foreach (DataRow drow in pdtblAggFormulas.Rows)
                {
                    TableRow tr = new TableRow();
                    TableCell tdLabel = new TableCell();
                    TableCell tdField = new TableCell();
                    string strFieldName = drow["FIELDNAME"].ToString() + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString();
                    tdLabel.Attributes.Add("class", "Headerfont");
                    tdLabel.Text = drow["LABEL"].ToString();
                    tdField.Text = "<input type='text' readonly id='" + strFieldName + "' name='" + strFieldName + "'/>";
                    tr.Cells.Add(tdLabel);
                    tr.Cells.Add(tdField);
                    objTbl.Rows.Add(tr);
                }
                pnlAggFormula.Controls.Add(objTbl);
            }
            catch (Exception exDrawAggregateFields)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), exDrawAggregateFields);
            }
        }

        protected void cmdSavePref_Click(object sender, EventArgs e)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                string strHideCols = Request["hinhHideCols"];
                strHideCols = strHideCols.TrimEnd(',');
                objCRFHandler.UpdateUserPref(ViewState["TRIALNAME"].ToString(), ViewState["LOGINID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(),
                                             strHideCols);
                if (ViewState["CURRENTPAGE"] != null)
                    LoadMRE(Convert.ToInt32(ViewState["CURRENTPAGE"]));
            }
            catch (Exception excmdSavePrefClick)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), excmdSavePrefClick);
            }
        }
        protected void cmdRevoke_Click(object sender, EventArgs e)
        {
            int lintResult = 0;
            try
            {
                lintResult = Subject.RevokeForceCompleteStatus(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]),
                             Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["LANGUAGE"]), Convert.ToString(ViewState["DEVICETYPE"]), Convert.ToString(ViewState["LOGINID"]));
                if (lintResult > 0)
                    Response.Redirect("SectionCRF.aspx?TRANID=CT101&NavFlag=TREE&VisitID=" + Convert.ToString(ViewState["VISITID"]) + "&SectionID=" + Convert.ToString(ViewState["SECTIONID"]) + "", false);

            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        #region rememberpage changes
        private void UpdateCurrentPageForMRE()
        {
            IDbTransaction objTrans = null;
            IDbConnection objConn = null;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                objSecMgmt.UpdateCurrentPage(strTrialName, Convert.ToString(ViewState["OldCurrPage"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), objDBHelper, objTrans);
            }
            catch (Exception ex)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ex);
            }

        }

        private int GetCurrentPageForMRE()
        {
            int lintCurrentPage = 0;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                objSecMgmt.GetCurrentPage(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), Convert.ToString(ViewState["SECTIONID"]), ref lintCurrentPage);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ex);
            }
            return lintCurrentPage;

        }

        private bool IsTableMRE()
        {
            bool lblnReturn = false;
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                lblnReturn = objSecMgmt.IsTableMREType(strTrialName, Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["VERSIONID"]));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(ViewState["TRIALNAME"].ToString(), ex);
            }
            return lblnReturn;

        }
        #endregion rememberpage changes
    }

}