using Acceliant.CoreLibrary;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : BulkMonitorUnMonitor.aspx.cs
Type : Subject Interface 
Description : This page is used to Monitor/UnMonitor the subjects or sites bulkly. 
Author : GIRIDHARAN SIVARAMAN
Copyright : Trianz
Current Version : 0.00
Created on : 28-Dec-2018
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription

--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Data;

namespace Acceliant.Subjects
{
    public partial class BulkMonitorUnMonitor : System.Web.UI.Page
    {

        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                txtSiteIDs.Attributes.Add("readonly", "readonly");
                txtSubjectIDs.Attributes.Add("readonly", "readonly");
                if (rbMonitor.Checked == true)
                {
                    hinhMode.Value = "M";
                    cmdMonitor.Visible = true;
                    cmdUnMonitor.Visible = false;
                }
                else if (rbUnMonitor.Checked == true)
                {
                    hinhMode.Value = "N";
                    cmdMonitor.Visible = false;
                    cmdUnMonitor.Visible = true;
                }

                if (rbSites.Checked == false && rbSubjects.Checked == false)
                {
                    cmdSelectSites.Enabled = false;
                    cmdSelectSubjects.Enabled = false;
                }



                if (!IsPostBack)
                {
                    Localization();


                }
                rbSites.Attributes.Add("onclick", "javascript:return Enable('" + rbSites.ClientID + "','" + txtSiteIDs.ClientID + "','" + cmdSelectSites.ClientID + "');");
                rbSubjects.Attributes.Add("onclick", "javascript:return Enable('" + rbSubjects.ClientID + "','" + txtSubjectIDs.ClientID + "','" + cmdSelectSubjects.ClientID + "');");
                cmdSelectSubjects.Attributes.Add("onclick", "javascript:return SelectSubjects('" + txtSubjectIDs.ClientID + "','" + hinhCRFObjectIDs.ClientID + "');");
                cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "','" + hinhMode.ClientID + "');");
                cmdMonitor.Attributes.Add("onclick", "javascript:return Validate();");
                cmdUnMonitor.Attributes.Add("onclick", "javascript:return Validate();");
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
        }
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[34];
                strarrResourceId[0] = "RES_LBL_BULKMONPAGETITLE";
                strarrResourceId[1] = "RES_LBL_CHOOSEMONOPTION";
                strarrResourceId[2] = "RES_LBL_CHOOSESITES";
                strarrResourceId[3] = "RES_LBL_CHOOSESUBJECTS";
                strarrResourceId[4] = "RES_LBL_MONITOR";
                strarrResourceId[5] = "RES_LBL_UNMONITOR";
                strarrResourceId[6] = "RES_MONUNMONITOR_MONITOR";
                strarrResourceId[7] = "RES_MONUNMONITOR_PAGE_HEADER";
                strarrResourceId[8] = "RES_LBL_SELECTSITES";
                strarrResourceId[9] = "RES_LBL_SELECTSUBJECTS";
                strarrResourceId[10] = "RES_LBL_CANCEL";
                strarrResourceId[11] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[12] = "RES_GLBLUPD_COMMENTS";
                strarrResourceId[13] = "RES_MSG_NOSITESMONITOR";
                strarrResourceId[14] = "RES_MSG_NOSUBJECTSMONITOR";
                strarrResourceId[15] = "RES_MSG_NOSITESUNMONITOR";
                strarrResourceId[16] = "RES_MSG_NOSUBJECTSUNMONITOR";
                strarrResourceId[17] = "RES_SUBMONTR_ALRT_ENTERCOMMENTS";
                strarrResourceId[18] = "RES_LBL_COMMENTSEXCEEDS150CHARS";
                strarrResourceId[19] = "RES_MSG_SITESMONITOR";
                strarrResourceId[20] = "RES_MSG_SITESUNMONITOR";
                strarrResourceId[21] = "RES_MSG_SUBJECTSMONITOR";
                strarrResourceId[22] = "RES_MSG_SUBJECTSUNMONITOR";
                strarrResourceId[23] = "RES_MSG_MONITORSITE";
                strarrResourceId[24] = "RES_MSG_UNMONITORSITE";
                strarrResourceId[25] = "RES_MSG_MONITORSUBJECT";
                strarrResourceId[26] = "RES_MSG_UNMONITORSUBJECT";
                strarrResourceId[27] = "RES_LBL_QUERYHIST_USR";
                strarrResourceId[28] = "RES_LBL_DATEANDTIME";
                strarrResourceId[29] = "RES_LBL_MONITORED";
                strarrResourceId[30] = "RES_LBL_UNMONITORED";
                strarrResourceId[31] = "RES_MSG_VAL_COMMENTS_VALSPECCHAR";
                strarrResourceId[32] = "RES_MSG_MONITOR";
                strarrResourceId[33] = "RES_MSG_UNMONITOR";

                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblChooseOption.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                rbSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                rbSubjects.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                rbMonitor.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                rbUnMonitor.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdMonitor.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdUnMonitor.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdSelectSubjects.Text = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                lblCommentsHeading.Text = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["NoSitesMonitor"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsMonitor"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["NoSitesUnMonitor"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["NoSubjectsUnMonitor"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                hinhErrMsg.Value = dtblResources.Rows[17]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[18]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[32]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[33]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[31]["RESOURCEVALUE"].ToString();
                hinhErrMsg1.Value = dtblResources.Rows[19]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[20]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[21]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[22]["RESOURCEVALUE"].ToString();
                hinhConfirmMsg.Value = dtblResources.Rows[23]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[24]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[25]["RESOURCEVALUE"].ToString() + "|" + dtblResources.Rows[26]["RESOURCEVALUE"].ToString();
                ViewState["Monitored"] = dtblResources.Rows[29]["RESOURCEVALUE"].ToString();
                ViewState["UnMonitored"] = dtblResources.Rows[30]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_VAL_COMMENTS_VALSPECCHAR"] = dtblResources.Rows[31]["RESOURCEVALUE"].ToString();

                ViewState["ErrorMsg_SitesMonitor"] = dtblResources.Rows[19]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg_SitesUnMonitor"] = dtblResources.Rows[20]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg_SubjectsMonitor"] = dtblResources.Rows[21]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg_SubjectsUnMonitor"] = dtblResources.Rows[22]["RESOURCEVALUE"].ToString();


            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
            }
        }



        protected void cmdMonitor_Click(object sender, EventArgs e)
        {
            try
            {
                bool blnUpdateMonitor = UpdateBulkMonitorUnMonitor("M");
                if (blnUpdateMonitor == true)
                {
                    NavigateToListPage();
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }

        private bool UpdateBulkMonitorUnMonitor(string pstrStatus)
        {

            string lstrDescription = string.Empty;
            string lstrComments = string.Empty;
            bool lblnStatus = true;
            bool lblnReturn = true;
            string lstrOptionSelected = string.Empty;
            string lstrWhereConditionValue = string.Empty;
            string lstrAlert = string.Empty;
            string lstrNoUpdateAlert = string.Empty;
            int lintUpdateCount = 0;

            try
            {
                if (txtComments.Text != string.Empty)
                {
                    lstrComments = txtComments.Text.Trim().ToString();
                    lstrComments = lstrComments.Replace("\'", "'\'");
                }
                if (rbSites.Checked == true && hinhSiteIDs.Value == "")
                {
                    lblStatusMsg.Text = "";
                    if (pstrStatus == "M")
                    {
                        lblStatusMsg.Text = ViewState["ErrorMsg_SitesMonitor"].ToString();
                    }
                    else
                    {
                        lblStatusMsg.Text = ViewState["ErrorMsg_SitesUnMonitor"].ToString();
                    }
                    lblnStatus = false;
                }
                else if (rbSubjects.Checked == true && hinhCRFObjectIDs.Value == "")
                {
                    lblStatusMsg.Text = "";
                    if (pstrStatus == "M")
                    {
                        lblStatusMsg.Text = ViewState["ErrorMsg_SubjectsMonitor"].ToString();
                    }
                    else
                    {
                        lblStatusMsg.Text = ViewState["ErrorMsg_SubjectsUnMonitor"].ToString();
                    }

                    lblnStatus = false;
                }

                if (lblnStatus)
                {
                    if (rbSites.Checked)
                    {
                        lstrOptionSelected = "SITE";
                        lstrWhereConditionValue = hinhSiteIDs.Value.Trim().TrimEnd(',');
                        lstrAlert = Convert.ToString(ViewState["Monitored"]);
                        if (pstrStatus == "M")
                        {
                            lstrAlert = Convert.ToString(ViewState["Monitored"]);
                            lstrNoUpdateAlert = ViewState["NoSitesMonitor"].ToString();
                        }
                        else
                        {
                            lstrAlert = Convert.ToString(ViewState["UnMonitored"]);
                            lstrNoUpdateAlert = ViewState["NoSitesUnMonitor"].ToString();
                        }
                    }
                    if (rbSubjects.Checked)
                    {
                        lstrOptionSelected = "SUBJECT";
                        lstrWhereConditionValue = hinhCRFObjectIDs.Value.Trim().TrimEnd(',');
                        lstrAlert = Convert.ToString(ViewState["UnMonitored"]);
                        if (pstrStatus == "M")
                        {
                            lstrAlert = Convert.ToString(ViewState["Monitored"]);
                            lstrNoUpdateAlert = ViewState["NoSubjectsMonitor"].ToString();
                        }
                        else
                        {
                            lstrAlert = Convert.ToString(ViewState["UnMonitored"]);
                            lstrNoUpdateAlert = ViewState["NoSubjectsUnMonitor"].ToString();
                        }

                    }
                    Subject objSubjects = new Subject();
                    if (lstrOptionSelected == "SUBJECT")
                    {
                        lblnReturn = objSubjects.BulkMonitorUnMonitorForSubjects(strTrialName, strLanguage, strLoginID, pstrStatus, lstrWhereConditionValue, lstrComments, ref lintUpdateCount);
                    }
                    else if (lstrOptionSelected == "SITE")
                    {
                        string lstrWhereConditionValue1 = objSubjects.GetSubjectsForSites(strTrialName, lstrWhereConditionValue);
                        if (lstrWhereConditionValue1 != string.Empty)
                        {
                            lblnReturn = objSubjects.BulkMonitorUnMonitorForSubjects(strTrialName, strLanguage, strLoginID, pstrStatus, lstrWhereConditionValue1.Trim().TrimEnd(','), lstrComments, ref lintUpdateCount);
                        }
                    }
                    else
                    {
                        lblnReturn = false;
                    }

                    if (lblnReturn)
                    {
                        if (lintUpdateCount > 0)
                        {
                            MessageBox.Show(lstrAlert);
                            txtComments.Text = string.Empty;
                        }
                        else
                            MessageBox.Show(lstrNoUpdateAlert);
                    }
                }
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            return lblnStatus;
        }
        protected void cmdUnMonitor_Click(object sender, EventArgs e)
        {
            try
            {
                bool blnUpdateUnMonitor = UpdateBulkMonitorUnMonitor("N");
                if (blnUpdateUnMonitor == true)
                {
                    NavigateToListPage();
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            try
            {
                NavigateToListPage();
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }


        }
        protected void NavigateToListPage()
        {
            try
            {
                Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
            }
            catch (System.Threading.ThreadAbortException)
            {
                //This is to capture the thread Abort exception on page redirect
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }

        }
        protected void rbMonitor_CheckedChanged(object sender, EventArgs e)
        {
            rbSites.Checked = false;
            rbSubjects.Checked = false;
            cmdSelectSubjects.Enabled = false;
            cmdSelectSites.Enabled = false;
            lblStatusMsg.Text = string.Empty;
            rbUnMonitor.Checked = false;
            hinhMode.Value = "M";
            txtComments.Text = string.Empty;
            txtSiteIDs.Text = string.Empty;
            txtSubjectIDs.Text = string.Empty;
            hinhCRFObjectIDs.Value = string.Empty;
            hinhSiteIDs.Value = string.Empty;
        }
        protected void rbUnMonitor_CheckedChanged(object sender, EventArgs e)
        {
            rbSites.Checked = false;
            rbSubjects.Checked = false;
            cmdSelectSubjects.Enabled = false;
            cmdSelectSites.Enabled = false;
            lblStatusMsg.Text = string.Empty;
            rbMonitor.Checked = false;
            hinhMode.Value = "N";
            txtComments.Text = string.Empty;
            txtSiteIDs.Text = string.Empty;
            txtSubjectIDs.Text = string.Empty;
            hinhCRFObjectIDs.Value = string.Empty;
            hinhSiteIDs.Value = string.Empty;

        }
        protected void rbSites_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSites.Checked == true)
            {
                cmdSelectSites.Enabled = true;
                rbSubjects.Checked = false;
                cmdSelectSubjects.Enabled = false;
                txtSubjectIDs.Text = string.Empty;
            }

        }
        protected void rbSubjects_CheckedChanged(object sender, EventArgs e)
        {
            if (rbSubjects.Checked == true)
            {
                cmdSelectSubjects.Enabled = true;
                rbSites.Checked = false;
                cmdSelectSites.Enabled = false;
                txtSiteIDs.Text = string.Empty;
            }

        }
    }
}