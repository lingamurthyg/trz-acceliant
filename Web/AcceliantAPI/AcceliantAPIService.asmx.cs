/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : AcceliantWebservice
Module Name : Webservice
File Name : Service1.asmx.cs
Type : Service Class
Description : 
Author : MOHAMMED KABIR REBAI 
Copyright : Trianz
Current Version : 0.00
Created on : 21-APRIL-2015
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.Services;
using System.Web.Script.Services;
using System.IO;
using System.Data;
using System.Text;
using System.Xml;
using System.Data.SqlClient;
using System.Collections;
using Acceliant.CoreLibrary;
using Acceliant.DataHandler;
using Acceliant.EventHandler;
using System.Web.Routing;
using Acceliant.GlobalizationHandler;
using System.ComponentModel;
using System.Text.RegularExpressions;
using System.Drawing;
using System.Web.UI.WebControls;
using System.Diagnostics;
using Acceliant.Export;
using Acceliant.LogHandler;

namespace AcceliantAPI
{
    /// <summary>
    /// Summary description for Service1
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    [System.Web.Script.Services.ScriptService]
    
    public class AcceliantAPIService : System.Web.Services.WebService
    {
        public DataTable mdtblQueryStatus = null;
        public string mstrOracle = "ORACLE";
        public string mstrSqlServer = "SQLSERVER";
        public string mstrSecretQuestionAnswer = string.Empty;
        public string strErrorMsg = string.Empty;
        # region ValidateUserLogin

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : ValidateUserLogin       
                      Description   : To Validate the User details
                      Author        : Bhavya D
                      Arguments     :  pstrTrialName,pstrLoginId,pstrPassword,pstrExist, pstrLanguage     
                      Returns       : String
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public ValidateUser ValidateUserLogin(string pstrTrialName, string pstrLoginId, string pstrClientID, string pstrPassword, string pstrExist, string pstrLanguage)
        {
            ValidateUser objValidUser = new ValidateUser();
            try
            {
                string lstrFlag = string.Empty;
                int lintLoginAttempts = 0;
                int lintPwdWarningDays = 0; 
                int lintSession = 0;
                string lstrRedirectUrl = string.Empty;
                bool lblnValUsrPwd = false;
                string lstrLMSStatus = string.Empty;
                string lstrSessionID = string.Empty;
                string lstrLMSPassStatus = string.Empty;
                XmlDocument xmlConfigFile = new XmlDocument();

                Acceliant.CoreLibrary.Login objCommonLogin = new Acceliant.CoreLibrary.Login();
                Acceliant.CoreLibrary.Common objCommon = new Acceliant.CoreLibrary.Common();
                objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                XmlNodeList xmlnodeLMSStatus = xmlConfigFile.GetElementsByTagName("active");
                if (xmlnodeLMSStatus != null)
                    lstrLMSStatus = xmlnodeLMSStatus[0].InnerText.ToUpper();

                lblnValUsrPwd = objCommonLogin.ValidateUserNameAndPassword(pstrTrialName, pstrLoginId, pstrClientID, pstrPassword, Convert.ToString(pstrExist), lstrLMSStatus, ref lstrFlag, ref lintLoginAttempts, ref lintPwdWarningDays, ref lintSession, ref lstrRedirectUrl, ref lstrLMSPassStatus);

                if (lblnValUsrPwd)
                {

                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable = string.Empty;
                    string strResourceDesc = "";
                    strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_LOGINSUCCESS", ref strResourceDesc);

                    objValidUser.Status = "Success";
                    objValidUser.Message = strLable;

                    //objValidUser.Message = "Logged in Successfully";
                    objValidUser.Flag = lstrFlag;
                    objValidUser.LoginAttempts = lintLoginAttempts;
                    objValidUser.PwdWarningDays = lintPwdWarningDays;
                    objValidUser.Session = lintSession;
                    objValidUser.RedirectUrl = lstrRedirectUrl;
                    objValidUser.LMSPassStatus = lstrLMSPassStatus;
                    CreateSession(pstrClientID, pstrLoginId, ref lstrSessionID);
                    objValidUser.SessionId = lstrSessionID;
                }
                else
                {

                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable = string.Empty;
                    string strResourceDesc = "";

                    if (lstrFlag == "1")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ENTERVALIDEMAILID", ref strResourceDesc);
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;
                    }
                    else if (lstrFlag == "2")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ENTERVALIDPASSWORD", ref strResourceDesc);
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;
                    }
                    else if (lstrFlag == "3")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ACCOUNTNOTVALID", ref strResourceDesc);
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;
                    }
                    else if (lstrFlag == "4")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_LOGINIDDELETED", ref strResourceDesc);
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;

                    }
                    else if (lstrFlag == "5")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ACCOUNTNOTVALID", ref strResourceDesc);
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;
                    }
                    else if (lstrFlag == "6")
                    {
                        objValidUser.Status = "Success";
                    }
                    else if (lstrFlag == "7")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_PWDEXPIREDCHANGENOW", ref strResourceDesc);
                        CreateSession(pstrClientID, pstrLoginId, ref lstrSessionID);
                        objValidUser.SessionId = lstrSessionID;
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;
                    }
                    else if (lstrFlag == "8")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_PWDEXPIREDCHANGENOW", ref strResourceDesc);
                        CreateSession(pstrClientID, pstrLoginId, ref lstrSessionID);
                        objValidUser.SessionId = lstrSessionID;
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;
                    }
                    else if (lstrFlag == "9")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_PWDEXPIRYDAYSCHANGEPWD", ref strResourceDesc);
                        CreateSession(pstrClientID, pstrLoginId, ref lstrSessionID);
                        objValidUser.SessionId = lstrSessionID;
                        objValidUser.Status = "Success";
                        objValidUser.Message = strLable + "$$" + lintPwdWarningDays;
                        // objValidUser.Message = "Warning to change password";
                    }
                    else if (lstrFlag == "10")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS", ref strResourceDesc);
                        strLable = strLable.Replace("%%1%%", pstrLoginId);
                        objValidUser.Status = "Failed";
                        objValidUser.Message = strLable;
                    }
                    objValidUser.Flag = lstrFlag;
                    objValidUser.LoginAttempts = lintLoginAttempts;
                    objValidUser.PwdWarningDays = lintPwdWarningDays;
                    objValidUser.Session = lintSession;
                    objValidUser.RedirectUrl = lstrRedirectUrl;
                }
            }
            catch (Exception exValidateUserLogin)
            {
                WriteLogMessage(exValidateUserLogin.Message);
                CreateLog(pstrTrialName, "ValidateUserLogin", exValidateUserLogin.StackTrace);
            }
            return objValidUser;
        }

        #endregion

        # region UserInformation

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : UserInformation       
                      Description   : To Get the User Info details
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     :  pstrTrialName,pstrLoginId     
                      Returns       : String
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public UserInfo UserInformation(string pstrClientId, string pstrLoginId)
        {
            UserInfo objUserInfo = new UserInfo();
            string lstrTimeZone = string.Empty;
            string lstrGetTimeZone = string.Empty;
            string lstrTimeToDisp = string.Empty;
            string lstrUserTimeZone = string.Empty;
            DataTable ldtblUserInfo = null;
            try
            {
                Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
                ldtblUserInfo = objCommonUser.GetGlobalUserInfo(pstrLoginId, pstrClientId);
                if (ldtblUserInfo != null)
                {
                    for (var i = 0; i < ldtblUserInfo.Rows.Count; i++)
                    {
                        objUserInfo.FirstName = Convert.ToString(ldtblUserInfo.Rows[i]["FIRSTNAME"]);
                        objUserInfo.LastName = Convert.ToString(ldtblUserInfo.Rows[i]["LASTNAME"]);
                        objUserInfo.RoleId = Convert.ToString(ldtblUserInfo.Rows[i]["ROLEID"]);
                        objUserInfo.RoleName = Convert.ToString(ldtblUserInfo.Rows[i]["ROLENAME"]);
                        lstrTimeZone = Convert.ToString(ldtblUserInfo.Rows[i]["TIMEZONE"]);
                        objUserInfo.TimeZone = lstrTimeZone;
                        string strGetTimeZone = Acceliant.CoreLibrary.TimeZoneUtility.GetUserTimeZone(lstrTimeZone);
                        string strAllTimeZoneDetails = Acceliant.CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strGetTimeZone);
                        string[] strarrDate = strAllTimeZoneDetails.Split('|');
                        if (strarrDate.Length > 0)
                        {
                            objUserInfo.TimeDiff = strarrDate[1];
                            objUserInfo.UserTime = strarrDate[0] + " " + lstrTimeZone;
                        }

                    }
                }
            }
            catch (Exception exUserInformation)
            {
                WriteLogMessage(exUserInformation.Message);
                CreateLog("CTMSADMIN", "UserInformation", exUserInformation.StackTrace);
            }
            return objUserInfo;
        }

        #endregion


        # region VersionInformation

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : VersionInformation       
                      Description   : To Get the Trail  Version Details
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     :  NA   
                      Returns       : String
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public VersionInfo VersionInformation()
        {
            Acceliant.CoreLibrary.Common objCommon = new Acceliant.CoreLibrary.Common();
            VersionInfo objVersionInfo = new VersionInfo();
            try
            {
                objVersionInfo.Version = objCommon.GetVersionDetails();
            }
            catch (Exception exVersionInformation)
            {
                WriteLogMessage(exVersionInformation.Message);
            }
            return objVersionInfo;
        }

        #endregion

        #region Get the Trial Type
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialType
        Description   : Method is used to get the trial type
        Author        : D. Bhavya
        Arguments     : pstrTrialName
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public strSingleOutput GetTrialType(string pstrTrialName)
        {
            int intTrialID = -1;
            DBHelper objDBHelper = null;
            CTAdmin objCTAdmin = null;
            strSingleOutput objTrialType = new strSingleOutput();
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                objCTAdmin = new CTAdmin();
                intTrialID = objCTAdmin.GetTrialID(pstrTrialName);
                objTrialType.strOutput = objCTAdmin.GetTrialTypeForMobile(pstrTrialName);
            }
            catch (Exception exTrialID)
            {
                WriteLogMessage(exTrialID.Message);
                CreateLog(pstrTrialName, "GetTrialType", exTrialID.StackTrace);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }
            return objTrialType;
        }
        #endregion

        # region PortalProcess

        /*--------------------------------------------------------------------------------------------------------------------------
                    Function Name : PortalProcess       
                    Description   : To Get the Portal  Process  Count
                    Author        : MOHAMMED KABIR REBAI 
                    Arguments     :  pstrLoginId,   pstrTrialName,strSubjectType
                    Returns       : List
     -------------------------------------------------------------------------------------------------------------------------------- 
     */

        [WebMethod]
        public List<DashBoardAllProcess> PortalProcess(string pstrTrialName, string pstrLoginID, string pstrSubjectType)
        {
            List<DashBoardAllProcess> llstAllDashBoardAllProcess = new List<DashBoardAllProcess>();
            DataTable ldtblQueryStatus = new DataTable();
            DataTable ldtblSubjectStatus = new DataTable();
            DataTable ldtblSiteStatus = new DataTable();
            Int32 lintUnreadMessagesCount = 0;
            try
            {
                Acceliant.CoreLibrary.DashBoard objCommonDashBoard = new Acceliant.CoreLibrary.DashBoard();

                objCommonDashBoard.GetPersonalizedSummaryForQueries(pstrTrialName, pstrLoginID, ref ldtblQueryStatus);

                SubjectStatus objSubject = null;
                QueryStatus objQuery = null;
                SiteStatus objSite = null;
                MessagaCount objUnreadMessage = null;
                if (ldtblQueryStatus.Rows.Count > 0)
                {
                    objQuery = new QueryStatus { QueryReview = Convert.ToString(ldtblQueryStatus.Rows[0]["NEWQRY"]), QueryToAnswer = Convert.ToString(ldtblQueryStatus.Rows[0]["PENDQRY"]), QueryToApprove = Convert.ToString(ldtblQueryStatus.Rows[0]["UPDQRY"]), QueryToCommit = Convert.ToString(ldtblQueryStatus.Rows[0]["RESQRY"]), QueryToPrint = Convert.ToString(ldtblQueryStatus.Rows[0]["PRNQRY"]), QueryToQC = Convert.ToString(ldtblQueryStatus.Rows[0]["QCQRY"]) };
                }

                objCommonDashBoard.GetSiteStatus(pstrTrialName, ref ldtblSiteStatus);

                if (ldtblSiteStatus.Rows.Count > 0)
                {
                    objSite = new SiteStatus { SiteActive = Convert.ToString(ldtblSiteStatus.Rows[0]["ACTIVE"]), SiteClosed = Convert.ToString(ldtblSiteStatus.Rows[0]["SITECLOSED"]), SiteEnrollment = Convert.ToString(ldtblSiteStatus.Rows[0]["ENROLLMENTCLOSED"]), SiteOpen = Convert.ToString(ldtblSiteStatus.Rows[0]["SITEOPEN"]) };
                }


                if (pstrSubjectType == "E")
                {

                    objCommonDashBoard.GetPersonalizedSummaryForSubjectStatus(pstrTrialName, pstrSubjectType, pstrLoginID, ref ldtblSubjectStatus);


                    if (ldtblSubjectStatus.Rows.Count > 0)
                    {
                        objSubject = new SubjectStatus { SubjectEdcScreening = Convert.ToString(ldtblSubjectStatus.Rows[0]["SCREENING"]), SubjectEdcScreenFailure = Convert.ToString(ldtblSubjectStatus.Rows[0]["SCREENFAILURE"]), SubjectEdcEnrolled = Convert.ToString(ldtblSubjectStatus.Rows[0]["ENROLLED"]), SubjectEDCCompletedSubject = Convert.ToString(ldtblSubjectStatus.Rows[0]["Completed"]), SubjectEdcSignatureRequired = Convert.ToString(ldtblSubjectStatus.Rows[0]["SIGNATUREREQUIRED"]), SubjectEdcSigned = Convert.ToString(ldtblSubjectStatus.Rows[0]["SIGNED"]), SubjectEdcVisitReminder = Convert.ToString(ldtblSubjectStatus.Rows[0]["VISITREMINDER"]) };
                    }
                }

                else
                {

                    objCommonDashBoard.GetPersonalizedSummaryForSubjectStatus(pstrTrialName, "E", pstrLoginID, ref ldtblSubjectStatus);
                    if (ldtblSubjectStatus.Rows.Count > 0)
                    {
                        objSubject = new SubjectStatus { SubjectEdcScreening = Convert.ToString(ldtblSubjectStatus.Rows[0]["SCREENING"]), SubjectEdcScreenFailure = Convert.ToString(ldtblSubjectStatus.Rows[0]["SCREENFAILURE"]), SubjectEdcEnrolled = Convert.ToString(ldtblSubjectStatus.Rows[0]["ENROLLED"]), SubjectEDCCompletedSubject = Convert.ToString(ldtblSubjectStatus.Rows[0]["Completed"]), SubjectEdcSignatureRequired = Convert.ToString(ldtblSubjectStatus.Rows[0]["SIGNATUREREQUIRED"]), SubjectEdcSigned = Convert.ToString(ldtblSubjectStatus.Rows[0]["SIGNED"]), SubjectEdcVisitReminder = Convert.ToString(ldtblSubjectStatus.Rows[0]["VISITREMINDER"]) };
                        objCommonDashBoard.GetPersonalizedSummaryForSubjectStatus(pstrTrialName, "P", pstrLoginID, ref ldtblSubjectStatus);
                        if (ldtblSubjectStatus.Rows.Count > 0)
                        {
                            objSubject.SubjectPaperEnrolled = Convert.ToString(ldtblSubjectStatus.Rows[0]["ENROLLED"]);
                            objSubject.SubjectPaperCompleted = Convert.ToString(ldtblSubjectStatus.Rows[0]["Completed"]);
                        }
                    }
                }
                objCommonDashBoard.GetPersonalizedSummaryForMail(pstrLoginID, pstrTrialName, ref lintUnreadMessagesCount);
                objUnreadMessage = new MessagaCount { UnreadMessage = Convert.ToString(lintUnreadMessagesCount) };

                llstAllDashBoardAllProcess.Add(new DashBoardAllProcess { SiteStatus = new List<SiteStatus> { objSite }, QueryStatus = new List<QueryStatus> { objQuery }, SubjectStatus = new List<SubjectStatus> { objSubject }, MessagaCount = new List<MessagaCount> { objUnreadMessage } });

            }
            catch (Exception exPortalProcess)
            {
                WriteLogMessage(exPortalProcess.Message);
                CreateLog(pstrTrialName, "PortalProcess", exPortalProcess.StackTrace);
            }
            return llstAllDashBoardAllProcess;
        }

        #endregion

        #region GetSiteList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetSiteList       
                  Description   : To Get All Site List
                  Author        : MOHAMMED KABIR REBAI 
                  Arguments     :  pstrTrialName,pstrLoginId,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<Site> GetSiteList(string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition, string pstrSortExpression, string pstrSiteIdentifierWhere, string pstrStatusWhere, string pstrSiteNameWhere, string pstrSiteTypeWhere, string pstrVersionWhere, string pstrInvNameWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblSites = null;
            Site objSiteList = new Site();
            List<Site> llstAllSiteList = new List<Site>();
            Int32 lintTotalCount = 0;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrSiteIdentifierWhere != string.Empty)
                {
                    pstrSiteIdentifierWhere = pstrSiteIdentifierWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITEIDENTIFIER) like lower('" + pstrSiteIdentifierWhere + "') ";
                }
                if (pstrSiteNameWhere != string.Empty)
                {
                    pstrSiteNameWhere = pstrSiteNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITENAME) like lower('" + pstrSiteNameWhere + "') ";
                }
                if (pstrSiteTypeWhere != string.Empty)
                {
                    pstrSiteTypeWhere = pstrSiteTypeWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITETYPE) like lower('" + pstrSiteTypeWhere + "') ";
                }
                if (pstrInvNameWhere != string.Empty)
                {
                    pstrInvNameWhere = pstrInvNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(INVNAME) like lower('" + pstrInvNameWhere + "') ";
                }
                if (pstrVersionWhere != "")
                {
                    if (pstrVersionWhere == "x")
                    {
                        pstrVersionWhere = pstrVersionWhere.Replace('*', '%');
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and ( SITECRFVERSION IS NULL)";
                    }
                    else
                    {
                        pstrVersionWhere = pstrVersionWhere.Replace('*', '%');
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and ( SITECRFVERSION ='" + pstrVersionWhere + "')";
                    }
                }
                if (pstrStatusWhere != string.Empty)
                {
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and STATUS = '" + pstrStatusWhere + "'";
                }
            }
            try
            {
                Acceliant.CoreLibrary.Site objCommonSite = new Acceliant.CoreLibrary.Site();
                ldtblSites = objCommonSite.GetSiteList(pstrTrialName, pstrLoginID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount);
                if (ldtblSites.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblSites.Rows.Count; i++)
                    {
                        llstAllSiteList.Add(new Site { SiteId = Convert.ToString(ldtblSites.Rows[i]["SITEID"]), SiteIdentifier = Convert.ToString(ldtblSites.Rows[i]["SITEIDENTIFIER"]), Version = Convert.ToString(ldtblSites.Rows[i]["SITECRFVERSION"]), Status = Convert.ToString(ldtblSites.Rows[i]["STATUS"]), InvestigatorName = Convert.ToString(ldtblSites.Rows[i]["INVNAME"]), RANK = Convert.ToString(ldtblSites.Rows[i]["RANK"]), SectionName = Convert.ToString(ldtblSites.Rows[i]["SECTIONNAME"]), SectionId = Convert.ToString(ldtblSites.Rows[i]["SECTIONID"]), SubjectFlag = Convert.ToString(ldtblSites.Rows[i]["SUBJECTFLAG"]), TotalCount = Convert.ToString(lintTotalCount) });
                    }
                }
            }
            catch (Exception exGetSiteList)
            {
                WriteLogMessage(exGetSiteList.Message);
                CreateLog(pstrTrialName, "GetSiteList", exGetSiteList.StackTrace);
            }
            return llstAllSiteList;
        }

        #endregion


        #region GetUserList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetUserList       
                  Description   : To Get All Site List
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<UserData> GetUserList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, string pstrLastNameWhere, string pstrRoleIDWhere, string pstrLoggedInWhere, string pstrStatusWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblUsers = null;
            UserData objUserList = new UserData();
            List<UserData> llstAllUserList = new List<UserData>();
            Int32 lintTotalCount = 0;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrLastNameWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                    {
                        pstrLastNameWhere = pstrLastNameWhere.Replace('*', '%');
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and upper(LOGINID) = upper('" + pstrLastNameWhere + "') ";
                    }
                    else
                    {
                        pstrLastNameWhere = pstrLastNameWhere.Replace('*', '%');
                        pstrAdditionalWhereCondition = " where upper(LOGINID) = upper('" + pstrLastNameWhere + "') ";
                    }
                }
                if (pstrRoleIDWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and ROLEID IN (" + Convert.ToInt32(pstrRoleIDWhere) + " )";
                    else
                        pstrAdditionalWhereCondition = " where ROLEID IN(" + Convert.ToInt32(pstrRoleIDWhere) + " )";
                }
                if (pstrLoggedInWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and upper(LOGGEDIN) = upper('" + pstrLoggedInWhere + "') ";
                    else
                        pstrAdditionalWhereCondition = " where upper(LOGGEDIN) = upper('" + pstrLoggedInWhere + "') ";
                }
                if (pstrStatusWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and ISACTIVE IN (" + pstrStatusWhere + ")";
                    else
                        pstrAdditionalWhereCondition = " where ISACTIVE IN (" + pstrStatusWhere + ")";
                }
            }
            try
            {
                Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
                ldtblUsers = objCommonUser.GetAllUserInfo(pstrTrialName, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount);
                ldtblUsers.Columns.Add("SITEACCESS");
                ldtblUsers.Columns.Add("TRIALID");
                ldtblUsers.Columns.Add("TRIALNAME");
                ldtblUsers.Columns.Add("CRFOBJECTID");
                ldtblUsers.Columns.Add("SUBJECTNAME");

                objCommonUser.GetUserSiteAccess(pstrTrialName, ref ldtblUsers);
                if (ldtblUsers.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblUsers.Rows.Count; i++)
                    {
                        llstAllUserList.Add(new UserData { NewUserLoginId = Convert.ToString(ldtblUsers.Rows[i]["LOGINID"]), LoggedIn = Convert.ToString(ldtblUsers.Rows[i]["LOGGEDIN"]), FirstName = Convert.ToString(ldtblUsers.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblUsers.Rows[i]["LASTNAME"]), Status = Convert.ToString(ldtblUsers.Rows[i]["ISACTIVE"]), RoleName = Convert.ToString(ldtblUsers.Rows[i]["ROLENAME"]), UserType = Convert.ToString(ldtblUsers.Rows[i]["USERTYPE"]), SiteList = Convert.ToString(ldtblUsers.Rows[i]["SITEACCESS"]), TrialNameList = Convert.ToString(ldtblUsers.Rows[i]["TRIALNAME"]), TrialIDList = Convert.ToString(ldtblUsers.Rows[i]["TRIALID"]), CRFObjId = Convert.ToString(ldtblUsers.Rows[i]["CRFOBJECTID"]), SubjectName = Convert.ToString(ldtblUsers.Rows[i]["SUBJECTNAME"]), TotalCount = Convert.ToString(lintTotalCount) });
                    }
                }
            }
            catch (Exception exGetUserList)
            {
                WriteLogMessage(exGetUserList.Message);
                CreateLog("CTMSADMIN", "GetUserList", exGetUserList.StackTrace);
            }
            return llstAllUserList;
        }

        #endregion

        #region GetGlobalUserList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetUserList       
                  Description   : To Get All Site List
                  Author        : Bhavya D 
                  Arguments     :  pstrClientId,pstrAdditionalWhereCondition,pstrSortExpression,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<UserData> GetGlobalUserList(string pstrClientId, string pstrAdditionalWhereCondition, string pstrSortExpression, string pstrLastNameWhere, string pstrRoleIDWhere, string pstrStatusWhere, string pstrLoggedInWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblUsers = null;
            UserData objUserList = new UserData();
            List<UserData> llstAllUserList = new List<UserData>();
            Int32 lintTotalCount = 0;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrLastNameWhere != string.Empty)
                {
                    pstrLastNameWhere = pstrLastNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(LastName) like upper('" + pstrLastNameWhere + "') ";
                }
                if (pstrRoleIDWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and ROLEID IN (" + Convert.ToInt32(pstrRoleIDWhere) + " )";
                    else
                        pstrAdditionalWhereCondition = " where ROLEID IN(" + Convert.ToInt32(pstrRoleIDWhere) + " )";
                }
                if (pstrLoggedInWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and upper(LOGGEDIN) = upper('" + pstrLoggedInWhere + "') ";
                    else
                        pstrAdditionalWhereCondition = " where upper(LOGGEDIN) = upper('" + pstrLoggedInWhere + "') ";
                }
                if (pstrStatusWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and ISACTIVE IN (" + pstrStatusWhere + ")";
                    else
                        pstrAdditionalWhereCondition = " where ISACTIVE IN (" + pstrStatusWhere + ")";
                }
            }
            try
            {
                Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
                ldtblUsers = objCommonUser.GetGlobalUserList(pstrAdditionalWhereCondition, pstrSortExpression, pstrClientId, pintStartNum, pintEndNum, ref lintTotalCount);
                ldtblUsers.Columns.Add("SITEACCESS");
                ldtblUsers.Columns.Add("TRIALID");
                ldtblUsers.Columns.Add("TRIALNAME");
                ldtblUsers.Columns.Add("CRFOBJECTID");
                ldtblUsers.Columns.Add("SUBJECTNAME");

                objCommonUser.GetGlobalUserSiteAccess(pstrClientId, ref ldtblUsers);
                if (ldtblUsers.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblUsers.Rows.Count; i++)
                    {
                        llstAllUserList.Add(new UserData { NewUserLoginId = Convert.ToString(ldtblUsers.Rows[i]["LOGINID"]), LoggedIn = Convert.ToString(ldtblUsers.Rows[i]["LOGGEDIN"]), FirstName = Convert.ToString(ldtblUsers.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblUsers.Rows[i]["LASTNAME"]), Status = Convert.ToString(ldtblUsers.Rows[i]["ISACTIVE"]), RoleName = Convert.ToString(ldtblUsers.Rows[i]["ROLENAME"]), UserType = Convert.ToString(ldtblUsers.Rows[i]["USERTYPE"]), SiteList = Convert.ToString(ldtblUsers.Rows[i]["SITEACCESS"]), TrialNameList = Convert.ToString(ldtblUsers.Rows[i]["TRIALNAME"]), TrialIDList = Convert.ToString(ldtblUsers.Rows[i]["TRIALID"]), CRFObjId = Convert.ToString(ldtblUsers.Rows[i]["CRFOBJECTID"]), SubjectName = Convert.ToString(ldtblUsers.Rows[i]["SUBJECTNAME"]), RoleID = Convert.ToString(ldtblUsers.Rows[i]["ROLEID"]), TotalCount = Convert.ToString(lintTotalCount) });
                    }
                }
            }
            catch (Exception exGetGlobalUserList)
            {
                WriteLogMessage(exGetGlobalUserList.Message);
                CreateLog("CTMSADMIN", "GetGlobalUserList", exGetGlobalUserList.StackTrace);
            }
            return llstAllUserList;
        }

        #endregion

        #region ValidateUserName
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateUserName
        Description   : Method is used to validate the user name
        Author        : S.Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrUserName,pstrLanguage
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public SecretQuestion ValidateUserName(string pstrTrialName, string pstrClientId, string pstrUserName, string pstrLanguage)
        {
            bool lblnUserName = false;
            string lstrModule = string.Empty;
            string lstrUserType = string.Empty;
            string lstrUserStatus = string.Empty;
            string lstrIsFirstLogin = string.Empty;
            Acceliant.CoreLibrary.Login objCommonLogin = null;
            SecretQuestion objSecretQuestionAnswer = new SecretQuestion();

            try
            {
                objCommonLogin = new Acceliant.CoreLibrary.Login();
                if (pstrUserName != string.Empty)
                    lblnUserName = objCommonLogin.ValidateUserName(pstrUserName.Trim(), pstrClientId, ref lstrModule, ref lstrUserType, ref lstrUserStatus, ref lstrIsFirstLogin);


                if (lblnUserName)
                {
                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable = string.Empty;
                    string strResourceDesc = string.Empty;

                    if (lstrUserStatus != "1")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_USERSUSPENDEDDELETEDCONTACTADMIN", ref strResourceDesc);
                        objSecretQuestionAnswer.Message = strLable;
                        objSecretQuestionAnswer.Status = "Fail";
                    }
                    else if (lstrIsFirstLogin != "0")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_CANNOTCHANGEPWDFORNEWUSER", ref strResourceDesc);
                        objSecretQuestionAnswer.Message = strLable;
                        objSecretQuestionAnswer.Status = "Fail";
                    }
                    else
                    {
                        objSecretQuestionAnswer.Status = "Success";
                        GetSecretQuestions(pstrTrialName, pstrClientId, pstrUserName, ref objSecretQuestionAnswer);
                    }
                }
                else
                {
                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable = string.Empty;
                    string strResourceDesc = string.Empty;

                    if (lstrUserType == "Domain")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_DOMAINUSERSNOTRESETPWD", ref strResourceDesc);
                        objSecretQuestionAnswer.Message = strLable;
                        objSecretQuestionAnswer.Status = "Fail";
                    }
                    else
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_PLZCHECKUSERNAMEPROVIDED", ref strResourceDesc);
                        objSecretQuestionAnswer.Message = strLable;
                        objSecretQuestionAnswer.Status = "Fail";
                    }
                }
            }
            catch (Exception exValidateUserName)
            {
                WriteLogMessage(exValidateUserName.Message);
                CreateLog(pstrClientId, "ValidateUserName", exValidateUserName.StackTrace);
            }
            return objSecretQuestionAnswer;
        }
        #endregion

        #region Get the secret questions
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestions
        Description   : Method is used to get the Secret Questions from DB
        Author        : S.Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrUserName,Ref objSecretQuestionAnswer
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public void GetSecretQuestions(string pstrTrialName, string pstrClientID, string pstrUserName, ref SecretQuestion objSecretQuestionAnswer)
        {
            string lstrSqlQuery = string.Empty;
            Acceliant.CoreLibrary.Login objCommonLogin = null;
            try
            {
                objCommonLogin = new Acceliant.CoreLibrary.Login();
                mstrSecretQuestionAnswer = objCommonLogin.GetUserSeqQtns(pstrUserName, pstrClientID);
                GetSecretQuestionFromConfigFile(pstrTrialName, mstrSecretQuestionAnswer, ref objSecretQuestionAnswer);
            }
            catch (Exception exSecretQuestion)
            {
                WriteLogMessage(exSecretQuestion.Message);
                CreateLog("CTMSADMIN", "GetSecretQuestions", exSecretQuestion.StackTrace);
            }
        }
        #endregion

        #region Get Configuration Information for Secret Question
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestionFromConfigFile
        Description   : Method is used to get the Secret Questions from Configuration file
        Author        : S.Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrSecretQuestionAnswer, ref objSecretQuestionAnswer
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */

        public void GetSecretQuestionFromConfigFile(string pstrTrialName, string pstrSecretQuestionAnswer, ref SecretQuestion objSecretQuestionAnswer)
        {
            Acceliant.CoreLibrary.Common objCommon = null;
            try
            {
                string[] lstrarrSecQtn = new string[2];
                string[] lstrarrIndex = new string[2];
                List<string> lstrLstfirstSecretQuestion = new List<string>();
                List<string> lstrLstrSecondSecretQuestion = new List<string>();
                objCommon = new Acceliant.CoreLibrary.Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                string[] lstrarrAnswerIndex = new string[2];
                objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                XmlNodeList xmlnodeSecretQuestion1 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem1");
                XmlNodeList xmlnodeSecretQuestion2 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem2");

                int index1 = 0;
                if (pstrSecretQuestionAnswer != "~" && pstrSecretQuestionAnswer != "")
                {
                    lstrarrSecQtn = pstrSecretQuestionAnswer.Split('~');
                }

                foreach (XmlNode xn in xmlnodeSecretQuestion1)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    lstrLstfirstSecretQuestion.Add(Convert.ToString(arrTest[1]));
                    index1++;
                }
                index1 = 0;
                foreach (XmlNode xn in xmlnodeSecretQuestion2)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    lstrLstrSecondSecretQuestion.Add(Convert.ToString(arrTest[1]));
                    index1++;
                }
                objSecretQuestionAnswer.FirstSecretQuestion = lstrLstfirstSecretQuestion[Convert.ToInt32(lstrarrSecQtn[0]) - 1];
                objSecretQuestionAnswer.SecondSecretQuestion = lstrLstrSecondSecretQuestion[Convert.ToInt32(lstrarrSecQtn[1]) - 1];
            }
            catch (Exception exGetSecretQuestionFromConfigFile)
            {
                WriteLogMessage(exGetSecretQuestionFromConfigFile.Message);
                CreateLog(pstrTrialName, "GetSecretQuestionFromConfigFile", exGetSecretQuestionFromConfigFile.StackTrace);
            }
        }
        #endregion

        #region Validating the Secret Question answers
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ValidateSecretQuestionAnswer
        Description   : Method is used to validateSecret Question and Answer
        Author        : Mohammed Kabir Rebai.S
        Arguments     : pstrTrialName,pstrUserName,pstrSecretAnswer1,pstrSecretAnswer2
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public ValidateStatusMessage ValidateSecretQuestionAnswer(string pstrClientID, string pstrUserName, string pstrSecretAnswer1, string pstrSecretAnswer2)
        {
            string[] strarrIndex = new string[2];
            string[] strarrSecQtn = new string[2];
            User objUser = new User();

            ValidateStatusMessage objValidateSecretAnswer = new ValidateStatusMessage();
            int strUserCount = 0;
            try
            {
                strUserCount = objUser.ValidateSecretQuestionAndAnswer(pstrUserName, pstrClientID, pstrSecretAnswer1, pstrSecretAnswer2);
                if (strUserCount > 0)
                {
                    objValidateSecretAnswer.Status = "Success";
                }
                else
                {
                    objValidateSecretAnswer.Status = "Fail";
                }
            }
            catch (Exception exValidate)
            {
                WriteLogMessage(exValidate.Message);
                CreateLog("CTMSADMIN", "ValidateSecretQuestionAnswer", exValidate.StackTrace);
            }
            return objValidateSecretAnswer;
        }
        #endregion

        #region IsLMSActive
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : IsLMSActive
        Description   : Method is used to validateSecret Question and Answer
        Author        : BHAVYA D
        Arguments     : pstrTrialName
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public ValidateStatusMessage IsLMSActive(string pstrTrialName)
        {

            Common objCommon = new Common();
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            try
            {
                XmlDocument xmlConfigFile = new XmlDocument();
                string strLMSActive = string.Empty;
                string strLMSWEBSERVICEURL = string.Empty;
                objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                Hashtable hshIsLMSActive = new Hashtable();
                hshIsLMSActive = objCommon.GetLMSLanguageFromConfig(pstrTrialName);
                if (Convert.ToString(hshIsLMSActive["LMSActive"]) == "YES")
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = Convert.ToString(hshIsLMSActive["LMSActive"]);
                }
                else
                {
                    objValidateStatusMessage.Status = "Fail";
                }
            }
            catch (Exception exValidate)
            {
                WriteLogMessage(exValidate.Message);
                CreateLog(pstrTrialName, "ValidateSecretQuestionAnswer", exValidate.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion


        #region Reset the User Password
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateUserPassword
        Description   : Method is used to update the User Password
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrUserName,pstrNewPassword
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public ValidateStatusMessage UpdateUserPassword(string pstrClientID, string pstrUserName, string pstrNewPassword, string pstrLanguage)
        {

            string lstrPasswordErrorMsg = string.Empty;
            bool lblnUpdatePassword = true;
            Acceliant.CoreLibrary.Login objLogin = null;
            ValidateStatusMessage objValidateSecretAnswer = new ValidateStatusMessage();

            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrClientID);
                objLogin = new Acceliant.CoreLibrary.Login();
                lblnUpdatePassword = objLogin.UpdateUserPassword(pstrUserName, pstrNewPassword, pstrClientID, pstrLanguage, ref lstrPasswordErrorMsg);
                if (lblnUpdatePassword)
                {
                    objValidateSecretAnswer.Status = "Success";
                    objValidateSecretAnswer.Message = lstrPasswordErrorMsg;
                }
                else
                {
                    objValidateSecretAnswer.Status = "Failed";
                    objValidateSecretAnswer.Message = lstrPasswordErrorMsg;
                }
            }
            catch (Exception exResetPassword)
            {
                WriteLogMessage(exResetPassword.Message);
                CreateLog(pstrClientID, "ResetPassword", exResetPassword.StackTrace);
            }
            return objValidateSecretAnswer;
        }
        #endregion

        #region GetOptionalSectionList
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetOptionalSectionList
        Description   : Method is used to get optional section list
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName
        Returns       : List
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public List<OptionalSites> GetOptionalSectionList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSectionNameWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblOptionalSections = null;
            List<OptionalSites> llstAllOptionalSiteList = new List<OptionalSites>();
            int intTotalRecords = 0;
            Acceliant.CoreLibrary.Site objSites = new Acceliant.CoreLibrary.Site();
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrSectionNameWhere != string.Empty)
                {
                    pstrSectionNameWhere = pstrSectionNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(sectionname) like lower('" + pstrSectionNameWhere + "') ";
                }
            }
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                ldtblOptionalSections = new DataTable();
                ldtblOptionalSections = objSites.GetOptionalSectionList(pstrTrialName, pstrAdditionalWhereCondition, pintStartNum, pintEndNum, ref intTotalRecords);

                if (ldtblOptionalSections.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblOptionalSections.Rows.Count; i++)
                    {
                        llstAllOptionalSiteList.Add(new OptionalSites { SECTIONID = Convert.ToString(ldtblOptionalSections.Rows[i]["SECTIONID"]), SECTIONNAME = Convert.ToString(ldtblOptionalSections.Rows[i]["SECTIONNAME"]), SECTIONLABEL = Convert.ToString(ldtblOptionalSections.Rows[i]["SECTIONLABEL"]), RANK = Convert.ToString(ldtblOptionalSections.Rows[i]["RANK"]) });
                    }
                }
            }
            catch (Exception ExSiteList)
            {
                WriteLogMessage(ExSiteList.Message);
                CreateLog(pstrTrialName, "GetOptionalSectionList", ExSiteList.StackTrace);
            }
            finally
            {
                if (ldtblOptionalSections != null)
                    ldtblOptionalSections.Dispose();
            }
            return llstAllOptionalSiteList;
        }

        #endregion

        #region CreateNewSite
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateNewSite
        Description   : Method is used to Create New Site 
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrLoginId,pstrSiteType,pstrInvestigatorName,pstrSiteName,pstrSiteIdentifier,pstrTrialExp,pstrAddress1,pstrAddress2
         *              pstrCity,pstrState,pstrCountry,pstrZipcode,pstrWork,pstrFax,pstrOther,pstrFirstName,pstrLastName,pstrTitle,pstrEmail,pstrWork2,
         *              pstrFax2,pstrMobile,pstrOther2,pstrOptionalSections
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage CreateNewSites(string pstrClientId, string pstrLoginId, string pstrSiteType, string pstrInvestigatorName,
              string pstrSiteName, string pstrSiteIdentifier, string pstrTrialExp, string pstrAddress1, string pstrAddress2, string pstrCity,
              string pstrState, string pstrCountry, string pstrZipcode, string pstrWork, string pstrFax, string pstrOther,
              string pstrFirstName, string pstrLastName, string pstrTitle, string pstrEmail, string pstrWork2, string pstrFax2, string pstrMobile, string pstrOther2, string pstrOptionalSections, string pstrLanguage)
        {
            bool lblnResult = true;
            Acceliant.CoreLibrary.Site objNewSite = new Acceliant.CoreLibrary.Site();
            string lstrCreateNewSite = string.Empty;
            Common objCommon = new Common();
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Hashtable hshCreateNewSite = new Hashtable();

            try
            {
                lblnResult = objNewSite.CreateNewSite(pstrLoginId, pstrClientId, pstrSiteType, pstrInvestigatorName, pstrSiteName, pstrSiteIdentifier, pstrTrialExp, pstrAddress1, pstrAddress2, pstrCity,
                                                      pstrState, pstrCountry, pstrZipcode, pstrWork, pstrFax, pstrOther,
                                                      pstrFirstName, pstrLastName, pstrTitle, pstrEmail, pstrWork2, pstrFax2, pstrMobile, pstrOther2, pstrOptionalSections, pstrLanguage, ref lstrCreateNewSite);
                if (lblnResult == true)
                {
                    /* hshCreateNewSite = objCommon.GetLMSLanguageFromConfig(pstrTrialName);
                     if (Convert.ToString(hshCreateNewSite["LMSActive"]) == "YES")
                     {
                         objNewSite.UpdateSiteLMS(pstrTrialName, Convert.ToString(hshCreateNewSite["LMSActive"]), Convert.ToString(hshCreateNewSite["LMSWEBSERVICEURL"]), pstrSiteIdentifier, pstrSiteName);
                     }*/
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrCreateNewSite;
                }
            }
            catch (Exception Excreatesite)
            {
                lblnResult = false;
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = Excreatesite.Message;
                CreateLog("CTMSADMIN", "CreateSite", Excreatesite.StackTrace);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
            return objValidateStatusMessage;
        }

        #endregion

        #region UpdateSite
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateSite
        Description   : Method is used to Update the Site Information
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrSiteId,pstrStatus,pstrInvestigatorName,pstrSiteName,pstrSiteIdentifier,pstrTrialExp,pstrAddress1,pstrAddress2,
          *             pstrCity,pstrState,pstrCountry,pstrZipcode,pstrWork,pstrFax,pstrOther,pstrFirstName,pstrLastName,pstrTitle,pstrEmail,pstrWork2,pstrFax2
          *             pstrMobile,pstrOther2,pstrOptionalSections
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public ValidateStatusMessage UpdateSite(string pstrClientId, string pstrSiteId, string pstrStatus, string pstrInvestigatorName,
              string pstrSiteName, string pstrSiteIdentifier, string pstrTrialExp, string pstrAddress1, string pstrAddress2, string pstrCity,
              string pstrState, string pstrCountry, string pstrZipcode, string pstrWork, string pstrFax, string pstrOther,
              string pstrFirstName, string pstrLastName, string pstrTitle, string pstrEmail, string pstrWork2, string pstrFax2, string pstrMobile, string pstrOther2, string pstrOptionalSections, string pstrSiteType, string pstrLanguage)
        {
            bool lblnResult = true;
            Acceliant.CoreLibrary.Site objUpdateSite = new Acceliant.CoreLibrary.Site();
            string lstrUpdateSite = string.Empty;
            Common objCommon = new Common();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            Hashtable hshUpdateSite = new Hashtable();
            try
            {

                lblnResult = objUpdateSite.UpdateSite(pstrSiteId, pstrClientId, pstrStatus, pstrSiteName, pstrSiteIdentifier, pstrTrialExp, pstrAddress1, pstrAddress2, pstrCity,
                                                   pstrState, pstrCountry, pstrZipcode, pstrWork, pstrFax, pstrOther,
                                                   pstrFirstName, pstrLastName, pstrTitle, pstrEmail, pstrWork2, pstrFax2, pstrMobile, pstrOther2, pstrOptionalSections, pstrSiteType, pstrLanguage, ref lstrUpdateSite);
                if (lblnResult == true)
                {
                    /*hshUpdateSite = objCommon.GetLMSLanguageFromConfig(pstrTrialName);
                    if (Convert.ToString(hshUpdateSite["LMSActive"]) == "YES")
                    {
                        objUpdateSite.UpdateSiteLMS(pstrTrialName, Convert.ToString(hshUpdateSite["LMSActive"]), Convert.ToString(hshUpdateSite["strLMSWEBSERVICEURL"]), pstrSiteIdentifier, pstrSiteName);
                    }*/
                    objUpValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objUpValidateStatusMessage.Status = "Failed";
                    objUpValidateStatusMessage.Message = lstrUpdateSite;
                }
            }
            catch (Exception ExUpdateSite)
            {
                WriteLogMessage(ExUpdateSite.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExUpdateSite.Message;
                CreateLog("CTMSADMIN", "UpdateSite", ExUpdateSite.StackTrace);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
            return objUpValidateStatusMessage;
        }

        #endregion

        #region DeleteSite

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : DeleteSite
        Description   : Method is used to Delete New Role 
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLanguage, pstrSiteID
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage DeleteSite(string pstrLanguage, string pstrSiteId)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Site objCommonSite = new Acceliant.CoreLibrary.Site();
            string lstrDeleteSite = string.Empty;
            try
            {
                lblnResult = objCommonSite.DeleteSite(pstrLanguage, pstrSiteId, ref lstrDeleteSite);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrDeleteSite;
                }
            }
            catch (Exception ExDeleteSite)
            {
                lblnResult = false;
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExDeleteSite.Message;
                CreateLog("CTMSADMIN", "DeleteSite", ExDeleteSite.StackTrace);
            }
            finally
            {
                if (objCommonSite != null)
                {
                    objCommonSite = null;
                }
            }
            return objValidateStatusMessage;
        }



        #endregion

        #region DeleteMessage

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : DeleteMessage
        Description   : Method is used to Delete Mail 
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLoginID, pstrMessageIDs, pstrFolderID
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage DeleteMessage(string pstrTrialName, string pstrLoginID, string pstrMessageIDs, string pstrFolderID)
        {
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            bool lblnDeleteMail = true;
            Acceliant.CoreLibrary.Mail objMail = new Acceliant.CoreLibrary.Mail();
            try
            {
                lblnDeleteMail = objMail.DeleteMessage(pstrTrialName, pstrLoginID, pstrMessageIDs, pstrFolderID);
                if (lblnDeleteMail == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                }

            }
            catch (Exception ExDeleteMessage)
            {
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExDeleteMessage.Message;
                CreateLog(pstrTrialName, "DeleteMessage", ExDeleteMessage.StackTrace);
            }
            return objValidateStatusMessage;
        }



        #endregion

        #region UpdateUserInfo
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateUserInfo
        Description   : Method is used to Update the Site Information
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrSiteId,pstrStatus,pstrInvestigatorName,pstrSiteName,pstrSiteIdentifier,pstrTrialExp,pstrAddress1,pstrAddress2,
          *             pstrCity,pstrState,pstrCountry,pstrZipcode,pstrWork,pstrFax,pstrOther,pstrFirstName,pstrLastName,pstrTitle,pstrEmail,pstrWork2,pstrFax2
          *             pstrMobile,pstrOther2,pstrOptionalSections
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public ValidateStatusMessage UpdateUserInfo(string pstrTrialName, string pstrClientID, string pstrVwAllSites, string pstrLanguage, string pstrUserLoginId, string pstrFirstName, string pstrLastName, string pstrTitle, string pstrImage, string pstrEMail, string pstrWorkPhone, string pstrOtherPhone
           , string pstrFax, string pstrNewuserLoginId, string pstrPassword, string pstrConfirmPassword, string pstrRole, string pstrAssignSiteType, string pstrSelectedSites, string pstrSelectedSiteIds, string pstrExcludeSites, string pstrTimeZone, string pstrLMS, string pstrUserType,
            string pstrSelectedTrials, string pstrSelectedTrialIDs, string pstrExistingTrials, string pstrExistingSelectedTrialIDs, string pstrUserstatus)
        {
            bool lblnResult = true;
            Acceliant.CoreLibrary.User objUpdateUserInfo = new Acceliant.CoreLibrary.User();
            string lstrUpdateUserInfo = string.Empty;
            Common objCommon = new Common();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            try
            {

                lblnResult = objUpdateUserInfo.UpdateUserInfo(pstrTrialName, pstrClientID, pstrVwAllSites, pstrLanguage, pstrUserLoginId, pstrFirstName,
                                                      pstrLastName, pstrTitle, pstrImage, pstrEMail, pstrWorkPhone, pstrOtherPhone,
                                                      pstrFax, pstrNewuserLoginId, pstrPassword, pstrConfirmPassword, pstrRole, pstrAssignSiteType, pstrSelectedSites,
                                                      pstrSelectedSiteIds, pstrExcludeSites, pstrTimeZone, pstrLMS, pstrUserType, pstrUserstatus, pstrSelectedTrials, pstrExistingTrials, pstrSelectedTrialIDs, pstrExistingSelectedTrialIDs, ref lstrUpdateUserInfo);

                if (lblnResult == true)
                {
                    objUpValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objUpValidateStatusMessage.Status = "Failed";
                    objUpValidateStatusMessage.Message = lstrUpdateUserInfo;
                }
            }
            catch (Exception ExUpdateUserInfo)
            {
                WriteLogMessage(ExUpdateUserInfo.Message);
                CreateLog(pstrTrialName, "UpdateUserInfo", ExUpdateUserInfo.StackTrace);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
            return objUpValidateStatusMessage;
        }

        #endregion


        #region GetSiteInfo
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSiteInfo
        Description   : Method is used to get Site Information
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrSiteId
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public SiteInfo GetSiteInfo(string pstrTrialName, string pstrSiteId)
        {
            DataTable ldtblSiteInfo = null;
            SiteInfo objSiteList = new SiteInfo();
            DBHelper objDBHelper = null;
            string lstrSQL = string.Empty;
            string strOptional = string.Empty;
            string strSectionsList = string.Empty;
            int lintCount = 0;
            Site objCommonSite = new Site();
            string lstrOptionalText = string.Empty;
            string lstrOptionalValue = string.Empty;
            try
            {
                Acceliant.CoreLibrary.Site objSite = new Acceliant.CoreLibrary.Site();
                ldtblSiteInfo = objSite.GetSiteInfo(pstrTrialName, pstrSiteId);

                #region "Check Subjects associated with site"
                objDBHelper = new DBHelper(pstrTrialName);
                objSite.CheckSubjectAssociatewithSite(pstrTrialName, objDBHelper, pstrSiteId, ref lintCount, ref lstrOptionalText, ref lstrOptionalValue);

                if (lintCount > 0)
                {
                    objSiteList.SubjectSiteCount = 0;
                }
                else
                {

                    if (lstrOptionalValue != "")
                    {
                        if (lstrOptionalValue == "-10000")
                        {
                            objSiteList.OptionalSectionText = "All";
                            objSiteList.OptionalSectionsValue = "-10000";
                        }
                        else
                        {
                            objSiteList.OptionalSectionsValue = lstrOptionalValue;
                            objSiteList.OptionalSectionText = lstrOptionalText;
                        }
                    }
                }
                #endregion "Check Subjects associated with site"


                if (ldtblSiteInfo.Rows.Count > 0)
                {
                    objSiteList.SiteId = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEID"]);
                    objSiteList.SiteName = Convert.ToString(ldtblSiteInfo.Rows[0]["SITENAME"]);
                    objSiteList.SiteCity = Convert.ToString(ldtblSiteInfo.Rows[0]["SITECITY"]);
                    objSiteList.SiteState = Convert.ToString(ldtblSiteInfo.Rows[0]["SITESTATE"]);
                    objSiteList.SiteCountry = Convert.ToString(ldtblSiteInfo.Rows[0]["SITECOUNTRY"]);
                    objSiteList.SiteZipCode = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEZIPCODE"]);
                    objSiteList.SitePhone = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEPHONE"]);
                    objSiteList.SiteFaxNo = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEFAXNO"]);
                    objSiteList.SiteCpFirstName = Convert.ToString(ldtblSiteInfo.Rows[0]["CPFIRSTNAME"]);
                    objSiteList.SiteCpLastName = Convert.ToString(ldtblSiteInfo.Rows[0]["CPLASTNAME"]);
                    objSiteList.SiteCpOtherPhone = Convert.ToString(ldtblSiteInfo.Rows[0]["CPOTHERPHONE"]);
                    objSiteList.SiteCpWorkPhone = Convert.ToString(ldtblSiteInfo.Rows[0]["CPWORKPHONE"]);
                    objSiteList.SiteCpMobile = Convert.ToString(ldtblSiteInfo.Rows[0]["CPMOBILE"]);
                    objSiteList.SiteCpFaxNo = Convert.ToString(ldtblSiteInfo.Rows[0]["CPFAXNO"]);
                    objSiteList.SiteCpEMail = Convert.ToString(ldtblSiteInfo.Rows[0]["CPEMAIL"]);
                    objSiteList.SiteTrailExp = Convert.ToString(ldtblSiteInfo.Rows[0]["SITETRIALEXP"]);
                    objSiteList.SiteStatus = Convert.ToString(ldtblSiteInfo.Rows[0]["STATUS"]);
                    objSiteList.SiteIdentifier = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEIDENTIFIER"]);
                    objSiteList.SiteInvName = Convert.ToString(ldtblSiteInfo.Rows[0]["INVNAME"]);
                    objSiteList.SiteOtherPhone = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEOTHERPHONE"]);
                    objSiteList.SiteCpTitle = Convert.ToString(ldtblSiteInfo.Rows[0]["CPTITLE"]);
                    objSiteList.SiteType = Convert.ToString(ldtblSiteInfo.Rows[0]["SITETYPE"]);
                    objSiteList.SiteAddress1 = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEADDRESS1"]);
                    objSiteList.SiteAddress2 = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEADDRESS2"]);
                }
            }
            catch (Exception exGetSiteInfoList)
            {
                WriteLogMessage(exGetSiteInfoList.Message);
                CreateLog(pstrTrialName, "GetSiteInfoList", exGetSiteInfoList.StackTrace);
            }
            return objSiteList;
        }

        #endregion


        #region GetUserInfo
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserInfo
        Description   : Method is used to get Site Information
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrSiteId
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public UserDetails GetUserInfo(string pstrClientID, string pstrLoginId)
        {
            DataTable ldtblUserInfo = null;
            UserDetails objUserList = new UserDetails();
            int intTotalRecords = 0;
            try
            {
                Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
                ldtblUserInfo = objCommonUser.GetUserInfoforMobileDevice(pstrClientID, pstrLoginId);
                if (ldtblUserInfo.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblUserInfo.Rows.Count; i++)
                    {
                        objUserList.UserFirstName = Convert.ToString(ldtblUserInfo.Rows[i]["FIRSTNAME"]);
                        objUserList.UserLastName = Convert.ToString(ldtblUserInfo.Rows[i]["LASTNAME"]);
                        objUserList.Title = Convert.ToString(ldtblUserInfo.Rows[i]["TITLE"]);
                        objUserList.Email = Convert.ToString(ldtblUserInfo.Rows[i]["EMAILID"]);
                        objUserList.UserMobile = Convert.ToString(ldtblUserInfo.Rows[i]["HOMEPHONENO"]);
                        objUserList.UserFax = Convert.ToString(ldtblUserInfo.Rows[i]["FAXNO"]);
                        objUserList.UserWorkPhone = Convert.ToString(ldtblUserInfo.Rows[i]["WORKPHONENO"]);
                        objUserList.Password = Convert.ToString(ldtblUserInfo.Rows[i]["PASSWORD"]);
                        objUserList.UserStatus = Convert.ToString(ldtblUserInfo.Rows[i]["ISACTIVE"]);
                        objUserList.AssignRoleID = Convert.ToString(ldtblUserInfo.Rows[i]["ROLEID"]);
                        objUserList.AssignSiteType = Convert.ToString(ldtblUserInfo.Rows[i]["ASSIGNEDSITETYPE"]);
                        objUserList.AssignSiteName = Convert.ToString(ldtblUserInfo.Rows[0]["ASSIGNEDSITEIDENTIFIERS"]);
                        objUserList.AssignSiteId = Convert.ToString(ldtblUserInfo.Rows[0]["ASSIGNEDSITEIDS"]);
                        objUserList.ExcludeSiteName = Convert.ToString(ldtblUserInfo.Rows[0]["EXCLUDEDSITEIDENTIFIERS"]);
                        objUserList.ExcludeSiteId = Convert.ToString(ldtblUserInfo.Rows[0]["EXCLUDEDSITEIDS"]);
                        objUserList.TimeZone = Convert.ToString(ldtblUserInfo.Rows[0]["TIMEZONE"]);
                        objUserList.LMSStatus = Convert.ToString(ldtblUserInfo.Rows[0]["LMSPASSSTATUS"]);
                        objUserList.UserType = Convert.ToString(ldtblUserInfo.Rows[0]["USERTYPE"]);
                        objUserList.ExistingTrialIds = Convert.ToString(ldtblUserInfo.Rows[0]["EXISTINGTRIALIDS"]);
                        objUserList.ExistingTrialNames = Convert.ToString(ldtblUserInfo.Rows[0]["EXISTINGTRIALNAMES"]);
                        objUserList.TotalCount = Convert.ToString(intTotalRecords);
                    }
                }
            }
            catch (Exception exGetUserInfoList)
            {
                WriteLogMessage(exGetUserInfoList.Message);
                CreateLog("CTMSADMIN", "GetUserInfo", exGetUserInfoList.StackTrace);
            }
            return objUserList;
        }

        #endregion



        #region Create Session
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateSession
        Description   : Method is used to create a session
        Author        : D. Bhavya
        Arguments     : pstrTrialName,pstrLoginID,pstrSessionID
        Returns       : void 
        ----------------------------------------------------------------------------------------------
        */

        public void CreateSession(string pstrClientID, string pstrLoginID, ref string pstrSessionID)
        {
            bool blnSession = false;
            string strSessionID = string.Empty;
            Acceliant.CoreLibrary.Login objCommonLogin = null;

            try
            {
                objCommonLogin = new Acceliant.CoreLibrary.Login();
                blnSession = objCommonLogin.CreateSession(pstrLoginID, "I", pstrClientID, ref pstrSessionID);

            }
            catch (Exception exError)
            {
                WriteLogMessage(exError.Message);
                CreateLog("CTMSADMIN", "CreateSession", exError.StackTrace);
            }
            finally
            {
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
            }

        }

        #endregion

        #region LogoutSession
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : LogoutSession
        Description   : Method is used to clean the session info after logout
        Author        : D. Bhavya
        Arguments     : pstrTrialName, pstrLoginId, pstrSessionID
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public clsStatus LogoutSession(string pstrTrialName, string pstrClientID, string pstrLoginId, string pstrSessionID)
        {
            bool blnSession = false;
            clsStatus objSessionLogout = new clsStatus();
            Acceliant.CoreLibrary.Login objCommonLogin = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                objCommonLogin = new Acceliant.CoreLibrary.Login();
                blnSession = objCommonLogin.DeleteSession(pstrLoginId, pstrSessionID, pstrClientID);
                if (blnSession)
                {
                    objSessionLogout.Status = "Success";
                }
                else
                {
                    objSessionLogout.Status = "Fail";
                }

            }
            catch (Exception exLogout)
            {
                WriteLogMessage(exLogout.Message);
                CreateLog(pstrTrialName, "LogoutSession", exLogout.StackTrace);
            }
            finally
            {
                if (objCommonLogin != null)
                {
                    objCommonLogin = null;
                }
            }
            return objSessionLogout;
        }
        #endregion

        #region SessionExpiryTime
        /*
        -----------------------------------------------------------------------------
        Function Name : SessionExpiryTime
        Description   : Gets the configured Session Expiry Time
        Author        : D. Bhavya
        Arguments     : Trial Name
        Returns       : String
        -----------------------------------------------------------------------------
        */
        [WebMethod]
        public strSingleOutput SessionExpiryTime(string pstrClientId)
        {
            strSingleOutput objSessionExpiryTime = new strSingleOutput();
            try
            {
                Acceliant.CoreLibrary.Login objSession = new Acceliant.CoreLibrary.Login();
                objSessionExpiryTime.strOutput = objSession.SessionExpiryTime(pstrClientId);
            }
            catch (Exception exTrialID)
            {
                WriteLogMessage(exTrialID.Message);
                CreateLog("CTMSADMIN", "SessionExpiryTime", exTrialID.StackTrace);
            }
            return objSessionExpiryTime;
        }
        #endregion

        #region UpdatePassword
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdatePassword
        Description   : Method is used to update the User Password
        Author        : Bhavya
        Arguments     : pstrTrialName,pstrUserName,pstrOldPassword,pstrNewPassword,strSecQuestion1
         *              strSecQuestion2,strSecAnswer1,strSecAnswer2
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public PasswordExpired UpdatePassword(string pstrTrialName, string pstrUserName, string pstrLanguage, string pstrClientId, string pstrOldPassword, string pstrNewPassword, string strSecQuestion1, string strSecQuestion2, string strSecAnswer1, string strSecAnswer2)
        {
            PasswordExpired objChangePassword = new PasswordExpired();
            XmlDocument xmlConfigFile = new XmlDocument();
            string lstrLMSStatus = string.Empty;
            string lstrSessionID = string.Empty;
            string lstrMessage = string.Empty;
            string lstrFlag = string.Empty;
            string strResourceDesc = string.Empty;
            bool lblnUpdatePswd = true;
            try
            {
                Acceliant.CoreLibrary.Common objCommon = new Acceliant.CoreLibrary.Common();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                XmlNodeList xmlnodeLMSStatus = xmlConfigFile.GetElementsByTagName("active");
                if (xmlnodeLMSStatus != null)
                    lstrLMSStatus = xmlnodeLMSStatus[0].InnerText.ToUpper();

                Acceliant.CoreLibrary.User objUpdateUserInfo = new Acceliant.CoreLibrary.User();
                lblnUpdatePswd = objUpdateUserInfo.UpdatePWdSecQuestion(pstrClientId, pstrLanguage, pstrUserName, pstrOldPassword, pstrNewPassword, strSecQuestion1, strSecQuestion2, strSecAnswer1, strSecAnswer2, lstrLMSStatus, ref lstrSessionID, ref lstrMessage, ref lstrFlag);
                if (lblnUpdatePswd)
                {
                    objChangePassword.Status = "Success";
                    objChangePassword.Message = lstrMessage;
                    CreateSession(pstrClientId, pstrUserName, ref lstrSessionID);
                    objChangePassword.SessionID = lstrSessionID;
                    objChangePassword.Flag = lstrFlag;
                }
                else
                {
                    if (lstrFlag == "LMS")
                        lstrMessage = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_LMSTRAINING", ref strResourceDesc);
                    objChangePassword.Status = "Failed";
                    objChangePassword.Message = lstrMessage;
                    objChangePassword.SessionID = lstrSessionID;
                    objChangePassword.Flag = lstrFlag;
                }
            }
            catch (Exception exobjErr)
            {
                WriteLogMessage(exobjErr.Message);
                CreateLog(pstrTrialName, "UpdatePassword", exobjErr.StackTrace);
                objChangePassword.Status = "Failed";
            }
            return objChangePassword;
        }
        #endregion

        #region Global Resource
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetGlobalResource
        Description   : Method is used to Get Global Resource Value
        Author        : S.Mohammed Kabir Rebai
        Arguments     : pstrResourceId,pstrLanguage
        Returns       : string[] 
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public string[] GetGlobalResource(string pstrResourceId, string pstrLanguage)
        {
            if (pstrResourceId == null) return null;
            string[] lstrarrResource = pstrResourceId.Split(',');
            int lintResourceCountId = lstrarrResource.Count();
            string[] lstrarrResourceId = new string[lintResourceCountId];
            DataTable dtblResources = null;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(pstrLanguage, lstrarrResource);
                for (var i = 0; i < dtblResources.Rows.Count; i++)
                {
                    lstrarrResourceId[i] = Convert.ToString(dtblResources.Rows[i]["RESOURCEVALUE"]);
                }
            }
            catch (Exception exGetGlobalResource)
            {
                WriteLogMessage(exGetGlobalResource.Message);
                CreateLog("", "GetGlobalResource", exGetGlobalResource.StackTrace);
            }
            return lstrarrResourceId;
        }

        #endregion



        #region Time Zone
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetAllTimeZone
        Description   : Method is used to Get Global Resource Value
        Author        : Bhavya D
        Arguments     : pstrTrialName,strLanguage,intTimeZoneCnt
        Returns       : List 
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public List<TimeZone> GetAllTimeZone(string pstrTrialName, string strLanguage, int intTimeZoneCnt)
        {
            Acceliant.CoreLibrary.Common objCommon = new Acceliant.CoreLibrary.Common();
            //Common objCommon = new Common();

            DropDownList lstrTimeZone = new DropDownList();
            TimeZone objTimeZone = new TimeZone();
            List<TimeZone> llstAllTimeZone = new List<TimeZone>();
            try
            {
                objCommon.FillTimeZoneInfo(pstrTrialName, strLanguage, ref lstrTimeZone);
                int ddlcount = lstrTimeZone.Items.Count;

                if (lstrTimeZone.Items.Count > 0)
                {
                    for (var i = 0; i < lstrTimeZone.Items.Count; i++)
                    {
                        llstAllTimeZone.Add(new TimeZone { TimeZoneText = Convert.ToString(lstrTimeZone.Items[i].Text), TimeZoneValue = Convert.ToString(lstrTimeZone.Items[i].Value) });
                    }
                }
            }
            catch (Exception exGetAllTimeZone)
            {
                WriteLogMessage(exGetAllTimeZone.Message);
                CreateLog("", "GetAllTimeZone", exGetAllTimeZone.StackTrace);
            }
            return llstAllTimeZone;
        }

        #endregion

        #region CreateLog
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateLog
        Description   : Method is used to insert the Exception in Database
        Author        : Mohammed Kabir Rebai
        Arguments     : pstrTrialName,pstrMethodName,pstrException
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void CreateLog(string pstrTrialName, string pstrMethodName, string pstrException)
        {
            DBHelper objDBHelper = null;
            try
            {
                string lstrSqlQuery = string.Empty;
                string strSCDateTime = System.DateTime.Now.ToString("MM-dd-yyyy HH:mm:ss");
                lstrSqlQuery = " INSERT INTO ExceptionLog (MethodName,Description,LoggedTime)values ('" + pstrMethodName + "','" + pstrException + "',convert(datetime,'" + strSCDateTime + "'))";
                objDBHelper = new DBHelper(pstrTrialName);
                objDBHelper.ExecuteNonQuery(lstrSqlQuery);
            }
            catch (Exception exCreateLog)
            {
                WriteLogMessage(exCreateLog.Message);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper.GetConnObject().Close();
                    objDBHelper = null;
                }
            }
        }

        #endregion

        # region GetAllRoles
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAllRoles
        Description : To List all the Roles
        Author : Bhavya D
        Arguments : pstrTrialName
        Returns : List
        --------------------------------------------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public List<Role> GetAllRoles(string pstrClientId, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrRoleNameWhere, int pintStartNum, int pintEndNum)
        {
            DataTable dtblRole = null;
            Role objRole = new Role();
            List<Role> lstRole = new List<Role>();
            int intTotalRecords = 0;
            Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrRoleNameWhere != string.Empty)
                {
                    pstrRoleNameWhere = pstrRoleNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and upper(ROLENAME) like upper('" + pstrRoleNameWhere + "') ";
                }
            }
            try
            {
                DBHelper objDBHelper = new DBHelper();
                dtblRole = objCommonRole.GetAllRoles(pstrClientId, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref intTotalRecords);
                if (dtblRole.Rows.Count > 0)
                {
                    for (var i = 0; i < dtblRole.Rows.Count; i++)
                    {
                        lstRole.Add(new Role { RoleID = Convert.ToString(dtblRole.Rows[i]["RoleID"]), RoleName = Convert.ToString(dtblRole.Rows[i]["RoleName"]), TotalCount = Convert.ToString(intTotalRecords) });
                    }
                }

            }
            catch (Exception ExGetAllRoles)
            {
                WriteLogMessage(ExGetAllRoles.Message);
                CreateLog("CTMSADMIN", "GetAllRoles", ExGetAllRoles.StackTrace);
            }
            return lstRole;
        }

        #endregion


        # region GetAccessRights
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetAccessRights
        Description : To List all the Roles
        Author : Bhavya D
        Arguments : pstrTrialName, pintRoleID, pintGroupId
        Returns : List
        --------------------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public List<AccessRights> GetPrivilege(string pstrClientId, int pintRoleID, string pstrPrivilegeIds)
        {
            DataTable dtblRole = null;
            AccessRights objAccess = new AccessRights();
            List<AccessRights> lstAccess = new List<AccessRights>();
            try
            {
                DBHelper objDBHelper = new DBHelper();
                dtblRole = Acceliant.CoreLibrary.Role.GetGlobalPrivilege(pintRoleID, pstrClientId, pstrPrivilegeIds);

                if (dtblRole.Rows.Count > 0)
                {
                    for (var i = 0; i < dtblRole.Rows.Count; i++)
                    {
                        lstAccess.Add(new AccessRights { PRIVILEGEID = Convert.ToString(dtblRole.Rows[i]["PRIVILEGEID"]), PERMISSION = Convert.ToString(dtblRole.Rows[i]["PERMISSION"]) });
                    }
                }
            }
            catch (Exception ExGetAccessRights)
            {
                WriteLogMessage(ExGetAccessRights.Message);
                CreateLog("CTMSADMIN", "GetAccessRights", ExGetAccessRights.StackTrace);
            }
            return lstAccess;
        }

        #endregion


        # region GetGroupPriviledge
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroupPriviledge
        Description : To List all the Roles
        Author : Bhavya D
        Arguments : pstrTrialName, pintRoleID, pintGroupId
        Returns : List
        --------------------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public List<AccessRights> GetGroupPriviledge(string pstrTrialName, int pintRoleID, string pstrGroupIDs)
        {
            DataTable dtblRole = null;
            AccessRights objAccess = new AccessRights();
            List<AccessRights> lstAccess = new List<AccessRights>();
            Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblRole = objCommonRole.GetPrivilege(pstrTrialName, pintRoleID, pstrGroupIDs);

                if (dtblRole.Rows.Count > 0)
                {
                    for (var i = 0; i < dtblRole.Rows.Count; i++)
                    {
                        lstAccess.Add(new AccessRights { PRIVILEGEID = Convert.ToString(dtblRole.Rows[i]["PRIVILEGEID"]), PERMISSION = Convert.ToString(dtblRole.Rows[i]["PERMISSION"]) });
                    }
                }
            }
            catch (Exception ExGetGroupPriviledge)
            {
                WriteLogMessage(ExGetGroupPriviledge.Message);
                CreateLog(pstrTrialName, "GetGroupPriviledge", ExGetGroupPriviledge.StackTrace);
            }
            return lstAccess;
        }

        #endregion


        # region GetGroupList
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetGroupList
        Description : To List all the Roles
        Author : Bhavya D
        Arguments : pstrTrialName, pstrSortExpression
        Returns : List
        --------------------------------------------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public List<Group> GetGroupList(string pstrTrialName, string pstrSortExpression)
        {
            DataTable dtblGroup = null;
            Group objGroup = new Group();
            List<Group> lstGroup = new List<Group>();
            Acceliant.CoreLibrary.Site objCommonGroup = new Acceliant.CoreLibrary.Site();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblGroup = objCommonGroup.GetSiteGroupListForSqlServer(pstrTrialName, pstrSortExpression);



                if (dtblGroup.Rows.Count > 0)
                {
                    for (var i = 0; i < dtblGroup.Rows.Count; i++)
                    {
                        lstGroup.Add(new Group { GroupID = Convert.ToString(dtblGroup.Rows[i]["GROUPID"]), GroupName = Convert.ToString(dtblGroup.Rows[i]["GROUPNAME"]), Rank = Convert.ToString(dtblGroup.Rows[i]["rank"]) });
                    }
                }

            }
            catch (Exception ExGetGroupList)
            {
                WriteLogMessage(ExGetGroupList.Message);
                CreateLog(pstrTrialName, "GetGroupList", ExGetGroupList.StackTrace);
            }
            return lstGroup;
        }

        #endregion


        #region SaveUserInfo

        /*
        ----------------------------------------------------------------------------------------------
        Function Name : SaveUserInfo
        Description   : Method is used to Create New User 
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrClientID,pstrVwAllSites, pstrLanguage, pstrUserLoginId, pstrFirstName, pstrLastName, pstrTitle, pstrImage, pstrEMail, 
         *              pstrWorkPhone, pstrOtherPhone, pstrFax, pstrNewuserLoginId, pstrPassword, pstrRole, pstrAssignSiteType, 
         *              pstrSelectedSites, pstrSelectedSiteIds, pstrExcludeSites, pstrTimeZone, pstrLMS, pstrUserType, pstrSelectedTrialIds, 
         *              pstrselectedTrials, pstrUserstatus
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage SaveUserInfo(string pstrTrialName, string pstrClientID, string pstrVwAllSites, string pstrLanguage, string pstrUserLoginId, string pstrFirstName, string pstrLastName, string pstrTitle, string pstrImage, string pstrEMail, string pstrWorkPhone, string pstrOtherPhone
           , string pstrFax, string pstrNewuserLoginId, string pstrPassword, string pstrRole, string pstrAssignSiteType, string pstrSelectedSites, string pstrSelectedSiteIds, string pstrExcludeSites, string pstrTimeZone, string pstrLMS, string pstrUserType,
            string pstrSelectedTrials, string pstrSelectedTrialIDs, string pstrExistingTrials, string pstrExistingSelectedTrialIDs, string pstrUserstatus)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
            string lstrCreateNewUser = string.Empty;
            try
            {
                lblnResult = objCommonUser.SaveUserInfo(pstrTrialName, pstrClientID, pstrVwAllSites, pstrLanguage, pstrUserLoginId, pstrFirstName,
                                                     pstrLastName, pstrTitle, pstrImage, pstrEMail, pstrWorkPhone, pstrOtherPhone,
                                                     pstrFax, pstrNewuserLoginId, pstrPassword, pstrRole, pstrAssignSiteType, pstrSelectedSites,
                                                     pstrSelectedSiteIds, pstrExcludeSites, pstrTimeZone, pstrLMS, pstrUserType, pstrUserstatus, pstrSelectedTrialIDs, pstrSelectedTrials, ref lstrCreateNewUser);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = "User Created Succesfully";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrCreateNewUser;
                }
            }
            catch (Exception Excreatesite)
            {
                lblnResult = false;
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = Excreatesite.Message;
                CreateLog(pstrTrialName, "CreateSite", Excreatesite.StackTrace);
            }
            finally
            {
                if (objCommonUser != null)
                {
                    objCommonUser = null;
                }
            }
            return objValidateStatusMessage;
        }



        #endregion


        #region Get Language
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialLanguage
        Description   : Method is used to Get language assigned to Trial
        Author        : Bhavya D
        Arguments     : pstrTrialName
        Returns       : string 
        ----------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public strSingleOutput GetTrialLanguage(string pstrTrialName)
        {

            Common objCommon = new Common();
            strSingleOutput objTrialLanguage = new strSingleOutput();
            string strLanaguge = string.Empty;
            try
            {
                XmlDocument xmlConfigFile = new XmlDocument();
                string strLMSActive = string.Empty;
                string strLMSWEBSERVICEURL = string.Empty;
                objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                Hashtable hshTrialLang = new Hashtable();
                hshTrialLang = objCommon.GetLMSLanguageFromConfig(pstrTrialName);
                strLanaguge = Convert.ToString(hshTrialLang["Language"]);

                objTrialLanguage.strOutput = strLanaguge;

            }
            catch (Exception exValidate)
            {
                WriteLogMessage(exValidate.Message);
                CreateLog(pstrTrialName, "getTrialLanguage", exValidate.StackTrace);
            }
            return objTrialLanguage;
        }

        #endregion


        #region GetAllSecretQuestionFromConfigFile
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetSecretQuestionFromConfigFile
        Description   : Method is used to get secret question for configuration file
        Author        : Bhavya D
        Arguments     : pstrTrialName
        Returns       : List
        ----------------------------------------------------------------------------------------------
        */


        [WebMethod]
        public List<ListSecretQuestion> GetAllSecretQuestionFromConfigFile(string pstrTrialName)
        {
            Acceliant.CoreLibrary.Common objCommon = null;
            List<ListSecretQuestion> objListSecretQuestion = new List<ListSecretQuestion>();
            try
            {
                string[] lstrarrSecQtn = new string[2];
                string[] lstrarrIndex = new string[2];
                List<string> lstrLstfirstSecretQuestion = new List<string>();
                List<string> lstrLstrSecondSecretQuestion = new List<string>();
                objCommon = new Acceliant.CoreLibrary.Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                string[] lstrarrAnswerIndex = new string[2];
                objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                XmlNodeList xmlnodeSecretQuestion1 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem1");
                XmlNodeList xmlnodeSecretQuestion2 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem2");

                int index1 = 0;
                foreach (XmlNode xn in xmlnodeSecretQuestion1)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    lstrLstfirstSecretQuestion.Add(Convert.ToString(arrTest[1]));
                    index1++;
                }
                index1 = 0;
                foreach (XmlNode xn in xmlnodeSecretQuestion2)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    lstrLstrSecondSecretQuestion.Add(Convert.ToString(arrTest[1]));
                    index1++;
                }


                for (var i = 0; i < lstrLstfirstSecretQuestion.Count; i++)
                {
                    objListSecretQuestion.Add(new ListSecretQuestion { SecretQuestion1 = Convert.ToString(lstrLstfirstSecretQuestion[i]), SecretQuestion2 = Convert.ToString(lstrLstrSecondSecretQuestion[i]), SecQuesNumber = Convert.ToString(i + 1) });
                }
            }
            catch (Exception exGetSecretQuestionFromConfigFile)
            {
                WriteLogMessage(exGetSecretQuestionFromConfigFile.Message);
                CreateLog(pstrTrialName, "GetSecretQuestionFromConfigFile", exGetSecretQuestionFromConfigFile.StackTrace);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
            return objListSecretQuestion;
        }

        #endregion




        #region GetDataFromConfigFile
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetDataFromConfigFile
        Description   : Method is used to get secret question for configuration file
        Author        : Bhavya D
        Arguments     : pstrTrialName, strTagNames
        Returns       : String[]
        ----------------------------------------------------------------------------------------------
        */


        [WebMethod]
        public String[] GetDataFromConfigFile(string pstrTrialName, string strTagNames)
        {
            if (strTagNames == null) return null;
            string[] lstrarrTag = strTagNames.Split(',');
            int lintTagCountId = lstrarrTag.Count();
            string[] lstrarrTagValues = new string[lintTagCountId];
            Acceliant.CoreLibrary.Common objCommon = null;
            try
            {
                objCommon = new Acceliant.CoreLibrary.Common();
                XmlDocument xmlConfigFile = new XmlDocument();
                objCommon.GetDataFromConfig(pstrTrialName, ref xmlConfigFile);
                for (var i = 0; i < lintTagCountId; i++)
                {
                    XmlNodeList xmlnodeTagValue = xmlConfigFile.GetElementsByTagName(lstrarrTag[i]);

                    foreach (XmlNode xn in xmlnodeTagValue)
                    {
                        lstrarrTagValues[i] = xn.InnerText;
                    }
                }
            }
            catch (Exception exGetDataFromConfigFile)
            {
                WriteLogMessage(exGetDataFromConfigFile.Message);
                CreateLog(pstrTrialName, "GetDataFromConfigFile", exGetDataFromConfigFile.StackTrace);
            }
            return lstrarrTagValues;
        }
        #endregion

        /*--------------------------------------------------------------------------------------------------------------------------------
            Function Name : convertStringToDataTable       
            Description   : To convert strind to Data Table for single argument
            Author        : Bhavya D 
            Arguments     : data     
            Returns       : DataTable
         -------------------------------------------------------------------------------------------------------------------------------- 
         */


        public static DataTable convertStringToDataTable(string data)
        {

            DataTable dt = new DataTable();

            dt.Columns.Add("Column1");

            foreach (string row in data.Split(','))
            {

                dt.Rows.Add(row);

            }
            return dt;
        }

        /*--------------------------------------------------------------------------------------------------------------------------------
                Function Name : convertStringToDataTable       
                Description   : To convert strind to Data Table for two argument
                Author        : Bhavya D
                Arguments     : strData1,strData2     
                Returns       : DataTable
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        public static DataTable convertStringToDataTable(string strColNames, string strData)
        {

            DataTable dt = new DataTable();

            string[] arrColNames = strColNames.Split(',');
            string[] arrData = strData.Split(',');


            for (var i = 0; i < arrColNames.Length; i++)
            {


                dt.Columns.Add(arrColNames[i]);

            }

            DataRow dtRow = dt.NewRow();
            for (var i = 0; i < arrColNames.Length; i++)
            {


                dtRow[arrColNames[i]] = arrData[i];

            }
            dt.Rows.Add(dtRow);


            return dt;
        }

        /*--------------------------------------------------------------------------------------------------------------------------------
                  Function Name : convertStringToDataTable       
                  Description   : To convert strind to Data Table for three argument
                  Author        : Bhavya D
                  Arguments     : strColNames,strData1,strData2,strData3     
                  Returns       : DataTable
         -------------------------------------------------------------------------------------------------------------------------------- 
         */

        public static DataTable convertStringToDataTable(string strColNames, string strData1, string strData2, string strData3)
        {

            DataTable dt = new DataTable();

            string[] arrColNames = strColNames.Split(',');
            string[] arrData1 = strData1.Split(',');
            string[] arrData2 = strData2.Split(',');
            string[] arrData3 = strData3.Split(',');
            for (var i = 0; i < arrColNames.Length; i++)
            {
                dt.Columns.Add(arrColNames[i]);
            }
                for (var j = 0; j < arrData1.Length; j++)
                {
                    DataRow dtRow = dt.NewRow();
                    dtRow[arrColNames[0]] = arrData1[j];
                    dtRow[arrColNames[1]] = arrData2[j];
                    dtRow[arrColNames[2]] = arrData3[j];
                    dt.Rows.Add(dtRow);
                }
            return dt;
        }

        #region TransformSREXML
        /*
        ---------------------------------------------------------------------------------------------------------
        Function Name : TransformSREXML
        Description   : Method is used to get secret question for configuration file
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, intRoleID
        Returns       : void
        ----------------------------------------------------------------------------------------------------------
        */


        [WebMethod]
        public TransformSRE TransformSREXML(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string strRoleID)
        {
            string pstrSectionName = "";
            string pstrDataFilesPath = "";
            string lstrServerPath = string.Empty;
            string lstrScriptFilePath = string.Empty;
            CTAdmin objCTAdmin = new CTAdmin();
            lstrServerPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
            pstrDataFilesPath = lstrServerPath + pstrTrialName + "\\DeployedForms\\MobileApp\\";
            lstrScriptFilePath = lstrServerPath + pstrTrialName + "\\DeployedForms\\ScriptFiles";
            var lstrLocalPath = System.Web.HttpContext.Current.Server.MapPath("");
            //copyDirectory(lstrScriptFilePath, lstrLocalPath, "\\MobApp1.js");
            DBHelper objDBHelper = null;
            bool pblnHeader = false;
            bool pblnShowSecondPass = false;
            bool pblnWithData = true;
            string pstrSiteType = "E";
            string pstrDelView = "N";
            string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200,2123";
            string pstrOutputHTML = string.Empty;
            string pstrFieldID = string.Empty;
            string pstrFieldName = string.Empty;
            string pstrDataType = string.Empty;
            TransformSRE objSREOutput = new TransformSRE();
            try
            {
                Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
                DataTable pdtblPrivileges = objCommonRole.GetPrivilege(pstrTrialName, Convert.ToInt32(strRoleID), strPrivilegeIDs);
                objDBHelper = new DBHelper(pstrTrialName);
                SectionManagement objSecMgmt = new SectionManagement();
                FieldManagement objFieldMgmt = new FieldManagement();
                string pstrSectionStatus = string.Empty;
                int pintCurrentSec = 0;

                objSecMgmt.GetSectionStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref pstrSectionStatus, ref pintCurrentSec);
                pstrSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
                DataTable ldtblCRFFields = new DataTable();
                objFieldMgmt.GetFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref ldtblCRFFields, objDBHelper);

                if (ldtblCRFFields.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblCRFFields.Rows.Count; i++)
                    {
                        pstrFieldID = pstrFieldID + "," + Convert.ToString(ldtblCRFFields.Rows[i]["FIELDID"]);
                        pstrFieldName = pstrFieldName + "," + Convert.ToString(ldtblCRFFields.Rows[i]["FIELDNAME"]);
                        pstrDataType = pstrDataType + "," + Convert.ToString(ldtblCRFFields.Rows[i]["DATATYPE"]);
                    }
                }
                pstrFieldID = pstrFieldID.Substring(1, pstrFieldID.Length - 1);
                pstrFieldName = pstrFieldName.Substring(1, pstrFieldName.Length - 1);
                Acceliant.CoreLibrary.CRFHandler objCRFHandler = new Acceliant.CoreLibrary.CRFHandler("EPRO", pstrFieldID);
                objCRFHandler.BindSREXSLContainer(pstrTrialName, ref pstrOutputHTML, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                               pstrDataFilesPath, pblnHeader, pblnShowSecondPass, pblnWithData, pstrSiteType, pstrDelView, pdtblPrivileges, pstrSectionStatus);
                string strSREHtml = pstrOutputHTML.ToString();
                strSREHtml.Substring(1, 10);
                objSREOutput.HTMLOutput = strSREHtml;
                objSREOutput.FieldID = pstrFieldID;
                objSREOutput.FieldName = pstrFieldName;
                objSREOutput.SecStatus = pstrSectionStatus;
                objSREOutput.FieldDataType = pstrDataType;
            }
            catch (Exception TransformSREXML)
            {
                WriteLogMessage(TransformSREXML.Message);
                CreateLog(pstrTrialName, "TransformSREXML", TransformSREXML.StackTrace);
            }

            return objSREOutput;
        }
        #endregion


        #region TransformMREXML
        /*
        ---------------------------------------------------------------------------------------------------------
        Function Name : TransformMREXML
        Description   : Method is used to get secret question for configuration file
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, intRoleID
        Returns       : void
        ----------------------------------------------------------------------------------------------------------
        */


        [WebMethod]
        public TransformSRE TransformMREXML(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string strRoleID)
        {
            string pstrSectionName = string.Empty;
            string pstrDataFilesPath = string.Empty;
            CTAdmin objCTAdmin = new CTAdmin();
            pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
            pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DeployedForms\\MobileApp\\";
            DBHelper objDBHelper = null;
            bool pblnShowSecondPass = false;
            bool pblnWithData = true;
            string pstrSiteType = "E";
            string pstrDelView = "N";
            string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200,2123";
            string pstrOutputHTML = string.Empty;
            string pstrFieldID = string.Empty;
            string pstrFieldName = string.Empty;
            string pstrMRTableName = string.Empty;
            string pstrMRTableId = string.Empty;
            string pstrMRType = string.Empty;
            string pstrNoOfRows = "1";
            int pIntTotRows = 0;
            TransformSRE objSREOutput = new TransformSRE();
            try
            {
                Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
                DataTable pdtblPrivileges = objCommonRole.GetPrivilege(pstrTrialName, Convert.ToInt32(strRoleID), strPrivilegeIDs);
                objDBHelper = new DBHelper(pstrTrialName);
                SectionManagement objSecMgmt = new SectionManagement();
                FieldManagement objFieldMgmt = new FieldManagement();
                string pstrSectionStatus = string.Empty;
                int pintCurrentSec = 0;
                int lintRowCount = 0;

                objSecMgmt.GetSectionStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref pstrSectionStatus, ref pintCurrentSec);
                objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRTableName, ref pstrMRTableId);
                objSecMgmt.GetMRTypeAndFixedRows(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRType, ref pstrNoOfRows);
                if (pstrSectionStatus != "Incomplete")
                {
                    lintRowCount = objSecMgmt.GetMaxRowCount(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrMRTableName);
                }
                pstrSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
                DataTable ldtblCRFFields = new DataTable();
                objFieldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref ldtblCRFFields);
                if (ldtblCRFFields.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblCRFFields.Rows.Count; i++)
                    {
                        pstrFieldID = pstrFieldID + "," + Convert.ToString(ldtblCRFFields.Rows[i]["COLUMNID"]);
                        pstrFieldName = pstrFieldName + "," + Convert.ToString(ldtblCRFFields.Rows[i]["COLUMNNAME"]);
                    }
                }
                pstrFieldID = pstrFieldID.Substring(1, pstrFieldID.Length - 1);
                pstrFieldName = pstrFieldName.Substring(1, pstrFieldName.Length - 1);
                Acceliant.CoreLibrary.CRFHandler objCRFHandler = new Acceliant.CoreLibrary.CRFHandler("EPRO", pstrFieldID, pstrLoginID);

                objCRFHandler.BindMREXSLContainer(pstrTrialName, pstrLanguage, ref pstrOutputHTML, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                               pstrDataFilesPath, pstrMRTableName, ShowMRE.OnlyMRE, Convert.ToInt16(pstrNoOfRows), pstrSectionStatus, pblnShowSecondPass, pblnWithData, 1, "", pstrDelView, pstrSiteType, pdtblPrivileges, pstrMRType, 10, ref pIntTotRows);
                string strMREHtml = pstrOutputHTML.ToString();
                strMREHtml.Substring(1, 10);
                if (pstrMRType == "DefinedSeries")
                {
                    string lstrDeleteIcon = @"<div name=""btnDeleteRow"" id=""btnDeleteRow""><i class=""ion-close-circled custom-icon-CRF"" ng-model=""btnDeleteRecBtn"" ng-click="" DeleteRec($index);"" /></div>";
                    strMREHtml = strMREHtml.Replace(lstrDeleteIcon, "");
                }
                objSREOutput.HTMLOutput = strMREHtml;
                objSREOutput.FieldID = pstrFieldID;
                objSREOutput.FieldName = pstrFieldName;
                objSREOutput.SecStatus = pstrSectionStatus;
                objSREOutput.RowCount = Convert.ToString(lintRowCount);
                objSREOutput.FixedRowCount = pstrNoOfRows;
            }
            catch (Exception TransformMREXML)
            {
                WriteLogMessage(TransformMREXML.Message);
                CreateLog(pstrTrialName, "TransformMREXML", TransformMREXML.StackTrace);
            }

            return objSREOutput;
        }
        #endregion

        #region TransformSREXMLOffline
        /*
        ---------------------------------------------------------------------------------------------------------
        Function Name : TransformSREXMLOffline
        Description   : Method is used to get secret question for configuration file
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, intRoleID
        Returns       : void
        ----------------------------------------------------------------------------------------------------------
        */


        [WebMethod]
        public TransformSRE TransformSREXMLBlank(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string strRoleID)
        {

            string pstrSectionName = string.Empty;
            string pstrDataFilesPath = string.Empty;
            CTAdmin objCTAdmin = new CTAdmin();
            pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
            pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DeployedForms\\MobileApp\\";
            DBHelper objDBHelper = null;
            bool pblnHeader = false;
            bool pblnShowSecondPass = false;
            bool pblnWithData = true;
            string pstrSiteType = "E";
            string pstrDelView = "N";
            string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200,2123";
            string pstrOutputHTML = string.Empty;
            string pstrFieldID = string.Empty;
            string pstrFieldName = string.Empty;
            TransformSRE objSREOutput = new TransformSRE();


            try
            {
                Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
                DataTable pdtblPrivileges = objCommonRole.GetPrivilege(pstrTrialName, Convert.ToInt32(strRoleID), strPrivilegeIDs);
                objDBHelper = new DBHelper(pstrTrialName);
                SectionManagement objSecMgmt = new SectionManagement();
                FieldManagement objFieldMgmt = new FieldManagement();
                pstrSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
                DataTable ldtblCRFFields = new DataTable();
                objFieldMgmt.GetFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref ldtblCRFFields, objDBHelper);
                if (ldtblCRFFields.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblCRFFields.Rows.Count; i++)
                    {
                        pstrFieldID = pstrFieldID + "," + Convert.ToString(ldtblCRFFields.Rows[i]["FIELDID"]);
                        pstrFieldName = pstrFieldName + "," + Convert.ToString(ldtblCRFFields.Rows[i]["FIELDNAME"]);
                    }
                }
                pstrFieldID = pstrFieldID.Substring(1, pstrFieldID.Length - 1);
                pstrFieldName = pstrFieldName.Substring(1, pstrFieldName.Length - 1);
                Acceliant.CoreLibrary.CRFHandler objCRFHandler = new Acceliant.CoreLibrary.CRFHandler("EPRO", pstrFieldID);

                objCRFHandler.BindSREXSLContainer(pstrTrialName, ref pstrOutputHTML, pstrSectionName, "000", pstrVisitID, pstrSectionID, pstrVersionID,
                                               pstrDataFilesPath, pblnHeader, pblnShowSecondPass, pblnWithData, pstrSiteType, pstrDelView, pdtblPrivileges, "Incomplete");
                string strSREHtml = pstrOutputHTML.ToString();
                strSREHtml.Substring(1, 10);
                objSREOutput.HTMLOutput = strSREHtml;
                objSREOutput.FieldID = pstrFieldID;
                objSREOutput.FieldName = pstrFieldName;
            }


            catch (Exception TransformSREXMLBlank)
            {
                WriteLogMessage(TransformSREXMLBlank.Message);
                CreateLog(pstrTrialName, "TransformSREXMLBlank", TransformSREXMLBlank.StackTrace);
            }

            return objSREOutput;
        }
        #endregion

        #region GetFieldsHTML
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetFieldsHTML
        Description   : Method is used to get secret question for configuration file
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, intRoleID
        Returns       : string
        ----------------------------------------------------------------------------------------------
        */


        [WebMethod]
        public strSingleOutput GetFieldsHTML(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string strMRRowID)
        {

            string pstrOutputHTML = string.Empty;
            strSingleOutput objHTMLOutput = new strSingleOutput();


            try
            {
                Acceliant.CoreLibrary.CRFHandler objCRFHandler = new Acceliant.CoreLibrary.CRFHandler();
                Acceliant.CoreLibrary.FieldManagement objFldMgmt = new Acceliant.CoreLibrary.FieldManagement();
                DBHelper objDBHelper = null;
                DataTable ldtblField = null;
                string lstrField = string.Empty;
                objFldMgmt.GetFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref ldtblField, objDBHelper);
                objCRFHandler.GetField(pstrTrialName, Convert.ToInt32(pstrCRFObjectID), Convert.ToInt32(pstrVisitID), Convert.ToInt32(pstrSectionID), ldtblField, Convert.ToInt32(pstrVersionID), 0, ResolvePage.ChangeDataWithoutQuery, ref pstrOutputHTML);
                string test = pstrOutputHTML.ToString();
                objHTMLOutput.strOutput = test;
            }


            catch (Exception GetFieldsHTML)
            {
                WriteLogMessage(GetFieldsHTML.Message);
                CreateLog(pstrTrialName, "GetFieldsHTML", GetFieldsHTML.StackTrace);
            }

            return objHTMLOutput;
        }
        #endregion

        #region CreateRole

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : CreateRole
        Description   : Method is used to Create New Role 
        Author        : Bhavya D
        Arguments     : pstrClientID, pstrLanguage, pstrUserLoginId, pstrRoleName, pstrarrPrivelageID,pstrarrPermission
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage CreateRole(string pstrClientID, string pstrRoleName, string pstrUserLoginId, string pstrLanguage, string pstrPrivelageIDs, string pstrPermissions, string strInsertUpdateFlag, string strRoleID)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
            string lstrCreateNewRole = string.Empty;
            try
            {
                string[] pstrarrPrivelageID = pstrPrivelageIDs.Split(',');
                string[] pstrarrPermission = pstrPermissions.Split(',');
                lblnResult = objCommonRole.CreateRole(pstrRoleName, pstrUserLoginId, pstrClientID, pstrLanguage, pstrarrPrivelageID, pstrarrPermission, strInsertUpdateFlag, Convert.ToInt32(strRoleID), ref lstrCreateNewRole);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrCreateNewRole;
                }
            }
            catch (Exception ExcreateRole)
            {
                lblnResult = false;
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExcreateRole.Message;
                CreateLog("CTMSADMIN", "CreateRole", ExcreateRole.StackTrace);
            }
            finally
            {
                if (objCommonRole != null)
                {
                    objCommonRole = null;
                }
            }
            return objValidateStatusMessage;
        }



        #endregion

        #region DeleteRole

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : DeleteRole
        Description   : Method is used to Delete Role 
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLanguage, pstrUserLoginId, pstrRoleId, pstrRoleName
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage DeleteRole(string pstrClientID, string pstrLanguage, string pstrUserLoginId, string strRoleID, string pstrRoleName)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
            string lstrDeleteRole = string.Empty;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string strResourceDesc = string.Empty;
            string strMsg = string.Empty;
            strMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ROLEDELETESUCCESSMSG", ref strResourceDesc);
            try
            {
                lblnResult = objCommonRole.DeleteRole(pstrClientID, pstrLanguage, pstrUserLoginId, Convert.ToInt32(strRoleID), pstrRoleName, ref lstrDeleteRole);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = strMsg;
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrDeleteRole;
                }
            }
            catch (Exception ExDeleteRole)
            {
                lblnResult = false;
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExDeleteRole.Message;
                CreateLog("CTMSADMIN", "DeleteRole", ExDeleteRole.StackTrace);
            }
            finally
            {
                if (objCommonRole != null)
                {
                    objCommonRole = null;
                }
            }
            return objValidateStatusMessage;
        }



        #endregion

        #region GetMailList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetMailList       
                  Description   : To Get All Mail List
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pstrFolderId,pstrSortExpression,pstrAdditionalWhereCondition,
                  *                pstrFromWhere,pstrMsgSubjWhere,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
