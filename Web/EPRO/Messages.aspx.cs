//////////////////////////////////////////////////////////////////////////////////
//                     COPYRIGHT 2010 TRIANZ HOLDINGS PVT LTD
//	   	    	             ALL RIGHTS RESERVED.                       
//
//////////////////////////////////////////////////////////////////////////////////
//   FILE NAME		    : Messages.aspx.cs
//   CLASS NAME(S)	    : Messages
//   ORIGINATOR		    : Hari Kishan Yedulla
//   DATE OF ORIGIN	    : 18-Oct-2010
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
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using EProCommonLib;
using System.Data;
using System.Globalization;
using Acceliant.LogHandler;
using Acceliant.GlobalizationHandler;
namespace Acceliant.EPRO
{
    /// <summary>
    /// this class is used to display the patient messages
    /// </summary>
    /// 
    public partial class Messages : EPROBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                bool res;
                string trialName = string.Empty;
                string errorMsg = string.Empty;
                string loginID = string.Empty;
                string FolderId = "1";
                Session["pageInfo"] = "pnlMessages";
                DataTable dtMessages = new DataTable();
                DataTable dtAllMessages = new DataTable();
                String unreadUrl = "Images/unread.gif";
                String readUrl = "Images/read.gif";
                string errMsg = string.Empty;
                EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                lblInbox.Text = resources["RES_LBL_INBOX"];
                lblFrom1.Text = resources["RES_LBL_FROM"];
                lblDate1.Text = resources["RES_LBL_RECEIVEDON"];
                lblTo1.Text = resources["RES_LBL_TO"];
                lableCC.Text = resources["RES_LBL_CC"];
                lblSubject1.Text = resources["RES_LBL_SUBJECT"];
                GlobalizationManager objGlobalization = new GlobalizationManager();
                string strResourceValue = string.Empty;
                string strResourceDesc = string.Empty;
                strResourceValue = objGlobalization.GetResourceLabel(Convert.ToString(Session["Language"]), "RES_LNK_COMPOSE", ref strResourceDesc);
                lbtnCompose.Text = strResourceValue;
                if (Convert.ToString(Session["UserName"]) == "EproAdmin")
                    lbtnCompose.Visible = true;
                else
                    lbtnCompose.Visible = false;
                EProCommon objCommon = new EProCommon(); //EProCommonLib dll

                if (Session["UserName"] != null)
                {
                    loginID = Session["UserName"].ToString();
                }
                if (Session["TrialName"] != null)
                {
                    trialName = Session["TrialName"].ToString();
                }
                res = objCommon.GetEproUserMessages(trialName, loginID, FolderId, ref errorMsg, out dtAllMessages); // Get User Messages

