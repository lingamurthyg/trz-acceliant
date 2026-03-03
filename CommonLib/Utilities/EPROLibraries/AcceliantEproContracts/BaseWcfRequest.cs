using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.Epro.Contracts
{
    public class BaseWcfRequest
    {

        private string deviceID;
        string applicationID;
        private string loginID;
        private string trialName;

        public string DeviceID
        {
            get
            {
                return deviceID;
            }
            set
            {
                deviceID = value;
            }
        }
        public string ApplicationID
        {
            get { return applicationID; }
            set { applicationID = value; }
        }

        public string LoginID
        {
            get { return loginID; }
            set { loginID = value; }
        }

        public string TrialName
        {
            get { return trialName; }

            set { trialName = value; }
        }
    }
}
