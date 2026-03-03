//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : PatientDAL.cs
//   CLASS NAME(S)	    : PatientDAL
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
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Configuration;
using Acceliant.Domain.Epro.Entities;
using Acceliant.infrastructure.data.epro;
using Acceliant.DataHandler;
/// <summary>
/// This class is used to retrive and update the patient information in to database.
/// </summary>
namespace Acceliant.infrastructure.data.epro
{
    public class PatientDAL
    {
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        /// <summary>
        /// This method is used to insert the patient information in to data base.
        /// </summary>
        /// <param name="TrialName"></param>
        /// <param name="patient"></param>
        /// <returns>patient</returns>
        public Patient RegisterPatient(string strTrialName, Patient patient)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            int lintExecuteResult = 0;
            int lintEMailCount = 0;
            int lintPatientId = 0;
            string lstrQuery = string.Empty;
            try
            {
                lstrQuery = "SELECT COUNT(*) FROM EPRO_PATIENT WHERE emailid = '" + patient.MailID + "'";
                lintEMailCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                if (lintEMailCount > 0)
                {
                    patient.ErrorMsg = "Email ID is Already Existed";
                }
                else
                {
                    if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT NVL(MAX(PATIENTID),0) + 1 FROM EPRO_PATIENT";
                    else if (Acceliant.DataHandler.Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT ISNULL(MAX(PATIENTID),0) + 1 FROM EPRO_PATIENT";
                    lintPatientId = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                    lstrQuery = "INSERT INTO EPRO_PATIENT (PATIENTID,FIRSTNAME,LASTNAME,SURNAME,ADDRESS,ALTERNATEADDRESS,CITY,STATE,ZIP,HOMEPHONE,";
                    lstrQuery = lstrQuery + "WORKPHONE,MOBILE,PREFFEREDMSGPHONE,SSN,DOB,";
                    if (Convert.ToString(patient.MaritalStatus) != string.Empty)
                        lstrQuery = lstrQuery + "MARRITALSTATUS,";
                    if (Convert.ToString(patient.Gender) != string.Empty)
                        lstrQuery = lstrQuery + "GENDER,";
                    lstrQuery = lstrQuery + "SITEID, EMAILID, STATUS)";
                    lstrQuery = lstrQuery + "Values (" + lintPatientId + ",'" + patient.FirstName + "','" + patient.LastName + "','" + patient.SurName + "',";
                    lstrQuery = lstrQuery + "'" + patient.Address + "','" + patient.AlternateAddress + "','" + patient.City + "','" + patient.State + "',";
                    lstrQuery = lstrQuery + "'" + patient.Zip + "','" + patient.HomePhone + "',";
                    lstrQuery = lstrQuery + "'" + patient.WorkPhone + "','" + patient.Mobile + "','" + patient.PrefferedMsgPhone + "','" + patient.SSN + "',";
                    lstrQuery = lstrQuery + "'" + patient.DOB + "',";
                    if (Convert.ToString(patient.MaritalStatus) != string.Empty)
                        lstrQuery = lstrQuery + "'" + patient.MaritalStatus + "',";
                    if (Convert.ToString(patient.Gender) != string.Empty)
                        lstrQuery = lstrQuery + "'" + patient.Gender + "',";
                    lstrQuery = lstrQuery + "'" + patient.SiteID + "','" + patient.MailID + "','2')";
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                    patient.PatientID = lintPatientId;
                }   
            }
            catch
            {
                throw;
            }
            return patient;
        }

