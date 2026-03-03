/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Coding
File Name : PrefTerm.aspx.cs
Type : Coding Interface 
Description : This page is used to display the Preffered Terms
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 20-Nov-2012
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
using System.Drawing;

namespace Acceliant.Coding
{
    public partial class PrefTerm : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                if (!IsPostBack)
                {
                    CoreLibrary.Login objLogin = new CoreLibrary.Login();
                    bool blnStatus = false;
                    blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                    if (!blnStatus)
                    {
                        Session["TranID"] = "CTP004";
                        ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                        return;
                    }

                    Localization();
                }
                GetDictionarySearchTerms();
                cmdOK.Attributes.Add("onclick", "javascript:ClosePopup();");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogPageException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceID = { "RES_PREFTERM_PAGE_HEADER", "RES_BTN_OK" };
                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblPrefHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                cmdOK.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogPageException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
                if(objGlobalization != null)
                    objGlobalization = null;
            }
        }
        private void GetDictionarySearchTerms()
        {
            string strXMLPaceResponse = string.Empty;
            string strContentFormat = string.Empty;
            string strIndent = string.Empty;
            string[] strarrDict;
            DBCoding objDBCoding = null;
            try
            {
                objDBCoding = new DBCoding();
                objDBCoding.GetDictionaryTerms(strTrialName, strLoginID, Request.QueryString["JobID"].ToString(), Request.QueryString["PaceJobID"].ToString(), Request.QueryString["VTermID"].ToString(),Request.QueryString["FieldValue"].ToString(), ref strXMLPaceResponse);
                
                strContentFormat = "<table width='100%' border='0' cellspacing='0' cellpadding='2'>";                
                XmlDocument objXMLResponse = new XmlDocument();
                objXMLResponse.LoadXml(strXMLPaceResponse);
                XmlNode objXMLTerms = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-terms/dictionary-section/dictionary/d-terms");
                int intCount = objXMLTerms.ChildNodes.Count;
                if (intCount > 0)
                {
                    XmlNode objXMLCTermsHeader = objXMLResponse.SelectSingleNode("//pace-res/pace-rsb/dictionary-terms/dict-terms-section/dict-term");
                    string strDictList = objXMLCTermsHeader.SelectSingleNode("dict-hierarchy").InnerText;
                    strDictList = strDictList.Replace("||","^");
                    strarrDict = strDictList.Split('^');
                    for (int i = 0; i < strarrDict.Length; i++)
                    {
                        strContentFormat = strContentFormat +  "<tr>";
                        strContentFormat = strContentFormat + "<td valign='middle' align='left' width='97%' class='PrefTerm"+ i.ToString() + "'>";
                        strContentFormat = strContentFormat + strIndent + strarrDict[i].ToString();
                        strContentFormat = strContentFormat +  "</td>";
                        strContentFormat = strContentFormat +  "</tr>";                        
                        strIndent = strIndent + "&nbsp;&nbsp;&nbsp;";
                    }
                    strContentFormat = strContentFormat + "</table>";
                    lblPrefTerm.Text = strContentFormat;
                    strContentFormat = string.Empty;                               
                }                
            }
            catch (System.Threading.ThreadAbortException)
            {
            }
            catch (Exception ExGetDictionarySearchTerms)
            {
                AccLogHandler.LogPageException(strTrialName, ExGetDictionarySearchTerms);
            }
            finally
            {
                if (objDBCoding != null)
                    objDBCoding = null;
            }
        }
    }
}