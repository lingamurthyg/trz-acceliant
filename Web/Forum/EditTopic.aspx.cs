/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Forum
File Name : EditTopic.aspx.cs
Type : Forum Interface 
Description : This page is used to edit the topic
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 25-Oct-2012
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
    public partial class EditTopic : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strTimeZone = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        double pdbltzdiff = 0.0;
        string strPath = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();            
                strTimeZone = Session["USERTIMEZONE"].ToString();
                
                this.txtReply.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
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
                string[] strarrResourceIDs = new string[22];
                strarrResourceIDs[0] = "RES_LBL_TOPIC";
                strarrResourceIDs[1] = "RES_BTN_REPLY";
                strarrResourceIDs[2] = "RES_BTN_INVITE";
                strarrResourceIDs[3] = "RES_LBL_DELETEREPLY";
                strarrResourceIDs[4] = "RES_LBL_DELETETOPIC";
                strarrResourceIDs[5] = "RES_LBL_CANCEL";
                strarrResourceIDs[6] = "RES_LBL_CREATEDBY";
                strarrResourceIDs[7] = "RES_LBL_DESCRIPTION";
                strarrResourceIDs[8] = "RES_LBL_TYPE";
                strarrResourceIDs[9] = "RES_MSG_NOREPLYATTHISTIME_1";
                strarrResourceIDs[10] = "RES_MSG_NOREPLYATTHISTIME_2";
                strarrResourceIDs[11] = "RES_LBL_REPLYTEXT";
                strarrResourceIDs[12] = "RES_BTN_SUBMIT";
                strarrResourceIDs[13] = "RES_MSG_SUMMARYHEADING";
                strarrResourceIDs[14] = "RES_MSG_ENTERREPLYCLKCANCELTORETURN";
                strarrResourceIDs[15] = "RES_MSG_REPLYTEXTEXCEEDS64KCHARS";
                strarrResourceIDs[16] = "RES_MSG_REPLYTEXTALPHANUM";
                strarrResourceIDs[17] = "RES_MSG_CLICKCHKBOXNEXTTOREPLYTODEL";
                strarrResourceIDs[18] = "RES_LBL_DOWNLOADASTEXT";
                strarrResourceIDs[19] = "RES_LBL_REPLIES";
                strarrResourceIDs[20] = "RES_LBL_TYPE";
                strarrResourceIDs[21] = "RES_LBL_USER";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);

                lblForumHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();                
                cmdReply.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdInvite.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdDeleteReply.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdDeleteTopic.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblCreatedBy.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblType.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblNoReplyMsg.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString() +" " + dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblReplyText.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                cmdReplySubmit.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                cmdReplyCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                vsumMessages.HeaderText = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                hinhReplyErrMsg.Value = dtblResources.Rows[14]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[15]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["DeleteMsg"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                lnkDownloadText.Text = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                lblRepliedText.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["USER"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["POSTEDCOLON"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                #endregion "Lables"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if(dtblResources!=null)
                dtblResources.Dispose();                
            }
        }
        private void GetTopic()
        {
            DataTable dtblTopic = null;
            string strSQL = string.Empty;
            int ReplyCount = 0;
            pnlReply.Visible = false;
            try
            {
                Acceliant.CoreLibrary.Forum objForum = new CoreLibrary.Forum();
                dtblTopic = new DataTable();
                dtblTopic = objForum.GetTopic(strTrialName, Convert.ToInt32(hinhArticleID.Value), pdbltzdiff.ToString());                
                //lblForumTopic.Text = dtblTopic.Rows[0]["SUMMARY"].ToString();
                lblHeading.Text = dtblTopic.Rows[0]["SUMMARY"].ToString();
                hinhTopic.Value = dtblTopic.Rows[0]["SUMMARY"].ToString();
                hinhAuthor.Value = dtblTopic.Rows[0]["AUTHORLOGIN"].ToString();
                lblCreatedbyValue.Text = hinhUserName.Value;
                lblDescriptionVal.Text = dtblTopic.Rows[0]["TEXT"].ToString();
                lblTypeVal.Text = dtblTopic.Rows[0]["TYPE"].ToString();
                ReplyCount = Convert.ToInt32(dtblTopic.Rows[0]["REPLIESCOUNT"].ToString());
                
                if (dtblTopic.Rows[0]["TYPE"].ToString() == "Private")
                {
                    cmdInvite.Visible = true;
                }
                else
                {
                    cmdInvite.Visible = false;
                }
                dtblTopic.Dispose();

                if (ReplyCount > 0)
                {
                    pnlRepliesCount.Visible = true;
                    lblNoReplyMsg.Visible = false;
                    dtblTopic = new DataTable();
                    dtblTopic = objForum.GetTopicReply(strTrialName, Convert.ToInt32(hinhArticleID.Value), pdbltzdiff.ToString());
                    rptEditReply.DataSource = dtblTopic;
                    rptEditReply.DataBind();
                    cmdDeleteReply.Visible = true;
                }
                else
                {
                    lblNoReplyMsg.Visible = true;
                    pnlRepliesCount.Visible = false;
                    cmdDeleteReply.Visible = false;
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
                    HiddenField hinhRepliedArticelID = (HiddenField)e.Item.FindControl("hinhRepliedArticelID");
                    HiddenField hinhAuthorLoginID = (HiddenField)e.Item.FindControl("hinhAuthorLoginID");
                    CheckBox chkReplied = (CheckBox)e.Item.FindControl("chkReplied");
                    Label lblRepliedEntry = (Label)e.Item.FindControl("lblRepliedEntry"); 
                    Label lblUser = (Label)e.Item.FindControl("lblUser");
                    Label lblUserVal = (Label)e.Item.FindControl("lblUserVal");
                    Label lblPostedOn = (Label)e.Item.FindControl("lblPostedOn");
                    Label lblPostedVal = (Label)e.Item.FindControl("lblPostedVal");
                    Label lblTimeZone = (Label)e.Item.FindControl("lblTimeZone");

                    lblUser.Text = ViewState["USER"].ToString();
                    lblPostedOn.Text = ViewState["POSTEDCOLON"].ToString();
                    hinhRepliedArticelID.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "ARTICLEID"));
                    hinhAuthorLoginID.Value = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "AUTHORLOGIN"));
                    lblRepliedEntry.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "TEXT"));
                    lblUserVal.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "USERFULLNAME"));
                    lblPostedVal.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "CREATIONTIMESTAMP"));
                    lblTimeZone.Text = "("+ Convert.ToString(DataBinder.Eval(e.Item.DataItem, "TIMEZONE"))+")";
                    chkReplied.Attributes.Add("onclick", "javascript:return SelectedReply('" + hinhRepliedArticelID.Value + "','" + chkReplied.ClientID + "','" + chkReplied.Checked + "', '" + hinhAuthorLoginID.Value + "','" + lblRepliedEntry.Text + "')");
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
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();
        }
        private void NavigateToListPage()
        {
            Server.Transfer("TopicList.aspx?PageSelected=Forum");
        }
        protected void cmdDeleteTopic_Click(object sender, EventArgs e)
        {
            strPath = string.Empty;
            strPath = "DeleteTopic.aspx?PageSelected=Forum&ArticleIDs=" + hinhArticleID.Value;
            Server.Transfer(strPath);
        }
        protected void cmdDeleteReply_Click(object sender, EventArgs e)
        {
            if (hinhArticleIDSelected.Value == "")
            {
                lblStatusMsg.Text = ViewState["DeleteMsg"].ToString();
            }
            else
            {
                strPath = string.Empty;
                strPath = "DeleteReply.aspx?PageSelected=Forum&ArticleID=" + hinhArticleID.Value + "&UserName=" + hinhUserName.Value + "&SelectedArticleIDs=" + hinhArticleIDSelected.Value + "&AuthorLogin=" + hinhAuthorSelected.Value + "&Topic=" + hinhTopic.Value + "&RepliedText=" + hinhRepliedText.Value;
                Server.Transfer(strPath);
            }
        }
        protected void cmdInvite_Click(object sender, EventArgs e)
        {
            strPath = string.Empty;
            strPath = "UpdateInviteList.aspx?PageSelected=Forum&ArticleID=" + hinhArticleID.Value + "&UserName=" + hinhUserName.Value + "&AuthorLogin=" + hinhAuthor.Value;
            Server.Transfer(strPath);
        }
        protected void cmdReply_Click(object sender, EventArgs e)
        {
            cmdReply.Enabled = false;
            cmdInvite.Enabled = false;
            pnlReply.Visible = true;
            txtReply.Text = "";
        }
        protected void cmdReplySubmit_Click(object sender, EventArgs e)
        {
            bool blnReply = ReplyTopic();
            if (blnReply == true)
            {
                cmdReply.Enabled = true;
                cmdInvite.Enabled = true;
                txtReply.Text = "";
                GetTopic();
            }    
        }
        private bool ReplyTopic()
        {
            int intValue = 0;
            int intResult = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconReplyTopic = null;
            IDbTransaction dtrReplyTopic = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            bool blnResult = false;
            try
            {
                #region "Sequence from Dual"
                strQuery.Length = 0;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("SELECT ARTID.NEXTVAL FROM DUAL");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("SELECT NEXT VALUE FOR ARTID");
                }
                objDBHelper = new DBHelper(strTrialName);
                intValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                #endregion "Sequence from Dual"

                #region "Insert into ForumArticle"
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO FORUMARTICLE(ARTICLEID,PARENTID,AUTHORLOGIN,CREATIONTIMESTAMP,PRIVATEFLAG,SUMMARY,TEXT,DELETED)VALUES(");
                strQuery.Append("'" + intValue + "',");
                strQuery.Append("'" + hinhArticleID.Value + "',");
                strQuery.Append("'" + strLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                strQuery.Append("'',");
                strQuery.Append("'',");
                strQuery.Append("'" + txtReply.Text + "','N' )");
                dconReplyTopic = objDBHelper.GetConnObject();
                dtrReplyTopic = dconReplyTopic.BeginTransaction();
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrReplyTopic);
                #endregion "Insert into ForumArticle"
                dtrReplyTopic.Commit();
                blnResult = true;
            }
            catch (Exception ExReplySubmit)
            {
                if (dtrReplyTopic != null)
                dtrReplyTopic.Rollback();
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExReplySubmit);                
            }
            finally
            {
                dtrReplyTopic = null;
                if(objDBHelper!=null)
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        protected void cmdReplyCancel_Click(object sender, EventArgs e)
        {
            cmdReply.Enabled = true;
            cmdInvite.Enabled = true;
            pnlReply.Visible = false;
        }
    }
}