        /// <summary>
        /// This method is used to update the patient information in to data base.
        /// </summary>
        /// <param name="TrialName"></param>
        /// <param name="patient"></param>
        /// <returns>isUpdated</returns>
        public bool UpdatePatientInfo(string strTrialName, Patient patient, ref string upErrorMsg)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            int lintExecuteResult = 0;
            int lintEMailCount = 0;
            bool isUpdated = false;
            string lstrQuery = string.Empty;
            try
            {
                lstrQuery = "SELECT COUNT(*) FROM EPRO_PATIENT WHERE emailid = '"+ patient.MailID +"' AND patientid <> " + patient.PatientID.ToString();
                lintEMailCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                if (lintEMailCount > 0)
                {
                    upErrorMsg = "Email ID is Already Existed";
                    isUpdated = false;
                }
                else
                {
                    lstrQuery = "UPDATE EPRO_PATIENT set FIRSTNAME = '" + patient.FirstName + "', LASTNAME = '" + patient.LastName + "', SURNAME = '" + patient.SurName + "',ADDRESS='" + patient.Address + "' ";
                    lstrQuery = lstrQuery + ",ALTERNATEADDRESS='" + patient.AlternateAddress + "', CITY='" + patient.City + "', STATE='" + patient.State + "', ZIP='" + patient.Zip + "', HOMEPHONE='"+patient.HomePhone+"', WORKPHONE='"+patient.WorkPhone+"' ";
                    lstrQuery = lstrQuery + ",MOBILE='" + patient.Mobile + "', PREFFEREDMSGPHONE='" + patient.PrefferedMsgPhone + "', SSN='" + patient.SSN + "', DOB='" + patient.DOB + "', MARRITALSTATUS='" + patient.MaritalStatus + "', GENDER='"+patient.Gender+"' ";
                    lstrQuery = lstrQuery + ",EMAILID='" + patient.MailID + "', NOOFQUESTIONS = '" + patient.NoOfQuestionsInVisitPage + "' WHERE PATIENTID = " + patient.PatientID.ToString();
                    lintExecuteResult = objDBHelper.ExecuteNonQuery(lstrQuery);
                    isUpdated = true;
                }
            }
            catch
            {
                throw;
            }
            return isUpdated;
        }

        /// <summary>
        /// This method is used to retrive the patient information from data base.
        /// </summary>
        /// <param name="pstrTrialName"></param>
        /// <param name="LoginID"></param>
        /// <returns>isUpdated</returns>
        public Patient GetPatientInfo(string pstrTrialName, string PatientID)
        {
            DBHelper objDBHelper = new DBHelper(pstrTrialName, SchemaName.EPRO);
            IDbConnection dconPatient = objDBHelper.GetConnObject();
            IDataReader drdrPatient = null;
            Patient patient = null;
            try
            {
                drdrPatient = objDBHelper.ExecuteDataReader("SELECT * FROM EPRO_PATIENT WHERE patientid = "+ PatientID, dconPatient, CommandType.Text);
                if (drdrPatient.Read())
                {
                    patient = FillPatient(ref drdrPatient);
                }
                drdrPatient.Dispose();
                drdrPatient = null;
                dconPatient.Close();
                objDBHelper = null;
            }
            catch
            {
                drdrPatient.Dispose();
                drdrPatient = null;
                dconPatient.Close();
                objDBHelper = null;
                throw;
            }
            return patient;
        }
        

