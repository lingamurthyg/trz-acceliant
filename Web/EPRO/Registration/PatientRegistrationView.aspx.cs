//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : PatientRegistrationView.aspx.cs
//   CLASS NAME(S)	    : PatientRegistrationView
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Oct-2010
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
using Acceliant.Domain.Epro.Entities;
using EProCommonLib;
using System.Web.UI.WebControls;
using System.Data;
using Acceliant.Epro.Presenters;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Collections.Generic;
using Acceliant.LogHandler;

/// <summary>
/// This class is used to view/update the patient demographic information.
/// </summary>
namespace Acceliant.EPRO.Registration
{
    public partial class PatientRegistrationView : EPROBasePage
    {
        private PatientPreseter patientPreseter;
        EproResourceManager resourceManager;
        string strMale = string.Empty;
        string strFemale = string.Empty;
        string strSingle = string.Empty;
        string strMarried = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                string errMsg = string.Empty;
                resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                Session["pageInfo"] = "pnlPatientRegView";

                string languageCode = CultureInfo.CurrentUICulture.Name;
                strMale = resources["RES_MSG_MALE"];
                strFemale = resources["RES_MSG_FEMALE"];
                strSingle = resources["RES_MSG_SINGLE"];
                strMarried = resources["RES_MSG_MARRIED"];
                if (!IsPostBack)
                {
                    ListItem StatusSelect = new ListItem(resources["RES_MSG_SELECTHYPHEN"], "-1");
                    ListItem StatusSingle = new ListItem(resources["RES_MSG_SINGLE"], "0");
                    ListItem StatusMarried = new ListItem(resources["RES_MSG_MARRIED"], "1");
                    ListItem GenderMale = new ListItem(resources["RES_MSG_MALE"], "0");
                    ListItem GenderFeMale = new ListItem(resources["RES_MSG_FEMALE"], "1");

                    drpdnlMarrital.Items.Clear();
                    drpdnlMarrital.Items.Add(StatusSelect);
                    drpdnlMarrital.Items.Add(StatusSingle);
                    drpdnlMarrital.Items.Add(StatusMarried);
                    drpdnlSex.Items.Clear();
                    drpdnlSex.Items.Add(StatusSelect);
                    drpdnlSex.Items.Add(GenderMale);
                    drpdnlSex.Items.Add(GenderFeMale);
                }
                // Retrive the label names based on the user selected Language/Culture.
                //View Labels
                lblPatientPrifile.Text = resources["RES_LBL_SUBJDETAILS"];
                lblPatientPersonnelInfo.Text = resources["RES_LBL_SUBJINFO"];

                lblViewLastName.Text = resources["RES_LBL_LASTNAME"];
                lblViewFirstName.Text = resources["RES_LBL_FIRSTNAME"];
                lblViewInitial.Text = resources["RES_LBL_INITIAL"];

                lblViewAddress.Text = resources["RES_LBL_ADDRESS"];
                lblViewAltAddress.Text = resources["RES_LBL_ALTADDRESS"];

                lblViewCity.Text = resources["RES_LBL_CITY"];
                lblViewState.Text = resources["RES_LBL_STATE"];
                lblViewZip.Text = resources["RES_LBL_ZIP"];

                lblViewHomePhone.Text = resources["RES_LBL_HOMEPHONE"];
                lblViewWorkPhone.Text = resources["RES_LBL_WORKPHONE"];
                lblViewMobile.Text = resources["RES_LBL_MOBILE"];

                lblViewPrefMsgPhone.Text = resources["RES_LBL_PREFMSGMOBILE"];
                lblViewSSN.Text = resources["RES_LBL_SSN"];
                lblViewEMail.Text = resources["RES_LBL_EMAIL"];

                lblViewDOB.Text = resources["RES_LBL_DOB"];
                lblViewMarried.Text = resources["RES_LBL_MARITALSTATUS"];
                lblViewGender.Text = resources["RES_LBL_GENDER"];

                lblViewSite.Text = resources["RES_LBL_SITE"];

                lblViewNoOfQuestions.Text = resources["RES_LBL_PREF_NOOFQUESTIONS"];

                // Edit Labels
                lblEditLastName.Text = resources["RES_LBL_LASTNAME"];
                lblEditFirstName.Text = resources["RES_LBL_FIRSTNAME"];
                lblEditInitial.Text = resources["RES_LBL_INITIAL"];

                lblEditAddress.Text = resources["RES_LBL_ADDRESS"];
                lblEditNoOfQuestions.Text = resources["RES_LBL_PREF_NOOFQUESTIONS"];
                lblEditAltAddress.Text = resources["RES_LBL_ALTADDRESS"];



