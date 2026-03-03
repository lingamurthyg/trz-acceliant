using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.Epro.Contracts
{
    public class BaseWcfResponse
    {
        private bool isOperationSucceeded;
        private bool hasErrors;
        private string exceptionMessage;
        private string validationMessage;

       
        
        public bool IsOperationSucceeded
        {
            get
            {
                return isOperationSucceeded;
            }
            set
            {
                isOperationSucceeded = value;
            }
        }
        public bool HasErrors
        {
            get
            {
                return hasErrors;
            }
            set
            {
                hasErrors = value;
            }
        }
        public string ExceptionMessage
        {
            get
            {
                return exceptionMessage;
            }
            set
            {
                exceptionMessage = value;
            }
        }
        public string ValidationMessage
        {
            get { return validationMessage; }
            set { validationMessage = value; }
        }

    }
}
