using System;
using System.Linq;
using System.Web;
using System.Collections;
using System.Collections.Specialized;
using System.Text;
namespace Acceliant.EPRO.Mobile
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            System.Web.HttpBrowserCapabilities browser = Request.Browser;
            if (Request.QueryString["TrialName"] != null)
            {
                Session["TrialName"] = Request.QueryString["TrialName"];
            }
            if (browser.IsMobileDevice)
            {
                Response.Redirect("Home.aspx");
            }
            else
            {
                Response.Redirect("Home.aspx");
            }
        }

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

        //Second way to access
        ///*Code Source: http://stephenwalther.com/blog/archive/2010/03/05/use-asp.net-4-browser-definitions-with-asp.net-3.5.aspx*/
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