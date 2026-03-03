//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : LookupDataService.cs
//   CLASS NAME(S)	    : LookupDataService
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

namespace Acceliant.Domain.Epro
{
    /// <summary>
    /// This class is used to fetch the data from lok up tables.
    /// </summary>
    public class LookupDataService : ILookupDataService
    {

        #region ILookupDataService Members

        public void Retrieve()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// This method is used to get the menu items from database based on usertype, trial name and LanguageID.
        /// </summary>
        /// <param name="request">LookupDataRequest</param>
        /// <returns>LookupDataResponse</returns>
        public LookupDataResponse GetMenuItems(LookupDataRequest request)
        {
            LookupDataResponse response = new LookupDataResponse();
            try
            {
                LookUpDataRepository repository = new LookUpDataRepository();
                List<MenuItem> menuItems = repository.GetMenuItems(request.UserType, request.TrialName);
                response.MenuItems = menuItems;
            }
            catch
            {
                throw;
            }
            return response;
        }
        
        #endregion


        
    }
}
