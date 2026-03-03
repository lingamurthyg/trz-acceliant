/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : Sites
File Name : SiteCRFConfigure.cs
Type : Site Interface 
Description : Used to configure the sites.
Author : SARANYADEVI G 
Copyright : Trianz
Current Version : 0.00
Created on : 30-Aug-2012
Last Modified on :
--------------------------------------------------------------------------------------------------------------------------------
Version     Date            Author          ChangeDescription
0.01        12-Aug-2013     SaranyaDevi.G   CodeReview comments Fixed
--------------------------------------------------------------------------------------------------------------------------------
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;

namespace Acceliant.Sites
{
    public partial class SiteCRFConfigure : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strSessionID = string.Empty;
        string strTimeZone = string.Empty;
        string strLanguage = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        int intRowNo = 0;
        protected void Page_Load(object sender, EventArgs e)
        {
            strLoginID = Session["LoginID"].ToString();
            strTrialName = Session["TrialName"].ToString();
            strLanguage = Session["Language"].ToString();
            if (!IsPostBack)
            {
                Localization();
                GetSitesAndVersions();
            }
        }        
        private void Localization()
        {
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceID = { "RES_LBL_SITECRFCONFIGURATION", "RES_LBL_ASSOCIATECRFTOTOSITES", "RES_LBL_CRFVERSION", "RES_LBL_CANCEL", "RES_LBL_NOVERSIONSTOCONFIGURE", "RES_MSG_CRFCONFIGSUCCESS" };
                GlobalizationManager objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceID);
                lblTitle.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblMsg.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblHeader.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                lblNoVersions.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["RES_MSG_CRFCONFIGSUCCESS"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();

                string[] strarrResourceIDs = { "RES_LBL_SELECTALLSITES", "RES_LBL_SELECTSITES", "RES_BTN_APPLY", "RES_LBL_RESET", "RES_LBL_DOYOUWANTTOMIGRATEEXISSUBJS", "RES_LBL_FORCECLOSEEXISTINGQUERIES", "RES_LBL_RADIOYES", "RES_LBL_RADIONO", "RES_MSG_SITESWITHPRIORVERSIONSELECTED", "RES_MSG_SITESUNAVAILABLE","RES_MSG_SUBJECTSINLOCKEDSTATUS","RES_MSG_SUBJECTSTOCOMPLETEBOTHPASSES","RES_MSG_CHANGESAPPLIEDSUCCESSFULLY" };
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceIDs);

