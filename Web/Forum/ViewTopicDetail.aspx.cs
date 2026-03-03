/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Forum
File Name : ViewTopicDetail.aspx.cs
Type : Forum Interface 
Description : This page is used to view the details of the topic
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 31-Oct-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Text;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Forum
{
    public partial class ViewTopicDetail : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        double pdbltzdiff = 0.0;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                pdbltzdiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                if (!IsPostBack)
                {
                    if (Request.QueryString["ArticleID"] != null)
                        hinhArticleID.Value = Request.QueryString["ArticleID"].ToString();
                    if (hinhArticleID.Value != string.Empty)
                        hinhArticleID.Value = Request.QueryString["ArticleID"].ToString();
                    if (Request.QueryString["UserName"] != null)
                        hinhUserName.Value = Request.QueryString["UserName"].ToString();
                    if (hinhUserName.Value != string.Empty)
                        hinhUserName.Value = Request.QueryString["UserName"].ToString();
                    Localization();
                    GetTopic();
                }
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                #region "Lables"
                string[] strarrResourceIDs = new string[9];
                strarrResourceIDs[0] = "RES_LBL_TOPIC";
                strarrResourceIDs[1] = "RES_LBL_CREATEDBY";
                strarrResourceIDs[2] = "RES_LBL_DESCRIPTION";
                strarrResourceIDs[3] = "RES_LBL_TYPE";
                strarrResourceIDs[4] = "RES_LBL_USER";
                strarrResourceIDs[5] = "RES_LBL_POSTEDONCOLON";
                strarrResourceIDs[6] = "RES_MSG_NOREPLYATTHISTIME_1";
                strarrResourceIDs[7] = "RES_MSG_NOREPLYATTHISTIME_2";
                strarrResourceIDs[8] = "RES_LBL_REPLIES";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);

                ViewState["Topic"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();                
                lblCreatedBy.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblType.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["USER"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["POSTEDCOLON"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblNoReplyMsg.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblRepliedText.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                #endregion "Lables"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if(dtblResources !=null)
                dtblResources.Dispose();                
            }

        }
        private void GetTopic()
        {
            DataTable dtblTopic = null;
            string strSQL = string.Empty;
            int ReplyCount = 0;
            try
            {
                Acceliant.CoreLibrary.Forum objForum = new CoreLibrary.Forum();
                dtblTopic = new DataTable();
                dtblTopic = objForum.GetTopic(strTrialName, Convert.ToInt32(hinhArticleID.Value), pdbltzdiff.ToString());
                lblForumHeading.Text = ViewState["Topic"].ToString() + "-" +dtblTopic.Rows[0]["SUMMARY"].ToString();
                lblHeading.Text = dtblTopic.Rows[0]["SUMMARY"].ToString();
                lblCreatedbyValue.Text = hinhUserName.Value;
                lblDescriptionVal.Text = dtblTopic.Rows[0]["TEXT"].ToString();
                lblTypeVal.Text = dtblTopic.Rows[0]["TYPE"].ToString();
                ReplyCount = Convert.ToInt32(dtblTopic.Rows[0]["REPLIESCOUNT"].ToString());                
                dtblTopic.Dispose();

                if (ReplyCount > 0)
                {
                    lblNoReplyMsg.Visible = false;
                    pnlRepliesCount.Visible = true;
                    dtblTopic = new DataTable();
                    dtblTopic = objForum.GetTopicReply(strTrialName, Convert.ToInt32(hinhArticleID.Value), pdbltzdiff.ToString());
                    rptEditReply.DataSource = dtblTopic;
                    rptEditReply.DataBind();                  
                }
                else
                {
                    lblNoReplyMsg.Visible = true;
                    pnlRepliesCount.Visible = false;
                }
            }
            catch (Exception ExGetTopic)
            {
                AccLogHandler.LogException(strTrialName, ExGetTopic);
            }
            finally
            {
                if(dtblTopic!=null)
                    dtblTopic.Dispose();
            }
        }
        protected void rptEditReply_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {

                    Label lblRepliedEntry = (Label)e.Item.FindControl("lblRepliedEntry");
                    Label lblUser = (Label)e.Item.FindControl("lblUser");
                    Label lblUserVal = (Label)e.Item.FindControl("lblUserVal");
                    Label lblPostedOn = (Label)e.Item.FindControl("lblPostedOn");
                    Label lblPostedVal = (Label)e.Item.FindControl("lblPostedVal");

                    lblUser.Text = ViewState["USER"].ToString();
                    lblPostedOn.Text = ViewState["POSTEDCOLON"].ToString();
                    lblRepliedEntry.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "TEXT"));
                    lblUserVal.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "USERFULLNAME"));
                    lblPostedVal.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "CREATIONTIMESTAMP"));
                }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
            }
        }
    }
}