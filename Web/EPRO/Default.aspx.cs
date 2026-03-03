//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Default.aspx.cs
//   CLASS NAME(S)	    : Default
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
using System.Linq;
using System.Web;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
using System.Web.Security;
using System.Configuration;
using System.Collections.Generic;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using EProCommonLib;
using Acceliant.Epro.Presenters;
using Acceliant.Domain.Epro.Entities;
using System.Xml;
using System.IO;
using Acceliant.LogHandler;

/// <summary>
/// This class is used to capture mobile browser capabilities and based on the browser properties, it dispays accoerdingly.
/// And display the error message when user not provided trial name in the query string.
/// And also used to redirect the respective page when user logs in from Acceliant.
/// </summary>
namespace Acceliant.EPRO
{
    public partial class Default : EPROBasePage
    {
        /// <summary>
        /// This method is used to display the error message. 
        /// It redircets to repsective page for logged in user.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Web.HttpBrowserCapabilities browser = Request.Browser;
            string strTrialName = string.Empty;
            string defaultConfigFile = string.Empty;
            string sysIP = string.Empty;
            HttpContext context = HttpContext.Current;
            sysIP = string.Format("{0}://{1}", context.Request.Url.Scheme, context.Request.Url.Host);
            XmlDocument xmlConfigFile = new XmlDocument();
            string Language = "";
            if (Request.QueryString["TrialName"] != null)
            {
                strTrialName = Request.QueryString["TrialName"];
            }
                //strTrialName = "BSANITY1";
                Session["TrialName"] = strTrialName;
                string strGetPath = string.Empty;
                string[] strarrPath;
                strGetPath = Request.ServerVariables["PATH_INFO"];
                strarrPath = strGetPath.Split('/');
                if (Request.QueryString["TrialName"] != null)
                     strTrialName = Request.QueryString["TrialName"];
                if (Convert.ToBoolean(File.Exists(Server.MapPath("\\" + strarrPath[1].ToString()) + "\\TrialConfigFiles\\" + strTrialName + ".Config").ToString()))
                    defaultConfigFile = @"~\\TrialConfigFiles\\" + strTrialName + ".Config";
                else
                    defaultConfigFile = @"~\\TrialConfigFiles\\Default.Config";
                xmlConfigFile.Load(HttpContext.Current.Server.MapPath(defaultConfigFile));
                if (xmlConfigFile.SelectSingleNode("configuration/globalization/Language") != null)
                {
                    Language = xmlConfigFile.SelectSingleNode("configuration/globalization/Language").InnerText;
                }
                Session["Language"] = Language;
            if (strTrialName == string.Empty)
            {
                dvError.Visible = true;
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblErrorMessage.Text = "PLEASE TRY AGAIN AND CALL TRIANZ CUSTOMER CARE AT <b>1-408-844-2218</b> IF THE PROBLEM PERSISTS.  YOU MAY ALSO EMAIL US AT HELPDESK.ACCELIANT@COM.";
                if (Request.QueryString["Error"] != null)
                {
                    lblMessage.Text = Request.QueryString["Error"].ToString();
                }
                else
                {
                    lblMessage.Text = "Trial name is required";
                }
                Session.RemoveAll();
                Session.Abandon();
                return;
            }
            if (browser.IsMobileDevice)
            {
                Session["DeviceType"] = "Mobile";
                Session["NoOfQuestions"] = "1";
                string lstrPath = "mobile/Home.aspx?TrialName=" + strTrialName;
                Server.Transfer(lstrPath);
            }
            else
            {
                Session["DeviceType"] = "Desktop";
                Session["TrialName"] = strTrialName;
                if (Request.QueryString["UserName"] != null)
                {
                    Session["UserName"] = Request.QueryString["UserName"];
                    FormsAuthentication.RedirectFromLoginPage(Session["UserName"].ToString(), false);

                    string patientId = string.Empty;
                    string userType = string.Empty;
                    string errorMessage = string.Empty;
                    EProCommon objEpro = new EProCommon();
                    bool res = objEpro.GetPatientUserType(Session["TrialName"].ToString(), Session["UserName"].ToString(), ref patientId, ref userType, ref errorMessage);
                    Session["UserType"] = userType;
                    Session["PatientID"] = patientId;
                    PatientPreseter patientPreseter = new PatientPreseter();
                    Patient patient = patientPreseter.RetrieveProfile(Session["TrialName"].ToString(), patientId);
                    if (patient != null)
                    {
                        if (patient.NoOfQuestionsInVisitPage > 0)
                        {
                            Session["NoOfQuestions"] = patient.NoOfQuestionsInVisitPage;
                        }
                        else
                        {
                            Session["NoOfQuestions"] = "0";
                        }
                    }
                }
                //Response.Redirect("Home.aspx");
                string lstrPath = "Home.aspx?TrialName=" + strTrialName + "&DemoUID=" + Request.QueryString["DemoUID"] + "&DemoPWD=" + Request.QueryString["DemoPWD"];
                Server.Transfer(lstrPath);
            }
        }