                ViewState["AllSites"] = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                ViewState["SelectSites"] = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                ViewState["Apply"] = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                ViewState["Reset"] = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                ViewState["Migrate"] = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                ViewState["Yes"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["No"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["ForceQry"] = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                ViewState["QryYes"] = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                ViewState["QryNo"] = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                ViewState["PriorVersion"] = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                ViewState["SitesNull"] = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                ViewState["SubjectsLock"] = dtblResources.Rows[10]["RESOURCEVALUE"].ToString();
                ViewState["SubjectInComplete"] = dtblResources.Rows[11]["RESOURCEVALUE"].ToString();
                ViewState["ChangesApplied"] = dtblResources.Rows[12]["RESOURCEVALUE"].ToString();
            }
            catch (Exception ExGlobalization)
            {
                AccLogHandler.LogException(strTrialName, ExGlobalization);
            }
            finally
            {
                if (dtblResources != null)
                    dtblResources.Dispose();
            }
        }
        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            NavigateToListPage();
        }
        protected void NavigateToListPage()
        {
            Server.Transfer("SiteList.aspx?PageSelected=SiteList");
        }      
        private void GetSitesAndVersions()
        {
            string strSQL = string.Empty;
            DataTable dtblSiteList = null;      
            try
            {
               strSQL = "SELECT VERSIONID FROM DEPLOYEDFORMSECDTLS";
               DBHelper objDBHelper = new DBHelper(strTrialName);
               dtblSiteList = new DataTable();  
               dtblSiteList = objDBHelper.FillDataTable(strSQL.ToString());
               intRowNo = 0;
               rptSiteCRFConfigure.DataSource = dtblSiteList;
               rptSiteCRFConfigure.DataBind();
            }
            catch (Exception ExGetSitesAndVersions)
            {
                AccLogHandler.LogException(strTrialName, ExGetSitesAndVersions);
            }
            finally
            {
                if(dtblSiteList!=null)
                    dtblSiteList.Dispose(); 
            }
        }
        protected void rptSiteCRFConfigure_ItemDataBound(object sender, RepeaterItemEventArgs e)
        {
            int intMigrationFlag = 0;
            int intForceFlag = 0;
            string strPriorVersionAlertMsg = string.Empty;
            string strSitesNullAlertMsg = string.Empty;
            try
            {
                if (e.Item.ItemType != ListItemType.Header && e.Item.ItemType != ListItemType.Footer)
                {
                    Label lblVersionID = (Label)e.Item.FindControl("lblVersionID");
                    lblVersionID.Text = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VERSIONID"));
                    HiddenField hinhSiteIDs = (HiddenField)e.Item.FindControl("hinhSiteIDs");
                    HiddenField hinhSiteIdentifiers = (HiddenField)e.Item.FindControl("hinhSiteIdentifiers");
                    HiddenField hinhMigration = (HiddenField)e.Item.FindControl("hinhMigration");
                    RadioButton rbMigrateyes = (RadioButton)e.Item.FindControl("rbMigrateyes");
                    RadioButton rbMigrateno = (RadioButton)e.Item.FindControl("rbMigrateno");
                    RadioButton rbforceyes = (RadioButton)e.Item.FindControl("rbforceyes");
                    RadioButton rbforceno = (RadioButton)e.Item.FindControl("rbforceno");
                    Button cmdSelectAll = (Button)e.Item.FindControl("cmdSelectAll");
                    Button cmdSelectSites = (Button)e.Item.FindControl("cmdSelectSites");
                    Button cmdApply = (Button)e.Item.FindControl("cmdApply");
                    Button cmdReset = (Button)e.Item.FindControl("cmdReset");
                    Panel pnlStatus = (Panel)e.Item.FindControl("pnlStatus");
                    Label lblMigrate = (Label)e.Item.FindControl("lblMigrate");
                    Label lblForceQuery = (Label)e.Item.FindControl("lblForceQuery");
                    rbMigrateyes.Checked = true;
                    rbforceyes.Checked = true;
                    cmdSelectAll.Text = Convert.ToString(ViewState["AllSites"]);
                    cmdSelectSites.Text = Convert.ToString(ViewState["SelectSites"]);
                    cmdApply.Text = Convert.ToString(ViewState["Apply"]);
                    cmdReset.Text = Convert.ToString(ViewState["Reset"]);
                    lblMigrate.Text = Convert.ToString(ViewState["Migrate"]);
                    lblForceQuery.Text = Convert.ToString(ViewState["ForceQry"]);
                    strPriorVersionAlertMsg = Convert.ToString(ViewState["PriorVersion"]);
                    strPriorVersionAlertMsg = strPriorVersionAlertMsg.Replace("%%1%%", lblVersionID.Text);
                    strSitesNullAlertMsg = Convert.ToString(ViewState["SitesNull"]);

                    TextBox txtSelectSites = (TextBox)e.Item.FindControl("txtSelectSites"); 
                    string strVersionID = Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VERSIONID"));
                    lblVersionID.Text = "V" + Convert.ToString(DataBinder.Eval(e.Item.DataItem, "VERSIONID")) + ".0";
                    if (strVersionID == "0")
                    {
                        pnlNoVersions.Visible = true;
                    }
                    else
                    {
                        pnlNoVersions.Visible = false;
                    }

                    if (strVersionID == "1")
                    {
                        pnlStatus.Visible = false;                        
                    }
                    else
                    {
                        pnlStatus.Visible = true;                       
                    }

                    hinhSiteIdentifiers.Value = GetSiteListVersion(strTrialName, Convert.ToInt32(strVersionID));
                    hinhSiteIdentifiers.Value = hinhSiteIdentifiers.Value.TrimEnd(',');

                    if (rbMigrateyes.Checked == true)
                    {
                        rbMigrateno.Checked = false;
                        intMigrationFlag = 1;
                    }
                    else if (rbMigrateno.Checked == true)
                    {
                        intMigrationFlag = 0;
                        rbMigrateyes.Checked = false;
                    }

                    if (rbforceyes.Checked == true)
                    {
                        rbforceno.Checked = false;
                        intForceFlag = 1;
                    }
                    else if (rbforceno.Checked == true)
                    {
                        intForceFlag = 0;
                        rbforceyes.Checked = false;
                    }
                    
                    cmdSelectAll.Attributes.Add("onclick", "javascript:return SelectAll('" + strVersionID + "','" + hinhSiteIdentifiers.Value + "','" + txtSelectSites.ClientID + "','" + hinhSiteIDs.ClientID + "','" + strPriorVersionAlertMsg + "','" + strSitesNullAlertMsg + "')");
                    cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + strVersionID + "','" + txtSelectSites.ClientID + "','" + hinhSiteIDs.ClientID + "')");
                    cmdApply.Attributes.Add("onclick", "javascript:return Apply('" + strVersionID + "','" + intMigrationFlag + "','" + intForceFlag + "','" + hinhSiteIdentifiers.Value + "','" + txtSelectSites.ClientID + "'," + intRowNo.ToString() + ")");
                    cmdReset.Attributes.Add("onclick", "javascript:return Reset('" + txtSelectSites.ClientID + "','" + hinhSiteIDs.ClientID + "')");                   
                    intRowNo++;           
                 }
            }
            catch (Exception Ex)
            {
                AccLogHandler.LogException(strTrialName, Ex);
            }
            finally
            {
            }
        }
        private string GetSiteListVersion(string pstrTrialName, int pintVersionId)
        {
            string strSQL = string.Empty;
            string strSiteList = string.Empty;
            DataSet dsetSites = null;
            try
            {
                if (pintVersionId == 1)
                {
                    strSQL = "SELECT A.SITEIDENTIFIER FROM SITE A,CTUSER B WHERE A.STATUS <> 'Y' AND B.LOGINID='" + strLoginID + "' AND A.SITECRFVERSION IS NULL";
                }
                else
                {
                    strSQL = "SELECT A.SITEIDENTIFIER FROM SITE A,CTUSER B WHERE A.STATUS <> 'Y' AND B.LOGINID='" + strLoginID + "' AND (A.SITECRFVERSION < " + pintVersionId + " OR A.SITECRFVERSION IS NULL)";
                }
                DBHelper objDBHelper = new DBHelper(pstrTrialName);
                dsetSites = new DataSet();
                dsetSites = objDBHelper.FillDataSet(strSQL);
                if (dsetSites.Tables[0].Rows.Count > 0)
                {
                    for (int i = 0; i < dsetSites.Tables[0].Rows.Count; i++)
                    {
                        strSiteList += dsetSites.Tables[0].Rows[i][0].ToString() + ",";
                    }
                    strSiteList = strSiteList.Remove(strSiteList.Length - 1);
                }
            }
            catch (Exception ExGetSiteListVersion)
            {
                strSiteList = "";
                AccLogHandler.LogException(strTrialName, ExGetSiteListVersion);                
            }
            finally
            {
                if (dsetSites != null)
                    dsetSites.Dispose();                
            }
            return strSiteList;
        }
        protected void cmdApply_Click(object sender, EventArgs e)
        {
            bool blnUpdateCRFVersion = UpdateCRFVersion();
            if (blnUpdateCRFVersion == true)
            {
                lblStatusMsg.Text = Convert.ToString(ViewState["RES_MSG_CRFCONFIGSUCCESS"]);
            }
        }
        private bool UpdateCRFVersion()
        {
            string strSites = string.Empty;
            StringBuilder strQuery = new StringBuilder();
            DataTable dtblCRFObjectIds = null;
            DataTable dtblformversion = null;
            DataTable dtblSites = null;
            string[] strarrCRFObjectIDs = null;
            string strCurrCRFVersion = string.Empty;
            int intResult = 0;
            int intFldLocked = 0;
            int intPassStatus = 0;
            string[] arrSites = null;
            string strQryFlag = string.Empty;
            string strSubjectFlag = string.Empty;
            string strSubjects = string.Empty;
            string strSite = string.Empty;
            string lstrCRFObjectID = string.Empty;
            DBHelper objDBHelper = null;
            IDbConnection dconSiteCRFConfigure = null;
            IDbTransaction dtrSiteCRFConfigure = null;
            bool blnResult = true;
            bool lblnMigration = false;
            int lintSelectedRowNo = Convert.ToInt32(hinhSelectedRow.Value.Trim());
            try
            {
                
                if (hinhSelectedSites.Value == "")
                {
                    lblStatusMsg.Text = "";
                    lblStatusMsg.Text = "Sites not selected to Configure.";
                   // lblSuccess.Text = "Sites not selected to Configure.";
                    blnResult = false;
                }

                
                    objDBHelper = new DBHelper(strTrialName);
                    dtblSites = new DataTable();
                if (blnResult == true)
                {
                    int lintRow = 0;
                    RadioButton rbMigrateyes;
                    RadioButton rbMigrateno;
                    RadioButton rbforceyes;
                    RadioButton rbforceno;
                    HiddenField hinhSiteIDs;
                    foreach (RepeaterItem rptItem in rptSiteCRFConfigure.Items)
                    {
                        if (lintRow == lintSelectedRowNo)
                        {
                            rbMigrateyes = (RadioButton)rptItem.FindControl("rbMigrateyes");
                            rbMigrateno = (RadioButton)rptItem.FindControl("rbMigrateno");
                            rbforceyes = (RadioButton)rptItem.FindControl("rbforceyes");
                            rbforceno = (RadioButton)rptItem.FindControl("rbforceno");
                            hinhSiteIDs = (HiddenField)rptItem.FindControl("hinhSiteIds");
                            if (rbMigrateyes.Checked)
                                lblnMigration = true;
                            if (rbMigrateno.Checked)
                                lblnMigration = false;
                            if (rbforceyes.Checked)
                                hinhQuery.Value = "1";
                            if (rbforceno.Checked)
                                hinhQuery.Value = "0";
                            if (hinhSiteIDs.Value != "")
                            {
                                strQuery.Length = 0;
                                strQuery.Append("SELECT SITEIDENTIFIER FROM SITE WHERE SITEID IN (" + hinhSiteIDs.Value + ")");
                                dtblSites = objDBHelper.FillDataTable(strQuery.ToString());
                            }
                        }
                        lintRow++;
                    }
                    for (int i = 0; i < dtblSites.Rows.Count; i++)
                    {
                        strSites = strSites + "'" + dtblSites.Rows[i]["SITEIDENTIFIER"].ToString() + "',";
                    }

                    if (dtblSites.Rows.Count == 0)
                    {
                        if (hinhUpdateSiteIdentifier.Value.TrimEnd(',') != "")
                        {
                            strSites = "'" + hinhUpdateSiteIdentifier.Value + "'";
                            strSites = strSites.Replace(",", "','");
                        }
                    }
                    strSites = strSites.TrimEnd(',');

                    //string lstrQuery = "SELECT COUNT(*) FROM SITE WHERE SITEIDENTIFIER IN ("+strSites+")";
                    string lstrQuery = "SELECT COUNT(*) FROM SITE";
                    int lintSiteCount = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrQuery));
                    #region "CheckFieldLocked"
                    strQuery.Length = 0;
                    lblStatusMsg.Text = "";
                    strQuery.Append("SELECT COUNT(*) FROM CRFDATA A, FIELDLOCK B,MRFIELDLOCK C, SITE D WHERE B.LOCKSTATUS = 'L' AND C.LOCKSTATUS ='L' AND D.SITEIDENTIFIER IN (" + strSites + ") ");
                    strQuery.Append(" AND A.CRFOBJECTID = B.CRFOBJECTID AND A.CRFOBJECTID = C.CRFOBJECTID AND D.SITEID =A.SITEID");
                    intFldLocked = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intFldLocked > 0)
                    {
                        lblStatusMsg.Text = ViewState["SubjectsLock"].ToString();
                        blnResult = false;
                    }
                    #endregion "CheckFieldLocked"

                    #region "CheckPassStatus"
                    strQuery.Length = 0;
                    lblStatusMsg.Text = "";
                    strQuery.Append("SELECT COUNT(*) FROM CRFDATA A,  CRFVISITSECTIONS B , SITE C WHERE (B.PASSSTATUS ='O' or B.PASSSTATUS = 'T') AND VISITID <> 99 AND C.SITEIDENTIFIER IN (" + strSites + ") ");
                    strQuery.Append(" AND A.CRFOBJECTID = B.CRFOBJECTID AND C.SITEID =A.SITEID");
                    intPassStatus = Convert.ToInt32(objDBHelper.ExecuteScalar(strQuery.ToString()));
                    if (intPassStatus > 0)
                    {
                        lblStatusMsg.Text = ViewState["SubjectInComplete"].ToString();
                        blnResult = false;
                    }
                    #endregion "CheckPassStatus"
                    if (blnResult == true)
                    {
                        dconSiteCRFConfigure = objDBHelper.GetConnObject();
                        dtrSiteCRFConfigure = dconSiteCRFConfigure.BeginTransaction();
                        #region "Form Versioning"



                        arrSites = strSites.Split(',');

                        for (int sCnt = 0; sCnt < arrSites.Length; sCnt++)
                        {

                            #region "Get CRFObjectIDs"
                            strSite = string.Empty;
                            strQuery.Length = 0;
                            strQuery.Append("SELECT CRFOBJECTID, B.SITECRFVERSION FROM CRFDATA A,SITE  B WHERE SITEIDENTIFIER = " + arrSites[sCnt] + " AND A.SITEID = B.SITEID");
                            dtblCRFObjectIds = new DataTable();
                            //dtblCRFObjectIds = objDBHelper.FillDataTable(strQuery.ToString(), dtrSiteCRFConfigure);
                            DBParameterCollection objDBParam = new DBParameterCollection();
                            IDataReader objIDReader = objDBHelper.ExecuteDataReader(strQuery.ToString(), objDBParam, dtrSiteCRFConfigure);
                            dtblCRFObjectIds.Load(objIDReader);
                            objIDReader.Close();
                            strarrCRFObjectIDs = null;
                            if (dtblCRFObjectIds.Rows.Count > 0)
                            {
                                lstrCRFObjectID = string.Empty;
                                for (int i = 0; i < dtblCRFObjectIds.Rows.Count; i++)
                                {
                                    lstrCRFObjectID = lstrCRFObjectID + dtblCRFObjectIds.Rows[i][0].ToString() + ",";
                                }
                                lstrCRFObjectID = lstrCRFObjectID.TrimEnd(',');
                                strarrCRFObjectIDs = lstrCRFObjectID.Split(',');
                                strCurrCRFVersion = dtblCRFObjectIds.Rows[0]["SITECRFVERSION"].ToString();
                            }
                            #endregion "Get CRFObjectIDs"
                            if (strCurrCRFVersion.Equals(""))
                            {
                                strCurrCRFVersion = "0";
                            }

                            if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            {
                                strQuery.Length = 0;
                                strQuery.Append("SELECT DISTINCT SQLTEXT,SQLTYPE, DECODE(SUBSTR(SQLTEXT,13,10), 'CRFVisits ', 0, 1) TABLEORDER  FROM CRFMIGRATIONQUERIES WHERE VERSIONID >" + strCurrCRFVersion + " AND VERSIONID <= " + hinhSelectedVersion.Value + "  ORDER BY TABLEORDER ");
                            }
                            else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            {
                                strQuery.Length = 0;
                                strQuery.Append("SELECT DISTINCT SQLTEXT, SQLTYPE, CASE SUBSTRING(SQLTEXT, 13, 10) WHEN 'CRFVisits ' THEN 0 ELSE 1 END TABLEORDER FROM CRFMIGRATIONQUERIES WHERE VERSIONID >" + strCurrCRFVersion + " AND VERSIONID <= " + hinhSelectedVersion.Value + "  ORDER BY TABLEORDER ");
                            }
                            dtblformversion = new DataTable();

                            dtblformversion = objDBHelper.FillDataTable(strQuery.ToString());
                            if (sCnt == 0)
                            {
                                for (int vcnt = 0; vcnt < dtblformversion.Rows.Count; vcnt++)
                                {
                                    if (dtblformversion.Rows[vcnt]["SQLTYPE"].ToString().Equals("S") && dtblformversion.Rows[vcnt]["SQLTEXT"].ToString().ToUpper().IndexOf("CHANGEDATATYPEMIGRATION") > -1)
                                    {
                                        if (hinhQuery.Value == "1")
                                        {
                                            strQryFlag = string.Format(dtblformversion.Rows[vcnt]["SQLTEXT"].ToString(), "Y");
                                        }
                                        else
                                        {
                                            strQryFlag = string.Format(dtblformversion.Rows[vcnt]["SQLTEXT"].ToString(), "N");
                                        }
                                        intResult = objDBHelper.ExecuteNonQuery(strQryFlag.ToString());
                                    }
                                }
                            }
                            if (lblnMigration)
                            {
                                if (strarrCRFObjectIDs != null && hinhMigration.Value == "1")
                                {
                                    for (int crfObjIDCnt = 0; crfObjIDCnt < strarrCRFObjectIDs.Length; crfObjIDCnt++)
                                    {
                                        for (int vcnt = 0; vcnt < dtblformversion.Rows.Count; vcnt++)
                                        {
                                            if (dtblformversion.Rows[vcnt]["SQLTYPE"].ToString().Equals("U"))
                                            {
                                                if (dtblformversion.Rows[vcnt]["SQLTEXT"].ToString().ToUpper().IndexOf("CRFOBJECTID") > -1)
                                                    strSubjectFlag = string.Format(dtblformversion.Rows[vcnt]["SQLTEXT"].ToString(), strarrCRFObjectIDs[crfObjIDCnt]);
                                                else
                                                    strSubjectFlag = dtblformversion.Rows[vcnt]["SQLTEXT"].ToString();
                                                int result = objDBHelper.ExecuteNonQuery(strSubjectFlag.ToString());
                                            }
                                            if (dtblformversion.Rows[vcnt]["SQLTYPE"].ToString().Equals("I"))
                                            {
                                                strSubjectFlag = string.Format(dtblformversion.Rows[vcnt]["SQLTEXT"].ToString(), strarrCRFObjectIDs[crfObjIDCnt]);
                                                int result = objDBHelper.ExecuteNonQuery(strSubjectFlag.ToString());
                                            }
                                        }

                                        strQuery.Length = 0;
                                        strQuery.Append("UPDATE CRFDATA SET CURRVERSIONID = '" + hinhSelectedVersion.Value + "' WHERE CRFOBJECTID = '" + strarrCRFObjectIDs[crfObjIDCnt] + "'");
                                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrSiteCRFConfigure);
                                        strQuery.Length = 0;
                                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                                            strQuery.Append("SELECT GETSUBJECTSTATUS(" + strarrCRFObjectIDs[crfObjIDCnt] + ") SUBSTS FROM DUAL");
                                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                                            strQuery.Append("SELECT dbo.GETSUBJECTSTATUS(" + strarrCRFObjectIDs[crfObjIDCnt] + ") SUBSTS");

                                        //string strSubjectSts = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString()));
                                        string strSubjectSts = Convert.ToString(objDBHelper.ExecuteScalar(strQuery.ToString(), dtrSiteCRFConfigure));
                                        strQuery.Length = 0;
                                        strQuery.Append("UPDATE CRFDATA SET SUBJECTSTATUS = '" + strSubjectSts + "' WHERE CRFOBJECTID = " + strarrCRFObjectIDs[crfObjIDCnt]);
                                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrSiteCRFConfigure);
                                    }
                                }
                            }
                        }
                        #endregion "Form Versioning"
                        #region "Update into SITE Table"
                        strQuery.Length = 0;
                        strQuery.Append("UPDATE SITE SET SITECRFVERSION = " + hinhSelectedVersion.Value + " WHERE SITEIDENTIFIER IN (" + strSites + ")");
                        intResult = objDBHelper.ExecuteNonQuery(strQuery.ToString(), dtrSiteCRFConfigure);
                        #endregion "Update into SITE Table"

                        dtrSiteCRFConfigure.Commit();
                        lblStatusMsg.Text = ViewState["ChangesApplied"].ToString();
                        blnResult = true;
                    }
                }
            }
            catch (Exception ExUpdateCRFRVersion)
            {
                blnResult = false;
                if(dtrSiteCRFConfigure!=null)
                    dtrSiteCRFConfigure.Rollback();
                AccLogHandler.LogException(strTrialName, ExUpdateCRFRVersion);                
            }
            finally
            {
                if (objDBHelper != null)
                    dtrSiteCRFConfigure = null;
                objDBHelper.GetConnObject().Close();
                objDBHelper = null;
            }
            return blnResult;
        }        
    }
}