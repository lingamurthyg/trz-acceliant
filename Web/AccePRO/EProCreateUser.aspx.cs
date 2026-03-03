/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : EProImportPatients.aspx.cs
Type : User Interface 
Description : Thsi page is used to import epro patients
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 15-Feb-2013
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
using System.Data;
using System.Data.OleDb;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using EProCommonLib;
namespace Acceliant.AccePRO
{
    public partial class EProCreateUser : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strQueryString = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        public string strEproCreateUserLabel = string.Empty;
        public string strEproFirstNameChars = string.Empty;
        public string strEproFirstNameMand = string.Empty;
        public string strEproLastNameAlphabets = string.Empty;
        public string strEproLastNameMand = string.Empty;
        public string strEproInitialAlphabets = string.Empty;
        public string strEproCityAlphabets = string.Empty;
        public string strEproStateAlphabets = string.Empty;
        public string strEproZipAlphaNumeric = string.Empty;
        public string strEproMobileNumberMand = string.Empty;
        public string strEproValidMobileNumber = string.Empty;
        public string strEproMobileOnlyNumbers = string.Empty;
        public string strEproEmailMand = string.Empty;
        public string strEproValidEmailID = string.Empty;
        public string strEproLoginIDAlphanumeric = string.Empty;
        public string strEproLoginIDNotExceedFifteen = string.Empty;
        public string strEproLoginIDMinimumFive = string.Empty;
        public string strEproLoginIDMand = string.Empty;
        public string strEproPwdAlphaNumeric = string.Empty;
        public string strEproPwdNotMoreFifty = string.Empty;
        public string strEproPwdMinSix = string.Empty;
        public string strEproPwdMand = string.Empty;
        public string strEproHomePhOnlyNos = string.Empty;
        public string strEproWorkPhOnlyNos = string.Empty;
        public string strEproPrefMsgPhOnlyNos = string.Empty;
        public string strEproSSNOnlyNos = string.Empty;
        public string strEproSubMand = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strQueryString = "txtSubjectId=" + txtSubjectId.ClientID + "&hinhCrfObjectId=" + hinhCrfObjectId.ClientID + "&hinhSiteID=" + hinhSiteID.ClientID;
                cmdSelect.Attributes.Add("onclick", "javascript:return OpenSubjectWindow('" + strQueryString + "');");
                Localization();
                txtPatientDOB.Attributes.Add("readonly", "readonly");
                #region "ValidationSummaryOnSubmit"
                this.txtFirstName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLastName.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtInitial.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtCity.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtMobile.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtMailID.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtLoginID.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtPassword.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtSubjectId.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtState.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtZip.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtHomePhone.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtWorkPhone.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtPrefMsgPhone.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                this.txtSSN.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                #endregion "ValidationSummaryOnSubmit"
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            string lstrResourceDesc = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROCREATEUSERLABEL", ref lstrResourceDesc); 
                strEproFirstNameChars = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_FIRSTNAMECHARACTERS", ref lstrResourceDesc); 
                strEproFirstNameMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_FIRSTNAMEMANDATORY", ref lstrResourceDesc); 
                strEproLastNameAlphabets = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LASTNAMEALPHABETS", ref lstrResourceDesc); 
                strEproLastNameMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LASTNAMEMANDATORY", ref lstrResourceDesc); 
                strEproInitialAlphabets = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_INITIALALPHABETS", ref lstrResourceDesc); 
                strEproCityAlphabets = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_CITYALPHABETS", ref lstrResourceDesc); 
                strEproStateAlphabets = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_STATEALPHABETS", ref lstrResourceDesc); 
                strEproZipAlphaNumeric = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_ZIPALPHANUMERIC", ref lstrResourceDesc); 
                strEproMobileNumberMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MOBILENUMBERMANDATORY", ref lstrResourceDesc); 
                strEproValidMobileNumber = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_VALIDMOBILENUMBER", ref lstrResourceDesc); 
                strEproMobileOnlyNumbers = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MOBILEONLYNUMBERS", ref lstrResourceDesc); 
                strEproEmailMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_EMAILIDMANDATORY", ref lstrResourceDesc); 
                strEproValidEmailID = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_VALIDEMAILID", ref lstrResourceDesc); 
                strEproLoginIDAlphanumeric = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDALPHANUMERIC", ref lstrResourceDesc); 
                strEproLoginIDNotExceedFifteen = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDNOTEXCEEDFIFTEEN", ref lstrResourceDesc); 
                strEproLoginIDMinimumFive = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDMINIMUMFIVE", ref lstrResourceDesc); 
                strEproLoginIDMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINIDMANDATORY", ref lstrResourceDesc); 
                strEproPwdAlphaNumeric = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDALPHANUMERIC", ref lstrResourceDesc); 
                strEproPwdNotMoreFifty = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDNOTMORETHANFIFTY", ref lstrResourceDesc); 
                strEproPwdMinSix = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDMINIMUMSIX", ref lstrResourceDesc); 
                strEproPwdMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PASSWORDMANDATORY", ref lstrResourceDesc); 
                strEproHomePhOnlyNos = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_HOMEPHONEONLYNUMBERS", ref lstrResourceDesc);
                strEproWorkPhOnlyNos = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_WORKPHONEONLYNUMBERS", ref lstrResourceDesc); 
                strEproPrefMsgPhOnlyNos = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_PREFMESSAGEPHONEONLYNUMBERS", ref lstrResourceDesc); 
                strEproSSNOnlyNos = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SSNONLYNUMBERS", ref lstrResourceDesc); 
                strEproSubMand = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SUBJECTMANDATORY", ref lstrResourceDesc); 
                lblHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_EPROCREATEUSER", ref lstrResourceDesc); 
                lblMsgMandatory.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REQFIELDSMARKEDWITHASTERIK", ref lstrResourceDesc);
                lblUserDetails.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_EPROUSERDETAILS", ref lstrResourceDesc);
                lblLoginDetails.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_LOGINDETAILS", ref lstrResourceDesc); 
                lblConfigurations.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_CONFIGURATIONS", ref lstrResourceDesc); 
                lblLoging.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOGINIDWITHSPACE", ref lstrResourceDesc); 
                lblPassword.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PASSWORDSMALL", ref lstrResourceDesc); 
                lblFirstName.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FIRSTNAME", ref lstrResourceDesc);
                lblLastName.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LASTNAME", ref lstrResourceDesc);
                lblInitial.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INITIAL", ref lstrResourceDesc); 
                lblAddress.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ADDRESS", ref lstrResourceDesc); 
                lblAlternateAddress.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROALTERNATEADDRESS", ref lstrResourceDesc); 
                lblCity.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CITY", ref lstrResourceDesc); 
                lblState.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSTATE", ref lstrResourceDesc); 
                lblZip.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROZIP", ref lstrResourceDesc); 
                lblHomePhone.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROHOMEPHONE", ref lstrResourceDesc); 
                lblWorkPhone.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROWORKPHONE", ref lstrResourceDesc); 
                lblMobile.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MOBILE", ref lstrResourceDesc); 
                lblEMailID.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EMAILID", ref lstrResourceDesc); 
                lblPrefferedMessagePhone.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROPREFMSGPHONE", ref lstrResourceDesc); 
                lblSSN.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSSN", ref lstrResourceDesc); 
                lblDOB.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPRODATEOFBIRTH", ref lstrResourceDesc); 
                lblMaritalStatus.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROMARITALSTATUS", ref lstrResourceDesc); 
                lblGender.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROGENDER", ref lstrResourceDesc); 
                lblSelectSubject.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SELECTSUBJECT", ref lstrResourceDesc);
                cmdSelect.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SELECTDOT", ref lstrResourceDesc);
                cmdClear.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CLEAR", ref lstrResourceDesc);
                cmdSelect.ToolTip = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FORWARDTHEMSG", ref lstrResourceDesc);
                cmdSubmit.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CREATE", ref lstrResourceDesc);
                cmdCancel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_RESET", ref lstrResourceDesc);
                vsumUser.HeaderText = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SUMMARYHEADING", ref lstrResourceDesc); 
                ViewState["RES_LBL_LOGINALREADYEXIST"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LOGINALREADYEXIST", ref lstrResourceDesc); 
                ViewState["RES_LBL_MAILIDALREADYEXIST"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MAILIDALREADYEXIST", ref lstrResourceDesc);
                ViewState["RES_LBL_REGREQSUBMITTEDSUCCESSFULLY"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REGREQSUBMITTEDSUCCESSFULLY", ref lstrResourceDesc); 
                if(!IsPostBack)
                {
                    ListItem StatusSelect = new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELECTHYPHEN", ref lstrResourceDesc), "0");
                    ListItem StatusSingle = new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SINGLE", ref lstrResourceDesc), "1");
                    ListItem StatusMarried = new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MARRIED", ref lstrResourceDesc), "2");
                    ListItem GenderMale = new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MALE", ref lstrResourceDesc), "1");
                    ListItem GenderFeMale = new ListItem(objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_FEMALE", ref lstrResourceDesc), "2");
                    ddlMaritalStatus.Items.Add(StatusSelect);
                    ddlMaritalStatus.Items.Add(StatusSingle);
                    ddlMaritalStatus.Items.Add(StatusMarried);
                    ddlGender.Items.Add(StatusSelect);
                    ddlGender.Items.Add(GenderMale);
                    ddlGender.Items.Add(GenderFeMale);
                }
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }
        /*
        ---------------------------------------------------------------------------------------------------------------------------------
        Function Name	: CreateNewUser()
        Description	: Code to interact with the DataBase to create a user
        Author		: GOWRISHANKAR S
        Arguments	: None
        Returns		: bool
        ---------------------------------------------------------------------------------------------------------------------------------
        */
        private bool CreateNewUser()
        {
            

            string strError = string.Empty;
            string strSQLQuery = string.Empty;
            string strPatientID = string.Empty;
            string strConnection = string.Empty;
            string strEproConnection = string.Empty;
            string strNewLoginID = string.Empty;
            string strPassword = string.Empty;
            string strCheckLogin = string.Empty;
            string strSQLCheckLogin = string.Empty;
            string strSQLMailID = string.Empty;
            string strMailID = string.Empty;
            string strCTUser = string.Empty;
            string strCheckCTUser = string.Empty;
            bool blnRetVal = false;
            try
            {
                EProCommon objEproCommon = new EProCommon();
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DBHelper objEPRODBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
                strNewLoginID = txtLoginID.Text.Trim();
                strPassword = txtPassword.Text.Trim();
                strSQLCheckLogin = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE UPPER(LOGINID) = UPPER('" + strNewLoginID + "')";
                strCheckLogin = Convert.ToString(objDBHelper.ExecuteScalar(strSQLCheckLogin));
                strSQLMailID = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE UPPER(EMAILID) = UPPER('" + txtMailID.Text.Trim() + "')";
                strCTUser = "SELECT COUNT(*) FROM CTUSER WHERE UPPER(LOGINID) = UPPER('" + strNewLoginID + "')";
                strCheckCTUser = Convert.ToString(objDBHelper.ExecuteScalar(strCTUser));
                if (Convert.ToInt32(strCheckLogin) > 0 || Convert.ToInt32(strCheckCTUser) > 0)
                {
                    MessageBox.Show(Convert.ToString(ViewState["RES_LBL_LOGINALREADYEXIST"]));
                    txtLoginID.Focus();
                    blnRetVal = false;
                    return blnRetVal;
                }
                strMailID = Convert.ToString(objDBHelper.ExecuteScalar(strSQLMailID));
                if (Convert.ToInt32(strMailID) > 0)
                {
                    MessageBox.Show(Convert.ToString(ViewState["RES_LBL_MAILIDALREADYEXIST"]));
                    txtMailID.Focus();
                    blnRetVal = false;
                    return blnRetVal;
                }

                int strMarital = -1;
                int strGender = -1;

                if (ddlMaritalStatus.SelectedIndex == 0)
                    strMarital = -1;
                else if (ddlMaritalStatus.SelectedIndex == 1)
                    strMarital = 0;
                else if (ddlMaritalStatus.SelectedIndex == 2)
                    strMarital = 1;


                if (ddlGender.SelectedIndex == 0)
                    strGender = -1;
                else if (ddlGender.SelectedIndex == 1)
                    strGender = 0;
                else if (ddlGender.SelectedIndex == 2)
                    strGender = 1;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQLQuery = "SELECT NVL(MAX(PATIENTID),0) + 1 FROM EPRO_PATIENT";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQLQuery = "SELECT ISNULL(MAX(PATIENTID), 0) + 1 FROM  EPRO_PATIENT ";
                strPatientID = Convert.ToString(objEPRODBHelper.ExecuteScalar(strSQLQuery));
                strSQLQuery = "INSERT INTO EPRO_PATIENT(PATIENTID,FIRSTNAME,LASTNAME,SURNAME,ADDRESS,ALTERNATEADDRESS,CITY,STATE,ZIP,HOMEPHONE,WORKPHONE,MOBILE,PREFFEREDMSGPHONE,";
                strSQLQuery += "SSN,DOB,";
                if (strMarital != -1)
                    strSQLQuery += "MARRITALSTATUS,";
                if (strGender != -1)
                    strSQLQuery += "GENDER,";
                strSQLQuery += "SITEID,STATUS,EMAILID,NOOFQUESTIONS) ";
                strSQLQuery += "VALUES(" + Convert.ToInt32(strPatientID) + ",'" + txtFirstName.Text.ToString().Trim() + "','" + txtLastName.Text.ToString().Trim() + "','";
                strSQLQuery += txtInitial.Text.Trim() + "','";
                strSQLQuery += txtAddress.Text.Trim() + "','";
                strSQLQuery += txtAlternateAddress.Text.Trim() + "','";
                strSQLQuery += txtCity.Text.Trim() + "','";
                strSQLQuery += txtState.Text.Trim() + "','";
                strSQLQuery += txtZip.Text.Trim() + "','";
                strSQLQuery += txtHomePhone.Text.Trim() + "','";
                strSQLQuery += txtWorkPhone.Text.Trim() + "','";
                strSQLQuery += txtMobile.Text.Trim() + "','";
                strSQLQuery += txtPrefMsgPhone.Text.Trim() + "','";
                strSQLQuery += txtSSN.Text.Trim() + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strSQLQuery += "to_date('" + txtPatientDOB.Text.ToString() + "','mm-dd-yyyy HH24:MI:SS')" + ",'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strSQLQuery += "CONVERT(DATETIME,'" + txtPatientDOB.Text.ToString() + "',110)" + ",'";
                if (strMarital != -1)
                    strSQLQuery += strMarital + "','";
                if (strGender != -1)
                    strSQLQuery += strGender + "','";
                strSQLQuery += hinhSiteID.Value.Trim() + "',1,'";
                strSQLQuery += txtMailID.Text.Trim() + "',0)";
                blnRetVal = objEproCommon.CreateEproUser(strTrialName, strLoginID, strSQLQuery, strNewLoginID, strPassword, Convert.ToString(hinhCrfObjectId.Value), strPatientID, ref strError);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                blnRetVal = false;
            }
            finally
            {
                if (blnRetVal)
                {
                    ClearFields();
                    MessageBox.Show(Convert.ToString(ViewState["RES_LBL_REGREQSUBMITTEDSUCCESSFULLY"]));
                }
            }
            return blnRetVal;
        }
        private void NavigateToList()
        {
            Server.Transfer("~/AccePRO/EProUsers.aspx?PageSelected=ePROUser");
        }


        /*
       ---------------------------------------------------------------------------------------------------------------------------------
       Function Name	: ClearFields()
       Description	: Code to clear the fields.
       Author		: R.SaravanaPerumal
       Arguments	: none
       Returns		: none
       ---------------------------------------------------------------------------------------------------------------------------------
       */
        public void ClearFields()
        {
            txtFirstName.Text = string.Empty;
            txtLastName.Text = string.Empty;
            txtInitial.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtAlternateAddress.Text = string.Empty;
            txtCity.Text = string.Empty;
            txtState.Text = string.Empty;
            txtZip.Text = string.Empty;
            txtHomePhone.Text = string.Empty;
            txtWorkPhone.Text = string.Empty;
            txtMobile.Text = string.Empty;
            txtMailID.Text = string.Empty;
            txtPrefMsgPhone.Text = string.Empty;
            txtSSN.Text = string.Empty;
            txtPatientDOB.Text = string.Empty;
            txtLoginID.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtSubjectId.Text = string.Empty;
            ddlGender.SelectedIndex = 0;
            ddlMaritalStatus.SelectedIndex = 0;

        }
        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool blnvalue = CreateNewUser();
            if (blnvalue)
            {
                NavigateToList();
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        protected void cmdClear_Click(object sender, EventArgs e)
        {
            txtSubjectId.Text = string.Empty;
        }
    }
}