                lblEditCity.Text = resources["RES_LBL_CITY"];
                lblEditState.Text = resources["RES_LBL_STATE"];
                lblEditZip.Text = resources["RES_LBL_ZIP"];

                lblEditHomePhone.Text = resources["RES_LBL_HOMEPHONE"];
                lblEditWorkPhone.Text = resources["RES_LBL_WORKPHONE"];
                lblEditMobile.Text = resources["RES_LBL_MOBILE"];

                lblEditPrefMsgPhone.Text = resources["RES_LBL_PREFMSGMOBILE"];
                lblEditSSN.Text = resources["RES_LBL_SSN"];
                lblEditMailID.Text = resources["RES_LBL_EMAIL"];

                lblEditPatientDOB.Text = resources["RES_LBL_DOB"];
                lblEditMarrital.Text = resources["RES_LBL_MARITALSTATUS"];
                lblEditSex.Text = resources["RES_LBL_GENDER"];

                //Button Names
                btnSave.Text = resources["RES_BTN_SAVE"];
                lbtnChangeEdit.Text = resources["RES_BTN_CANCEL"];
                lbtnChangeView.Text = resources["RES_LNK_EDIT"];

                MblReqMsg = resources["RES_VALMSG_REQ_MOBILENUMBER"];
                VldMblMsg = resources["RES_VALMSG_MOBILENUMBER"];
                MailReqMsg = resources["RES_VALMSG_REQ_MAIL"];
                VlMailMsg = resources["RES_VALMSG_MAIL"];

