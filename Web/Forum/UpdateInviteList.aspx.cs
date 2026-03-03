/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Forum
File Name : UpdateInviteList.aspx.cs
Type : Forum Interface 
Description : This page is used to invite other users.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 30-Oct-2012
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
    public partial class UpdateInviteList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strSessionID = string.Empty;
        string[] strarrUsers = null;
        string strRedirectPath = string.Empty;
        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Convert.ToString(Session["LoginID"]);
            strTrialName = Convert.ToString(Session["TrialName"]);
            strLanguage = Convert.ToString(Session["Language"]);
            strSessionID = Convert.ToString(Session["SESSIONID"]);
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

                if (Request.QueryString["AuthorLogin"] != null)
                    hinhAuthor.Value = Request.QueryString["AuthorLogin"].ToString();
                if (hinhAuthor.Value != string.Empty)
                    hinhAuthor.Value = Request.QueryString["AuthorLogin"].ToString();

                hinhArticleID.Value = hinhArticleID.Value.TrimEnd(',');
                hinhUserName.Value = hinhUserName.Value.TrimEnd(',');
                hinhAuthor.Value = hinhAuthor.Value.TrimEnd(',');
                GetTopic();
                cmdInvite.Attributes.Add("onclick", "javascript:return SelectUsers('" + txtInvitees.ClientID + "');");
            }
            strRedirectPath = "EditTopic.aspx?PageSelected=Forum&ArticleID=" + hinhArticleID.Value + "&UserName=" + hinhUserName.Value;
        }
        private void Localization()
        {
            GlobalizationManager objGlobalization = new GlobalizationManager();
            DataTable dtblResources = new DataTable();
            try
            {
                #region "Lables"
                string[] strarrResourceIDs = new string[15];
                strarrResourceIDs[0] = "RES_LBL_MODIFYINVITATIONLIST";
                strarrResourceIDs[1] = "RES_LBL_TITLE";
                strarrResourceIDs[2] = "RES_LBL_DESCRIPTION";
                strarrResourceIDs[3] = "RES_LBL_INVITEES";
                strarrResourceIDs[4] = "RES_LBL_REMOVEUSERSDELNAMES";
                strarrResourceIDs[5] = "RES_BTN_INVITEOTHERS";
                strarrResourceIDs[6] = "RES_BTN_OK";
                strarrResourceIDs[7] = "RES_LBL_CANCEL";
                strarrResourceIDs[8] = "RES_MSG_FORUM_MAILSUBJECT";
                strarrResourceIDs[9] = "RES_MSG_FORUM_MAILBODY_1";
                strarrResourceIDs[10] = "RES_MSG_FORUM_MAILBODY_2";
                strarrResourceIDs[11] = "RES_MSG_SELECTONEINVITEE";
                strarrResourceIDs[12] = "RES_MSG_AUTHORCANNOTBEINVITED";                
                strarrResourceIDs[13] = "RES_MSG_INVALIDADDRESS";
                strarrResourceIDs[14] = "RES_MSG_SUMMARYHEADING";

                
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);

                lblForumHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();       
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();       
                lblTitle.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblDescription.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblInvitees.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblRemoveMsg.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdInvite.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdSubmit.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["MessageSubject"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["MessageBody"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString().Replace(Environment.NewLine, "<br/>") + dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                hinhInviteErrMsg.Value = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["ExistAuthorID"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["InvalidUsers"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                vsumMessages.HeaderText = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                
                #endregion "Lables"
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
                objGlobalization = null;
            }

        }
        private void GetTopic()
        {
            string strUsers = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblTopics = null;                  
            try
            {
                strQuery.Length = 0;
                strQuery.Append("SELECT A.SUMMARY, A.TEXT, B.LOGINID FROM FORUMARTICLE A, FORUMARTICLEINVITE B WHERE A.ARTICLEID=B.ARTICLEID AND B.DELETED != 'Y' AND B.ARTICLEID='" + hinhArticleID.Value + "'");
                DBHelper objDBHelper = new DBHelper(strTrialName);
                dtblTopics = new DataTable();     
                dtblTopics = objDBHelper.FillDataTable(strQuery.ToString());
                lblTitleValue.Text = dtblTopics.Rows[0]["SUMMARY"].ToString();
                hinhTopic.Value = dtblTopics.Rows[0]["SUMMARY"].ToString();
                lblDescriptionVal.Text = dtblTopics.Rows[0]["TEXT"].ToString();
                for (int i = 0; i < dtblTopics.Rows.Count; i++)
                {
                    strUsers = strUsers + dtblTopics.Rows[i]["LOGINID"].ToString() + ",";
                    txtInvitees.Text = strUsers;
                }
                txtInvitees.Text = txtInvitees.Text.TrimEnd(',');
            }
            catch (Exception ExGetTopic)
            {
                AccLogHandler.LogException(strTrialName, ExGetTopic);
            }
            finally
            {
                if(dtblTopics!=null)
                dtblTopics.Dispose();                
            }
        }        

        protected void cmdSubmit_Click(object sender, EventArgs e)
        {
            bool blnSubmit = UpdateInviteeList();
            bool blnMail;
            if (blnSubmit == true)
            {
                blnMail = SendMailFromCTForms();
                if (blnMail == true)
                {
                    NavigateToListPage();
                }
            }
        }
        private bool UpdateInviteeList()
        {
            int intResult = 0;
            int intCount = 0;
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconUpdate = null;
            IDbTransaction dtrUpdate = null;
            string ErrorMsg = ViewState["ExistAuthorID"].ToString();
            bool blnResult = false;
            try
            {
                strarrUsers = txtInvitees.Text.Split(',');
                objDBHelper = new DBHelper(strTrialName);
                for (int i = 0; i < strarrUsers.Length; i++)
                {
                    strQuery.Length = 0;
                    strQuery.Append("SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + strarrUsers[i] + "'");
                    intCount = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intCount == 0)
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = strarrUsers[i] + "-" + ViewState["InvalidUsers"].ToString();
                        return false;
                    }
                    if (hinhAuthor.Value == strarrUsers[i])
                    {
                        lblStatusMsg.Text = "";
                        lblStatusMsg.Text = ErrorMsg.Replace("%%1%%",strarrUsers[i]);
                        return false;
                    }
                }
                
                dconUpdate = objDBHelper.GetConnObject();
                dtrUpdate = dconUpdate.BeginTransaction();
                strQuery.Length = 0;
                strQuery.Append("DELETE FROM FORUMARTICLEINVITE WHERE ARTICLEID = '" + hinhArticleID.Value + "'");
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);

                for(int i = 0;i < strarrUsers.Length;i++)
                {
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO FORUMARTICLEINVITE(ARTICLEID,LOGINID,DELETED)VALUES('" + hinhArticleID.Value + "','" + strarrUsers[i] + "','N')");
                    intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrUpdate);
                }
                dtrUpdate.Commit();
                blnResult = true;
            }
            catch (Exception ExUpdateInviteeList)
            {
                if(dtrUpdate!=null)
                dtrUpdate.Rollback();
                blnResult = false;
                AccLogHandler.LogException(strTrialName, ExUpdateInviteeList);                
            }
            finally
            {
                if(objDBHelper!=null)
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
                dtrUpdate = null;
            }
            return blnResult;
        }
        private bool SendMailFromCTForms()
        {
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            strarrUsers = txtInvitees.Text.Split(',');
            bool blnResult = false;
            try
            {
                Acceliant.CoreLibrary.Mail objMail = new CoreLibrary.Mail();
                for (int i = 0; i < strarrUsers.Length; i++)
                {
                    ViewState["MessageBody"] = ViewState["MessageBody"] + hinhTopic.Value;
                    objMail.SendMailFromCTForms(strSessionID, strTrialName, strLoginID, strarrUsers[i], ViewState["MessageSubject"].ToString(), ViewState["MessageSubject"].ToString(), strUTCDateTime);                    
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
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
             NavigateToListPage();
        }
        private void NavigateToListPage()
        {
             Server.Transfer(strRedirectPath);
        }
    }
}