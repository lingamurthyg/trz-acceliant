/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Subjects
File Name : CRFBulkPrint.aspx.cs
Type : Forum Interface 
Description : This page is used to print the CRFs.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 18-Feb-2013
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

namespace Acceliant.Subjects
{ 
    public partial class CRFBulkPrint : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        double intTimeZoneDiff = 0;
        int intRecPerPage = 0;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";       
        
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

                if (!IsPostBack)
                {
                    Localization();                   
                    rbAll.Attributes.Add("onclick", "javascript:return Enable('" + rbAll.ClientID + "','" + txtSiteIDs.ClientID + "','" + cmdSelectSites.ClientID + "');");
                    rbSites.Attributes.Add("onclick", "javascript:return Enable('" + rbSites.ClientID + "','" + txtSiteIDs.ClientID + "','" + cmdSelectSites.ClientID + "');");
                    rbSubjects.Attributes.Add("onclick", "javascript:return Enable('" + rbSubjects.ClientID + "','" + txtSubjectIDs.ClientID + "','" + cmdSelectSubjects.ClientID + "');");
                    cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteIDs.ClientID + "','" + hinhSiteIDs.ClientID + "');");
                    cmdSelectSubjects.Attributes.Add("onclick", "javascript:return SelectSubjects('" + txtSubjectIDs.ClientID + "','" + hinhCRFObjectIDs.ClientID + "');");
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
                string[] strarrResourceId = new string[13];
                strarrResourceId[0] = "RES_LBL_BULKPRINTTITLE";
                strarrResourceId[1] = "RES_LBL_ALL";
                strarrResourceId[2] = "RES_LBL_SELECTSITES";
                strarrResourceId[3] = "RES_LBL_INCLUDEAUDIT";
                strarrResourceId[4] = "RES_LBL_PRINTLOG";
                strarrResourceId[5] = "RES_LBL_PRINT";
                strarrResourceId[6] = "RES_LBL_CANCEL";
                strarrResourceId[7] = "RES_LBL_CHOOSESITES";
                strarrResourceId[8] = "RES_MSG_SUMMARYHEADING";
                strarrResourceId[9] = "RES_LBL_ATLEASTONESITE";
                strarrResourceId[10] = "RES_MSG_YOUWILLRECEIVEMSGCHKINBOX";
                strarrResourceId[11] = "RES_LBL_SELECTSUBJECT";
                strarrResourceId[12] = "RES_LBL_ATLEASTONESUBJECT";
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeading.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                rbAll.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                rbSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                chkAudit.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdPrintLog.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdPrint.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                lbllegend.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                vsumGroups.HeaderText = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["ErrorMsg"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["MsgAtInbox"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                rbSubjects.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                cmdSelectSubjects.Text = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["SubjectErrorMsg"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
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
        protected void cmdPrint_Click(object sender, EventArgs e)
        {
            bool blnPrint;            
            blnPrint = Print();

            if (blnPrint == true)
            {
                lblStatusMsg.Text = "";
                lblStatusMsg.Text = ViewState["MsgAtInbox"].ToString();
                rbSites.Checked = false;
                rbSubjects.Checked = false;
                rbAll.Checked = true;
            }
        }
        private bool Print()
        {
            string strUserTimeZone = string.Empty;
            StringBuilder strQuery = new StringBuilder();            
            int intPrintSeq;
            string strAudit = string.Empty;
            string strParameters = string.Empty;
            string strSites = string.Empty;            
            TimeZoneUtility objTimeZone = new TimeZoneUtility();            
            IDbConnection dconPrint = null;
            IDbTransaction dtrPrint = null;
            bool blnResult = false;
            DBHelper objDBHelper = null;
            string strUTCDateTime = TimeZoneUtility.GetUTC();
            try
            {
                objDBHelper = new DBHelper(strTrialName);
                strQuery.Length = 0;
                strQuery.Append("SELECT TIMEZONE FROM CTUSER WHERE LOGINID = '" + strLoginID + "'");
                strTimeZone = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                strUserTimeZone = CoreLibrary.TimeZoneUtility.GetUserTimeZone(strTimeZone);
                if (chkAudit.Checked == true)
                {
                    strAudit = "YES";
                }
                else
                {
                    strAudit = "NO";
                }

                #region "Select Sites"
                if (rbSites.Checked == true && hinhSiteIDs.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = ViewState["ErrorMsg"].ToString();
                    return false;
                }
                else if (rbSubjects.Checked == true && hinhCRFObjectIDs.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = Convert.ToString(ViewState["SubjectErrorMsg"]);
                    return false;
                }


                if (!rbSubjects.Checked)
                {
                    if (hinhSiteIDs.Value != "")
                    {
                        strSites = hinhSiteIDs.Value;
                    }
                    else
                    {
                        strQuery.Length = 0;
                        strQuery.Append("SELECT DISTINCT SITEID FROM CTUSERSITE WHERE LOGINID='" + strLoginID + "'");
                        DataTable dtblSites = new DataTable();
                        dtblSites = objDBHelper.FillDataTable(strQuery.ToString());
                        for (int iSites = 0; iSites < dtblSites.Rows.Count; iSites++)
                        {
                            strSites = strSites + dtblSites.Rows[iSites]["SITEID"].ToString() + ",";
                        }
                        strSites = strSites.TrimEnd(',');
                    }
                }
                #endregion "Select Sites"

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
                    intPrintSeq = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                #endregion "Sequence from Dual"

                    strParameters = strLoginID + ";" + strTrialName + ";{0};0;0;1;0;0;0;" + strUserTimeZone + ";" + intTimeZoneDiff + ";MAIL;" + intPrintSeq + ";" + strAudit + ";" + hinhCRFObjectIDs.Value.Trim().TrimEnd(',');
                                
                #region "Message posted to Event Notifier"
                    string strTempParameters = string.Format(strParameters, strSites);
                    string strVal = string.Empty;
                    EventHandler.EventNotifier objEventNotifier = new EventHandler.EventNotifier();
                    objEventNotifier.PostMessage(strTrialName, QueueName.PrintQueue, strTempParameters);
                    objEventNotifier = null;
                #endregion "Message posted to Event Notifier"

                #region "INSERT INTO BULKPRINTLOG"
                    strQuery.Length = 0;
                    strQuery.Append("INSERT INTO BULKPRINTLOG ( PRINTLOGID, REQUESTEDBY,PRINTREQUESTEDTIME, STATUS) VALUES (");
                    strQuery.Append("'" + intPrintSeq + "','" + strLoginID + "',");
                    if (Configuration.DefaultConnection.ToUpper() == strOracle)
                        strQuery.Append("to_date('" + strUTCDateTime + "','mm-dd-yyyy HH24:MI:SS'),");
                    else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                        strQuery.Append("convert(datetime,'" + strUTCDateTime + "'),");
                    strQuery.Append("0)");
                    dconPrint = objDBHelper.GetConnObject();
                    dtrPrint = dconPrint.BeginTransaction();
                    int intCount = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrPrint);
                #endregion "INSERT INTO BULKPRINTLOG"

                dtrPrint.Commit();
                blnResult = true;
            }
            catch (Exception ExPrint)
            {
                blnResult = false;
                if(dtrPrint!=null)
                    dtrPrint.Rollback();
                AccLogHandler.LogException(strTrialName, ExPrint);                
            }
            finally
            {
                if (objDBHelper != null)
                    dtrPrint = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;                
            }
            return blnResult;
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("SubjectList.aspx?PageSelected=SubjectList");
        }
        protected void cmdPrintLog_Click(object sender, EventArgs e)
        {
            Server.Transfer("BulkPrintLog.aspx?PageSelected=CRFBulkPrint");
        }        
    }
}