*/

        [WebMethod]
        public List<Mail> GetMailList(string pstrTrialName, string pstrLoginID, string pstrFolderId, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrFromWhere, string pstrMsgSubjWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblMail = null;
            Mail objMailList = new Mail();
            List<Mail> llstMailInboxList = new List<Mail>();
            Int32 lintTotalCount = 0;
            var lstrSort = new List<KeyValuePair<string, string>>();
            lstrSort.Add(new KeyValuePair<string, string>("FromId", "FROMLOGINID"));
            lstrSort.Add(new KeyValuePair<string, string>("ToId", "TOLOGINID"));
            lstrSort.Add(new KeyValuePair<string, string>("DateTime", "DATERECEIVED"));
            lstrSort.Add(new KeyValuePair<string, string>("MsgSubject", "MESSAGESUBJECT"));
            lstrSort.Add(new KeyValuePair<string, string>("MessageID", "MESSAGEID"));
            lstrSort.Add(new KeyValuePair<string, string>("FromId Desc", "FROMLOGINID DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("ToId Desc", "TOLOGINID DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("DateTime Desc", "DATERECEIVED DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("MsgSubject Desc", "MESSAGESUBJECT DESC"));
            foreach (KeyValuePair<string, string> kvp in lstrSort)
            {
                if (pstrSortExpression == kvp.Key)
                {
                    pstrSortExpression = kvp.Value;
                    break;
                }
            }
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrFromWhere != string.Empty)
                {
                    pstrFromWhere = pstrFromWhere.Replace('*', '%');
                    if (pstrFolderId == "2")
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " AND upper(FOLDERDETAILS.TOLOGINID) like upper('" + pstrFromWhere + "') ";
                    else
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " AND upper(FOLDERDETAILS.FROMLOGINID) like upper('" + pstrFromWhere + "') ";
                }
                if (pstrMsgSubjWhere != string.Empty)
                {
                    pstrMsgSubjWhere = pstrMsgSubjWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " AND upper(FOLDERDETAILS.MESSAGESUBJECT) like upper('" + pstrMsgSubjWhere + "') ";
                }
            }
            try
            {
                Acceliant.CoreLibrary.Mail objCommonMail = new Acceliant.CoreLibrary.Mail();
                ldtblMail = objCommonMail.GetMailList(pstrTrialName, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount, "", "5.5", Convert.ToInt32(pstrFolderId), pstrLoginID);

                if (ldtblMail.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblMail.Rows.Count; i++)
                    {
                        llstMailInboxList.Add(new Mail { FromId = Convert.ToString(ldtblMail.Rows[i]["FROMLOGINID"]), ToId = Convert.ToString(ldtblMail.Rows[i]["TOLOGINID"]), DateTime = Convert.ToString(ldtblMail.Rows[i]["MessageReceivedDateTime"]), MsgSubject = Convert.ToString(ldtblMail.Rows[i]["MESSAGESUBJECT"]), Rank = Convert.ToString(ldtblMail.Rows[i]["Rank"]), IsRead = Convert.ToString(ldtblMail.Rows[i]["ISREAD"]), MessageID = Convert.ToString(ldtblMail.Rows[i]["MESSAGEID"]), ReadReceipt = Convert.ToString(ldtblMail.Rows[i]["READRECEIPTREQUIRED"]), TotalRecord = Convert.ToString(lintTotalCount) });
                    }
                }
            }
            catch (Exception exGetMailList)
            {
                WriteLogMessage(exGetMailList.Message);
                CreateLog(pstrTrialName, "GetMailList", exGetMailList.StackTrace);
            }
            return llstMailInboxList;
        }

        #endregion

        public static void copyDirectory(string Src, string Dst,string strFileName)
        {

            String[] Files;
            if (Dst[Dst.Length - 1] != Path.DirectorySeparatorChar)
                Dst += Path.DirectorySeparatorChar;
            if (!Directory.Exists(Dst)) Directory.CreateDirectory(Dst);
            Files = Directory.GetFileSystemEntries(Src);
            foreach (string Element in Files)
            {
                if (strFileName != string.Empty)
                {
                    if (Src + strFileName == Element)
                    {
                        if (File.Exists(Dst + strFileName))
                            File.Delete(Dst + strFileName);
                        File.Copy(Element, Dst + Path.GetFileName(Element), true);
                    }
                }
                else
                {
                    // Sub directories
                    if (Directory.Exists(Element))
                        copyDirectory(Element, Dst + Path.GetFileName(Element), "");
                    else
                        File.Copy(Element, Dst + Path.GetFileName(Element), true);
                }
            }
        }

        #region ShowMsgDetail

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : ShowMsgDetail       
                  Description   : To Get Message Details
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrMessageID
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
*/

        [WebMethod]
        public List<ShowMail> ShowMsgDetail(string pstrTrialName, string pstrLoginID, string pstrMessageID, string pstrLanguage, string pstrIsRead, string pstrReadReceipt)
        {
            DataTable ldtblMail = null;
            ShowMail objShowMail = new ShowMail();
            List<ShowMail> llstShowMailInbox = new List<ShowMail>();
            string pstrToUserIds = string.Empty;
            string pstrCCUserIds = string.Empty;
            string pstrDataFilesPath = string.Empty;
            string strResourceDesc = string.Empty;
            string strName = string.Empty;
            int lintStart = 0;
            int lintEnd = 0;
            string lstrFileName = string.Empty;
            CTAdmin objCTAdmin = new CTAdmin();
            var lstrLocalPath = System.Web.HttpContext.Current.Server.MapPath("");
            lstrLocalPath = lstrLocalPath + "\\Mail";

            try
            {
                Acceliant.CoreLibrary.Mail objCommonMail = new Acceliant.CoreLibrary.Mail();
                ldtblMail = objCommonMail.ShowMessageDetails(pstrTrialName, "5.5", pstrMessageID, ref pstrToUserIds, ref pstrCCUserIds);
                objCommonMail.ShowReadReceipt(pstrTrialName, pstrLoginID, pstrLanguage, Convert.ToInt32(pstrMessageID), pstrIsRead, pstrReadReceipt);

                if (ldtblMail.Rows.Count > 0)
                {
                    string lstrMessageBody = string.Empty;
                    string lstrFromLoginId = string.Empty;
                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    strName = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SYSTEM", ref strResourceDesc);
                    for (var i = 0; i < ldtblMail.Rows.Count; i++)
                    {
                        lstrMessageBody = Convert.ToString(ldtblMail.Rows[i]["MESSAGEBODY"]).Replace("**", "<br>").Replace("\n", "<br>");
                        lstrFromLoginId = Convert.ToString(ldtblMail.Rows[i]["FROMLOGINID"]);
                        pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                        if (lstrFromLoginId.ToUpper() == strName.ToUpper())
                        {
                            pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DataManager\\";
                            lintStart = lstrMessageBody.IndexOf("')");
                            lintEnd = lstrMessageBody.IndexOf("</A>");
                            lstrFileName = lstrMessageBody.Substring((lintStart+4),(lintEnd-(lintStart+3)-1));
                            copyDirectory(pstrDataFilesPath, lstrLocalPath,lstrFileName);
                        }
                        else
                        {
                            pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\Mail";
                            copyDirectory(pstrDataFilesPath, lstrLocalPath,"");
                        }
                        llstShowMailInbox.Add(new ShowMail { FromLoginID = lstrFromLoginId, DateSent = Convert.ToString(ldtblMail.Rows[i]["DATESENT"]), MsgSubj = Convert.ToString(ldtblMail.Rows[i]["MESSAGESUBJECT"]), MsgBody = lstrMessageBody, AttachmentName1 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTNAME1"]), AttachmentId1 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTID1"]), AttachmentName2 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTNAME2"]), AttachmentId2 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTID2"]), AttachemtSerialNo = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTSERIALNO"]), ToUserId = pstrToUserIds, CCUserId = pstrCCUserIds, DataFilePath = lstrFileName, AcceliantDataPath = pstrDataFilesPath });
                    }
                }
            }
            catch (Exception exShowMail)
            {
                WriteLogMessage(exShowMail.Message);
                CreateLog(pstrTrialName, "ShowMsgDetail", exShowMail.StackTrace);
            }
            return llstShowMailInbox;
        }

        #endregion

        #region SendMail

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : SendMail       
                  Description   : To Send Message 
                  Author        : Bhavya D 
                  Arguments     : pstrSessionId, pstrTrialName,pstrLoginID, pstrTo, pstrMessageSubject, pstrMessageBody
                  Returns       : string
        -------------------------------------------------------------------------------------------------------------------------------- 
