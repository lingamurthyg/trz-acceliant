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
using System.Web.UI.WebControls;
using System.Web.Routing;
using Acceliant.GlobalizationHandler;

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

        # region ValidateUserLogin

        /*--------------------------------------------------------------------------------------------------------------------------
                      Function Name : ValidateUserLogin       
                      Description   : To Validate the User details
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     :  pstrTrialName,pstrLoginId,pstrPassword,pstrExist, pstrLanguage     
                      Returns       : String
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

        [WebMethod]       
        public ValidateUser ValidateUserLogin(string pstrTrialName, string pstrLoginId, string pstrPassword, string pstrExist,string pstrLanguage)
        {
            ValidateUser objValidUser = new ValidateUser();
            try
            {
                string lstrFlag = string.Empty;
                int lintLoginAttempts = 0;
                int lintPwdWarningDays = 0; ;
                int lintSession = 0;
                string lstrRedirectUrl = string.Empty;
                bool lblnValUsrPwd = false;
                string lstrSessionID = string.Empty;

                Acceliant.CoreLibrary.Login objCommonLogin = new Acceliant.CoreLibrary.Login();
                 lblnValUsrPwd = objCommonLogin.ValidateUserNameAndPassword(pstrTrialName, pstrLoginId, pstrPassword, Convert.ToString(pstrExist), ref lstrFlag, ref lintLoginAttempts, ref lintPwdWarningDays, ref lintSession, ref lstrRedirectUrl);

                if (lblnValUsrPwd)
                {

                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable;
                    string strResourceDesc = "";
                    strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_LOGINSUCCESS", ref strResourceDesc);

                    objValidUser.Status = "Success";
                    objValidUser.Message = strLable;

                    //objValidUser.Message = "Logged in Successfully";
                    objValidUser.strflag=  lstrFlag;
                    objValidUser.intLoginAttempts=lintLoginAttempts;
                    objValidUser.intPwdWarningDays= lintPwdWarningDays;
                    objValidUser.intSession = lintSession;
                    objValidUser.strRedirectUrl =lstrRedirectUrl;
                    CreateSession(pstrTrialName, pstrLoginId, ref lstrSessionID);
                    objValidUser.SessionId = lstrSessionID;
                }
                else
                {

                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable;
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
                         objValidUser.Message = "Session Already Exist";
                     }                    
                     else if (lstrFlag == "7")
                     {
                         strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_PWDEXPIREDCHANGENOW", ref strResourceDesc);
                         objValidUser.Status = "Failed";
                         objValidUser.Message = strLable;
                     }
                     else if (lstrFlag == "8")
                     {
                         strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_PWDEXPIREDCHANGENOW", ref strResourceDesc);
                         objValidUser.Status = "Failed";
                         objValidUser.Message = strLable;
                     }
                     else if (lstrFlag == "9")
                     {
                         strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_PWDEXPIRYDAYSCHANGEPWD", ref strResourceDesc);
                         objValidUser.Status = "Success";
                         objValidUser.Message = strLable +"$$"+ lintPwdWarningDays;
                        // objValidUser.Message = "Warning to change password";
                     }
                     else if (lstrFlag == "10")
                     {
                         strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_AUDIT_USERLOGINSUSPENDEDAFTERINVALIDATTEMPTS", ref strResourceDesc);
                         strLable = strLable.Replace("%%1%%", pstrLoginId);
                         objValidUser.Status = "Failed";
                         objValidUser.Message = strLable;
                     }
                    objValidUser.strflag = lstrFlag;
                    objValidUser.intLoginAttempts = lintLoginAttempts;
                    objValidUser.intPwdWarningDays = lintPwdWarningDays;
                    objValidUser.intSession = lintSession;
                    objValidUser.strRedirectUrl = lstrRedirectUrl;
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
        public UserInfo UserInformation(string pstrTrialName, string pstrLoginId)
        {
            UserInfo objUserInfo = new UserInfo();
            DataTable ldtblUserInfo = null;
            try
            {
                Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
                ldtblUserInfo = objCommonUser.GetUserInfo(pstrTrialName, pstrLoginId);
                if (ldtblUserInfo != null)
                {
                    for (var i = 0; i <= ldtblUserInfo.Rows.Count; i++)
                    {
                        objUserInfo.FirstName = Convert.ToString(ldtblUserInfo.Rows[i]["FIRSTNAME"]);
                        objUserInfo.LastName = Convert.ToString(ldtblUserInfo.Rows[i]["LASTNAME"]);
                        objUserInfo.RoleId = Convert.ToString(ldtblUserInfo.Rows[i]["ROLEID"]);
                        objUserInfo.RoleName = Convert.ToString(ldtblUserInfo.Rows[i]["ROLENAME"]);
                    }
                }
            }
            catch (Exception exUserInformation)
            {
                WriteLogMessage(exUserInformation.Message);
                CreateLog(pstrTrialName, "UserInformation", exUserInformation.StackTrace);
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
                string strQuery = "SELECT KEYVALUE FROM CTTRIALTERMS WHERE UPPER(KEYNAME) = 'TRIALPAPER' AND TRIALID =" + intTrialID;
                objTrialType.strOutput = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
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
            DataTable ldtblQueryStatus =  new DataTable();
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
        public List<Site> GetSiteList(string pstrTrialName, string pstrLoginID, int  pintStartNum, int pintEndNum)
        {
            DataTable ldtblSites = null;
            Site objSiteList = new Site();
            List<Site> llstAllSiteList = new List<Site>();
            Int32 lintTotalCount = 0;
           
            try
            {
                Acceliant.CoreLibrary.Site objCommonSite = new Acceliant.CoreLibrary.Site();
                ldtblSites = objCommonSite.GetSiteList(pstrTrialName, pstrLoginID, "", "SITEIDENTIFIER ASC", pintStartNum, pintEndNum, ref lintTotalCount);

                if (ldtblSites.Rows.Count > 0)
                {
                    for (var i=0;i<=ldtblSites.Rows.Count;i++)
                    {
                        llstAllSiteList.Add(new Site { SiteId = Convert.ToString(ldtblSites.Rows[i]["SITEID"]), SiteIdentifier = Convert.ToString(ldtblSites.Rows[i]["SITEIDENTIFIER"]), Version = Convert.ToString(ldtblSites.Rows[i]["SITECRFVERSION"]), Status = Convert.ToString(ldtblSites.Rows[i]["STATUS"]), InvestigatorName = Convert.ToString(ldtblSites.Rows[i]["INVNAME"]), RANK = Convert.ToString(ldtblSites.Rows[i]["RANK"]) });                       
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
        public List<UserData> GetUserList(string pstrTrialName, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum)
        {
            DataTable ldtblUsers = null;
            UserData objUserList = new UserData();
            List<UserData> llstAllUserList = new List<UserData>();
            Int32 lintTotalCount = 0;

            try
            {
                Acceliant.CoreLibrary.User objCommonSite = new Acceliant.CoreLibrary.User();
                ldtblUsers = objCommonSite.GetAllUserInfo(pstrTrialName, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount);

                if (ldtblUsers.Rows.Count > 0)
                {
                    for (var i = 0; i <= ldtblUsers.Rows.Count; i++)
                    {
                        llstAllUserList.Add(new UserData { NewUserLoginId = Convert.ToString(ldtblUsers.Rows[i]["LOGINID"]), FirstName = Convert.ToString(ldtblUsers.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblUsers.Rows[i]["LASTNAME"]), Status = Convert.ToString(ldtblUsers.Rows[i]["ISACTIVE"]), RoleName = Convert.ToString(ldtblUsers.Rows[i]["ROLENAME"]) });
                    }
                }
            }
            catch (Exception exGetUserList)
            {
                WriteLogMessage(exGetUserList.Message);
                CreateLog(pstrTrialName, "GetUserList", exGetUserList.StackTrace);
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
        public SecretQuestion ValidateUserName(string pstrTrialName, string pstrUserName, string pstrLanguage)
        {
            bool lblnUserName = false;
            string lstrModule = string.Empty;
            string lstrUserType = string.Empty;
            string lstrUserStatus = string.Empty;
            Acceliant.CoreLibrary.Login objCommonLogin = null;
            SecretQuestion objSecretQuestionAnswer = new SecretQuestion();

            try
            {
                objCommonLogin = new Acceliant.CoreLibrary.Login();
                if (pstrUserName != string.Empty)
                    lblnUserName = objCommonLogin.ValidateUserName(pstrTrialName, pstrUserName.Trim(), ref lstrModule, ref lstrUserType, ref lstrUserStatus);


                if (lblnUserName)
                {
                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable;
                    string strResourceDesc = "";

                    if (lstrUserStatus != "1")
                    {
                        strLable = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_USERSUSPENDEDDELETEDCONTACTADMIN", ref strResourceDesc);
                        objSecretQuestionAnswer.Message = strLable;
                        objSecretQuestionAnswer.Status = "Fail";
                    }
                    else
                    {
                        objSecretQuestionAnswer.Message = "Valid User";
                        objSecretQuestionAnswer.Status = "Success";
                        GetSecretQuestions(pstrTrialName, pstrUserName, ref objSecretQuestionAnswer);
                    }
                }
                else
                {
                    GlobalizationManager objGlobalization = new GlobalizationManager();
                    string strLable;
                    string strResourceDesc = "";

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
                CreateLog(pstrTrialName, "ValidateUserName", exValidateUserName.StackTrace);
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
        public void GetSecretQuestions(string pstrTrialName, string pstrUserName, ref SecretQuestion objSecretQuestionAnswer)
        {
            string lstrSqlQuery = string.Empty;
            Acceliant.CoreLibrary.Login objCommonLogin = null;      
            try
            {
                objCommonLogin = new Acceliant.CoreLibrary.Login();
                mstrSecretQuestionAnswer = objCommonLogin.GetUserSeqQtns(pstrTrialName, pstrUserName);
                GetSecretQuestionFromConfigFile(pstrTrialName, mstrSecretQuestionAnswer, ref objSecretQuestionAnswer);
            }
            catch (Exception exSecretQuestion)
            {
                WriteLogMessage(exSecretQuestion.Message);
                CreateLog(pstrTrialName, "GetSecretQuestions", exSecretQuestion.StackTrace);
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
        public ValidateStatusMessage ValidateSecretQuestionAnswer(string pstrTrialName, string pstrUserName, string pstrSecretAnswer1, string pstrSecretAnswer2)
        {
            string[] strarrIndex = new string[2];
            string[] strarrSecQtn = new string[2];
            User objUser = new User();

            ValidateStatusMessage objValidateSecretAnswer = new ValidateStatusMessage();
            int strUserCount = 0;
            try
            {
                strUserCount = objUser.ValidateSecretQuestionAndAnswer(pstrTrialName, pstrUserName, pstrSecretAnswer1, pstrSecretAnswer2);
                if (strUserCount > 0)
                {
                    objValidateSecretAnswer.Status = "Success";
                    objValidateSecretAnswer.Message = "Secret Answer Match";
                }
                else
                {
                    objValidateSecretAnswer.Status = "Fail";
                    objValidateSecretAnswer.Message = "Secret Answer Not Match";
                }
            }
            catch (Exception exValidate)
            {
                WriteLogMessage(exValidate.Message);
                CreateLog(pstrTrialName, "ValidateSecretQuestionAnswer", exValidate.StackTrace);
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
                    objValidateStatusMessage.Message = "LMS Error";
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
        public ValidateStatusMessage UpdateUserPassword(string pstrTrialName, string pstrUserName, string pstrNewPassword)
        {

            string lstrSeqQtnId = string.Empty;
            string lstrSqlQuery = string.Empty;
            string lstrEncryptedPassword = string.Empty;
            int lintQueryStatus = 0;
            string lstrLogMessage = string.Empty;
            string lstrResourceDesc = string.Empty;
            EventNotifier objEventNotifier = null;
            string strUTCDateTime = null;
            Acceliant.CoreLibrary.Login objLogin = null;
            ValidateStatusMessage objValidateSecretAnswer = new ValidateStatusMessage();

            DBHelper objDBHelper = null;
            try
            {
                strUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(pstrTrialName);
                   objEventNotifier = new EventNotifier();
                objLogin = new Acceliant.CoreLibrary.Login();
                lstrEncryptedPassword = objLogin.GetEncryptedPassword(pstrTrialName, pstrNewPassword);
                string strPWDCDateTime = Acceliant.CoreLibrary.TimeZoneUtility.GetUTC();
                lstrSqlQuery = "SELECT COUNT(*) CNT FROM CTUSER WHERE LOGINID ='" + pstrUserName + "'";
                string strCount = objDBHelper.ExecuteScalar(lstrSqlQuery).ToString();
                string strTableName = "";
                if (strCount == "0")
                    strTableName = "EPRO_CTUSER";
                else
                    strTableName = "CTUSER";
                string strConfiguration = Configuration.DefaultConnection;

                lstrSqlQuery = "UPDATE " + strTableName + " SET PASSWORD = '" + lstrEncryptedPassword + "', PASSWORDCHANGEDATE = ";
                if (Configuration.DefaultConnection.ToUpper() == mstrOracle)
                    lstrSqlQuery = lstrSqlQuery + " to_date('" + strPWDCDateTime + "','mm-dd-yyyy HH24:MI:SS'), ";
                else if (Configuration.DefaultConnection.ToUpper() == mstrSqlServer)
                    lstrSqlQuery = lstrSqlQuery + " convert(datetime,'" + strPWDCDateTime + "'), ";
                lstrSqlQuery = lstrSqlQuery + " ISACTIVE = 1, LOCKED = 0, LASTUPDATEDLOGINID = '" + pstrUserName + "' WHERE LOGINID = '" + pstrUserName + "'";
                lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrSqlQuery);
                if (lintQueryStatus > 0)
                {
                    objEventNotifier.LogNonCRFMessage(pstrTrialName, "Administration", "S", pstrUserName, strUTCDateTime, "RESET", "", "User Password has been changed", QueueName.AuditLogQueue);
                    objValidateSecretAnswer.Status = "Success";
                    objValidateSecretAnswer.Message = "User Password has been changed";
                }
                else
                {
                    objValidateSecretAnswer.Status = "Failed";
                    objValidateSecretAnswer.Message = "Failed to Change Password";
                } 
            }
            catch (Exception exResetPassword)
            {
                string lstrPasswordErrorMsg = "Failed to Change Password and the error message is %%1%%";
                lstrLogMessage = lstrPasswordErrorMsg.Replace("%%1%%", exResetPassword.ToString());
                objEventNotifier.LogNonCRFMessage(pstrTrialName, "Administration", "F", pstrUserName, strUTCDateTime, "MODIFY", "", lstrLogMessage, QueueName.AuditLogQueue);              
                WriteLogMessage(exResetPassword.Message);
                CreateLog(pstrTrialName, "ResetPassword", exResetPassword.StackTrace);
            }
            finally
            {
                if (objEventNotifier != null)
                {
                    objEventNotifier = null;
                }
                if (objLogin != null)
                {
                    objLogin = null;
                }
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (strUTCDateTime != null)
                {
                    strUTCDateTime = null;
                }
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
        public  List<OptionalSites> GetOptionalSectionList(string pstrTrialName)
        {
            DataTable ldtblOptionalSections = null;
            StringBuilder lstrQuery = new StringBuilder();
            string lstrAdditionalWhere = string.Empty;
            List<OptionalSites> llstAllOptionalSiteList = new List<OptionalSites>();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                lstrQuery.Length = 0;
                lstrQuery.Append("SELECT SECTIONID,SECTIONNAME,SECTIONLABEL,RANK FROM (SELECT SECTIONID,SECTIONNAME,SECTIONLABEL,ROW_NUMBER() OVER(ORDER BY SECTIONID ASC) AS RANK FROM ALLSECTIONLIST WHERE OPTIONAL='1'");
                lstrQuery.Append(" )OPTIONAL");
              
                ldtblOptionalSections = new DataTable();
                ldtblOptionalSections = objDBHelper.FillDataTable(lstrQuery.ToString());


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
        public ValidateStatusMessage CreateNewSite(string pstrTrialName, string pstrLoginId, string pstrSiteType, string pstrInvestigatorName,
              string pstrSiteName, string pstrSiteIdentifier, string pstrTrialExp, string pstrAddress1, string pstrAddress2, string pstrCity,
              string pstrState, string pstrCountry, string pstrZipcode, string pstrWork, string pstrFax, string pstrOther,
              string pstrFirstName, string pstrLastName, string pstrTitle, string pstrEmail, string pstrWork2, string pstrFax2, string pstrMobile, string pstrOther2, string pstrOptionalSections)
        {
            bool lblnResult = true;
            Acceliant.CoreLibrary.Site objNewSite = new Acceliant.CoreLibrary.Site();
            string lstrCreateNewSite = string.Empty;
            Common objCommon = new Common();
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Hashtable hshCreateNewSite = new Hashtable();

            try
            {
                lblnResult = objNewSite.CreateNewSite(pstrTrialName, pstrLoginId, pstrSiteType, pstrInvestigatorName,
                                                      pstrSiteName, pstrSiteIdentifier, pstrTrialExp, pstrAddress1, pstrAddress2, pstrCity,
                                                      pstrState, pstrCountry, pstrZipcode, pstrWork, pstrFax, pstrOther,
                                                      pstrFirstName, pstrLastName, pstrTitle, pstrEmail, pstrWork2, pstrFax2, pstrMobile, pstrOther2, pstrOptionalSections, ref lstrCreateNewSite);
                if (lblnResult == true)
                {
                    hshCreateNewSite = objCommon.GetLMSLanguageFromConfig(pstrTrialName);
                    if (Convert.ToString(hshCreateNewSite["LMSActive"]) == "YES")
                    {
                        objNewSite.UpdateSiteLMS(pstrTrialName, Convert.ToString(hshCreateNewSite["LMSActive"]), Convert.ToString(hshCreateNewSite["LMSWEBSERVICEURL"]), pstrSiteIdentifier, pstrSiteName);
                    }
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = "Site Created Succesfully";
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
                CreateLog(pstrTrialName, "CreateSite", Excreatesite.StackTrace);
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
        public ValidateStatusMessage UpdateSite(string pstrTrialName, string pstrSiteId, string pstrStatus, string pstrInvestigatorName,
              string pstrSiteName, string pstrSiteIdentifier, string pstrTrialExp, string pstrAddress1, string pstrAddress2, string pstrCity,
              string pstrState, string pstrCountry, string pstrZipcode, string pstrWork, string pstrFax, string pstrOther,
              string pstrFirstName, string pstrLastName, string pstrTitle, string pstrEmail, string pstrWork2, string pstrFax2, string pstrMobile, string pstrOther2, string pstrOptionalSections)
         {             
             bool lblnResult = true;
             Acceliant.CoreLibrary.Site objUpdateSite = new Acceliant.CoreLibrary.Site();
             string lstrUpdateSite = string.Empty;
             Common objCommon = new Common();
             ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
             Hashtable hshUpdateSite = new Hashtable();
             try
             {                
                 
                lblnResult=objUpdateSite.UpdateSite(pstrTrialName,  pstrSiteId,  pstrStatus,  pstrInvestigatorName,
                                                    pstrSiteName,  pstrSiteIdentifier,  pstrTrialExp,  pstrAddress1,  pstrAddress2,  pstrCity,
                                                    pstrState,  pstrCountry,  pstrZipcode,  pstrWork,  pstrFax,  pstrOther,
                                                    pstrFirstName, pstrLastName, pstrTitle, pstrEmail, pstrWork2, pstrFax2, pstrMobile, pstrOther2, pstrOptionalSections, ref lstrUpdateSite);
                if (lblnResult == true)
                {
                    hshUpdateSite = objCommon.GetLMSLanguageFromConfig(pstrTrialName);
                    if (Convert.ToString(hshUpdateSite["LMSActive"]) == "YES")
                    {
                        objUpdateSite.UpdateSiteLMS(pstrTrialName, Convert.ToString(hshUpdateSite["LMSActive"]), Convert.ToString(hshUpdateSite["strLMSWEBSERVICEURL"]), pstrSiteIdentifier, pstrSiteName);
                    }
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
        public ValidateStatusMessage DeleteSite(string pstrTrialName, string pstrLanguage, string pstrSiteId)
        {
            bool lblnResult = true;
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            Acceliant.CoreLibrary.Site objCommonSite = new Acceliant.CoreLibrary.Site();
            string lstrDeleteSite = string.Empty;
            try
            {
                lblnResult = objCommonSite.DeleteSite(pstrTrialName, pstrLanguage, pstrSiteId, ref lstrDeleteSite);
                if (lblnResult == true)
                {
                    objValidateStatusMessage.Status = "Success";
                    objValidateStatusMessage.Message = "Successfully Deleted";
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
                CreateLog(pstrTrialName, "DeleteSite", ExDeleteSite.StackTrace);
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
        Arguments     : pstrTrialName, pstrLanguage, pstrSiteID
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage DeleteMessage(string pstrTrialName, string pstrLoginID, string pstrMessageIDs, string pstrFolderID)
        {
            ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
            string lstrQuery = string.Empty;
            int intExeucteResult = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName); 
                if (pstrMessageIDs.Length > 0)
                {
                    if (pstrFolderID == "3")
                        lstrQuery = "DELETE FROM FOLDERDETAILS WHERE FOLDERID='" + pstrFolderID + "' AND MESSAGEID IN ( " + pstrMessageIDs + ") AND LOGINID = '" + pstrLoginID + "'";
                    else
                        lstrQuery = "UPDATE FOLDERDETAILS SET FOLDERID = '3' WHERE FOLDERID='" + pstrFolderID + "' AND FROMFOLDERID in (" + pstrFolderID + ") AND MESSAGEID IN ( " + pstrMessageIDs + ") AND LOGINID = '" + pstrLoginID + "'";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                    if (intExeucteResult > 0)
                    {
                        objValidateStatusMessage.Status = "Success";
                        objValidateStatusMessage.Message = "Deleted Successfully";
                    }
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
        public ValidateStatusMessage UpdateUserInfo(string pstrTrialName, string pstrLanguage, string pstrUserLoginId, string pstrFirstName, string pstrLastName, string pstrTitle, string pstrImage, string pstrEMail, string pstrWorkPhone, string pstrOtherPhone
           , string pstrFax, string pstrNewuserLoginId, string pstrPassword, string pstrConfirmPassword, string pstrRole, string pstrAssignSiteType, string pstrSelectedSites, string pstrSelectedSiteIds, string pstrExcludeSites, string pstrTimeZone, string pstrLMS, string pstrUserType,
            string pstrSelectSubject, string pstrselectSubjectIds, string pstrUserstatus)
        {
            bool lblnResult = true;
            Acceliant.CoreLibrary.User objUpdateUserInfo = new Acceliant.CoreLibrary.User();
            string lstrUpdateUserInfo = string.Empty;
            Common objCommon = new Common();
            ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
            try
            {
               
                lblnResult = objUpdateUserInfo.UpdateUserInfo(pstrTrialName, pstrLanguage, pstrUserLoginId, pstrFirstName,
                                                      pstrLastName, pstrTitle, pstrImage, pstrEMail, pstrWorkPhone, pstrOtherPhone,
                                                      pstrFax, pstrNewuserLoginId, pstrPassword, pstrConfirmPassword, pstrRole, pstrAssignSiteType, pstrSelectedSites,
                                                      pstrSelectedSiteIds, pstrExcludeSites, pstrTimeZone, pstrLMS, pstrUserType, pstrSelectSubject, pstrselectSubjectIds, pstrUserstatus, ref lstrUpdateUserInfo);

                CreateLog(pstrTrialName, "UpdateUserInfo", pstrLanguage + " "+pstrLanguage + " "+ pstrUserLoginId + " "+pstrFirstName + " "+pstrLastName + " "+pstrTitle + " "+pstrEMail + " "+pstrWorkPhone + " "+pstrOtherPhone + " "+pstrFax + " "+pstrNewuserLoginId + " "+pstrRole + " "+pstrAssignSiteType + " "+pstrSelectedSites + " "+pstrSelectedSiteIds + " "+pstrExcludeSites + " "+pstrTimeZone);

                if (lblnResult == true)
                {
                    objUpValidateStatusMessage.Status = "Success";
                    objUpValidateStatusMessage.Message = "User Updated Succesfully";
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
         public UserDetails GetUserInfo(string pstrTrialName, string pstrLoginID)
         {
             DataTable ldtblUserInfo = null;
             UserDetails objUserList = new UserDetails();
             DBHelper objDBHelper = null; 
             try
             {
                 Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
                 ldtblUserInfo = objCommonUser.GetUserInfoforMobileDevice(pstrTrialName, pstrLoginID);

                 if (ldtblUserInfo.Rows.Count > 0)
                 {
                     objUserList.UserFirstName = Convert.ToString(ldtblUserInfo.Rows[0]["FIRSTNAME"]);
                     objUserList.UserLastName = Convert.ToString(ldtblUserInfo.Rows[0]["LASTNAME"]);
                     objUserList.Title = Convert.ToString(ldtblUserInfo.Rows[0]["TITLE"]);
                     objUserList.Email = Convert.ToString(ldtblUserInfo.Rows[0]["EMAILID"]);
                     objUserList.UserMobile = Convert.ToString(ldtblUserInfo.Rows[0]["HOMEPHONENO"]);
                     objUserList.UserFax = Convert.ToString(ldtblUserInfo.Rows[0]["FAXNO"]);
                     objUserList.UserWorkPhone = Convert.ToString(ldtblUserInfo.Rows[0]["WORKPHONENO"]);
                     objUserList.Password = Convert.ToString(ldtblUserInfo.Rows[0]["PASSWORD"]);
                     objUserList.UserStatus = Convert.ToString(ldtblUserInfo.Rows[0]["ISACTIVE"]);
                     objUserList.AssignRoleID = Convert.ToString(ldtblUserInfo.Rows[0]["ROLEID"]);
                     objUserList.AssignSiteType = Convert.ToString(ldtblUserInfo.Rows[0]["ASSIGNEDSITETYPE"]);
                     objUserList.AssignSiteName = Convert.ToString(ldtblUserInfo.Rows[0]["ASSIGNEDSITEIDENTIFIERS"]);
                     objUserList.AssignSiteId = Convert.ToString(ldtblUserInfo.Rows[0]["ASSIGNEDSITEIDS"]);
                     objUserList.ExcludeSiteName = Convert.ToString(ldtblUserInfo.Rows[0]["EXCLUDEDSITEIDENTIFIERS"]);
                     objUserList.ExcludeSiteId = Convert.ToString(ldtblUserInfo.Rows[0]["EXCLUDEDSITEIDS"]);
                     objUserList.TimeZone = Convert.ToString(ldtblUserInfo.Rows[0]["TIMEZONE"]);
                     objUserList.LMSStatus = Convert.ToString(ldtblUserInfo.Rows[0]["LMSPASSSTATUS"]);
                     objUserList.UserType = Convert.ToString(ldtblUserInfo.Rows[0]["USERTYPE"]);
                     objUserList.SelectedSubject = Convert.ToString(ldtblUserInfo.Rows[0]["SELECTEDSUBJECTS"]);
                     objUserList.SelectedSubjectId = Convert.ToString(ldtblUserInfo.Rows[0]["SELECTEDSUBJECTIDS"]);
                 }
             }
             catch (Exception exGetUserInfoList)
             {
                 WriteLogMessage(exGetUserInfoList.Message);
                 CreateLog(pstrTrialName, "GetUserInfo", exGetUserInfoList.StackTrace);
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

         public void CreateSession(string pstrTrialName, string pstrLoginID, ref string pstrSessionID)
         {
             bool blnSession = false;
             string strSessionID = string.Empty;
             Acceliant.CoreLibrary.Login objCommonLogin = null;
           
             try
             {
                 objCommonLogin = new Acceliant.CoreLibrary.Login();
                 blnSession = objCommonLogin.CreateSession(pstrTrialName, pstrLoginID, "I", ref pstrSessionID);
             
             }
             catch (Exception exError)
             {
                 WriteLogMessage(exError.Message);
                 CreateLog(pstrTrialName, "CreateSession", exError.StackTrace);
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
         public clsStatus LogoutSession(string pstrTrialName, string pstrLoginId, string pstrSessionID)
         {
             bool blnSession = false;
             clsStatus objSessionLogout = new clsStatus();
             EventNotifier objEventNotifier = null;
             Acceliant.CoreLibrary.Login objCommonLogin = null;
             string strUTCDateTime = TimeZoneUtility.GetUTC();
             try
             {
                 objEventNotifier = new EventNotifier();
                 objCommonLogin = new Acceliant.CoreLibrary.Login();
                 blnSession = objCommonLogin.DeleteSession(pstrTrialName, pstrLoginId, pstrSessionID);
                 objEventNotifier.LogNonCRFMessage(pstrTrialName, "Login", "S", pstrLoginId, strUTCDateTime, "Logout", "", "USERLOGGEDOUT", QueueName.AuditLogQueue);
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
                 if (objEventNotifier != null)
                 {
                     objEventNotifier = null;
                 }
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
        public strSingleOutput SessionExpiryTime(string pstrTrialName)
        {
            strSingleOutput objSessionExpiryTime = new strSingleOutput();
            int intTrialID = -1;
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName, SchemaName.ADMIN);
                strQuery = "SELECT TRIALID FROM CTTRIALS WHERE UPPER(TRIALNAME) = UPPER('" + pstrTrialName + "')";
                intTrialID = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                strQuery = "SELECT KEYVALUE FROM CTSESSIONMANAGER WHERE UPPER(KEYNAME) = 'INACTIVELOGOUTTIMEINMIN' AND TRIALID =" + intTrialID;
                objSessionExpiryTime.strOutput = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
            }
            catch (Exception exTrialID)
            {
                WriteLogMessage(exTrialID.Message);
                CreateLog(pstrTrialName, "SessionExpiryTime", exTrialID.StackTrace);
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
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
        public clsStatus UpdatePassword(string pstrTrialName, string pstrUserName, string pstrOldPassword, string pstrNewPassword, string strSecQuestion1,string strSecQuestion2,string strSecAnswer1,string strSecAnswer2)
        {
            clsStatus objChangePassword = new clsStatus();
            try
            {
                string pstrExist = string.Empty;
                ValidateUser objUserlogin = new ValidateUser();
                objUserlogin = ValidateUserLogin(pstrTrialName, pstrUserName, pstrOldPassword, "0","");
                string lstrStatus = objUserlogin.Status;
                Acceliant.CoreLibrary.User objUpdateUserInfo = new Acceliant.CoreLibrary.User();
                CreateLog(pstrTrialName, "UpdatePassword", pstrUserName+" "+strSecQuestion1 + " " + strSecQuestion2 + " " + strSecAnswer1 + " " + strSecAnswer2);
                int recUpdated = objUpdateUserInfo.UpdatePWdSecQuestion(pstrTrialName, pstrUserName, pstrNewPassword, strSecQuestion1, strSecQuestion2, strSecAnswer1, strSecAnswer2);
                if(recUpdated>0) 
                {
                objChangePassword.Status = "Success";
                }
            }
            catch(Exception exobjErr)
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
                objCommon.FillTimeZoneInfo(pstrTrialName,strLanguage,ref lstrTimeZone);
               int ddlcount= lstrTimeZone.Items.Count;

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
         public void CreateLog(string pstrTrialName,string pstrMethodName,string pstrException)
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
         public List<Role> GetAllRoles(string pstrTrialName)
         {
             DataTable dtblRole = null;
             Role objRole = new Role();
             List<Role> lstRole = new List<Role>();
             Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
             try
             {
                 DBHelper objDBHelper = new DBHelper(pstrTrialName);
                 dtblRole = objCommonRole.GetAllRoles(pstrTrialName);

                

                 if (dtblRole.Rows.Count > 0)
                 {
                     for (var i = 0; i <= dtblRole.Rows.Count; i++)
                     {
                         if (Convert.ToString(dtblRole.Rows[i]["RoleID"]) != "12")
                         {
                             lstRole.Add(new Role { RoleID = Convert.ToString(dtblRole.Rows[i]["RoleID"]), RoleName = Convert.ToString(dtblRole.Rows[i]["RoleName"]) });
                         }
                     }
                 }

             }
             catch (Exception ExGetAllRoles)
             {
                 WriteLogMessage(ExGetAllRoles.Message);
                 CreateLog(pstrTrialName, "GetAllRoles", ExGetAllRoles.StackTrace);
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
        public List<AccessRights> GetPrivilege(string pstrTrialName, int pintRoleID, string pstrPrivilegeIds)
        {
            DataTable dtblRole = null;
            AccessRights objAccess = new AccessRights();
            List<AccessRights> lstAccess = new List<AccessRights>();
            Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
            try
            {
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dtblRole = objCommonRole.GetPrivilege(pstrTrialName, pintRoleID, pstrPrivilegeIds);

                if (dtblRole.Rows.Count > 0)
                {
                    for (var i = 0; i <= dtblRole.Rows.Count; i++)
                    {
                        lstAccess.Add(new AccessRights { PRIVILEGEID = Convert.ToString(dtblRole.Rows[i]["PRIVILEGEID"]), PERMISSION = Convert.ToString(dtblRole.Rows[i]["PERMISSION"]) });
                    }
                }
            }
            catch (Exception ExGetAccessRights)
            {
                WriteLogMessage(ExGetAccessRights.Message);
                CreateLog(pstrTrialName, "GetAccessRights", ExGetAccessRights.StackTrace);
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
                    for (var i = 0; i <= dtblRole.Rows.Count; i++)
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
                    for (var i = 0; i <= dtblGroup.Rows.Count; i++)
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
        Arguments     : pstrTrialName, pstrLanguage, pstrUserLoginId, pstrFirstName, pstrLastName, pstrTitle, pstrImage, pstrEMail, 
         *              pstrWorkPhone, pstrOtherPhone, pstrFax, pstrNewuserLoginId, pstrPassword, pstrRole, pstrAssignSiteType, 
         *              pstrSelectedSites, pstrSelectedSiteIds, pstrExcludeSites, pstrTimeZone, pstrLMS, pstrUserType, pstrSelectSubject, 
         *              pstrselectSubjectIds, pstrUserstatus
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */

        [WebMethod]
        public ValidateStatusMessage SaveUserInfo(string pstrTrialName, string pstrLanguage, string pstrUserLoginId, string pstrFirstName, string pstrLastName, string pstrTitle, string pstrImage, string pstrEMail, string pstrWorkPhone, string pstrOtherPhone
           , string pstrFax, string pstrNewuserLoginId, string pstrPassword, string pstrRole, string pstrAssignSiteType, string pstrSelectedSites, string pstrSelectedSiteIds, string pstrExcludeSites, string pstrTimeZone, string pstrLMS, string pstrUserType,  
            string pstrSelectSubject, string pstrselectSubjectIds, string pstrUserstatus)
        {
             bool lblnResult = true;
             ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
             Acceliant.CoreLibrary.User objCommonUser = new Acceliant.CoreLibrary.User();
             string lstrCreateNewUser = string.Empty;
             try
             {
                 lblnResult = objCommonUser.SaveUserInfo(pstrTrialName, pstrLanguage, pstrUserLoginId, pstrFirstName,
                                                      pstrLastName, pstrTitle, pstrImage, pstrEMail, pstrWorkPhone, pstrOtherPhone,
                                                      pstrFax, pstrNewuserLoginId, pstrPassword, pstrRole, pstrAssignSiteType, pstrSelectedSites,
                                                      pstrSelectedSiteIds, pstrExcludeSites, pstrTimeZone, pstrLMS, pstrUserType, pstrSelectSubject, pstrselectSubjectIds, pstrUserstatus, ref lstrCreateNewUser);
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
            string strLanaguge;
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
                    objListSecretQuestion.Add(new ListSecretQuestion { SecretQuestion1 = Convert.ToString(lstrLstfirstSecretQuestion[i]), SecretQuestion2 = Convert.ToString(lstrLstrSecondSecretQuestion[i]), SecQuesNumber = Convert.ToString(i+1) });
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

 public static DataTable convertStringToDataTable(string strColNames,string strData)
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
     CTAdmin objCTAdmin = new CTAdmin();
     pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
     pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DeployedForms\\";
     DBHelper objDBHelper = null;
     bool pblnHeader = false;
     bool pblnShowSecondPass = false;
     bool pblnWithData = true;
     string pstrSiteType = "E";
     string pstrDelView = "N";
     string strPrivilegeIDs = "2001,2102,2104,2105,2108,2112,2113,2200,2123";
     string pstrOutputHTML = "";
     string pstrFieldID = "";
     string pstrFieldName = "";
     TransformSRE objSREOutput = new TransformSRE();
     try
     {
         Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
         DataTable pdtblPrivileges = objCommonRole.GetPrivilege(pstrTrialName, Convert.ToInt32(strRoleID), strPrivilegeIDs);
         objDBHelper = new DBHelper(pstrTrialName);
         SectionManagement objSecMgmt = new SectionManagement();
         FieldManagement objFieldMgmt = new FieldManagement();
         string pstrSectionStatus = "";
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
             }
         }
         pstrFieldID = pstrFieldID.Substring(1, pstrFieldID.Length-1);
         pstrFieldName = pstrFieldName.Substring(1, pstrFieldName.Length-1);
         Acceliant.CoreLibrary.CRFHandler objCRFHandler = new Acceliant.CoreLibrary.CRFHandler("EPRO", pstrFieldID);

         objCRFHandler.BindSREXSLContainer(pstrTrialName, ref pstrOutputHTML, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                        pstrDataFilesPath, pblnHeader, pblnShowSecondPass, pblnWithData, pstrSiteType, pstrDelView, pdtblPrivileges, pstrSectionStatus);
         string strSREHtml = pstrOutputHTML.ToString();
         strSREHtml.Substring(1, 10);
         objSREOutput.HTMLOutput = strSREHtml;
         objSREOutput.FieldID=pstrFieldID;
         objSREOutput.FieldName = pstrFieldName;
         objSREOutput.SecStatus = pstrSectionStatus;
     }
     catch (Exception TransformSREXML)
     {
         WriteLogMessage(TransformSREXML.Message);
         CreateLog(pstrTrialName, "error", "");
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
 public TransformSRE TransformMREXML(string pstrTrialName, string pstrLanguage,string pstrLoginID, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string strRoleID)
 {
     string pstrSectionName = "";
     string pstrDataFilesPath = "";
     CTAdmin objCTAdmin = new CTAdmin();
     pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
     pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DeployedForms\\";
     DBHelper objDBHelper = null;
     bool pblnShowSecondPass = false;
     bool pblnWithData = true;
     string pstrSiteType = "E";
     string pstrDelView = "N";
     string strPrivilegeIDs = "2001,2102,2104,2105,2108,2112,2113,2200,2123";
     string pstrOutputHTML = "";
     string pstrFieldID = "";
     string pstrFieldName = "";
     string pstrMRTableName = "";
     string pstrMRTableId = "";
     string pstrMRType = "";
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
         string pstrSectionStatus = "";
         int pintCurrentSec = 0;

         objSecMgmt.GetSectionStatus(pstrTrialName, pstrCRFObjectID, pstrVisitID, pstrSectionID, ref pstrSectionStatus, ref pintCurrentSec);
         objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRTableName, ref pstrMRTableId);
         objSecMgmt.GetMRTypeAndFixedRows(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRType, ref pstrNoOfRows);
         pstrSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
         DataTable ldtblCRFFields = new DataTable();
         //objFieldMgmt.GetFieldInfo(pstrTrialName, pstrSectionID, pstrVersionID, ref ldtblCRFFields, objDBHelper);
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
         Acceliant.CoreLibrary.CRFHandler objCRFHandler = new Acceliant.CoreLibrary.CRFHandler("EPRO", pstrFieldID,pstrLoginID);

         objCRFHandler.BindMREXSLContainer(pstrTrialName, pstrLanguage, ref pstrOutputHTML, pstrSectionName, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrVersionID,
                                        pstrDataFilesPath, pstrMRTableName, ShowMRE.OnlyMRE, Convert.ToInt16(pstrNoOfRows), pstrSectionStatus, pblnShowSecondPass, pblnWithData, 1, "", pstrDelView, pstrSiteType, pdtblPrivileges, pstrMRType, 10, ref pIntTotRows);
         string strMREHtml = pstrOutputHTML.ToString();
         strMREHtml.Substring(1, 10);
         objSREOutput.HTMLOutput = strMREHtml;
         objSREOutput.FieldID = pstrFieldID;
         objSREOutput.FieldName = pstrFieldName;
         objSREOutput.SecStatus = pstrSectionStatus;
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

     string pstrSectionName = "";
     string pstrDataFilesPath = "";
     CTAdmin objCTAdmin = new CTAdmin();
     pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
     pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DeployedForms\\";
     DBHelper objDBHelper = null;
     bool pblnHeader = false;
     bool pblnShowSecondPass = false;
     bool pblnWithData = true;
     string pstrSiteType = "E";
     string pstrDelView = "N";
     string strPrivilegeIDs = "2001,2102,2104,2105,2108,2112,2113,2200,2123";
     string pstrOutputHTML = "";
     string pstrFieldID = "";
     string pstrFieldName = "";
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
         CreateLog(pstrTrialName, "error", "");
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
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */


 [WebMethod]
 public strSingleOutput GetFieldsHTML(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrVersionID, string strMRRowID)
 {

     string pstrOutputHTML = "";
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
        Arguments     : pstrTrialName, pstrLanguage, pstrUserLoginId, pstrRoleName, pstrarrPrivelageID,pstrarrPermission
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

 [WebMethod]
 public ValidateStatusMessage CreateRole(string pstrTrialName, string pstrRoleName, string pstrUserLoginId, string pstrLanguage, string pstrPrivelageIDs, string pstrPermissions,string strInsertUpdateFlag, string strRoleID)
 {
     bool lblnResult = true;
     ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
     Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
     string lstrCreateNewRole = string.Empty;
     try
     {
         string[] pstrarrPrivelageID = pstrPrivelageIDs.Split(',');
         string[] pstrarrPermission = pstrPermissions.Split(',');
         lblnResult = objCommonRole.CreateRole(pstrTrialName, pstrRoleName, pstrUserLoginId, pstrLanguage, pstrarrPrivelageID, pstrarrPermission, strInsertUpdateFlag, Convert.ToInt32(strRoleID));
         if (lblnResult == true)
         {
             objValidateStatusMessage.Status = "Success";
             objValidateStatusMessage.Message = "Role Created/Updated Succesfully";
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
         CreateLog(pstrTrialName, "CreateRole", ExcreateRole.StackTrace);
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
 public ValidateStatusMessage DeleteRole(string pstrTrialName, string pstrLanguage, string pstrUserLoginId, string strRoleID, string pstrRoleName)
 {
     bool lblnResult = true;
     ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
     Acceliant.CoreLibrary.Role objCommonRole = new Acceliant.CoreLibrary.Role();
     string lstrDeleteRole = string.Empty;
     try
     {
         lblnResult = objCommonRole.DeleteRole(pstrTrialName, pstrLanguage, pstrUserLoginId, Convert.ToInt32(strRoleID), pstrRoleName, ref lstrDeleteRole);
         if (lblnResult == true)
         {
             objValidateStatusMessage.Status = "Success";
             objValidateStatusMessage.Message = "Successfully Deleted";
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
         CreateLog(pstrTrialName, "DeleteRole", ExDeleteRole.StackTrace);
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
                  Arguments     :  pstrTrialName,pstrLoginId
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
             for (var i = 0; i <= ldtblMail.Rows.Count; i++)
             {
                 llstMailInboxList.Add(new Mail { FromId = Convert.ToString(ldtblMail.Rows[i]["FROMLOGINID"]), ToId = Convert.ToString(ldtblMail.Rows[i]["TOLOGINID"]), DateTime = Convert.ToString(ldtblMail.Rows[i]["MessageReceivedDateTime"]), MsgSubject = Convert.ToString(ldtblMail.Rows[i]["MESSAGESUBJECT"]), Rank = Convert.ToString(ldtblMail.Rows[i]["Rank"]), MessageID = Convert.ToString(ldtblMail.Rows[i]["MESSAGEID"]), TotalRecord = Convert.ToString(lintTotalCount) });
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
 public List<ShowMail> ShowMsgDetail(string pstrTrialName, string pstrMessageID)
 {
     DataTable ldtblMail = null;
     ShowMail objShowMail = new ShowMail();
     List<ShowMail> llstShowMailInbox = new List<ShowMail>();
     string pstrToUserIds = "";
     string pstrCCUserIds = "";
     string pstrDataFilesPath = "";
     CTAdmin objCTAdmin = new CTAdmin();

     try
     {
         Acceliant.CoreLibrary.Mail objCommonMail = new Acceliant.CoreLibrary.Mail();
         ldtblMail = objCommonMail.ShowMessageDetails(pstrTrialName, "5.5", pstrMessageID, ref pstrToUserIds, ref pstrCCUserIds);

         if (ldtblMail.Rows.Count > 0)
         {
             string lstrMessageBody = string.Empty;
             string lstrFromLoginId = string.Empty;
             for (var i = 0; i <= ldtblMail.Rows.Count; i++)
             {
                 lstrMessageBody = Convert.ToString(ldtblMail.Rows[i]["MESSAGEBODY"]).Replace("**", "<br>").Replace("\n", "<br>");
                 lstrFromLoginId = Convert.ToString(ldtblMail.Rows[i]["FROMLOGINID"]);
                 pstrDataFilesPath = objCTAdmin.GetAttribDetails(pstrTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                 if (lstrFromLoginId == "SYSTEM")
                 {
                     pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\DataManager\\";
                 }
                 else
                 {
                     pstrDataFilesPath = pstrDataFilesPath + pstrTrialName + "\\Mail\\";
                 }
                 llstShowMailInbox.Add(new ShowMail { FromLoginID = lstrFromLoginId, DateSent = Convert.ToString(ldtblMail.Rows[i]["DATESENT"]), MsgSubj = Convert.ToString(ldtblMail.Rows[i]["MESSAGESUBJECT"]), MsgBody = lstrMessageBody, AttachmentName1 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTNAME1"]), AttachmentId1 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTID1"]), AttachmentName2 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTNAME2"]), AttachmentId2 = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTID2"]), AttachemtSerialNo = Convert.ToString(ldtblMail.Rows[i]["ATTACHMENTSERIALNO"]), ToUserId = pstrToUserIds, CCUserId = pstrCCUserIds, DataFilePath = pstrDataFilesPath });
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
                  Arguments     : pstrSessionId, pstrTrialName,pstrLoginID, pstrTo, pstrMessageSubject, pstrMessageBody,  pstrSendDate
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
             objSendMail.Message = "Mail Sent Successfully";
         }
         else
         {
             objSendMail.Status = "Failed";
             objSendMail.Message = "Sending Failed";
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
                  Arguments     : pstrTrialName,pstrSectionId, pstrVersionID
                  Returns       : string
        -------------------------------------------------------------------------------------------------------------------------------- 
*/

 [WebMethod]
 public strSingleOutput GetSectionType(string pstrTrialName, string pstrSectionId, string pstrVersionID)
 {
     string pstrSectionType = string.Empty;
     strSingleOutput objGetSectionType = new strSingleOutput();
     try
     {
         Acceliant.CoreLibrary.SectionManagement objCommonSecMgmt = new Acceliant.CoreLibrary.SectionManagement();
         objCommonSecMgmt.GetSectionType(pstrTrialName,pstrSectionId, pstrVersionID, ref pstrSectionType);
         objGetSectionType.strOutput = pstrSectionType;
     }
     catch (Exception exGetSectionType)
     {
         WriteLogMessage(exGetSectionType.Message);
         CreateLog(pstrTrialName, "GetSectionType", exGetSectionType.StackTrace);
     }
     return objGetSectionType;
 }

 #endregion 




 #region GetCRFObjectIdOffline
 /* 
        -----------------------------------------------------------------------------------------------
         Function Name  : GetCRFObjectIdOffline
         Description    : To Get CRF Object Id Using Subject ID for offline mobile app using trial  name
         Author         : Bhavya D
         Arguments      : pstrTrialName,pstrSubjectId
         Returns        : String
       ---------------------------------------------------------------------------------------------------
  */
        [WebMethod]
 public strSingleOutput GetCRFObjectIdOffline(string pstrTrialName, string pstrSubjectId)
 {
     strSingleOutput objStrOutput = new strSingleOutput();
     string pstrCRFObjectId = "";
     Acceliant.CoreLibrary.Subject objSubject = new Acceliant.CoreLibrary.Subject();
     try
     {
         objSubject.GetCRFObjectId(pstrTrialName, pstrSubjectId, ref pstrCRFObjectId);
         objStrOutput.strOutput = pstrCRFObjectId;
     }
     catch(Exception ExGetCRFObjectIdOffline)
     {
                 WriteLogMessage(ExGetCRFObjectIdOffline.Message);
                 CreateLog(pstrTrialName, "ExCreateSubjects", ExGetCRFObjectIdOffline.StackTrace);
     }
     return objStrOutput;
 }
#endregion

 #region SubmitCRF
 /*
        ----------------------------------------------------------------------------------------------
        Function Name : SubmitCRF
        Description   : Method is used to Update the CRF Information
        Author        : Bhavya D
        Arguments     : pstrTrialName,pstrLanguage,pstrCRFObjectID,pstrVisitID,
          *             pstrSectionID,pstrFieldNames,pstrFieldData,pstrVersionID,pstrLoginID
        Returns       : String
        ----------------------------------------------------------------------------------------------
        */
 [WebMethod]
 public ValidateStatusMessage SubmitCRF(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID,
       string pstrSectionID, string pstrFieldNames, string pstrFieldData, string pstrVersionID, string pstrLoginID, 
       string pstrMRSubmitValue, string pstrSubmitFlag, string pstrVisitDate, string pstrSecStatus, string pstrSiteType, string pstrChangeReason)
 {
     //bool lblnResult = true;
     string pstrSectionName = "";
     string pstrMRETableName = "";
     string strMRTableID = "";
     string strMRRowID = "";
     Acceliant.CoreLibrary.CRFHandler objSubmitCRF = new Acceliant.CoreLibrary.CRFHandler();
     SectionManagement objSecMgmt = new SectionManagement();
     FieldManagement objFldMgmt = new FieldManagement();
     pstrSectionName = objSecMgmt.GetSectionNameForSectionID(pstrTrialName, pstrSectionID, pstrVersionID);
     pstrSectionName = "CRF_" + pstrSectionName;
     Common objCommon = new Common();
     ValidateStatusMessage objUpValidateStatusMessage = new ValidateStatusMessage();
     DataTable objDataTable = new DataTable();
     DataTable objSREMissingData = null;
     DataTable objMREMissingData = null;
     DataTable objMREData = new DataTable();
     DataTable objPageInfo = null;
     DataTable dtFieldList = null;
     CreateLog(pstrTrialName, "SRE1", "SRE1");
     try
     {
         if (pstrMRSubmitValue != "NoMR")
         {
             objSecMgmt.GetMRTableNameAndID(pstrTrialName, pstrSectionID, pstrVersionID, ref pstrMRETableName, ref strMRTableID);
             objDataTable = convertStringToDataTable(pstrFieldNames, pstrFieldData);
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

                 int i=0;
                 string[] strMRFieldValue = strMRFieldValues[iter-1].Split(',');
                 foreach (DataRow objDRow in dtFieldList.Rows)
                 {
                     
                     //for (int i = 0; i < strMRFieldValue.Length; i++)
                    // {
                         objMREDRow[objDRow["COLUMNNAME"].ToString()] = Convert.ToString(strMRFieldValue[i]);
                         i = i + 1;
                    // }
                    
                 }
                 objMREData.Rows.Add(objMREDRow);
             }
             objMREData.AcceptChanges();
         }
         else
             objMREData = null;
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
             objUpValidateStatusMessage.Message = "Subjects Updated Successfully";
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


/* #region Attachment
 /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Attachment
        Description : This Method is used to place the export request in queue
        Author : MOHAMMED KABIR REBAI S
        Arguments : pstrTrialName,pstrLanguage, pstrLoginId, pstrSectionIDs, pintFormatType, pstrSiteIDs,  pstrSubjectIDs, pstrFileType, pintExportType, pintCompressFile, pintCodeListType, pstrFreqType, pstrStartDate, pstrSelectedHours, pstrSelectedMinutes, pstrWeeklySelected, pstrDay
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
/*[WebMethod]
[Route("api/myfileupload")]        
//[HttpPost]
public string MyFileUpload()
{
    var request = HttpContext.Current.Request;
    var filePath = "C:\\temp\\" + request.Headers["filename"];
    using (var fs = new System.IO.FileStream(filePath, System.IO.FileMode.Create))
    {
        request.InputStream.CopyTo(fs);
    }
    return "uploaded";
}

 public ValidateStatusMessage Attachment(string lstrFreq1, string lstrFreq2)
 {
     ValidateStatusMessage objStr = new ValidateStatusMessage();
    try
     {

        // var LZString;
        //var compressedString = LZString.compressToUTF16(jsonString);
         objStr.Status = lstrFreq1;
        objStr.Message = lstrFreq2;
         CreateLog("BSANITY1", "Attachment", "Attachment");
         //CreateLog("BSANITY1", lstrFreq, lstrFreq);
        /* for (var i = 0; i < lstrFreq.Length; i++)
         {
             CreateLog("BSANITY1", lstrFreq[i], lstrFreq[i]);
         }*/

  /*   }
     catch (Exception ExAttachment)
     {
         WriteLogMessage(ExAttachment.Message);
         CreateLog("BSANITY1", "Attachment", ExAttachment.StackTrace);
     }
     return objStr;
 }

 #endregion
*/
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
            string filename = @"D:\" + "AcceliantAPI_" + DateTime.Now.ToString("d MMM yyyy") + ".log";
            StreamWriter logStreamWriter = null;
            try
            {
                if (!File.Exists(filename))
                {
                    using (StreamWriter sw = File.CreateText(filename))
                    {
                        logStreamWriter = File.AppendText(filename);
                        logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), pstrLogMessage);
                        logStreamWriter.Close();
                    }
                }
                else
                {
                    logStreamWriter = File.AppendText(filename);
                    logStreamWriter.WriteLine("{0}:{1} : {2}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString(), pstrLogMessage);
                    logStreamWriter.Close();
                }

            }
            catch (Exception)
            {
                if (logStreamWriter != null)
                    logStreamWriter.Close();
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
                     string strResourceDesc = "";
                     GlobalizationManager objGlobalization = new GlobalizationManager();
                     strName = objGlobalization.GetResourceLabel(pstrLanguage, "RES_BTN_CODELISTS", ref strResourceDesc);
                     ldrSec["SECTIONNAME"] = Convert.ToString(strName);
                     ldrSec["SECTIONLABEL"] = Convert.ToString(strName);                    
                     ldtblSections.Rows.Add(ldrSec);
                     ldtblSections.AcceptChanges();                    
                 }

                 if (ldtblSections.Rows.Count > 0)
                 {
                     for (var i = 0; i <= ldtblSections.Rows.Count; i++)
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

         public ValidateStatusMessage GetExportData(string pstrTrialName, string pstrLanguage, string pstrLoginId, string pstrSectionIDs, int pintFormatType, int pintCodeListType, int pintExportType, string pstrFileType, int pintCompressFile,
                                                     bool pblnFilterSiteChecked, string pstrSiteIDs, string pstrSubjectIDs, string pstrJobType,string pstrJobId, string pstrScheduleName, string pstrScheduleDescription, string pstrStartDate, 
                                                     string pstrSelectedHours, string pstrSelectedMinutes, string pstrFreqType,string pstrWeeklySelected,string pstrDay,string pstrTimeDiffGMT)
         {
             ValidateStatusMessage objValidateExportData = new ValidateStatusMessage();
             Acceliant.CoreLibrary.Export objDBExport = null;
             bool lblnVerifySelectSubjectnSite;
             objDBExport = new Acceliant.CoreLibrary.Export();
              GlobalizationManager objGlobalization = new GlobalizationManager();
              string strResourceDesc = "";
               string lstrSiteSubjectIDs=string.Empty;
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
                         ExportData(pstrTrialName, pstrLanguage, pstrLoginId, pstrSectionIDs, pintFormatType, pstrSiteIDs, pstrSubjectIDs, pstrFileType, pintExportType, pintCompressFile, pintCodeListType, pstrFreqType, pstrStartDate, pstrSelectedHours, pstrSelectedMinutes, pstrWeeklySelected, pstrDay);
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
                             if (ScheduleExport(pstrTrialName,pstrLoginId,pblnFilterSiteChecked,pstrSectionIDs,
                                                pintFormatType,lstrSiteSubjectIDs , pstrFileType, pintExportType, pintCompressFile, pintCodeListType, 
                                                pstrFreqType, pstrStartDate, pstrSelectedHours, pstrSelectedMinutes, pstrWeeklySelected, pstrDay,pstrJobId,
                                                pstrScheduleName, pstrScheduleDescription, pstrTimeDiffGMT))
                             {
                                 objValidateExportData.Status = "Success";
                                 objValidateExportData.Message ="Export Scheduled";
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

         public void ExportData(string pstrTrialName,string pstrLanguage, string pstrLoginId, string pstrSectionIDs, int pintFormatType, string pstrSiteIDs, string pstrSubjectIDs, string pstrFileType, int pintExportType, int pintCompressFile, int pintCodeListType, string pstrFreqType, string pstrStartDate, string pstrSelectedHours, string pstrSelectedMinutes, string pstrWeeklySelected, string pstrDay)
         {       
              string lstrFreq = string.Empty;
              string lstrFreqDate = string.Empty;
              Acceliant.CoreLibrary.Export objExport = null;
              Hashtable htblJobDetail = null;
             try
             {
                 if (pstrFreqType == "W")
                 {
                     lstrFreq = pstrWeeklySelected ;                   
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
                 htblJobDetail.Add("CompressFile",Convert.ToString(pintCompressFile));
                 htblJobDetail.Add("CodeListType", Convert.ToString(pintCodeListType));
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
         public bool ScheduleExport(string pstrTrialName,string pstrLoginId,bool pblnFilterSiteChecked, string pstrSectionIDs,
            int pintFormatType,string pstrSiteorSubjectIDs , string pstrFileType, int pintExportType, int pintCompressFile, int pintCodeListType,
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
                     objValidateCreateSubjects.Message = "Subject Created";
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
         public CrfObject CRFObjectIdSequence(string pstrTrialName,string pstrSiteIds)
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
                 //strScreeningDateFormat = strarrVal[6];
                 //txtScreeningDate.Text = strScreeningDateFormat;
                 //hinhScreeningDateFormat.Value = strScreeningDateFormat;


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
                 objValidateCRFObjectIdSequence.AllowUserToChangeSubjectId =strAllowUserToChangeSubjectId;
                 objValidateCRFObjectIdSequence.GenerateUniqueSeqForSite =  strGenerateUniqueSeqForSite; 
                 objValidateCRFObjectIdSequence.AppendSiteId =strAppendSiteId;
                 objValidateCRFObjectIdSequence.FixedSubjectIdLength =strFixedSubjectIdLength;
                 objValidateCRFObjectIdSequence.AppendText =strAppendText;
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
                      Arguments     : pstrTrialName, pstrLoginID, pstrRoleID   
                      Returns       : list
        -------------------------------------------------------------------------------------------------------------------*/

         [WebMethod]
         public List<SubjectList> GetSubjectList(string pstrTrialName, string pstrLoginID, string pstrRoleID, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrSiteWhere, string pstrSubjectIdWhere, string pstrInitialsWhere, int pintStartNum, int pintEndNum)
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
             lstrSort.Add(new KeyValuePair<string, string>("Site", "SITE"));
             lstrSort.Add(new KeyValuePair<string, string>("SubjectID", "SUBJECTID"));
             lstrSort.Add(new KeyValuePair<string, string>("Initials", "SUBJECTINITIALS"));
             lstrSort.Add(new KeyValuePair<string, string>("Status", "SUBSTATUS"));
             lstrSort.Add(new KeyValuePair<string, string>("Initials Desc", "SUBJECTINITIALS DESC"));
             lstrSort.Add(new KeyValuePair<string, string>("Status Desc", "SUBSTATUS DESC"));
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
                     for (var i = 0; i <= ldtblSubjects.Rows.Count; i++)
                     {
                         llstAllSubjectList.Add(new SubjectList { Site = Convert.ToString(ldtblSubjects.Rows[i]["SITE"]), SubjectID = Convert.ToString(ldtblSubjects.Rows[i]["SUBJECTID"]), Initials = Convert.ToString(ldtblSubjects.Rows[i]["SUBJECTINITIALS"]), Status = Convert.ToString(ldtblSubjects.Rows[i]["SUBSTATUS"]), CRFObjectID = Convert.ToString(ldtblSubjects.Rows[i]["CRFOBJECTID"]), SITETYPE = Convert.ToString(ldtblSubjects.Rows[i]["SITETYPE"]), TotalRecord = Convert.ToString(intTotalRecords) });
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
                      Arguments     : pstrTrialName, pstrLoginID, pstrRoleID   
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
                     for (var i = 0; i <= ldtblVisitSections.Rows.Count; i++)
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
         public List<VisitSectionList> GetAllVisitSectionList(string pstrTrialName, string pstrCRFObjectID, string pstrSiteType, string pstrDelView)
         {
             Acceliant.CoreLibrary.VisitManagement objDBVisit = null;
             Acceliant.CoreLibrary.Query objQueryStatus = new Acceliant.CoreLibrary.Query();
             DataTable ldtblVisitSectionslist = new DataTable();
             List<VisitSectionList> llstAllVisitSectionList = new List<VisitSectionList>();
             try
             {
                 objDBVisit = new Acceliant.CoreLibrary.VisitManagement();
                 string strName = string.Empty;
                 ldtblVisitSectionslist = objDBVisit.GetVisitSectionList(pstrTrialName, pstrCRFObjectID, pstrSiteType, pstrDelView);

                 string lstrSectionStatus = string.Empty;
                 bool lblnQueryStatus = true;
                 if (ldtblVisitSectionslist.Rows.Count > 0)
                 {
                     for (var i = 0; i <= ldtblVisitSectionslist.Rows.Count; i++)
                     {
                         lstrSectionStatus = SectionStatus(Convert.ToString(ldtblVisitSectionslist.Rows[i]["STATUS"]), Convert.ToString(ldtblVisitSectionslist.Rows[i]["ESIGSTATUS"]), Convert.ToString(ldtblVisitSectionslist.Rows[i]["MONITORSTATUS"]), Convert.ToString(ldtblVisitSectionslist.Rows[i]["LOCKSTATUS"]), Convert.ToString(ldtblVisitSectionslist.Rows[i]["FREEZESTATUS"]));
                         lblnQueryStatus = objQueryStatus.IsOpenQueryExist(pstrTrialName, pstrCRFObjectID, Convert.ToString(ldtblVisitSectionslist.Rows[i]["VISITID"]), Convert.ToString(ldtblVisitSectionslist.Rows[i]["SECTIONID"]), pstrSiteType);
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
                             STATUS = lstrSectionStatus,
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
                             QUERYSTATUS = lblnQueryStatus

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
         private string SectionStatus(string pstrStatus, string pstrESigStatus, string pstrMonitorStatus, string pstrLockStatus, string pstrFreezeStatus)
         {
             string pstrSectionStatus = string.Empty;
             try
             {
                 switch (pstrStatus)
                 {
                     case "I":
                         pstrSectionStatus = "Submitted";
                         break;
                     case "C":
                         pstrSectionStatus = "Submitted";
                         break;
                     case "H":
                         pstrSectionStatus = "Deleted";
                         break;
                     case "O":
                         pstrSectionStatus = "Optional";
                         break;
                     case "K":
                         pstrSectionStatus = "Hidden";
                         break;
                     default:
                         pstrSectionStatus = "Incomplete";
                         break;
                 }

                 if (pstrSectionStatus == "Submitted")
                 {
                     if (pstrESigStatus == "RQ" || pstrESigStatus == "IV")
                         pstrSectionStatus = "Signature Required";

                     if (pstrESigStatus == "SD")
                         pstrSectionStatus = "Signed";

                     if (pstrMonitorStatus == "M")
                         pstrSectionStatus = "Monitored";

                     if (pstrFreezeStatus == "Z")
                         pstrSectionStatus = "Frozen";

                     if (pstrLockStatus == "L")
                         pstrSectionStatus = "Locked";
                 }

             }
             catch
             {
             }
             return pstrSectionStatus;
         }
         #endregion



         #region GetSubjectSiteList

         /*--------------------------------------------------------------------------------------------------------------------------
                  Function Name : GetSubjectSiteList       
                  Description   : To Get All Site List for Create Subject
                  Author        : MOHAMMED KABIR REBAI 
                  Arguments     :  pstrTrialName,pstrLoginId,pintStartNum,pintEndNum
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
                     for (var i = 0; i <= ldtblSites.Rows.Count; i++)
                     {
                         llstAllSubjectSiteList.Add(new SubjectSiteList { SITEID = Convert.ToString(ldtblSites.Rows[i]["SITEID"]), SITEIDENTIFIER = Convert.ToString(ldtblSites.Rows[i]["SITEIDENTIFIER"]), COMBINEDNAME = Convert.ToString(ldtblSites.Rows[i]["COMBINEDNAME"]), COMBINEDVALUE = Convert.ToString(ldtblSites.Rows[i]["COMBINEDVALUE"]), SITETYPE = Convert.ToString(ldtblSites.Rows[i]["SITETYPE"])});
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
                  Arguments     :  pstrTrialName,pstrLoginId,pstrCRFObjectID,pintStartNum,pintEndNum
                  Returns       : List
        -------------------------------------------------------------------------------------------------------------------------------- 
        */

         [WebMethod]
         public List<AuditTrialList> GetAuditTrialList(string pstrTrialName, string pstrLoginId, string pstrCRFObjectID, string pstrSortExpression, string pstrAdditionalWhereCondition, string pstrLoginIdWhere, string pstrDataTimeWhere, string pstrNewValueWhere, string pstrOldValueWhere, string pstrSectionLblWhere, string pstrVisitWhere, string pstrFieldNameWhere, string pstrStatusWhere, string pstrCommentsWhere, int  pintStartNum, int pintEndNum)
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
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(CRFAUDITTRAILS.LOGINID) like lower('" + pstrLoginIdWhere + "') ";
                 }
                 if (pstrDataTimeWhere != string.Empty)
                 {
                     pstrDataTimeWhere = pstrDataTimeWhere.Replace('*', '%');
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(TIMESTAMP) like lower('" + pstrDataTimeWhere + "') ";
                 }
                 if (pstrVisitWhere != string.Empty)
                 {
                     pstrVisitWhere = pstrVisitWhere.Replace('*', '%');
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(ALLVISITLIST.VISITNAME) like lower('" + pstrVisitWhere + "') ";
                 }
                 if (pstrSectionLblWhere != string.Empty)
                 {
                     pstrSectionLblWhere = pstrSectionLblWhere.Replace('*', '%');
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(ALLSECTIONLIST.SECTIONLABEL) like lower('" + pstrSectionLblWhere + "') ";
                 }
                 if (pstrFieldNameWhere != string.Empty)
                 {
                     pstrFieldNameWhere = pstrFieldNameWhere.Replace('*', '%');
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(ALLFIELDLIST.FIELDNAME) like lower('" + pstrFieldNameWhere + "') ";
                 }
                 if (pstrOldValueWhere != string.Empty)
                 {
                     pstrOldValueWhere = pstrOldValueWhere.Replace('*', '%');
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(CRFAUDITTRAILS.OLDVALUE) like lower('" + pstrOldValueWhere + "') ";
                 }
                 if (pstrNewValueWhere != string.Empty)
                 {
                     pstrNewValueWhere = pstrNewValueWhere.Replace('*', '%');
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(CRFAUDITTRAILS.VALUE) like lower('" + pstrNewValueWhere + "') ";
                 }
                 if (pstrStatusWhere != string.Empty)
                 {
                     pstrStatusWhere = pstrStatusWhere.Replace('*', '%');
                     pstrAdditionalWhereCondition = pstrAdditionalWhereCondition + " and lower(CRFAUDITTRAILS.DESCRIPTION) like lower('" + pstrStatusWhere + "') ";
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
                 ldtblAuditTrial = objCommonSubject.GetAuditList(pstrTrialName, pstrLoginId, pstrCRFObjectID, pstrAdditionalWhereCondition, pstrSortExpression, pintStartNum, pintEndNum, ref lintTotalCount);
                 if (ldtblAuditTrial.Rows.Count > 0)
                 {
                     for (var i = 0; i <= ldtblAuditTrial.Rows.Count; i++)
                     {
                         llstAllAuditTrialList.Add(new AuditTrialList { FirstName = Convert.ToString(ldtblAuditTrial.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblAuditTrial.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblAuditTrial.Rows[i]["TIMESTAMP"]), NewValue = Convert.ToString(ldtblAuditTrial.Rows[i]["VALUE"]), OldValue = Convert.ToString(ldtblAuditTrial.Rows[i]["OLDVALUE"]), Section = Convert.ToString(ldtblAuditTrial.Rows[i]["SECTIONLABEL"]), Visit = Convert.ToString(ldtblAuditTrial.Rows[i]["VISITNAME"]), Field = Convert.ToString(ldtblAuditTrial.Rows[i]["FIELDNAME"]), Status = Convert.ToString(ldtblAuditTrial.Rows[i]["DESCRIPTION"]), Comments = Convert.ToString(ldtblAuditTrial.Rows[i]["COMMENTS"]), TotalCount = Convert.ToString(lintTotalCount), LoginID = Convert.ToString(ldtblAuditTrial.Rows[i]["LOGINID"]) });
                     }
                 }
                 //llstAllAuditTrialList.TotalCount = Convert.ToString(lintTotalCount);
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
        Arguments     : pstrTrialName, pstrLanguage, pstrUserLoginId, pstrRoleId, pstrRoleName
        Returns       : String
        ------------------------------------------------------------------------------------------------------------------
        */

         [WebMethod]
         public ValidateStatusMessage DeleteSectionCRF(string pstrTrialName, string pstrLanguage, string pstrUserLoginId, 
                             string strSectionID, string pstrDeleteType, string pstrVersionId, string pstrCRFObjId, string pstrVisitID,
                             string pstrSiteType,string pstrSectionName,string pstrDeviceType,string pstrComments)
         {
             bool lblnResult = true;
             ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
             Acceliant.CoreLibrary.SectionManagement objCommonSection = new Acceliant.CoreLibrary.SectionManagement();
             GlobalizationManager objGlobalization = new GlobalizationManager();
             string strSecDelete;
             string strSecUnDelete;
             string strQueryClosedMsg;
             string strResourceDesc = "";
             strSecDelete = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONDELETED", ref strResourceDesc);
             strSecUnDelete = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONUNDELETED", ref strResourceDesc);
             strQueryClosedMsg = objGlobalization.GetResourceLabel(pstrLanguage, "RES_MSG_QUERYCLOSEDDURINGDELETE", ref strResourceDesc);

             try
             {
                 lblnResult = objCommonSection.SectionLevelDelete(pstrTrialName, pstrUserLoginId, pstrLanguage, strSectionID, pstrDeleteType, pstrVersionId, pstrCRFObjId, pstrVisitID, pstrSiteType, pstrSectionName, pstrDeviceType, strSecDelete, strSecUnDelete, strQueryClosedMsg, pstrComments);
                 if (lblnResult == true)
                 {
                     objValidateStatusMessage.Status = "Success";
                     objValidateStatusMessage.Message = "Successfully Deleted";
                 }
                 else
                 {
                     objValidateStatusMessage.Status = "Failed";
                     objValidateStatusMessage.Message = "Deletion Failed";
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
                  Description   : To Get All Site List for Create Subject
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pstrCRFObjectID,pintStartNum,pintEndNum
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
                     for (var i = 0; i <= ldtblNotes.Rows.Count; i++)
                     {
                         llstAllNotesList.Add(new NotesList { FirstName = Convert.ToString(ldtblNotes.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblNotes.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblNotes.Rows[i]["TSTAMP"]), Notes = Convert.ToString(ldtblNotes.Rows[i]["NOTES"])});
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
                      Description   : To Create Subject 
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrOldScreeningID, pstrNewScreeningId,
                                      pstrFirstinitial, pstrMiddleInitial, pstrLastInitial, pstrScreeningDate,
                                      pstrSiteType, pstrCRFObjectId, pstrSiteID, pstrSiteIdentifier   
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
                     objValidateStatusMessage.Message = "Notes Added Successfully";
                 }
                 else
                 {
                     objValidateStatusMessage.Status = "Failed";
                     objValidateStatusMessage.Message = "Failed";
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
                  Description   : To Get All Site List for Create Subject
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pstrCRFObjectID,pintStartNum,pintEndNum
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
                     for (var i = 0; i <= ldtblMonitorNotes.Rows.Count; i++)
                     {
                         llstAllMonitorNotesList.Add(new MonitorNotesList { FirstName = Convert.ToString(ldtblMonitorNotes.Rows[i]["FIRSTNAME"]), LastName = Convert.ToString(ldtblMonitorNotes.Rows[i]["LASTNAME"]), DateTime = Convert.ToString(ldtblMonitorNotes.Rows[i]["TSTAMP"]), Notes = Convert.ToString(ldtblMonitorNotes.Rows[i]["NOTES"]) });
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
                      Description   : To Create Subject 
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrOldScreeningID, pstrNewScreeningId,
                                      pstrFirstinitial, pstrMiddleInitial, pstrLastInitial, pstrScreeningDate,
                                      pstrSiteType, pstrCRFObjectId, pstrSiteID, pstrSiteIdentifier   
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
                     objValidateStatusMessage.Message = "Monitor Status Updated";
                 }
                 else
                 {
                     objValidateStatusMessage.Status = "Failed";
                     objValidateStatusMessage.Message = "Deletion Failed";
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
                  Description   : To Get All Site List for Create Subject
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pstrCRFObjectID,pintStartNum,pintEndNum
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
                     for (var i = 0; i <= ldtblLockNotes.Rows.Count; i++)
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
                      Description   : To Create Subject 
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrOldScreeningID, pstrNewScreeningId,
                                      pstrFirstinitial, pstrMiddleInitial, pstrLastInitial, pstrScreeningDate,
                                      pstrSiteType, pstrCRFObjectId, pstrSiteID, pstrSiteIdentifier   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

         [WebMethod]
         public ValidateStatusMessage UpdateLockStatus(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID,
                                                   string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, string pstrStatus, bool pblnLockUnLock)
         {
             bool lblnResult = true;
             ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
             Acceliant.CoreLibrary.Subject objSubjectLockNotes = new Acceliant.CoreLibrary.Subject();
             try
             {
                 lblnResult = objSubjectLockNotes.UpdateLockStatus(pstrTrialName, pstrLoginID, strLanguage, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrActionType, pstrDeviceType, pstrReason, pblnLockUnLock, pstrStatus);
                 if (lblnResult == true)
                 {
                     objValidateStatusMessage.Status = "Success";
                     objValidateStatusMessage.Message = "Lock Status Updated";
                 }
                 else
                 {
                     objValidateStatusMessage.Status = "Failed";
                     objValidateStatusMessage.Message = "Deletion Failed";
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
                  Description   : To Get All Site List for Create Subject
                  Author        : Bhavya D 
                  Arguments     :  pstrTrialName,pstrLoginId,pstrCRFObjectID,pintStartNum,pintEndNum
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
                     for (var i = 0; i <= ldtblFreezeNotes.Rows.Count; i++)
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
                      Description   : To Create Subject 
                      Author        : MOHAMMED KABIR REBAI 
                      Arguments     : pstrTrialName, pstrLoginID, pstrLanguage, pstrOldScreeningID, pstrNewScreeningId,
                                      pstrFirstinitial, pstrMiddleInitial, pstrLastInitial, pstrScreeningDate,
                                      pstrSiteType, pstrCRFObjectId, pstrSiteID, pstrSiteIdentifier   
                      Returns       : string
       -------------------------------------------------------------------------------------------------------------------------------- 
       */

         [WebMethod]
         public ValidateStatusMessage UpdateFreezeStatus(string pstrTrialName, string pstrLoginID, string strLanguage, string pstrFromPage, string pstrCRFObjectID, string pstrVisitID,
                                                   string pstrSectionID, string pstrFieldID, string pstrRowID, string pstrActionType, string pstrDeviceType, string pstrReason, string pstrStatus, bool pblnFreezeUnFreeze)
         {
             bool lblnResult = true;
             ValidateStatusMessage objValidateStatusMessage = new ValidateStatusMessage();
             Acceliant.CoreLibrary.Subject objSubjectFreezeNotes = new Acceliant.CoreLibrary.Subject();
             try
             {
                 lblnResult = objSubjectFreezeNotes.UpdateFreezeStatus(pstrTrialName, pstrLoginID, strLanguage, pstrFromPage, pstrCRFObjectID, pstrVisitID, pstrSectionID, pstrFieldID, pstrRowID, pstrActionType, pstrDeviceType, pstrReason, pblnFreezeUnFreeze, pstrStatus);
                 if (lblnResult == true)
                 {
                     objValidateStatusMessage.Status = "Success";
                     objValidateStatusMessage.Message = "Freeze Status Updated";
                 }
                 else
                 {
                     objValidateStatusMessage.Status = "Failed";
                     objValidateStatusMessage.Message = "Deletion Failed";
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
                     for (var i = 0; i <= ldtblESignStatus.Rows.Count; i++)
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
        Arguments     : pstrTrialName, pstrLanguage, pstrUserLoginId, pstrRoleId, pstrRoleName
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
             string lstrAuditLogMsgSec;
             string lstrAuditLogMsgECRF;
             string lstrESignature;
             string strResourceDesc = "";
             lstrAuditLogMsgSec = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_SECTIONSIGNED", ref strResourceDesc);
             lstrAuditLogMsgECRF = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_ECRFSIGNED", ref strResourceDesc);
             lstrESignature = objGlobalization.GetResourceLabel(pstrLanguage, "RES_LBL_ESIGNATURE", ref strResourceDesc);

             try
             {
                 lblnResult = objCommonSubject.UpdateEsigInfo(pstrTrialName, pstrLanguage, pstrUserLoginId, pstrCRFObjId, pstrSectionID, pstrSectionName, pstrVisitID, pstrVersionId, pstrESignStatus, pstrEsignType, pstrDeviceType, pstrContext, lstrAuditLogMsgSec, lstrAuditLogMsgECRF, lstrESignature);
                 if (lblnResult == true)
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


        #region TrialNameValidation
         [WebMethod]
         public strSingleOutput TrialNameValidation(string pstrTrialName)
         {
             strSingleOutput objSingleOutput = new strSingleOutput();
             int lintTrialValue;
             try
             {
                 Acceliant.CoreLibrary.CTAdmin objTrialNameValidate = new Acceliant.CoreLibrary.CTAdmin();
                 lintTrialValue = objTrialNameValidate.GetTrialID(pstrTrialName);
                 if (lintTrialValue != 0)
                 {
                     objSingleOutput.strOutput = "Valid";
                 }
                 else
                 {
                     objSingleOutput.strOutput = "Not Valid";
                 }
             }
             catch (Exception ExTrialNameValidation)
             {
                 objSingleOutput.strOutput = "Failed";
                 CreateLog("BANITY9", "TrialNameValidation", ExTrialNameValidation.StackTrace);
             }
             return objSingleOutput;
         }
        #endregion
    }
  }
       

       