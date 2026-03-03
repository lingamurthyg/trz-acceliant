using Acceliant.CoreLibrary;
using Acceliant.DataHandler;
using Acceliant.EventHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : BulkEsignRevoke.aspx.cs
Type : Subject Interface 
Description : This page is used to E-sign/Revoke the subjects or sites bulkly. 
Author : GIRIDHARAN SIVARAMAN
Copyright : Trianz
Current Version : 0.00
Created on : 23-Jan-2019
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription

--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Data;
using System.Web.UI;

namespace Acceliant.Subjects
{
    public partial class BulkEsignRevoke : System.Web.UI.Page
    {

        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strClientID = string.Empty;
        bool blresult = true;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Convert.ToString(Session["LoginID"]);
                strTrialName = Convert.ToString(Session["TrialName"]);
                strLanguage = Convert.ToString(Session["Language"]);
                strClientID = Convert.ToString(Session["ClientID"]);

                txtSiteIDs.Attributes.Add("readonly", "readonly");
                txtSubjectIDs.Attributes.Add("readonly", "readonly");

                if (rbEsign.Checked == true)
                {
                    hinhMode.Value = "E";
                    cmdEsign.Visible = true;
                    cmdRevoke.Visible = false;
                }
                else if (rbRevoke.Checked == true)
                {
                    hinhMode.Value = "R";
                    cmdEsign.Visible = false;
                    cmdRevoke.Visible = true;
                }

                if (rbSites.Checked == false && rbSubjects.Checked == false)
                {
                    cmdSelectSites.Enabled = false;
                    cmdSelectSubjects.Enabled = false;
                }

                CoreLibrary.Login objLogin = new CoreLibrary.Login();
                bool blnStatus = false;
                blnStatus = objLogin.ValidateSession(strTrialName, strLoginID, Session["SESSIONID"].ToString());

                if (!blnStatus)
                {
                    Session["TranID"] = "CTP004";
                    ScriptManager.RegisterStartupScript(this.Page, this.GetType(), "Load", "javascript:RedirectToLogin('" + strTrialName + "');", true);
                    return;
                }
                if (!IsPostBack)
                {
                    Localization();
                }

