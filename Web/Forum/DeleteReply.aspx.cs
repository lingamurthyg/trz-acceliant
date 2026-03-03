using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Text;
using Acceliant.DataHandler;
using Acceliant.GlobalizationHandler;
using Acceliant.ExceptionHandler;
using Acceliant.LogHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Forum
{
    public partial class DeleteReply : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strSessionID = string.Empty;
        string strRedirectPath = string.Empty;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                strSessionID = Session["SESSIONID"].ToString();    
                Localization();            

                if (!IsPostBack)
                {
                    if (Request.QueryString["ArticleID"] != null)
                        hinhArticleID.Value = Request.QueryString["ArticleID"].ToString();
                    if (hinhArticleID.Value != string.Empty)
                        hinhArticleID.Value = hinhArticleID.Value + ",";

                    if (Request.QueryString["UserName"] != null)
                        hinhUserName.Value = Request.QueryString["UserName"].ToString();
                    if (hinhUserName.Value != string.Empty)
                        hinhUserName.Value = Request.QueryString["UserName"].ToString();

                    if (Request.QueryString["SelectedArticleIDs"] != null)
                        hinhSelectedArticleID.Value = Request.QueryString["SelectedArticleIDs"].ToString();
                    if (hinhSelectedArticleID.Value != string.Empty)
                        hinhSelectedArticleID.Value = Request.QueryString["SelectedArticleIDs"].ToString();   
                 
                    if (Request.QueryString["AuthorLogin"] != null)
                        hinhAuthorLogin.Value = Request.QueryString["AuthorLogin"].ToString();
                    if (hinhAuthorLogin.Value != string.Empty)
                        hinhAuthorLogin.Value = Request.QueryString["AuthorLogin"].ToString();
                    
                    if (Request.QueryString["Topic"] != null)
                        hinhTopic.Value = Request.QueryString["Topic"].ToString();
                    if (hinhTopic.Value != string.Empty)
                        hinhTopic.Value = Request.QueryString["Topic"].ToString();

                    if (Request.QueryString["RepliedText"] != null)
                        hinhRepliedText.Value = Request.QueryString["RepliedText"].ToString();
                    if (hinhRepliedText.Value != string.Empty)
                        hinhRepliedText.Value = Request.QueryString["RepliedText"].ToString();

                        hinhArticleID.Value = hinhArticleID.Value.TrimEnd(',');
                        hinhSelectedArticleID.Value = hinhSelectedArticleID.Value.TrimEnd(',');
                        hinhUserName.Value = hinhUserName.Value.TrimEnd(',');
                        hinhAuthorLogin.Value = hinhAuthorLogin.Value.TrimEnd(',');
                        hinhTopic.Value = hinhTopic.Value.TrimEnd(',');
                        hinhRepliedText.Value = hinhRepliedText.Value.TrimEnd(',');                        
                }
                strRedirectPath = "EditTopic.aspx?PageSelected=Forum&ArticleID=" + hinhArticleID.Value + "&UserName=" + hinhUserName.Value;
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
                string[] strarrResourceIDs = new string[12];
                strarrResourceIDs[0] = "RES_LBL_DELETEREPLY";
                strarrResourceIDs[1] = "RES_LBL_PROVIDEREASONDFORDELETINGREPLY";
                strarrResourceIDs[2] = "RES_BTN_SUBMIT";
                strarrResourceIDs[3] = "RES_LBL_CANCEL";
                strarrResourceIDs[4] = "RES_MSG_ENTERARESASON";
                strarrResourceIDs[5] = "RES_MSG_REASONEXCEEDS500CHARS";
                strarrResourceIDs[6] = "RES_MSG_SUMMARYHEADING";
                strarrResourceIDs[7] = "RES_FORUMTOPIC_DELETED";
                strarrResourceIDs[8] = "RES_FORUMTOPIC_DELETEREPLYMSG";
                strarrResourceIDs[9] = "RES_LBL_VISRENAME_MSG_REASON";
                strarrResourceIDs[10] = "RES_LBL_TOPIC";
                strarrResourceIDs[11] = "RES_BTN_REPLY";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);

                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblDelete.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                hinhDeleteErrMsg.Value = dtblResources.Rows[4]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                vsummsg.HeaderText = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["MessageBody"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MessageSubject"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["MessageReason"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["MessageTopic"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["MessageReply"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                #endregion "Lables"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();               
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();
        }
        private void NavigateToListPage()
        {
            Server.Transfer(strRedirectPath);           
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {           
            bool blnDelete = DeleteReplies();
            bool blnMail;
            if (blnDelete == true)
            {               
                blnMail = SendMailFromCTForms();
                if (blnMail == true)
                {
                    NavigateToListPage();
                }                
            }
        }
        private bool DeleteReplies()
        {
            int intResult = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDeleteReply = null;
            IDbTransaction dtrDeleteReply = null;
            bool blnResult = false;
            try
            {
                strQuery.Length = 0;
                strQuery.Append("UPDATE FORUMARTICLE SET DELETED = 'Y' WHERE ARTICLEID IN (" + hinhSelectedArticleID.Value + ")");
                objDBHelper = new DBHelper(strTrialName);
                dconDeleteReply = objDBHelper.GetConnObject();
                dtrDeleteReply = dconDeleteReply.BeginTransaction();
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteReply);

                strQuery.Length = 0;
                strQuery.Append("UPDATE FORUMARTICLEINVITE SET DELETED = 'Y' WHERE ARTICLEID IN (" + hinhSelectedArticleID.Value + ")");
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteReply);

                dtrDeleteReply.Commit();
                blnResult = true;
            }
            catch (Exception ExDeleteReply)
            {
                blnResult = false;
                if(dtrDeleteReply!=null)
                dtrDeleteReply.Rollback();
                AccLogHandler.LogException(strTrialName, ExDeleteReply);                
            }
            finally
            {
                if(objDBHelper!=null)
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                dtrDeleteReply = null;
            }
            return blnResult;
        }
        private bool SendMailFromCTForms()
        {
            string[] strarrAuthoLogin = null;
            string[] strarrRepliedText = null;            
            string Topic = string.Empty;
            string Reason = string.Empty;
            string Reply = string.Empty;
            string MessageSubject = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            strarrAuthoLogin = hinhAuthorLogin.Value.Split(',');
            strarrRepliedText = hinhRepliedText.Value.Split(',');
            bool blnResult = false;
            try
            {
               Acceliant.CoreLibrary.Mail objMail = new CoreLibrary.Mail();
                for (int i = 0; i < strarrAuthoLogin.Length; i++)
                {
                    Topic = ViewState["MessageTopic"].ToString() + " : " + hinhTopic.Value;
                    Reply = ViewState["MessageReply"].ToString() + " : " + strarrRepliedText[i];
                    Reason = ViewState["MessageReason"].ToString() + txtDelete.Text;
                    ViewState["MessageSubject"] = ViewState["MessageSubject"].ToString().Replace(Environment.NewLine, "<br/>") + Topic.Replace(Environment.NewLine,"<br/>") + Reply.Replace(Environment.NewLine,"<br/>");
                    if (strLoginID != Convert.ToString(strarrAuthoLogin[i]))
                    {
                        objMail.SendMailFromCTForms(strSessionID, strTrialName, strLoginID, strarrAuthoLogin[i], ViewState["MessageBody"].ToString(), ViewState["MessageSubject"].ToString(), strUTCDateTime);
                    }
                   
                }
                blnResult = true;
            }
            catch (Exception ExSendMail)
            {
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExSendMail);                
            }
            finally
            {
            }
            return blnResult;
        }
    }
}