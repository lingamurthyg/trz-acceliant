/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : EPRO
File Name : SectionCRF.aspx.cs
Type : Business Object 
Description : This class is helps to perform CRF related operations.
Author : Gowrishankar S
Copyright : Trianz
Current Version : 0.00
Created on : 17-Oct-2013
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
using Acceliant.Epro.Presenters;
using Acceliant.Epro.Gateways;
using Acceliant.Epro.Contracts;
using Acceliant.Domain.Epro.Entities;
using EProCommonLib;

namespace Acceliant.EPRO.CRF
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
        public string strShowUIRule = string.Empty;
        public string strHTMLMRSRTableName = string.Empty;
        public string strHTMLMRTableName = string.Empty;
        public string strGlobalUpdateMessage = string.Empty;
        public string lstrFieldInfo = string.Empty;
        public string lstrFieldValues = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = "Default";
            if (Convert.ToString(Session["DeviceType"]) == "Mobile")
            {
                Page.MasterPageFile = "~\\Mobile\\MobilePage.master";
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            string strVersionID = string.Empty;
            string strSiteID = string.Empty;
            string strSubjectStatus = string.Empty;
            string strSubjectInitials = string.Empty;
            string strSubjectID = string.Empty;
            try
            {
                ViewState["MRFixed"] = "0";
                //Initialize viewstate information
                Initialize();
                //Read ShowMREAsSRE from config file.
                SetConfigData();
                //Setting pagination
                SetPagination();
                if (!IsPostBack)
                {
                    if (Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0")
                        ViewState["SRECOMPLETED"] = "Y";
                    else
                        ViewState["SRECOMPLETED"] = "N";
                    GetSubjectInfo(ref strVersionID, ref strSiteID, ref strSubjectStatus, ref strSubjectInitials, ref strSubjectID);
                    ViewState["VERSIONID"] = strVersionID;
                    ViewState["SITEID"] = strSiteID;
                    ViewState["SUBJECTSTATUS"] = strSubjectStatus;
                    ViewState["SUBJECTINITIALS"] = strSubjectInitials;
                    ViewState["SUBJECTID"] = strSubjectID;

                    ViewState["SECTIONTYPE"] = GetSectionType();

                    if (ViewState["SECTIONTYPE"].ToString() != SectionType.PUREMRE.ToString())
                    {
                        DataTable ldtblFieldList = new DataTable();
                        FieldManagement objField = new FieldManagement();
                        objField.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref ldtblFieldList, null);
                        ViewState["FieldList"] = ldtblFieldList;
                    }
                    ViewState["StartQuesNo"] = "0";
                    ViewState["EndQuesNo"] = "0";
                    ShowSectionInformation();
                }
                //Checking transaction id to show alert
                CheckTranID(Request.QueryString["TRANID"]);

            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exPageLoad);
            }
        }

        #region "User defined functions"

        private void ShowSectionInformation()
        {
            string strVersionID = string.Empty;
            string strSiteID = string.Empty;
            string strLastVisitID = string.Empty;
            string strLastSectionID = string.Empty;
            string strSubjectStatus = string.Empty;
            string strSectionStatus = string.Empty;
            string strSubjectInitials = string.Empty;
            string strSubjectID = string.Empty;
            string strVisitName = string.Empty;
            string strNoOfDaysFromEnroll = string.Empty;
            int intCurrentSec = 1;
            string strShowMREasSRE = string.Empty;
            try
            {
                ViewState["DISAPPEARSRE"] = "0";
                //Getting subject information
                GetSubjectInfo(ref strVersionID, ref strSiteID, ref strSubjectStatus, ref strSubjectInitials, ref strSubjectID);
                ViewState["VERSIONID"] = strVersionID;
                ViewState["SITEID"] = strSiteID;
                ViewState["SUBJECTSTATUS"] = strSubjectStatus;
                ViewState["SUBJECTINITIALS"] = strSubjectInitials;
                ViewState["SUBJECTID"] = strSubjectID;
                SectionManagement objSection = new SectionManagement();
                ViewState["SECTIONNAME"] = objSection.GetSectionNameForSectionID(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["SECTIONID"]), strVersionID);
                //Getting site type
                ViewState["SITETYPE"] = GetSiteType(ViewState["SITEID"].ToString());
                //Get and set last visited sectionid and visitid
                SetLastVisitSection();
                //Getting Formflow info
                if (ViewState["SITETYPE"].ToString().Equals("E"))
                {
                    ViewState["FORMFLOW"] = GetFormFlowInfo();
                }
                //Getting visitname
                GetVisitInfoForVisitID(ref strVisitName, ref strNoOfDaysFromEnroll);
                ViewState["VISITNAME"] = strVisitName;
                ViewState["NOOFDAYSFROMENROLL"] = strNoOfDaysFromEnroll;
                //Getting Section Status
                SetSectionStatus(ref strSectionStatus, ref intCurrentSec);
                ViewState["SECTIONSTATUS"] = strSectionStatus;
                ViewState["ISCURRENT"] = intCurrentSec;
                //Transform SRE XML and XSL
                if (Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0")
                {
                    TransformSREXML();    
                }
                else
                {
                    if (Convert.ToString(ViewState["SRECOMPLETED"]) != "Y")
                        if (ViewState["SECTIONTYPE"].ToString() != SectionType.PUREMRE.ToString())
                            ShowPrevNext('N');
                }
                strShowUIRule = "0";
                if (Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0")
                    strShowUIRule = "1";
                else
                    strShowUIRule = "0";
                //Getting Section type
                ViewState["SECTIONTYPE"] = GetSectionType();
                //Getting Visit type
                ViewState["VISITTYPE"] = GetVisitType(ViewState["SECTIONSTATUS"].ToString());
                //Getting privileges to show hide controls
                DataRow[] drowcoll = GetPrivileges().Select(" SUBGROUPID IN (201,202) ");
                //Transform MRE XML and XSL
                if (ViewState["SECTIONTYPE"].ToString() != SectionType.SRE.ToString())
                {
                    //Load MRE table
                    if ((Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0") || ViewState["SECTIONTYPE"].ToString() == SectionType.PUREMRE.ToString())
                    {
                        if (ViewState["SECTIONTYPE"].ToString() != SectionType.PUREMRE.ToString())
                            TransformSREXML();    
                        LoadMRE(intCurrentPage);
                        ViewState["CURRENTPAGE"] = intCurrentPage;
                    }
                    else
                    {
                            if (Convert.ToString(ViewState["SRECOMPLETED"]) == "Y")
                            {
                                ViewState["DISAPPEARSRE"] = "1";
                                TransformSREXML();    
                                LoadMRE(intCurrentPage);
                                ViewState["CURRENTPAGE"] = intCurrentPage;
                            }
                    }
                }

                //Setting section level lock, attachment and notes icons
                SetImages(ViewState["SECTIONSTATUS"].ToString(), drowcoll);
                //Set globalization Resource values 
                Localization();
                //Show hide controls based on privileges and section status
                ShowHideControls(drowcoll);
                //Set button onclick attributes
                SetButtonAttributes();
            }
            catch (Exception ExShowSectionInformation)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExShowSectionInformation);
            }
        }

        private void ShowPrevNext(char pchrType)
        {
            try
            {
                lblMessage.Text = string.Empty;
                if (pchrType == 'N')
                    ShowNext();
                else
                    ShowPrev();
            }
            catch (Exception ExShowPrevNext)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExShowPrevNext);
            }
        }

        private void ShowNext()
        {
            try
            {
                int lintStartNo = Convert.ToInt32(ViewState["StartQuesNo"]);
                int lintEndNo = Convert.ToInt32(ViewState["EndQuesNo"]);
                if (lintEndNo == 0)
                {
                    lintStartNo = 0;
                    lintEndNo = lintStartNo + Convert.ToInt32(Session["NoOfQuestions"]);
                }
                else
                {
                    lintStartNo = lintStartNo + Convert.ToInt32(Session["NoOfQuestions"]);
                    lintEndNo = lintStartNo + Convert.ToInt32(Session["NoOfQuestions"]);
                }
                DataTable ldtblFieldList = new DataTable();
                ldtblFieldList = (DataTable)ViewState["FieldList"];
                if (Convert.ToString(ViewState["SRECOMPLETED"]) == "Y")
                {
                    cmdPrev.Visible = false;
                    cmdNext.Visible = false;
                    cmdSave.Visible = true;
                    cmdSubmit.Visible = true;
                    cmdCancel.Visible = true;
                    ShowSectionInformation();
                    ViewState["SelectedFields"] = string.Empty;
                }
                else
                {
                    ShowPageFields(lintStartNo, lintEndNo);
                }
            }
            catch (Exception ExShowNext)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExShowNext);
            }
        }

        private void ShowPrev()
        {
            try
            {
                int lintStartNo = Convert.ToInt32(ViewState["StartQuesNo"]);
                int lintEndNo = Convert.ToInt32(ViewState["EndQuesNo"]);
                lintStartNo = lintStartNo - Convert.ToInt32(Session["NoOfQuestions"]);
                lintEndNo = lintStartNo + Convert.ToInt32(Session["NoOfQuestions"]);
                if (lintStartNo < 0)
                {
                    lintStartNo = 0;
                    lintEndNo = Convert.ToInt32(Session["NoOfQuestions"]);
                }
                ShowPageFields(lintStartNo, lintEndNo);
            }
            catch (Exception ExShowPrev)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExShowPrev);
            }
        }
        private void ShowPageFields(int pintStartNo, int pintEndNo)
        {
            try
            {
                ViewState["StartQuesNo"] = pintStartNo.ToString();
                ViewState["EndQuesNo"] = pintEndNo.ToString();
                DataTable ldtblFieldList = new DataTable();
                ldtblFieldList = (DataTable)ViewState["FieldList"];
                cmdPrev.Visible = true;
                cmdNext.Visible = true;
                if (pintStartNo <= 0)
                    cmdPrev.Visible = false;
                if (pintEndNo >= (ldtblFieldList.Rows.Count))
                {
                    pintEndNo = ldtblFieldList.Rows.Count;
                    if (ViewState["SECTIONTYPE"].ToString() != SectionType.SRE.ToString())
                    {
                        ViewState["SRECOMPLETED"] = "Y";
                        cmdNext.Visible = true;
                    }
                    else
                        cmdNext.Visible = false;
                }
                string lstrFieldIDs = string.Empty;
                string lstrFieldNames = string.Empty;
                string lstrFields = string.Empty;
                
                for (int lintLoop = pintStartNo; lintLoop < pintEndNo; lintLoop++)
                {
                    lstrFieldIDs = lstrFieldIDs + Convert.ToString(ldtblFieldList.Rows[lintLoop]["FIELDID"]) + ",";
                    lstrFieldNames = lstrFieldNames + Convert.ToString(ldtblFieldList.Rows[lintLoop]["FIELDNAME"]) + ",";
                }
                lstrFieldIDs = lstrFieldIDs.Trim().TrimEnd(',');
                lstrFieldNames = lstrFieldNames.Trim().TrimEnd(',');
                ViewState["SelectedFields"] = lstrFieldIDs;
                TransformSREXML();
            }
            catch (Exception ExShowPageFields)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExShowPageFields);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exGetDataFromConfigFile);
            }
        }
        private void SetButtonAttributes()
        {
            string strMRHTMLTableName = string.Empty;
            string strEditRowID = string.Empty;
            string strDelMessage = string.Empty;
            int intMREPresent = 0;
            int intMRFixed = 0;

            try
            {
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
                        intMRFixed = 1;
                    }
                }
                ViewState["MRFixed"] = Convert.ToString(intMRFixed);
                //Get messages from resource file
                strDelMessage = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_MRDLTEROW_SELROW", ref strResourceDesc);
                //Default button attributes
                cmdSave.Attributes.Add("onclick", "return SubmitData('" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "', " + intMREPresent + ",'" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "','" + ViewState["SITETYPE"].ToString() + "','" + strEditRowID + "'," + intMRFixed + ")");
                cmdSubmit.Attributes.Add("onclick", "return SubmitData('" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "', " + intMREPresent + ",'" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "','" + ViewState["SITETYPE"].ToString() + "','" + strEditRowID + "'," + intMRFixed + ")");
                cmdSREView.Attributes.Add("onclick", "return ShowHideMRE('" + pnlMRESRE.ClientID + "','" + pnlMRE.ClientID + "','" + ViewState["VISITID"].ToString() + "')");
                cmdAddRowSR.Attributes.Add("onclick", "return AddRowMRSR('" + strHTMLMRTableName + "','" + strHTMLMRSRTableName + "')");
                //Get messages from resource file
                strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_INVALIDSEARCHCRITERIA", ref strResourceDesc);
                cmdSearchMR.Attributes.Add("onclick", "return SearchData('" + strHTMLMRTableName + "','" + strResourceValue + "')");
                cmdTableView.Attributes.Add("onclick", "return ShowHideMRE('" + pnlMRE.ClientID + "','" + pnlMRESRE.ClientID + "','" + ViewState["VISITID"].ToString() + "')");
                cmdResetSR.Attributes.Add("onclick", "return ResetTableValues('" + strHTMLMRSRTableName + "')");
                cmdAddRowMR.Attributes.Add("onclick", "return AddRowMR('" + strHTMLMRTableName + "')");
                cmdDeleteRow.Attributes.Add("onclick", "return DeleteRow('" + strHTMLMRTableName + "','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + cmdDeleteRow.ClientID + "', 0,'" + strDelMessage + "')");
                //if deleted view 
                //Esign
                if (ViewState["ESIGSTATUS"] != null)
                {
                    string strESigStatus = string.Empty;
                    if (ViewState["ESIGSTATUS"].ToString() == "SD")
                    {
                        strESigStatus = "Revoke";
                    }
                    else
                        strESigStatus = "Sign";
                }

                //if site type "P" and the same user is enter the same pass
                if (ViewState["SITETYPE"].ToString().Equals("P"))
                {
                    if (ViewState["PASSENTEREDLOGINID"].ToString() == ViewState["LOGINID"].ToString())
                    {
                        strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MSG_SAMEUSERCANNOTSUBMITSECONDTIME", ref strResourceDesc);
                        cmdSubmit.Attributes.Add("onclick", "return ShowAlert('" + strResourceValue + "')");
                    }
                }

                if (strEditRowID != string.Empty)
                {
                    cmdTableView.Attributes.Add("onclick", "return true;");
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
                    cmdDeleteRow.Attributes.Add("onclick", "return DeleteRow('" + strHTMLMRTableName + "','" + ViewState["CRFOBJECTID"].ToString() + "','" + ViewState["VISITID"].ToString() + "','" + ViewState["SECTIONID"].ToString() + "','" + cmdDeleteRow.ClientID + "',1,'" + strDelMessage + "')");
                }

                string strLockStatus = ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Locked.ToString() ? "L" : "U";
            }
            catch (Exception ExSetButtonAttributes)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExSetButtonAttributes);
            }
        }

        private void SetLastVisitSection()
        {
            string strLastVisitID = string.Empty;
            string strLastSectionID = string.Empty;
            string strVisitStatus = string.Empty;
            try
            {
                VisitManagement objVisits = new VisitManagement();
                if (ViewState["DELETEDVIEW"].ToString() == "Y")
                {

                    DataTable objDTVisits = objVisits.GetVisitSectionList(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                                            ViewState["SITETYPE"].ToString(), ViewState["DELETEDVIEW"].ToString(), Convert.ToInt32(ViewState["ROLEID"]));
                    if (objDTVisits.Rows.Count > 0)
                    {
                        ViewState["VISITID"] = objDTVisits.Rows[0]["VISITID"].ToString();
                        ViewState["SECTIONID"] = objDTVisits.Rows[0]["SECTIONID"].ToString();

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

                objVisits.GetVisitStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ref strVisitStatus);
                ViewState["VISITSTATUS"] = strVisitStatus;
            }
            catch (Exception ExSetLastVisitSection)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExSetLastVisitSection);
            }
        }

        private void SetPagination()
        {
            DelMethodWithParam delParam = new DelMethodWithParam(LoadMRE);
            this.ctlCustomPaging.PageMethodWithParamRef = delParam;
            ctlCustomPaging.intRecPerPage = intRecPerPage;
            ViewState["intCurrentPage"] = intCurrentPage;
        }

        private void SetCurrentPage(int pIntCurrentPage)
        {
            intCurrentPage = pIntCurrentPage;
            ViewState["intCurrentPage"] = intCurrentPage;
            ctlCustomPaging.intCurrentPage = pIntCurrentPage;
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

                //Set Current Page
                SetCurrentPage(pIntCurrentPage);

                //Getting MR type and fixed rows
                GetMRTypeAndFixedRows(ref strMRType, ref strNoOfRows);
                ViewState["MRETYPE"] = strMRType;
                ViewState["NOOFROWS"] = strNoOfRows;

                //Setting MREasSRE for PUREMRE sections
                //if (ViewState["SECTIONTYPE"].ToString() == SectionType.PUREMRE.ToString())
                //    enumMRE = ShowMRE.MREasSRE;

                //If deleted view then show it in MRE format. 
                if (ViewState["DELETEDVIEW"].ToString() == "Y")
                {
                    enumMRE = ShowMRE.OnlyMRE;
                }

                //Transform MRE xml
                TransformMREXML("MR", xmlMRECRF, enumMRE, strEditRowID, pIntCurrentPage, ref strMRTableName);
                ViewState["MRTABLENAME"] = strMRTableName;
                pnlMRE.Visible = true;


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
                        pnlMRESRE.Style.Add("display", "block");
                        pnlMRE.Style.Add("display", "none");
                    }
                    else
                    {
                        pnlMRE.Style.Add("display", "block");
                        pnlMRESRE.Style.Add("display", "none");
                    }
                    if (ViewState["MRETYPE"].ToString() == MREType.DefinedSeries.ToString())
                    {
                        pnlMRESRE.Style.Add("display", "block");
                        pnlMRE.Style.Add("display", "none");
                    }
                }
                CRFHandler objCRF = new CRFHandler();
                objCRF.GetDefaultMRValue(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONNAME"].ToString(), ViewState["VERSIONID"].ToString(), ref lstrFieldInfo, ref lstrFieldValues);
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "GetDefaultTableValues('" + lstrFieldInfo + "','" + lstrFieldValues + "')", true);
            }
            catch (Exception exLoadMRE)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exLoadMRE);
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
                }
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exGetFormFlowInfo);
                return null;
            }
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exGetFormFlowInfo);
                return 0;
            }
        }

        private string GetSiteType(string pstrSiteID)
        {
            try
            {
                Site objSite = new Site();
                DataTable dtblSite = objSite.GetSiteInfo(ViewState["TRIALNAME"].ToString(), pstrSiteID);
                return dtblSite.Rows[0]["SITETYPE"].ToString();
            }
            catch (Exception exGetSiteType)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exGetSiteType);
                return null;
            }
        }

        private void SetImages(string pstrSectionStatus, DataRow[] pdrowcoll)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strLockStatus = string.Empty;
                int intNotesCount = 0;
                int intAttachCount = 0;

                objSecMgmt.GetLockStatus(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref strLockStatus);
                objSecMgmt.GetNotesAttachementInfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ref intNotesCount, ref intAttachCount);

            }
            catch (Exception exSetImages)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exSetImages);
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
                string strSiteType = ViewState["SITETYPE"].ToString();
                string strSecStatus = ViewState["SECTIONSTATUS"].ToString();
                Query objQuery = new Query();
                SectionManagement objSecMgmt = new SectionManagement();
                if (ViewState["SUBJECTSTATUS"].ToString() == "T")
                    strSecStatus = "TERMINATED";
                if (ViewState["VISITSTATUS"].ToString() == VisitStatus.Cancelled.ToString())
                    strSecStatus = "CANCELLED";

                if (ViewState["SITETYPE"].ToString() == "P")
                {
                    if (strSecStatus == SectionStatus.Submitted.ToString())
                    {
                        blnAdjPresent = objSecMgmt.IsAdjPresentForSection(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                            ViewState["SECTIONID"].ToString(),null,null);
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
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        //cmdAddRowMR.Visible = true;
                        pnlPaging.Visible = true;
                        if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            cmdSubmit.Visible = true;
                            cmdSREView.Visible = true;
                            cmdTableView.Visible = true;
                            cmdResetSR.Visible = true;
                            cmdAddRowSR.Visible = true;
                            cmdAddRowMR.Visible = true;
                            //cmdDeleteRow.Visible = true;
                            cmdSearchMR.Visible = true;
                            cmdResetMR.Visible = true;
                        }
                        if (enumMRE == ShowMRE.MREasSRE && ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "MONITORED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = false;
                        cmdDeleteRow.Visible = false;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        cmdAddRowMR.Visible = false;
                        break;

                    case "LOCKED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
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

                    case "CANCELLED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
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
                        cmdSearchMR.Visible = true;
                        cmdResetMR.Visible = true;
                        cmdAddRowMR.Visible = true;
                        //cmdDeleteRow.Visible = true;
                        cmdSREView.Visible = false;
                        cmdTableView.Visible = false;
                        cmdResetSR.Visible = false;
                        cmdAddRowSR.Visible = false;
                        pnlPaging.Visible = true;
                        if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            cmdSubmit.Visible = true;
                            cmdSREView.Visible = true;
                            cmdTableView.Visible = true;
                            cmdResetSR.Visible = true;
                            cmdAddRowSR.Visible = true;
                        }

                        if (objQuery.IsOpenQueryExist(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                            ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["SITETYPE"].ToString())
                          )
                        {
                            //cmdSign.Visible = false;
                        }
                        if (enumMRE == ShowMRE.MREasSRE && ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "INCOMPLETE":
                        cmdSave.Visible = true;
                        cmdSubmit.Visible = true;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = true;
                        //cmdDeleteRow.Visible = true;
                        cmdSREView.Visible = true;
                        cmdTableView.Visible = true;
                        cmdResetSR.Visible = true;
                        cmdAddRowSR.Visible = true;
                        pnlPaging.Visible = false;
                        if (enumMRE == ShowMRE.MREasSRE)
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "DELETED":
                        cmdSave.Visible = true;
                        cmdSubmit.Visible = true;
                        cmdSearchMR.Visible = false;
                        cmdResetMR.Visible = false;
                        cmdAddRowMR.Visible = true;
                        //cmdDeleteRow.Visible = true;
                        cmdSREView.Visible = true;
                        cmdTableView.Visible = true;
                        cmdResetSR.Visible = true;
                        cmdAddRowSR.Visible = true;
                        pnlPaging.Visible = false;
                        if (enumMRE == ShowMRE.MREasSRE)
                        {
                            cmdAddRowMR.Visible = false;
                        }
                        break;

                    case "TERMINATED":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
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

                    case "DELETEDVIEW":
                        cmdSave.Visible = false;
                        cmdSubmit.Visible = false;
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
                cmdDeleteRow.Visible = false;
                if (Convert.ToString(ViewState["SecStatusToDisp"]) == "I" || Convert.ToString(ViewState["SecStatusToDisp"]) == "C")
                {
                    lblStatusVal.Text = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_LBL_COMPLETED", ref strResourceDesc);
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
                        break;
                    case "P":
                        string strOpenURL = "ShowPopup(750,500,'CRFHeader.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() +
                                            "&VISITID=" + ViewState["VISITID"].ToString() +
                                            "&SECTIONID=" + ViewState["SECTIONID"].ToString() +
                                            "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "');";

                        if (strSecStatus.ToUpper() == "INCOMPLETE" || strSecStatus.ToUpper() == "DELETED")
                        {
                            if (ViewState["PASSENTEREDLOGINID"].ToString() != ViewState["LOGINID"].ToString())
                            {
                                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", strOpenURL, true);
                            }
                        }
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
                            ShowEnrollPage();
                    }

                    if (intPermission == 1)
                        continue;

                    switch (strPrivilegeID)
                    {
                        case "2103":
                            cmdSave.Visible = false;
                            cmdSubmit.Visible = false;
                            break;
                        case "2112":
                            break;
                    }
                }
            }
            catch (Exception exShowHideControls)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exShowHideControls);
            }
        }


        private void GetVisitInfoForVisitID(ref string pstrVisitName, ref string pstrNoOfDaysFromEnroll)
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                DataTable dtblVisitInfo = new DataTable();
                objVisitMgmt.GetVisitInfoForVisitID(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ref dtblVisitInfo);
                lblVisitName.Text = dtblVisitInfo.Rows[0]["VISITNAME"].ToString();
                pstrVisitName = dtblVisitInfo.Rows[0]["VISITNAME"].ToString();
                pstrNoOfDaysFromEnroll = dtblVisitInfo.Rows[0]["NUMDAYSFROMENROLLMENT"].ToString();
                string strVisitDate = dtblVisitInfo.Rows[0]["VISITDATE"].ToString();
                imgNextArrow1.Visible = true;
            }
            catch (Exception exUpdateLastVisitAndSection)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exUpdateLastVisitAndSection);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exUpdateLastVisitAndSection);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exUpdateLastVisitAndSection);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exSetSectionStatus);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exSetSectionType);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exSetSectionType);
                return null;
            }
        }


        private void GetSubjectInfo(ref string pstrVersionID, ref string pstrSiteID, ref string pstrSubjectStatus, ref string pstrSubjectInitials, ref string pstrSubjectID)
        {
            try
            {
                Subject objSubject = new Subject();
                DataTable dtSubject = objSubject.GetSubjectinfo(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
                if (dtSubject.Rows.Count == 1)
                {
                    if (dtSubject.Rows[0]["SUBJECTID"].ToString() != string.Empty)
                    {
                        pstrSubjectID = dtSubject.Rows[0]["SUBJECTID"].ToString();
                    }
                    else
                    {
                        pstrSubjectID = dtSubject.Rows[0]["SCREENINGID"].ToString();
                    }
                    pstrVersionID = dtSubject.Rows[0]["CURRVERSIONID"].ToString();
                    pstrSiteID = dtSubject.Rows[0]["SITEID"].ToString();
                    pstrSubjectStatus = dtSubject.Rows[0]["SUBJECTSTATUS"].ToString();
                    pstrSubjectInitials = dtSubject.Rows[0]["SUBJECTINITIALS"].ToString();

                    ViewState["ENROLLMENTDATE"] = dtSubject.Rows[0]["ENROLLMENTDATE"].ToString();
                }
            }
            catch (Exception exAssignSubjectInfo)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exAssignSubjectInfo);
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
                if (Convert.ToString(Session["UserType"]).ToUpper() == "PATIENT")
                    Session["RoleID"] = "11";
                else
                    Session["RoleID"] = "9";
                Session["LoginID"] = Convert.ToString(Session["UserName"]);
                Session["PAGESELECTEDCRF"] = "SectionCRF.aspx";

                ViewState["LOGINID"] = Session["LoginID"];
                ViewState["TRIALNAME"] = Session["TrialName"];
                ViewState["LANGUAGE"] = Session["Language"];
                ViewState["ROLEID"] = Session["RoleID"];
                ViewState["CRFOBJECTID"] = Session["CRFOBJECTID"];
                ViewState["DEVICETYPE"] = Convert.ToString(Session["DeviceType"]);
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
                }
                if (Request.QueryString["SecStatus"] != null)
                {
                    ViewState["SecStatusToDisp"] = Request.QueryString["SecStatus"].ToString();
                }

                
                //Removing CRFSEARCHCRITERIA on page load
                if (Session["CRFSEARCHCRITERIA"] != null)
                {
                    Session.Remove("CRFSEARCHCRITERIA");
                }
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exInitialize);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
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
                                            "RES_BTN_MONITOR","RES_BTN_CHANGEDATA", "RES_BTN_DELETE", "RES_LBL_PRINT",
                                            "RES_LNK_QUERIES","RES_LBL_CRFSPECIFICPRINT","RES_BTN_SIGNSECTION","RES_BTN_EDITCRFHEADER",
                                            "RES_SRCHFORM_BTN_TXT","RES_LBL_RESET","RES_LBL_SEARCH","RES_LBL_TOTALRECORDS","RES_BTN_RESUBMIT",
                                            "RES_LBL_VISITDATE", "RES_LBL_SAVEDSUCCESSFULLY", "RES_LBL_CANCEL", "RES_LBL_PREV", "RES_LBL_NEXT"
                                          };

                DataTable dtLabels = objGlobalization.GetMultipleResourceLabels(ViewState["LANGUAGE"].ToString(), strResourceIDs);
                cmdAddRowMR.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_ADDROW'")[0][1].ToString();
                cmdDeleteRow.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_DELETEROW'")[0][1].ToString();
                cmdAddRowSR.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_ADDROW'")[0][1].ToString();
                cmdTableView.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_MREVRTCLY_TBLVIEW'")[0][1].ToString();
                cmdSREView.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_SHOWSREFORMAT'")[0][1].ToString();
                cmdResetSR.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_RESET'")[0][1].ToString();
                cmdSave.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_SAVE'")[0][1].ToString();
                cmdSubmit.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_SUBMIT'")[0][1].ToString();
                cmdCancel.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_CANCEL'")[0][1].ToString();
                cmdPrev.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_PREV'")[0][1].ToString();
                cmdNext.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_NEXT'")[0][1].ToString();
                if (ViewState["VISITTYPE"].ToString() == VisitType.Ongoing.ToString())
                {
                    if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString() &&
                        ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Deleted.ToString())
                        cmdSubmit.Text = dtLabels.Select("RESOURCEID = 'RES_BTN_RESUBMIT'")[0][1].ToString();
                }
                cmdSearchMR.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_SEARCH'")[0][1].ToString();
                cmdResetMR.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_RESET'")[0][1].ToString();
                lblPages.Text = dtLabels.Select("RESOURCEID = 'RES_LBL_TOTALRECORDS'")[0][1].ToString();
                ViewState["RES_LBL_SAVEDSUCCESSFULLY"] = dtLabels.Select("RESOURCEID = 'RES_LBL_SAVEDSUCCESSFULLY'")[0][1].ToString();
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exLocalization);
            }
        }

        private void TransformSREXML()
        {
            string lstrGetUIRules = string.Empty;
            try
            {
                CRFHandler objCRFHandler = null;
                if (Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0")
                    objCRFHandler = new CRFHandler("EPRO");
                else
                {
                    objCRFHandler = new CRFHandler("EPRO", Convert.ToString(ViewState["SelectedFields"]));
                    //objCRFHandler.GetUIRules("SexLife", "STRESSEVALUTION", ref fieldRuleList, ViewState["TRIALNAME"].ToString());
                    //lstrGetUIRules = objCRFHandler.GetUIRulesforField("SexLife", "SexLife" + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString(), "radio", "STRESSEVALUTION", ViewState["TRIALNAME"].ToString());
                    //ViewState["SECTIONNAME"]
                    string lstrJavaScriptCode = string.Empty;
                    string lstrFieldEventAttach = string.Empty;
                    string lstrSourceFieldID = string.Empty;
                    DataTable ldtblGetFieldInfo = new DataTable();
                    DataTable ldtblGetDisabledFieldInfo = new DataTable();
                    string lstrPageStartUpUIRule = string.Empty;
                    string lstrPageStartUpUIRuleforOtherSourceFields = string.Empty;
                    string lstrFieldName = string.Empty;
                    string lstrControlType = string.Empty;
                    string lstrRuleText = string.Empty;
                    string lstrRuleType = string.Empty;
                    string lstrDisableFields = string.Empty;
                    string lstrSpanIds = string.Empty;
                    string lstrSourceFieldName = string.Empty;
                    string lstrEmptyReplace = "\"\"";
                    string lstrDisabledFieldnames = string.Empty;
                    string lstrDisabledFieldTypes = string.Empty;
                    Session["SatifiedSourceFieldIds"] = hinhSatifiedSourceFieldIds.Value.Trim();
                    ViewState["FieldEventAttach"] = string.Empty;
                    ViewState["lstrPageStartUpUIRule"] = string.Empty;
                    ViewState["lstrPageStartUpUIRuleforOtherSourceFields"] = string.Empty;
                    objCRFHandler.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), Convert.ToString(ViewState["SelectedFields"]), ViewState["VERSIONID"].ToString(), ref ldtblGetFieldInfo);
                    if(ldtblGetFieldInfo.Rows.Count>0)
                    {
                        for (int lintFieldLoop = 0; lintFieldLoop < ldtblGetFieldInfo.Rows.Count; lintFieldLoop++)
                        {
                            lstrSourceFieldID = Convert.ToString(ldtblGetFieldInfo.Rows[lintFieldLoop]["FIELDID"]);
                            lstrFieldName = Convert.ToString(ldtblGetFieldInfo.Rows[lintFieldLoop]["FIELDNAME"]);
                            lstrControlType = Convert.ToString(ldtblGetFieldInfo.Rows[lintFieldLoop]["CONTROLTYPE"]).ToLower();
                            lstrRuleText=string.Empty;
                            lstrRuleType=string.Empty;
                            lstrDisableFields=string.Empty;
                            lstrSpanIds = string.Empty;
                            lstrSourceFieldName = lstrFieldName+ ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString();
                            objCRFHandler.GetUIRulesforField(lstrFieldName, lstrSourceFieldName, lstrControlType, Convert.ToString(ViewState["SECTIONNAME"]), ViewState["TRIALNAME"].ToString(),ref lstrRuleText,ref lstrDisableFields,ref lstrRuleType);
                            
                            lstrRuleText = lstrRuleText.Replace("NULL", lstrEmptyReplace);
                            if (lstrDisableFields.Trim() != string.Empty)
                            {
                                Session["SourceFieldIds"] = Convert.ToString(Session["SourceFieldIds"]) + lstrSourceFieldID + ",";
                                objCRFHandler.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), lstrDisableFields, ViewState["VERSIONID"].ToString(), ref ldtblGetDisabledFieldInfo);
                                lstrDisabledFieldnames = string.Empty;
                                lstrDisabledFieldTypes = string.Empty;
                                if (ldtblGetDisabledFieldInfo.Rows.Count > 0)
                                {
                                    for (int lintDisFieldLoop = 0; lintDisFieldLoop < ldtblGetDisabledFieldInfo.Rows.Count; lintDisFieldLoop++)
                                    {
                                        lstrDisabledFieldnames = lstrDisabledFieldnames + Convert.ToString(ldtblGetDisabledFieldInfo.Rows[lintDisFieldLoop]["FIELDNAME"]) + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString() + ",";
                                        lstrDisabledFieldTypes = lstrDisabledFieldTypes + Convert.ToString(ldtblGetDisabledFieldInfo.Rows[lintDisFieldLoop]["CONTROLTYPE"]).ToLower() + ",";
                                        lstrSpanIds = lstrSpanIds + Convert.ToString(ldtblGetDisabledFieldInfo.Rows[lintDisFieldLoop]["FIELDNAME"]) + ViewState["SECTIONID"].ToString() + ",";
                                    }
                                    lstrDisabledFieldnames = lstrDisabledFieldnames.Trim().TrimEnd(',');
                                    lstrDisabledFieldTypes = lstrDisabledFieldTypes.Trim().TrimEnd(',');
                                    lstrSpanIds = lstrSpanIds.Trim().TrimEnd(',');
                                }
                                //lstrGetUIRules = lstrGetUIRules + lstrSourceFieldName + "$#$#" + lstrRuleType + "$#$#" + lstrRuleText + "$#$#" + lstrDisabledFieldnames + "$%$%";
                                string strEventnametoAttach=string.Empty;
                                switch (lstrControlType.ToLower())
                                {
                                    case "edit":
                                        strEventnametoAttach="blur";
                                        break;
                                    case "multiline":
                                        strEventnametoAttach="blur";
                                        break;
                                    case "radio":
                                        strEventnametoAttach="onclick";                                
                                        break;
                                    case "listbox":
                                        strEventnametoAttach="onchange";
                                        break;
                                    case "combobox":
                                        strEventnametoAttach="onchange";
                                        break;
                                    case "check":
                                        strEventnametoAttach="onclick";
                                        break;
                                            
                                }
                                string lstrevent = string.Empty;
                                if (lstrControlType == "radio")
                                {
                                    lstrevent = "for (iradio = 0; iradio < eval(document.forms[0]." + lstrSourceFieldName +").length; iradio++) {\n";
                                    lstrevent = lstrevent + "eval(document.forms[0]." + lstrSourceFieldName + ")[iradio]." + strEventnametoAttach + "=function(){SelectedFieldsUIRule('" + lstrSourceFieldName + "','" + lstrRuleType + "','" + lstrRuleText + "','" + lstrDisabledFieldnames + "','" + lstrDisabledFieldTypes + "','" + lstrSpanIds + "','" + lstrControlType + "','" + lstrSourceFieldID + "')};\n";
                                    lstrevent=lstrevent+"\n}";
                                    
                                    //lstrevent = "document.getElementById('" + lstrSourceFieldName + "')." + strEventnametoAttach + "=function(){SelectedFieldsUIRule('" + lstrSourceFieldName + "','" + lstrRuleType + "','" + lstrRuleText + "','" + lstrDisabledFieldnames + "','" + lstrDisabledFieldTypes + "','" + lstrSpanIds + "')};";
                                }
                                else
                                {
                                    lstrevent = "document.getElementById('" + lstrSourceFieldName + "')." + strEventnametoAttach + "=function(){SelectedFieldsUIRule('" + lstrSourceFieldName + "','" + lstrRuleType + "','" + lstrRuleText + "','" + lstrDisabledFieldnames + "','" + lstrDisabledFieldTypes + "','" + lstrSpanIds + "','" + lstrControlType + "','" + lstrSourceFieldID + "')};";
                                }
                                lstrPageStartUpUIRule = lstrPageStartUpUIRule + "SelectedFieldsUIRule('" + lstrSourceFieldName + "','" + lstrRuleType + "','" + lstrRuleText + "','" + lstrDisabledFieldnames + "','" + lstrDisabledFieldTypes + "','" + lstrSpanIds + "','" + lstrControlType + "','" + lstrSourceFieldID + "');";
                                lstrFieldEventAttach = lstrFieldEventAttach + lstrevent;
                                ViewState["FieldEventAttach"] = lstrFieldEventAttach;
                                ViewState["lstrPageStartUpUIRule"] = lstrPageStartUpUIRule.Trim();
                            }
                        }
                    }
                    hinhSatifiedSourceFieldIds.Value = Convert.ToString(Session["SatifiedSourceFieldIds"]);
                    #region "Other Page Source Field Mapping"
                    objCRFHandler.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), Convert.ToString(ViewState["SelectedFields"]), ViewState["VERSIONID"].ToString(), ref ldtblGetFieldInfo);
                    if (ldtblGetFieldInfo.Rows.Count > 0)
                    {
                        for (int lintFieldLoop = 0; lintFieldLoop < ldtblGetFieldInfo.Rows.Count; lintFieldLoop++)
                        {
                            lstrSourceFieldID = Convert.ToString(ldtblGetFieldInfo.Rows[lintFieldLoop]["FIELDID"]);
                            lstrFieldName = Convert.ToString(ldtblGetFieldInfo.Rows[lintFieldLoop]["FIELDNAME"]);
                            lstrControlType = Convert.ToString(ldtblGetFieldInfo.Rows[lintFieldLoop]["CONTROLTYPE"]).ToLower();
                            lstrRuleText = string.Empty;
                            lstrRuleType = string.Empty;
                            lstrDisableFields = string.Empty;
                            lstrSpanIds = string.Empty;
                            lstrSourceFieldName = lstrFieldName + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString();
                            objCRFHandler.GetUIRulesforField(lstrFieldName, lstrSourceFieldName, lstrControlType, Convert.ToString(ViewState["SECTIONNAME"]), ViewState["TRIALNAME"].ToString(), ref lstrRuleText, ref lstrDisableFields, ref lstrRuleType);
                            
                            lstrRuleText = lstrRuleText.Replace("NULL", lstrEmptyReplace);
                            if (lstrDisableFields.Trim() != string.Empty)
                            {
                                Session["SourceFieldIds"] = Convert.ToString(Session["SourceFieldIds"]) + lstrSourceFieldID + ",";
                                objCRFHandler.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), lstrDisableFields, ViewState["VERSIONID"].ToString(), ref ldtblGetDisabledFieldInfo);
                                lstrDisabledFieldnames = string.Empty;
                                lstrDisabledFieldTypes = string.Empty;
                                if (ldtblGetDisabledFieldInfo.Rows.Count > 0)
                                {
                                    for (int lintDisFieldLoop = 0; lintDisFieldLoop < ldtblGetDisabledFieldInfo.Rows.Count; lintDisFieldLoop++)
                                    {
                                        lstrDisabledFieldnames = lstrDisabledFieldnames + Convert.ToString(ldtblGetDisabledFieldInfo.Rows[lintDisFieldLoop]["FIELDNAME"]) + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString() + ",";
                                        lstrDisabledFieldTypes = lstrDisabledFieldTypes + Convert.ToString(ldtblGetDisabledFieldInfo.Rows[lintDisFieldLoop]["CONTROLTYPE"]).ToLower() + ",";
                                        lstrSpanIds = lstrSpanIds + Convert.ToString(ldtblGetDisabledFieldInfo.Rows[lintDisFieldLoop]["FIELDNAME"]) + ViewState["SECTIONID"].ToString() + ",";
                                    }
                                    lstrDisabledFieldnames = lstrDisabledFieldnames.Trim().TrimEnd(',');
                                    lstrDisabledFieldTypes = lstrDisabledFieldTypes.Trim().TrimEnd(',');
                                    lstrSpanIds = lstrSpanIds.Trim().TrimEnd(',');
                                }
                                lstrPageStartUpUIRuleforOtherSourceFields = lstrPageStartUpUIRuleforOtherSourceFields + "SelectedFieldsUIRule('" + lstrSourceFieldName + "','" + lstrRuleType + "','" + lstrRuleText + "','" + lstrDisabledFieldnames + "','" + lstrDisabledFieldTypes + "','" + lstrSpanIds + "','" + lstrControlType + "','" + lstrSourceFieldID + "');";
                                ViewState["lstrPageStartUpUIRuleforOtherSourceFields"] = lstrPageStartUpUIRuleforOtherSourceFields.Trim();
                            }
                        }
                    }
                    #endregion "Other Page Source Field Mapping"
                }
                string strSectionLabel = string.Empty;
                Role objRole = new Role();
                string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200";
                DataTable dtblPrivileges = objRole.GetPrivilege(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["ROLEID"]), strPrivilegeIDs);

                if (ViewState["SITETYPE"].ToString() == "E")
                {
                    objCRFHandler.TransformSREXMLEDC(ViewState["TRIALNAME"].ToString(), xmlSRECRF, ViewState["VERSIONID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                 ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), true, ViewState["DELETEDVIEW"].ToString(),
                                                 dtblPrivileges, ViewState["SECTIONSTATUS"].ToString(), ref strSectionName, ref strSectionLabel, ref strSectionJS,"SECTIONCRF");
                }
                divScript.InnerHtml = strSectionJS;
                if (Convert.ToString(ViewState["DISAPPEARSRE"]) == "1")
                {
                    xmlSRECRF.XPathNavigator = null;
                    xmlSRECRF.DataBind();
                    xmlSRECRF.Dispose();
                }
                ViewState["SECTIONNAME"] = strSectionName;
                Session["SECTIONNAME"] = strSectionName;
                lblSectionLabel.Text = strSectionLabel;
            }
            catch (Exception exLoadTransformedSREXML)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exLoadTransformedSREXML);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exSetSectionType);
            }
        }


        private void TransformMREXML(string pstrXmlPrefix, Xml xmlMRE, ShowMRE penumMRE, string pstrEditRowID, int pIntCurrentPage, ref string pstrMRTableName)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler("EPRO");
                SectionManagement objSecMgmt = new SectionManagement();
                string strMRTableID = string.Empty;
                int intTotRows = 0;
                string strSearchString = string.Empty;
                Role objRole = new Role();
                string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200";
                DataTable dtblPrivileges = objRole.GetPrivilege(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["ROLEID"]), strPrivilegeIDs);

                if (Session["CRFSEARCHCRITERIA"] != null)
                {
                    strSearchString = Session["CRFSEARCHCRITERIA"].ToString();
                }

                if (pstrMRTableName == string.Empty)
                {
                    objSecMgmt.GetMRTableNameAndID(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(),
                                                   ref pstrMRTableName, ref strMRTableID);
                }

                if (ViewState["SITETYPE"].ToString() == "E")
                {
                    objCRFHandler.TransformMREXMLEDC(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), xmlMRE, ViewState["VERSIONID"].ToString(),
                                ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["SECTIONNAME"].ToString(),
                                pstrMRTableName, pstrXmlPrefix, penumMRE, Convert.ToInt32(ViewState["NOOFROWS"]), ViewState["SECTIONSTATUS"].ToString(), true, pstrEditRowID,
                                pIntCurrentPage, strSearchString, ViewState["DELETEDVIEW"].ToString(), dtblPrivileges, ViewState["MRETYPE"].ToString(), intRecPerPage, ref intTotRows,"SECTIONCRF");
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExTransformMREXML);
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
            if (Convert.ToString(Session["DeviceType"]) == "Mobile")
                Response.Redirect("~/Mobile/DataForm/DataFormManager.aspx");
            else
                Response.Redirect("~/DataForm/DataFormManager.aspx");

        }

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            SubmitData(SubmitFlag.Save);
            ShowSectionInformation();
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
            bool blnSubmitFlag = false;
            bool blnVisitWindow = true;
            string strEditRowID = string.Empty;
            EProCommon objCommon = new EProCommon();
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
                if (Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0")
                {
                    objFldMgmt.GetFieldInfo(ViewState["TRIALNAME"].ToString(), ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref dtFieldList, null);
                }
                else
                {
                    if (ViewState["FieldList"]!=null)
                    {
                        DataTable ldtFieldList = new DataTable();
                        ldtFieldList = (DataTable)ViewState["FieldList"];
                        ViewState["TempFieldList"] = ldtFieldList;
                        if (Convert.ToString(ViewState["SelectedFields"]) != string.Empty)
                        {
                            DataTable dtblTemp = ldtFieldList.Clone();
                            DataRow[] arrdRowVisit = ldtFieldList.Select("FIELDID IN (" + Convert.ToString(ViewState["SelectedFields"]) + ")");
                            foreach (DataRow dRow in arrdRowVisit)
                                dtblTemp.ImportRow(dRow);
                            dtFieldList.Clear();
                            dtFieldList = dtblTemp.Copy();
                        }
                        ViewState["FieldList"] = ViewState["TempFieldList"];
                    }
                }
                
                DataRow objSREDRow = dtSREData.NewRow();
                dtSREMissingData.Columns.Add("FIELDNAME");
                dtSREMissingData.Columns.Add("MISSINGVALUE");
                dtSREMissingData.Columns.Add("MISSINGREASON");

                foreach (DataRow objDRow in dtFieldList.Rows)
                {
                    dtSREData.Columns.Add(objDRow["COLUMNNAME"].ToString());
                    strFieldName = objDRow["FIELDNAME"].ToString() + ViewState["SECTIONID"].ToString() + ViewState["VISITID"].ToString();
                    strMissingFldName = "MissingData_" + strFieldName;

                    if (Request.Form[strFieldName] != null)
                    {
                        if (Request.Form[strFieldName].ToString().Trim().Equals(""))
                        {
                            strFieldValue = string.Empty;
                        }
                        else
                        {
                            blnSubmitFlag = true;
                            strFieldValue = Request[strFieldName].Trim().Replace("'", "''");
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

                    objSREDRow[objDRow["COLUMNNAME"].ToString()] = strFieldValue;
                }
                if (dtFieldList.Rows.Count > 0)
                    dtSREData.Rows.Add(objSREDRow);
                else
                    dtSREData = null;

                //MRE PART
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
                        objSecMgmt.GetMaxRowCount(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(), strTempMRTableName);
                    }
                    else
                        intSubmittedRows = 1; // For editing one row

                    strFieldName = string.Empty;
                    strFieldValue = string.Empty;
                    string strTempMRRowID = string.Empty;
                    int intNewRowCount = 1;

                    dtMREData.Columns.Add("ROW_ID");
                    for (int iter = 1; iter <= intSubmittedRows; iter++)
                    {
                        if (strEditRowID.Equals(string.Empty))
                            strTempMRRowID = iter.ToString();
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

                            if (Request.Form[strFieldName] != null)
                                if (Request.Form[strFieldName].ToString().Trim().Equals(""))
                                    strFieldValue = string.Empty;
                                else
                                {
                                    blnFieldValuePresent = true;
                                    blnSubmitFlag = true;
                                    strFieldValue = Request[strFieldName].Trim().Replace("'", "''");
                                }
                            else
                                strFieldValue = string.Empty;

                            objMREDRow[objDRow["COLUMNNAME"].ToString()] = strFieldValue;

                        }
                        //MissingData part
                        if (!blnFieldValuePresent)
                        {
                            if (Request.Form["MRMissingData_Row_" + strMRRowID] != null)
                            {
                                if (Request.Form["MRMissingData_Row_" + strMRRowID].Trim() != "")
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
                if (ViewState["FieldList"] != null)
                    blnSubmitFlag = true;
                if (!blnSubmitFlag)
                {
                    return;
                }
                bool res = objCommon.SubmitCRFData(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                            ViewState["SECTIONID"].ToString(), strTableNamePrefix + ViewState["SECTIONNAME"].ToString() + strSRETableNameSuffix,
                            strMRETableName + strMRETableNameSuffix, dtSREData, dtSREMissingData, dtMREMissingData, dtMREData, penumSubmitFlag, ViewState["VISITTYPE"].ToString(),
                            ViewState["VERSIONID"].ToString(), false, null, ViewState["DEVICETYPE"].ToString(), ViewState["LOGINID"].ToString(), ViewState["FORMFLOW"].ToString(),
                            "", ViewState["SECTIONSTATUS"].ToString(), ViewState["SITETYPE"].ToString(), strEditRowID);
                if (Convert.ToString(ViewState["SelectedFields"]) != string.Empty)
                {
                    if (ViewState["FieldList"]!=null)
                        UpdateDerivedField(dtFieldList);
                }

                string loginID = Session["UserName"].ToString();
                string errorMsg = string.Empty;
                string visitName = string.Empty;
                res = objCommon.GetVisitName(ViewState["TRIALNAME"].ToString(), Convert.ToInt32(ViewState["VISITID"]), ref visitName, ref errorMsg);
                if (res)
                {
                    if (penumSubmitFlag == SubmitFlag.Submit)
                    {
                        
                        PatientPreseter patientPreseter = new PatientPreseter();
                        Patient patient = patientPreseter.RetrieveProfile(Session["TrialName"].ToString(), Session["PatientID"].ToString());
                        string mailSub = "You have submitted the Section '" + ViewState["SECTIONNAME"].ToString() + "' on " + DateTime.Now.ToString("dd-MMM-yyyy");
                        string mailBody = "Hi " + loginID + ", <br> You have submitted the Section '" + ViewState["SECTIONNAME"].ToString() + "' for the visit '" + visitName + "' on " + DateTime.Now.ToString("dd-MMM-yyyy") + " <br><br> Thanks, <br> Epro team.";
                        res = objCommon.SendMailMessage(patient.MailID, mailSub, mailBody, ref errorMsg);
                        
                    }
                    else if (penumSubmitFlag == SubmitFlag.Save)
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Visible = true;
                        lblMessage.Text = ViewState["RES_LBL_SAVEDSUCCESSFULLY"].ToString();
                    }
                }
                else
                {
                    Response.Write(errorMsg);
                }
                Thread.Sleep(1000); // To fire queries
            }
            catch (Exception exSubmitData)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exSubmitData);
            }
            finally
            {
            }
        }

        private bool CheckVisitWindowReached()
        {
            bool blnVisitWindow = false;
            try
            {
                double intNoOfDaysFromEnroll = Convert.ToDouble(ViewState["NOOFDAYSFROMENROLL"]);
                if (intNoOfDaysFromEnroll > 0 && ViewState["ENROLLMENTDATE"] != null)
                {
                    DateTime objDt = Convert.ToDateTime(ViewState["ENROLLMENTDATE"]);
                    objDt = objDt.AddDays(intNoOfDaysFromEnroll);
                    if (objDt.ToUniversalTime() > DateTime.Now.ToUniversalTime())
                    {
                        blnVisitWindow = false;
                    }
                    else
                        blnVisitWindow = true;
                }
                else
                    blnVisitWindow = true;

                return blnVisitWindow;
            }
            catch (Exception ExCheckVisitWindowReached)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExCheckVisitWindowReached);
                return blnVisitWindow;
            }
        }

        private void ShowEnrollPage()
        {
            try
            {
                if (ViewState["SUBJECTSTATUS"].ToString() == "S" && Request.QueryString["TRANID"] != "CT101")
                {
                    Server.Transfer("EnrollSubject.aspx?SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SITEID=" + ViewState["SITEID"].ToString());
                }
            }
            catch (Exception exShowEnrollPage)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exShowEnrollPage);
            }
        }

        #endregion "user defined functions"

        protected void cmdAddRow_Click(object sender, EventArgs e)
        {
            bool lblnNav = false;
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                strResourceValue = objGlobalization.GetResourceLabel(ViewState["LANGUAGE"].ToString(), "RES_MANUAL_QUERYRAISED", ref strResourceDesc);
                if (ViewState["VISITTYPE"].ToString() != VisitType.Ongoing.ToString() &&
                    (ViewState["SECTIONSTATUS"].ToString() == SectionStatus.SignatureRequired.ToString() ||
                    ViewState["SECTIONSTATUS"].ToString() == SectionStatus.Submitted.ToString())
                   )
                {
                    objCRFHandler.AddRowAfterSubmit(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(),
                                                    ViewState["LOGINID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                    ViewState["VISITID"].ToString(), ViewState["SECTIONID"].ToString(),
                                                    ViewState["VERSIONID"].ToString(),
                                                    ViewState["DEVICETYPE"].ToString(), ViewState["MRTABLENAME"].ToString(), strResourceValue);
                }
                lblnNav = true;
            }
            catch (Exception exAddRow)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exAddRow);
            }
            if(lblnNav)
                Server.Transfer("SectionCRF.aspx");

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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExSearchClick);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExResetClick);
            }
            if(lblnNav)
                Server.Transfer("SectionCRF.aspx");
        }

        protected void cmdDeleteRow_Click(object sender, EventArgs e)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();

                if (ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Deleted.ToString() && ViewState["SECTIONSTATUS"].ToString() != SectionStatus.Incomplete.ToString())
                {
                    SubmitData(SubmitFlag.Save);
                }

                if (Request["hdnRowsToDelete"] != null)
                {
                    string strRowsToDelete = Request["hdnRowsToDelete"].Trim().TrimEnd(',');

                    if (Request["hdnRowsToDelete"].Trim() != "")
                    {
                        string strDelReason = Request["hdnDelReason"].Trim().Replace("'", "''");
                        objCRFHandler.DeleteRow(ViewState["TRIALNAME"].ToString(), ViewState["LANGUAGE"].ToString(), ViewState["LOGINID"].ToString(),
                                                ViewState["DEVICETYPE"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VISITID"].ToString(),
                                                ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ViewState["MRTABLENAME"].ToString(),
                                                strRowsToDelete, strDelReason, ViewState["SECTIONSTATUS"].ToString());
                    }
                }
                ShowSectionInformation();
            }
            catch(System.Threading.ThreadAbortException ExThread)
            {
            }
            catch (Exception ExResetClick)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExResetClick);
            }
        }
        protected void cmdTableView_Click(object sender, EventArgs e)
        {
            Server.Transfer("SectionCRF.aspx?TRANID=CT100");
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exShowAggregateFormulas);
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
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), exDrawAggregateFields);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            System.Web.HttpBrowserCapabilities browser = Request.Browser;
            if (browser.IsMobileDevice)
            {
                Response.Redirect("~/Mobile/DataForm/DataFormManager.aspx");
            }
            else
            {
                Response.Redirect("~/DataForm/DataFormManager.aspx");
            }
        }

        private void UpdateDerivedField(DataTable pdtblFieldList)
        {
            int lintStartNo = Convert.ToInt32(ViewState["StartQuesNo"]);
            int lintEndNo  = Convert.ToInt32(ViewState["EndQuesNo"]);
            bool lblnIsDerivedField = false;
            bool lblnDFUpdate = false;
            string strTrialName = ViewState["TRIALNAME"].ToString();
            int lintSectionID = Convert.ToInt32(ViewState["SECTIONID"]);
            int lintVisitID = Convert.ToInt32(ViewState["VISITID"]);
            int lintFieldID = 0;
            int lintMRRowID = Convert.ToInt32(ViewState["EDITROWID"]);
            int lintVersionID = Convert.ToInt32(ViewState["VERSIONID"]);
            string strLoginID = ViewState["LOGINID"].ToString();
            string strLanguage = ViewState["LANGUAGE"].ToString();
            string strFieldName = string.Empty;
            string strFieldValue = string.Empty;
            int lintCrfobjectID = Convert.ToInt32(ViewState["CRFOBJECTID"]);
            DBHelper objDBHelper = null;
            IDbConnection objConn = null;
            IDbTransaction objTrans = null;
            string lstrDeviceType = "EPRO-"+Convert.ToString(ViewState["DEVICETYPE"]);
            try
            {
                objDBHelper = new DBHelper(strTrialName, SchemaName.TRIAL);
                objConn = objDBHelper.GetConnObject();
                objTrans = objConn.BeginTransaction();
                DerivedField objDerivedField = new DerivedField(lstrDeviceType);
                if (pdtblFieldList.Rows.Count > 0)
                {
                    //for (int lintLoop = lintStartNo; lintLoop < lintEndNo; lintLoop++)
                    for (int lintLoop = 0; lintLoop < pdtblFieldList.Rows.Count; lintLoop++)
                    {
                        lintFieldID = Convert.ToInt32(pdtblFieldList.Rows[lintLoop]["FIELDID"]);
                        strFieldName = Convert.ToString(pdtblFieldList.Rows[lintLoop]["FIELDNAME"]) + lintSectionID.ToString() + lintVisitID.ToString();
                        if (Request.Form[strFieldName] == null)
                            strFieldValue = string.Empty;
                        else
                        {
                            if (Convert.ToString(Request.Form[strFieldName]).Trim().Equals(""))
                            {
                                strFieldValue = string.Empty;
                            }
                            else
                            {
                                strFieldValue = Request[strFieldName].Trim().Replace("'", "''");
                            }
                        }
                        lblnIsDerivedField = objDerivedField.IsDerivedFieldFormulaSourceField(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVisitID.ToString(), lintMRRowID, lintVersionID.ToString(), objDBHelper, objTrans);
                        if (lblnIsDerivedField)
                        {
                            lblnDFUpdate = objDerivedField.UpdateDerivedFieldValue(strTrialName, lintFieldID.ToString(), lintSectionID.ToString(), lintVisitID.ToString(), lintVersionID.ToString(), Convert.ToString(ViewState["SECTIONNAME"]), strFieldValue, strLoginID, lintCrfobjectID.ToString(), lintMRRowID, false, strLanguage, objDBHelper, objTrans);
                        }
                    }
                }
                if(lblnDFUpdate)
                    objTrans.Commit();
            }
            catch (Exception ExUpdateDerivedFieldandCSRules)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExUpdateDerivedFieldandCSRules);
            }
        }
        protected void cmdPrev_Click(object sender, EventArgs e)
        {
            try
            {
                SubmitData(SubmitFlag.Save);
                ShowPrevNext('P');
            }
            catch (Exception ExcmdPrev)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExcmdPrev);
            }
        }

        protected void cmdNext_Click(object sender, EventArgs e)
        {
            try
            {
                SubmitData(SubmitFlag.Save);
                ShowPrevNext('N');
            }
            catch (Exception ExcmdPrev)
            {
                AccLogHandler.LogEproException(ViewState["TRIALNAME"].ToString(), ExcmdPrev);
            }
        }

        protected void cmdShowMRE_Click(object sender, EventArgs e)
        {
            ViewState["SRECOMPLETED"] = "Y";
            ShowSectionInformation();
            cmdSave.Visible = true;
            cmdSubmit.Visible = true;
            cmdCancel.Visible = true;
            cmdPrev.Visible = false;
            cmdNext.Visible = false;
        }

        
    }
}