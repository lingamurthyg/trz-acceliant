//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ResourceManager.cs
//   CLASS NAME(S)	    : ResourceManager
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
using System.Data;
using Acceliant.infrastructure.data.epro;
using Microsoft.Practices.EnterpriseLibrary.Caching;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration;
using Microsoft.Practices.EnterpriseLibrary.Caching.Expirations;


namespace Acceliant.Infrastructure.CrossCutting.Core
{
    /// <summary>
    /// This class is used to retriving the language code and resource name from the data base.
    /// </summary>
    public class ResourceManager
    {
        string trialName = string.Empty;
        public ResourceManager(string TrialName)
        {
            trialName = TrialName;
        }

        /// <summary>
        /// This method is used to get the language code from data base.
        /// </summary>       
        public DataTable GetLanguages()
        {
            try
            {
                ResourceRepository repository =  new ResourceRepository();
                return repository.GetLanguages(trialName);
            }
            catch
            {                
                throw;
            }
        }
    }
}
