//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : EPROBasePage.cs
//   CLASS NAME(S)	    : EPROBasePage
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 22-Nov-2010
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
using System.Web;
using System.Globalization;
/// <summary>
/// This is a Base class for page. Evry page should inherit this class. 
/// This class is used to change the application culture when user selects any one of language from available languages.
/// </summary>
namespace Acceliant.EPRO
{
    public class EPROBasePage : System.Web.UI.Page
    {
        public EPROBasePage()
        {
            base.Load += new System.EventHandler(EPROBasePage_Load);
        }

        private void EPROBasePage_Load(object sender, EventArgs e)
        {

        }
        protected override void InitializeCulture()
        {
            //If user changes the language change the Application culture accordingly.
            if (Session["LanguageCode"] != null)
            {
                String selectedLanguage = Session["LanguageCode"].ToString();
                UICulture = selectedLanguage;
                Culture = selectedLanguage;

                System.Threading.Thread.CurrentThread.CurrentCulture =
                CultureInfo.CreateSpecificCulture(selectedLanguage);
                System.Threading.Thread.CurrentThread.CurrentUICulture = new CultureInfo(selectedLanguage);
            }
            base.InitializeCulture();
        }
    }
}

