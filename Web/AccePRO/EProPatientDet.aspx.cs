/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : EProPatientDet.aspx.cs
Type : User Interface 
Description : This class is used to diaplay the EPro Patient Information
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 13-Feb-2013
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
using System.Data;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using EProCommonLib;

namespace Acceliant.AccePRO
{
    public partial class EProPatientDet : System.Web.UI.Page
    {
        string strPatientID = string.Empty;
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
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());
                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                Localization();
                if (!IsPostBack)
                {
                    strPatientID = Request.QueryString["PATIENTID"];
                    strTrialName = Session["TrialName"].ToString();
                    ShowPatientDetails();
                }
                cmdClose.Attributes.Add("onclick", "javascript:return fnClose();");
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
                this.Page.Title = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROPATIENTDETAILS", ref lstrResourceDesc);
                lblEproPatientInfoHeading.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_PATIENTINFO", ref lstrResourceDesc); 
                lblFirstNameLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_FIRSTNAME", ref lstrResourceDesc); 
                lblLastNameLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_LASTNAME", ref lstrResourceDesc); 
                lblSurNameLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_INITIAL", ref lstrResourceDesc); 
                lblAddressLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ADDRESS", ref lstrResourceDesc); 
                lblAltAddressLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROALTERNATEADDRESS", ref lstrResourceDesc); 
                lblCityLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_CITY", ref lstrResourceDesc);
                lblStateLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSTATE", ref lstrResourceDesc);
                lblZipLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROZIP", ref lstrResourceDesc); 
                lblHomePhoneLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROHOMEPHONE", ref lstrResourceDesc);
                lblWorkPhoneLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROWORKPHONE", ref lstrResourceDesc);
                lblMobileLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MOBILE", ref lstrResourceDesc);
                lblEmailIDLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EMAILID", ref lstrResourceDesc);
                lblPrefMessLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROPREFMSGPHONE", ref lstrResourceDesc);
                lblSSNLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSSN", ref lstrResourceDesc);
                lblDOBLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPRODATEOFBIRTH", ref lstrResourceDesc); 
                lblMarrStatusLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROMARITALSTATUS", ref lstrResourceDesc); 
                lblGenderLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROGENDER", ref lstrResourceDesc); 
                lblSiteNameLabel.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_SITE", ref lstrResourceDesc); 
                cmdClose.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_CLOSE_TXT", ref lstrResourceDesc);
                ViewState["RES_LBL_ERRFETCHINGPATIENTDETAIL"] = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_ERRFETCHINGPATIENTDETAIL", ref lstrResourceDesc); ;
                ViewState["RES_MSG_SINGLE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SINGLE", ref lstrResourceDesc); ;
                ViewState["RES_MSG_MARRIED"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MARRIED", ref lstrResourceDesc); ;
                ViewState["RES_MSG_MALE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MALE", ref lstrResourceDesc); ;
                ViewState["RES_MSG_FEMALE"] = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_FEMALE", ref lstrResourceDesc); ;
            }
            catch(Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }

        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ShowPatientDetails
        Description : This Method is used to get patient details
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        protected void ShowPatientDetails()
        {
            DataTable dtPatientDet = new DataTable();
            string strError = string.Empty;
            try
            {
                EProCommon objEproCommon = new EProCommon();
                bool retVal = objEproCommon.GetEproPatientDetailsForPatientID(strTrialName, strPatientID, ref dtPatientDet, ref strError);
                if (!retVal)
                {
                    lblMessage.Text = Convert.ToString(ViewState["RES_LBL_ERRFETCHINGPATIENTDETAIL"]) + strError;
                    return;
                }
                if (dtPatientDet.Rows.Count == 1)
                {
                    lblFirstName.Text = dtPatientDet.Rows[0]["FIRSTNAME"].ToString();
                    lblLastName.Text = dtPatientDet.Rows[0]["LASTNAME"].ToString();
                    lblSurName.Text = dtPatientDet.Rows[0]["SURNAME"].ToString();
                    lblAddress.Text = dtPatientDet.Rows[0]["ADDRESS"].ToString();
                    lblAltAddress.Text = dtPatientDet.Rows[0]["ALTERNATEADDRESS"].ToString();
                    lblCity.Text = dtPatientDet.Rows[0]["CITY"].ToString();
                    lblState.Text = dtPatientDet.Rows[0]["STATE"].ToString();
                    lblZip.Text = dtPatientDet.Rows[0]["ZIP"].ToString();
                    lblHomePhone.Text = dtPatientDet.Rows[0]["HOMEPHONE"].ToString();
                    lblWorkPhone.Text = dtPatientDet.Rows[0]["WORKPHONE"].ToString();
                    lblMobile.Text = dtPatientDet.Rows[0]["MOBILE"].ToString();
                    lblEmailID.Text = dtPatientDet.Rows[0]["EMAILID"].ToString();
                    lblPrefMess.Text = dtPatientDet.Rows[0]["PREFFEREDMSGPHONE"].ToString();
                    lblSSN.Text = dtPatientDet.Rows[0]["SSN"].ToString();


                    if (dtPatientDet.Rows[0]["DOB"].ToString() != "")
                        lblDOB.Text = DateTime.Parse(dtPatientDet.Rows[0]["DOB"].ToString()).ToString("dd-MMM-yyyy");
                    else
                        lblDOB.Text = "";
                    if (dtPatientDet.Rows[0]["MARRITALSTATUS"].ToString() == "0")
                        lblMarrStatus.Text = Convert.ToString(ViewState["RES_MSG_SINGLE"]);
                    else if (dtPatientDet.Rows[0]["MARRITALSTATUS"].ToString() == "1")
                        lblMarrStatus.Text = Convert.ToString(ViewState["RES_MSG_MARRIED"]);
                    else
                        lblMarrStatus.Text = "";


                    if (dtPatientDet.Rows[0]["GENDER"].ToString() == "0")
                        lblGender.Text = Convert.ToString(ViewState["RES_MSG_MALE"]);
                    else if (dtPatientDet.Rows[0]["GENDER"].ToString() == "1")
                        lblGender.Text = Convert.ToString(ViewState["RES_MSG_FEMALE"]);
                    else
                        lblGender.Text = "";

                    lblSiteName.Text = dtPatientDet.Rows[0]["SITENAME"].ToString();
                }
            }
            catch (Exception ExShowPatientDetails)
            {
                AccLogHandler.LogException(strTrialName, ExShowPatientDetails);
            }
        }

    }
}