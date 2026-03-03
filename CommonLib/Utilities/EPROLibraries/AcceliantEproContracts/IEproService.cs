using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Acceliant.Epro.Contracts
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IEproService" in both code and config file together.
    [ServiceContract]
    public interface IEproService:ILookupDataService,IPatientService
    {
        [OperationContract]
        void DoWork();
    }
}