        private bool exists(string sPath)
        {
            System.Net.WebRequest oRequest;
            oRequest = System.Net.WebRequest.Create(sPath);

            try
            {
                System.Net.HttpWebResponse myResponse = (System.Net.HttpWebResponse)oRequest.GetResponse();
                myResponse.Close();
                return true;
            }
            catch (System.Exception Exexists)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), Exexists.Message);
                return false;
            }
        }


        /// <summary>
        /// Used to test the requested device type. (currently not using this method. But, May be future, it will be useful)
        /// </summary>
        /// <returns></returns>
        public static Boolean isMobile()
        {
            HttpContext curcontext = HttpContext.Current;

            string user_agent = curcontext.Request.ServerVariables["HTTP_USER_AGENT"];
            user_agent = user_agent.ToLower();


            // Checks the user-agent
            if (user_agent != null)
            {
                // Checks if its a Windows browser but not a Windows Mobile browser
                if (user_agent.Contains("windows") && !user_agent.Contains("windows ce"))
                {
                    return false;
                }

                // Checks if it is a mobile browser
                string pattern = "up.browser|up.link|windows ce|iphone|blackberry|iemobile|mini|mmp|symbian|midp|wap|phone|pocket|mobile|pda|psp";
                System.Text.RegularExpressions.MatchCollection mc = System.Text.RegularExpressions.Regex.Matches(user_agent, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                if (mc.Count > 0)
                    return true;

                // Checks if the 4 first chars of the user-agent match any of the most popular user-agents
                string popUA = "|acs-|alav|alca|amoi|audi|aste|avan|benq|bird|blac|blaz|brew|cell|cldc|cmd-|dang|doco|eric|hipt|inno|ipaq|java|jigs|kddi|keji|leno|lg-c|lg-d|lg-g|lge-|maui|maxo|midp|mits|mmef|mobi|mot-|moto|mwbp|nec-|newt|noki|opwv|palm|pana|pant|pdxg|phil|play|pluc|port|prox|qtek|qwap|sage|sams|sany|sch-|sec-|send|seri|sgh-|shar|sie-|siem|smal|smar|sony|sph-|symb|t-mo|teli|tim-|tosh|tsm-|upg1|upsi|vk-v|voda|w3c |wap-|wapa|wapi|wapp|wapr|webc|winw|winw|xda|xda-|";
                if (popUA.Contains("|" + user_agent.Substring(0, 4) + "|"))
                    return true;
            }

            // Checks the accept header for wap.wml or wap.xhtml support
            string accept = curcontext.Request.ServerVariables["HTTP_ACCEPT"];
            if (accept != null)
            {
                if (accept.Contains("text/vnd.wap.wml") || accept.Contains("application/vnd.wap.xhtml+xml"))
                {
                    return true;
                }
            }

            // Checks if it has any mobile HTTP headers

            string x_wap_profile = curcontext.Request.ServerVariables["HTTP_X_WAP_PROFILE"];
            string profile = curcontext.Request.ServerVariables["HTTP_PROFILE"];
            string opera = curcontext.Request.Headers["HTTP_X_OPERAMINI_PHONE_UA"];

            if (x_wap_profile != null || profile != null || opera != null)
            {
                return true;
            }

            return false;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="browser"></param>
        private void DisplayMobileInfo(System.Web.HttpBrowserCapabilities browser)
        {
            StringBuilder sb = new StringBuilder();

            //First way to access
            sb.AppendLine("</br>" + "mdds_AcceptsAudio3gpp: " + "</br>" + Convert.ToString(browser["mdds_AcceptsAudio3gpp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioAac"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioAmr"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioAu"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioAwb"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioCompactMidi"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioDigiplug"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioEvrc"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioIMelody"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioMidi"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioMidiPolyphonic"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioMld"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioMmf"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioMp3"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioNokiaRingtone"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioQcelp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioRmf"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioSmf"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioSpMidi"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioWav"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsAudioXmf"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsImageBmp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsImageGif"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsImageJpeg"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsImagePng"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsImageSVG"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsImageWbmp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideo3gpp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideoMov"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideoMpeg"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideoMpeg4"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideoQcif"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideoRealVideo"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideoSqcif"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AcceptsVideoWmv"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AjaxCanManipulateCss"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AjaxSupportsFullDom"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AjaxSupportsGetElementByID"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AjaxSupportsInnerHtml"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_AllowsBarControl"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_browser"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_CanAcceptVCards"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_canInitiateVoiceCall"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_ConvertLinksToSelectionLists"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_cookies"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_DefaultLocale"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_DefaultMapping"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_defaultScreenPixelsHeight"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_defaultScreenPixelsWidth"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_DeviceIdAdapter"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_DisablesWMLAcceptHeaderCheck"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_Disallowed"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_EnablesColorUI"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_EnableWAPPush"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_HtmlPhoneOrPDAResolution"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_inputType"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_isColor"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_IsCurrentHtmlPhoneAPDA"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_IsPassportSupported"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_IsPasswordMaskingSupported"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_IsScreenCharactersWidthExact"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_IsSignInSecure"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_IsSslSupported"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_javaapplets"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_javascript"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_LinesPerPageOverride"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_maximumRenderedPageSize"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_maximumSoftkeyLabelLength"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_MaxServerRedirectUrlLength"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_MaxUrlLength"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_mobileDeviceManufacturer"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_mobileDeviceModel"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_OptimalLinkWeight"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_PassportMspSty"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_platform"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_preferredImageMime"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_preferredRenderingMime"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_preferredRenderingType"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_RequiresClientRedirectOnPost"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_RequiresNoProfile"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_RequiresOneLinkPerLine"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_RequiresTpfRemoval"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_RequiresTwoPageSignIn"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_RequiresWmlForClientRedirect"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_screenBitDepth"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_ScreenPixelsHeight"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_ScreenPixelsWidth"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_ShowsAdsBorder"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportedAudio3gppVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportedFlashVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportedImageGifVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportedVideo3gppVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsAccesskeyAttribute"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_supportsBold"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsCaching"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsCallback"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsChtmlRendering"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsClientRedirect"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_supportsCss"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsCssBackgroundColor"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsCssBackgroundImage"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsCssBorder"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsCssMargin"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsCssPadding"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_supportsFileUpload"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsHtmlRendering"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsImageBackgroundTables"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_supportsImageSubmit"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsInlineImages"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsNoWrapInsideTables"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsSamePageAnchorLinks"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsStandAloneFlash"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_supportsStyleElement"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsSubStringRedirect"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsSymbolAccessKeys"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsTimerRefresh"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_supportsTitleElement"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsTouchScreen"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsUrlInTextMessage"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_supportsVCard"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsWapPush"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_SupportsXhtmlRendering"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_tables"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_UniqueDeviceHeaders"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_UsableScreenPixelsHeight"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mdds_UsableScreenPixelsWidth"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsAudio3gpp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsAudioAac"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsAudioAmr"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsAudioIMelody"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsAudioMidi"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsAudioMp3"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsAudioWav"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsImageBmp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsImageGif"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsImageJpeg"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsImagePng"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsImageSVG"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsVideo3gpp"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsVideoMpeg"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AcceptsVideoMpeg4"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AjaxCanManipulateCss"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AjaxSupportsFullDom"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AjaxSupportsGetElementByID"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["AjaxSupportsInnerHtml"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["Convert.ToString(browser"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["canInitiateVoiceCall"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["cookies"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["inputType"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["isColor"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["IsSslSupported"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["javaapplets"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["javascript"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["maximumRenderedPageSize"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["maxUrlLength"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mobileDeviceManufacturer"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["mobileDeviceModel"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["platform"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["preferredImageMime"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["preferredRenderingMime"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["preferredRenderingType"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["screenBitDepth"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["ScreenPixelsHeight"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["ScreenPixelsWidth"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportedAudio3gppVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportedFlashVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportedImageGifVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportedVideo3gppVersion"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsAccesskeyAttribute"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsChtmlRendering"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsCss"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsCssBackgroundColor"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsCssBackgroundImage"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsCssBorder"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsCssHyperLinkColorAttribute"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsCssMargin"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsCssPadding"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsEmbeddedFlashInWebPages"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsHtmlRendering"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsSamePageAnchorLinks"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsStandAloneFlash"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsSymbolAccessKeys"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsTouchScreen"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsWapPush"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["SupportsXhtmlRendering"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["UsableScreenPixelsHeight"]) + "  ");
            sb.AppendLine("</br>" + Convert.ToString(browser["UsableScreenPixelsWidth"]) + "  ");
            Response.Write(sb.ToString());
        }

        /// <summary>
        /// This method is used to capture the browser capabilities of different devices browsers.
        /// </summary>
        /// <param name="userAgent"></param>
        /// <param name="headers"></param>
        /// <returns></returns>
        /// *Code Source: http://stephenwalther.com/blog/archive/2010/03/05/use-asp.net-4-browser-definitions-with-asp.net-3.5.aspx*/
        public HttpBrowserCapabilities GetBrowserCapabilities(string userAgent, NameValueCollection headers)
        {
            HttpBrowserCapabilities browserCaps = new HttpBrowserCapabilities();

            Hashtable hashtable = new Hashtable(180, StringComparer.OrdinalIgnoreCase);
            hashtable[string.Empty] = userAgent; // The actual method uses client target
            browserCaps.Capabilities = hashtable;

            var capsFactory = new System.Web.Configuration.BrowserCapabilitiesFactory();
            capsFactory.ConfigureBrowserCapabilities(headers, browserCaps);
            capsFactory.ConfigureCustomCapabilities(headers, browserCaps);
            return browserCaps;
        }


        private string RenderCapsTable(HttpBrowserCapabilities caps)
        {
            var sb = new StringBuilder();
            sb.Append("<table>");

            string[] keys = caps.Capabilities.Keys.OfType<string>().OrderBy(k => k).Select(k => k).ToArray();

            foreach (string key in keys)
            {
                sb.AppendFormat("<tr><td>{0}</td><td>{1}</td></tr>", key, caps[key]);
            }

            sb.Append("</table>");
            return sb.ToString();
        }
    }
}