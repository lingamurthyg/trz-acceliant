//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : PatientService.cs
//   CLASS NAME(S)	    : PatientService
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 20-Sep-2010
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
using Acceliant.infrastructure.data.epro;
using Acceliant.Epro.Contracts;
using Acceliant.Domain.Epro.Entities;
using Microsoft.Practices.EnterpriseLibrary.Caching;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;


namespace Acceliant.Domain.Epro
{
    /// <summary>
    /// This class is used to register, updated and retrive the patient profile.
    /// </summary>
    public class PatientService : IPatientService
    {

        /// <summary>
        /// This method id used to register the patient in epro.
        /// </summary>
        /// <param name="request">PatientRequest</param>
        /// <returns>true if success else false.</returns>
        public bool RegisterPatient(PatientRequest request)
        {
            PatientResponse response = new PatientResponse();
            ;
            try
            {
                PatientDAL patientDAL = new PatientDAL();
                Patient patient = patientDAL.RegisterPatient(request.TrialName, request.PatientInfo);
                if(patient.PatientID > 0)
                {
                    response.PatientID = patient.PatientID;
                    response.HasErrors = false;
                    response.IsOperationSucceeded = true;
                }
            }
            catch(Exception ex)
            {

                throw;
            }
            return response.IsOperationSucceeded;
        }

        /// <summary>
        /// This method id used to fetch the patient details.
        /// </summary>
        /// <param name="request">PatientRequest i.e Patient ID and Trial Name</param>
        /// <returns>PatientResponse</returns>
        public PatientResponse RetrieveProfile(PatientRequest request)
        {
            PatientResponse response = new PatientResponse();
            ;
            try
            {
                Patient patient = null;

                ICacheManager cache = EnterpriseLibraryContainer.Current.GetInstance<ICacheManager>();
                patient = (Patient)cache[request.TrialName + request.LoginID];
                if(patient == null)
                {
                    PatientDAL patientDAL = new PatientDAL();
                    patient = patientDAL.GetPatientInfo(request.TrialName, request.LoginID);
                    cache.Add(request.TrialName + request.LoginID, patient);
                }
                if(patient != null)
                {
                    response.PatientInfo = patient;
                    response.HasErrors = false;
                    response.IsOperationSucceeded = true;
                }
                else
                {
                    response.HasErrors = true;
                    response.IsOperationSucceeded = false;
                }
            }
            catch(Exception ex)
            {
                throw;
            }
            return response;
        }

        /// <summary>
        /// This method id used to update the patient details.
        /// </summary>
        /// <param name="request">PatientRequest</param>
        /// <returns>true if success else false.</returns>
        public bool UpdateProfile(PatientRequest request)
        {
            PatientResponse response = new PatientResponse();
            ;
            try
            {
                string Msg = string.Empty;
                PatientDAL patientDAL = new PatientDAL();
                response.IsOperationSucceeded = patientDAL.UpdatePatientInfo(request.TrialName, request.PatientInfo, ref Msg);
                if(response.IsOperationSucceeded)
                {
                    ICacheManager cache = EnterpriseLibraryContainer.Current.GetInstance<ICacheManager>();
                    cache.Remove(request.TrialName + request.PatientInfo.PatientID);
                    cache.Add(request.TrialName + request.PatientInfo.PatientID, request.PatientInfo);
                }
                // Handling the dublicate email id error message Patient Update profile
                request.PatientInfo.ErrorMsg = Msg;

            }
            catch
            {
                throw;
            }
            return response.IsOperationSucceeded;
        }

        #region IPatientService Members

        bool IPatientService.RegisterPatient(PatientRequest request)
        {
            throw new NotImplementedException();
        }

        void IPatientService.UpdateProfile()
        {
            throw new NotImplementedException();
        }

        void IPatientService.DeleteProfile()
        {
            throw new NotImplementedException();
        }

        void IPatientService.RetrieveProfile()
        {
            throw new NotImplementedException();
        }


        #endregion
    }
}
