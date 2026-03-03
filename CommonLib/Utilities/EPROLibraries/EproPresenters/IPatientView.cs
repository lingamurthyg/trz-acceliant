using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Acceliant.Epro.Presenters
{
    public interface IPatientView
    {
        
        string FirstName
        {
            get;            
        }
       
        string LastName
        {
            get;           
        }
        
        string SurName
        {
            get;            
        }
        
        string Address
        {
            get;            
        }
       
         string AlternateAddress
        {
            get;            
        }
        
        string City
        {
            get;
            
        }
        
        string State
        {
            get;
            
        }
        
        string Zip
        {
            get;
            
        }
        
        string HomePhone
        {
            get;
            
        }
        
        string WorkPhone
        {
            get;
           
        }
        
        string Mobile
        {
            get;            
        }
        
        string PrefferedMsgPhone
        {
            get;            
        }
        
        string SSN
        {
            get;           
        }

        string DOB
        {
            get;

        }

        string MaritalStatus
        {
            get;
        }


        string Gender
        {
            get;
        }


        string SiteID
        {
            get;
        }

        string Message
        {
            set;
        }

        string MailID
        {
            get;
        }
    }
}