        /// <summary>
        /// This method is used to read the patient information from data base and assings to patient object.
        /// </summary>
        /// <param name="drdrLinks"></param>
        /// <returns>patient</returns>IDataReader drdrLinks
        private Patient FillPatient(ref IDataReader drdrLinks)
        {
            Patient patient = new Patient();
            try
            {
                if(drdrLinks["PATIENTID"] != null && drdrLinks["PATIENTID"] != DBNull.Value)
                {
                    patient.PatientID = Convert.ToInt32(drdrLinks["PATIENTID"].ToString());
                }

                if(drdrLinks["FIRSTNAME"] != null && drdrLinks["FIRSTNAME"] != DBNull.Value)
                {
                    patient.FirstName = drdrLinks["FIRSTNAME"].ToString();
                }

                if(drdrLinks["LASTNAME"] != null && drdrLinks["LASTNAME"] != DBNull.Value)
                {
                    patient.LastName = drdrLinks["LASTNAME"].ToString();
                }

                if(drdrLinks["SURNAME"] != null && drdrLinks["SURNAME"] != DBNull.Value)
                {
                    patient.SurName = drdrLinks["SURNAME"].ToString();
                }

                if(drdrLinks["ADDRESS"] != null && drdrLinks["ADDRESS"] != DBNull.Value)
                {
                    patient.Address = drdrLinks["ADDRESS"].ToString();
                }

                if(drdrLinks["ALTERNATEADDRESS"] != null && drdrLinks["ALTERNATEADDRESS"] != DBNull.Value)
                {
                    patient.AlternateAddress = drdrLinks["ALTERNATEADDRESS"].ToString();
                }
                if(drdrLinks["CITY"] != null && drdrLinks["CITY"] != DBNull.Value)
                {
                    patient.City = drdrLinks["CITY"].ToString();
                }

                if(drdrLinks["STATE"] != null && drdrLinks["STATE"] != DBNull.Value)
                {
                    patient.State = drdrLinks["STATE"].ToString();
                }
                if(drdrLinks["ZIP"] != null && drdrLinks["ZIP"] != DBNull.Value)
                {
                    patient.Zip = drdrLinks["ZIP"].ToString();
                }
                if(drdrLinks["HOMEPHONE"] != null && drdrLinks["HOMEPHONE"] != DBNull.Value)
                {
                    patient.HomePhone = drdrLinks["HOMEPHONE"].ToString();
                }
                if(drdrLinks["WORKPHONE"] != null && drdrLinks["WORKPHONE"] != DBNull.Value)
                {
                    patient.WorkPhone = drdrLinks["WORKPHONE"].ToString();
                }
                if(drdrLinks["MOBILE"] != null && drdrLinks["MOBILE"] != DBNull.Value)
                {
                    patient.Mobile = drdrLinks["MOBILE"].ToString();
                }
                if(drdrLinks["PREFFEREDMSGPHONE"] != null && drdrLinks["PREFFEREDMSGPHONE"] != DBNull.Value)
                {
                    patient.PrefferedMsgPhone = drdrLinks["PREFFEREDMSGPHONE"].ToString();
                }
                if(drdrLinks["SSN"] != null && drdrLinks["SSN"] != DBNull.Value)
                {
                    patient.SSN = drdrLinks["SSN"].ToString();
                }
                if(drdrLinks["DOB"] != null && drdrLinks["DOB"] != DBNull.Value)
                {
                    patient.DOB = Convert.ToDateTime(drdrLinks["DOB"]).ToString("dd-MMM-yyyy");
                }
                if(drdrLinks["MARRITALSTATUS"] != null && drdrLinks["MARRITALSTATUS"] != DBNull.Value)
                {
                    patient.MaritalStatus = Convert.ToInt32(drdrLinks["MARRITALSTATUS"].ToString());
                }
                if(drdrLinks["GENDER"] != null && drdrLinks["GENDER"] != DBNull.Value)
                {
                    patient.Gender = Convert.ToInt32(drdrLinks["GENDER"].ToString());
                }
                if(drdrLinks["SITEID"] != null && drdrLinks["SITEID"] != DBNull.Value)
                {
                    patient.SiteID = Convert.ToInt32(drdrLinks["SITEID"].ToString());
                }
                if(drdrLinks["EMAILID"] != null && drdrLinks["EMAILID"] != DBNull.Value)
                {
                    patient.MailID = drdrLinks["EMAILID"].ToString();
                }
                if(drdrLinks["NOOFQUESTIONS"] != null && drdrLinks["NOOFQUESTIONS"] != DBNull.Value)
                {
                    patient.NoOfQuestionsInVisitPage = Convert.ToInt32(drdrLinks["NOOFQUESTIONS"]);
                }
            }
            catch
            {
                throw;
            }
            return patient;
        }
    }
}
