using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.Epro.Contracts
{
    public class LookupDataRequest : BaseWcfRequest
    {

        private string codeListName;
        private string languageId;
        private string userType;
        
        
        public string CodeListName
        {
            get { return codeListName; }

            set { codeListName = value; }
        }

        

        public string LanguageId
        {
            get { return languageId; }
            set { languageId = value; }
        }

        public string UserType
        {
            get { return userType; }
            set { userType = value; }
        }
    }
}
