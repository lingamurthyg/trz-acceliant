//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : ExternalLinks.aspx.cs
//   CLASS NAME(S)	    : ExternalLinks
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 26-Nov-2010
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
using System.Web.UI.WebControls;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls.WebParts;
using Acceliant.Infrastructure.CrossCutting.Core;
using Acceliant.Domain.Epro.Entities;
using System.Data;
using System.Collections.Generic;
using Acceliant.LogHandler;
/// <summary>
/// This class is used to configure the external links by adding, editing and deleting the links.
/// Using this class, Administrator can configure Language specific links also.
/// </summary>
namespace Acceliant.EPRO.Admin
{
    public partial class ExternalLinks : System.Web.UI.Page
    {
        Dictionary<string, string> resources;
        string strLinkName = string.Empty;
        string strURL = string.Empty;
        string strLanguage = string.Empty;
        string strIsActive = string.Empty;
        string strDeleteActivate = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                lblMessage.Visible = false;
                string errorMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errorMsg);
                if (resources.Count > 0)
                {
                    lblPageHeading.Text = resources["RES_LBL_MANAGELINKS"];
                    btnAdd.Text = resources["RES_BTN_ADD"];
                    lblLinkName.Text = resources["RES_LBL_LINKNAME"];
                    lblURL.Text = resources["RES_LBL_URL"];
                    btnSave.Text = resources["RES_BTN_SAVE"];
                    btnCancel.Text = resources["RES_BTN_CANCEL"];
                    LinkNameReq = resources["RES_VALMSG_LINKNAMEREQ"];
                    URLReq = resources["RES_VALMSG_URLREQ"];
                    strLinkName = resources["RES_HEDR_LINKNAME"];
                    strURL = resources["RES_HEDR_URL"];
                    strLanguage = resources["RES_HEDR_LANGUAGE"];
                    strIsActive = resources["RES_HEDR_ISACTIVE"];
                    strDeleteActivate = resources["RES_HEDR_DELETEACTIVATE"];

                    if (!IsPostBack)
                    {
                        //Retrive and display all active and inactive links. 
                        GetExternalLink();
                    }
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }

        /// <summary>
        /// This method is used to Retrive and display all active and inactive links. 
        /// </summary>
        private void GetExternalLink()
        {
            try
            {
                ManageLinks manageLinks = new ManageLinks();
                ListOfExternalLinks listOfExternalLinks = manageLinks.GetExternalLinks(Session["TrialName"].ToString());
                if (listOfExternalLinks.ExternalLinks.Count <= 0)
                {
                    lblMessage.CssClass = "failurenotification";
                    lblMessage.Visible = true;
                    lblMessage.Text = resources["RES_MSG_NOLINKS"] + "'" + Session["TrialName"].ToString() + "'";
                }
                else
                {
                    gdbExtrnalLinks.DataSource = listOfExternalLinks.ExternalLinks;
                    gdbExtrnalLinks.DataBind();
                }

            }
            catch (Exception ex)
            {
                throw;
            }

        }

