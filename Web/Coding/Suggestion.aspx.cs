/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : Suggestion.aspx.cs
Type : Coding Interface 
Description : This page is used to display the suggestion terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 03-Dec-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version  Date           Author          Change Description
0.01    12-Aug-2013     SaranyaDevi     Code Review comments fixed
--------------------------------------------------------------------------------------------------------------------------------

*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using System.Net;
using System.Xml;

namespace Acceliant.Coding
{
    public partial class Suggestion : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string[] strarrValue = null;
        string strFromPage = string.Empty;
        string SuggestionValues = string.Empty;      
        string strFilterVal = string.Empty;
        string strPhraseFilterVal = string.Empty;
        string strCRFObjectID = string.Empty;
        string strVisitID = string.Empty;
        string strSectionID = string.Empty;
        string strFieldID = string.Empty;
        string strMRRowID = string.Empty;
        string strEnteredTerm = string.Empty;
        string strSuggestionErrorMsg = string.Empty;
        string strRedirectPath = string.Empty;
        string strSubjectId = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {            
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();                 

                if (Request.QueryString["SelectedValue"] != null)
                    SuggestionValues = Request.QueryString["SelectedValue"].ToString();              

                if (Request.QueryString["FilterVal"] != null)
                    strFilterVal = Request.QueryString["FilterVal"].ToString(); 
        
                if (Request.QueryString["PhraseValue"] != null)
                    strPhraseFilterVal = Request.QueryString["PhraseValue"].ToString();

                if (strPhraseFilterVal != "")
                {
                    string[] strarrPhraseFilter = strPhraseFilterVal.Split('~');
                    if (strarrPhraseFilter[0] == "Filter by SOC")
                    {
                        strPhraseFilterVal = "soc_abbrev = '" + strarrPhraseFilter[1] + "'";
                    }
                    else
                    {
                        strPhraseFilterVal = "atc_l1_name = '" + strarrPhraseFilter[1] + "'";
                    }
                }
                string[] strarrTemp = null;
                strarrTemp = SuggestionValues.Split('|');
                if (strarrTemp.Length == 9)
                {
                    strSubjectId = strarrTemp[7];
                }

                if (!IsPostBack)
                {
                    strarrValue = SuggestionValues.Split('|');
                    hinhJobID.Value = strarrValue[0];
                    hinhPaceJobID.Value = strarrValue[1];
                    hinhVTermID.Value = strarrValue[2];
                    hinhLLTName.Value = strarrValue[3];
                    hinhUID.Value = strarrValue[4];
                    hinhVTerm.Value = strarrValue[5];
                    if (strarrValue.Length == 9)
                    {
                        strSubjectId = strarrValue[7];
                        hinhSubjectID.Value = strarrValue[7];
                        strFromPage = strarrValue[8];
                    }
                    else
                    {
                        strFromPage = strarrValue[7];
                    }
                    lblVTermVal.Text = strarrValue[5];
                    hinhDictCode.Value = strarrValue[6];
                    lblDictVal.Text = strarrValue[6];                
                    Localization();
                    rbAllSuggestion.Checked = true;
                   
                    if (Request.QueryString["FromPage"] != null)
                        hinhAccept.Value = Request.QueryString["FromPage"].ToString();

                    if (hinhAccept.Value == "Accept")
                    {
                        if (Request.QueryString["CTermID"] != null)
                            hinhCTermID.Value = Request.QueryString["CTermID"].ToString();

                        bool blnAccept = AcceptTerm(1);
                        if (blnAccept == true)
                        {
                            GetSuggestionList(2);
                        }
                        else { GetSuggestionList(1); }
                    }
                    else  if (strFromPage == "QuickManualCoding")
                    {
                        strEnteredTerm = Request.QueryString["TERMENTERED"].ToString();
                        ManualCoding();
                    }
                    else if (strFromPage == "SearchResult")
                    {
                        GetSuggestionList(2);
                    }
                    else
                    {
                        GetSuggestionList(1);
                    }
                }
                cmdQuickManualCoding.Attributes.Add("onclick", "javascript:return QuickManualCoding(" + hinhJobID.Value + "," + hinhPaceJobID.Value + "," + hinhVTermID.Value + ",'" + hinhLLTName.ClientID + "','" + hinhUID.ClientID + "','" + Server.UrlEncode(hinhVTerm.Value) + "','" + hinhDictCode.Value + "','" + lblLLTValue.Text + "')");
                GetAssignQueryValues();
                cmdTermList.Attributes.Add("onclick", "javascript:return TermList(" + hinhJobID.Value + "," + hinhPaceJobID.Value + ",'" + hinhDictCode.Value + "')");
           //     cmdAssignQuery.Attributes.Add("onclick", "javascript:return AssignQry("+strCRFObjectID+","+strVisitID+","+strSectionID+","+strFieldID+","+strMRRowID+")");                
                strRedirectPath="SearchDictionary.aspx?PageSelected=Search&FromPage=Suggestion&JobID=" + hinhJobID.Value + "&PaceJobID=" + hinhPaceJobID.Value + "&VTermID=" + hinhVTermID.Value + "&CTermID=" + hinhCTermID.Value + "&VTerm=" + Server.UrlEncode(hinhVTerm.Value) + "&DictCode=" + hinhDictCode.Value + "&LLTName=" + hinhLLTName.Value + "&UID=" + hinhUID.Value + "&Name=" + hinhName.Value;

            }
            catch (Exception ExCodingMasterPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExCodingMasterPageLoad);
            }              
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;       
            try
            {
                string[] strarrResourceID = { "RES_LBL_PREFTRM_PAGE_HEADER", "RES_RAD_PREFTRM_TOPSUG", "RES_RAD_PREFTRM_STRSUG", "RES_RAD_PREFTRM_ALLSUG", "RES_LBL_REFRESH", "RES_LBL_PREFTRM_QCKMANCODE", "RES_LBL_PREFTRM_INPTERM", "RES_LNK_PREFTRM_DONE", "RES_LBL_PREFTRM_SPECODE", "RES_BTN_PREFTRM_ASSQRY", "RES_BTN_PREFTRM_ASSDNC", "RES_LBL_PREFTRM_FLTRSTN", "RES_LBL_PREFTRM_HDETERM", "RES_MSG_SRCHRESLT_NOCODE", "RES_PREFTERM_PAGE_HEADER", "RES_LBL_MODJOBS_DICTNRY", "RES_LBL_AUDTERM_VERBTERM", "RES_LBL_UID", "RES_LBL_VIEWALTRMS_LNAME", "RES_LBL_ACTION", "RES_BTN_REJECT", "RES_LBL_PREFTRM_AUTOENCSUG", "RES_LBL_PREFTRM_SRCHDCN", "RES_LBL_PREFTRM_PHRSFLTRS", "RES_MSG_NOSUGGESTION", "RES_BTN_SRCHRESLT_TRMLST", "RES_MSG_SRCHBTN_TERMCODE" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable(); 
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblCodingHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                rbTopSuggestion.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                rbStrongSuggestion.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                rbAllSuggestion.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdQuickManualCoding.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdAssignQuery.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdAssignDNC.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();               
                lblHideTerm.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdRefreshHide.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();                
                ViewState["ErrorMsg"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblDictionary.Text = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                lblVTermName.Text = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                lblUID.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();                
                lblLLTName.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                lblAction.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                cmdReject.Text = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                lblPrefHeading.Text = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                cmdSearchDictionary.Text = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                lblFilterKeyPhrase.Text = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                strSuggestionErrorMsg = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                cmdTermList.Text = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["SECHBTNMSG"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();

            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if (objGlobalization != null)
                    objGlobalization = null;
            }

        }        
        private bool GetSuggestionList(int Val)
        {
            string strStrength = string.Empty;
            string strHideTermList = string.Empty;
            string strContentFormat = string.Empty;
            string strIndent = string.Empty;
            string SerialNo = string.Empty;
            string strKeyPhrase = string.Empty;
            string strPhrase = string.Empty;
            string[] strarrDict;
            DataTable dtblSuggestion = null;
            string strXMLPaceResponse = string.Empty;
            DBCoding objDBCoding = null;    
            try
            {    
                if (rbStrongSuggestion.Checked == true)
                {
                    strStrength = "STRONG";
                }
                else if (rbTopSuggestion.Checked == true)
                {
                    strStrength = "TOP";
                }
                else
                {
                    strStrength = "ALL";
                }

                strFilterVal = ddlKeyPhrase.SelectedValue;
                strPhraseFilterVal = ddlPhrase.SelectedValue;
                objDBCoding = new DBCoding();
                objDBCoding.GetSuggestionList(strTrialName, strLoginID, hinhJobID.Value, hinhPaceJobID.Value, hinhVTermID.Value, strFilterVal,
                    strPhraseFilterVal, strStrength, ref strXMLPaceResponse);
                               
                strContentFormat = "<table width='100%' border='0' cellspacing='0' cellpadding='2'>";                
                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(strXMLPaceResponse);

                if (Val == 2)
                {
                    string strval = string.Empty;
                    XmlNode objXMLCTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/c-terms-section");
                    int intCount = objXMLCTerms.ChildNodes.Count;
                    if (intCount > 1)
                    {
                        lblStatusMsg.Text = "";
                        XmlNode objXMLCTerm = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/c-terms-section/c-term");
                        foreach (XmlNode objXMLCterms in objXMLCTerm.ChildNodes)
                        {
                            strval = strval + objXMLCterms.InnerText + "~";
                        }
                        strval = strval.TrimEnd('~');
                        string[] strarrVal = strval.Split('~');
                        lblLLTValue.Text = strarrVal[0];
                        lblUIDValue.Text = strarrVal[1];
                        hinhLLTName.Value = lblLLTValue.Text;
                        hinhUID.Value = lblUIDValue.Text;
                    }                   
                }                

                XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-section/dictionary/d-terms");
                XmlNode objXMLCTermsHeader = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/suggestions-section");
                int intDictCount = objXMLCTermsHeader.ChildNodes.Count;
                if (intDictCount > 0)
                {
                    string cmdbutton = string.Empty;

                    #region "To List Suggestion"
                    string strDictList = string.Empty;
                    int j = 1;
                    foreach (XmlNode objXMLDict in objXMLCTermsHeader.ChildNodes)
                    {
                        string ctermid = objXMLDict.SelectSingleNode("c-term-id").InnerText;
                        string ctermcode = objXMLDict.SelectSingleNode("c-term-code").InnerText;
                        strDictList = objXMLDict.SelectSingleNode("dict-hierarchy").InnerText;
                        strDictList = strDictList.Replace("||", "^");
                        strarrDict = strDictList.Split('^');
                        string strLLTName = Server.UrlEncode(hinhLLTName.Value);
                        string strVName = Server.UrlEncode(hinhVTerm.Value);

                        string LLtName = '"' + strLLTName + '"';
                        string VTerm = '"' + strVName + '"';

                        string btnAccept = Server.HtmlDecode("<input type='button' value='Accept' class='ButtonStyle' onclick=javascript:Test('" + hinhJobID.Value + "','" + hinhPaceJobID.Value + "','" + hinhVTermID.Value + "','" + ctermid + "','" + ctermcode + "'," + LLtName.Trim() + "," + VTerm.Trim() + ",'" + hinhDictCode.Value + "','" + hinhSubjectID.Value +"');>");

                        string strContentFormat1 = string.Empty;
                        for (int i = 0; i < strarrDict.Length; i++)
                        {
                            string[] strarrSelectedVal = hinhSelectedVal.Value.Split(',');
                            for (int sv = 0; sv < strarrSelectedVal.Length; sv++)
                            {
                                string strVal = "(" + strarrSelectedVal[sv] + ")";
                                if ((strarrDict[i].ToString().Contains(strVal)))
                                {
                                    strContentFormat1 = strContentFormat1 + "," + i.ToString();
                                    continue;
                                }
                            }
                        }
                        for (int i = 0; i < strarrDict.Length; i++)
                        {
                            if (i == 0)
                            {
                                SerialNo = j.ToString();
                            }
                            else
                            {
                                SerialNo = "";
                            }
                            if (hinhSelectedVal.Value != "")
                            {
                                if (strContentFormat1.ToString().Contains("," + i.ToString()))
                                {
                                    continue;
                                }
                                strIndent = strIndent + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                if (i == strarrDict.Length - 1)
                                {
                                    strContentFormat = strContentFormat + "<tr class='trBgcolorFontBlue'>";
                                }
                                else
                                {
                                    strContentFormat = strContentFormat + "<tr>";
                                }
                                strContentFormat = strContentFormat + "<td valign='middle' align='left' width='60%' class='PrefTerm" + i.ToString() + "'>";
                                strContentFormat = strContentFormat + SerialNo + strIndent + strarrDict[i].ToString();
                                strContentFormat = strContentFormat + "</td>";
                                strContentFormat = strContentFormat + "<td width='40%' align='left'>";
                                if (i == strarrDict.Length - 1)
                                {
                                    strContentFormat = strContentFormat + btnAccept;
                                }
                                strContentFormat = strContentFormat + "</td>";
                                strContentFormat = strContentFormat + "</tr>";
                            }
                            else
                            {
                                strIndent = strIndent + "&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;";
                                if (i == strarrDict.Length - 1)
                                {
                                    strContentFormat = strContentFormat + "<tr class='trBgcolorFontBlue'>";
                                }
                                else
                                {
                                    strContentFormat = strContentFormat + "<tr>";
                                }
                                strContentFormat = strContentFormat + "<td valign='middle' align='left' width='60%' class='PrefTerm" + i.ToString() + "'>";
                                strContentFormat = strContentFormat + SerialNo + strIndent + strarrDict[i].ToString();
                                strContentFormat = strContentFormat + "</td>";
                                strContentFormat = strContentFormat + "<td width='40%' align='left'>";
                                if (i == strarrDict.Length - 1)
                                {
                                    strContentFormat = strContentFormat + btnAccept;
                                }
                                strContentFormat = strContentFormat + "</td>";
                                strContentFormat = strContentFormat + "</tr>";
                            }
                        }
                        strIndent = string.Empty;
                        j = j + 1;
                    }
                    strContentFormat = strContentFormat + "</table>";
                    lblPrefTerm.Text = strContentFormat;
                    strContentFormat = string.Empty;
                    #endregion "To List Suggestion"

                    #region "To List Hide Terms"
                    dtblSuggestion = new DataTable();
                    dtblSuggestion.Columns.Add("HideTerms");
                    dtblSuggestion.Columns.Add("Value");
                    bool blnlblLLTnamecheck = true;
                    foreach (XmlNode objXMLTerm in objXMLTerms.ChildNodes)
                    {
                        DataRow drSuggestion = dtblSuggestion.NewRow();
                        string strLevel = objXMLTerm.Attributes["level"].Value;
                        string strHideTermVal = string.Empty;
                        string strTitleName = string.Empty;
                        if (strLevel == "0")
                        {
                            strHideTermList = "";
                            strTitleName = objXMLTerm.Attributes["name"].Value;
                        }
                        else
                        {
                            strHideTermList = objXMLTerm.Attributes["title"].Value;
                            strHideTermVal = objXMLTerm.Attributes["name"].Value;
                        }
                        if (strTitleName == "LLT" && blnlblLLTnamecheck)
                        {
                            lblLLTName.Text = "LLT Name";
                        }
                        else if (strTitleName == "DN")
                        {
                            lblLLTName.Text = "Drug Name";
                            blnlblLLTnamecheck = false;
                        }
                        hinhName.Value = lblLLTName.Text;
                        drSuggestion[0] = strHideTermList;
                        drSuggestion[1] = strHideTermVal;
                        dtblSuggestion.Rows.Add(drSuggestion);
                        dtblSuggestion.AcceptChanges();
                    }
                    #endregion "To List Hide Terms"

                    if (hinhLLTName.Value != "")
                    {
                        lblLLTValue.Text = hinhLLTName.Value;
                    }

                    if (hinhUID.Value != "")
                    {
                        lblUIDValue.Text = hinhUID.Value;
                    }
                }
                else
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = strSuggestionErrorMsg;
                    bool blnlblLLTnamecheck = true;
                    foreach (XmlNode objXMLTerm in objXMLTerms.ChildNodes)
                    {
                        string strLevel = objXMLTerm.Attributes["level"].Value;
                        string strHideTermVal = string.Empty;
                        string strTitleName = string.Empty;
                        if (strLevel == "0")
                        {
                            strHideTermList = "";
                            strTitleName = objXMLTerm.Attributes["name"].Value;
                        }
                        else
                        {
                            strHideTermList = objXMLTerm.Attributes["title"].Value;
                            strHideTermVal = objXMLTerm.Attributes["name"].Value;
                        }
                        if (strTitleName == "LLT" && blnlblLLTnamecheck)
                        {
                            lblLLTName.Text = "LLT Name";
                        }
                        else if (strTitleName == "DN")
                        {
                            lblLLTName.Text = "Drug Name";
                            blnlblLLTnamecheck = false;
                        }
                        hinhName.Value = lblLLTName.Text;
                        if (hinhLLTName.Value != "")
                        {
                            lblLLTValue.Text = hinhLLTName.Value;
                        }

                        if (hinhUID.Value != "")
                        {
                            lblUIDValue.Text = hinhUID.Value;
                        }
                    }
                }
                //if (hinhLLTName.Value == "" && hinhUID.Value == "")
                //{
                //    pnlReject.Visible = false;
                //}
                //else
                //{
                //    pnlReject.Visible = true;
                //}
                rptHideTerms.DataSource = dtblSuggestion;
                rptHideTerms.DataBind();

                #region "Filter by KeyPhrase"
                if (strPhraseFilterVal == "" && strFilterVal == "")
                {
                    ddlKeyPhrase.Items.Clear();
                    ddlPhrase.Items.Clear();
                }
                if (ddlKeyPhrase.Items.Count == 0)
                {
                    if (strFilterVal == "")
                    {
                        XmlNode objXMLKeyPhraseFilter = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/filters-section/filter");                       
                        foreach (XmlNode objXMLKey in objXMLKeyPhraseFilter.ChildNodes)
                        {
                            if (objXMLKeyPhraseFilter.Attributes["title"].Value == "Filter by Key Phrase")
                            {
                                strKeyPhrase = objXMLKey.SelectSingleNode("display-string").InnerText;
                                ListItem lstItem = new ListItem(strKeyPhrase);
                                ddlKeyPhrase.Items.Add(lstItem);
                            }
                        }
                    }
                }
                    
                if (ddlPhrase.Items.Count == 0)
                {
                    if (strPhraseFilterVal == "")
                    {
                        string strPhrase1 = string.Empty;
                        XmlNode objXMLPhraseFilter = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/filters-section");
                        foreach (XmlNode objXMLPhrase in objXMLPhraseFilter.ChildNodes)
                        {
                            lblPhrase.Text = objXMLPhrase.Attributes["title"].Value;
                            hinhPhrase.Value = strPhrase;
                            if (lblPhrase.Text != "Filter by Key Phrase")
                            {
                                XmlNode objXMLPhraseFilter1 = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/filters-section/filter/filter-item");
                                foreach (XmlNode objXMLPhrase1 in objXMLPhrase.ChildNodes)
                                {
                                    ListItem lstPhraseItem = new ListItem(objXMLPhrase1.SelectSingleNode("display-string").InnerText, objXMLPhrase1.SelectSingleNode("query-string").InnerText);
                                    ddlPhrase.Items.Add(lstPhraseItem);
                                }
                            }
                        }
                    }
                }                   
                #endregion "Filter by KeyPhrase"
                return true;
            }
            catch (Exception ExGetSuggestionList)
            {
                AccLogHandler.LogException(strTrialName, ExGetSuggestionList);
                return false;
            }
            finally
            {
                if(dtblSuggestion!=null)
                    dtblSuggestion.Dispose();
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
        protected void rptHideTerms_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {
                    Label lblTerms = (Label)e.Item.FindControl("lblTerms");
                    Panel pnlChk = (Panel)e.Item.FindControl("pnlChk");
                    CheckBox chkTerm = (CheckBox)e.Item.FindControl("chkTerm");
                    HiddenField hinhChkVal = (HiddenField)e.Item.FindControl("hinhChkVal");

                    hinhChkVal.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "Value"));
                    lblTerms.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "HideTerms"));
                    if (lblTerms.Text == "")
                    {
                        pnlChk.Visible = false;
                    }
                    else
                    {
                        pnlChk.Visible = true;

                    }
                    chkTerm.Attributes.Add("onclick", "javascript:return SelectedValue('" + hinhChkVal.Value + "','" + chkTerm.ClientID + "')");
                    if (hinhSelectedVal.Value != "")
                    {
                        hinhSelectedVal.Value = hinhSelectedVal.Value.TrimEnd(',');
                        string[] strarrSelectedVal = hinhSelectedVal.Value.Split(',');
                        for (int sv = 0; sv < strarrSelectedVal.Length; sv++)
                        {
                            if (strarrSelectedVal[sv] == hinhChkVal.Value)
                            {
                                chkTerm.Checked = true;
                            }
                        }
                    }
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }            
        }
        protected void cmdRefresh_Click(object sender, EventArgs e)
        {
            GetSuggestionList(1);
        }
        protected void cmdRefreshHide_Click(object sender, EventArgs e)
        {
            lblStatusMsg.Text = string.Empty;
            GetSuggestionList(1);
        }
        protected void cmdDone_Click(object sender, EventArgs e)
        {
           
        }
        private void ManualCoding()
        {
            bool blnManualCoding = QuickManualCoding();
            if (blnManualCoding == true)
            {
                //txtEnterTerm.Text = "";
                GetSuggestionList(2);
                //lblUIDValue.Text = hinhUID.Value;
                //lblLLTValue.Text = hinhLLTName.Value;
            }
            else
                cmdReject.Visible = false;
        }
        protected void cmdReject_Click(object sender, EventArgs e)
        {
           RejectTerm();
           GetSuggestionList(3);
        }
        private void RejectTerm()
        {
            DBCoding objDBCoding = null;
            try
            {
                objDBCoding = new DBCoding();
                objDBCoding.RejectTerm(strTrialName, strLoginID, Convert.ToString(hinhJobID.Value), Convert.ToString(hinhPaceJobID.Value), Convert.ToString(hinhVTermID.Value), Convert.ToString(hinhCTermID.Value), Convert.ToString(hinhUID.Value));
                objDBCoding.UpdateJobStatus(strTrialName, Convert.ToString(hinhJobID.Value), Convert.ToString(hinhPaceJobID.Value));           
                hinhLLTName.Value = "";
                hinhUID.Value = "";
                lblLLTValue.Text = "";
                lblUIDValue.Text = "";
                lblStatusMsg.Text = "";
            }
            catch (Exception ExRejectTerm)
            {
                AccLogHandler.LogException(strTrialName, ExRejectTerm);                
            }
            finally
            {
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
        private bool QuickManualCoding()
        {
            CTAdmin objAdmin = null;
            DBCoding objDBCoding = null;
            string strXMLPaceResponse = string.Empty;
            bool blnResult = true;
            try
            {
                objAdmin = new CTAdmin();
                hinhMultiTermCode.Value = objAdmin.GetAttribDetails(strTrialName, "cttrialtools", "MULTITERMCODE");

                if (hinhMultiTermCode.Value == "NO")
                {
                    if (hinhLLTName.Value != "")
                    {
                        lblStatusMsg.Text = "";
                        //txtEnterTerm.Text = "";
                        lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();                        
                        blnResult = false;
                    }
                }
                if (blnResult == true)
                {
                    objDBCoding = new DBCoding();
                    objDBCoding.QuickManualAcceptTerm(strTrialName, strLoginID, hinhJobID.Value, hinhPaceJobID.Value, hinhVTermID.Value, strEnteredTerm, ref strXMLPaceResponse);
                    XmlDocument objXMLResponse = new XmlDocument();
                    objXMLResponse.LoadXml(strXMLPaceResponse);
                    XmlNode objXMLTermsStatus = objXMLResponse.SelectSingleNode("//pace-res/pace-rsh/status");
                    string status = objXMLTermsStatus.Attributes["code"].Value;
                    if (status != "100")
                    {
                        XmlNode objXMLCTerm = objXMLTermsStatus.SelectSingleNode("//errors");
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = objXMLCTerm.InnerText;
                        blnResult = false;
                        rbAllSuggestion.Enabled = false;
                        rbStrongSuggestion.Enabled = false;
                        rbTopSuggestion.Enabled = false;
                    }
                    else
                    {
                        objDBCoding.UpdateJobStatus(strTrialName, hinhJobID.Value, hinhPaceJobID.Value);
                        blnResult = true;
                    }
                }
            }
            catch (Exception ExQuickManualCoding)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExQuickManualCoding);
            }
            finally
            {
                if (objDBCoding != null)
                    objDBCoding = null;
                if (objAdmin != null)
                    objAdmin = null;
            }
            return blnResult;
        }
        private bool AcceptTerm(int AcceptVal)
        {
            CTAdmin objAdmin = null;
            DBCoding objDBCoding = null;
            string strXMLPaceResponse = string.Empty;
            bool blnResult = true;
            string lstrFromPage = string.Empty;
            try
            {
                objAdmin = new CTAdmin();
                hinhMultiTermCode.Value = objAdmin.GetAttribDetails(strTrialName, "cttrialtools", "MULTITERMCODE");

                if (hinhMultiTermCode.Value == "NO")
                {
                    if (hinhLLTName.Value != "")
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                        blnResult = false;
                    }
                }
                if (blnResult == true)
                {
                    if (AcceptVal == 2)
                    {
                        hinhCTermID.Value = "100";
                        hinhUID.Value = "DNC";
                    }
                    if (AcceptVal == 3)
                    {
                        hinhCTermID.Value = "101";
                        hinhUID.Value = "QUERY";
                    }

                    objDBCoding = new DBCoding();
                    lstrFromPage = "Suggestion";
                    objDBCoding.AcceptTerm(strTrialName, strLoginID, hinhJobID.Value, hinhPaceJobID.Value, hinhVTermID.Value, hinhCTermID.Value, hinhUID.Value, lstrFromPage, ref strXMLPaceResponse);                   
                    lblUIDValue.Text = hinhUID.Value;
                    lblLLTValue.Text = hinhLLTName.Value;
                    objDBCoding.UpdateJobStatus(strTrialName, hinhJobID.Value, hinhPaceJobID.Value);
                    blnResult = true;
                }
            }
            catch (Exception ExAcceptTerm)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExAcceptTerm);                
            }
            finally
            {
                if (objDBCoding != null)
                    objDBCoding = null;
                if (objAdmin != null)
                    objAdmin = null;
            }
            return blnResult;
        }       
        protected void cmdAssignDNC_Click(object sender, EventArgs e)
        {
            bool blnAccept = AcceptTerm(2);
            hinhAssignDNC.Value = "DNC";
            if (blnAccept == true)
            {
                GetSuggestionList(2);
            }
        }
        protected void cmdAssignQuery_Click(object sender, EventArgs e)
        {
            bool blnAccept = AcceptTerm(3);
            hinhAssignDNC.Value = "QUERY";
            if (blnAccept == true)
            {
                ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "AssignQry('" + strCRFObjectID + "'," +

                                                      "'" + strVisitID + "','" + strSectionID + "','" + strFieldID + "','" + strMRRowID + "')", true);

                //ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);

            }
        }


        private void GetAssignQueryValues()
        {
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTerms = null;
            try
            {
                string strVTermValue = hinhVTerm.Value;
                strVTermValue = strVTermValue.Replace("'", "''");


                DBHelper objDBHelper = new DBHelper(strTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT CRFOBJECTID,VISITID,SECTIONID,FIELDID,MRROWID FROM TERMVALUE WHERE JOBID='" + hinhJobID.Value + "' AND TERM='" + strVTermValue + "'" + " AND SUBID='"+ strSubjectId +"'");
                dtblTerms = new DataTable();
                dtblTerms = objDBHelper.FillDataTable(strQuery.ToString());
                if (dtblTerms.Rows.Count > 0)
                {
                    strCRFObjectID = dtblTerms.Rows[0]["CRFOBJECTID"].ToString();
                    strVisitID = dtblTerms.Rows[0]["VISITID"].ToString();
                    strSectionID = dtblTerms.Rows[0]["SECTIONID"].ToString();
                    strFieldID = dtblTerms.Rows[0]["FIELDID"].ToString();
                    strMRRowID = dtblTerms.Rows[0]["MRROWID"].ToString();
                }
            }
            catch (Exception ExGetAssignQueryValues)
            {
                AccLogHandler.LogException(strTrialName, ExGetAssignQueryValues);
            }
            finally
            {
                if (dtblTerms != null)
                    dtblTerms.Dispose();                
            }
        }

        protected void rbTopSuggestion_CheckedChanged(object sender, EventArgs e)
        {
            GetSuggestionList(1);
        }

        protected void rbStrongSuggestion_CheckedChanged(object sender, EventArgs e)
        {
            GetSuggestionList(1);
        }

        protected void rbAllSuggestion_CheckedChanged(object sender, EventArgs e)
        {
            GetSuggestionList(1);
        }

        protected void ddlKeyPhrase_SelectedIndexChanged(object sender, EventArgs e)
        {
            strFilterVal = ddlKeyPhrase.SelectedValue;
            strPhraseFilterVal = ddlPhrase.SelectedValue;
            GetSuggestionList(1);
        }
        protected void ddlPhrase_SelectedIndexChanged(object sender, EventArgs e)
        {
            strPhraseFilterVal = ddlPhrase.SelectedValue;
            strFilterVal = ddlKeyPhrase.SelectedValue;
            GetSuggestionList(1);
        }

        protected void cmdSearchDictionary_Click(object sender, EventArgs e)
        {
            Server.Transfer(strRedirectPath);
        }

              
    }
}