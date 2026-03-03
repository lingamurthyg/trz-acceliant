//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : DataFormEditor.aspx.cs
//   CLASS NAME(S)	    : DataFormEditor
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 20-Sep-2010
//   Current Version #	: <1.000>
//
/////////////////////////////////////// REVISIONS ////////////////////////////////
//
// Date		     Name			         Version#    Description
// -----------	----------------------- ----------  ------------------------------
// 
//
//////////////////////////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.Epro.Presenters;
using System.Xml;
using Acceliant.Epro.Gateways;
using Acceliant.Epro.Contracts;
using Acceliant.Domain.Epro.Entities;
using EProCommonLib;
using System.Data;
using System.Net;
using System.Configuration;
using System.Text;
using System.Globalization;
using Acceliant.EPRO.UserControls;
using Acceliant.LogHandler;
/// <summary>
/// This class is used to edit/save/submit the section.
/// </summary>
namespace Acceliant.EPRO.DataForm
{
    public partial class DataFormEditor : EPROBasePage
    {

        private XmlNodeList tempFields;
        private XmlNodeList CodeListNames;
        private XmlDocument codelist;
        string DataFormName = string.Empty;
        string SectionLabel = string.Empty;
        string formID = string.Empty;
        string VisitID = string.Empty;
        string deviceType = string.Empty;
        string loginID = string.Empty;
        string trialName = string.Empty;
        /// <summary>
        /// This method is using to set the response cache properties.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnInit(EventArgs e)
        {
            // Prevent caching
            Response.Cache.SetExpires(DateTime.UtcNow.AddMinutes(-1));
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            base.OnInit(e);
        }

        /// <summary>
        /// This method is used to display the section in edit/view mode based on the section status.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                Session["pageInfo"] = "pnlDataForm";
                if (!string.IsNullOrEmpty(Request.QueryString["FormName"]))
                {
                    DataFormName = Request.QueryString["FormName"].ToString();
                    SectionLabel = Request.QueryString["FormLabel"].ToString();
                    formID = Request.QueryString["FormID"].ToString();
                    VisitID = Request.QueryString["VisitID"].ToString();
                    Session["SecStatus"] = Request.QueryString["SecStatus"].ToString();
                    Session["FormName"] = DataFormName;
                    Session["VisitID"] = VisitID;
                    Session["FormID"] = formID;
                    Session["SectionLabel"] = SectionLabel;
                }
                else
                {
                    DataFormName = Session["FormName"].ToString();
                    SectionLabel = Session["SectionLabel"].ToString();
                    formID = Session["FormID"].ToString();
                    VisitID = Session["VisitID"].ToString();
                }
                EProCommon objCommon = new EProCommon();
                string trialName = string.Empty;

                if (Session["UserName"] != null)
                {
                    loginID = Session["UserName"].ToString();
                }

                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }

                string result1 = string.Empty;

                bool resu;
                string crfObjectID = string.Empty;
                string errorMsg = string.Empty;
                resu = objCommon.GetCRFObjectIdForUser(trialName, loginID, ref crfObjectID, ref errorMsg);
                lblFormName.Text = SectionLabel;
                EproForm.FormName = DataFormName;
                string version = string.Empty;
                resu = objCommon.GetCurrentVersionNumber(trialName, Convert.ToInt32(crfObjectID), ref version, ref errorMsg);
                ManageXMLDocument manageXMLDocument = new ManageXMLDocument(trialName);
                string res = manageXMLDocument.GetXML(DataFormName + version);
                EproForm.NumberOfQuestionPerRow = 1;
                EproForm.QuestionRootTagName = "Question";
                EproForm.QuestionTagName = "QuestionTag";
                EproForm.QuestionValueTagName = "QuestionValue";
                EproForm.AnswerId = "QuestionAnswer";
                EproForm.ValidationGroup = "dddddddd";

                codelist = new XmlDocument();
                codelist.LoadXml(res);
                CodeListNames = codelist.GetElementsByTagName("field");

