/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : TRZ058
Module Name : Acceliant User Control
File Name : HeaderControl.ascx.cs
Type : User Interface
Description : This control is used to display in all modules
Author : R.SaravanaPerumal
Copyright : Trianz
Current Version : 1.0
Created on : 14-Nov-2013
Last Modified on : 
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          Change Description
1.0         21-Nov-2013     Trianz          Initial version     
-------------------------------------------------------------------------------------------------------------------------------
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using Acceliant.GlobalizationHandler;
using System.Data;
using Acceliant.DataHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;
using System.Text;
using System.Xml;

namespace Acceliant.AcceliantMaster.UserControl
{
    public partial class HeaderControl : System.Web.UI.UserControl
    {

        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strFilePath = string.Empty;
        string strSharedDrive = string.Empty;
        public string strClientID = string.Empty;
        public string strAccDataPath = System.Configuration.ConfigurationManager.AppSettings["DataFolderPath"].Trim();
        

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
            strTrialName = Convert.ToString(Session["TrialName"]);
            strLanguage = Convert.ToString(Session["Language"]);
            strLoginID = Convert.ToString(Session["LoginID"]);
            strClientID = Convert.ToString(Session["ClientID"]);
            strSharedDrive = System.Configuration.ConfigurationManager.AppSettings["AppServerIP"].Trim();
            Localization();
            GetTrialFilePath();
            GetUserNameAndRoleName();
         }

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
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strResouces = {"RES_LBL_USERNAME",
                                        "RES_LBL_ROLE"
                                       };

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strResouces);
                ViewState["USERNAME"] = dtblResources.Rows[0][1].ToString();
                ViewState["ROLENAME"] = dtblResources.Rows[1][1].ToString();
                
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
        #endregion

        #region Get User Name and Role
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetUserNameAndRoleName
        Description   : Method is used to get the User Name and Role
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        private void GetUserNameAndRoleName()
        {
            string strQuery = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection connection = null;
            IDataReader reader = null;
            string strActualTimeZone = string.Empty;
            try
            {
                objDBHelper = new DBHelper();
                connection = objDBHelper.GetConnObject();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery = "SELECT FIRSTNAME || ' ' || LASTNAME AS USERNAME, TIMEZONE,PICTURE,CTUSER.ROLEID,PICTURE, ";
                    strQuery = strQuery + "LOGONAME FROM CTUSER INNER JOIN CTROLE ON CTUSER.ROLEID = CTROLE.ROLEID AND CTUSER.CLIENTID = CTROLE.CLIENTID ";
                    strQuery = strQuery + "INNER JOIN CLIENTMASTER ON CLIENTMASTER.CLIENTID = CTUSER.CLIENTID WHERE LOGINID ='" + strLoginID.ToString() + "' AND  CTROLE.CLIENTID = '" + strClientID.ToString() + "'";
                }                   
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery = "SELECT CAST(FIRSTNAME AS VARCHAR) + ' ' + CAST(LASTNAME AS VARCHAR) AS USERNAME, TIMEZONE,PICTURE,CTUSER.ROLEID,PICTURE, ";
                    strQuery = strQuery + "LOGONAME FROM CTUSER INNER JOIN CTROLE ON CTUSER.ROLEID = CTROLE.ROLEID AND CTUSER.CLIENTID = CTROLE.CLIENTID ";
                    strQuery = strQuery + "INNER JOIN CLIENTMASTER ON CLIENTMASTER.CLIENTID = CTUSER.CLIENTID WHERE LOGINID ='" + strLoginID.ToString() + "' AND  CTROLE.CLIENTID = '" + strClientID.ToString() + "'";
                }
                reader = objDBHelper.ExecuteDataReader(strQuery, connection);
                while (reader.Read())
                {
                    if (Convert.ToString(reader["PICTURE"]) != string.Empty)
                        imgUser.ImageUrl = "~/viewfile.aspx?FilePath=" + strFilePath + "DefaultTrial" + "\\" + "UserImages\\" + reader["PICTURE"].ToString();
                    else
                        imgUser.ImageUrl = "../Images/user_photo.png";

                    if (Convert.ToString(reader["LOGONAME"]) != string.Empty && strTrialName == string.Empty)                      
                        imgLogo.ImageUrl = "~/viewfile.aspx?FilePath=\\\\" + strSharedDrive + "\\AcceliantData\\datafiles\\DefaultTrial\\UserImages\\" + reader["LOGONAME"].ToString();
                    else
                       imgLogo.ImageUrl = "~/viewfile.aspx?FilePath=" + strFilePath + strTrialName + "\\" + "logo.png";
                }
                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                reader.Close();
                connection.Close();
                AccLogHandler.LogException(strTrialName, ex);

            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (connection != null)
                {
                    connection = null;
                }
                if (reader != null)
                {
                    reader = null;
                }
            }
        }
        #endregion

        #region GetTrialFilePath
        /*
        ----------------------------------------------------------------------------------------------
        Function Name : GetTrialFilePath
        Description   : Method is used to get the file path
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : void
        ----------------------------------------------------------------------------------------------
        */
        public void GetTrialFilePath()
        {
            CTAdmin objCTAdmin = null;

            try
            {
                objCTAdmin = new CTAdmin();
                strFilePath = objCTAdmin.GetAttribDetails(strTrialName ==string.Empty?strClientID:strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
            }
            catch (Exception exTrialID)
            {
                AccLogHandler.LogException(strTrialName, exTrialID);
            }
            finally
            {
                if (objCTAdmin != null)
                {
                    objCTAdmin = null;
                }
            }
        }
        #endregion
     
    }
}