                lastnamealphbets = resources["RES_VALMSG_REQ_LASTNAMEALPHBETS"];
                lastnamereq = resources["RES_VALMSG_REQ_LASTNAMEREQ"];
                firstnamealphbets = resources["RES_VALMSG_REQ_FIRSTNAMEALPHBETS"];
                firstnamereq = resources["RES_VALMSG_REQ_FIRSTNAMEREQ"];
                initialalphbets = resources["RES_VALMSG_INITIALALPHBETS"];
                cityalphbets = resources["RES_VALMSG_CITYALPHBETS"];
                statealphbets = resources["RES_VALMSG_STATEALPHBETS"];
                valmsgzip = resources["RES_VALMSG_ZIP"];
                valmsghomephone = resources["RES_VALMSG_HOMEPHONE"];
                valmsgworkphone = resources["RES_VALMSG_WORKPHONE"];
                valmsgprefmsgphone = resources["RES_VALMSG_PREFMSGPHONE"];
                valmsgssn = resources["RES_VALMSG_SSN"];
                valmsgdateformat_ddmmmyyyy = resources["RES_VALMSG_DATEFORMAT_DDMMMYYYY"];
                valmsgdobfutedate = resources["RES_VALMSG_DOBFUTEDATE"];
                noofquestioninnumber = resources["RES_VALMSG_NOOFQUESTIONINNUMBER"];
                if (!IsPostBack)
                {
                    ViewState["PatientInfo"] = null;
                    FillUserInfo();
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExPageLoad.Message);
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = ExPageLoad.Message;
            }
        }

        #region Properties
        public string MblReqMsg
        {
            get;
            set;
        }
        public string VldMblMsg
        {
            get;
            set;
        }
        public string MailReqMsg
        {
            get;
            set;
        }
        public string VlMailMsg
        {
            get;
            set;
        }
        public string lastnamealphbets
        {
            get;
            set;
        }
        public string lastnamereq
        {
            get;
            set;
        }
        public string firstnamealphbets
        {
            get;
            set;
        }
        public string firstnamereq
        {
            get;
            set;
        }
        public string initialalphbets
        {
            get;
            set;
        }
        public string cityalphbets
        {
            get;
            set;
        }
        public string statealphbets
        {
            get;
            set;
        }
        public string valmsgzip
        {
            get;
            set;
        }
        public string valmsghomephone
        {
            get;
            set;
        }
        public string valmsgworkphone
        {
            get;
            set;
        }
        public string valmsgprefmsgphone
        {
            get;
            set;
        }
        public string valmsgssn
        {
            get;
            set;
        }
        public string valmsgdateformat_ddmmmyyyy
        {
            get;
            set;
        }
        public string valmsgdobfutedate
        {
            get;
            set;
        }
        public string noofquestioninnumber
        {
            get;
            set;
        }

        #endregion


        /// <summary>
        /// This method is used to edit the patient demographic information.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void lbtnEdit_Click(object sender, EventArgs e)
        {
            mvProfile.ActiveViewIndex = 1;
            try
            {
                lblMessage.Visible = false;
                Patient patient = null;
                string userName = string.Empty;
                if (Session["UserName"] != null)
                {
                    userName = Session["UserName"].ToString();
                }
                //Retrive the patient demographic information from Viewstate, if not available in viewstate 
                //Get from database and put it into Viewstate.
                if (ViewState["PatientInfo"] != null)
                {
                    patient = (Patient)ViewState["PatientInfo"];
                }
                else
                {
                    patientPreseter = new PatientPreseter();

                    patient = patientPreseter.RetrieveProfile(Session["TrialName"].ToString(), Session["PatientID"].ToString());
                    ViewState["PatientInfo"] = patient;
                }
                txtFirstName.Text = patient.FirstName;
                txtLastName.Text = patient.LastName; ;
                txtInitial.Text = patient.SurName;
                txtMailID.Text = patient.MailID;
                txtMobile.Text = patient.Mobile;
                txtWorkPhone.Text = patient.WorkPhone;
                txtHomePhone.Text = patient.HomePhone;
                txtPrefMsgPhone.Text = patient.PrefferedMsgPhone;
                txtSSN.Text = patient.SSN;
                txtAddress.Text = patient.Address;
                txtAltAddress.Text = patient.AlternateAddress;
                txtCity.Text = patient.City;
                txtState.Text = patient.State;
                txtZIP.Text = patient.Zip;
                if (patient.DOB != null)
                {
                    txtPatientDOB.Text = patient.DOB.ToString();
                }

                if (patient.Gender >= 0)
                {
                    drpdnlSex.SelectedValue = patient.Gender.ToString();
                }
                if (patient.MaritalStatus >= 0)
                {
                    drpdnlMarrital.SelectedValue = patient.MaritalStatus.ToString();
                }
                if (patient.NoOfQuestionsInVisitPage > 0)
                {
                    txtEditNoOfQuestions.Text = Convert.ToString(patient.NoOfQuestionsInVisitPage);
                }

            }
            catch (Exception ExlbtnEdit)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExlbtnEdit.Message);
                lblMessage.Visible = true;
                lblMessage.Text = ExlbtnEdit.Message;
            }
        }

        /// <summary>
        /// This method is used to cancel the edit patient demographic information.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void lbtnCancel_Click(object sender, EventArgs e)
        {
            mvProfile.ActiveViewIndex = 0;
            lblMessage.Visible = false;
            FillUserInfo();
        }

        /// <summary>
        /// This method is used to retrive the patient demographic information from database.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FillUserInfo()
        {
            try
            {
                Patient patient = null;
                string trialName = string.Empty;
                string userName = string.Empty;
                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }
                if (Session["UserName"] != null)
                {
                    userName = Session["UserName"].ToString();
                }


                if (ViewState["PatientInfo"] != null)
                {
                    patient = (Patient)ViewState["PatientInfo"];
                }
                else
                {
                    patientPreseter = new PatientPreseter();
                    patient = patientPreseter.RetrieveProfile(trialName, Session["PatientID"].ToString());
                    ViewState["PatientInfo"] = patient;
                }
                lblFirstName.Text = patient.FirstName;
                lblLastName.Text = patient.LastName;
                lblInitialValue.Text = patient.SurName;
                lblEMail.Text = patient.MailID;
                lblWorkPhone.Text = patient.WorkPhone;
                lblPrefMsgPhone.Text = patient.PrefferedMsgPhone;
                lblMobile.Text = patient.Mobile;
                lblHomePhone.Text = patient.HomePhone;
                lblSSN.Text = patient.SSN;
                if (patient.Gender != null && patient.Gender.GetValueOrDefault(-1) != -1)
                {
                    if (patient.Gender == 0)
                    {
                        lblGender.Text = strMale;
                    }
                    else
                    {
                        lblGender.Text = strFemale;
                    }
                }
                else
                    lblGender.Text = "";

                lblSSN.Text = patient.SSN;

                if (patient.DOB != null)
                {
                    lblDOB.Text = patient.DOB.ToString();
                }
                if (patient.MaritalStatus != null && patient.MaritalStatus.GetValueOrDefault(-1) != -1)
                {
                    if (patient.MaritalStatus == 0)
                    {
                        lblMerried.Text = strSingle;
                    }
                    else
                    {
                        lblMerried.Text = strMarried;
                    }
                }
                else
                    lblMerried.Text = "";
                lblAddress.Text = patient.Address;
                lblAltAddress.Text = patient.AlternateAddress;
                lblCityName.Text = patient.City;
                lblStateName.Text = patient.State;
                lblZipValue.Text = patient.Zip;
                lblViewNoOfQuestionsValue.Text = Convert.ToString(patient.NoOfQuestionsInVisitPage);


                EProCommon sites = new EProCommon();
                DataTable sitesTable = new DataTable();
                string errorMsg = string.Empty;

                bool res = sites.GetSiteIDForUser(trialName, userName, ref sitesTable, ref errorMsg);
                if (sitesTable.Rows.Count > 0)
                {
                    lblSiteName.Text = sitesTable.Rows[0]["SITEIDENTIFIER"].ToString();
                }
            }
            catch (Exception ExFillUserInfo)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExFillUserInfo);
            }

        }

        /// <summary>
        /// This method is used to save the updated patient demographic information.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string errMsg = string.Empty;
                resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                Patient patient = null;
                String updateMsg = String.Empty;
                if (ViewState["PatientInfo"] != null)
                {
                    patient = (Patient)ViewState["PatientInfo"];
                }
                //Capture the updated patient inforamtion
                patient.FirstName = txtFirstName.Text;
                patient.LastName = txtLastName.Text;
                patient.SurName = txtInitial.Text;
                patient.Address = txtAddress.Text;
                patient.AlternateAddress = txtAltAddress.Text;
                patient.City = txtCity.Text;
                patient.State = txtState.Text;
                patient.Zip = txtZIP.Text;
                patient.HomePhone = txtHomePhone.Text;
                patient.WorkPhone = txtWorkPhone.Text;
                patient.Mobile = txtMobile.Text;
                patient.PrefferedMsgPhone = txtPrefMsgPhone.Text;
                patient.SSN = txtSSN.Text;
                patient.MailID = txtMailID.Text;
                if (txtEditNoOfQuestions.Text.Trim() != "")
                {
                    patient.NoOfQuestionsInVisitPage = Convert.ToInt16(txtEditNoOfQuestions.Text.Trim());
                }
                else
                {
                    patient.NoOfQuestionsInVisitPage = 0;
                }
                if (txtPatientDOB.Text.Trim() != "")
                {
                    try
                    {
                        string[] dt = txtPatientDOB.Text.Split('-');
                        patient.DOB = Convert.ToDateTime(dt[1] + "/" + dt[0] + "/" + dt[2]).ToString("dd-MMM-yyyy");

                    }
                    catch (Exception ex)
                    {

                        Page.RegisterStartupScript("DOBMsg", "<script language=JavaScript> alert('" + resources["RES_VALMSG_DATE"] + "'); </script>");
                        return;
                    }

                }
                if (drpdnlMarrital.SelectedValue != "-1")
                {
                    patient.MaritalStatus = Convert.ToInt32(drpdnlMarrital.SelectedValue);
                }
                else
                {
                    patient.MaritalStatus = -1;
                }

                if (drpdnlSex.SelectedValue != "-1")
                {
                    patient.Gender = Convert.ToInt32(drpdnlSex.SelectedValue);
                }
                else
                {
                    patient.Gender = -1;
                }
                patientPreseter = new PatientPreseter();
                bool res = patientPreseter.UpdateProfile(Session["TrialName"].ToString(), patient, ref updateMsg);

                lblMessage.Visible = true;
                if (res)
                {
                    string strErrorMsg = string.Empty;
                    EProCommon eproCommon = new EProCommon();
                    res = eproCommon.UpdateEProUserDetails(Session["TrialName"].ToString(), Session["UserName"].ToString(), patient.FirstName, patient.LastName, patient.MailID, patient.HomePhone, patient.WorkPhone, ref strErrorMsg);
                    ViewState["PatientInfo"] = patient;

                    //For effecting the updated new number of questions immidately for using in data form page.
                    if (txtEditNoOfQuestions.Text != "")
                    {
                        Session["NoOfQuestions"] = txtEditNoOfQuestions.Text;
                    }
                    else
                    {
                        Session["NoOfQuestions"] = "0";
                    }

                    lblMessage.ForeColor = System.Drawing.Color.Green;
                    lblMessage.Text = resources["RES_MSG_SUCCESS"];
                    mvProfile.ActiveViewIndex = 0;
                    FillUserInfo();
                }
                else
                {
                    if (updateMsg != "")
                    {

                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = updateMsg;
                    }
                    else
                    {

                        lblMessage.ForeColor = System.Drawing.Color.Red;
                        lblMessage.Text = resources["RES_ERRMSG_UPDATE"];
                    }
                }

            }
            catch (Exception ExbtnSave)
            {

                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExbtnSave);
                //lblMessage.Visible = true;
                //lblMessage.ForeColor = System.Drawing.Color.Red;
                //lblMessage.Text = ex.Message;
            }
        }
    }
}