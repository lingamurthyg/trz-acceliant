using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;
using Acceliant.Domain.Epro.Entities;

namespace Acceliant.Epro.Contracts
{
    [ServiceContract]
    public interface IPatientService
    {
        [OperationContract]
        bool RegisterPatient(PatientRequest request);

        [OperationContract]
        void UpdateProfile();

        [OperationContract]
        void DeleteProfile();

        [OperationContract]
        void RetrieveProfile();

    }
}
