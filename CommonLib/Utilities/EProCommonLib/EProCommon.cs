/*******************************************************************************************************************
* File                  : EProCommon.cs
* Module/Usecase name   : EProCommonLib
* Purpose               : E-Pro module
* Author                : Trianz Holdings Pvt Ltd.
* Date created          : OCT 2010
***********************************************************************************************************************/
using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.Xml;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using Acceliant.DataHandler;
namespace EProCommonLib
{
    public class EProCommon 
    {
        public EProCommon()
        {
        }
        public EProCommon(string pstrLanguage)
        {
            strLanguage = pstrLanguage;
        }
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        # region GetAllSites
        /// <summary>
        /// Gets all sites
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetAllSites(string strTrialName, ref DataTable dtTable, ref string strErrorMsg) 
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = "SELECT DISTINCT SITEID, SITEIDENTIFIER FROM SITE  WHERE SITETYPE = 'E'";
                dtTable = objDBHelper.FillDataTable(lstrQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetCRFObjectIdForUser
        /// <summary>
        /// Gets CRFObjectID for a user
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strUserLoginID"</param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetCRFObjectIdForUser(string strTrialName, string strUserLoginID, ref string strResult, ref string strErrorMsg)
        {

            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = " SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE LOGINID = '" + strUserLoginID.ToString() + "' AND ISACTIVE = '1'";
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery)); 
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetAllEProSection
        /// <summary>
        /// Gets all Epro section
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetAllEProSection(string strTrialName, ref DataTable dtTable, ref string strErrorMsg)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = "SELECT A.SECTION_ID,B.SECTIONNAME AS SECTION_NAME FROM EPRO_SECTION A, ALLSECTIONLIST B WHERE A.SECTION_ID = B.SECTIONID";
                dtTable = objDBHelper.FillDataTable(lstrQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetCurrentSection
        /// <summary>
        /// Gets current section
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="CRFObjectID"</param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetCurrentSection(string strTrialName, int CRFObjectID,  ref DataTable dtTable, ref string strErrorMsg)
        {

            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = " SELECT SECTIONID, VISITID FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + CRFObjectID + " AND ISCURRENT = 0 AND STATUS IN ('M','E')";
                dtTable = objDBHelper.FillDataTable(lstrQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetSiteIDForUser
        /// <summary>
        /// Gets SiteID for a user
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strUserLoginID"</param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetSiteIDForUser(string strTrialName, string strUserLoginID, ref DataTable dtTable, ref string strErrorMsg)
        {

            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = " SELECT C.SITEID,S.SITEIDENTIFIER FROM CRFDATA C, EPRO_CTUSER EC, SITE S WHERE C.CRFOBJECTID = EC.CRFOBJECTID AND EC.LOGINID = '" + strUserLoginID.ToString().Trim() + "' AND C.SITEID = S.SITEID  AND S.SITETYPE = 'E'";
                dtTable = objDBHelper.FillDataTable(lstrQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetSectionName
        /// <summary>
        /// Gets the section name
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="intSectionId"</param>
        /// <param name="strResult"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetSectionName(string strTrialName, int intSectionId, ref string strResult, ref string strErrorMsg)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = "SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID = " + intSectionId;
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                strErrorMsg = "";
                objDBHelper = null;
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetVisitName
        /// <summary>
        /// Gets the visit name
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="intVisitId"</param>
        /// <param name="strResult"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetVisitName(string strTrialName, int intVisitId, ref string strResult, ref string strErrorMsg)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = "SELECT VISITNAME FROM ALLVISITLIST WHERE VISITID = " + intVisitId;
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetDataForSection
        /// <summary>
        /// Gets the data for SRE section
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="CRFObjectID"</param>
        /// <param name="VisitId"</param>
        /// <param name="SectionId"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetDataForSection(string strTrialName, int CRFObjectID, int VisitId, int SectionId, ref DataTable dtTable, ref string strErrorMsg)
        {

            string lstrQuery = string.Empty;
            string strSectionName = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                GetSectionName(strTrialName, SectionId, ref strSectionName, ref strErrorMsg);
                lstrQuery = " SELECT * FROM CRF_" + strSectionName + " WHERE CRFObjectID = '" + CRFObjectID + "' AND VISITID = '" + VisitId + "'";
                dtTable = objDBHelper.FillDataTable(lstrQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region ClearSession
        /// <summary>
        /// Clears the session of a user
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strUserLoginID"</param>
        /// <param name="strSessionID"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool ClearSession(string strTrialName, string strUserLoginID, string strSessionID, ref string strErrorMsg)
        {
            string lstrQuery = string.Empty;
            int lintExecuteResult = 0;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = "DELETE FROM SESSIONINFO WHERE LOGINID = '" + strUserLoginID.ToString().Trim() + "' AND SESSIONID = '" + strSessionID + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                objDBHelper = null;
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                objDBHelper = null;
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetImportID
        /// <summary>
        /// Gets the maximum import id
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strResult"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetImportID(string strTrialName, ref string strResult, ref string strErrorMsg)
        {
            string lstrQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrQuery = "SELECT MAX(IMPORTID) AS MAXIMPORTID FROM IMPORTJOBLOG";
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                objDBHelper = null;
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                objDBHelper = null;
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetNextVisitSectionInFormFlow
        /// <summary>
        /// GetNextVisitSectionInFormFlow
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="crfObjectId"></param>
        /// <param name="sectionId"></param>
        /// <param name="visitId"></param>
        /// <param name="strVisitSectionInfo"></param>
        /// <param name="strErrMsg"></param>
        /// <returns></returns>
        public bool GetNextVisitSectionInFormFlow(string strTrialName, int crfObjectId, int sectionId,
                                                    int visitId, ref string strVisitSectionInfo,ref string strIsFormFlowApplicable, ref string strErrMsg)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName);
            int lintExecuteResult = 0;
            try
            {
                string strConnection = string.Empty;
                string strRetVal = string.Empty;
                string strSQL = string.Empty;
                string strSQLFormFlow = string.Empty;
                strErrMsg = string.Empty;
                
                strSQLFormFlow = "SELECT FORMFLOWAPPLICABLE FROM DEPLOYEDFORMDTLS";
                strIsFormFlowApplicable = Convert.ToString(objDBHelper.ExecuteScalar(strSQLFormFlow));
                
                //next section in current visit
                strSQL = "SELECT DISTINCT SECTIONID FROM CRFVISITSECTIONS A, ALLVISITSECTIONSLIST B WHERE CRFOBJECTID = " + crfObjectId + " AND VISITID = " + visitId + "  AND STATUS NOT IN ('K','O') AND A.VISITID = B.VISITID AND A.SECTIONID = B.SECTIONID ";
                strSQL += " AND  B.TABORDER > (SELECT DISTINCT TABORDER FROM ALLVISITSECTIONSLIST WHERE VISITID = " + visitId + " AND SECTIONID = " + sectionId + " AND VERSIONID = (SELECT CURRVERSIONID FROM CRFDATA WHERE CRFOBJECTID =" + crfObjectId + ")) AND ROWNUM =1";
                strRetVal = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));

                if (!strRetVal.Equals(""))
                {
                    strVisitSectionInfo = strRetVal + "_-1_-1";
                    return true;
                }

                //next visitid
                string strTempVisitID = string.Empty;
                strSQL = "SELECT DISTINCT VISITID FROM CRFVISITS WHERE CRFOBJECTID = " + crfObjectId + "  AND STATUS <> 'A' AND VISITTYPE <=1 AND VISITORDER > ";
                strSQL += " (SELECT DISTINCT VISITORDER FROM CRFVISITS WHERE CRFOBJECTID = " + crfObjectId + " AND VISITID =" + visitId + " )  AND ROWNUM =1 ORDER BY VISITORDER";
                
                strTempVisitID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                if (strTempVisitID.Equals(""))
                {
                    //IF SUBJECTID IS NULL
                    strSQL = "SELECT SUBJECTID FROM CRFDATA WHERE CRFOBJECTID = " + crfObjectId;
                    strRetVal = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                    if (strRetVal.Trim().Equals(""))
                    {
                        strSQL = "UPDATE CRFDATA SET STATUS = 'E' WHERE  CRFOBJECTID = " + crfObjectId;
                        lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);
                        strVisitSectionInfo = "-2_-2_-2";
                        return true;
                    }

                    strVisitSectionInfo = "-1_-1_-1";
                    return true;
                }

                //first section in next visit
                string strTempSectionID = string.Empty;
                strSQL = "SELECT DISTINCT SECTIONID FROM CRFVISITSECTIONS C, ALLVISITSECTIONSLIST A WHERE CRFOBJECTID = " + crfObjectId + " AND VISITID = " + strTempVisitID + " AND ROWNUM=1 AND ";
                strSQL += "C.SECTIONID=A.SECTIONID AND VERSIONID = (SELECT DISTINCT CURRVERSIONID FROM CRFDATA WHERE CRFOBJECTID = " + crfObjectId + ") ORDER BY A.TABORDER";
               //strSQL = "SELECT SECTIONID FROM CRFVISITSECTIONS WHERE CRFOBJECTID = " + crfObjectId + " AND VISITID = " + strTempVisitID + " AND ROWNUM=1 ORDER BY TABORDER";
                strTempSectionID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                strVisitSectionInfo = "-1_" + strTempVisitID + "_" + strTempSectionID;
                objDBHelper = null;
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                objDBHelper = null;
                strVisitSectionInfo = "";
                strErrMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region ValidateEproLogin
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strTrialName">Trial Name</param>
        /// <param name="strLoginId">Login Id</param>
        /// <param name="strPassword">Password</param>
        /// <returns></returns>
        public bool ValidateEproLogin(string strTrialName, string strLoginId, string strPassword, ref string strErrorMsg, out string strLoginMessage, out string strSessionId, out string strNumberDays, out DataTable ltblKeyValue)
        {
            strLoginMessage = "";
            strSessionId = "{AF442FCD-4E51-4C46-9C7D-6BD796B5A921}";
            ltblKeyValue = new DataTable();
            string strSQL = string.Empty;
            string strConnection = string.Empty;
            string lstrValidateStatus = string.Empty;
            int lintNumDays = 0;
            try
            {
                Login objLogin = new Login();
                lstrValidateStatus = objLogin.validateLoginIDForEPRO(strTrialName, strLoginId, strPassword, strLanguage, ref lintNumDays, ref strErrorMsg);
               
                bool blnLoginSuccess = false;

                switch (lstrValidateStatus)
                {
                    case "1":
                        //strLoginMessage = "Invalid User";
                        strLoginMessage = "1";
                        blnLoginSuccess = false;
                        break;
                    case "200":
                        //strLoginMessage = "User logging for first time";
                        strLoginMessage = "200";
                        blnLoginSuccess = true;
                        break;
                    case "3":
                        //strLoginMessage = "Suspended user tried to login";
                        strLoginMessage = "3";
                        blnLoginSuccess = false;
                        break;
                    case "4":
                        //strLoginMessage = "User suspended after crossing allowed login attempts";
                        strLoginMessage = "4";
                        blnLoginSuccess = false;
                        break;
                    case "5":
                        //strLoginMessage = "No data found/Invalid User";
                        strLoginMessage = "5";
                        blnLoginSuccess = false;
                        break;
                    case "6":
                        //strLoginMessage = "Deleted user tried to login";
                        strLoginMessage = "6";
                        blnLoginSuccess = false;
                        break;
                    case "-1":
                        //strLoginMessage = "Error";
                        strLoginMessage = "-1";
                        blnLoginSuccess = false;
                        break;
                    case "100":
                        //strLoginMessage = "Login validated.";
                        strLoginMessage = "100";
                        blnLoginSuccess = true;
                        break;
                    case "0":
                        //strLoginMessage = "Login validated.";
                        strLoginMessage = "0";
                        blnLoginSuccess = true;
                        break;
                }
                GetCTRBACDetails(strTrialName, ref ltblKeyValue);
                strNumberDays = lintNumDays.ToString();
                strErrorMsg = "";
                return blnLoginSuccess;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                strNumberDays = "";
                return false;
            }
        }
        # endregion

        # region Change Epro Password
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strLoginId"></param>
        /// <param name="strOldPassword"></param>
        /// <param name="strNewPassword"></param>
        /// <param name="strSecQtn1"></param>
        /// <param name="strSecQtn2"></param>
        /// <param name="strSecAns1"></param>
        /// <param name="strSecAns2"></param>
        /// <param name="strErrorMsg"></param>
        /// <param name="strChngPwdMsg"></param>
        /// <returns></returns>
        public bool ChangeEproPassword(string strTrialName, string strLoginId, string strFromPage, string strOldPassword, string strNewPassword, string strSecQtn1, string strSecQtn2, string strSecAns1, string strSecAns2, ref string strErrorMsg, out string strChngPwdMsg)
        {
            strChngPwdMsg = "";
            bool lblnChangePassword = true;
            try
            {
                //RBACRCW.RBACExtQueryData objRBAC = new RBACRCW.RBACExtQueryData();
                Login objLogin = new Login();
                bool blnGetEproQtns = false;

                if (strFromPage == "C")
                {
                    string strErrorMsg1 = "";
                    DataTable dtSecQtnsUser = new DataTable();
                    blnGetEproQtns = GetEproSecQtnsForUser(strTrialName, strLoginId, "F", ref strErrorMsg1, out dtSecQtnsUser);
                    int intIndex = 0;
                    foreach (DataRow drSecQtns in dtSecQtnsUser.Rows)
                    {
                        if (intIndex == 0)
                        {
                            strSecQtn1 = drSecQtns["ID"].ToString().Trim(); ;
                            strSecAns1 = drSecQtns["ANSWER"].ToString().Trim(); ;
                        }
                        else
                        {
                            strSecQtn2 = drSecQtns["ID"].ToString().Trim(); ;
                            strSecAns2 = drSecQtns["ANSWER"].ToString().Trim(); ;
                        }
                        intIndex = 1;
                    }
                }
                //object objChangePass = objRBAC.changePassword(strLoginId, strOldPassword, strNewPassword, strTrialName, strSecQtn1 + "|" + strSecQtn2, strSecAns1 + "|" + strSecAns2);
                lblnChangePassword = objLogin.ChangeEproPassword(strTrialName, strLoginId, strOldPassword, strNewPassword, strSecQtn1 , strSecAns1 ,strSecQtn2, strSecAns2);
                strErrorMsg = "";
                //if (objChangePass.ToString() == "1")
                if (lblnChangePassword)
                {
                    strChngPwdMsg = "Password changed successfully.";
                    return true;
                }
                else
                {
                    strChngPwdMsg = "Wrong Old Password, Password couldn't be changed.";
                    return false;
                }
                
            }
            catch (Exception exp)
            {
                AccLogHandler.LogMessage(strTrialName, exp.Message);
                strErrorMsg = exp.Message;
                return false;
            }
        }
        # endregion

        # region Reset Epro Password
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strLoginId"></param>
        /// <param name="strSecQtn1"></param>
        /// <param name="strSecQtn2"></param>
        /// <param name="strSecAns1"></param>
        /// <param name="strSecAns2"></param>
        /// <param name="strErrorMsg"></param>
        /// <param name="strResetPwdMsg"></param>
        /// <returns></returns>
        public bool ResetEproPassword(string strTrialName, string strLoginId, string strSecQtn1, string strSecQtn2, string strSecAns1, string strSecAns2, ref string strErrorMsg, out string strResetPwdMsg)
        {
            strResetPwdMsg = string.Empty;
            string lstrSendMail = string.Empty;
            bool lblnPassResetStatus = true;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrQuery = string.Empty;
            string lstrEmailId = string.Empty;
           
            try
            {
                lstrQuery = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginId.ToString() + "' AND SEQQTNID = '" + strSecQtn1.Trim() + "' AND SEQQTNID2 ='" + strSecQtn2.Trim() + "' AND SEQANS = '" + strSecAns1.Trim() + "'  AND SEQANS2 ='" + strSecAns2.Trim() + "'";
                string strCount = "";
                strCount = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));  
                if (strCount == "0")
                {
                    strResetPwdMsg = "The Answers Provided do not match";
                    return false;
                }

                StringBuilder builder = new StringBuilder();
                Random random = new Random();
                char ch;
                for (int i = 0; i < 3; i++)
                {
                    ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                    builder.Append(ch);
                }
                for (int i = 0; i < 1; i++)
                {
                    builder.Append(Convert.ToInt32(random.Next(9)).ToString());
                }
                for (int i = 0; i < 3; i++)
                {
                    ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * random.NextDouble() + 65)));
                    builder.Append(ch);
                }
                for (int i = 0; i < 1; i++)
                {
                    builder.Append(Convert.ToInt32(random.Next(9)).ToString());
                }

                Login objLogin = new Login();
                lblnPassResetStatus = objLogin.EproResetPassword(strTrialName, strLoginId, builder.ToString());
                if (!lblnPassResetStatus)
                {
                    strResetPwdMsg = "Reset password failed.";
                    return false;
                }
                //LogManager.WriteLog(builder.ToString());

                lstrQuery = "SELECT EMAILID FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginId.ToString() + "' AND SEQQTNID = '" + strSecQtn1.Trim() + "' AND SEQQTNID2 ='" + strSecQtn2.Trim() + "' AND SEQANS = '" + strSecAns1.Trim() + "' AND SEQANS2 = '" + strSecAns2.Trim() + "'";
              
                lstrEmailId = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
               // WriteLogMessage(lstrQuery);
                if (lstrEmailId != "")
                {
                    SMTPNotify objSMTPNotify = new SMTPNotify();
                    //string strSubject = "Your password for the trial <b>" + strTrialName + "</b> has been reset to <b>" + builder.ToString() + "</b>";
                    //string strMsgBody = "Trial " + strTrialName + " password reset";
                    string strMsgBody = "Your password for the trial <b>" + strTrialName + "</b> has been reset to <b>" + builder.ToString() + "</b>";
                    string strSubject = "Trial " + strTrialName + " password reset";
                    lstrSendMail = objSMTPNotify.SendSMTPNotify(lstrEmailId, strMsgBody, strSubject);
                }
                
                strErrorMsg = "";
                strResetPwdMsg = "Password reset successful";
                return true;
            }
            catch (Exception exp)
            {
                AccLogHandler.LogMessage(strTrialName, exp.Message);
                strErrorMsg = exp.Message;
                return false;
            }
        }
        # endregion
       
        #region Get Secret Questions for Epro User
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strLoginId"></param>
        /// <param name="strErrorMsg"></param>
        /// <param name="strSecQtn1"></param>
        /// <param name="strSecQtn2"></param>
        /// <returns></returns>
        public bool GetEproSecQtnsForUser(string strTrialName, string strLoginId, string strFromPage, ref string strErrorMsg, out DataTable dtSecQtnsUser)
        {
            dtSecQtnsUser = new DataTable();
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string lstrQuery = string.Empty;
            string lstrSecretQuestion = string.Empty;
            string lstrSecretQuestion2 = string.Empty;
            string lstrSecretAnswer = string.Empty;
            string lstrSecretAnswer2 = string.Empty;
            try
            {
               
                if (strFromPage == "F")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT SEQQTNID || '-' || ISACTIVE || '-' || LOCKED || '-' || SEQANS || '-' || SEQQTNID2 || '-' || SEQANS2  FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginId.ToString() + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT SEQQTNID + '-' + CAST(ISACTIVE AS varchar) + '-' + ISNULL(LOCKED,' ') + '-' + SEQANS + '-' + SEQQTNID2 + '-' + SEQANS2 FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginId.ToString() + "'";
                }
                else
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = " SELECT SEQQTNID || '-' || ISACTIVE || '-' || LOCKED || '-' || SEQQTNID2 FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginId.ToString() + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = " SELECT SEQQTNID + '-' + CAST(ISACTIVE AS varchar) + '-' + ISNULL(LOCKED,' ') + '-' + SEQQTNID2 FROM EPRO_CTUSER WHERE LOGINID = '" + strLoginId.ToString() + "'";
                }
                string strResult = "";                
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(lstrQuery));
                if (strResult == "")
                {
                    strErrorMsg = "Invalid User";
                    return false;
                }
                string[] arrResult = strResult.Split('-');             
                if (arrResult[1].ToString() == "0" && arrResult[2].ToString() == "1")
                {                   
                    if (strFromPage == "F")
                    {
                        lstrSecretQuestion = Convert.ToString(arrResult[0]).Trim();
                        lstrSecretQuestion2 = Convert.ToString(arrResult[4]).Trim();
                        lstrSecretAnswer = Convert.ToString(arrResult[3]).Trim();
                        lstrSecretAnswer2 = Convert.ToString(arrResult[5]).Trim();  
                    }
                    else
                    {
                        lstrSecretQuestion = Convert.ToString(arrResult[0]).Trim();
                        lstrSecretQuestion2 = Convert.ToString(arrResult[3]).Trim();
                    }
                }
                else if (arrResult[1].ToString() == "1")
                {                  
                    if (strFromPage == "F")
                    {
                        lstrSecretQuestion = Convert.ToString(arrResult[0]).Trim();
                        lstrSecretQuestion2 = Convert.ToString(arrResult[4]).Trim();
                        lstrSecretAnswer = Convert.ToString(arrResult[3]).Trim();
                        lstrSecretAnswer2 = Convert.ToString(arrResult[5]).Trim();  
                    }
                    else
                    {
                        lstrSecretQuestion = Convert.ToString(arrResult[0]).Trim();
                        lstrSecretQuestion2 = Convert.ToString(arrResult[3]).Trim();
                    }
                }
                else
                {
                    strErrorMsg = "User Suspended/Deleted";
                    return false;
                }
              
