using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.IO;
using System.Xml;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using EProCommonLib;
namespace Acceliant.EPRO
{
    public partial class ComposeMessage : EPROBasePage
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        double dblTimeDiff = 0;
        string strRoleID = string.Empty;
        string strLanguage = string.Empty;
        public string strColor = string.Empty;
        protected void Page_PreInit(object sender, EventArgs e)
        {
            Page.Theme = "Default";
            Session["Theme"] = "Default";
            strColor = "Blue";
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                radAll.Checked = true;
                radSelectUser.Checked = false;
            }
            Initialize(); 
            Localization();
            cmdSelectSendTo.Attributes.Add("onclick", "javascript:return AssignUsers('" + txtSendTo.ClientID + "','" + hinhSendToID.ClientID + "');");
        }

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
                strLoginID = Session["UserName"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();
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
                string[] strarrResourceId = new string[49];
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
                strarrResourceId[42] = "RES_LBL_REQUIRED";
                strarrResourceId[43] = "RES_LBL_SUBJECT";
                strarrResourceId[44] = "RES_LBL_MESSAGE";
                strarrResourceId[45] = "RES_LBL_ALL";
                strarrResourceId[46] = "RES_LBL_RPTSELECTUSERS";
                strarrResourceId[47] = "RES_LBL_MAIL";
                strarrResourceId[48] = "RES_NOTIMAIL_MSG_TYPE_SENT";

                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                ViewState["RES_MSG_REPLYMESSAGE"] = dtblResources.Rows[40]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_FORWARDMESSAGE"] = dtblResources.Rows[41]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_UPLOADATTACHMENTSIZEEXCEEDS"] = dtblResources.Rows[35]["RESOURCEVALUE"].ToString();
                ViewState["RES_LBL_SAMEFILEATTACHED"] = dtblResources.Rows[37]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_UPLOADFILEDOESNOTEXIST"] = dtblResources.Rows[38]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_FILENAMELENGTHVALIDATION"] = dtblResources.Rows[39]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_MAILSENT"] = Convert.ToString(dtblResources.Rows[47]["RESOURCEVALUE"]) + " " + Convert.ToString(dtblResources.Rows[48]["RESOURCEVALUE"]);
                vsumCompose.HeaderText = dtblResources.Rows[34]["RESOURCEVALUE"].ToString();
                lblComposeHeading.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblComposeMsg.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblMsgMandatory.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["NewMsg"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblSendTo.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdSelectSendTo.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdSelectSendTo.ToolTip = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lblSubject.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                lblMailMessage.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblAttachment.Text = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                cmdSend.Text = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                hinhSendToErrMsg.Value = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                hinhSubjectErrMsg.Value = dtblResources.Rows[43]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                hinhMessageErrMsg.Value = dtblResources.Rows[44]["RESOURCEVALUE"].ToString() + " " + dtblResources.Rows[42]["RESOURCEVALUE"].ToString();
                radAll.Text = dtblResources.Rows[45]["RESOURCEVALUE"].ToString();
                radSelectUser.Text = dtblResources.Rows[46]["RESOURCEVALUE"].ToString();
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

        protected void cmdSend_Click(object sender, EventArgs e)
        {
            SendMailMessage();
            txtSendTo.Text = string.Empty;
            hinhSendToID.Value = string.Empty;
            txtSubject.Text = string.Empty;
            txtMailMessage.Text = string.Empty;
            radAll.Checked = true;
            MessageBox.Show(Convert.ToString(ViewState["RES_MSG_MAILSENT"]));
        }

        private void SendMailMessage()
        {
            bool lblnStatus = false;
            string lstrFilter = string.Empty;
            string lstrLoginIDs = string.Empty;
            string[] lstrarrLoginID = null;
            string lstrErrMsg = string.Empty;
            DataTable ldtblUsers = new DataTable();
            int intLoginIDLoop = 0;
            EProCommon objEpro = new EProCommon(Convert.ToString(Session["Language"]));
            
            string lstrMailSubject = txtSubject.Text.Trim().Replace("'", "''");
            string lstrMailMessage = txtMailMessage.Text.Trim().Replace("'", "''");
            string lstrUplodaFilePath = string.Empty;
            try
            {
                if (radAll.Checked)
                {
                    lstrFilter = string.Empty;
                }
                else
                {
                    lstrarrLoginID = hinhSendToID.Value.Trim().TrimEnd(',').Split(',');
                    if (lstrarrLoginID.Length > 0)
                    {
                        for (intLoginIDLoop = 0; intLoginIDLoop < lstrarrLoginID.Length; intLoginIDLoop++)
                        {
                            lstrLoginIDs = lstrLoginIDs + "'" + Convert.ToString(lstrarrLoginID[intLoginIDLoop]) + "',";
                        }
                        lstrLoginIDs = lstrLoginIDs.TrimEnd(',');
                        lstrFilter = " LOGINID IN("+lstrLoginIDs+") ";
                    }
                }
                lblnStatus = objEpro.GetEproUserEmailList(Convert.ToString(Session["TrialName"]), Convert.ToString(Session["UserName"]), lstrFilter, ref ldtblUsers, ref lstrErrMsg);
                if (lblnStatus)
                {
                    if (fuAttach.PostedFile.ContentLength > 0)
                    {
                        EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(Session["TrialName"].ToString());
                        lstrUplodaFilePath = eproConfigItems.DataFilePath + "EPRO\\" + fuAttach.FileName;
                        fuAttach.SaveAs(lstrUplodaFilePath);
                    }
                    SMTPNotify objSMTPMail = new SMTPNotify(lstrUplodaFilePath);
                    for (intLoginIDLoop = 0; intLoginIDLoop < ldtblUsers.Rows.Count; intLoginIDLoop++)
                    {
                        string returnmsg = objSMTPMail.SendSMTPNotify(Convert.ToString(ldtblUsers.Rows[intLoginIDLoop]["EMAILID"]), lstrMailMessage, lstrMailSubject);
                    }
                    if (fuAttach.PostedFile.ContentLength > 0)
                        File.Delete(lstrUplodaFilePath);
                }
            }
            catch (Exception ExSendMailMessage)
            {
                AccLogHandler.LogException(strTrialName, ExSendMailMessage);
            }
        }
    }
}