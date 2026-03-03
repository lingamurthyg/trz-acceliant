//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Patient.cs
//   CLASS NAME(S)	    : Patient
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
/// <summary>
/// This class is used to get and set the patient information.
/// </summary>
namespace Acceliant.Domain.Epro.Entities
{
    [Serializable]
    public class Patient
    {
        private Int32 patientID;


        private string firstName;
        private string lastName;
        private string surName;
        private string address;
        private string alternateAddress;
        private string city;
        private string state;
        private string zip;
        private string homePhone;
        private string workPhone;
        private string mobile;
        private string prefferedMsgPhone;
        private string ssn;
        private string dob;
        private Nullable<Int32> maritalStatus;
        private Nullable<Int32> gender;
        private Int32 siteID;
        private string mailID;
        private int noOfQuestionsInVisitPage;
        private string errorMsg;

        public Int32 PatientID
        {
            get { return patientID; }
            set { patientID = value; }
        }
        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public string SurName
        {
            get { return surName; }
            set { surName = value; }
        }

        public string Address
        {
            get { return address; }
            set { address = value; }
        }

        public string AlternateAddress
        {
            get { return alternateAddress; }
            set { alternateAddress = value; }
        }

        public string City
        {
            get { return city; }
            set { city = value; }
        }

        public string State
        {
            get { return state; }
            set { state = value; }
        }

        public string Zip
        {
            get { return zip; }
            set { zip = value; }
        }

        public string HomePhone
        {
            get { return homePhone; }
            set { homePhone = value; }
        }

        public string WorkPhone
        {
            get { return workPhone; }
            set { workPhone = value; }
        }

        public string Mobile
        {
            get { return mobile; }
            set { mobile = value; }
        }

        public string PrefferedMsgPhone
        {
            get { return prefferedMsgPhone; }
            set { prefferedMsgPhone = value; }
        }

        public string SSN
        {
            get { return ssn; }
            set { ssn = value; }
        }

        public string DOB
        {
            get { return dob; }
            set { dob = value; }
        }

        public Nullable<Int32> MaritalStatus
        {
            get { return maritalStatus; }
            set { maritalStatus = value; }
        }


        public Nullable<Int32> Gender
        {
            get { return gender; }
            set { gender = value; }
        }


        public Int32 SiteID
        {
            get { return siteID; }
            set { siteID = value; }
        }

        public string MailID
        {
            get { return mailID; }
            set { mailID = value; }
        }

        public int NoOfQuestionsInVisitPage
        {
            get { return noOfQuestionsInVisitPage; }
            set { noOfQuestionsInVisitPage = value; }
        }

        public string ErrorMsg
        {
            get { return errorMsg; }
            set { errorMsg = value; }
        }
    }
}