                DataTable dtSecQtn1 = new DataTable();
                DataTable dtSecQtn2 = new DataTable();
                dtSecQtnsUser.Columns.Add("ID");
                dtSecQtnsUser.Columns.Add("QUESTION");
                dtSecQtnsUser.Columns.Add("ANSWER");

                bool blnGetAllUserQtns = GetEproSecQtns(strTrialName, ref strErrorMsg, out dtSecQtn1, out dtSecQtn2);

                foreach (DataRow drSecQtns in dtSecQtn1.Rows)
                {
                    if (lstrSecretQuestion.Trim() == drSecQtns["ID"].ToString().Trim())
                    {
                        DataRow dr = dtSecQtnsUser.NewRow();
                        dr["ID"] = drSecQtns["ID"].ToString().Trim();
                        dr["QUESTION"] = drSecQtns["QUESTION"].ToString().Trim();
                        if (strFromPage == "F")
                        {
                            dr["ANSWER"] = lstrSecretAnswer.Trim();
                        }
                        dtSecQtnsUser.Rows.Add(dr);
                    }
                }
                foreach (DataRow drSecQtns in dtSecQtn2.Rows)
                {
                    if (lstrSecretQuestion2.Trim() == drSecQtns["ID"].ToString().Trim())
                    {
                        DataRow dr = dtSecQtnsUser.NewRow();
                        dr["ID"] = drSecQtns["ID"].ToString().Trim();
                        dr["QUESTION"] = drSecQtns["QUESTION"].ToString().Trim();
                        if (strFromPage == "F")
                        {
                            dr["ANSWER"] = lstrSecretAnswer2.Trim();
                        }
                        dtSecQtnsUser.Rows.Add(dr);
                    }
                }
                return true;
            }
            catch (Exception exp)
            {
                AccLogHandler.LogMessage(strTrialName, exp.Message);
                strErrorMsg = exp.Message;
                return false;
            }
        }
        #endregion

        #region Get EPRO secret questions
        public bool GetEproSecQtns(string strTrialName, ref string strErrorMsg, out DataTable dtSecQtns1, out DataTable dtSecQtns2)
        {
            dtSecQtns1 = new DataTable();
            dtSecQtns2 = new DataTable();
            try
            {
                string strDirPath = System.Reflection.Assembly.GetExecutingAssembly().CodeBase.ToString();
                strDirPath = strDirPath.Replace("/", @"\");
                strDirPath = strDirPath.Remove(strDirPath.LastIndexOf(@"\"));
                strDirPath = strDirPath.Remove(strDirPath.LastIndexOf(@"\"));
                //strDirPath = strDirPath.Remove(strDirPath.LastIndexOf(@"\"));
                strDirPath = strDirPath + "\\TrialConfigFiles";
                string strXMLFile = strTrialName + ".Config";
                if (!System.IO.File.Exists(strDirPath + "\\" + strXMLFile))
                {
                    strXMLFile = "Default.Config";
                }

                XmlDocument xmlConfigFile = new XmlDocument();
                xmlConfigFile.Load(strDirPath + "\\" + strXMLFile);
                XmlNodeList xmlnodeSecretQuestion1 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem1");
                XmlNodeList xmlnodeSecretQuestion2 = xmlConfigFile.GetElementsByTagName("ForgotPasswordItem2");

                dtSecQtns1.Columns.Add("ID");
                dtSecQtns1.Columns.Add("QUESTION");
                dtSecQtns2.Columns.Add("ID");
                dtSecQtns2.Columns.Add("QUESTION");

                foreach (XmlNode xn in xmlnodeSecretQuestion1)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    DataRow drSecQtn = dtSecQtns1.NewRow();
                    drSecQtn["ID"] = Convert.ToString(arrTest[0]);
                    drSecQtn["QUESTION"] = Convert.ToString(arrTest[1]);
                    dtSecQtns1.Rows.Add(drSecQtn);
                }
                foreach (XmlNode xn in xmlnodeSecretQuestion2)
                {
                    string[] arrTest = xn.InnerText.Split('.');
                    DataRow drSecQtn = dtSecQtns2.NewRow();
                    drSecQtn["ID"] = Convert.ToString(arrTest[0]);
                    drSecQtn["QUESTION"] = Convert.ToString(arrTest[1]);
                    dtSecQtns2.Rows.Add(drSecQtn);
                }

                return true;
            }
            catch (Exception exp)
            {
                LogManager.WriteErrorLog(exp);
                strErrorMsg = exp.Message;
                return false;
            }

        }
        #endregion

        #region Private Methods

        private string[] ParseComObject(Object objFields)
        {
            string[] strObjFields = null;
            try
            {
                Object[] input = (Object[])objFields;
                strObjFields = new string[input.Length];
                for (int i = 0; i < input.Length; i++)
                {
                    strObjFields[i] = input[i].ToString();
                }
                return strObjFields;
            }
            catch (Exception ex)
            {
                LogManager.WriteErrorLog(ex);
                return strObjFields;
            }
        }

        private string GetSiteListForUser(string pstrTrialName, string strLoginID)
        {
            DataTable dtSiteList = new DataTable();
            string strSQL =string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strSQL = "SELECT SITEID FROM CTUSERSITE WHERE LOGINID = '" + strLoginID + "'";
                string strSiteIDs = string.Empty;
                dtSiteList = objDBHelper.FillDataTable(strSQL);
                if (dtSiteList.Rows.Count > 0)
                {
                    foreach (DataRow drow in dtSiteList.Rows)
                        strSiteIDs += drow["SITEID"].ToString() + ",";
                    strSiteIDs = strSiteIDs.TrimEnd(',');
                }
                if (strSiteIDs == "-10000")
                    strSiteIDs = "";
                objDBHelper = null;
                return strSiteIDs;
            }
            catch (Exception ex)
            {
                objDBHelper = null;
                throw ex;
            }
        }

        #endregion

        # region GetEproPatientList
        /// <summary>
        /// Gets all epro patient list
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetEproPatientList(string strTrialName, string strLoginID, string strFilter, ref DataTable dtTable, ref string strErrorMsg)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string strEproConnection = string.Empty;
            string strSite = string.Empty;
            DataTable dtSite = new DataTable();
            string strQry = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            DBHelper objEPRODBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            try
            {

                string strSiteIDs = GetSiteListForUser(strTrialName, strLoginID);
                if (!strSiteIDs.Equals(""))
                    strFilter += " EP.SITEID IN(" + strSiteIDs + ") ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQry = "SELECT EP.PATIENTID, EP.FIRSTNAME , EP.LASTNAME , " +
                               "EP.ADDRESS , EP.CITY  ,EP.STATE , EP.ZIP, " +
                               "EP.MOBILE, EP.SSN, to_char(EP.SITEID) AS SITENAME, EP.STATUS, to_number(EP.MOBILE) as MobileNumber, to_number(EP.SSN) as SSNNumber FROM EPRO_PATIENT EP WHERE " + strFilter;
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQry = "SELECT EP.PATIENTID, EP.FIRSTNAME , EP.LASTNAME , " +
                               "EP.ADDRESS , EP.CITY  ,EP.STATE , EP.ZIP, " +
                               "EP.MOBILE, EP.SSN, CAST(EP.SITEID AS Varchar(Max)) AS SITENAME, EP.STATUS, CAST(EP.MOBILE AS NUMERIC) as MobileNumber, CAST(EP.SSN AS NUMERIC) as SSNNumber FROM EPRO_PATIENT EP WHERE " + strFilter;
                dtTable = objEPRODBHelper.FillDataTable(strQry);

                strQuery = "SELECT S.SITEID AS SITENAME, S.SITEIDENTIFIER FROM SITE S ";
                if (!strSiteIDs.Equals(""))
                    strQuery  = strQuery + " WHERE S.SITEID IN(" + strSiteIDs + ") ";
                dtSite = objDBHelper.FillDataTable(strQuery);

                foreach (DataRow drowFirst in dtTable.Rows) // Loop over the rows.
                {
                    strSite = drowFirst["SITENAME"].ToString().Trim();
                    foreach (DataRow drowSecond in dtSite.Rows) // Loop over the items.
                    {
                        if (strSite == Convert.ToString(drowSecond["SITENAME"].ToString().Trim()))
                        {
                            drowFirst["SITENAME"] = Convert.ToString(drowSecond["SITEIDENTIFIER"].ToString().Trim());
                        }
                    }
                }
                dtTable.AcceptChanges();

                strQry = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }

        /// <summary>
        /// Gets all epro patient list
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetEproPatientList(string strTrialName, string strLoginID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, ref DataTable dtTable, ref string strErrorMsg)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string strEproConnection = string.Empty;
            string strSite = string.Empty;
            DataTable dtSite = new DataTable();
            string strQry = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            DBHelper objEPRODBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            try
            {

                string strSiteIDs = GetSiteListForUser(strTrialName, strLoginID);
                if (!strSiteIDs.Equals(""))
                    pstrAdditionalWhereCondition += " AND EP.SITEID IN(" + strSiteIDs + ") ";
                
                strQry = "SELECT PATIENTID, FIRSTNAME, LASTNAME, ADDRESS, CITY, STATE, STATUS, MOBILE, SSN, SITENAME, MobileNumber, SSNNumber, RANK FROM ";
                strQry = strQry + "(SELECT EP.PATIENTID, EP.FIRSTNAME , EP.LASTNAME , ";
                strQry = strQry + " EP.ADDRESS , EP.CITY  ,EP.STATE , EP.ZIP, EP.STATUS, EP.MOBILE, EP.SSN, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQry = strQry + " to_char(EP.SITEID) AS SITENAME, to_number(EP.MOBILE) as MobileNumber, EP.SSN as SSNNumber ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQry = strQry + " CAST(EP.SITEID AS Varchar(Max)) AS SITENAME, CAST(EP.MOBILE AS NUMERIC) as MobileNumber, EP.SSN as SSNNumber ";
                strQry = strQry + ", row_number() over(Order BY " + pstrSortExpression + ") as Rank FROM EPRO_PATIENT EP WHERE  " + pstrAdditionalWhereCondition + " 1 = 1) A ";
                strQry = strQry + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                strQry = strQry + " Order By Rank ASC ";

                dtTable = objEPRODBHelper.FillDataTable(strQry);

                strQuery = "SELECT S.SITEID AS SITENAME, S.SITEIDENTIFIER FROM SITE S ";
                if (!strSiteIDs.Equals(""))
                    strQuery = strQuery + " WHERE S.SITEID IN(" + strSiteIDs + ") ";
                dtSite = objDBHelper.FillDataTable(strQuery);

                foreach (DataRow drowFirst in dtTable.Rows) // Loop over the rows.
                {
                    strSite = drowFirst["SITENAME"].ToString().Trim();
                    foreach (DataRow drowSecond in dtSite.Rows) // Loop over the items.
                    {
                        if (strSite == Convert.ToString(drowSecond["SITENAME"].ToString().Trim()))
                        {
                            drowFirst["SITENAME"] = Convert.ToString(drowSecond["SITEIDENTIFIER"].ToString().Trim());
                        }
                    }
                }
                dtTable.AcceptChanges();

                strQry = "SELECT COUNT(*) FROM EPRO_PATIENT EP WHERE " + pstrAdditionalWhereCondition + " 1 = 1";
                intTotalRecords = Convert.ToInt32(objEPRODBHelper.ExecuteScalar(strQry));
                strQry = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }

        # endregion

        # region UpdateEProPatientStatus
        /// <summary>
        /// Update EPro Patient Status
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool UpdateEProPatientStatus(string strTrialName, int patientID, int status, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string lstrQuery = string.Empty;
            DBHelper objEPRODBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            try
            {
                lstrQuery = "UPDATE EPRO_PATIENT SET STATUS = " + status + " where patientID = " + patientID;
                lintExecuteResult = objEPRODBHelper.ExecuteNonQuery(lstrQuery);
                lstrQuery = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetEproUserList
        /// <summary>
        /// Gets all epro user list
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetEproUserList(string strTrialName, string strLoginID, string strFilter, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string strQry = string.Empty;
            try
            {

                string strSiteIDs = GetSiteListForUser(strTrialName, strLoginID);
                if (!strSiteIDs.Equals(""))
                    strFilter += " S.SITEID IN(" + strSiteIDs + ") AND ";

                strQry = "SELECT EP.LOGINID, EP.FIRSTNAME , EP.LASTNAME , " +
                                "EP.EMAILID , EP.TIMEZONE  ,S.SITEIDENTIFIER SITENAME, EP.ISACTIVE " +
                                "FROM EPRO_CTUSER EP, CRFDATA CD,  SITE S WHERE " + strFilter + " " +
                                "CD.SITEID = S.SITEID AND EP.CRFOBJECTID = CD.CRFOBJECTID";
                dtTable = objDBHelper.FillDataTable(strQry);
                strQry = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        public bool GetEproUserEmailList(string strTrialName, string strLoginID, string strFilter, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            string strQry = string.Empty;
            try
            {

                strQry = "SELECT LOGINID, FIRSTNAME, LASTNAME, EMAILID, TIMEZONE FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL ";
                if (strFilter != string.Empty)
                    strQry = strQry + " AND " + strFilter;
                dtTable = objDBHelper.FillDataTable(strQry);
                strQry = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }


        /// <summary>
        /// Gets all epro user list
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetEproUserList(string strTrialName, string strLoginID, string pstrAdditionalWhereCondition, string pstrSortExpression, int pintStartNum, int pintEndNum, ref int intTotalRecords, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            StringBuilder lstrQry = new StringBuilder();
            try
            {
                lstrQry.Length = 0;
                string strSiteIDs = GetSiteListForUser(strTrialName, strLoginID);
                if (!strSiteIDs.Equals(""))
                    pstrAdditionalWhereCondition += " S.SITEID IN(" + strSiteIDs + ") AND ";
                lstrQry.Append("SELECT LOGINID, FIRSTNAME, LASTNAME, EMAILID, TIMEZONE, SITENAME, ISACTIVE, Rank FROM ");
                lstrQry.Append("(SELECT EP.LOGINID, EP.FIRSTNAME, EP.LASTNAME, EP.EMAILID, EP.TIMEZONE, S.SITEIDENTIFIER SITENAME, EP.ISACTIVE, row_number() over(Order BY " + pstrSortExpression + ") as Rank ");
                lstrQry.Append("FROM EPRO_CTUSER EP, CRFDATA CD,  SITE S WHERE ");
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    lstrQry.Append(pstrAdditionalWhereCondition);
                }
                lstrQry.Append(" CD.SITEID = S.SITEID AND EP.CRFOBJECTID = CD.CRFOBJECTID) A ");
                lstrQry.Append(" WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum);
                lstrQry.Append(" Order By Rank ASC ");
                dtTable = objDBHelper.FillDataTable(lstrQry.ToString());
                lstrQry.Length = 0;
                lstrQry.Append("SELECT COUNT(EP.LOGINID) FROM EPRO_CTUSER EP, CRFDATA CD,  SITE S WHERE ");
                if (pstrAdditionalWhereCondition.Length > 0)
                {
                    lstrQry.Append(pstrAdditionalWhereCondition);
                }
                lstrQry.Append(" CD.SITEID = S.SITEID AND EP.CRFOBJECTID = CD.CRFOBJECTID ");
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQry.ToString()));
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }

        
        # endregion

        # region UpdateEProUserStatus
        /// <summary>
        /// Update EPro User Status
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool UpdateEProUserStatus(string strTrialName, string strLoginID, int status, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = "UPDATE EPRO_CTUSER SET ISACTIVE = " + status + " WHERE LOGINID = '" + strLoginID + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                strQuery = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetEproPatientDetailsForPatientID
        /// <summary>
        /// Get ePRO patient details for given patientID
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strPatientID"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetEproPatientDetailsForPatientID(string strTrialName, string strPatientID, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strQry = string.Empty;
            string strConnection = string.Empty;
            string strEproConnection = string.Empty;
            string strSite = string.Empty;
            DataTable dtSite = new DataTable();
            DBHelper objDBHelper = new DBHelper(strTrialName);
            DBHelper objEproDBHelper = new DBHelper(strTrialName,SchemaName.EPRO);
            try
            {

                strQry = "SELECT EP.FIRSTNAME , EP.LASTNAME , EP.SURNAME,  " +
                                "EP.ADDRESS ,EP.ALTERNATEADDRESS, EP.CITY  ,EP.STATE , EP.ZIP, EP.EMAILID, " +
                                "EP.MOBILE, EP.HOMEPHONE, EP.WORKPHONE, EP.SSN, EP.MARRITALSTATUS," +
                                "EP.GENDER, ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQry = strQry + "to_char(EP.SITEID) ";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQry = strQry + "CAST(EP.SITEID AS varchar) ";
                
                strQry = strQry + " SITENAME, EP.PREFFEREDMSGPHONE, EP.DOB FROM EPRO_PATIENT EP " +
                                "WHERE EP.PATIENTID = " + strPatientID;// +" AND " +
                             //   "EP.SITEID = S.SITEID";
                dtTable = objEproDBHelper.FillDataTable(strQry);

               strQuery = "SELECT SITEID AS SITENAME, SITEIDENTIFIER FROM SITE";
               dtSite = objDBHelper.FillDataTable(strQuery);
               foreach (DataRow drowFirst in dtTable.Rows) // Loop over the rows.
               {
                   strSite = drowFirst["SITENAME"].ToString().Trim();
                   foreach (DataRow drowSecond in dtSite.Rows) // Loop over the items.
                   {
                       if (strSite == Convert.ToString(drowSecond["SITENAME"].ToString().Trim()))
                       {
                           drowFirst["SITENAME"] = Convert.ToString(drowSecond["SITEIDENTIFIER"].ToString().Trim());
                       }
                   }
               }
               dtTable.AcceptChanges();

               strQry = "";
               strErrorMsg = "";
               return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetSectionList
        /// <summary>
        /// Gets section's from sectionlist
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetSectionList(string strTrialName, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {

                strQuery = "SELECT SECTIONID AS SECTION_ID,SECTIONNAME AS SECTION_NAME FROM ALLSECTIONLIST WHERE SECTIONID NOT IN " +
                           "(SELECT SECTION_ID FROM EPRO_SECTION WHERE DELSTATUS <> 'Y') AND SECTIONID <> 0 ORDER BY SECTIONID ASC";

                dtTable = objDBHelper.FillDataTable(strQuery);

                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }

        public bool GetNonHiddenSectionList(string strTrialName, ref DataTable dtTable, ref string strErrorMsg)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string lstrVersionID = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                strQuery = "SELECT SECTIONID AS SECTION_ID,SECTIONNAME AS SECTION_NAME FROM ALLSECTIONLIST WHERE SECTIONID NOT IN " +
                           "(SELECT SECTION_ID FROM EPRO_SECTION WHERE DELSTATUS <> 'Y') AND SECTIONID <> 0 AND HIDDEN = 0 AND ALLSECTIONLIST.VERSIONID = "+lstrVersionID+" ORDER BY SECTIONID ASC";

                dtTable = objDBHelper.FillDataTable(strQuery);

                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetEProSectionList
        /// <summary>
        /// Gets section's from EPRO_SECTION
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetEProSectionList(string strTrialName, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string lstrVersionID = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                lstrVersionID = Convert.ToString(objDBHelper.ExecuteScalar("SELECT VERSIONID FROM DEPLOYEDFORMDTLS"));
                strQuery = "SELECT ES.SECTION_ID,S.SECTIONNAME AS SECTION_NAME FROM EPRO_SECTION ES, ALLSECTIONLIST S WHERE ES.SECTION_ID = S.SECTIONID AND  ES.DELSTATUS <> 'Y' AND S.VERSIONID = " + lstrVersionID + " ORDER BY SECTION_ID ASC";
                dtTable = objDBHelper.FillDataTable(strQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region CheckAlreadyExist
        /// <summary>
        /// To check if section already exist
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="intSectionID"></param>
        /// <param name="strCount"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool CheckAlreadyExist(string strTrialName, int intSectionID, ref string strCount, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = "SELECT COUNT(*) FROM EPRO_SECTION WHERE SECTION_ID = " + intSectionID;
                strCount = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region UpdateEproSection
        /// <summary>
        /// To check if section already exist
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="intSectionID"></param>
        /// <param name="strFlag"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool UpdateEproSection(string strTrialName, int intSectionID, string strFlag, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                if (strFlag == "1")
                    strQuery = "UPDATE EPRO_SECTION SET DELSTATUS = 'N' WHERE SECTION_ID = " + intSectionID;
                else if (strFlag == "2")
                    strQuery = "INSERT INTO EPRO_SECTION VALUES(" + intSectionID + ",'N')";
                else if (strFlag == "3")
                    strQuery = "UPDATE EPRO_SECTION SET DELSTATUS = 'Y'"; // WHERE SECTION_ID = " + intSectionID;

                lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);

                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        #region Get Section Status
        public bool GetSectionStatus(string strTrialName, string strCrfObjectId, string strSectionId, string strVisitId, ref string strErrorMsg, out string strSectionStatus)
        {
            strSectionStatus = "";
            string strQuery = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery = "SELECT GETSECTIONSTATUS(" + strCrfObjectId + ", " + strVisitId + ", " + strSectionId + ") FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery = "SELECT GETSECTIONSTATUS(" + strCrfObjectId + ", " + strVisitId + ", " + strSectionId + ")";
                strSectionStatus = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                if (strSectionStatus == "")
                {
                    return false;
                }
                return true;
            }
            catch (Exception exp)
            {
                AccLogHandler.LogMessage(strTrialName, exp.Message);
                strErrorMsg = exp.Message.ToString();
                return false;
            }
        }
        #endregion

        #region AutditTrail
        public bool UpdateVFAudit(string strTrialName, string CRFObjectID, string VisitID, string SectionID, string strDeviceType, string strLoginID, DataTable dtTable, ref string strErrorMsg)
        {
            //LogManager.WriteLog("UpdateVFAudit " + dtTable.Rows.Count);
            int lintExecuteResult = 0;
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string strSectionID, strFieldID, strFieldName, strFieldVal, strFieldIDWithSectionID = "";
            DataTable dtFieldDet = new DataTable();
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                /*if (dtTable = null || dtTable.Rows.Count == 0)
                {
                    strErrorMsg = "No data found.";
                    return false;
                }*/

                foreach (DataRow auditRow in dtTable.Rows)
                {
                    //secionid instead of sectionid (spelling mistake)
                    //MRROWID HAS TO BE SENT FROM EPRO
                    strSectionID = auditRow["secionid"].ToString().Trim();
                    strFieldIDWithSectionID = auditRow["fieldid"].ToString().Trim();
                    strFieldID = strFieldIDWithSectionID.Remove(0, strSectionID.Length);
                    strFieldName = auditRow["fieldname"].ToString().Trim();
                    strFieldVal = auditRow["fieldvalue"].ToString().Trim();
                    //LogManager.WriteLog("Fieldval : " + strFieldVal);
                    if (!strFieldVal.Equals(""))
                    {
                        string strSQL = "SELECT FIELDLABEL AS FIELD_LABEL,CODELIST FROM ALLFIELDLIST WHERE SECTIONID = " + strSectionID + " AND FIELDID =" + strFieldIDWithSectionID;
                        dtFieldDet = objDBHelper.FillDataTable(strSQL);
                        //LogManager.WriteLog("strSQL : " + strSQL);
                        if (dtFieldDet.Rows.Count == 1)
                        {
                            //Putting entries in crfvisitfields
                            strSQL = "INSERT INTO CRFVISITFIELDS (CRFOBJECTID,VISITID,SECTIONID,FIELDID," +
                                            "STATUS,CODELISTNAME,ROW_ID) VALUES (" +
                                            CRFObjectID + "," +
                                            VisitID + "," +
                                            strSectionID + "," +
                                            strFieldID + "," +
                                            "'U'," +
                                            "'" + dtFieldDet.Rows[0]["CODELIST"].ToString().Trim() + "'," +
                                            0 + ")";

                           // LogManager.WriteLog(strSQL);
                            lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);

                            string strCurrDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM/dd/yyyy HH:mm:ss");

                            //putting entries in crfaudittrails
                            strSQL = "INSERT INTO CRFAUDITTRAILS (TIMESTAMP,CRFOBJECTID, VISITID,SECTIONID,FIELDID," +
                                     "VERSIONID,VALUE,DESCRIPTION,COMMENTS ,LOGINID,ACTIONTYPE,DEVICETYPE,OLDVALUE,MR_ROWID) VALUES (" ;
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strSQL = strSQL + "to_date('" + strCurrDateTime + "','MM-DD-YYYY HH24:MI:SS'),";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strSQL = strSQL + "CONVERT(DATETIME,'" + strCurrDateTime + "',110),";
                            strSQL = strSQL + CRFObjectID + "," +
                                VisitID + "," +
                                SectionID + "," +
                                strFieldID + "," +
                                "1,";
                                     //"'" + strFieldVal + "'," +
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strSQL = strSQL + "Getdecodevalue(" + CRFObjectID + ", " + VisitID + ", " + SectionID + ", " + strFieldID + ", '" + strFieldVal + "'),";
                            else if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strSQL = strSQL + "dbo.Getdecodevalue(" + CRFObjectID + ", " + VisitID + ", " + SectionID + ", " + strFieldID + ", '" + strFieldVal + "'),";
                            strSQL = strSQL + "'Submitted'," +
                             "''," +
                             "'" + strLoginID + "'," +
                             "'A'," +
                             "'" + strDeviceType + "'," +
                             "''," +
                             "'0')";

                            //LogManager.WriteLog(strSQL);
                            lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);
                          
                        }
                        dtFieldDet.Rows.Clear();
                    }
                }
                dtFieldDet.Dispose();
                dtFieldDet = null;
                strQuery = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                dtFieldDet.Dispose();
                dtFieldDet = null;
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }

        #endregion

        # region GetAllePROVisitInfo
        /// <summary>
        /// Gets All ePRO visit information
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="CRFObjectID"</param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetAllePROVisitInfo(string strTrialName, int CRFObjectID, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = " SELECT CRFV.VISITID, CRFV.VISITNAME, CRFV.NUMDAYSFROMENROLLMENT, CRFVS.SECTIONID, CRFVS.SECTIONNAME,CRFVS.STATUS "+
                           " SECTIONSTATUS ,CD.ENROLLMENTDATE,CD.SCREENINGDATE, CRFVS.SECTIONLABEL  FROM CRFVISITS CRFV, CRFVISITSECTIONS CRFVS , EPRO_SECTION ES, CRFDATA CD WHERE " +
                           " CRFV.CRFOBJECTID = "+ CRFObjectID +" AND "+
                           " CRFV.CRFOBJECTID = CRFVS.CRFOBJECTID AND "+
                           " CRFV.VISITID = CRFVS.VISITID AND "+
                           " CRFV.CRFOBJECTID = CD.CRFOBJECTID AND " +
                           " CRFVS.CRFOBJECTID = CD.CRFOBJECTID AND " +
                           " ES.SECTION_ID = CRFVS.SECTIONID AND ES.DELSTATUS='N'" +
                           " ORDER BY CRFV.VISITORDER";
                dtTable = objDBHelper.FillDataTable(strQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetAllPatientSummaryReports
        /// <summary>
        /// Gets All Patient Summary Reports
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetAllPatientSummaryReports(string strTrialName, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = " SELECT A.REPORTID, C.REPORTDEFNID, C.REPORTDEFNNAME, C.RPTFILENAME, B.REPORTNAME FROM REPORTSCHEDULEINFOROLES A, " +
                           " REPORTSCHEDULESINFO B, REPORTDEFINITIONS C WHERE A.ROLEID = 11 AND A.REPORTID = B.REPORTID AND B.REPORTDEFNID = C.REPORTDEFNID";
                dtTable = objDBHelper.FillDataTable(strQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        #region Log Non CRF Message
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strTrialName">Trial Name</param>
        /// <param name="strLoginId">Login ID</param>
        /// <param name="strTimeStamp">Time Stamp</param>
        /// <param name="strEventType">Event Type  e.g "Login"</param>
        /// <param name="strCmptName">Component Name e.g "Administration"</param>
        /// <param name="strIdentityId">Identity Id user "N/A"</param>
        /// <param name="strLogMsg">Log Message e.g "User has logged out"</param>
        /// <param name="strMsgType">Message Type e.g "S"</param>
        /// <param name="strErrorMsg">Reference string for Error Message from the method</param>
        /// <returns></returns>
        public bool LogNonCRFMsg(string strTrialName, string strLoginId, string strTimeStamp, string strEventType, string strCmptName, string strIdentityId, string strLogMsg, string strMsgType, ref string strErrorMsg)
        {
            EventNotifier objEventNotifier = new EventNotifier();
            try
            {
                //CaptureLogMsgRCW.LogMessageClass objMsg = new CaptureLogMsgRCW.LogMessageClass();
                objEventNotifier.LogNonCRFMessage(strTrialName, strCmptName, strMsgType, strLoginId, strTimeStamp, strEventType, strIdentityId, strLogMsg, QueueName.LogQueue);
                return true;
            }
            catch (Exception exp)
            {
                AccLogHandler.LogMessage(strTrialName, exp.Message);
                strErrorMsg = exp.Message;
                return false;

            }
        }
        #endregion Log Non CRF Message

        #region Send Email Message
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strEmailId">Email Id</param>
        /// <param name="strMsgSubject">Message Subject</param>
        /// <param name="strMsgBody">Message Body</param>
        /// <param name="strErrorMsg">Reference string for Error Message from the method</param>
        /// <returns></returns>
        public bool SendMailMessage(string strEmailId, string strMsgSubject, string strMsgBody, ref string strErrorMsg)
        {
            string lstrSendMail = string.Empty;
            SMTPNotify objSMTPNotify = new SMTPNotify();
            try
            {
                lstrSendMail = objSMTPNotify.SendSMTPNotify(strEmailId, strMsgBody, strMsgSubject);
                objSMTPNotify = null;
                return true;
            }
            catch (Exception exp)
            {
                objSMTPNotify = null;
                strErrorMsg = exp.Message;
                return false;
            }
        }
        #endregion Send Email Message

        #region Delete CRF Data
        /// <summary>
        /// Deleting CRF data for a particular section
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strCRFObjectID"></param>
        /// <param name="strVisitID"></param>
        /// <param name="strSectionID"></param>
        /// <param name="strSectionName"></param>
        /// <param name="strMRETableName"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool DeleteFormData(string strTrialName, string strCRFObjectID, string strVisitID, string strSectionID, string strSectionName, string strMRETableName, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strSQL = string.Empty;
            string strConnection = string.Empty;
            string strResult = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {

                //Deleting crfvisitfields entries
                strSQL = "DELETE FROM CRFVISITFIELDS WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "' AND SECTIONID = '" + strSectionID + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);
                //Deleting SRE table entries
                strSQL = "DELETE FROM CRF_" + strSectionName + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);
                //Deleting MRE table entries
                if (strMRETableName != "")
                {
                    strSQL = "DELETE FROM " + strMRETableName + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "'";
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);
                }
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }

        #endregion Delete CRF Data

        #region SaveFormData
        /// <summary>
        /// This method is used to Save the CRF data for both SRE and MRE.
        /// </summary>
        /// <param name="strTrialName">vgvg</param>
        /// <param name="strCRFObjectID"></param>
        /// <param name="strVisitID"></param>
        /// <param name="strSectionID"></param>
        /// <param name="strSectionName"></param>
        /// <param name="dtblTableSRE"></param>
        /// <param name="dtblTableMRE"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool SaveFormData(string strTrialName, string strCRFObjectID, string strVisitID, string strSectionID, string strSectionName, DataTable dtblTableSRE, DataTable dtblTableMRE, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string strTableName, strUpdateString = "";
            string strFieldName = "";
            string strFieldVal = "";
            string strColumns = string.Empty;
            string strResult = string.Empty;
            int intColumnCount;
            int intRowID;
            string strSQL = "";
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                // Saving data for SRE fields - Start

                if (dtblTableSRE.Rows.Count > 0)
                {
                    strTableName = "CRF_" + strSectionName;

                    // To get the FieldName
                    foreach (DataRow drow in dtblTableSRE.Rows)
                    {
                        strFieldName += drow["FIELDNAME"].ToString() + ",";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            // To get the FieldValue
                            strFieldVal += "'" + drow["FIELDVALUE"].ToString().Trim() + "'" + ",";
                            // To get the update string
                            strUpdateString += drow["FIELDNAME"].ToString() + " = '" + drow["FIELDVALUE"].ToString().Trim() + "',";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            // To get the FieldValue
                            if (drow["FIELDVALUE"].ToString().Trim() == null || Convert.ToString(drow["FIELDVALUE"].ToString().Trim()) == string.Empty)
                                strFieldVal += "null,";
                            else
                                strFieldVal += "'" + drow["FIELDVALUE"].ToString().Trim() + "'" + ",";

                            // To get the update string
                            if (drow["FIELDVALUE"].ToString().Trim() == null || Convert.ToString(drow["FIELDVALUE"].ToString().Trim()) == string.Empty)
                                strUpdateString += drow["FIELDNAME"].ToString() + " = null,";
                            else
                                strUpdateString += drow["FIELDNAME"].ToString() + " = '" + drow["FIELDVALUE"].ToString().Trim() + "',";
                        }
                    }

                    strUpdateString = strUpdateString.TrimEnd(',');
                    strFieldVal = strFieldVal.TrimEnd(',');
                    strFieldName = strFieldName.TrimEnd(',');

                    //To check whether the entry already exist
                    strSQL = "SELECT COUNT(*) FROM " + strTableName.ToString().Trim() + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "'";
                    strResult = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                    // Start - Insert or update based on the condition into CRF table (Example : CRF_<TableName>)
                    if (Convert.ToInt32(strResult) <= 0)
                    {
                        strQuery = "INSERT INTO " + strTableName.ToString().Trim() + "(CRFOBJECTID,VISITID," + strFieldName + ")VALUES(" + strCRFObjectID + "," + strVisitID + "," + strFieldVal + ")";
                    }
                    else
                    {
                        strQuery = "UPDATE " + strTableName.ToString().Trim() + " SET " + strUpdateString + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "'";
                    }
                    // End - Insert or update based on the condition into CRF table (Example : CRF_<TableName>)
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);

                    // Start - To insert into CRFVISITFIELDS table
                    strQuery = "";
                    foreach (DataRow drow in dtblTableSRE.Rows)
                    {
                        //To check whether the entry already exist
                        strSQL = "SELECT COUNT(*) FROM CRFVISITFIELDS WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "' AND SECTIONID = '" + strSectionID + "' AND FIELDID = '" + drow["FIELDID"].ToString().Trim() + "' AND ROW_ID = 0";
                        strResult = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                        if (Convert.ToInt32(strResult) <= 0)
                        {
                            strQuery = "INSERT INTO CRFVISITFIELDS (CRFOBJECTID,VISITID,SECTIONID,FIELDID," +
                                             "STATUS,CODELISTNAME,ROW_ID) VALUES (" +
                                             strCRFObjectID + "," +
                                             strVisitID + "," +
                                             strSectionID + "," +
                                             drow["FIELDID"].ToString().Trim() + "," +
                                             "'S'," +
                                             "'" + drow["CODELISTNAME"].ToString().Trim() + "',0)";
                            lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                        }
                    }

                    // End - To insert into CRFVISITFIELDS table
                }
                dtblTableSRE.Rows.Clear();

                // Saving data for SRE fields - End

                //********************************************************************************************

                // Saving data for MRE Fields - Start

                if (dtblTableMRE.Rows.Count == 0)
                    return true;

                strTableName = "";
                strFieldName = "";
                strFieldVal = "";
                strUpdateString = "";

                intColumnCount = dtblTableMRE.Columns.Count;

                for (int i = 2; i < intColumnCount; i++)
                {
                    strFieldName += dtblTableMRE.Columns[i].ColumnName.ToString() + ",";
                }
                strFieldName = strFieldName.TrimEnd(',');

                strTableName = dtblTableMRE.Rows[0]["TABLENAME"].ToString().Trim();
                for (int k = 0; k < dtblTableMRE.Rows.Count; k++)
                {
                    intRowID = Convert.ToInt32(dtblTableMRE.Rows[k][1]);
                    // To get the FieldValue
                    for (int i = 2; i < intColumnCount; i++)
                    {
                        strFieldVal += dtblTableMRE.Rows[k][i].ToString() + ",";
                    }
                    strFieldVal = strFieldVal.TrimEnd(',');

                    // To get the update string
                    for (int j = 2; j < intColumnCount; j++)
                    {
                        strUpdateString += dtblTableMRE.Columns[j].ColumnName.ToString().Trim() + " = " + dtblTableMRE.Rows[k][j].ToString().Trim() + ",";
                    }
                    strUpdateString = strUpdateString.TrimEnd(',');

                    //To check whether the entry already exist
                    strSQL = "SELECT COUNT(*) FROM " + strTableName.ToString().Trim() + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "' AND SECTIONID = " + strSectionID + " AND ROW_ID = " + intRowID;
                    strResult = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                    // Start - Insert or update based on the condition into CRF table (Example : CRF_<TableName>)
                    if (Convert.ToInt32(strResult) <= 0)
                    {
                        strQuery = "INSERT INTO " + strTableName.ToString().Trim() + "(SECTIONID,VISITID,CRFOBJECTID" + strFieldName + ")VALUES(" + strSectionID + "," + strVisitID + "," + strCRFObjectID + "," + strFieldVal + ")";
                    }
                    else
                    {
                        strQuery = "UPDATE " + strTableName.ToString().Trim() + " SET " + strUpdateString + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + " AND SECTIONID = '" + strSectionID + ""; // AND MR_ROWID = " + intRowID;
                    }
                    // End - Insert or update based on the condition into CRF table (Example : CRF_<TableName>)
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                }

                // Start - To insert into CRFVISITFIELDS table
                strQuery = "";

                foreach (DataRow drow in dtblTableMRE.Rows)
                {

                    //To check whether the entry already exist
                    strSQL = "SELECT COUNT(*) FROM CRFVISITFIELDS WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "' AND SECTIONID = '" + strSectionID + "' AND FIELDID = '" + drow["FIELDID"].ToString().Trim() + "' AND ROW_ID =" + drow["ROWID"].ToString().Trim();
                    strResult = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                    if (Convert.ToInt32(strResult) <= 0)
                    {
                        strQuery = "INSERT INTO CRFVISITFIELDS (CRFOBJECTID,VISITID,SECTIONID,FIELDID," +
                                         "STATUS,CODELISTNAME,ROW_ID) VALUES (" +
                                         strCRFObjectID + "," +
                                         strVisitID + "," +
                                         strSectionID + "," +
                                         drow["FIELDID"].ToString().Trim() + "," +
                                         "'U'," +
                                         "'" + drow["CODELISTNAME"].ToString().Trim() + "'," +
                                         drow["ROWID"].ToString().Trim() + ")";
                        lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                    }
                }

                // End - To insert into CRFVISITFIELDS table

                dtblTableMRE.Rows.Clear();
                return true;
                // Saving data for MRE Fields - End

            }
            catch (Exception ex)
            {
                dtblTableSRE.Dispose();
                dtblTableSRE = null;
                dtblTableMRE.Dispose();
                dtblTableMRE = null;
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        #endregion

        #region GetSubmittedSectionData
        /// <summary>
        /// This method is used to get the submitted data for a section for SRE and MRE.
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strCRFObjectID"></param>
        /// <param name="strVisitID"></param>
        /// <param name="strSectionID"></param>
        /// <param name="dtblTableSRE"></param>
        /// <param name="dtblTableMRE"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetSubmittedSectionData(string strTrialName,string strCRFObjectID, string strVisitID, string strSectionID, ref DataTable dtblTableSRE, ref DataTable dtblTableMRE, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string strSectionName = string.Empty;
            string strMRETableName = string.Empty;
            string strResult = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = "SELECT SECTIONNAME FROM ALLSECTIONLIST WHERE SECTIONID =" + strSectionID;
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                strSectionName = strResult;
                strQuery = "";
                // Form the query to get the SRE details
                strQuery = "SELECT * FROM CRF_" + strSectionName.ToString().Trim() + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "'";

                // Execute the query and get the return value as DataTable for SRE
                dtblTableSRE = objDBHelper.FillDataTable(strQuery);
                // For MRE
                // Get MRE Table Name
                
                strQuery = "";
                strQuery = "SELECT DISTINCT TABLENAME FROM ALLMRTABLEDETAILS WHERE SECTIONID = " + strSectionID;
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));

                strMRETableName = strResult;

                if (strMRETableName != string.Empty)
                {
                    // Form the query to get the MRE details
                    strQuery = "SELECT * FROM CRF_" + strMRETableName.ToString().Trim() + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "' AND SECTIONID = " + strSectionID;

                    // Execute the query and get the return value as DataTable for MRE
                    dtblTableMRE = objDBHelper.FillDataTable(strQuery);
                }
               
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                dtblTableSRE.Dispose();
                dtblTableSRE = null;
                dtblTableMRE.Dispose();
                dtblTableMRE = null;
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        #endregion

        # region GetTimeDiff
        public string GetTimeDiff(string strTrialName, string strLoginId)
        {
            string strtzdiff = "0";
            string strUserTime = string.Empty;
            string[] strarrusertzdiff;
            try
            {
                strUserTime = TimeZoneConversions.fn_GetTimeZone("GMT Standard Time");
                if (strUserTime != "")
                {
                    strarrusertzdiff = strUserTime.Split('|');
                    strtzdiff = strarrusertzdiff[1].ToString();
                }
                return strtzdiff;
            }
            catch (Exception exp)
            {
                AccLogHandler.LogMessage(strTrialName, exp.Message);
                return strtzdiff;
            }
        }

        # endregion

        #region Get User Messages
        public bool GetEproUserMessages(string strTrialName, string strLoginId, string strFolderId, ref string strErrorMsg, out DataTable dtMessages)
        {
            dtMessages = new DataTable();
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            strFolderId = "1";
            string strTimeDiff = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            strTimeDiff = GetTimeDiff(strTrialName, strLoginId);
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = "SELECT A.MESSAGEID, A.DATESENT, A.MESSAGESUBJECT, A.MESSAGEBODY, " +
                            "A.FROMLOGINID, TO_CHAR(B.DATERECEIVED+(" + strTimeDiff + "/24),'dd-Mon-yyyy hh24:mi:ss')DATERECEIVED, B.ISNEWMESSAGE " +
                            ",M.TYPE,M.TOLOGINID AS LOGINID FROM MESSAGES A, FOLDERDETAILS B, MESSAGERECIPIENTS M WHERE A.MESSAGEID = B.MESSAGEID AND " +
                            "B.TOLOGINID ='" + strLoginId + "' AND B.MESSAGEFLAG = '1' AND M.MESSAGEID = A.MESSAGEID AND FOLDERID='" + strFolderId + "' ORDER BY MESSAGEID DESC";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT A.MESSAGEID, A.DATESENT, A.MESSAGESUBJECT, A.MESSAGEBODY, " +
                    "A.FROMLOGINID, dbo.[fnFormatDate](DATEADD(n,(" + strTimeDiff + "*60),B.DATERECEIVED),'dd-Mon-yyyy') + ' ' + CONVERT(Varchar(8),DATEADD(n,(" + strTimeDiff + "*60),B.DATERECEIVED),114) AS DATERECEIVED, B.ISNEWMESSAGE " +
                    ",M.TYPE,M.TOLOGINID AS LOGINID FROM MESSAGES A, FOLDERDETAILS B, MESSAGERECIPIENTS M WHERE A.MESSAGEID = B.MESSAGEID AND " +
                    "B.TOLOGINID ='" + strLoginId + "' AND B.MESSAGEFLAG = '1' AND M.MESSAGEID = A.MESSAGEID AND FOLDERID='" + strFolderId + "' ORDER BY MESSAGEID DESC";
                }
                dtMessages = objDBHelper.FillDataTable(strQuery);
                strQuery = string.Empty;
                strErrorMsg = "";
                return true;
            }
            catch (Exception exp)
            {
                AccLogHandler.LogMessage(strTrialName, exp.Message);   
                strErrorMsg = exp.Message.ToString();
                return false;
            }
        }
        #endregion Get User Messages

        #region Update Message Status
        public bool UpdateMsgStatus(string strTrialName, string strLoginId, string strMsgId, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = "UPDATE FOLDERDETAILS SET ISNEWMESSAGE = 'o' WHERE TOLOGINID = '" + strLoginId + "' AND MESSAGEID ='" + strMsgId + "' AND MESSAGEFLAG = '1' AND FOLDERID = '1'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                strQuery = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        #endregion Update Message Status

        #region Update User Secret Questions and Answers
        public bool UpdateSecretQtns(string strTrialName, string strLoginID, string strSecretQtn1, string strSecretQtn2, string strSecretAnswer1, string strSecretAnswer2, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = "UPDATE EPRO_CTUSER SET SEQQTNID = '" + strSecretQtn1 + "' ,SEQQTNID2 = '" + strSecretQtn2 + "', SEQANS = '" + strSecretAnswer1 + "', SEQANS2 = '" + strSecretAnswer2 + "' WHERE LOGINID = '" + strLoginID + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                strQuery = "";
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        #endregion Update User Secret Questions and Answers

        #region Get Acceliant Users for messages
        public bool GetAcceliantUsers(string strTrialName, string strRoleId, ref string strErrorMsg, ref DataTable dtUsers)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = "SELECT LOGINID FROM CTUSER WHERE ISACTIVE = 1 AND ROLEID = '" + strRoleId + "'";
                //strQuery = "SELECT A.LOGINID FROM CTUSER A, CTUSERROLESITE B WHERE A.LOGINID = B.LOGINID AND B.ROLEID = '" + strRoleId + "' AND A.ISACTIVE = 1 AND A.ISDELETED = 0";
                dtUsers = objDBHelper.FillDataTable(strQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        #endregion Get Acceliant Users for messages

        #region Send Message to Trial Admin
        public bool SendMsg(string strTrialName, string strLoginId, string strToUser, string strMsgSubject, string strMsgBody, ref string strErrorMsg)
        {
            string strSessionId = "{AF442FCD-4E51-4C46-9C7D-6BD796B5A921}";
            //string strSendDate = DateTime.Now.Day.ToString() + "-" + DateTime.Now.Month.ToString() + "-" + DateTime.Now.Year.ToString();
            string strSendDate = System.DateTime.Now.ToUniversalTime().ToString("MM-dd-yyyy HH:mm:ss");
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            //string strToUserIds = string.Empty;

            try
            {
                if (strToUser != "")
                {
                    Mail objMail = new Mail();
                    int intRet = objMail.SendMailFromCTForms(strSessionId, strTrialName, strLoginId, strToUser, strMsgSubject, strMsgBody, strSendDate);
                    strErrorMsg = "";
                    return true;
                }
                else
                {
                    strErrorMsg = "No to address provide.";
                    return false;
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        #endregion Send Message to Trial Admin

        # region GetCurrentVersionNumber
        /// <summary>
        /// Gets the current Version number
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="intCRFObjectID"</param>
        /// <param name="strResult"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool GetCurrentVersionNumber(string strTrialName, int intCRFObjectID, ref string strResult, ref string strErrorMsg)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                strQuery = "SELECT CURRVERSIONID FROM CRFDATA WHERE CRFOBJECTID = " + intCRFObjectID;
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        /*
        ---------------------------------------------------------------------------------------------------------------------------------
        Function Name	: GetSubjectList
        Description	: Used to get the Subject List
        Author		: R.SaravanaPerumal
        Arguments	: pstrTrialName, strFilter, dtTable, strErrorMsg
        Returns		: bool
        ---------------------------------------------------------------------------------------------------------------------------------
        */

        # region GetSubjectList
        /// <summary>
        /// GetSubjectList
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="strFilter"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns>DataTable</returns>
        public bool GetSubjectList(string pstrTrialName, string strFilter, string strFilterScreenID, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {

                if (strFilter != string.Empty)
                    strQuery = "SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, CRFD.SITEID, S.SITEIDENTIFIER  FROM CRFDATA CRFD, SITE S WHERE " + strFilter.ToString().Trim() + " CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID " +
                                "NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL )  " +
                                "UNION " +
                                "SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, CRFD.SITEID, S.SITEIDENTIFIER  FROM CRFDATA CRFD, SITE S WHERE " + strFilterScreenID.ToString().Trim() + " CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID " +
                                "NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL )  ";
                else
                    strQuery = "SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, CRFD.SITEID, S.SITEIDENTIFIER   FROM CRFDATA CRFD, SITE S WHERE CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID " +
                                "NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL )  ";

                dtTable = objDBHelper.FillDataTable(strQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }

        /// <summary>
        /// GetSubjectList
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="strFilter"></param>
        /// <param name="dtTable"></param>
        /// <param name="strErrorMsg"></param>
        /// <param name="pintStartNum"></param>
        /// <param name="pintEndNum"></param>
        /// <param name="intTotalRecords"></param>
        /// <returns>DataTable</returns>
        public bool GetSubjectList(string pstrTrialName, string strFilter, string strFilterScreenID, ref DataTable dtTable, ref string strErrorMsg, int pintStartNum, int pintEndNum, ref int intTotalRecords)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {

                if (strFilter != string.Empty)
                {
                    strQuery = "SELECT SUBJECTID, CRFOBJECTID, SITEID, SITEIDENTIFIER, RANK FROM ( ";
                    strQuery = strQuery + "SELECT SUBJECTID, CRFOBJECTID, SITEID, SITEIDENTIFIER, row_number() over(Order BY SITEIDENTIFIER) AS RANK FROM ( "; 
                    strQuery = strQuery + "SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, CRFD.SITEID, S.SITEIDENTIFIER  FROM CRFDATA CRFD, SITE S WHERE " + strFilter.ToString().Trim() + " CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID " ;
                    strQuery = strQuery + "NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL )  " ;
                    strQuery = strQuery + "UNION " ;
                    strQuery = strQuery + "SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, CRFD.SITEID, S.SITEIDENTIFIER  FROM CRFDATA CRFD, SITE S WHERE " + strFilterScreenID.ToString().Trim() + " CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID " ;
                    strQuery = strQuery + "NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL ) ) A ) B ";
                    strQuery = strQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    strQuery = strQuery + " Order By Rank ASC ";
                }
                else
                {
                    strQuery = "SELECT SUBJECTID, CRFOBJECTID, SITEID, SITEIDENTIFIER, RANK FROM ( ";
                    strQuery = strQuery + "SELECT SUBJECTID, CRFOBJECTID, SITEID, SITEIDENTIFIER, row_number() over(Order BY SITEIDENTIFIER) AS RANK FROM ";
                    strQuery = strQuery + " (SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, ";
                    strQuery = strQuery + " CRFD.SITEID, S.SITEIDENTIFIER FROM CRFDATA CRFD, SITE S ";
                    strQuery = strQuery + " WHERE CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' ";
                    strQuery = strQuery + " AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID ";
                    strQuery = strQuery + " NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL) ";
                    strQuery = strQuery + ") A ) B ";
                    strQuery = strQuery + " WHERE RANK BETWEEN " + pintStartNum.ToString() + " AND " + pintEndNum;
                    strQuery = strQuery + " Order By Rank ASC ";
                }
                dtTable = objDBHelper.FillDataTable(strQuery);
                if (strFilter != string.Empty)
                {
                    strQuery = "SELECT COUNT(*) FROM ( ";
                    strQuery = strQuery + "SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, CRFD.SITEID, S.SITEIDENTIFIER  FROM CRFDATA CRFD, SITE S WHERE " + strFilter.ToString().Trim() + " CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID ";
                    strQuery = strQuery + "NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL )  ";
                    strQuery = strQuery + "UNION ";
                    strQuery = strQuery + "SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, CRFD.SITEID, S.SITEIDENTIFIER  FROM CRFDATA CRFD, SITE S WHERE " + strFilterScreenID.ToString().Trim() + " CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID ";
                    strQuery = strQuery + "NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL ) ) A ";
                }
                else
                {
                    strQuery = "SELECT COUNT(*) FROM ( ";
                    strQuery = strQuery + " SELECT DISTINCT CASE WHEN CRFD.SUBJECTID IS NULL THEN CRFD.SCREENINGID ELSE CRFD.SUBJECTID END AS SUBJECTID, CRFD.CRFOBJECTID, ";
                    strQuery = strQuery + " CRFD.SITEID, S.SITEIDENTIFIER FROM CRFDATA CRFD, SITE S ";
                    strQuery = strQuery + " WHERE CRFD.LOCKSTATUS IN ('O','U') AND S.SITETYPE = 'E' ";
                    strQuery = strQuery + " AND S.SITEID = CRFD.SITEID AND CRFD.CRFOBJECTID ";
                    strQuery = strQuery + " NOT IN(SELECT CRFOBJECTID FROM EPRO_CTUSER WHERE ISACTIVE = 1 AND ISDELETED = 0 AND CRFOBJECTID IS NOT NULL)) A ";
                }
                intTotalRecords = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery));
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        /*
        ---------------------------------------------------------------------------------------------------------------------------------
        Function Name	: CreateEproUser
        Description	: Used to create a EPRO user.
        Author		: R.SaravanaPerumal
        Arguments	: pstrTrialName, pstrLoginID, pstrInsertSQL, pstrNewLoginID, pstrPassword, pstrCrfobjectID, pstrPatientID, strErrorMsg
        Returns		: bool
        ---------------------------------------------------------------------------------------------------------------------------------
        */


        # region CreateEproUser
        /// <summary>
        /// 
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrLoginID"></param>
        /// <param name="pstrInsertSQL"></param>
        /// <param name="pstrNewLoginID"></param>
        /// <param name="pstrPassword"></param>
        /// <param name="pstrCrfobjectID"></param>
        /// <param name="pstrPatientID"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns>bool</returns>
        public bool CreateEproUser(string pstrTrialName, string pstrLoginID, string pstrInsertSQL, string pstrNewLoginID, string pstrPassword, string pstrCrfobjectID, string pstrPatientID, ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strSQL = string.Empty;
            string strConnection = string.Empty;
            string strEproConnection = string.Empty;
            string strResult = string.Empty;
            string strMsgBody = string.Empty;
            string strSubject = string.Empty;
            string strEncryptPassword = string.Empty;
            DataTable dtblPatient = new DataTable();
            string lstrReturn = string.Empty;
            Login objLogin = new Login();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            DBHelper objEproDBHelper = new DBHelper(pstrTrialName,SchemaName.EPRO);
            try
            {
                strEncryptPassword = objLogin.GetEncryptedPassword(pstrTrialName, pstrPassword);
                lintExecuteResult = objEproDBHelper.ExecuteNonQuery(pstrInsertSQL);

                strSQL = "SELECT FIRSTNAME,LASTNAME,EMAILID,SITEID,HOMEPHONE,WORKPHONE FROM EPRO_PATIENT WHERE PATIENTID = " + pstrPatientID;
                dtblPatient = objEproDBHelper.FillDataTable(strSQL);
                if (dtblPatient.Rows.Count == 1)
                {

                    strSQL = "INSERT INTO EPRO_CTUSER (LOGINID,USERTIMESTAMP,ISACTIVE,ISDELETED,ISFIRSTLOGIN,LASTUPDATEDLOGINID,PASSWORD,PASSWORDCHANGEDATE," +
                    "FIRSTNAME,LASTNAME,EMAILID,WORKPHONENO,HOMEPHONENO,CRFOBJECTID,PATIENTID) VALUES (" +
                    " '" + pstrNewLoginID + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL += " to_date('" + System.DateTime.Now.ToShortDateString() + "','mm-dd-yyyy HH24:MI:SS'),";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL += "CONVERT(DATETIME,'" + System.DateTime.Now.ToShortDateString() + "',110),";
                    strSQL += " '1'," +
                    " '0'," +
                    " '1'," +
                    " '" + pstrLoginID + "'," +
                    " '" + strEncryptPassword.ToString().Trim() + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strSQL += " to_date('" + System.DateTime.Now.ToShortDateString() + "','mm-dd-yyyy HH24:MI:SS'),";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strSQL += "CONVERT(DATETIME,'" + System.DateTime.Now.ToShortDateString() + "',110),";
                    strSQL += " '" + dtblPatient.Rows[0]["FIRSTNAME"].ToString() + "'," +
                    " '" + dtblPatient.Rows[0]["LASTNAME"].ToString() + "'," +
                    " '" + dtblPatient.Rows[0]["EMAILID"].ToString() + "'," +
                    " '" + dtblPatient.Rows[0]["WORKPHONE"].ToString() + "'," +
                    " '" + dtblPatient.Rows[0]["HOMEPHONE"].ToString() + "'," +
                    " '" + pstrCrfobjectID + "'," +
                    " '" + pstrPatientID + "')";
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(strSQL);
                    strSQL = "UPDATE EPRO_PATIENT SET STATUS = '1' WHERE PATIENTID = " + pstrPatientID;
                    lintExecuteResult = objEproDBHelper.ExecuteNonQuery(strSQL);
                    SMTPNotify objSMTPNotify = new SMTPNotify();
                    strMsgBody = "Dear " + dtblPatient.Rows[0]["FIRSTNAME"].ToString() + ",<br><br>Please find the following credentials to access the ePRO forms.<br><br>LoginID : "+ pstrNewLoginID+"<br>Password : "+ pstrPassword+"<br><br>The system will prompt to change the password. Please change the password soon after the first login.<br><br>Best regards<br>"+ pstrTrialName+ " Study Team";
                    strSubject = "User created for " + pstrTrialName + " trial.";
                    lstrReturn = objSMTPNotify.SendSMTPNotify(dtblPatient.Rows[0]["EMAILID"].ToString(), strMsgBody, strSubject);
               }
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetPatientUserType
        /// <summary>
        /// Gets the Patient ID and 
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrLoginID"></param>
        /// <param name="strPatientID"></param>
        /// <param name="strUserType"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns>Returns PatientID and UserType</returns>
        public bool GetPatientUserType(string pstrTrialName, string pstrLoginID, ref string strPatientID, ref string strUserType, ref string strErrorMsg)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DataTable dtUserType = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {

                strQuery = "SELECT PATIENTID, USERTYPE FROM EPRO_CTUSER WHERE UPPER(LOGINID) = UPPER('"+ pstrLoginID.ToString().Trim() +"')";
                dtUserType = objDBHelper.FillDataTable(strQuery);
                if (Convert.ToString(dtUserType.Rows[0]["PATIENTID"]) == string.Empty)
                    strPatientID = "0";
                else
                    strPatientID = dtUserType.Rows[0]["PATIENTID"].ToString().Trim();
                strUserType = dtUserType.Rows[0]["USERTYPE"].ToString().Trim().ToUpper();
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetCodeListforSection
        /// <summary>
        /// Gets the Patient ID and 
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrLoginID"></param>
        /// <param name="strPatientID"></param>
        /// <param name="strUserType"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns>Returns PatientID and UserType</returns>
        public bool GetCodeListforSection(string pstrTrialName, int pintSectionID, ref ListOfCodeListCollection listOfCodeListCollection, ref string strErrorMsg)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DataTable dtCodeList = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = "SELECT CODELISTNAME,CODEVALUE,CODENAME,DISPLAYORDER,LIBRARYID FROM CODELISTS WHERE CODELISTNAME IN" +
                                "(SELECT DISTINCT CODELIST FROM ALLFIELDLIST WHERE SECTIONID =" + pintSectionID + " AND NVL(CODELIST,' ')!=' ')" +
                                "ORDER BY CODELISTNAME, CODEVALUE ASC";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT CODELISTNAME, CODEVALUE, CODENAME, DISPLAYORDER, LIBRARYID FROM CODELISTS WHERE CODELISTNAME IN " +
                                "(SELECT DISTINCT CODELIST FROM  ALLFIELDLIST WHERE	SECTIONID  = " + pintSectionID + " AND	ISNULL(CODELIST, ' ')  != ' ') " +
                                "ORDER BY CODELISTNAME, CODEVALUE ASC ";
                }
                dtCodeList = objDBHelper.FillDataTable(strQuery);
                // Added for CodeList Collection
                listOfCodeListCollection = new ListOfCodeListCollection();
                CodeList codeList = null;
                ListOfCodeList listOfCodeList  = null;
                foreach(DataRow drow in dtCodeList.Rows)
                {
                    codeList = new CodeList();
                    if (drow["CODELISTNAME"].ToString().Trim() != null)
                    {
                        codeList.CodeListName = drow["CODELISTNAME"].ToString();  
                        if (listOfCodeList == null)
                        {
                            listOfCodeList = new ListOfCodeList();
                        }
                        if (listOfCodeList.CodeListName != codeList.CodeListName)
                        {
                            listOfCodeList = new ListOfCodeList();
                            listOfCodeList.CodeListName = codeList.CodeListName;
                            if (listOfCodeListCollection.CodeLists == null)
                            {
                                listOfCodeListCollection.CodeLists = new List<ListOfCodeList>();
                            }
                            
                            listOfCodeListCollection.CodeLists.Add(listOfCodeList);
                        }
                    }

                    if (drow["CODEVALUE"] != null && drow["CODEVALUE"] != DBNull.Value)
                    {
                        codeList.CodeValue = Convert.ToInt32(drow["CODEVALUE"].ToString());
                    }

                    if (drow["CODENAME"] != null && drow["CODENAME"] != DBNull.Value)
                    {
                        codeList.CodeName = drow["CODENAME"].ToString();
                    }
                    if (drow["DISPLAYORDER"] != null && drow["DISPLAYORDER"] != DBNull.Value)
                    {
                        codeList.DisplayOrder = Convert.ToInt32(drow["DISPLAYORDER"].ToString());
                    }
                    if (drow["LIBRARYID"] != null && drow["LIBRARYID"] != DBNull.Value)
                    {
                        codeList.LibraryId = Convert.ToInt32(drow["LIBRARYID"].ToString());
                    }
                    //list.Add(codeList);
                    if (listOfCodeList.CodeListCollection == null)
                    {
                        listOfCodeList.CodeListCollection = new List<CodeList>();
                    }
                    listOfCodeList.CodeListCollection.Add(codeList);                
                }
                // Added for CodeList Collection


                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        # region GetImageDetails
      /// <summary>
        ///  Gets the image details
      /// </summary>
      /// <param name="pstrTrialName"></param>
      /// <param name="pintSectionID"></param>
      /// <param name="pintVersionID"></param>
      /// <param name="pintFieldID"></param>
      /// <param name="dtTable"></param>
      /// <param name="strErrorMsg"></param>
      /// <returns>DataTable</returns>
        public bool GetImageDetails(string pstrTrialName, int pintSectionID, int pintVersionID, int pintFieldID, ref DataTable dtTable, ref string strErrorMsg)
        {

            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery = "SELECT CODENAME,IMGFILENAME,IMGCOORDINATES,CODELISTNAME FROM FIELDIMAGECOORDINATES " +
                           " WHERE SECTIONID = " + pintSectionID + " AND VERSIONID = " + pintVersionID;
                dtTable = objDBHelper.FillDataTable(strQuery);
                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region UpdateEProUserDetails
        /// <summary>
        /// Update EPro User Details
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strLoginID"></param>
        /// <param name="strFName"></param>
        /// <param name="strLName"></param>
        /// <param name="strEmailID"></param>
        /// <param name="strHomePhone"></param>
        /// <param name="strWorkPhone"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool UpdateEProUserDetails(string strTrialName, string strLoginID, string strFName, string strLName,
                                          string strEmailID, string strHomePhone, string strWorkPhone,
                                          ref string strErrorMsg)
        {
            int lintExecuteResult = 0;
            string strQry = string.Empty;
            string strConnection = string.Empty;
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {

                strQry = "UPDATE EPRO_CTUSER SET FIRSTNAME = '" + strFName + "'," +
                                " LASTNAME = '" + strLName + "'," +
                                " EMAILID = '" + strEmailID + "'," +
                                " HOMEPHONENO = '" + strHomePhone + "'," +
                                " WORKPHONENO = '" + strWorkPhone + "' " +
                                " WHERE LOGINID = '" + strLoginID + "'";
                lintExecuteResult = objDBHelper.ExecuteNonQuery(strQry);
                strQry = string.Empty;
                strErrorMsg = string.Empty;
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }

        }
        # endregion

        # region GetCodeListforSectionML
        /// <summary>
        /// Gets the Patient ID and 
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrLoginID"></param>
        /// <param name="strPatientID"></param>
        /// <param name="strUserType"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns>Returns PatientID and UserType</returns>
        public bool GetCodeListforSectionML(string pstrTrialName, int pintSectionID, string strLangId, ref ListOfCodeListCollection listOfCodeListCollection, ref string strErrorMsg)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DataTable dtCodeList = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                if (strLangId == "JPN")
                {
                    strLangId = "1041";
                }
                if (strLangId == "ENG")
                {
                    strLangId = "1033";
                }
                if (strLangId == "CHS")
                {
                    strLangId = "2052";
                }
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = "SELECT CODELISTNAME,CODEVALUE,CODENAME,'1' DISPLAYORDER, '0' LIBRARYID FROM MLCODELISTS WHERE CODELISTNAME IN" +
                                "(SELECT DISTINCT CODELIST FROM FIELDLIST WHERE LANGID = '" + strLangId + "' AND SECTION_ID =" + pintSectionID + " AND NVL(CODELIST,' ')!=' ')" +
                                "ORDER BY CODELISTNAME, CODEVALUE ASC";
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT CODELISTNAME,CODEVALUE,CODENAME,'1' DISPLAYORDER, '0' LIBRARYID FROM MLCODELISTS WHERE CODELISTNAME IN" +
                                "(SELECT DISTINCT CODELIST FROM FIELDLIST WHERE LANGID = '" + strLangId + "' AND SECTION_ID =" + pintSectionID + " AND ISNULL(CODELIST,' ')!=' ')" +
                                "ORDER BY CODELISTNAME, CODEVALUE ASC";
                }
                dtCodeList = objDBHelper.FillDataTable(strQuery);

                // Added for CodeList Collection
                listOfCodeListCollection = new ListOfCodeListCollection();
                CodeList codeList = null;
                ListOfCodeList listOfCodeList = null;
                foreach (DataRow drow in dtCodeList.Rows)
                {
                    codeList = new CodeList();
                    if (drow["CODELISTNAME"].ToString().Trim() != null)
                    {
                        codeList.CodeListName = drow["CODELISTNAME"].ToString();
                        if (listOfCodeList == null)
                        {
                            listOfCodeList = new ListOfCodeList();
                        }
                        if (listOfCodeList.CodeListName != codeList.CodeListName)
                        {
                            listOfCodeList = new ListOfCodeList();
                            listOfCodeList.CodeListName = codeList.CodeListName;
                            if (listOfCodeListCollection.CodeLists == null)
                            {
                                listOfCodeListCollection.CodeLists = new List<ListOfCodeList>();
                            }

                            listOfCodeListCollection.CodeLists.Add(listOfCodeList);
                        }
                    }

                    if (drow["CODEVALUE"] != null && drow["CODEVALUE"] != DBNull.Value)
                    {
                        codeList.CodeValue = Convert.ToInt32(drow["CODEVALUE"].ToString());
                    }

                    if (drow["CODENAME"] != null && drow["CODENAME"] != DBNull.Value)
                    {
                        codeList.CodeName = drow["CODENAME"].ToString();
                    }
                    if (drow["DISPLAYORDER"] != null && drow["DISPLAYORDER"] != DBNull.Value)
                    {
                        codeList.DisplayOrder = Convert.ToInt32(drow["DISPLAYORDER"].ToString());
                    }
                    if (drow["LIBRARYID"] != null && drow["LIBRARYID"] != DBNull.Value)
                    {
                        codeList.LibraryId = Convert.ToInt32(drow["LIBRARYID"].ToString());
                    }
                    //list.Add(codeList);
                    if (listOfCodeList.CodeListCollection == null)
                    {
                        listOfCodeList.CodeListCollection = new List<CodeList>();
                    }
                    listOfCodeList.CodeListCollection.Add(codeList);
                }
                // Added for CodeList Collection


                strErrorMsg = "";
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        # endregion

        #region SubmitCRFData
        /// <summary>
        /// 
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strCRFObjectID"></param>
        /// <param name="strVisitID"></param>
        /// <param name="strSectionID"></param>
        /// <param name="strSectionName"></param>
        /// <param name="dtblTableSRE"></param>
        /// <param name="dtblTableMRE"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        public bool SubmitCRFData(string strLoginId, string strDeviceType, string strTrialName, string strCRFObjectID, string strVisitID, string strSectionID, string strSectionName, DataTable dtblTableSRE, ref string strErrorMsg)
        {
            int lintExeucteResult = 0;             
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            string strTableName, strUpdateString = "";
            string strFieldName = "";
            string strFieldVal = "";
            string strColumns = string.Empty;
            string strResult = string.Empty;
            string strSQL = "";
            DBHelper objDBHelper = new DBHelper(strTrialName);
            try
            {
                // Saving data for SRE fields - Start

                if (dtblTableSRE.Rows.Count > 0)
                {
                    strTableName = "CRF_" + strSectionName;

                    // To get the FieldName
                    foreach (DataRow drow in dtblTableSRE.Rows)
                    {
                        strFieldName += drow["FIELDNAME"].ToString() + ",";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        {
                            // To get the FieldValue
                            strFieldVal += "'" + drow["FIELDVALUE"].ToString().Trim() + "'" + ",";
                            // To get the update string
                            strUpdateString += drow["FIELDNAME"].ToString() + " = '" + drow["FIELDVALUE"].ToString().Trim() + "',";
                        }
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        {
                            // To get the FieldValue
                            if (drow["FIELDVALUE"].ToString().Trim() == null || Convert.ToString(drow["FIELDVALUE"].ToString().Trim()) == string.Empty)
                                strFieldVal += "null,";
                            else
                                strFieldVal += "'" + drow["FIELDVALUE"].ToString().Trim() + "'" + ",";

                            // To get the update string
                            if (drow["FIELDVALUE"].ToString().Trim() == null || Convert.ToString(drow["FIELDVALUE"].ToString().Trim()) == string.Empty)
                                strUpdateString += drow["FIELDNAME"].ToString() + " = null,";
                            else
                                strUpdateString += drow["FIELDNAME"].ToString() + " = '" + drow["FIELDVALUE"].ToString().Trim() + "',";
                        }
                    }

                    strUpdateString = strUpdateString.TrimEnd(',');
                    strFieldVal = strFieldVal.TrimEnd(',');
                    strFieldName = strFieldName.TrimEnd(',');

                    //To check whether the entry already exist
                    strSQL = "SELECT COUNT(*) FROM " + strTableName.ToString().Trim() + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "'";
                    strResult = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                    // Start - Insert or update based on the condition into CRF table (Example : CRF_<TableName>)
                    if (Convert.ToInt32(strResult) <= 0)
                    {
                        strQuery = "INSERT INTO " + strTableName.ToString().Trim() + "(CRFOBJECTID,VISITID," + strFieldName + ")VALUES(" + strCRFObjectID + "," + strVisitID + "," + strFieldVal + ")";
                    }
                    else
                    {
                        strQuery = "UPDATE " + strTableName.ToString().Trim() + " SET " + strUpdateString + " WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "'";
                    }
                    // End - Insert or update based on the condition into CRF table (Example : CRF_<TableName>)
                    LogManager.WriteLog(strQuery);
                    lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery);
                    // Start - To insert into CRFVISITFIELDS table
                    strQuery = "";
                    strQuery = "DELETE FROM CRFVISITFIELDS WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND VISITID = '" + strVisitID + "' AND SECTIONID = '" + strSectionID + "'";
                    //LogManager.WriteLog(strQuery);
                    lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery);
                    string strFieldId = "";
                    foreach (DataRow drow in dtblTableSRE.Rows)
                    {
                        if (!drow["FIELDVALUE"].ToString().Trim().Equals(""))
                        {
                            strFieldId = drow["FIELDID"].ToString().Trim();
                            strFieldId = strFieldId.Remove(0, strSectionID.Length);
                            strQuery = "INSERT INTO CRFVISITFIELDS (CRFOBJECTID,VISITID,SECTIONID,FIELDID," +
                                             "STATUS,CODELISTNAME,ROW_ID, MONITORSTATUS) VALUES (" +
                                             strCRFObjectID + "," +
                                             strVisitID + "," +
                                             strSectionID + "," +
                                             strFieldId + "," +
                                             "'U'," +
                                             "'" + drow["CODELISTNAME"].ToString().Trim() + "',0,'N')";
                            //LogManager.WriteLog(strQuery);
                            lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery);
                            string strCurrDateTime = System.DateTime.Now.ToUniversalTime().ToString("MM/dd/yyyy HH:mm:ss");

                            //putting entries in crfaudittrails
                            strQuery = "INSERT INTO CRFAUDITTRAILS (TIMESTAMP,CRFOBJECTID, VISITID,SECTIONID,FIELDID," +
                                     "VERSIONID,VALUE,DESCRIPTION,COMMENTS ,LOGINID,ACTIONTYPE,DEVICETYPE,OLDVALUE,MR_ROWID) VALUES (";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery = strQuery + "to_date('" + strCurrDateTime + "','MM-DD-YYYY HH24:MI:SS'),";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery = strQuery + "CONVERT(DATETIME,'" + strCurrDateTime + "',110),";
                            strQuery = strQuery + strCRFObjectID + "," +
                                     strVisitID + "," +
                                     strSectionID + "," +
                                     strFieldId + "," +
                                     "1," ;
                                //"'" + strFieldVal + "'," +
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strQuery = strQuery + "Getdecodevalue(" + strCRFObjectID + ", " + strVisitID + ", " + strSectionID + ", " + drow["FIELDID"].ToString().Trim() + ", '" + drow["FIELDVALUE"].ToString().Trim() + "'),";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strQuery = strQuery + "dbo.Getdecodevalue(" + strCRFObjectID + ", " + strVisitID + ", " + strSectionID + ", " + drow["FIELDID"].ToString().Trim() + ", '" + drow["FIELDVALUE"].ToString().Trim() + "'),";
                             strQuery = strQuery + "'Submitted'," +
                             "''," +
                             "'" + strLoginId + "'," +
                             "'A'," +
                             "'" + strDeviceType + "'," +
                             "''," +
                             "'0')";
                            //LogManager.WriteLog(strQuery);
                            lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery);
                        }
                    }
                    //Code for checking form flow.

                    strQuery = "SELECT FORMFLOWAPPLICABLE FROM DEPLOYEDFORMDTLS";
                    strResult = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                    LogManager.WriteLog("FORMFLOWAPPLICABLE = " + strResult);
                    if (strResult == "1")
                    {
                        //Get the next available section in form flow.
                        strQuery = "SELECT DISTINCT VISITID, SECTIONID, TABORDER FROM ALLVISITSECTIONSLIST ORDER BY VISITID, TABORDER";
                        DataTable dtVisitSecFlow = new DataTable();
                        dtVisitSecFlow = objDBHelper.FillDataTable(strQuery);
                        bool blnVisitSecFound = false;
                        string strFormFlowVisitId = "";
                        string strFormFlowSectionId = "";
                        foreach (DataRow drowFirst in dtVisitSecFlow.Rows) // Loop over the rows.
                        {
                            if (blnVisitSecFound)
                            {
                                strFormFlowVisitId = drowFirst["VISITID"].ToString().Trim();
                                strFormFlowSectionId = drowFirst["SECTIONID"].ToString().Trim();
                                blnVisitSecFound = false;
                                break;

                            }
                            if (drowFirst["VISITID"].ToString().Trim() == strVisitID && drowFirst["SECTIONID"].ToString().Trim() == strSectionID)
                            {
                                blnVisitSecFound = true;
                            }

                        }
                        dtVisitSecFlow.Rows.Clear();
                        dtVisitSecFlow = null;
                        strQuery = "UPDATE CRFVISITSECTIONS SET STATUS = 'I', CRFTRACKPAGESTATUS = '6', PASSSTATUS = 'R', ISCURRENT = 1 WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND SECTIONID = '" + strSectionID + "' AND VISITID = '" + strVisitID + "'";
                        //LogManager.WriteLog(strQuery);
                        lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery);
                        strQuery = "UPDATE CRFVISITSECTIONS SET ISCURRENT = 0, STATUS = 'E' WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND SECTIONID = '" + strFormFlowSectionId + "' AND VISITID = '" + strFormFlowVisitId + "'";
                        //LogManager.WriteLog(strQuery);
                        lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery);
                    }
                    else
                    {
                        strQuery = "UPDATE CRFVISITSECTIONS SET STATUS = 'C', CRFTRACKPAGESTATUS = '6', PASSSTATUS = 'R' WHERE CRFOBJECTID = '" + strCRFObjectID + "' AND SECTIONID = '" + strSectionID + "' AND VISITID = '" + strVisitID + "'";
                        //LogManager.WriteLog(strQuery);
                        lintExeucteResult = objDBHelper.ExecuteNonQuery(strQuery);
                    }
                }
                strQuery = "";
                strQuery = "SELECT SUBJECTID, SCREENINGID FROM CRFDATA WHERE CRFOBJECTID = '" + strCRFObjectID + "'";
                DataTable dtTable = new DataTable();
                dtTable = objDBHelper.FillDataTable(strQuery);
                string strSubjectId = "";
                foreach (DataRow drowFirst in dtTable.Rows) // Loop over the rows.
                {
                    if (drowFirst["SUBJECTID"].ToString().Trim() != "")
                    {
                        strSubjectId = drowFirst["SUBJECTID"].ToString().Trim();
                    }
                    else
                    {
                        strSubjectId = drowFirst["SCREENINGID"].ToString().Trim();
                    }
                }
                LogManager.WriteLog(strSubjectId);
                dtTable.Rows.Clear();
                dtTable.Dispose();
                //LogManager.WriteLog("Test1");
                //AcceliantDataInfoCap.AcceliantDataInfoCap objRules = new AcceliantDataInfoCap.AcceliantDataInfoCap();//Blocked by GS
               // LogManager.WriteLog("Test2");
                //objRules.RerunRules(strTrialName, strLoginId, 0, 0, strSubjectId, strSectionID);//Blocked by GS
               // LogManager.WriteLog("Test3");
                 
                dtblTableSRE.Rows.Clear();
                return true;
            }
            catch (Exception ex)
            {
                dtblTableSRE.Dispose();
                dtblTableSRE = null;
                AccLogHandler.LogMessage(strTrialName, ex.Message);
                strErrorMsg = ex.Message.ToString();
                return false;
            }
        }
        public bool SubmitCRFData(string pstrTrialName, string pstrLanguage, string pstrCRFObjectID, string pstrVisitID, string pstrSectionID, string pstrSRETableName, string pstrMRETableName,
                          DataTable pdtSREData, DataTable pdtblSREMissingData, DataTable pdtblMREMissingData, DataTable pdtMREData, SubmitFlag penumSubmitFlag, string pstrVisitType, string pstrVersionID, bool pblnHeader,
                          DataTable pdtblPaperInfo, string pstrDeviceType, string pstrLoginID, string pstrFormFlow, string pstrVisitDate, string pstrSecStatus, string pstrSiteType, string pstrEditRowID)
        {
            bool lblnReturn = true;
            try
            {
                CRFHandler objCRFHandler = new CRFHandler();
                objCRFHandler.SubmitCRFData(pstrTrialName, pstrLanguage, pstrCRFObjectID, pstrVisitID,
                            pstrSectionID, pstrSRETableName,
                            pstrMRETableName, pdtSREData, pdtblSREMissingData, pdtblMREMissingData, pdtMREData, penumSubmitFlag, pstrVisitType,
                            pstrVersionID, pblnHeader, pdtblPaperInfo, "EPRO-"+pstrDeviceType, pstrLoginID, pstrFormFlow,
                            pstrVisitDate, pstrSecStatus.ToString(), pstrSiteType, pstrEditRowID);
                lblnReturn = true;
            }
            catch (Exception ExSubmitCRFData)
            {
                AccLogHandler.LogMessage(pstrTrialName, ExSubmitCRFData.ToString());
                lblnReturn = false;
            }
            return lblnReturn;
        }
        #endregion

        public string GetSectionType(string pstrTrialName, string pstrSectionID, string pstrVersionID)
        {
            try
            {
                SectionManagement objSecMgmt = new SectionManagement();
                string strSectionType = string.Empty;
                objSecMgmt.GetSectionType(pstrTrialName, pstrSectionID, pstrVersionID, ref strSectionType);
                return strSectionType;
            }
            catch (Exception exSetSectionType)
            {
                AccLogHandler.LogException(pstrTrialName, exSetSectionType);
                return null;
            }
        }


        public string GetVisitType(string pstrTrialName, string pstrVisitID, string pstrVersionID, string pstrSectionStatus)
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                string strVisitType = string.Empty;
                objVisitMgmt.GetVisitType(pstrTrialName, pstrVisitID, pstrVersionID, ref strVisitType);
                return strVisitType;
            }
            catch (Exception exSetSectionType)
            {
                AccLogHandler.LogException(pstrTrialName, exSetSectionType);
                return null;
            }
        }

        public int GetFormFlowInfo(string pstrTrialName, string pstrVersionID)
        {
            try
            {
                VisitManagement objVisitMgmt = new VisitManagement();
                return objVisitMgmt.GetFormFlowInfo(pstrTrialName, pstrVersionID);
            }
            catch (Exception exGetFormFlowInfo)
            {
                AccLogHandler.LogException(pstrTrialName, exGetFormFlowInfo);
                return 0;
            }
        }

        # region "GetSliderRange"
        /// <summary>
        /// Gets the slider start and end ramge
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrCodeListName"</param>
        /// <param name="pdblStartRange"></param>
        /// <param name="pdblEndRange"></param>
        /// <returns></returns>
        public bool GetSliderRange(string pstrTrialName, string pstrCodeListName, ref double pintStartRange, ref double pintEndRange, ref double pdblStepValue)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DataTable dtblRange = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery = "Select Min(StartRange), Max(EndRange), StepValue from CodeListsRange where codelistname='" + pstrCodeListName + "' GROUP BY StepValue ";
                dtblRange = objDBHelper.FillDataTable(strQuery);
                if (dtblRange.Rows.Count > 0)
                {
                    pintStartRange = Convert.ToDouble(dtblRange.Rows[0][0]);
                    pintEndRange = Convert.ToDouble(dtblRange.Rows[0][1]);
                    pdblStepValue = Convert.ToDouble(dtblRange.Rows[0][2]);
                }
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                return false;
            }
            finally
            {
                dtblRange = null;
            }
        }
        # endregion "GetSliderRange"

        # region "GetSliderPercentDiff"
        /// <summary>
        /// Gets the slider start and end ramge
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrCodeListName"</param>
        /// <param name="pdblStartRange"></param>
        /// <param name="pdblEndRange"></param>
        /// <returns></returns>
        public bool GetSliderPercentDiff(string pstrTrialName, string pstrCodeListName, ref string pstrCodeName, ref string pstrCodeDiff)
        {
            string strQuery = string.Empty;
            string strConnection = string.Empty;
            DataTable dtblRange = new DataTable();
            int intLoop = 0;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                
                strQuery = "Select Codelists.codename, (EndRange-StartRange)+1 as Diff from CodeListsRange INNER JOIN Codelists ";
                strQuery = strQuery + " ON CodeListsRange.codevalue = Codelists.codevalue ";
                strQuery = strQuery + " and CodeListsRange.codelistname = Codelists.codelistname where Codelists.codelistname = '" + pstrCodeListName + "' ";
                dtblRange = objDBHelper.FillDataTable(strQuery);
                if (dtblRange.Rows.Count > 0)
                {
                    for (intLoop = 0; intLoop < dtblRange.Rows.Count; intLoop++)
                    {
                        pstrCodeName = pstrCodeName + dtblRange.Rows[intLoop]["codename"] + ",";
                        pstrCodeDiff = pstrCodeDiff + dtblRange.Rows[intLoop]["Diff"] + ",";
                    }
                    pstrCodeName = pstrCodeName.TrimEnd(',');
                    pstrCodeDiff = pstrCodeDiff.TrimEnd(',');
                }
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                return false;
            }
            finally
            {
                dtblRange = null;
            }
        }
        # endregion "GetSliderPercentDiff"

        # region "CodeListsSelectedRange"
        /// <summary>
        /// Gets the slider start and end ramge
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrCodeListName"</param>
        /// <param name="pdblStartRange"></param>
        /// <param name="pdblEndRange"></param>
        /// <returns></returns>
        public bool GetCodeListsSelectedRange(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID, string pstrFieldID, string pstrSectionID, string pstrCodeListName, ref double pdblSelectedCodeValue)
        {
            string strQuery = string.Empty;
            string strResult = string.Empty;
            string strConnection = string.Empty;
            DataTable dtblRange = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                strQuery = "Select SELECTEDCODEVALUE from CodeListsSelectedRange where CRFOBJECTID = " + pstrCRFObjectID + " and VISITID = " + pstrVisitID + " and FIELDID = " + pstrFieldID + " and SECTIONID = " + pstrSectionID + " and CODELISTNAME= '" + pstrCodeListName + "'";
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                if (strResult == string.Empty)
                    pdblSelectedCodeValue = 0;
                else
                    pdblSelectedCodeValue = Convert.ToDouble(strResult);
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                return false;
            }
            finally
            {
                dtblRange = null;
            }
        }
        # endregion "CodeListsSelectedRange"

        # region "GetCodeListsValue"
        /// <summary>
        /// Gets the slider start and end ramge
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrCodeListName"</param>
        /// <param name="pdblStartRange"></param>
        /// <param name="pdblEndRange"></param>
        /// <returns></returns>
        public bool GetCodeListsValue(string pstrTrialName, string pstrCodeListName, double pdblSelectedCodeValue , ref string pstrCodeValue)
        {
            string strQuery = string.Empty;
            string strResult = string.Empty;
            string strConnection = string.Empty;
            DataTable dtblRange = new DataTable();
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            try
            {
                
                strQuery = "Select CodeValue from CodeListsRange where codelistname = '" + pstrCodeListName + "' and (" + pdblSelectedCodeValue + " between startrange and endrange)";
                strResult = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                if (strResult == string.Empty)
                    pstrCodeValue = "0";
                else
                    pstrCodeValue = strResult;
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                return false;
            }
            finally
            {
                dtblRange = null;
            }
        }
        # endregion "GetCodeListsValue"
        # region "SaveCodeListsSelectedRange"
        /// <summary>
        /// Gets the slider start and end ramge
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="pstrCodeListName"</param>
        /// <param name="pdblStartRange"></param>
        /// <param name="pdblEndRange"></param>
        /// <returns></returns>
        public bool SaveCodeListsSelectedRange(string pstrTrialName, string pstrCRFObjectID, string pstrVisitID,  string pstrSectionID, string pstrSectionName, DataTable dtblCodeList)
        {
            string strQuery = string.Empty;
            string strResult = string.Empty;
            string strConnection = string.Empty;
            string strTableName = "CRF_" + pstrSectionName;
            int lintExecuteResult = 0;
            DBHelper objDBHelper = new DBHelper(pstrTrialName);
            int intLoop = 0;
            try
            {
                
                //strQuery = "SELECT COUNT(*) FROM " + strTableName.ToString().Trim() + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "'";
                for (intLoop = 0; intLoop < dtblCodeList.Rows.Count; intLoop++)
                {
                    strQuery = "SELECT COUNT(*) FROM CodeListsSelectedRange WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND SECTIONID = '" + pstrSectionID + "' AND FIELDID = '" + dtblCodeList.Rows[intLoop]["FIELDID"].ToString() + "' AND CODELISTNAME = '" + dtblCodeList.Rows[intLoop]["CODELISTNAME"].ToString() + "'";
                    strResult = Convert.ToString(objDBHelper.ExecuteScalar(strQuery));
                    if (Convert.ToInt32(strResult) <= 0)
                    {
                        strQuery = "Insert into CodeListsSelectedRange(CRFOBJECTID,VISITID, SECTIONID, FIELDID, CODELISTNAME,SELECTEDCODEVALUE) Values(" + pstrCRFObjectID + "," + pstrVisitID + "," + pstrSectionID + ",'" + dtblCodeList.Rows[intLoop]["FIELDID"].ToString() + "','" + dtblCodeList.Rows[intLoop]["CODELISTNAME"].ToString() + "', " + dtblCodeList.Rows[intLoop]["SELECTEDCODEVALUE"].ToString() + ")";
                    }
                    else
                    {
                        strQuery = "UPDATE CodeListsSelectedRange SET SELECTEDCODEVALUE = " + dtblCodeList.Rows[intLoop]["SELECTEDCODEVALUE"].ToString() + " WHERE CRFOBJECTID = '" + pstrCRFObjectID + "' AND VISITID = '" + pstrVisitID + "' AND FIELDID = '" + dtblCodeList.Rows[intLoop]["FIELDID"].ToString() + "' AND SECTIONID = '" + pstrSectionID + "' AND CODELISTNAME = '" + dtblCodeList.Rows[intLoop]["CODELISTNAME"].ToString() + "'";
                    }   
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(strQuery);
                }
                return true;
            }
            catch (Exception ex)
            {
                AccLogHandler.LogMessage(pstrTrialName, ex.Message);
                return false;
            }
        }
        # endregion "SaveCodeListsSelectedRange"

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : GetCTRBACDetails
        Description : This method is used to get RBAC Details
        Author : GOWRISHANKAR S
        Arguments : string pstrTrialName, ref DataTable pdtRBAC
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        public void GetCTRBACDetails(string pstrTrialName, ref DataTable ptblRBAC)
        {
            ptblRBAC = new DataTable();
            string strSQL = string.Empty;
            DBHelper objDBHelper = new DBHelper();
            try
            {
                strSQL = "SELECT A.KEYNAME, A.KEYVALUE FROM CTRBAC A, CTTRIALS B WHERE B.TRIALNAME = '" + pstrTrialName.ToString().Trim() + "' AND " +
                          "A.TRIALID = B.TRIALID AND KEYNAME IN ('PwdExpiryDays', 'PwdExpiryWarningDays')";
                ptblRBAC = objDBHelper.FillDataTable(strSQL);
            }
            catch (Exception ExGetCTRBACDetails)
            {
                ptblRBAC.Dispose();
                AccLogHandler.LogException(pstrTrialName, ExGetCTRBACDetails);
            }
        }
    }
}
