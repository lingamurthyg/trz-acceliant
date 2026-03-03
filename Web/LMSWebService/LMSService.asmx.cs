using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.IO;
using System.Data;
using Acceliant.LogHandler;
using Acceliant.DataHandler;

namespace Acceliant.LMSWebService
{
    /// <summary>
    /// Summary description for LMSService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class LMSService : System.Web.Services.WebService
    {

        /// <summary>
        /// Helps to get all role information
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strRoleIDs"></param>
        /// <param name="strRoleNames"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        [WebMethod(Description = "This method accepts trialName as input parameter from GyaanEdu™ and returns role information for the trial name from Acceliant™.")]
        public bool GetAllRoles(string strTrialName, ref string[] strRoleIDs, ref string[] strRoleNames, ref string strErrorMsg)
        {
            try
            {
                string strDSNName = string.Empty;
                string strUID = string.Empty;
                string strPWD = string.Empty;
                string strSQL = "SELECT ROLEID,ROLENAME FROM CTROLE WHERE ISDELETED = 0 ORDER BY UPPER(ROLENAME)";

                //Getting ODBC connection details
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DataTable dtRoleDetails = objDBHelper.FillDataTable(strSQL);
                strRoleIDs = new string[dtRoleDetails.Rows.Count];
                strRoleNames = new string[dtRoleDetails.Rows.Count];
                for (int rCou = 0; rCou < dtRoleDetails.Rows.Count; rCou++)
                {
                    strRoleIDs[rCou] = dtRoleDetails.Rows[rCou]["ROLEID"].ToString();
                    strRoleNames[rCou] = dtRoleDetails.Rows[rCou]["ROLENAME"].ToString();
                }
                return true;
            }
            catch (Exception objEx)
            {
                strErrorMsg = objEx.Message;
                return false;
            }
        }

        /// <summary>
        /// Helps to get all site information
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strSiteIDs"></param>
        /// <param name="strSiteIdentifiers"></param>
        /// <param name="strSiteNames"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        [WebMethod(Description = "This method accepts trialName as input parameter from GyaanEdu™ and returns site information for the trial name from Acceliant™.")]
        public bool GetAllSites(string strTrialName, ref string[] strSiteIDs, ref string[] strSiteIdentifiers, ref string[] strSiteNames, ref string strErrorMsg)
        {
            try
            {
                string strDSNName = string.Empty;
                string strUID = string.Empty;
                string strPWD = string.Empty;
                string strSQL = "SELECT SITEID,SITEIDENTIFIER,SITENAME FROM SITE";

                //Getting ODBC connection details
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DataTable dtSiteDetails = objDBHelper.FillDataTable(strSQL);

                strSiteIDs = new string[dtSiteDetails.Rows.Count];
                strSiteIdentifiers = new string[dtSiteDetails.Rows.Count];
                strSiteNames = new string[dtSiteDetails.Rows.Count];

                for (int rCou = 0; rCou < dtSiteDetails.Rows.Count; rCou++)
                {
                    strSiteIDs[rCou] = dtSiteDetails.Rows[rCou]["SITEID"].ToString();
                    strSiteIdentifiers[rCou] = dtSiteDetails.Rows[rCou]["SITEIDENTIFIER"].ToString();
                    strSiteNames[rCou] = dtSiteDetails.Rows[rCou]["SITENAME"].ToString();
                }
                return true;
            }
            catch (Exception objEx)
            {
                strErrorMsg = objEx.Message;
                return false;
            }
        }

        /// <summary>
        /// Helps to get all user information
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strUserIDs"></param>
        /// <param name="strFirstNames"></param>
        /// <param name="strLastNames"></param>
        /// <param name="strEmailIDs"></param>
        /// <param name="strStatus"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        [WebMethod(Description = "This method accepts trialName as input parameter from GyaanEdu™ and returns user information for the trial name from Acceliant™.")]
        public bool GetAllUsers(string strTrialName, ref string[] strUserIDs, ref string[] strFirstNames,
                                ref string[] strLastNames, ref string[] strEmailIDs, ref string[] strStatus, ref string[] strRoleIDs,
                                ref string strErrorMsg, ref bool[] blnUserPassStatus)
        {
            try
            {
                string strDSNName = string.Empty;
                string strUID = string.Empty;
                string strPWD = string.Empty;
                string strSQL = "SELECT ROLEID, LOGINID, FIRSTNAME, LASTNAME, EMAILID, ISACTIVE STATUS, LMSPASSSTATUS FROM CTUSER";
                //Getting ODBC connection details
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DataTable dtUserDetails = objDBHelper.FillDataTable(strSQL);
                strUserIDs = new string[dtUserDetails.Rows.Count];
                strFirstNames = new string[dtUserDetails.Rows.Count];
                strLastNames = new string[dtUserDetails.Rows.Count];
                strEmailIDs = new string[dtUserDetails.Rows.Count];
                strStatus = new string[dtUserDetails.Rows.Count];
                strRoleIDs = new string[dtUserDetails.Rows.Count];
                blnUserPassStatus = new bool[dtUserDetails.Rows.Count];

                for (int rCou = 0; rCou < dtUserDetails.Rows.Count; rCou++)
                {
                    strUserIDs[rCou] = dtUserDetails.Rows[rCou]["LOGINID"].ToString();
                    strFirstNames[rCou] = dtUserDetails.Rows[rCou]["FIRSTNAME"].ToString();
                    strLastNames[rCou] = dtUserDetails.Rows[rCou]["LASTNAME"].ToString();
                    strEmailIDs[rCou] = dtUserDetails.Rows[rCou]["EMAILID"].ToString();
                    strStatus[rCou] = dtUserDetails.Rows[rCou]["STATUS"].ToString();
                    strRoleIDs[rCou] = dtUserDetails.Rows[rCou]["ROLEID"].ToString();

                    if (dtUserDetails.Rows[rCou]["LMSPASSSTATUS"].ToString() == "1")
                        blnUserPassStatus[rCou] = true;
                    else
                        blnUserPassStatus[rCou] = false;
                }
                return true;
            }
            catch (Exception objEx)
            {
                strErrorMsg = objEx.Message;
                return false;
            }
        }

        /// <summary>
        /// Helps to get an user information
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strUserID"></param>
        /// <param name="strRoleID"></param>
        /// <param name="strSiteIDs"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        [WebMethod(Description = "This method accepts trialName and userid as input parameters from GyaanEdu™ and returns the given user information from Acceliant™.")]
        public bool GetUserDetails(string strTrialName, string strUserID, ref string strRoleID, ref string strSiteIDs, ref string strErrorMsg)
        {
            try
            {
                
                string strDSNName = string.Empty;
                string strUID = string.Empty;
                string strPWD = string.Empty;
                //string strSQL = " SELECT DISTINCT ROLEID, USERSITEIDS FROM CTUSER C, CTUSERROLESITE CU  WHERE C.LOGINID = '" + strUserID + "' AND CU.LOGINID = C.LOGINID ";
                string strSQL = "SELECT ROLEID FROM CTUSER WHERE LOGINID = '" + strUserID + "' ";
                //Getting ODBC connection details
                DBHelper objDBHelper = new DBHelper(strTrialName);

                strRoleID = Convert.ToString(objDBHelper.ExecuteScalar(strSQL));
                Acceliant.CoreLibrary.User objUser = new CoreLibrary.User("LMSSERVICE");
                strSiteIDs = objUser.GetUserSiteIds(strTrialName, strUserID);
                return true;
            }
            catch (Exception objEx)
            {
                strErrorMsg = objEx.Message;
                return false;
            }
        }

        /// <summary>
        /// Helps to update LMS passstatus
        /// </summary>
        /// <param name="strTrialName"></param>
        /// <param name="strLoginID"></param>
        /// <param name="status"></param>
        /// <param name="strErrorMsg"></param>
        /// <returns></returns>
        [WebMethod(Description = "This method accepts trialName and loginid as input parameters from GyaanEdu™ and updates the LMS passstatus for the given loginid in Acceliant™.")]
        public bool UpdatePassStatus(string strTrialName, string strLoginID, int status, ref string strErrorMsg)
        {
            try
            {
                string strDSNName = string.Empty;
                string strUID = string.Empty;
                string strPWD = string.Empty;
                string strSQL = "UPDATE CTUSER SET LMSPASSSTATUS=" + status.ToString().Trim() + " WHERE LOGINID='" + strLoginID.Trim() + "'";

                //Getting ODBC connection details
                DBHelper objDBHelper = new DBHelper(strTrialName);
                objDBHelper.ExecuteNonQuery(strSQL);
                return true;
            }
            catch (Exception objEx)
            {
                strErrorMsg = objEx.Message;
                return false;
            }
        }

        [WebMethod(Description = "This method accepts trialName and loginid as input parameters from GyaanEdu™ and kills the session for the given loginid in Acceliant™.")]
        public bool LogoutUserSession(string strTrialName, string strLoginID, ref string strErrorMsg)
        {
            try
            {
                string strDSNName = string.Empty;
                string strUID = string.Empty;
                string strPWD = string.Empty;
                string strSQL = "DELETE FROM SESSIONINFO WHERE LOGINID='" + strLoginID.Trim() + "'";

                //Getting ODBC connection details
                DBHelper objDBHelper = new DBHelper(strTrialName);
                objDBHelper.ExecuteNonQuery(strSQL);
                return true;
            }
            catch (Exception objEx)
            {
                strErrorMsg = objEx.Message;
                return false;
            }
        }
        #region Private methods

        private void WriteErrorLog(string strMessage)
        {
            StreamWriter objSW;
            objSW = File.AppendText("C:\\LMSServiceErrors.Log");
            objSW.WriteLine(System.DateTime.Now.ToString("MM-dd-yyyy hh:mm:ss") + " " + strMessage);
            objSW.Close();
        }
        #endregion
    }
}
