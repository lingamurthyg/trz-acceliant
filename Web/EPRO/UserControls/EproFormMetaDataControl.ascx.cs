//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : EproFormMetaDataControl.ascx.cs
//   CLASS NAME(S)	    : EproFormMetaDataControl
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Sep-2010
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
using System.Web;
using System.Text;
using System.Web.UI.WebControls;
using System.Xml;
using System.Data;
using System.ComponentModel;
using EProCommonLib;
using System.Globalization;
using System.IO;

/// <summary>
/// This class is used to construct dynamic controls in the data form.
/// </summary>
namespace Acceliant.EPRO.UserControls
{
    public partial class EproFormMetaDataControl : System.Web.UI.UserControl
    {
        #region Variables
        private string ratingQustionPath = null;
        private string questionRootTagName = null;
        private string questionTagName = null;
        private string questionValueTagName = null;
        private string validationGroup = null;
        static DataTable dtComboBoxSourceMult = null;
        private string answerId = null;
        private string loadXmlDoc = null;
        private int numberOfQuestionPerRow = 1;
        private string controlsBackColor = null;
        private string deviceIdentification = null;
        private string isrequired = null;
        Table tblMain = new Table();
        Table tblHidden = new Table();
        PlaceHolder placeHolder = new PlaceHolder();
        DataTable dtSectionData = new DataTable();
        Int32 visitID = 0;
        Int32 sectionID = 0;
        string loginID = string.Empty;
        string trialName = string.Empty;
        string crfObjectID = string.Empty;
        HiddenField hdnChkImgIds = new HiddenField();
        HiddenField hdnRdbImgIds = new HiddenField();
        HiddenField hdnDrpdnlImgIds = new HiddenField();
        XmlDocument xmlRatingQuestionsDocument;
        string strJsmethodsforUIRules = string.Empty;
        string strJsmethodsforDerivedFields = string.Empty;
        #endregion

        #region Page Load

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                bool res;
                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);

