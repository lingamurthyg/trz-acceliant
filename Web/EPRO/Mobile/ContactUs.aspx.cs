using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.Epro.Presenters;
using EProCommonLib;
using Acceliant.Domain.Epro.Entities;
using Acceliant.Infrastructure.CrossCutting.Core;
using System.Globalization;
using System.Configuration;
using System.Data;
using Acceliant.LogHandler;

namespace Acceliant.EPRO.Mobile
{
    public partial class ContactUs : EPROBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Session["mobilePage"] = "pnlContactUs";
            lblErrorMessage.Visible = false;
            string errMsg = string.Empty;
            EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
            Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
            string languageCode = CultureInfo.CurrentUICulture.Name;
            h5Header.InnerText = resources["RES_LBL_HELPDESK"];
            lblContactEmail.Text = resources["RES_LBL_EMIALADD"];
            lblContactName.Text = resources["RES_LBL_ENTRNAME"];
            lblMessage.Text = resources["RES_LBL_ENTRMSG"];
            lblSubject.Text = resources["RES_LBL_MSGSUBJ"];
            chkEmailCopy.Text = " " + resources["RES_CHK_COPYMAIL"];
            btnSubmit.Text = resources["RES_BTN_SEND"];

            if (Session["UserName"] != null)
            {
                Patient patient = null;
                PatientPreseter patientPreseter = new PatientPreseter();
                patient = patientPreseter.RetrieveProfile(Session["TrialName"].ToString(), Session["PatientID"].ToString());
                tbxContactName.Text = patient.FirstName + " " + patient.LastName;
                tbxContactEmail.Text = patient.MailID;
                chkEmailCopy.Visible = false;
            }
            else
            {
                chkEmailCopy.Visible = true;
            }

            NameReq = resources["RES_VALMSG_NAMEREQ"];
            NameInAlphabets = resources["RES_VALMSG_CONTACTNAMEINALPHABETS"];
            MailReq = resources["RES_VALMSG_REQ_MAIL"];
            ValidMail = resources["RES_VALMSG_MAIL"];
            SubjectReq = resources["RES_VALMSG_SUBJECTREQ"];
            MessageBody = resources["RES_VALMSG_MESSAGEREQ"];
        }

        #region Properties
        public string NameReq
        {
            get;
            set;
        }
        public string NameInAlphabets
        {
            get;
            set;
        }
        public string MailReq
        {
            get;
            set;
        }
        public string ValidMail
        {
            get;
            set;
        }
        public string SubjectReq
        {
            get;
            set;
        }
        public string MessageBody
        {
            get;
            set;
        }
        #endregion

        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            try
            {
                string strValMessges = hdnValMessage.Value;
                if (strValMessges == "")
                {
                    bool result;
                    string errorMsg = string.Empty;
                    string userName = tbxContactName.Text;

                    string userMailID = tbxContactEmail.Text;
                    string messageBody = txtMessage.Value;
                    string subject = txtSubject.Text;
                    EProCommon eproCommon = new EProCommon();
                    string errMsg = string.Empty;
                    EproResourceManager resourceManager = new EproResourceManager(Session["TrialName"].ToString());
                    Dictionary<string, string> resources = resourceManager.LoadEproResources(Session["Language"].ToString(), ref errMsg);
                    if (Session["UserName"] == null)
                    {
                        EproConfigItems eproConfigItems = EproConfigItems.GetEproConfigItemsObject(Session["TrialName"].ToString());
                        string helpDeskMailID = eproConfigItems.HelpDeskMailID;
                        string messageBodyPrefix = "Message from " + userName + " [" + userMailID + "]:<br>";
                        if (chkEmailCopy.Checked)
                        {
                            result = eproCommon.SendMailMessage(helpDeskMailID + "," + userMailID, subject, messageBodyPrefix + messageBody, ref errorMsg);
                        }
                        else
                        {
                            result = eproCommon.SendMailMessage(helpDeskMailID, subject, messageBodyPrefix + messageBody, ref errorMsg);
                        }
                    }
                    else
                    {
                        DataTable dtAcceliantUsers = new DataTable();
                        result = eproCommon.GetAcceliantUsers(Session["TrialName"].ToString(), "9", ref errorMsg, ref dtAcceliantUsers);
                        if (dtAcceliantUsers.Rows.Count > 0)
                        {
                            string adminUsers = string.Empty;
                            for (int i = 0; i < dtAcceliantUsers.Rows.Count; i++)
                            {
                                adminUsers = adminUsers + "," + dtAcceliantUsers.Rows[i]["LOGINID"].ToString();
                            }
                            if (result)
                            {
                                result = eproCommon.SendMsg(Session["TrialName"].ToString(), Session["UserName"].ToString(), adminUsers, subject, messageBody, ref errorMsg);
                            }
                        }
                        else
                        {
                            lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                            lblErrorMessage.Visible = true;
                            lblErrorMessage.Text = resources["RES_MSG_ADMINNOTFOUND"];
                            return;
                        }
                    }

                    if (result)
                    {
                        lblErrorMessage.Visible = true;
                        lblErrorMessage.ForeColor = System.Drawing.Color.Green;
                        string message = string.Empty;
                        if (Session["UserName"] == null)
                        {
                            message = resources["RES_MSG_MSGSENTTOHELPDESK"];
                        }
                        else
                        {
                            message = resources["RES_MSG_MSGSENTTOADMINUSER"];
                        }
                        lblErrorMessage.Text = message;
                        ClearFields();
                    }
                    else
                    {
                        lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                        lblErrorMessage.Visible = true;
                        if (errorMsg != "")
                        {
                            lblErrorMessage.Text = errorMsg;
                        }
                        else
                        {
                            lblErrorMessage.Text = resources["RES_ERRMSG_MSGSENTFAILED"];
                        }

                    }
                }
                else
                {
                    lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                    lblErrorMessage.Visible = true;
                    lblErrorMessage.Text = strValMessges.Replace("#", "<br>");
                }
            }
            catch (Exception ExbtnSubmit)
            {
                AccLogHandler.LogMessage(Convert.ToString(Session["TrialName"]), ExbtnSubmit.Message);
                lblErrorMessage.ForeColor = System.Drawing.Color.Red;
                lblErrorMessage.Visible = true;
                lblErrorMessage.Text = ExbtnSubmit.Message;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            tbxContactName.Text = "";
            tbxContactEmail.Text = "";
            txtSubject.Text = "";
            txtMessage.Value = "";
            chkEmailCopy.Checked = false;
        }
    }
}