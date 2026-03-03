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
    public partial class DeleteTopic : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strSessionID = string.Empty;        
        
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
                    
                    if (Request.QueryString["ArticleIDs"] != null)
                        hinhArticleIDs.Value = Request.QueryString["ArticleIDs"].ToString();
                    if (hinhArticleIDs.Value != string.Empty)
                        hinhArticleIDs.Value = hinhArticleIDs.Value + ",";                
                
                    if (Request.QueryString["AuthorLogin"] != null)
                        hinhAuthorLogin.Value = Request.QueryString["AuthorLogin"].ToString();
                    if (hinhAuthorLogin.Value != string.Empty)
                        hinhAuthorLogin.Value = Request.QueryString["AuthorLogin"].ToString();

                    if (Request.QueryString["Topic"] != null)
                        hinhTopic.Value = Request.QueryString["Topic"].ToString();
                    if (hinhTopic.Value != string.Empty)
                        hinhTopic.Value = Request.QueryString["Topic"].ToString();

                    hinhArticleIDs.Value = hinhArticleIDs.Value.TrimEnd(',');
                    hinhAuthorLogin.Value = hinhAuthorLogin.Value.TrimEnd(',');
                    hinhTopic.Value = hinhTopic.Value.TrimEnd(',');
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
                string[] strarrResourceIDs = new string[11];
                strarrResourceIDs[0] = "RES_LBL_DELETETOPIC";
                strarrResourceIDs[1] = "RES_MSG_PROVIDEREASONFORDELETINGTOPIC";
                strarrResourceIDs[2] = "RES_BTN_SUBMIT";
                strarrResourceIDs[3] = "RES_LBL_CANCEL";
                strarrResourceIDs[4] = "RES_MSG_ENTERARESASON";
                strarrResourceIDs[5] = "RES_MSG_REASONEXCEEDS500CHARS";
                strarrResourceIDs[6] = "RES_MSG_SUMMARYHEADING";
                strarrResourceIDs[7] = "RES_FORUMTOPIC_DELETED";
                strarrResourceIDs[8] = "RES_FORUMTOPIC_DELETEDMSG";
                strarrResourceIDs[9] = "RES_LBL_VISRENAME_MSG_REASON";
                strarrResourceIDs[10] = "RES_LBL_TOPIC";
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
            Server.Transfer("TopicList.aspx?PageSelected=Forum");            
        }

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool blnDelete = DeleteTopics();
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
        private bool DeleteTopics()
        {
            int intResult = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconDeleteTopic = null;
            IDbTransaction dtrDeleteTopic = null;
            bool blnResult = false;
            try
            {
                hinhArticleIDs.Value = hinhArticleIDs.Value.TrimEnd(',');
                strQuery.Length = 0;
                strQuery.Append("UPDATE FORUMARTICLE SET DELETED = 'Y' WHERE ARTICLEID IN (" + hinhArticleIDs.Value + ")");
                objDBHelper = new DBHelper(strTrialName);
                dconDeleteTopic = objDBHelper.GetConnObject();
                dtrDeleteTopic = dconDeleteTopic.BeginTransaction();
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteTopic);

                strQuery.Length = 0;
                strQuery.Append("UPDATE FORUMARTICLE SET DELETED = 'Y' WHERE PARENTID IN (" + hinhArticleIDs.Value + ")");
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteTopic);

                strQuery.Length = 0;
                strQuery.Append("UPDATE FORUMARTICLEINVITE SET DELETED = 'Y' WHERE ARTICLEID IN (" + hinhArticleIDs.Value + ")");
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrDeleteTopic);

                dtrDeleteTopic.Commit();
                blnResult= true;
            }
            catch (Exception ExDeleteTopic)
            {
                if(dtrDeleteTopic!=null)
                    dtrDeleteTopic.Rollback();
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExDeleteTopic);                
            }
            finally
            {
                if(objDBHelper !=null)
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }
        private bool SendMailFromCTForms()
        {
            string[] strarrAuthoLogin = null;
            string[] strarrTopic = null;
            strarrAuthoLogin = hinhAuthorLogin.Value.Split(',');
            strarrTopic = hinhTopic.Value.Split(',');
            string Topic= string.Empty;
            string Reason = string.Empty;
            string MessageSubject = string.Empty;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            bool blnResult = false;
            try
            {
                Acceliant.CoreLibrary.Mail objMail = new CoreLibrary.Mail();
                for (int i = 0; i < strarrAuthoLogin.Length; i++)
                {
                    Topic = ViewState["MessageTopic"].ToString() + " : " + strarrTopic[i];
                    Reason = ViewState["MessageReason"].ToString() + txtDelete.Text;
                    ViewState["MessageSubject"] = ViewState["MessageSubject"].ToString().Replace(Environment.NewLine, "<br/>") + Topic.Replace(Environment.NewLine, "<br/>") + Reason;
                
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