*/

        [WebMethod]
        public ValidateStatusMessage SendMail(string pstrSessionId, string pstrTrialName, string pstrLoginID, string pstrTo, string pstrMessageSubject, string pstrMessageBody)
        {
            int pintMail = 0;
            ValidateStatusMessage objSendMail = new ValidateStatusMessage();
            try
            {
                Acceliant.CoreLibrary.Mail objCommonMail = new Acceliant.CoreLibrary.Mail();
                pintMail = objCommonMail.SendMailFromCTForms(pstrSessionId, pstrTrialName, pstrLoginID, pstrTo, pstrMessageSubject, pstrMessageBody, TimeZoneUtility.GetUTC());
                if (pintMail > 0)
                {
                    objSendMail.Status = "Success";
                }
                else
                {
                    objSendMail.Status = "Failed";
                }
            }
            catch (Exception exSendMail)
            {
                WriteLogMessage(exSendMail.Message);
                CreateLog(pstrTrialName, "SendMail", exSendMail.StackTrace);
            }
            return objSendMail;
        }

        #endregion


        #region GetSectionType

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetSectionType       
                  Description   : To get Section type as MRE or SRE 
                  Author        : Bhavya D 
                  Arguments     : pstrTrialName,pstrSectionId,pstrCRFObjectID, pstrVisitID, pstrVersionID
                  Returns       : string
        -------------------------------------------------------------------------------------------------------------------------------- 
