//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ChangePasswordSuccess.aspx.cs
//   CLASS NAME(S)	    : ChangePassword
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 20-Oct-2010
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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
namespace Acceliant.EPRO.Mobile.Account
{
    public partial class ChangePasswordSuccess : EPROBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string errorMsg = string.Empty;
            EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
            Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);
            string languageCode = CultureInfo.CurrentUICulture.Name;
            lblChangePassword.Text = resources["RES_LBL_CHNGPWD"];
            lblSuccessMsg.Text = resources["RES_LBL_CNHGPWDCONFRMMSG"];
        }
    }
}