                Int32 sectionID = 0;
                if (!IsPostBack)
                {
                    hdnCurrentNode.Value = "0";

                    ListOfCodeListCollection codeListCollection = new ListOfCodeListCollection();
                    resu = objCommon.GetCodeListforSection(trialName, Convert.ToInt32(Session["FormID"].ToString()), ref codeListCollection, ref errorMsg);
                    if (codeListCollection != null)
                    {
                        EproForm.CodeListItems = codeListCollection;
                    }
                }
                DataTable dtSections = new DataTable();
                sectionID = Convert.ToInt32(Session["FormID"].ToString());
                DataTable dtMRE = new DataTable();
                DataTable dtSectionData = new DataTable();
                resu = objCommon.GetSubmittedSectionData(trialName, crfObjectID, VisitID, sectionID.ToString(), ref dtSectionData, ref dtMRE, ref errorMsg);
                if (dtSectionData.Rows.Count > 0)
                {
                    if (Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0")
                    {
                        btnNext.Visible = false;
                    }
                    else
                    {
                        btnNext.Visible = true;
                    }
                }
                //If user configures the number of questions per page, the display those number of question in the page with next and previous buttons.
                //else display all questions at once.
                if (string.IsNullOrEmpty(Request.QueryString["NextQues"]) || Request.QueryString["NextQues"] == "0")
                {
                    Session["TempPrevNoOfQuestions"] = null;
                    string tempCode = string.Empty;
                    int startIndex = 0;
                    int x = Convert.ToInt32(Session["NoOfQuestions"]);
                    int y = 0;
                    if (x < CodeListNames.Count)
                    {


                        for (int i = 0; i < x; i++)
                        {
                            string ctrlType = CodeListNames[startIndex + i].SelectSingleNode("ControlType").InnerText;

                            if (ctrlType == "Check" || ctrlType == "CheckBox")
                            {
                                string cdlist = CodeListNames[i].SelectSingleNode("codelist").InnerText;
                                if (cdlist != "None" && tempCode != cdlist)
                                {
                                    tempCode = cdlist;
                                    ListOfCodeListCollection list = new ListOfCodeListCollection();
                                    if (EproForm.CodeListItems != null)
                                    {
                                        list.CodeLists = EproForm.CodeListItems.CodeLists.FindAll(p => p.CodeListName == cdlist);
                                        y = y + list.CodeLists[0].CodeListCollection.Count;
                                        startIndex = startIndex + list.CodeLists[0].CodeListCollection.Count - 1;
                                    }
                                }
                                else if (cdlist == "None")
                                {
                                    y = y + 1;
                                }
                            }
                            else
                            {
                                y = y + 1;
                            }
                        }
                    }

                    Session["TempPrevNoOfQuestions"] = y;
                    btnNext.PostBackUrl = "DataFormEditor.aspx?&NextQues=" + y;
                    if (x >= CodeListNames.Count)
                    {
                        btnPrev.Visible = false;
                        btnNext.Visible = false;
                        btnSave.Visible = true;
                        btnSubmit.Visible = true;
                        btnCancel.Visible = true;
                    }
                    else
                    {
                        btnNext.Visible = true;
                        btnPrev.Visible = false;
                        btnSave.Visible = false;
                        btnSubmit.Visible = false;
                        btnCancel.Visible = true;
                    }

                }
                else
                {
                    int nextNode;
                    string strAction = string.Empty;
                    if (Session["Action"] != null)
                    {
                        strAction = Session["Action"].ToString();
                    }
                    if (Session["TempNoOfQuestions"] != null)
                    {

                        if (strAction == "Prev")
                        {
                            nextNode = Convert.ToInt16(Request.QueryString["NextQues"]);
                            btnPrev.PostBackUrl = "DataFormEditor.aspx?&Action=Prev&NextQues=" + (nextNode - Convert.ToInt32(Session["NoOfQuestions"]));
                            Session["PrevNode"] = nextNode - Convert.ToInt32(Session["NoOfQuestions"]);
                        }
                        else
                        {
                            nextNode = Convert.ToInt16(Request.QueryString["NextQues"]) + Convert.ToInt32(Session["TempNoOfQuestions"]);
                            if (Session["TempPrevNoOfQuestions"] == null)
                            {
                                Session["TempPrevNoOfQuestions"] = Session["NoOfQuestions"];
                            }
                            btnPrev.PostBackUrl = "DataFormEditor.aspx?&Action=Prev&NextQues=" + (nextNode - Convert.ToInt32(Session["TempNoOfQuestions"]) - Convert.ToInt32(Session["TempPrevNoOfQuestions"]));
                            Session["PrevNode"] = nextNode - Convert.ToInt32(Session["TempNoOfQuestions"]) - Convert.ToInt32(Session["TempPrevNoOfQuestions"]);
                        }

                        btnNext.PostBackUrl = "DataFormEditor.aspx?&NextQues=" + nextNode;
                        Session["TempPrevNoOfQuestions"] = Session["TempNoOfQuestions"];
                        Session["TempNoOfQuestions"] = null;
                    }
                    else
                    {
                        nextNode = Convert.ToInt16(Request.QueryString["NextQues"]) + Convert.ToInt32(Session["NoOfQuestions"]);
                        btnNext.PostBackUrl = "DataFormEditor.aspx?&NextQues=" + nextNode;
                        if (strAction == "Prev")
                        {
                            int prevNode = nextNode - Convert.ToInt32(Session["NoOfQuestions"]);
                            string cdItem = string.Empty;
                            int tempCount = prevNode;
                            for (int i = 0; i < Convert.ToInt32(Session["NoOfQuestions"]); i++)
                            {
                                string ctrlType = CodeListNames[tempCount - i].SelectSingleNode("ControlType").InnerText;
                                int x = 0;
                                if (ctrlType == "Check" || ctrlType == "CheckBox")
                                {
                                    string cdlist = CodeListNames[prevNode - 1].SelectSingleNode("codelist").InnerText;
                                    if (cdlist != "None" && cdItem != cdlist)
                                    {
                                        cdItem = cdlist;
                                        ListOfCodeListCollection list = new ListOfCodeListCollection();
                                        if (EproForm.CodeListItems != null)
                                        {
                                            list.CodeLists = EproForm.CodeListItems.CodeLists.FindAll(p => p.CodeListName == cdlist);
                                            x = list.CodeLists[0].CodeListCollection.Count;
                                            prevNode = prevNode - x;
                                        }
                                    }
                                }
                                else
                                {
                                    prevNode = prevNode - 1;
                                }
                            }

                            if (prevNode < 0)
                            {
                                prevNode = 0;
                            }
                            btnPrev.PostBackUrl = "DataFormEditor.aspx?&Action=Prev&NextQues=" + prevNode;
                            Session["PrevNode"] = prevNode;
                        }
                        else if (Session["TempPrevNoOfQuestions"] != null)
                        {
                            btnPrev.PostBackUrl = "DataFormEditor.aspx?&Action=Prev&NextQues=" + (nextNode - Convert.ToInt32(Session["TempPrevNoOfQuestions"]) - Convert.ToInt32(Session["NoOfQuestions"]));
                            Session["PrevNode"] = nextNode - Convert.ToInt32(Session["TempPrevNoOfQuestions"]) - Convert.ToInt32(Session["NoOfQuestions"]);
                        }
                        else
                        {
                            btnPrev.PostBackUrl = "DataFormEditor.aspx?&Action=Prev&NextQues=" + (nextNode - 2 * Convert.ToInt32(Session["NoOfQuestions"]));
                            Session["PrevNode"] = nextNode - 2 * Convert.ToInt32(Session["NoOfQuestions"]);
                        }
                        Session["TempPrevNoOfQuestions"] = null;
                    }


                    if (nextNode >= CodeListNames.Count)
                    {
                        btnPrev.Visible = true;
                        btnNext.Visible = false;
                        btnSave.Visible = true;
                        btnSubmit.Visible = true;
                        btnCancel.Visible = true;
                    }
                    else
                    {
                        btnPrev.Visible = true;
                        btnNext.Visible = true;
                        btnSave.Visible = false;
                        btnSubmit.Visible = false;
                        btnCancel.Visible = true;
                    }
                }
                if (Session["NoOfQuestions"] is DBNull || Session["NoOfQuestions"] == "" || Session["NoOfQuestions"].ToString() == "0")
                {
                    btnNext.Visible = false;
                    btnPrev.Visible = false;
                    btnSave.Visible = true;
                    btnSubmit.Visible = true;
                    btnCancel.Visible = true;
                }

                System.Web.HttpBrowserCapabilities browser = Request.Browser;

                if (browser.IsMobileDevice)
                {
                    deviceType = "EPRO-Mobile";
                    Session["IsMobileDevice"] = "True";

                    if (hdnCurrentNode.Value != "")
                    {
                        EproForm.FieldValue = Convert.ToInt32(hdnCurrentNode.Value);
                        Session["FieldValue"] = EproForm.FieldValue.ToString();
                    }
                    else
                    {
                        Session["FieldValue"] = "0";
                    }
                }
                else
                {
                    deviceType = "EPRO-PC";
                    Session["IsMobileDevice"] = "False";
                }
                EproForm.LoadXmlDoc = res;
                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                btnNext.Text = resources["RES_BTN_NEXT"];
                btnPrev.Text = resources["RES_BTN_PREV"];
                btnSave.Text = resources["RES_BTN_SAVE"];
                btnSubmit.Text = resources["RES_BTN_SUBMIT"];
                btnCancel.Text = resources["RES_BTN_CANCEL"];
                if (!string.IsNullOrEmpty(Request.QueryString["Save"]))
                {
                    lblMessage.Visible = true;
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = resources["RES_MSG_SAVESUCCESS"];
                }
                else
                {
                    lblMessage.Visible = false;
                }
                if (Session["SecStatus"] != null)
                {
                    if (string.Compare(Session["SecStatus"].ToString(), "I", true) == 0 || string.Compare(Session["SecStatus"].ToString(), "C", true) == 0)
                    {
                        lblSuccess.Visible = true;
                        lblSuccess.Text = "(" + resources["RES_LBL_STATUS"] + " : " + resources["RES_LBL_DATAFORMSTATUS"] + ")";
                        btnSubmit.Enabled = false;
                        btnSave.Enabled = false;
                    }
                    else
                    {
                        lblSuccess.Visible = false;
                        btnSubmit.Enabled = true;
                        btnSave.Enabled = true;
                    }
                }
                //}
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }

