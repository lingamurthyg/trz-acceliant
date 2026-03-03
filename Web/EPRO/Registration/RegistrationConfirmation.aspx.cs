//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : RegistrationConfirmation.aspx.cs
//   CLASS NAME(S)	    : RegistrationConfirmation
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Oct-2010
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
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Collections.Generic;
using Acceliant.LogHandler;
/// <summary>
/// This class is used to confirm the patient demographic information.
/// </summary>
namespace Acceliant.EPRO.Registration
{
    public partial class RegistrationConfirmation : EPROBasePage
    {
        
        protected void Page_Load(object sender, EventArgs e)
        {

            try
            {
                Session["mobilePage"] = "pnlRegConfirmation";
                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                lblConfirmMessage.Text = resources["RES_MSG_REGISTRATION_CONFIRMATION"];
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }
    }
}