                cmdSelectSubjects.Attributes.Add("onclick", "javascript:return SelectSubjects('" + txtSubjectIDs.ClientID + "','" + hinhCRFObjectIDs.ClientID + "');");
                cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhMode.ClientID + "');");
                cmdEsign.Attributes.Add("onclick", "javascript:return Validate();");
                cmdRevoke.Attributes.Add("onclick", "javascript:return Validate();");
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[45];
                strarrResourceId[0] = "RES_LBL_BULKESIGNPAGETITLE";
                strarrResourceId[1] = "RES_LBL_CHOOSEESIGNOPTION";
                strarrResourceId[2] = "RES_LBL_CHOOSESITES";
                strarrResourceId[3] = "RES_LBL_CHOOSESUBJECTS";
                strarrResourceId[4] = "RES_LBL_ESIGN";
                strarrResourceId[5] = "RES_LBL_REVOKE";
                strarrResourceId[6] = "RES_ESIGNREVOKE_ESIGN";
                strarrResourceId[7] = "RES_ESIGNREVOKE_PAGE_HEADER";
                strarrResourceId[8] = "RES_LBL_SELECTSITES";
                strarrResourceId[9] = "RES_LBL_SELECTSUBJECTS";
                strarrResourceId[10] = "RES_LBL_CANCEL";
                strarrResourceId[11] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[12] = "RES_LBL_LOGIN";
                strarrResourceId[13] = "RES_LBL_PASSWORDSMALL";
                strarrResourceId[14] = "RES_MSG_NOSITESTOSIGN";
                strarrResourceId[15] = "RES_MSG_NOSUBJECTSTOSIGN";
                strarrResourceId[16] = "RES_MSG_NOSITESTOREVOKE";
                strarrResourceId[17] = "RES_MSG_NOSUBJECTSTOREVOKE";
                strarrResourceId[18] = "RES_MSG_SITESIGN";
                strarrResourceId[19] = "RES_MSG_SITESREVOKE";
                strarrResourceId[20] = "RES_MSG_SUBJECTSESIGN";
                strarrResourceId[21] = "RES_MSG_SUBJECTSREVOKE";
                strarrResourceId[22] = "RES_MSG_SIGNSITE";
                strarrResourceId[23] = "RES_MSG_REVOKESITE";
                strarrResourceId[24] = "RES_MSG_ESIGNSUBJECT";
                strarrResourceId[25] = "RES_MSG_REVOKESUBJECT";
                strarrResourceId[26] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[27] = "RES_LBL_DATEANDTIME";
                strarrResourceId[28] = "RES_LBL_ESIGNED";
                strarrResourceId[29] = "RES_LBL_REVOKED";
                strarrResourceId[30] = "RES_MSG_ESIGN";
                strarrResourceId[31] = "RES_MSG_REVOKE";
                strarrResourceId[32] = "RES_MSG_ESIGN_INVLDENTRY";
                strarrResourceId[33] = "RES_MSG_ACCOUNTNOTVALID";
                strarrResourceId[34] = "RES_MSG_ESIGN_INVALIDLOGIN";
                strarrResourceId[35] = "RES_MSG_ESIGN_SUSPUSR";
                strarrResourceId[36] = "RES_LBL_ECRFSIGNED";
                strarrResourceId[37] = "RES_LBL_SECTIONSIGNED";
                strarrResourceId[38] = "RES_LBL_ESIGNATURE";
                strarrResourceId[39] = "RES_MSG_LOGINIDEMPTY";
                strarrResourceId[40] = "RES_MSG_PASSWORDCANNOTBEEMPTY";
                strarrResourceId[41] = "RES_MSG_LOGINISSUSPENDED";
                strarrResourceId[42] = "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS";
                strarrResourceId[43] = "RES_LBL_ECRFSIGNREVOKED";
                strarrResourceId[44] = "RES_LBL_ESIGNATURE";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblChooseOption.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                rbSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                rbSubjects.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                rbEsign.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                rbRevoke.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdEsign.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdRevoke.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdSelectSubjects.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblLoginID.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                lblPassword.Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();


