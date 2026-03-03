using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;


namespace Acceliant.Epro.Contracts
{
    [ServiceContract]
    public interface ILookupDataService
    {
        [OperationContract]
        void Retrieve();

        //[OperationContract]
        //LookupDataResponse RetrieveCodeListItems(LookupDataRequest lookUpDataRequest);

        [OperationContract]
        LookupDataResponse GetMenuItems(LookupDataRequest request);
        
    }
}