*/

        [WebMethod]
        public SectionDetail GetSectionType(string pstrTrialName, string pstrSectionId, string pstrCRFObjectID, string pstrVisitID, string pstrVersionID)
        {
            string pstrSectionType = string.Empty;
            string pstrMRType = string.Empty;
            string pstrNoOfRows = string.Empty;
            SectionDetail objGetSectionType = new SectionDetail();
            DataTable dtblVisitInfo = new DataTable();
            int lintNotesCount = 0;
            int lintAttachmentCount = 0;
            try
            {
                Acceliant.CoreLibrary.SectionManagement objCommonSecMgmt = new Acceliant.CoreLibrary.SectionManagement();
                Acceliant.CoreLibrary.VisitManagement objVisitDetail = new Acceliant.CoreLibrary.VisitManagement();
                objVisitDetail.GetVisitInfoForVisitID(pstrTrialName, pstrCRFObjectID, pstrVisitID, ref dtblVisitInfo);
                objCommonSecMgmt.GetSectionType(pstrTrialName, pstrSectionId, pstrVersionID, ref pstrSectionType);
                if (pstrSectionType != "SRE")
                {
                    objCommonSecMgmt.GetMRTypeAndFixedRows(pstrTrialName, pstrSectionId, pstrVersionID, ref pstrMRType, ref pstrNoOfRows);
                }
                objCommonSecMgmt.GetNotesAttachementInfo(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionId, ref lintNotesCount, ref lintAttachmentCount);
                objGetSectionType.SectionType = pstrSectionType;
                objGetSectionType.MRType = pstrMRType;
                objGetSectionType.SectionVisitDate = dtblVisitInfo.Rows[0]["VISITDATE"].ToString();
                objGetSectionType.HasNotes = Convert.ToString(lintNotesCount);
                objGetSectionType.HasAttachment = Convert.ToString(lintAttachmentCount);
            }
            catch (Exception exGetSectionType)
            {
                WriteLogMessage(exGetSectionType.Message);
                CreateLog(pstrTrialName, "GetSectionType", exGetSectionType.StackTrace);
            }
            return objGetSectionType;
        }

        #endregion




        #region GetCRFObjectId
        /* 
        -----------------------------------------------------------------------------------------------
         Function Name  : GetCRFObjectId
         Description    : To Get CRF Object Id Using Subject ID for offline mobile app using trial  name
         Author         : Bhavya D
         Arguments      : pstrTrialName,pstrSubjectId
         Returns        : String
       ---------------------------------------------------------------------------------------------------
      */
        [WebMethod]
        public strSingleOutput GetCRFObjectId(string pstrTrialName, string pstrSubjectId)
        {
            strSingleOutput objStrOutput = new strSingleOutput();
            string pstrCRFObjectId = string.Empty;
            Acceliant.CoreLibrary.Subject objSubject = new Acceliant.CoreLibrary.Subject();
            try
            {
                objSubject.GetCRFObjectId(pstrTrialName, pstrSubjectId, ref pstrCRFObjectId);
                objStrOutput.strOutput = pstrCRFObjectId;
            }
            catch (Exception ExGetCRFObjectId)
            {
                WriteLogMessage(ExGetCRFObjectId.Message);
                CreateLog(pstrTrialName, "ExCreateSubjects", ExGetCRFObjectId.StackTrace);
            }
            return objStrOutput;
        }
        #endregion

        #region SubmitCRF
        /*
        ------------------------------------------------------------------------------------------------------------
        Function Name : SubmitCRF
        Description   : Method is used to Update the CRF Information
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrLanguage,pstrCRFObjectID,pstrVisitID,
          *             pstrSectionID,pstrFieldNames,pstrFieldData,pstrVersionID,pstrLoginID,
          *             pstrMRSubmitValue,pstrSubmitFlag,pstrVisitDate,pstrSecStatus,pstrSiteType,pstrChangeReason
        Returns       : String
        -------------------------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public ValidateStatusMessage SubmitCRF(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID,
              string pstrSectionID, string pstrFieldNames, string pstrFieldData, string pstrVersionID, string pstrLoginID,
              string pstrMRSubmitValue, string pstrSubmitFlag, string pstrVisitDate, string pstrSecStatus, string pstrSiteType, string pstrChangeReason, string pstrMissingValue, string pstrMissingReason)
        {
            string pstrSectionName = string.Empty;
            string pstrMRETableName = string.Empty;
            string strMRTableID = string.Empty;
            string strMRRowID = string.Empty;
            Acceliant.CoreLibrary.CRFHandler objSubmitCRF = new Acceliant.CoreLibrary.CRFHandler();
            SectionManagement objSecMgmt = new SectionManagement();
            FieldManagement objFldMgmt = new FieldManagement();
            pstrSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
            pstrSectionName = "CRF_" + pstrSectionName;
            Common objCommon = new Common();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            DataTable objDataTable = new DataTable();
            DataTable objMREMissingData = null;
            DataTable objMREData = new DataTable();
            DataTable objSREMissingData = new DataTable();
            DataTable objPageInfo = null;
            DataTable dtFieldList = null;
            string lstrMissingColName = "FIELDNAME,MISSINGVALUE,MISSINGREASON";
            try
            {
                if (pstrMRSubmitValue != "NoMR")
                {
                    objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRETableName, ref strMRTableID);
                    objFldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref dtFieldList);
                    objMREData.Columns.Add("ROW_ID");
                    string strEditRowID = string.Empty;
                    foreach (DataRow objDRow in dtFieldList.Rows)
                    {
                        objMREData.Columns.Add(objDRow["COLUMNNAME"].ToString());
                    }
                    string[] strMRFieldValues = pstrMRSubmitValue.Split(';');
                    for (int iter = 1; iter <= strMRFieldValues.Length; iter++)
                    {
                        DataRow objMREDRow = objMREData.NewRow();
                        if (strEditRowID.Equals(string.Empty))
                            strMRRowID = iter.ToString();
                        else
                            strMRRowID = strEditRowID;

                        objMREDRow["ROW_ID"] = strMRRowID;

                        int i = 0;
                        string[] strMRFieldValue = strMRFieldValues[iter - 1].Split(',');
                        foreach (DataRow objDRow in dtFieldList.Rows)
                        {
                            objMREDRow[objDRow["COLUMNNAME"].ToString()] = Convert.ToString(strMRFieldValue[i]);
                            i = i + 1;
                        }
                        objMREData.Rows.Add(objMREDRow);
                    }
                    objMREData.AcceptChanges();
                }
                else
                    objMREData = null;
                objDataTable = convertStringToDataTable(pstrFieldNames, pstrFieldData);
                objSREMissingData = convertStringToDataTable(lstrMissingColName, pstrFieldNames, pstrMissingValue, pstrMissingReason);
                int intCount = objDataTable.Columns.Count;
                int intRowCount = objDataTable.Rows.Count;
                if (pstrSubmitFlag != "ChangeData")
                {
                    objSubmitCRF.SubmitCRFData(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrSectionName, pstrMRETableName, objDataTable, objSREMissingData, objMREMissingData, objMREData, SubmitFlag.Submit,
                                                                        "Scheduled", pstrVersionID, false, objPageInfo, "Mobile", pstrLoginID, "0", pstrVisitDate, pstrSecStatus, pstrSiteType, "0");
                }
                else
                {
                    objSubmitCRF.SubmitChangeData(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrSectionName, pstrMRETableName, objDataTable, objMREData,
                                                                   objSREMissingData, objMREMissingData, pstrVersionID, pstrChangeReason, "MOBILE", pstrLoginID, "Scheduled", pstrVisitDate, pstrSiteType, "0");
                }
                objUpValidateStatusMessage.Status = "Success";
            }
            catch (Exception ExUpdateSite)
            {
                WriteLogMessage(ExUpdateSite.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExUpdateSite.Message;
                CreateLog(pstrTrialName, "UpdateSite", ExUpdateSite.StackTrace);
            }
            finally
            {
                if (objCommon != null)
                {
                    objCommon = null;
                }
            }
            return objUpValidateStatusMessage;
        }

        #endregion

        # region WriteLogMessage
        /*--------------------------------------------------------------------------------------------------------------------------------
            Function Name : WriteLogMessage       
            Description   : To Write Log Message
            Author        : MOHAMMED KABIR REBAI 
            Arguments     : pstrLogMessage     
            Returns       : void
         -------------------------------------------------------------------------------------------------------------------------------- 
         */

        public void WriteLogMessage(string pstrLogMessage)
        {            
            try
            {
                StreamWriter logStreamWriter = null;
                try
                {
                    logStreamWriter = File.AppendText(@"C:\\Service.txt");
                    logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), pstrLogMessage);
                    logStreamWriter.Close();
                }
                catch (Exception)
                {
                    if (logStreamWriter != null)
                        logStreamWriter.Close();
                }
            }
            catch (Exception)
            {
              
            }
        }

        #endregion


        # region GetAllSection

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetAllSection       
                      Description   : To Get the All the Section List
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     :  pstrTrialName ,pstrLanguage    
                      Returns       : List
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public List<Section> GetAllsection(string pstrTrialName, string pstrLanguage)
        {
            Acceliant.CoreLibrary.Export objDBExport = null;
            DataTable ldtblSections = new DataTable();
            DataRow ldrSec;
            List<Section> llstAllSectionList = new List<Section>();
            try
            {
                objDBExport = new Acceliant.CoreLibrary.Export();
                string strName = string.Empty;
                ldtblSections = objDBExport.GetAllSections(pstrTrialName, false);
                if (ldtblSections.Rows.Count > 0)
                {
                    ldrSec = ldtblSections.NewRow();
                    ldrSec["SECTIONID"] = "-100";
                    string strResourceDesc = string.Empty;
                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    strName = objGlobalization.GetResourceLabel(pstrLanguage, "RES_BTN_CODELISTS", ref strResourceDesc);
                    ldrSec["SECTIONNAME"] = Convert.ToString(strName);
                    ldrSec["SECTIONLABEL"] = Convert.ToString(strName);
                    ldtblSections.Rows.Add(ldrSec);
                    ldtblSections.AcceptChanges();
                }

                if (ldtblSections.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblSections.Rows.Count; i++)
                    {
                        llstAllSectionList.Add(new Section { SectionId = Convert.ToString(ldtblSections.Rows[i]["SECTIONID"]), SectionName = Convert.ToString(ldtblSections.Rows[i]["SECTIONNAME"]), SectionLabel = Convert.ToString(ldtblSections.Rows[i]["SECTIONLABEL"]) });
                    }
                }
            }
            catch (Exception exGetAllsection)
            {
                WriteLogMessage(exGetAllsection.Message);
                CreateLog(pstrTrialName, "GetAllsection", exGetAllsection.StackTrace);
            }
            return llstAllSectionList;
        }
        #endregion


        # region GetExportData

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetExportData       
                      Description   : To Export the Data
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName, pstrLanguage, pstrLoginId, pstrSectionIDs, pintFormatType, pintCodeListType, pintExportType, pstrFileType, pintCompressFile,
                                                     pblnFilterSiteChecked, pstrSiteIDs, pstrSubjectIDs, pstrJobType,pstrJobId, pstrScheduleName, pstrScheduleDescription, pstrStartDate, 
                                                     pstrSelectedHours, pstrSelectedMinutes, pstrFreqType,pstrWeeklySelected,pstrDay   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]

        public ValidateStatusMessage GetExportData(string pstrTrialName, string pstrLanguage, string pstrLoginId, string pstrSectionIDs, string pstrVisitIDs, int pintFormatType, int pintCodeListType, int pintExportType, string pstrFileType, int pintCompressFile,
                                                    bool pblnFilterSiteChecked, string pstrSiteIDs, string pstrSubjectIDs, string pstrJobType, string pstrJobId, string pstrScheduleName, string pstrScheduleDescription, string pstrStartDate,
                                                    string pstrSelectedHours, string pstrSelectedMinutes, string pstrFreqType, string pstrWeeklySelected, string pstrDay, string pstrTimeDiffGMT)
        {
            ValidateStatusMessage objValidateExportData = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Export objDBExport = null;
            bool lblnVerifySelectSubjectnSite;
            objDBExport = new Acceliant.CoreLibrary.Export();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string strResourceDesc = string.Empty;
            string lstrSiteSubjectIDs = string.Empty;
            try
            {
                if (pblnFilterSiteChecked)
                    lstrSiteSubjectIDs = pstrSiteIDs;
                else
                    lstrSiteSubjectIDs = pstrSubjectIDs;

                if (pstrSiteIDs.Trim() == string.Empty && pstrSubjectIDs.Trim() == string.Empty)
                {
                    lblnVerifySelectSubjectnSite = true;
                }
                else
                {
                    lblnVerifySelectSubjectnSite = objDBExport.VerifySelectedSiteSubjects(pstrTrialName, pblnFilterSiteChecked, lstrSiteSubjectIDs);
                }

                if (lblnVerifySelectSubjectnSite)
                {
                    if (pstrJobType.ToUpper() == "D")
                    {
                        ExportData(pstrTrialName, pstrLanguage, pstrLoginId, pstrSectionIDs, pstrVisitIDs, pintFormatType, pstrSiteIDs, pstrSubjectIDs, pstrFileType, pintExportType, pintCompressFile, pintCodeListType, pstrFreqType, pstrStartDate, pstrSelectedHours, pstrSelectedMinutes, pstrWeeklySelected, pstrDay);
                        objValidateExportData.Status = "Success";
                        objValidateExportData.Message = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_YOUWILLRECEIVEMSGCHKINBOX", ref strResourceDesc);
                    }
                    else
                    {
                        DateTime ldteFreqDate = System.DateTime.Now;
                        ldteFreqDate = Convert.ToDateTime(pstrStartDate + " " + pstrSelectedHours + ":" + pstrSelectedMinutes);
                        if (ldteFreqDate < Convert.ToDateTime(System.DateTime.Now.ToShortDateString()))
                        {
                            objValidateExportData.Status = "Failed";
                            objValidateExportData.Message = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_STARTDATEMUSTBELATERTHANTODAYS", ref strResourceDesc);
                        }
                        else
                        {
                            if (ScheduleExport(pstrTrialName, pstrLoginId, pblnFilterSiteChecked, pstrSectionIDs,
                                               pintFormatType, lstrSiteSubjectIDs, pstrFileType, pintExportType, pintCompressFile, pintCodeListType,
                                               pstrFreqType, pstrStartDate, pstrSelectedHours, pstrSelectedMinutes, pstrWeeklySelected, pstrDay, pstrJobId,
                                               pstrScheduleName, pstrScheduleDescription, pstrTimeDiffGMT))
                            {
                                objValidateExportData.Status = "Success";
                            }
                        }
                    }
                }
                else
                {
                    objValidateExportData.Status = "Failed";
                    objValidateExportData.Message = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_INVALIDSUBJECTIDSITENOTASSIGNEDTOUSER", ref strResourceDesc);
                }
            }
            catch (Exception ExGetExportData)
            {
                WriteLogMessage(ExGetExportData.Message);
                CreateLog(pstrTrialName, "GetExportData", ExGetExportData.StackTrace);
            }
            return objValidateExportData;
        }
        # endregion


        #region ExportData
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ExportData
        Description : This Method is used to place the export request in queue
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName,pstrLanguage, pstrLoginId, pstrSectionIDs, pintFormatType, pstrSiteIDs,  pstrSubjectIDs, pstrFileType, pintExportType, pintCompressFile, pintCodeListType, pstrFreqType, pstrStartDate, pstrSelectedHours, pstrSelectedMinutes, pstrWeeklySelected, pstrDay
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */

        public void ExportData(string pstrTrialName, string pstrLanguage, string pstrLoginId, string pstrSectionIDs, string pstrVisitID, int pintFormatType, string pstrSiteIDs, string pstrSubjectIDs, string pstrFileType, int pintExportType, int pintCompressFile, int pintCodeListType, string pstrFreqType, string pstrStartDate, string pstrSelectedHours, string pstrSelectedMinutes, string pstrWeeklySelected, string pstrDay)
        {
            string lstrFreq = string.Empty;
            string lstrFreqDate = string.Empty;
            Acceliant.CoreLibrary.Export objExport = null;
            Hashtable htblJobDetail = null;
            try
            {
                if (pstrFreqType == "W")
                {
                    lstrFreq = pstrWeeklySelected;
                }
                else if (pstrFreqType == "M")
                {
                    lstrFreq = pstrDay;
                }
                lstrFreq = lstrFreq.TrimEnd(',');
                lstrFreqDate = pstrStartDate + " " + pstrSelectedHours + ":" + pstrSelectedMinutes;

                htblJobDetail = new Hashtable();
                htblJobDetail.Add("SectionIDs", pstrSectionIDs);
                htblJobDetail.Add("FormatType", Convert.ToString(pintFormatType));
                htblJobDetail.Add("SiteIDs", pstrSiteIDs);
                htblJobDetail.Add("SubjectIDs", pstrSubjectIDs);
                htblJobDetail.Add("FileType", pstrFileType);
                htblJobDetail.Add("ExportType", Convert.ToString(pintExportType));
                htblJobDetail.Add("CompressFile", Convert.ToString(pintCompressFile));
                htblJobDetail.Add("CodeListType", Convert.ToString(pintCodeListType));
                htblJobDetail.Add("VisitIDs", Convert.ToString(pstrVisitID));
                objExport = new Acceliant.CoreLibrary.Export();
                objExport.ExportData(pstrTrialName, pstrLoginId, htblJobDetail);
            }
            catch (Exception ExExportData)
            {
                WriteLogMessage(ExExportData.Message);
                CreateLog(pstrTrialName, "ExportData", ExExportData.StackTrace);
            }
        }

        #endregion


        # region ScheduleExport
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ScheduleExport
        Description : This Method is used to store the export schedule in Database
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName,pstrLoginId,pblnFilterSiteChecked,pstrSectionIDs,
                                                pintFormatType,lstrSiteSubjectIDs , pstrFileType, pintExportType, pintCompressFile, pintCodeListType, 
                                                pstrFreqType, pstrStartDate, pstrSelectedHours, pstrSelectedMinutes, pstrWeeklySelected, pstrDay,pstrJobId, 
                                                pstrScheduleName, pstrScheduleDescription
        Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public bool ScheduleExport(string pstrTrialName, string pstrLoginId, bool pblnFilterSiteChecked, string pstrSectionIDs,
           int pintFormatType, string pstrSiteorSubjectIDs, string pstrFileType, int pintExportType, int pintCompressFile, int pintCodeListType,
            string pstrFreqType, string pstrStartDate, string pstrSelectedHours, string pstrSelectedMinutes, string pstrWeeklySelected, string pstrDay, string pstrJobId, string pstrScheduleName, string pstrScheduleDescription, string pstrTimeDiffGMT)
        {
            Hashtable htblJobDetail = null;
            int lintJobID = 0;
            string lstrFreqDate = string.Empty;
            string lstrFreq = string.Empty;
            int lintExportBy = 0;
            double pdbltzdiff = Convert.ToDouble(pstrTimeDiffGMT);
            DateTime ldteFreqDate = System.DateTime.Now;
            bool lblnReturn = false;


            Acceliant.CoreLibrary.Export objDBExport = null;
            try
            {
                if (pstrFreqType == "W")
                {
                    lstrFreq = pstrWeeklySelected;
                }
                else if (pstrFreqType == "M")
                {
                    lstrFreq = pstrDay;
                }

                lstrFreq = lstrFreq.TrimEnd(',');
                lstrFreqDate = pstrStartDate + " " + pstrSelectedHours + ":" + pstrSelectedMinutes;
                ldteFreqDate = ldteFreqDate.AddMinutes(-(pdbltzdiff) * 60);
                lstrFreqDate = String.Format("{0:MM/dd/yyyy HH:mm:ss}", ldteFreqDate);


                if (pblnFilterSiteChecked)
                    lintExportBy = 0;
                else
                    lintExportBy = 1;

                htblJobDetail = new Hashtable();
                if (Convert.ToString(pstrJobId) != string.Empty)
                    lintJobID = Convert.ToInt32(pstrJobId);
                htblJobDetail.Add("JOBID", Convert.ToString(lintJobID));
                htblJobDetail.Add("JOBNAME", pstrScheduleName.Trim());
                htblJobDetail.Add("JOBDESCRIPTION", pstrScheduleDescription.Trim());
                htblJobDetail.Add("STATUS", "1");
                htblJobDetail.Add("FREQUENCYTYPE", pstrFreqType);
                htblJobDetail.Add("FREQUENCYDATE", lstrFreqDate);
                htblJobDetail.Add("FREQUENCY", lstrFreq);
                htblJobDetail.Add("FORMATTYPE", Convert.ToString(pintFormatType));
                htblJobDetail.Add("CODELISTTYPE", Convert.ToString(pintCodeListType));
                htblJobDetail.Add("EXPORTTYPE", Convert.ToString(pintExportType));
                htblJobDetail.Add("FILETYPE", pstrFileType);
                htblJobDetail.Add("COMPRESSFILE", pintCompressFile);
                htblJobDetail.Add("EXPORTBY", lintExportBy);
                htblJobDetail.Add("SELECTEDSECTIONS", pstrSectionIDs);
                htblJobDetail.Add("SITEORSUBJECTID", pstrSiteorSubjectIDs);
                objDBExport = new Acceliant.CoreLibrary.Export();
                lblnReturn = objDBExport.ScheduleExport(pstrTrialName, pstrLoginId, htblJobDetail, pdbltzdiff.ToString());
            }
            catch (Exception ExScheduleExport)
            {
                WriteLogMessage(ExScheduleExport.Message);
                CreateLog(pstrTrialName, "ScheduleExport", ExScheduleExport.StackTrace);
            }
            return lblnReturn;
        }

        #endregion

        # region CreateSubjects

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : CreateSubjects       
                      Description   : To Create Subject 
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrOldScreeningID, pstrNewScreeningId,
                                      pstrFirstinitial, pstrMiddleInitial, pstrLastInitial, pstrScreeningDate,
                                      pstrSiteType, pstrCRFObjectId, pstrSiteID, pstrSiteIdentifier   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */


        [WebMethod]
        public ValidateStatusMessage CreateSubjects(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrOldScreeningID, string pstrNewScreeningId,
                                     string pstrFirstinitial, string pstrMiddleInitial, string pstrLastInitial, string pstrScreeningDate,
                                     string pstrSiteType, string pstrCRFObjectId, string pstrSiteID, string pstrSiteIdentifier)
        {

            ValidateStatusMessage objValidateCreateSubjects = new ValidateStatusMessage();
            string strFromPage = string.Empty;
            string strError = string.Empty;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string strResourceDesc = "";
            try
            {
                if (pstrSiteType == "E")
                    strFromPage = "EDC";
                else
                    strFromPage = "PAPER";

                string strInitails = pstrFirstinitial + pstrMiddleInitial + pstrLastInitial;
                Common objCommon = new Common();
                string strVal = string.Empty;
                objCommon.GetInfoFromConfigFile(pstrTrialName, ref strVal);
                string[] strarrValue = strVal.Split('&');
                string strAllowUserToChangeSubjectId = strarrValue[0];
                Subject objSubject = new Subject();
                if (strAllowUserToChangeSubjectId.ToUpper() == "YES")
                {
                    if (pstrNewScreeningId.Trim() != pstrOldScreeningID.Trim())
                    {
                        pstrNewScreeningId = pstrOldScreeningID.Trim();
                    }

                }
                objSubject.CreateSubject(pstrTrialName, pstrLoginID, pstrLanguage, pstrNewScreeningId, pstrScreeningDate, strInitails, pstrSiteID, pstrCRFObjectId, "", pstrSiteIdentifier, strFromPage, null, null, ref strError);
                if (strError != "")
                {
                    if (strError == "SCREENINGIDALREADYEXIST")
                    {
                        objValidateCreateSubjects.Status = "Failed";
                        objValidateCreateSubjects.Message = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SCREENINGIDEXISTS", ref strResourceDesc);
                    }
                    else if (strError == "SITENOTCONFIGURED")
                    {
                        objValidateCreateSubjects.Status = "Failed";
                        objValidateCreateSubjects.Message = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_MAINFRM_ALRT_CRFNOTCONF_I", ref strResourceDesc);
                    }
                }
                else
                {
                    objValidateCreateSubjects.Status = "Success";
                }
            }
            catch (Exception ExCreateSubjects)
            {
                WriteLogMessage(ExCreateSubjects.Message);
                CreateLog(pstrTrialName, "ExCreateSubjects", ExCreateSubjects.StackTrace);
            }
            return objValidateCreateSubjects;
        }

        #endregion


        # region CRFObjectIdSequence

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : CRFObjectIdSequence       
                      Description   : To get CRFObjectId Sequence 
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */
        [WebMethod]
        public CrfObject CRFObjectIdSequence(string pstrTrialName, string pstrSiteIds)
        {
            CrfObject objValidateCRFObjectIdSequence = new CrfObject();
            StringBuilder lstrQuery = new StringBuilder();
            string lstrOracle = "ORACLE";
            string lstrSqlServer = "SQLSERVER";
            string lstrValue = string.Empty;
            DBHelper objDBHelper = null;
            objDBHelper = new DBHelper(pstrTrialName);
            Common objCommon = new Common();
            string strVal = string.Empty;
            Subject objSubjects = new Subject();
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == lstrOracle)
                {
                    lstrQuery.Append("SELECT CRFOBJECTID_SEQ.NEXTVAL FROM DUAL");
                }
                else if (Configuration.DefaultConnection.ToUpper() == lstrSqlServer)
                {
                    lstrQuery.Append("SELECT NEXT VALUE FOR CRFOBJECTID_SEQ");
                }
                lstrValue = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery.ToString()));
                objValidateCRFObjectIdSequence.CRFOBJECTID = lstrValue;

                string strAppendTextDelimiter = string.Empty;
                string strAllowUserToChangeSubjectId = string.Empty;
                string strGenerateUniqueSeqForSite = string.Empty;
                string strAppendSiteId = string.Empty;
                string strNewSubjectID = string.Empty;
                string strAppendText = string.Empty;
                string strFixedSubjectIdLength = string.Empty;
                string strSubIDTemp = string.Empty;
                string strSites = string.Empty;

                bool blnFlag = false;

                objCommon.GetInfoFromConfigFile(pstrTrialName, ref strVal);
                string[] strarrVal = strVal.Split('&');
                strAllowUserToChangeSubjectId = strarrVal[0];
                strGenerateUniqueSeqForSite = strarrVal[1];
                strAppendSiteId = strarrVal[2];
                strFixedSubjectIdLength = strarrVal[3];
                strAppendText = strarrVal[4];
                strAppendTextDelimiter = strarrVal[5];

                if (strAppendTextDelimiter == "_" || strAppendTextDelimiter == "-")
                {
                    if (strAllowUserToChangeSubjectId.ToUpper() == "NO")
                    {
                        objValidateCRFObjectIdSequence.ISSCREENIDREADONLY = "YES";
                    }
                    if (strGenerateUniqueSeqForSite.ToUpper() == "NO" && strAppendSiteId.ToUpper() == "NO")
                    {
                        blnFlag = false;
                        if (strAppendText != "")
                        {
                            strNewSubjectID = strAppendText;
                            if (strAppendTextDelimiter != "")
                            {
                                strNewSubjectID = strNewSubjectID + strAppendTextDelimiter;
                            }
                        }
                    }
                    if (strGenerateUniqueSeqForSite.ToUpper() == "YES")
                    {
                        blnFlag = true;
                        strNewSubjectID = "";
                    }
                    if (strGenerateUniqueSeqForSite.ToUpper() == "NO" && strAppendSiteId.ToUpper() == "YES")
                    {
                        blnFlag = true;
                    }
                    if (strFixedSubjectIdLength != "-1" && strFixedSubjectIdLength != "" && strFixedSubjectIdLength != "0")
                    {
                        int intCount;
                        intCount = Convert.ToInt32(strFixedSubjectIdLength) - Convert.ToInt32(lstrValue.Length);
                        for (int index = 0; index < intCount; index++)
                        {
                            strSubIDTemp = strSubIDTemp + "0";
                        }
                    }
                    strNewSubjectID = strNewSubjectID + strSubIDTemp + lstrValue;
                    objValidateCRFObjectIdSequence.SCREENINGID = strNewSubjectID;
                }

                if (blnFlag == true)
                {
                    objSubjects.GetMaxSubjectIdSeqForSites(pstrTrialName, pstrSiteIds, strAppendTextDelimiter, ref strSites);
                }
                else
                {
                    objSubjects.GetSubjectsCountForSites(pstrTrialName, pstrSiteIds, ref strSites);
                }
                objValidateCRFObjectIdSequence.SITESSEQCOUNT = strSites;
                objValidateCRFObjectIdSequence.AllowUserToChangeSubjectId = strAllowUserToChangeSubjectId;
                objValidateCRFObjectIdSequence.GenerateUniqueSeqForSite = strGenerateUniqueSeqForSite;
                objValidateCRFObjectIdSequence.AppendSiteId = strAppendSiteId;
                objValidateCRFObjectIdSequence.FixedSubjectIdLength = strFixedSubjectIdLength;
                objValidateCRFObjectIdSequence.AppendText = strAppendText;
                objValidateCRFObjectIdSequence.AppendTextDelimiter = strAppendTextDelimiter;

            }
            catch (Exception exCRFObjectIdSequence)
            {
                WriteLogMessage(exCRFObjectIdSequence.Message);
                CreateLog(pstrTrialName, "CRFObjectIdSequence", exCRFObjectIdSequence.StackTrace);
            }
            return objValidateCRFObjectIdSequence;
        }

        #endregion

        # region GetSubjectList

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetSubjectList       
                      Description   : To get All Subject List 
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName, pstrLoginID, pstrRoleID,pstrSortExpression,pstrAdditionalWhereCondition,
                      *               pstrSiteWhere, pstrSubjectIdWhere,pstrInitialsWhere,pintStartNum,pintEndNum
                      Returns       : list
        -------------------------------------------------------------------------------------------------------------------*/

        [WebMethod]
        public List<SubjectList> GetSubjectList(string pstrTrialName, string pstrLoginID, string pstrRoleID, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrSiteWhere, string pstrSubjectIdWhere, string pstrInitialsWhere, string pstrStatusWhere, int pintStartNum, int pintEndNum)
        {
            string strSearchDisp = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable ldtblSubjects = null;
            int intTotalRecords = 0;
            string[] lstrarrSiteWhere = null;
            string[] lstrarrSubjIdWhere = null;
            string[] lstrarrInitialsWhere = null;
            List<SubjectList> llstAllSubjectList = new List<SubjectList>();
            var lstrSort = new List<KeyValuePair<string, string>>();
            lstrSort.Add(new KeyValuePair<string, string>("Site", "SITEIDENTIFIER"));
            lstrSort.Add(new KeyValuePair<string, string>("SubjectID", "SUBJECTID"));
            lstrSort.Add(new KeyValuePair<string, string>("Initials", "SUBJECTINITIALS"));
            lstrSort.Add(new KeyValuePair<string, string>("Status", "SUBJECTSTATUS"));
            lstrSort.Add(new KeyValuePair<string, string>("Initials Desc", "SUBJECTINITIALS DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("Status Desc", "SUBJECTSTATUS DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("Site Desc", "SITEIDENTIFIER DESC"));
            foreach (KeyValuePair<string, string> kvp in lstrSort)
            {
                if (pstrSortExpression == kvp.Key)
                {
                    pstrSortExpression = kvp.Value;
                    break;
                }
            }
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrSiteWhere != string.Empty)
                {
                    pstrSiteWhere = pstrSiteWhere.ToLower().Replace('*', '%');
                    if (pstrSiteWhere.Contains('%'))
                    {
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITEIDENTIFIER) like lower('" + pstrSiteWhere + "') ";
                    }
                    else
                    {
                        lstrarrSiteWhere = pstrSiteWhere.Split(',');
                        pstrSiteWhere = string.Empty;
                        for (int lintLoop = 0; lintLoop < lstrarrSiteWhere.Length; lintLoop++)
                        {
                            pstrSiteWhere = pstrSiteWhere + "'" + lstrarrSiteWhere[lintLoop] + "',";
                        }
                        pstrSiteWhere = pstrSiteWhere.TrimEnd(',');
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITEIDENTIFIER) in (" + pstrSiteWhere + ") ";
                    }
                }
                if (pstrSubjectIdWhere != string.Empty)
                {
                    pstrSubjectIdWhere = pstrSubjectIdWhere.ToLower().Replace('*', '%');
                    if (pstrSubjectIdWhere.Contains('%'))
                    {
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + "and lower(SUBJECTID) like lower('" + pstrSubjectIdWhere + "')  ";
                    }
                    else
                    {
                        lstrarrSubjIdWhere = pstrSubjectIdWhere.Split(',');
                        pstrSubjectIdWhere = string.Empty;
                        for (int lintLoop = 0; lintLoop < lstrarrSubjIdWhere.Length; lintLoop++)
                        {
                            pstrSubjectIdWhere = pstrSubjectIdWhere + "'" + lstrarrSubjIdWhere[lintLoop] + "',";
                        }
                        pstrSubjectIdWhere = pstrSubjectIdWhere.TrimEnd(',');
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + "and lower(SUBJECTID) in (" + pstrSubjectIdWhere + ")  ";
                    }
                }
                if (pstrInitialsWhere != string.Empty)
                {
                    pstrInitialsWhere = pstrInitialsWhere.ToLower().Replace('*', '%');
                    if (pstrInitialsWhere.Contains('%'))
                    {
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + "and lower(SUBJECTINITIALS) like lower('" + pstrInitialsWhere + "')  ";
                    }
                    else
                    {
                        lstrarrInitialsWhere = pstrInitialsWhere.Split(',');
                        pstrInitialsWhere = string.Empty;
                        for (int lintLoop = 0; lintLoop < lstrarrInitialsWhere.Length; lintLoop++)
                        {
                            pstrInitialsWhere = pstrInitialsWhere + "'" + lstrarrInitialsWhere[lintLoop] + "',";
                        }
                        pstrInitialsWhere = pstrInitialsWhere.TrimEnd(',');
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + "and lower(SUBJECTINITIALS) in (" + pstrInitialsWhere + ")  ";
                    }
                }
                if (pstrStatusWhere != string.Empty)
                {
                    if (pstrAdditionalWhereCondition.Length > 0)
                        pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and SUBJECTSTATUS like upper('" + pstrStatusWhere + "')";
                    else
                        pstrAdditionalWhereCondition = " and SUBJECTSTATUS like upper('" + pstrStatusWhere + "')";
                }
            }
            try
            {
                Subject objSubjects = new Subject();
                ldtblSubjects = new DataTable();
                string strSubjectIDs = string.Empty;
                if (Convert.ToString(pstrRoleID) == "12")
                {
                    Acceliant.CoreLibrary.User objUser = new User();
                    strSubjectIDs = objUser.GetUserSiteIds(pstrTrialName, pstrLoginID);
                }
                ldtblSubjects = objSubjects.GetSubjectList(pstrTrialName, pstrLoginID, strSubjectIDs, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref intTotalRecords);
                if (ldtblSubjects.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblSubjects.Rows.Count; i++)
                    {
                        llstAllSubjectList.Add(new SubjectList { Site = Convert.ToString(ldtblSubjects.Rows[i]["SITEIDENTIFIER"]), SubjectID = Convert.ToString(ldtblSubjects.Rows[i]["SUBJECTID"]), Initials = Convert.ToString(ldtblSubjects.Rows[i]["SUBJECTINITIALS"]), Status = Convert.ToString(ldtblSubjects.Rows[i]["SUBSTATUS"]), CRFObjectID = Convert.ToString(ldtblSubjects.Rows[i]["CRFOBJECTID"]), SITETYPE = Convert.ToString(ldtblSubjects.Rows[i]["SITETYPE"]), HASNOTES = Convert.ToString(ldtblSubjects.Rows[i]["HASNOTES"]), HASATTACHMENT = Convert.ToString(ldtblSubjects.Rows[i]["HASATTACHMENTS"]), TotalRecord = Convert.ToString(intTotalRecords), SiteStatus = Convert.ToString(ldtblSubjects.Rows[i]["SITESTATUS"])});
                    }
                }

            }
            catch (Exception ExGetSubjectList)
            {
                WriteLogMessage(ExGetSubjectList.Message);
                CreateLog(pstrTrialName, "ExGetSubjectList", ExGetSubjectList.StackTrace);
            }
            return llstAllSubjectList;
        }
        #endregion

        # region GetVisitSectionListForOffline

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetVisitSectionListForOffline       
                      Description   : To get All Visit Section List for Offline CRF
                      Author        : Bhavya D
                      Arguments     : pstrTrialName   
                      Returns       : list
        -------------------------------------------------------------------------------------------------------------------*/

        [WebMethod]
        public List<VisitSectionListOffline> GetVisitSectionListForOffline(string pstrTrialName)
        {
            VisitManagement objVisitMgmt = new VisitManagement();
            DataTable ldtblVisitSections = null;
            List<VisitSectionListOffline> llstVisitSectionOfflineList = new List<VisitSectionListOffline>();
            try
            {
                objVisitMgmt.GetAllVisitSection(pstrTrialName, ref ldtblVisitSections);
                if (ldtblVisitSections.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblVisitSections.Rows.Count; i++)
                    {
                        llstVisitSectionOfflineList.Add(new VisitSectionListOffline { VisitId = Convert.ToString(ldtblVisitSections.Rows[i]["VISITID"]), VisitName = Convert.ToString(ldtblVisitSections.Rows[i]["VISITNAME"]), SectionId = Convert.ToString(ldtblVisitSections.Rows[i]["SECTIONID"]), SectionName = Convert.ToString(ldtblVisitSections.Rows[i]["SECTIONNAME"]) });
                    }
                }

            }
            catch (Exception ExGetVisitSectionListForOffline)
            {
                WriteLogMessage(ExGetVisitSectionListForOffline.Message);
                CreateLog(pstrTrialName, "ExGetVisitSectionListForOffline", ExGetVisitSectionListForOffline.StackTrace);
            }
            return llstVisitSectionOfflineList;
        }
        #endregion


        # region GetAllVisitSectionList

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetAllVisitSectionList       
                      Description   : To Get the All the Visit Section List
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     :  pstrTrialName, pstrCRFObjectID, pstrSiteType, pstrDelView    
                      Returns       : List
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public List<VisitSectionList> GetAllVisitSectionList(string pstrTrialName, string pstrCRFObjectID, string pstrSiteType, string pstrDelView, string pstrRoleID)
        {
            Acceliant.CoreLibrary.VisitManagement objDBVisit = null;
            Acceliant.CoreLibrary.Query objQueryStatus = new Acceliant.CoreLibrary.Query();
            DataTable ldtblVisitSectionslist = new DataTable();
            List<VisitSectionList> llstAllVisitSectionList = new List<VisitSectionList>();
            try
            {
                objDBVisit = new Acceliant.CoreLibrary.VisitManagement();
                string strName = string.Empty;
                ldtblVisitSectionslist = objDBVisit.GetVisitSectionList(pstrTrialName, pstrCRFObjectID, pstrSiteType, pstrDelView,Convert.ToInt32(pstrRoleID));
                strSingleOutput objOutput = new strSingleOutput();
                string lstrSectionStatus = string.Empty;
                if (ldtblVisitSectionslist.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblVisitSectionslist.Rows.Count; i++)
                    {
                        llstAllVisitSectionList.Add(new VisitSectionList
                        {
                            VISITID = Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITID"]),
                            VISITNAME = Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITNAME"]),
                            VISITTYPE = Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITTYPE"])
                          ,
                            VISITSTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITSTATUS"]),
                            VISITLOCKSTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITLOCKSTATUS"]),
                            VISITFREEZESTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITFREEZESTATUS"]),
                            SECTIONID = Convert.ToString(ldtblVisitSectionslist.Rows[i]["SECTIONID"])
                           ,
                            SECTIONNAME = Convert.ToString(ldtblVisitSectionslist.Rows[i]["SECTIONNAME"]),
                            SECTIONLABEL = Convert.ToString(ldtblVisitSectionslist.Rows[i]["SECTIONLABEL"]),
                            STATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["SECSTATUS"]),
                            ISCURRENT = Convert.ToString(ldtblVisitSectionslist.Rows[i]["ISCURRENT"])
                          ,
                            CRFTRACKPAGESTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["CRFTRACKPAGESTATUS"]),
                            PASSSTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["PASSSTATUS"]),
                            LOCKSTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["LOCKSTATUS"]),
                            ESIGSTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["ESIGSTATUS"])
                           ,
                            MONITORSTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["MONITORSTATUS"]),
                            VISITORDER = Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITORDER"]),
                            TABORDER = Convert.ToString(ldtblVisitSectionslist.Rows[i]["TABORDER"]),
                            FREEZESTATUS = Convert.ToString(ldtblVisitSectionslist.Rows[i]["FREEZESTATUS"]),
                            HASNOTES = Convert.ToString(ldtblVisitSectionslist.Rows[i]["NOTES"]),
                            HASATTACHMENT = Convert.ToString(ldtblVisitSectionslist.Rows[i]["ATTACHMENTS"]),
                            QUERYSTATUS = Convert.ToBoolean(ldtblVisitSectionslist.Rows[i]["QUERYSTATUS"])

                        });
                    }
                }
            }
            catch (Exception exGetAllVisitSectionList)
            {
                WriteLogMessage(exGetAllVisitSectionList.Message);
                CreateLog(pstrTrialName, "GetAllVisitSectionList", exGetAllVisitSectionList.StackTrace);
            }
            return llstAllVisitSectionList;
        }
        #endregion



        #region GetSubjectSiteList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetSubjectSiteList       
                  Description   : To Get All Site List for Create Subject
                  Author        : MOHAMMED KABIR REBAI 
                  Arguments     :  pstrTrialName,pstrLoginId
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<SubjectSiteList> GetSubjectSiteList(string pstrTrialName, string pstrLoginID)
        {
            DataTable ldtblSites = null;
            Site objSiteList = new Site();
            List<SubjectSiteList> llstAllSubjectSiteList = new List<SubjectSiteList>();
            Int32 intTotalRecords = 0;
            try
            {
                Acceliant.CoreLibrary.Site objCommonSite = new Acceliant.CoreLibrary.Site();
                ldtblSites = objCommonSite.GetSitesForSiteType(pstrTrialName, pstrLoginID, "", ref intTotalRecords);

                if (ldtblSites.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblSites.Rows.Count; i++)
                    {
                        llstAllSubjectSiteList.Add(new SubjectSiteList { SITEID = Convert.ToString(ldtblSites.Rows[i]["SITEID"]), SITEIDENTIFIER = Convert.ToString(ldtblSites.Rows[i]["SITEIDENTIFIER"]), COMBINEDNAME = Convert.ToString(ldtblSites.Rows[i]["COMBINEDNAME"]), COMBINEDVALUE = Convert.ToString(ldtblSites.Rows[i]["COMBINEDVALUE"]), SITETYPE = Convert.ToString(ldtblSites.Rows[i]["SITETYPE"]) });
                    }
                }
            }
            catch (Exception exGetSubjectSiteList)
            {
                WriteLogMessage(exGetSubjectSiteList.Message);
                CreateLog(pstrTrialName, "GetSubjectSiteList", exGetSubjectSiteList.StackTrace);
            }
            return llstAllSubjectSiteList;
        }

        #endregion

        #region GetAuditTrialList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetAuditTrialList       
                  Description   : To Get All Site List for Create Subject
                  Author        : Bhavya D
                  Arguments     :  pstrTrialName,pstrLoginId,pstrCRFObjectID,pstrSortExpression,pstrAdditionalWhereCondition
                  *                pstrLoginIdWhere,pstrDataTimeWhere,pstrNewValueWhere,pstrOldValueWhere,pstrSectionLblWhere,
                  *                pstrVisitWhere,pstrFieldNameWhere,pstrStatusWhere,pstrCommentsWhere,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<AuditTrialList> GetAuditTrialList(string pstrTrialName, string pstrLoginId, string pstrCRFObjectID, string pstrSortExpression,
                                                       string pstrAdditionalWhereCondition, string pstrLoginIdWhere, string pstrDataTimeWhere,
                                                       string pstrNewValueWhere, string pstrOldValueWhere, string pstrSectionLblWhere, string pstrVisitWhere,
                                                       string pstrFieldNameWhere, string pstrStatusWhere, string pstrCommentsWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblAuditTrial = null;
            List<AuditTrialList> llstAllAuditTrialList = new List<AuditTrialList>();
            Int32 lintTotalCount = 0;
            var lstrSort = new List<KeyValuePair<string, string>>();
            lstrSort.Add(new KeyValuePair<string, string>("FirstName", "FIRSTNAME"));
            lstrSort.Add(new KeyValuePair<string, string>("DateTime", "TIMESTAMP"));
            lstrSort.Add(new KeyValuePair<string, string>("NewValue", "VALUE"));
            lstrSort.Add(new KeyValuePair<string, string>("OldValue", "OLDVALUE"));
            lstrSort.Add(new KeyValuePair<string, string>("Section", "SECTIONLABEL"));
            lstrSort.Add(new KeyValuePair<string, string>("Visit", "VISITNAME"));
            lstrSort.Add(new KeyValuePair<string, string>("Field", "FIELDNAME"));
            lstrSort.Add(new KeyValuePair<string, string>("Status", "DESCRIPTION"));
            lstrSort.Add(new KeyValuePair<string, string>("Comments", "COMMENTS"));
            lstrSort.Add(new KeyValuePair<string, string>("DateTime Desc", "TIMESTAMP DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("NewValue Desc", "VALUE DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("Section Desc", "SECTIONLABEL DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("Field Desc", "FIELDNAME DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("Visit Desc", "VISITNAME DESC"));
            lstrSort.Add(new KeyValuePair<string, string>("Status Desc", "DESCRIPTION DESC"));
            foreach (KeyValuePair<string, string> kvp in lstrSort)
            {
                if (pstrSortExpression == kvp.Key)
                {
                    pstrSortExpression = kvp.Value;
                    break;
                }
            }
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrLoginIdWhere != string.Empty)
                {
                    pstrLoginIdWhere = pstrLoginIdWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(LOGINID) like lower('" + pstrLoginIdWhere + "') ";
                }
                if (pstrDataTimeWhere != string.Empty)
                {
                    pstrDataTimeWhere = pstrDataTimeWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(TIMESTAMP) like lower('" + pstrDataTimeWhere + "') ";
                }
                if (pstrVisitWhere != string.Empty)
                {
                    pstrVisitWhere = pstrVisitWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(VISITNAME) like lower('" + pstrVisitWhere + "') ";
                }
                if (pstrSectionLblWhere != string.Empty)
                {
                    pstrSectionLblWhere = pstrSectionLblWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SECTIONLABEL) like lower('" + pstrSectionLblWhere + "') ";
                }
                if (pstrFieldNameWhere != string.Empty)
                {
                    pstrFieldNameWhere = pstrFieldNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(FIELDNAME) like lower('" + pstrFieldNameWhere + "') ";

                }
                if (pstrOldValueWhere != string.Empty)
                {
                    pstrOldValueWhere = pstrOldValueWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(OLDVALUE) like lower('" + pstrOldValueWhere + "') ";
                }
                if (pstrNewValueWhere != string.Empty)
                {
                    pstrNewValueWhere = pstrNewValueWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(VALUE) like lower('" + pstrNewValueWhere + "') ";
                }
                if (pstrStatusWhere != string.Empty)
                {
                    pstrStatusWhere = pstrStatusWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(DESCRIPTION) like lower('" + pstrStatusWhere + "') ";
                }
                if (pstrCommentsWhere != string.Empty)
                {
                    pstrCommentsWhere = pstrCommentsWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(COMMENTS) like lower('" + pstrCommentsWhere + "') ";
                }
            }
            try
            {
                Acceliant.CoreLibrary.Subject objCommonSubject = new Acceliant.CoreLibrary.Subject();
                ldtblAuditTrial = objCommonSubject.GetAuditList(pstrTrialName, pstrLoginId, 5.5, pstrCRFObjectID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount);
                if (ldtblAuditTrial.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblAuditTrial.Rows.Count; i++)
                    {
                        llstAllAuditTrialList.Add(new AuditTrialList { FirstName = Convert.ToString(ldtblAuditTrial.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblAuditTrial.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblAuditTrial.Rows[i]["TIMESTAMP"]), NewValue = Convert.ToString(ldtblAuditTrial.Rows[i]["VALUE"]), OldValue = Convert.ToString(ldtblAuditTrial.Rows[i]["OLDVALUE"]), Section = Convert.ToString(ldtblAuditTrial.Rows[i]["SECTIONLABEL"]), Visit = Convert.ToString(ldtblAuditTrial.Rows[i]["VISITNAME"]), Field = Convert.ToString(ldtblAuditTrial.Rows[i]["FIELDNAME"]), Status = Convert.ToString(ldtblAuditTrial.Rows[i]["DESCRIPTION"]), Comments = Convert.ToString(ldtblAuditTrial.Rows[i]["COMMENTS"]), TotalCount = Convert.ToString(lintTotalCount), LoginID = Convert.ToString(ldtblAuditTrial.Rows[i]["LOGINID"]) });
                    }
                }
            }
            catch (Exception exGetAuditTrialList)
            {
                WriteLogMessage(exGetAuditTrialList.Message);
                CreateLog(pstrTrialName, "GetAuditTrialList", exGetAuditTrialList.StackTrace);
            }
            return llstAllAuditTrialList;
        }

        #endregion


        #region DeleteSectionCRF

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : DeleteSectionCRF
        Description   : Method is used to Delete CRF Section 
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLanguage, pstrUserLoginId, strSectionID, pstrDeleteType,
          *             pstrVersionId,pstrCRFObjId,pstrVisitID,pstrSiteType,pstrSectionName,pstrDeviceType,
          *             pstrComments
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage DeleteSectionCRF(string pstrTrialName, string pstrLanguage, string pstrUserLoginId,
                            string strSectionID, string pstrDeleteType, string pstrVersionId, string pstrCRFObjId, string pstrVisitID,
                            string pstrSiteType, string pstrSectionName, string pstrDeviceType, string pstrComments)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.SectionManagement objCommonSection = new Acceliant.CoreLibrary.SectionManagement();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string strSecDelete = string.Empty;
            string strSecUnDelete = string.Empty;
            string strQueryClosedMsg = string.Empty;
            string strResourceDesc = string.Empty;
            strSecDelete = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONDELETED", ref strResourceDesc);
            strSecUnDelete = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONUNDELETED", ref strResourceDesc);
            strQueryClosedMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_QUERYCLOSEDDURINGDELETE", ref strResourceDesc);

            try
            {
                lblnResult = objCommonSection.SectionLevelDelete(pstrTrialName, pstrUserLoginId, pstrLanguage, strSectionID, pstrDeleteType, pstrVersionId, pstrCRFObjId, pstrVisitID, pstrSiteType, pstrSectionName, pstrDeviceType, strSecDelete, strSecUnDelete, strQueryClosedMsg, pstrComments);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                }
            }
            catch (Exception ExDeleteSectionCRF)
            {
                lblnResult = false;
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExDeleteSectionCRF.Message;
                CreateLog(pstrTrialName, "DeleteSectionCRF", ExDeleteSectionCRF.StackTrace);
            }
            finally
            {
                if (objCommonSection != null)
                {
                    objCommonSection = null;
                }
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region GetNotesList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetNotesList       
                  Description   : To Get All Site List for Notes list for subject 
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrFromPage,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrRowID,pintCurrPage
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */
        [WebMethod]
        public List<NotesList> GetNotesList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintCurrPage)
        {
            DataTable ldtblNotes = null;
            List<NotesList> llstAllNotesList = new List<NotesList>();
            string[] strarrTime = new string[2];
            string strGetTimeZone = string.Empty;
            string strAllTimeZoneDetails = string.Empty;
            try
            {
                strGetTimeZone = Acceliant.CoreLibrary.TimeZoneUtility.GetUserTimeZone("GMT");
                strAllTimeZoneDetails = Acceliant.CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strGetTimeZone);
                strarrTime = strAllTimeZoneDetails.Split('|');
                Acceliant.CoreLibrary.Subject objCommonSubject = new Acceliant.CoreLibrary.Subject();
                ldtblNotes = objCommonSubject.GetNotesList(pstrTrialName, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", Convert.ToInt32(strarrTime[1]), pintCurrPage);
                if (ldtblNotes.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblNotes.Rows.Count; i++)
                    {
                        llstAllNotesList.Add(new NotesList { FirstName = Convert.ToString(ldtblNotes.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblNotes.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblNotes.Rows[i]["TSTAMP"]), Notes = Convert.ToString(ldtblNotes.Rows[i]["NOTES"]) });
                    }
                }
            }
            catch (Exception exGetNotesList)
            {
                WriteLogMessage(exGetNotesList.Message);
                CreateLog(pstrTrialName, "GetNotesList", exGetNotesList.StackTrace);
            }
            return llstAllNotesList;
        }
        #endregion

        # region AddNotes

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : AddNotes       
                      Description   : To Create notes for subject 
                      Author        : Bhavya D 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrFromPage, pstrCRFObjectID,
                                      pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID,
                                      pstrActionType, pstrDeviceType, pstrReason  
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public ValidateStatusMessage AddNotes(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID,
                                                  string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Subject objSubjectNotes = new Acceliant.CoreLibrary.Subject();
            try
            {
                lblnResult = objSubjectNotes.AddNotes(pstrTrialName, pstrLoginID, strLanguage, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrActionType, pstrDeviceType, pstrReason);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                }
            }
            catch (Exception ExCreateSubjects)
            {
                WriteLogMessage(ExCreateSubjects.Message);
                CreateLog(pstrTrialName, "ExCreateSubjects", ExCreateSubjects.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region GetMonitorList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetMonitorList       
                  Description   : To Get All Site List for monitor list of Subject
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrFromPage,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrRowID,pintCurrPage
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */
        [WebMethod]
        public List<MonitorNotesList> GetMonitorList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintCurrPage)
        {
            DataTable ldtblMonitorNotes = null;
            List<MonitorNotesList> llstAllMonitorNotesList = new List<MonitorNotesList>();
            string[] strarrTime = new string[2];
            string strGetTimeZone = string.Empty;
            string strAllTimeZoneDetails = string.Empty;
            try
            {
                strGetTimeZone = Acceliant.CoreLibrary.TimeZoneUtility.GetUserTimeZone("GMT");
                strAllTimeZoneDetails = Acceliant.CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strGetTimeZone);
                strarrTime = strAllTimeZoneDetails.Split('|');
                Acceliant.CoreLibrary.Subject objCommonSubject = new Acceliant.CoreLibrary.Subject();
                ldtblMonitorNotes = objCommonSubject.GetMonitorNotesList(pstrTrialName, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", Convert.ToInt32(strarrTime[1]), pintCurrPage);
                if (ldtblMonitorNotes.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblMonitorNotes.Rows.Count; i++)
                    {
                        llstAllMonitorNotesList.Add(new MonitorNotesList { FirstName = Convert.ToString(ldtblMonitorNotes.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblMonitorNotes.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblMonitorNotes.Rows[i]["TSTAMP"]), Action = Convert.ToString(ldtblMonitorNotes.Rows[i]["DESCRIPTION"]), Notes = Convert.ToString(ldtblMonitorNotes.Rows[i]["COMMENTS"]) });
                    }
                }
            }
            catch (Exception exGetMonitorList)
            {
                WriteLogMessage(exGetMonitorList.Message);
                CreateLog(pstrTrialName, "GetMonitorList", exGetMonitorList.StackTrace);
            }
            return llstAllMonitorNotesList;
        }
        #endregion

        # region UpdateMonitorStatus

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : UpdateMonitorStatus       
                      Description   : To Update monitor status 
                      Author        : Bhavya D 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrFromPage, pstrCRFObjectID,
                                      pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID,
                                      pstrActionType, pstrDeviceType, pstrReason, pstrStatus, pblnMonitorUnmonitor   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public ValidateStatusMessage UpdateMonitorStatus(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID,
                                                  string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, string pstrStatus, bool pblnMonitorUnmonitor)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Subject objSubjectMonitorNotes = new Acceliant.CoreLibrary.Subject();
            try
            {
                lblnResult = objSubjectMonitorNotes.UpdateMonitorStatus(pstrTrialName, pstrLoginID, strLanguage, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrActionType, pstrDeviceType, pstrReason, pblnMonitorUnmonitor, pstrStatus);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                }
            }
            catch (Exception ExUpdateMonitorStatus)
            {
                WriteLogMessage(ExUpdateMonitorStatus.Message);
                CreateLog(pstrTrialName, "UpdateMonitorStatus", ExUpdateMonitorStatus.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region GetLockNotesList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetLockNotesList       
                  Description   : To Get All Site List for Notes list for subjects
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrFromPage,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrRowID,pintCurrPage
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */
        [WebMethod]
        public List<LockNotesList> GetLockNotesList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintCurrPage)
        {
            DataTable ldtblLockNotes = null;
            List<LockNotesList> llstAllLockNotesList = new List<LockNotesList>();
            string[] strarrTime = new string[2];
            string strGetTimeZone = string.Empty;
            string strAllTimeZoneDetails = string.Empty;
            try
            {
                strGetTimeZone = Acceliant.CoreLibrary.TimeZoneUtility.GetUserTimeZone("GMT");
                strAllTimeZoneDetails = Acceliant.CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strGetTimeZone);
                strarrTime = strAllTimeZoneDetails.Split('|');
                Acceliant.CoreLibrary.Subject objCommonSubject = new Acceliant.CoreLibrary.Subject();
                ldtblLockNotes = objCommonSubject.GetLockNotesList(pstrTrialName, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", Convert.ToInt32(strarrTime[1]), pintCurrPage);
                if (ldtblLockNotes.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblLockNotes.Rows.Count; i++)
                    {
                        llstAllLockNotesList.Add(new LockNotesList { FirstName = Convert.ToString(ldtblLockNotes.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblLockNotes.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblLockNotes.Rows[i]["TSTAMP"]), Notes = Convert.ToString(ldtblLockNotes.Rows[i]["COMMENTS"]), Action = Convert.ToString(ldtblLockNotes.Rows[i]["DESCRIPTION"]) });
                    }
                }
            }
            catch (Exception exGetLockNotesList)
            {
                WriteLogMessage(exGetLockNotesList.Message);
                CreateLog(pstrTrialName, "GetLockNotesList", exGetLockNotesList.StackTrace);
            }
            return llstAllLockNotesList;
        }
        #endregion

        # region UpdateLockStatus

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : UpdateLockStatus       
                      Description   : To Update Lock Status 
                      Author        : Bhavya D 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrFromPage, pstrCRFObjectID,
                                      pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID,
                                      pstrActionType, pstrDeviceType, pstrReason, pstrStatus, pblnLockUnLock   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public ValidateStatusMessage UpdateLockStatus(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID,
                                                  string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, string pstrStatus, string pstrQuerylevel, bool pblnLockUnLock)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Subject objSubjectLockNotes = new Acceliant.CoreLibrary.Subject();
            Acceliant.CoreLibrary.Query objQueryStatus = new Acceliant.CoreLibrary.Query();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string strResourceDesc = string.Empty;
            string lstrHasQueries = string.Empty;
            string lstrHasAnswerQueries = string.Empty;
            string lstrMsg = string.Empty;
            try
            {
                objQueryStatus.CheckOpenQueries(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrQuerylevel, ref lstrHasQueries, ref lstrHasAnswerQueries);
                if (lstrHasAnswerQueries == "true")
                {
                    lstrMsg = objGlobalization.GetResourceLabel(strLanguage, "RES_LCKUNLOCK_ALRT_RESOLVCRF", ref strResourceDesc);
                    lblnResult = false;
                }
                else
                {
                    lblnResult = objSubjectLockNotes.UpdateLockStatus(pstrTrialName, pstrLoginID, strLanguage, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrActionType, pstrDeviceType, pstrReason, pblnLockUnLock, pstrStatus);
                }
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = "";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrMsg;
                }
            }
            catch (Exception ExUpdateLockStatus)
            {
                WriteLogMessage(ExUpdateLockStatus.Message);
                CreateLog(pstrTrialName, "UpdateLockStatus", ExUpdateLockStatus.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region GetFreezeNotesList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetFreezeNotesList       
                  Description   : To Get All Site List for Freeze notes list
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrFromPage,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrRowID,pintCurrPage
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */
        [WebMethod]
        public List<FreezeNotesList> GetFreezeNotesList(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, int pintCurrPage)
        {
            DataTable ldtblFreezeNotes = null;
            List<FreezeNotesList> llstAllFreezeNotesList = new List<FreezeNotesList>();
            string[] strarrTime = new string[2];
            string strGetTimeZone = string.Empty;
            string strAllTimeZoneDetails = string.Empty;
            try
            {
                strGetTimeZone = Acceliant.CoreLibrary.TimeZoneUtility.GetUserTimeZone("GMT");
                strAllTimeZoneDetails = Acceliant.CoreLibrary.TimeZoneConversions.fn_GetTimeZone(strGetTimeZone);
                strarrTime = strAllTimeZoneDetails.Split('|');
                Acceliant.CoreLibrary.Subject objCommonSubject = new Acceliant.CoreLibrary.Subject();
                ldtblFreezeNotes = objCommonSubject.GetFreezeNotesList(pstrTrialName, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, "", "", Convert.ToInt32(strarrTime[1]), pintCurrPage);
                if (ldtblFreezeNotes.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblFreezeNotes.Rows.Count; i++)
                    {
                        llstAllFreezeNotesList.Add(new FreezeNotesList { FirstName = Convert.ToString(ldtblFreezeNotes.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblFreezeNotes.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblFreezeNotes.Rows[i]["TSTAMP"]), Notes = Convert.ToString(ldtblFreezeNotes.Rows[i]["COMMENTS"]), Action = Convert.ToString(ldtblFreezeNotes.Rows[i]["DESCRIPTION"]) });
                    }
                }
            }
            catch (Exception exGetFreezeNotesList)
            {
                WriteLogMessage(exGetFreezeNotesList.Message);
                CreateLog(pstrTrialName, "GetFreezeNotesList", exGetFreezeNotesList.StackTrace);
            }
            return llstAllFreezeNotesList;
        }
        #endregion

        # region UpdateFreezeStatus

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : UpdateFreezeStatus       
                      Description   : To Update Freeze status
                      Author        : Bhavya D
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrFromPage, pstrCRFObjectID,
                                      pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID,
                                      pstrActionType, pstrDeviceType, pstrReason, pstrStatus, pblnFreezeUnFreeze   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public ValidateStatusMessage UpdateFreezeStatus(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID,
                                                  string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, string pstrStatus, string pstrQuerylevel, bool pblnFreezeUnFreeze)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Subject objSubjectFreezeNotes = new Acceliant.CoreLibrary.Subject();
            Acceliant.CoreLibrary.Query objQueryStatus = new Acceliant.CoreLibrary.Query();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string strResourceDesc = string.Empty;
            string lstrHasQueries = string.Empty;
            string lstrHasAnswerQueries = string.Empty;
            string lstrMsg = string.Empty;
            try
            {
                objQueryStatus.CheckOpenQueries(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrQuerylevel, ref lstrHasQueries, ref lstrHasAnswerQueries);
                if (lstrHasAnswerQueries == "true")
                {
                    lstrMsg = objGlobalization.GetResourceLabel(strLanguage, "RES_FRZUNFREEZE_ALRT_RESOLVCRF", ref strResourceDesc);
                    lblnResult = false;
                }
                else
                {
                    lblnResult = objSubjectFreezeNotes.UpdateFreezeStatus(pstrTrialName, pstrLoginID, strLanguage, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrActionType, pstrDeviceType, pstrReason, pblnFreezeUnFreeze, pstrStatus);
                }
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = "";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrMsg;
                }
            }
            catch (Exception ExUpdateFreezeStatus)
            {
                WriteLogMessage(ExUpdateFreezeStatus.Message);
                CreateLog(pstrTrialName, "UpdateFreezeStatus", ExUpdateFreezeStatus.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region GetESignInfo

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetESignInfo       
                  Description   : To Get All Status for Esign section
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrCRFObjectID,pstrVisitID,pstrSectionID
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<EsignSectionInfoList> GetESignInfo(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID)
        {
            DataTable ldtblESignStatus = null;
            List<EsignSectionInfoList> llstEsignSectionInfo = new List<EsignSectionInfoList>();

            try
            {
                Acceliant.CoreLibrary.SectionManagement objCommonSec = new Acceliant.CoreLibrary.SectionManagement();
                objCommonSec.GetEsignInfoForSection(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, "5.5", ref ldtblESignStatus);

                if (ldtblESignStatus.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblESignStatus.Rows.Count; i++)
                    {
                        llstEsignSectionInfo.Add(new EsignSectionInfoList { SignerName = Convert.ToString(ldtblESignStatus.Rows[i]["SIGNERNAME"]), SignedAt = Convert.ToString(ldtblESignStatus.Rows[i]["TIMESTAMP"]), Context = Convert.ToString(ldtblESignStatus.Rows[i]["CONTEXT"]) });
                    }
                }
            }
            catch (Exception exGetESignInfo)
            {
                WriteLogMessage(exGetESignInfo.Message);
                CreateLog(pstrTrialName, "GetESignInfo", exGetESignInfo.StackTrace);
            }
            return llstEsignSectionInfo;
        }

        #endregion

        #region UpdateESignInfo

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : UpdateESignInfo
        Description   : Method is used to Delete CRF Section 
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLanguage, pstrUserLoginId, pstrSectionID, pstrVersionId, pstrCRFObjId,
          *             pstrVisitID,pstrSectionName,pstrEsignType,pstrESignStatus,pstrDeviceType,pstrContext
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage UpdateESignInfo(string pstrTrialName, string pstrLanguage, string pstrUserLoginId,
                            string pstrSectionID, string pstrVersionId, string pstrCRFObjId, string pstrVisitID,
                            string pstrSectionName, string pstrEsignType, string pstrESignStatus, string pstrDeviceType, string pstrContext)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Subject objCommonSubject = new Acceliant.CoreLibrary.Subject();
            GlobalizationManager objGlobalization = new GlobalizationManager();
            string lstrAuditLogMsgSec = string.Empty;
            string lstrAuditLogMsgECRF = string.Empty;
            string lstrESignature = string.Empty;
            string strResourceDesc = string.Empty;
            lstrAuditLogMsgSec = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONSIGNED", ref strResourceDesc);
            lstrAuditLogMsgECRF = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_ECRFSIGNED", ref strResourceDesc);
            lstrESignature = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_ESIGNATURE", ref strResourceDesc);

            try
            {
                lblnResult = objCommonSubject.UpdateEsigInfo(pstrTrialName, pstrLanguage, pstrUserLoginId, pstrCRFObjId, pstrSectionID, pstrSectionName, pstrVisitID, pstrVersionId, pstrESignStatus, pstrEsignType, pstrDeviceType, pstrContext, lstrAuditLogMsgSec, lstrAuditLogMsgECRF, lstrESignature);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                }
            }
            catch (Exception ExUpdateESignInfo)
            {
                lblnResult = false;
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExUpdateESignInfo.Message;
                CreateLog(pstrTrialName, "UpdateESignInfo", ExUpdateESignInfo.StackTrace);
            }
            finally
            {
                if (objCommonSubject != null)
                {
                    objCommonSubject = null;
                }
            }
            return objValidateStatusMessage;
        }


        #endregion
        #region Attachment
        [WebMethod]
        public ValidateStatusMessage Attachment(string pstrImage)
        {
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            try
            {
                if (pstrImage != "")
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = "Successfully Signed";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = "Failed";
                }
            }
            catch (Exception ExUpdateESignInfo)
            {
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExUpdateESignInfo.Message;
                CreateLog("BANITY9", "UpdateESignInfo", ExUpdateESignInfo.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion


        #region ClientCodeValidation

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : ClientCodeValidation
        Description   : Method is to Validate Client Code 
        Author        : Bhavya D
        Arguments     : pstrClientCode
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage ClientCodeValidation(string pstrClientCode)
        {
            ValidateStatusMessage objMultipleOutput = new ValidateStatusMessage();
            string lstrClientId = string.Empty;
            try
            {
                Acceliant.CoreLibrary.Login objClientCodeValidate = new Acceliant.CoreLibrary.Login();
                lstrClientId = objClientCodeValidate.GetClientID(pstrClientCode);
                if (lstrClientId != "")
                {
                    objMultipleOutput.Status = "Valid";
                    objMultipleOutput.Message = lstrClientId;
                }
                else
                {
                    objMultipleOutput.Status = "Not Valid";
                }
            }
            catch (Exception ExClientCodeValidation)
            {
                objMultipleOutput.Status = "Failed";
                CreateLog("CTMSADMIN", "ClientCodeValidation", ExClientCodeValidation.StackTrace);
            }
            return objMultipleOutput;
        }
        #endregion

        #region GetTrialList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetTrialList       
                  Description   : To Get Trials List for selected User
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<TrialList> GetTrialList(string pstrClientID, string pstrLoginID, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrTrialNameWhere, string pstrTrialTypeWhere, string pstrTrialStatusWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblTrial = null;
            Site objSiteList = new Site();
            List<TrialList> llstAllTrialList = new List<TrialList>();
            Int32 lintTotalCount = 0;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrTrialNameWhere != string.Empty)
                {
                    pstrTrialNameWhere = pstrTrialNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(TRIALNAME) like upper('" + pstrTrialNameWhere + "') ";
                }
                if (pstrTrialTypeWhere != string.Empty)
                {
                    pstrTrialTypeWhere = pstrTrialTypeWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(TRIALTYPE) like upper('" + pstrTrialTypeWhere + "') ";
                }
                if (pstrTrialStatusWhere != string.Empty)
                {
                    pstrTrialStatusWhere = pstrTrialStatusWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(TRIALSTATUS) like upper('" + pstrTrialStatusWhere + "') ";
                }
            }
            try
            {
                Acceliant.CoreLibrary.TrialManagement objCommon = new Acceliant.CoreLibrary.TrialManagement();
                ldtblTrial = objCommon.GetTrialList(pstrLoginID, pstrClientID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount);

                if (ldtblTrial.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblTrial.Rows.Count; i++)
                    {
                        string lstrTrialType = Convert.ToString(ldtblTrial.Rows[i]["TRIALTYPE"]);
                        lstrTrialType = lstrTrialType.TrimEnd(',');
                        lstrTrialType = lstrTrialType.TrimStart(',');
                        llstAllTrialList.Add(new TrialList { TrialId = Convert.ToString(ldtblTrial.Rows[i]["TRIALID"]), TrialName = Convert.ToString(ldtblTrial.Rows[i]["TRIALNAME"]), TrialType = lstrTrialType, TrialStatus = Convert.ToString(ldtblTrial.Rows[i]["TRIALSTATUS"]), TotalCount = Convert.ToString(lintTotalCount), RANK = Convert.ToString(ldtblTrial.Rows[i]["RANK"]) });
                    }
                }
            }
            catch (Exception exGetTrialList)
            {
                WriteLogMessage(exGetTrialList.Message);
                CreateLog("CTMSADMIN", "GetTrialList", exGetTrialList.StackTrace);
            }
            return llstAllTrialList;
        }

        #endregion


        #region GetTrialStatus

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetTrialStatus       
                  Description   : To Get Trials List for selected User
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<TrialStatus> GetTrialStatus(string pstrLoginID, string pstrClientID)
        {
            DataTable ldtblTrialStatus = null;
            Site objSiteList = new Site();
            List<TrialStatus> llstAllTrialStatusList = new List<TrialStatus>();
            Int32 lintTotalCount = 0;

            try
            {
                Acceliant.CoreLibrary.TrialManagement objCommon = new Acceliant.CoreLibrary.TrialManagement();
                ldtblTrialStatus = objCommon.GetTrialStatus(pstrLoginID, pstrClientID, ref lintTotalCount);
                if (ldtblTrialStatus.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblTrialStatus.Rows.Count; i++)
                    {
                        llstAllTrialStatusList.Add(new TrialStatus { TrialActive = Convert.ToString(ldtblTrialStatus.Rows[i]["ACTIVE"]), TrialSuspended = Convert.ToString(ldtblTrialStatus.Rows[i]["SUSPENDED"]), TrialClosed = Convert.ToString(ldtblTrialStatus.Rows[i]["CLOSED"]), TrialTerminated = Convert.ToString(ldtblTrialStatus.Rows[i]["TERMINATED"]), TotalCount = Convert.ToString(lintTotalCount) });
                    }
                }
            }
            catch (Exception exGetSiteList)
            {
                WriteLogMessage(exGetSiteList.Message);
                CreateLog("CTMSADMIN", "GetTrialStatus", exGetSiteList.StackTrace);
            }
            return llstAllTrialStatusList;
        }
        #endregion

        #region GetGlobalSiteList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetGlobalSiteList       
                  Description   : To Get All Site List
                  Author        : MOHAMMED KABIR REBAI 
                  Arguments     :  pstrTrialName,pstrLoginId,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<Site> GetGlobalSiteList(string pstrClientID, string pstrLoginID, string pstrTrialID, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrSiteIdentifierWhere, string pstrSiteNameWhere, string pstrSiteTypeWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblSites = null;
            Site objSiteList = new Site();
            List<Site> llstAllSiteList = new List<Site>();
            Int32 lintTotalCount = 0;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrSiteIdentifierWhere != string.Empty)
                {
                    pstrSiteIdentifierWhere = pstrSiteIdentifierWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITEIDENTIFIER) like lower('" + pstrSiteIdentifierWhere + "') ";
                }
                if (pstrSiteNameWhere != string.Empty)
                {
                    pstrSiteNameWhere = pstrSiteNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITENAME) like lower('" + pstrSiteNameWhere + "') ";
                }
                if (pstrSiteTypeWhere != string.Empty)
                {
                    pstrSiteTypeWhere = pstrSiteTypeWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(SITETYPE) like lower('" + pstrSiteTypeWhere + "') ";
                }
            }
            try
            {
                Acceliant.CoreLibrary.Site objCommonSite = new Acceliant.CoreLibrary.Site();
                ldtblSites = objCommonSite.GetGlobalSiteList(pstrLoginID, pstrTrialID, pstrAdditionalWhereCondition, pstrSortExpression, pstrClientID, pintStartNum, pintEndNum, ref lintTotalCount);

                if (ldtblSites.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblSites.Rows.Count; i++)
                    {
                        llstAllSiteList.Add(new Site { SiteId = Convert.ToString(ldtblSites.Rows[i]["SITEID"]), SiteName = Convert.ToString(ldtblSites.Rows[i]["SITENAME"]), SiteIdentifier = Convert.ToString(ldtblSites.Rows[i]["SITEIDENTIFIER"]), SiteType = Convert.ToString(ldtblSites.Rows[i]["SITETYPE"]), RANK = Convert.ToString(ldtblSites.Rows[i]["RANK"]), TotalCount = Convert.ToString(lintTotalCount) });
                    }
                }
            }
            catch (Exception exGetGlobalSiteList)
            {
                WriteLogMessage(exGetGlobalSiteList.Message);
                CreateLog("CTMSADMIN", "GetGlobalSiteList", exGetGlobalSiteList.StackTrace);
            }
            return llstAllSiteList;
        }

        #endregion

        #region GetGlobalSiteInfo
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetGlobalSiteInfo
        Description   : Method is used to get Site Information
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrSiteId
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public SiteInfo GetGlobalSiteInfo(string pstrClientId, string pstrSiteId)
        {
            DataTable ldtblSiteInfo = null;
            SiteInfo objSiteList = new SiteInfo();
            //DBHelper objDBHelper = null;
            string lstrSQL = string.Empty;
            string strOptional = string.Empty;
            string strSectionsList = string.Empty;
            //int lintCount = 0;
            Site objCommonSite = new Site();
            string lstrOptionalText = string.Empty;
            string lstrOptionalValue = string.Empty;
            try
            {
                Acceliant.CoreLibrary.Site objSite = new Acceliant.CoreLibrary.Site();
                ldtblSiteInfo = objSite.GetSiteInformation(pstrSiteId);

                if (ldtblSiteInfo.Rows.Count > 0)
                {
                    objSiteList.SiteId = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEID"]);
                    objSiteList.SiteName = Convert.ToString(ldtblSiteInfo.Rows[0]["SITENAME"]);
                    objSiteList.SiteCity = Convert.ToString(ldtblSiteInfo.Rows[0]["SITECITY"]);
                    objSiteList.SiteState = Convert.ToString(ldtblSiteInfo.Rows[0]["SITESTATE"]);
                    objSiteList.SiteCountry = Convert.ToString(ldtblSiteInfo.Rows[0]["SITECOUNTRY"]);
                    objSiteList.SiteZipCode = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEZIPCODE"]);
                    objSiteList.SitePhone = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEPHONE"]);
                    objSiteList.SiteFaxNo = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEFAXNO"]);
                    objSiteList.SiteCpFirstName = Convert.ToString(ldtblSiteInfo.Rows[0]["CPFIRSTNAME"]);
                    objSiteList.SiteCpLastName = Convert.ToString(ldtblSiteInfo.Rows[0]["CPLASTNAME"]);
                    objSiteList.SiteCpOtherPhone = Convert.ToString(ldtblSiteInfo.Rows[0]["CPOTHERPHONE"]);
                    objSiteList.SiteCpWorkPhone = Convert.ToString(ldtblSiteInfo.Rows[0]["CPWORKPHONE"]);
                    objSiteList.SiteCpMobile = Convert.ToString(ldtblSiteInfo.Rows[0]["CPMOBILE"]);
                    objSiteList.SiteCpFaxNo = Convert.ToString(ldtblSiteInfo.Rows[0]["CPFAXNO"]);
                    objSiteList.SiteCpEMail = Convert.ToString(ldtblSiteInfo.Rows[0]["CPEMAIL"]);
                    objSiteList.SiteTrailExp = Convert.ToString(ldtblSiteInfo.Rows[0]["SITETRIALEXP"]);
                    objSiteList.SiteStatus = Convert.ToString(ldtblSiteInfo.Rows[0]["STATUS"]);
                    objSiteList.SiteIdentifier = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEIDENTIFIER"]);
                    //objSiteList.SiteInvName = Convert.ToString(ldtblSiteInfo.Rows[0]["INVNAME"]);
                    objSiteList.SiteOtherPhone = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEOTHERPHONE"]);
                    objSiteList.SiteCpTitle = Convert.ToString(ldtblSiteInfo.Rows[0]["CPTITLE"]);
                    objSiteList.SiteType = Convert.ToString(ldtblSiteInfo.Rows[0]["SITETYPE"]);
                    objSiteList.SiteAddress1 = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEADDRESS1"]);
                    objSiteList.SiteAddress2 = Convert.ToString(ldtblSiteInfo.Rows[0]["SITEADDRESS2"]);
                }
            }
            catch (Exception exGetSiteInfoList)
            {
                WriteLogMessage(exGetSiteInfoList.Message);
                CreateLog(pstrClientId, "GetSiteInfoList", exGetSiteInfoList.StackTrace);
            }
            return objSiteList;
        }

        #endregion

        #region UpdateSiteStatus
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateSiteStatus
        Description   : Method is used to Update the Site Information
        Author        : Bhavya D
        Arguments     : strTrialName, intSiteID, status, strOptionalSections, strInvName
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage UpdateSiteStatus(string strTrialName, string pstrSiteID, string status, string strOptionalSections, string strInvName)
        {
            bool lblnResult = true;
            Acceliant.CoreLibrary.Site objUpdateSite = new Acceliant.CoreLibrary.Site();
            string lstrUpdateSite = string.Empty;
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            Hashtable hshUpdateSite = new Hashtable();
            try
            {

                lblnResult = objUpdateSite.UpdateSiteStatus(strTrialName, Convert.ToInt32(pstrSiteID), status, strOptionalSections, strInvName, ref lstrUpdateSite);
                if (lblnResult == true)
                {
                    objUpValidateStatusMessage.Status = "Success";
                    objUpValidateStatusMessage.Message = "Site Updated Succesfully";
                }
                else
                {
                    objUpValidateStatusMessage.Status = "Failed";
                    objUpValidateStatusMessage.Message = lstrUpdateSite;
                }
            }
            catch (Exception ExUpdateSite)
            {
                WriteLogMessage(ExUpdateSite.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExUpdateSite.Message;
                CreateLog("CTMSADMIN", "UpdateSite", ExUpdateSite.StackTrace);
            }
            return objUpValidateStatusMessage;
        }

        #endregion

        #region GetUserPrefSeqQtns
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserPrefSeqQtns
        Description   : Method is used to Update the Site Information
        Author        : Bhavya D
        Arguments     : strTrialName, intSiteID, status, strOptionalSections, strInvName
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public strSingleOutput GetUserPrefSeqQtns(string pstrLoginID, string pstrClientID)
        {
            Acceliant.CoreLibrary.Login objUpdateSite = new Acceliant.CoreLibrary.Login();
            string lstrPrefereceQuesId = string.Empty;
            strSingleOutput objCommonPreferences = new strSingleOutput();
            Hashtable hshUpdateSite = new Hashtable();
            try
            {
                lstrPrefereceQuesId = objUpdateSite.GetUserPrefSeqQtns(pstrLoginID, pstrClientID);
                objCommonPreferences.strOutput = lstrPrefereceQuesId;
            }
            catch (Exception ExUpdateSite)
            {
                WriteLogMessage(ExUpdateSite.Message);
                objCommonPreferences.strOutput = ExUpdateSite.Message;
                CreateLog("CTMSADMIN", "UpdateSite", ExUpdateSite.StackTrace);
            }
            return objCommonPreferences;
        }

        #endregion

        #region UpdateUserPreferences
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateUserPreferences
        Description   : Method is used to Update the Site Information
        Author        : Bhavya D
        Arguments     : strTrialName, intSiteID, status, strOptionalSections, strInvName
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage UpdateUserPreferences(string pstrClientID, string pstrLoginID, string pstrLanguage, string pstrSecretQues1ID, string pstrSecretQues2ID, string pstrSecretAns1, string pstrSecretAns2, string strSelectedTimeZone)
        {
            bool lblnResult = true;
            Acceliant.CoreLibrary.TrialManagement objUpdate = new Acceliant.CoreLibrary.TrialManagement();
            string lstrUpdateSite = string.Empty;
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            try
            {

                lblnResult = objUpdate.SaveUserPageLayoutForMobile(pstrClientID, pstrLoginID, pstrLanguage, pstrSecretQues1ID, pstrSecretQues2ID, pstrSecretAns1, pstrSecretAns2, strSelectedTimeZone);
                if (lblnResult == true)
                {
                    objUpValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objUpValidateStatusMessage.Status = "Failed";
                    objUpValidateStatusMessage.Message = "Failed";
                }
            }
            catch (Exception ExUpdateSite)
            {
                WriteLogMessage(ExUpdateSite.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExUpdateSite.Message;
                CreateLog("CTMSADMIN", "UpdateSite", ExUpdateSite.StackTrace);
            }
            return objUpValidateStatusMessage;
        }

        #endregion

        #region GetRoleResource

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetRoleResource       
                  Description   : To Get All Site List
                  Author        : Bhavya D
                  Arguments     :  pstrClientId
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<RoleResource> GetRoleResource(string pstrClientId)
        {
            DataTable ldtblRoles = null;
            RoleResource objRoleResourceList = new RoleResource();
            List<RoleResource> llstRoleResourceList = new List<RoleResource>();
            try
            {
                Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
                ldtblRoles = objCommonRole.GetRoleResource(pstrClientId);
                if (ldtblRoles.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblRoles.Rows.Count; i++)
                    {
                        llstRoleResourceList.Add(new RoleResource { GroupId = Convert.ToString(ldtblRoles.Rows[i]["GROUPID"]), GroupName = Convert.ToString(ldtblRoles.Rows[i]["GROUPNAME"]), SubGroupId = Convert.ToString(ldtblRoles.Rows[i]["SUBGROUPID"]), SubGroupName = Convert.ToString(ldtblRoles.Rows[i]["SUBGROUPNAME"]), PrivilegeId = Convert.ToString(ldtblRoles.Rows[i]["PRIVILEGEID"]), DisplayOrder = Convert.ToString(ldtblRoles.Rows[i]["DISPLAYORDER"]), Description = Convert.ToString(ldtblRoles.Rows[i]["DESCRIPTION"]), ControlType = Convert.ToString(ldtblRoles.Rows[i]["CONTROLTYPE"]) });
                    }
                }
            }
            catch (Exception exGetRoleResource)
            {
                WriteLogMessage(exGetRoleResource.Message);
                CreateLog("CTMSADMIN", "GetRoleResource", exGetRoleResource.StackTrace);
            }
            return llstRoleResourceList;
        }

        #endregion

        #region GetAllTrialList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetAllTrialList       
                  Description   : To Get Trials List for selected User
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public List<TrialList> GetAllTrialList(string pstrClientID, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrTrialNameWhere, string pstrTrialTypeWhere, string pstrTrialStatusWhere, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblTrial = null;
            Site objSiteList = new Site();
            List<TrialList> llstAllTrialList = new List<TrialList>();
            Int32 lintTotalCount = 0;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrTrialNameWhere != string.Empty)
                {
                    pstrTrialNameWhere = pstrTrialNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(TRIALNAME) like upper('" + pstrTrialNameWhere + "') ";
                }
                if (pstrTrialTypeWhere != string.Empty)
                {
                    pstrTrialTypeWhere = pstrTrialTypeWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(TRIALTYPE) like upper('" + pstrTrialTypeWhere + "') ";
                }
                if (pstrTrialStatusWhere != string.Empty)
                {
                    pstrTrialStatusWhere = pstrTrialStatusWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(TRIALSTATUS) like upper('" + pstrTrialStatusWhere + "') ";
                }
            }
            try
            {
                Acceliant.CoreLibrary.TrialManagement objCommon = new Acceliant.CoreLibrary.TrialManagement();
                ldtblTrial = objCommon.GetAllTrialList(pstrAdditionalWhereCondition, pstrSortExpression, pstrClientID, pintStartNum, pintEndNum, ref lintTotalCount);
                ldtblTrial.Columns.Add("SITEID");
                ldtblTrial.Columns.Add("SITENAME");
                ldtblTrial.Columns.Add("LOGINID");
                ldtblTrial.Columns.Add("SCHBACKUP");

                objCommon.GetTrialSitesAndUsersList(ref ldtblTrial);
                if (ldtblTrial.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblTrial.Rows.Count; i++)

                    {
                        string lstrTrialType = Convert.ToString(ldtblTrial.Rows[i]["TRIALTYPE"]);
                        lstrTrialType = lstrTrialType.TrimEnd(',');
                        lstrTrialType = lstrTrialType.TrimStart(',');
                        llstAllTrialList.Add(new TrialList { TrialId = Convert.ToString(ldtblTrial.Rows[i]["TRIALID"]), TrialName = Convert.ToString(ldtblTrial.Rows[i]["TRIALNAME"]), TrialType = lstrTrialType, TrialStatus = Convert.ToString(ldtblTrial.Rows[i]["TRIALSTATUS"]), SiteID = Convert.ToString(ldtblTrial.Rows[i]["SITEID"]), SiteName = Convert.ToString(ldtblTrial.Rows[i]["SITENAME"]), LoginID = Convert.ToString(ldtblTrial.Rows[i]["LOGINID"]), TotalCount = Convert.ToString(lintTotalCount), SchedulerBackUp = Convert.ToString(ldtblTrial.Rows[i]["SCHBACKUP"]), RANK = Convert.ToString(ldtblTrial.Rows[i]["RANK"]) });
                    }
                }
            }
            catch (Exception exGetSiteList)
            {
                WriteLogMessage(exGetSiteList.Message);
                CreateLog("CTMSADMIN", "GetTrialList", exGetSiteList.StackTrace);
            }
            return llstAllTrialList;
        }

        #endregion


        #region UpdateTrialList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : UpdateTrialList       
                  Description   : To Get Trials List for selected User
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

        [WebMethod]
        public ValidateStatusMessage UpdateTrialList(string pstrTrialName, string pstrTrialID, string pstrLanguage, string pstrLoginID, string pstrClientID, string pstrExitingUserList, string pstrNewUserList, string pstrExitingSiteList, string pstrNewSiteList)
        {
            string lstrDeallocatedSites = string.Empty;
            string lstrAllocatedSites = string.Empty;
            string lstrError = string.Empty;
            string lstrDeallocatedUsers = string.Empty;
            string lstrAllocatedUsers = string.Empty;
            bool lblnChkDeallocationUsers = true;
            bool lblnChkDeallocationSites = true;
            bool lblnresult = true;
            string strResourceDesc = string.Empty;
            string lstrCannotDeleteWithTrials = string.Empty;
            string lstrCannotDelWithDocs = string.Empty;
            string lstrCannotDelWithUsers = string.Empty;

            ValidateStatusMessage objStatusMsg = new ValidateStatusMessage();
            try
            {
                Acceliant.CoreLibrary.TrialManagement objTrialMgmt = new Acceliant.CoreLibrary.TrialManagement();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lstrCannotDeleteWithTrials = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_CANNOTDELSITEASSOCIATEDWITHTRIALS", ref strResourceDesc);
                lstrCannotDelWithDocs = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_CANNOTDELSITECONTAININGDOCS", ref strResourceDesc);
                lstrCannotDelWithUsers = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_CANNOTDELSITEASSIGNEDUSERS", ref strResourceDesc);
                string[] lstrarrErrorMsg = { lstrCannotDeleteWithTrials, lstrCannotDelWithDocs, lstrCannotDelWithUsers };
                #region Sites Allocation And Deallocation
                if (pstrExitingSiteList != pstrNewSiteList)
                {
                    if (pstrExitingSiteList != string.Empty)
                    {
                        lstrDeallocatedSites = Common.GetComparedValue(pstrExitingSiteList, pstrNewSiteList, "DeAllocation");
                        if (lstrDeallocatedSites != string.Empty)
                        {
                            lblnChkDeallocationSites = objTrialMgmt.CheckAndDeallocateSites(pstrTrialName, lstrDeallocatedSites.ToString(), Convert.ToInt32(pstrTrialID), lstrarrErrorMsg, ref lstrError);
                            objStatusMsg.Message = objStatusMsg.Message + "Deallocated Sites";
                        }
                    }
                    if (lblnChkDeallocationSites)
                    {
                        lstrAllocatedSites = Common.GetComparedValue(pstrExitingSiteList, pstrNewSiteList, "Allocation");
                        if (lstrAllocatedSites != string.Empty)
                            lblnresult = objTrialMgmt.AllocateSitesForTrial(pstrTrialName, Convert.ToInt32(pstrTrialID), lstrAllocatedSites, pstrLoginID, ref lstrError);
                        if (!lblnresult)
                            objStatusMsg.Message = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ERRALLOCATINGSITES", ref strResourceDesc);
                        else
                            objStatusMsg.Message = objStatusMsg.Message + "Allocated Sites";
                    }
                }
                #endregion Sites Allocation And Deallocation

                #region Users Allocation And Deallocation
                if (pstrExitingUserList != pstrNewUserList)
                {
                    if (pstrExitingUserList != string.Empty)
                    {
                        lstrDeallocatedUsers = Common.GetComparedValue(pstrExitingUserList, pstrNewUserList, "DeAllocation");
                        if (lstrDeallocatedUsers.ToString() != string.Empty)
                        {
                            lblnChkDeallocationUsers = objTrialMgmt.CheckAndDeallocateUsers(pstrTrialName, lstrDeallocatedUsers.ToString(), Convert.ToInt32(pstrTrialID), pstrLoginID, lstrarrErrorMsg);
                            objStatusMsg.Message = objStatusMsg.Message + "Deallocated Users";
                        }
                    }
                    if (lblnChkDeallocationUsers)
                    {
                        lstrAllocatedUsers = Common.GetComparedValue(pstrExitingUserList, pstrNewUserList, "Allocation");
                        if (lstrAllocatedUsers != string.Empty)
                            lblnresult = objTrialMgmt.AllocateUsersForTrial(Convert.ToInt32(pstrTrialID), pstrTrialName, lstrAllocatedUsers, pstrLoginID, pstrClientID, ref lstrError);
                        if (!lblnresult)
                            objStatusMsg.Message = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_ERRALLOCATINGUSERS", ref strResourceDesc);
                        else
                            objStatusMsg.Message = objStatusMsg.Message + "Allocated Users";
                    }
                }
                #endregion Users Allocation And Deallocation
            }
            catch (Exception exGetSiteList)
            {
                WriteLogMessage(exGetSiteList.Message);
                CreateLog("CTMSADMIN", "GetTrialList", exGetSiteList.StackTrace);
            }
            return objStatusMsg;
        }

        #endregion

        #region GetBackUpLogList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetBackUpLogList       
                  Description   : To Get All Site List for monitor list of Subject
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrFromPage,pstrCRFObjectID,pstrVisitID,pstrSectionID,pstrFieldID,pstrRowID,pintCurrPage
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */
        [WebMethod]
        public List<TrialBackUpLogList> GetBackUpLogList(string pstrClientID, int pintStartNum, int pintEndNum, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrTrialNameWhere, string pstrJobNameWhere, string pstrJobTypeWhere, string pstrStatusWhere)
        {
            DataTable ldtblTrialBackupLog = null;
            List<TrialBackUpLogList> llstAllTrialBackupLogList = new List<TrialBackUpLogList>();
            int lintTotalRecord = 0;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrTrialNameWhere != string.Empty)
                {
                    pstrTrialNameWhere = pstrTrialNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(TRIALNAME) like upper('" + pstrTrialNameWhere + "') ";
                }
                if (pstrJobNameWhere != string.Empty)
                {
                    pstrJobNameWhere = pstrJobNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(JOBNAME) like upper('" + pstrJobNameWhere + "') ";
                }
                if (pstrJobTypeWhere != string.Empty)
                {
                    pstrJobTypeWhere = pstrJobTypeWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(FREQUENCYTYPE) like upper('" + pstrJobTypeWhere + "') ";
                }
                if (pstrStatusWhere != string.Empty)
                {
                    pstrStatusWhere = pstrStatusWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " where upper(LOGSTATUS) like upper('" + pstrStatusWhere + "') ";
                }
            }

            try
            {
                Acceliant.CoreLibrary.TrialManagement objTrialMgmt = new Acceliant.CoreLibrary.TrialManagement();
                ldtblTrialBackupLog = objTrialMgmt.GetTrialsBackupLog(pstrClientID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalRecord);
                if (ldtblTrialBackupLog.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblTrialBackupLog.Rows.Count; i++)
                    {
                        llstAllTrialBackupLogList.Add(new TrialBackUpLogList { TrialName = Convert.ToString(ldtblTrialBackupLog.Rows[i]["TRIALNAME"]), JobName = Convert.ToString(ldtblTrialBackupLog.Rows[i]["JOBNAME"]), JobType = Convert.ToString(ldtblTrialBackupLog.Rows[i]["FREQUENCYTYPE"]), BackUpDate = Convert.ToString(ldtblTrialBackupLog.Rows[i]["TIMESTAMP"]), Status = Convert.ToString(ldtblTrialBackupLog.Rows[i]["LOGSTATUS"]), FileName = Convert.ToString(ldtblTrialBackupLog.Rows[i]["BACKUPPATH"]), Remarks = Convert.ToString(ldtblTrialBackupLog.Rows[i]["REMARKS"]), TotalRecord = Convert.ToString(lintTotalRecord) });
                    }
                }
            }
            catch (Exception exGetBackUpLogList)
            {
                WriteLogMessage(exGetBackUpLogList.Message);
                CreateLog("CTMSADMIN", "GetBackUpLogList", exGetBackUpLogList.StackTrace);
            }
            return llstAllTrialBackupLogList;
        }
        #endregion

        #region UpdateSubjectForUser

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : UpdateSubjectForUser       
                  Description   : To Allocate Subject for Super proxy User
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName, pstrLoginID, pstrSubjectList, pstrLastUpadtedLoginID
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */
        [WebMethod]
        public ValidateStatusMessage UpdateSubjectForUser(string pstrTrialName, string pstrLoginID, string pstrSubjectList, string pstrLastUpadtedLoginID)
        {
            bool lblnUpdateSubj;
            ValidateStatusMessage objStatusMsg = new ValidateStatusMessage();
            strSingleOutput objOutput = new strSingleOutput();
            string lstrErrorMsg = string.Empty;
            string lstrCRFObjectId = string.Empty;
            string lstCRFObjectID = string.Empty;
            try
            {
                Acceliant.CoreLibrary.User objUser = new Acceliant.CoreLibrary.User();
                string[] arrSubjectID = pstrSubjectList.Split(',');
                for (var i = 0; i < arrSubjectID.Length; i++)
                {
                    objOutput = GetCRFObjectId(pstrTrialName, arrSubjectID[i]);
                    lstrCRFObjectId = objOutput.strOutput;
                    lstCRFObjectID = lstCRFObjectID + "," + lstrCRFObjectId;
                }
                lstCRFObjectID = lstCRFObjectID.TrimStart(',');
                lblnUpdateSubj = objUser.AllocateSubjectsForUser(pstrTrialName, pstrLoginID, lstCRFObjectID, pstrLastUpadtedLoginID, ref lstrErrorMsg);
                if (lblnUpdateSubj)
                {
                    objStatusMsg.Status = "Success";
                    objStatusMsg.Message = "Success";
                }
                else
                {
                    objStatusMsg.Status = "Failed";
                    objStatusMsg.Message = lstrErrorMsg;
                }
            }
            catch (Exception exUpdateSubjectForUser)
            {
                WriteLogMessage(exUpdateSubjectForUser.Message);
                CreateLog("CTMSADMIN", "UpdateSubjectForUser", exUpdateSubjectForUser.StackTrace);
            }
            return objStatusMsg;
        }
        #endregion

        #region PreferencesChangePswd

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : PreferencesChangePswd       
                  Description   : To Change password in preferences
                  Author        : Bhavya D 
                  Arguments     :  pstrLoginID, pstrTrialName, pstrClientID, pstrOldPassword, pstrConfirmPassword, pstrLanguage
                  Returns       : bool
        -------------------------------------------------------------------------------------------------------------------------------- 
        */
        [WebMethod]
        public ValidateStatusMessage PreferencesChangePswd(string pstrTrialName, string pstrLoginID, string pstrClientID, string pstrLanguage, string pstrOldPassword, string pstrConfirmPassword)
        {
            bool lblnUpdateSubj;
            ValidateStatusMessage objStatusMsg = new ValidateStatusMessage();
            GlobalizationManager objGlobalizations = new GlobalizationManager();
            string lstrResourceDesc = string.Empty;
            try
            {
                Acceliant.CoreLibrary.Login objLogin = new Acceliant.CoreLibrary.Login();
                lblnUpdateSubj = objLogin.ChangePassword(pstrLoginID, pstrTrialName, pstrClientID, pstrOldPassword, pstrConfirmPassword, pstrLanguage);
                if (lblnUpdateSubj)
                {
                    objStatusMsg.Status = "Success";
                }
                else
                {
                    objStatusMsg.Status = "Failed";
                    objStatusMsg.Message = objGlobalizations.GetResourceLabel(pstrLanguage, "RES_MSG_INVALIDCURRENTPWDCASESENSITIVE", ref lstrResourceDesc);
                }
            }
            catch (Exception exPreferencesChangePswd)
            {
                WriteLogMessage(exPreferencesChangePswd.Message);
                CreateLog("CTMSADMIN", "PreferencesChangePswd", exPreferencesChangePswd.StackTrace);
            }
            return objStatusMsg;
        }
        #endregion
        # region OfflineDataCheck

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : OfflineDataCheck       
                      Description   : To Sync the data from offline
                      Author        : Bhavya D   
                      Arguments     :  NA   
                      Returns       : String
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public strSingleOutput OfflineDataCheck(string pstrTrialName, string pstrOfflineData)
        {
            DataTable ldtblOfflineData = null;
            bool lblOfflineData;
            strSingleOutput objOfflineDataCheck = new strSingleOutput();
            try
            {
                pstrOfflineData = pstrOfflineData.Replace("[", "");
                pstrOfflineData = "[" + pstrOfflineData + "]";
                ldtblOfflineData = JsonStringToDataTable(pstrOfflineData);
                Acceliant.CoreLibrary.Common objOfflineData = new Acceliant.CoreLibrary.Common();
                lblOfflineData = objOfflineData.InsertDataToTable(pstrTrialName, ldtblOfflineData);
                if (lblOfflineData == true)
                {
                    objOfflineDataCheck.strOutput = "Success";
                }
                else
                {
                    objOfflineDataCheck.strOutput = "Fail";
                }
            }
            catch (Exception exOfflineDataCheck)
            {
                WriteLogMessage(exOfflineDataCheck.Message);
            }
            return objOfflineDataCheck;
        }

        #endregion
        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : ToDataTable       
                      Description   : Json to data table conversion
                      Author        : Bhavya D   
                      Arguments     :  NA   
                      Returns       : String
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        public DataTable JsonStringToDataTable(string jsonString)
        {
            DataTable dt = new DataTable();
            string[] jsonStringArray = Regex.Split(jsonString.Replace("[", "").Replace("]", ""), "},{");
            List<string> ColumnsName = new List<string>();
            foreach (string jSA in jsonStringArray)
            {
                string[] jsonStringData = Regex.Split(jSA.Replace("{", "").Replace("}", ""), ",");
                foreach (string ColumnsNameData in jsonStringData)
                {
                    try
                    {
                        int idx = ColumnsNameData.IndexOf(":");
                        string ColumnsNameString = ColumnsNameData.Substring(0, idx - 1).Replace("\"", "");
                        if (!ColumnsName.Contains(ColumnsNameString))
                        {
                            ColumnsName.Add(ColumnsNameString);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw new Exception(string.Format("Error Parsing Column Name : {0}", ColumnsNameData));
                    }
                }
                break;
            }
            foreach (string AddColumnName in ColumnsName)
            {
                dt.Columns.Add(AddColumnName);
            }
            foreach (string jSA in jsonStringArray)
            {
                string[] RowData = Regex.Split(jSA.Replace("{", "").Replace("}", ""), ",");
                DataRow nr = dt.NewRow();
                foreach (string rowData in RowData)
                {
                    try
                    {
                        int idx = rowData.IndexOf(":");
                        string RowColumns = rowData.Substring(0, idx - 1).Replace("\"", "");
                        string RowDataString = rowData.Substring(idx + 1).Replace("\"", "");
                        nr[RowColumns] = RowDataString;
                    }
                    catch (Exception ex)
                    {
                        continue;
                    }
                }
                dt.Rows.Add(nr);
            }
            return dt;
        }


        public void ByteArrayToImagebyMemoryStream(byte[] imageByte)
        {
            // MemoryStream ms = new MemoryStream(imageByte);
            //System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
            //image.Save(@"D:\Upload\img.jpg");

            //MemoryStream ms = new MemoryStream(new Byte[] { 0x00, 0x01, 0x02 });
            //System.Drawing.Image returnImage = System.Drawing.Image.FromStream(ms, false, true);
            //returnImage.Save(@"D:\Upload\img.png");


            TypeConverter tc = TypeDescriptor.GetConverter(typeof(Bitmap));
            Bitmap bitmap1 = (Bitmap)tc.ConvertFrom(imageByte);
            bitmap1.Save(@"D:\Upload\img.bmp");
        }

        # region ImageUpload
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : ImageUpload
        Description : This Method is used to Upload the file
        Author : Bhavya D
        Arguments : f, fileName
        Returns : String
        --------------------------------------------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public bool UploadImg(string pstrTrialName, string pbyteImgUpload, string pstrFileType, string pstrFileName, string pstrFolderName, ref string pstrUploadErr, ref string pstrDocID, ref string pstrPath)
        {
            string lstrPath = string.Empty;
            Acceliant.CoreLibrary.Mail objMail = new Acceliant.CoreLibrary.Mail();
            MemoryStream ms = null;
            try
            {
                if (pbyteImgUpload != "")
                {
                    string[] strarr = pbyteImgUpload.Split(',');
                    byte[] bytes1 = Array.ConvertAll(strarr, Byte.Parse);
                    ms = new MemoryStream(bytes1);
                }
                else
                {
                    pstrUploadErr = "1";
                    return false;
                }

                lstrPath = objMail.GetAttachmentPath(pstrTrialName, pstrFolderName);
                pstrPath = lstrPath;
                string lstrExtn = string.Empty;
                DateTime dtTemp = DateTime.UtcNow;
                if (pstrFileName == "")
                {
                    pstrUploadErr = "1";
                    return false;
                }
                else
                {
                    if (pstrFolderName != "MAIL")
                    {
                        lstrExtn = System.IO.Path.GetExtension(pstrFileName);
                        pstrFileName = System.IO.Path.GetFileNameWithoutExtension(pstrFileName);
                        pstrDocID = dtTemp.Year.ToString() + dtTemp.Month.ToString() + dtTemp.Day.ToString();
                        pstrDocID = pstrDocID + dtTemp.Hour.ToString() + dtTemp.Minute.ToString() + dtTemp.Second.ToString() + dtTemp.Millisecond.ToString();
                        pstrFileName = pstrFileName + "_" + pstrDocID + lstrExtn;
                    }
                    if (pstrFileType == "File")
                    {
                        lstrPath = lstrPath + "/" + pstrFileName;
                        FileStream file = new FileStream(lstrPath, FileMode.Create, FileAccess.Write);
                        ms.WriteTo(file);
                    }
                    else
                    {
                        System.Drawing.Image image = System.Drawing.Image.FromStream(ms);
                        lstrPath = lstrPath + "/" + pstrFileName;
                        image.Save(lstrPath);
                    }
                    return true;
                }
            }
            catch (Exception err)
            {
                CreateLog(pstrTrialName, "ByteArray", err.ToString());
                pstrUploadErr = "2";
                return false;
            }
        }
        #endregion



        #region GetBackupTrialJobList

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetBackupTrialJobList       
                  Description   : To Get All BackupTrial Job List
                  Author        : Prakash Natarajan
                  Arguments     : pintTrialID, pstrSortExpression, pintStartNum, pintEndNum             *                
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
      */

        [WebMethod]
        public List<BackupTrialJob> GetBackupTrialJobList(string pstrTrialName, string pstrSortExpression, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblJobs = null;
            TrialManagement objTrialMgmt = new TrialManagement();
            List<BackupTrialJob> llstBackupTrialJob = new List<BackupTrialJob>();
            Int32 lintTotalCount = 0;
            int lintTrialID = 0;
            CTAdmin objCTAdmin = new CTAdmin();
            lintTrialID = objCTAdmin.GetTrialID(pstrTrialName);
            try
            {
                ldtblJobs = objTrialMgmt.GetJobList(lintTrialID, "", pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount);

                if (ldtblJobs.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblJobs.Rows.Count; i++)
                    {
                        llstBackupTrialJob.Add(new BackupTrialJob
                        {
                            JOBID = Convert.ToString(ldtblJobs.Rows[i]["JOBID"]),
                            JOBNAME = Convert.ToString(ldtblJobs.Rows[i]["JOBNAME"]),
                            FREQUENCYDATE = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCYDATE"]),
                            JOBTYPE = Convert.ToString(ldtblJobs.Rows[i]["JOBTYPE"]),
                            LOGINID = Convert.ToString(ldtblJobs.Rows[i]["LOGINID"]),
                            JOBSTATUS = Convert.ToString(ldtblJobs.Rows[i]["JOBSTATUS"]),
                            LASTUPDATEDON = Convert.ToString(ldtblJobs.Rows[i]["LASTUPDATEDON"]),
                            RANK = Convert.ToString(ldtblJobs.Rows[i]["RANK"]),
                            TotalRecord = Convert.ToString(lintTotalCount)
                        });
                    }
                }
            }
            catch (Exception exGetBackupTrialJobList)
            {
                WriteLogMessage(exGetBackupTrialJobList.Message);
                CreateLog("", "GetBackupTrialJobList", exGetBackupTrialJobList.StackTrace);
            }
            return llstBackupTrialJob;
        }

        #endregion

        #region GetBackupTrialJobInfo

        /*--------------------------------------------------------------------------------------------------------------------------
            Function Name : GetBackupTrialJobInfo       
            Description   : To Get specific BackupTrial Job Information
            Author        : Prakash Natarajan
            Arguments     :  pintTrialID, pstrJobID, pstrtzdiff
            Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
      */

        [WebMethod]
        public List<BackupTrialJob> GetBackupTrialJobInfo(string pstrTrialName, string pstrJobID, string pstrtzdiff)
        {
            DataTable ldtblJobs = null;
            TrialManagement objTrialMgmt = new TrialManagement();
            List<BackupTrialJob> llstBackupTrialJob = new List<BackupTrialJob>();
            int lintTrialID = 0;
            CTAdmin objCTAdmin = new CTAdmin();
            lintTrialID = objCTAdmin.GetTrialID(pstrTrialName);
            try
            {
                ldtblJobs = objTrialMgmt.GetJobInfo(Convert.ToString(lintTrialID), pstrJobID, pstrtzdiff);

                if (ldtblJobs.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblJobs.Rows.Count; i++)
                    {
                        llstBackupTrialJob.Add(new BackupTrialJob
                        {
                            JOBID = Convert.ToString(ldtblJobs.Rows[i]["JOBID"]),
                            JOBNAME = Convert.ToString(ldtblJobs.Rows[i]["JOBNAME"]),
                            JOBDESCRIPTION = Convert.ToString(ldtblJobs.Rows[i]["JOBDESCRIPTION"]),
                            STATUS = Convert.ToString(ldtblJobs.Rows[i]["STATUS"]),
                            FREQUENCY = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCY"]),
                            FREQUENCYTYPE = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCYTYPE"]),
                            FREQUENCYMONTH = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCYMONTH"]),
                            STARTTIME = Convert.ToString(ldtblJobs.Rows[i]["STARTTIME"]),
                            STARTDATE = Convert.ToString(ldtblJobs.Rows[i]["STARTDATE"]),
                            JOBSTATUS = Convert.ToString(ldtblJobs.Rows[i]["JOBSTATUS"]),
                            BACKUPPATH = Convert.ToString(ldtblJobs.Rows[i]["BACKUPPATH"])
                        });
                    }
                }
            }
            catch (Exception exGetBackupTrialJobList)
            {
                WriteLogMessage(exGetBackupTrialJobList.Message);
                CreateLog("", "GetBackupTrialJobInfo", exGetBackupTrialJobList.StackTrace);
            }
            return llstBackupTrialJob;
        }

        #endregion GetBackupTrialJobInfo

        #region CreateBackupTrialJob
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : CreateBackupTrialJob
        Description   : Method is used to create the backup trial job
        Author        : Prakash Natarajan
        Arguments     : strTrialName, intSiteID, status, strOptionalSections, strInvName
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage CreateBackupTrialJob(string pstrJobName, string pstrLanguage, string pstrJobDesc, string pstrTrialName, string pstrFreq, string pstrFreqDate, string pstrFreqWeek,
                                           string pstrFreqDays, string pstrBackupPath, string pstrLoginID, string pstrStatus, string pstrtzdiff)
        {
            bool lblnResult = false;
            TrialManagement objTrialMgmt = new TrialManagement();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            Hashtable hshUpdateSite = new Hashtable();
            int lintTrialID = 0;
            CTAdmin objCTAdmin = new CTAdmin();
            lintTrialID = objCTAdmin.GetTrialID(pstrTrialName);
            bool lblFileExists = Directory.Exists(pstrBackupPath);
            string strResourceDesc = string.Empty;
            GlobalizationManager objGlobalization = new GlobalizationManager();
            try
            {
                if (lblFileExists)
                    lblnResult = objTrialMgmt.CreateBackupTrialJob(pstrJobName, pstrJobDesc, Convert.ToString(lintTrialID), pstrFreq, pstrFreqDate, pstrFreqWeek,
                                                pstrFreqDays, pstrBackupPath, pstrLoginID, pstrStatus, pstrtzdiff, ref strErrorMsg);
                else
                {
                    lblnResult = false;
                    strErrorMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_INVALIDBACKUPPATH", ref strResourceDesc);
                }
                if (lblnResult)
                {
                    objUpValidateStatusMessage.Status = "Success";
                    objUpValidateStatusMessage.Message = "Job Created Succesfully";
                }
                else
                {
                    objUpValidateStatusMessage.Status = "Failed";
                    objUpValidateStatusMessage.Message = strErrorMsg;
                }
            }
            catch (Exception ExCreateBackupTrialJob)
            {
                WriteLogMessage(ExCreateBackupTrialJob.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExCreateBackupTrialJob.Message;
                CreateLog("CTMSADMIN", "Create Backup Trial Job", ExCreateBackupTrialJob.StackTrace);
            }
            return objUpValidateStatusMessage;
        }

        #endregion CreateBackupTrialJob

        #region UpdateBackupTrialJob
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : UpdateBackupTrialJob
        Description   : Method is used to create the backup trial job
        Author        : Prakash Natarajan
        Arguments     : strTrialName, intSiteID, status, strOptionalSections, strInvName
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage UpdateBackupTrialJob(string pstrFreqDate, string pstrFreqWeek, string pstrBackupPath, string pstrFreqDays, string pstrStatus, string pstrJobID, string pstrtzdiff)
        {

            bool lblnResult = false;
            TrialManagement objTrialMgmt = new TrialManagement();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            Hashtable hshUpdateSite = new Hashtable();
            try
            {
                lblnResult = objTrialMgmt.UpdateBackupTrialJob(pstrFreqDate, pstrFreqWeek, pstrBackupPath, pstrFreqDays, pstrStatus, pstrJobID, pstrtzdiff, ref strErrorMsg);
                if (lblnResult)
                {
                    objUpValidateStatusMessage.Status = "Success";
                    objUpValidateStatusMessage.Message = "Job Updated Succesfully";
                }
                else
                {
                    objUpValidateStatusMessage.Status = "Failed";
                    objUpValidateStatusMessage.Message = strErrorMsg;
                }
            }
            catch (Exception ExUpdateBackupTrialJob)
            {
                WriteLogMessage(ExUpdateBackupTrialJob.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExUpdateBackupTrialJob.Message;
                CreateLog("CTMSADMIN", "Update Backup Trial Job", ExUpdateBackupTrialJob.StackTrace);
            }
            return objUpValidateStatusMessage;
        }
        #endregion UpdateBackupTrialJob


        #region GetScheduleLog

        /*--------------------------------------------------------------------------------------------------------------------------
        Function Name : GetScheduleLog       
        Description   : To Get All Export Scheduled Job 
        Author        : Prakash Natarajan
        Arguments     : pstrTrialName,  pstrLoginID,  pstrAdditionalWhereCondition,  pstrSortExpression,  pstrTzdiff,  pintStartNum, pintEndNum         *                
        Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
      */

        [WebMethod]
        public List<ExportScheduler> GetScheduleLog(string pstrJobID, string pstrTrialName, string pstrLoginID, string pstrAdditionalWhereCondition, string pstrJobNameWhere, string pstrtFrequencyTypeWhere, string pstrSortExpression, string pstrTzdiff, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblJobs = null;
            DBExport objDBExport = new DBExport();
            Acceliant.CoreLibrary.Export objExport = new Acceliant.CoreLibrary.Export();
            List<ExportScheduler> llstExportJob = new List<ExportScheduler>();
            Int32 lintTotalCount = 0;
            string lstrSiteorSubjectIDs = string.Empty;
            if (pstrAdditionalWhereCondition == "Yes")
            {
                pstrAdditionalWhereCondition = "";
                if (pstrJobNameWhere != string.Empty)
                {
                    pstrJobNameWhere = pstrJobNameWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " AND upper(JOBNAME) like upper('" + pstrJobNameWhere + "') ";
                }
                if (pstrtFrequencyTypeWhere != string.Empty)
                {
                    pstrtFrequencyTypeWhere = pstrtFrequencyTypeWhere.Replace('*', '%');
                    pstrAdditionalWhereCondition = " AND upper(FREQUENCYTYPETODISP) like upper('" + pstrtFrequencyTypeWhere + "') ";
                }
            }
            try
            {
                ldtblJobs = objExport.GetScheduleLog(pstrJobID, pstrTrialName, pstrLoginID, pstrAdditionalWhereCondition, pstrSortExpression, pstrTzdiff, pintStartNum, pintEndNum, ref lintTotalCount);

                if (ldtblJobs.Rows.Count > 0)
                {
                    if (pstrJobID != string.Empty)
                        lstrSiteorSubjectIDs = objExport.GetJobSiteSubjects(pstrTrialName, Convert.ToInt32(pstrJobID), Convert.ToInt32(ldtblJobs.Rows[0]["EXPORTBY"]), null);
                    for (var i = 0; i < ldtblJobs.Rows.Count; i++)
                    {
                        llstExportJob.Add(new ExportScheduler
                        {
                            JOBID = Convert.ToString(ldtblJobs.Rows[i]["JOBID"]),
                            JOBNAME = Convert.ToString(ldtblJobs.Rows[i]["JOBNAME"]),
                            JOBDESCRIPTION = Convert.ToString(ldtblJobs.Rows[i]["JOBDESCRIPTION"]),
                            STATUS = Convert.ToString(ldtblJobs.Rows[i]["STATUS"]),
                            FREQUENCYTYPETODISP = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCYTYPETODISP"]),
                            FREQUENCYTYPE = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCYTYPE"]),
                            FREQUENCY = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCY"]),
                            FREQUENCYDATE = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCYDATE"]),
                            FREQUENCYDATETODISP = Convert.ToString(ldtblJobs.Rows[i]["FREQUENCYDATETODISP"]),
                            LOGINID = Convert.ToString(ldtblJobs.Rows[i]["LOGINID"]),
                            DATEOFCREATION = Convert.ToString(ldtblJobs.Rows[i]["DATEOFCREATION"]),
                            LASTUPDATEDON = Convert.ToString(ldtblJobs.Rows[i]["LASTUPDATEDON"]),
                            STARTDATE = Convert.ToString(ldtblJobs.Rows[i]["STARTDATE"]),
                            CODELISTTYPE = Convert.ToString(ldtblJobs.Rows[i]["CODELISTTYPE"]),
                            EXPORTTYPE = Convert.ToString(ldtblJobs.Rows[i]["EXPORTTYPE"]),
                            FILETYPE = Convert.ToString(ldtblJobs.Rows[i]["FILETYPE"]),
                            COMPRESSFILE = Convert.ToString(ldtblJobs.Rows[i]["COMPRESSFILE"]),
                            EXPORTBY = Convert.ToString(ldtblJobs.Rows[i]["EXPORTBY"]),
                            SELECTEDSECTIONS = Convert.ToString(ldtblJobs.Rows[i]["SELECTEDSECTIONS"]),
                            FORMATTYPE = Convert.ToString(ldtblJobs.Rows[i]["FORMATTYPE"]),
                            RANK = Convert.ToString(ldtblJobs.Rows[i]["RANK"]),
                            SiteorSubjectIDs = lstrSiteorSubjectIDs,
                            TotalCount = Convert.ToString(lintTotalCount)
                        });
                    }
                }
            }
            catch (Exception exGetScheduleLog)
            {
                WriteLogMessage(exGetScheduleLog.Message);
                CreateLog("", "GetScheduleLog", exGetScheduleLog.StackTrace);
            }
            return llstExportJob;
        }

        #endregion


        #region ScheduleExport
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : ScheduleExport
        Description   : Method is used to Scheduled the Export
        Author        : Prakash Natarajan
        Arguments     : strTrialName, pstrLoginID, pstrExportData, pstrTzdiff
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage ScheduleExport(string pstrTrialName, string pstrLoginID, string pstrExportData, string pstrTzdiff)
        {
            bool lblnResult = false;
            Export objExport = new Export();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            Hashtable htblJobDetail = new Hashtable();
            string[] lstrarrExportHeader ={"JOBID","JOBNAME","JOBDESCRIPTION","STATUS","FREQUENCYTYPE","FREQUENCYDATE","FREQUENCY","FORMATTYPE",
                                             "CODELISTTYPE","EXPORTTYPE","FILETYPE","COMPRESSFILE","EXPORTBY","SELECTEDSECTIONS","SITEORSUBJECTID",};
            string[] lstrarrExportData = pstrExportData.Split('#');
            for (int i = 0; i < lstrarrExportHeader.Length; i++)
            {
                htblJobDetail.Add(lstrarrExportHeader[i], lstrarrExportData[i]);
            }
            try
            {

                lblnResult = objExport.ScheduleExport(pstrTrialName, pstrLoginID, htblJobDetail, pstrTzdiff);
                if (lblnResult)
                {
                    objUpValidateStatusMessage.Status = "Success";
                    objUpValidateStatusMessage.Message = "Job Created Succesfully";
                }
                else
                {
                    objUpValidateStatusMessage.Status = "Failed";
                    objUpValidateStatusMessage.Message = "Failed";
                }
            }
            catch (Exception ExCreateBackupTrialJob)
            {
                WriteLogMessage(ExCreateBackupTrialJob.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExCreateBackupTrialJob.Message;
                CreateLog("CTMSADMIN", "Scheduled Export", ExCreateBackupTrialJob.StackTrace);
            }
            return objUpValidateStatusMessage;
        }

        #endregion CreateBackupTrialJob

        #region TrialCreation

        /*--------------------------------------------------------------------------------------------------------------------------
        Function Name : TrialCreation      
        Description   : To create Trial from Acceliant 
        Author        : venkatesan k 
        Arguments     :  pstrPath    
        Returns       : int
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public int TrialCreation(string pstrPath)
        {
            WriteToLog("API start");
            int status = 1;
            WriteToLog(status.ToString());
            try
            {
                WriteToLog("File path - "+pstrPath);   
                if (File.Exists(pstrPath))
                {
                    WriteToLog("File Exist");
                    ProcessStartInfo processInfo;
                    Process process;
                    processInfo = new ProcessStartInfo(pstrPath);
                    processInfo.CreateNoWindow = false;
                    processInfo.UseShellExecute = false;
                    processInfo.WorkingDirectory = Path.GetDirectoryName(pstrPath);
                    processInfo.RedirectStandardError = true;
                    processInfo.RedirectStandardOutput = true;
                    WriteToLog("process start");
                    process = Process.Start(processInfo);
                    process.WaitForExit();
                    process.Close();
                    status = process.ExitCode;
                    WriteToLog("process code - "+status.ToString());
                }
                else
                {
                    status = 2;
                }

            }
            catch (Exception exTrialCreation)
            {
                WriteLogMessage(exTrialCreation.Message);

            }
            return status;
        }

        #endregion

        #region TransformMREXMLBlank
        /*
        ---------------------------------------------------------------------------------------------------------
        Function Name : TransformMREXMLBlank
        Description   : Method is used to get secret question for configuration file
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID, intRoleID
        Returns       : void
        ----------------------------------------------------------------------------------------------------------
        */


        [WebMethod]
        public TransformSRE TransformMREXMLBlank(string pstrTrialName, string pstrLanguage, string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string strRoleID)
        {
            string pstrSectionName = string.Empty;
            string pstrDataFilesPath = string.Empty;
            CTAdmin objCTAdmin = new CTAdmin();
            pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
            pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DeployedForms\\MobileApp\\";
            DBHelper objDBHelper = null;
            bool pblnShowSecondPass = false;
            bool pblnWithData = true;
            string pstrSiteType = "E";
            string pstrDelView = "N";
            string strPrivilegeIDs = "2001,2104,2105,2108,2112,2113,2200,2123";
            string pstrOutputHTML = string.Empty;
            string pstrFieldID = string.Empty;
            string pstrFieldName = string.Empty;
            string pstrMRTableName = string.Empty;
            string pstrMRTableId = string.Empty;
            string pstrMRType = string.Empty;
            string pstrNoOfRows = "1";
            string lstrIDReplace = "_" + pstrVisitID + "_" + pstrSectionID + "_1";
            int pIntTotRows = 0;
            TransformSRE objMREOutput = new TransformSRE();
            try
            {
                Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
                DataTable pdtblPrivileges = objCommonRole.GetPrivilege(pstrTrialName, Convert.ToInt32(strRoleID), strPrivilegeIDs);
                objDBHelper = new DBHelper(pstrTrialName);
                SectionManagement objSecMgmt = new SectionManagement();
                FieldManagement objFieldMgmt = new FieldManagement();

                objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRTableName, ref pstrMRTableId);
                objSecMgmt.GetMRTypeAndFixedRows(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRType, ref pstrNoOfRows);
                pstrSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
                DataTable ldtblCRFFields = new DataTable();
                objFieldMgmt.GetMREFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref ldtblCRFFields);
                if (ldtblCRFFields.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblCRFFields.Rows.Count; i++)
                    {
                        pstrFieldID = pstrFieldID + "," + Convert.ToString(ldtblCRFFields.Rows[i]["COLUMNID"]);
                        pstrFieldName = pstrFieldName + "," + Convert.ToString(ldtblCRFFields.Rows[i]["COLUMNNAME"]);
                    }
                }
                pstrFieldID = pstrFieldID.Substring(1, pstrFieldID.Length - 1);
                pstrFieldName = pstrFieldName.Substring(1, pstrFieldName.Length - 1);
                Acceliant.CoreLibrary.CRFHandler objCRFHandler = new Acceliant.CoreLibrary.CRFHandler("EPRO", pstrFieldID, pstrLoginID);

                objCRFHandler.BindMREXSLContainer(pstrTrialName, pstrLanguage, ref pstrOutputHTML, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                               pstrDataFilesPath, pstrMRTableName, ShowMRE.OnlyMRE, Convert.ToInt16(pstrNoOfRows), "Incomplete", pblnShowSecondPass, pblnWithData, 1, "", pstrDelView, pstrSiteType, pdtblPrivileges, pstrMRType, 10, ref pIntTotRows);
                string strMREHtml = pstrOutputHTML.ToString();
                strMREHtml = strMREHtml.Replace(lstrIDReplace, lstrIDReplace + "_ogv");
                strMREHtml = strMREHtml.Replace("t in getTimes(RepeatNum)", "t_ogv in getTimes_ogv(RepeatNumOgv)");
                strMREHtml = strMREHtml.Replace("MRXSLTableId", "MRXSLTableIdOgv");
                strMREHtml = strMREHtml.Replace("DeleteRec($index)", "DeleteRecOgv($index)");
                strMREHtml = strMREHtml.Replace("txtRowNo_1", "txtRowNo_1_ogv");
                objMREOutput.HTMLOutput = strMREHtml;
                objMREOutput.FieldID = pstrFieldID;
                objMREOutput.FieldName = pstrFieldName;
            }
            catch (Exception TransformMREXML)
            {
                WriteLogMessage(TransformMREXML.Message);
                CreateLog(pstrTrialName, "TransformMREXML", TransformMREXML.StackTrace);
            }

            return objMREOutput;
        }
        #endregion

        #region DeleteSchedule
        /*
        ---------------------------------------------------------------------------------------------------------------
        Function Name : DeleteSchedule
        Description : This Method is used to Delete Imported Subject Data
        Author : Prakash Natarajan
        Arguments : pstrTrialName, pstrLoginID, pstrJobIDs
        Returns : bool
        ----------------------------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public bool DeleteSchedule(string pstrTrialName, string pstrLoginID, string pstrJobIDs)
        {
            DBExport objDBExport = new DBExport();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            bool lblnDeleteStatus = false;
            try
            {
                lblnDeleteStatus = objDBExport.DeleteSchedule(pstrTrialName, pstrLoginID, pstrJobIDs);
            }
            catch (Exception ExDeleteSchedule)
            {
                WriteLogMessage(ExDeleteSchedule.Message);
                objUpValidateStatusMessage.Status = "Failed";
                objUpValidateStatusMessage.Message = ExDeleteSchedule.Message;
                CreateLog("CTMSADMIN", "Delete Schedule", ExDeleteSchedule.StackTrace);
            }
            return lblnDeleteStatus;
        }
        #endregion DeleteSchedule

        # region GetAllVisit

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetAllVisit       
                      Description   : To Get the All the Visit List
                      Author        : Bhavya D 
                      Arguments     :  pstrTrialName    
                      Returns       : List
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public List<VisitSectionList> GetAllVisit(string pstrTrialName)
        {
            Acceliant.CoreLibrary.Export objDBVisit = null;
            DataTable ldtblVisit = new DataTable();
            List<VisitSectionList> llstAllVisitList = new List<VisitSectionList>();
            try
            {
                objDBVisit = new Acceliant.CoreLibrary.Export();
                string strName = string.Empty;
                ldtblVisit = objDBVisit.GetAllVisits(pstrTrialName, false);
                if (ldtblVisit.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblVisit.Rows.Count; i++)
                    {
                        llstAllVisitList.Add(new VisitSectionList
                        {
                            VISITID = Convert.ToString(ldtblVisit.Rows[i]["VISITID"]),
                            VISITNAME = Convert.ToString(ldtblVisit.Rows[i]["VISITNAME"]),
                            SECTIONID = Convert.ToString(ldtblVisit.Rows[i]["SectionIDs"])
                        });
                    }
                }
            }
            catch (Exception exGetAllVisit)
            {
                WriteLogMessage(exGetAllVisit.Message);
                CreateLog(pstrTrialName, "GetAllVisit", exGetAllVisit.StackTrace);
            }
            return llstAllVisitList;
        }
        #endregion

        # region SyncOfflineCrfData

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : SyncOfflineCrfData       
                      Description   : To Get the All the Visit List
                      Author        : Bhavya D 
                      Arguments     :  pstrTrialName, pstrCRFObjectID    
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public clsStatus SyncOfflineCrfData(string pstrTrialName, string pstrCRFData, string pstrLanguage, string pstrVersionID, string pstrLoginID,
                                            string pstrMRSubmitValue, string pstrVisitDate, string pstrSiteType, string pstrChangeReason)
        {
            Acceliant.CoreLibrary.Subject objDBVisit = null;
            clsStatus objStatus = new clsStatus();
            ValidateStatusMessage ObjValStatusMsg = new ValidateStatusMessage();
            strSingleOutput objOutput = new strSingleOutput();
            string lstrCRFObjID = string.Empty;
            string lstrSubjectID = string.Empty;
            string lstrVisitID = string.Empty;
            string lstrSectionID = string.Empty;
            string lstrFieldName = string.Empty;
            string pstrMissingValue = string.Empty;
            string pstrMissingReason = string.Empty;
            try
            {
                objDBVisit = new Acceliant.CoreLibrary.Subject();
                string strName = string.Empty;
                string[] lstrarrCRFData = pstrCRFData.Split(';');
                string lstrFieldData = string.Empty;
                for (var i = 0; i < lstrarrCRFData.Length; i++)
                {
                    string[] lstrSubjectData = lstrarrCRFData[i].Split(':');
                    string lstrSubjectDetails = lstrSubjectData[0];
                    string[] lstrarrSubjectDetails = lstrSubjectDetails.Split('#');
                    lstrFieldName = lstrarrSubjectDetails[0];
                    lstrVisitID = lstrarrSubjectDetails[1];
                    lstrSectionID = lstrarrSubjectDetails[2];
                    lstrSubjectID = lstrarrSubjectDetails[3];

                    lstrFieldData = lstrSubjectData[1];
                    objOutput = GetCRFObjectId(pstrTrialName, lstrSubjectID);
                    lstrCRFObjID = objOutput.strOutput;
                    ObjValStatusMsg = SubmitCRF(pstrTrialName, pstrLanguage, lstrCRFObjID, lstrVisitID, lstrSectionID, lstrFieldName,
                                                lstrFieldData, pstrVersionID, pstrLoginID, pstrMRSubmitValue, "Submit", pstrVisitDate,
                                                "InComplete", pstrSiteType, pstrChangeReason,pstrMissingValue,pstrMissingReason);
                }
                if (ObjValStatusMsg.Status == "Success")
                    objStatus.Status = "Success";
                else
                    objStatus.Status = "Failed";
            }
            catch (Exception exSyncOfflineCrfData)
            {
                WriteLogMessage(exSyncOfflineCrfData.Message);
                CreateLog(pstrTrialName, "SyncOfflineCrfData", exSyncOfflineCrfData.StackTrace);
            }
            return objStatus;
        }
        #endregion

        # region UploadFile
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : UploadFile
        Description : This Method is used to Upload the file
        Author : Bhavya D
        Arguments : f, fileName
        Returns : String
        --------------------------------------------------------------------------------------------------------------------------------
        */
        [WebMethod]
        public string UploadFile(byte[] pbyFileData, string pstrFilePath)
        {
            try
            {
                //// First Delete the file in server
                if (File.Exists(pstrFilePath)) // Delete the path in server
                    File.Delete(pstrFilePath);

                if (File.Exists(pstrFilePath))
                    return string.Format("Error : Not able to Delete the file in server - {0}", pstrFilePath);

                // Write the data to File
                using (FileStream objfilestream = new FileStream(pstrFilePath, FileMode.CreateNew, FileAccess.ReadWrite))
                {
                    objfilestream.Write(pbyFileData, 0, pbyFileData.Length);
                }

                return "OK";
            }
            catch (Exception ex)
            {
                return string.Format("Exception : ErrorMsg:{0} \n Path: {1}", ex.Message, pstrFilePath);
            }
        }
        #endregion

        # region GetAttachmentList

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetAttachmentList       
                      Description   : To Get the All the Visit List
                      Author        : Bhavya D 
                      Arguments     :  pstrTrialName, pstrCRFObjectID    
                      Returns       : List
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public List<AttachmentList> GetAttachmentList(string pstrTrialName, string pstrFromPage, string pstrIPAddress, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrTimeZoneDiff)
        {
            Acceliant.CoreLibrary.Subject objSubject = null;
            DataTable ldtblAttachment = new DataTable();
            List<AttachmentList> llstAttachmentList = new List<AttachmentList>();
            string lstrFileName = string.Empty;
            string lstrExtn = string.Empty;
            string lstrFileNameWithoutExtn = string.Empty;
            string lstrDataFilesPathList = string.Empty;
            Acceliant.CoreLibrary.CTAdmin objCTAdmin = new Acceliant.CoreLibrary.CTAdmin();
            var lstrLocalPath = System.Web.HttpContext.Current.Server.MapPath("");
            lstrLocalPath = lstrLocalPath + "\\Subjects\\";
            try
            {
                objSubject = new Acceliant.CoreLibrary.Subject();
                string lstrDataFilesPath = string.Empty;
                lstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                lstrDataFilesPath = lstrDataFilesPath + pstrTrialName + "\\CTForms\\UPLOAD\\";
                copyDirectory(lstrDataFilesPath, lstrLocalPath,"");
                ldtblAttachment = objSubject.GetAttachmentList(pstrTrialName, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrTimeZoneDiff);
                if (ldtblAttachment.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblAttachment.Rows.Count; i++)
                    {
                        lstrFileName = Convert.ToString(ldtblAttachment.Rows[i]["ATTACHMENTFILENAME"]);
                        lstrExtn = System.IO.Path.GetExtension(lstrFileName);
                        lstrFileNameWithoutExtn = System.IO.Path.GetFileNameWithoutExtension(lstrFileName);
                        lstrDataFilesPathList = lstrFileNameWithoutExtn + "_" + Convert.ToString(ldtblAttachment.Rows[i]["DOCID"]) + lstrExtn;
                        llstAttachmentList.Add(new AttachmentList
                        {
                            LoginID = Convert.ToString(ldtblAttachment.Rows[i]["LOGINID"]),
                            Comments = Convert.ToString(ldtblAttachment.Rows[i]["ATTACHMENTNAME"]),
                            AttachmentFileName = Convert.ToString(ldtblAttachment.Rows[i]["ATTACHMENTFILENAME"]),
                            AttachmentID = Convert.ToString(ldtblAttachment.Rows[i]["ATTACHMENTID"]),
                            DateTime = Convert.ToString(ldtblAttachment.Rows[i]["TSTAMP"]),
                            DocID = Convert.ToString(ldtblAttachment.Rows[i]["DOCID"]),
                            DirPath = lstrDataFilesPathList,
                            AcceliantDataPath = lstrDataFilesPath
                        });
                    }
                }
            }
            catch (Exception exGetAttachmentList)
            {
                WriteLogMessage(exGetAttachmentList.Message);
                CreateLog(pstrTrialName, "GetAttachmentList", exGetAttachmentList.StackTrace);
            }
            return llstAttachmentList;
        }
        #endregion

        #region DeleteAttachment

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : DeleteAttachment
        Description   : Method is used to Delete Attachment 
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLoginID, pstrMessageIDs, pstrFolderID
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage DeleteAttachment(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrVersionID, string pstrFromPage, string pstrFileNamewithPath, string pstrAttachmentID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrDeviceType)
        {
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            bool lblnDeleteMail = true;
            Acceliant.CoreLibrary.Subject objSubject = new Acceliant.CoreLibrary.Subject();
            try
            {
                lblnDeleteMail = objSubject.DeleteAttachment(pstrTrialName, pstrLoginID, pstrLanguage, pstrVersionID, pstrFromPage, pstrFileNamewithPath, pstrAttachmentID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrDeviceType);
                if (lblnDeleteMail == true)
                {
                    objValidateStatusMessage.Status = "Success";
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                }

            }
            catch (Exception ExDeleteAttachment)
            {
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExDeleteAttachment.Message;
                CreateLog(pstrTrialName, "DeleteAttachment", ExDeleteAttachment.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region AddAttachment

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : AddAttachment
        Description   : Method is used to add attachment in subject
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLoginID, pstrMessageIDs, pstrFolderID
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage AddAttachment(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrVersionID, string pstrFromPage, string pstrFileName, string pstrReason, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrDeviceType, string pblnUploadFile, string pstrDocID)
        {
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();            
            bool lblnAddAttahment = true;
            string lstrUploadErr = string.Empty;
            string lstrStatusMsg = string.Empty;
            Acceliant.CoreLibrary.Subject objSubject = new Acceliant.CoreLibrary.Subject();
            try
            {
                if (pstrFileName == "")                
                    lstrUploadErr = "1";                
                if (pblnUploadFile == "false")
                    lstrUploadErr = "2";
                lblnAddAttahment = objSubject.AddAttachment(pstrTrialName, pstrLanguage, pstrLoginID, pstrFromPage, pstrVersionID, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrFileName, pstrDeviceType, pstrReason, pstrDocID, Convert.ToBoolean(pblnUploadFile), lstrUploadErr, ref lstrStatusMsg);
                if (lblnAddAttahment == true)
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = lstrStatusMsg;
                }
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrStatusMsg;
                }

            }
            catch (Exception ExAddAttachment)
            {
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExAddAttachment.Message;
                CreateLog(pstrTrialName, "AddAttachment", ExAddAttachment.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region SendMailWithAttachment

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : SendMailWithAttachment
        Description   : Method is used to add attachment in subject
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLoginID, pstrMessageIDs, pstrFolderID
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage SendMailWithAttachment(string pstrTrialName, string pstrLoginID, string pstrLanguage, string pstrTo, string pstrCC, string pstrFileName1, string pstrFileName2, string pstrBCC, string pstrFromPage, string pstrMessageSubject, string pstrMessageBody, string pstrSendReceipt, string pstrMessageFlag, string pstrTimeDiff, string pstrMsgID, string pstrFile1Status, string pstrFile2Status, string pstrDirPath)
        {
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            bool lblnSendMail = false;
            string lstrUploadErr = string.Empty;
            string lstrDocID = string.Empty;
            string lstrStatusMsg = string.Empty;
            string lstrPath1 = string.Empty;
            string lstrPath2 = string.Empty;
            string lstrResDesc = string.Empty;
            Acceliant.CoreLibrary.Mail objMail = new Acceliant.CoreLibrary.Mail();
            DirectoryInfo ldirPath = new DirectoryInfo(pstrDirPath);
            GlobalizationManager objResorce = new GlobalizationManager();
            try
            {
                if (pstrFile1Status == "true" && pstrFile2Status == "true")
                    lblnSendMail = objMail.SendMessage(pstrTrialName, pstrLoginID, pstrLanguage, pstrTo, pstrCC, pstrBCC, pstrMessageSubject, pstrMessageBody, Convert.ToBoolean(pstrSendReceipt), pstrMessageFlag, pstrTimeDiff, pstrMsgID, true, pstrFileName1, pstrFileName2, ref lstrStatusMsg);
                else
                {
                    foreach (FileInfo file in ldirPath.GetFiles())
                    {
                        file.Delete();
                    }
                    foreach (DirectoryInfo dir in ldirPath.GetDirectories())
                    {
                        dir.Delete(true);
                    }
                    lstrStatusMsg = objResorce.GetResourceLabel(pstrLanguage, "RES_MSG_UPLOADERROR", ref lstrResDesc);
                }
                if (lblnSendMail == true)                
                    objValidateStatusMessage.Status = "Success";             
                else
                {
                    objValidateStatusMessage.Status = "Failed";
                    objValidateStatusMessage.Message = lstrStatusMsg;
                }

            }
            catch (Exception ExAddAttachment)
            {
                objValidateStatusMessage.Status = "Failed";
                objValidateStatusMessage.Message = ExAddAttachment.Message;
                CreateLog(pstrTrialName, "AddAttachment", ExAddAttachment.StackTrace);
            }
            return objValidateStatusMessage;
        }
        #endregion

        #region SessionValidation

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : SessionValidation
        Description   : Method is to Validate Session 
        Author        : Bhavya D
        Arguments     : pstrTrialName, pstrLoginID, pstrSessionID
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage SessionValidation(string pstrTrialName, string pstrLoginID, string pstrSessionID)
        {
            ValidateStatusMessage objMultipleOutput = new ValidateStatusMessage();
            bool lblnSession = true;
            try
            {
                Acceliant.CoreLibrary.Login objSessionValidate = new Acceliant.CoreLibrary.Login();
                lblnSession = objSessionValidate.ValidateSession(pstrTrialName, pstrLoginID, pstrSessionID);
                if (lblnSession == true)
                {
                    objMultipleOutput.Status = "Valid Session";
                }
                else
                {
                    objMultipleOutput.Status = "Not Valid";
                }
            }
            catch (Exception ExSessionValidation)
            {
                objMultipleOutput.Status = "Not Valid";
                CreateLog("CTMSADMIN", "SessionValidation", ExSessionValidation.StackTrace);
            }
            return objMultipleOutput;
        }
        #endregion

        # region GetVisitNotesAttachment

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetVisitNotesAttachment       
                      Description   : To Get the Visit Notes and Attachment Count
                      Author        : Bhavya
                      Arguments     :  pstrTrialName, pstrCRFObjectID, pstrSiteType, pstrDelView    
                      Returns       : List
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public List<VisitSectionList> GetVisitNotesAttachment(string pstrTrialName, string pstrCRFObjectID, string pstrCurrVersionID)
        {
            Acceliant.CoreLibrary.VisitManagement objDBVisit = null;
            List<VisitSectionList> llstAllVisitList = new List<VisitSectionList>();
            DataTable ldtblVisit = new DataTable();
            int lintTotalRecord = 0;
            try
            {
                objDBVisit = new Acceliant.CoreLibrary.VisitManagement();
                ldtblVisit = objDBVisit.GetVisitNotesAttachments(pstrTrialName, pstrCRFObjectID, pstrCurrVersionID, ref lintTotalRecord);
                if (ldtblVisit.Rows.Count > 0)
                {
                    for (var i = 0; i < ldtblVisit.Rows.Count; i++)
                    {
                        llstAllVisitList.Add(new VisitSectionList
                        {
                            VISITID = Convert.ToString(ldtblVisit.Rows[i]["VISITID"]),
                            VISITNAME = Convert.ToString(ldtblVisit.Rows[i]["VISITNAME"]),
                            HASNOTES = Convert.ToString(ldtblVisit.Rows[i]["HASNOTES"]),
                            HASATTACHMENT = Convert.ToString(ldtblVisit.Rows[i]["HASATTACHMENT"]),
                            VISITSTATUS = Convert.ToString(ldtblVisit.Rows[i]["STATUS"]),
                            TOTALRECORD = Convert.ToString(lintTotalRecord)
                        });
                    }
                }

            }
            catch (Exception exGetVisitNotesAttachment)
            {
                WriteLogMessage(exGetVisitNotesAttachment.Message);
                CreateLog(pstrTrialName, "GetVisitNotesAttachment", exGetVisitNotesAttachment.StackTrace);
            }
            return llstAllVisitList;
        }
        #endregion

        #region HasQueries

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : ClientCodeValidation
        Description   : Method is to Validate Client Code 
        Author        : Bhavya D
        Arguments     : pstrClientCode
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage HasQueries(string pstrTrialName, string pstrCRFObjId, string pstrVisitID, string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrLanguage)
        {
            ValidateStatusMessage objMultipleOutput = new ValidateStatusMessage();
            string lstrHasQueries = string.Empty;
            string lstrHasAnswerQueries = string.Empty;
            string lstrMsg = string.Empty;
            string strResourceDesc = string.Empty;
            try
            {
                Acceliant.CoreLibrary.Query objQueryStatus = new Acceliant.CoreLibrary.Query();
                GlobalizationManager objGlobalization = new GlobalizationManager();
                objQueryStatus.CheckOpenQueries(pstrTrialName, pstrCRFObjId, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, "2", ref lstrHasQueries, ref lstrHasAnswerQueries);
                if (lstrHasQueries == "true")
                {
                    lstrMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_SUBSECDEL_DISPMSG_I", ref strResourceDesc);
                }
                if (lstrMsg != "")
                {
                    objMultipleOutput.Status = "Query Exist";
                    objMultipleOutput.Message = lstrMsg;
                }
                else
                {
                    objMultipleOutput.Status = "Query does not exist";
                }
            }
            catch (Exception ExHasQueries)
            {
                objMultipleOutput.Status = "Failed";
                CreateLog("CTMSADMIN", "HasQueries", ExHasQueries.StackTrace);
            }
            return objMultipleOutput;
        }
        #endregion

        #region ScriptFilesCopy

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : ScriptFilesCopy
        Description   : Method is to Copy scrip files for each folder 
        Author        : Bhavya D
        Arguments     : pstrClientCode
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public strSingleOutput ScriptFilesCopy(string pstrTrialName, string pstrIPAddress)
        {
            strSingleOutput objOutput = new strSingleOutput();
            string lstrServerPath = string.Empty;
            string lstrScriptFilePath = string.Empty;
            string lstrLocalPath = string.Empty;
            string strResourceDesc = string.Empty;
            CTAdmin objCTAdmin = new CTAdmin();
            try
            {
                lstrServerPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                lstrScriptFilePath = lstrServerPath + pstrTrialName + "\\DeployedForms\\ScriptFiles";
                lstrLocalPath = System.Web.HttpContext.Current.Server.MapPath("");
                lstrLocalPath = lstrLocalPath + "\\" + pstrTrialName;
                if (!Directory.Exists(lstrLocalPath))
                {
                    Directory.CreateDirectory(lstrLocalPath);
                }
                copyDirectory(lstrScriptFilePath, lstrLocalPath, "\\MobApp1.js");
                objOutput.strOutput = "http:\\\\"+pstrIPAddress+"\\Acceliant\\AcceliantAPI\\"+pstrTrialName + "\\MobApp1.js";
            }
            catch (Exception ExScriptFilesCopy)
            {
                objOutput.strOutput = "Failed";
                CreateLog("CTMSADMIN", "ScriptFilesCopy", ExScriptFilesCopy.StackTrace);
            }
            return objOutput;
        }
        #endregion


        #region WriteLog

        /*
        -----------------------------------------------------------------------------------------------------------------
        Function Name : WriteLog
        Description   : Method is used to write log
        Author        : Bhavya D
        Arguments     : pstrTrialName, 
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage WriteLog(string pstrTrialName, string pstrLanguage, string pstrErrMessage, string pstrStatus, string pstrExceptionType, string pstrMethodName)
        {
            ValidateStatusMessage objOutput = new ValidateStatusMessage();
            string strResourceDesc = string.Empty;
            string lstrLocalPath = string.Empty;
            string lstrResDesc = string.Empty;
            Acceliant.LogHandler.AccLogHandler objLog = new Acceliant.LogHandler.AccLogHandler();
            GlobalizationManager objResource = new GlobalizationManager();
            try
            {
                objLog.LogMobileException(pstrTrialName, pstrErrMessage, pstrStatus, pstrExceptionType, pstrMethodName);
                objOutput.Status = "Success";
                objOutput.Message = objResource.GetResourceLabel(pstrLanguage, "RES_MSG_EXCEPTION", ref lstrResDesc);
            }
            catch (Exception ExWriteLog)
            {
                objOutput.Message = ExWriteLog.Message;
            }
            return objOutput;
        }
        #endregion

        #region GetAcceliantDataPath

        /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetAcceliantDataPath       
                  Description   : To Get AcceliantData File Path for Mail
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrFromPage
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
*/

        [WebMethod]
        public ShowMail GetAcceliantDataPath(string pstrTrialName, string pstrFromPage)
        {
            ShowMail objShowMail = new ShowMail();
            CTAdmin objCTAdmin = new CTAdmin();
            DateTime dtTemp = DateTime.UtcNow;
            string lstrDocID = string.Empty;
            try
            {
                    string lstrPathWithSerialNo = string.Empty;
                    Acceliant.CoreLibrary.Mail objMail = new Acceliant.CoreLibrary.Mail();
                    lstrPathWithSerialNo = objMail.GetAttachmentPath(pstrTrialName, pstrFromPage);
                    lstrDocID = dtTemp.Year.ToString() + dtTemp.Month.ToString() + dtTemp.Day.ToString();
                    lstrDocID = lstrDocID + dtTemp.Hour.ToString() + dtTemp.Minute.ToString() + dtTemp.Second.ToString() + dtTemp.Millisecond.ToString();
                    objShowMail.DocID = lstrDocID;
                    objShowMail.AcceliantDataPath = lstrPathWithSerialNo;
            }
            catch (Exception exGetAcceliantDataPath)
            {
                WriteLogMessage(exGetAcceliantDataPath.Message);
                CreateLog(pstrTrialName, "GetAcceliantDataPath", exGetAcceliantDataPath.StackTrace);
            }
            return objShowMail;
        }

        #endregion

        # region GetMonitorStatus

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : GetMonitorStatus       
                      Description   : To Update monitor status 
                      Author        : Bhavya D 
                      Arguments     : pstrTrialName, pstrFromPage, pstrCRFObjectID,
                                      pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]
        public MonitorStatus GetMonitorStatus(string pstrTrialName, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID,
                                                  string pstrSectionID, string pstrFieldID, string pstrRowID)
        {
            MonitorStatus objMonitorStatus = new MonitorStatus();
            Acceliant.CoreLibrary.Subject objSubjectMonitorNotes = new Acceliant.CoreLibrary.Subject();
            string lstrSectionStatus = string.Empty;
            string lstrStatus = string.Empty;
            try
            {
               objSubjectMonitorNotes.GetMonitorStatus(pstrFromPage, pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, ref lstrSectionStatus, ref lstrStatus);
               objMonitorStatus.SectionStatus = lstrSectionStatus;
               objMonitorStatus.SectionStatus = lstrStatus;
            }
            catch (Exception ExGetMonitorStatus)
            {
                WriteLogMessage(ExGetMonitorStatus.Message);
                CreateLog(pstrTrialName, "GetMonitorStatus", ExGetMonitorStatus.StackTrace);
            }
            return objMonitorStatus;
        }
        #endregion

        # region GetTrialForClient

        /*--------------------------------------------------------------------------------------------------------------------------
        Function Name : GetTrialForClient       
        Description   : To get the trial and credentials for client
        Author        : Prakash Natarajan
        Arguments     : pstrName,pstrEmailID,pstrPhoneNo
        Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        //[WebMethod]
        //public TrialForClient GetTrialForClient(string pstrFirstName, string pstrLastName,string pstrJobTitle, string pstrEmailID, string pstrPhoneNo,
        //                                        string pstrCountry, string pstrCompanyName, string pstrCompanySize)
        //{
        //    //WriteLogMessage("enter into get trial");
        //    TrialForClient objTrial = new TrialForClient();
        //    CTAdmin objCTAdmin = new CTAdmin();           
        //    string lstrStatus = string.Empty;
        //    try
        //    {
        //        objCTAdmin.GetTrialForClient(pstrFirstName, pstrLastName, pstrJobTitle, pstrEmailID, pstrPhoneNo, pstrCountry, pstrCompanyName, pstrCompanySize, ref lstrStatus);
        //        objTrial.Status = lstrStatus;                
        //    }
        //    catch (Exception ex)
        //    {
        //        objTrial.Status = "FAILURE";
        //        WriteLogMessage(ex.Message);
        //       // CreateLog(pstrTrialName, "GetMonitorStatus", ExGetMonitorStatus.StackTrace);
        //    }
        //    return objTrial;
        //}
        #endregion

        private void WriteToLog(string p_logMessage)
        {

            StreamWriter logStreamWriter = null;
            try
            {
                logStreamWriter = File.AppendText(@"C:\\CreateTrial.txt");
                logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), p_logMessage);
                logStreamWriter.Close();
            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
            }

        }
        [WebMethod]
        public int BatchFileTrialCreation(string pstrTrialName, string pstrPassword, string pstrUserName, string pstrInstancename,
               string pstrSQLInstallationPath, string pstrPaceServer, string pstrTrialEDCType, string pstrTrialPaperType, string pstrPapertype, string pstrQueueServer,
            string pstrAccesscode, string pstrClientID, string pstrDrugname, string pstrStartDate, string pstrCompletionDate, string pstrPatients, string pstrSites, string pstrSponsor, string pstrPhaseNumber, string pstrProtocol,
            string pstrProtocolDate, string pstrProtocolVer, string pstrAccShareDataPath)
        {
            WriteToLog("BatchFileTrialCreation start");
            string pstrAccDataPath = System.Configuration.ConfigurationManager.AppSettings["DataFolderPath"].Trim();
            string pstrSharedDrive = System.Configuration.ConfigurationManager.AppSettings["SharedDrive"].Trim();
            string pstrOracleInstPath = System.Configuration.ConfigurationManager.AppSettings["OracleInstalledPath"].Trim();
            int lintstatus = 1;
            WriteToLog("pstrAccDataPath " + pstrAccDataPath);
            WriteToLog("pstrSharedDrive " + pstrSharedDrive);
            WriteToLog("pstrOracleInstPath " + pstrOracleInstPath);
            WriteToLog("lintstatus " + lintstatus);
            try
            {
                lintstatus = UpdateBatchFile("addtrial", pstrAccDataPath, pstrTrialName, pstrPassword, pstrUserName, pstrInstancename);
                if (lintstatus == 1)
                {
                    lintstatus = UpdateSQLFile(pstrAccDataPath, pstrTrialName, pstrOracleInstPath, pstrSQLInstallationPath, pstrInstancename, pstrPaceServer, pstrTrialEDCType, pstrTrialPaperType, pstrPapertype, pstrQueueServer,
                                                pstrAccesscode, pstrClientID, pstrDrugname, pstrStartDate, pstrCompletionDate, pstrPatients, pstrSites, pstrSponsor, pstrPhaseNumber, pstrProtocol, pstrProtocolDate, pstrProtocolVer, pstrAccShareDataPath);
                    if (lintstatus == 1)
                    {
                        //WriteToLog("beforeExecScriptFile");
                        lintstatus = ExecuteScriptFile(pstrSharedDrive, pstrTrialName);

                    }
                }
            }
            catch (Exception exTrialCreation)
            {
                WriteLogMessage(exTrialCreation.Message);
                lintstatus = 2;

            }
            return lintstatus;



        }
        [WebMethod]
        public int BatchFileCodingCreation(string pstrTrialName, string pstrInstancename, string pstrSQLInstalledPath)
        {
            string pstrAccDataPath = System.Configuration.ConfigurationManager.AppSettings["DataFolderPath"].Trim();
            string pstrSharedDrive = System.Configuration.ConfigurationManager.AppSettings["SharedDrive"].Trim();
            string pstrOracleInstPath = System.Configuration.ConfigurationManager.AppSettings["OracleInstalledPath"].Trim();
            int lintstatus = 1;
            try
            {
                lintstatus = ReadCodingBatchFile(pstrAccDataPath, pstrTrialName);
                if (lintstatus == 1)
                    lintstatus = ExecuteCodingScriptFile(pstrAccDataPath, pstrTrialName, pstrInstancename, pstrSharedDrive, pstrSQLInstalledPath);
            }
            catch (Exception exCodingCreation)
            {
                WriteLogMessage(exCodingCreation.Message);
                lintstatus = 9;

            }
            return lintstatus;

        }
        /*
          --------------------------------------------------------------------------------------------------------------------------------
           Function Name : UpdateBatchFile
           Description : This Method is used to update batch file
           Author : Vasanth M
           Arguments : pstrBatchFile
           Returns : bool
          --------------------------------------------------------------------------------------------------------------------------------
        */
        private int UpdateBatchFile(string pstrBatchFile, string pstrAccDataPath, string pstrTrialName, string pstrPassword, string pstrUserName, string pstrInstancename)
        {
            WriteToLog("UpdateBatchFile start");
            string strFileName = string.Empty;
            StreamReader srFileRead;
            int lintAccessRight = 1;
            try
            {
                string strTrialFolderPath = Convert.ToString(pstrAccDataPath) + "\\DataFiles\\" + pstrTrialName;
                WriteToLog("strTrialFolderPath " + strTrialFolderPath);
                if (Directory.Exists(strTrialFolderPath))
                {
                    //Directory.Delete(strTrialFolderPath, true);
                    DirectoryInfo dirinfo = new DirectoryInfo(strTrialFolderPath);
                    FileInfo[] fname = dirinfo.GetFiles();
                    try
                    {
                        foreach (FileInfo f in fname)
                        {
                            if (f.Extension.ToUpper().Equals(".SQL"))
                            {
                                f.Delete();
                            }
                            if (f.Extension.ToUpper().Equals(".BAT"))
                            {
                                f.Delete();
                            }
                        }
                    }
                    catch (Exception ExDeleteBatchFile)
                    {
                        //"FailDeleteBatch"
                        AccLogHandler.LogMessage("", "Failed while deleting batch and SQL files after Trial Creation  :" + ExDeleteBatchFile);
                        return 3;
                    }
                }
                else
                {
                    Directory.CreateDirectory(strTrialFolderPath);
                }
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    WriteToLog("ORACLEDB ");
                    bool blnCopy = CopyDirectory(Convert.ToString(pstrAccDataPath) + "\\DataFiles\\DefaultTrialScript\\Oracle", strTrialFolderPath);
                    if (blnCopy)
                    {
                        strFileName = strTrialFolderPath + "\\" + pstrBatchFile + ".bat";
                        srFileRead = new StreamReader(strFileName);
                        string strFileContent = srFileRead.ReadToEnd();
                        srFileRead.Close();
                        strFileContent = strFileContent.Replace("SYSPWD", pstrPassword);
                        strFileContent = strFileContent.Replace("SYS", pstrUserName);
                        strFileContent = strFileContent.Replace("INSTANCE_NAME", pstrInstancename);
                        StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\" + pstrBatchFile + ".bat", false);
                        swFile.Write(strFileContent);
                        swFile.Close();
                    }
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    WriteToLog("SQLSERVERDB ");
                    bool blnCopy = CopyDirectory(Convert.ToString(pstrAccDataPath) + "\\DataFiles\\DefaultTrialScript\\SQLServer", strTrialFolderPath);
                    WriteToLog("blnCopy " + blnCopy.ToString());
                    if (blnCopy)
                    {
                        strFileName = strTrialFolderPath + "\\" + pstrBatchFile + ".bat";
                        srFileRead = new StreamReader(strFileName);
                        string strFileContent = srFileRead.ReadToEnd();
                        srFileRead.Close();

                        string strConn = Configuration.ConnectionString;
                        string[] strarrValues = strConn.Split(';');
                        string strServerName = string.Empty;
                        string strPassword = string.Empty;
                        if (strarrValues.Length > 0)
                        {
                            foreach (string str in strarrValues)
                            {
                                if (str.ToUpper().IndexOf("DATA SOURCE") > -1)
                                {
                                    string[] strarrTemp = str.Split('=');
                                    strServerName = strarrTemp[1].Trim();
                                    //ViewState["Servername"] = strarrTemp[1].Trim();
                                }
                                if (str.ToUpper().IndexOf("PASSWORD") > -1)
                                {
                                    string[] strarrTemp = str.Split('=');
                                    strPassword = strarrTemp[1].Trim();
                                }
                            }
                        }
                        strFileContent = strFileContent.Replace("<ServerName>", strServerName);
                        strFileContent = strFileContent.Replace("<Password>", strPassword);
                        strFileContent = strFileContent.Replace("<TRIALNAME>", pstrTrialName);
                        StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\" + pstrBatchFile + ".bat", false);
                        swFile.Write(strFileContent);
                        swFile.Close();
                    }
                    else
                    {
                        lintAccessRight = 3;//FailCopyDataFiles
                    }
                }
            }
            catch (Exception ExReadBatchFile)
            {
                AccLogHandler.LogMessage("", "Failed while replacing values in batch files:" + ExReadBatchFile);
                lintAccessRight = 4;//Failvaluebatch
            }
            return lintAccessRight;
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
Function Name : CopyDirectory
Description : This Method is used to Copy files from one folder to another folder
Author : Vasanth M
Arguments : N/A
Returns : bool
--------------------------------------------------------------------------------------------------------------------------------
*/

        private bool CopyDirectory(string pstrFromDirectory, string pstrToDirectory)
        {
            try
            {
                DirectoryInfo dfCopy = new DirectoryInfo(pstrFromDirectory);
                foreach (FileInfo fCopy in dfCopy.GetFiles())
                {
                    fCopy.CopyTo(Path.Combine(pstrToDirectory, fCopy.Name));
                }
                foreach (DirectoryInfo dfInfo in dfCopy.GetDirectories())
                {
                    string strSubDirectory = Path.Combine(pstrToDirectory, dfInfo.Name);
                    Directory.CreateDirectory(strSubDirectory);
                    CopyDirectory(dfInfo.FullName, strSubDirectory);
                }
                return true;
            }
            catch (Exception ExCopyDirectory)
            {
                AccLogHandler.LogMessage("", "Failed while copying sub files :" + ExCopyDirectory);
                return false;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
         Function Name : UpdateSQLFile
         Description : This Method is used to update sql file which id used for creating trial DB
         Author : Vasanth M
         Arguments : N/A
         Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
      */
        private int UpdateSQLFile(string pstrAccDataPath, string pstrTrialName, string pstrOracleInstPath, string pstrSQLInstallationPath, string pstrInstancename, string pstrPaceServer, string pstrTrialEDCType, string pstrTrialPaperType, string pstrPapertype, string pstrQueueServer,
            string pstrAccesscode, string pstrClientID, string pstrDrugname, string pstrStartDate, string pstrCompletionDate, string pstrPatients, string pstrSites, string pstrSponsor, string pstrPhaseNumber, string pstrProtocol, string pstrProtocolDate, string pstrProtocolVer, string pstrAccShareDataPath)
        {
            string strFileName = string.Empty;
            try
            {
                WriteToLog("UpdateSQLFile start");
                strFileName = Convert.ToString(pstrAccDataPath) + "\\DataFiles\\" + pstrTrialName;
                WriteToLog("strFileName " + strFileName);
                DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                FileInfo[] fname = dirinfo.GetFiles();
                if (Configuration.DefaultConnection.ToUpper() == Common.ORACLEDB)
                {
                    WriteToLog("ORACLEDB ");
                    foreach (FileInfo f in fname)
                    {
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContent = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContent = strFileContent.Replace(@"D:\App", pstrOracleInstPath.Trim());
                            strFileContent = strFileContent.Replace("<TRIALNAME>", pstrTrialName);
                            strFileContent = strFileContent.Replace("<INSTANCENAME>", pstrInstancename);
                            strFileContent = strFileContent.Replace(@"\\ServerName\ShareName\datafiles\", "" + Convert.ToString(pstrAccShareDataPath) + @"\datafiles\");
                            if (pstrPaceServer != "")
                            {
                                strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + pstrPaceServer + @"/CodingEngine/CodingServiceImp.svc");
                            }
                            if (pstrTrialPaperType == "Paper" && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace("Paper1", "" + pstrPapertype + "");
                            }
                            else
                            {
                                strFileContent = strFileContent.Replace("Paper1", "No");
                            }
                            if (pstrTrialEDCType == "EDC" && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace("EDC1", "Yes");
                            }
                            else
                            {
                                strFileContent = strFileContent.Replace("EDC1", "No");
                            }

                            strFileContent = strFileContent.Replace("ACCELIANT_QUEUESERVER", pstrQueueServer);
                            if (pstrAccesscode != "" && (f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace("1111", "" + pstrAccesscode + "");
                            }
                            strFileContent = strFileContent.Replace("<CLIENTCODE>", pstrClientID);
                            strFileContent = strFileContent.Replace("<DRUGNAME>", (pstrDrugname == "") ? "0" : pstrDrugname.Trim());
                            strFileContent = strFileContent.Replace("<STARTDATE>", "to_date('" + pstrStartDate.Trim() + "','mm-dd-yyyy')");
                            strFileContent = strFileContent.Replace("<COMPLETIONDATE>", "to_date('" + pstrCompletionDate.Trim() + "','mm-dd-yyyy')");
                            strFileContent = strFileContent.Replace("<PATIENTS>", (pstrPatients == "") ? "0" : pstrPatients.Trim());
                            strFileContent = strFileContent.Replace("<PLANNEDSITE>", (pstrSites == "") ? "0" : pstrSites.Trim());
                            strFileContent = strFileContent.Replace("<SPONSORNAME>", (pstrSponsor == "") ? "0" : pstrSponsor.Trim());
                            strFileContent = strFileContent.Replace("<PHASENO>", (pstrPhaseNumber == "") ? "0" : pstrPhaseNumber.Trim());
                            strFileContent = strFileContent.Replace("<PROTOCOLNO>", (pstrProtocol == "") ? "0" : pstrProtocol.Trim());
                            strFileContent = strFileContent.Replace("<PROTOCOLDATE>", "to_date('" + pstrProtocolDate.Trim() + "','mm-dd-yyyy')");
                            strFileContent = strFileContent.Replace("<PROTOCOLVERNO>", (pstrProtocolVer == "") ? "0" : pstrProtocolVer.Trim());
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContent);
                            srWrite.Close();
                        }
                    }
                }
                else if (Configuration.DefaultConnection.ToUpper() == Common.SQLSERVERDB)
                {
                    WriteToLog("SQLSERVERDB ");
                    foreach (FileInfo f in fname)
                    {
                        WriteToLog("Filename " + f.DirectoryName);
                        WriteToLog("Filename " + f.FullName + f.Extension);
                        if (f.Extension.ToUpper().Equals(".SQL"))
                        {
                            WriteToLog("extension SQL");
                            StreamReader srRead = new StreamReader(f.FullName);
                            string strFileContent = srRead.ReadToEnd();
                            srRead.Close();

                            strFileContent = strFileContent.Replace("<TRIALNAME>", pstrTrialName);
                            strFileContent = strFileContent.Replace("<INSTANCENAME>", pstrInstancename);
                            strFileContent = strFileContent.Replace("c:\\program files\\microsoft sql server", pstrSQLInstallationPath);
                            strFileContent = strFileContent.Replace(@"\\ServerName\ShareName\datafiles\", "" + Convert.ToString(pstrAccShareDataPath) + @"\datafiles\");
                            if (pstrPaceServer != "")
                            {
                                strFileContent = strFileContent.Replace(@"http://servername/pace/V2.0O/AIM", @"http://" + pstrPaceServer + @"/CodingEngine/CodingServiceImp.svc");

                            }
                            strFileContent = strFileContent.Replace("ACCELIANT_QUEUESERVER", pstrQueueServer);
                            if (pstrAccesscode != "" && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace("1111", "" + pstrAccesscode.Trim() + "");
                            }
                            if (pstrTrialPaperType == "Paper" && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace("Paper1", "" + pstrPapertype.Trim() + "");
                            }
                            else
                            {
                                strFileContent = strFileContent.Replace("Paper1", " ");
                            }
                            if (pstrTrialEDCType == "EDC" && (f.Name == "CreateStudywithCTADMIN.sql" || f.Name == "CreateTrial.sql"))
                            {
                                strFileContent = strFileContent.Replace("EDC1", "Yes");
                            }
                            else
                            {
                                strFileContent = strFileContent.Replace("EDC1", "No");
                            }
                            strFileContent = strFileContent.Replace("<CLIENTCODE>", "" + pstrClientID + "");
                            strFileContent = strFileContent.Replace("<DRUGNAME>", "" + pstrDrugname.Trim() + "");
                            strFileContent = strFileContent.Replace("<STARTDATE>", "" + pstrStartDate.Trim() + "");
                            strFileContent = strFileContent.Replace("<COMPLETEIONDATE>", "" + pstrCompletionDate.Trim() + "");
                            strFileContent = strFileContent.Replace("<PATIENTS>", (pstrPatients == "") ? null : pstrPatients.Trim());
                            strFileContent = strFileContent.Replace("<PLANNEDSITE>", (pstrSites == "") ? null : pstrSites.Trim());
                            strFileContent = strFileContent.Replace("<SPONSORNAME>", "" + pstrSponsor.Trim() + "");
                            strFileContent = strFileContent.Replace("<PHASENO>", (pstrPhaseNumber == "") ? null : pstrPhaseNumber.Trim());
                            strFileContent = strFileContent.Replace("<PROTOCOLNO>", "" + pstrProtocol.Trim() + "");
                            strFileContent = strFileContent.Replace("<PROTOCOLDATE>", "" + pstrProtocolDate.Trim() + "");
                            strFileContent = strFileContent.Replace("<PROTOCOLVERNO>", "" + pstrProtocolVer.Trim() + "");
                            StreamWriter srWrite = new StreamWriter(f.FullName);
                            srWrite.Write(strFileContent);
                            srWrite.Close();
                        }
                        WriteToLog("------------------------------- ");
                    }

                }
                return 1;
            }
            catch (Exception ExReadSQLFile)
            {
                AccLogHandler.LogMessage("", "Failed while updating values in SQL File :" + ExReadSQLFile);
                WriteToLog("ExReadSQLFile " + ExReadSQLFile.Message);
                return 5;//FailUpdateSQl
            }
        }

        /*
           --------------------------------------------------------------------------------------------------------------------------------
            Function Name : ExecuteScriptFile
            Description : This Method is used for executing script file
            Author : Vasanth M
            Arguments : strFilePath
            Returns : bool
           --------------------------------------------------------------------------------------------------------------------------------
         */
        public int ExecuteScriptFile(string pstrSharedDrive, string pstrTrialName)
        {
            int lintstatus = 1;
            try
            {
                string filePath = @"" + pstrSharedDrive + @"\AcceliantData\datafiles\" + pstrTrialName + @"\AddTrial.bat";
                WriteToLog(filePath);
                lintstatus = runbatchfile(filePath);
                return lintstatus;
            }
            catch (Exception ExExecute)
            {
                AccLogHandler.LogMessage("", "Failed while executing batch file :" + ExExecute);
                return 6;//FailExecBatch
            }
        }
        /*
       --------------------------------------------------------------------------------------------------------------------------------
        Function Name : runbatchfile
        Description : This Method is used for executing batch file by calling API web service
        Author : Vasanth M
        Arguments : filepath
        Returns :bool
       --------------------------------------------------------------------------------------------------------------------------------
     */
        public int runbatchfile(string filepath)
        {
            try
            {
                WriteToLog("runbatchfile");
                int response = 0;
                response = TrialCreation(filepath);
                if (response == 2)
                {
                    //FailExecBatch
                    return 6;
                }
                else
                {
                    return 1;
                }
            }
            catch (Exception Exrunbatchfile)
            {
              //FailExecBatch
                AccLogHandler.LogMessage("", "Failed while executing  batch file :" + Exrunbatchfile);
                return 6;
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
         Function Name : ReadCodingBatchFile
         Description : This Method is used to update Coding batch file
         Author : Vasanth MVasanth M
         Arguments : N/A
         Returns : bool
        --------------------------------------------------------------------------------------------------------------------------------
      */
        private int ReadCodingBatchFile(string pstrAccDataPath, string pstrTrialName)
        {
            string strTrialFolderPath = Convert.ToString(pstrAccDataPath) + "\\DataFiles\\" + pstrTrialName;
            try
            {
                bool blnCopy = CopyDirectory(Convert.ToString(pstrAccDataPath) + "\\DataFiles\\CodingEngineScript", strTrialFolderPath);
                if (blnCopy)
                {
                    //string strFileName = strTrialFolderPath + "\\CodingEngineScript\\RunCodingDBCreation.bat";
                    string strFileName = strTrialFolderPath + "\\RunCodingDBCreation.bat";
                    StreamReader srFileRead = new StreamReader(strFileName);
                    string strFileContent = srFileRead.ReadToEnd();
                    srFileRead.Close();
                    string strConn = Configuration.ConnectionString;
                    string[] strarrValues = strConn.Split(';');
                    string strServerName = string.Empty;
                    string strPassword = string.Empty;
                    if (strarrValues.Length > 0)
                    {
                        foreach (string str in strarrValues)
                        {
                            if (str.ToUpper().IndexOf("DATA SOURCE") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strServerName = strarrTemp[1].Trim();
                            }
                            if (str.ToUpper().IndexOf("PASSWORD") > -1)
                            {
                                string[] strarrTemp = str.Split('=');
                                strPassword = strarrTemp[1].Trim();
                            }
                        }
                    }

                    strFileContent = strFileContent.Replace("<servername>", strServerName);
                    strFileContent = strFileContent.Replace("<password>", strPassword);

                    //StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\CodingEngineScript\\RunCodingDBCreation.bat", false);
                    StreamWriter swFile = new StreamWriter(strTrialFolderPath + "\\RunCodingDBCreation.bat", false);
                    swFile.Write(strFileContent);
                    swFile.Close();
                }

                return 1;
            }
            catch (Exception ExReadCodingBatchFile)
            {
                //"FailvalueCodingbatch"
                AccLogHandler.LogMessage("", "Failed while replacing values in Coding batch files:" + ExReadCodingBatchFile);
                return 7;
            }
        }
        /*
--------------------------------------------------------------------------------------------------------------------------------
 Function Name : ExecuteCodingScriptFile
 Description : This Method is used for executing Coding script file
 Author : Vasanth M
 Arguments : strFilePath
 Returns : bool
--------------------------------------------------------------------------------------------------------------------------------
*/
        public int ExecuteCodingScriptFile(string pstrAccDataPath, string pstrTrialName, string pstrInstancename, string pstrSharedDrive, string pstrSQLInstallationPath)
        {
            try
            {
                string strFileName = Convert.ToString(pstrAccDataPath) + "\\DataFiles\\" + pstrTrialName;
                DirectoryInfo dirinfo = new DirectoryInfo(strFileName);
                FileInfo[] fname = dirinfo.GetFiles();
                foreach (FileInfo f in fname)
                {
                    if (f.Extension.ToUpper().Equals(".SQL"))
                    {
                        StreamReader srRead = new StreamReader(f.FullName);
                        string strFileContent = srRead.ReadToEnd();
                        srRead.Close();
                        strFileContent = strFileContent.Replace("<INSTANCENAME>", pstrInstancename);
                        strFileContent = strFileContent.Replace("c:\\program files\\microsoft sql server", pstrSQLInstallationPath);
                        StreamWriter srWrite = new StreamWriter(f.FullName);
                        srWrite.Write(strFileContent);
                        srWrite.Close();
                    }
                }
                string filePath = @"" + Convert.ToString(pstrSharedDrive) + @"\AcceliantData\datafiles\" + pstrTrialName + @"\RunCodingDBCreation.bat";
                int blnstatus = runbatchfile(filePath);
                return blnstatus;
            }
            catch (Exception ExExecuteCodingScriptFile)
            {
                //"FailExecCodingBatch"
                AccLogHandler.LogMessage("", "Failed while executing  Coding batch file :" + ExExecuteCodingScriptFile);
                return 8;
            }
        }

    }
}
 

