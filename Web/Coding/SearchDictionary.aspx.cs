/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : SearchDictionary.aspx.cs
Type : Coding Interface 
Description : This page is used to search the Dictionary.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 12-Dec-2012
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
    public partial class SearchDictionary : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromPage = string.Empty;
        string strDictID = string.Empty;
        string strDictType = string.Empty;
        string strPath = string.Empty;
        string strJobID = string.Empty;
        string strPaceJobID = string.Empty;
        string strVtermID = string.Empty;
        string strCtermID = string.Empty;
        string strLLTNameID = string.Empty;
        string strUID = string.Empty;
        string strVTerm = string.Empty;
        string strFieldName = string.Empty;
        string strDictionaryCode = string.Empty;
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
                    hinhCTermID.Value = Request.QueryString["CTermID"].ToString();

                if (Request.QueryString["VTerm"] != null)
                    hinhVTerm.Value = Request.QueryString["VTerm"].ToString();

                if (Request.QueryString["DictID"] != null)
                    strDictID = Request.QueryString["DictID"].ToString();

                if (Request.QueryString["DictCode"] != null)
                    hinhDictCode.Value = Request.QueryString["DictCode"].ToString();

                if (Request.QueryString["Name"] != null)
                    hinhName.Value = Request.QueryString["Name"].ToString();

                if (strFromPage != "Suggestion")
                {
                    pnlSearchDict.Visible = false;
                }

                if (!IsPostBack)
                {
                    if (Request.QueryString["UID"] != null)
                        hinhUID.Value = Request.QueryString["UID"].ToString();

                    if (Request.QueryString["LLTName"] != null)
                        hinhLLTName.Value = Request.QueryString["LLTName"].ToString();

                    Localization();
                    GetDictSearchList(1);
                }
                cmdSearch.Attributes.Add("onclick", "return SearchDict('" + ViewState["ErrorMsg"].ToString() + "','" + strDictType.ToString() +"')");
                strJobID = hinhJobID.Value;
                strPaceJobID = hinhPaceJobID.Value;
                strVtermID = hinhVTermID.Value;
                strCtermID = hinhCTermID.Value;
                strLLTNameID = hinhLLTName.Value;
                strUID = hinhUID.Value;
                strVTerm = hinhVTerm.Value;
                strFieldName = hinhFieldName.Value;
                strDictionaryCode = hinhDictCode.Value;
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
                string[] strarrResourceID = { "RES_LBL_DICTSEARCH", "RES_PREFTERM_PAGE_HEADER", "RES_LBL_MODJOBS_DICTNRY", "RES_LBL_AUDTERM_VERBTERM", "RES_LBL_UID", "RES_LBL_VIEWALTRMS_LNAME", "RES_LBL_ACTION", "RES_BTN_REJECT", "RES_LBL_SEARCH", "RES_LBL_CANCEL", "RES_MSG_ENTERDATAFORTEXTFIELDS" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblCodingHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                //lblDictHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblDictionary.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblVTermName.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblUID.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                if (hinhName.Value == "LLT Name")
                {
                    lblLLTName.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                }
                else
                {
                    lblLLTName.Text = "Drug Name";
                }
                lblAction.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdReject.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdSearch.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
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
            hinhLLTName.Value = "";
            hinhUID.Value = "";
            lblLLTValue.Text = "";
            lblUIDValue.Text = "";
            GetDictSearchList(2);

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
        private void GetDictSearchList(int Val)
        {
            string strHideTermList = string.Empty;
            string strContentFormat = string.Empty;
            DBCoding objDBCoding = null;
            string strXMLPaceResponse = string.Empty;
            try
            {
                lblDictVal.Text = hinhDictCode.Value;
                lblVTermVal.Text = hinhVTerm.Value;
                lblLLTValue.Text = hinhLLTName.Value;
                lblUIDValue.Text = hinhUID.Value;

                objDBCoding = new DBCoding();
                objDBCoding.GetDictionarySearchUI(strTrialName, strLoginID, hinhJobID.Value, hinhPaceJobID.Value, hinhVTermID.Value, ref strXMLPaceResponse);

                strContentFormat = "<table width='100%' border='0' cellspacing='0' cellpadding='2'>";
                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(strXMLPaceResponse);

                if (Val == 2)
                {
                    string strval = string.Empty;
                    XmlNode objXMLCTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-search-ui/c-terms-section");
                    int intCount = objXMLCTerms.ChildNodes.Count;
                    if (intCount < 2)
                    {
                        hinhLLTName.Value = "";
                        hinhUID.Value = "";
                        lblLLTValue.Text = "";
                        lblUIDValue.Text = "";
                    }
                }
                XmlNode objXMLTermTitle = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-search-ui/c-terms-section/c-term-titles");            
                strDictType = objXMLTermTitle.Attributes["text-title"].Value;

                XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-search-ui/dictionary-search-section");
                int intDictCount = objXMLTerms.ChildNodes.Count;
                string TextNames = string.Empty;
                if (intDictCount > 0)
                {
                    foreach (XmlNode objXMLTerm in objXMLTerms.ChildNodes)
                    {
                        string strType = objXMLTerm.Attributes["type"].Value;
                        strHideTermList = objXMLTerm.Attributes["title"].Value;
                        string strName = objXMLTerm.Attributes["field-name"].Value;

                        string strtextbox = "<input id='txtTerms' type='text' name='" + strName + "'/> ";
                        TextNames = TextNames + strName + ",";
                        strContentFormat = strContentFormat + "<tr>";
                        strContentFormat = strContentFormat + "<td valign='middle' align='left' width='40%'>";
                        if (strType != "select")
                        {
                            strContentFormat = strContentFormat + strHideTermList + "</td>";
                            strContentFormat = strContentFormat + "<td valign='middle' align='left'>:</td>";
                            strContentFormat = strContentFormat + "<td height='1px'>" + strtextbox;
                            strContentFormat = strContentFormat + "</td>";
                        }
                        else
                        {
                            XmlNode objXMLTermsList = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-search-ui/dictionary-search-section/s-field/s-field-data");
                            int intCount = objXMLTermsList.ChildNodes.Count;
                            strContentFormat = strContentFormat + strHideTermList + "</td>";
                            strContentFormat = strContentFormat + "<td valign='middle' align='left'>:</td>";
                            strContentFormat = strContentFormat + "<td height='1px'>";
                            strContentFormat = strContentFormat + "<select name='" + strName + "' id='" + strName + "'>";
                            strContentFormat = strContentFormat + "<option>ALL</option>";
                            foreach (XmlNode objXMLDict in objXMLTermsList.ChildNodes)
                            {
                                strContentFormat = strContentFormat + "<option>" + objXMLDict.InnerText + "</option>";
                            }
                            strContentFormat = strContentFormat + "</select>";
                            strContentFormat = strContentFormat + "</td>";
                        }

                        strContentFormat = strContentFormat + "</tr>";
                    }
                    hinhTextNames.Value = TextNames.TrimEnd(',');
                    strContentFormat = strContentFormat + "</table>";
                    lblTerms.Text = strContentFormat;
                    strContentFormat = string.Empty;
                }

                if (hinhLLTName.Value == "" && (hinhUID.Value == "0" || hinhUID.Value == ""))
                {
                    pnlReject.Visible = false;
                }
                else
                {
                    pnlReject.Visible = true;
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ExGetDictSearchList)
            {
                AccLogHandler.LogException(strTrialName, ExGetDictSearchList);
            }
            finally
            {
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
        protected void cmdSearch_Click(object sender, EventArgs e)
        {
            hinhFieldName.Value = hinhFieldName.Value.TrimEnd('^');
            strFieldName = hinhFieldName.Value;
            GetDictSearchList(2);
            strPath = string.Empty;         
            strPath = "SearchResults.aspx?PageSelected=Search&FromPage=" + strFromPage + "&JobID=" + strJobID + "&PaceJobID=" + strPaceJobID + "&VTermID=" + strVtermID + "&CTermID=" + strCtermID + "&LLTName=" + strLLTNameID + "&UID=" + strUID + "&VTerm=" + strVTerm + "&FieldNamesAndValues=" + strFieldName + "&DictCode=" + strDictionaryCode;
            Server.Transfer(strPath);
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            if (strFromPage == "Suggestion")
            {
                string Values = strJobID + "|" + strPaceJobID + "|" + strVtermID + "|" + strLLTNameID + "|" + strUID + "|" + strVTerm + "|" + strDictionaryCode + "|SearchResult";
                Server.Transfer("Suggestion.aspx?PageSelected=Suggestion&FromPage=SearchResult&SelectedValue=" + Values);
            }
            else
            {
                Server.Transfer("JobList.aspx?PageSelected=JobList&FromPage=Create&Val=" + strDictID);
            }
        }
    }
}