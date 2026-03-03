//////////////////////////////////////////////////////////////////////////////////
//                      COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Home.aspx.cs
//   CLASS NAME(S)	    : Home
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
using Acceliant.Domain.Epro.Entities;
using System.Globalization;
using System.Text;
using System.Configuration;
using System.Collections.Generic;
using System.Net;
using System.IO;
using System.Xml;
using Acceliant.LogHandler;
/// <summary>
/// This class is used to dipslay the Epro home page content, dipslay the videos, related documents.
/// And also provides Links to external systems, and navigation links to other epro pages.
/// </summary>
namespace Acceliant.EPRO
{
    public partial class Home : EPROBasePage
    {
        /// <summary>
        /// This page load method is used to load the home page content, related video and documents.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;
                Session["pageInfo"] = "pnlHome";
                if (!IsPostBack)
                {
                    if (Request.QueryString["TrialName"] != null)
                    {
                        Session["TrialName"] = Request.QueryString["TrialName"].ToString();
                    }
                }
                if (Session["TrialName"] == null)
                {
                    Response.Redirect("Default.aspx", false);
                    return;
                }

                string langCode = CultureInfo.CurrentCulture.Name;
                string errorMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                if (Session["Language"] != null)
                {
                    Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);


                    if (resources.Count > 0)
                    {
                        XmlDocument xmlConfigFile = new XmlDocument();
                        xmlConfigFile.Load(Server.MapPath("~") + "\\Epro_Config.xml");
                        XmlNode node = xmlConfigFile.SelectSingleNode("Trials").SelectSingleNode(Session["TrialName"].ToString());
                        EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(Session["TrialName"].ToString());
                        if (node != null)
                        {
                            XmlNode videoNode = node.SelectSingleNode("Videos");


                            #region Videos
                            //Loading the configured videos
                            int NoOfVideos = Convert.ToInt32(videoNode.ChildNodes.Count);

                            Table tblVideo = new Table();
                            tblVideo.Attributes.Add("runat", "server");
                            tblVideo.ID = "tblVideo";
                            tblVideo.CellPadding = 5;
                            tblVideo.CellSpacing = 0;
                            tblVideo.Attributes.Add("width", "100%");
                            TableRow tblRow1 = new TableRow();
                            tblRow1.Style.Add("valign", "top");
                            TableCell tblCell1 = new TableCell();
                            tblCell1.Text = "<h3>" + resources["RES_LBL_RELATEDVIDEOS"] + "</h3>";
                            tblCell1.Style.Add("text-align", "center");
                            tblCell1.Style.Add("vertical-align", "text-top");
                            tblCell1.VerticalAlign = VerticalAlign.Top;
                            tblRow1.Controls.Add(tblCell1);
                            tblVideo.Controls.Add(tblRow1);
                            int videoCount = 0;
                            for (int i = 0; i < NoOfVideos; i++)
                            {
                                FileInfo videoFile = null;

                                string video = eproConfigItems.DataFilePath + "EPRO\\Video\\" + videoNode.ChildNodes[i].InnerText;
                                string strCRFImportUrl = eproConfigItems.DataFilePath.Replace(@"\", "/").Replace("//", "").Split('/')[0];
                                string video1 = "http://" + strCRFImportUrl + "/DataFiles/" + Session["TrialName"].ToString() + "/EPRO/Video/" + videoNode.ChildNodes[i].InnerText;

                                if (!string.IsNullOrEmpty(videoNode.ChildNodes[i].InnerText))
                                {
                                    videoFile = new FileInfo(video);
                                }
                                if (videoFile != null)
                                {

                                    if (videoFile.Exists)
                                    {
                                        videoCount = i + 1;

                                        TableRow tblRow = new TableRow();

                                        TableCell tblCell = new TableCell();

                                        Literal Lit = new Literal();
                                        StringBuilder LLID = new StringBuilder();

                                        LLID.Append(videoNode.ChildNodes[i].Attributes["Name"].Value + " <br>");

                                        if (videoFile.Extension.ToLower() != ".swf")
                                        {
                                            LLID.Append("<object id='WindowMediaPlayer' classid='CLSID:6BF52A52-394A-11d3-B153-00C04F79FAA6'");
                                            LLID.Append("codebase='http://activex.microsoft.com/activex/controls/mplayer/en/nsmp2inf.cab#Version=5,1,52,701' type=application/x-mplayer2; align=absmiddle");
                                            LLID.Append("standby='Loading Microsoft+reg; Windows+reg; Media Player components...' id=mp1> ");
                                            LLID.Append("<param name='autoStart' value='false'>");
                                            LLID.Append("<param name='URL' value=" + video1 + "> ");
                                            LLID.Append("<param name='tooltip' value='Video for Test'>");
                                            LLID.Append("<param name='rate' value='1'>");
                                            LLID.Append("<param name='Height' value='200'>");
                                            LLID.Append("<param name='Width' value='250'>");
                                            LLID.Append("<param name='balance' value='0'>");
                                            LLID.Append("<param name='enabled' value='true'>");
                                            LLID.Append("<param name='enabledContextMenu' value='true'>");
                                            LLID.Append("<param name='fullScreen' value='false'>");
                                            LLID.Append("<param name='playCount' value='1'>");
                                            LLID.Append("<param name='enabledContextMenu' value='true'>");
                                            LLID.Append("<param name='StretchToFit' value='true'>");
                                            LLID.Append("<param name=ShowStatusBar value='true'> ");
                                            LLID.Append("<param name=ShowPositionControls value= 'true'> ");
                                            LLID.Append("<param name=ShowTracker value='true'> ");
                                            LLID.Append("<param name=ShowControls value='true'> ");
                                            LLID.Append("<param name='volume' value='50'>");
                                            LLID.Append("<embed src=" + video1 + " ");
                                            LLID.Append("pluginspage='http://www.microsoft.com/Windows/MediaPlayer' type='application/x-mplayer2' URL='" + video + "' enabled='1'");
                                            LLID.Append("ShowStatusBar='1' ShowPositionControls='1' ShowTracker='1' ShowControls='1' AllowChangeDisplaySize='0' enabledContextMenu='1' StretchToFit='1' Height='220px' Width='300px' autoStart='0'");
                                            LLID.Append("></embed>");
                                            LLID.Append("</object>");
                                        }
                                        else
                                        {

                                            LLID.Append("<OBJECT classid='clsid:D27CDB6E-AE6D-11cf-96B8-444553540000' ");
                                            LLID.Append("codebase='http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=9,0,28,0' ");
                                            LLID.Append("WIDTH='100%' HEIGHT='100' id='myMovieName' VIEWASTEXT> ");
                                            LLID.Append("<param name='movie' value='" + video1 + "'>");
                                            LLID.Append("<param name='wmode' value='transparent'>");
                                            LLID.Append("<param name='quality' value='autohigh'>");
                                            LLID.Append("<param name='bgcolor' value='black'>");
                                            LLID.Append("<param name='menu' value='false'>");
                                            LLID.Append("<param name='FlashVars' value='init=yes&check=true'>");
                                            LLID.Append("<embed src='" + video1 + "' ");
                                            LLID.Append("FlashVars='init=yes&check=true' wmode='transparent' quality='high' bgcolor='#FFFFFF' WIDTH='100%' HEIGHT='268' NAME='myMovieName' TYPE='application/x-shockwave-flash'");
                                            LLID.Append(" PLUGINSPAGE='http://www.macromedia.com/go/getflashplayer'");
                                            LLID.Append("></embed>");
                                            LLID.Append("</object>");
                                        }
                                        Lit.Text = LLID.ToString();
                                        tblCell.Controls.Add(Lit);
                                        tblRow.Controls.Add(tblCell);
                                        tblVideo.Controls.Add(tblRow);
                                    }
                                }
                            }
                            if (videoCount > 0)
                            {
                                plhldVideo.Visible = true;
                                plhldVideo.Controls.Add(tblVideo);
                            }
                            else
                            {
                                plhldVideo.Visible = false;
                            }
                            #endregion

                            #region Documents

                            //Loading the configured documents
                            XmlNode docNode = node.SelectSingleNode("Documents");
                            int NoOfDocs = Convert.ToInt32(docNode.ChildNodes.Count);
                            List<DocumentAttr> listDoc = new List<DocumentAttr>();
                            for (int i = 0; i < NoOfDocs; i++)
                            {
                                FileInfo docFile = null;
                                string document = eproConfigItems.DataFilePath + "EPRO\\Documents\\" + docNode.ChildNodes[i].InnerText;
                                if (!string.IsNullOrEmpty(docNode.ChildNodes[i].InnerText))
                                {
                                    docFile = new FileInfo(document);
                                }

                                if (docFile != null)
                                {
                                    if (docFile.Exists)
                                    {
                                        DocumentAttr doc = new DocumentAttr();
                                        doc.DocName = docNode.ChildNodes[i].Attributes["Name"].Value;
                                        doc.DocPath = document;
                                        listDoc.Add(doc);
                                    }
                                }
                            }

                            lstDocument.DataTextField = "DocName";
                            lstDocument.DataValueField = "DocPath";
                            lstDocument.DataSource = listDoc;
                            lstDocument.DataBind();

                            #endregion

                            #region Flash file - Epro Banner
                            //Loading the epro home page banner
                            Literal Lit1 = new Literal();
                            StringBuilder LLID1 = new StringBuilder();
                            LLID1.Append("<OBJECT classid='clsid:D27CDB6E-AE6D-11cf-96B8-444553540000'");
                            LLID1.Append("codebase='http://download.macromedia.com/pub/shockwave/cabs/flash/swflash.cab#version=9,0,28,0'");
                            LLID1.Append("WIDTH='100%' HEIGHT='268' id='myMovieName' VIEWASTEXT> ");
                            if (File.Exists(Server.MapPath("Images/ePRO-Banner_" + CultureInfo.CurrentCulture.Name + ".swf")))
                            {
                                LLID1.Append("<param name='movie' value='Images/ePRO-Banner_" + CultureInfo.CurrentCulture.Name + ".swf'>");
                            }
                            else
                            {
                                LLID1.Append("<param name='movie' value='Images/ePRO-Banner.swf'>");
                            }
                            LLID1.Append("<param name='wmode' value='transparent'>");
                            LLID1.Append("<param name='quality' value='autohigh'>");
                            LLID1.Append("<param name='bgcolor' value='black'>");
                            LLID1.Append("<param name='menu' value='false'>");
                            LLID1.Append("<param name='FlashVars' value='init=yes&check=true'>");
                            LLID1.Append("<embed src='Images/ePRO-Banner.swf'");
                            LLID1.Append("FlashVars='init='yes'&check='true' wmode='transparent' quality='high' bgcolor='#FFFFFF' WIDTH='100%' HEIGHT='268' NAME='myMovieName' TYPE='application/x-shockwave-flash'");
                            LLID1.Append("PLUGINSPAGE='http://www.macromedia.com/go/getflashplayer'");
                            LLID1.Append("></embed>");
                            LLID1.Append("</object>");
                            Lit1.Text = LLID1.ToString();
                            dvFlash.Controls.Add(Lit1);
                            #endregion

                        }
                        else
                        {
                            Response.Redirect("Default.aspx?Error=" + eproConfigItems.ErrorMessage);
                            return;
                        }

                        lblExternalLinks.Text = resources["RES_LBL_EXTERNALLINKS"];
                        lblHow.Text = resources["RES_LBL_HOWDOI"];
                        lblRelatedDoc.Text = resources["RES_LBL_RELATEDDOCS"];
                        lkbRegister.Text = resources["RES_LBL_REGISTER"];
                        lkbContactUs.Text = resources["RES_LBL_CONTACTHELPDESK"];
                        lkbChangeProfile.Text = resources["RES_LBL_CHNGPROFILE"];



                        lblEproHome.Text = resources["RES_LBL_EPROHOME"];
                        lblEproValue.Text = resources["RES_LBL_EPROVALUE"];
                        lblEproHeading.Text = resources["RES_LBL_EPROHEADING"];
                        lblEproHeading1.Text = resources["RES_LBL_EPROOURVALUE"];
                        GetExternalLink();
                        string userName = string.Empty;
                        if (Session["UserName"] != null)
                        {
                            userName = Session["UserName"].ToString();
                        }

                        if (!string.IsNullOrEmpty(userName))
                        {
                            lstButtin1.Visible = false;
                            lkbRegister.Visible = false;
                            lkbChangeProfile.Visible = true;
                            lstButtin2.Visible = true;
                            if (Session["UserType"] != null)
                            {
                                if (Session["UserType"].ToString() == "ADMIN")
                                {
                                    lkbChangeProfile.Visible = false;
                                    lstButtin2.Visible = false;
                                }
                            }
                        }
                        else
                        {
                            lstButtin1.Visible = true;
                            lkbRegister.Visible = true;
                            lkbChangeProfile.Visible = false;
                            lstButtin2.Visible = false;
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(errorMsg))
                        {
                            lblMessage.Visible = true;
                            lblMessage.ForeColor = System.Drawing.Color.Red;
                            lblMessage.Text = errorMsg;
                        }
                    }
                }
                else
                {
                    Response.Redirect("Defualt.aspx?TrialName=" + Session["TrialName"].ToString());
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExPageLoad.Message);
                lblMessage.Visible = true;
                lblMessage.ForeColor = System.Drawing.Color.Red;
                lblMessage.Text = ExPageLoad.Message;
            }
        }

        /// <summary>
        /// Fetch the external links from database
        /// </summary>
        private void GetExternalLink()
        {
            try
            {
                ManageLinks manageLinks = new ManageLinks();
                ListOfExternalLinks listOfExternalLinks = manageLinks.GetExternalLinks(Session["TrialName"].ToString(), CultureInfo.CurrentUICulture.Name);
                lstExternalLinks.DataTextField = "LinkName";
                lstExternalLinks.DataValueField = "Url";
                List<ExternalLink> externalLinks = (from links in listOfExternalLinks.ExternalLinks
                                                    where links.IsDeleted != true
                                                    select links).ToList();
                lstExternalLinks.DataSource = externalLinks;
                lstExternalLinks.DataBind();
            }
            catch (Exception ExGetExternalLink)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExGetExternalLink.Message);
                throw ExGetExternalLink;
            }

        }

        /// <summary>
        /// This method is used to open the respected link in new page.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void bltlstExternalLinks_Click(object sender, BulletedListEventArgs e)
        {
            string link = lstExternalLinks.Items[e.Index].Value;
            if (!link.StartsWith("http"))
            {
                link = "http://" + link;
            }
            Page.RegisterStartupScript("OpenLink", "<script language=JavaScript> window.open('" + link + "'); </script>");
        }

        /// <summary>
        /// This method is used to open the respected document.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void bltlstDocument_Click(object sender, BulletedListEventArgs e)
        {
            string docLink = lstDocument.Items[e.Index].Value.Replace('\\', '/');


            FileInfo _fileInfo = new FileInfo(docLink);
            HttpContext context = HttpContext.Current;
            if (_fileInfo.Exists)
            {

                // Clear the whatever
                context.Response.Buffer = false;
                context.Response.ClearContent();          
                context.Response.AddHeader("Content-Disposition", "attachment;filename=" + _fileInfo.Name);
                context.Response.AddHeader("Content-Length", _fileInfo.Length.ToString());
                // Set the content type
                context.Response.ContentType = ReturnExtension(_fileInfo.Extension.ToLower());
                // Write the file to the browser
                context.Response.WriteFile(docLink);

                context.Response.End();
            }
            else
            {
                context.Response.Write("File not found.");
            }
        }

        /// <summary>
        /// Return the file extention
        /// </summary>
        /// <param name="fileExtension"></param>
        /// <returns></returns>
        private static string ReturnExtension(string fileExtension)
        {
            switch (fileExtension)
            {
                case ".htm":
                case ".html":
                case ".log":
                    return "text/HTML";
                case ".txt":
                    return "text/plain";
                case ".doc":
                    return "application/ms-word";
                case ".tiff":
                case ".tif":
                    return "image/tiff";
                case ".asf":
                    return "video/x-ms-asf";
                case ".avi":
                    return "video/avi";
                case ".zip":
                    return "application/zip";
                case ".xls":
                case ".csv":
                    return "application/vnd.ms-excel";
                case ".gif":
                    return "image/gif";
                case ".jpg":
                case "jpeg":
                    return "image/jpeg";
                case ".bmp":
                    return "image/bmp";
                case ".wav":
                    return "audio/wav";
                case ".mp3":
                    return "audio/mpeg3";
                case ".mpg":
                case "mpeg":
                    return "video/mpeg";
                case ".rtf":
                    return "application/rtf";
                case ".asp":
                    return "text/asp";
                case ".pdf":
                    return "application/pdf";
                case ".fdf":
                    return "application/vnd.fdf";
                case ".ppt":
                    return "application/mspowerpoint";
                case ".dwg":
                    return "image/vnd.dwg";
                case ".msg":
                    return "application/msoutlook";
                case ".xml":
                case ".sdxl":
                    return "application/xml";
                case ".xdp":
                    return "application/vnd.adobe.xdp+xml";
                default:
                    return "application/octet-stream";
            }
        }
    }


    public class DocumentAttr
    {
        private string docName;

        public string DocName
        {
            get { return docName; }
            set { docName = value; }
        }
        private string docPath;

        public string DocPath
        {
            get { return docPath; }
            set { docPath = value; }
        }

    }
}