                ViewState["INVALIDUSER"] = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                ViewState["ACCOUNTNOTVALID"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
                ViewState["VALIDUSERLOGIN"] = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                ViewState["USERSUSPENDED"] = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGECRF"] = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGSECTION"] = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["ESIGNATURE"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                hinhLoginID.Value = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                hinhPassword.Value = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                ViewState["LOGINISSUSPENDED"] = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                ViewState["USERLOGINSUSPENDED"] = dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                ViewState["AUDITLOGMSGECRFREVOKE"] = dtblResources.Rows[43]["RESOURCEVALUE"].ToString();
                ViewState["ESIGNATURE"] = dtblResources.Rows[44]["RESOURCEVALUE"].ToString();


                ViewState["NoSitesEsign"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsEsign"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["NoSitesRevoke"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsRevoke"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[30]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                hinhErrMsg1.Value = dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                hinhConfirmMsg.Value = dtblResources.Rows[22]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[24]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["Esigned"] = dtblResources.Rows[28]["RESOURCEVALUE"].ToString();
                ViewState["Revoked"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg_SitesEsign"] = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg_SitesRevoke"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg_SubjectsEsign"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg_SubjectsRevoke"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
            }
        }

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateBulkEsigInfo
        Description   : Method is used to update the esignature
        Author        : GIRIDHARAN SIVARAMAN    
        Arguments     : N/A
        Returns       : bool 
        ----------------------------------------------------------------------------------------------
        */
        private bool UpdateBulkEsigInfo()
        {
            DBHelper objDBHelper = null;
            DataTable dtblSubjectList = null;
            DataTable dtblSubjects = null;

            bool blnStatus = false;
            bool lblnStatus = true;

            int intCRFObjectID = -1;

            string strVersionID = string.Empty;
            string strSectionType = string.Empty;
            string strDescription = string.Empty;
            string strCrfStatus = string.Empty;
            string strEsigStatus = string.Empty;
            string lstrOptionSelected = string.Empty;
            string lstrWhereConditionValue = string.Empty;
            string lstrAlert = string.Empty;
            string strStatus = string.Empty;
            string lstrNoUpdateAlert = string.Empty;

            CoreLibrary.Esignature objEsignature = null;
            Subject objSubject = null;
            IDbTransaction objTrans = null;
            IDbConnection objConn = null;

            try
            {
                lblStatusMsg.Text = string.Empty;
                objDBHelper = new DBHelper(strTrialName);
                objEsignature = new CoreLibrary.Esignature();
                objSubject = new Subject();
                strStatus = ViewState["ESIGSTATUS"].ToString();

                if (strStatus == "Revoke")
                {
                    strEsigStatus = "RQ";
                    strCrfStatus = "Signature Required";
                }
                else
                {
                    strEsigStatus = "SD";
                    strCrfStatus = "Signed";
                }

                if (rbSites.Checked == true)
                {
                    lstrOptionSelected = "SITE";
                    if (hinhSiteIDs.Value == "")
                    {
                        if (strStatus == "Sign")
                            lblStatusMsg.Text = ViewState["ErrorMsg_SitesEsign"].ToString();
                        else
                            lblStatusMsg.Text = ViewState["ErrorMsg_SitesRevoke"].ToString();
                        return false;
                    }
                    else
                    {
                        lstrWhereConditionValue = hinhSiteIDs.Value.Trim().TrimEnd(',');
                        if (strStatus == "Sign")
                        {
                            lstrAlert = Convert.ToString(ViewState["Esigned"]);
                            lstrNoUpdateAlert = ViewState["NoSitesEsign"].ToString();
                        }
                        else
                        {
                            lstrAlert = Convert.ToString(ViewState["Revoked"]);
                            lstrNoUpdateAlert = ViewState["NoSitesRevoke"].ToString();
                        }
                    }

                }
                else if (rbSubjects.Checked == true)
                {
                    lstrOptionSelected = "SUBJECT";
                    if (hinhCRFObjectIDs.Value == "")
                    {
                        if (ViewState["ESIGSTATUS"].ToString() == "Revoke")
                            lblStatusMsg.Text = ViewState["ErrorMsg_SubjectsEsign"].ToString();
                        else
                            lblStatusMsg.Text = ViewState["ErrorMsg_SubjectsRevoke"].ToString();
                        return false;
                    }
                    else
                    {
                        lstrWhereConditionValue = hinhCRFObjectIDs.Value.Trim().TrimEnd(',');
                        if (strStatus == "Sign")
                        {
                            lstrAlert = Convert.ToString(ViewState["Esigned"]);
                            lstrNoUpdateAlert = ViewState["NoSubjectsEsign"].ToString();
                        }
                        else
                        {
                            lstrAlert = Convert.ToString(ViewState["Revoked"]);
                            lstrNoUpdateAlert = ViewState["NoSubjectsRevoke"].ToString();
                        }
                    }

                }
                int intTotalRecords = 0;
                if (lblnStatus)
                {
                    if (lstrOptionSelected == "SITE")
                    {
                        string lstrSiteCondition = string.Empty;
                        lstrSiteCondition = " and SITE.SITEID IN (" + lstrWhereConditionValue + ") ";
                        dtblSubjectList = objSubject.GetPopUpSubjectListForBulkEsignRevoke(strTrialName, lstrSiteCondition, -1, -1, ref intTotalRecords, strLoginID, Convert.ToString(hinhMode.Value));
                        string result = string.Empty;
                        if (dtblSubjectList != null && dtblSubjectList.Rows.Count > 0)
                        {
                            for (int intSubjectListLoop = 0; intSubjectListLoop < dtblSubjectList.Rows.Count; intSubjectListLoop++)
                            {
                                intCRFObjectID = Convert.ToInt32(dtblSubjectList.Rows[intSubjectListLoop]["CRFOBJECTID"]);
                                result = result + Convert.ToString(intCRFObjectID) + ",";
                            }
                            lstrWhereConditionValue = result.Trim().TrimEnd(',');
                        }
                        else
                        {
                            lblnStatus = false;
                        }
                    }
                }

                if (lblnStatus)
                {
                    if (ViewState["ESIGSTATUS"].ToString() != "Revoke")
                    {
                        strDescription = ViewState["AUDITLOGMSGECRF"].ToString();
                    }
                    else
                    {
                        strDescription = ViewState["AUDITLOGMSGECRFREVOKE"].ToString();
                    }

                    dtblSubjects = objSubject.GetSubjectsVersionList(strTrialName, lstrWhereConditionValue);

                    if (dtblSubjects != null && dtblSubjects.Rows.Count > 0)
                    {
                        for (int intLoop = 0; intLoop < dtblSubjects.Rows.Count; intLoop++)
                        {
                            intCRFObjectID = Convert.ToInt32(dtblSubjects.Rows[intLoop]["CRFOBJECTID"]);
                            strVersionID = Convert.ToString(dtblSubjects.Rows[intLoop]["CURRVERSIONID"]);
                            objConn = objDBHelper.GetConnObject();
                            objTrans = objConn.BeginTransaction();
                            blnStatus = objEsignature.SignSubject(strTrialName, strLanguage, strLoginID, strEsigStatus, strCrfStatus, intCRFObjectID, strDescription, Convert.ToString(Session["DEVICETYPE"]), strVersionID, ViewState["ESIGNATURE"].ToString());
                            objSubject.UpdateSubjectStatus(strTrialName, Convert.ToString(intCRFObjectID), -1, objDBHelper, objTrans);
                            objTrans.Commit();
                        }
                    }
                }

                if (blnStatus)
                {
                    MessageBox.Show(lstrAlert);
                }
                else
                {
                    MessageBox.Show(lstrNoUpdateAlert);
                }
                NavigateToListPage();
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                if (objTrans != null)
                    objTrans.Rollback();
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblSubjects != null)
                {
                    dtblSubjects = null;
                }
                if (dtblSubjectList != null)
                {
                    dtblSubjectList = null;
                }

            }
            return blnStatus;
        }

