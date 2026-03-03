//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : PatientPreseter.cs
//   CLASS NAME(S)	    : PatientPreseter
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
using Acceliant.Epro.Gateways;
using Acceliant.Domain.Epro.Entities;
using Acceliant.Epro.Contracts;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;

/// <summary>
/// This class is used to storing and retriving the patient details.
/// </summary>
namespace Acceliant.Epro.Presenters
{
    public class PatientPreseter
    {
        IPatientView _patientView;
        /// <summary>
        /// Overload Cunstructor with interface IPatientView
        /// </summary>
        /// <param name="patientView">Interface</param>
        public PatientPreseter(IPatientView patientView)
        {
            _patientView = patientView;
        }
        /// <summary>
        /// Cunstructor
        /// </summary>        
        public PatientPreseter()
        {

        }

        /// <summary>
        /// This method for storing the patient details into database.
        /// </summary>
        /// <param name="TrialName"></param>
        
        public void RegisterPatient(string TrialName)
        {
            try
            {
                PatientRequest request = new PatientRequest();
                request.PatientInfo = GetPatientInfo();
                request.TrialName = TrialName;
                //Call the service to register patient which return bool value.
                bool result = EproServiceGateway.RegisterPatient(request);
                if (!result)
                {
                    if (request.PatientInfo.ErrorMsg != null)
                    {
                        _patientView.Message = request.PatientInfo.ErrorMsg;
                    }
                }
            }
            catch (Exception ex)
            {
                _patientView.Message = ex.Message;
            }
        }

        /// <summary>
        /// This methd is used to Retrive the patient profile.
        /// </summary>
        /// <param name="TrialName"></param>
        /// <param name="LoginID"></param>
        /// <returns>Patint Object</returns>
        public Patient RetrieveProfile(string TrialName, string PatientID)
        {
            try
            {
                PatientRequest request = new PatientRequest();
                request.LoginID = PatientID;
                request.TrialName = TrialName;
                PatientResponse response = EproServiceGateway.RetrieveProfile(request);
                return response.PatientInfo;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// This method for updating the patient details in to database.
        /// </summary>
        /// <param name="TrialName"></param>
        /// <param name="patient"></param>
        /// <param name="updateMsg"></param>
        /// <returns></returns>
        public bool UpdateProfile(string TrialName, Patient patient, ref string updateMsg)
        {
            try
            {
                PatientRequest request = new PatientRequest();
                PatientResponse response = new PatientResponse();
                request.PatientInfo = patient;
                request.TrialName = TrialName;
                response.IsOperationSucceeded = EproServiceGateway.UpdateProfile(request);
                updateMsg = request.PatientInfo.ErrorMsg;
                return response.IsOperationSucceeded;
            }
            catch
            {
                throw;
            }
        }

        /// <summary>
        /// This method for retriving the patient details from database.
        /// </summary>
        /// <returns>patient</returns>
        private Patient GetPatientInfo()
        {
            Patient patient = new Patient();
            patient.FirstName = _patientView.FirstName;
            patient.LastName = _patientView.LastName;
            patient.SurName = _patientView.SurName;
            patient.Address = _patientView.Address;
            patient.AlternateAddress = _patientView.AlternateAddress;
            patient.City = _patientView.City;
            patient.State = _patientView.State;
            patient.Zip = _patientView.Zip;
            patient.HomePhone = _patientView.HomePhone;
            patient.WorkPhone = _patientView.WorkPhone;
            patient.Mobile = _patientView.Mobile;
            patient.PrefferedMsgPhone = _patientView.PrefferedMsgPhone;
            patient.SSN = _patientView.SSN;
            patient.MailID = _patientView.MailID;
            if (!String.IsNullOrEmpty(_patientView.DOB))
            {
                string[] dt = _patientView.DOB.Split('-');
                patient.DOB = Convert.ToDateTime(dt[1] + "/" + dt[0] + "/" + dt[2]).ToString("dd-MMM-yyyy");

            }

            if (!String.IsNullOrEmpty(_patientView.MaritalStatus))
            {
                if(_patientView.MaritalStatus != "-1")
                {
                    patient.MaritalStatus = Convert.ToInt32(_patientView.MaritalStatus);
                }
                
            }
            if (!String.IsNullOrEmpty(_patientView.Gender))
            {
                if(_patientView.Gender != "-1")
                {
                    patient.Gender = Convert.ToInt32(_patientView.Gender);
                }
            }
            if (!String.IsNullOrEmpty(_patientView.SiteID))
            {
                patient.SiteID = Convert.ToInt32(_patientView.SiteID);
            }
            return patient;
        }

    }
}
