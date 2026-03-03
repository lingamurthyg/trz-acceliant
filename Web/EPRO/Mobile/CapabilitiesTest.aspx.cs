using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
namespace Acceliant.EPRO.Mobile
{
    public partial class CapabilitiesTest : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DisplayMobileInfo(Request.Browser);
        }
        private void DisplayMobileInfo(System.Web.HttpBrowserCapabilities browser)
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<br></br>" + "AcceptsAudio3gpp:- " + Convert.ToString(browser["AcceptsAudio3gpp"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsAudioAac:- " + Convert.ToString(browser["AcceptsAudioAac"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsAudioAmr:- " + Convert.ToString(browser["AcceptsAudioAmr"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsAudioIMelody:- " + Convert.ToString(browser["AcceptsAudioIMelody"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsAudioMidi:- " + Convert.ToString(browser["AcceptsAudioMidi"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsAudioMp3:- " + Convert.ToString(browser["AcceptsAudioMp3"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsAudioWav:- " + Convert.ToString(browser["AcceptsAudioWav"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsImageBmp:- " + Convert.ToString(browser["AcceptsImageBmp"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsImageGif:- " + Convert.ToString(browser["AcceptsImageGif"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsImageJpeg:- " + Convert.ToString(browser["AcceptsImageJpeg"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsImagePng:- " + Convert.ToString(browser["AcceptsImagePng"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsImageSVG:- " + Convert.ToString(browser["AcceptsImageSVG"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsVideo3gpp:- " + Convert.ToString(browser["AcceptsVideo3gpp"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsVideoMpeg:- " + Convert.ToString(browser["AcceptsVideoMpeg"]) + "  ");
            sb.AppendLine("<br></br>" + "AcceptsVideoMpeg4:- " + Convert.ToString(browser["AcceptsVideoMpeg4"]) + "  ");
            sb.AppendLine("<br></br>" + "AjaxCanManipulateCss:- " + Convert.ToString(browser["AjaxCanManipulateCss"]) + "  ");
            sb.AppendLine("<br></br>" + "AjaxSupportsFullDom:- " + Convert.ToString(browser["AjaxSupportsFullDom"]) + "  ");
            sb.AppendLine("<br></br>" + "AjaxSupportsGetElementByID:- " + Convert.ToString(browser["AjaxSupportsGetElementByID"]) + "  ");
            sb.AppendLine("<br></br>" + "AjaxSupportsInnerHtml:- " + Convert.ToString(browser["AjaxSupportsInnerHtml"]) + "  ");
            sb.AppendLine("<br></br>" + "browser:- " + Convert.ToString(browser["browser"]) + "  ");
            sb.AppendLine("<br></br>" + "canInitiateVoiceCall:- " + Convert.ToString(browser["canInitiateVoiceCall"]) + "  ");
            sb.AppendLine("<br></br>" + "cookies:- " + Convert.ToString(browser["cookies"]) + "  ");
            sb.AppendLine("<br></br>" + "inputType:- " + Convert.ToString(browser["inputType"]) + "  ");
            sb.AppendLine("<br></br>" + "isColor:- " + Convert.ToString(browser["isColor"]) + "  ");
            sb.AppendLine("<br></br>" + "IsSslSupported:- " + Convert.ToString(browser["IsSslSupported"]) + "  ");
            sb.AppendLine("<br></br>" + "javaapplets:- " + Convert.ToString(browser["javaapplets"]) + "  ");
            sb.AppendLine("<br></br>" + "javascript:- " + Convert.ToString(browser["javascript"]) + "  ");
            sb.AppendLine("<br></br>" + "maximumRenderedPageSize:- " + Convert.ToString(browser["maximumRenderedPageSize"]) + "  ");
            sb.AppendLine("<br></br>" + ":-maxUrlLength " + Convert.ToString(browser["maxUrlLength"]) + "  ");
            sb.AppendLine("<br></br>" + "mobileDeviceManufacturer:- " + Convert.ToString(browser["mobileDeviceManufacturer"]) + "  ");
            sb.AppendLine("<br></br>" + "mobileDeviceModel:- " + Convert.ToString(browser["mobileDeviceModel"]) + "  ");
            sb.AppendLine("<br></br>" + "platform:- " + Convert.ToString(browser["platform"]) + "  ");
            sb.AppendLine("<br></br>" + "preferredImageMime:- " + Convert.ToString(browser["preferredImageMime"]) + "  ");
            sb.AppendLine("<br></br>" + "preferredRenderingMime:- " + Convert.ToString(browser["preferredRenderingMime"]) + "  ");
            sb.AppendLine("<br></br>" + "preferredRenderingType:- " + Convert.ToString(browser["preferredRenderingType"]) + "  ");
            sb.AppendLine("<br></br>" + "screenBitDepth:- " + Convert.ToString(browser["screenBitDepth"]) + "  ");
            sb.AppendLine("<br></br>" + "ScreenPixelsHeight:- " + Convert.ToString(browser["ScreenPixelsHeight"]) + "  ");
            sb.AppendLine("<br></br>" + "ScreenPixelsWidth:- " + Convert.ToString(browser["ScreenPixelsWidth"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportedAudio3gppVersion:- " + Convert.ToString(browser["SupportedAudio3gppVersion"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportedFlashVersion:- " + Convert.ToString(browser["SupportedFlashVersion"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportedImageGifVersion:- " + Convert.ToString(browser["SupportedImageGifVersion"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportedVideo3gppVersion:- " + Convert.ToString(browser["SupportedVideo3gppVersion"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsAccesskeyAttribute:- " + Convert.ToString(browser["SupportsAccesskeyAttribute"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsChtmlRendering:- " + Convert.ToString(browser["SupportsChtmlRendering"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsCss:- " + Convert.ToString(browser["SupportsCss"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsCssBackgroundColor:- " + Convert.ToString(browser["SupportsCssBackgroundColor"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsCssBackgroundImage:- " + Convert.ToString(browser["SupportsCssBackgroundImage"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsCssBorder:- " + Convert.ToString(browser["SupportsCssBorder"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsCssHyperLinkColorAttribute:- " + Convert.ToString(browser["SupportsCssHyperLinkColorAttribute"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsCssMargin:- " + Convert.ToString(browser["SupportsCssMargin"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsCssPadding:- " + Convert.ToString(browser["SupportsCssPadding"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsEmbeddedFlashInWebPages:- " + Convert.ToString(browser["SupportsEmbeddedFlashInWebPages"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsHtmlRendering:- " + Convert.ToString(browser["SupportsHtmlRendering"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsSamePageAnchorLinks:- " + Convert.ToString(browser["SupportsSamePageAnchorLinks"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsStandAloneFlash:- " + Convert.ToString(browser["SupportsStandAloneFlash"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsSymbolAccessKeys:- " + Convert.ToString(browser["SupportsSymbolAccessKeys"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsTouchScreen:- " + Convert.ToString(browser["SupportsTouchScreen"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsWapPush:- " + Convert.ToString(browser["SupportsWapPush"]) + "  ");
            sb.AppendLine("<br></br>" + "SupportsXhtmlRendering:- " + Convert.ToString(browser["SupportsXhtmlRendering"]) + "  ");
            sb.AppendLine("<br></br>" + "UsableScreenPixelsHeight:- " + Convert.ToString(browser["UsableScreenPixelsHeight"]) + "  ");
            sb.AppendLine("<br></br>" + "UsableScreenPixelsWidth:- " + Convert.ToString(browser["UsableScreenPixelsWidth"]) + "  ");
            Results.Text = sb.ToString();
        }
    }
}