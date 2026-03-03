/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant Preferences Page
File Name : Preferences.aspx.cs
Type : User Interface
Description : This class is used to display the Preferences Page
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 06-Oct-2012
Last Modified on : 21-Nov-2013
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         06-Oct-2012     Trianz          Initial version   
1.1         09-Aug-2018     PY              CR2151
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.IO;
using Acceliant.GlobalizationHandler;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;

namespace Acceliant.Portal
{
    public partial class Preferences : System.Web.UI.Page
    {
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strSecretQuestionAnswer = string.Empty;
        public string strAlertEnterSecretAnswer1 = string.Empty;
        public string strAlertEnterSecretAnswer2 = string.Empty;
        public string strAlertInvalidProtocolNumber = string.Empty;
        public string strAlertInvalidSponsorName = string.Empty;
        string strSelectedTimeZone = string.Empty;
        int intUserRoleID = -1;
        public string strColor = string.Empty;
        public string strThemes = string.Empty;
        public string strColorThemes = string.Empty;
        public string strPrimaryColor = string.Empty;
        public string strClientID = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Convert.ToString(Session["Theme"]) == string.Empty)
            {
                Session["Theme"] = "Default";
            }

            Page.Theme = Convert.ToString(Session["Theme"]);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strColor = Session["COLOR"].ToString();
                strLoginID = Session["LoginID"].ToString();
                //  strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strClientID = Convert.ToString(Session["ClientID"]);
                GetUserRoleTheme();
                GetLayoutControlPrivilege();
                if (hinhLayoutControl.Value == "0")
                {
                    radQueriesShow.Enabled = false;
                    radQueriesHide.Enabled = false;
                    radInboxShow.Enabled = false;
                    radInboxHide.Enabled = false;
                    radSubjectsShow.Enabled = false;
                    radSubjectsHide.Enabled = false;
                }
                Localization();
                if (!IsPostBack)
                {
                    GetTimeZone();
                    GetSecretQuestions();
                    GetSecretQuestionFromConfigFile();
                    GetUserPreferences();
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }

