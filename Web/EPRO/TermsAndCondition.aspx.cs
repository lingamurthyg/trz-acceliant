//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : TermsAndCondition.aspx.cs
//   CLASS NAME(S)	    : TermsAndCondition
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
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.IO;

namespace Acceliant.EPRO
{
    /// <summary>
    /// This class is used to Terms and Conditions for the register a patient.
    /// </summary>
    public partial class TermsAndCondition : EPROBasePage
    {
        //ResourceManager resourceManager;
        string languageCode;
        protected void Page_Load(object sender, EventArgs e)
        {
            string errMsg = string.Empty;
            EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
            Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);

            languageCode = CultureInfo.CurrentUICulture.Name;
            lblMainheadingTandC.Text = resources["RES_LBL_TERMSCOND"];
            chkbxAccept.Text = resources["RES_CHK_AGREE"];
            btnNext.Text = resources["RES_BTN_NEXT"];
            btnCancel.Text = resources["RES_BTN_CANCEL"];

            AcceptTermsAndConditions = resources["RES_VALMSG_ACCEPTTC"];
            EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(Session["TrialName"].ToString());

            StreamReader fp;

            if (File.Exists(eproConfigItems.DataFilePath + "\\EPRO\\TermsAndConditions\\TermsAndConditions_" + CultureInfo.CurrentCulture.Name + ".txt"))
            {
                fp = File.OpenText(eproConfigItems.DataFilePath + "\\EPRO\\TermsAndConditions\\TermsAndConditions_" + CultureInfo.CurrentCulture.Name + ".txt");
                txtAreaTermsConditions.InnerText = fp.ReadToEnd();
                fp.Close();
            }

            if (txtAreaTermsConditions.InnerText.Trim() == "")
            {
                Response.Redirect("~/Registration/PatientRegistration.aspx");
            }
        }

        public string AcceptTermsAndConditions
        {
            get;
            set;
        }


        /// <summary>
        /// This method is used to accepting the Terms and Conditions and redirects to Patient Registration page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnNext_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Registration/PatientRegistration.aspx");
        }

        /// <summary>
        /// This method is used to not accepting the Terms and Conditions and redirects to home page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Home.aspx");
        }
    }
}