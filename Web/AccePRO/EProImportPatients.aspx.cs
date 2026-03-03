/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : AccePRO
File Name : EProImportPatients.aspx.cs
Type : User Interface 
Description : Thsi page is used to import epro patients
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Feb-2013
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
using System.Text;
using System.Data;
using System.Data.OleDb;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using EProCommonLib;
namespace Acceliant.AccePRO
{
    public partial class EProImportPatients : System.Web.UI.Page
    {
        DataTable dtblExcel = new DataTable();
        string strFileName = string.Empty;
        string strFileExtension = string.Empty;
        string strBasePath = string.Empty;
        string strTrialName = string.Empty;
        string strLoginID = string.Empty;
        string strLanguage = string.Empty;
        string strDownloadDirectory = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strSelectFileToImport = string.Empty;
        string strSelectExcelFileToImport = string.Empty;
        string strImported = string.Empty;
        string strSameMailExist = string.Empty;
        string strMailAssociatedwithOtherUser = string.Empty;
        string strImvalidMobileNumberAlert = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                CTAdmin objCTAdmin = new CTAdmin();
                strBasePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                strDownloadDirectory = strBasePath + strTrialName + "\\" + "Temp" + "\\" + "Template\\ImportTemplate.xlsx";
                lkbImportFile.Attributes.Add("onclick", "javascript:DownloadFile('" + Server.UrlEncode(strDownloadDirectory) + "')");
                Localization();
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
            string lstrImportPatients = string.Empty;
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                lstrImportPatients = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EIMPORTPATIENTS", ref lstrResourceDesc);
                this.Page.Title = lstrImportPatients;
                lblHeading.Text = lstrImportPatients;
                lblImportLegend.Text = lstrImportPatients;
                lblDownloadTemplate.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_DOWNLOADTEMPLATE", ref lstrResourceDesc);
                lkbImportFile.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_IMPORTXLS", ref lstrResourceDesc);
                lblReadBefImport.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_READINSTBEFIMPORT", ref lstrResourceDesc);
                cmdImport.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_BTN_IMPORT", ref lstrResourceDesc);
                lblImport.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_EPROSELECTAFILE", ref lstrResourceDesc);
                lblSeperator1.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_COLON", ref lstrResourceDesc);
                strSelectFileToImport = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELECTFILETOIMPORT", ref lstrResourceDesc);
                strSelectExcelFileToImport = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_SELECTEXCELFILETOIMPORT", ref lstrResourceDesc);
                strImported = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_IMPORTSUCCESS", ref lstrResourceDesc);
                strSameMailExist = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MAILIDEXIST", ref lstrResourceDesc);
                strMailAssociatedwithOtherUser = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_MAILIDALREADYEXIST", ref lstrResourceDesc);
                strImvalidMobileNumberAlert = objGlobalization.GetResourceLabel(strLanguage, "RES_MSG_MOBILEONLYNUMBERS", ref lstrResourceDesc);
                lblMsgMandatory.Text = objGlobalization.GetResourceLabel(strLanguage, "RES_LBL_REQFIELDSMARKEDWITHASTERIK", ref lstrResourceDesc);
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
            }
        }

        protected void cmdImport_Click(object sender, EventArgs e)
        {
            ImportPatients();
        }

        #region "User Defined Functions"
        /*
        ---------------------------------------------------------------------------------------------------------------------------------
        Function Name	: ImportPatients
        Description	    : This function will import the patient details into db
        Author		    : GOWRISHANKAR S
        Arguments	    : None
        Returns		    : None   
        ---------------------------------------------------------------------------------------------------------------------------------
        */
        private void ImportPatients()
        {
            string strUploadDirectory = string.Empty;
            string strDestination = string.Empty;
            string strSiteIdentifier = string.Empty;
            string strSelectQuery = string.Empty;
            string strConnection = string.Empty;
            string strEproConnection = string.Empty;
            string strResult = string.Empty;
            StringBuilder strInsert = new StringBuilder();
            int intSiteID = 0;
            string PatientDOB = string.Empty;
            int lintExecuteResult = 0;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DBHelper objEPRODBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
                strFileName = hinfExcelImport.FileName;
                strUploadDirectory = strBasePath + strTrialName + "\\" + "Temp\\";
                strDestination = strUploadDirectory + "\\" + strFileName;
                strFileExtension = System.IO.Path.GetExtension(strFileName);
                strFileExtension = strFileExtension.ToUpper();

                if (strFileName == "")
                {
                    MessageBox.Show(strSelectFileToImport);
                    return;
                }
                if (strFileExtension.Trim() != ".XLSX")
                {
                    MessageBox.Show(strSelectExcelFileToImport);
                    return;
                }



                #region "Remove if Same file Exists"
                FileInfo TheFile = new FileInfo(strDestination);
                if (TheFile.Exists)
                    File.Delete(strDestination);
                #endregion "Remove if Same file Exists"
                hinfExcelImport.PostedFile.SaveAs(strDestination);

                if (VerifyPatientsData(strDestination))
                {
                    for (int i = 0; i < dtblExcel.Rows.Count; i++)
                    {
                        strSiteIdentifier = dtblExcel.Rows[i]["SITEID"].ToString();
                        if (strSiteIdentifier != string.Empty)
                        {
                            strSelectQuery = "SELECT SITEID FROM SITE WHERE SITEIDENTIFIER = '" + strSiteIdentifier.Trim() + "'";
                            intSiteID = Convert.ToInt32(objDBHelper.ExecuteScalar(strSelectQuery));

                            PatientDOB = string.Format(dtblExcel.Rows[i]["DOB"].ToString());
                            PatientDOB = PatientDOB.Replace("12:00:00 AM", "");

                            string strAddress = string.Format(dtblExcel.Rows[i]["ADDRESS"].ToString());
                            strAddress = strAddress.Replace("12:00:00 AM", "");

                            string strAlternateAddress = string.Format(dtblExcel.Rows[i]["ALTERNATEADDRESS"].ToString());
                            strAlternateAddress = strAlternateAddress.Replace("12:00:00 AM", "");

                            #region "Insert into DB"
                            strInsert.Length = 0;
                            strInsert.Append("INSERT INTO EPRO_PATIENT (PATIENTID,FIRSTNAME,LASTNAME,SURNAME,ADDRESS,ALTERNATEADDRESS,");
                            strInsert.Append("CITY,STATE,ZIP,HOMEPHONE,WORKPHONE,MOBILE,PREFFEREDMSGPHONE,SSN,DOB,MARRITALSTATUS,");
                            strInsert.Append("GENDER,SITEID,STATUS,EMAILID,NOOFQUESTIONS) ");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strInsert.Append("Values ((SELECT NVL(MAX(PATIENTID),0) + 1 FROM EPRO_PATIENT), ");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strInsert.Append("Values ((SELECT ISNULL(MAX(PATIENTID), 0) + 1 FROM EPRO_PATIENT), ");

                            strInsert.Append("'" + dtblExcel.Rows[i]["FIRSTNAME"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["LASTNAME"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["INITIALS"].ToString() + "', ");
                            strInsert.Append("'" + strAddress.ToString() + "', ");
                            strInsert.Append("'" + strAlternateAddress.ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["CITY"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["STATE"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["ZIP"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["HOMEPHONE"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["WORKPHONE"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["MOBILE"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["PREFERREDMSGPHONE"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["SSN"].ToString() + "', ");
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strInsert.Append("to_date('" + PatientDOB + "','MM-DD-YYYY HH24:MI:SS'),");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                strInsert.Append(" CONVERT(DATETIME,'" + PatientDOB + "',110),");

                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strInsert.Append("'" + dtblExcel.Rows[i]["MARITALSTATUS"].ToString() + "', ");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            {
                                if (dtblExcel.Rows[i]["MARITALSTATUS"].ToString() != string.Empty)
                                    strInsert.Append("'" + dtblExcel.Rows[i]["MARITALSTATUS"].ToString() + "', ");
                                else
                                    strInsert.Append("NULL, ");
                            }
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                strInsert.Append("'" + dtblExcel.Rows[i]["GENDER"].ToString() + "', ");
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            {
                                if (dtblExcel.Rows[i]["GENDER"].ToString() != string.Empty)
                                    strInsert.Append("'" + dtblExcel.Rows[i]["GENDER"].ToString() + "', ");
                                else
                                    strInsert.Append("NULL, ");
                            }
                            strInsert.Append("'" + intSiteID.ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["STATUS"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["EMAILID"].ToString() + "', ");
                            strInsert.Append("'" + dtblExcel.Rows[i]["NOOFQUESTIONS"].ToString() + "' ");
                            strInsert.Append(")");
                            lintExecuteResult = objEPRODBHelper.ExecuteNonQuery(strInsert.ToString());
                            #endregion "Insert into DB"
                        }

                    }
                    MessageBox.Show(strImported);
                }
                #region "Delete the temp file before exit"
                FileInfo RemoveCopiedFile = new FileInfo(strDestination);
                if (RemoveCopiedFile.Exists)
                    File.Delete(strDestination);
                #endregion "Delete the temp file before exit"
            }
            catch (Exception ExImportPatients)
            {
                AccLogHandler.LogException(strTrialName, ExImportPatients);
            }
            finally
            {
            }

        }
        /*
        ---------------------------------------------------------------------------------------------------------------------------------
        Function Name	: VerifyPatientsData
        Description	    : This function will verify the patient details
        Author		    : GOWRISHANKAR S
        Arguments	    : strDestination - to load the file from server path
        Returns		    : boolean
        ---------------------------------------------------------------------------------------------------------------------------------
        */
        private bool VerifyPatientsData(string strDestination)
        {
            string strExcelCon = string.Empty;
            bool blnVerification = true;
            bool blnMailVerification = true;
            StringBuilder strMessage = new StringBuilder();
            DataTable dtblExcelMail = new DataTable();
            int intMailCount = 0;
            string strSelect = string.Empty;
            string strResult = string.Empty;
            string lstrMobileNumber = string.Empty;
            try
            {
                DBHelper objEPRODBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
                OleDbConnection dconExcel = new OleDbConnection();
                OleDbCommand dcmdExcel = new OleDbCommand();
                OleDbDataAdapter dadpExcel = new OleDbDataAdapter();
                strExcelCon = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strDestination + ";Extended Properties=Excel 8.0";
                dconExcel.ConnectionString = strExcelCon;
                dcmdExcel.Connection = dconExcel;
                dcmdExcel.CommandText = "SELECT FIRSTNAME, LASTNAME, INITIALS, ADDRESS, ALTERNATEADDRESS, CITY, STATE, ZIP, HOMEPHONE, WORKPHONE, MOBILE, PREFERREDMSGPHONE, SSN, DOB, MARITALSTATUS, GENDER, SITEID, '2' as STATUS, EMAILID, '0' as NOOFQUESTIONS FROM [Import$]";
                dadpExcel.SelectCommand = dcmdExcel;
                dadpExcel.Fill(dtblExcel);
                dtblExcelMail = dtblExcel;
                strMessage.Length = 0;
                blnMailVerification = true;
                for (int i = 0; i < dtblExcel.Rows.Count; i++)
                {
                    intMailCount = 0;
                    for (int j = 0; j < dtblExcelMail.Rows.Count; j++)
                    {
                        if (dtblExcel.Rows[i]["EMAILID"].ToString() != string.Empty && dtblExcelMail.Rows[j]["EMAILID"].ToString() != string.Empty)
                        {
                            if (dtblExcel.Rows[i]["EMAILID"].ToString() == dtblExcelMail.Rows[j]["EMAILID"].ToString())
                            {
                                intMailCount++;
                            }
                        }
                    }
                    if (intMailCount > 1)
                    {

                        blnMailVerification = false;
                    }

                }
                if (!blnMailVerification)
                {

                    MessageBox.Show(strSameMailExist);
                    blnVerification = false;
                }
                else
                {
                    //Following Block of code added to fix BugID 2148
                    //Added by Gowrishankar S on 13-Dec-2011
                    #region "ValidateMailId against DB"
                    intMailCount = 0;
                    for (int j = 0; j < dtblExcel.Rows.Count; j++)
                    {
                        if (Convert.ToString(dtblExcel.Rows[j]["EMAILID"]) != string.Empty)
                        {
                            strSelect = "SELECT COUNT(PATIENTID) as CNT FROM EPRO_PATIENT WHERE EMAILID = '" + Convert.ToString(dtblExcel.Rows[j]["EMAILID"]) + "'";
                            intMailCount = Convert.ToInt32(objEPRODBHelper.ExecuteScalar(strSelect));
                            if (intMailCount != 0)
                                blnMailVerification = false;
                        }
                    }
                    if (!blnMailVerification)
                    {
                        MessageBox.Show(strMailAssociatedwithOtherUser);
                        blnVerification = false;
                    }
                    #endregion "ValidateMailId against DB"
                }
                if (blnVerification)
                {
                    for (int j = 0; j < dtblExcel.Rows.Count; j++)
                    {
                        lstrMobileNumber = Convert.ToString(dtblExcel.Rows[j]["MOBILE"]).Trim();
                        if (lstrMobileNumber != string.Empty)
                        {
                            //bool isNum = System.Text.RegularExpressions.Regex.IsMatch(lstrMobileNumber, @"^\d{10}$");
                            bool isNum = System.Text.RegularExpressions.Regex.IsMatch(lstrMobileNumber, @"\d{11}|\d{10}");
                            if (!isNum)
                            {
                                MessageBox.Show(strImvalidMobileNumberAlert);
                                blnVerification = false;
                            }
                        }
                    }
                }
            }
            catch (Exception ExVerifyPatientsData)
            {
                AccLogHandler.LogException(strTrialName, ExVerifyPatientsData);
                //MessageBox.Show("Error : " + ex.Message);
                blnVerification = false;
            }
            finally
            {
            }
            return blnVerification;
        }
        #endregion "User Defined Functions"
    }
}