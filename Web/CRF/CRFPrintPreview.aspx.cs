/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : CRFPrintPreview.aspx.cs
Type : User Interface 
Description : This class is used to Print the CRF data
Author : R.SaravanaPerumal 
Copyright : Trianz
Current Version : 0.00
Created on : 08-Jul-2013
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
using System.IO;
using System.Xml;

namespace Acceliant.CRF
{
    public partial class CRFPrintPreview : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        public static string strFontsize = string.Empty;
        public static string strFontstyle = string.Empty;
        string strSponsor = string.Empty;
        string strProtocol = string.Empty;
        public int intRoleID = 0;
        double intTimeZoneDiff = 0;
        public enum SectionType
        {
            SRE = 1,
            MRE = 2,
            PUREMRE = 3,
        };
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = "";      
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
              
                if (!IsPostBack)
                {
                    Initialize();
                    Localization();
                    XmlDocument lxmlConfigFile = new XmlDocument();
                    Common objCommon = new Common();
                    objCommon.GetDataFromConfig(strTrialName, ref lxmlConfigFile);
                    XmlNode lobjXmlNodeFontSize = lxmlConfigFile.SelectSingleNode("configuration/crf/printfontsize");
                    XmlNode lobjXmlNodeFontStyle = lxmlConfigFile.SelectSingleNode("configuration/crf/printfontstyle");

                    if (lobjXmlNodeFontSize != null)
                        strFontsize = Convert.ToString(lobjXmlNodeFontSize.InnerText).ToUpper() + "pt";
                    else
                        strFontsize = "17pt";
                    if (lobjXmlNodeFontStyle != null)
                        strFontstyle = Convert.ToString(lobjXmlNodeFontStyle.InnerText);
                    else
                        strFontstyle = "Times New Roman";
                    tblTrial.Attributes.Add("Style", "font-family:'" + strFontstyle + "';font-size:" + strFontsize + "");
                    if (Convert.ToString(ViewState["CRFOBJECTID"]) == "000")
                        PrintBlankCRF();
                    else
                        PrintCRF();
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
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
                string lstrQuery = string.Empty;
                if (Request.QueryString["COLORCODE"] != null)
                    strColor = "#" + Request.QueryString["COLORCODE"].ToString();
                if (Request.QueryString["TRIALNAME"] != null)
                    strTrialName = Request.QueryString["TRIALNAME"].ToString();
                if (Request.QueryString["LOGINID"] != null)
                    strLoginID = Request.QueryString["LOGINID"].ToString();
                if (Request.QueryString["LANGUAGE"] != null)
                    strLanguage = Request.QueryString["LANGUAGE"].ToString();
                if (Request.QueryString["CRFOBJECTID"] != null)
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();
                if (Request.QueryString["SUBJECTINITIAL"] != null)
                    ViewState["SUBJECTINITIAL"] = Request.QueryString["SUBJECTINITIAL"].ToString();
                 if (Request.QueryString["SUBJECTID"] != null)
                    ViewState["SUBJECTID"] = Request.QueryString["SUBJECTID"].ToString();
                if (Request.QueryString["SITETYPE"] != null)
                    ViewState["SITETYPE"] = Request.QueryString["SITETYPE"].ToString();
                if (Request.QueryString["OPTIONSELECTED"] != null)
                    ViewState["OPTIONSELECTED"] =  Request.QueryString["OPTIONSELECTED"].ToString();
                if (Request.QueryString["SELOPTION"] != null)
                    ViewState["SELOPTION"] = Request.QueryString["SELOPTION"].ToString();
                if (Request.QueryString["DATAOPTION"] != null)
                    ViewState["DATAOPTION"] = Request.QueryString["DATAOPTION"].ToString();
                if (Request.QueryString["NOTESOPTION"] != null)
                    ViewState["NOTESOPTION"] = Request.QueryString["NOTESOPTION"].ToString();
                if (Request.QueryString["MREASSRE"] != null)
                    ViewState["MREASSRE"] = Request.QueryString["MREASSRE"].ToString();
                if (Request.QueryString["VISITSEL"] != null)
                    ViewState["VISITSEL"] = Request.QueryString["VISITSEL"].ToString();
                if (Request.QueryString["SECSEL"] != null)
                    ViewState["SECSEL"] =  Request.QueryString["SECSEL"].ToString();
                if (Request.QueryString["INCLUDEAUDIT"] != null)
                    ViewState["INCLUDEAUDIT"] = Request.QueryString["INCLUDEAUDIT"].ToString();
                if (Request.QueryString["DISPTYPE"] != null)
                    ViewState["DISPTYPE"] = Request.QueryString["DISPTYPE"].ToString();
                if (Request.QueryString["BOOKMARK"] != null)
                    ViewState["BOOKMARK"] = Request.QueryString["BOOKMARK"].ToString();
                if (Request.QueryString["chkFieldInfo"] != null)
                    ViewState["chkFieldInfo"] = Request.QueryString["chkFieldInfo"].ToString();
                if (Request.QueryString["chkFieldTypeandMaxLen"] != null)
                    ViewState["chkFieldTypeandMaxLen"] = Request.QueryString["chkFieldTypeandMaxLen"].ToString();
                if (Request.QueryString["chkFieldCodeList"] != null)
                    ViewState["chkFieldCodeList"] = Request.QueryString["chkFieldCodeList"].ToString();
                if (Request.QueryString["TIMEDIFF"] != null)
                    intTimeZoneDiff = Convert.ToDouble(Request.QueryString["TIMEDIFF"]);
                lblTrialName.Text = strTrialName;

                GlobalizationManager objGlobalization = new GlobalizationManager();
                string strResourceDesc=string.Empty;
                string lstrCRFDEPVER = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CRF_DEPLOYMENT_VERSION",ref strResourceDesc);
                lblCrfVersion.Text = lstrCRFDEPVER + ": " + Convert.ToString(ViewState["VERSIONID"]);  
                CTAdmin objCTAdmin = new CTAdmin();
                objCTAdmin.GetSponsorandProtocol(strTrialName, ref strSponsor, ref strProtocol);
                lblProtocolNo.Text = strProtocol + "," + strSponsor;
                DBHelper objDBHelper = new DBHelper(strTrialName);
                lstrQuery = "SELECT ROLEID FROM CTUSER WHERE LOGINID='" + strLoginID + "'";
                intRoleID = Convert.ToInt16(objDBHelper.ExecuteScalar(lstrQuery));           
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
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
                string[] strarrResourceId = new string[32];
                strarrResourceId[0] = "RES_LBL_CRFPRNTPREVW_SUBPRNTCRF";
                strarrResourceId[1] = "RES_BTN_SUBJECTID";
                strarrResourceId[2] = "RES_LBL_CRFPRNTPREVW_TRLNAME";
                strarrResourceId[3] = "RES_LBL_INITIALS";
                strarrResourceId[4] = "RES_LBL_CRFPRNTPREVW_SELPRNTOPT";
                strarrResourceId[5] = "RES_LBL_CRFPRNTPREVW_SUBLVLNTS";
                strarrResourceId[6] = "RES_LBL_VISITNOTES";
                strarrResourceId[7] = "RES_LBL_SECNOTES";
                strarrResourceId[8] = "RES_LBL_USER";
                strarrResourceId[9] = "RES_RETVISNOTES_POSTON";
                strarrResourceId[10] = "RES_LBL_NOTES";
                strarrResourceId[11] = "RES_LBL_CRFPRNTPREVW_NONTS";
                strarrResourceId[12] = "RES_LBL_CRFPRNTPREVW_NOTSMONTR";
                strarrResourceId[13] = "RES_LBL_CRF";
                strarrResourceId[14] = "RES_LBL_ESIGNATURE";
                strarrResourceId[15] = "RES_LBL_ESIGN_SGNBY";
                strarrResourceId[16] = "RES_LBL_ESIGN_SGNAT";
                strarrResourceId[17] = "RES_LBL_CRFPRNTPREVW_FLDNTS";
                strarrResourceId[18] = "RES_LBL_FIELDNAMECOLON";
                             
                strarrResourceId[19] = "RES_LBL_RPTUSERNAME";
                strarrResourceId[20] = "RES_LBL_RPTTIMESTAMP";
                strarrResourceId[21] = "RES_LBL_CRFFLDAUDTRL_DEVC";
                strarrResourceId[22] = "RES_LBL_CRFFLDAUDTRL_VRSN";
                strarrResourceId[23] = "RES_LBL_VISIT";
                strarrResourceId[24] = "RES_LBL_SECTION";
                strarrResourceId[25] = "RES_LBL_CRFPRINT_FIELD";
                strarrResourceId[26] = "RES_LBL_CRFFLDAUDTRL_OLDVAL";
                strarrResourceId[27] = "RES_LBL_CRFFLDAUDTRL_NVAL";
                strarrResourceId[28] = "RES_LBL_RPTSTATUS";
                strarrResourceId[29] = "RES_LBL_COMMENTS";
                strarrResourceId[30] = "RES_LBL_RPTHEADERAUDITTRIAL";
                strarrResourceId[31] = "RES_LBL_ENTRIESFOUNDCOLON";                 
                //if (ViewState["INCLUDEAUDIT"].ToString() == "NO")
                //{
                //    dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                //}
                //else
                //{
                //    dtblResources = objGlobalization.GetResourceLabelsForOthers(strLanguage, strarrResourceId);
                //}
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
               // lblPrintCRFOption.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                if (Convert.ToString(ViewState["CRFOBJECTID"]) != "000")
                    lblSubjectID.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " : " + ViewState["SUBJECTID"].ToString();
                else
                    lblSubjectID.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString() + " : ";
                lblClinicalName.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString() + " : ";
                lblInitials.Text = "|  "+dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : ";
                lblDBClinicalName.Text = strTrialName;
                lblDBInitial.Text = ViewState["SUBJECTINITIAL"].ToString();
                lblSelectedOption.Text = ViewState["OPTIONSELECTED"].ToString();
                lblOptionsSeleted.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                if (ViewState["NOTESOPTION"].ToString() != "F")
                {
                    lblSubjectLevelNotes.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                }
                ViewState["VISITNOTES"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["SECTIONNOTES"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["COLUMNHEADER1"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["COLUMNHEADER2"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["COLUMNHEADER3"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["NONOTESENTERED"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["MONITORNOTES"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["CRF"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["ESIGNATURE"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["SIGNEDBY"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["SIGNEDAT"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["FIELDNOTES"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                ViewState["FIELDNAME"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                dbgSubjectNotes.Columns[0].HeaderText = ViewState["COLUMNHEADER1"].ToString();
                dbgSubjectNotes.Columns[1].HeaderText = ViewState["COLUMNHEADER2"].ToString();
                dbgSubjectNotes.Columns[2].HeaderText = ViewState["COLUMNHEADER3"].ToString();
                int intCount = 0;
                for(int intLoop = 19; intLoop <=29; intLoop++)
                {
                    dbgAuditTrail.Columns[intCount].HeaderText = dtblResources.Rows[intLoop]["RESOURCEVALUE"].ToString();
                    intCount++;
                }
                ViewState["CRFAUDITRAIL"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString() + " : " + dtblResources.Rows[31]["RESOURCEVALUE"].ToString();                
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }

        /*
       --------------------------------------------------------------------------------------------------------------------------------
       Class Name    : AddTemplateToGridView
       Description   : This class is used to override the ITemplate Interface InstantiateIn
       Author        : R.SaravanaPerumal
       Arguments     : N/A
       Returns       : N/A
       --------------------------------------------------------------------------------------------------------------------------------
       */

        public class AddTemplateToGridView : ITemplate
        {
            ListItemType _type;
            string _colName;

            public AddTemplateToGridView(ListItemType type, string colname)
            {
                _type = type;
                _colName = colname;

            }
            void ITemplate.InstantiateIn(System.Web.UI.Control container)
            {

                switch (_type)
                {
                    case ListItemType.Item:

                        Label lblNew = new Label();
                        lblNew.DataBinding += new System.EventHandler(lblNew_DataBinding);
                        container.Controls.Add(lblNew);
                        break;
                }
            }
            void lblNew_DataBinding(object sender, EventArgs e)
            {
                Label tbx = (Label)sender;
                tbx.Width = 150;
                GridViewRow container = (GridViewRow)tbx.NamingContainer;
                object dataValue = DataBinder.Eval(container.DataItem, _colName);
                if (dataValue != DBNull.Value)
                {
                    tbx.Text = dataValue.ToString();
                }
            }
        }


        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : PrintCRF
        Description   : This Method is used to load the CRF details for Print
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void PrintCRF()
        {
            CRFHandler objCRFHandler = null;
            string strSectionName = string.Empty;
            string strSectionLabel = string.Empty;
            string strOptionSelected = string.Empty;
            VisitManagement objVisit = null;
            FieldManagement objField = null;
            SectionManagement objSection = null;
            Subject objSubject = null;
            DataTable dtblVisitList = null;
            DataTable dtblSectionList = null;
            DataTable dtblCRFNotes = null;
            DataTable dtblVisitNotes = null;
            DataTable dtblSectionNotes = null;
            DataTable dtblTempField = null;
            DataTable dtblFieldInfo = null;
            DataTable dtblTemp = null;
            DataTable dtblTempSection = null;
            DataTable dtblMonitorNotes = null;
            DataTable dtblEsigInfo = null;
            DataTable dtblFieldNote = null;
            string strVisitList = string.Empty;
            string strSectionID = string.Empty;
            Dictionary<string, string> dicVisitSectionList = null;
            string versionId = String.Empty;
            DataTable dtblPrivilege = null;
            DataTable dtblAudit = null;
            int lintLastVisit = 0;
            int lintLastSection = 0;
            try
            {
                objCRFHandler = new CRFHandler("CRFPRINT");
                if (Convert.ToString(ViewState["DISPTYPE"]) == "SECTION")
                {
                    dtblPrivilege = new DataTable();
                    objVisit = new VisitManagement();
                    objField = new FieldManagement();
                    objSection = new SectionManagement();
                    objSubject = new Subject();
                    dtblVisitList = new DataTable();
                    dtblSectionList = new DataTable();
                    dtblCRFNotes = new DataTable();
                    dtblVisitNotes = new DataTable();
                    dtblSectionNotes = new DataTable();
                    dtblTempField = new DataTable();
                    dtblFieldInfo = new DataTable();
                    dtblTemp = new DataTable();
                    dtblTempSection = new DataTable();
                    dtblMonitorNotes = new DataTable();
                    dtblEsigInfo = new DataTable();
                    dtblFieldNote = new DataTable();
                    dicVisitSectionList = new Dictionary<string, string>();
                    objVisit.GetAllVisitsForASubject(strTrialName, ViewState["CRFOBJECTID"].ToString(), intRoleID, intTimeZoneDiff, ref dtblVisitList, ref dtblSectionList, ref dtblEsigInfo, ref dtblFieldInfo);
                    lintLastVisit = Convert.ToInt32(dtblVisitList.Rows[dtblVisitList.Rows.Count - 1]["VISITID"]);
                    lintLastSection = objVisit.GetVisitLastSection(strTrialName, Convert.ToString(ViewState["CRFOBJECTID"]), lintLastVisit);                   
                    //if (Convert.ToString(ViewState["SELOPTION"]) == "V")
                    //    strVisitList = ViewState["VISITSEL"].ToString();
                    //else 
                    if (Convert.ToString(ViewState["SELOPTION"]) == "S" || Convert.ToString(ViewState["SELOPTION"]) == "V")
                    {
                        ViewState["SECSEL"].ToString();
                  
                        if (ViewState["SECSEL"].ToString().IndexOf(";") > 0)
                        {
                            string[] strarrVisitSecList = ViewState["SECSEL"].ToString().Split(';');
                            string strVisitID = string.Empty;
                            string strSectionList = string.Empty;
                        
                            for (int intCount = 0; intCount < strarrVisitSecList.Length; intCount++)
                            {
                                string[] strarrVisit = strarrVisitSecList[intCount].Split('*');
                                if (strVisitList == string.Empty)
                                {
                                    strVisitList = strarrVisit[0].ToString();
                                    strSectionID = strarrVisit[1].ToString();
                                }
                                else
                                {
                                    strVisitList = strVisitList + "," + strarrVisit[0].ToString();
                                    strSectionID = strSectionID + "," + strarrVisit[1].ToString();
                                }
                                if (strarrVisitSecList.Contains(strarrVisit[0].ToString()) == false)
                                {
                                    strVisitID = strarrVisit[0].ToString();
                                    strSectionList = strarrVisit[1].ToString();
                                    if (dicVisitSectionList.ContainsKey(strVisitID) == false)
                                        dicVisitSectionList.Add(strVisitID, strSectionList);
                                    else
                                        dicVisitSectionList[strVisitID] = dicVisitSectionList[strVisitID] + "," + strSectionList;
                                }
                            }

                        }
                        else
                        {
                            string[] strarrVisitL = ViewState["SECSEL"].ToString().Split('*');
                            strVisitList = strarrVisitL[0].ToString();
                            strSectionID = strarrVisitL[1].ToString();
                            dicVisitSectionList.Add(strVisitList, strSectionID);
                        }
                    }
                    if (Convert.ToString(ViewState["SELOPTION"]) != "E")
                    {

                        DataTable dtblTempVisitDetails = dtblVisitList.Clone();
                        DataRow[] arrdRowVisit = dtblVisitList.Select("VISITID IN (" + strVisitList + ")");
                        foreach (DataRow dRow in arrdRowVisit)
                            dtblTempVisitDetails.ImportRow(dRow);

                        dtblVisitList.Clear();
                        dtblVisitList = dtblTempVisitDetails.Copy();

                        if (Convert.ToString(ViewState["SELOPTION"]) == "S")
                        {
                            DataTable dtblTempSectionDetails = dtblSectionList.Clone();
                            DataRow[] arrdRowSection = dtblSectionList.Select("SECTIONID IN (" + strSectionID + ")");
                            foreach (DataRow dRow in arrdRowSection)
                                dtblTempSectionDetails.ImportRow(dRow);

                            dtblSectionList.Clear();
                            dtblSectionList = dtblTempSectionDetails.Copy();
                        }
                    }
                    if (ViewState["NOTESOPTION"].ToString() != "F")
                    {
                        objVisit.GetNotesForPrintPreview(strTrialName, ViewState["CRFOBJECTID"].ToString(), "", "", "CRF", ViewState["SELOPTION"].ToString(), intTimeZoneDiff, ref dtblCRFNotes);
                        dbgSubjectNotes.EmptyDataText = ViewState["NONOTESENTERED"].ToString();
                        dbgSubjectNotes.Width = 500;
                        dbgSubjectNotes.CssClass = "pdfGridview";
                        dbgSubjectNotes.DataSource = dtblCRFNotes;
                        dbgSubjectNotes.AutoGenerateColumns = false;
                        dbgSubjectNotes.ShowHeaderWhenEmpty = true;
                        dbgSubjectNotes.DataBind();
                        objVisit.GetNotesForPrintPreview(strTrialName, ViewState["CRFOBJECTID"].ToString(), "", "", "VISIT", ViewState["SELOPTION"].ToString(), intTimeZoneDiff, ref dtblVisitNotes);
                    }
                    objVisit.GetNotesForPrintPreview(strTrialName, ViewState["CRFOBJECTID"].ToString(), "", strSectionID, "SECTION", ViewState["SELOPTION"].ToString(),intTimeZoneDiff, ref dtblSectionNotes);
                    foreach (DataRow dRowVisit in dtblVisitList.Rows)
                    {
                        if (ViewState["NOTESOPTION"].ToString() != "F")
                        {
                            #region Add Visit Notes
                            pnlEntireContent.Controls.Add(new LiteralControl("<br />"));
                            Label lblVisitNotes = new Label();
                            lblVisitNotes.SkinID = "Legend";
                            lblVisitNotes.Text = ViewState["VISITNOTES"].ToString() + " : " + dRowVisit["VISITNAME"].ToString();
                            pnlEntireContent.Controls.Add(lblVisitNotes);

                            GridView dbgVisitNotes = new GridView();
                            dtblTemp = null;
                            dtblTemp = dtblVisitNotes.Clone();
                            DataRow[] arrdRow;
                            arrdRow = null;
                            arrdRow = dtblVisitNotes.Select("VISITID=" + dRowVisit["VISITID"].ToString());
                            foreach (DataRow dRow in arrdRow)
                                dtblTemp.ImportRow(dRow);

                            dbgVisitNotes.DataSource = dtblTemp;
                            dbgVisitNotes.AutoGenerateColumns = false;
                            dbgVisitNotes.Width = 500;
                            dbgVisitNotes.SkinID = "RegularGridView";
                            dbgVisitNotes.CssClass = "pdfGridview";

                            TemplateField tmpVisitNote = new TemplateField();
                            tmpVisitNote.HeaderText = ViewState["COLUMNHEADER1"].ToString();
                            tmpVisitNote.ControlStyle.CssClass = "pdfLoginCloumn";     
                            tmpVisitNote.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "LOGINID");
                            dbgVisitNotes.Columns.Add(tmpVisitNote);

                            TemplateField tmpVisitNote1 = new TemplateField();
                            tmpVisitNote1.HeaderText = ViewState["COLUMNHEADER2"].ToString();
                            tmpVisitNote1.ControlStyle.CssClass = "pdfTimestampColumn";   
                            tmpVisitNote1.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "TIMESTAMP");
                            dbgVisitNotes.Columns.Add(tmpVisitNote1);

                            TemplateField tmpVisitNote2 = new TemplateField();
                            tmpVisitNote2.HeaderText = ViewState["COLUMNHEADER3"].ToString();
                            tmpVisitNote2.ControlStyle.CssClass = "pdfNotecolumn"; 
                            tmpVisitNote2.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "NOTES");
                            dbgVisitNotes.Columns.Add(tmpVisitNote2);
                            if (dtblTemp.Rows.Count == 0)
                            {
                                dbgVisitNotes.ShowHeaderWhenEmpty = true;
                                dbgVisitNotes.EmptyDataText = ViewState["NONOTESENTERED"].ToString();
                                dbgVisitNotes.DataSource = dtblTemp;
                                dbgVisitNotes.DataBind();
                            }
                            else
                                dbgVisitNotes.DataBind();

                            pnlEntireContent.Controls.Add(dbgVisitNotes);

                            #endregion Add Visit Notes
                        }

                        DataTable dtblSectionTempTable = new DataTable();
                        dtblSectionTempTable = dtblSectionList.Clone();
                        DataRow[] arrdrowSection;
                        if (Convert.ToString(ViewState["SELOPTION"]) == "S"||Convert.ToString(ViewState["SELOPTION"]) == "V")
                            arrdrowSection = dtblSectionList.Select("VISITID=" + dRowVisit["VISITID"].ToString() + "AND SECTIONID IN(" + dicVisitSectionList[dRowVisit["VISITID"].ToString()] + ")");
                        else
                            arrdrowSection = dtblSectionList.Select("VISITID=" + dRowVisit["VISITID"].ToString());
                        foreach (DataRow dRowSec in arrdrowSection)
                            dtblSectionTempTable.ImportRow(dRowSec);


                        foreach (DataRow dRowSection in dtblSectionTempTable.Rows)
                        {
                            if (ViewState["NOTESOPTION"].ToString() != "F")
                            {
                                #region  Add section level notes
                                pnlEntireContent.Controls.Add(new LiteralControl("<br />"));
                                if (Convert.ToString(ViewState["BOOKMARK"]) == "YES")
                                {
                                    string lstrDiv = "<div style=\"color:#f1f5f8; visibility:block; page-break-before: always\">" + dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONNAME"].ToString() + "</div>";
                                    pnlEntireContent.Controls.Add(new LiteralControl(lstrDiv));
                                }
                                Label lblSectionNotes = new Label();
                                lblSectionNotes.SkinID = "Legend";
                                lblSectionNotes.Text = ViewState["SECTIONNOTES"].ToString() + " : " + dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONLABEL"].ToString();
                                pnlEntireContent.Controls.Add(lblSectionNotes);

                                GridView dbgSectionNotes = new GridView();
                                dtblTempSection = null;
                                dtblTempSection = dtblSectionNotes.Clone();
                                DataRow[] arrdRowSection;
                                arrdRowSection = null;
                                arrdRowSection = dtblSectionNotes.Select("VISITID=" + dRowVisit["VISITID"].ToString() + " AND SECTIONID=" + dRowSection["SECTIONID"].ToString() + " AND PRIORITY='S'");
                                foreach (DataRow dRow in arrdRowSection)
                                    dtblTempSection.ImportRow(dRow);

                                dbgSectionNotes.DataSource = dtblTempSection;
                                dbgSectionNotes.AutoGenerateColumns = false;
                                dbgSectionNotes.Width = 500;
                                dbgSectionNotes.SkinID = "RegularGridView";
                                dbgSectionNotes.CssClass = "pdfGridview";

                                TemplateField tmpSection = new TemplateField();
                                tmpSection.HeaderText = ViewState["COLUMNHEADER1"].ToString();
                                //lname.HeaderStyle.Width = 50;
                                tmpSection.ControlStyle.CssClass = "pdfLoginCloumn";                                
                                tmpSection.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "LOGINID");
                                dbgSectionNotes.Columns.Add(tmpSection);

                                TemplateField tmpSection1 = new TemplateField();
                                tmpSection1.HeaderText = ViewState["COLUMNHEADER2"].ToString();
                                tmpSection1.ControlStyle.CssClass = "pdfTimestampColumn";   
                                tmpSection1.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "TIMESTAMP");
                                dbgSectionNotes.Columns.Add(tmpSection1);

                                TemplateField tmpSection2 = new TemplateField();
                                tmpSection2.HeaderText = ViewState["COLUMNHEADER3"].ToString();
                                tmpSection2.ControlStyle.CssClass = "pdfNotecolumn"; 
                                //tmpSection2.HeaderStyle.Width = 250;
                                tmpSection2.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "NOTES");
                                dbgSectionNotes.Columns.Add(tmpSection2);
                                if (dtblTempSection.Rows.Count == 0)
                                {
                                    dbgSectionNotes.ShowHeaderWhenEmpty = true;
                                    dbgSectionNotes.EmptyDataText = ViewState["NONOTESENTERED"].ToString();
                                    dbgSectionNotes.DataSource = dtblTempSection;
                                    dbgSectionNotes.DataBind();
                                }
                                else
                                    dbgSectionNotes.DataBind();

                                pnlEntireContent.Controls.Add(dbgSectionNotes);
                                #endregion Add section level notes
                            }

                            if (ViewState["NOTESOPTION"].ToString() != "F")
                            {
                                #region Add Monitor notes
                                pnlEntireContent.Controls.Add(new LiteralControl("<br />"));

                                Label lblMonitorNotes = new Label();
                                lblMonitorNotes.SkinID = "Legend";
                                lblMonitorNotes.Text = ViewState["MONITORNOTES"].ToString() + " : " + dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONLABEL"].ToString();
                                pnlEntireContent.Controls.Add(lblMonitorNotes);

                                GridView dbgMonitorNotes = new GridView();
                                dtblMonitorNotes = null;
                                dtblMonitorNotes = dtblSectionNotes.Clone();
                                DataRow[] arrdRowMonitor = null;
                                arrdRowMonitor = dtblSectionNotes.Select("VISITID=" + dRowVisit["VISITID"].ToString() + " AND SECTIONID=" + dRowSection["SECTIONID"].ToString() + " AND PRIORITY='M'");
                                foreach (DataRow dRow in arrdRowMonitor)
                                    dtblMonitorNotes.ImportRow(dRow);

                                dbgMonitorNotes.DataSource = dtblMonitorNotes;
                                dbgMonitorNotes.AutoGenerateColumns = false;
                                dbgMonitorNotes.Width = 500;
                                dbgMonitorNotes.SkinID = "RegularGridView";
                                dbgMonitorNotes.CssClass = "pdfGridview";

                                TemplateField tmpMonitor = new TemplateField();
                                tmpMonitor.HeaderText = ViewState["COLUMNHEADER1"].ToString();
                                //tmpMonitor.HeaderStyle.Width = 50;
                                tmpMonitor.ControlStyle.CssClass = "pdfLoginCloumn";
                                tmpMonitor.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "LOGINID");
                                dbgMonitorNotes.Columns.Add(tmpMonitor);

                                TemplateField tmpMonitor1 = new TemplateField();
                                tmpMonitor1.HeaderText = ViewState["COLUMNHEADER2"].ToString();
                                tmpMonitor1.ControlStyle.CssClass = "pdfTimestampColumn";   
                                tmpMonitor1.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "TIMESTAMP");
                                dbgMonitorNotes.Columns.Add(tmpMonitor1);

                                TemplateField tmpMonitor2 = new TemplateField();
                                tmpMonitor2.HeaderText = ViewState["COLUMNHEADER3"].ToString();
                                tmpMonitor2.ControlStyle.CssClass = "pdfNotecolumn"; 
                                //tmpMonitor2.HeaderStyle.Width = 250;
                                tmpMonitor2.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "NOTES");
                                dbgMonitorNotes.Columns.Add(tmpMonitor2);

                                if (dtblMonitorNotes.Rows.Count == 0)
                                {
                                    dbgMonitorNotes.ShowHeaderWhenEmpty = true;
                                    dbgMonitorNotes.EmptyDataText = ViewState["NONOTESENTERED"].ToString();
                                    dbgMonitorNotes.DataSource = dtblMonitorNotes;
                                    dbgMonitorNotes.DataBind();
                                }
                                else
                                    dbgMonitorNotes.DataBind();

                                pnlEntireContent.Controls.Add(dbgMonitorNotes);
                                #endregion Add Monitor notes
                            }

                            #region Add Section Details
                            Xml objXMLCtrl = new Xml();
                            pnlEntireContent.Controls.Add(new LiteralControl("<br />"));
                            string strSectionType = string.Empty;
                            string strMRETableName = string.Empty;
                            string strMRTableID = string.Empty;
                            string strMRENoOfRows = string.Empty;
                            string strSectionJS = string.Empty;
                            string strMRType = string.Empty;
                            int intNoOfRows = 0;
                            string strPrefix = string.Empty;
                            ShowMRE enumSHowMRE = ShowMRE.MREasSRE;

                            Table tblSectionDetails = new Table();
                            tblSectionDetails.CellPadding = 2;
                            tblSectionDetails.CellSpacing = 2;
                            tblSectionDetails.Width = 500;
                            tblSectionDetails.BorderWidth = 1;
                            tblSectionDetails.Attributes.Add("Style", "font-family:'" + strFontstyle + "';font-size:" + strFontsize + ";border: 1px solid #6DBCD0; background-color: White;");                           

                            TableRow trSectionFirstRow = new TableRow();
                            TableCell tcSectionFirstRowCell0 = new TableCell();
                            tcSectionFirstRowCell0.Text = ViewState["CRF"].ToString() + " : " + dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONLABEL"].ToString();
                            trSectionFirstRow.Controls.Add(tcSectionFirstRowCell0);
                            trSectionFirstRow.CssClass = "ContentHeader";
                            tblSectionDetails.Controls.Add(trSectionFirstRow);
                            pnlEntireContent.Controls.Add(tblSectionDetails);
                            versionId = objSubject.GetSubjectVersion(strTrialName, ViewState["CRFOBJECTID"].ToString());
                            objSection.GetSectionType(strTrialName, dRowSection["SECTIONID"].ToString(), versionId, ref strSectionType);
                            objCRFHandler.TransformSREXMLEDC(strTrialName, objXMLCtrl, versionId, ViewState["CRFOBJECTID"].ToString(), dRowVisit["VISITID"].ToString(), dRowSection["SECTIONID"].ToString(), Convert.ToBoolean(ViewState["DATAOPTION"]),
                                                                 "N", dtblPrivilege, SectionStatus.Incomplete.ToString(), ref strSectionName, ref strSectionLabel, ref strSectionJS, "CRFPRINT");
                            lblSectionJS.Text += strSectionJS;
                            pnlEntireContent.Controls.Add(objXMLCtrl);
                            if (strSectionType != Convert.ToString(SectionType.SRE))
                            {
                                Xml objMREXMLCtrl = new Xml();
                                objSection.GetMRTableNameAndID(strTrialName, dRowSection["SECTIONID"].ToString(), versionId, ref strMRETableName, ref strMRTableID);
                                objSection.GetMRTypeAndFixedRows(strTrialName, dRowSection["SECTIONID"].ToString(), versionId, ref strMRType, ref strMRENoOfRows);

                                if (Convert.ToString(ViewState["MREASSRE"]) == "0")
                                    strPrefix = "MR";
                                else
                                    strPrefix = "MRSR";
                                enumSHowMRE = ShowMRE.MREasSRE;
                                objCRFHandler.TransformMREXMLEDC(strTrialName,strLanguage,objMREXMLCtrl,versionId,ViewState["CRFOBJECTID"].ToString(),dRowVisit["VISITID"].ToString(),dRowSection["SECTIONID"].ToString(),dRowSection["SECTIONNAME"].ToString(),strMRETableName,strPrefix,
                                    enumSHowMRE,Convert.ToInt32(strMRENoOfRows),SectionStatus.Incomplete.ToString(),Convert.ToBoolean(ViewState["DATAOPTION"]),string.Empty, 1, string.Empty, "N", dtblPrivilege, MREType.DefinedSeries.ToString(), 1000,ref intNoOfRows,"CRFPRINT");
                                
                                pnlEntireContent.Controls.Add(objMREXMLCtrl);
                            }

                           
                           
                            #endregion Add Section Details

                            if (Convert.ToBoolean(ViewState["DATAOPTION"]) == true)
                            {
                                #region Add E-Signature Details
                                if (dRowSection["ESIGSTATUS"].ToString() == "RQ" || dRowSection["ESIGSTATUS"].ToString() == "SD")
                                {

                                    DataTable dtblEsigTemp = new DataTable();
                                    dtblEsigTemp = dtblEsigInfo.Clone();
                                    DataRow[] arrdrowEsig = dtblEsigInfo.Select("VISITID=" + dRowVisit["VISITID"].ToString() + " AND SECTIONID=" + dRowSection["SECTIONID"].ToString());
                                    foreach (DataRow dRowEsig in arrdrowEsig)
                                        dtblEsigTemp.ImportRow(dRowEsig);
                                    pnlEntireContent.Controls.Add(new LiteralControl("<br />"));

                                    // Code to create a table
                                    if (dtblEsigTemp.Rows.Count > 0)
                                    {
                                        Table tblSignature = new Table();
                                        tblSignature.CellPadding = 2;
                                        tblSignature.CellSpacing = 2;
                                        tblSignature.Width = 500;
                                        tblSignature.BorderWidth = 1;
                                        tblSignature.Attributes.Add("Style", "font-family:'" + strFontstyle + "';font-size:" + strFontsize + ";border: 1px solid #6DBCD0; background-color: White;");


                                        TableRow trFirstRow = new TableRow();
                                        TableCell tcFirstRowCell0 = new TableCell();
                                        tcFirstRowCell0.Text = ViewState["ESIGNATURE"].ToString() + " : " + dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONLABEL"].ToString();
                                        tcFirstRowCell0.ColumnSpan = 2;
                                        trFirstRow.Controls.Add(tcFirstRowCell0);
                                        trFirstRow.CssClass = "ContentHeader";
                                        tblSignature.Controls.Add(trFirstRow);
                                        TableRow trSecondRow = new TableRow();
                                        TableCell tcSecondRowCell0 = new TableCell();
                                        tcSecondRowCell0.Text = dtblEsigTemp.Rows[0]["CONTEXT"].ToString();
                                        tcSecondRowCell0.ColumnSpan = 2;
                                        trSecondRow.Controls.Add(tcSecondRowCell0);
                                        tblSignature.Controls.Add(trSecondRow);

                                        TableRow trThirdRow = new TableRow();
                                        TableCell tcThirdRowCell0 = new TableCell();
                                        tcThirdRowCell0.Text = ViewState["SIGNEDBY"].ToString() + " :";
                                        tcThirdRowCell0.Width = 90;
                                        trThirdRow.Controls.Add(tcThirdRowCell0);
                                        TableCell tcThirdRowCell1 = new TableCell();
                                        if (dRowSection["ESIGSTATUS"].ToString() == "SD")
                                            tcThirdRowCell1.Text = dtblEsigTemp.Rows[0]["SIGNERNAME"].ToString();
                                        else
                                            tcThirdRowCell1.Text = "";
                                        tcThirdRowCell1.CssClass = "PageText";
                                        trThirdRow.Controls.Add(tcThirdRowCell1);
                                        tblSignature.Controls.Add(trThirdRow);

                                        TableRow trFourthRow = new TableRow();
                                        TableCell tcFourthRowCell0 = new TableCell();
                                        tcFourthRowCell0.Text = ViewState["SIGNEDAT"].ToString() + " :";
                                        tcFourthRowCell0.Width = 90;
                                        trFourthRow.Controls.Add(tcFourthRowCell0);
                                        TableCell tcFourthRowCell1 = new TableCell();
                                        if (dRowSection["ESIGSTATUS"].ToString() == "SD")
                                            tcFourthRowCell1.Text = dtblEsigTemp.Rows[0]["TIMESTAMP"].ToString();
                                        else
                                            tcFourthRowCell1.Text = "";
                                        tcFourthRowCell1.CssClass = "PageText";
                                        trFourthRow.Controls.Add(tcFourthRowCell1);
                                        tblSignature.Controls.Add(trFourthRow);

                                        pnlEntireContent.Controls.Add(tblSignature);
                                        pnlEntireContent.Controls.Add(new LiteralControl("<br />"));
                                    }

                                }
                                #endregion Add E-Signature Details
                            }
                            if (ViewState["NOTESOPTION"].ToString() != "F")
                            {
                                #region Add Field Details
                             
                                pnlEntireContent.Controls.Add(new LiteralControl("<br />"));

                                Label lblFieldNotes = new Label();
                                lblFieldNotes.SkinID = "Legend";
                                lblFieldNotes.Text = ViewState["FIELDNOTES"].ToString() + " : " + dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONLABEL"].ToString();
                                pnlEntireContent.Controls.Add(lblFieldNotes);

                                GridView dbgFieldNotes = new GridView();
                                objField.GetFieldNotes(strTrialName, dRowSection["SECTIONID"].ToString(),ViewState["CRFOBJECTID"].ToString(), ref dtblFieldNote);

                                dbgFieldNotes.DataSource = dtblFieldNote;
                                dbgFieldNotes.AutoGenerateColumns = false;
                                dbgFieldNotes.Width = 500;
                                dbgFieldNotes.SkinID = "RegularGridView";
                                dbgFieldNotes.CssClass = "pdfGridview";

                                TemplateField tmpFieldNote = new TemplateField();
                                tmpFieldNote.HeaderText = ViewState["FIELDNAME"].ToString();
                                tmpFieldNote.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "FIELDLABEL");
                                dbgFieldNotes.Columns.Add(tmpFieldNote);

                                TemplateField tmpFieldNote1 = new TemplateField();
                                tmpFieldNote1.HeaderText = ViewState["COLUMNHEADER3"].ToString();
                                tmpFieldNote1.ControlStyle.CssClass = "pdfNotecolumn"; 
                                tmpFieldNote1.ItemTemplate = new AddTemplateToGridView(ListItemType.Item, "NOTES");
                                dbgFieldNotes.Columns.Add(tmpFieldNote1);

                                dbgFieldNotes.Columns[0].ItemStyle.Width = 100;
                                dbgFieldNotes.Columns[1].ItemStyle.Width = 150;
                                dbgFieldNotes.Columns[0].ItemStyle.Wrap = false;


                                if (dtblFieldNote.Rows.Count == 0)
                                {
                                    dbgFieldNotes.ShowHeaderWhenEmpty = true;
                                    dbgFieldNotes.EmptyDataText = ViewState["NONOTESENTERED"].ToString();
                                    dbgFieldNotes.DataSource = dtblTempField;
                                    dbgFieldNotes.DataBind();
                                }
                                else
                                    dbgFieldNotes.DataBind();

                                pnlEntireContent.Controls.Add(dbgFieldNotes);
                                #endregion Add Field Details
                            }
                        }
                    }
                }
                if (Convert.ToString(ViewState["DISPTYPE"]) == "AUDIT")
                {
                    if (ViewState["INCLUDEAUDIT"].ToString() == "YES")
                    {
                        AuditTrails objAuditTrail = new AuditTrails();                                              
                        dtblAudit = new DataTable();
                        User objUser = new User();
                        double lstrTimeDiffGMT = Convert.ToDouble(Session["TimeDiffGMT"]);                  
                        objAuditTrail.GetAuditTrailForBulkPrint(strTrialName, ViewState["CRFOBJECTID"].ToString(), Convert.ToString(lstrTimeDiffGMT), ref dtblAudit);
                        pnlEntireContent.Controls.Add(new LiteralControl("<br />"));
                        Table tblAuditDetails = new Table();
                        tblAuditDetails.CellPadding = 2;
                        tblAuditDetails.CellSpacing = 2;
                        tblAuditDetails.Width = 500;
                        tblAuditDetails.BorderWidth = 1;
                        tblAuditDetails.Attributes.Add("Style", "font-family:'" + strFontstyle + "';font-size:" + strFontsize + ";border: 1px solid #6DBCD0; background-color: White;");

                        TableRow trSectionFirstRow = new TableRow();
                        TableCell tcSectionFirstRowCell0 = new TableCell();
                        tcSectionFirstRowCell0.ForeColor = System.Drawing.Color.Red;
                        tcSectionFirstRowCell0.Text = ViewState["CRFAUDITRAIL"].ToString() + " " + dtblAudit.Rows.Count;
                        trSectionFirstRow.Controls.Add(tcSectionFirstRowCell0);
                        trSectionFirstRow.CssClass = "ContentHeader";
                        tblAuditDetails.Controls.Add(trSectionFirstRow);
                        pnlEntireContent.Controls.Add(tblAuditDetails);
                        if (dtblAudit.Rows.Count > 0)
                        {
                            pnlAuditTrailHide.Visible = true;
                            dbgAuditTrail.DataSource = dtblAudit;
                            dbgAuditTrail.DataBind();
                        }
                    }
                }
                if (Convert.ToBoolean(ViewState["DATAOPTION"]) == true)
                {
                    if (Convert.ToInt32(dtblVisitList.Rows[0]["VISITID"]) == lintLastVisit && Convert.ToInt32(dtblSectionList.Rows[0]["SECTIONID"]) == lintLastSection)
                    {
                        #region Add E-Signature Details
                        int i;
                        for (i = 0; i < dtblEsigInfo.Rows.Count; i++)
                        {
                            if (Convert.ToString(dtblEsigInfo.Rows[i]["VISITID"]) == string.Empty && Convert.ToString(dtblEsigInfo.Rows[i]["SECTIONID"]) == string.Empty)
                            {
                                if (Convert.ToString(dtblEsigInfo.Rows[i]["LOGINID"]) != string.Empty && Convert.ToString(dtblEsigInfo.Rows[i]["SIGNERNAME"]) != string.Empty
                                    && Convert.ToString(dtblEsigInfo.Rows[i]["TIMESTAMP"]) != string.Empty)
                                {
                                    pnlEsignDetails.Controls.Add(new LiteralControl("<br />"));
                                    Table tblSignature = new Table();
                                    tblSignature.CellPadding = 2;
                                    tblSignature.CellSpacing = 2;
                                    // tblSignature.Width = 800;
                                    tblSignature.BorderWidth = 1;
                                    tblSignature.Attributes.Add("Style", "font-family:'" + strFontstyle + "';font-size:" + strFontsize + ";border: 1px solid #6DBCD0; background-color: White;");

                                    TableRow trFirstRow = new TableRow();
                                    TableCell tcFirstRowCell0 = new TableCell();
                                    tcFirstRowCell0.Text = ViewState["ESIGNATURE"].ToString() + " : " + Convert.ToString(ViewState["SUBJECTID"]);
                                    tcFirstRowCell0.ColumnSpan = 2;
                                    trFirstRow.Controls.Add(tcFirstRowCell0);
                                    trFirstRow.CssClass = "ContentHeader";
                                    tblSignature.Controls.Add(trFirstRow);

                                    TableRow trSecondRow = new TableRow();
                                    TableCell tcSecondRowCell0 = new TableCell();
                                    tcSecondRowCell0.Text = dtblEsigInfo.Rows[i]["CONTEXT"].ToString();
                                    tcSecondRowCell0.ColumnSpan = 2;
                                    trSecondRow.Controls.Add(tcSecondRowCell0);
                                    tblSignature.Controls.Add(trSecondRow);

                                    TableRow trThirdRow = new TableRow();
                                    TableCell tcThirdRowCell0 = new TableCell();
                                    tcThirdRowCell0.Text = ViewState["SIGNEDBY"].ToString() + " :" + dtblEsigInfo.Rows[i]["SIGNERNAME"].ToString();
                                    tcThirdRowCell0.ColumnSpan = 2;
                                    trThirdRow.Controls.Add(tcThirdRowCell0);
                                    tcThirdRowCell0.CssClass = "PageText";
                                    tblSignature.Controls.Add(trThirdRow);

                                    TableRow trFourthRow = new TableRow();
                                    TableCell tcFourthRowCell0 = new TableCell();
                                    tcFourthRowCell0.Text = ViewState["SIGNEDAT"].ToString() + " :" + dtblEsigInfo.Rows[i]["TIMESTAMP"].ToString();
                                    tcFourthRowCell0.ColumnSpan = 2;
                                    trFourthRow.Controls.Add(tcFourthRowCell0);
                                    tcFourthRowCell0.CssClass = "PageText";
                                    tblSignature.Controls.Add(trFourthRow);

                                    pnlEsignDetails.Controls.Add(tblSignature);
                                    pnlEsignDetails.Controls.Add(new LiteralControl("<br />"));
                                    pnlEsignDetailsHide.Visible = true;
                                }
                            }
                        }
                        #endregion Add E-Signature Details
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objSubject !=null)
                {
                    objSubject = null;
                }
                if (objVisit != null)
                {
                    objVisit = null;
                }
                if (objSection != null)
                {
                    objSection = null;
                }
                if (objField != null)
                {
                    objField = null;
                }
                if (dtblVisitList != null)
                {
                    dtblVisitList.Dispose();
                }
                if (dtblSectionList != null)
                {
                    dtblSectionList.Dispose();
                }
                if (dtblCRFNotes != null)
                {
                    dtblCRFNotes.Dispose();
                }
                if (dtblVisitNotes != null)
                {
                    dtblVisitNotes.Dispose();
                }
                if (dtblSectionNotes != null)
                {
                    dtblSectionNotes.Dispose();
                }
                if (dtblTempField != null)
                {
                    dtblTempField.Dispose();
                }
                if (dtblFieldInfo != null)
                {
                    dtblFieldInfo.Dispose();
                }
                if (dtblTemp != null)
                {
                    dtblTemp.Dispose();
                }
                if (dtblTempSection != null)
                {
                    dtblTempSection.Dispose();
                }
                if (dtblMonitorNotes != null)
                {
                    dtblMonitorNotes.Dispose();
                }
                if (dtblEsigInfo != null)
                {
                    dtblEsigInfo.Dispose();
                }
                if (dtblFieldNote != null)
                {
                    dtblFieldNote.Dispose();
                }

                if (Convert.ToBoolean(ViewState["DATAOPTION"]) == false)
                {
                    ViewState["CRFOBJECTID"] = "000";
                }
            }
        }

        protected void dbgSubjectNotes_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                Label lblPostedOn = (Label)e.Row.Cells[1].FindControl("lblPostedOn");
                Label lblNotes = (Label)e.Row.Cells[2].FindControl("lblNotes");
                
                lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID"));
                lblNotes.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "NOTES"));
                lblPostedOn.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"));
            }
        }

        protected void dbgAuditTrail_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                Label lblUserName = (Label)e.Row.Cells[0].FindControl("lblUserName");
                Label lblTimeStamp = (Label)e.Row.Cells[1].FindControl("lblTimeStamp");
                Label lblDeviceType = (Label)e.Row.Cells[2].FindControl("lblDeviceType");
                Label lblVersionID = (Label)e.Row.Cells[3].FindControl("lblVersionID");
                Label lblVisitName = (Label)e.Row.Cells[4].FindControl("lblVisitName");
                Label lblSectionLabel = (Label)e.Row.Cells[5].FindControl("lblSectionLabel");
                Label lblFieldName = (Label)e.Row.Cells[6].FindControl("lblFieldName");
                Label lblOldValue = (Label)e.Row.Cells[7].FindControl("lblOldValue");
                Label lblValue = (Label)e.Row.Cells[8].FindControl("lblValue");
                Label lblDescription = (Label)e.Row.Cells[9].FindControl("lblDescription");
                Label lblComments = (Label)e.Row.Cells[10].FindControl("lblComments");
                
                lblUserName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIRSTNAME")) + " " + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LASTNAME")) + "(" + Convert.ToString(DataBinder.Eval(e.Row.DataItem, "LOGINID")) + ")";
                lblTimeStamp.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "TIMESTAMP"))+" GMT";
                lblDeviceType.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DEVICETYPE"));
                lblVersionID.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VERSIONID"));

                lblVisitName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VISITNAME"));
                lblSectionLabel.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "SECTIONLABEL"));
                lblFieldName.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "FIELDNAME"));

                lblOldValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "OLDVALUE"));
                lblValue.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "VALUE"));
                lblDescription.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "DESCRIPTION"));
                lblComments.Text = Convert.ToString(DataBinder.Eval(e.Row.DataItem, "COMMENTS"));
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : PrintBlankCRF
        Description   : This Method is used to load the Blank CRF field details for Print
        Author        : S.Mohammed Kabir Rebai
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */

      
        private void PrintBlankCRF()
        {
            CRFHandler objCRFHandler = null;
            string strSectionName = string.Empty;
            string strSectionLabel = string.Empty;
            string strOptionSelected = string.Empty;
            VisitManagement objVisit = null;
            FieldManagement objField = null;
            SectionManagement objSection = null;
            Subject objSubject = null;
            DataTable dtblVisitList = null;
            DataTable dtblSectionList = null;
            DataTable dtblCRFNotes = null;
            DataTable dtblVisitNotes = null;
            DataTable dtblSectionNotes = null;
            DataTable dtblTempField = null;
            DataTable dtblFieldInfo = null;
            DataTable dtblTemp = null;
            DataTable dtblTempSection = null;
            DataTable dtblMonitorNotes = null;
            DataTable dtblEsigInfo = null;
            DataTable dtblFieldNote = null;
            string strVisitList = string.Empty;
            string strSectionID = string.Empty;
            Dictionary<string, string> dicVisitSectionList = null;
            DataTable dtblPrivilege = null;
            string versionId = String.Empty;
            try
            {
                if (Convert.ToString(ViewState["CRFOBJECTID"]) == string.Empty)
                    ViewState["CRFOBJECTID"] = "000";
                objCRFHandler = new CRFHandler("CRFPRINT", Convert.ToString(ViewState["chkFieldInfo"]), Convert.ToString(ViewState["chkFieldTypeandMaxLen"]), Convert.ToString(ViewState["chkFieldCodeList"]));
                if (Convert.ToString(ViewState["DISPTYPE"]) == "SECTION")
                {
                    dtblPrivilege = new DataTable();
                    objVisit = new VisitManagement();
                    objField = new FieldManagement();
                    objSection = new SectionManagement();
                    objSubject = new Subject();
                    dtblVisitList = new DataTable();
                    dtblSectionList = new DataTable();
                    dtblCRFNotes = new DataTable();
                    dtblVisitNotes = new DataTable();
                    dtblSectionNotes = new DataTable();
                    dtblTempField = new DataTable();
                    dtblFieldInfo = new DataTable();
                    dtblTemp = new DataTable();
                    dtblTempSection = new DataTable();
                    dtblMonitorNotes = new DataTable();
                    dtblEsigInfo = new DataTable();
                    dtblFieldNote = new DataTable();
                    dicVisitSectionList = new Dictionary<string, string>();

                    objVisit.GetAllVisitsForASubject(strTrialName, ViewState["CRFOBJECTID"].ToString(), intRoleID,intTimeZoneDiff,ref dtblVisitList, ref dtblSectionList, ref dtblEsigInfo, ref dtblFieldInfo);
                    if (Convert.ToString(ViewState["SELOPTION"]) == "V")
                        strVisitList = ViewState["VISITSEL"].ToString();
                    else if (Convert.ToString(ViewState["SELOPTION"]) == "S")
                    {
                        ViewState["SECSEL"].ToString();

                        if (ViewState["SECSEL"].ToString().IndexOf(";") > 0)
                        {
                            string[] strarrVisitSecList = ViewState["SECSEL"].ToString().Split(';');
                            string strVisitID = string.Empty;
                            string strSectionList = string.Empty;

                            for (int intCount = 0; intCount < strarrVisitSecList.Length; intCount++)
                            {
                                string[] strarrVisit = strarrVisitSecList[intCount].Split('*');
                                if (strVisitList == string.Empty)
                                {
                                    strVisitList = strarrVisit[0].ToString();
                                    strSectionID = strarrVisit[1].ToString();
                                }
                                else
                                {
                                    strVisitList = strVisitList + "," + strarrVisit[0].ToString();
                                    strSectionID = strSectionID + "," + strarrVisit[1].ToString();
                                }
                                if (strarrVisitSecList.Contains(strarrVisit[0].ToString()) == false)
                                {
                                    strVisitID = strarrVisit[0].ToString();
                                    strSectionList = strarrVisit[1].ToString();
                                    if (dicVisitSectionList.ContainsKey(strVisitID) == false)
                                        dicVisitSectionList.Add(strVisitID, strSectionList);
                                    else
                                        dicVisitSectionList[strVisitID] = dicVisitSectionList[strVisitID] + "," + strSectionList;
                                }
                            }

                        }
                        else
                        {
                            string[] strarrVisitL = ViewState["SECSEL"].ToString().Split('*');
                            strVisitList = strarrVisitL[0].ToString();
                            strSectionID = strarrVisitL[1].ToString();
                            dicVisitSectionList.Add(strVisitList, strSectionID);
                        }
                    }
                    if (Convert.ToString(ViewState["SELOPTION"]) != "E")
                    {

                        DataTable dtblTempVisitDetails = dtblVisitList.Clone();
                        DataRow[] arrdRowVisit = dtblVisitList.Select("VISITID IN (" + strVisitList + ")");
                        foreach (DataRow dRow in arrdRowVisit)
                            dtblTempVisitDetails.ImportRow(dRow);

                        dtblVisitList.Clear();
                        dtblVisitList = dtblTempVisitDetails.Copy();

                        if (Convert.ToString(ViewState["SELOPTION"]) == "S")
                        {
                            DataTable dtblTempSectionDetails = dtblSectionList.Clone();
                            DataRow[] arrdRowSection = dtblSectionList.Select("SECTIONID IN (" + strSectionID + ") AND VISITID IN(" + strVisitList + ")");
                            foreach (DataRow dRow in arrdRowSection)
                                dtblTempSectionDetails.ImportRow(dRow);

                            dtblSectionList.Clear();
                            dtblSectionList = dtblTempSectionDetails.Copy();
                        }
                    }

                    objVisit.GetNotesForPrintPreview(strTrialName, ViewState["CRFOBJECTID"].ToString(), "", strSectionID, "SECTION", ViewState["SELOPTION"].ToString(), intTimeZoneDiff,ref dtblSectionNotes);
                    foreach (DataRow dRowVisit in dtblVisitList.Rows)
                    {       
                        DataTable dtblSectionTempTable = new DataTable();
                        dtblSectionTempTable = dtblSectionList.Clone();
                        DataRow[] arrdrowSection;
                        if (Convert.ToString(ViewState["SELOPTION"]) == "S")
                            arrdrowSection = dtblSectionList.Select("VISITID=" + dRowVisit["VISITID"].ToString() + "AND SECTIONID IN(" + dicVisitSectionList[dRowVisit["VISITID"].ToString()] + ")");
                        else
                            arrdrowSection = dtblSectionList.Select("VISITID=" + dRowVisit["VISITID"].ToString());
                        foreach (DataRow dRowSec in arrdrowSection)
                            dtblSectionTempTable.ImportRow(dRowSec);

                        foreach (DataRow dRowSection in dtblSectionTempTable.Rows)
                        { 
                            #region Add Section Details
                            Xml objXMLCtrl = new Xml();
                            pnlEntireContent.Controls.Add(new LiteralControl("<br />"));
                            string strSectionType = string.Empty;
                            string strMRETableName = string.Empty;
                            string strMRTableID = string.Empty;
                            string strMRENoOfRows = string.Empty;
                            string strSectionJS = string.Empty;
                            string strMRType = string.Empty;
                            int intNoOfRows = 0;
                            string strPrefix = string.Empty;
                            ShowMRE enumSHowMRE = ShowMRE.MREasSRE;

                            Table tblSectionDetails = new Table();
                            tblSectionDetails.CellPadding = 2;
                            tblSectionDetails.CellSpacing = 2;
                            tblSectionDetails.Width = 500;
                            tblSectionDetails.BorderWidth = 1;
                            tblSectionDetails.Attributes.Add("Style", "font-family:'" + strFontstyle + "';font-size:" + strFontsize + ";border: 1px solid #6DBCD0; background-color: White;");

                            TableRow trSectionFirstRow = new TableRow();
                            TableCell tcSectionFirstRowCell0 = new TableCell();
                            //Section Name Removed For Lupin
                            tcSectionFirstRowCell0.Text = dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONLABEL"].ToString() + " (" + dRowSection["SECTIONNAME"].ToString() + ")";
                            //tcSectionFirstRowCell0.Text = dRowVisit["VISITNAME"].ToString() + ">>" + dRowSection["SECTIONLABEL"].ToString();
                            trSectionFirstRow.Controls.Add(tcSectionFirstRowCell0);
                            trSectionFirstRow.CssClass = "ContentHeader";
                            tblSectionDetails.Controls.Add(trSectionFirstRow);
                            pnlEntireContent.Controls.Add(tblSectionDetails);
                            versionId = objSubject.GetLatestVersion(strTrialName);
                            objSection.GetSectionType(strTrialName, dRowSection["SECTIONID"].ToString(), versionId, ref strSectionType);
                            objCRFHandler.TransformSREXMLEDC(strTrialName, objXMLCtrl, versionId, ViewState["CRFOBJECTID"].ToString(), dRowVisit["VISITID"].ToString(), dRowSection["SECTIONID"].ToString(), Convert.ToBoolean(ViewState["DATAOPTION"]),
                                                                "N", dtblPrivilege, SectionStatus.Incomplete.ToString(), ref strSectionName, ref strSectionLabel, ref strSectionJS,"CRFPRINT");
                            lblSectionJS.Text += strSectionJS;
                            pnlEntireContent.Controls.Add(objXMLCtrl);
                            if (strSectionType != Convert.ToString(SectionType.SRE))
                            {
                                Xml objMRESREXMLCtrl = new Xml();                                
                                objSection.GetMRTableNameAndID(strTrialName, dRowSection["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strMRETableName, ref strMRTableID);
                                objSection.GetMRTypeAndFixedRows(strTrialName, dRowSection["SECTIONID"].ToString(), ViewState["VERSIONID"].ToString(), ref strMRType, ref strMRENoOfRows);
                               if (strMRType == "DefinedSeries")
                                    strPrefix = "MR";
                                else
                                strPrefix = "MRSR";
                                enumSHowMRE = ShowMRE.MREasSRE;
                                objCRFHandler.TransformMREXMLEDC(strTrialName, strLanguage, objMRESREXMLCtrl, ViewState["VERSIONID"].ToString(), ViewState["CRFOBJECTID"].ToString(),
                                                                 dRowVisit["VISITID"].ToString(), dRowSection["SECTIONID"].ToString(), dRowSection["SECTIONNAME"].ToString(), strMRETableName, strPrefix, enumSHowMRE, Convert.ToInt32(strMRENoOfRows),
                                                                 SectionStatus.Incomplete.ToString(), Convert.ToBoolean(ViewState["DATAOPTION"]), string.Empty, 1, string.Empty, "N", dtblPrivilege, MREType.DefinedSeries.ToString(), 1000, ref intNoOfRows, "CRFPRINT");
                                
                                pnlEntireContent.Controls.Add(objMRESREXMLCtrl);
                            }
                            
                            #endregion Add Section Details                          
                        }
                    }
                }             
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }           
        }
        //public void WriteToLog(string trailname,string pstrLogMessage)
        //{
        //    StreamWriter lobjLogStreamWriter = null;
        //    try
        //    {
        //        AccLogHandler.LogMessage(trailname, pstrLogMessage);
        //        lobjLogStreamWriter = File.AppendText("C:\\Acclog\\PDFGenerator.txt");
        //        lobjLogStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), pstrLogMessage);
        //        lobjLogStreamWriter.Close();
        //    }
        //    catch (Exception)
        //    {
        //        if (lobjLogStreamWriter != null)
        //            lobjLogStreamWriter.Close();
        //    }
        //}
    }
}