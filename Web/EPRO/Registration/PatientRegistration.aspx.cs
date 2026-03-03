//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : PatientRegistration.aspx.cs
//   CLASS NAME(S)	    : PatientRegistration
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
using System.Web.UI.WebControls;
using Acceliant.Epro.Presenters;
using System.Data;

using EProCommonLib;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Collections.Generic;
using Acceliant.LogHandler;
    /// <summary>
    /// This class is used to register a patient for Trial for a specific site.
    /// </summary>
namespace Acceliant.EPRO.Registration
{
    public partial class PatientRegistration : EPROBasePage, IPatientView
    {
        //Create an Object for presenter class
        private PatientPreseter _patinetPresenter;
        EproResourceManager resourceManager;
        string trialName = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            //Create the instance for presenter class
            _patinetPresenter = new PatientPreseter(this);
            lblMessage.Visible = false;

            try
            {
                Session["pageInfo"] = "pnlPatientReg";
                // Read the culture opted by the patient.

                string languageCode = CultureInfo.CurrentUICulture.Name;

                EProCommon sites = new EProCommon();
                DataTable sitesTable = new DataTable();
                string errorMsg = string.Empty;

                //Retrive the Trial Name
                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }
                else
                {
                    Response.Redirect("../Home.aspx");
                    return;
                }
                string errMsg = string.Empty;

                resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);

                // Retrive the label names based on the user selected Language/Culture.

                ListItem StatusSelect = new ListItem(resources["RES_MSG_SELECTHYPHEN"], "-1");
                ListItem StatusSingle = new ListItem(resources["RES_MSG_SINGLE"], "0");
                ListItem StatusMarried = new ListItem(resources["RES_MSG_MARRIED"], "1");
                ListItem GenderMale = new ListItem(resources["RES_MSG_MALE"], "0");
                ListItem GenderFeMale = new ListItem(resources["RES_MSG_FEMALE"], "1");
                drpdnlMarrital.Items.Add(StatusSelect);
                drpdnlMarrital.Items.Add(StatusSingle);
                drpdnlMarrital.Items.Add(StatusMarried);
                drpdnlSex.Items.Add(StatusSelect);
                drpdnlSex.Items.Add(GenderMale);
                drpdnlSex.Items.Add(GenderFeMale);


                lblPageName.Text = resources["RES_LBL_SUBJ_REGSTRN"];
                lblHint.Text = resources["RES_LBL_HINTFORMAND"];

                lblLastName.Text = resources["RES_LBL_LASTNAME"];
                lblFirstName.Text = resources["RES_LBL_FIRSTNAME"];
                lblInitial.Text = resources["RES_LBL_INITIAL"];

                lblAddress.Text = resources["RES_LBL_ADDRESS"];
                lblAltAddress.Text = resources["RES_LBL_ALTADDRESS"];

                lblCity.Text = resources["RES_LBL_CITY"];
                lblState.Text = resources["RES_LBL_STATE"];
                lblZip.Text = resources["RES_LBL_ZIP"];

                lblHomePhone.Text = resources["RES_LBL_HOMEPHONE"];
                lblWorkPhone.Text = resources["RES_LBL_WORKPHONE"];
                lblMobile.Text = resources["RES_LBL_MOBILE"];

                lblPrefMsgPhone.Text = resources["RES_LBL_PREFMSGMOBILE"];
                lblSSN.Text = resources["RES_LBL_SSN"];
                lblMailID.Text = resources["RES_LBL_EMAIL"];

                lblPatientDOB.Text = resources["RES_LBL_DOB"];
                lblMarrital.Text = resources["RES_LBL_MARITALSTATUS"];
                lblSex.Text = resources["RES_LBL_GENDER"];

                lblSite.Text = resources["RES_LBL_SITE"];
                btnSave.Text = resources["RES_BTN_SAVE"];
                btnCancel.Text = resources["RES_BTN_CANCEL"];

                MblReqMsg = resources["RES_VALMSG_REQ_MOBILENUMBER"];
                VldMblMsg = resources["RES_VALMSG_MOBILENUMBER"];
                MailReqMsg = resources["RES_VALMSG_REQ_MAIL"];
                VlMailMsg = resources["RES_VALMSG_MAIL"];
                SiteReqMsg = resources["RES_VALMSG_REQ_SITE"];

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
                if (!IsPostBack)
                {
                    //Retrive all the sites/locations where the Trial is conducting
                    bool res = sites.GetAllSites(trialName, ref sitesTable, ref errorMsg);
                    if (sitesTable.Rows.Count > 0)
                    {
                        drpdnlSite.DataTextField = "SITEIDENTIFIER";
                        drpdnlSite.DataValueField = "SITEID";
                        drpdnlSite.DataSource = sitesTable;
                        drpdnlSite.DataBind();
                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = errorMsg;
                    }
                    drpdnlSite.Items.Insert(0, new ListItem(" ", "-1"));
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExPageLoad.Message);
                lblMessage.Visible = true;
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
        public string SiteReqMsg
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
        #endregion

        /// <summary>
        /// This method is used to store the patient info into database.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {

            lblMessage.Text = "";
            lblMessage.ForeColor = System.Drawing.Color.Red;
            lblMessage.Visible = true;
            //Call the RegisterPatient method to store the patient details into database where the acceliant authorised user will
            //retrive the registerd patient and enroll for the trial.
            _patinetPresenter.RegisterPatient(trialName);

            if (lblMessage.Text == "")
            {
                Response.Redirect("Registration/RegistrationConfirmation.aspx");
            }
        }

        #region IPatientView members

        public string FirstName
        {
            get { return txtFirstName.Text; }
        }

        public string LastName
        {
            get { return txtLastName.Text; }
        }

        public string SurName
        {
            get { return txtTitle.Text; }
        }

        public string Address
        {
            get { return txtAddress.Text; }
        }

        public string AlternateAddress
        {
            get { return txtAltAddress.Text; }
        }

        public string City
        {
            get { return txtCity.Text; }
        }

        public string State
        {
            get { return txtState.Text; }
        }

        public string Zip
        {
            get { return txtZIP.Text; }
        }

        public string HomePhone
        {
            get { return txtHomePhone.Text; }
        }

        public string WorkPhone
        {
            get { return txtWorkPhone.Text; }
        }

        public string Mobile
        {
            get { return txtMobile.Text; }
        }

        public string PrefferedMsgPhone
        {
            get { return txtPrefMsgPhone.Text; }
        }

        public string SSN
        {
            get { return txtSSN.Text; }
        }

        public string DOB
        {
            get { return txtPatientDOB.Text; }
        }

        public string MaritalStatus
        {
            get { return drpdnlMarrital.SelectedValue; }
        }

        public string Gender
        {
            get { return drpdnlSex.SelectedValue; }
        }

        public string SiteID
        {
            get { return drpdnlSite.SelectedValue; }
        }
        public string Message
        {
            set { lblMessage.Text = value; }
        }

        public string MailID
        {
            get { return txtMailID.Text; }
        }

        #endregion

        /// <summary>
        /// This method is used to cancel patient info and redirects to home page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }
    }

}
