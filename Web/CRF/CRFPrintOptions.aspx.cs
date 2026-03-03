/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : CRFPrintOptions.aspx.cs
Type : User Interface 
Description : This class is used to Print hte CRF data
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
using System.Runtime.InteropServices;
using EvoPdf.HtmlToPdf;
using EvoPdf.HtmlToPdf.PdfDocument;
using System.IO;
using System.Net;
using System.Globalization;

namespace Acceliant.CRF
{
    public partial class CRFPrintOptions : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        public string strColorName = string.Empty;
        double intTimeZoneDiff = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strColorName = Convert.ToString(Session["COLOR"]).Remove(0,1);
                bool blnStatus = false;
                CoreLibrary.Login objLogin = null;
                intTimeZoneDiff = Convert.ToDouble(Session["TimeDiffGMT"]);  
                if (!IsPostBack)
                {
                    Initialize();
                    objLogin = new CoreLibrary.Login();
                    blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "MyScript", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                        return;
                    }
                    Localization();
                    LoadVisitSectionDetails();
                    radPrintWithData.Checked = true;
                    radPrintNotes.Checked = true;
                    chkFieldInfo.Checked = true;
                    chkFieldTypeandMaxLen.Checked = true;
                    chkFieldCodeList.Checked = true;
                }
                chkFieldInfo.Attributes.Add("onchange", "javascript:CheckPrintOption('" + chkFieldInfo.ClientID + "','" + chkFieldTypeandMaxLen.ClientID + "','" + chkFieldCodeList.ClientID +"')");
                
                cmdPrint.Attributes.Add("onclick", "javascript:return ClientValidation('" + ViewState["ERRMSG"].ToString() + "')");
                cmdGeneratePdf.Attributes.Add("onclick", "javascript:return ClientValidation('" + ViewState["ERRMSG"].ToString() + "')");
                cmdCancel.Attributes.Add("onclick", "javascript:return fnClose()");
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
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
             
                if (Request.QueryString["CRFOBJECTID"] != null)
                    ViewState["CRFOBJECTID"] = Request.QueryString["CRFOBJECTID"].ToString();
                if (Request.QueryString["VERSIONID"] != null)
                    ViewState["VERSIONID"] = Request.QueryString["VERSIONID"].ToString();
                if (Convert.ToString(ViewState["CRFOBJECTID"]) == "000")
                    ViewState["VERSIONID"] = CRFVersionConfiguration();
                if (Request.QueryString["SUBJECTINITIAL"] != null)
                    ViewState["SUBJECTINITIAL"] = Request.QueryString["SUBJECTINITIAL"].ToString();
                if (Request.QueryString["SUBJECTID"] != null)
                    ViewState["SUBJECTID"] = Request.QueryString["SUBJECTID"].ToString();
                if (Request.QueryString["SITETYPE"] != null)
                    ViewState["SITETYPE"] = Request.QueryString["SITETYPE"].ToString();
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
                string[] strarrResourceId = new string[33];
                strarrResourceId[0] = "RES_CRFPRNTOPT_PRNTCRFOPT";
                strarrResourceId[1] = "RES_LBL_PRINT";
                strarrResourceId[2] = "RES_LBL_CANCEL";
                strarrResourceId[3] = "RES_BTN_SUBJECTID";
                strarrResourceId[4] = "RES_LBL_CLINICALNAME";
                strarrResourceId[5] = "RES_LBL_INITIALS";
                strarrResourceId[6] = "RES_CRFPRNTOPT_PRNTOPT";
                strarrResourceId[7] = "RES_CRFPRNTOPT_CRFDETLS";
                strarrResourceId[8] = "RES_CRFPRNTOPT_VISS";
                strarrResourceId[9] = "RES_CRFPRNTOPT_SECTS";
                strarrResourceId[10] = "RES_CRFPRNTOPT_DATAOPTS";
                strarrResourceId[11] = "RES_CRFPRNTOPT_PRNTDATA";
                strarrResourceId[12] = "RES_CRFPRNTOPT_PRNTBLNK";
                strarrResourceId[13] = "RES_CRFPRNTOPT_NTSOPTS";
                strarrResourceId[14] = "RES_CRFPRNTOPT_PRNTNTS";
                strarrResourceId[15] = "RES_CRFPRNTOPT_NONTS";
                strarrResourceId[16] = "RES_CRFPRNTOPT_DISPOPT";
                strarrResourceId[17] = "RES_CRFPRNTOPT_FORMAT";
                strarrResourceId[18] = "RES_CRFPRNTOPT_ALRT_SELANYOPT";
                strarrResourceId[19] = "RES_CRFPRNTOPT_ALRT_SELVIS";
                strarrResourceId[20] = "RES_CRFPRNTOPT_ALRT_SELSEC";
                strarrResourceId[21] = "RES_CRFPRNTOPT_SECTIONWISE";
                strarrResourceId[22] = "RES_CRFPRNTOPT_ENTIRECRF";
                strarrResourceId[23] = "RES_CRFPRNTOPT_VISITWISE";
                strarrResourceId[24] = "RES_CRFPRNTOPT_WITHDATA";
                strarrResourceId[25] = "RES_CRFPRNTOPT_WITHOUTDATA";
                strarrResourceId[26] = "RES_CRFPRNTOPT_WITHNOTES";
                strarrResourceId[27] = "RES_CRFPRNTOPT_WITHOUTNOTES";
                strarrResourceId[28] = "RES_CRFPRNTOPT_MREINSREFORMAT";
                strarrResourceId[29] = "RES_BTN_GENERATEPDF";
                strarrResourceId[30] = "RES_LBL_FIELDINFO";
                strarrResourceId[31] = "RES_LBL_FIELDDATATYPEANDMAXLEN";
                strarrResourceId[32] = "RES_BTN_CODELISTS";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);

                lblPrintCRFOption.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdPrint.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblSubjectID.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString() + " : " + ViewState["SUBJECTID"].ToString();
                lblClinicalName.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + " : ";
                lblInitials.Text = "|  "+dtblResources.Rows[5]["RESOURCEVALUE"].ToString()+" : ";
                lblDBClinicalName.Text = strTrialName;
                lblDBInitial.Text = ViewState["SUBJECTINITIAL"].ToString();
                lblPrintOptions.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                radEntireCRF.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                radVisit.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                radSection.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblDataOptions.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                radPrintWithData.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                radPrintBlankPages.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblNotesOptions.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                radPrintNotes.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                radNoNotes.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                lblDisplayOptions.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                lblDisplayOptionsBlankCRF.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                chkMREAsSRE.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();

                ViewState["ERRMSG"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["SECTIONWISE"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["ENTIRECRF"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["VISITWISE"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["WITHDATA"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["WITHOUTDATA"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["WITHNOTES"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["WITHOUTNOTES"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["MREINSREFORMAT"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                cmdGeneratePdf.Text = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();

                chkFieldInfo.Text = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                chkFieldTypeandMaxLen.Text = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                chkFieldCodeList.Text = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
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
        Function Name : LoadVisitSectionDetails
        Description   : This Method is used to load the visits and sections
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void LoadVisitSectionDetails()
        {
            VisitManagement objVisit = null;
            DataTable dtblVisitSection = null;
            try
            {
                objVisit = new VisitManagement();
                dtblVisitSection = new DataTable();

                if (Convert.ToString(ViewState["CRFOBJECTID"]) == "000")
                {
                    objVisit.GetAllVisitSection(strTrialName, Convert.ToInt16(Session["RoleID"]), ref dtblVisitSection);
                }
                else
                {
                    dtblVisitSection = objVisit.GetVisitSectionList(strTrialName, ViewState["CRFOBJECTID"].ToString(), ViewState["SITETYPE"].ToString(), "N", Convert.ToInt16(Session["RoleID"]));
                }
               
                DataView dviwVisit = dtblVisitSection.DefaultView;
                string[] arrstrVisits = { "VISITID", "VISITNAME", "VISITTYPE" };
                DataTable dtblTemp = dviwVisit.ToTable(true, arrstrVisits);
                string[] arrstrSection = { "VISITID", "VISITNAME", "SECTIONID", "SECTIONLABEL" };
                DataTable dtblTempSection = dviwVisit.ToTable(true, arrstrSection);
                lstVisits.DataSource = dtblTemp;
                lstVisits.DataTextField = dtblTemp.Columns["VISITNAME"].ToString();
                lstVisits.DataValueField = dtblTemp.Columns["VISITID"].ToString();
                lstVisits.DataBind();
                tvwVisitSectionList.ShowCheckBoxes = TreeNodeTypes.Leaf;
                tvwVisitSectionList.Width = 200;
                string strVisitID = string.Empty;
                string strTemp = string.Empty;
                int intCount = -1;
                foreach (DataRow drowVisit in dtblTempSection.Rows)
                {
                    TreeNode trNodeVisitName = new TreeNode();
                    trNodeVisitName.Text = drowVisit["VISITNAME"].ToString();
                    trNodeVisitName.Value = drowVisit["VISITID"].ToString();
                    strVisitID = drowVisit["VISITID"].ToString();
                    if (strVisitID != strTemp)
                    {
                        intCount++;
                        tvwVisitSectionList.Nodes.Add(trNodeVisitName);
                        strTemp = strVisitID;
                    }
                    TreeNode trNodeSectionName = new TreeNode();
                    trNodeSectionName.Text = drowVisit["SECTIONLABEL"].ToString();
                    trNodeSectionName.Value = strVisitID + "*" + drowVisit["SECTIONID"].ToString();
                    tvwVisitSectionList.Nodes[intCount].ChildNodes.Add(trNodeSectionName);
                }
                tvwVisitSectionList.CollapseAll();
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objVisit != null)
                {
                    objVisit = null;
                }
                if (dtblVisitSection != null)
                {
                    dtblVisitSection = null;
                }
            }
        }

        private void GenerateURL(string strRedirectTo)
        {
            string strPrintOption = string.Empty;
            string strDataOption = string.Empty;
            string strNotesOption = string.Empty;
            string strMREasSREOption = string.Empty;
            string strSelectedOptions = string.Empty;
            string strVisitSelected = string.Empty;
            string strSectionSelected = string.Empty;
            string strMainOptions = string.Empty;
            bool blnWithData = false;
            bool blnStatus = false;
            string strWithNotes = string.Empty;
            string strSREasMRE = string.Empty;
            string urlToConvert = string.Empty;
            try
            {
                if (radEntireCRF.Checked)
                {
                    strPrintOption = ViewState["ENTIRECRF"].ToString();
                    strMainOptions = "E"; // EntireCRF
                }
                else if (radVisit.Checked)
                {
                    strPrintOption = ViewState["VISITWISE"].ToString();
                    strMainOptions = "V"; // Visit
                }
                else if (radSection.Checked)
                {
                    strPrintOption = ViewState["SECTIONWISE"].ToString();
                    strMainOptions = "S"; // Section
                }

                if (radPrintWithData.Checked)
                {
                    strDataOption = ViewState["WITHDATA"].ToString();
                    blnWithData = true;
                }
                else
                {
                    strDataOption = ViewState["WITHOUTDATA"].ToString();
                    blnWithData = false;
                }

                if (radPrintNotes.Checked)
                {
                    strNotesOption = ViewState["WITHNOTES"].ToString();
                    strWithNotes = "T";
                }
                else
                {
                    strNotesOption = ViewState["WITHOUTNOTES"].ToString();
                    strWithNotes = "F";
                }

                //if (chkMREAsSRE.Checked)
                //{
                    strMREasSREOption = ViewState["MREINSREFORMAT"].ToString();
                    strSREasMRE = "T";
                    ViewState["strSREasMRE"] = "1";
                //}
                //else
                //{
                //    strSREasMRE = "F";
                //    ViewState["strSREasMRE"] = "0";
                //}
                if(chkFieldInfo.Checked)
                    ViewState["chkFieldInfo"] = "1";
                else
                    ViewState["chkFieldInfo"] = "0";
                if (chkFieldTypeandMaxLen.Checked)
                    ViewState["chkFieldTypeandMaxLen"] = "1";
                else
                    ViewState["chkFieldTypeandMaxLen"] = "0";
                if (chkFieldCodeList.Checked)
                    ViewState["chkFieldCodeList"] = "1";
                else
                    ViewState["chkFieldCodeList"] = "0";

                strSelectedOptions = strPrintOption + strDataOption + strNotesOption + strMREasSREOption;
              
                TreeNodeCollection tnCollection = this.tvwVisitSectionList.Nodes;
                if (strMainOptions == "S")
                {
                    foreach (TreeNode trnNode in tnCollection)
                    {
                        foreach (TreeNode trnChildNode in trnNode.ChildNodes)
                        {
                            if (trnChildNode.Checked)
                            {
                                if (strSectionSelected == string.Empty)
                                    strSectionSelected = trnChildNode.Value;
                                else
                                    strSectionSelected = strSectionSelected + ";" + trnChildNode.Value;

                            }
                        }
                    }
                }
                if (strMainOptions == "V")
                {
                    foreach (ListItem listitem in lstVisits.Items)
                    {
                        if (listitem.Selected)
                        {
                            if (strVisitSelected == string.Empty)
                                strVisitSelected = listitem.Value;
                            else
                                strVisitSelected = strVisitSelected + "," + listitem.Value;
                        }
                    }
                    var lvisitSeleted =strVisitSelected.Split(',');
                    foreach (TreeNode trnNode in tnCollection)
                    {
                        if (lvisitSeleted.ToList().Select(a =>a).Where(a=>a.Equals(trnNode.Value)).Count()>0)
                        {
                            foreach (TreeNode trnChildNode in trnNode.ChildNodes)
                            {
                                    if (strSectionSelected == string.Empty)
                                        strSectionSelected = trnChildNode.Value;
                                    else
                                        strSectionSelected = strSectionSelected + ";" + trnChildNode.Value;
                            }
                        }                       
                    }
                }
                blnStatus = true;
                //urlToConvert = "http://" + System.Environment.MachineName + "/" + Request.Url.Segments[1] + "CRFPrintPreview.aspx?CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VISITSEL=" + strVisitSelected + "&SECSEL=" + strSectionSelected + "&SELOPTION=" + strMainOptions + "&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + strMREasSREOption + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO";
                urlToConvert = Request.Url.AbsoluteUri;
                urlToConvert = urlToConvert.Remove(urlToConvert.LastIndexOf('/'));
                urlToConvert = urlToConvert + "/CRFPrintPreview.aspx?BOOKMARK=NO&DISPTYPE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VISITSEL=" + strVisitSelected + "&SECSEL=" + strSectionSelected + "&SELOPTION=" + strMainOptions + "&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + Convert.ToString(ViewState["strSREasMRE"]) + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO&CHKFIELDINFO=" + Convert.ToString(ViewState["chkFieldInfo"]) + "&CHKFIELDTYPEANDMAXLEN=" + Convert.ToString(ViewState["chkFieldTypeandMaxLen"]) + "&COLORCODE=" + strColorName + "&CHKFIELDCODELIST=" + Convert.ToString(ViewState["chkFieldCodeList"]) + "&TIMEDIFF=" + intTimeZoneDiff;
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);

            }
            finally
            {
                if (blnStatus)
                {
                    if (strRedirectTo == "pdf")
                    {
                        //Note: kindly comment the below region based on your development testing purpose........

                        #region For PublicIP
                        string hostName = Dns.GetHostName();
                        string myIP = Dns.GetHostByName(hostName).AddressList[0].ToString();
                        urlToConvert = Request.Url.AbsoluteUri;
                        urlToConvert = urlToConvert.Remove(urlToConvert.LastIndexOf('/'));
                        string[] lstrProtocol = urlToConvert.Split(new string[] { "//" }, StringSplitOptions.None);
                        string[] lstrIp = lstrProtocol[1].Split('/');
                        urlToConvert = urlToConvert.Replace("//" + lstrIp[0] + "/", "//" + myIP + "/");
                        #endregion

                        #region For Local
                        //urlToConvert = Request.Url.AbsoluteUri;
                        //urlToConvert = urlToConvert.Remove(urlToConvert.LastIndexOf('/'));
                        #endregion

                        if (strMainOptions == "E" && Convert.ToString(ViewState["CRFOBJECTID"]) != "000")
                        {
                            string strFileNameWithPath = string.Empty;
                            CRFPrintPDF objCRFPdf = new CRFPrintPDF();
                            urlToConvert = urlToConvert + "/CRFPrintPreview.aspx?BOOKMARK=NO&DISPTYPE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&TIMEDIFF=" + intTimeZoneDiff + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VISITSEL=&SELOPTION=S&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + Convert.ToString(ViewState["strSREasMRE"]) + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO&COLORCODE=" + strColorName + "&CHKFIELDINFO=" + Convert.ToString(ViewState["chkFieldInfo"]) + "&CHKFIELDTYPEANDMAXLEN=" + Convert.ToString(ViewState["chkFieldTypeandMaxLen"]) + "&CHKFIELDCODELIST=" + Convert.ToString(ViewState["chkFieldCodeList"]) + "";
                            objCRFPdf.PrintEntireCRF(Convert.ToString(Session["TrialName"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(Session["LoginID"]), urlToConvert, ref strFileNameWithPath);
                            Response.ContentType = "Application/pdf";
                            Response.WriteFile(strFileNameWithPath);
                            Response.End();
                        }
                        else if (strMainOptions == "E" && Convert.ToString(ViewState["CRFOBJECTID"]) == "000")
                        {
                            string strFileNameWithPath = string.Empty;
                            CRFPrintPDF objCRFPdf = new CRFPrintPDF();
                            urlToConvert = urlToConvert + "/CRFPrintPreview.aspx?BOOKMARK=NO&DISPTYPE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&TIMEDIFF=" + intTimeZoneDiff + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VISITSEL=&SELOPTION=S&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + Convert.ToString(ViewState["strSREasMRE"]) + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO&COLORCODE=" + strColorName + "&CHKFIELDINFO=" + Convert.ToString(ViewState["chkFieldInfo"]) + "&CHKFIELDTYPEANDMAXLEN=" + Convert.ToString(ViewState["chkFieldTypeandMaxLen"]) + "&CHKFIELDCODELIST=" + Convert.ToString(ViewState["chkFieldCodeList"]) + "";
                            objCRFPdf.PrintBlankEntireCRF(Convert.ToString(Session["TrialName"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(Session["LoginID"]), urlToConvert,intTimeZoneDiff,ref strFileNameWithPath);
                            Response.ContentType = "Application/pdf";
                            Response.WriteFile(strFileNameWithPath);
                            Response.End();
                        }
                        else if (strMainOptions == "V" && Convert.ToString(ViewState["CRFOBJECTID"]) != "000")
                        {
                            string strFileNameWithPath = string.Empty;
                            CRFPrintPDF objCRFPdf = new CRFPrintPDF();
                            urlToConvert = urlToConvert + "/CRFPrintPreview.aspx?BOOKMARK=NO&DISPTYPE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&TIMEDIFF=" + intTimeZoneDiff + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VISITSEL=" + strVisitSelected + "&SELOPTION=" + strMainOptions + "&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + Convert.ToString(ViewState["strSREasMRE"]) + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO&COLORCODE=" + strColorName + "&CHKFIELDINFO=" + Convert.ToString(ViewState["chkFieldInfo"]) + "&CHKFIELDTYPEANDMAXLEN=" + Convert.ToString(ViewState["chkFieldTypeandMaxLen"]) + "&CHKFIELDCODELIST=" + Convert.ToString(ViewState["chkFieldCodeList"]) + "";
                            objCRFPdf.PrintEntireCRF(Convert.ToString(Session["TrialName"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(Session["LoginID"]), urlToConvert, ref strFileNameWithPath);
                            Response.ContentType = "Application/pdf";
                            Response.WriteFile(strFileNameWithPath);
                            Response.End();
                        }
                        else if (strMainOptions == "S" && Convert.ToString(ViewState["CRFOBJECTID"]) != "000")
                        {
                            string strFileNameWithPath = string.Empty;
                            CRFPrintPDF objCRFPdf = new CRFPrintPDF();
                            urlToConvert = urlToConvert + "/CRFPrintPreview.aspx?BOOKMARK=NO&DISPTYPE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&TIMEDIFF=" + intTimeZoneDiff + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString()  + "&SECSEL=" + strSectionSelected + "&SELOPTION=" + strMainOptions + "&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + Convert.ToString(ViewState["strSREasMRE"]) + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO&COLORCODE=" + strColorName + "&CHKFIELDINFO=" + Convert.ToString(ViewState["chkFieldInfo"]) + "&CHKFIELDTYPEANDMAXLEN=" + Convert.ToString(ViewState["chkFieldTypeandMaxLen"]) + "&CHKFIELDCODELIST=" + Convert.ToString(ViewState["chkFieldCodeList"]) + "";
                            objCRFPdf.PrintEntireCRF(Convert.ToString(Session["TrialName"]), Convert.ToString(ViewState["CRFOBJECTID"]), Convert.ToString(Session["LoginID"]), urlToConvert, ref strFileNameWithPath);
                            Response.ContentType = "Application/pdf";
                            Response.WriteFile(strFileNameWithPath);
                            Response.End();
                        }
                        else
                        {
                            string strFileNameWithPath = string.Empty;
                            urlToConvert = urlToConvert + "/CRFPrintPreview.aspx?BOOKMARK=NO&DISPTYPE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&TIMEDIFF=" + intTimeZoneDiff + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VISITSEL=" + strVisitSelected + "&SECSEL=" + strSectionSelected + "&SELOPTION=" + strMainOptions + "&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + Convert.ToString(ViewState["strSREasMRE"]) + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO&COLORCODE=" + strColorName + "&CHKFIELDINFO=" + Convert.ToString(ViewState["chkFieldInfo"]) + "&CHKFIELDTYPEANDMAXLEN=" + Convert.ToString(ViewState["chkFieldTypeandMaxLen"]) + "&CHKFIELDCODELIST=" + Convert.ToString(ViewState["chkFieldCodeList"]);
                            ConvertURLToPDF(urlToConvert);
                        }
                    }
                    else
                    {
                        Server.Transfer("CRFPrintPreview.aspx?BOOKMARK=NO&DISPTYPE=SECTION&CRFOBJECTID=" + ViewState["CRFOBJECTID"].ToString() + "&TIMEDIFF=" + intTimeZoneDiff + "&VERSIONID=" + ViewState["VERSIONID"].ToString() + "&SUBJECTINITIAL=" + ViewState["SUBJECTINITIAL"].ToString() + "&SITETYPE=" + ViewState["SITETYPE"].ToString() + "&OPTIONSELECTED=" + strSelectedOptions + "&SUBJECTID=" + ViewState["SUBJECTID"].ToString() + "&VISITSEL=" + strVisitSelected + "&SECSEL=" + strSectionSelected + "&SELOPTION=" + strMainOptions + "&DATAOPTION=" + blnWithData + "&NOTESOPTION=" + strWithNotes + "&MREASSRE=" + Convert.ToString(ViewState["strSREasMRE"]) + "&TRIALNAME=" + Session["TrialName"].ToString() + "&LOGINID=" + Session["LoginID"].ToString() + "&LANGUAGE=" + Session["Language"].ToString() + "&INCLUDEAUDIT=NO&COLORCODE=" + strColorName + "&CHKFIELDINFO=" + Convert.ToString(ViewState["chkFieldInfo"]) + "&CHKFIELDTYPEANDMAXLEN=" + Convert.ToString(ViewState["chkFieldTypeandMaxLen"]) + "&CHKFIELDCODELIST=" + Convert.ToString(ViewState["chkFieldCodeList"]));
                    }
                }
            }
        }

        protected void cmdPrint_Click(object sender, EventArgs e)
        {
            GenerateURL("html");
        }

        private void ConvertURLToPDF(string pstrurlToConvert)
        {
            string strFileNameWithPath = string.Empty;
            EvoPdf.HtmlToPdf.PdfDocument.Document document = new EvoPdf.HtmlToPdf.PdfDocument.Document();
            int lintPageFooterNo = 0;
            try
            {

                document.LicenseKey = "Jg0UBhUVBhURFwYUCBYGFRcIFxQIHx8fHw==";
                document.CompressionLevel = PdfCompressionLevel.Normal;
                document.Margins = new Margins(50, 20, 10, 10);
                document.ViewerPreferences.HideToolbar = false;
                document.JpegCompressionEnabled = true;
                PdfPage page = document.Pages.AddNewPage(PageSize.Letter, new Margins(50, 20, 10, 10), PdfPageOrientation.Portrait);
                PdfFont font = document.Fonts.Add(new System.Drawing.Font(new System.Drawing.FontFamily("Times New Roman"), 10, System.Drawing.GraphicsUnit.Point));
                AddElementResult addResult;
                HtmlToPdfElement htmlToPdfElement;
                try
                {
                    htmlToPdfElement = new HtmlToPdfElement(pstrurlToConvert);
                    htmlToPdfElement.InternalLinksEnabled = false;
                    htmlToPdfElement.NavigationTimeout = 10000000;
                    htmlToPdfElement.FitWidth = true;
                    htmlToPdfElement.EmbedFonts = true;
                    htmlToPdfElement.LiveUrlsEnabled = false;
                    htmlToPdfElement.JavaScriptEnabled = true;
                    htmlToPdfElement.StretchToFit = false;
                    htmlToPdfElement.PdfBookmarkOptions.HtmlElementSelectors = new string[] { "div" };
                    page.Document.CompressionLevel = PdfCompressionLevel.Best;
                    addResult = page.AddElement(htmlToPdfElement);
                    document.ViewerPreferences.PageMode = ViewerPageMode.UseOutlines;

                }
                catch (Exception exp)
                {
                    AccLogHandler.LogPageException(strTrialName, exp);
                    document.Close();
                    document = null;
                }
                document.ViewerPreferences.PageMode = ViewerPageMode.UseOutlines;

                CTAdmin objAdmin = new CTAdmin();
                strTrialName = Convert.ToString(Session["TrialName"]);
                string strDataFilesPath = objAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strFileNameWithPath = strDataFilesPath + strTrialName + "\\PrintQueue\\" + "\\CRF_" + Convert.ToString(ViewState["CRFOBJECTID"]) + ".pdf";

                for (int j = 0; j < document.Pages.Count; j++)
                {
                    
                    lintPageFooterNo = lintPageFooterNo + 1;
                    // create a template to be added in the header and footer               

                    document.Pages[j].CustomFooterTemplate = document.AddTemplate(document.Pages[j].ClientRectangle.Width, 15);
                    // add page number to the footer
                    TextElement pageNumberText = new TextElement(document.Pages[j].CustomFooterTemplate.ClientRectangle.Width - 15, 20, Convert.ToString(lintPageFooterNo), font);
                    document.Pages[j].CustomFooterTemplate.AddElement(pageNumberText);

                }
                document.Save(strFileNameWithPath);
                document.Close();
                document = null;
                GC.Collect();
            }
            catch (Exception exp)
            {
                AccLogHandler.LogPageException(strTrialName, exp);
                document.Close();
                document = null;
            }
            finally
            {
                Response.ContentType = "Application/pdf";
                Response.WriteFile(strFileNameWithPath);
                Response.End();
            }
        }

        public string[] RemoveDuplicates(string[] myList)
        {
            System.Collections.ArrayList newList = new System.Collections.ArrayList();

            foreach (string str in myList)
                if (!newList.Contains(str))
                    newList.Add(str);
            return (string[])newList.ToArray(typeof(string));
        }
      
        protected void cmdGeneratePdf_Click(object sender, EventArgs e)
        {
            GenerateURL("pdf");
        }
        private string CRFVersionConfiguration()
        {
            string lstrCRFVersion = string.Empty;
            DBHelper objDBHelper = null;
            string strQuery = string.Empty;
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strQuery = "SELECT MAX(VERSIONID) FROM DEPLOYEDFORMDTLS";
                lstrCRFVersion = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            return lstrCRFVersion;
        }
              
    }
}