                if (res)
                {
                    dtMessages = GetMessages(dtAllMessages);

                    //Checking wether the user messages are avilable (or) not
                    if (dtMessages.Rows.Count > 0)
                    {
                        pnlMessages.Visible = true;
                        lblSub.Text = Convert.ToString(dtMessages.Rows[0]["MESSAGESUBJECT"]);
                        lblFrom.Text = Convert.ToString(dtMessages.Rows[0]["FROMLOGINID"]);
                        lblDate.Text = (Convert.ToDateTime(dtMessages.Rows[0]["DATERECEIVED"]).ToString("dd-MMM-yyyy hh:mm:ss tt"));
                        lblTo.Text = Convert.ToString(dtMessages.Rows[0]["TOLOGINID"]);
                        lblSubject.Text = Convert.ToString(dtMessages.Rows[0]["MESSAGESUBJECT"]);
                        lblBody.Text = Convert.ToString(dtMessages.Rows[0]["MESSAGEBODY"]);
                        lblCC.Text = Convert.ToString(dtMessages.Rows[0]["CCLOGINID"]);
                        for (int i = 0; i < dtMessages.Rows.Count; i++)
                        {
                            String newMsg = Convert.ToString(dtMessages.Rows[i]["ISNEWMESSAGE"]); //Getting the status of the message.

                            //Checking wether the message is read message (or) unread message.
                            if (newMsg == "n")
                            {
                                dtMessages.Rows[i]["IMAGE"] = unreadUrl;

                            }
                            else
                            {
                                dtMessages.Rows[i]["IMAGE"] = readUrl;
                            }

                        }


                        GridView1.DataSource = dtMessages;
                        GridView1.DataBind(); //Binding message table to Data grid.

                    }
                    else
                    {
                        lblMessage.Visible = true;
                        lblMessage.Text = resources["RES_ERRMSG_MESSAGE"];
                        return;
                    }
                }
                else
                {
                    lblMessage.ForeColor = System.Drawing.Color.Red;
                    lblMessage.Visible = true;
                    lblMessage.Text = errorMsg;
                }

            }
            catch (Exception ExPageLoad)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExPageLoad);
            }
        }

        /// <summary>
        /// this method is used to change the status of read messages
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                bool res;
                string errorMsg = string.Empty;
                EProCommon objCommon = new EProCommon();
                int currentRowIndex = Convert.ToInt32(e.CommandArgument); // Getting current selected row index.

                DataKey dataKey = GridView1.DataKeys[currentRowIndex];
                String fromID = Convert.ToString(dataKey["FROMLOGINID"]);
                String toID = Convert.ToString(dataKey["TOLOGINID"]);
                String ccID = Convert.ToString(dataKey["CCLOGINID"]);
                String Sub = Convert.ToString(dataKey["MESSAGESUBJECT"]);
                String msgBody = Convert.ToString(dataKey["MESSAGEBODY"]);
                String msgDate = Convert.ToDateTime(dataKey["DATERECEIVED"].ToString()).ToString("dd-MMM-yyyy hh:mm:ss tt");
                String msgId = Convert.ToString(dataKey["MESSAGEID"]);
                String msgStatus = Convert.ToString(dataKey["ISNEWMESSAGE"]);

                res = objCommon.UpdateMsgStatus(Session["TrialName"].ToString(), Session["UserName"].ToString(), msgId, ref errorMsg); // Updating current index message.

                lblSub.Text = Sub;
                lblFrom.Text = fromID;
                lblDate.Text = msgDate;
                lblTo.Text = toID;
                lblSubject.Text = Sub;
                lblBody.Text = msgBody;
                lblCC.Text = ccID;
            }
            catch (Exception ExGridView)
            {
                AccLogHandler.LogEproException(Convert.ToString(Session["TrialName"]), ExGridView);
            }
        }

        /// <summary>
        /// this method is used to get the patient messages
        /// </summary>
        /// <param name="UserMessages"></param>
        /// <returns></returns>
        private DataTable GetMessages(DataTable UserMessages)
        {
            DataTable dtMessages = new DataTable();
            try
            {
                dtMessages.Columns.Add("MESSAGEID");
                dtMessages.Columns.Add("MESSAGESUBJECT");
                dtMessages.Columns.Add("MESSAGEBODY");
                dtMessages.Columns.Add("FROMLOGINID");
                dtMessages.Columns.Add("TOLOGINID");
                dtMessages.Columns.Add("CCLOGINID");
                dtMessages.Columns.Add("DATERECEIVED");
                dtMessages.Columns.Add("ISNEWMESSAGE");
                dtMessages.Columns.Add("IMAGE");
                string messageId = string.Empty;
                DataRow dataRow = null;
                string ccLoginId = string.Empty;
                string toLoginId = string.Empty;
                foreach (DataRow row in UserMessages.Rows)
                {
                    if (row["MESSAGEID"].ToString() != messageId)
                    {
                        if (toLoginId != "")
                        {
                            dataRow["TOLOGINID"] = toLoginId;
                        }
                        if (ccLoginId != "")
                        {
                            dataRow["CCLOGINID"] = ccLoginId;
                        }
                        toLoginId = "";
                        ccLoginId = "";
                        if (dataRow != null)
                        {
                            dtMessages.Rows.Add(dataRow);
                        }
                        messageId = row["MESSAGEID"].ToString();
                        dataRow = dtMessages.NewRow();
                        dataRow["MESSAGEID"] = row["MESSAGEID"];
                        dataRow["MESSAGESUBJECT"] = row["MESSAGESUBJECT"];
                        dataRow["MESSAGEBODY"] = row["MESSAGEBODY"];
                        dataRow["FROMLOGINID"] = row["FROMLOGINID"];
                        dataRow["DATERECEIVED"] = row["DATERECEIVED"];
                        dataRow["ISNEWMESSAGE"] = row["ISNEWMESSAGE"];
                    }
                    if (string.Compare(row["TYPE"].ToString(), "t", true) == 0)
                    {
                        if (string.IsNullOrEmpty(toLoginId))
                        {
                            toLoginId = row["LOGINID"].ToString();
                        }
                        else
                        {
                            toLoginId = toLoginId + "," + row["LOGINID"].ToString();
                        }
                    }
                    else if (string.Compare(row["TYPE"].ToString(), "c", true) == 0)
                    {
                        if (string.IsNullOrEmpty(ccLoginId))
                        {
                            ccLoginId = row["LOGINID"].ToString();
                        }
                        else
                        {
                            ccLoginId = ccLoginId + "," + row["LOGINID"].ToString();
                        }
                    }
                }
                if (toLoginId != "")
                {
                    dataRow["TOLOGINID"] = toLoginId;
                }
                if (ccLoginId != "")
                {
                    dataRow["CCLOGINID"] = ccLoginId;
                }
                if (dataRow != null)
                {
                    dtMessages.Rows.Add(dataRow);
                }
                return dtMessages;
            }
            catch
            {
                throw;
            }
        }

        protected void lbtnCompose_Click(object sender, EventArgs e)
        {
            Response.Redirect("ComposeMessage.aspx");
        }


    }
}