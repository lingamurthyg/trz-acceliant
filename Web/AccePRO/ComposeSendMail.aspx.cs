/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Users
File Name : ComposeSendMail.aspx.cs
Type : User Interface 
Description : This class is used to Compose and Send mail for epro users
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
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.IO;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.AccePRO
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
        int intOldAttchmentSerialNo = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);
                dblTimeDiff = Convert.ToDouble(Session["TimeDiffGMT "]);
                Initialize();
                if (!IsPostBack)
                {
                    Localization();
                    if ((ViewState["MsgId"] != null) && (Convert.ToString(ViewState["Send"]) == "Reply"))
                    {
                        ViewState["FwdFlag"] = "false";
                        Replymsg();
                        txtSendCC.Text = "";
                    }
                    else if ((ViewState["MsgId"] != null) && (Convert.ToString(ViewState["Send"]) == "Replyall"))
                    {
                        ViewState["FwdFlag"] = "false";
                        Replyallmsg();
                    }
                    else if ((ViewState["MsgId"] != null) && (Convert.ToString(ViewState["Send"]) == "Fwd"))
                    {
                        Fwdmsg();
                        txtSendCC.Text = "";
                        txtSendBcc.Text = "";
                    }
                }
                cmdSelectSendTo.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtSendTo.ClientID + "','" + hinhSendToID.ClientID + "');");
                cmdSelectSendCC.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtSendCC.ClientID + "','" + hinhSendCCID.ClientID + "');");
                cmdSelectSendBcc.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtSendBcc.ClientID + "','" + hinhSendBccID.ClientID + "');");
            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogException(strTrialName, ExPageLoad);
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
                if (Request.QueryString["Send"] != null)
                    ViewState["Send"] = Request.QueryString["Send"].ToString();
            }
            catch (Exception ExInitialize)
            {
                AccLogHandler.LogException(strTrialName, ExInitialize);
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
                string[] strarrResourceId = new string[35];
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
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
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
            Server.Transfer("FolderDetails.aspx?PageSelected=Messages&FROMPAGE=EPRO&fromFolderID=2");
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
            string lstrSelectQuery = string.Empty;
            string lstrFrom = string.Empty;
            string lstrDateSent = string.Empty;
            string lstrMsgBody = string.Empty;
            intMsgId = Convert.ToInt32(ViewState["MsgId"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconGroup = objDBHelper.GetConnObject();
                IDataReader drdrGroup = null;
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
                        lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS nvarchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + intMsgId + "'AND TYPE='t' FOR XML PATH('')),2,200000) AS SingleCol";
                    lstrToIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                    lstrToIds = lstrToIds.Trim().TrimEnd(',');
                    if (lstrToIds.Length > 0)
                    {
                        txtSendTo.Text = txtSendTo.Text + "," + lstrToIds;
                    }
                }
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT XMLAGG(XMLELEMENT(e,TOLOGINID || ',')).EXTRACT('//text()').GetClobVal() TOLOGINID FROM MESSAGERECIPIENTS WHERE MESSAGEID = '" + intMsgId + "'AND TYPE='c'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT SUBSTRING((SELECT ',' + CAST(T.[TOLOGINID] AS nvarchar)  FROM MESSAGERECIPIENTS T WHERE MESSAGEID = '" + intMsgId + "'AND TYPE='c' FOR XML PATH('')),2,200000) AS SingleCol";
                lstrCCIds = Convert.ToString(objDBHelper.ExecuteScalar(lstrSelectQuery));
                lstrCCIds = lstrCCIds.Trim().TrimEnd(',');
                if (lstrCCIds.Length > 0)
                {
                    txtSendCC.Text = txtSendCC.Text + "," + lstrCCIds;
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
            string lstrSelectQuery = string.Empty;
            string lstrFrom = string.Empty;
            string lstrDateSent = string.Empty;
            string lstrMsgBody = string.Empty;
            intMsgId = Convert.ToInt32(ViewState["MsgId"]);
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                IDbConnection dconMail = objDBHelper.GetConnObject();
                IDataReader drdrMail = null;
                if (Configuration.DefaultConnection.ToUpper() == strOracle)
                    lstrSelectQuery = "SELECT TO_CHAR(DATESENT+(" + dblTimeDiff.ToString() + "/24),'dd-Mon-yyyy hh24:mi:ss')DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                    lstrSelectQuery = "SELECT Replace(CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),106),' ','-') + ' ' + CONVERT(varchar, DATEADD(mi,(" + dblTimeDiff.ToString() + "*60),DATESENT),108) as DATESENT,MESSAGESUBJECT,MESSAGEBODY,READRECEIPTREQUIRED,FROMLOGINID,ATTACHMENTNAME1,ATTACHMENTID1,ATTACHMENTNAME2,ATTACHMENTID2,ATTACHMENTSERIALNO FROM MESSAGES WHERE MESSAGEID = '" + intMsgId.ToString() + "'";
                drdrMail = objDBHelper.ExecuteDataReader(lstrSelectQuery, dconMail);
                while (drdrMail.Read())
                {
                    intOldAttchmentSerialNo = Convert.ToInt32(drdrMail["ATTACHMENTSERIALNO"]);
                    ViewState["intOldAttchmentSerialNo"] = intOldAttchmentSerialNo.ToString();
                    lstrDateSent = Convert.ToString(drdrMail["DATESENT"]);
                    lstrMsgBody = Convert.ToString(drdrMail["MESSAGEBODY"]);
                    lstrFrom = Convert.ToString(drdrMail["FROMLOGINID"]);
                    txtSendTo.Text = Convert.ToString(drdrMail["FROMLOGINID"]);
                    txtSubject.Text = Convert.ToString(drdrMail["MESSAGESUBJECT"]);
                    if (txtSubject.Text.IndexOf("Fwd:") != 0)
                        txtSubject.Text = "Fwd: " + txtSubject.Text;
                }
                drdrMail.Dispose();
                drdrMail = null;
                dconMail.Close();
                objDBHelper = null;
                Displaymsgtext(lstrFrom, lstrDateSent, lstrMsgBody);
                ViewState["FwdFlag"] = "true";
            }
            catch (Exception exReplymsg)
            {
                AccLogHandler.LogException(strTrialName, exReplymsg);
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
        private bool SendMessage()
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
            string lstrUnitedUsers = string.Empty;
            string[] lstrarrValidUsers = null;
            string lstrBaseFilePath = string.Empty;
            string lstrQuery = string.Empty;
            string lstrUTCDateTime = null;
            int lintLoop = 0;
            int lintNewMessageId = 0;
            string lstrMessageFlag = "1";  // EPRO MESSAGES
            int intExeucteResult = 0;
            string lstrMsgSubject = string.Empty;
            string lstrMsgBody = string.Empty;
            string lstrReadReceitRequired = string.Empty;
            int lIntCountFolder = 0;
            int lintCountMsgRec = 0;
            int lintSerialNo1 = 0;
            IDbTransaction dtrMail = null;
            try
            {
                DBHelper objDBHelper = new DBHelper(strTrialName);
                DataTable dtblAttachSerial = new DataTable();
                IDbConnection dconMail = objDBHelper.GetConnObject();
                dtrMail = dconMail.BeginTransaction();
                CTAdmin objCTAdmin = new CTAdmin();
                lstrUTCDateTime = TimeZoneUtility.GetUTC();
                lstrUnitedUsers = txtSendTo.Text;
                if (txtSendCC.Text != "")
                    lstrUnitedUsers += "," + txtSendCC.Text;
                if (txtSendBcc.Text != "")
                    lstrUnitedUsers += "," + txtSendBcc.Text;
                lstrarrValidUsers = lstrUnitedUsers.Split(',');
                for (lintLoop = 0; lintLoop < lstrarrValidUsers.Length; lintLoop++)
                {
                    lstrQuery = "SELECT COUNT(*) FROM EPRO_CTUSER WHERE LOGINID = '" + lstrarrValidUsers[lintLoop] + "'";
                    if (Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery)) == 0)
                    {
                        lblMessage.Text = ViewState["InvalidUsers"].ToString();
                        lblMessage.Visible = true;
                        return false;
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
                lstrQuery = lstrQuery + ", '" + lstrMsgSubject + "', '" + lstrMsgBody + "', '" + lstrReadReceitRequired + "', 'n', '" + strLoginID + "',  '" + lstrFileName1 + "', '" + lintAttachmentid1.ToString() + "', '" + lstrFileName2 + "', '" + lintAttachmentid2.ToString() + "', '" + lintAttachmentSerialNo.ToString() + "')";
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
                //if((strcc.Length > 0) && (strcc != null))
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
                //if((strbcc.Length > 0) && (strbcc != null))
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
                return true;
            }
            catch (Exception exSendMessage)
            {
                if (dtrMail != null)
                    dtrMail.Rollback();                
                AccLogHandler.LogException(strTrialName, exSendMessage);
                return false;
            }
            finally
            {
            }
        }
        #endregion "User Defined Functions"

        protected void cmdSave_Click(object sender, EventArgs e)
        {
            bool blnStatus = SendMessage();
            if (blnStatus)
                NavigateToList();
        }

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToList();
        }
    }
}
