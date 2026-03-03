/*
--------------------------------------------------------------------------------------------------------------------------------
Project Code : Acceliant
Module Name : DMS
File Name : CopyCheckList.aspx.cs
Type : User Interface 
Description : This class is used to copy checklist
Author : R.SaravanaPeruamal 
Copyright : Trianz
Current Version : 0.00
Created on : 21-Feb-2013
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
using Acceliant.GlobalizationHandler;
using Acceliant.LogHandler;
using Acceliant.DataHandler;
using Acceliant.CoreLibrary;
using Acceliant.EventHandler;
using System.Collections;
using System.Text;

namespace Acceliant.Documents
{
    public partial class CopyCheckList : System.Web.UI.Page
    {
        string strLoginID = string.Empty;
        string strTrialName = string.Empty;
        string strLanguage = string.Empty;
        string strFromFolder = string.Empty;
        string strOracle = "ORACLE";
        string strSqlServer = "SQLSERVER";
        string strCheckList = string.Empty;
        string strCreate = string.Empty;
        string strError = string.Empty;
        public string strErrorMsg = string.Empty;
        string strCheckListID = string.Empty;
        string strCheckListName = string.Empty;
        string strTaskList = string.Empty;

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {                
                strLoginID = Session["LoginID"].ToString();
                strTrialName = Session["TrialName"].ToString();
                strLanguage = Session["Language"].ToString();

                ViewState["SITEID"] = Convert.ToString(Request.QueryString["SiteID"]);
                strFromFolder = Convert.ToString(Request.QueryString["FromFolder"]);
                strCheckList = Convert.ToString(Request.QueryString["CheckList"]);
                strTaskList = Convert.ToString(Request.QueryString["TaskList"]);
                strCheckListID = Convert.ToString(Request.QueryString["CheckListID"]);
                if (Request.QueryString["CheckListName"]!=null)
                    strCheckListName = Convert.ToString(Request.QueryString["CheckListName"]).Trim();
                Localization();
              
            }
            catch (Exception ex)
            {
                AccLogHandler.LogException(strTrialName, ex);
            }
            this.txtSiteList.Attributes.Add("onblur", "ValidationSummaryOnSubmit();");
            cmdSelectSites.Attributes.Add("onclick", "javascript:return SelectSites('" + txtSiteList.ClientID + "','" + hinhSiteIDs.ClientID + "');");
        }

        #region Localization
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : Localization
        Description   : This Method is used to assign localized text for controls and alerts
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private void Localization()
        {
            GlobalizationManager objGlobalization = null;
            DataTable dtblResources = null;
            try
            {
                string[] strarrResourceId = new string[10];
                strarrResourceId[0] = "RES_LBL_COPYGLOBALCHKLIST";
                strarrResourceId[1] = "RES_LBL_COPYSELECTEDCHKLISTS";
                strarrResourceId[2] = "RES_LBL_DUPCHKLISTWILLBERENAMED";
                strarrResourceId[3] = "RES_LBL_COPYTOCOLON";
                strarrResourceId[4] = "RES_BTN_COPY";
                strarrResourceId[5] = "RES_LBL_CANCEL";
                strarrResourceId[6] = "RES_LBL_SITEID";
                strarrResourceId[7] = "RES_LBL_SELECTSITES";
                strarrResourceId[8] = "RES_MSG_COMPLETEALLTHEDETAILS";
                strarrResourceId[9] = "RES_MSG_PROVIDEDIFFCHKLISTNAME";

                objGlobalization = new GlobalizationManager();
                dtblResources = new DataTable();
                dtblResources = objGlobalization.GetMultipleResourceLabels(strLanguage, strarrResourceId);
                lblHeader.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblCreateCheckListIn.Text = dtblResources.Rows[0]["RESOURCEVALUE"].ToString();
                lblCopySelected.Text = dtblResources.Rows[1]["RESOURCEVALUE"].ToString();
                lblDuplicateCheckList.Text = dtblResources.Rows[2]["RESOURCEVALUE"].ToString();
                lblCopyTo.Text = dtblResources.Rows[3]["RESOURCEVALUE"].ToString();
                cmdCopy.Text = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCopy.ToolTip = dtblResources.Rows[4]["RESOURCEVALUE"].ToString();
                cmdCancel.Text = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                cmdCancel.ToolTip = dtblResources.Rows[5]["RESOURCEVALUE"].ToString();
                lblSiteID.Text = dtblResources.Rows[6]["RESOURCEVALUE"].ToString();
                cmdSelectSites.Text = dtblResources.Rows[7]["RESOURCEVALUE"].ToString();
                strErrorMsg = dtblResources.Rows[8]["RESOURCEVALUE"].ToString();
                strError = dtblResources.Rows[9]["RESOURCEVALUE"].ToString();
                txtSiteList.Attributes.Add("readonly", "readonly");  
                //txtSiteList.ReadOnly = true;
            }
            catch (Exception exLocalization)
            {
                AccLogHandler.LogException(strTrialName, exLocalization);
            }
            finally
            {
                if (objGlobalization != null)
                {
                    objGlobalization = null;
                }
                if (dtblResources != null)
                {
                    dtblResources.Dispose();
                }
            }
        }
        #endregion

        protected void cmdCopy_Click(object sender, EventArgs e)
        {
            bool lblnStatus = false;
            try
            {
                lblnStatus = CopyGlobalCLToSite(strTrialName, "S", strCheckListName, hinhSiteIDs.Value);
                if (lblnStatus == false)
                {
                    lblErrorMessage.Text = strError;
                    lblErrorMessage.Visible = true;
                }
                else
                    lblErrorMessage.Visible = false;

            }
            catch (Exception exCreate)
            {
                AccLogHandler.LogException(strTrialName, exCreate);
            }
            finally
            {
                if (lblnStatus)
                {
                    Server.Transfer("MasterContent.aspx");
                }
            }
        }

        #region CopyGlobalCLToSite
        /*
        --------------------------------------------------------------------------------------------------------------------------------
        Function Name : CopyGlobalCLToSite
        Description   : This Method is used to copy global checklist to site
        Author        : R.SaravanaPerumal
        Arguments     : N/A
        Returns       : N/A
        --------------------------------------------------------------------------------------------------------------------------------
        */
        private bool CopyGlobalCLToSite(string pstrTrialName, string pstrFromPage, string pstrCheckListName, string pstrSiteID)
        {
            string lstrQuery = string.Empty;
            string lstrSQL = string.Empty;
            bool lblnStatus = false;
            string lstrCheckList = string.Empty;
            int lintCheckListID = 0;
            string lstrFromTask = string.Empty;
            int lintQueryStatus = 0;
            string[] strarrSiteID = {};
            string[] strarrCheckListName = {};
            string[] strarrCheckList = {};
            string lstrTaskSQL = string.Empty;
            int lintSiteCount = 0;
            int lintCheckListCount = 0;
            string lstrTaskList = string.Empty;
            string strTasktId = string.Empty;
            StringBuilder lstrInstQuery = new StringBuilder();
            DBHelper objDBHelper = null;
            DataTable dtblTask = null;
            IDbConnection dconDocument = null;
            IDbTransaction dtrDocument = null;
            try
            {
                objDBHelper = new DBHelper(pstrTrialName);
                dtblTask = new DataTable();
                dconDocument = objDBHelper.GetConnObject();
                dtrDocument = dconDocument.BeginTransaction();
                if (pstrSiteID.IndexOf(',') > 0)
                {
                    strarrSiteID = pstrSiteID.Split(',');
                    lintSiteCount = strarrSiteID.Length;
                }
                else
                {
                   lintSiteCount = 1;
                }

                if (pstrCheckListName != null && pstrCheckListName != "")
                {
                    if (pstrCheckListName.IndexOf(',') > 0)
                    {
                        strarrCheckList = pstrCheckListName.Split(',');
                        lintCheckListCount = strarrCheckList.Length;
                    }
                    else
                    {
                        
                        lintCheckListCount = 1;
                        strarrCheckList = new string[1];
                        strarrCheckList[0] = pstrCheckListName;
                    }
                }
                else
                {
                    lintSiteCount = 1;
                    lintCheckListCount = 1;
                    lstrFromTask = "1";
                }

                for (int intCount = 0; intCount < lintSiteCount; intCount++)
                {
                    for (int intCheck = 0; intCheck < lintCheckListCount; intCheck++)
                    {
                        lstrInstQuery.Length = 0;
                        if(lstrFromTask != "1")
                            strarrCheckListName = strarrCheckList[intCheck].Split('*');

                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrSQL = "SELECT SITECHECKLIST_SEQ.NEXTVAL NEXTVERID FROM DUAL";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrSQL = "SELECT NEXT VALUE FOR SITECHECKLIST_SEQ";


                        lintCheckListID = Convert.ToInt32(objDBHelper.ExecuteScalar(lstrSQL));
                        lstrInstQuery.Append("INSERT INTO SITECHECKLIST(CHECKLISTID,SITEID,NAME,DELETED) VALUES ('");
                        lstrInstQuery.Append(lintCheckListID);
                        lstrInstQuery.Append("','");
                        if(lintSiteCount > 1)
                            lstrInstQuery.Append(Convert.ToInt32(strarrSiteID[intCount]));
                        else
                            lstrInstQuery.Append(Convert.ToInt32(pstrSiteID));
                        lstrInstQuery.Append("','");
                        if (lstrFromTask != "1")
                            lstrInstQuery.Append(strarrCheckListName[0].ToString() + "','N')");
                        else
                            lstrInstQuery.Append(strCheckListName + "','N')");

                        lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrInstQuery.ToString(), dtrDocument);

                        if (lstrFromTask != "1")
                            strCheckListID = strarrCheckListName[0].ToString();

                        if (lstrFromTask != "1")
                        {
                            lstrSQL = "SELECT TASKID FROM GLOBALCHECKLISTTASK WHERE CHECKLISTID = " + lintCheckListID + " AND DELETED = 'N'";

                            dtblTask = objDBHelper.FillDataTable(lstrSQL);
                            if (dtblTask.Rows.Count > 0)
                            {
                                foreach (DataRow dRow in dtblTask.Rows)
                                {
                                    if (lstrTaskList == "")
                                        lstrTaskList = dRow["TASKID"].ToString();
                                    else
                                        lstrTaskList = lstrTaskList + "," + dRow["TASKID"].ToString();
                                }
                            }
                        }
                        else
                            lstrTaskList = strTaskList;

                        lstrTaskSQL = "INSERT INTO SITECHECKLISTTASK(TASKID,TASKNAME,TASKDESCRIPTION,CHECKLISTID,DELETED)";
                        if (Configuration.DefaultConnection.ToUpper() == strOracle)
                            lstrTaskSQL += " SELECT SITECHECKLIST_SEQ.NEXTVAL,";
                        else if (Configuration.DefaultConnection.ToUpper() == strSqlServer)
                            lstrTaskSQL += "SELECT NEXT VALUE FOR SITECHECKLIST_SEQ,";

                        lstrTaskSQL += "TASKNAME,TASKDESCRIPTION,"+lintCheckListID+" ,DELETED FROM GLOBALCHECKLISTTASK WHERE ";

                        if (lstrFromTask != "1")
                        {
                            lstrTaskSQL += " CHECKLISTID = (SELECT DISTINCT CHECKLISTID FROM GLOBALCHECKLIST WHERE NAME='" + strarrCheckListName[0].ToString() + "' AND DELETED='N') AND DELETED='N' ";
                            if(lstrTaskList!=string.Empty)
                                lstrTaskSQL += " AND TASKID IN(" + lstrTaskList + ") ";
                        }
                        else
                        {
                            lstrTaskSQL += " CHECKLISTID = (SELECT DISTINCT CHECKLISTID FROM GLOBALCHECKLIST WHERE NAME='" + strCheckListName + "' AND DELETED='N') AND DELETED='N' ";
                            if(lstrTaskList!=string.Empty)
                            lstrTaskSQL += " AND TASKID IN(" + lstrTaskList + ") ";
                        }

                        lintQueryStatus = objDBHelper.ExecuteNonQuery(lstrTaskSQL, dtrDocument);
                        lblnStatus = true;
                    }
                }
                dtrDocument.Commit();
                return lblnStatus;

            }
            catch (Exception ex)
            {
                dtrDocument.Rollback();
                AccLogHandler.LogException(strTrialName, ex);
                return lblnStatus;
            }
            finally
            {
                if (objDBHelper != null)
                {
                    objDBHelper = null;
                }
                if (dconDocument != null)
                {
                    dconDocument = null;
                }
                if (dtrDocument != null)
                {
                    dtrDocument = null;
                }
                if (dtblTask != null)
                {
                    dtblTask.Dispose();
                }

            }
        }
        #endregion

        protected void cmdCancel_Click(object sender, EventArgs e)
        {
            Server.Transfer("FolderCheckListContent.aspx?FromFolder=GlobalCheckList");
        }
            
    }
}