//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : PatientRequest.cs
//   CLASS NAME(S)	    : PatientRequest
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

using Acceliant.Domain.Epro.Entities;

/// <summary>
/// This class is used to get and set the patient information.
/// </summary>

namespace Acceliant.Epro.Contracts
{
    public class PatientRequest : BaseWcfRequest
    {
        private Patient patientInfo;
        /// <summary>
        /// This Property is used for get and set the patientInfo
        /// </summary>
        public Patient PatientInfo
        {
            get
            {
                return patientInfo;
            }
            set
            {
                patientInfo = value;
            }
        }
    }
}