                invalidintegerrange = resources["RES_VALMSG_INVALIDINTEGERRANGE"];
                enterinteger = resources["RES_VALMSG_ENTERINTEGER"];
                dontentersystemkeyword = resources["RES_VALMSG_DONTENTERSYSTEMKEYWORD"];
                dotwithchar = resources["RES_VALMSG_DOTWITHCHAR"];
                underscorewithchar = resources["RES_VALMSG_UNDERSCOREWITHCHAR"];
                specialcharsnotallowed = resources["RES_VALMSG_SPECIALCHARSNOTALLOWED"];
                invalidfloat = resources["RES_VALMSG_INVALIDFLOAT"];
                deciamlformat = resources["RES_VALMSG_DECIAMLFORMAT"];
                timeformat = resources["RES_VALMSG_TIMEFORMAT"];
                invalidtime = resources["RES_VALMSG_INVALIDTIME"];
                invaliddate = resources["RES_VALMSG_INVALIDDATE"];
                isrequired = resources["RES_VALMSG_ISREQUIRED"];
                lblMessage.Visible = false;
                lblMobileError.Attributes.Add("display", "none");
                res = GetSubmittedData();
            }
            catch (Exception ex)
            {
                lblMessage.Visible = true;
                lblMessage.Text = ex.Message;
            }

        }


        #endregion

        #region OnPreRender
        protected override void OnPreRender(EventArgs e)
        {
            if (!string.IsNullOrEmpty(DisableFields) || !string.IsNullOrEmpty(DerivedFields))
            {
                DisableFields = "";
                DerivedFields = "";
                Server.Transfer(this.Request.Url.AbsolutePath.ToString());
            }

        }
        #endregion

        #region Properties
        public string invalidintegerrange
        {
            get;
            set;
        }
        public string enterinteger
        {
            get;
            set;
        }
        public string dontentersystemkeyword
        {
            get;
            set;
        }
        public string dotwithchar
        {
            get;
            set;
        }
        public string underscorewithchar
        {
            get;
            set;
        }
        public string specialcharsnotallowed
        {
            get;
            set;
        }
        public string invalidfloat
        {
            get;
            set;
        }
        public string deciamlformat
        {
            get;
            set;
        }
        public string timeformat
        {
            get;
            set;
        }
        public string invalidtime
        {
            get;
            set;
        }
        public string invaliddate
        {
            get;
            set;
        }

        #endregion

        #region Get Submitted section Data

        private bool GetSubmittedData()
        {
            bool res;
            if (Session["UserName"] != null)
            {
                loginID = Session["UserName"].ToString();
            }

            if (Session["TrialName"] != null)
            {
                trialName = Session["TrialName"].ToString();
            }
            string errorMsg = string.Empty;
            EProCommon objCommon = new EProCommon();
            res = objCommon.GetCRFObjectIdForUser(trialName, loginID, ref crfObjectID, ref errorMsg);

            visitID = Convert.ToInt32(Session["VisitID"].ToString());
            sectionID = Convert.ToInt32(Session["FormID"].ToString());

            DataTable dtMRE = new DataTable();

            res = objCommon.GetSubmittedSectionData(trialName, crfObjectID, visitID.ToString(), sectionID.ToString(), ref dtSectionData, ref dtMRE, ref errorMsg);
            return res;
        }

        #endregion

        #region Properties
        private int fieldValue;
        public int FieldValue
        {
            get
            {
                return fieldValue;
            }

            set
            {
                fieldValue = value;
            }
        }

        private string formName;
        public string FormName
        {
            get
            {
                return formName;
            }

            set
            {
                formName = value;
            }
        }

        /// <summary>
        /// This Property is used for Slider Value
        /// </summary>
        private int currentSliderValue;
        public int CurrentSliderValue
        {
            get
            {
                return currentSliderValue;
            }

            set
            {
                currentSliderValue = value;
            }
        }

        /// <summary>
        /// This Property is used for Rating Qustion Path
        /// </summary>
        public string RatingQustionPath
        {
            get
            {
                string ratingQustionPath = (string)Session["RatingQustionPath"];
                return (ratingQustionPath == null) ? String.Empty : ratingQustionPath;
            }
            set
            {
                Session["RatingQustionPath"] = value;
            }
        }

        /// <summary>
        /// This property is used for getting the number of questions per row
        /// </summary>
        public int NumberOfQuestionPerRow
        {
            get
            {
                int numberOfQuestionPerRow = (int)Session["NumberOfQuestionPerRow"];
                return (numberOfQuestionPerRow == null) ? 1 : numberOfQuestionPerRow;
            }
            set
            {
                Session["NumberOfQuestionPerRow"] = value;
            }
        }

        /// <summary>
        /// This property is used for getting the number of questions per row
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue("Question"),
         Localizable(true)]
        public virtual string QuestionRootTagName
        {
            get
            {
                string questionRootTagName = (string)Session["QuestionRootTagName"];
                return (questionRootTagName == null) ? String.Empty : questionRootTagName;
            }
            set
            {
                Session["QuestionRootTagName"] = value;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue("QuestionTagName"),
         Localizable(true)]
        public virtual string QuestionTagName
        {
            get
            {
                string questionTagName = (string)Session["QuestionTagName"];
                return (questionTagName == null) ? String.Empty : questionTagName;
            }
            set
            {
                Session["QuestionTagName"] = value;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue("Value"),
         Localizable(true)]
        public virtual string QuestionValueTagName
        {
            get
            {
                string questionValueTagName = (string)Session["QuestionValueTagName"];
                return (questionValueTagName == null) ? String.Empty : questionValueTagName;
            }
            set
            {
                Session["QuestionValueTagName"] = value;
            }

        }

        /// <summary>
        /// 
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue("AnswerId"),
         Localizable(true)]
        public virtual string AnswerId
        {
            get
            {
                string answerId = (string)Session["AnswerId"];
                return (answerId == null) ? String.Empty : answerId;
            }
            set
            {
                Session["AnswerId"] = value;
            }

        }

        /// <summary>
        /// This property is used to provide the validation groupd the controls
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue("ValidationGroup"),
         Localizable(true)]
        public virtual string ValidationGroup
        {
            get
            {
                string validationGroup = (string)Session["ValidationGroup"];
                return (validationGroup == null) ? String.Empty : validationGroup;
            }
            set
            {
                Session["ValidationGroup"] = value;
            }
        }

        /// <summary>
        /// This property is used to provide the validation groupd the controls
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue("#ffffcc"),
         Localizable(true)]
        public virtual string ControlsBackColor
        {
            get
            {
                string controlsBackColor = (string)Session["ControlsBackColor"];
                return (controlsBackColor == null) ? String.Empty : controlsBackColor;
            }
            set
            {
                Session["ControlsBackColor"] = value;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public ListOfCodeListCollection CodeListItems
        {
            get
            {
                return (ListOfCodeListCollection)Session["CodeListItems"];
            }
            set
            {
                Session["CodeListItems"] = value;
            }
        }



        /// <summary>
        /// This Property is used to Save ge the View State for the xmlDocument
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue(""),
         Localizable(true)]
        public virtual string LoadXmlDoc
        {
            get
            {
                string loadXmlDoc = (string)Session["LoadXmlDoc"];
                return (loadXmlDoc == null) ? String.Empty : loadXmlDoc;
            }
            set
            {
                Session["LoadXmlDoc"] = value;
            }
        }


        /// <summary>
        /// This Property is used to Save ge the View State for the xmlDocument
        /// </summary>
        [Browsable(true),
         Bindable(true),
         Category("Appearance"),
         DefaultValue(""),
         Localizable(true)]
        public virtual string DateValue
        {
            get
            {
                string dateValue = (string)Session["DateValue"];
                return (dateValue == null) ? String.Empty : dateValue;
            }
            set
            {
                Session["DateValue"] = value;
            }
        }

        //private string _MandatoryFields;
        //public string MandatoryFields
        //{
        //    get
        //    {
        //        return _MandatoryFields;
        //    }
        //    set
        //    {
        //        _MandatoryFields = value;
        //    }
        //}

        public string DerivedFields
        {
            get
            {
                return hdnDerivedFileds.Value;
            }

            set
            {
                hdnDerivedFileds.Value = value;
            }
        }

        public string DisableFields
        {
            get
            {
                return hdnDisableFields.Value;
            }

            set
            {
                hdnDisableFields.Value = value;
            }
        }

        #endregion

        #region Create ChildControls - Main method

        /// <summary>
        /// Child Controls are created here
        /// </summary>
        protected override void CreateChildControls()
        {

            try
            {
                xmlRatingQuestionsDocument = new XmlDocument();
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
                if (Request.QueryString["Action"] != null)
                {
                    Session["Action"] = Request.QueryString["Action"].ToString();
                }
                else
                {
                    Session["Action"] = null;
                }
                Session["MandatoryFields"] = "";
                XmlDocument tempDoc = new XmlDocument();

                tempDoc.LoadXml(this.LoadXmlDoc);

                XmlNodeList tempFields = tempDoc.GetElementsByTagName("field");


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
                                if (CodeListItems != null)
                                {
                                    list.CodeLists = CodeListItems.CodeLists.FindAll(p => p.CodeListName == cdlist);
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
                        Session["TempNoOfQuestions"] = x;
                    }
                    else
                    {
                        Session["TempNoOfQuestions"] = null;
                    }

                }
                else if (tempFields.Count > 0)
                {
                    xmlRatingQuestionsDocument.LoadXml(this.LoadXmlDoc);
                    Session["TempNoOfQuestions"] = null;
                }


                if (xmlRatingQuestionsDocument != null)
                {
                    TextBox hdnSelectedQuestions = new TextBox();

                    System.Web.UI.HtmlControls.HtmlGenericControl dynDiv = new System.Web.UI.HtmlControls.HtmlGenericControl("DIV");
                    dynDiv.ID = "pd";
                    dynDiv.Attributes.Add("runat", "server");

                    tblHidden.Attributes.Add("runat", "server");
                    tblHidden.EnableViewState = true;
                    tblHidden.ID = "tblHidden";
                    tblHidden.CellPadding = 10;
                    tblHidden.CellSpacing = 4;
                    tblHidden.Attributes.Add("width", "100%");
                    TableRow tblRowHidden = new TableRow();

                    tblRowHidden.Attributes.Add("runat", "server");
                    tblRowHidden.EnableViewState = true;
                    tblRowHidden.ID = "tblHiddenRow";

                    TableCell tblCellHiden = new TableCell();
                    tblCellHiden.Controls.Add(dynDiv);
                    tblRowHidden.Controls.Add(tblCellHiden);
                    tblHidden.Controls.Add(tblRowHidden);


                    XmlNodeList _Questions = xmlRatingQuestionsDocument.GetElementsByTagName("field");

                    tblMain.Attributes.Add("class", "Bkcolor");
                    tblMain.Attributes.Add("runat", "server");
                    tblMain.EnableViewState = true;
                    tblMain.ID = "tblMain";
                    if (Session["IsMobileDevice"] == "True")
                    {
                        tblMain.CellPadding = 2;
                    }
                    else
                    {
                        tblMain.CellPadding = 5;
                    }
                    tblMain.CellSpacing = 0;
                    tblMain.Attributes.Add("width", "100%");

                    //TableRow tblRow = null;
                    TableRow htmlTableRowTextArea = null;
                    //bool NewRowRequired = false;
                    //int i = 0;
                    int IDNumber = 0;
                    int count = 1;
                    string chkCodeList = string.Empty;
                    string MandatoryFields = string.Empty;
                    foreach (XmlNode questionNode in _Questions)
                    {
                        if (questionNode.Attributes["render"] == null)
                        {

                            if (questionNode.SelectSingleNode("field_name") != null)
                            {
                                string dataType = questionNode.SelectSingleNode("data_type").InnerText;
                                TableRow tblRowQue = new TableRow();
                                tblRowQue.Attributes.Add("style", "width:100%");

                                TableCell cellRaiseQry = new TableCell();
                                cellRaiseQry.Attributes.Add("style", "width:5%");
                                ImageButton raiseQry = new ImageButton();
                                raiseQry.ImageUrl = "../UserControls/Images/dwbraiseqry.gif";
                                raiseQry.ID = "raiseQry" + questionNode.SelectSingleNode("field_id").InnerText;
                                if (questionNode.SelectSingleNode("help_string") != null && questionNode.SelectSingleNode("help_string").InnerText != "Help Text")
                                {
                                    raiseQry.ToolTip = questionNode.SelectSingleNode("help_string").InnerText;
                                }


                                raiseQry.Enabled = false;
                                cellRaiseQry.Controls.Add(raiseQry);
                                tblRowQue.Controls.Add(cellRaiseQry);
                                tblMain.Controls.Add(tblRowQue);

                                TableCell tblCellQuestion = new TableCell();
                                if (Session["IsMobileDevice"] == "True")
                                {
                                    tblCellQuestion.Attributes.Add("style", "width:100%");
                                }
                                else
                                {
                                    tblCellQuestion.Attributes.Add("style", "width:60%");
                                }
                                //int inDepth = GetDepth(questionNode);
                                string ControlType = string.Empty;
                                bool isImage = false;
                                if (questionNode.SelectSingleNode("ePROControlType") != null)
                                {
                                    if (questionNode.SelectSingleNode("ePROControlType").InnerText != "")
                                    {
                                        if (questionNode.SelectSingleNode("ePROControlType").InnerText.ToLower() == "image map")
                                        {
                                            //ControlType = questionNode.SelectSingleNode("ePROControlType").InnerText.Substring(6);
                                            ControlType = questionNode.SelectSingleNode("ControlType").InnerText;
                                            isImage = true;
                                        }
                                        else
                                        {
                                            ControlType = questionNode.SelectSingleNode("ePROControlType").InnerText;
                                        }
                                    }
                                    else
                                    {
                                        if (questionNode.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                                        {
                                            ControlType = questionNode.SelectSingleNode("ControlType").InnerText.Substring(6);
                                            isImage = true;
                                        }
                                        else
                                        {
                                            ControlType = questionNode.SelectSingleNode("ControlType").InnerText;
                                        }
                                    }
                                }
                                else
                                {
                                    if (questionNode.SelectSingleNode("ControlType").InnerText.StartsWith("Image_"))
                                    {
                                        ControlType = questionNode.SelectSingleNode("ControlType").InnerText.Substring(6);
                                        isImage = true;
                                    }
                                    else
                                    {
                                        ControlType = questionNode.SelectSingleNode("ControlType").InnerText;
                                    }
                                }

                                if (questionNode.SelectSingleNode("ismandatory") != null)
                                {
                                    if (questionNode.SelectSingleNode("ismandatory").InnerText.ToLower() == "y")
                                    {
                                        if (!string.IsNullOrEmpty(MandatoryFields))
                                        {
                                            MandatoryFields = MandatoryFields + "|";
                                        }
                                        string mandatoryMsg = string.Empty;
                                        if (questionNode.SelectSingleNode("mandatory_msg") != null)
                                        {
                                            if (questionNode.SelectSingleNode("mandatory_msg").InnerText != null)
                                            {
                                                mandatoryMsg = questionNode.SelectSingleNode("mandatory_msg").InnerText;
                                            }
                                            else
                                            {

                                                //mandatoryMsg = questionNode.SelectSingleNode("field_name").InnerText + " is required";
                                                mandatoryMsg = questionNode.SelectSingleNode("question_label").InnerText + " " + isrequired;
                                            }
                                        }
                                        else
                                        {
                                            //mandatoryMsg = questionNode.SelectSingleNode("field_name").InnerText + " is required";
                                            mandatoryMsg = questionNode.SelectSingleNode("question_label").InnerText + " " + isrequired;
                                        }
                                        if ((ControlType == "TextBox" || ControlType == "Edit") && (dataType == "E" || dataType == "Y" || dataType == "C" || dataType == "D"))
                                        {
                                            MandatoryFields = MandatoryFields + "DATE*" + questionNode.SelectSingleNode("field_id").InnerText + "$" + mandatoryMsg;
                                        }
                                        else
                                        {
                                            MandatoryFields = MandatoryFields + questionNode.SelectSingleNode("field_id").InnerText + "$" + mandatoryMsg;
                                        }
                                    }
                                }

                                bool isQuestionDispalyed = false;
                                Label lblCellQuestion = new Label();
                                if (ControlType == "Check" || ControlType == "CheckBox")
                                {
                                    if (chkCodeList != questionNode.SelectSingleNode("codelist").InnerText)
                                    {
                                        chkCodeList = questionNode.SelectSingleNode("codelist").InnerText;
                                        lblCellQuestion.Text = questionNode.SelectSingleNode("question_label").InnerText;
                                        //tblRowQue.Attributes.Add("style", "background: #D7EEFD url(../Images/grad-blue.png);");
                                        isQuestionDispalyed = false;
                                    }
                                    else
                                    {
                                        lblCellQuestion.Text = "";
                                        raiseQry.Visible = false;
                                        isQuestionDispalyed = true;
                                    }

                                }
                                else
                                {

                                    lblCellQuestion.Text = questionNode.SelectSingleNode("question_label").InnerText;
                                }
                                if (count % 2 == 0)
                                {
                                    tblRowQue.Attributes.Add("style", "background-color:white");
                                }

                                else
                                {
                                    tblRowQue.Attributes.Add("style", "background: #D7EEFD url(../Images/grad-blue.png);");
                                }


                                tblCellQuestion.Controls.Add(lblCellQuestion);
                                tblRowQue.Controls.Add(tblCellQuestion);

                                tblMain.Controls.Add(tblRowQue);



                                EproFormMetaDataControl objStatus = new EproFormMetaDataControl();


                                TableRow tblRowControl = new TableRow();
                                TableCell cellnew = new TableCell();

                                if (Session["IsMobileDevice"] == "True")
                                {
                                    tblRowControl.Attributes.Add("style", "width:100%");
                                    cellnew.Attributes.Add("style", "width:5%");
                                    tblRowControl.Controls.Add(cellnew);
                                    //isImage = false;

                                }
                                bool res = GetSubmittedData();
                                switch (ControlType)
                                {
                                    case "DropDown":
                                    case "ComboBox":
                                    case "ListBox":
                                        CreateDropDownControl(questionNode, tblRowQue, ControlType, tblRowControl, isImage);

                                        break;

                                    case "Slider":

                                        CreateSliderControl(questionNode, tblRowQue, tblRowControl);

                                        break;

                                    case "TextBox":
                                    case "Edit":
                                        if (dataType == "E" || dataType == "Y" || dataType == "C" || dataType == "D")
                                        {
                                            CreateDateControl(questionNode, tblRowQue, ControlType, tblRowControl);
                                        }
                                        else
                                        {
                                            CreateDynamicTextBox(questionNode, tblRowQue, ControlType, tblRowControl, false);
                                        }

                                        break;

                                    case "Multiline":
                                        CreateDynamicTextBox(questionNode, tblRowQue, ControlType, tblRowControl, true);
                                        break;
                                    case "Smile":
                                    case "Smileys":
                                        CreateSmileyControl(questionNode, tblRowQue, tblRowControl);

                                        break;

                                    case "NumericScale":
                                    case "Numeric Scale":
                                        CreateNumericScaleControl(questionNode, tblRowQue, tblRowControl);

                                        break;

                                    case "CheckBox":
                                    case "Check":
                                        CreateCheckBoxListControl(questionNode, tblRowQue, tblRowControl, isImage, isQuestionDispalyed);

                                        break;

                                    case "DateTime":

                                        CreateDateControl(questionNode, tblRowQue, ControlType, tblRowControl);

                                        break;

                                    case "RadioButton":
                                    case "Radio":
                                        CreateRadioListControl(questionNode, tblRowQue, tblRowControl, isImage);

                                        break;


                                    case "NumericRating":
                                    case "Numeric Rating":
                                        CreateNumericRating(questionNode, tblRowQue, tblRowControl);

                                        break;

                                    default:
                                        break;

                                }


                            }

                            if (htmlTableRowTextArea != null)
                            {
                                tblMain.Controls.Add(htmlTableRowTextArea);
                                htmlTableRowTextArea = null;
                            }

                            IDNumber++;
                            count++;
                        }
                    }
                    DisableFields = "";
                    if (!string.IsNullOrEmpty(MandatoryFields))
                    {
                        Session["MandatoryFields"] = MandatoryFields;
                    }
                    this.placeHolder.Controls.Add(tblHidden);
                    this.placeHolder.Controls.Add(tblMain);
                    this.Controls.Add(placeHolder);

                }
            }
            catch (Exception ex)
            {
                lblMessage.Visible = true;
                lblMessage.Text = ex.Message;

            }

        }

        #endregion

        #region Create ChildControls

        private void CreateNumericRating(XmlNode questionNode, TableRow tblRowQue, TableRow tblRowControl)
        {
            TableCell tblCellQuestionItems = new TableCell();
            NumericRating numRat = (NumericRating)LoadControl("NumericRating.ascx");
            numRat.MinValueText = "Min";
            numRat.MaxValueText = "Max";
            numRat.ID = questionNode.SelectSingleNode("field_id").InnerText;
            tblCellQuestionItems.Controls.Add(numRat);
            numRat.Rating = -1;
            if (dtSectionData.Rows.Count > 0)
            {
                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                {
                    numRat.Rating = Convert.ToInt16(dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText]);
                }
            }

            string mobileDevice = string.Empty;
            if (Session["IsMobileDevice"] != null)
            {
                mobileDevice = Session["IsMobileDevice"].ToString();
            }

            if (mobileDevice == "True")
            {
                tblRowControl.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowControl);
            }
            else
            {
                tblRowQue.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowQue);
            }
        }

        private void CreateDateControl(XmlNode questionNode, TableRow tblRowQue, string ControlType, TableRow tblRowControl)
        {
            TableCell cellDate = new TableCell();
            DropDownList drpdnlDateValues = new DropDownList();
            TextBox txtDateValue = new TextBox();
            txtDateValue.Visible = false;

            drpdnlDateValues.ID = "D" + questionNode.SelectSingleNode("field_id").InnerText;
            int d = 1;
            for (d = 1; d < 32; d++)
            {
                string day = "0" + d.ToString();
                drpdnlDateValues.Items.Add(day.Substring(day.Length - 2));
            }

            ListItem ddItem = new ListItem("DD", "-1");
            ListItem mmItem = null;
            ListItem yyItem = new ListItem("YYYY", "-1");
            drpdnlDateValues.Items.Insert(0, ddItem);
            Label lblDelimeter1 = new Label();
            lblDelimeter1.ID = "lblDelimeter1" + questionNode.SelectSingleNode("field_id").InnerText;
            Label lblDelimeter2 = new Label();
            lblDelimeter2.ID = "lblDelimeter2" + questionNode.SelectSingleNode("field_id").InnerText;
            string dataType = questionNode.SelectSingleNode("data_type").InnerText;

            DropDownList drpdnlMonthValues = new DropDownList();
            drpdnlMonthValues.ID = "M" + questionNode.SelectSingleNode("field_id").InnerText;
            if (dataType == "E")
            {
                mmItem = new ListItem("MON", "-1");
                drpdnlMonthValues.Items.Add(new ListItem("Jan", "Jan"));
                drpdnlMonthValues.Items.Add(new ListItem("Feb", "Feb"));
                drpdnlMonthValues.Items.Add(new ListItem("Mar", "Mar"));
                drpdnlMonthValues.Items.Add(new ListItem("Apr", "Apr"));
                drpdnlMonthValues.Items.Add(new ListItem("May", "May"));
                drpdnlMonthValues.Items.Add(new ListItem("Jun", "Jun"));
                drpdnlMonthValues.Items.Add(new ListItem("Jul", "Jul"));
                drpdnlMonthValues.Items.Add(new ListItem("Aug", "Aug"));
                drpdnlMonthValues.Items.Add(new ListItem("Sep", "Sep"));
                drpdnlMonthValues.Items.Add(new ListItem("Oct", "Oct"));
                drpdnlMonthValues.Items.Add(new ListItem("Nov", "Nov"));
                drpdnlMonthValues.Items.Add(new ListItem("Dec", "Dec"));

            }
            else
            {
                mmItem = new ListItem("MM", "-1");
                drpdnlMonthValues.Items.Add(new ListItem("01", "01"));
                drpdnlMonthValues.Items.Add(new ListItem("02", "02"));
                drpdnlMonthValues.Items.Add(new ListItem("03", "03"));
                drpdnlMonthValues.Items.Add(new ListItem("04", "04"));
                drpdnlMonthValues.Items.Add(new ListItem("05", "05"));
                drpdnlMonthValues.Items.Add(new ListItem("06", "06"));
                drpdnlMonthValues.Items.Add(new ListItem("07", "07"));
                drpdnlMonthValues.Items.Add(new ListItem("08", "08"));
                drpdnlMonthValues.Items.Add(new ListItem("09", "09"));
                drpdnlMonthValues.Items.Add(new ListItem("10", "10"));
                drpdnlMonthValues.Items.Add(new ListItem("11", "11"));
                drpdnlMonthValues.Items.Add(new ListItem("12", "12"));

            }

            drpdnlMonthValues.Items.Insert(0, mmItem);

            DropDownList drpdnlYearValues = new DropDownList();
            drpdnlYearValues.ID = "Y" + questionNode.SelectSingleNode("field_id").InnerText;
            int y = 1900;
            for (y = 1900; y < DateTime.Now.AddYears(25).Year; y++)
            {
                drpdnlYearValues.Items.Add(y.ToString());
            }
            drpdnlYearValues.Items.Insert(0, yyItem);

            string jsMethodForUIRules = GetUIRules(questionNode, questionNode.SelectSingleNode("field_id").InnerText, "edit");
            if (!string.IsNullOrEmpty(jsMethodForUIRules))
            {
                drpdnlYearValues.Attributes.Add("OnClick", "javascript:" + jsMethodForUIRules);
            }
            string jsMethodForDerivedFormula = GetDerivedFormula(questionNode, questionNode.SelectSingleNode("field_id").InnerText);
            if (!string.IsNullOrEmpty(jsMethodForDerivedFormula))
            {
                drpdnlYearValues.Attributes.Add("OnClick", "javascript:" + jsMethodForDerivedFormula);
            }

            if (dataType == "D")
            {
                lblDelimeter1.Text = "&nbsp;/&nbsp;";
                lblDelimeter2.Text = "&nbsp;/&nbsp;";
                cellDate.Controls.Add(drpdnlMonthValues);
                cellDate.Controls.Add(lblDelimeter1);
                cellDate.Controls.Add(drpdnlDateValues);
                cellDate.Controls.Add(lblDelimeter2);
                cellDate.Controls.Add(drpdnlYearValues);
            }
            else if (dataType == "C")
            {
                lblDelimeter1.Text = "&nbsp;/&nbsp;";
                lblDelimeter2.Text = "&nbsp;/&nbsp;";

                cellDate.Controls.Add(drpdnlDateValues);
                cellDate.Controls.Add(lblDelimeter1);
                cellDate.Controls.Add(drpdnlMonthValues);
                cellDate.Controls.Add(lblDelimeter2);
                cellDate.Controls.Add(drpdnlYearValues);
            }
            else if (dataType == "Y")
            {
                lblDelimeter1.Text = "&nbsp;/&nbsp;";
                lblDelimeter2.Text = "&nbsp;/&nbsp;";
                cellDate.Controls.Add(drpdnlYearValues);
                cellDate.Controls.Add(lblDelimeter1);
                cellDate.Controls.Add(drpdnlMonthValues);
                cellDate.Controls.Add(lblDelimeter2);
                cellDate.Controls.Add(drpdnlDateValues);
            }
            else if (dataType == "E")
            {
                lblDelimeter1.Text = "&nbsp;-&nbsp;";
                lblDelimeter2.Text = "&nbsp;-&nbsp;";

                cellDate.Controls.Add(drpdnlDateValues);
                cellDate.Controls.Add(lblDelimeter1);
                cellDate.Controls.Add(drpdnlMonthValues);
                cellDate.Controls.Add(lblDelimeter2);
                cellDate.Controls.Add(drpdnlYearValues);
            }


            try
            {
                if (dtSectionData.Rows.Count > 0)
                {
                    if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                    {
                        string day = string.Empty;
                        string month = string.Empty;
                        string year = string.Empty;



                        string[] dateString = new string[3];

                        if (dataType == "D")
                        {
                            dateString = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString().Split('/');
                            day = "0" + dateString[1];
                            month = "0" + dateString[0].ToString();
                            month = month.Substring(month.Length - 2);
                            year = dateString[2];
                        }
                        else if (dataType == "C")
                        {
                            dateString = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString().Split('/');
                            day = "0" + dateString[0];
                            month = "0" + dateString[1].ToString();
                            month = month.Substring(month.Length - 2);
                            year = dateString[2];
                        }
                        else if (dataType == "Y")
                        {
                            dateString = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString().Split('/');
                            day = "0" + dateString[2];
                            month = "0" + dateString[1].ToString();
                            month = month.Substring(month.Length - 2);
                            year = dateString[0];
                        }
                        else if (dataType == "E")
                        {
                            dateString = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString().Split('-');
                            day = "0" + dateString[0];
                            month = dateString[1];
                            year = dateString[2];
                        }

                        if (day != "")
                        {
                            drpdnlDateValues.SelectedValue = day.Substring(day.Length - 2);
                        }
                        if (year != "")
                        {
                            drpdnlYearValues.SelectedValue = year;
                        }
                        if (month != "")
                        {
                            drpdnlMonthValues.SelectedValue = month;
                        }


                    }
                }

                if (Session["IsMobileDevice"] == "True")
                {
                    tblRowControl.Controls.Add(cellDate);
                    tblMain.Controls.Add(tblRowControl);
                }
                else
                {
                    tblRowQue.Controls.Add(cellDate);
                    tblMain.Controls.Add(tblRowQue);
                }
                if (Session["SecStatus"] != null)
                {
                    if (string.Compare(Session["SecStatus"].ToString(), "I", true) != 0 && string.Compare(Session["SecStatus"].ToString(), "C", true) != 0)
                    {
                        drpdnlDateValues.Attributes.Add("onChange", "javascript:ValidateDate(" + questionNode.SelectSingleNode("field_id").InnerText + ",'" + Session["IsMobileDevice"] + "');");
                        drpdnlMonthValues.Attributes.Add("onChange", "javascript:ValidateDate(" + questionNode.SelectSingleNode("field_id").InnerText + ",'" + Session["IsMobileDevice"] + "');");
                        drpdnlYearValues.Attributes.Add("onChange", "javascript:ValidateDate(" + questionNode.SelectSingleNode("field_id").InnerText + ",'" + Session["IsMobileDevice"] + "');");
                    }
                }


                drpdnlDateValues.DataBind();
                drpdnlMonthValues.DataBind();
                drpdnlYearValues.DataBind();
            }
            catch (Exception ex)
            {

            }

        }

        private void CreateCheckBoxListControl(XmlNode questionNode, TableRow tblRowQue, TableRow tblRowControl, bool IsImage, bool IsquestionDisplayed)
        {
            string chkcodeName = questionNode.SelectSingleNode("codelist").InnerText;
            ListOfCodeListCollection list = new ListOfCodeListCollection();
            TableCell tblCellQuestionItems = new TableCell();
            CheckBoxList ckList = new CheckBoxList();
            ckList.ID = questionNode.SelectSingleNode("field_id").InnerText;
            if (IsImage)
            {
                ckList.Style.Add("display", "none");
            }
            Dictionary<string, string> codelst = new Dictionary<string, string>();
            if (chkcodeName != "None")
            {
                list.CodeLists = CodeListItems.CodeLists.FindAll(p => p.CodeListName == chkcodeName);
                for (int i = 0; i < list.CodeLists[0].CodeListCollection.Count; i++)
                {
                    if (list.CodeLists[0].CodeListCollection[i].CodeName == questionNode.SelectSingleNode("field_name").InnerText)
                    {
                        codelst[list.CodeLists[0].CodeListCollection[i].CodeName] = list.CodeLists[0].CodeListCollection[i].CodeValue.ToString();
                        break;
                    }
                }
            }
            else
            {
                codelst[questionNode.SelectSingleNode("field_name").InnerText] = questionNode.SelectSingleNode("field_name").InnerText;
            }
            ckList.DataTextField = "KEY";
            ckList.DataValueField = "VALUE";
            ckList.DataSource = codelst;

            if (IsImage)
            {
                // ckList.Style.Add("display", "none");

                if (!IsquestionDisplayed)
                {
                    XmlDocument tempDoc = new XmlDocument();

                    tempDoc.LoadXml(this.LoadXmlDoc);

                    XmlNodeList fields = tempDoc.GetElementsByTagName("field");

                    StringBuilder xmlString = new StringBuilder("<XML>");
                    for (int k = 0; k < fields.Count; k++)
                    {
                        if (fields[k].SelectSingleNode("codelist") != null)
                        {
                            if (fields[k].SelectSingleNode("codelist").InnerText == chkcodeName)
                            {
                                xmlString.Append(fields[k].OuterXml);
                            }
                        }
                    }
                    xmlString.Append("</XML>");

                    XmlDocument xmldoc = new XmlDocument();
                    xmldoc.LoadXml(xmlString.ToString());

                    DataTable dtImageMap = new DataTable();
                    EProCommon objCommon = new EProCommon();
                    string crfObjectID = string.Empty;
                    string errorMsg = string.Empty;
                    bool res = objCommon.GetCRFObjectIdForUser(Session["TrialName"].ToString(), Session["UserName"].ToString(), ref crfObjectID, ref errorMsg);
                    string version = string.Empty;

                    if (res)
                    {
                        res = objCommon.GetCurrentVersionNumber(Session["TrialName"].ToString(), Convert.ToInt32(crfObjectID), ref version, ref errorMsg);
                        if (res)
                        {
                            res = objCommon.GetImageDetails(Session["TrialName"].ToString(), Convert.ToInt32(Session["FormID"].ToString()), Convert.ToInt32(version), Convert.ToInt32(questionNode.SelectSingleNode("field_id").InnerText), ref dtImageMap, ref errorMsg);
                            //EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                            if (res)
                            {

                                StringBuilder sb = new StringBuilder();
                                if (dtImageMap.Rows.Count > 0)
                                {
                                    HttpContext context = HttpContext.Current;
                                    string strCRFImportUrl = context.Request.Url.Host;

                                    string imageName = dtImageMap.Rows[0]["IMGFILENAME"].ToString();
                                    string ImageSrc = "http://" + strCRFImportUrl + "/DataFiles/" + Session["TrialName"].ToString() + "/DeployedForms/images/" + imageName;
                                    string mapId = imageName.Substring(0, imageName.Length - 4);
                                    sb.AppendLine("<img class=\"annotated\" src=\"" + ImageSrc + "\" useMap=\"#" + mapId + "\">");
                                    sb.AppendLine("<MAP name=\"" + mapId + "\">");
                                    XmlNodeList imgFeilds = xmldoc.GetElementsByTagName("field");
                                    for (int i = 0; i < dtImageMap.Rows.Count; i++)
                                    {
                                        //if(node.ChildNodes[i] != node.SelectSingleNode("ImageName"))
                                        //{
                                        for (int j = 0; j < imgFeilds.Count; j++)
                                        {
                                            if (dtImageMap.Rows[i]["CODENAME"].ToString() == imgFeilds[j].SelectSingleNode("field_name").InnerText || dtImageMap.Rows[i]["CODENAME"].ToString() == imgFeilds[j].SelectSingleNode("field_label").InnerText)
                                            {
                                                string areaId = imgFeilds[j].SelectSingleNode("field_id").InnerText + "0";
                                                string title = dtImageMap.Rows[i]["CODENAME"].ToString();
                                                string selectedItem = string.Empty;
                                                if (dtSectionData.Rows.Count > 0)
                                                {
                                                    if (dtSectionData.Rows[0][imgFeilds[j].SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][imgFeilds[j].SelectSingleNode("columnname").InnerText].ToString() != "")
                                                    {
                                                        selectedItem = imgFeilds[j].SelectSingleNode("field_name").InnerText;
                                                    }
                                                }

                                                string ant = string.Empty;
                                                if (dtImageMap.Rows[i]["CODENAME"].ToString() == selectedItem)
                                                {
                                                    ant = "annotation1";
                                                }
                                                else
                                                {
                                                    ant = "annotation";
                                                }
                                                //int q = 0;
                                                //for(int k = 0; k < list.CodeLists[0].CodeListCollection.Count; k++)
                                                //{
                                                //    if(title == list.CodeLists[0].CodeListCollection[j].CodeName)
                                                //    {
                                                //        q = list.CodeLists[0].CodeListCollection[j].CodeValue;
                                                //        break;
                                                //    }
                                                //}
                                                string script = "javascript:fn_Chkbox('" + imgFeilds[j].SelectSingleNode("field_id").InnerText + "', 'aEproimgCTRL" + areaId + "', '" + i + "');";
                                                string shape = "rect";

                                                sb.AppendLine("<area id=\"" + areaId + "\" href=\"" + script + "\" class=\"" + ant + "\"  shape=\"" + shape + "\" coords=\"" + dtImageMap.Rows[i]["IMGCOORDINATES"].ToString() + "\" title=\"" + title + "\" />");

                                                string hdnChkValue = imgFeilds[j].SelectSingleNode("field_id").InnerText;

                                                if (hdnChkImgIds.Value != "")
                                                {
                                                    hdnChkImgIds.Value = hdnChkImgIds.Value + " , " + hdnChkValue;
                                                }
                                                else
                                                {
                                                    hdnChkImgIds.Value = hdnChkValue;
                                                }
                                            }

                                        }
                                        //}
                                    }
                                    //}
                                    //sb.AppendLine("</img>");
                                    sb.AppendLine("</MAP>");
                                    Table table = new Table();
                                    TableRow row = new TableRow();

                                    TableCell cell = new TableCell();

                                    cell.Text = sb.ToString();
                                    row.Cells.Add(cell);
                                    table.Rows.Add(row);

                                    tblCellQuestionItems.Controls.Add(table);
                                }
                            }
                        }
                    }
                }
            }

            if (dtSectionData.Rows.Count > 0)
            {
                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                {
                    ckList.SelectedValue = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString();
                }
            }
            tblCellQuestionItems.Controls.Add(ckList);

            if (Session["IsMobileDevice"] == "True")
            {
                ckList.RepeatDirection = RepeatDirection.Vertical;
                tblRowControl.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowControl);
            }
            else
            {
                ckList.RepeatDirection = RepeatDirection.Horizontal;
                tblRowQue.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowQue);
            }

            ckList.DataBind();
        }

        private void CreateRadioListControl(XmlNode questionNode, TableRow tblRowQue, TableRow tblRowControl, bool isImage)
        {
            string rdcodeName = questionNode.SelectSingleNode("codelist").InnerText;
            ListOfCodeListCollection list = new ListOfCodeListCollection();
            list.CodeLists = CodeListItems.CodeLists.FindAll(p => p.CodeListName == rdcodeName);
            TableCell tblCellQuestionItems = new TableCell();
            tblCellQuestionItems.Attributes.Add("style", "NOWRAP");
            RadioButtonList rdButton = new RadioButtonList();
            rdButton.ID = questionNode.SelectSingleNode("field_id").InnerText;
            rdButton.RepeatLayout = RepeatLayout.Flow;
            rdButton.DataSource = list.CodeLists[0].CodeListCollection;
            rdButton.DataTextField = "CODENAME";
            rdButton.DataValueField = "CODEVALUE";
            bool isDisableField = false;
            bool isDerivedField = IsDerivedField(questionNode.SelectSingleNode("field_id").InnerText);
            string jsMethodForUIRules = GetUIRules(questionNode, rdButton.ID, "radio");
            if (isDerivedField)
            {
                //rdButton.Enabled = false;
                rdButton.Attributes.Add("readonly", "true");
                rdButton.BackColor = System.Drawing.ColorTranslator.FromHtml("#C4C4C4");

                if (!string.IsNullOrEmpty(jsMethodForUIRules))
                {
                    rdButton.Attributes.Add("OnClick", "javascript:" + jsMethodForUIRules);
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(jsMethodForUIRules))
                {
                    rdButton.Attributes.Add("OnClick", "javascript:" + jsMethodForUIRules);
                }
                string jsMethodForDerivedFormula = GetDerivedFormula(questionNode, rdButton.ID);
                if (!string.IsNullOrEmpty(jsMethodForDerivedFormula))
                {
                    rdButton.Attributes.Add("OnClick", "javascript:" + jsMethodForDerivedFormula);
                }
                isDisableField = IsDisabledField(questionNode.SelectSingleNode("field_id").InnerText);
                if (isDisableField)
                {
                    rdButton.Enabled = false;
                }
                else
                {
                    if (DisableFields.IndexOf(questionNode.SelectSingleNode("field_id").InnerText + ",") >= 0)
                    {
                        isDisableField = true;
                        rdButton.Enabled = false;
                    }
                }
            }

            if (dtSectionData.Rows.Count > 0 && !isDisableField)
            {
                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                {
                    rdButton.SelectedValue = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString();
                }
            }
            if (Session["IsMobileDevice"] == "True")
            {
                rdButton.RepeatDirection = RepeatDirection.Vertical;
                tblRowControl.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowControl);
            }
            else
            {
                rdButton.RepeatDirection = RepeatDirection.Horizontal;
                tblRowQue.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowQue);
            }

            rdButton.DataBind();
            if (isImage)
            {
                // rdButton.Style.Add("display", "none");

                DataTable dtImageMap = new DataTable();
                EProCommon objCommon = new EProCommon();
                string crfObjectID = string.Empty;
                string errorMsg = string.Empty;
                bool res = objCommon.GetCRFObjectIdForUser(Session["TrialName"].ToString(), Session["UserName"].ToString(), ref crfObjectID, ref errorMsg);
                string version = string.Empty;
                if (res)
                {
                    res = objCommon.GetCurrentVersionNumber(Session["TrialName"].ToString(), Convert.ToInt32(crfObjectID), ref version, ref errorMsg);
                    if (res)
                    {
                        res = objCommon.GetImageDetails(Session["TrialName"].ToString(), Convert.ToInt32(Session["FormID"].ToString()), Convert.ToInt32(version), Convert.ToInt32(questionNode.SelectSingleNode("field_id").InnerText), ref dtImageMap, ref errorMsg);
                        //EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                        if (res)
                        {
                            StringBuilder sb = new StringBuilder();

                            if (dtImageMap.Rows.Count > 0)
                            {

                                HttpContext context = HttpContext.Current;
                                string strCRFImportUrl = context.Request.Url.Host;

                                string imageName = dtImageMap.Rows[0]["IMGFILENAME"].ToString();
                                string ImageSrc = "http://" + strCRFImportUrl + "/DataFiles/" + Session["TrialName"].ToString() + "/DeployedForms/images/" + imageName;
                                string mapId = imageName.Substring(0, imageName.Length - 4);

                                sb.AppendLine("<img class=\"annotated\" src=\"" + ImageSrc + "\" useMap=\"#" + mapId + "\">");
                                sb.AppendLine("<MAP name=\"" + mapId + "\">");
                                rdButton.Style.Add("display", "none");
                                for (int i = 0; i < dtImageMap.Rows.Count; i++)
                                {

                                    string areaId = rdButton.ID + i;
                                    string title = dtImageMap.Rows[i]["CODENAME"].ToString();
                                    string ant = string.Empty;
                                    if (rdButton.SelectedValue != "")
                                    {
                                        if (dtImageMap.Rows[i]["CODENAME"].ToString() == rdButton.SelectedItem.Text)
                                        {
                                            ant = "annotation1";
                                        }
                                        else
                                        {
                                            ant = "annotation";
                                        }
                                    }
                                    else
                                    {
                                        ant = "annotation";
                                    }

                                    //int k = 0;
                                    //for(int j = 0; j < list.CodeLists[0].CodeListCollection.Count; j++)
                                    //{
                                    //    if(title == list.CodeLists[0].CodeListCollection[j].CodeName)
                                    //    {
                                    //        k = list.CodeLists[0].CodeListCollection[j].CodeValue;
                                    //        break;
                                    //    }
                                    //}
                                    string script = "javascript:fn_Radio('" + rdButton.ID + "', 'aEproimgCTRL" + areaId + "', '" + i + "');";
                                    string shape = "rect";

                                    //sb.AppendLine("<area id=\"" + areaId + "\" href=\"" + script + "\" shape=\"" + shape + "\" coords=\"" + dtImageMap.Rows[i]["IMGCOORDINATES"].ToString() + "\" title=\"" + title + "\" />");
                                    sb.AppendLine("<area id=\"" + areaId + "\" href=\"" + script + "\" class=\"" + ant + "\" shape=\"" + shape + "\" coords=\"" + dtImageMap.Rows[i]["IMGCOORDINATES"].ToString() + "\" title=\"" + title + "\" />");
                                    if (hdnRdbImgIds.Value != "")
                                    {
                                        hdnRdbImgIds.Value = hdnRdbImgIds.Value + " , " + rdButton.ID;
                                    }
                                    else
                                    {
                                        hdnRdbImgIds.Value = rdButton.ID;
                                    }

                                }
                                // sb.AppendLine("</img>");
                                sb.AppendLine("</MAP>");


                                Table table = new Table();
                                TableRow row = new TableRow();

                                TableCell cell = new TableCell();

                                cell.Text = sb.ToString();
                                row.Cells.Add(cell);
                                table.Rows.Add(row);

                                tblCellQuestionItems.Controls.Add(table);
                            }
                        }
                    }
                }
            }
            tblCellQuestionItems.Controls.Add(rdButton);
        }

        private void CreateNumericScaleControl(XmlNode questionNode, TableRow tblRowQue, TableRow tblRowControl)
        {
            TableCell tblCellQuestionItems = new TableCell();
            NumericScale sliderControl = (NumericScale)LoadControl("NumericScale.ascx");
            //sliderControl.SliderImageURL = "../UserControls/Images/dot.gif";
            StringBuilder CodeListNametoDisplay = new StringBuilder();
            if (questionNode.SelectSingleNode("codelist") != null)
            {
                string codeName = questionNode.SelectSingleNode("codelist").InnerText;

                ListOfCodeListCollection list = new ListOfCodeListCollection();

                list.CodeLists = CodeListItems.CodeLists.FindAll(p => p.CodeListName == codeName);
                sliderControl.MaxValue = list.CodeLists[0].CodeListCollection.Count;
                for (int cnt = 0; cnt < list.CodeLists[0].CodeListCollection.Count; cnt++)
                    CodeListNametoDisplay.Append("," + list.CodeLists[0].CodeListCollection[cnt].CodeName);

            }
            else
            {
                for (int cnt = 0; cnt < 10; cnt++)
                    CodeListNametoDisplay.Append("," + " ");
                sliderControl.MaxValue = 10;
            }
            sliderControl.CodeListName = CodeListNametoDisplay.ToString();
            sliderControl.SkinValue = "simplesilver";
            sliderControl.MinValue = 0;

            if (dtSectionData.Rows.Count > 0)
            {
                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                {
                    sliderControl.CurrentValue = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString();
                }
                else
                    sliderControl.CurrentValue = "0";
            }

            sliderControl.ID = questionNode.SelectSingleNode("field_id").InnerText;
            tblCellQuestionItems.Controls.Add(sliderControl);


            string mobileDevice = string.Empty;
            if (Session["IsMobileDevice"] != null)
            {
                mobileDevice = Session["IsMobileDevice"].ToString();
            }

            if (mobileDevice == "True")
            {
                tblRowControl.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowControl);
            }
            else
            {
                tblRowQue.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowQue);
            }
        }

        private void CreateSmileyControl(XmlNode questionNode, TableRow tblRowQue, TableRow tblRowControl)
        {
            TableCell tblCellQuestionItems = new TableCell();
            SmileyControl smileCtrl = (SmileyControl)LoadControl("SmileyControl.ascx");
            smileCtrl.MaxValueText = "Max Pain";
            smileCtrl.MinValueText = "No Pain";
            smileCtrl.ID = questionNode.SelectSingleNode("field_id").InnerText;
            tblCellQuestionItems.Controls.Add(smileCtrl);
            smileCtrl.Rating = -1;
            if (dtSectionData.Rows.Count > 0)
            {
                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                {
                    smileCtrl.Rating = Convert.ToInt16(dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText]);
                }
            }

            string mobileDevice = string.Empty;
            if (Session["IsMobileDevice"] != null)
            {
                mobileDevice = Session["IsMobileDevice"].ToString();
            }

            if (mobileDevice == "True")
            {
                tblRowControl.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowControl);
            }
            else
            {
                tblRowQue.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowQue);
            }
        }

        private void CreateDynamicTextBox(XmlNode questionNode, TableRow tblRowQue, string ControlType, TableRow tblRowControl, bool isMultiLineTextBox)
        {
            TableCell tblCellQuestionItems = new TableCell();
            TextBox tbxTexTextBox = new TextBox();
            tbxTexTextBox.ID = questionNode.SelectSingleNode("field_id").InnerText;
            if (isMultiLineTextBox)
            {
                tbxTexTextBox.Rows = 3;
                tbxTexTextBox.Columns = 30;
            }
            string maxLen = string.Empty;
            if (questionNode.SelectSingleNode("max_len") != null)
            {
                maxLen = questionNode.SelectSingleNode("max_len").InnerText;
            }
            if (!string.IsNullOrEmpty(maxLen))
            {
                tbxTexTextBox.MaxLength = Convert.ToInt32(maxLen);
            }


            bool isDisableField = false;
            bool isDerivedField = IsDerivedField(questionNode.SelectSingleNode("field_id").InnerText);
            if (isDerivedField)
            {
                //rdButton.Enabled = false;
                tbxTexTextBox.Attributes.Add("readonly", "true");
                tbxTexTextBox.BackColor = System.Drawing.ColorTranslator.FromHtml("#C4C4C4");
            }
            else
            {
                string jsMethodForUIRules = GetUIRules(questionNode, tbxTexTextBox.ID, "edit");
                strJsmethodsforUIRules = string.Empty;
                if (!string.IsNullOrEmpty(jsMethodForUIRules))
                {
                    strJsmethodsforUIRules = jsMethodForUIRules;
                }
                string jsMethodForDerivedFormula = GetDerivedFormula(questionNode, tbxTexTextBox.ID);
                if (!string.IsNullOrEmpty(jsMethodForDerivedFormula))
                {
                    strJsmethodsforDerivedFields = jsMethodForDerivedFormula;
                }
                isDisableField = IsDisabledField(questionNode.SelectSingleNode("field_id").InnerText);
                if (isDisableField)
                {
                    tbxTexTextBox.Enabled = false;
                }
                else
                {
                    if (DisableFields.IndexOf(questionNode.SelectSingleNode("field_id").InnerText + ",") >= 0)
                    {
                        isDisableField = true;
                        tbxTexTextBox.Enabled = false;
                    }
                }
            }

            if (dtSectionData.Rows.Count > 0 && !isDisableField)
            {
                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                {
                    tbxTexTextBox.Text = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString();
                }

            }

            tblCellQuestionItems.Controls.Add(tbxTexTextBox);

            if (Session["IsMobileDevice"] == "True")
            {
                tblRowControl.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowControl);
            }
            else
            {
                tblRowQue.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowQue);
            }
            if (Session["SecStatus"] != null)
            {
                if (string.Compare(Session["SecStatus"].ToString(), "I", true) != 0 && string.Compare(Session["SecStatus"].ToString(), "C", true) != 0)
                {
                    string dataType = questionNode.SelectSingleNode("data_type").InnerText;
                    if (dataType.ToLower() == "t")
                    {
                        tbxTexTextBox.Attributes.Add("OnBlur", "javascript:IsAlphaNumeric(" + tbxTexTextBox.ID + ",'" + Session["IsMobileDevice"] + "');" + strJsmethodsforDerivedFields + ";" + strJsmethodsforUIRules + ";");
                    }
                    else if (dataType.ToLower() == "f")
                    {
                        tbxTexTextBox.Attributes.Add("OnBlur", "javascript:IsFloat2Decimal(" + tbxTexTextBox.ID + ",'" + Session["IsMobileDevice"] + "');" + strJsmethodsforDerivedFields + ";" + strJsmethodsforUIRules + ";");
                    }
                    else if (dataType.ToLower() == "h")
                    {
                        tbxTexTextBox.Attributes.Add("OnBlur", "javascript:IsTime(" + tbxTexTextBox.ID + ",'" + Session["IsMobileDevice"] + "');" + strJsmethodsforDerivedFields + ";" + strJsmethodsforUIRules + ";");
                    }
                    else if (dataType.ToLower() == "i")
                    {
                        tbxTexTextBox.Attributes.Add("OnBlur", "javascript:IsNumeric(" + tbxTexTextBox.ID + ",'" + Session["IsMobileDevice"] + "');" + strJsmethodsforDerivedFields + ";" + strJsmethodsforUIRules + ";");
                    }
                }
            }
        }

        private void CreateSliderControl(XmlNode questionNode, TableRow tblRowQue, TableRow tblRowControl)
        {
            TableCell tblCellQuestionItems = new TableCell();
            NumericScale sliderControl = (NumericScale)LoadControl("NumericScale.ascx");
            //sliderControl.SliderImageURL = "../UserControls/Images/dot.gif";

            if (questionNode.SelectSingleNode("codelist") != null)
            {
                string codeName = questionNode.SelectSingleNode("codelist").InnerText;

                ListOfCodeListCollection list = new ListOfCodeListCollection();

                list.CodeLists = CodeListItems.CodeLists.FindAll(p => p.CodeListName == codeName);
                sliderControl.MaxValue = list.CodeLists[0].CodeListCollection.Count;
            }
            else
            {
                sliderControl.MaxValue = 10;
            }
            sliderControl.SkinValue = "dhx_skyblue";
            sliderControl.MinValue = 0;

            if (dtSectionData.Rows.Count > 0)
            {
                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                {
                    sliderControl.CurrentValue = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString();
                }
                else
                    sliderControl.CurrentValue = "0";
            }

            sliderControl.ID = questionNode.SelectSingleNode("field_id").InnerText;
            tblCellQuestionItems.Controls.Add(sliderControl);


            string mobileDevice = string.Empty;
            if (Session["IsMobileDevice"] != null)
            {
                mobileDevice = Session["IsMobileDevice"].ToString();
            }

            if (mobileDevice == "True")
            {
                tblRowControl.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowControl);
            }
            else
            {
                tblRowQue.Controls.Add(tblCellQuestionItems);
                tblMain.Controls.Add(tblRowQue);
            }
        }

        private void CreateDropDownControl(XmlNode questionNode, TableRow tblRowQue, string ControlType, TableRow tblRowControl, bool isImage)
        {
            try
            {


                string codeName = questionNode.SelectSingleNode("codelist").InnerText;

                ListOfCodeListCollection list = new ListOfCodeListCollection();

                list.CodeLists = CodeListItems.CodeLists.FindAll(p => p.CodeListName == codeName);


                TableCell tblCellQuestionItems = new TableCell();
                tblCellQuestionItems.Attributes.Add("style", "NOWRAP");
                DropDownList drpdnlQuestionValues = new DropDownList();

                drpdnlQuestionValues.ID = questionNode.SelectSingleNode("field_id").InnerText;

                drpdnlQuestionValues.DataSource = list.CodeLists[0].CodeListCollection;
                drpdnlQuestionValues.DataTextField = "CODENAME";
                drpdnlQuestionValues.DataValueField = "CODEVALUE";
                drpdnlQuestionValues.ValidationGroup = this.ValidationGroup;
                drpdnlQuestionValues.CausesValidation = false;
                bool isDisableField = false;
                bool isDerivedField = IsDerivedField(questionNode.SelectSingleNode("field_id").InnerText);
                if (isDerivedField)
                {
                    //drpdnlQuestionValues.Enabled = false;
                    drpdnlQuestionValues.Attributes.Add("readonly", "true");
                    drpdnlQuestionValues.BackColor = System.Drawing.ColorTranslator.FromHtml("#C4C4C4");
                }
                else
                {
                    string jsMethodForUIRules = GetUIRules(questionNode, drpdnlQuestionValues.ID, "combobox");
                    if (!string.IsNullOrEmpty(jsMethodForUIRules))
                    {
                        drpdnlQuestionValues.Attributes.Add("OnClick", "javascript:" + jsMethodForUIRules);
                    }
                    string jsMethodForDerivedFormula = GetDerivedFormula(questionNode, drpdnlQuestionValues.ID);
                    if (!string.IsNullOrEmpty(jsMethodForDerivedFormula))
                    {
                        drpdnlQuestionValues.Attributes.Add("OnClick", "javascript:" + jsMethodForDerivedFormula);
                    }
                    isDisableField = IsDisabledField(questionNode.SelectSingleNode("field_id").InnerText);
                    if (isDisableField)
                    {
                        drpdnlQuestionValues.Enabled = false;
                    }
                    else
                    {
                        if (DisableFields.IndexOf(questionNode.SelectSingleNode("field_id").InnerText + ",") >= 0)
                        {
                            isDisableField = true;
                            drpdnlQuestionValues.Enabled = false;
                        }
                    }
                }
                if (Session["IsMobileDevice"] == "True")
                {
                    tblRowControl.Controls.Add(tblCellQuestionItems);
                    tblMain.Controls.Add(tblRowControl);
                }
                else
                {
                    tblRowQue.Controls.Add(tblCellQuestionItems);
                    tblMain.Controls.Add(tblRowQue);
                }
                drpdnlQuestionValues.DataBind();
                ListItem item = new ListItem(" ", "-1");
                drpdnlQuestionValues.Items.Insert(0, item);
                drpdnlQuestionValues.SelectedIndex = 0;

                if (dtSectionData.Rows.Count > 0 && !isDisableField)
                {
                    if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                    {
                        drpdnlQuestionValues.SelectedValue = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString();
                    }
                }
                if (isImage)
                {

                    DataTable dtImageMap = new DataTable();
                    EProCommon objCommon = new EProCommon();
                    string crfObjectID = string.Empty;
                    string errorMsg = string.Empty;
                    bool res = objCommon.GetCRFObjectIdForUser(Session["TrialName"].ToString(), Session["UserName"].ToString(), ref crfObjectID, ref errorMsg);
                    string version = string.Empty;

                    if (res)
                    {
                        res = objCommon.GetCurrentVersionNumber(Session["TrialName"].ToString(), Convert.ToInt32(crfObjectID), ref version, ref errorMsg);
                        if (res)
                        {
                            res = objCommon.GetImageDetails(Session["TrialName"].ToString(), Convert.ToInt32(Session["FormID"].ToString()), Convert.ToInt32(version), Convert.ToInt32(questionNode.SelectSingleNode("field_id").InnerText), ref dtImageMap, ref errorMsg);
                            //EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(trialName);
                            if (res)
                            {
                                StringBuilder sb = new StringBuilder();
                                if (dtImageMap.Rows.Count > 0)
                                {
                                    HttpContext context = HttpContext.Current;
                                    string strCRFImportUrl = context.Request.Url.Host;

                                    string imageName = dtImageMap.Rows[0]["IMGFILENAME"].ToString();
                                    string ImageSrc = "http://" + strCRFImportUrl + "/DataFiles/" + Session["TrialName"].ToString() + "/DeployedForms/images/" + imageName;
                                    string mapId = imageName.Substring(0, imageName.Length - 4);

                                    sb.AppendLine("<img class=\"annotated\" src=\"" + ImageSrc + "\" useMap=\"#" + mapId + "\" id=\"img" + questionNode.SelectSingleNode("field_id").InnerText + "\">");
                                    sb.AppendLine("<MAP name=\"" + mapId + "\">");
                                    drpdnlQuestionValues.Style.Add("display", "none");


                                    for (int i = 0; i < dtImageMap.Rows.Count; i++)
                                    {
                                        //if(node.ChildNodes[i] != node.SelectSingleNode("ImageName"))
                                        //{
                                        string areaId = drpdnlQuestionValues.ID + i;
                                        string title = dtImageMap.Rows[i]["CODENAME"].ToString();
                                        string ant = string.Empty;
                                        if (dtImageMap.Rows[i]["CODENAME"].ToString() == drpdnlQuestionValues.SelectedItem.Text)
                                        {
                                            ant = "annotation1";
                                        }
                                        else
                                        {
                                            ant = "annotation";
                                        }

                                        int k = 0;
                                        for (int j = 0; j < list.CodeLists[0].CodeListCollection.Count; j++)
                                        {
                                            if (title == list.CodeLists[0].CodeListCollection[j].CodeName)
                                            {
                                                k = list.CodeLists[0].CodeListCollection[j].CodeValue;
                                                break;
                                            }
                                        }
                                        string script = "javascript:fn_DropDownList('" + drpdnlQuestionValues.ID + "', 'aEproimgCTRL" + areaId + "', '" + k + "');";
                                        string shape = "rect";

                                        sb.AppendLine("<area id=\"" + areaId + "\" href=\"" + script + "\" class=\"" + ant + "\" shape=\"" + shape + "\" coords=\"" + dtImageMap.Rows[i]["IMGCOORDINATES"].ToString() + "\" title=\"" + title + "\" />");

                                        if (hdnDrpdnlImgIds.Value != "")
                                        {
                                            hdnDrpdnlImgIds.Value = hdnRdbImgIds.Value + " , " + drpdnlQuestionValues.ID;
                                        }
                                        else
                                        {
                                            hdnDrpdnlImgIds.Value = drpdnlQuestionValues.ID;
                                        }
                                    }
                                    //sb.AppendLine("</img>");
                                    sb.AppendLine("</MAP>");


                                    Table table = new Table();
                                    TableRow row = new TableRow();

                                    TableCell cell = new TableCell();

                                    cell.Text = sb.ToString();
                                    row.Cells.Add(cell);
                                    table.Rows.Add(row);

                                    tblCellQuestionItems.Controls.Add(table);
                                }
                            }
                        }
                    }

                }
                tblCellQuestionItems.Controls.Add(drpdnlQuestionValues);
            }
            catch (Exception ex)
            {
                Response.Write(ex.Message);
            }
        }




        private string GetUIRules(XmlNode questionNode, string controlId, string controlType)
        {
            try
            {
                string fieldName = questionNode.SelectSingleNode("field_name").InnerText.ToLower();
                string sectionName = Session["FormName"].ToString().ToLower();
                ManageXMLDocument mngXmlDoc = new ManageXMLDocument(Session["TrialName"].ToString());
                XmlNode[] uiRules = null;
                XmlDocument uiRulesDoc = new XmlDocument();
                //Response.Write("<BR>fieldName = " + fieldName);
                //Response.Write("<BR>sectionName = " + sectionName);
                //Response.Write("<BR>uiRules = " + uiRules);
                mngXmlDoc.GetUIRules(fieldName, sectionName, ref uiRules);
                string javascriptMethod = string.Empty;
                if (uiRules != null)
                {
                    for (int i = 0; i < uiRules.Length; i++)
                    {
                        if (uiRules[i] != null)
                        {
                            string ruleText = uiRules[i].SelectSingleNode("RuleText").InnerText.ToLower();
                            ruleText = ruleText.Replace(sectionName + "." + fieldName, "ruletext");
                            string sectionID = uiRules[i].SelectSingleNode("SectionID").InnerText;
                            string disableFields = uiRules[i].SelectSingleNode("DisableFileds").InnerText;
                            javascriptMethod = "UIRules('" + controlId + "','" + ruleText + "','" + disableFields + "','" + sectionID + "','" + controlType + "')";
                        }
                    }
                }
                return javascriptMethod;
            }
            catch
            {
                throw;
            }
        }

        private string GetDerivedFormula(XmlNode node, string controlId)
        {
            try
            {
                string fieldId = node.SelectSingleNode("field_id").InnerText;
                string sectionId = Session["FormID"].ToString();
                ManageXMLDocument mngXmlDoc = new ManageXMLDocument(Session["TrialName"].ToString());
                XmlNode[] derivedFormula = null;
                mngXmlDoc.GetDerivedFormulas(fieldId, sectionId, ref derivedFormula);
                string javascriptMethod = string.Empty;
                if (derivedFormula != null)
                {
                    for (int i = 0; i < derivedFormula.Length; i++)
                    {
                        if (derivedFormula[i] != null)
                        {

                            string formula = derivedFormula[i].SelectSingleNode("Formula").InnerText;
                            string derivedfield = derivedFormula[i].SelectSingleNode("DerivedFieldID").InnerText;
                            string sectionID = derivedFormula[i].SelectSingleNode("SectionID").InnerText;
                            string[] Tokens = formula.Split(new char[] { '(', '.', ',', ')' }, 512);
                            string Operation = Tokens[0];

                            if (Operation.Equals("AGE"))
                            {

                                javascriptMethod = "calculate_age(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            }
                            //else if(Operation.Equals("SUM"))
                            //{

                            //    javascriptMethod = "SUM(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";

                            //}
                            //else if((Operation.Equals("AVG")))
                            //{
                            //    javascriptMethod = "AVG(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            //}
                            //else if((Operation.Equals("MULT")))
                            //{
                            //    javascriptMethod = "MULT(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            //}
                            else if ((Operation.Equals("KGSTOLBS")))
                            {
                                javascriptMethod = "KgToLbconvert(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            }
                            else if ((Operation.Equals("KGSTOGMS")))
                            {
                                javascriptMethod = "KgToGramsconvert(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            }
                            else if ((Operation.Equals("GMSTOMGMS")))
                            {
                                javascriptMethod = "GramsToMgramsconvert(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            }
                            else if ((Operation.Equals("FTTOCM")))
                            {
                                javascriptMethod = "FEETtoCMconvert(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            }
                            else if ((Operation.Equals("CMTOFT")))
                            {
                                javascriptMethod = "CMtoFEETconvert(" + controlId + ",'" + derivedfield + "'," + sectionID + ");";
                            }
                        }
                    }
                }
                return javascriptMethod;
            }
            catch
            {
                throw;
            }
        }

        private bool IsDerivedField(string fieldId)
        {
            try
            {
                ManageXMLDocument mngXmlDoc = new ManageXMLDocument(Session["TrialName"].ToString());
                XmlDocument xmlForDerivedFormulas = mngXmlDoc.GetXMLforDerivedFormulas();
                if (xmlForDerivedFormulas != null)
                {
                    XmlNodeList ruleList = xmlForDerivedFormulas.SelectNodes("//DerivedFormula");
                    int maxRows = ruleList.Count;
                    string sectionId = Session["FormID"].ToString();
                    foreach (XmlNode xmlNode in ruleList)
                    {
                        string sourceFieldId = xmlNode.SelectSingleNode("DerivedFieldID").InnerText.ToLower();
                        if (sourceFieldId == fieldId.ToLower())
                        {
                            return true;
                        }
                    }
                }
                return false;
            }
            catch
            {
                throw;
            }
        }

        private bool IsDisabledField(string fieldId)
        {
            try
            {
                ManageXMLDocument mngXmlDoc = new ManageXMLDocument(Session["TrialName"].ToString());

                XmlDocument xmlFordisabledFields = mngXmlDoc.GetXMLforUIRules();
                if (xmlFordisabledFields != null)
                {
                    bool res = false;
                    XmlNodeList ruleList = xmlFordisabledFields.SelectNodes("//Rule");
                    int maxRows = ruleList.Count;
                    string sectionId = Session["FormID"].ToString();
                    foreach (XmlNode xmlNode in ruleList)
                    {
                        string[] disableFiledIds = xmlNode.SelectSingleNode("DisableFileds").InnerText.ToLower().Split(',');
                        string ruleText = xmlNode.SelectSingleNode("RuleText").InnerText.ToLower();

                        XmlDocument tempDoc = new XmlDocument();
                        tempDoc.LoadXml(this.LoadXmlDoc);
                        XmlNodeList tempFields = tempDoc.GetElementsByTagName("field");
                        string compOperator = string.Empty;
                        for (int k = 0; k < ManageXMLDocument.compareOperator.Length; k++)
                        {
                            if (ruleText.ToLower().IndexOf(ManageXMLDocument.compareOperator[k]) != -1)
                            {
                                compOperator = ManageXMLDocument.compareOperator[k];
                                break;
                            }
                        }
                        string[] result = ruleText.Split(new string[] { compOperator }, StringSplitOptions.None);
                        string sourceFieldName = xmlNode.SelectSingleNode("RuleText").InnerText.ToLower().Split('.')[1].Split(new string[] { compOperator }, StringSplitOptions.None)[0];
                        for (int i = 0; i < disableFiledIds.Length; i++)
                        {
                            string disableFiledId = disableFiledIds[i];
                            if (disableFiledId == fieldId.ToLower())
                            {
                                foreach (XmlNode questionNode in tempFields)
                                {

                                    if (questionNode.SelectSingleNode("field_name") != null)
                                    {
                                        if (sourceFieldName.Trim() == questionNode.SelectSingleNode("field_name").InnerText.ToLower().Trim())
                                        {
                                            string sourceFieldValue = string.Empty;
                                            string fieldName = questionNode.SelectSingleNode("field_name").InnerText.ToLower().Trim();
                                            string sectionName = Session["FormName"].ToString();
                                            if (dtSectionData.Rows.Count > 0)
                                            {
                                                if (dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText] != null & dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString() != "")
                                                {
                                                    sourceFieldValue = dtSectionData.Rows[0][questionNode.SelectSingleNode("columnname").InnerText].ToString().ToLower();
                                                }

                                            }
                                            result[1] = result[1].Trim();
                                            sourceFieldValue = sourceFieldValue.Trim();
                                            if (!string.IsNullOrEmpty(sourceFieldValue) || result[1] == "null")
                                            {
                                                if (result[1] == "null")
                                                {
                                                    result[1] = "";
                                                }
                                                ruleText = ruleText.Replace(sectionName + "." + fieldName, sourceFieldValue);
                                                switch (compOperator)
                                                {
                                                    case "==":
                                                        if (string.Compare(sourceFieldValue, result[1], true) == 0)
                                                        {
                                                            res = true;
                                                        }
                                                        break;
                                                    case "<>":
                                                    case "!=":
                                                        if (string.Compare(sourceFieldValue, result[1], true) != 0)
                                                        {
                                                            res = true;
                                                        }
                                                        break;
                                                    case "<=":
                                                        if (string.Compare(sourceFieldValue, result[1], true) <= 0)
                                                        {
                                                            res = true;
                                                        }
                                                        break;
                                                    case ">=":
                                                        if (string.Compare(sourceFieldValue, result[1], true) >= 0)
                                                        {
                                                            res = true;
                                                        }
                                                        break;
                                                    case ">":
                                                        if (string.Compare(sourceFieldValue, result[1], true) > 0)
                                                        {
                                                            res = true;
                                                        }
                                                        break;
                                                    case "<":
                                                        if (string.Compare(sourceFieldValue, result[1], true) < 0)
                                                        {
                                                            res = true;
                                                        }
                                                        break;
                                                    default:
                                                        break;
                                                }
                                                if (res)
                                                {
                                                    return res;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                return false;
            }
            catch
            {
                throw;
            }
        }
        #endregion
    }
}