        /// <summary>
        /// This method is used to save the section data into database.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["UserName"] != null)
                {
                    loginID = Session["UserName"].ToString();
                }

                string trialName = string.Empty;
                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }
                bool res;
                string result = string.Empty;
                string errorMsg = string.Empty;
                DataTable dtSections = new DataTable();
                EProCommon objCommon = new EProCommon();

                res = objCommon.GetCRFObjectIdForUser(trialName, loginID, ref result, ref errorMsg);

                Int32 visitID = Convert.ToInt32(Session["VisitID"].ToString());

                Int32 sectionID = Convert.ToInt32(Session["FormID"].ToString());
                string version = string.Empty;
                res = objCommon.GetCurrentVersionNumber(trialName, Convert.ToInt32(result), ref version, ref errorMsg);

                ManageXMLDocument manageXMLDocument = new ManageXMLDocument(trialName);
                string resu = manageXMLDocument.GetXML(DataFormName + version);

                string sectionName = string.Empty;
                res = objCommon.GetSectionName(trialName, sectionID, ref sectionName, ref errorMsg);
                DataTable dtTableSRE = new DataTable();

                dtTableSRE.Columns.Add("FIELDID");
                dtTableSRE.Columns.Add("FIELDNAME");
                dtTableSRE.Columns.Add("FIELDVALUE");
                dtTableSRE.Columns.Add("FIELDLABEL");
                dtTableSRE.Columns.Add("CODELISTNAME");

                XmlDocument xmlRatingQuestionsDocument = new XmlDocument();
                int k;
                int y;

                if (string.IsNullOrEmpty(Request.QueryString["NextQues"]))
                {
                    k = 0;
                    y = 0;

                }
                else
                {
                    k = Convert.ToInt32(Request.QueryString["NextQues"]);
                    y = Convert.ToInt32(Request.QueryString["NextQues"]);

                }


                XmlNodeList tempFields = codelist.GetElementsByTagName("field");


                if (tempFields.Count > 0 && Convert.ToInt32(Session["NoOfQuestions"].ToString()) > 0 && Convert.ToInt32(Session["NoOfQuestions"].ToString()) < tempFields.Count)
                {

                    int j = k + Convert.ToInt32(Session["NoOfQuestions"]);

                    StringBuilder xmlString = new StringBuilder("<XML>");
                    for (; k < j; k++)
                    {
                        if (k < tempFields.Count)
                        {
                            xmlString.Append(tempFields[k].OuterXml);
                        }
                    }
                    xmlString.Append("</XML>");
                    xmlRatingQuestionsDocument.LoadXml(xmlString.ToString());

                    int x = 0;
                    string tempCode = string.Empty;
                    int startIndex = y;
                    for (int i = 0; i < Convert.ToInt32(Session["NoOfQuestions"]) && Convert.ToInt32(startIndex + i) < tempFields.Count; i++)
                    {
                        if (tempFields[startIndex + i].SelectSingleNode("codelist") != null && tempFields[startIndex + i].SelectSingleNode("ControlType").InnerText == "Check")
                        {
                            string cdlist = tempFields[startIndex + i].SelectSingleNode("codelist").InnerText;
                            if (cdlist != "None" && tempCode != cdlist)
                            {
                                tempCode = cdlist;
                                ListOfCodeListCollection list = new ListOfCodeListCollection();
                                if (EproForm.CodeListItems != null)
                                {
                                    list.CodeLists = EproForm.CodeListItems.CodeLists.FindAll(p => p.CodeListName == cdlist);
                                    x = x + list.CodeLists[0].CodeListCollection.Count;
                                    startIndex = startIndex + list.CodeLists[0].CodeListCollection.Count - 1;
                                }

                            }
                            else if (cdlist == "None")
                            {
                                x = x + 1;
                            }
                        }
                        else
                        {
                            x = x + 1;
                        }
                    }
                    if (x > Convert.ToInt32(Session["NoOfQuestions"].ToString()))
                    {
                        j = y + x;

                        xmlString = new StringBuilder("<XML>");
                        for (; y < j; y++)
                        {
                            if (y < tempFields.Count)
                            {
                                xmlString.Append(tempFields[y].OuterXml);
                            }
                        }
                        xmlString.Append("</XML>");
                        xmlRatingQuestionsDocument.LoadXml(xmlString.ToString());
                    }
                }
                else if (tempFields.Count > 0)
                {
                    xmlRatingQuestionsDocument.LoadXml(resu);
                }

                XmlNodeList fieldValues = xmlRatingQuestionsDocument.GetElementsByTagName("field");
                bool isImage = false;
                foreach (XmlNode xn in fieldValues)
                {
                    string ControlType = string.Empty;
                    if (xn.SelectSingleNode("ePROControlType") != null)
                    {
                        if (xn.SelectSingleNode("ePROControlType").InnerText != "")
                        {
                            if (xn.SelectSingleNode("ePROControlType").InnerText.ToLower() == "image map")
                            {
                                ControlType = xn.SelectSingleNode("ControlType").InnerText;
                                isImage = true;
                            }
                            else
                            {
                                ControlType = xn.SelectSingleNode("ePROControlType").InnerText;
                            }
                        }
                        else
                        {
                            if (xn.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                            {
                                ControlType = xn.SelectSingleNode("ControlType").InnerText.Substring(6);

                            }
                            else
                            {
                                ControlType = xn.SelectSingleNode("ControlType").InnerText;
                            }
                        }
                    }
                    else
                    {
                        if (xn.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                        {
                            ControlType = xn.SelectSingleNode("ControlType").InnerText.Substring(6);

                        }
                        else
                        {
                            ControlType = xn.SelectSingleNode("ControlType").InnerText;
                        }
                    }

                    string dataType = xn.SelectSingleNode("data_type").InnerText;
                    string strID = xn.SelectSingleNode("field_id").InnerText;
                    string FieldName = xn.SelectSingleNode("field_name").InnerText;
                    string FieldLabel = xn.SelectSingleNode("field_label").InnerText;
                    string CodelistName = string.Empty;
                    if (xn.SelectSingleNode("codelist") != null)
                    {
                        CodelistName = xn.SelectSingleNode("codelist").InnerText;
                    }

                    string fieldValue = string.Empty;
                    bool isCheckBox = false;
                    switch (ControlType)
                    {

                        case "DateTime":
                            string dateFormat = string.Empty;
                            string date = string.Empty;
                            if ((DropDownList)EproForm.FindControl("M" + strID) != null)
                            {
                                try
                                {
                                    DropDownList objMonth = (DropDownList)EproForm.FindControl("M" + strID);
                                    DropDownList objDate = (DropDownList)EproForm.FindControl("D" + strID);
                                    DropDownList objYear = (DropDownList)EproForm.FindControl("Y" + strID);
                                    if (objMonth.SelectedItem.Value != "-1" && objDate.SelectedItem.Value != "-1" && objYear.SelectedItem.Value != "-1")
                                    {
                                        date = objMonth.SelectedItem.Value + "-" + objDate.SelectedItem.Text + "-" + objYear.SelectedItem.Text;
                                        if (!string.IsNullOrEmpty(dateFormat))
                                        {
                                            date = Convert.ToDateTime(date).ToString(dateFormat);
                                        }
                                        else
                                        {
                                            date = Convert.ToDateTime(date).ToString();
                                        }
                                    }
                                }
                                catch
                                {

                                }
                                fieldValue = date;
                            }

                            break;

                        case "NumericScale":
                        case "Numeric Scale":

                            if ((NumericScale)EproForm.FindControl(strID) != null)
                            {
                                NumericScale objSliderNum = (NumericScale)EproForm.FindControl(strID);
                                fieldValue = objSliderNum.CurrentValue.ToString();
                            }

                            break;

                        case "Slider":

                            if ((NumericScale)EproForm.FindControl(strID) != null)
                            {
                                NumericScale objSlider = (NumericScale)EproForm.FindControl(strID);
                                fieldValue = objSlider.CurrentValue.ToString();
                            }
                            break;

                        case "Smile":
                        case "Smileys":
                            if ((SmileyControl)EproForm.FindControl(strID) != null)
                            {
                                SmileyControl objSmile = (SmileyControl)EproForm.FindControl(strID);
                                fieldValue = objSmile.Rating.ToString();
                            }
                            break;

                        case "NumericRating":
                        case "Numeric Rating":
                            if ((NumericRating)EproForm.FindControl(strID) != null)
                            {
                                NumericRating objNumRat = (NumericRating)EproForm.FindControl(strID);
                                fieldValue = objNumRat.Rating.ToString();
                            }
                            break;

                        case "DropDown":
                        case "ComboBox":
                        case "ListBox":
                            if ((DropDownList)EproForm.FindControl(strID) != null)
                            {
                                if (((DropDownList)EproForm.FindControl(strID)).SelectedValue != "-1")
                                {
                                    fieldValue = ((DropDownList)EproForm.FindControl(strID)).SelectedValue;
                                }
                                else
                                {
                                    fieldValue = null;
                                }

                            }
                            break;

                        case "TextBox":
                        case "Edit":
                        case "Multiline":
                            if (dataType == "E" || dataType == "Y" || dataType == "C" || dataType == "D")
                            {
                                string dtFormat = string.Empty;
                                if ((DropDownList)EproForm.FindControl("M" + strID) != null)
                                {
                                    string date1 = string.Empty;
                                    try
                                    {
                                        DropDownList objMonth = (DropDownList)EproForm.FindControl("M" + strID);
                                        DropDownList objDate = (DropDownList)EproForm.FindControl("D" + strID);
                                        DropDownList objYear = (DropDownList)EproForm.FindControl("Y" + strID);
                                        if (objMonth.SelectedItem.Value != "-1" && objDate.SelectedItem.Value != "-1" && objYear.SelectedItem.Value != "-1")
                                        {
                                            if (dataType == "D")
                                            {
                                                date1 = objMonth.SelectedValue + "/" + objDate.SelectedItem.Text + "/" + objYear.SelectedItem.Text;
                                            }
                                            else if (dataType == "C")
                                            {
                                                date1 = objDate.SelectedItem.Text + "/" + objMonth.SelectedValue + "/" + objYear.SelectedItem.Text;
                                            }
                                            else if (dataType == "Y")
                                            {
                                                date1 = objYear.SelectedItem.Text + "/" + objMonth.SelectedValue + "/" + objDate.SelectedItem.Text;
                                            }
                                            else if (dataType == "E")
                                            {
                                                date1 = objDate.SelectedItem.Text + "-" + objMonth.SelectedValue + "-" + objYear.SelectedItem.Text;
                                            }
                                        }
                                    }
                                    catch
                                    {

                                    }

                                    fieldValue = date1;
                                }
                            }
                            else
                            {
                                if ((TextBox)EproForm.FindControl(strID) != null)
                                {
                                    fieldValue = ((TextBox)EproForm.FindControl(strID)).Text;
                                }
                            }
                            break;

                        case "CheckBox":
                        case "Check":

                            if ((CheckBoxList)EproForm.FindControl(strID) != null)
                            {
                                ListItem listitem = ((CheckBoxList)EproForm.FindControl(strID)).Items[0];
                                if (listitem.Selected)
                                {
                                    fieldValue = listitem.Value;
                                }
                                else
                                {
                                    fieldValue = null;
                                }

                            }
                            break;

                        case "RadioButton":
                        case "Radio":

                            if ((RadioButtonList)EproForm.FindControl(strID) != null)
                            {
                                fieldValue = ((RadioButtonList)EproForm.FindControl(strID)).SelectedValue;
                            }
                            break;
                    }
                    dtTableSRE.Rows.Add(strID, FieldName, fieldValue, FieldLabel, CodelistName);
                }
                DataTable dtTableMRE = new DataTable();

                res = objCommon.SaveFormData(trialName, result, visitID.ToString(), sectionID.ToString(), sectionName, dtTableSRE, dtTableMRE, ref errorMsg);
                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                if (res)
                {
                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Visible = true;
                    lblMessage.Text = resources["RES_MSG_SAVESUCCESS"];
                    string lstrRedirectPath = this.Request.Url.AbsolutePath.ToString() + "?Save=true";
                    if (isImage)
                    {
                        Response.Redirect(lstrRedirectPath);
                    }

                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                    if (errorMsg != "")
                    {
                        lblMessage.Text = errorMsg;
                    }
                    else
                    {
                        lblMessage.Text = resources["RES_ERRMSG_SAVEFAILURE"];
                    }
                }
            }
            catch (Exception ExbtnSave)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExbtnSave.Message);
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Visible = true;
                lblMessage.Text = ExbtnSave.Message;
            }
        }

        /// <summary>
        /// This method is used to submit the section data into database.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSubmit_Click(object sender, EventArgs e)
        {

            try
            {

                if (Session["UserName"] != null)
                {
                    loginID = Session["UserName"].ToString();
                }
                string trialName = string.Empty;
                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }
                bool res;
                string result = string.Empty;
                string errorMsg = string.Empty;
                DataTable dtSections = new DataTable();
                EProCommon objCommon = new EProCommon();

                string secStatus = string.Empty;
                res = objCommon.GetCRFObjectIdForUser(trialName, loginID, ref result, ref errorMsg);

                if (ViewState["SecStatus"] == null)
                {
                    secStatus = "";
                }
                else
                {
                    secStatus = ViewState["SecStatus"].ToString();
                }
                if (string.Compare(secStatus, "N", true) == 0)
                {
                    string errMsg = string.Empty;
                    EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                    Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                    Page.RegisterStartupScript("NotAccepted", "<script language=JavaScript> alert('" + resources["RES_VALMSG_FORMFLOWNOTREACHEDMSG"] + "'); </script>");
                    return;
                }
                else
                {
                    Int32 visitID = Convert.ToInt32(Session["VisitID"].ToString());

                    Int32 sectionID = Convert.ToInt32(Session["FormID"].ToString());
                    string visitName = string.Empty;
                    res = objCommon.GetVisitName(trialName, visitID, ref visitName, ref errorMsg);

                    string sectionName = string.Empty;
                    res = objCommon.GetSectionName(trialName, sectionID, ref sectionName, ref errorMsg);


                    Int32 siteID;
                    string siteName = string.Empty;
                    DataTable dtSites = new DataTable();
                    res = objCommon.GetSiteIDForUser(trialName, loginID, ref dtSites, ref errorMsg);

                    siteID = Convert.ToInt32(dtSites.Rows[0]["SITEID"].ToString());
                    siteName = dtSites.Rows[0]["SITEIDENTIFIER"].ToString();

                    string sectionInfo = string.Empty;
                    string strIsFormFlowApplicable = string.Empty;
                    res = objCommon.GetNextVisitSectionInFormFlow(trialName, Convert.ToInt32(result), sectionID, visitID, ref sectionInfo, ref strIsFormFlowApplicable, ref errorMsg);
                    if (strIsFormFlowApplicable == "0")
                    {
                        strIsFormFlowApplicable = "NO";
                    }
                    else if (strIsFormFlowApplicable == "1")
                    {
                        strIsFormFlowApplicable = "YES";
                    }

                    XmlNodeList fieldValues = codelist.GetElementsByTagName("field");

                    DataTable dtTableSRE = new DataTable();

                    dtTableSRE.Columns.Add("FIELDID");
                    dtTableSRE.Columns.Add("FIELDNAME");
                    dtTableSRE.Columns.Add("FIELDVALUE");
                    dtTableSRE.Columns.Add("FIELDLABEL");
                    dtTableSRE.Columns.Add("CODELISTNAME");

                    DataTable dtAudit = new DataTable();

                    dtAudit.Columns.Add("secionid");
                    dtAudit.Columns.Add("fieldid");
                    dtAudit.Columns.Add("fieldname");
                    dtAudit.Columns.Add("fieldvalue");
                    DataTable dtSectionData = new DataTable();
                    DataTable dtMRE = new DataTable();

                    res = objCommon.GetSubmittedSectionData(trialName, result, visitID.ToString(), sectionID.ToString(), ref dtSectionData, ref dtMRE, ref errorMsg);
                    bool isImage = false;
                    foreach (XmlNode xn in fieldValues)
                    {
                        string ControlType = string.Empty;

                        if (xn.SelectSingleNode("ePROControlType") != null)
                        {
                            if (xn.SelectSingleNode("ePROControlType").InnerText != "")
                            {
                                if (xn.SelectSingleNode("ePROControlType").InnerText.ToLower() == "image map")
                                {
                                    ControlType = xn.SelectSingleNode("ControlType").InnerText;
                                    isImage = true;
                                }
                                else
                                {
                                    ControlType = xn.SelectSingleNode("ePROControlType").InnerText;
                                }
                            }
                            else
                            {
                                if (xn.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                                {
                                    ControlType = xn.SelectSingleNode("ControlType").InnerText.Substring(6);
                                    isImage = true;
                                }
                                else
                                {
                                    ControlType = xn.SelectSingleNode("ControlType").InnerText;
                                }
                            }
                        }
                        else
                        {
                            if (xn.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                            {
                                ControlType = xn.SelectSingleNode("ControlType").InnerText.Substring(6);
                                isImage = true;
                            }
                            else
                            {
                                ControlType = xn.SelectSingleNode("ControlType").InnerText;
                            }
                        }
                        string str1 = "#/#";
                        string str2 = "#/@";
                        string strID = xn.SelectSingleNode("field_id").InnerText;
                        string FieldName = xn.SelectSingleNode("field_name").InnerText;
                        string FieldLabel = xn.SelectSingleNode("field_label").InnerText;
                        string fieldValue = string.Empty;
                        string CodelistName = string.Empty;
                        if (xn.SelectSingleNode("codelist") != null)
                        {
                            CodelistName = xn.SelectSingleNode("codelist").InnerText;
                        }

                        bool isCheckBox = false;
                        string dataType = xn.SelectSingleNode("data_type").InnerText;

                        switch (ControlType)
                        {

                            case "DateTime":

                                string dateFormat = string.Empty;
                                if (xn.SelectSingleNode("dateformat") != null)
                                {
                                    dateFormat = xn.SelectSingleNode("dateformat").InnerText;
                                }

                                if ((DropDownList)EproForm.FindControl("M" + strID) != null)
                                {
                                    DropDownList objMonth = (DropDownList)EproForm.FindControl("M" + strID);
                                    DropDownList objDate = (DropDownList)EproForm.FindControl("D" + strID);
                                    DropDownList objYear = (DropDownList)EproForm.FindControl("Y" + strID);
                                    string date = string.Empty;
                                    if (objMonth.SelectedItem.Value != "-1" && objDate.SelectedItem.Value != "-1" && objYear.SelectedItem.Value != "-1")
                                    {
                                        date = objMonth.SelectedItem.Text + "-" + objDate.SelectedItem.Text + "-" + objYear.SelectedItem.Text;
                                        if (!string.IsNullOrEmpty(dateFormat))
                                        {
                                            date = Convert.ToDateTime(date).ToString(dateFormat);
                                        }
                                        else
                                        {
                                            date = Convert.ToDateTime(date).ToString();
                                        }

                                    }
                                    fieldValue = date;
                                }
                                else
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {
                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }

                                break;

                            case "NumericScale":
                            case "Numeric Scale":

                                NumericScale objSliderNum = (NumericScale)EproForm.FindControl(strID);

                                if ((NumericScale)EproForm.FindControl(strID) == null)
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {

                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }
                                else
                                {
                                    fieldValue = objSliderNum.CurrentValue.ToString();
                                }

                                break;

                            case "Slider":

                                NumericScale objSlider = (NumericScale)EproForm.FindControl(strID);

                                if ((NumericScale)EproForm.FindControl(strID) == null)
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {

                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }
                                else
                                {
                                    fieldValue = objSlider.CurrentValue.ToString();
                                }

                                break;

                            case "Smile":
                            case "Smileys":
                                SmileyControl objSmile = (SmileyControl)EproForm.FindControl(strID);

                                if ((SmileyControl)EproForm.FindControl(strID) == null)
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {

                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }
                                else
                                {
                                    fieldValue = objSmile.Rating.ToString();
                                }

                                break;

                            case "NumericRating":
                            case "Numeric Rating":
                                NumericRating objNumRat = (NumericRating)EproForm.FindControl(strID);
                                if ((NumericRating)EproForm.FindControl(strID) == null)
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {

                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }
                                else
                                {
                                    fieldValue = objNumRat.Rating.ToString();
                                }

                                break;

                            case "DropDown":
                            case "ComboBox":
                            case "ListBox":
                                if ((DropDownList)EproForm.FindControl(strID) == null)
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {

                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }
                                else
                                {
                                    if (((DropDownList)EproForm.FindControl(strID)).SelectedValue != "-1")
                                    {
                                        fieldValue = ((DropDownList)EproForm.FindControl(strID)).SelectedValue;
                                    }
                                }

                                break;

                            case "TextBox":
                            case "Edit":
                            case "Multiline":
                                if (dataType == "E" || dataType == "Y" || dataType == "C" || dataType == "D")
                                {
                                    string dtFormat = string.Empty;
                                    if ((DropDownList)EproForm.FindControl("M" + strID) != null)
                                    {
                                        DropDownList objMonth = (DropDownList)EproForm.FindControl("M" + strID);
                                        DropDownList objDate = (DropDownList)EproForm.FindControl("D" + strID);
                                        DropDownList objYear = (DropDownList)EproForm.FindControl("Y" + strID);
                                        string date = string.Empty;
                                        try
                                        {
                                            if (objMonth.SelectedItem.Value != "-1" && objDate.SelectedItem.Value != "-1" && objYear.SelectedItem.Value != "-1")
                                            {
                                                if (dataType == "D")
                                                {
                                                    date = objMonth.SelectedValue + "/" + objDate.SelectedItem.Text + "/" + objYear.SelectedItem.Text;
                                                }
                                                else if (dataType == "C")
                                                {
                                                    date = objDate.SelectedItem.Text + "/" + objMonth.SelectedValue + "/" + objYear.SelectedItem.Text;
                                                }
                                                else if (dataType == "Y")
                                                {
                                                    date = objYear.SelectedItem.Text + "/" + objMonth.SelectedValue + "/" + objDate.SelectedItem.Text;
                                                }
                                                else if (dataType == "E")
                                                {
                                                    date = objDate.SelectedItem.Text + "-" + objMonth.SelectedValue + "-" + objYear.SelectedItem.Text;
                                                }
                                            }
                                        }
                                        catch
                                        {

                                        }
                                        fieldValue = date;
                                    }
                                    else
                                    {
                                        if (dtSectionData.Rows.Count > 0)
                                        {
                                            fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                        }
                                    }
                                }
                                else
                                {
                                    if ((TextBox)EproForm.FindControl(strID) == null)
                                    {
                                        if (dtSectionData.Rows.Count > 0)
                                        {

                                            fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                        }
                                    }
                                    else
                                    {
                                        fieldValue = ((TextBox)EproForm.FindControl(strID)).Text;
                                    }
                                }
                                break;

                            case "CheckBox":
                            case "Check":

                                if ((CheckBoxList)EproForm.FindControl(strID) == null)
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {
                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }
                                else
                                {
                                    ListItem listitem = ((CheckBoxList)EproForm.FindControl(strID)).Items[0];
                                    if (listitem.Selected)
                                    {
                                        fieldValue = listitem.Value;
                                    }
                                    else
                                    {
                                        fieldValue = null;
                                    }
                                }
                                break;


                            case "RadioButton":
                            case "Radio":
                                if ((RadioButtonList)EproForm.FindControl(strID) == null)
                                {
                                    if (dtSectionData.Rows.Count > 0)
                                    {
                                        fieldValue = dtSectionData.Rows[0][xn.SelectSingleNode("columnname").InnerText].ToString();
                                    }
                                }
                                else
                                {
                                    fieldValue = ((RadioButtonList)EproForm.FindControl(strID)).SelectedValue;
                                }
                                break;

                        }
                        dtAudit.Rows.Add(formID, strID, FieldName, fieldValue);
                        dtTableSRE.Rows.Add(strID, FieldName, fieldValue, FieldLabel, CodelistName);
                    }
                    res = objCommon.SubmitCRFData(loginID, deviceType, trialName, result, visitID.ToString(), formID, sectionName, dtTableSRE, ref errorMsg);

                    if (res)
                    {
                        PatientPreseter patientPreseter = new PatientPreseter();
                        Patient patient = patientPreseter.RetrieveProfile(Session["TrialName"].ToString(), Session["PatientID"].ToString());
                        string mailSub = "You have submitted the Section '" + sectionName + "' on " + DateTime.Now.ToString("dd-MMM-yyyy");
                        string mailBody = "Hi " + loginID + ", <br> You have submitted the Section '" + sectionName + "' for the visit '" + visitName + "' on " + DateTime.Now.ToString("dd-MMM-yyyy") + " <br><br> Thanks, <br> Epro team.";
                        res = objCommon.SendMailMessage(patient.MailID, mailSub, mailBody, ref errorMsg);
                        Response.Redirect("DataFormManager.aspx");
                    }
                    else
                    {
                        Response.Write(errorMsg);
                    }
                }

            }
            catch (Exception ExbtnSubmit)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExbtnSubmit.Message);
                lblMessage.Visible = true;
                lblMessage.Text = ExbtnSubmit.Message;
            }
        }

        /// <summary>
        /// This method is used to cancel the edit section data.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("dataFormmanager.aspx");
        }

        /// <summary>
        /// This method is used to navigate the previous set of qustions of section.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnPrev_Click(object sender, EventArgs e)
        {
            int i;

            if (string.IsNullOrEmpty(Request.QueryString["NextQues"]))
            {
                i = 0;
            }
            else
            {
                i = Convert.ToInt16(Request.QueryString["NextQues"]);
            }

            if (i <= 1)
            {
                btnPrev.Visible = false;
                btnNext.Visible = true;
                btnSave.Visible = false;
                btnSubmit.Visible = false;
            }
            else
            {
                btnPrev.Visible = true;
                btnNext.Visible = true;
                btnSave.Visible = false;
                btnSubmit.Visible = false;
            }
        }

        /// <summary>
        /// This method is used to navigate the next set of qustions of section.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnNext_Click(object sender, EventArgs e)
        {
            try
            {
                if (Session["SecStatus"] != null)
                {
                    if (string.Compare(Session["SecStatus"].ToString(), "I", true) != 0 && string.Compare(Session["SecStatus"].ToString(), "C", true) != 0)
                    {
                        bool res;
                        string result = string.Empty;
                        string errorMsg = string.Empty;
                        string trialName = string.Empty;
                        if (Session["TrialName"] != null)
                        {
                            trialName = Session["TrialName"].ToString();
                        }
                        DataTable dtSections = new DataTable();
                        EProCommon objCommon = new EProCommon();

                        res = objCommon.GetCRFObjectIdForUser(trialName, loginID, ref result, ref errorMsg);

                        Int32 visitID = Convert.ToInt32(Session["VisitID"].ToString());

                        Int32 sectionID = Convert.ToInt32(Session["FormID"].ToString());
                        string version = string.Empty;
                        res = objCommon.GetCurrentVersionNumber(trialName, Convert.ToInt32(result), ref version, ref errorMsg);

                        ManageXMLDocument manageXMLDocument = new ManageXMLDocument(trialName);
                        string resu = manageXMLDocument.GetXML(DataFormName + version);

                        string sectionName = string.Empty;
                        res = objCommon.GetSectionName(trialName, sectionID, ref sectionName, ref errorMsg);
                        DataTable dtTableSRE = new DataTable();

                        dtTableSRE.Columns.Add("FIELDID");
                        dtTableSRE.Columns.Add("FIELDNAME");
                        dtTableSRE.Columns.Add("FIELDVALUE");
                        dtTableSRE.Columns.Add("FIELDLABEL");
                        dtTableSRE.Columns.Add("CODELISTNAME");

                        XmlDocument xmlRatingQuestionsDocument = new XmlDocument();
                        int k;
                        int y;
                        k = Convert.ToInt32(Request.QueryString["NextQues"]) - Convert.ToInt32(Session["NoOfQuestions"]);
                        y = Convert.ToInt32(Request.QueryString["NextQues"]) - Convert.ToInt32(Session["NoOfQuestions"]);
                        XmlNodeList tempFields = codelist.GetElementsByTagName("field");


                        if (tempFields.Count > 0 && Convert.ToInt32(Session["NoOfQuestions"].ToString()) > 0 && Convert.ToInt32(Session["NoOfQuestions"].ToString()) < tempFields.Count)
                        {
                            int j = k + Convert.ToInt32(Session["NoOfQuestions"]);

                            StringBuilder xmlString = new StringBuilder("<XML>");
                            for (; k < j; k++)
                            {
                                if (k < tempFields.Count)
                                {
                                    xmlString.Append(tempFields[k].OuterXml);
                                }
                            }
                            xmlString.Append("</XML>");
                            xmlRatingQuestionsDocument.LoadXml(xmlString.ToString());
                            int x = 0;
                            string tempCode = string.Empty;
                            int startIndex = y;
                            for (int i = 0; i < Convert.ToInt32(Session["NoOfQuestions"]) && Convert.ToInt32(startIndex + i) < tempFields.Count; i++)
                            {
                                if (tempFields[startIndex + i].SelectSingleNode("codelist") != null && tempFields[startIndex + i].SelectSingleNode("ControlType").InnerText == "Check")
                                {
                                    string cdlist = tempFields[startIndex + i].SelectSingleNode("codelist").InnerText;
                                    if (cdlist != "None" && tempCode != cdlist)
                                    {
                                        tempCode = cdlist;
                                        ListOfCodeListCollection list = new ListOfCodeListCollection();
                                        if (EproForm.CodeListItems != null)
                                        {
                                            list.CodeLists = EproForm.CodeListItems.CodeLists.FindAll(p => p.CodeListName == cdlist);
                                            x = x + list.CodeLists[0].CodeListCollection.Count;
                                            startIndex = startIndex + list.CodeLists[0].CodeListCollection.Count - 1;
                                        }

                                    }
                                    else if (cdlist == "None")
                                    {
                                        x = x + 1;
                                    }
                                }
                                else
                                {
                                    x = x + 1;
                                }
                            }
                            if (x > Convert.ToInt32(Session["NoOfQuestions"].ToString()))
                            {
                                j = y + x;

                                xmlString = new StringBuilder("<XML>");
                                for (; y < j; y++)
                                {
                                    if (y < tempFields.Count)
                                    {
                                        xmlString.Append(tempFields[y].OuterXml);
                                    }
                                }
                                xmlString.Append("</XML>");
                                xmlRatingQuestionsDocument.LoadXml(xmlString.ToString());
                            }

                        }
                        else if (tempFields.Count > 0)
                        {
                            xmlRatingQuestionsDocument.LoadXml(resu);
                        }

                        XmlNodeList fieldValues = xmlRatingQuestionsDocument.GetElementsByTagName("field");

                        System.Collections.Specialized.NameValueCollection objForm = Request.Form;


                        foreach (XmlNode xn in fieldValues)
                        {
                            string ControlType = string.Empty;

                            if (xn.SelectSingleNode("ePROControlType") != null)
                            {
                                if (xn.SelectSingleNode("ePROControlType").InnerText != "")
                                {
                                    if (xn.SelectSingleNode("ePROControlType").InnerText.ToLower() == "image map")
                                    {
                                        ControlType = xn.SelectSingleNode("ControlType").InnerText;
                                    }
                                    else
                                    {
                                        ControlType = xn.SelectSingleNode("ePROControlType").InnerText;
                                    }
                                }
                                else
                                {
                                    if (xn.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                                    {
                                        ControlType = xn.SelectSingleNode("ControlType").InnerText.Substring(6);

                                    }
                                    else
                                    {
                                        ControlType = xn.SelectSingleNode("ControlType").InnerText;
                                    }
                                }
                            }
                            else
                            {
                                if (xn.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                                {
                                    ControlType = xn.SelectSingleNode("ControlType").InnerText.Substring(6);

                                }
                                else
                                {
                                    ControlType = xn.SelectSingleNode("ControlType").InnerText;
                                }
                            }

                            string strID = xn.SelectSingleNode("field_id").InnerText;
                            string FieldName = xn.SelectSingleNode("field_name").InnerText;
                            string FieldLabel = xn.SelectSingleNode("field_label").InnerText;
                            string CodelistName = string.Empty;
                            if (xn.SelectSingleNode("codelist") != null)
                            {
                                CodelistName = xn.SelectSingleNode("codelist").InnerText;
                            }
                            string dataType = xn.SelectSingleNode("data_type").InnerText;
                            string fieldValue = string.Empty;
                            string day = string.Empty;
                            string mon = string.Empty;
                            string yr = string.Empty;

                            for (int keyCnt = 0; keyCnt < objForm.Keys.Count; keyCnt++)
                            {
                                string strKeyName = objForm.Keys[keyCnt].ToString();

                                string ControlName = "ctl00$MainContent$EproForm$" + strID + "$txtSliderPos";

                                if (strKeyName != ControlName)
                                {
                                    if ((ControlType == "Edit" || ControlType == "TextBox") && (dataType == "E" || dataType == "Y" || dataType == "C" || dataType == "D"))
                                    {
                                        if (strKeyName.IndexOf("D" + strID) != -1)
                                        {
                                            day = Request.Form[strKeyName];
                                        }
                                        else if (strKeyName.IndexOf("M" + strID) != -1)
                                        {
                                            mon = Request.Form[strKeyName];
                                        }
                                        else if (strKeyName.IndexOf("Y" + strID) != -1)
                                        {
                                            yr = Request.Form[strKeyName];
                                        }
                                    }
                                    else
                                    {
                                        if (strKeyName.IndexOf(strID) != -1)
                                        {
                                            fieldValue = Request.Form[strKeyName];
                                        }
                                    }
                                }
                            }

                            if ((ControlType == "Edit" || ControlType == "TextBox") && (dataType == "E" || dataType == "Y" || dataType == "C" || dataType == "D"))
                            {
                                if (day != "-1" && mon != "-1" && yr != "-1" && day != "" && mon != "" && yr != "")
                                {
                                    if (dataType == "D")
                                    {
                                        fieldValue = mon + "/" + day + "/" + yr;
                                    }
                                    else if (dataType == "C")
                                    {
                                        fieldValue = day + "/" + mon + "/" + yr;
                                    }
                                    else if (dataType == "Y")
                                    {
                                        fieldValue = yr + "/" + mon + "/" + day;
                                    }
                                    if (dataType == "E")
                                    {
                                        fieldValue = day + "-" + mon + "-" + yr;
                                    }
                                }
                                else
                                {
                                    fieldValue = "";
                                }
                            }
                            dtTableSRE.Rows.Add(strID, FieldName, fieldValue, FieldLabel, CodelistName);
                        }

                        if (EproForm.DerivedFields != "")
                        {
                            GetDerivedFiledValue(EproForm.DerivedFields, tempFields, ref dtTableSRE);
                        }


                        DataTable dtTableMRE = new DataTable();

                        objCommon.SaveFormData(trialName, result, visitID.ToString(), sectionID.ToString(), sectionName, dtTableSRE, dtTableMRE, ref errorMsg);
                    }
                }
            }
            catch (Exception ExbtnNext)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExbtnNext.Message);
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = ExbtnNext.Message;
            }
        }

        private void GetDerivedFiledValue(string derivedFileds, XmlNodeList fieldList, ref DataTable dtTable)
        {
            try
            {

                string[] derivedFiled = derivedFileds.Split('!');
                for (int i = 0; i < derivedFiled.Length; i++)
                {
                    if (!string.IsNullOrEmpty(derivedFiled[i]))
                    {
                        string[] derivedFiledValue = derivedFiled[i].Split(':');
                        foreach (XmlNode filed in fieldList)
                        {
                            if (filed.SelectSingleNode("field_id").InnerText == derivedFiledValue[0])
                            {
                                string filedName = filed.SelectSingleNode("field_name").InnerText;
                                string filedLabel = filed.SelectSingleNode("field_label").InnerText;
                                dtTable.Rows.Add(derivedFiledValue[0], filedName, derivedFiledValue[1], filedLabel, "");
                                break;
                            }
                        }
                    }
                }
            }
            catch
            {
                throw;
            }
        }

    }
}