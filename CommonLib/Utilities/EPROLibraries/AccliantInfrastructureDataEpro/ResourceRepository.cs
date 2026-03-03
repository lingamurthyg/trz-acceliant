//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ResourceRepository.cs
//   CLASS NAME(S)	    : ResourceRepository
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
using System.Configuration;
using Acceliant.infrastructure.data.epro;
using Acceliant.DataHandler;
/// <summary>
/// This class is used to retriving the language code and resource name from the data base.
/// </summary>
namespace Acceliant.infrastructure.data.epro
{
    public class ResourceRepository
    {

        /// <summary>
        /// This method is used to get the language code from the data base.
        /// </summary>
        /// <param name="TrialName"></param>
        /// <returns>dtResourceData</returns>
        /// 
        public DataTable GetLanguages(string strTrialName)
        {
            DBHelper objDBHelper = new DBHelper(strTrialName, SchemaName.EPRO);
            DataTable dtResourceData = null;
            DataSet dsResourceData = new DataSet();
            try
            {
            }
            catch
            {
                throw;
            }
            return dtResourceData;
        }

    }
}
