/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Forum
File Name : CreateTopic.aspx.cs
Type : Forum Interface 
Description : This page is used to create the topics
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 19-Oct-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/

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
    public partial class CreateTopic : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strSessionID = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string[] strarrUsers = null;
        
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
                    rbPublic.Attributes.Add("onclick", "javascript:return SelectedPublic('" + rbPublic.Checked + "','" + txtUsers.ClientID + "', '" + cmdInvite.ClientID + "','" + rbPublic.ClientID + "','" + hinhSelectedVal.ClientID + "' )");
                    rbPrivate.Attributes.Add("onclick", "javascript:return SelectedPrivate('" + rbPrivate.Checked + "','" + txtUsers.ClientID + "', '" + cmdInvite.ClientID + "','" + rbPrivate.ClientID + "','" + hinhSelectedVal.ClientID + "' )");
                    cmdInvite.Attributes.Add("onclick","javascript:return SelectUsers('" + txtUsers.ClientID + "')");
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
                string[] strarrResourceIDs = new string[19];
                strarrResourceIDs[0] = "RES_LBL_CREATETOPIC";
                strarrResourceIDs[1] = "RES_LBL_TITLE";
                strarrResourceIDs[2] = "RES_LBL_TOPICTEXT";
                strarrResourceIDs[3] = "RES_LBL_PUBLICTOPIC";
                strarrResourceIDs[4] = "RES_LBL_PRIVATETOPIC";
                strarrResourceIDs[5] = "RES_LBL_IFPRIVATEINVITEPARTICIPANTS";   
                strarrResourceIDs[6] = "RES_BTN_INVITE";
                strarrResourceIDs[7] = "RES_LBL_CREATE";
                strarrResourceIDs[8] = "RES_LBL_CANCEL";
                strarrResourceIDs[9] = "RES_MSG_SUMMARYHEADING";
                strarrResourceIDs[10] = "RES_MSG_TITLEEMPTY";
                strarrResourceIDs[11] = "RES_MSG_TOPICTEXTEMPTY";
                strarrResourceIDs[12] = "RES_MSG_TOPICTEXTEXCEEDS64KCHARS";
                strarrResourceIDs[13] = "RES_MSG_SELECTATLEASTONEINVITEE";
                strarrResourceIDs[14] = "RES_MSG_AUTHORCANNOTBEINVITED";
                strarrResourceIDs[15] = "RES_MSG_INVALIDADDRESS";
                strarrResourceIDs[16] = "RES_MSG_FORUM_MAILSUBJECT";
                strarrResourceIDs[17] = "RES_MSG_FORUM_MAILBODY_1";
                strarrResourceIDs[18] = "RES_MSG_FORUM_MAILBODY_2";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();  
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);

                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblTopicTitle.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblTopicText.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                rbPublic.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                rbPrivate.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lblInvite.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdInvite.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdCreate.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                hinhTopicTitleErrMsg.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                hinhTopicTextErrMsg.Value =  dtblResources.Rows[11]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                hinhInviteErrMsg.Value = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["ExistAuthorID"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["InvalidUsers"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["MessageSubject"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["MessageBody"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString().Replace(Environment.NewLine, "<br/>") + dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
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
        protected void cmdCreate_Click(object sender, EventArgs e)
        {
            bool blnCreate = CreateTopics();
            bool blnMail;
            
            if (blnCreate == true)
            {
                blnMail = SendMailFromCTForms();
                if (blnMail == true)
                {
                    NavigateToListPage();
                }
            }
            else if (hinhSelectedVal.Value == "T" && blnCreate == false)
            {
                txtUsers.Enabled = true;
                cmdInvite.Enabled = true;
            }
        }
        private bool CreateTopics()
        {
            
            StringBuilder strQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            IDbConnection dconCreateTopic = null;
            IDbTransaction dtrCreateTopic = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            int intValue = 0;
            int intResult = 0;
            int intCount = 0;
            string strFlag = string.Empty;            
            string ErrorMsg = ViewState["ExistAuthorID"].ToString();
            try
            {
                if (hinhSelectedVal.Value == "")
                {
                    strFlag = "F";
                }
                else
                {
                    strFlag = hinhSelectedVal.Value;
                }

                objDBHelper = new DBHelper(strTrialName); 
                if (txtUsers.Text != string.Empty)
                {
                    strarrUsers = txtUsers.Text.Split(',');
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
                        if (strLoginID == strarrUsers[i])
                        {
                            lblStatusMsg.Text = "";
                            lblStatusMsg.Text = ErrorMsg.Replace("%%1%%", strarrUsers[i]);
                            return false;
                        }
                    }
                }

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
                intValue = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                #endregion "Sequence from Dual"

                #region "Insert into ForumArticle"
                strQuery.Length = 0;
                strQuery.Append("INSERT INTO FORUMARTICLE(ARTICLEID,PARENTID,AUTHORLOGIN,CREATIONTIMESTAMP,PRIVATEFLAG,SUMMARY,TEXT,DELETED)VALUES(");
                strQuery.Append("'" + intValue + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                {
                    strQuery.Append("'',");
                }
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                {
                    strQuery.Append("NULL,");
                }                
                strQuery.Append("'" + strLoginID + "',");
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                strQuery.Append("'" + strFlag + "',");
                strQuery.Append("'" + txtTopicTitle.Text + "',");
                strQuery.Append("'" + txtTopicText.Text + "','N' )");
                dconCreateTopic = objDBHelper.GetConnObject();
                dtrCreateTopic = dconCreateTopic.BeginTransaction();
                intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateTopic);
                #endregion "Insert into ForumArticle"

                #region "Insert into ForumArticleInvite"  
                if (txtUsers.Text != string.Empty)
                {
                    strarrUsers = txtUsers.Text.Split(',');
                    for (int i = 0; i < strarrUsers.Length; i++)
                    {
                        strQuery.Length = 0;
                        strQuery.Append("INSERT INTO FORUMARTICLEINVITE(ARTICLEID,LOGINID,DELETED)VALUES(");
                        strQuery.Append("'" + intValue + "','" + strarrUsers[i] + "','N')");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrCreateTopic);
                    }
                }
                #endregion "Insert into ForumArticleInvite"
                dtrCreateTopic.Commit();
                return true;
            }
            catch (Exception ExCreateTopic)
            {
                if(dtrCreateTopic!=null)
                dtrCreateTopic.Rollback();
                AccLogHandler.LogException(strTrialName, ExCreateTopic);
                return false;
            }
            finally
            {
                if (objDBHelper != null)
                    dtrCreateTopic = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
        }
        private bool SendMailFromCTForms()
        {
            string strUTCDateTime = TimeZoneUtility.GetUTC();            
            strarrUsers = txtUsers.Text.Split(',');
            bool blnResult = false;
            try
            {
                if (rbPrivate.Checked == true)
                {
                    Acceliant.CoreLibrary.Mail objMail = new CoreLibrary.Mail();
                    for (int i = 0; i < strarrUsers.Length; i++)
                    {
                        ViewState["MessageBody"] = ViewState["MessageBody"] + hinhTopic.Value;
                        objMail.SendMailFromCTForms(strSessionID, strTrialName, strLoginID, strarrUsers[i], ViewState["MessageSubject"].ToString(), ViewState["MessageSubject"].ToString(), strUTCDateTime);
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
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();
        }
        private void NavigateToListPage()
        {
            Server.Transfer("TopicList.aspx?PageSelected=Forum");
        }
    }
}