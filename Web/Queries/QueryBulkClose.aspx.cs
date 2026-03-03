/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Queries
File Name : QueryBulkClose.aspx.cs
Type : User Interface 
Description : This page is used to get option to close bulk query.
Author : GOWRISHANKAR S 
Copyright : Trianz
Current Version : 0.00
Created on : 11-Jul-2016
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
using Acceliant.EventHandler;

namespace Acceliant.Queries
{
    public partial class QueryBulkClose : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        double intTimeZoneDiff = 0;
        int intRecPerPage = 0;
        
        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString(); 
                intRecPerPage = Convert.ToInt32(Session["RecordsPerPage"]);
                strTimeZone = Convert.ToString(Session["USERTIMEZONE"]);
                intTimeZoneDiff = Convert.ToDouble(Session["TimeDiffGMT"]);
                this.txtComments.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
                Localization();
                if (!IsPostBack)
                {             
                    rbAll.Attributes.Add("onclick", "javascript:return Enable('" + rbAll.ClientID + "','" + txtSiteIDs.ClientID + "','" + cmdSelectSites.ClientID + "');");
                    rbSites.Attributes.Add("onclick", "javascript:return Enable('" + rbSites.ClientID + "','" + txtSiteIDs.ClientID + "','" + cmdSelectSites.ClientID + "');");
                    rbSubjects.Attributes.Add("onclick", "javascript:return Enable('" + rbSubjects.ClientID + "','" + txtSubjectIDs.ClientID + "','" + cmdSelectSubjects.ClientID + "');");
                    rbQueries.Attributes.Add("onclick", "javascript:return Enable('" + rbQueries.ClientID + "','" + txtQueryIDs.ClientID + "','" + cmdSelectQueries.ClientID + "');");
                    cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "');");
                    cmdSelectSubjects.Attributes.Add("onclick", "javascript:return SelectSubjects('" + txtSubjectIDs.ClientID + "','" + hinhCRFObjectIDs.ClientID + "');");
                    cmdSelectQueries.Attributes.Add("onclick", "javascript:return SelectQueries('" + txtQueryIDs.ClientID + "','" + hinhQueryIDs.ClientID + "');");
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
                string[] strarrResourceId = new string[21];
                strarrResourceId[0] = "RES_LBL_BULKQUERYCLOSE";
                strarrResourceId[1] = "RES_LBL_ALL";
                strarrResourceId[2] = "RES_LBL_SELECTSITES";
                strarrResourceId[3] = "RES_BTN_SUBMIT";
                strarrResourceId[4] = "RES_LBL_CANCEL";
                strarrResourceId[5] = "RES_LBL_CHOOSESITES";
                strarrResourceId[6] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[7] = "RES_LBL_ATLEASTONESITE";
                strarrResourceId[8] = "RES_LBL_SELECTSUBJECT";
                strarrResourceId[9] = "RES_LBL_ATLEASTONESUBJECT";
                strarrResourceId[10] = "RES_MSG_CLOSEQUERY_ALERT";
                strarrResourceId[11] = "RES_LBL_COMMENTS";
                strarrResourceId[12] = "RES_MSG_AllQUERIESCLOSED";
                strarrResourceId[13] = "RES_MSG_SITEQUERIESCLOSED";
                strarrResourceId[14] = "RES_MSG_SUBJECTQUERIESCLOSED";
                strarrResourceId[15] = "RES_MSG_NOQUERIESCLOSED";
                strarrResourceId[16] = "RES_MSG_NOSITEQUERIESCLOSED";
                strarrResourceId[17] = "RES_MSG_NOSUBJECTQUERIESCLOSED";
                strarrResourceId[18] = "RES_LBL_SELECTQUERIES";
                strarrResourceId[19] = "RES_MSG_PLZSELECTATLEASTONEQUERY";
                strarrResourceId[20] = "RES_LBL_SELECTEDQUERYCLOSED";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                rbAll.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                rbSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdBulkClose.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                lbllegend.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                rbSubjects.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                cmdSelectSubjects.Text = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["SubjectErrorMsg"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                hinhCommentsErrMsg.Value = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                lblComments.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_AllQUERIESCLOSED"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SITEQUERIESCLOSED"] = dtblResources.Rows[13]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_SUBJECTQUERIESCLOSED"] = dtblResources.Rows[14]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_NOQUERIESCLOSED"] = dtblResources.Rows[15]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_NOSITEQUERIESCLOSED"] = dtblResources.Rows[16]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_NOSUBJECTQUERIESCLOSED"] = dtblResources.Rows[17]["RESOURCEVALUE"].ToString();
                rbQueries.Text = Convert.ToString(dtblResources.Rows[18]["RESOURCEVALUE"]);
                cmdSelectQueries.Text = Convert.ToString(dtblResources.Rows[18]["RESOURCEVALUE"]);
                ViewState["RES_MSG_PLZSELECTATLEASTONEQUERY"] = Convert.ToString(dtblResources.Rows[19]["RESOURCEVALUE"]);
                ViewState["RES_LBL_QUERYCLOSED"] = Convert.ToString(dtblResources.Rows[20]["RESOURCEVALUE"]);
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
        protected void cmdBulkClose_Click(object sender, EventArgs e)
        {
            CloseSelectedQueries();
        }

        private void CloseSelectedQueries()
        {
            string lstrQueryIDs = string.Empty;
            string lstrDescription = string.Empty;
            string lstrComments = string.Empty;
            bool lblnStatus = true;
            string lstrOptionSelected = "ALL";
            string lstrWhereConditionValue = string.Empty;
            string lstrAlert = Convert.ToString(ViewState["RES_MSG_AllQUERIESCLOSED"]);
            string lstrNoUpdateAlert = Convert.ToString(ViewState["RES_MSG_NOQUERIESCLOSED"]);
            int lintUpdateCount = 0;
            try
            {
                if (txtComments.Text != string.Empty)
                {
                    lstrComments = txtComments.Text.Trim();
                    lstrComments = lstrComments.Replace("\'", "'\'");
                }
                if (rbSites.Checked == true && hinhSiteIDs.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                    lblnStatus = false;
                }
                else if (rbSubjects.Checked == true && hinhCRFObjectIDs.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = Convert.ToString(ViewState["SubjectErrorMsg"]);
                    lblnStatus = false;
                }
                else if (rbQueries.Checked == true && hinhQueryIDs.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = Convert.ToString(ViewState["RES_MSG_PLZSELECTATLEASTONEQUERY"]);
                    lblnStatus = false;
                }
                if(lblnStatus)
                {
                    if (rbSites.Checked)
                    {
                        lstrOptionSelected = "SITE";
                        lstrWhereConditionValue = hinhSiteIDs.Value.Trim().TrimEnd(',');
                        lstrAlert = Convert.ToString(ViewState["RES_MSG_SITEQUERIESCLOSED"]);
                        lstrNoUpdateAlert = Convert.ToString(ViewState["RES_MSG_NOSITEQUERIESCLOSED"]);
                    }
                    else if (rbSubjects.Checked)
                    {
                        lstrOptionSelected = "SUBJECT";
                        lstrWhereConditionValue = hinhCRFObjectIDs.Value.Trim().TrimEnd(',');
                        lstrAlert = Convert.ToString(ViewState["RES_MSG_SUBJECTQUERIESCLOSED"]);
                        lstrNoUpdateAlert = Convert.ToString(ViewState["RES_MSG_NOSUBJECTQUERIESCLOSED"]);
                    }
                    else if (rbQueries.Checked)
                    {
                        lstrOptionSelected = "QUERIES";
                        lstrWhereConditionValue = hinhQueryIDs.Value.Trim().TrimEnd(',');
                        lstrAlert = Convert.ToString(ViewState["RES_LBL_QUERYCLOSED"]);
                    }
                    DBQuery objDBQuery = new DBQuery();
                    bool lblnReturn = objDBQuery.BulkQueryClose(strTrialName, strLoginID, lstrOptionSelected, lstrWhereConditionValue, lstrComments, ref lintUpdateCount);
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
            catch (Exception ExCloseSelectedQueries)
            {
                AccLogHandler.LogException(strTrialName, ExCloseSelectedQueries);
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("~/Queries/QueryList.aspx?PageSelected=Sites&SearchValue=ALL");
        }
    }
}