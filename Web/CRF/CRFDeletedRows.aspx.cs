using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;

namespace Acceliant.CRF
{
    public partial class CRFDeletedRows : System.Web.UI.Page
    {

        string strResourceDesc = string.Empty;
        string strResourceValue = string.Empty;
        ShowMRE enumMRE = ShowMRE.OnlyMRE;
        delegate void DelMethodWithParam(int intParam);
        GlobalizationManager objGlobalization = new GlobalizationManager();
        public int intCurrentPage = 1;
        int intRecPerPage = 10;
        public bool blnPaging = false;
        public string strSectionName = string.Empty;
        public string strHTMLMRTableName = string.Empty;
        public string lstrFieldInfo = string.Empty;
        public string lstrFieldValues = string.Empty;
        public string strHTMLSRTableName = string.Empty;
        public string strTrialName = string.Empty;
        public string strSectionID = string.Empty;
        public string strVisitID = string.Empty;
        public string strDateVisit = string.Empty;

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
            string strSiteID = string.Empty;
            string strSectionStatus = string.Empty;
            int intCurrentSec = 1;

            try
            {
                SetPagination();
                if (!IsPostBack)
                {
                    //Initialize viewstate information
                    Initialize();

                    SetConfigData();
                    Localization();
                    //Setting pagination
                    

                    GetSubjectInfo(ref strSiteID);
                    ViewState["SITEID"] = strSiteID;

                    //Getting site type and Status -- Changed by jhansi on 28/7/15 bug Id 1328
                    DataTable dtblSite = GetSiteType(Convert.ToString(ViewState["SITEID"]));
                    ViewState["SITETYPE"] = Convert.ToString(dtblSite.Rows[0]["SITETYPE"]).Trim();
                    ViewState["SITESTATUS"] = Convert.ToString(dtblSite.Rows[0]["STATUS"]).Trim();

                    //Removing the Customization Changes and Generalizing them into Acceliant Product
                    //bvelu, June 16th,2016.
                    Common objCommon = new Common();
                    XmlDocument objXMLDoc = new XmlDocument();
                    objCommon.GetDataFromConfig(strTrialName, ref objXMLDoc);
                    XmlNodeList objXmlNodeLst = objXMLDoc.SelectNodes("configuration/DataFetching/Customization");
                    if (objXMLDoc.SelectSingleNode("configuration/VisitDateVisible/active") != null)
                        if (Convert.ToString(objXMLDoc.SelectSingleNode("configuration/VisitDateVisible/active").InnerText).ToUpper() == "NO")
                            pnlVisitDate.Visible = false;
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
                                strDateVisit = strDateVisit + "##" + GetDataFromOtherSection(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), strSrcVisitID, strSrcSectionID, iMRRowID, strSrcFieldName, strSrcFieldID, strSrcVersionID);
                            }
                        }
                    }
                    else
                        strDateVisit = "";

                    //Getting paper info
                    if (Convert.ToString(ViewState["SITETYPE"]).Equals("P"))
                    {
                        if (!CheckTrackHeader())
                        {
                            pnlHeader.Visible = false;
                            strResourceValue = objGlobalization.GetResourceLabel(Convert.ToString(ViewState["LANGUAGE"]), "RES_LBL_TRACKHEADERNOTDEFINED", ref strResourceDesc);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strResourceValue + "')", true);
                            return;
                        }
                        if (!CheckSectionReceived())
                        {
                            pnlHeader.Visible = false;
                            strResourceValue = objGlobalization.GetResourceLabel(Convert.ToString(ViewState["LANGUAGE"]), "RES_PAPER_SECNOTRCVD", ref strResourceDesc);
                            ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "ShowAlert('" + strResourceValue + "')", true);
                            return;
                        }
                    }

                    
                    strSectionID = Convert.ToString(ViewState["SECTIONID"]);
                    strVisitID = Convert.ToString(ViewState["VISITID"]);
                    strHTMLMRTableName = Convert.ToString(ViewState["MRTABLENAME"]);



                    //Getting Section Status
                    SetSectionStatus(ref strSectionStatus, ref intCurrentSec);
                    ViewState["SECTIONSTATUS"] = strSectionStatus;
                    ViewState["ISCURRENT"] = intCurrentSec;

                    ViewState["SECTIONTYPE"] = GetSectionType();


                    ViewState["SRFixed"] = "1";
                    strHTMLSRTableName = "SRE";


                    //Transform MRE XML and XSL

                    //Load MRE table
                    


                    //Set globalization Resource values 
                    

                }

                if (Request.QueryString["CURRENTPAGE"] != null)
                    intCurrentPage = Convert.ToInt32(Request.QueryString["CURRENTPAGE"]);
                LoadMRE(intCurrentPage);
                ViewState["CURRENTPAGE"] = intCurrentPage;
                if (pnlMRE.Visible == false)
                {
                    lblNoRecords.Text = Convert.ToString(ViewState["NoRecordsFound"]);
                }
                //Checking transaction id to show alert
                CheckTranID(Request.QueryString["TRANID"]);
            }
            catch (Exception exPageLoad)
            {
                AccLogHandler.LogException(strTrialName, exPageLoad);
            }
        }

        protected void cmdBack_Click(object sender, EventArgs e)
        {
            try
            {
                Response.Redirect("SectionCRF.aspx?NavFlag=TREE&VisitID=" + ViewState["VISITID"].ToString() + "&SectionID=" + ViewState["SECTIONID"].ToString() + "&DELETEDVIEW=" + ViewState["DELETEDVIEW"]);
            }
            catch (System.Threading.ThreadAbortException)
            {
                //page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }


        private void GetSubjectInfo(ref string pstrSiteID)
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
                    }
                    else
                    {
                        lblSubjectIDVal.Text = dtSubject.Rows[0]["SCREENINGID"].ToString() + "(S) v(" + dtSubject.Rows[0]["CURRVERSIONID"].ToString() + ".0)";
                    }
                    lblSiteVal.Text = dtSubject.Rows[0]["SITEIDENTIFIER"].ToString();
                    pstrSiteID = dtSubject.Rows[0]["SITEID"].ToString();
                    lblInitialsVal.Text = dtSubject.Rows[0]["SUBJECTINITIALS"].ToString();
                }
            }
            catch (Exception exAssignSubjectInfo)
            {
                AccLogHandler.LogException(strTrialName, exAssignSubjectInfo);
            }
        }

        private void SetPagination()
        {
            try
            {
                DelMethodWithParam delParam = new DelMethodWithParam(LoadMRE);
                this.ctlCustomPaging.PageMethodWithParamRef = delParam;
                ctlCustomPaging.intRecPerPage = intRecPerPage;
                ViewState["OldCurrPage"] = Convert.ToInt32(ViewState["intCurrentPage"]);
                ViewState["intCurrentPage"] = intCurrentPage;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            
        }

        private void SetCurrentPage(int pIntCurrentPage)
        {
            try
            {
                intCurrentPage = pIntCurrentPage;
                ViewState["intCurrentPage"] = intCurrentPage;
                ctlCustomPaging.intCurrentPage = pIntCurrentPage;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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

            }
            catch (Exception exLoadMRE)
            {
                AccLogHandler.LogException(strTrialName, exLoadMRE);
            }
        }

        private void CheckTranID(object pobjTranID)
        {
            try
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
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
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
                AccLogHandler.LogException(strTrialName, exFetchPaperInfo);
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
                AccLogHandler.LogException(strTrialName, exGetSiteType);
                return null;
            }
        }

        public string GetDataFromOtherSection(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, int pintMRRowID, string pstrFieldName, string pstrFieldID, string pstrVersionID)
        {
            SectionManagement objSecMgmt = null;
            string strData = string.Empty;
            string strMissingValue = string.Empty;
            string strMissingReason = string.Empty;
            try
            {
                objSecMgmt = new SectionManagement();
                objSecMgmt.GetDataForField(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pintMRRowID,
                                                        pstrFieldName, pstrFieldID, pstrVersionID, ref strData, ref strMissingValue, ref strMissingReason);
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
                return string.Empty;
            }
            
            return strData;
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
                        }
                    }
                }
                
            }
            catch (Exception exGetDataFromConfigFile)
            {
                AccLogHandler.LogException(strTrialName, exGetDataFromConfigFile);
            }
        }

        private string GetSectionType()
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strSectionType = string.Empty;
                objSecMgmt.GetSectionType(strTrialName, ViewState["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strSectionType);
                return strSectionType;
            }
            catch (Exception exSetSectionType)
            {
                AccLogHandler.LogException(strTrialName, exSetSectionType);
                return null;
            }
        }

        private bool CheckTrackHeader()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler("CRFDeletedRows");
                return objCRFHandler.IsTrackHeaderDefined(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString(), ViewState["VERSIONID"].ToString());
            }
            catch (Exception exCheckTrackHeader)
            {
                AccLogHandler.LogException(strTrialName, exCheckTrackHeader);
                return false;
            }
        }

        private bool CheckSectionReceived()
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler("CRFDeletedRows");
                return objCRFHandler.IsSectionsReceived(ViewState["TRIALNAME"].ToString(), ViewState["CRFOBJECTID"].ToString());
            }
            catch (Exception exCheckSectionReceived)
            {
                AccLogHandler.LogException(strTrialName, exCheckSectionReceived);
                return false;
            }
        }




        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : Giridharan Sivaraman
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            SectionManagement objSection = new SectionManagement();
            VisitManagement objVisit = new VisitManagement();
            string lstrSectionName = string.Empty;
            string lstrSectionLabel = string.Empty;
            DataTable dtblVisitInfo = new DataTable();
            try
            {
                if (Session["CRFOBJECTID"] == null)
                {
                    if (Request.QueryString["SUBCRFID"] != null)
                    {
                        Session["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"];
                    }
                }
                Session["PAGESELECTEDCRF"] = "CRFDeletedRows.aspx";
                ViewState["LOGINID"] = Session["LoginID"];
                ViewState["TRIALNAME"] = Session["TrialName"];
                ViewState["LANGUAGE"] = Session["Language"];
                ViewState["ROLEID"] = Session["RoleID"];
                ViewState["CRFOBJECTID"] = Session["CRFOBJECTID"];
                ViewState["DEVICETYPE"] = Request.UserAgent.IndexOf("Windows NT") > -1 ? "Desktop" : "Tablet PC";
                hdnCRFObjectID.Value = ViewState["CRFOBJECTID"].ToString();
                lblNoRecords.Text = "";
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
                    ViewState["VISITID"] = Convert.ToString(Request.QueryString["VISITID"]);
                    ViewState["SECTIONID"] = Convert.ToString(Request.QueryString["SECTIONID"]);
                }

                if (Request.QueryString["VERSIONID"] != null)
                {
                    ViewState["VERSIONID"] = Convert.ToString(Request.QueryString["VERSIONID"]);
                }
                objSection.GetSectionNameAndLabelForSectionID(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["SECTIONID"]), Convert.ToString(ViewState["VERSIONID"]), ref lstrSectionName, ref lstrSectionLabel);

                ViewState["SECTIONNAME"] = lstrSectionName;
                ViewState["SECTIONLABEL"] = lstrSectionLabel;
                lblSectionLabel.Text = lstrSectionLabel;
                lblSectionLabel1.Text = lstrSectionLabel;

                objVisit.GetVisitInfoForVisitID(Convert.ToString(ViewState["TRIALNAME"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(ViewState["VISITID"]), ref dtblVisitInfo);
                if (dtblVisitInfo.Rows.Count > 0)
                {
                    txtVisitDate.Text = Convert.ToString(dtblVisitInfo.Rows[0]["VISITDATE"]);
                    lblVisitName.Text = Convert.ToString(dtblVisitInfo.Rows[0]["VISITNAME"]);
                }

                //Storing editrowid info in viewstate
                if (Request.QueryString["MRNAME"] != null)
                {
                    ViewState["MRTABLENAME"] = Convert.ToString(Request.QueryString["MRNAME"]);
                }

                //Removing CRFSEARCHCRITERIA on page load
                if (Session["CRFSEARCHCRITERIA"] != null)
                {
                    Session.Remove("CRFSEARCHCRITERIA");
                }
                strTrialName = Convert.ToString(ViewState["TRIALNAME"]);
            }
            catch (Exception exInitialize)
            {
                AccLogHandler.LogException(strTrialName, exInitialize);
            }
            finally
            {
                if (dtblVisitInfo != null)
                {
                    dtblVisitInfo.Dispose();
                    dtblVisitInfo = null;
                }
            }

        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method used to assign localized text for controls 
        Author : Giridharan Sivaraman
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            try
            {
                string[] strResourceIDs = { "RES_LBL_SUBJECTID","RES_LBL_RPTSITE","RES_LBL_RPTSTATUS","RES_LBL_VISITDATE","RES_LBL_INITIALS","RES_LBL_TOTALRECORDS","RES_LBL_DELETEDROWS"
                                            ,"RES_BTN_BACKCRFSECTIONS","RES_MSG_NORECORDSFOUND"
                                          };

                DataTable dtLabels = objGlobalization.GetMultipleResourceLabels(Convert.ToString(ViewState["LANGUAGE"]), strResourceIDs);
                lblSubjectID.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_LBL_SUBJECTID'")[0][1]);
                lblSite.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_LBL_RPTSITE'")[0][1]);
                lblStatus.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_LBL_RPTSTATUS'")[0][1]);
                lblVisitDate.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_LBL_VISITDATE'")[0][1]);
                lblInitials.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_LBL_INITIALS'")[0][1]);
                lblPages.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_LBL_TOTALRECORDS'")[0][1]);
                lblDeletedRows.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_LBL_DELETEDROWS'")[0][1]);
                cmdBack.Text = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_BTN_BACKCRFSECTIONS'")[0][1]);
                ViewState["NoRecordsFound"] = Convert.ToString(dtLabels.Select("RESOURCEID = 'RES_MSG_NORECORDSFOUND'")[0][1]);
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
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
                AccLogHandler.LogException(strTrialName, exSetSectionType);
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
                AccLogHandler.LogException(strTrialName, exSetSectionStatus);
            }
        }

        private void TransformMREXML(string pstrXmlPrefix, Xml xmlMRE, ShowMRE penumMRE, string pstrEditRowID, int pIntCurrentPage, ref string pstrMRTableName)
        {
            try
            {
                CRFHandler objCRFHandler = new CRFHandler("CRFDeletedRows");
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
                        (Convert.ToString(ViewState["SECTIONSTATUS"]) == SectionStatus.Incomplete.ToString() || Convert.ToString(ViewState["SECTIONSTATUS"]) == SectionStatus.Deleted.ToString()))
                        blnShowSecondPass = true;
                }

                if (ViewState["MRTABLENAME"] != null)
                {
                    pstrMRTableName = Convert.ToString(ViewState["MRTABLENAME"]);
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

                    if (intTotRows != 0)
                    {
                        pnlMRE.Visible = true;
                        ctlCustomPaging.intTotalRecords = intTotRows;
                        ctlCustomPaging.intCurrentPage = Convert.ToInt32(pIntCurrentPage);
                        ViewState["TOTALROWS"] = intTotRows;
                        lblPagesVal.Text = intTotRows.ToString();
                    }
                    else
                    {
                        pnlMRE.Visible = false;

                    }

                }
                
            }
            catch (Exception ExTransformMREXML)
            {
                AccLogHandler.LogException(strTrialName, ExTransformMREXML);
            }
        }

    }
}