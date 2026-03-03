/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : SearchResult.aspx.cs
Type : Coding Interface 
Description : This page is gives the results of searched dictionary.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 30-Nov-2012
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
    public partial class SearchResults : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strTitleName = string.Empty;
        string strFromPage = string.Empty;
        string strSearchTermErrorMsg = string.Empty;
       
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {               
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                if (Request.QueryString["FromPage"] != null)
                    strFromPage = Request.QueryString["FromPage"].ToString();

                if (Request.QueryString["JobID"] != null)
                    hinhJobID.Value = Request.QueryString["JobID"].ToString();

                if (Request.QueryString["PaceJobID"] != null)
                    hinhPaceJobID.Value = Request.QueryString["PaceJobID"].ToString();

                if (Request.QueryString["VTermID"] != null)
                    hinhVTermID.Value = Request.QueryString["VTermID"].ToString();

                if (Request.QueryString["CTermID"] != null)
                {
                    hinhCTermID.Value = Request.QueryString["CTermID"].ToString();
                    hinhCTermID.Value = hinhCTermID.Value.Replace("'", "&#39;");
                }
                
                if (Request.QueryString["UID"] != null)
                    hinhUID.Value = Request.QueryString["UID"].ToString();

                if (Request.QueryString["LLTName"] != null)
                    hinhLLTName.Value = Request.QueryString["LLTName"].ToString();

                if (Request.QueryString["VTerm"] != null)
                    hinhVTerm.Value = Request.QueryString["VTerm"].ToString();

                if (Request.QueryString["DictCode"] != null)
                    hinhDictCode.Value = Request.QueryString["DictCode"].ToString();

                if (Request.QueryString["FromPage"] != null)
                    hinhAccept.Value = Request.QueryString["FromPage"].ToString();

                if (Request.QueryString["FieldNamesAndValues"] != null)
                    hinhFieldValuesAndNames.Value = Request.QueryString["FieldNamesAndValues"].ToString();

                if (strFromPage == "JobList" || strFromPage == string.Empty)
                {
                    pnlSearchResult.Visible = false;
                    cmdSuggestion.Visible = false;                    
                }

                lblDictVal.Text = hinhDictCode.Value;
                lblVTermVal.Text = hinhVTerm.Value;
                lblLLTValue.Text = hinhLLTName.Value;
                lblUIDValue.Text = hinhUID.Value;

                if (!IsPostBack)
                {
                    Localization();

                    //if (Request.QueryString["FromPage"] != null)
                    //    strFromPage = Request.QueryString["FromPage"].ToString();
                
                    //if (Request.QueryString["JobID"] != null)
                    //    hinhJobID.Value = Request.QueryString["JobID"].ToString();

                    //if (Request.QueryString["PaceJobID"] != null)
                    //    hinhPaceJobID.Value = Request.QueryString["PaceJobID"].ToString();

                    //if (Request.QueryString["VTermID"] != null)
                    //    hinhVTermID.Value = Request.QueryString["VTermID"].ToString();
                
                    //if (Request.QueryString["CTermID"] != null)
                    //    hinhCTermID.Value = Request.QueryString["CTermID"].ToString();

                    //if (Request.QueryString["UID"] != null)
                    //    hinhUID.Value = Request.QueryString["UID"].ToString();

                    //if (Request.QueryString["LLTName"] != null)
                    //    hinhLLTName.Value = Request.QueryString["LLTName"].ToString();

                    //if (Request.QueryString["VTerm"] != null)
                    //    hinhVTerm.Value = Request.QueryString["VTerm"].ToString();

                    //if (Request.QueryString["DictCode"] != null)
                    //    hinhDictCode.Value = Request.QueryString["DictCode"].ToString();

                    //if (Request.QueryString["FromPage"] != null)
                    //    hinhAccept.Value = Request.QueryString["FromPage"].ToString();

                    //if (Request.QueryString["FieldNamesAndValues"] != null)
                    //    hinhFieldValuesAndNames.Value = Request.QueryString["FieldNamesAndValues"].ToString();

                    //if (strFromPage == "JobList" || strFromPage == string.Empty)
                    //{
                    //    pnlSearchResult.Visible = false;
                    //    cmdSuggestion.Visible = false;
                    //    cmdSuggestion1.Visible = false;
                    //}
                
                    if (hinhAccept.Value == "Accept")
                    {
                        bool blnAccept = AcceptTerm(); 
                        if (blnAccept == true)
                        {
                            NavigateToList();
                        }
                    }

                    //lblDictVal.Text = hinhDictCode.Value;
                    //lblVTermVal.Text = hinhVTerm.Value;
                    //lblLLTValue.Text = hinhLLTName.Value;
                    //lblUIDValue.Text = hinhUID.Value;
                    
                    GetDictionaryList();
                }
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
                string[] strarrResourceID = { "RES_LBL_SEARCHRESULT", "RES_LBL_REFRESH", "RES_LBL_PREFTRM_HDETERM", "RES_PREFTERM_PAGE_HEADER", "RES_LBL_MODJOBS_DICTNRY", "RES_LBL_AUDTERM_VERBTERM", "RES_LBL_UID", "RES_LBL_VIEWALTRMS_LNAME", "RES_LBL_ACTION", "RES_BTN_REJECT", "RES_MSG_SRCHRESLT_NOCODE", "RES_LBL_PREFTRM_AUTOENCSUG", "RES_BTN_SRCHRESLT_NWSRCH", "RES_BTN_SRCHRESLT_SUGGTN", "RES_MSG_NOSEARCHRESULT" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblCodingHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdRefreshHide.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();                
                lblHideTerm.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                //lblDictHeading.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblDictionary.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblVTermName.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblUID.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblLLTName.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblAction.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdReject.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblPrefHeading.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                cmdNewSearch.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdSuggestion.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                strSearchTermErrorMsg = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();   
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
        protected void cmdReject_Click(object sender, EventArgs e)
        {
            RejectTerm();
            NavigateToList();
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
        private bool GetDictionaryList()
        {
            string strStrength = string.Empty;
            string strHideTermList = string.Empty;
            string strContentFormat = string.Empty;
            string strIndent = string.Empty;
            string SerialNo = string.Empty;
            string strXMLPaceResponse = string.Empty;
            string[] strarrDict;
            DataTable dtblDictionaryList = null;
            DBCoding objDBCoding = null;            
            try
            {
                if (hinhLLTName.Value == "" && (hinhUID.Value == "0" || hinhUID.Value == ""))
                {
                    pnlReject.Visible = false;
                }
                else
                {
                    pnlReject.Visible = true;
                }
                objDBCoding = new DBCoding();
                objDBCoding.GetSearchDictionaryTerms(strTrialName, strLoginID, hinhJobID.Value, hinhPaceJobID.Value, hinhVTermID.Value, hinhFieldValuesAndNames.Value, ref strXMLPaceResponse);
    
                strContentFormat = "<table width='100%' border='0' cellspacing='0' cellpadding='2'>";                
                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(strXMLPaceResponse);
                XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-terms/dictionary-section/dictionary/d-terms");
                
                XmlNode objXMLCTermsHeader = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-terms/dict-terms-section");
                int intDictCount = objXMLCTermsHeader.ChildNodes.Count;
                if (intDictCount > 0)
                {
                    #region "To List Suggestion"
                    string strDictList = string.Empty;
                    int j = 1;
                    foreach (XmlNode objXMLDict in objXMLCTermsHeader.ChildNodes)
                    {
                        string ctermcode = objXMLDict.SelectSingleNode("c-term-code").InnerText;
                        //string ctermid = "";
                        string ctermid = objXMLDict.SelectSingleNode("c-term-id").InnerText;
                        string CTermValue = Server.UrlEncode(objXMLDict.SelectSingleNode("dict-hierarchy").InnerText);
                        strDictList = objXMLDict.SelectSingleNode("dict-hierarchy").InnerText;
                        strDictList = strDictList.Replace("||", "^");
                        strarrDict = strDictList.Split('^');

                        string strLLTName =Server.UrlEncode(hinhLLTName.Value);
                        string strVName = Server.UrlEncode(hinhVTerm.Value);
                        string strSearchText = Server.UrlEncode(hinhFieldValuesAndNames.Value);

                        string LLtName = '"' + strLLTName + '"';
                        string VTerm = '"' + strVName + '"';
                        string SearchText = '"' + strSearchText + '"';

                        //string LLTvalue = string.Empty;
                        //LLTvalue = hinhLLTName.Value.Replace(" ", "&nbsp;");
                        //string VTerm = hinhVTerm.Value.Replace(" ", "&nbsp;");

                        hinhCtermValue.Value = CTermValue;
                        string btnAccept = "<input type='button' value='Accept' CTermValue='" + CTermValue + "' class='ButtonStyle' onclick=javascript:Test('" + hinhJobID.Value + "','" + hinhPaceJobID.Value + "','" + hinhVTermID.Value + "','" + ctermid + "'," + LLtName + ",'" + ctermcode + "'," + VTerm + ",'" + hinhDictCode.Value + "'," + SearchText + ",this);>";
                        //string btnAccept = "<input type='button' value='Accept' class='ButtonStyle' onclick=javascript:Test('" + hinhJobID.Value + "','" + hinhPaceJobID.Value + "','" + hinhVTermID.Value + "','" + ctermid + "'," + LLtName + ",'" + ctermcode + "'," + VTerm + ",'" + hinhDictCode.Value + "','" + hinhFieldValuesAndNames.Value + "');>";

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
                                    if (hinhLLTName.Value == "" && (hinhUID.Value == "0" || hinhUID.Value == ""))
                                    {
                                        strContentFormat = strContentFormat + btnAccept;
                                    }
                                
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
                                strContentFormat = strContentFormat + "<td valign='middle' align='left' width='80%' class='PrefTerm" + i.ToString() + "'>";
                                strContentFormat = strContentFormat + SerialNo + strIndent + strarrDict[i].ToString();
                                strContentFormat = strContentFormat + "</td>";
                                strContentFormat = strContentFormat + "<td width='20%' align='left'>";
                                if (i == strarrDict.Length - 1)
                                {
                                    if (hinhLLTName.Value == "" && (hinhUID.Value == "0" || hinhUID.Value == ""))
                                    {
                                        strContentFormat = strContentFormat + btnAccept;
                                    }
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
                    dtblDictionaryList = new DataTable();
                    dtblDictionaryList.Columns.Add("HideTerms");
                    dtblDictionaryList.Columns.Add("Value");
                    bool blnlblLLTnamecheck = true;
                    foreach (XmlNode objXMLTerm in objXMLTerms.ChildNodes)
                    {
                        DataRow drDictionaryList = dtblDictionaryList.NewRow();
                        string strLevel = objXMLTerm.Attributes["level"].Value;
                        string strHideTermVal = string.Empty;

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
                            hinhName.Value = "LLT Name";
                            //pnlDiv.Visible = false;                            
                        }
                        else if (strTitleName == "DN")
                        {
                            lblLLTName.Text = "Drug Name";
                            hinhName.Value = "Drug Name";
                            blnlblLLTnamecheck = false;
                            //pnlDiv.Visible = true;                            
                        }
                        drDictionaryList[0] = strHideTermList;
                        drDictionaryList[1] = strHideTermVal;
                        dtblDictionaryList.Rows.Add(drDictionaryList);
                        dtblDictionaryList.AcceptChanges();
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
                    lblStatusMsg.Text = strSearchTermErrorMsg;
                }
                rptHideTerms.DataSource = dtblDictionaryList;
                rptHideTerms.DataBind();
                return true;
            }
            catch (Exception ExGetDictionaryList)
            {
                AccLogHandler.LogException(strTrialName, ExGetDictionaryList);
                return false;
            }
            finally
            {
                if(dtblDictionaryList!=null)
                    dtblDictionaryList.Dispose();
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
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName,ex);
            }            
        }
        protected void cmdRefreshHide_Click(object sender, EventArgs e)
        {
            GetDictionaryList();
        }
        protected void cmdNewSearch_Click(object sender, EventArgs e)
        {
            Server.Transfer("SearchDictionary.aspx?FromPage=Suggestion&PageSelected=Search&JobID=" + hinhJobID.Value + "&PaceJobID=" + hinhPaceJobID.Value + "&VTermID=" + hinhVTermID.Value + "&CTermID=" + hinhCTermID.Value + "&LLTName=" + hinhLLTName.Value + "&UID=" + hinhUID.Value + "&DictCode=" + hinhDictCode.Value + "&VTerm=" +Server.UrlEncode(hinhVTerm.Value) + "&FieldNamesAndValues=" + hinhFieldValuesAndNames.Value + "&Name=" + hinhName.Value);
        }        
        protected void cmdSuggestion_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }       
        private bool AcceptTerm()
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
                        blnResult= false;
                    }
                }
                if (blnResult == true)
                {
                    objDBCoding = new DBCoding();
                    lstrFromPage = "SearchResult";
                    objDBCoding.AcceptTerm(strTrialName, strLoginID, hinhJobID.Value, hinhPaceJobID.Value, hinhVTermID.Value, hinhCTermID.Value, hinhUID.Value,lstrFromPage, ref strXMLPaceResponse);
                    objDBCoding.UpdateJobStatus(strTrialName, hinhJobID.Value, hinhPaceJobID.Value);
                    blnResult = true;
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ExAcceptTerm)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExAcceptTerm);                
            }          
            return blnResult;
        }
        private void NavigateToList()
        {
            string Values = Convert.ToString(hinhJobID.Value) + "|" + Convert.ToString(hinhPaceJobID.Value) + "|" + Convert.ToString(hinhVTermID.Value) + "|" + Convert.ToString(hinhLLTName.Value) + "|" + Convert.ToString(hinhUID.Value) + "|" +Server.UrlEncode(Convert.ToString(hinhVTerm.Value)) + "|" + Convert.ToString(hinhDictCode.Value)+"|SearchResult";
            //string lstrPath="Suggestion.aspx?PageSelected=Suggestion&FromPage=SearchResult&SelectedValue=" + Values;
            //Server.Transfer(lstrPath,false);
            Response.Redirect("Suggestion.aspx?PageSelected=Suggestion&FromPage=SearchResult&SelectedValue=" + Values, false);  
        }
    }
}