        protected void Refresh()
        {
            try
            {
                string lstrRedirectURL = "BulkEsignRevoke.aspx?PageSelected=BulkEsignRevoke";
                Server.Transfer(lstrRedirectURL, false);
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        protected void cmdEsign_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["ESIGSTATUS"] = "Sign";
                bool lbresult = ValidateUserName();
                if (lbresult == false)
                {
                    string lstrmessage = Convert.ToString(lblStatusMsg.Text);
                    MessageBox.Show(lstrmessage);
                    Refresh();
                }

            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }

        }

        protected void cmdRevoke_Click(object sender, EventArgs e)
        {
            try
            {
                ViewState["ESIGSTATUS"] = "Revoke";
                bool lbresult = ValidateUserName();
                if (lbresult == false)
                {
                    string lstrmessage = Convert.ToString(lblStatusMsg.Text);
                    MessageBox.Show(lstrmessage);
                    Refresh();
                }


            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }

        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            try
            {
                NavigateToListPage();
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
        }

        protected void NavigateToListPage()
        {
            try
            {
                Server.Transfer("SubjectList.aspx?PageSelected=SubjectList",false);
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }

        }

        protected void rbEsign_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                rbSites.Checked = false;
                rbSubjects.Checked = false;
                cmdSelectSubjects.Enabled = false;
                cmdSelectSites.Enabled = false;
                lblStatusMsg.Text = string.Empty;
                rbRevoke.Checked = false;
                hinhMode.Value = "E";
                hinhCRFObjectIDs.Value = string.Empty;
                hinhSiteIDs.Value = string.Empty;
                txtLoginID.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtSiteIDs.Text = string.Empty;
                txtSubjectIDs.Text = string.Empty;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }

        }
        protected void rbRevoke_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                rbSites.Checked = false;
                rbSubjects.Checked = false;
                cmdSelectSubjects.Enabled = false;
                cmdSelectSites.Enabled = false;
                lblStatusMsg.Text = string.Empty;
                rbEsign.Checked = false;
                hinhMode.Value = "R";
                hinhCRFObjectIDs.Value = string.Empty;
                hinhSiteIDs.Value = string.Empty;
                txtLoginID.Text = string.Empty;
                txtPassword.Text = string.Empty;
                txtSiteIDs.Text = string.Empty;
                txtSubjectIDs.Text = string.Empty;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }


        }
        protected void rbSitesSubjects_CheckedChanged(object sender, EventArgs e)
        {
            try
            {

                if (rbSites.Checked == true)
                {
                    cmdSelectSites.Enabled = true;
                    rbSubjects.Checked = false;
                    cmdSelectSubjects.Enabled = false;
                    txtSubjectIDs.Text = string.Empty;
                    hinhCRFObjectIDs.Value = string.Empty;
                }
                else if (rbSubjects.Checked == true)
                {
                    cmdSelectSubjects.Enabled = true;
                    rbSites.Checked = false;
                    cmdSelectSites.Enabled = false;
                    txtSiteIDs.Text = string.Empty;
                    hinhSiteIDs.Value = string.Empty;
                }

            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }


        }


        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateUserName
        Description   : Method is used to valiadate the user name and password
        Author        : Giridharan Sivaraman
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private bool ValidateUserName()
        {
            bool lbnStatus = false;
            string strFlag = string.Empty;
            int pintLoginAttempts = 0;
            int intPwdWarningDays = 0;
            int pintSession = 0;
            string strRedirectUrl = string.Empty;
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            string strIsLocked = string.Empty;
            string lstrLMSPassStatus = string.Empty;
            bool blnValUsrPwd = false;
            CoreLibrary.Login objLogin = null;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                objLogin = new CoreLibrary.Login();
                if (txtLoginID.Text.ToUpper() != strLoginID.ToUpper())
                {
                    lblStatusMsg.Text = ViewState["VALIDUSERLOGIN"].ToString();
                    return lbnStatus;
                }
                string lstrLMSStatus = Convert.ToString(Session["LMSActive"]);
                blnValUsrPwd = objLogin.ValidateUserNameAndPassword(strTrialName, txtLoginID.Text, strClientID, txtPassword.Text, "ESIG", lstrLMSStatus, ref strFlag, ref pintLoginAttempts, ref intPwdWarningDays, ref pintSession, ref strRedirectUrl, ref lstrLMSPassStatus);
                switch (strFlag)
                {
                    case "1":  // Invalid User Name
                        lblStatusMsg.Text = ViewState["INVALIDUSER"].ToString();
                        break;

                    case "2": // Invalid Password
                        CheckLoginAttempts(pintLoginAttempts, ref strIsLocked);
                        if (strIsLocked == "1")
                        {
                            lblStatusMsg.Text = ViewState["USERSUSPENDED"].ToString(); // User has been suspended due to more number of invalid login password attempts
                            LogoutSession();
                        }
                        else
                            lblStatusMsg.Text = ViewState["INVALIDUSER"].ToString();
                        break;

                    case "0": // Successful login
                        lbnStatus = UpdateBulkEsigInfo();
                        break;
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogPageException(strTrialName, ex);
            }
            finally
            {
                if (objLogin != null)
                {
                    objLogin = null;
                }
            }
            return lbnStatus;
        }

        #region Checking the number of Login attempts
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CheckLoginAttempts
        Description   : Method is used to check the number of login attempts made
        Author        : Giridharan Sivaraman
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private bool CheckLoginAttempts(int intAllowedAttempts, ref string strAttemptFailed)
        {
            int intLoginAttempted = 0;
            string strSQL = string.Empty;
            string strMsgSubject = string.Empty;
            string strMessageBody = string.Empty;
            string strResourceDesc = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconLogin = null;
            IDbTransaction dtrLogin = null;
            string strUTCDateTime = null;
            CoreLibrary.Login objCommonLogin = null;
            CoreLibrary.Mail objMail = null;
            strAttemptFailed = "0";
            try
            {
                DateTime strGMTDateTime = Convert.ToDateTime(CoreLibrary.TimeZoneUtility.GetUTC());
                objDBHelper = new DBHelper(strTrialName);
                dconLogin = objDBHelper.GetConnObject();
                dtrLogin = dconLogin.BeginTransaction();
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objCommonLogin = new CoreLibrary.Login();
                objMail = new CoreLibrary.Mail();


                strSQL = "SELECT ATTEMPTS FROM USERLOGINATTEMPTS WHERE LOGINID = '" + txtLoginID.Text.ToString().Trim() + "'";
                intLoginAttempted = Convert.ToInt32(objDBHelper.ExecuteScalar(strSQL));
                if (intLoginAttempted >= intAllowedAttempts)
                {
                    strSQL = "UPDATE CTUSER SET ISACTIVE = 0, LOCKED = 1 WHERE LOGINID = '" + txtLoginID.Text.ToString().Trim() + "'";
                    objDBHelper.ExecuteNonQuery(strSQL, dtrLogin);

                    strSQL = "DELETE FROM USERLOGINATTEMPTS WHERE LOGINID = '" + txtLoginID.Text.ToString().Trim() + "'";
                    objDBHelper.ExecuteNonQuery(strSQL, dtrLogin);
                    dtrLogin.Commit();
                    strAttemptFailed = "1";
                    strMsgSubject = ViewState["LOGINISSUSPENDED"].ToString().Replace("%%1%%", txtLoginID.Text.ToString());
                    strMessageBody = ViewState["USERLOGINSUSPENDED"].ToString().Replace("%%1%%", txtLoginID.Text.ToString());
                    objMail.SendMailFromCTForms("", strTrialName, txtLoginID.Text, "Admin", strMsgSubject, strMessageBody, Convert.ToString(strGMTDateTime));
                    return true;
                }
                else
                    return false;
            }
            catch (Exception ex)
            {
                dtrLogin.Rollback();
                AccLogHandler.LogPageException(strTrialName, ex);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconLogin != null)
                {
                    dconLogin = null;
                }
                if (dtrLogin != null)
                {
                    dtrLogin = null;
                }
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
                if (objMail != null)
                {
                    objMail = null;
                }
            }
        }
        #endregion

        #region LogoutSession
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : LogoutSession
        Description   : Method is used to clean the session info after logout
        Author        : Giridharan Sivaraman
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        private void LogoutSession()
        {
            string strLogMessage = string.Empty;
            string strResourceDesc = string.Empty;
            GlobalizationManager objGlobalization = null;
            EventNotifier objEventNotifier = null;
            CoreLibrary.Login objCommonLogin = null;
            try
            {
                string strUTCDateTime = TimeZoneUtility.GetUTC();
                objGlobalization = new GlobalizationManager();
                objEventNotifier = new EventNotifier();
                objCommonLogin = new CoreLibrary.Login();
                strLogMessage = objGlobalization.GetResourceLabel(strLanguage, "RES_AUDIT_USERLOGGEDOUT", ref strResourceDesc);
                objCommonLogin.DeleteSession(Session["TrialName"].ToString(), Session["LoginID"].ToString(), Session["SESSIONID"].ToString());
                objEventNotifier.LogNonCRFMessage(strTrialName, "Login", "S", strLoginID, strUTCDateTime, "Logout", "", strLogMessage, QueueName.AuditLogQueue);
            }
            catch (Exception exLogout)
            {
                AccLogHandler.LogMessage(strTrialName, exLogout.ToString());
                Server.Transfer("PortalError.aspx", false);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
            }
        }
        #endregion
    }
}