        /// <summary>
        /// This method is used to enter new link details. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                lblSuccessMessage.Visible = false;
                dvAddEdit.Visible = true;
                spnAddEdit.Text = resources["RES_LBL_ADDLINK"];
                Clear();
                GetExternalLink();
            }
            catch (Exception ExbtnAdd)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExbtnAdd);
            }
        }

        /// <summary>
        /// This method is used to create new external link or Update existing link details and stored into database.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                ManageLinks manageLinks = new ManageLinks();
                ExternalLink externalLink = new ExternalLink();
                //capture external links details
                externalLink.LinkName = txtLinkName.Text.Trim();
                externalLink.Url = txtURL.Text.Trim();
                //Check whether the link is duplicate or not
                if (!IsDuplicateLink(externalLink.LinkName, externalLink.Url, hdnLinkID.Value))
                {
                    if (!string.IsNullOrEmpty(hdnLinkID.Value)) //To update existing external link.
                    {
                        externalLink.ID = Convert.ToInt32(hdnLinkID.Value);
                        externalLink.UpdatedBy = "2";
                        bool res = manageLinks.UpdateLink(Session["TrialName"].ToString(), externalLink);
                        if (res)
                        {
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                            lblMessage.Visible = true;
                            lblMessage.Text = resources["RES_MSG_UPDATELINK"];
                            dvAddEdit.Visible = false;
                            GetExternalLink();
                        }
                        else
                        {
                            lblMessage.CssClass = "failurenotification";
                            lblMessage.Visible = true;
                            lblMessage.Text = resources["RES_ERRMSG_UPDATELINK"];
                        }
                    }
                    else
                    {
                        //Create new external link.
                        externalLink.CreatedBy = "1";
                        externalLink.UpdatedBy = "1";
                        externalLink = manageLinks.AddLink(Session["TrialName"].ToString(), externalLink);
                        if (externalLink.ID > 0)
                        {
                            lblMessage.ForeColor = System.Drawing.Color.Green;
                            lblMessage.Visible = true;
                            lblMessage.Text = resources["RES_MSG_ADDLINK"];
                            dvAddEdit.Visible = false;
                            GetExternalLink();
                        }
                        else
                        {
                            lblMessage.CssClass = "failurenotification";
                            lblMessage.Visible = true;
                            lblMessage.Text = resources["RES_ERRMSG_ADDLINK"];
                        }
                    }
                }
                else
                {
                    lblSuccessMessage.ForeColor = System.Drawing.Color.Red;
                    lblSuccessMessage.Visible = true;
                    lblSuccessMessage.Text = resources["RES_MSG_LINKEXIST"];
                }
            }
            catch (Exception ExbtnSave)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExbtnSave);
            }
        }

        /// <summary>
        /// This method is used to delete/activate the links.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void grdExtrnalLinks_OnRowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {

                if (e.CommandName.Equals("lnkbtnLinkName")) // To show the deatils of selected link
                {

                    int selectedIndex = ((GridViewRow)((DataControlFieldCell)
                        ((LinkButton)e.CommandSource).Parent).Parent).RowIndex;
                    DataKey dataKey = gdbExtrnalLinks.DataKeys[selectedIndex];
                    int linkID = Convert.ToInt32(dataKey["ID"].ToString());

                    dvAddEdit.Visible = true;
                    Clear();

                    hdnLinkID.Value = linkID.ToString();
                    spnAddEdit.Text = resources["RES_LBL_EDITLINK"];
                    txtLinkName.Text = dataKey["LinkName"].ToString();
                    txtURL.Text = dataKey["Url"].ToString();
                    drpdnlLanguage.SelectedValue = dataKey["LanguageID"].ToString();



                }
                else if (e.CommandName.Equals("imgbtnDelete")) // Delete the selected/respective link
                {
                    int selectedIndex = ((GridViewRow)((DataControlFieldCell)
                        ((LinkButton)e.CommandSource).Parent).Parent).RowIndex;
                    DataKey dataKey = gdbExtrnalLinks.DataKeys[selectedIndex];
                    int linkID = Convert.ToInt32(dataKey["ID"].ToString());

                    ManageLinks manageLinks = new ManageLinks();
                    bool res = manageLinks.DeleteLink(Session["TrialName"].ToString(), linkID, "3");
                    if (res)
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Visible = true;
                        lblMessage.Text = resources["RES_MSG_DELETELINK"];
                        GetExternalLink();
                    }
                    else
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.CssClass = "failurenotification";
                        lblMessage.Visible = true;
                        lblMessage.Text = resources["RES_ERRMSG_DELETELINK"];
                    }
                }
                else if (e.CommandName.Equals("imgbtnActivate")) // Activate the Deleted link
                {
                    int selectedIndex = ((GridViewRow)((DataControlFieldCell)
                        ((LinkButton)e.CommandSource).Parent).Parent).RowIndex;
                    DataKey dataKey = gdbExtrnalLinks.DataKeys[selectedIndex];
                    int linkID = Convert.ToInt32(dataKey["ID"].ToString());

                    ManageLinks manageLinks = new ManageLinks();
                    bool res = manageLinks.ActivateLink(Session["TrialName"].ToString(), linkID, "4");
                    if (res)
                    {
                        lblMessage.ForeColor = System.Drawing.Color.Green;
                        lblMessage.Visible = true;
                        lblMessage.Text = resources["RES_MSG_ACTIVATELINK"];
                        GetExternalLink();
                    }
                    else
                    {
                        lblMessage.CssClass = "failurenotification";
                        lblMessage.Visible = true;
                        lblMessage.Text = resources["RES_ERRMSG_ACTIVATELINK"];
                    }
                }

            }
            catch (Exception ExgrdExtrnalLinksOnRowCommand)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExgrdExtrnalLinksOnRowCommand);
            }
        }

        protected void grdExtrnalLinks_OnRowDataBound(object sender, GridViewRowEventArgs e)
        {

            int selectedIndex = Convert.ToInt32(e.Row.RowIndex);

            if (e.Row.RowType == DataControlRowType.Header)
            {
                Label lblLinkName = new Label();
                lblLinkName.Text = strLinkName;
                e.Row.Cells[0].Controls.Add(lblLinkName);

                Label lblURL = new Label();
                lblURL.Text = strURL;
                e.Row.Cells[1].Controls.Add(lblURL);

                Label lblLanguage = new Label();
                lblLanguage.Text = strLanguage;
                e.Row.Cells[2].Controls.Add(lblLanguage);

                Label lblIsActive = new Label();
                lblIsActive.Text = strIsActive;
                e.Row.Cells[3].Controls.Add(lblIsActive);

                Label lblDeleteActivate = new Label();
                lblDeleteActivate.Text = strDeleteActivate;
                e.Row.Cells[4].Controls.Add(lblDeleteActivate);
            }


            if (selectedIndex != -1)
            {
                DataKey dataKey = gdbExtrnalLinks.DataKeys[selectedIndex];
                Label lblActive = (Label)e.Row.FindControl("lblActive");
                bool isDeleted = Convert.ToBoolean(dataKey["IsDeleted"].ToString());
                LinkButton imgbtnDelete = (LinkButton)e.Row.FindControl("lnkbtnDelete");
                LinkButton imgbtnActivate = (LinkButton)e.Row.FindControl("lnkbtnActivate");
                imgbtnDelete.Text = resources["RES_HEDR_DELETE"];
                imgbtnActivate.Text = resources["RES_HEDR_ACTIVATE"];
                if (isDeleted) //If the Link is deleted, Remove the hyper link, hide the delete button and display the Activate button
                {
                    lblActive.Text = false.ToString();
                    LinkButton lnkbtnLinkName = (LinkButton)e.Row.FindControl("lnkbtnLinkName");
                    lnkbtnLinkName.Enabled = false;
                    imgbtnDelete.Enabled = false;
                    imgbtnActivate.Enabled = true;
                }
                else
                {
                    lblActive.Text = true.ToString();
                    imgbtnDelete.Enabled = true;
                    imgbtnActivate.Enabled = false;
                }
            }
        }

        public string LinkNameReq
        {
            get;
            set;
        }
        public string URLReq
        {
            get;
            set;
        }
        protected void btnCancel_Click(object sender, EventArgs e)
        {
            Clear();
            dvAddEdit.Visible = false;
            GetExternalLink();
        }

        private void Clear()
        {
            hdnLinkID.Value = "";
            txtLinkName.Text = "";
            txtURL.Text = "";
            lblSuccessMessage.Visible = false;
            lblMessage.Visible = false;
        }

        private bool IsDuplicateLink(string LinkName, string URL, string LinkID)
        {
            try
            {
                bool isDuplicate = false;
                ManageLinks manageLinks = new ManageLinks();
                ListOfExternalLinks listOfExternalLinks = manageLinks.GetExternalLinks(Session["TrialName"].ToString());
                string linkURL = string.Empty;
                foreach (ExternalLink link in listOfExternalLinks.ExternalLinks)
                {
                    if (link.Url.StartsWith("http"))
                    {
                        linkURL = link.Url.Substring(7);
                    }
                    else
                    {
                        linkURL = link.Url;
                    }
                    if (URL.StartsWith("http"))
                    {
                        URL = URL.Substring(7);
                    }
                    if ((string.Compare(link.LinkName, LinkName, true) == 0 || string.Compare(linkURL, URL, true) == 0) && string.Compare(link.ID.ToString(), LinkID, true) != 0)
                    {
                        isDuplicate = true;
                        break;
                    }
                }
                return isDuplicate;
            }
            catch
            {
                throw;
            }
        }
    }
}