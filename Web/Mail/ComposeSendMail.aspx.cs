/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : ComposeSendMail.aspx.cs
Type : User Interface 
Description : This class is used to Compose and Send mail
Author : GOWRISHAKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 01-Dec-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version Date Author Change Description
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using System.Xml;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Mail
{
    public partial class ComposeSendMail : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        double dblTimeDiff = 0;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        string strSearchValue = string.Empty;
        string strAdditionalWhereCondition = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intMsgId = 0;
        string strPageType = string.Empty;
        string strCreateUpdatePermission = string.Empty;
        public string strFromPage = string.Empty;
        int intOldAttchmentSerialNo = 0;
        public string strFromPageToAddressBook = "TEAMSITE";

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);
                dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    lblAttach1.Visible = false;
                    lblAttach2.Visible = false;
                    imbAttach1.Visible = false;
                    imbAttach2.Visible = false;
                    lblAttachNotes.Visible = true;
                    if ((ViewState["MsgId"] != null) && (Convert.ToString(ViewState["Send"]) == "Reply"))
                    {
                        ViewState["FwdFlag"] = "false";
                        Replymsg();
                        lblComposeHeading.Text = Convert.ToString(ViewState["RES_MSG_REPLYMESSAGE"]);
                        lblComposeMsg.Text = Convert.ToString(ViewState["RES_MSG_REPLYMESSAGE"]);
                        txtSendCC.Text = "";
                    }
                    else if ((ViewState["MsgId"] != null) && (Convert.ToString(ViewState["Send"]) == "Replyall"))
                    {
                        ViewState["FwdFlag"] = "false";
                        Replyallmsg();
                        lblComposeHeading.Text = Convert.ToString(ViewState["RES_MSG_FORWARDMESSAGE"]);
                        lblComposeMsg.Text = Convert.ToString(ViewState["RES_MSG_FORWARDMESSAGE"]);
                    }
                    else if ((ViewState["MsgId"] != null) && (Convert.ToString(ViewState["Send"]) == "Fwd"))
                    {
                        lblAttachNotes.Visible = false;
                        Fwdmsg();
                        txtSendCC.Text = "";
                        txtSendBcc.Text = "";
                        lblAttach1.Visible = true;
                        lblAttach2.Visible = true;
                    }
                   
                }
                cmdSelectSendTo.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtSendTo.ClientID + "','" + hinhSendToID.ClientID + "');");
                cmdSelectSendCC.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtSendCC.ClientID + "','" + hinhSendCCID.ClientID + "');");
                cmdSelectSendBcc.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtSendBcc.ClientID + "','" + hinhSendBccID.ClientID + "');");
                txtSendTo.Attributes.Add("readonly", "readonly");
                txtSendCC.Attributes.Add("readonly", "readonly");
                txtSendBcc.Attributes.Add("readonly", "readonly");

                this.ClientScript.RegisterOnSubmitStatement(this.GetType(), "EscapeField", "EscapeField();");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
            }
            finally
            {
            }
        }
        #region "User Defined Functions"

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Initialize
        Description : This method is used to Initialize all the entry level variables and controls
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Initialize()
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
                if (Request.QueryString["fromFolderID"] != null)
                    ViewState["fromFolderID"] = Request.QueryString["fromFolderID"].ToString();
                if (Request.QueryString["MsgId"] != null)
                    ViewState["MsgId"] = Request.QueryString["MsgId"].ToString();
                if (Request.QueryString["FROMPAGE"] != null)
                    ViewState["FROMPAGE"] = Request.QueryString["FROMPAGE"].ToString();
                strFromPage = Convert.ToString(ViewState["FROMPAGE"]);
                if (Request.QueryString["FROMPAGETOADD"] != null)
                    ViewState["FROMPAGETOADD"] = Request.QueryString["FROMPAGETOADD"].ToString();
                strFromPageToAddressBook = Convert.ToString(ViewState["FROMPAGETOADD"]);
                if (Request.QueryString["Send"] != null)
                    ViewState["Send"] = Request.QueryString["Send"].ToString();
                if (Convert.ToString(ViewState["FROMPAGE"]) == "EPRO")
                {
                    strPageType = "EPRO";
                    pnlAttachment.Visible = false;
                }
                else
                {
                    strPageType = string.Empty;
                    pnlAttachment.Visible = true;
                }
            }
            catch (Exception ExInitialize)
            {
                AccLogHandler.LogException(strTrialName, ExInitialize);
            }
            finally
            {
            }
        }

        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description : This Method is used to assign localized text for controls and alerts
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            DataTable dtblResources = new DataTable();
            try
            {
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string[] strarrResourceId = new string[42];
                strarrResourceId[0] = "RES_LBL_COMPOSESENDSCREENPAGETITLE";
                strarrResourceId[1] = "RES_LBL_COMPOSENEWMESSAGE";
                strarrResourceId[2] = "RES_LBL_REQFIELDSMARKEDWITHASTERIK";
                strarrResourceId[3] = "RES_LBL_NEWMESSAGE";
                strarrResourceId[4] = "RES_LBL_TO";
                strarrResourceId[5] = "RES_BTN_SELECTUSERS";
                strarrResourceId[6] = "RES_LBL_ALLOWSTOSELECTUSERS";
                strarrResourceId[7] = "RES_LBL_CC";
                strarrResourceId[8] = "RES_LBL_BCC";
                strarrResourceId[9] = "RES_LBL_SUBJECT";
                strarrResourceId[10] = "RES_LBL_MESSAGE";
                strarrResourceId[11] = "RES_LBL_SENDAREADRECEIPT";
                strarrResourceId[12] = "RES_LBL_RADIOYES";
                strarrResourceId[13] = "RES_LBL_RADIONO";
                strarrResourceId[14] = "RES_LBL_ATTACHMENT";
                strarrResourceId[15] = "RES_BTN_ADDREMOVEFILES";
                strarrResourceId[16] = "RES_LBL_ALTADDREMOVEFILES";
                strarrResourceId[17] = "RES_BTN_SEND";
                strarrResourceId[18] = "RES_LBL_ALTSENDMSGTOUSERS";
                strarrResourceId[19] = "RES_LBL_CANCEL";
                strarrResourceId[20] = "RES_LBL_ALTRETURNTOINBOX";
                strarrResourceId[21] = "RES_LBL_BACKTOTOP";
                strarrResourceId[22] = "RES_MSG_REPLYMSGERROR";
                strarrResourceId[23] = "RES_LBL_FROMCOLON";
                strarrResourceId[24] = "RES_LBL_DATESENTCOLON";
                strarrResourceId[25] = "RES_LBL_TOCOLON";
                strarrResourceId[26] = "RES_LBL_CCCOLON";
                strarrResourceId[27] = "RES_LBL_SUBCOLON";
                strarrResourceId[28] = "RES_MSG_MAILSUBJECTCHARSIZEVALIDATION";
                strarrResourceId[29] = "RES_MSG_MESSAGEBODYSIZELIMIT";
                strarrResourceId[30] = "RES_MSG_INVALIDUSERNOMSESSAGESEND";
                strarrResourceId[31] = "RES_MSG_TOADDRESSMANDATORY";
                strarrResourceId[32] = "RES_LBL_NOSUBJECT";
                strarrResourceId[33] = "RES_MSG_INSIDEEXCEPTION";
                strarrResourceId[34] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[35] = "RES_MSG_UPLOADATTACHMENTSIZEEXCEEDS";
                strarrResourceId[36] = "RES_LBL_NOTESATTACH";
                strarrResourceId[37] = "RES_LBL_SAMEFILEATTACHED";
                strarrResourceId[38] = "RES_MSG_UPLOADFILEDOESNOTEXIST";
                strarrResourceId[39] = "RES_MSG_FILENAMELENGTHVALIDATION";
                strarrResourceId[40] = "RES_MSG_REPLYMESSAGE";
                strarrResourceId[41] = "RES_MSG_FORWARDMESSAGE";
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["RES_MSG_REPLYMESSAGE"] = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_FORWARDMESSAGE"] = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_UPLOADATTACHMENTSIZEEXCEEDS"] = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SAMEFILEATTACHED"] = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_UPLOADFILEDOESNOTEXIST"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_FILENAMELENGTHVALIDATION"] = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                lblAttachNotes.Text = dtblResources.Rows[36]["RESOURCEVALUE"].ToString();
                vsumCompose.HeaderText = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                lblComposeHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblComposeMsg.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblMsgMandatory.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["NewMsg"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblSendTo.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdSelectSendTo.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdSelectSendCC.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdSelectSendBcc.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdSelectSendTo.ToolTip = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdSelectSendCC.ToolTip = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdSelectSendBcc.ToolTip = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblSendCC.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                lblSendBcc.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                lblSubject.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblMailMessage.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblSendAReceipt.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                rdlSendReceipt.Items[0].Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                rdlSendReceipt.Items[1].Text = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                lblAttachment.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdSave.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                cmdSave.ToolTip = dtblResources.Rows[18]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["REPLYMSGERROR"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_FROMCOLON"] = dtblResources.Rows[23]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_DATESENTCOLON"] = dtblResources.Rows[24]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_TOCOLON"] = dtblResources.Rows[25]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_CCCOLON"] = dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SUBCOLON"] = dtblResources.Rows[27]["RESOURCEVALUE"].ToString();
                ViewState["InvalidUsers"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                hinhSendToErrMsg.Value = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                ViewState["NoSubject"] = dtblResources.Rows[32]["RESOURCEVALUE"].ToString();
                ViewState["InsideException"] = dtblResources.Rows[33]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExLocalization)
            {
                AccLogHandler.LogException(strTrialName, ExLocalization);
            }
            finally
            {
                dtblResources.Dispose();
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : NavigateToList
        Description : This Method is used to Navigate away from the current page
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void NavigateToList()
        {
            Server.Transfer("FolderDetails.aspx?PageSelected=Mail");
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Replymsg
        Description : This Method is used to reply to a message
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Replymsg()
        {
            IDataReader drdrGroup = null;
            string lstrSelectQuery = string.Empty;
            string lstrFrom = string.Empty;
            string lstrDateSent = string.Empty;
            string lstrMsgBody = string.Empty;
            intMsgId = Convert.ToInt32(ViewState["MsgId"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconGroup = objDBHelper.GetConnObject();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT TO_CHAR(DATESENT+(" + dblTimeDiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss')DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),108) as DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                drdrGroup = objDBHelper.ExecuteDataReader(lstrSelectQuery, dconGroup);
                while (drdrGroup.Read())
                {
                    lstrDateSent = Convert.ToString(drdrGroup["DATESENT"]);
                    lstrMsgBody = Convert.ToString(drdrGroup["MESSAGEBODY"]);
                    lstrFrom = Convert.ToString(drdrGroup["FROMLOGINID"]);
                    txtSendTo.Text = Convert.ToString(drdrGroup["FROMLOGINID"]);
                    txtSubject.Text = Convert.ToString(drdrGroup["MESSAGESUBJECT"]);
                    if (txtSubject.Text.IndexOf("Re:") != 0)
                        txtSubject.Text = "Re: " + txtSubject.Text;
                }
                drdrGroup.Dispose();
                drdrGroup = null;
                dconGroup.Close();
                objDBHelper = null;
                Displaymsgtext(lstrFrom, lstrDateSent, lstrMsgBody);
            }
            catch (Exception exReplymsg)
            {
                AccLogHandler.LogException(strTrialName, exReplymsg);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Replymsg
        Description : This Method is used to reply to a message for all the users
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Replyallmsg()
        {
            IDataReader drdrGroup = null;
            string lstrSelectQuery = string.Empty;
            string lstrFrom = string.Empty;
            string lstrDateSent = string.Empty;
            string lstrMsgBody = string.Empty;
            intMsgId = Convert.ToInt32(ViewState["MsgId"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconGroup = objDBHelper.GetConnObject();
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT TO_CHAR(DATESENT+(" + dblTimeDiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss')DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),108) as DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                drdrGroup = objDBHelper.ExecuteDataReader(lstrSelectQuery, dconGroup);
                while (drdrGroup.Read())
                {
                    lstrDateSent = Convert.ToString(drdrGroup["DATESENT"]);
                    lstrMsgBody = Convert.ToString(drdrGroup["MESSAGEBODY"]);
                    lstrFrom = Convert.ToString(drdrGroup["FROMLOGINID"]);
                 //   txtSendTo.Text = Convert.ToString(drdrGroup["FROMLOGINID"]);
                    txtSubject.Text = Convert.ToString(drdrGroup["MESSAGESUBJECT"]);
                    if (txtSubject.Text.IndexOf("Re:") != 0)
                        txtSubject.Text = "Re: " + txtSubject.Text;
                }
                drdrGroup.Dispose();
                drdrGroup = null;
                dconGroup.Close();
                objDBHelper = null;
                Displaymsgtext(lstrFrom, lstrDateSent, lstrMsgBody);
            }
            catch (Exception exReplymsg)
            {
                AccLogHandler.LogException(strTrialName, exReplymsg);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Displaymsgtext
        Description : This Method is used to display reply/forward message
        Author : GOWRISHANKAR S
        Arguments : pstrDateSent, pstrMsgBody
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Displaymsgtext(string pstrFrom, string pstrDateSent, string pstrMsgBody)
        {
            
            string lstrSelectQuery = string.Empty;
            string lstrToIds = string.Empty;
            string lstrCCIds = string.Empty;
            string lstrRepMsgBody = "";
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                if (Convert.ToString(ViewState["Send"]) == "Replyall")
                {
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,TOLOGINID || ',')).EXTRACT('//text()').GetClobVal() TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + intMsgId + "'AND TYPE='t'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS varchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + intMsgId + "'AND TYPE='t' FOR XML PATH('')),2,200000) AS SingleCol";
                    lstrToIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                    lstrToIds = lstrToIds.Trim().TrimEnd(',');
                    if (lstrToIds.Length > 0)
                    {                       
                        txtSendTo.Text =  lstrToIds;
                    }
                }
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,TOLOGINID || ',')).EXTRACT('//text()').GetClobVal() TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + intMsgId + "'AND TYPE='c'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS varchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + intMsgId + "'AND TYPE='c' FOR XML PATH('')),2,200000) AS SingleCol";
                lstrCCIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrCCIds = lstrCCIds.Trim().TrimEnd(',');
                if (txtSendCC.Text.Length > 0)
                {
                    txtSendCC.Text = txtSendCC.Text + "," + lstrCCIds;
                }
                else
                {
                    txtSendCC.Text = lstrCCIds;
                }

                
                lstrRepMsgBody = "\n\n\n----------------------------\n";
                lstrRepMsgBody += ViewState["RES_LBL_FROMCOLON"].ToString() + pstrFrom + "\n";
                lstrRepMsgBody += ViewState["RES_LBL_DATESENTCOLON"].ToString() + pstrDateSent + "\n";
                lstrRepMsgBody += ViewState["RES_LBL_TOCOLON"].ToString() + lstrToIds + "\n";
                lstrRepMsgBody += ViewState["RES_LBL_CCCOLON"].ToString() + lstrCCIds + "\n";
                lstrRepMsgBody += ViewState["RES_LBL_SUBCOLON"].ToString() + txtSubject.Text + "\n\n";
                lstrRepMsgBody += pstrMsgBody;
                txtMailMessage.Text = lstrRepMsgBody;
            }
            catch (Exception exDisplaymsgtext)
            {
                AccLogHandler.LogException(strTrialName, exDisplaymsgtext);
            }
            finally
            {
            }
        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Fwdmsg
        Description : This Method is used to forward a message
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Fwdmsg()
        {
            DBHelper objDBHelper = new DBHelper(strTrialName);
            IDbConnection dconMail = objDBHelper.GetConnObject();
            IDataReader drdrMail = null;
            string lstrSelectQuery = string.Empty;
            string lstrFrom = string.Empty;
            string lstrDateSent = string.Empty;
            string lstrMsgBody = string.Empty;
            intMsgId = Convert.ToInt32(ViewState["MsgId"]);
            try
            {
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT TO_CHAR(DATESENT+(" + dblTimeDiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss')DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),108) as DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                drdrMail = objDBHelper.ExecuteDataReader(lstrSelectQuery, dconMail);
                while (drdrMail.Read())
                {
                    intOldAttchmentSerialNo = Convert.ToInt32(drdrMail["ATTACHMENTSERIALNO"]);
                    ViewState["intOldAttchmentSerialNo"] = intOldAttchmentSerialNo.ToString();
                    lblAttach1.Text = Convert.ToString(drdrMail["ATTACHMENTNAME1"]);
                    lblAttach2.Text = Convert.ToString(drdrMail["ATTACHMENTNAME2"]);
                    hinhAttachedId1.Value = Convert.ToString(drdrMail["ATTACHMENTID1"]);
                    hinhAttachedId2.Value = Convert.ToString(drdrMail["ATTACHMENTID2"]); 
                    lstrDateSent = Convert.ToString(drdrMail["DATESENT"]);
                    lstrMsgBody = Convert.ToString(drdrMail["MESSAGEBODY"]);
                    lstrFrom = Convert.ToString(drdrMail["FROMLOGINID"]);
                    txtSubject.Text = Convert.ToString(drdrMail["MESSAGESUBJECT"]);
                    if (txtSubject.Text.IndexOf("Fwd:") != 0)
                        txtSubject.Text = "Fwd: " + txtSubject.Text;
                }
                drdrMail.Dispose();
                drdrMail = null;
                dconMail.Close();
                objDBHelper = null;
                if (lblAttach1.Text == "null")
                    lblAttach1.Text = string.Empty;
                if (lblAttach2.Text == "null")
                    lblAttach2.Text = string.Empty;
                Displaymsgtext(lstrFrom, lstrDateSent, lstrMsgBody);
                ViewState["FwdFlag"] = "true";
                fuAttach1.Visible = false;
                fuAttach2.Visible = false;
                if(lblAttach1.Text==string.Empty && lblAttach2.Text == string.Empty)
                {
                    lblAttachment.Visible = false;
                    lblbAttachColon.Visible = false;
                }
            }
            catch (Exception exReplymsg)
            {
                AccLogHandler.LogException(strTrialName, exReplymsg);
            }
            finally
            {
            }


        }
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : SendMessage
        Description : This Method is used to send a message
        Author : GOWRISHANKAR S
        Arguments : N/A
        Returns : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void SendMessage()
        {
            int lintAttachmentid1 = 0;
            int lintAttachmentid2 = 0;
            string lstrFileName1 = string.Empty;
            string lstrFileName2 = string.Empty;
            string lstrFilePath1 = string.Empty;
            string lstrFilePath2 = string.Empty;
            string lstrBasePath = string.Empty;
            int lintAttachmentSerialNo = 0;
            int lintSerialNo = 0;
            string lstrAttachmentSubDirectory = string.Empty;
            string lstrAttachmentDirectory = string.Empty;
            string lstrAttachmentNewDirectory = string.Empty;
            string[] lstrarrSendTo = null;
            string[] lstrarrSendCc = null;
            string[] lstrarrSendBcc = null;
            string lstrSourceFile = "";
            string lstrDestinationFile = "";
            string lstrUnitedUsers = string.Empty;
            string[] lstrarrValidUsers = null;
            DBHelper objDBHelper = null;
            DataTable dtblAttachSerial = new DataTable();
            IDbConnection dconMail = null;
            IDataReader drdrMail = null;
            IDbTransaction dtrMail = null;
            CTAdmin objCTAdmin = null;
            string lstrBaseFilePath = string.Empty;
            string lstrQuery = string.Empty;
            string lstrUTCDateTime = string.Empty;
            int lintLoop = 0;
            int lintNewMessageId = 0;
            string lstrMessageFlag = "0";
            int intExeucteResult = 0;
            string lstrMsgSubject = string.Empty;
            string lstrMsgBody = string.Empty;
            string lstrReadReceitRequired = string.Empty;
            int lIntCountFolder = 0;
            int lintCountMsgRec = 0;
            int lintSerialNo1 = 0;
            if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                lstrMessageFlag = "1";
            try
            {
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                objDBHelper = new DBHelper(strTrialName);
                dconMail = objDBHelper.GetConnObject();
                drdrMail = null;
                dtrMail = dconMail.BeginTransaction();
                objCTAdmin = new CTAdmin();
                if (rdlSendReceipt.Items[0].Selected == true)
                    lstrReadReceitRequired = "t";
                else if (rdlSendReceipt.Items[1].Selected == true)
                    lstrReadReceitRequired = "f";
                lstrUnitedUsers = txtSendTo.Text;
                if (txtSendCC.Text != "")
                    lstrUnitedUsers += "," + txtSendCC.Text;
                if (txtSendBcc.Text != "")
                    lstrUnitedUsers += "," + txtSendBcc.Text;
                lstrarrValidUsers = lstrUnitedUsers.Split(',');
                for (lintLoop = 0; lintLoop < lstrarrValidUsers.Length; lintLoop++)
                {
                    // Added for CR 1172		
                    if (ViewState["FROMPAGE"] != null && ViewState["FROMPAGE"].ToString() == "EPRO")
                        lstrQuery = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE LOGINID = '" + lstrarrValidUsers[lintLoop] + "'";
                    else
                        lstrQuery = "SELECT COUNT(*) FROM CTUSER WHERE LOGINID = '" + lstrarrValidUsers[lintLoop] + "'";
                    if (Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery)) == 0)
                    {
                        lblMessage.Text = ViewState["InvalidUsers"].ToString();
                        lblMessage.Visible = true;
                        txtMailMessage.Text = HttpUtility.UrlDecode(txtMailMessage.Text);
                        ViewState["MessageSend"] = "N";
                        return;
                    }
                }

                lstrarrSendTo = txtSendTo.Text.Trim(',').Split(',');
                lstrarrSendCc = txtSendCC.Text.Trim(',').Split(',');
                lstrarrSendBcc = txtSendBcc.Text.Trim(',').Split(',');

                if (Configuration.DefaultConnection.ToUpper() == strOracle)
				    lstrQuery = "SELECT MESSAGEIDSEQ.NEXTVAL FROM DUAL";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = "SELECT NEXT VALUE FOR MESSAGEIDSEQ";
                lintNewMessageId = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                if (Convert.ToString(ViewState["FwdFlag"]) == "true")
                {
                    if (lblAttach1.Text == "null")
                        lblAttach1.Text = string.Empty;
                    if (lblAttach2.Text == "null")
                        lblAttach2.Text = string.Empty;
                    if (lblAttach1.Text != "" || lblAttach2.Text != "")
                    {
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT NVL(MAX(attachmentid1),0)+1,NVL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT ISNULL(MAX(attachmentid1),0)+1,ISNULL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                        dtblAttachSerial = objDBHelper.FillDataTable(lstrQuery);
                        if (dtblAttachSerial.Rows.Count > 0)
                        {
                            lintAttachmentid1 = Convert.ToInt32(dtblAttachSerial.Rows[0][0]);
                            lintAttachmentid2 = Convert.ToInt32(dtblAttachSerial.Rows[0][1]);
                        }
                        intOldAttchmentSerialNo = Convert.ToInt32(ViewState["intOldAttchmentSerialNo"]);
                        lstrBaseFilePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                        lstrAttachmentDirectory = lstrBaseFilePath + strTrialName + "/" + "Mail/";
                        lstrAttachmentSubDirectory = lstrAttachmentDirectory + intOldAttchmentSerialNo.ToString() + "/";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT NVL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT ISNULL(MAX(attachmentserialno),0)+ 1 FROM attachments";

                        lintAttachmentSerialNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                        DirectoryInfo difo = new DirectoryInfo(lstrAttachmentDirectory);
                        DirectoryInfo dis;
                        if (difo.Exists == true)
                        {
                            dis = difo.CreateSubdirectory(lintAttachmentSerialNo.ToString());
                        }

                        lstrAttachmentNewDirectory = lstrAttachmentDirectory + lintAttachmentSerialNo.ToString() + "/";
                        if (lblAttach1.Text.Trim() != "")
                        {
                            lstrFilePath1 = lstrAttachmentSubDirectory + lblAttach1.Text;
                            lstrSourceFile = lstrAttachmentSubDirectory + lblAttach1.Text.Trim();
                            lstrDestinationFile = lstrAttachmentNewDirectory + lblAttach1.Text.Trim();
                            File.Copy(lstrSourceFile, lstrDestinationFile);
                            lstrFileName1 = lblAttach1.Text.Trim();
                            lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + lstrFileName1 + "','" + lintAttachmentid1.ToString() + "','0')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        else
                        {
                            lintAttachmentid1 = 0;
                            lstrFileName1 = "null";
                        }

                        if (lblAttach2.Text.Trim() != "")
                        {
                            lstrSourceFile = lstrAttachmentSubDirectory + lblAttach2.Text.Trim();
                            lstrDestinationFile = lstrAttachmentNewDirectory + lblAttach2.Text.Trim();
                            File.Copy(lstrSourceFile, lstrDestinationFile);
                            lstrFileName2 = lblAttach2.Text.Trim();
                            lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + lstrFileName2 + "','" + lintAttachmentid2.ToString() + "','0')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        else
                        {
                            lintAttachmentid2 = 0;
                            lstrFileName2 = "null";
                        }
                    }
                }
                else
                {
                    if (lblAttach1.Text.Trim() == "" || lblAttach2.Text.Trim() == "")
                    {
                        lintAttachmentSerialNo = 0;
                        lintAttachmentid1 = 0;
                        lintAttachmentid2 = 0;
                        lstrFileName1 = "null";
                        lstrFileName2 = "null";
                    }

                    if (fuAttach1.PostedFile.ContentLength > 0 || fuAttach2.PostedFile.ContentLength > 0)
                    {
                        lstrBaseFilePath = objCTAdmin.GetAttribDetails(strTrialName, "CTDOCMGMTSYSTEM", "DataFilesBaseDir");
                        lstrAttachmentDirectory = lstrBaseFilePath + strTrialName + "/" + "Mail/";
                        DirectoryInfo difoMain = new DirectoryInfo(lstrBaseFilePath + strTrialName + "/");
                        DirectoryInfo disMail;
                        if (difoMain.Exists == true)
                        {
                            DirectoryInfo difoMail = new DirectoryInfo(lstrAttachmentDirectory);
                            if (difoMail.Exists == false)
                                disMail = difoMain.CreateSubdirectory("Mail");
                        }

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT NVL(MAX(attachmentid1),0)+1,NVL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT ISNULL(MAX(attachmentid1),0)+1,ISNULL(MAX(attachmentid2),0)+ 1 FROM MESSAGES";
                        dtblAttachSerial = objDBHelper.FillDataTable(lstrQuery);
                        if (dtblAttachSerial.Rows.Count > 0)
                        {
                            lintAttachmentid1 = Convert.ToInt32(dtblAttachSerial.Rows[0][0]);
                            lintAttachmentid2 = Convert.ToInt32(dtblAttachSerial.Rows[0][1]);
                        }
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrQuery = "SELECT NVL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrQuery = "SELECT ISNULL(MAX(attachmentserialno),0)+ 1 FROM attachments";
                        lintAttachmentSerialNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));

                        DirectoryInfo difo = new DirectoryInfo(lstrAttachmentDirectory);
                        DirectoryInfo dis;
                        if (difo.Exists == true)
                        {
                            dis = difo.CreateSubdirectory(lintAttachmentSerialNo.ToString());
                        }
                        lstrAttachmentDirectory = lstrAttachmentDirectory + lintAttachmentSerialNo.ToString() + "/";
                        if (fuAttach1.PostedFile.ContentLength > 0)
                        {
                            fuAttach1.SaveAs(lstrAttachmentDirectory + fuAttach1.FileName);
                            lstrFileName1 = fuAttach1.FileName;
                            lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + fuAttach1.FileName + "','" + lintAttachmentid1.ToString() + "','0')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        if (fuAttach2.PostedFile.ContentLength > 0)
                        {
                            fuAttach2.SaveAs(lstrAttachmentDirectory + fuAttach2.FileName);
                            lstrFileName2 = fuAttach2.FileName;
                            lstrQuery = "INSERT INTO ATTACHMENTS  (Attachmentserialno,ATTACHMENTNAME,ATTACHMENTID,ISDELETED) VALUES('" + lintAttachmentSerialNo.ToString() + "','" + fuAttach2.FileName + "','" + lintAttachmentid2.ToString() + "','0')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                    }
                }
                //to add message to messages
                if (txtMailMessage.Text != "")
                {
                    txtMailMessage.Text = txtMailMessage.Text.Replace("\n", "**");
                }
                if ((txtSubject.Text == "") || (txtSubject.Text == null))
                {
                    txtSubject.Text = ViewState["NoSubject"].ToString();//"no subject";
                }
                lstrMsgSubject = txtSubject.Text.Trim().Replace("'", "''");
                lstrMsgBody = txtMailMessage.Text.Trim().Replace("'", "''");
                lstrQuery = "INSERT INTO MESSAGES(MESSAGEID,DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,ISSMTPMESSAGE,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO) ";
                lstrQuery = lstrQuery + "VALUES(" + lintNewMessageId.ToString() + ", ";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110) ";
                lstrQuery = lstrQuery + ", '" + lstrMsgSubject + "', '" + HttpUtility.UrlDecode (lstrMsgBody).Replace("'","''") + "', '" + lstrReadReceitRequired + "', 'n', '" + strLoginID + "',  '" + lstrFileName1 + "', '" + lintAttachmentid1.ToString() + "', '" + lstrFileName2 + "', '" + lintAttachmentid2.ToString() + "', '" + lintAttachmentSerialNo.ToString() + "')";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);

                lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + strLoginID + "','2','2','" + lintNewMessageId.ToString() + "','" + lstrarrSendTo[0].ToString() + "','" + strLoginID + "','" + lstrMsgSubject + "',";
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                lstrQuery = lstrQuery + ",'N','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail); 

                //to send message to toids
                for (lintLoop = 0; lintLoop < lstrarrSendTo.Length; lintLoop++)
                {
                    lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrarrSendTo[lintLoop].ToString() + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrarrSendTo[lintLoop].ToString() + "','" + strLoginID + "','" + lstrMsgSubject + "',";
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                    lstrQuery = lstrQuery + ",'n','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        lstrQuery = "SELECT NVL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        lstrQuery = "SELECT ISNULL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                    lintSerialNo = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                    lstrQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMessageId.ToString() + "','" + lintSerialNo + "','" + lstrarrSendTo[lintLoop].ToString() + "','nil','t')";
                    intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                }

                //to send message to cc ids
                if (txtSendCC.Text.Trim() != "")
                {
                    for (lintLoop = 0; lintLoop < lstrarrSendCc.Length; lintLoop++)
                    {
                        lstrQuery = "SELECT COUNT(*) FROM FOLDERDETAILS WHERE FOLDERID='1' AND MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                        lIntCountFolder = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));

                        if (lIntCountFolder == 0)
                        {
                            lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrarrSendCc[lintLoop].ToString() + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrarrSendCc[lintLoop].ToString() + "','" + strLoginID + "','" + lstrMsgSubject + "',";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                            lstrQuery = lstrQuery + ",'n','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        lstrQuery = "SELECT COUNT(*) FROM MESSAGERECIPIENTS WHERE  MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                        lintCountMsgRec = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                        if (lintCountMsgRec == 0)
                        {
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = "SELECT NVL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = "SELECT ISNULL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                            lintSerialNo1 = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                            lstrQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMessageId.ToString() + "','" + lintSerialNo1 + "','" + lstrarrSendCc[lintLoop].ToString() + "','nil','c')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                    }
                }
                //to send message to bcc ids
                if (txtSendBcc.Text.Trim() != "")
                {
                    for (lintLoop = 0; lintLoop < lstrarrSendBcc.Length; lintLoop++)
                    {
                        lstrQuery = "SELECT COUNT(*) FROM FOLDERDETAILS WHERE FOLDERID='1' AND MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendBcc[lintLoop].ToString() + "'";
                        lIntCountFolder = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));

                        if (lIntCountFolder == 0)
                        {
                            lstrQuery = "INSERT  INTO FOLDERDETAILS (LOGINID,FOLDERID,FROMFOLDERID,MESSAGEID,TOLOGINID,FROMLOGINID,MESSAGESUBJECT,DATERECEIVED,DATESENT,ISREAD,READRECEIPTREQUIRED,ISNEWMESSAGE,ISDELETED,MESSAGEFLAG) VALUES('" + lstrarrSendCc[lintLoop].ToString() + "','1','1','" + lintNewMessageId.ToString() + "','" + lstrarrSendCc[lintLoop].ToString() + "','" + strLoginID + "','" + lstrMsgSubject + "',";
                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                lstrQuery = lstrQuery + "TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS'),TO_DATE('" + lstrUTCDateTime + "','MM-DD-YYYY HH24:MI:SS')";
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                lstrQuery = lstrQuery + "CONVERT(DATETIME,'" + lstrUTCDateTime + "',110),CONVERT(DATETIME,'" + lstrUTCDateTime + "',110)";
                            lstrQuery = lstrQuery + ",'n','" + lstrReadReceitRequired + "','n','0','" + lstrMessageFlag + "')";
                            intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                        }
                        lstrQuery = "SELECT COUNT(*) FROM MESSAGERECIPIENTS WHERE  MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                        lintCountMsgRec = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                        if (lintCountMsgRec == 0)
                        {
                            lstrQuery = "SELECT COUNT(*) FROM MESSAGERECIPIENTS WHERE  MESSAGEID = '" + lintNewMessageId.ToString() + "' AND TOLOGINID = '" + lstrarrSendCc[lintLoop].ToString() + "'";
                            lintCountMsgRec = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                            if (lintCountMsgRec == 0)
                            {
                                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                    lstrQuery = "SELECT NVL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                    lstrQuery = "SELECT ISNULL(MAX(SERIALNO),0)+1 FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + lintNewMessageId.ToString() + "'";
                                lintSerialNo1 = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery, dtrMail));
                                lstrQuery = "INSERT INTO MESSAGERECIPIENTS (MESSAGEID,SERIALNO,TOLOGINID,SMTPADDRESS,TYPE) VALUES('" + lintNewMessageId.ToString() + "','" + lintSerialNo1 + "','" + lstrarrSendCc[lintLoop].ToString() + "','nil','c')";
                                intExeucteResult = objDBHelper.ExecuteNonQuery(lstrQuery.ToString(), dtrMail);
                            }
                        }
                    }
                }
                dtrMail.Commit();
                dconMail.Dispose();
                objDBHelper.GetConnObject().Close();
            }
            catch (Exception exSendMessage)
            {
                if (dtrMail != null)
                {
                    dtrMail.Rollback();
                    dconMail.Dispose();
                }
                AccLogHandler.LogException(strTrialName, exSendMessage);
            }
            finally
            {
            }
        }
        #endregion "User Defined Functions"

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            Common objCommon = null;
            XmlDocument xmlConfigFile = null;
            double lngMaxFileBytes = 3145728;
            bool blnAttachValidation = true;
            try
            {
                xmlConfigFile = new XmlDocument();
                objCommon = new Common();
                objCommon.GetDataFromConfig(strTrialName, ref xmlConfigFile);
                if (xmlConfigFile.SelectSingleNode("configuration/Attachment/MaxFileBytes") != null)
                {
                    lngMaxFileBytes = Convert.ToDouble(xmlConfigFile.SelectSingleNode("configuration/Attachment/MaxFileBytes").InnerText);
                }
            if (fuAttach1.Visible == true && fuAttach2.Visible == true)
            {
                if (fuAttach1.PostedFile.ContentLength > 0 || fuAttach2.PostedFile.ContentLength > 0)
                {
                    if ((fuAttach1.PostedFile.ContentLength + fuAttach2.PostedFile.ContentLength) > lngMaxFileBytes)
                    {
                        blnAttachValidation = false;
                        lblMessage.Visible = true;
                        txtMailMessage.Text = HttpUtility.UrlDecode(txtMailMessage.Text);
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_UPLOADATTACHMENTSIZEEXCEEDS"]);
                    }
                    if (fuAttach1.PostedFile.FileName == fuAttach2.PostedFile.FileName)
                    {
                        blnAttachValidation = false;
                        lblMessage.Visible = true;
                        txtMailMessage.Text = HttpUtility.UrlDecode(txtMailMessage.Text);
                        lblMessage.Text = Convert.ToString(ViewState["RES_LBL_SAMEFILEATTACHED"]);
                    }
                    if (fuAttach1.FileName.Length > 30 || fuAttach2.FileName.Length > 30)
                    {
                        blnAttachValidation = false;
                        lblMessage.Visible = true;
                        txtMailMessage.Text = HttpUtility.UrlDecode(txtMailMessage.Text);
                        lblMessage.Text = Convert.ToString(ViewState["RES_MSG_FILENAMELENGTHVALIDATION"]);
                    }
                }
                if ((fuAttach1.FileName.Length > 0 && fuAttach1.PostedFile.ContentLength == 0) || (fuAttach2.FileName.Length > 0 && fuAttach2.PostedFile.ContentLength == 0))
                {
                    blnAttachValidation = false;
                    lblMessage.Visible = true;
                    txtMailMessage.Text = HttpUtility.UrlDecode(txtMailMessage.Text);
                    lblMessage.Text = Convert.ToString(ViewState["RES_MSG_UPLOADFILEDOESNOTEXIST"]);
                }
            }
            }
            catch(Exception ExSave)
            {
                AccLogHandler.LogException(strTrialName, ExSave);
            }
            finally
            {
                if(objCommon!=null)
                    objCommon = null;
                if (xmlConfigFile != null)
                {
                    xmlConfigFile = null;
                }
            }
            if (blnAttachValidation)
            {
                ViewState["MessageSend"] = "Y";
                SendMessage();
                if (Convert.ToString(ViewState["MessageSend"]) == "Y")
                    NavigateToList();
            }
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
    }
}