        #region TimeZone
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTimeZone
        Description   : Method is used to get the Timezone list
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetTimeZone()
        {
            Common objCommon = null;
            try
            {
                objCommon = new Common();
                objCommon.FillTimeZoneInfo(strTrialName, strLanguage, ref cboTimeZone);
                cboTimeZone.SelectedValue = Session["USERTIMEZONE"].ToString().Trim();
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogException(strTrialName, exReource);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
        }
        #endregion

        #region GetLayoutControlPrivilege
        /*
      ----------------------------------------------------------------------------------------------
      Function Name : GetLayoutControlPrivilege
      Description   : Method is used to layout privilege
      Author        : R.SaravanaPerumal
      Arguments     : N/A
      Returns       : void
      ----------------------------------------------------------------------------------------------
      */
        public void GetLayoutControlPrivilege()
        {
            int intPrivilegeId = 1000;
            string strSQL = string.Empty;
            string strPrivilege = string.Empty;
            try
            {
                strPrivilege = Role.GetGlobalPrivilege(intUserRoleID, strClientID, intPrivilegeId);
                hinhLayoutControl.Value = strPrivilege;
            }
            catch (Exception exSecretQuestion)
            {
                AccLogHandler.LogException(strTrialName, exSecretQuestion);
            }

        }
        #endregion


        #region Localization
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : Method is used to get the localized string for globalization
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblReourceList = null;
            try
            {

                string[] arrstrResourceLabel = {"RES_LNK_PREFERENCES",
                                                "RES_LBL_TIMEZONE",
                                                "RES_LBL_SELECTLOCALTIMEZONE",
                                                "RES_BTN_SUBMIT",
                                                "RES_LBL_DEFAULTHOMEPAGELAYOUT",
                                                "RES_LNK_SHOW",
                                                "RES_LBL_RADIOHIDE",
                                                "RES_LBL_ALLOWUSERSTOCHANGELAYOUT",
                                                "RES_LBL_RADIOYES",
                                                "RES_LBL_RADIONO",
                                                "RES_BTN_SAVECHANGES",
                                                "RES_LBL_CANCEL",
                                                "RES_LBL_SECRETQA",
                                                "RES_LBL_SECRETQ1",
                                                "RES_LBL_SECRETA1",
                                                "RES_LBL_SECRETQ2",
                                                "RES_LBL_SECRETA2",
                                                "RES_MSG_UNABLETOSHOWPREFERENCECONTROLS",
                                                "RES_LBL_PREFERENCECONTROLS",
                                                "RES_LNK_QUERIES",
                                                "RES_LNK_SUBJECTS",
                                                "RES_LBL_SITE",
                                                "RES_MSG_ENTERSECRETANS1",
                                                "RES_MSG_ENTERSECRETANS2",
                                                "RES_LBL_THEMEHEADER",
                                                "RES_LBL_SELECTTHEME",
                                                "RES_AUDIT_FAILEDTOMODIFYUSERSETTINGS",
                                                // Theme
                                                "RES_LBL_COLORTHEMES",              
                                                "RES_LBL_THEMES",                   
                                                "RES_LBL_PRIMARYCOLOR",             
                                                "RES_LBL_RADIOYES",
                                                "RES_LBL_RADIONO",
                                                "RES_LBL_SCROLLABLETOP",
                                                "RES_LBL_RPTPROTOCOLNUMBER",
                                                "RES_LBL_RPTSPONSOR",
                                                "RES_MSG_ENRLSUB_INVALID",
                                                "RES_LBL_TRIALPROPERTY",
                                                "RES_LBL_TRIAL",
                                                "RES_LBL_PREFERIPM"
                                              };

                objGlobalization = new GlobalizationManager();
                dtblReourceList = new DataTable();
                dtblReourceList = objGlobalization.GetMultipleResourceLabels(strLanguage, arrstrResourceLabel);

                if (dtblReourceList.Rows.Count > 0)
                {
                    lblUserPreferences.Text = dtblReourceList.Rows[0][1].ToString();
                    lblTimeZoneHeader.Text = dtblReourceList.Rows[1][1].ToString();
                    lblTimeZone.Text = dtblReourceList.Rows[2][1].ToString();
                    lblDefaultHomePageLayout.Text = dtblReourceList.Rows[4][1].ToString();
                    radQueriesShow.Text = dtblReourceList.Rows[5][1].ToString();
                    radQueriesHide.Text = dtblReourceList.Rows[6][1].ToString();
                    radInboxShow.Text = dtblReourceList.Rows[5][1].ToString();
                    radInboxHide.Text = dtblReourceList.Rows[6][1].ToString();
                    radSubjectsShow.Text = dtblReourceList.Rows[5][1].ToString();
                    radSubjectsHide.Text = dtblReourceList.Rows[6][1].ToString();
                    cmdSaveChanges.Text = dtblReourceList.Rows[10][1].ToString();
                    cmdCancel.Text = dtblReourceList.Rows[11][1].ToString();
                    lblSecretQuestionAnswerHeader.Text = dtblReourceList.Rows[12][1].ToString();
                    lblSecretQuestion1.Text = dtblReourceList.Rows[13][1].ToString();
                    lblSecretAnswer1.Text = dtblReourceList.Rows[14][1].ToString();
                    lblSecretQuestion2.Text = dtblReourceList.Rows[15][1].ToString();
                    lblSecretAnswer2.Text = dtblReourceList.Rows[16][1].ToString();
                    lblQueries.Text = dtblReourceList.Rows[19][1].ToString();
                    lblInbox.Text = dtblReourceList.Rows[21][1].ToString();
                    lblSubjects.Text = dtblReourceList.Rows[20][1].ToString();
                    strAlertEnterSecretAnswer1 = dtblReourceList.Rows[22][1].ToString();
                    strAlertEnterSecretAnswer2 = dtblReourceList.Rows[23][1].ToString();
                    lblThemeHeader.Text = dtblReourceList.Rows[24][1].ToString();
                    lblSelectTheme.Text = dtblReourceList.Rows[25][1].ToString();
                    ViewState["FAILEDTOMODIFYUSERSETTINGS"] = dtblReourceList.Rows[26][1].ToString();
                    strColorThemes = dtblReourceList.Rows[27][1].ToString();
                    strThemes = dtblReourceList.Rows[28][1].ToString();
                    strPrimaryColor = dtblReourceList.Rows[29][1].ToString();
                    radScrollYes.Text = dtblReourceList.Rows[30][1].ToString();
                    radScrollNo.Text = dtblReourceList.Rows[31][1].ToString();
                    lblScroll.Text = dtblReourceList.Rows[32][1].ToString();
                    // lblProtocol.Text = dtblReourceList.Rows[33][1].ToString();
                    //  lblSponser.Text = dtblReourceList.Rows[34][1].ToString();
                    strAlertInvalidProtocolNumber = dtblReourceList.Rows[33][1].ToString() + " " + dtblReourceList.Rows[35][1].ToString();
                    strAlertInvalidSponsorName = dtblReourceList.Rows[34][1].ToString() + " " + dtblReourceList.Rows[35][1].ToString();
                    //  lblTrialTypeHeader.Text = dtblReourceList.Rows[36][1].ToString();
                    // lblTrialType.Text = dtblReourceList.Rows[37][1].ToString();
                    lblIPM.Text = dtblReourceList.Rows[38][1].ToString();
                    radIPMShow.Text = dtblReourceList.Rows[5][1].ToString();
                    radIPMHide.Text = dtblReourceList.Rows[6][1].ToString();
                }
            }
            catch (Exception exReource)
            {
                AccLogHandler.LogException(strTrialName, exReource);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblReourceList != null)
                {
                    dtblReourceList.Dispose();
                }
            }
        }
        #endregion

        #region Get Configuration Information
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestionFromConfigFile
        Description   : Method is used to get the Secret Questions from Configuration file
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetSecretQuestionFromConfigFile()
        {
            Common objCommon = null;
            try
            {
                objCommon = new Common();
                string[] strarrSecQtn = new string[2];
                string[] strarrIndex = new string[2];
                string[] strarrAnswerIndex = new string[2];
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                XmlNodeList xmlnodeSecretQuestion1 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem1");
                XmlNodeList xmlnodeSecretQuestion2 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem2");
                XmlNodeList xmlnodeThemes = xmlConfigFile.GetElementsByTagName("theme");
                int index1 = 0;
                if (strSecretQuestionAnswer != "~" && strSecretQuestionAnswer != "")
                {
                    strarrSecQtn = strSecretQuestionAnswer.Split('~');
                    strarrIndex = strarrSecQtn[0].ToString().Split('|');
                    strarrAnswerIndex = strarrSecQtn[1].ToString().Split('|');
                }
                foreach (XmlNode xn in xmlnodeSecretQuestion1)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    cboSecretQuestion1.Items.Add(arrTest[1].ToString());
                    cboSecretQuestion1.Items[index1].Value = arrTest[0].ToString();
                    index1++;
                }
                index1 = 0;
                foreach (XmlNode xn in xmlnodeSecretQuestion2)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    cboSecretQuestion2.Items.Add(arrTest[1].ToString());
                    cboSecretQuestion2.Items[index1].Value = arrTest[0].ToString();
                    index1++;
                }
                index1 = 0;
                cboSecretQuestion1.SelectedIndex = Convert.ToInt32(Convert.ToInt32(strarrIndex[0]) - 1);
                hinhSecretQuestion1.Value = cboSecretQuestion1.SelectedValue;
                cboSecretQuestion2.SelectedIndex = Convert.ToInt32(Convert.ToInt32(strarrIndex[1]) - 1);
                hinhSecretQuestion2.Value = cboSecretQuestion2.SelectedValue;
                if (strSecretQuestionAnswer != "~" && strSecretQuestionAnswer != "")
                {
                    txtSecretAnswer1.Text = strarrAnswerIndex[0];
                    txtSecretAnswer2.Text = strarrAnswerIndex[1];
                }
            }
            catch (Exception exLogin)
            {
                AccLogHandler.LogException(strTrialName, exLogin);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
        }
        #endregion

        #region Get the secret questions and answers
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestions
        Description   : Method is used to get the Secret Questions and Answers from DB
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetSecretQuestions()
        {
            string strSQL = string.Empty;
            CoreLibrary.Login objLogin = null;
            try
            {
                objLogin = new CoreLibrary.Login();
                strSecretQuestionAnswer = objLogin.GetUserPrefSeqQtns(strTrialName, strLoginID.ToString());
            }
            catch (Exception exSecretQuestion)
            {
                AccLogHandler.LogException(strTrialName, exSecretQuestion);
            }
            finally
            {
                if (objLogin != null)
                {
                    objLogin = null;
                }
            }
        }
        #endregion

        #region Get user role and theme
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserRoleTheme
        Description   : Method is used to get the user role and  theme from DB
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetUserRoleTheme()
        {
            string strSQL = string.Empty;
            string strResult = string.Empty;
            User objUser = null;
            DataTable dtblUser = null;
            try
            {
                objUser = new User();
                dtblUser = objUser.GetGlobalUserInfo(strLoginID, strClientID);
                if (dtblUser.Rows.Count > 0)
                {
                    Session["COLOR"] = Convert.ToString(dtblUser.Rows[0]["USERTHEME"]);
                    intUserRoleID = Convert.ToInt32(dtblUser.Rows[0]["ROLEID"].ToString());
                    Session["USERTIMEZONE"] = dtblUser.Rows[0]["TIMEZONE"].ToString();
                    Session["ALLOWSCROLL"] = dtblUser.Rows[0]["ALLOWSCROLL"].ToString();

                }
            }
            catch (Exception exSecretQuestion)
            {
                AccLogHandler.LogException(strTrialName, exSecretQuestion);
            }
            finally
            {
                if (objUser != null)
                {
                    objUser = null;
                }
                if (dtblUser != null)
                {
                    dtblUser.Dispose();
                }
            }
        }
        #endregion


        #region Get the Sponsor Name and Protocol Number
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSponsorandProtocol
        Description   : Method is used to get the Secret Questions and Answers from DB
        Author        : Gowrishankar S
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetSponsorandProtocol()
        {
            string strSQL = string.Empty;
            CoreLibrary.CTAdmin objCTAdmin = null;
            string lstrSponsorName = string.Empty;
            string lstrProtocolNo = string.Empty;
            string lstrTrialType = string.Empty;
            try
            {
                objCTAdmin = new CoreLibrary.CTAdmin();
                objCTAdmin.GetSponsorandProtocol(strTrialName, ref lstrSponsorName, ref lstrProtocolNo);
                // txtSponser.Text = lstrSponsorName;
                // txtProtocol.Text = lstrProtocolNo;
                //lblTrialTypeValue.Text = objCTAdmin.GetTrialType(strTrialName);
            }
            catch (Exception exSecretQuestion)
            {
                AccLogHandler.LogException(strTrialName, exSecretQuestion);
            }
        }
        #endregion

        protected void cboTimeZone_SelectedIndexChanged(object sender, EventArgs e)
        {
            strSelectedTimeZone = cboTimeZone.SelectedValue;
        }

        protected void cboSecretQuestion1_SelectedIndexChanged(object sender, EventArgs e)
        {
            hinhSecretQuestion1.Value = cboSecretQuestion1.SelectedValue;
        }

        protected void cboSecretQuestion2_SelectedIndexChanged(object sender, EventArgs e)
        {
            hinhSecretQuestion2.Value = cboSecretQuestion2.SelectedValue;
        }

        #region Get user preferences for pagelayout
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserPreferences()
        Description   : Method is used to get the Uer Preferences from DB
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetUserPreferences()
        {
            string strSQL = string.Empty;
            int intQueriesFlag = 0;
            int intInboxFlag = 0;
            int intSubjectsFlag = 0;
            int intIPMFlag = 0;
            DBHelper objDBHelper = null;
            DataTable dtblUserLayout = null;
            try
            {
                objDBHelper = new DBHelper();
                dtblUserLayout = new DataTable();
                strSQL = "SELECT RESOURCEID,RESOURCENAME FROM USERPAGELAYOUT WHERE LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                dtblUserLayout = objDBHelper.FillDataTable(strSQL);

                if (dtblUserLayout.Rows.Count > 0)
                {
                    foreach (DataRow drowResource in dtblUserLayout.Rows)
                    {
                        if (drowResource["RESOURCENAME"].ToString() == "Queries" && intQueriesFlag == 0)
                        {
                            radQueriesShow.Checked = true;
                            radQueriesHide.Checked = false;
                            intQueriesFlag = 1;
                        }
                        else
                        {
                            if (intQueriesFlag == 0)
                                radQueriesHide.Checked = true;
                        }

                        if (drowResource["RESOURCENAME"].ToString() == "Sites" && intInboxFlag == 0)
                        {
                            radInboxShow.Checked = true;
                            radInboxHide.Checked = false;
                            intInboxFlag = 1;
                        }
                        else
                        {
                            if (intInboxFlag == 0)
                                radInboxHide.Checked = true;
                        }
                        if (drowResource["RESOURCENAME"].ToString() == "Subjects" && intSubjectsFlag == 0)
                        {
                            radSubjectsShow.Checked = true;
                            radSubjectsHide.Checked = false;
                            intSubjectsFlag = 1;
                        }
                        else
                        {
                            if (intSubjectsFlag == 0)
                                radSubjectsHide.Checked = true;
                        }
                        if (drowResource["RESOURCENAME"].ToString() == "IPM" && intIPMFlag == 0)
                        {
                            radIPMShow.Checked = true;
                            radIPMHide.Checked = false;
                            intIPMFlag = 1;
                        }
                        else
                        {
                            if (intIPMFlag == 0)
                                radIPMHide.Checked = true;
                        }
                    }
                }
                if (Convert.ToString(Session["ALLOWSCROLL"]) == "Y")
                    radScrollYes.Checked = true;
                else
                    radScrollNo.Checked = true;
            }
            catch (Exception exSecretQuestion)
            {
                AccLogHandler.LogException(strTrialName, exSecretQuestion);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dtblUserLayout != null)
                {
                    dtblUserLayout.Dispose();
                }
            }
        }
        #endregion

        #region SaveUserPageLayout
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SaveUserPageLayout
        Description   : Method is used to update the save user page layout 
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : bool
        ----------------------------------------------------------------------------------------------
        */
        public bool SaveUserPageLayout()
        {
            DBHelper objDBHelper = null;
            IDbConnection dconPreferences = null;
            IDbTransaction dtrPreferences = null;
            DataTable dtblPreferences = null;
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = null;
            string strSQL = string.Empty;
            string strQueriesShow = "0";
            string strSitesShow = "0";
            string strSubjectsShow = "0";
            string strIPMShow = "0";
            int intExecuteResult = 0;
            strSelectedTimeZone = cboTimeZone.SelectedValue;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper();
                dconPreferences = objDBHelper.GetConnObject();
                dtrPreferences = dconPreferences.BeginTransaction();
                objEventNotifier = new EventNotifier();

                strSQL = "SELECT RESOURCEID,RESOURCENAME,SHOW FROM DEFAULTPAGELAYOUT WHERE SHOWINPREFERENCES = 1 ORDER BY RESOURCEID";
                dtblPreferences = objDBHelper.FillDataTable(strSQL);

                strSQL = "DELETE FROM USERPAGELAYOUT WHERE  RESOURCEID > 2 AND LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                intExecuteResult = objDBHelper.ExecuteNonQuery(strSQL, dtrPreferences);

                if (radQueriesShow.Checked == true)
                    strQueriesShow = "1";
                if (radInboxShow.Checked == true)
                    strSitesShow = "1";
                if (radSubjectsShow.Checked == true)
                    strSubjectsShow = "1";
                if (radIPMShow.Checked == true)
                    strIPMShow = "1";
                foreach (DataRow drowResource in dtblPreferences.Rows)
                {
                    if (drowResource["RESOURCENAME"].ToString() == "Queries")
                        drowResource["SHOW"] = strQueriesShow;
                    if (drowResource["RESOURCENAME"].ToString() == "Sites")
                        drowResource["SHOW"] = strSitesShow;
                    if (drowResource["RESOURCENAME"].ToString() == "Subjects")
                        drowResource["SHOW"] = strSubjectsShow;
                    if (drowResource["RESOURCENAME"].ToString() == "IPM")
                        drowResource["SHOW"] = strIPMShow;
                }
                dtblPreferences.AcceptChanges();

                foreach (DataRow drowFinalValue in dtblPreferences.Rows)
                {
                    if (drowFinalValue["SHOW"].ToString() == "1")
                    {
                        strSQL = "INSERT INTO USERPAGELAYOUT (LOGINID,RESOURCEID,RESOURCENAME,CLIENTID) VALUES ('" + strLoginID + "','" + drowFinalValue["RESOURCEID"].ToString() + "','" + drowFinalValue["RESOURCENAME"].ToString() + "'," + strClientID + ")";
                        intExecuteResult = objDBHelper.ExecuteNonQuery(strSQL, dtrPreferences);
                    }
                }

                // Update Secret Question and Answer
                string strSelectedColor = string.Empty;
                string strAllowScroll = string.Empty;
                if (hinhSelectedColor.Value != "")
                {
                    strSelectedColor = hinhSelectedColor.Value;
                }
                else
                {
                    strSelectedColor = Session["COLOR"].ToString();
                }
                if (radScrollYes.Checked)
                {
                    strAllowScroll = "Y";
                    Session["ALLOWSCROLL"] = "scroll";
                }
                else
                {
                    strAllowScroll = "N";
                    Session["ALLOWSCROLL"] = "noscroll";
                }

                if (txtSecretAnswer1.Text != string.Empty && txtSecretAnswer2.Text != string.Empty)
                    strSQL = "UPDATE CTUSER SET SEQQTNID = '" + hinhSecretQuestion1.Value + "',SEQQTNID2 ='" + hinhSecretQuestion2.Value + "', SEQANS = '" + txtSecretAnswer1.Text + "',SEQANS2='" + txtSecretAnswer2.Text + "',USERTHEME = '" + strSelectedColor + "', TIMEZONE = '" + strSelectedTimeZone + "', ALLOWSCROLL = '" + strAllowScroll + "' WHERE LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                else if (txtSecretAnswer1.Text != string.Empty)
                    strSQL = "UPDATE CTUSER SET SEQQTNID = '" + hinhSecretQuestion1.Value + "',SEQQTNID2 ='" + hinhSecretQuestion2.Value + "', SEQANS = '" + txtSecretAnswer1.Text + "',USERTHEME = '" + strSelectedColor + "', TIMEZONE = '" + strSelectedTimeZone + "', ALLOWSCROLL = '" + strAllowScroll + "' WHERE LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                else if (txtSecretAnswer2.Text != string.Empty)
                    strSQL = "UPDATE CTUSER SET SEQQTNID = '" + hinhSecretQuestion1.Value + "',SEQQTNID2 ='" + hinhSecretQuestion2.Value + "', SEQANS2='" + txtSecretAnswer2.Text + "',USERTHEME = '" + strSelectedColor + "', TIMEZONE = '" + strSelectedTimeZone + "', ALLOWSCROLL = '" + strAllowScroll + "' WHERE LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                else
                    strSQL = "UPDATE CTUSER SET SEQQTNID = '" + hinhSecretQuestion1.Value + "',SEQQTNID2 ='" + hinhSecretQuestion2.Value + "', USERTHEME = '" + strSelectedColor + "', TIMEZONE = '" + strSelectedTimeZone + "', ALLOWSCROLL = '" + strAllowScroll + "' WHERE LOGINID = '" + strLoginID + "' AND CLIENTID=" + strClientID + "";
                intExecuteResult = objDBHelper.ExecuteNonQuery(strSQL, dtrPreferences);

                //Update TimeZone in all the trials for this User
                DataTable ldtblUsersTrial = new DataTable();
                strSQL = string.Empty;
                strSQL = "SELECT TRIALNAME FROM CTTRIALUSERS,CTTRIALS WHERE CTTRIALUSERS.TRIALID=CTTRIALS.TRIALID AND LOGINID='" + strLoginID + "' AND CLIENTID=" + strClientID + " AND CTTRIALUSERS.STATUS=1";
                ldtblUsersTrial = objDBHelper.FillDataTable(strSQL);
                if (ldtblUsersTrial.Rows.Count > 0)
                {
                    for (int i = 0; i < ldtblUsersTrial.Rows.Count; i++)
                    {
                        DBHelper objDBHelperTrial = new DBHelper(Convert.ToString(ldtblUsersTrial.Rows[i]["TRIALNAME"]));
                        IDbConnection ldconUpdateUserInTrials = null;
                        IDbTransaction ldtrUpdateUserInTrials = null;
                        ldconUpdateUserInTrials = objDBHelperTrial.GetConnObject();
                        ldtrUpdateUserInTrials = ldconUpdateUserInTrials.BeginTransaction();
                        strSQL = string.Empty;
                        strSQL = "UPDATE CTUSER SET TIMEZONE='" + strSelectedTimeZone + "' WHERE LOGINID = '" + strLoginID + "'";
                        objDBHelperTrial.ExecuteNonQuery(strSQL, ldtrUpdateUserInTrials);
                        ldtrUpdateUserInTrials.Commit();
                        ldtrUpdateUserInTrials.Dispose();
                    }

                }
                dtrPreferences.Commit();
                return true;
            }
            catch (Exception exSecretQuestion)
            {
                dtrPreferences.Rollback();
                objEventNotifier.LogNonCRFMessage("CTADMIN", "CTMS_" + strClientID, "F", strLoginID, strUTCDateTime, "MODIFY", Common.CheckDeviceType(), ViewState["FAILEDTOMODIFYUSERSETTINGS"].ToString(), QueueName.AuditLogQueue);
                AccLogHandler.LogException(strClientID, exSecretQuestion);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconPreferences != null)
                {
                    dconPreferences = null;
                }
                if (dtrPreferences != null)
                {
                    dtrPreferences = null;
                }
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (dtblPreferences != null)
                {
                    dtblPreferences.Dispose();
                }
            }
        }
        #endregion

        protected void cmdSaveChanges_Click(object sender, EventArgs e)
        {
            bool blnPageLayout = false;
            try
            {
                blnPageLayout = SaveUserPageLayout();
                if (blnPageLayout == true)
                {
                    if (hinhSelectedColor.Value != "")
                    {
                        Session["COLOR"] = hinhSelectedColor.Value;
                    }
                    else
                    {
                        Session["COLOR"] = strColor;
                    }
                }
            }
            catch (Exception exResource)
            {
                AccLogHandler.LogException(strTrialName, exResource);
            }
            finally
            {
                if (blnPageLayout == true)
                    Server.Transfer("../TrialManagement/DashBoard.aspx", false);
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("../TrialManagement/DashBoard.aspx", false);
        }
    }
}