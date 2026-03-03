using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Acceliant.Epro.Contracts;
using Acceliant.Domain.Epro.Entities;
using Acceliant.Domain.Epro;
using System.ServiceModel;

namespace Acceliant.Epro.Gateways
{
    static public partial class EproServiceGateway
    {

        static public bool RegisterPatient(PatientRequest request)
        {
            //Using the distributed services, when service is hosted in a different location
            //using (UnSecureChannel channel = new UnSecureChannel())
            //{
            //    return channel.RegisterPatient(request);
            //}

            //Using the service library locally, when it presents in same box
            PatientService svc = new PatientService();
            return svc.RegisterPatient(request);
        }

        static public LookupDataResponse GetMenuItems(string TrialName, string LanguageId, string UserType)
        {
            LookupDataService svc = new LookupDataService();
            LookupDataRequest request = new LookupDataRequest();
            request.LanguageId = LanguageId;
            request.UserType = UserType;
            request.TrialName = TrialName;
            LookupDataResponse response = svc.GetMenuItems(request);
            return response;
        }

       
        static public PatientResponse RetrieveProfile(PatientRequest request)
        {            
            PatientService svc = new PatientService();
            return svc.RetrieveProfile(request);
        }

        static public bool UpdateProfile(PatientRequest request)
        {
            PatientService svc = new PatientService();
            return svc.UpdateProfile(request);
        }
    }

    public class SecureChannel : ClientBase<IEproService>, IEproService
    {



        #region IEproService Members

        public void DoWork()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region IAuthenticationService Members

        
        #endregion

        #region IAuthorizationService Members

      

        #endregion

        #region IDataService Members

       
        #endregion

        #region ILookupDataService Members

        public void Retrieve()
        {
            throw new NotImplementedException();
        }

        public LookupDataResponse RetrieveCodeListItems(LookupDataRequest lookUpDataRequest)
        {
            throw new NotImplementedException();
        }

        public LookupDataResponse GetMenuItems(LookupDataRequest request)
        {
            throw new NotImplementedException();
        }
        #endregion

        #region IPatientService Members

        public bool RegisterPatient(PatientRequest request)
        {
            throw new NotImplementedException();
        }

        public void UpdateProfile()
        {
            throw new NotImplementedException();
        }

        public void DeleteProfile()
        {
            throw new NotImplementedException();
        }

        public void RetrieveProfile()
        {
            throw new NotImplementedException();
        }

        #endregion
    }

    public class UnSecureChannel : ClientBase<IEproService>, IEproService
    {

        #region IEproService Members

        public void DoWork()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region IAuthenticationService Members

      
        #endregion

        #region IAuthorizationService Members

        public void RetrievePatientPrivileges()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region ILookupDataService Members

        public void Retrieve()
        {
            throw new NotImplementedException();
        }

        public LookupDataResponse RetrieveCodeListItems(LookupDataRequest lookUpDataRequest)
        {
            throw new NotImplementedException();
        }

        public LookupDataResponse GetMenuItems(LookupDataRequest request)
        {
            throw new NotImplementedException();
        }

        public void Search()
        {
            throw new NotImplementedException();
        }

        #endregion

        #region IPatientService Members

        public bool RegisterPatient(PatientRequest request)
        {
            try
            {
                throw new NotImplementedException();
            }
            catch
            {                
                throw;
            }
        }

        public void UpdateProfile()
        {
            throw new NotImplementedException();
        }

        public void DeleteProfile()
        {
            throw new NotImplementedException();
        }

        public void RetrieveProfile()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
